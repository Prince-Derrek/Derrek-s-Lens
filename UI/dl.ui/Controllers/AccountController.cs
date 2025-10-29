using dl.ui.Services.Interface;
using dl.ui.ViewModels;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace dl.ui.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(IAuthService authService, ILogger<AccountController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Login()
        {
            // If the user is already authenticated, redirect them away from the login page.
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 1. Authenticate against the backend API
            var loginResponse = await _authService.LoginAsync(model);

            if (loginResponse == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt. Check email and password.");
                _logger.LogWarning("Login failed for email: {Email}", model.Email);
                return View(model);
            }

            // 2. SUCCESS: Create Claims Identity
            // We use the JWT data (Email, Role, and Token) to build the cookie.
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, loginResponse.Email),
                new Claim(ClaimTypes.Role, loginResponse.Role),
                // IMPORTANT: Storing the JWT token is vital for API calls that require authorization
                new Claim("AccessToken", loginResponse.Token)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            // 3. Store the identity in an HttpOnly, secure cookie
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                new AuthenticationProperties
                {
                    IsPersistent = true, // Remember me functionality
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(1)
                });

            _logger.LogInformation("User {Email} logged in successfully with role {Role}.", loginResponse.Email, loginResponse.Role);

            // Redirect to the Admin dashboard upon successful login
            return RedirectToAction("Dashboard", "Account");
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            _logger.LogInformation("User logged out.");
            return RedirectToAction("Index", "Home");
        }

        // Dummy Admin Dashboard for Phase 2 readiness
        [HttpGet]
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin,Author")]
        public IActionResult Dashboard()
        {
            // In Phase 2, this is where we'd implement API calls to manage content.
            return View();
        }
    }
}
