using System.ComponentModel.DataAnnotations;

namespace VibeToDo.Models;

public class TodoItem
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    public TodoStatus Status { get; set; } = TodoStatus.Backlog;

    public TodoPriority Priority { get; set; } = TodoPriority.Medium;

    [StringLength(250)]
    public string? Tags { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    [DataType(DataType.Date)]
    public DateTime? DueDate { get; set; }
}
