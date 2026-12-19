using Application.Security.Dtos;
using Application.Security.Services;
using Microsoft.AspNetCore.Mvc;

namespace KaraRestaurant.Controllers
{
	[ApiController]
	[Route("Api/[Controller]")]
	public class UserRoleController : ControllerBase
	{
		private readonly IUserRoleService _userRoleService;
		public UserRoleController(IUserRoleService userRoleService)
		{
			_userRoleService = userRoleService;
		}

		[HttpPost("assign")]
		public async Task<IActionResult> AssignRole([FromBody] UserRoleDto dto)
		{
			var result = await _userRoleService.AssignRoleToUser(dto.UserId, dto.RoleId);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}

		[HttpDelete("remove/{userId:guid}/{roleId:int}")]
		public async Task<IActionResult> RemoveRole(Guid userId, int roleId)
		{
			var result = await _userRoleService.RemoveRoleFromUser(userId, roleId);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}

		[HttpDelete("removeall/{userId:guid}")]
		public async Task<IActionResult> RemoveAllRoles(Guid userId)
		{
			var result = await _userRoleService.RemoveAllRolesFromUser(userId);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}

		[HttpPost("assignlist")]
		public async Task<IActionResult> AssignRolesList([FromBody] AssignRolesRequest request)
		{
			var result = await _userRoleService.AssignRolesToUser(request.UserId, request.RoleIds);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}

		[HttpGet("{userId:guid}")]
		public async Task<IActionResult> GetRolesByUserId(Guid userId)
		{
			var result = await _userRoleService.GetRoleIdsByUserId(userId);

			if (result == null)
				return Ok(new List<int>());

			return Ok(result);
		}
	}

	public class AssignRolesRequest
	{
		public Guid UserId { get; set; }
		public List<int> RoleIds { get; set; } = new List<int>();
	}
}

