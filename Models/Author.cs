using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pop_ELian_Lab2.Models
{
    public class Author
    {
        public int Id { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [NotMapped]
        [ScaffoldColumn(false)]
        [Display(Name = "Author")]
        public string FullName => FirstName + " " + LastName;

        [ScaffoldColumn(false)]
        public ICollection<Book>? Books { get; set; }
    }
}