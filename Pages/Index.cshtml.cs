using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VibeToDo.Data;
using VibeToDo.Models;

namespace VibeToDo.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public IList<TodoItem> TodoItems { get; private set; } = [];

    public int TotalTasks { get; private set; }

    public int BacklogCount { get; private set; }

    public int InProgressCount { get; private set; }

    public int DoneCount { get; private set; }

    public int FilteredCount { get; private set; }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public TodoStatus? Status { get; set; }

    [BindProperty(SupportsGet = true)]
    public TodoPriority? Priority { get; set; }

    public async Task OnGetAsync()
    {
        var allTasks = _context.TodoItems.AsNoTracking();

        TotalTasks = await allTasks.CountAsync();
        BacklogCount = await allTasks.CountAsync(todo => todo.Status == TodoStatus.Backlog);
        InProgressCount = await allTasks.CountAsync(todo => todo.Status == TodoStatus.InProgress);
        DoneCount = await allTasks.CountAsync(todo => todo.Status == TodoStatus.Done);

        var query = allTasks;

        if (Status is not null)
        {
            query = query.Where(todo => todo.Status == Status);
        }

        if (Priority is not null)
        {
            query = query.Where(todo => todo.Priority == Priority);
        }

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim();
            query = query.Where(todo =>
                todo.Title.Contains(term) ||
                (todo.Description != null && todo.Description.Contains(term)) ||
                (todo.Tags != null && todo.Tags.Contains(term)));
        }

        FilteredCount = await query.CountAsync();

        TodoItems = await query
            .OrderBy(todo => todo.Status == TodoStatus.Done)
            .ThenByDescending(todo => todo.Priority)
            .ThenBy(todo => todo.DueDate ?? DateTime.MaxValue)
            .ThenByDescending(todo => todo.CreatedAt)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostMarkDoneAsync(
        int id,
        string? search,
        TodoStatus? status,
        TodoPriority? priority)
    {
        var todoItem = await _context.TodoItems.FindAsync(id);
        if (todoItem is null)
        {
            return NotFound();
        }

        todoItem.Status = TodoStatus.Done;
        await _context.SaveChangesAsync();

        return RedirectToPage(new
        {
            Search = search,
            Status = status,
            Priority = priority
        });
    }
}
