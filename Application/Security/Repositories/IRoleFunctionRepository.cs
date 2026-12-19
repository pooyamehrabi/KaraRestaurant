using Application.Security.Dtos;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Repositories
{
	public interface IRoleFunctionRepository
	{
		Task<OperationResult<List<int>>> GetFunctionIdsByRoleAsync(int roleId);
		Task<OperationResult<bool>> AssignFunctionsToRoleAsync(RoleFunctionDto roleFunction);
	}
}
