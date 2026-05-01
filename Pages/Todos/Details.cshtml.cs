using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VibeToDo.Data;
using VibeToDo.Models;

namespace VibeToDo.Pages.Todos;

public class DetailsModel : PageModel
{
    private readonly AppDbContext _context;

    public DetailsModel(AppDbContext context)
    {
        _context = context;
    }

    public TodoItem TodoItem { get; private set; } = new();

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
}
