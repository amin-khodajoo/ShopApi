using System.ComponentModel.DataAnnotations;

namespace ShopApi.DTOs.Order;

public class CreateOrderItemDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, 100000)]
    public int Quantity { get; set; }
}