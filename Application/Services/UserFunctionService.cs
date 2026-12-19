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
	public class UserFunctionService : IUserFunctionService
	{
		private readonly IUserFunctionRepository _userFunctionRepository;

		public UserFunctionService(IUserFunctionRepository userFunctionRepository)
		{
			_userFunctionRepository = userFunctionRepository;
		}

		public async Task<OperationResult<List<int>>> GetFunctionIdsByUserAsync(Guid userId)
		{
			return await _userFunctionRepository.GetFunctionIdsByUserAsync(userId);
		}

		public async Task<OperationResult<bool>> AssignFunctionsToUserAsync(UserFunctionDto userFunction)
		{
			return await _userFunctionRepository.AssignFunctionsToUserAsync(userFunction);
		}
	}
}
