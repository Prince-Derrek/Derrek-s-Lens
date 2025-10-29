using System.ComponentModel.DataAnnotations;

namespace dl.api.Models
{
    public class Comment
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string AuthorName { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public int PostId { get; set; }

        public Post Post { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
