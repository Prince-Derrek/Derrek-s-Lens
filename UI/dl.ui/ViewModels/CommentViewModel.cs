using System.ComponentModel.DataAnnotations;

namespace dl.ui.ViewModels
{
    public class CommentViewModel
    {
        public int Id { get; set; }
        public int PostId { get; set; }
        [Required]
        public string AuthorName { get; set; } = string.Empty;
        [Required]
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
