using Application.Inventory.Dtos;
using Application.Inventory.Services;
using Application.Organizations.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace KaraRestaurant.Controllers
{
	[ApiController]
	[Route("Api/[Controller]")]
	public class InventoryController : ControllerBase
	{
		private readonly IInventoryService _inventoryService;
		public InventoryController(IInventoryService inventoryService)
		{
			_inventoryService = inventoryService;
		}
		[HttpPost("add")]
		public async Task<IActionResult> AddInventory([FromBody] InventoryDto inventory)
		{
			var result = await _inventoryService.AddNewInventory(inventory);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
		[HttpPut("update")]
		public async Task<IActionResult> UpdateInventory([FromBody] InventoryDto inventory)
		{
			var result = await _inventoryService.UpdateInventory(inventory);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
		[HttpDelete("delete/{id:int}")]
		public async Task<IActionResult> DeleteInventory(int id)
		{
			var result = await _inventoryService.DeleteInventory(id);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
		[HttpGet("all")]
		public async Task<IActionResult> GetAll()
		{
			var result = await _inventoryService.GetAllInventory();
			return Ok(result);
		}
		[HttpPost("get")]
		public async Task<IActionResult> GetByFilter([FromBody] InventoryFilterDto filter)
		{
			var result = await _inventoryService.GetInventoryByFilter(filter);
			return Ok(result);
		}
		[HttpGet("{id:int}")]
		public async Task<IActionResult> GetById(int id)
		{
			var result = await _inventoryService.GetInventoryById(id);
			return Ok(result);
		}
	}
}
