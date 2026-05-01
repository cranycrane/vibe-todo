using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VibeToDo.Data;
using VibeToDo.Models;

namespace VibeToDo.Pages.Todos;

public class DeleteModel : PageModel
{
    private readonly AppDbContext _context;

    public DeleteModel(AppDbContext context)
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

        var todoItem = await _context.TodoItems
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id.Value);

        if (todoItem is null)
        {
            return NotFound();
        }

        TodoItem = todoItem;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var todoItem = await _context.TodoItems.FindAsync(id.Value);
        if (todoItem is not null)
        {
            _context.TodoItems.Remove(todoItem);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("/Index");
    }
}
