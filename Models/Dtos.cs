using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TodoApi.Models;

public class CreateTodoDto
{
    [Required]
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
    public string? Category { get; set; }

    [JsonPropertyName("due_date")]
    public DateTime? DueDate { get; set; }
}

public class UpdateTodoDto
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public bool? Completed { get; set; }
    public Priority? Priority { get; set; }
    public string? Category { get; set; }

    [JsonPropertyName("due_date")]
    public DateTime? DueDate { get; set; }
    public int? Position { get; set; }
}

public class TodoResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool Completed { get; set; }
    public string Priority { get; set; } = "medium";
    public string? Category { get; set; }

    [JsonPropertyName("due_date")]
    public string? DueDate { get; set; }
    public int Position { get; set; }

    [JsonPropertyName("created_at")]
    public string CreatedAt { get; set; } = string.Empty;

    [JsonPropertyName("updated_at")]
    public string UpdatedAt { get; set; } = string.Empty;
}

public class CreateCategoryDto
{
    [Required]
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = "#6366f1";
}

public class ReorderItemDto
{
    public int Id { get; set; }
    public int Position { get; set; }
}

public class ReorderDto
{
    public List<ReorderItemDto> Items { get; set; } = new();
}

public class StatsDto
{
    public int Total { get; set; }
    public int Completed { get; set; }
    public int Pending { get; set; }
    public int Overdue { get; set; }
    public int CompletionRate { get; set; }
    public List<PriorityCount> ByPriority { get; set; } = new();
    public List<CategoryCount> ByCategory { get; set; } = new();
    public List<DayCount> CompletionByDay { get; set; } = new();
}

public class PriorityCount
{
    public string Priority { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class CategoryCount
{
    public string Category { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class DayCount
{
    public string Date { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class ExportDto
{
    public List<TodoResponseDto> Todos { get; set; } = new();
    public List<Category> Categories { get; set; } = new();
    public string ExportedAt { get; set; } = DateTime.UtcNow.ToString("o");
}

public class ImportDto
{
    public List<CreateTodoDto>? Todos { get; set; }
    public List<CreateCategoryDto>? Categories { get; set; }
}

public class ImportResultDto
{
    public bool Success { get; set; }
    public int Imported { get; set; }
}
