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
	public class UserFunctionRepository : IUserFunctionRepository
	{
		private readonly ApplicationDbContext _context;

		public UserFunctionRepository(ApplicationDbContext context)
		{
			_context = context;
		}

		public async Task<OperationResult<List<int>>> GetFunctionIdsByUserAsync(Guid userId)
		{
			var op = new OperationResult<List<int>>("Get Functions By User");

			try
			{
				var ids = await _context.UserFunctions
					.Where(uf => uf.UserId == userId)
					.Select(uf => uf.FunctionId)
					.ToListAsync();

				return op.ToSuccess("عملیات با موفقیت انجام شد.", ids);
			}
			catch (Exception ex)
			{
				return op.ToFail("خطا در دریافت منوهای کاربر: " + ex.Message);
			}
		}

		public async Task<OperationResult<bool>> AssignFunctionsToUserAsync(UserFunctionDto userFunction)
		{
			var op = new OperationResult<bool>("Assign Functions To User");

			try
			{
				var current = await _context.UserFunctions
					.Where(uf => uf.UserId == userFunction.UserId)
					.Select(uf => uf.FunctionId)
					.ToListAsync();

				var toAdd = userFunction.FunctionIds.Except(current).ToList();
				var toRemove = current.Except(userFunction.FunctionIds).ToList();

				foreach (var funcId in toAdd)
				{
					_context.UserFunctions.Add(new UserFunction
					{
						UserId = userFunction.UserId,
						FunctionId = funcId
					});
				}

				var removeEntities = _context.UserFunctions
					.Where(uf => uf.UserId == userFunction.UserId && toRemove.Contains(uf.FunctionId));
				_context.UserFunctions.RemoveRange(removeEntities);

				await _context.SaveChangesAsync();
				return op.ToSuccess("دسترسی‌های کاربر با موفقیت بروزرسانی شد.", true);
			}
			catch (Exception ex)
			{
				return op.ToFail("خطا در بروزرسانی دسترسی‌های کاربر: " + ex.Message, false);
			}
		}
	}
}
