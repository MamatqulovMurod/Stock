using Stock.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;

namespace Stock.Domain.Entities
{
    public class Product : AuditableModelBase<long>
    {
        [MaxLength(256)]
        public string Name { get; set; } = default!;
        public decimal Price { get; set; }
        public long CategoryId { get; set; }
        public Category Category { get; set; } = default!;
        public List<StockProduct> StockProducts { get; set; } = new();

    }
}
