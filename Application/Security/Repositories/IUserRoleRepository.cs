using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Repositories
{
	public interface IUserRoleRepository
	{
		Task<OperationResult<int>> AssignRoleToUser(Guid userId, int roleId);
		Task<OperationResult<int>> RemoveRoleFromUser(Guid userId, int roleId);
		Task<OperationResult<int>> RemoveAllRolesFromUser(Guid userId);
		Task<OperationResult<int>> AssignRolesToUser(Guid userId, List<int> roleIds);
		Task<List<int>> GetRoleIdsByUserId(Guid userId);
		Task<List<Guid>> GetAccessibleUserIdsAsync(Guid currentUserId);

	}
}
