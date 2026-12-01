namespace ShopApi.Entities;

public class User : BaseEntity
{
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}