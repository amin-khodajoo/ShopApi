using ShopApi.DTOs.Order;

namespace ShopApi.Interfaces;

public interface IOrderService
{
    Task<List<OrderDto>> GetAllAsync();

    Task<List<OrderDto>> GetMyOrdersAsync(int userId);

    Task<OrderDto?> GetByIdAsync(int id, int userId, bool isAdmin);

    Task<OrderDto> CreateAsync(int userId, CreateOrderDto dto);

    Task CancelAsync(int id, int userId, bool isAdmin);
}