// Middleware for handling user authorization and access control
using Application.Security.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace KaraRestaurant.Middlewares
{
	public class AuthorizationMiddleware
	{
		private readonly RequestDelegate _next;
		private readonly ILogger<AuthorizationMiddleware> _logger;
		private readonly IWebHostEnvironment _env;
		private readonly IFunctionAccessService _functionService;

		// Public routes that require no authentication
		private static readonly string[] PublicPaths =
		{
			"/identity/login",
			"/api/auth/login",
			"/api/captcha",
			"/api/captcha/validate",
			"/api/auth/logout",
		};

		// Static resource directories
		private static readonly string[] StaticDirs =
		{
			"/css", "/js", "/images", "/lib", "/plugins"
		};

		// Static resource extensions
		private static readonly string[] StaticExts =
		{
			".ico", ".png", ".jpg", ".jpeg", ".svg", ".map", ".css", ".js"
		};

		// Constructor for dependencies
		public AuthorizationMiddleware(
			RequestDelegate next,
			ILogger<AuthorizationMiddleware> logger,
			IWebHostEnvironment env,
			IFunctionAccessService functionService)
		{
			_next = next;
			_logger = logger;
			_env = env;
			_functionService = functionService;
		}

		// Core middleware logic
		public async Task InvokeAsync(HttpContext context)
		{
			var path = context.Request.Path;

			// Skip public and static paths
			if (IsPublicPath(path) || IsStaticAsset(path))
			{
				await _next(context);
				return;
			}

			// Block unauthenticated users
			if (!context.User.Identity?.IsAuthenticated ?? true)
			{
				await RedirectToLogin(context, path);
				return;
			}

			// Check if request is API or UI
			bool isApiRequest = path.HasValue && path.Value.StartsWith("/api", StringComparison.OrdinalIgnoreCase);

			// Handle UI request authorization
			if (!isApiRequest)
			{
				// Administrator full access bypass
				var username = context.User.Identity?.Name;
				if (!string.IsNullOrEmpty(username) &&
					username.Equals("administrator", StringComparison.OrdinalIgnoreCase))
				{
					await _next(context);
					return;
				}

				// Validate database access for UI routes
				var userIdStr = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
				if (Guid.TryParse(userIdStr, out var userId))
				{
					bool hasAccess = await _functionService.HasAccessToPathAsync(userId, path);
					if (!hasAccess)
					{
						context.Response.Redirect("/personnel/index");
						return;
					}
				}
				else
				{
					context.Response.Redirect("/personnel/index");
					return;
				}
			}

			// Continue pipeline
			await _next(context);
		}

		// Check if the path is public
		private bool IsPublicPath(PathString path) =>
			path.HasValue && PublicPaths.Any(p =>
				path.StartsWithSegments(p, StringComparison.OrdinalIgnoreCase));

		// Check if the path is a static asset
		private bool IsStaticAsset(PathString path) =>
			StaticDirs.Any(d =>
				path.StartsWithSegments(d, StringComparison.OrdinalIgnoreCase))
			|| (path.HasValue && StaticExts.Any(ext =>
				path.Value.EndsWith(ext, StringComparison.OrdinalIgnoreCase)));

		// Redirect unauthenticated users to login
		private async Task RedirectToLogin(HttpContext context, PathString returnPath)
		{
			var returnUrl = Uri.EscapeDataString(returnPath + context.Request.QueryString);
			context.Response.Redirect($"/Identity/Login?ReturnUrl={returnUrl}");
			await Task.CompletedTask;
		}
	}
}
