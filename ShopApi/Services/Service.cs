using ShopApi.Entities;
using ShopApi.Interfaces;


namespace ShopApi.Services;

public class Service<T> : IService<T> where T : BaseEntity
{
    private readonly IRepo<T> _repo;

    public Service(IRepo<T> repo)
    {
        _repo = repo;
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await _repo.GetAllAsync();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _repo.GetByIdAsync(id);
    }

    public async Task AddAsync(T entity)
    {
        await _repo.AddAsync(entity);
        await _repo.SaveAsync();
    }

    public async Task UpdateAsync(int id, T entity)
    {
        var existing = await _repo.GetByIdAsync(id);

        if (existing == null)
            throw new KeyNotFoundException("Entity not found");

        entity.Id = id;

        _repo.Update(entity);
        await _repo.SaveAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);

        if (entity == null)
            throw new KeyNotFoundException("Entity not found");

        _repo.Delete(entity);
        await _repo.SaveAsync();
    }
}