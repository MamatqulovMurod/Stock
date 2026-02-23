using Stock.Domain.Entities.Common;

namespace Stock.Domain.Entities
{
    public class Category : AuditableModelBase<long>
    {
        public string Name { get; set; } = default!;
        public List<Product> Products { get; set; } = new();
    }
}
