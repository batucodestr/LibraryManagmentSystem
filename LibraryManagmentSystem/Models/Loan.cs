using System.ComponentModel.DataAnnotations;


namespace LibraryManagmentSystem.Models
{
    public class Loan
    {
        [Key]
        public int Id { get; set; }

        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;

        public DateTime LoanDate { get; set; } = DateTime.UtcNow;
        public DateTime DueDate { get; set; }          // son iade tarihi
        public DateTime? ReturnDate { get; set; }      // null = henüz iade edilmedi
    }
}
