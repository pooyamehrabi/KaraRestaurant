using Application.Security.Dtos;
using Application.Security.Repositories;
using Application.Security.Services;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services
{
	public class FunctionAccessService : IFunctionAccessService
	{
		private readonly IFunctionRepository _functionRepository;
		private readonly IUserRoleRepository _userRoleRepository;

		// UserId کاربر administrator
		private static readonly Guid AdministratorUserId = Guid.Parse("66C85072-5FE5-4F08-A339-32491B37CFEC");

		public FunctionAccessService(
			IFunctionRepository functionRepository,
			IUserRoleRepository userRoleRepository)
		{
			_functionRepository = functionRepository;
			_userRoleRepository = userRoleRepository;
		}

		public async Task<OperationResult<List<FunctionAccessDto>>> GetUserFunctionAsync(Guid userId)
		{
			try
			{
				if (userId == AdministratorUserId)
				{
					var allFunctions = await _functionRepository.GetAllFunctionsAsync();
					var functionTreeAdmin = BuildFunctionTree(allFunctions);

					return new OperationResult<List<FunctionAccessDto>>("GetUserFunction")
						.ToSuccess(functionTreeAdmin);
				}

				var userFunctionIds = await _functionRepository.GetUserFunctionIdsAsync(userId);

				var roleIds = await _userRoleRepository.GetRoleIdsByUserId(userId);

				var roleFunctionIds = await _functionRepository.GetRoleFunctionIdsAsync(roleIds);

				var allFunctionIds = userFunctionIds
					.Union(roleFunctionIds)
					.Distinct()
					.ToList();

				if (!allFunctionIds.Any())
					return new OperationResult<List<FunctionAccessDto>>("GetUserFunction")
						.ToSuccess(new List<FunctionAccessDto>());

				var functions = await _functionRepository.GetFunctionsByIdsAsync(allFunctionIds);

				var functionTree = BuildFunctionTree(functions);

				return new OperationResult<List<FunctionAccessDto>>("GetUserFunction").ToSuccess(functionTree);
			}
			catch (Exception ex)
			{
				return OperationResult<List<FunctionAccessDto>>
					.ToFailInstance("خطا در دریافت دسترسی‌های کاربر: " + ex.Message);
			}
		}

		public List<FunctionAccessDto> BuildFunctionTree(List<FunctionAccessDto> flatList)
		{
			var lookup = flatList.ToLookup(f => f.ParentId);

			List<FunctionAccessDto> Build(int? parentId)
			{
				return lookup[parentId]
					.OrderBy(f => f.Order)
					.Select(f =>
					{
						f.Children = Build(f.FunctionId);
						return f;
					})
					.ToList();
			}

			return Build(null);
		}

		public async Task<bool> HasAccessToPathAsync(Guid userId, string path)
		{
			if (userId == Guid.Empty || string.IsNullOrWhiteSpace(path))
			{
				return false;
			}

			var normalizedPath = NormalizePath(path);

			if (await _functionRepository.HasUserDirectAccessAsync(userId, normalizedPath))
			{
				return true;
			}

			if (await _functionRepository.HasRoleAccessAsync(userId, normalizedPath))
			{
				return true;
			}

			return false;
		}

		private string NormalizePath(string path) =>
			path?.Trim().TrimEnd('/').ToLowerInvariant() ?? string.Empty;



	}
}
