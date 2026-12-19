using Application.Inventory.Dtos;
using Application.Inventory.Services;
using Application.Services;
using Domain.Inventory.Entities;
using Microsoft.AspNetCore.Mvc;

namespace KaraRestaurant.Controllers
{
	[ApiController]
	[Route("Api/[Controller]")]
	public class DocumentTypeController : ControllerBase
	{
		private readonly IDocumentTypeService _documentTypeService;
		public DocumentTypeController(IDocumentTypeService documentTypeService)
		{
			_documentTypeService = documentTypeService;
		}
		[HttpPost("add")]
		public async Task<IActionResult> AddDocumentType([FromBody] DocumentTypeDto documentType)
		{
			var result = await _documentTypeService.AddNewDocumentType(documentType);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
		[HttpPut("update")]
		public async Task<IActionResult> UpdateDocumentType([FromBody] DocumentTypeDto documentType)
		{
			var result = await _documentTypeService.UpdateDocumentType(documentType);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
		[HttpDelete("delete/{id:int}")]
		public async Task<IActionResult> DeleteDocumentType(int id)
		{
			var result = await _documentTypeService.DeleteDocumentType(id);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
		[HttpGet("all")]
		public async Task<IActionResult> GetAll()
		{
			var result = await _documentTypeService.GetAllDocumentType();
			return Ok(result);
		}
		[HttpPost("get")]
		public async Task<IActionResult> GetByFilter([FromBody] DocumentTypeFilterDto filter)
		{
			var result = await _documentTypeService.GetDocumentTypeByFilter(filter);
			return Ok(result);
		}
		[HttpGet("{id:int}")]
		public async Task<IActionResult> GetById(int id)
		{
			var result = await _documentTypeService.GetDocumentTypeById(id);
			return Ok(result);
		}
	}
}
