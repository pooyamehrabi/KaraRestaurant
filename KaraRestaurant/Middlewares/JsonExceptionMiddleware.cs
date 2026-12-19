using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace KaraRestaurant.Middlewares
{
	public class JsonExceptionMiddleware
	{
		private readonly RequestDelegate _next;
		private readonly ILogger<JsonExceptionMiddleware> _logger;

		public JsonExceptionMiddleware(RequestDelegate next,
									   ILogger<JsonExceptionMiddleware> logger)
		{
			_next = next;
			_logger = logger;
		}

		public async Task InvokeAsync(HttpContext context)
		{
			try
			{
				await _next(context);
			}
			catch (JsonException jsonEx)
			{
				_logger.LogError(jsonEx, "JSON parse error on request.");

				var prop = jsonEx.Path?.TrimStart('$', '.') ?? string.Empty;
				var errors = new Dictionary<string, string[]>
				{
					[string.IsNullOrEmpty(prop) ? "json" : prop]
						= new[] { jsonEx.Message }
				};

				var problem = new ValidationProblemDetails(errors)
				{
					Title = "خطا در پردازش JSON",
					Detail = "ساختار یا داده‌ی JSON ورودی معتبر نیست.",
					Status = StatusCodes.Status400BadRequest,
					Type = "https://httpstatuses.com/400"
				};

				context.Response.Clear();
				context.Response.StatusCode = StatusCodes.Status400BadRequest;
				context.Response.ContentType = "application/json; charset=utf-8";

				await context.Response.WriteAsJsonAsync(
					problem,
					new JsonSerializerOptions
					{
						PropertyNamingPolicy = JsonNamingPolicy.CamelCase
					}
				);
			}
		}
	}

	public static class JsonExceptionMiddlewareExtensions
	{
		public static IApplicationBuilder UseJsonExceptionHandler(
			this IApplicationBuilder builder)
		{
			return builder.UseMiddleware<JsonExceptionMiddleware>();
		}
	}
}
