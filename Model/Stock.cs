namespace Model
{
    public class Stock
    {
        public string Symbol { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public List<decimal> PriceHistory { get; set; } = new();

        public decimal Price => PriceHistory.Count > 0 ? PriceHistory[^1] : 0;

        public decimal PriceChange => PriceHistory.Count > 1
            ? Price - PriceHistory[^2]
            : 0;

        public decimal ChangePercent => PriceHistory.Count > 1 && PriceHistory[^2] != 0
            ? Math.Round(PriceChange / PriceHistory[^2] * 100, 2)
            : 0;

        public bool IsSimulated => true;
    }
}
