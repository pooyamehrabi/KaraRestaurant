using Application.Security.Dtos;
using Application.Security.Repositories;
using Application.Security.Services;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
	public class RoleFunctionService : IRoleFunctionService
	{
		private readonly IRoleFunctionRepository _roleFunctionRepository;

		public RoleFunctionService(IRoleFunctionRepository roleFunctionRepository)
		{
			_roleFunctionRepository = roleFunctionRepository;
		}

		public async Task<OperationResult<List<int>>> GetFunctionIdsByRoleAsync(int roleId)
		{
			return await _roleFunctionRepository.GetFunctionIdsByRoleAsync(roleId);
		}

		public async Task<OperationResult<bool>> AssignFunctionsToRoleAsync(RoleFunctionDto roleFunction)
		{
			return await _roleFunctionRepository.AssignFunctionsToRoleAsync(roleFunction);
		}
	}
}
