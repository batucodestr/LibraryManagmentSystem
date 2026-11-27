using System.ComponentModel.DataAnnotations;

namespace LibraryManagmentSystem.Models
{
    public class Book
    {
        [Key] public int Id { get; set; }
        public required string Title { get; set; }
        public required string ISBN { get; set; }
        public int? PublishedYear { get; set; }
        public int Stock { get; set; }

        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;

        public ICollection<Category> Categories { get; set; } = new List<Category>();
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();



    }
}
