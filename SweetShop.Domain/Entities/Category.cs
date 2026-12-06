using SweetShop.Domain.BaseEntities;

namespace SweetShop.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; set; }

    public ICollection<Product> Products { get; set; }
}
