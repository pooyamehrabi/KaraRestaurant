using Application.Menu.Dtos;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Menu.Repositories
{
	public interface IFoodRepository
	{
		Task<OperationResult<int>> AddNewFood(FoodDto food);
		Task<OperationResult<int>> UpdateFood(FoodDto food);
		Task<OperationResult<int>> DeleteFood(int FoodId);
	}
}
