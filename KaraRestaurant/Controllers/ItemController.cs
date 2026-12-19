using Application.Inventory.Dtos;
using Application.Inventory.Services;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace KaraRestaurant.Controllers
{
	[ApiController]
	[Route("Api/[Controller]")]
	public class ItemController : ControllerBase
	{
		private readonly IItemService _itemService;
		public ItemController(IItemService itemService)
		{
			_itemService = itemService;
		}
		[HttpPost("add")]
		public async Task<IActionResult> AddItem([FromBody] ItemDto item)
		{
			var result = await _itemService.AddNewItem(item);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
		[HttpPut("update")]
		public async Task<IActionResult> UpdateItem([FromBody] ItemDto item)
		{
			var result = await _itemService.UpdateItem(item);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
		[HttpDelete("delete/{id:int}")]
		public async Task<IActionResult> DeleteItem(int id)
		{
			var result = await _itemService.DeleteItem(id);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
		[HttpGet("all")]
		public async Task<IActionResult> GetAll()
		{
			var result = await _itemService.GetAllItem();
			return Ok(result);
		}
		[HttpPost("get")]
		public async Task<IActionResult> GetByFilter([FromBody] ItemFilterDto filter)
		{
			var result = await _itemService.GetItemByFilter(filter);
			return Ok(result);
		}
		[HttpGet("{id:int}")]
		public async Task<IActionResult> GetById(int id)
		{
			var result = await _itemService.GetItemById(id);
			return Ok(result);
		}
	}
}
