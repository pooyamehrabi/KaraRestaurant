using Application.Security.Dtos;
using Application.Security.Services;
using Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KaraRestaurant.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class FunctionController : ControllerBase
	{
		private readonly IFunctionService _functionService;
		public FunctionController(IFunctionService functionService)
		{
			_functionService = functionService;
		}
		[HttpPost("add")]
		public async Task<IActionResult> AddFunction([FromBody] FunctionDto function)
		{
			var result = await _functionService.AddNewFunction(function);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
		[HttpPut("update")]
		public async Task<IActionResult> UpdateFunction([FromBody] FunctionDto function)
		{
			var result = await _functionService.UpdateFunction(function);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
		[HttpDelete("delete/{id:int}")]
		public async Task<IActionResult> DeleteFunction(int id)
		{
			var result = await _functionService.DeleteFunction(id);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
		[HttpGet("all")]
		public async Task<IActionResult> GetAll()
		{
			var result = await _functionService.GetAllFunction();
			return Ok(result);
		}
		[HttpPost("get")]
		public async Task<IActionResult> GetByFilter([FromBody] FunctionFilterDto filter)
		{
			var result = await _functionService.GetFunctionByFilter(filter);
			return Ok(result);
		}
		[HttpGet("{id:int}")]
		public async Task<IActionResult> GetById(int id)
		{
			var result = await _functionService.GetFunctionById(id);
			return Ok(result);
		}
	}
}
