using SweetShop.Domain.Entities;

namespace SweetShop.Application.Interfaces.Repositories;

public interface ICategoryRepo
{
    Task<List<Category>> GetAllAsync();

    Task<Category?> GetByIdAsync(int id);

    Task AddAsync(Category category);

    void Update(Category category);

    void Delete(Category category);

    Task SaveAsync();
}
