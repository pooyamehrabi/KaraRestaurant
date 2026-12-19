using Application.Organizations.Repositories;
using Application.Security.Dtos;
using Application.Security.Repositories;
using Application.Security.Services;
using AutoMapper;
using Domain.Organizations.Entities;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
		private readonly IMapper _mapper;

		public UserService(IUserRepository userRepository, IMapper mapper)
		{
			_userRepository = userRepository;
			_mapper = mapper;
		}
		public async Task<OperationResult<Guid>> AddNewUser(UserDto user)
        {
            return await _userRepository.AddNewUser(user);
        }

		public async Task<OperationResult<Guid>> AssignFunctionToUser(Guid userId, int functionId)
		{
			return await _userRepository.AssignFunctionToUser(userId, functionId);
		}

		public async Task<OperationResult<Guid>> AssignRoleToUser(Guid userId, int roleId)
		{
			return await _userRepository.AssignRoleToUser(userId, roleId);
		}

		public async Task<OperationResult<Guid>> DeleteUser(Guid userId)
        {
            return await _userRepository.DeleteUser(userId);
        }

        public async Task<List<UserDto>> GetAllUser()
        {
            return await _userRepository.GetAllUser();
        }

        public async Task<List<UserDto>> GetUserByFilter(UserFilterDto filter)
        {
            return await _userRepository.GetUserByFilter(filter);
        }

		public async Task<UserDto?> GetUserById(Guid userId)
		{
            return await _userRepository.GetUserById(userId);
		}

		public async Task<OperationResult<Guid>> RemoveFunctionFromUser(Guid userId, int functionId)
		{
			return await _userRepository.RemoveFunctionFromUser(userId, functionId);
		}

		public async Task<OperationResult<Guid>> RemoveRoleFromUser(Guid userId, int roleId)
		{
			return await _userRepository.RemoveRoleFromUser(userId, roleId);
		}

		public async Task<OperationResult<Guid>> UpdateUser(UserDto user)
        {
            return await _userRepository.UpdateUser(user);
        }

		public async Task<UserDto?> ValidateCredentialsAsync(LoginRequestDto request)
		{
			if (string.IsNullOrWhiteSpace(request?.Username) ||
				string.IsNullOrWhiteSpace(request?.Password))
			{
				return null;
			}

			var result = await _userRepository.LoginAsync(request.Username, request.Password);

			if (result != null && result.Success && result.Data is LoginDto dto)
			{
				var userDto = _mapper.Map<UserDto>(dto);
				return userDto;
			}

			return null;
		}

		public async Task<List<UserDto>> GetUsersByIdsAsync(List<Guid> userIds)
		{
			return await _userRepository.GetUsersByIdsAsync(userIds);
		}

		public async Task<List<Guid>> GetAccessibleUserIdsAsync(Guid currentUserId)
		{
			return await _userRepository.GetAccessibleUserIdsAsync(currentUserId);
		}
	}
}
