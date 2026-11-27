using System.ComponentModel.DataAnnotations;

namespace LibraryManagmentSystem.DTOs
{
    public class CategoryDTOs
    {
        public class CategoryRequest
        {
            [Required, StringLength(100, MinimumLength = 1)]
            public string Name { get; set; } = string.Empty;
        }

        public record CategoryResponse(int Id, string Name, int BookCount);
    }
}
