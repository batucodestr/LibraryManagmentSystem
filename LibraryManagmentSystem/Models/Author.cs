using System.ComponentModel.DataAnnotations;

namespace LibraryManagmentSystem.Models
{
    public class Author
    {
        [Key] public int Id { get; set; }
        public required string FullName { get; set; }
        public string? Biography { get; set; }
        public int? BirthYear { get; set; }

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
