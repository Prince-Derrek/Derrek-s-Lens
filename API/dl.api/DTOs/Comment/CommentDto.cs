namespace dl.api.DTOs.Comment
{
    public class CommentDto
    {
        public int Id { get; set; }
        public string AuthorName { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
