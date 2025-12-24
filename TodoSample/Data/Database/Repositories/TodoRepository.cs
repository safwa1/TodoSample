using TodoSample.Data.Models;
using TodoSample.Data.Daos;

namespace TodoSample.Data.Database.Repositories;

public sealed class TodoRepository : ITodoRepository
{
    private readonly ITodoDao _dao;

    public TodoRepository(ITodoDao dao)
    {
        _dao = dao;
    }

    public async Task<Todo?> GetByIdAsync(long id)
    {
        return await _dao.GetById(id);
    }

    public async Task<List<Todo>> GetAllAsync()
    {
        return await _dao.GetAllAsync();
    }

    public async Task<long> CreateAsync(Todo entity)
    {
        return await _dao.Insert(entity);
    }

    public async Task<bool> UpdateAsync(Todo entity)
    {
        var affected = await _dao.Update(entity);
        return affected > 0;
    }

    public async Task<bool> DeleteAsync(Todo todo)
    {
        var delete = await _dao.Delete(todo);
        return delete > 0;
    }
}