using Model;

namespace DAL
{
    public class StockDB
    {
        // Sample prices for the practice market.
        public List<Stock> GetAll()
        {
            return new List<Stock>
            {
                new Stock
                {
                    Symbol = "AAPL",
                    Name = "Apple",
                    PriceHistory = new List<decimal> { 172, 174, 173, 176, 180 }
                },
                new Stock
                {
                    Symbol = "MSFT",
                    Name = "Microsoft",
                    PriceHistory = new List<decimal> { 410, 416, 418, 424, 420 }
                },
                new Stock
                {
                    Symbol = "TSLA",
                    Name = "Tesla",
                    PriceHistory = new List<decimal> { 242, 246, 253, 250, 250 }
                }
            };
        }
    }
}
