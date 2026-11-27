using System.ComponentModel.DataAnnotations;

namespace LibraryManagmentSystem.DTOs
{
    public class AuthorDTOs
    {
        public class CreateAuthorRequest
        {
            [Required, StringLength(100, MinimumLength = 2)]
            public string FullName { get; set; } = string.Empty;

            [MaxLength(1000, ErrorMessage = "Biography cannot exceed 1000 characters.")]
            public string? Biography { get; set; }

            [Range(1000, 2100, ErrorMessage = "Birth year must be between 1000 and 2100.")]
            public int? BirthYear { get; set; }
        }

        public class UpdateAuthorRequest
        {
            [Required, StringLength(100, MinimumLength = 2)]
            public string FullName { get; set; } = string.Empty;

            [MaxLength(1000, ErrorMessage = "Biography cannot exceed 1000 characters.")]
            public string? Biography { get; set; }

            [Range(1000, 2100, ErrorMessage = "Birth year must be between 1000 and 2100.")]
            public int? BirthYear { get; set; }
        }

        public record AuthorResponse(int Id, string FullName, string? Biography, int? BirthYear, int BookCount);
    }
}
