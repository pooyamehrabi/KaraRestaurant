using Application.Security.Dtos;
using Application.Security.Services;
using Microsoft.AspNetCore.Mvc;

namespace KaraRestaurant.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class RoleFunctionController : ControllerBase
	{
		private readonly IRoleFunctionService _roleFunctionService;

		public RoleFunctionController(IRoleFunctionService roleFunctionService)
		{
			_roleFunctionService = roleFunctionService;
		}

		[HttpGet("{roleId:int}")]
		public async Task<IActionResult> GetFunctionIdsByRole(int roleId)
		{
			var result = await _roleFunctionService.GetFunctionIdsByRoleAsync(roleId);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}

		[HttpPost("assign")]
		public async Task<IActionResult> AssignFunctionsToRole([FromBody] RoleFunctionDto roleFunction)
		{
			var result = await _roleFunctionService.AssignFunctionsToRoleAsync(roleFunction);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
	}
}
