using Microsoft.AspNetCore.Mvc;
using Todo_BE.Models;
using Todo_BE.Repositories;

namespace Todo_BE.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TodoController(ITodoRepository todos) : ControllerBase
{
    [HttpGet]
    public async Task<List<Todo>> GetTodos() => await todos.Get();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Todo>> GetTodo(int id) =>
        await todos.Get(id) is { } todo ? todo : NotFound();

    [HttpPost]
    public async Task<ActionResult<Todo>> PostTodo(Todo todo)
    {
        var saved = await todos.Create(todo);
        return CreatedAtAction(nameof(GetTodo), new { id = saved.Id }, saved);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutTodo(int id, Todo todo) =>
        await todos.Update(id, todo) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTodo(int id) =>
        await todos.Delete(id) ? NoContent() : NotFound();
}
