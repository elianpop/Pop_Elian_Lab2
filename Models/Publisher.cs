using System.ComponentModel.DataAnnotations;

namespace Pop_ELian_Lab2.Models
{
    public class Publisher
    {
        public int Id { get; set; }

        [Display(Name = "Publisher Name")]
        public string PublisherName { get; set; }

        [ScaffoldColumn(false)]
        public ICollection<Book>? Books { get; set; }
    }
}