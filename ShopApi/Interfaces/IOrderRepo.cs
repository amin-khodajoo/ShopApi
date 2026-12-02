using ShopApi.Entities;

namespace ShopApi.Interfaces;

public interface IOrderRepo
{
    Task<List<Order>> GetAllAsync();

    Task<List<Order>> GetByUserIdAsync(int userId);

    Task<Order?> GetByIdAsync(int id);

    Task<Order?> GetByIdAndUserIdAsync(int id, int userId);

    Task AddAsync(Order order);

    void Update(Order order);

    void Delete(Order order);

    Task SaveAsync();
}