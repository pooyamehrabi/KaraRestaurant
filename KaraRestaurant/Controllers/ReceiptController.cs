using Application.Inventory.Dtos;
using Application.Inventory.Services;
using Microsoft.AspNetCore.Mvc;

namespace KaraRestaurant.Controllers
{
	[ApiController]
	[Route("Api/[Controller]")]
	public class ReceiptController : ControllerBase
	{
		private readonly IReceiptService _receiptService;
		public ReceiptController(IReceiptService receiptService)
		{
			_receiptService = receiptService;
		}
		[HttpPost("add")]
		public async Task<IActionResult> AddReceipt([FromBody] ReceiptWithDetailsDto receipt)
		{
			var result = await _receiptService.AddNewReceiptWithDetails(receipt);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
		[HttpPut("update")]
		public async Task<IActionResult> UpdateReceipt([FromBody] ReceiptWithDetailsDto receipt)
		{
			var result = await _receiptService.UpdateReceiptWithDetails(receipt);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
		[HttpDelete("delete/{id:int}")]
		public async Task<IActionResult> DeleteReceipt(Guid id)
		{
			var result = await _receiptService.DeleteReceipt(id);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
		[HttpGet("all")]
		public async Task<IActionResult> GetAll()
		{
			var result = await _receiptService.GetAllReceiptWithDetails();
			return Ok(result);
		}
		[HttpPost("filter")]
		public async Task<IActionResult> GetReceiptByFilter([FromBody] ReceiptFilterDto filter)
		{
			var result = await _receiptService.GetReceiptByFilter(filter);
			return Ok(result);
		}
		[HttpPost("details/filter")]
		public async Task<IActionResult> GetReceiptDetailsByFilter([FromBody] ReceiptDetailsFilterDto filter)
		{
			var result = await _receiptService.GetReceiptDetailsByFilter(filter);
			return Ok(result);
		}
		[HttpGet("{id:int}")]
		public async Task<IActionResult> GetById(Guid id)
		{
			var result = await _receiptService.GetReceiptWithDetailsById(id);
			return Ok(result);
		}
	}
}
