using Application.Menu.Dtos;
using Application.Menu.Repositories;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Restaurant.Infrastructure.Persistence.Repositories
{
    public class FoodRepository : IFoodRepository
    {
        Task<OperationResult<int>> IFoodRepository.AddNewFood(FoodDto food)
        {
            throw new NotImplementedException();
        }

        Task<OperationResult<int>> IFoodRepository.DeleteFood(int FoodId)
        {
            throw new NotImplementedException();
        }

        Task<OperationResult<int>> IFoodRepository.UpdateFood(FoodDto food)
        {
            throw new NotImplementedException();
        }
    }
}
