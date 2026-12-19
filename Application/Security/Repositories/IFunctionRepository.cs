using Application.Security.Dtos;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Repositories
{
	public interface IFunctionRepository
	{
		Task<OperationResult<int>> AddNewFunction(FunctionDto function);
		Task<OperationResult<int>> UpdateFunction(FunctionDto function);
		Task<OperationResult<int>> DeleteFunction(int functionId);
		Task<List<FunctionDto>> GetAllFunction();
		Task<List<FunctionDto>> GetFunctionByFilter(FunctionFilterDto filter);
		Task<FunctionDto?> GetFunctionById(int functionId);
		Task<List<int>> GetUserFunctionIdsAsync(Guid userId);
		Task<List<int>> GetRoleFunctionIdsAsync(List<int> roleIds);
		Task<List<FunctionAccessDto>> GetFunctionsByIdsAsync(List<int> functionIds);
		Task<List<FunctionAccessDto>> GetAllFunctionsAsync();
		Task<bool> HasUserDirectAccessAsync(Guid userId, string normalizedPath);
		Task<bool> HasRoleAccessAsync(Guid userId, string normalizedPath);
	}
}
