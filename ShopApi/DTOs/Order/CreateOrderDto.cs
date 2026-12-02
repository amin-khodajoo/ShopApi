using System.ComponentModel.DataAnnotations;

namespace ShopApi.DTOs.Order;

public class CreateOrderDto
{
    [Required]
    [MinLength(1)]
    public List<CreateOrderItemDto> Items { get; set; } = new();
}