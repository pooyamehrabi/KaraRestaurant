using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Collections.Generic;
using System.Text.Json;

namespace KaraRestaurant.Filters
{
	public class JsonExceptionFilter : IExceptionFilter
	{
		public void OnException(ExceptionContext context)
		{
			if (context.Exception is JsonException jsonEx)
			{
				var propertyName = jsonEx.Path?
					.TrimStart('$', '.')
					?? string.Empty;

				var errors = new Dictionary<string, string[]>();

				if (!string.IsNullOrEmpty(propertyName))
				{
					errors[propertyName] = new[] { jsonEx.Message };
				}
				else
				{
					errors["json"] = new[] { jsonEx.Message };
				}

				var problemDetails = new ValidationProblemDetails(errors)
				{
					Title = "خطا در پردازش JSON",
					Detail = "ساختار یا داده‌ی JSON ورودی معتبر نیست.",
					Status = StatusCodes.Status400BadRequest,
					Type = "https://httpstatuses.com/400"
				};

				context.Result = new BadRequestObjectResult(problemDetails);
				context.ExceptionHandled = true;
			}
			else if (!context.ExceptionHandled)
			{
				context.Result = new ObjectResult(new ProblemDetails
				{
					Title = "خطای داخلی سرور",
					Detail = context.Exception.Message,
					Status = StatusCodes.Status500InternalServerError,
					Type = "https://httpstatuses.com/500"
				})
				{
					StatusCode = StatusCodes.Status500InternalServerError
				};

				context.ExceptionHandled = true;
			}
		}
	}
}
