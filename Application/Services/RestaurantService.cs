using Application.Organizations.Dtos;
using Application.Organizations.Repositories;
using Application.Organizations.Services;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
	public class RestaurantService : IRestaurantService
	{
		private readonly IRestaurantRepository _restaurantRepository;
		public RestaurantService(IRestaurantRepository restaurantRepository)
		{
			_restaurantRepository = restaurantRepository;
		}
		public async Task<OperationResult<Guid>> AddNewRestaurant(RestaurantDto restaurant)
		{
			return await _restaurantRepository.AddNewRestaurant(restaurant);
		}

		public async Task<OperationResult<Guid>> DeleteRestaurant(Guid restaurantId)
		{
			return await _restaurantRepository.DeleteRestaurant(restaurantId);
		}

		public async Task<List<RestaurantDto>> GetAllRestaurant()
		{
			return await _restaurantRepository.GetAllRestaurant();
		}

		public async Task<List<RestaurantDto>> GetRestaurantByFilter(RestaurantFilterDto filter)
		{
			return await _restaurantRepository.GetRestaurantByFilter(filter);
		}

		public async Task<RestaurantDto?> GetRestaurantById(Guid restaurantId)
		{
			return await _restaurantRepository.GetRestaurantById(restaurantId);
		}

		public async Task<OperationResult<Guid>> UpdateRestaurant(RestaurantDto restaurant)
		{
			return await _restaurantRepository.UpdateRestaurant(restaurant);
		}
	}
}
