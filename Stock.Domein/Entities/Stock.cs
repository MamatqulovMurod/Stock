using Stock.Domain.Entities.Common;

namespace Stock.Domain.Entities;

public class Stocks : AuditableModelBase<long>
{
    public string Name { get; set; } = default!;
    public long TotalCount { get; set; }
    public List<StockProduct> StockProducts { get; set; } = new();
}