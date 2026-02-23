using Stock.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace Stock.Domain.Entities
{
    [Table("users")]
    public class User : AuditableModelBase<long>
    {
        public string Name { get; set; } = default!;
    }
}
