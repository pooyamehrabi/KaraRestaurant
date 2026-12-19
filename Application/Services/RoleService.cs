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
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        public RoleService(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }
        public async Task<OperationResult<int>> AddNewRole(RoleDto role)
        {
            return await _roleRepository.AddNewRole(role);
        }

		public async Task<OperationResult<int>> AssignFunctionToRole(int roleId, int functionId)
		{
			return await _roleRepository.AssignFunctionToRole(roleId, functionId);
		}

		public async Task<OperationResult<int>> DeleteRole(int roleId)
        {
            return await _roleRepository.DeleteRole(roleId);
        }

        public async Task<List<RoleDto>> GetAllRole()
        {
            return await _roleRepository.GetAllRole();
        }

        public async Task<List<RoleDto>> GetRoleByFilter(RoleFilterDto filter)
        {
            return await _roleRepository.GetRoleByFilter(filter);
        }

		public async Task<RoleDto?> GetRoleById(int roleId)
		{
            return await _roleRepository.GetRoleById(roleId);
		}

		public async Task<OperationResult<int>> RemoveFunctionFromRole(int roleId, int functionId)
		{
			return await _roleRepository.RemoveFunctionFromRole(roleId, functionId);
		}

		public async Task<OperationResult<int>> UpdateRole(RoleDto role)
        {
            return await _roleRepository.UpdateRole(role);
        }
    }
}
