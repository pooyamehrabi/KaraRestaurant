using Application.Security.Dtos;
using Application.Security.Repositories;
using Domain.Security.Entities;
using Microsoft.EntityFrameworkCore;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Infrastructure.Persistence.Repositories
{
	public class RoleFunctionRepository : IRoleFunctionRepository
	{
		private readonly ApplicationDbContext _context;

		public RoleFunctionRepository(ApplicationDbContext context)
		{
			_context = context;
		}

		public async Task<OperationResult<List<int>>> GetFunctionIdsByRoleAsync(int roleId)
		{
			var op = new OperationResult<List<int>>("Get FunctionIds By Role");

			try
			{
				var ids = await _context.RoleFunctions
					.Where(rf => rf.RoleId == roleId)
					.Select(rf => rf.FunctionId)
					.ToListAsync();

				return op.ToSuccess("عملیات با موفقیت انجام شد.", ids);
			}
			catch (Exception ex)
			{
				return op.ToFail("خطا در دریافت منو‌های نقش: " + ex.Message);
			}
		}

		public async Task<OperationResult<bool>> AssignFunctionsToRoleAsync(RoleFunctionDto roleFunction)
		{
			var op = new OperationResult<bool>("Assign Functions To Role");

			try
			{
				var current = await _context.RoleFunctions
					.Where(rf => rf.RoleId == roleFunction.RoleId)
					.Select(rf => rf.FunctionId)
					.ToListAsync();

				var toAdd = roleFunction.FunctionIds.Except(current).ToList();
				var toRemove = current.Except(roleFunction.FunctionIds).ToList();

				foreach (var funcId in toAdd)
				{
					_context.RoleFunctions.Add(new RoleFunction
					{
						RoleId = roleFunction.RoleId,
						FunctionId = funcId
					});
				}

				var removeEntities = _context.RoleFunctions
					.Where(rf => rf.RoleId == roleFunction.RoleId && toRemove.Contains(rf.FunctionId));
				_context.RoleFunctions.RemoveRange(removeEntities);

				await _context.SaveChangesAsync();
				return op.ToSuccess("دسترسی‌های نقش با موفقیت بروزرسانی شد.", true);
			}
			catch (Exception ex)
			{
				return op.ToFail("خطا در بروزرسانی دسترسی‌های نقش: " + ex.Message, false);
			}
		}
	}
}
