using SweetShop.Domain.BaseEntities;
using SweetShop.Domain.Enums;

namespace SweetShop.Domain.Entities;

public class Order : BaseEntity
{
    public DateTime OrderDate { get; set; }

    public OrderStatus Status { get; set; }

    public int UserId { get; set; }

    public User User { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; }
}
