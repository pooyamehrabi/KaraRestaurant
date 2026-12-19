using Application.Security.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KaraRestaurant.Controllers
{
	[Authorize]
	[ApiController]
	[Route("api/[controller]")]
	public class FunctionAccessController : ControllerBase
	{
		private readonly IFunctionAccessService _functionAccessService;

		public FunctionAccessController(IFunctionAccessService functionAccessService)
		{
			_functionAccessService = functionAccessService
				?? throw new ArgumentNullException(nameof(functionAccessService));
		}

		[HttpGet("my-functions")]
		public async Task<IActionResult> GetMyFunctions()
		{
			try
			{
				var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

				if (string.IsNullOrWhiteSpace(userIdString) || !Guid.TryParse(userIdString, out var userId))
				{
					return Unauthorized(new
					{
						message = "شناسه کاربر معتبر یافت نشد."
					});
				}

				var functionTree = await _functionAccessService.GetUserFunctionAsync(userId);

				return Ok(functionTree);
			}
			catch (Exception ex)
			{
				return StatusCode(500, new
				{
					message = "خطای داخلی سرور",
					details = ex.Message
				});
			}
		}
	}
}
