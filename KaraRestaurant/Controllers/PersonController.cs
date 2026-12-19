using Application.Organizations.Dtos;
using Application.Organizations.Services;
using Application.Security.Services;
using Domain.Organizations.Entities;
using KaraRestaurant.Filters;
using Microsoft.AspNetCore.Mvc;

namespace KaraRestaurant.Controllers
{
    [ApiController]
    [Route("Api/[Controller]")]
	[ValidateModel]
	public class PersonController : ControllerBase
    {
		private readonly IPersonService _personService;
		private readonly IUserRoleService _userRoleService;

		public PersonController(IPersonService personService, IUserRoleService userRoleService)
		{
			_personService = personService;
			_userRoleService = userRoleService;
		}

		[HttpPost("add")]
        public async Task<IActionResult> AddPerson([FromBody] PersonDto person)
        {
            var result = await _personService.AddNewPerson(person);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
        [HttpPut("update")]
        public async Task<IActionResult> UpdatePerson([FromBody] PersonDto person)
        {
            var result = await _personService.UpdatePerson(person);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
        [HttpDelete("delete/{id:guid}")]
        public async Task<IActionResult> DeletePerson(Guid id)
        {
            var result = await _personService.DeletePerson(id);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _personService.GetAllPerson();
            return Ok(result);
        }
        [HttpPost("get")]
        public async Task<IActionResult> GetByFilter([FromBody] PersonFilterDto filter)
        {
            var result = await _personService.GetPersonByFilter(filter);
            return Ok(result);
        }
		[HttpGet("{id:guid}")]
		public async Task<IActionResult> GetById(Guid id)
		{
			var result = await _personService.GetPersonById(id);

			if (result == null)
			{
				return Unauthorized(new
				{
					message = "پرسنل سیستمی قابل ویرایش نیستند، در صورت لزوم به ویرایش با پشتیبانی تماس بگیرید.",
					status = 400
				});
			}
				

			return Ok(result);
		}

		[HttpGet("accessible")]
		public async Task<IActionResult> GetAccessiblePersons()
		{
			var userIdClaim = HttpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
			if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var currentUserId))
			{
				return Unauthorized(new
				{
					message = "کاربر معتبر یافت نشد",
					status = 401
				});
			}

			var accessibleUserIds = await _userRoleService.GetAccessibleUserIdsAsync(currentUserId);

			if (accessibleUserIds == null || accessibleUserIds.Count == 0)
			{
				return Ok(new List<PersonDto>());
			}

			var persons = await _personService.GetPersonsByUserIdsAsync(accessibleUserIds);

			return Ok(persons ?? new List<PersonDto>());
		}

	}
}
