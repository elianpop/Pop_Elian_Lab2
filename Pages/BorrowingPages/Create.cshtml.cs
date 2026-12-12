using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Pop_ELian_Lab2.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Pop_ELian_Lab2.Pages.BorrowingPages;

public class CreateModel : PageModel
{
    private readonly Pop_ELian_Lab2Context _context;

    public CreateModel(Pop_ELian_Lab2Context context)
    {
        _context = context;
    }
    public IActionResult OnGet()
    {
        var bookList = _context.Book
            .Include(b => b.Author)
            .Select(x => new
            {
                x.Id,
                BookFullName = x.Title + " - " + x.Author.LastName + " " + x.Author.FirstName
            });

        ViewData["BookId"] = new SelectList(bookList, "Id", "BookFullName");
        ViewData["MemberId"] = new SelectList(_context.Member, "Id", "FullName");
        return Page();
    }

    [BindProperty]
    public Borrowing Borrowing { get; set; } = default!;

    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Borrowing.Add(Borrowing);
        await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
