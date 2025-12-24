using RoomSharp.Attributes;
using TodoSample.Data.Models;

namespace TodoSample.Data.Daos;

[Dao]
public interface ITodoDao
{
    [Insert]
    Task<long> Insert(Todo entity);

    [Update]
    Task<int> Update(Todo entity);

    [Delete]
    Task<int> Delete(Todo entity);

    [Query("SELECT * FROM todos ORDER BY Id", NoTracking = true)]
    Task<List<Todo>> GetAllAsync();
    
    [Query("SELECT * FROM todos WHERE Id=:id", NoTracking = true)]
    Task<Todo> GetById(long id);
}