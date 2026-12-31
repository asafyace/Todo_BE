using Microsoft.EntityFrameworkCore;
using Todo_BE.Models;

namespace Todo_BE.Repositories;

public class TodoRepository(TodoContext context) : ITodoRepository
{
    public Task<List<Todo>> Get() => context.Todos.AsNoTracking().OrderBy(t => t.Id).ToListAsync();

    public Task<Todo?> Get(int id) => context.Todos.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);

    public async Task<Todo> Create(Todo todo)
    {
        // The database gives the id. One that a client sends could belong to another todo.
        var saved = new Todo { Title = todo.Title.Trim(), Completed = todo.Completed };
        context.Todos.Add(saved);
        await context.SaveChangesAsync();
        return saved;
    }

    public async Task<bool> Update(int id, Todo todo)
    {
        var title = todo.Title.Trim();
        return await context.Todos.Where(t => t.Id == id).ExecuteUpdateAsync(set => set
            .SetProperty(t => t.Title, title)
            .SetProperty(t => t.Completed, todo.Completed)) == 1;
    }

    public async Task<bool> Delete(int id) =>
        await context.Todos.Where(t => t.Id == id).ExecuteDeleteAsync() == 1;
}
