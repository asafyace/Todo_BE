using Todo_BE.Models;

namespace Todo_BE.Repositories;

public interface ITodoRepository
{
    Task<List<Todo>> Get();
    Task<Todo?> Get(int id);
    Task<Todo> Create(Todo todo);
    /// <summary>False when there is no todo with this id.</summary>
    Task<bool> Update(int id, Todo todo);
    /// <summary>False when there is no todo with this id.</summary>
    Task<bool> Delete(int id);
}
