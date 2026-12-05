using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pop_ELian_Lab2.Models;

namespace Pop_ELian_Lab2.Pages.BookPages;

public class CreateModel : PageModel
{
    private readonly Pop_ELian_Lab2Context _context;

    public CreateModel(Pop_ELian_Lab2Context context)
    {
        _context = context;
    }

    public IActionResult OnGet()
    {
        ViewData["PublisherId"] = new SelectList(_context.Publisher, "Id", "PublisherName");
        ViewData["AuthorId"] = new SelectList(_context.Author, "Id", "FullName");
        return Page();
    }

    [BindProperty]
    public Book Book { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Book.Add(Book);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
