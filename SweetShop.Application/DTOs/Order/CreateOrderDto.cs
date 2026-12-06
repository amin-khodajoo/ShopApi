using System.ComponentModel.DataAnnotations;

namespace SweetShop.Application.DTOs.Order;

public class CreateOrderDto
{
    [Required]
    [MinLength(1)]
    public List<CreateOrderItemDto> Items { get; set; } = new();
}