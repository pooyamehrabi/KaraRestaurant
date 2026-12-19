using Application.Organizations.Dtos;
using Application.Organizations.Services;
using Application.Security.Dtos;
using Application.Security.Services;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace KaraRestaurant.Controllers
{
    [ApiController]
    [Route("Api/[Controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }
        [HttpPost("add")]
        public async Task<IActionResult> AddUser([FromBody] UserDto user)
        {
            var result = await _userService.AddNewUser(user);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
        [HttpPut("update")]
        public async Task<IActionResult> UpdateUser([FromBody] UserDto user)
        {
            var result = await _userService.UpdateUser(user);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
        [HttpDelete("delete/{id:guid}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var result = await _userService.DeleteUser(id);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _userService.GetAllUser();
            return Ok(result);
        }
        [HttpPost("get")]
        public async Task<IActionResult> GetByFilter([FromBody] UserFilterDto filter)
        {
            var result = await _userService.GetUserByFilter(filter);
            return Ok(result);
        }
		[HttpGet("{id:guid}")]
		public async Task<IActionResult> GetById(Guid id)
		{
			var result = await _userService.GetUserById(id);
			return Ok(result);
		}

		[HttpGet("accessible")]
		public async Task<IActionResult> GetAccessibleUsers()
		{
			var userIdClaim = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
			if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var currentUserId))
				return Unauthorized("کاربر معتبر یافت نشد");

			var accessibleUserIds = await _userService.GetAccessibleUserIdsAsync(currentUserId);

			if (accessibleUserIds == null || !accessibleUserIds.Any())
				return Ok(new List<UserDto>());

			var users = await _userService.GetUsersByIdsAsync(accessibleUserIds);

			return Ok(users);
		}

	}
}
