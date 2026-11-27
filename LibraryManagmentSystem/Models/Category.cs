using System.ComponentModel.DataAnnotations;

namespace LibraryManagmentSystem.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        public required string Name { get; set; }

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
