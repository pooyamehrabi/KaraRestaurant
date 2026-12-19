using Application.Security.Dtos;
using Application.Security.Services;
using KaraRestaurant.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace KaraRestaurant.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class AuthController : ControllerBase
	{
		private readonly IUserService _userService;
		private readonly IClaimsFactory _claimsFactory;
		private readonly IJwtService _jwtService;

		public AuthController(
			IUserService userService,
			IClaimsFactory claimsFactory,
			IJwtService jwtService)
		{
			_userService = userService;
			_claimsFactory = claimsFactory;
			_jwtService = jwtService;
		}

		[AllowAnonymous]
		[HttpPost("login")]
		public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
		{
			if (dto == null)
			{
				return BadRequest(new
				{
					success = false,
					message = "درخواست نامعتبر است."
				});
			}

			var user = await _userService.ValidateCredentialsAsync(dto);

			if (user == null)
			{
				return Unauthorized(new
				{
					success = false,
					message = "اطلاعات ورود نامعتبر است."
				});
			}

			await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

			var principal = _claimsFactory.Create(user);

			var authProps = new AuthenticationProperties
			{
				IsPersistent = dto.RememberMe,
				ExpiresUtc = dto.RememberMe
					? DateTimeOffset.UtcNow.AddDays(7)
					: DateTimeOffset.UtcNow.AddHours(1)
			};

			await HttpContext.SignInAsync(
				CookieAuthenticationDefaults.AuthenticationScheme,
				principal,
				authProps
			);

			var roles = user.Roles?.Select(r => r.RoleName).ToList() ?? new();
			var token = _jwtService.GenerateToken(user.UserId, user.UserName, roles);

			return Ok(new
			{
				success = true,
				token,
				displayName = user.DisplayName,
				userName = user.UserName
			});
		}

		[HttpPost("logout")]
		public async Task<IActionResult> Logout()
		{
			await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

			return Ok(new
			{
				success = true,
				message = "خروج با موفقیت انجام شد."
			});
		}
	}
}
