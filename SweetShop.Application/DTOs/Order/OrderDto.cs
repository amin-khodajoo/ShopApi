using SweetShop.Domain.Enums;

namespace SweetShop.Application.DTOs.Order;

public class OrderDto
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string UserName { get; set; } = null!;

    public DateTime OrderDate { get; set; }

    public OrderStatus Status { get; set; }

    public decimal TotalPrice { get; set; }

    public List<OrderItemDto> Items { get; set; } = new();
}