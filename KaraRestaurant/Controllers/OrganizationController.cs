using Application.Organizations.Dtos;
using Application.Organizations.Services;
using Microsoft.AspNetCore.Mvc;

namespace KaraRestaurant.Controllers
{
    [ApiController]
    [Route("Api/[Controller]")]
    public class OrganizationController : ControllerBase
    {
        private readonly IOrganizationService _organizationService;
        public OrganizationController(IOrganizationService organizationService)
        {
            _organizationService = organizationService;
        }
        [HttpPost("add")]
        public async Task<IActionResult> AddOrganization([FromBody] OrganizationDto organization)
        {
            var result = await _organizationService.AddNewOrganization(organization);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
        [HttpPut("update")]
        public async Task<IActionResult> UpdateOrganization([FromBody] OrganizationDto organization)
        {
            var result = await _organizationService.UpdateOrganization(organization);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
        [HttpDelete("delete/{id:int}")]
        public async Task<IActionResult> DeleteOrganization(int id)
        {
            var result = await _organizationService.DeleteOrganization(id);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _organizationService.GetAllOrganization();
            return Ok(result);
        }
        [HttpPost("get")]
        public async Task<IActionResult> GetByFilter([FromBody] OrganizationFilterDto filter)
        {
            var result = await _organizationService.GetOrganizationByFilter(filter);
            return Ok(result);
        }
		[HttpGet("{id:int}")]
		public async Task<IActionResult> GetById(int id)
		{
			var result = await _organizationService.GetOrganizationById(id);
			return Ok(result);
		}
	}
}
