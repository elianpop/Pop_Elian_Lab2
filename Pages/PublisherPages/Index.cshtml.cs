using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Pop_ELian_Lab2.Models;
using Pop_ELian_Lab2.Models.ViewModels;

namespace Pop_ELian_Lab2.Pages.PublisherPages
{
    public class IndexModel : PageModel
    {
        private readonly Pop_ELian_Lab2Context _context;

        public IndexModel(Pop_ELian_Lab2Context context)
        {
            _context = context;
        }

        public IList<Publisher> Publisher { get; set; } = default!;
        public PublisherIndexData PublisherData { get; set; }
        public int PublisherId { get; set; }
        public int BookId { get; set; }

        public async Task OnGetAsync(int? id, int? bookId)
        {
            PublisherData = new PublisherIndexData();
            PublisherData.Publishers = await _context.Publisher
                .Include(i => i.Books)
                    .ThenInclude(c => c.Author)
                .OrderBy(i => i.PublisherName)
                .ToListAsync();

            if (id != null)
            {
                PublisherId = id.Value;
                Publisher publisher = PublisherData.Publishers
                    .Where(i => i.Id == id.Value).Single();
                PublisherData.Books = publisher.Books;
            }
        }
    }
}