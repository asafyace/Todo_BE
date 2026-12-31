using System.ComponentModel.DataAnnotations;

namespace Todo_BE.Models;

public class Todo
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Title { get; set; } = "";

    public bool Completed { get; set; }
}
