using System.ComponentModel.DataAnnotations;
using LibraryManagmentSystem.Models;

namespace LibraryManagmentSystem.Models
{
    public class Member
    {
        [Key] public int Id { get; set; }
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public string? PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}
