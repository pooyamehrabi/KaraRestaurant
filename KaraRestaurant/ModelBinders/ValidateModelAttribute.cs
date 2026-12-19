using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Linq;

namespace KaraRestaurant.Filters
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
	public class ValidateModelAttribute : ActionFilterAttribute
	{
		public override void OnActionExecuting(ActionExecutingContext context)
		{
			if (!context.ModelState.IsValid)
			{
				var errors = context.ModelState
					.Where(kv => kv.Value.Errors.Count > 0)
					.ToDictionary(
						kv => kv.Key,
						kv => kv.Value.Errors.Select(e => e.ErrorMessage).ToArray()
					);
				context.Result = new BadRequestObjectResult(new { errors });
			}
		}
	}
}
