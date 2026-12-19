using Application.Security.Dtos;
using Application.Security.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using System.Text;

namespace KaraRestaurant.Areas.Identity.Pages
{
	public class LoginModel : PageModel
	{
		private readonly IUserService _userService;

		public LoginModel(IUserService userService)
		{
			_userService = userService ?? throw new ArgumentNullException(nameof(userService));
		}

		[BindProperty]
		public InputModel Input { get; set; } = new InputModel();

		public string ReturnUrl { get; set; } = "/";

		public void OnGet(string? returnUrl = null)
		{
			Console.WriteLine("[DEBUG] OnGet LoginModel LOADED");
			ReturnUrl = returnUrl ?? Url.Content("~/");
		}

		public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
		{
			Console.WriteLine("[DEBUG] OnPostAsync hit");
			ReturnUrl = returnUrl ?? Url.Content("~/");

			if (!ModelState.IsValid)
				return Page();

			var loginRequest = new LoginRequestDto
			{
				Username = Input.UserName?.Trim(),
				Password = Input.Password?.Trim(),
				RememberMe = Input.RememberMe
			};

			var user = await _userService.ValidateCredentialsAsync(loginRequest);

			if (user == null)
			{
				ModelState.AddModelError(string.Empty, "نام کاربری یا رمز عبور اشتباه است.");
				return Page();
			}

			await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

			var displayName = !string.IsNullOrWhiteSpace(user.DisplayName)
				? user.DisplayName
				: (!string.IsNullOrWhiteSpace(user.UserName) ? user.UserName : "کاربر");

			var claims = new List<Claim>
			{
				new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
				new Claim(ClaimTypes.Name, displayName),
				new Claim("displayName", displayName)
			};

			if (!string.IsNullOrWhiteSpace(user.UserName))
			{
				claims.Add(new Claim("userName", user.UserName));
			}

			var identity = new ClaimsIdentity(
				claims,
				CookieAuthenticationDefaults.AuthenticationScheme
			);

			var principal = new ClaimsPrincipal(identity);

			var authProperties = new AuthenticationProperties
			{
				IsPersistent = Input.RememberMe,
				ExpiresUtc = Input.RememberMe
					? DateTimeOffset.UtcNow.AddDays(14) 
					: DateTimeOffset.UtcNow.AddHours(8) 
			};

			try
			{
				var logPath = Path.Combine(Directory.GetCurrentDirectory(), "claims-log.txt");
				var lines = principal.Claims.Select(c => $"{DateTime.UtcNow:O} | {c.Type} = {c.Value}");
				System.IO.File.AppendAllLines(logPath, lines, Encoding.UTF8);
			}
			catch
			{
				
			}

			await HttpContext.SignInAsync(
				CookieAuthenticationDefaults.AuthenticationScheme,
				principal,
				authProperties
			);

			return LocalRedirect(ReturnUrl);
		}

		public class InputModel
		{
			public string UserName { get; set; } = string.Empty;
			public string Password { get; set; } = string.Empty;
			public bool RememberMe { get; set; }
		}
	}
}
