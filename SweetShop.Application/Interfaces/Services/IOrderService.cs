using SweetShop.Application.Common;
using SweetShop.Application.DTOs.Order;

namespace SweetShop.Application.Interfaces.Services;

public interface IOrderService
{
    Task<ServiceResult<List<OrderDto>>> GetAllAsync();

    Task<ServiceResult<List<OrderDto>>> GetAllAsync(int userId, bool isAdmin);

    Task<ServiceResult<List<OrderDto>>> GetMyOrdersAsync(int userId);

    Task<ServiceResult<OrderDto>> GetByIdAsync(int id, int userId, bool isAdmin);

    Task<ServiceResult<OrderDto>> CreateAsync(int userId, CreateOrderDto dto);

    Task<ServiceResult> CancelAsync(int id, int userId, bool isAdmin);
}
