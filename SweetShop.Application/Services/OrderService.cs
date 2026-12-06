using SweetShop.Application.Common;
using SweetShop.Application.DTOs.Order;
using SweetShop.Application.Interfaces.Repositories;
using SweetShop.Application.Interfaces.Services;
using SweetShop.Domain.Entities;
using SweetShop.Domain.Enums;

namespace SweetShop.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepo _orderRepo;
    private readonly IProductRepo _productRepo;

    #region [ Ctor ]
    public OrderService(
        IOrderRepo orderRepo,
        IProductRepo productRepo)
    {
        _orderRepo = orderRepo;
        _productRepo = productRepo;
    }
    #endregion

    #region [ GetAll ]
    public async Task<ServiceResult<List<OrderDto>>> GetAllAsync()
    {
        var orders = await _orderRepo.GetAllAsync();

        return ServiceResult<List<OrderDto>>.Ok(orders.Select(MapToDto).ToList());
    }

    public async Task<ServiceResult<List<OrderDto>>> GetAllAsync(int userId, bool isAdmin)
    {
        if (isAdmin)
            return await GetAllAsync();

        return await GetMyOrdersAsync(userId);
    }
    #endregion

    #region [ GetMyOrders ]
    public async Task<ServiceResult<List<OrderDto>>> GetMyOrdersAsync(int userId)
    {
        var orders = await _orderRepo.GetByUserIdAsync(userId);

        return ServiceResult<List<OrderDto>>.Ok(orders.Select(MapToDto).ToList());
    }
    #endregion

    #region [ GetById ]
    public async Task<ServiceResult<OrderDto>> GetByIdAsync(
        int id,
        int userId,
        bool isAdmin)
    {
        var order = isAdmin
            ? await _orderRepo.GetByIdAsync(id)
            : await _orderRepo.GetByIdAndUserIdAsync(id, userId);

        if (order == null)
            return ServiceResult<OrderDto>.NotFound("Order not found.");

        return ServiceResult<OrderDto>.Ok(MapToDto(order));
    }
    #endregion

    #region [ Create ]
    public async Task<ServiceResult<OrderDto>> CreateAsync(
        int userId,
        CreateOrderDto dto)
    {
        if (dto.Items == null || dto.Items.Count == 0)
            return ServiceResult<OrderDto>.BadRequest("Order must have items.");

        if (dto.Items.Any(i => i.Quantity <= 0))
            return ServiceResult<OrderDto>.BadRequest("Invalid quantity.");

        var orderItems = new List<OrderItem>();

        //---------------------------------------------------------------
        // Group items by ProductId to handle duplicates
        //---------------------------------------------------------------
        var groupedItems = dto.Items
            .GroupBy(i => i.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                Quantity = g.Sum(i => i.Quantity)
            })
            .ToList();

        foreach (var item in groupedItems)
        {
            var product = await _productRepo.GetByIdAsync(item.ProductId);

            if (product == null)
                return ServiceResult<OrderDto>.BadRequest(
                    $"Product {item.ProductId} not found.");

            if (product.Stock < item.Quantity)
                return ServiceResult<OrderDto>.BadRequest(
                    $"Not enough stock for {product.Name}.");

            product.Stock -= item.Quantity;

            _productRepo.Update(product);

            orderItems.Add(new OrderItem
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = product.Price
            });
        }

        var order = new Order
        {
            UserId = userId,
            OrderDate = DateTime.UtcNow,
            Status = OrderStatus.Pending,
            OrderItems = orderItems
        };

        await _orderRepo.AddAsync(order);

        //---------------------------------------------------------------
        // Save changes for both order and product stock updates
        //---------------------------------------------------------------
        await _orderRepo.SaveAsync();

        var savedOrder = await _orderRepo.GetByIdAsync(order.Id);

        return ServiceResult<OrderDto>.Created(MapToDto(savedOrder!));
    }
    #endregion

    #region [ Cancel ]
    public async Task<ServiceResult> CancelAsync(int id, int userId, bool isAdmin)
    {
        var order = isAdmin
            ? await _orderRepo.GetByIdAsync(id)
            : await _orderRepo.GetByIdAndUserIdAsync(id, userId);

        if (order == null)
            return ServiceResult.NotFound("Order not found.");

        if (order.Status == OrderStatus.Cancelled)
            return ServiceResult.BadRequest("Order already cancelled.");

        if (order.Status == OrderStatus.Completed)
            return ServiceResult.BadRequest("Completed order cannot be cancelled.");

        foreach (var item in order.OrderItems)
        {
            var product = await _productRepo.GetByIdAsync(item.ProductId);

            if (product != null)
            {
                product.Stock += item.Quantity;
                _productRepo.Update(product);
            }
        }

        order.Status = OrderStatus.Cancelled;

        _orderRepo.Update(order);

        await _orderRepo.SaveAsync();

        return ServiceResult.NoContent();
    }
    #endregion

    #region [ MapToDto (private) ]
    private static OrderDto MapToDto(Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            UserId = order.UserId,
            UserName = order.User.FullName,
            OrderDate = order.OrderDate,
            Status = order.Status,

            TotalPrice = order.OrderItems.Sum(
                i => i.Quantity * i.UnitPrice),

            Items = order.OrderItems.Select(i => new OrderItemDto
            {
                ProductId = i.ProductId,
                ProductName = i.Product.Name,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };
    }
    #endregion
}
