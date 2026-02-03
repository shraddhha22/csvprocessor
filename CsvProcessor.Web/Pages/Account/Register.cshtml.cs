using System;
using System.Threading.Tasks;
using CsvProcessor.Application.DTOs;
using CsvProcessor.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CsvProcessor.Web.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly IAuthService _authService;

        public RegisterModel(IAuthService authService)
        {
            _authService = authService;
        }

        [BindProperty]
        public string FirstName { get; set; } = string.Empty;

        [BindProperty]
        public string LastName { get; set; } = string.Empty;

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public string ConfirmPassword { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName) ||
                string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                Message = "Please fill in all required fields";
                return Page();
            }

            // Validate password match
            if (Password != ConfirmPassword)
            {
                Message = "Passwords do not match";
                return Page();
            }

            // Validate password length
            if (Password.Length < 6)
            {
                Message = "Password must be at least 6 characters long";
                return Page();
            }

            // Register user
            var dto = new UserRegistrationDto
            {
                FirstName = FirstName,
                LastName = LastName,
                Email = Email,
                Password = Password
            };

            var result = await _authService.RegisterAsync(dto);

            if (!result.Success)
            {
                Message = result.Message ?? "Registration failed";
                return Page();
            }

            // Store JWT token in cookie
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = DateTimeOffset.UtcNow.AddHours(24)
            };

            Response.Cookies.Append("jwt", result.Token, cookieOptions);

            // Redirect to Dashboard
            return RedirectToPage("/Dashboard/Index");
        }
    }
}
