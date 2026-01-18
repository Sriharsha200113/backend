using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models;

public enum Priority
{
    Low,
    Medium,
    High,
    Urgent
}

public class Todo
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool Completed { get; set; }

    public Priority Priority { get; set; } = Priority.Medium;

    public string? Category { get; set; }

    public DateTime? DueDate { get; set; }

    public int Position { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class Category
{
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [StringLength(7)]
    public string Color { get; set; } = "#6366f1";
}
