using System.ComponentModel.DataAnnotations;

namespace dl.api.DTOs.Post
{
    public class PostCreateDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        [Required]
        public int CategoryId { get; set; }
    }
}
