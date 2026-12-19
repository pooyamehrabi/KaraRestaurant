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
	public class UserRoleService : IUserRoleService
	{
		private readonly IUserRoleRepository _userRoleRepository;
		public UserRoleService(IUserRoleRepository userRoleRepository)
		{
			_userRoleRepository = userRoleRepository;
		}
		public async Task<OperationResult<int>> AssignRolesToUser(Guid userId, List<int> roleIds)
		{
			return await _userRoleRepository.AssignRolesToUser(userId, roleIds);
		}

		public async Task<OperationResult<int>> AssignRoleToUser(Guid userId, int roleId)
		{
			return await _userRoleRepository.AssignRoleToUser(userId, roleId);
		}

		public async Task<List<int>> GetRoleIdsByUserId(Guid userId)
		{
			return await _userRoleRepository.GetRoleIdsByUserId(userId);
		}

		public async Task<OperationResult<int>> RemoveAllRolesFromUser(Guid userId)
		{
			return await _userRoleRepository.RemoveAllRolesFromUser(userId);
		}

		public async Task<OperationResult<int>> RemoveRoleFromUser(Guid userId, int roleId)
		{
			return await _userRoleRepository.RemoveRoleFromUser(userId, roleId);
		}

		public async Task<List<Guid>> GetAccessibleUserIdsAsync(Guid currentUserId)
		{
			return await _userRoleRepository.GetAccessibleUserIdsAsync(currentUserId);
		}
	}
}
