using Application.Security.Dtos;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Services
{
	public interface IUserFunctionService
	{
		Task<OperationResult<List<int>>> GetFunctionIdsByUserAsync(Guid userId);
		Task<OperationResult<bool>> AssignFunctionsToUserAsync(UserFunctionDto userFunction);
	}
}
