using Microsoft.EntityFrameworkCore;
using Todo_BE.Models;
using Todo_BE.Repositories;

var builder = WebApplication.CreateBuilder(args);

var page = builder.Configuration["Page"] ?? "http://localhost:8080";
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(page).AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddDbContext<TodoContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Todo")));
builder.Services.AddScoped<ITodoRepository, TodoRepository>();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<TodoContext>().Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.MapControllers();
app.Run();

public partial class Program;
