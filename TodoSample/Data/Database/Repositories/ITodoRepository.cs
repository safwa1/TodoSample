using TodoSample.Data.Models;

namespace TodoSample.Data.Database.Repositories;

public interface ITodoRepository
{
    Task<Todo?> GetByIdAsync(long id);
    Task<List<Models.Todo>> GetAllAsync();
    Task<long> CreateAsync(Todo entity);
    Task<bool> UpdateAsync(Todo entity);
    Task<bool> DeleteAsync(Todo todo);
}