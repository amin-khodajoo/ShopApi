using ShopApi.Entities;

namespace ShopApi.Interfaces;

public interface IProductRepo
{
    Task<List<Product>> GetAllAsync();

    Task<Product?> GetByIdAsync(int id);

    Task<bool> ExistsAsync(int id);

    Task AddAsync(Product product);

    void Update(Product product);

    void Delete(Product product);

    Task SaveAsync();
}