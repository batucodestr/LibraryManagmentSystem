using System.ComponentModel.DataAnnotations;

namespace LibraryManagmentSystem.DTOs
{
    public class MemberDTOs
    {
        public class CreateMemberRequest
        {
            [Required, StringLength(100, MinimumLength = 1)]
            public string FullName { get; set; } = string.Empty;
            [Required, EmailAddress]
            public string Email { get; set; } = string.Empty;
            [StringLength(15, MinimumLength = 7), Phone]
            public string? PhoneNumber { get; set; } = string.Empty;
        }
        public class UpdateMemberRequest
        {
            [Required, StringLength(100, MinimumLength = 1)]
            public string FullName { get; set; } = string.Empty;
            [Required, EmailAddress]
            public string Email { get; set; } = string.Empty;
            [StringLength(15, MinimumLength = 7), Phone]
            public string? PhoneNumber { get; set; } = string.Empty;
        }

        public record MemberResponse(int Id, string FullName, string Email, string? PhoneNumber, DateTime CreatedAt, int ActiveLoanCount);
    }
}
