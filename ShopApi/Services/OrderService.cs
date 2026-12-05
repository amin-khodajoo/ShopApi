using ShopApi.DTOs.Order;
using ShopApi.Entities;
using ShopApi.Enums;
using ShopApi.Interfaces;

namespace ShopApi.Services;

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
    public async Task<List<OrderDto>> GetAllAsync()
    {
        var orders = await _orderRepo.GetAllAsync();

        return orders.Select(MapToDto).ToList();
    }
    #endregion

    #region [ GetMyOrders ]
    public async Task<List<OrderDto>> GetMyOrdersAsync(int userId)
    {
        var orders = await _orderRepo.GetByUserIdAsync(userId);

        return orders.Select(MapToDto).ToList();
    }
    #endregion

    #region [ GetById ]
    public async Task<OrderDto?> GetByIdAsync(
        int id,
        int userId,
        bool isAdmin)
    {
        var order = isAdmin
            ? await _orderRepo.GetByIdAsync(id)
            : await _orderRepo.GetByIdAndUserIdAsync(id, userId);

        return order == null ? null : MapToDto(order);
    }
    #endregion

    #region [ Create ]
    public async Task<OrderDto> CreateAsync(
        int userId,
        CreateOrderDto dto)
    {
        if (dto.Items == null || dto.Items.Count == 0)
            throw new InvalidOperationException("Order must have items.");

        if (dto.Items.Any(i => i.Quantity <= 0))
            throw new InvalidOperationException("Invalid quantity.");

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
                throw new KeyNotFoundException(
                    $"Product {item.ProductId} not found.");

            if (product.Stock < item.Quantity)
                throw new InvalidOperationException(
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

        return MapToDto(savedOrder!);
    }
    #endregion

    #region [ Cancel ]
    public async Task CancelAsync(int id, int userId, bool isAdmin)
    {
        var order = isAdmin
            ? await _orderRepo.GetByIdAsync(id)
            : await _orderRepo.GetByIdAndUserIdAsync(id, userId);

        if (order == null)
            throw new KeyNotFoundException("Order not found.");

        if (order.Status == OrderStatus.Cancelled)
            throw new InvalidOperationException("Order already cancelled.");

        if (order.Status == OrderStatus.Completed)
            throw new InvalidOperationException("Completed order cannot be cancelled.");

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