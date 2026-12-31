using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Todo_BE.Models;
using Xunit;

namespace Todo_BE.Tests;

/// <summary>Every test talks to the real API over HTTP, with a database file of its own.</summary>
public sealed class TodoApiTests : IDisposable
{
    private readonly string file = Path.Combine(Path.GetTempPath(), $"todo-{Guid.NewGuid():N}.db");
    private readonly WebApplicationFactory<Program> app;
    private readonly HttpClient api;

    public TodoApiTests()
    {
        app = new WebApplicationFactory<Program>().WithWebHostBuilder(host =>
            host.UseSetting("ConnectionStrings:Todo", $"Data Source={file};Pooling=False"));
        api = app.CreateClient();
    }

    public void Dispose()
    {
        app.Dispose();
        File.Delete(file);
    }

    private async Task<Todo> Add(string title) =>
        (await (await api.PostAsJsonAsync("/api/todo", new { title })).Content.ReadFromJsonAsync<Todo>())!;

    [Fact]
    public async Task A_new_todo_can_be_read_back_at_the_address_in_the_answer()
    {
        var answer = await api.PostAsJsonAsync("/api/todo", new { title = " Buy milk " });
        Assert.Equal(HttpStatusCode.Created, answer.StatusCode);
        var saved = await api.GetFromJsonAsync<Todo>(answer.Headers.Location);
        Assert.Equal("Buy milk", saved!.Title);
        Assert.False(saved.Completed);
    }

    [Fact]
    public async Task The_database_chooses_the_id_whatever_the_client_sends()
    {
        var first = await Add("One");
        var answer = await api.PostAsJsonAsync("/api/todo", new { id = first.Id, title = "Two" });
        Assert.Equal(HttpStatusCode.Created, answer.StatusCode);
        Assert.Equal(["One", "Two"], (await api.GetFromJsonAsync<List<Todo>>("/api/todo"))!.Select(t => t.Title));
    }

    [Fact]
    public async Task A_todo_can_be_changed_and_deleted()
    {
        var todo = await Add("Call home");
        var change = await api.PutAsJsonAsync($"/api/todo/{todo.Id}", new { title = "Call home today", completed = true });
        Assert.Equal(HttpStatusCode.NoContent, change.StatusCode);
        var changed = await api.GetFromJsonAsync<Todo>($"/api/todo/{todo.Id}");
        Assert.Equal(("Call home today", true), (changed!.Title, changed.Completed));
        Assert.Equal(HttpStatusCode.NoContent, (await api.DeleteAsync($"/api/todo/{todo.Id}")).StatusCode);
        Assert.Empty((await api.GetFromJsonAsync<List<Todo>>("/api/todo"))!);
    }

    [Fact]
    public async Task What_is_not_there_answers_404_every_time()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await api.GetAsync("/api/todo/99")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await api.PutAsJsonAsync("/api/todo/99", new { title = "x" })).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await api.DeleteAsync("/api/todo/99")).StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task A_todo_without_words_is_refused(string? title) =>
        Assert.Equal(HttpStatusCode.BadRequest, (await api.PostAsJsonAsync("/api/todo", new { title })).StatusCode);

    [Fact]
    public async Task Todos_survive_a_restart()
    {
        await Add("Still here");
        using var again = new WebApplicationFactory<Program>().WithWebHostBuilder(host =>
            host.UseSetting("ConnectionStrings:Todo", $"Data Source={file};Pooling=False"));
        Assert.Single((await again.CreateClient().GetFromJsonAsync<List<Todo>>("/api/todo"))!);
    }

    [Theory]
    [InlineData("http://localhost:8080", true)]
    [InlineData("https://example.com", false)]
    public async Task Only_the_page_may_call_from_a_browser(string origin, bool allowed)
    {
        using var ask = new HttpRequestMessage(HttpMethod.Get, "/api/todo");
        ask.Headers.Add("Origin", origin);
        var answer = await api.SendAsync(ask);
        Assert.Equal(allowed, answer.Headers.Contains("Access-Control-Allow-Origin"));
    }
}
