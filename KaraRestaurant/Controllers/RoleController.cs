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
    public class RoleController : ControllerBase
    {
        private readonly IRoleService _roleService;
        public RoleController(IRoleService roleService)
        {
            _roleService = roleService;
        }
        [HttpPost("add")]
        public async Task<IActionResult> AddRole([FromBody] RoleDto role)
        {
            var result = await _roleService.AddNewRole(role);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
        [HttpPut("update")]
        public async Task<IActionResult> UpdateRole([FromBody] RoleDto role)
        {
            var result = await _roleService.UpdateRole(role);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
        [HttpDelete("delete/{id:int}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var result = await _roleService.DeleteRole(id);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _roleService.GetAllRole();
            return Ok(result);
        }
        [HttpPost("get")]
        public async Task<IActionResult> GetByFilter([FromBody] RoleFilterDto filter)
        {
            var result = await _roleService.GetRoleByFilter(filter);
            return Ok(result);
        }
		[HttpGet("{id:int}")]
		public async Task<IActionResult> GetById(int id)
		{
			var result = await _roleService.GetRoleById(id);
			return Ok(result);
		}
	}
}
