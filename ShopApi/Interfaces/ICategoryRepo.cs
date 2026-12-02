using ShopApi.Entities;

namespace ShopApi.Interfaces;

public interface ICategoryRepo
{
    Task<List<Category>> GetAllAsync();

    Task<Category?> GetByIdAsync(int id);

    Task AddAsync(Category category);

    void Update(Category category);

    void Delete(Category category);

    Task SaveAsync();
}