namespace Stock.Application.Services.StockProducts.Contracts
{
    public record StockProductRequest
    {
        public long StockProductId { get; set; } = default!;
        public long ProductId { get; set; } = default!;
    }
}
