using Stock.Domain.Entities.Common;

namespace Stock.Domain.Entities
{
    public class StockProduct : AuditableModelBase<long>
    {
        public long ProductId { get; set; }
        public Product Product { get; set; } = default!;
        public long StockId { get; set; }
        public Stocks Stock { get; set; } = default!;
    }
}