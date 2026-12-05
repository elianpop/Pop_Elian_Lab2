using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pop_ELian_Lab2.Models;

namespace Pop_ELian_Lab2.Pages.BookPages
{
    public class EditModel : BookCategoriesPageModel
    {
        private readonly Pop_ELian_Lab2Context _context;

        public EditModel(Pop_ELian_Lab2Context context)
        {
            _context = context;
        }

        [BindProperty]
        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            Book = await _context.Book
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories).ThenInclude(b => b.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (Book == null) return NotFound();

            PopulateAssignedCategoryData(_context, Book);
            ViewData["AuthorId"] = new SelectList(_context.Author, "Id", "FullName");
            ViewData["PublisherId"] = new SelectList(_context.Publisher, "Id", "PublisherName");
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id, string[] selectedCategories)
        {
            if (id == null) return NotFound();

            var bookToUpdate = await _context.Book
                .Include(i => i.Author)
                .Include(i => i.Publisher)
                .Include(i => i.BookCategories).ThenInclude(i => i.Category)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (bookToUpdate == null) return NotFound();

            if (await TryUpdateModelAsync<Book>(
                bookToUpdate, "Book",
                i => i.Title, i => i.AuthorId,
                i => i.Price, i => i.PublishingDate, i => i.PublisherId))
            {
                UpdateBookCategories(_context, selectedCategories, bookToUpdate);
                await _context.SaveChangesAsync();
                return RedirectToPage("./Index");
            }

            UpdateBookCategories(_context, selectedCategories, bookToUpdate);
            PopulateAssignedCategoryData(_context, bookToUpdate);
            ViewData["AuthorId"] = new SelectList(_context.Author, "Id", "FullName");
            ViewData["PublisherId"] = new SelectList(_context.Publisher, "Id", "PublisherName");
            return Page();
        }
    }
}