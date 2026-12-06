using SweetShop.Domain.Entities;

namespace SweetShop.Application.Interfaces.Repositories;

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
