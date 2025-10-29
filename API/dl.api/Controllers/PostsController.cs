using dl.api.DTOs.Comment;
using dl.api.DTOs.Post;
using dl.api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace dl.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostsController : ControllerBase
    {
        private readonly IBlogService _blogService;
        private readonly ICommentService _commentService;

        public PostsController(IBlogService blogService, ICommentService commentService)
        {
            _blogService = blogService;
            _commentService = commentService;
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<PostDto>))]
        public async Task<IActionResult> GetPosts()
        {
            var posts = await _blogService.GetAllPostsAsync();
            return Ok(posts);
        }

        [HttpGet("{slug}")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PostDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPostBySlug(string slug)
        {
            var post = await _blogService.GetPostBySlugAsync(slug);

            if (post == null)
            {
                return NotFound($"Post with slug '{slug}' not found.");
            }

            return Ok(post);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Author")]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(PostDto))]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreatePost([FromBody] PostCreateDto postDto)
        {
            var newPost = await _blogService.CreatePostAsync(postDto);

            return CreatedAtAction(nameof(GetPostBySlug), new { slug = newPost.Slug }, newPost);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Author")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(PostDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdatePost(int id, [FromBody] PostUpdateDto postDto)
        {
            var updatedPost = await _blogService.UpdatePostAsync(id, postDto);

            if (updatedPost == null)
            {
                return NotFound($"Post with ID {id} not found.");
            }

            return Ok(updatedPost);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Author")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeletePost(int id)
        {
            var success = await _blogService.DeletePostAsync(id);

            if (!success)
            {
                return NotFound($"Post with ID {id} not found.");
            }

            return NoContent();
        }

        [HttpGet("{postId}/comments")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<CommentDto>))]
        public async Task<IActionResult> GetCommentsForPost(int postId)
        {
            var comments = await _commentService.GetCommentsByPostIdAsync(postId);
            return Ok(comments);
        }

        [HttpPost("{postId}/comments")]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(CommentDto))]
        [ProducesResponseType(StatusCodes.Status404NotFound)] 
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> AddComment(int postId, [FromBody] CommentCreateDto commentDto)
        {
            try
            {
                var newComment = await _commentService.AddCommentAsync(postId, commentDto);

                return CreatedAtAction(nameof(GetCommentsForPost), new { postId = postId }, newComment);
            }
            catch (ArgumentException ex) when (ex.Message.Contains("not found"))
            {
                return NotFound(new { error = ex.Message });
            }
        }
    }
}
