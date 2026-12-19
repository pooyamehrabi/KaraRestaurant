using Application.Inventory.Dtos;
using Application.Inventory.Services;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace KaraRestaurant.Controllers
{
	[ApiController]
	[Route("Api/[Controller]")]
	public class SupplierController : ControllerBase
	{
		private readonly ISupplierService _supplierService;
		public SupplierController(ISupplierService supplierService)
		{
			_supplierService = supplierService;
		}
		[HttpPost("add")]
		public async Task<IActionResult> AddSupplier([FromBody] SupplierDto supplier)
		{
			var result = await _supplierService.AddNewSupplier(supplier);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
		[HttpPut("update")]
		public async Task<IActionResult> UpdateSupplier([FromBody] SupplierDto supplier)
		{
			var result = await _supplierService.UpdateSupplier(supplier);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
		[HttpDelete("delete/{id:int}")]
		public async Task<IActionResult> DeleteSupplier(int id)
		{
			var result = await _supplierService.DeleteSupplier(id);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
		[HttpGet("all")]
		public async Task<IActionResult> GetAll()
		{
			var result = await _supplierService.GetAllSupplier();
			return Ok(result);
		}
		[HttpPost("get")]
		public async Task<IActionResult> GetByFilter([FromBody] SupplierFilterDto filter)
		{
			var result = await _supplierService.GetSupplierByFilter(filter);
			return Ok(result);
		}
		[HttpGet("{id:int}")]
		public async Task<IActionResult> GetById(int id)
		{
			var result = await _supplierService.GetSupplierById(id);
			return Ok(result);
		}
	}
}
