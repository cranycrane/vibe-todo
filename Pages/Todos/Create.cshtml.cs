using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VibeToDo.Data;
using VibeToDo.Models;

namespace VibeToDo.Pages.Todos;

public class CreateModel : PageModel
{
    private readonly AppDbContext _context;

    public CreateModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public TodoItem TodoItem { get; set; } = new()
    {
        Status = TodoStatus.Backlog,
        Priority = TodoPriority.Medium
    };

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.TodoItems.Add(TodoItem);
        await _context.SaveChangesAsync();

        return RedirectToPage("/Index");
    }
}
