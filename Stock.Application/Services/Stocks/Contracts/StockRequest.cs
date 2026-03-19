using Stock.Domain.Entities;

namespace Stock.Application.Services.Stocks.Contracts
{
    public record StockRequest
    {
        public long Id { get; set; } = default!;
        public string Name { get; set; } = default!;
        public long TotalCount { get; set; } = default!;
    }
    
}
