using Application.Security.Dtos;
using Application.Security.Services;
using Microsoft.AspNetCore.Mvc;

namespace KaraRestaurant.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class UserFunctionController : ControllerBase
	{
		private readonly IUserFunctionService _userFunctionService;

		public UserFunctionController(IUserFunctionService userFunctionService)
		{
			_userFunctionService = userFunctionService;
		}

		[HttpGet("{userId:guid}")]
		public async Task<IActionResult> GetFunctionIdsByUser(Guid userId)
		{
			var result = await _userFunctionService.GetFunctionIdsByUserAsync(userId);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}

		[HttpPost("assign")]
		public async Task<IActionResult> AssignFunctionsToUser([FromBody] UserFunctionDto userFunction)
		{
			var result = await _userFunctionService.AssignFunctionsToUserAsync(userFunction);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
	}
}
