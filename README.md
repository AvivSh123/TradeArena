# TradeArena

TradeArena is a stock market practice simulator for a software engineering final project.

## Part 1

The solution uses four .NET 10 projects.

| Project | Responsibility |
| --- | --- |
| Model | Shared C# data classes |
| DAL | Data access |
| API | ASP.NET Core Web API and OpenAPI |
| View | Blazor Server user interface |

The View references Model and uses HTTP to communicate with the API. The API references DAL and Model. DAL references Model.

The first testing endpoint exposes sample stocks, simulated prices and price history. Registration and login are frontend previews.

## Part 2

The API initializes the `TradeArenaDB` MySQL database before listening for requests. All database initialization code lives in `DAL/DatabaseInitializer.cs`, using the Oracle `MySql.Data` package.

| Table | Purpose |
| --- | --- |
| Roles | Admin and Trader roles |
| Users | Account details and password hashes |
| Portfolios | Each user's virtual cash balance, starting at $100,000 |
| Stocks | Supported practice stocks |
| StockPrices | Simulated daily stock price history |
| Holdings | Shares owned in a portfolio |
| Trades | Buy and sell transaction history |
| Favorites | Stocks saved by a user |

Startup creates any missing tables and seeds the two roles and sample stock data. Repeated startups preserve existing data. Stock prices are simulated, and the existing sample API remains available.

## Run locally

Install the .NET 10 SDK and start the local MySQL server. From the solution folder, configure the API's local User Secrets with your MySQL credentials:

```sh
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;User=root;Password=YOUR_PASSWORD;" --project API/API.csproj
```

Replace `YOUR_PASSWORD` with your local MySQL password. Use an account with permission to create `TradeArenaDB` and its tables. User Secrets are stored outside the repository.

Open the solution folder in VS Code with the C# extension, select **TradeArena** in Run and Debug, and start debugging to build and launch both projects.

To run the two projects from separate terminals:

```sh
dotnet run --project API/API.csproj --launch-profile http
```

```sh
dotnet run --project View/View.csproj --launch-profile http
```

- View: http://localhost:5153
- Sample stocks: http://localhost:5154/api/stocks
- OpenAPI document: http://localhost:5154/openapi/v1.json

Course reference: [EmetGuard](https://github.com/ciznerguy/EmetGuard).
