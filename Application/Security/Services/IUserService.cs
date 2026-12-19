using Application.Security.Dtos;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Security.Services
{
    public interface IUserService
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
		Task<UserDto?> ValidateCredentialsAsync(LoginRequestDto request);
		Task<List<UserDto>> GetUsersByIdsAsync(List<Guid> userIds);
		Task<List<Guid>> GetAccessibleUserIdsAsync(Guid currentUserId);
	}
}
