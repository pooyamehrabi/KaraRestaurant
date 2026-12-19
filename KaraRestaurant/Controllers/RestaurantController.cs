using Application.Organizations.Dtos;
using Application.Organizations.Services;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace KaraRestaurant.Controllers
{
	[ApiController]
	[Route("Api/[Controller]")]
	public class RestaurantController : ControllerBase
	{
		private readonly IRestaurantService _restaurantService;
		public RestaurantController(IRestaurantService restaurantService)
		{
			_restaurantService = restaurantService;
		}
		[HttpPost("add")]
		public async Task<IActionResult> AddRestaurant([FromBody] RestaurantDto restaurant)
		{
			var result = await _restaurantService.AddNewRestaurant(restaurant);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
		[HttpPut("update")]
		public async Task<IActionResult> UpdateRestaurant([FromBody] RestaurantDto restaurant)
		{
			var result = await _restaurantService.UpdateRestaurant(restaurant);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
		[HttpDelete("delete/{id:guid}")]
		public async Task<IActionResult> DeleteRestaurant(Guid id)
		{
			var result = await _restaurantService.DeleteRestaurant(id);
			if (!result.Success)
				return BadRequest(result);
			return Ok(result);
		}
		[HttpGet("all")]
		public async Task<IActionResult> GetAll()
		{
			var result = await _restaurantService.GetAllRestaurant();
			return Ok(result);
		}
		[HttpPost("get")]
		public async Task<IActionResult> GetByFilter([FromBody] RestaurantFilterDto filter)
		{
			var result = await _restaurantService.GetRestaurantByFilter(filter);
			return Ok(result);
		}
		[HttpGet("{id:guid}")]
		public async Task<IActionResult> GetById(Guid id)
		{
			var result = await _restaurantService.GetRestaurantById(id);
			return Ok(result);
		}
	}
}
