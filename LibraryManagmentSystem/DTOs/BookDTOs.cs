using System.ComponentModel.DataAnnotations;


namespace LibraryManagmentSystem.DTOs
{
    public class BookDTOs
    {
        public class CreateBookRequest
        {
            [Required, StringLength(200, MinimumLength = 1)]
            public string Title { get; set; } = string.Empty;
            [Required, StringLength(13, MinimumLength = 10)] 
            public string ISBN { get; set; } = string.Empty;
            public int? PublishedYear { get; set; } = null;
            [Required, Range(0, int.MaxValue, ErrorMessage = "Stock must be a non-negative integer.")]
            public int? Stock { get; set; } = null;
            [Required]
            public int? AuthorId { get; set; } = null;
            [Required, MinLength(1, ErrorMessage = "En az bir kategori seçilmeli.")]
            public List<int> CategoryIds { get; set; } = new List<int>();
        }

        public class UpdateBookRequest
        {
            [Required, StringLength(200, MinimumLength = 1)]
            public string Title { get; set; } = string.Empty;
            [Required, StringLength(13, MinimumLength = 10)]
            public string ISBN { get; set; } = string.Empty;
            public int? PublishedYear { get; set; } = null;
            [Required, Range(0, int.MaxValue, ErrorMessage = "Stock must be a non-negative integer.")]
            public int? Stock { get; set; } = null;
            [Required]
            public int? AuthorId { get; set; } = null;
            [Required, MinLength(1, ErrorMessage = "En az bir kategori seçilmeli.")]
            public List<int> CategoryIds { get; set; } = new List<int>();
        }

        public record BookResponse(int Id, string Title, string Isbn, int PublishedYear, int Stock,
                           int AuthorId, string AuthorName, List<string> Categories);
    }
}
