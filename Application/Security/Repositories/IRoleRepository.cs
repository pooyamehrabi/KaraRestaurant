using Application.Security.Dtos;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Repositories
{
    public interface IRoleRepository
    {
        Task<OperationResult<int>> AddNewRole(RoleDto role);
        Task<OperationResult<int>> UpdateRole(RoleDto role);
        Task<OperationResult<int>> DeleteRole(int roleId);
        Task<List<RoleDto>> GetAllRole();
        Task<List<RoleDto>> GetRoleByFilter(RoleFilterDto filter);
		Task<OperationResult<int>> AssignFunctionToRole(int roleId, int functionId);
		Task<OperationResult<int>> RemoveFunctionFromRole(int roleId, int functionId);
		Task<RoleDto?> GetRoleById(int roleId);
	}
}
