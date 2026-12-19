using Application.Security.Dtos;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Services
{
	public interface IFunctionAccessService
	{
		Task<OperationResult<List<FunctionAccessDto>>> GetUserFunctionAsync(Guid userId);
		List<FunctionAccessDto> BuildFunctionTree(List<FunctionAccessDto> flatList);
		Task<bool> HasAccessToPathAsync(Guid userId, string path);
	}
}
