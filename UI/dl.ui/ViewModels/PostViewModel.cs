namespace dl.ui.ViewModels
{
    public class PostViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string ContentSnippet { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public int CommentCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public IEnumerable<CommentViewModel>? Comments { get; set; }
    }
}
