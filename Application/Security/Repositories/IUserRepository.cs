using Application.Organizations.Dtos;
using Application.Security.Dtos;
using Domain.Security.Entities;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Repositories
{
    public interface IUserRepository
    {
        Task<OperationResult<Guid>> AddNewUser(UserDto user);
        Task<OperationResult<Guid>> UpdateUser(UserDto user);
        Task<OperationResult<Guid>> DeleteUser(Guid userId);
        Task<List<UserDto>> GetAllUser();
        Task<List<UserDto>> GetUserByFilter(UserFilterDto filter);
		Task<OperationResult<Guid>> AssignFunctionToUser(Guid userId, int functionId);
		Task<OperationResult<Guid>> RemoveFunctionFromUser(Guid userId, int functionId);
        Task<OperationResult<Guid>> AssignRoleToUser(Guid userId, int roleId);
		Task<OperationResult<Guid>> RemoveRoleFromUser(Guid userId, int roleId);
		Task<UserDto?> GetUserById(Guid userId);
		Task<OperationResult<LoginDto>> LoginAsync(string username, string password);
		Task<List<UserDto>> GetUsersByIdsAsync(List<Guid> userIds);
		Task<List<Guid>> GetAccessibleUserIdsAsync(Guid currentUserId);
		Task<UserDto?> GetUserByPersonIdAsync(Guid personId);
	}
}
