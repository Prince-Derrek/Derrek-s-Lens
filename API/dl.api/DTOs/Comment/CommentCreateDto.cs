using System.ComponentModel.DataAnnotations;

namespace dl.api.DTOs.Comment
{
    public class CommentCreateDto
    {
        [Required]
        [MaxLength(100)]
        public string AuthorName { get; set; }

        [Required]
        public string Content { get; set; }
    }
}
