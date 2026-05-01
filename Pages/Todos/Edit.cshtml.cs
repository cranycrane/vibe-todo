using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VibeToDo.Data;
using VibeToDo.Models;

namespace VibeToDo.Pages.Todos;

public class EditModel : PageModel
{
    private readonly AppDbContext _context;

    public EditModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public TodoItem TodoItem { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var todoItem = await _context.TodoItems.FindAsync(id.Value);
        if (todoItem is null)
        {
            return NotFound();
        }

        TodoItem = todoItem;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var todoItem = await _context.TodoItems.FindAsync(TodoItem.Id);
        if (todoItem is null)
        {
            return NotFound();
        }

        todoItem.Title = TodoItem.Title;
        todoItem.Description = TodoItem.Description;
        todoItem.Status = TodoItem.Status;
        todoItem.Priority = TodoItem.Priority;
        todoItem.Tags = TodoItem.Tags;
        todoItem.DueDate = TodoItem.DueDate;

        await _context.SaveChangesAsync();

        return RedirectToPage("/Todos/Details", new { id = todoItem.Id });
    }
}
