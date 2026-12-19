using Application.Organizations.Dtos;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Organizations.Repositories
{
	public interface IRestaurantRepository
	{
		Task<OperationResult<Guid>> AddNewRestaurant(RestaurantDto restaurant);
		Task<OperationResult<Guid>> DeleteRestaurant(Guid restaurantId);
		Task<OperationResult<Guid>> UpdateRestaurant(RestaurantDto restaurant);
		Task<List<RestaurantDto>> GetAllRestaurant();
		Task<List<RestaurantDto>> GetRestaurantByFilter(RestaurantFilterDto filter);
		Task<RestaurantDto?> GetRestaurantById(Guid restaurantId);
	}
}
