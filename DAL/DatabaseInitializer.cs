using MySql.Data.MySqlClient;

namespace DAL
{
    public static class DatabaseInitializer
    {
        private const string DatabaseName = "TradeArenaDB";

        public static async Task InitializeAsync(string connectionString)
        {
            var connectionBuilder = new MySqlConnectionStringBuilder(connectionString);
            connectionBuilder.Database = string.Empty;
            await CreateDatabaseAsync(connectionBuilder.ConnectionString);

            connectionBuilder.Database = DatabaseName;
            await CreateTablesAsync(connectionBuilder.ConnectionString);
            await SeedRolesAsync(connectionBuilder.ConnectionString);
            await SeedStocksAsync(connectionBuilder.ConnectionString);
        }

        private static async Task CreateDatabaseAsync(string connectionString)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            using var command = new MySqlCommand($"CREATE DATABASE IF NOT EXISTS `{DatabaseName}` CHARACTER SET utf8mb4", connection);
            await command.ExecuteNonQueryAsync();
        }

        private static async Task CreateTablesAsync(string connectionString)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            string[] tables =
            {
                @"CREATE TABLE IF NOT EXISTS Roles (
                    RoleID INT AUTO_INCREMENT PRIMARY KEY,
                    RoleName VARCHAR(50) NOT NULL UNIQUE
                ) ENGINE=InnoDB",

                @"CREATE TABLE IF NOT EXISTS Users (
                    UserID INT AUTO_INCREMENT PRIMARY KEY,
                    Name VARCHAR(100) NOT NULL,
                    Email VARCHAR(254) NOT NULL UNIQUE,
                    PasswordHash VARCHAR(255) NOT NULL,
                    RoleID INT NOT NULL,
                    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    FOREIGN KEY (RoleID) REFERENCES Roles(RoleID)
                ) ENGINE=InnoDB",

                @"CREATE TABLE IF NOT EXISTS Portfolios (
                    PortfolioID INT AUTO_INCREMENT PRIMARY KEY,
                    UserID INT NOT NULL UNIQUE,
                    CashBalance DECIMAL(19, 4) NOT NULL DEFAULT 100000.00,
                    CHECK (CashBalance >= 0),
                    FOREIGN KEY (UserID) REFERENCES Users(UserID)
                ) ENGINE=InnoDB",

                @"CREATE TABLE IF NOT EXISTS Stocks (
                    StockID INT AUTO_INCREMENT PRIMARY KEY,
                    Symbol VARCHAR(16) NOT NULL UNIQUE,
                    Name VARCHAR(100) NOT NULL
                ) ENGINE=InnoDB",

                @"CREATE TABLE IF NOT EXISTS StockPrices (
                    StockPriceID INT AUTO_INCREMENT PRIMARY KEY,
                    StockID INT NOT NULL,
                    PriceDate DATE NOT NULL,
                    Price DECIMAL(19, 4) NOT NULL,
                    UNIQUE (StockID, PriceDate),
                    CHECK (Price > 0),
                    FOREIGN KEY (StockID) REFERENCES Stocks(StockID)
                ) ENGINE=InnoDB",

                @"CREATE TABLE IF NOT EXISTS Holdings (
                    PortfolioID INT NOT NULL,
                    StockID INT NOT NULL,
                    Quantity DECIMAL(20, 6) NOT NULL,
                    AverageCost DECIMAL(19, 4) NOT NULL,
                    PRIMARY KEY (PortfolioID, StockID),
                    CHECK (Quantity > 0),
                    CHECK (AverageCost >= 0),
                    FOREIGN KEY (PortfolioID) REFERENCES Portfolios(PortfolioID),
                    FOREIGN KEY (StockID) REFERENCES Stocks(StockID)
                ) ENGINE=InnoDB",

                @"CREATE TABLE IF NOT EXISTS Trades (
                    TradeID INT AUTO_INCREMENT PRIMARY KEY,
                    PortfolioID INT NOT NULL,
                    StockID INT NOT NULL,
                    TradeType ENUM('Buy', 'Sell') NOT NULL,
                    Quantity DECIMAL(20, 6) NOT NULL,
                    UnitPrice DECIMAL(19, 4) NOT NULL,
                    ExecutedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
                    CHECK (Quantity > 0),
                    CHECK (UnitPrice > 0),
                    FOREIGN KEY (PortfolioID) REFERENCES Portfolios(PortfolioID),
                    FOREIGN KEY (StockID) REFERENCES Stocks(StockID)
                ) ENGINE=InnoDB",

                @"CREATE TABLE IF NOT EXISTS Favorites (
                    UserID INT NOT NULL,
                    StockID INT NOT NULL,
                    PRIMARY KEY (UserID, StockID),
                    FOREIGN KEY (UserID) REFERENCES Users(UserID),
                    FOREIGN KEY (StockID) REFERENCES Stocks(StockID)
                ) ENGINE=InnoDB"
            };

            foreach (string sql in tables)
            {
                using var command = new MySqlCommand(sql, connection);
                await command.ExecuteNonQueryAsync();
            }
        }

        private static async Task SeedRolesAsync(string connectionString)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            string sql = @"INSERT INTO Roles (RoleName) VALUES ('Admin'), ('Trader')
                           ON DUPLICATE KEY UPDATE RoleName = Roles.RoleName";

            using var command = new MySqlCommand(sql, connection);
            await command.ExecuteNonQueryAsync();
        }

        private static async Task SeedStocksAsync(string connectionString)
        {
            using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();
            using var transaction = await connection.BeginTransactionAsync();

            var stocks = new StockDB().GetAll();
            var firstPriceDate = new DateTime(2026, 1, 5);

            foreach (var stock in stocks)
            {
                string stockSql = @"INSERT INTO Stocks (Symbol, Name) VALUES (@symbol, @name)
                                    ON DUPLICATE KEY UPDATE Name = Stocks.Name";

                using var stockCommand = new MySqlCommand(stockSql, connection, transaction);
                stockCommand.Parameters.AddWithValue("@symbol", stock.Symbol);
                stockCommand.Parameters.AddWithValue("@name", stock.Name);
                await stockCommand.ExecuteNonQueryAsync();

                for (int i = 0; i < stock.PriceHistory.Count; i++)
                {
                    string priceSql = @"INSERT INTO StockPrices (StockID, PriceDate, Price)
                                        SELECT StockID, @priceDate, @price FROM Stocks WHERE Symbol = @symbol
                                        ON DUPLICATE KEY UPDATE Price = StockPrices.Price";

                    using var priceCommand = new MySqlCommand(priceSql, connection, transaction);
                    priceCommand.Parameters.AddWithValue("@symbol", stock.Symbol);
                    priceCommand.Parameters.AddWithValue("@priceDate", firstPriceDate.AddDays(i));
                    priceCommand.Parameters.AddWithValue("@price", stock.PriceHistory[i]);
                    await priceCommand.ExecuteNonQueryAsync();
                }
            }

            await transaction.CommitAsync();
        }
    }
}
