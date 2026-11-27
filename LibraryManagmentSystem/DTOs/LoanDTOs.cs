using System.ComponentModel.DataAnnotations;

namespace LibraryManagmentSystem.DTOs
{
    public class LoanDTOs
    {
        public class CreateLoanRequest
        {
            [Required]
            public int? BookId { get; set; }
            [Required]
            public int MemberId { get; set; }  
        }

        public record LoanResponse
        {
            public int Id { get; set; }
            public int BookId { get; set; }
            public string BookTitle { get; set; } = string.Empty;
            public int MemberId { get; set; }
            public string MemberName { get; set; } = string.Empty;
            public DateTime LoanDate { get; set; }
            public DateTime DueDate { get; set; }
            public DateTime? ReturnDate { get; set; }
            public bool IsOverdue => ReturnDate == null && DueDate < DateTime.UtcNow;
        }
    }
}
