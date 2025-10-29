using dl.ui.Services.Interface;
using dl.ui.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace dl.ui.Controllers
{
    [Authorize(Roles = "Admin,Author")]
    [Route("Admin")] 
    public class AdminController : Controller
    {
        private readonly IApiService _apiService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(IApiService apiService, ILogger<AdminController> logger)
        {
            _apiService = apiService;
            _logger = logger;
        }

        public IActionResult Dashboard()
        {
            return View();
        }

        [HttpGet("CreatePost")]
        public async Task<IActionResult> CreatePost()
        {
            var categories = await _apiService.GetAsync<IEnumerable<CategoryViewModel>>("categories", HttpContext);
            ViewBag.Categories = new SelectList(categories, "Id", "Name");

            return View(new PostViewModel());
        }

        [HttpPost("CreatePost")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePost(PostViewModel post)
        {
            if (!ModelState.IsValid)
            {
                var categories = await _apiService.GetAsync<IEnumerable<CategoryViewModel>>("categories", HttpContext);
                ViewBag.Categories = new SelectList(categories, "Id", "Name");
                return View(post);
            }

            try
            {
                var newPost = await _apiService.PostAsync<PostViewModel, PostViewModel>(
                    "posts",
                    post,
                    HttpContext);

                if (newPost != null)
                {
                    TempData["SuccessMessage"] = "Post created successfully!";
                    return RedirectToAction(nameof(Dashboard));
                }

                TempData["ErrorMessage"] = "Failed to create post.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create post for user {User}", User.Identity.Name);
                TempData["ErrorMessage"] = $"API Error: {ex.Message}";
            }

            return View(post);
        }

        [Authorize(Roles = "Admin,Author")] 
        [HttpGet("Categories")]
        public async Task<IActionResult> ManageCategories()
        {
            var categories = await _apiService.GetAsync<IEnumerable<CategoryViewModel>>("categories", HttpContext);

            return View(categories ?? Enumerable.Empty<CategoryViewModel>());
        }

        [Authorize(Roles = "Admin,Author")]
        [HttpPost("CreateCategory")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(CategoryViewModel category)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Category creation failed: Please check the form input.";
                return RedirectToAction(nameof(ManageCategories));
            }

            try
            {
                var newCategory = await _apiService.PostAsync<CategoryViewModel, CategoryViewModel>(
                    "categories",
                    category,
                    HttpContext);

                if (newCategory != null && newCategory.Id > 0)
                {
                    TempData["SuccessMessage"] = $"Category '{newCategory.Name}' created successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to create category. A category with this name might already exist.";
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "API Error creating category for user {User}", User.Identity.Name);
                
                TempData["ErrorMessage"] = $"API Error: {ex.Message}";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error during category creation.");
                TempData["ErrorMessage"] = "An unexpected error occurred while creating the category.";
            }

            return RedirectToAction(nameof(ManageCategories));
        }
    }
}
