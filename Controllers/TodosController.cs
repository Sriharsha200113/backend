using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Controllers;

[ApiController]
[Route("api")]
public class TodosController : ControllerBase
{
    private readonly TodoDbContext _context;

    public TodosController(TodoDbContext context)
    {
        _context = context;
    }

    private static TodoResponseDto MapToDto(Todo todo) => new()
    {
        Id = todo.Id,
        Title = todo.Title,
        Description = todo.Description,
        Completed = todo.Completed,
        Priority = todo.Priority.ToString().ToLower(),
        Category = todo.Category,
        DueDate = todo.DueDate?.ToString("yyyy-MM-dd"),
        Position = todo.Position,
        CreatedAt = todo.CreatedAt.ToString("o"),
        UpdatedAt = todo.UpdatedAt.ToString("o")
    };

    [HttpGet("todos")]
    public async Task<ActionResult<List<TodoResponseDto>>> GetTodos(
        [FromQuery] bool? completed,
        [FromQuery] string? priority,
        [FromQuery] string? category,
        [FromQuery] string? search)
    {
        var query = _context.Todos.AsQueryable();

        if (completed.HasValue)
            query = query.Where(t => t.Completed == completed.Value);

        if (!string.IsNullOrEmpty(priority) && Enum.TryParse<Priority>(priority, true, out var p))
            query = query.Where(t => t.Priority == p);

        if (!string.IsNullOrEmpty(category))
            query = query.Where(t => t.Category == category);

        if (!string.IsNullOrEmpty(search))
            query = query.Where(t => t.Title.Contains(search) || (t.Description != null && t.Description.Contains(search)));

        var todos = await query
            .OrderBy(t => t.Position)
            .ThenByDescending(t => t.CreatedAt)
            .ToListAsync();

        return todos.Select(MapToDto).ToList();
    }

