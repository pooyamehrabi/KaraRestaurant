using Application.Security.Dtos;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Services
{
	public interface IFunctionService
	{
		Task<OperationResult<int>> AddNewFunction(FunctionDto function);
		Task<OperationResult<int>> UpdateFunction(FunctionDto function);
		Task<OperationResult<int>> DeleteFunction(int functionId);
		Task<List<FunctionDto>> GetAllFunction();
		Task<List<FunctionDto>> GetFunctionByFilter(FunctionFilterDto filter);
		Task<FunctionDto?> GetFunctionById(int functionId);
	}
}
