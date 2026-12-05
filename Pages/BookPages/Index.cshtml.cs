using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Pop_ELian_Lab2.Models;

namespace Pop_ELian_Lab2.Pages.BookPages
{
    public class IndexModel : PageModel
    {
        private readonly Pop_ELian_Lab2Context _context;

        public IndexModel(Pop_ELian_Lab2Context context)
        {
            _context = context;
        }

        public IList<Book> Book { get; set; } = default!;
        public BookData BookD { get; set; }
        public int BookId { get; set; }
        public int CategoryId { get; set; }

        public async Task OnGetAsync(int? id, int? categoryId)
        {
            BookD = new BookData();
            BookD.Books = await _context.Book
                .Include(b => b.Author)
                .Include(b => b.Publisher)
                .Include(b => b.BookCategories).ThenInclude(b => b.Category)
                .AsNoTracking()
                .OrderBy(b => b.Title)
                .ToListAsync();

            if (id != null)
            {
                BookId = id.Value;
                Book book = BookD.Books.Where(i => i.Id == id.Value).Single();
                BookD.Categories = book.BookCategories.Select(s => s.Category);
            }
        }
    }
}