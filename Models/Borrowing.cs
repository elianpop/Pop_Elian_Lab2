using System.ComponentModel.DataAnnotations;

namespace Pop_ELian_Lab2.Models
{
    public class Borrowing
    {
        public int Id { get; set; }

        public int? MemberId { get; set; }
        public Member? Member { get; set; }

        public int? BookId { get; set; }
        public Book? Book { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Return Date")]
        public DateTime ReturnDate { get; set; }
    }
}