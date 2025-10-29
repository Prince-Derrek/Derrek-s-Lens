using AutoMapper;
using dl.api.DTOs.Comment;
using dl.api.Models;
using dl.api.Services.Interfaces;
using dl.api.Services.Interfaces.Repository;

namespace dl.api.Services.Implementation
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IAIModerationService _moderationService; // Hook for Phase 4
        private readonly IMapper _mapper;

        public CommentService(ICommentRepository commentRepository,
                              IAIModerationService moderationService,
                              IMapper mapper)
        {
            _commentRepository = commentRepository;
            _moderationService = moderationService;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CommentDto>> GetCommentsByPostIdAsync(int postId)
        {
            var comments = await GetCommentsByPostIdAsync(postId);
            return _mapper.Map<IEnumerable<CommentDto>>(comments);
        }

        public async Task<CommentDto> AddCommentAsync(int postId, CommentCreateDto dto)
        {
            // Phase 4: Security Gate - Moderate comment before saving
            if (!await _moderationService.IsContentSafeAsync(dto.Content))
            {
                // Return null or throw a specific exception to indicate moderation failure
                throw new Exception("Comment content failed moderation check.");
            }

            var comment = _mapper.Map<Comment>(dto);
            comment.PostId = postId;
            comment.CreatedAt = DateTime.UtcNow;

            await _commentRepository.AddAsync(comment);
            await _commentRepository.SaveChangesAsync();

            return _mapper.Map<CommentDto>(comment);
        }

        public async Task<bool> DeleteCommentAsync(int commentId)
        {
            var comment = await _commentRepository.GetByIdAsync(commentId);
            if (comment == null) return false;

            _commentRepository.Delete(comment);
            await _commentRepository.SaveChangesAsync();
            return true;
        }
    }
}
