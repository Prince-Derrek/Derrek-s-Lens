using dl.api.DTOs.Comment;
using dl.api.Models;
using dl.api.Services.Interfaces.Repository;

namespace dl.api.Services.Interfaces
{
    public interface ICommentService
    {
        Task<IEnumerable<CommentDto>> GetCommentsByPostIdAsync(int postId);
        Task<CommentDto> AddCommentAsync(int postId, CommentCreateDto dto);
        Task<bool> DeleteCommentAsync(int commentId);
    }
}
