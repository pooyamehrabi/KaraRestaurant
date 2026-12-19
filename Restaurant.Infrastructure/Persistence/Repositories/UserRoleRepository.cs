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
	public class UserRoleRepository : IUserRoleRepository
	{
		private readonly ApplicationDbContext _context;

		public UserRoleRepository(ApplicationDbContext context)
		{
			_context = context;
		}

		public async Task<OperationResult<int>> AssignRoleToUser(Guid userId, int roleId)
		{
			OperationResult<int> op = new OperationResult<int>("Assign Role To User");

			try
			{
				var user = await _context.Users.Include(u => u.UserRoles)
					.FirstOrDefaultAsync(u => u.UserId == userId);

				if (user == null)
					return op.ToFail("کاربر پیدا نشد.");

				if (user.UserRoles == null)
					user.UserRoles = new List<UserRole>();

				if (!user.UserRoles.Any(ur => ur.RoleId == roleId))
				{
					user.UserRoles.Add(new UserRole
					{
						UserId = userId,
						RoleId = roleId
					});

					await _context.SaveChangesAsync();
				}

				return op.ToSuccess("عملیات با موفقیت انجام شد.", roleId);
			}
			catch (Exception ex)
			{
				return op.ToFail("عملیات ثبت نقش انجام نشد. " + ex.Message);
			}
		}

		public async Task<OperationResult<int>> RemoveRoleFromUser(Guid userId, int roleId)
		{
			OperationResult<int> op = new OperationResult<int>("Remove Role From User");

			try
			{
				var user = await _context.Users.Include(u => u.UserRoles)
					.FirstOrDefaultAsync(u => u.UserId == userId);

				if (user == null)
					return op.ToFail("کاربر پیدا نشد.");

				var relation = user.UserRoles?.FirstOrDefault(ur => ur.RoleId == roleId);
				if (relation != null)
				{
					user.UserRoles.Remove(relation);
					await _context.SaveChangesAsync();
				}

				return op.ToSuccess("عملیات با موفقیت انجام شد.", roleId);
			}
			catch (Exception ex)
			{
				return op.ToFail("حذف نقش انجام نشد. " + ex.Message);
			}
		}

		public async Task<OperationResult<int>> RemoveAllRolesFromUser(Guid userId)
		{
			OperationResult<int> op = new OperationResult<int>("Remove All Roles From User");

			try
			{
				var userRoles = _context.UserRoles.Where(ur => ur.UserId == userId);
				_context.UserRoles.RemoveRange(userRoles);

				int affected = await _context.SaveChangesAsync();
				return op.ToSuccess("همه نقش‌های کاربر حذف شدند.", affected);
			}
			catch (Exception ex)
			{
				return op.ToFail("حذف همه نقش‌ها انجام نشد. " + ex.Message);
			}
		}

		public async Task<OperationResult<int>> AssignRolesToUser(Guid userId, List<int> roleIds)
		{
			OperationResult<int> op = new OperationResult<int>("Assign Roles To User");

			try
			{
				var user = await _context.Users.Include(u => u.UserRoles)
					.FirstOrDefaultAsync(u => u.UserId == userId);

				if (user == null)
					return op.ToFail("کاربر پیدا نشد.");

				user.UserRoles?.Clear();

				foreach (var roleId in roleIds.Distinct())
				{
					user.UserRoles.Add(new UserRole
					{
						UserId = userId,
						RoleId = roleId
					});
				}

				int affected = await _context.SaveChangesAsync();
				return op.ToSuccess("عملیات اختصاص نقش‌ها با موفقیت انجام شد.", affected);
			}
			catch (Exception ex)
			{
				return op.ToFail("اختصاص نقش‌ها انجام نشد. " + ex.Message);
			}
		}

		public async Task<List<int>> GetRoleIdsByUserId(Guid userId)
		{
			return await _context.UserRoles.Where(ur => ur.UserId == userId)
				.Select(ur => ur.RoleId).ToListAsync();
		}

		public async Task<List<Guid>> GetAccessibleUserIdsAsync(Guid currentUserId)
		{
			var currentUser = await _context.Users
				.Include(u => u.UserRoles)
				.FirstOrDefaultAsync(u => u.UserId == currentUserId);

			if (currentUser == null)
				return new List<Guid>();

			var currentUserName = currentUser.UserName;

			if (currentUserName.Equals("administrator", StringComparison.OrdinalIgnoreCase))
			{
				return await _context.Users
					.Select(u => u.UserId)
					.ToListAsync();
			}

			if (currentUserName.Equals("admin", StringComparison.OrdinalIgnoreCase))
			{
				var administratorId = Guid.Parse("66C85072-5FE5-4F08-A339-32491B37CFEC");

				return await _context.Users
					.Where(u => u.UserId != administratorId)
					.Select(u => u.UserId)
					.ToListAsync();
			}

			var currentRoleId = await _context.UserRoles
				.Where(ur => ur.UserId == currentUserId)
				.Select(ur => ur.RoleId)
				.FirstOrDefaultAsync();

			if (currentRoleId == 0)
				return new List<Guid> { currentUserId };

			var allRoleIds = new List<int> { currentRoleId };
			allRoleIds.AddRange(await GetAllChildRolesAsync(currentRoleId));

			var accessibleUserIds = await _context.UserRoles
				.Where(ur => allRoleIds.Contains(ur.RoleId))
				.Select(ur => ur.UserId)
				.Distinct()
				.ToListAsync();

			return accessibleUserIds;
		}

		private async Task<List<int>> GetAllChildRolesAsync(int parentRoleId)
		{
			var children = await _context.Roles
				.Where(r => r.ParentId == parentRoleId)
				.Select(r => r.RoleId)
				.ToListAsync();

			var all = new List<int>(children);
			foreach (var child in children)
			{
				all.AddRange(await GetAllChildRolesAsync(child));
			}

			return all;
		}

	}
}
