using dl.ui.Services.Interface;
using dl.ui.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace dl.ui.Controllers
{
    public class HomeController : Controller
    {
        private readonly IApiService _apiService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IApiService apiService, ILogger<HomeController> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var httpContext = HttpContext;

            try
            {
                var posts = await _apiService.GetAsync<IEnumerable<PostViewModel>>("posts", httpContext);

                return View(posts ?? Enumerable.Empty<PostViewModel>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load index page posts from API.");
                TempData["ErrorMessage"] = "Could not load blog posts. The API might be offline.";
                return View(Enumerable.Empty<PostViewModel>());
            }
        }

        public async Task<IActionResult> PostDetail(string slug)
        {
            if (string.IsNullOrEmpty(slug))
            {
                return NotFound();
            }

            var httpContext = HttpContext;

            try
            {
                var post = await _apiService.GetAsync<PostViewModel>($"posts/{slug}", httpContext);

                if (post == null)
                {
                    return NotFound();
                }

                ViewBag.NewComment = new CommentViewModel { PostId = post.Id };

                return View(post);
            }
            catch (HttpRequestException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load post detail for slug: {Slug}", slug);
                TempData["ErrorMessage"] = "An error occurred while loading the article.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken] 
        public async Task<IActionResult> AddComment(CommentViewModel comment)
        {
            
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Comment submission failed: Please ensure all fields are filled out.";
                _logger.LogWarning("Invalid ModelState for comment submission.");
                return RedirectToAction(nameof(Index));
            }

            var httpContext = HttpContext;
            PostViewModel post = null; 

            try
            {
                string endpoint = $"posts/{comment.PostId}/comments";

                var newComment = await _apiService.PostAsync<CommentViewModel, CommentViewModel>(
                    endpoint,
                    comment,
                    httpContext);

                if (newComment == null)
                {
                    TempData["ErrorMessage"] = "Failed to submit comment. The content may have failed moderation.";
                }
                else
                {
                    TempData["SuccessMessage"] = "Comment submitted successfully!";
                }

                post = await _apiService.GetAsync<PostViewModel>($"posts/{comment.PostId}/comments", httpContext);

                if (post != null)
                {
                    
                    return RedirectToAction(nameof(PostDetail), new { slug = post.Slug });
                }

                
                return RedirectToAction(nameof(Index));

            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "API Error submitting comment for post ID: {PostId}", comment.PostId);

                if (post != null)
                {
                    TempData["ErrorMessage"] = $"API Error: {ex.Message}";
                    return RedirectToAction(nameof(PostDetail), new { slug = post.Slug });
                }

                TempData["ErrorMessage"] = "An unexpected error occurred while submitting your comment.";
                return RedirectToAction(nameof(Index));
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        /*[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            // Note: ErrorViewModel must be defined in your MVC project
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }*/
    }
}
