using Microsoft.EntityFrameworkCore;

namespace Todo_BE.Models;

public class TodoContext(DbContextOptions<TodoContext> options) : DbContext(options)
{
    public DbSet<Todo> Todos => Set<Todo>();
}