    [HttpPost("todos")]
    public async Task<ActionResult<TodoResponseDto>> CreateTodo(CreateTodoDto dto)
    {
        var maxPosition = await _context.Todos.MaxAsync(t => (int?)t.Position) ?? -1;

        var todo = new Todo
        {
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            Category = dto.Category,
            DueDate = dto.DueDate,
            Position = maxPosition + 1
        };

        _context.Todos.Add(todo);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTodos), new { id = todo.Id }, MapToDto(todo));
    }

    [HttpPut("todos/{id}")]
    public async Task<ActionResult<TodoResponseDto>> UpdateTodo(int id, UpdateTodoDto dto)
    {
        var todo = await _context.Todos.FindAsync(id);
        if (todo == null)
            return NotFound(new { error = "Todo not found" });

        if (dto.Title != null) todo.Title = dto.Title;
        if (dto.Description != null) todo.Description = dto.Description;
        if (dto.Completed.HasValue) todo.Completed = dto.Completed.Value;
        if (dto.Priority.HasValue) todo.Priority = dto.Priority.Value;
        if (dto.Category != null) todo.Category = dto.Category;
        if (dto.DueDate.HasValue) todo.DueDate = dto.DueDate;
        if (dto.Position.HasValue) todo.Position = dto.Position.Value;

        todo.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return MapToDto(todo);
    }

    [HttpDelete("todos/{id}")]
    public async Task<IActionResult> DeleteTodo(int id)
    {
        var todo = await _context.Todos.FindAsync(id);
        if (todo == null)
            return NotFound(new { error = "Todo not found" });

        _context.Todos.Remove(todo);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPut("todos/reorder")]
    public async Task<IActionResult> ReorderTodos(ReorderDto dto)
    {
        foreach (var item in dto.Items)
        {
            var todo = await _context.Todos.FindAsync(item.Id);
            if (todo != null)
            {
                todo.Position = item.Position;
            }
        }

        await _context.SaveChangesAsync();
        return Ok(new { success = true });
    }

    [HttpGet("categories")]
    public async Task<ActionResult<List<Category>>> GetCategories()
    {
        return await _context.Categories.OrderBy(c => c.Name).ToListAsync();
    }

    [HttpPost("categories")]
    public async Task<ActionResult<Category>> CreateCategory(CreateCategoryDto dto)
    {
        if (await _context.Categories.AnyAsync(c => c.Name == dto.Name))
            return Conflict(new { error = "Category already exists" });

        var category = new Category
        {
            Name = dto.Name,
            Color = dto.Color
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCategories), new { id = category.Id }, category);
    }

    [HttpDelete("categories/{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
            return NotFound(new { error = "Category not found" });

        // Remove category from todos
        var todosWithCategory = await _context.Todos.Where(t => t.Category == category.Name).ToListAsync();
        foreach (var todo in todosWithCategory)
        {
            todo.Category = null;
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("stats")]
    public async Task<ActionResult<StatsDto>> GetStats()
    {
        var todos = await _context.Todos.ToListAsync();
        var total = todos.Count;
        var completed = todos.Count(t => t.Completed);
        var overdue = todos.Count(t => !t.Completed && t.DueDate.HasValue && t.DueDate.Value.Date < DateTime.UtcNow.Date);

        var byPriority = todos
            .GroupBy(t => t.Priority)
            .Select(g => new PriorityCount { Priority = g.Key.ToString().ToLower(), Count = g.Count() })
            .ToList();

        var byCategory = todos
            .GroupBy(t => t.Category ?? "Uncategorized")
            .Select(g => new CategoryCount { Category = g.Key, Count = g.Count() })
            .ToList();

        var sevenDaysAgo = DateTime.UtcNow.AddDays(-7);
        var completionByDay = todos
            .Where(t => t.Completed && t.UpdatedAt >= sevenDaysAgo)
            .GroupBy(t => t.UpdatedAt.Date)
            .Select(g => new DayCount { Date = g.Key.ToString("yyyy-MM-dd"), Count = g.Count() })
            .OrderBy(d => d.Date)
            .ToList();

        return new StatsDto
        {
            Total = total,
            Completed = completed,
            Pending = total - completed,
            Overdue = overdue,
            CompletionRate = total > 0 ? (int)Math.Round((double)completed / total * 100) : 0,
            ByPriority = byPriority,
            ByCategory = byCategory,
            CompletionByDay = completionByDay
        };
    }

    [HttpGet("export")]
    public async Task<IActionResult> Export([FromQuery] string format = "json")
    {
        var todos = await _context.Todos.OrderBy(t => t.Position).ToListAsync();
        var categories = await _context.Categories.ToListAsync();

        if (format == "csv")
        {
            var csv = "id,title,description,completed,priority,category,due_date,created_at\n";
            csv += string.Join("\n", todos.Select(t =>
                $"{t.Id},\"{t.Title.Replace("\"", "\"\"")}\",\"{t.Description?.Replace("\"", "\"\"") ?? ""}\",{t.Completed},{t.Priority.ToString().ToLower()},{t.Category ?? ""},{t.DueDate?.ToString("yyyy-MM-dd") ?? ""},{t.CreatedAt:o}"));

            return File(System.Text.Encoding.UTF8.GetBytes(csv), "text/csv", "todos.csv");
        }

        return Ok(new ExportDto
        {
            Todos = todos.Select(MapToDto).ToList(),
            Categories = categories
        });
    }

    [HttpPost("import")]
    public async Task<ActionResult<ImportResultDto>> Import(ImportDto dto)
    {
        var imported = 0;

        if (dto.Categories != null)
        {
            foreach (var cat in dto.Categories)
            {
                if (!await _context.Categories.AnyAsync(c => c.Name == cat.Name))
                {
                    _context.Categories.Add(new Category { Name = cat.Name, Color = cat.Color });
                }
            }
        }

        if (dto.Todos != null)
        {
            var maxPosition = await _context.Todos.MaxAsync(t => (int?)t.Position) ?? -1;

            foreach (var todoDto in dto.Todos)
            {
                var todo = new Todo
                {
                    Title = todoDto.Title,
                    Description = todoDto.Description,
                    Priority = todoDto.Priority,
                    Category = todoDto.Category,
                    DueDate = todoDto.DueDate,
                    Position = ++maxPosition
                };
                _context.Todos.Add(todo);
                imported++;
            }
        }

        await _context.SaveChangesAsync();

        return new ImportResultDto { Success = true, Imported = imported };
    }
}
