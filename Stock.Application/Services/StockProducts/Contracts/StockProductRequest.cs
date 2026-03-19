namespace Stock.Application.Services.StockProducts.Contracts
{
    public record StockProductRequest
    {
        public long StockId { get; set; } = default!;
        public long ProductId { get; set; } = default!;
    }
}
