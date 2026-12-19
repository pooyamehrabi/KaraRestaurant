using Application.Organizations.Dtos;
using Application.Security.Dtos;
using Application.Security.Repositories;
using Application.Security.Services;
using Application.Services;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Organizations.Entities;
using Domain.Security.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
		private readonly IJwtService _jwtService;
		public UserRepository(ApplicationDbContext context, IMapper mapper, IJwtService jwtService)
        {
            _context = context;
            _mapper = mapper;
			_jwtService = jwtService;
		}
        public async Task<OperationResult<Guid>> AddNewUser(UserDto user)
        {
            OperationResult<Guid> op = new OperationResult<Guid>("Add New User");
            try
            {
                List<string> errors = new List<string>();

                if (await _context.Users.AnyAsync(x => x.UserName == user.UserName))
                    errors.Add("نام کاربری قبلاً ثبت شده است.");

                if (errors.Any())
                    return op.ToFail(string.Join(" ", errors));

                var passwordHasher = new PasswordHasher<User>();

                User u = new User
                {
                    UserId = Guid.NewGuid(),
                    PersonId = user.PersonId,
                    DisplayName = user.DisplayName,
                    IsActive = user.IsActive,
                    UserName = user.UserName,
                    TwoFactorEnabled = false,
                    LockedStartTime = user.LockedStartTime,
                    LockedEndTime = user.LockedEndTime,
                };

                u.PasswordHash = passwordHasher.HashPassword(u, user.Password);


                _context.Users.Add(u);
                await _context.SaveChangesAsync();
                return op.ToSuccess("عملیات با موفقیت انجام شد.", u.PersonId.Value);
            }
            catch (Exception ex)
            {
                return op.ToFail("عملیات ثبت انجام نشد." + ex.Message, Guid.Empty);
            }
        }

		public async Task<OperationResult<Guid>> AssignFunctionToUser(Guid userId, int functionId)
		{
			OperationResult<Guid> op = new OperationResult<Guid>("Assign Function To User");

			var user = await _context.Users.Include(u => u.UserFunctions)
		        .FirstOrDefaultAsync(u => u.UserId == userId);

			if (user == null)
				return op.ToFail("رکوردی پیدا نشد.", user.UserId);

			if (IsAdministrator(user))
				return op.ToFail("کاربر administrator قابل تغییر نیست.", userId);

			if (!user.UserFunctions.Any(f => f.FunctionId == functionId))
			{
				user.UserFunctions.Add(new UserFunction
				{
					UserId = userId,
					FunctionId = functionId
				});

				await _context.SaveChangesAsync();
			}

			return op.ToSuccess("عملیات با موفقیت انجام شد.", user.UserId);
		}

		public async Task<OperationResult<Guid>> AssignRoleToUser(Guid userId, int roleId)
		{
			OperationResult<Guid> op = new OperationResult<Guid>("Assign Role To User");

			var user = await _context.Users.Include(u => u.UserRoles)
				.FirstOrDefaultAsync(u => u.UserId == userId);

			if (user == null)
				return op.ToFail("کاربر پیدا نشد.", userId);

			if (IsAdministrator(user))
				return op.ToFail("کاربر administrator قابل تغییر نیست.", userId);

			if (user.UserRoles == null)
				user.UserRoles = new List<UserRole>();

			if (!user.UserRoles.Any(r => r.RoleId == roleId))
			{
				user.UserRoles.Add(new UserRole
				{
					UserId = userId,
					RoleId = roleId
				});

				await _context.SaveChangesAsync();
			}

			return op.ToSuccess("نقش با موفقیت اضافه شد.", user.UserId);
		}

		public async Task<OperationResult<Guid>> DeleteUser(Guid userId)
        {
            OperationResult<Guid> op = new OperationResult<Guid>("Delete User");

            try
            {
                var u = await _context.Users.FirstOrDefaultAsync(x => x.UserId == userId);
                if (u == null)
                {
                    return op.ToFail("موردی برای نمایش پیدا نشد", userId);
                }

				if (IsAdministrator(u))
					return op.ToFail("کاربر administrator قابل حذف نیست.", userId);

				_context.Users.Remove(u);
                await _context.SaveChangesAsync();
                return op.ToSuccess("عملیات با موفقیت انجام شد.", userId);
            }
            catch (Exception ex)
            {
                return op.ToFail("عملیات حذف انجام نشد." + ex.Message, userId);

            }
        }

        public async Task<List<UserDto>> GetAllUser()
        {
            var users = await _context.Users.AsNoTracking().Where(u => u.UserName.ToLower() != "administrator").Select(u => new UserDto
            {
                UserId = u.UserId,
                PersonId = u.PersonId,
                DisplayName = u.DisplayName,
                IsActive = u.IsActive,
                UserName = u.UserName,
                TwoFactorEnabled = u.TwoFactorEnabled,
                LockedStartTime = u.LockedStartTime,
                LockedEndTime = u.LockedEndTime,
            }).ToListAsync();


            return users;
        }

        public async Task<List<UserDto>> GetUserByFilter(UserFilterDto filter)
        {
            var q = _context.Users.AsNoTracking().Where(u => u.UserName.ToLower() != "administrator").AsQueryable();
			if (!string.IsNullOrWhiteSpace(filter.UserNameLike))
            {
                q = q.Where(x => x.UserName.Contains(filter.UserNameLike));
            }
            if (!string.IsNullOrWhiteSpace(filter.DisplayNameLike))
            {
                q = q.Where(x => x.DisplayName.Contains(filter.DisplayNameLike));
            }
            var dto = await q.ProjectTo<UserDto>(_mapper.ConfigurationProvider).ToListAsync();

            return dto;
        }

		public async Task<UserDto?> GetUserById(Guid userId)
		{
			var u = await _context.Users.Include(x => x.Person).FirstOrDefaultAsync(p => p.UserId == userId);

			if (u == null)
			{
				return null;
			}

			var dto = new UserDto
			{
				UserId = u.UserId,
				PersonId = u.PersonId,
				DisplayName = u.DisplayName,
				IsActive = u.IsActive,
				UserName = u.UserName,
				PersonName = u.Person?.PersonName ?? string.Empty,
				PersonFamily = u.Person?.PersonFamily ?? string.Empty,
				CardNo = u.Person?.CardNo ?? string.Empty
			};

			if (u.UserName.Equals("admin", StringComparison.OrdinalIgnoreCase))
			{
				dto.PersonId = u.PersonId;
			}

			return dto;
		}

		public async Task<OperationResult<Guid>> RemoveFunctionFromUser(Guid userId, int functionId)
		{
			OperationResult<Guid> op = new OperationResult<Guid>("Remove Function From User");

			var user = await _context.Users.Include(u => u.UserFunctions)
			.FirstOrDefaultAsync(u => u.UserId == userId);

			if (user == null)
				return op.ToFail("رکوردی پیدا نشد.", user.UserId);

			if (IsAdministrator(user))
				return op.ToFail("کاربر administrator قابل تغییر نیست.", userId);

			var relation = user.UserFunctions.FirstOrDefault(f => f.FunctionId == functionId);
			if (relation != null)
			{
				user.UserFunctions.Remove(relation);
				await _context.SaveChangesAsync();
			}

			return op.ToSuccess("عملیات با موفقیت انجام شد.", user.UserId);
		}

		public async Task<OperationResult<Guid>> RemoveRoleFromUser(Guid userId, int roleId)
		{
			OperationResult<Guid> op = new OperationResult<Guid>("Remove Role From User");

			var user = await _context.Users.Include(u => u.UserRoles)
				.FirstOrDefaultAsync(u => u.UserId == userId);

			if (user == null)
				return op.ToFail("کاربر پیدا نشد.", userId);

			if (IsAdministrator(user))
				return op.ToFail("کاربر administrator قابل تغییر نیست.", userId);

			if (user.UserRoles == null)
				return op.ToFail("این کاربر هیچ نقشی ندارد.", userId);

			var relation = user.UserRoles.FirstOrDefault(r => r.RoleId == roleId);
			if (relation != null)
			{
				user.UserRoles.Remove(relation);
				await _context.SaveChangesAsync();
			}

			return op.ToSuccess("نقش با موفقیت حذف شد.", user.UserId);
		}

		public async Task<OperationResult<Guid>> UpdateUser(UserDto user)
        {
			OperationResult<Guid> op = new OperationResult<Guid>("Update User");
			try
			{
				List<string> errors = new List<string>();

				if (await _context.Users.AnyAsync(x => x.UserName == user.UserName && x.UserId != user.UserId))
					errors.Add("نام کاربری قبلاً ثبت شده است.");

				Console.WriteLine("UserId From Front: " + user.UserId);
				var u = await _context.Users.FirstOrDefaultAsync(x => x.UserId == user.UserId);

				if (u == null)
					return op.ToFail("رکوردی پیدا نشد.", user.UserId);

				u.DisplayName = user.DisplayName;
				u.TwoFactorEnabled = user.TwoFactorEnabled;

				if (u.UserName.Equals("admin", StringComparison.OrdinalIgnoreCase))
				{
					u.PersonId = Guid.Parse("C2255E2B-1907-4EA2-958A-21AF7A3B2E24");
					u.IsActive = true;
				}
				if (u.UserName.Equals("administrator", StringComparison.OrdinalIgnoreCase))
				{
					u.PersonId = Guid.Parse("5C97A91E-2113-4B9B-8EF6-50AF542701BB");
					u.IsActive = true;
				}
				else
				{
					u.PersonId = user.PersonId;
					u.IsActive = user.IsActive;
				}

				if (!string.IsNullOrWhiteSpace(user.Password))
				{
					var passwordHasher = new PasswordHasher<User>();
					u.PasswordHash = passwordHasher.HashPassword(u, user.Password);
				}

				await _context.SaveChangesAsync();
				return op.ToSuccess("بروزرسانی با موفقیت انجام شد.", u.UserId);
			}
			catch (Exception ex)
			{
				return op.ToFail("عملیات بروزرسانی انجام نشد." + ex.Message, user.UserId);
			}
		}

		public async Task<OperationResult<LoginDto>> LoginAsync(string username, string password)
		{
			var op = new OperationResult<LoginDto>("Login");

			try
			{
				var user = await _context.Users
					.Include(u => u.UserRoles)
						.ThenInclude(ur => ur.Role)
					.FirstOrDefaultAsync(u => u.UserName == username);

				if (user == null)
					return op.ToFail("نام کاربری یا رمز عبور اشتباه است.");

				var hasher = new PasswordHasher<User>();
				var result = hasher.VerifyHashedPassword(user, user.PasswordHash, password);

				if (result == PasswordVerificationResult.Failed)
					return op.ToFail("نام کاربری یا رمز عبور اشتباه است.");

				var roles = user.UserRoles
					.Select(ur => new RoleDto { RoleName = ur.Role!.RoleName })
					.ToList();

				string token = _jwtService.GenerateToken(
					user.UserId,
					user.UserName,
					roles.Select(r => r.RoleName).ToList());

				var dto = new LoginDto
				{
					UserId = user.UserId,
					UserName = user.UserName,
					DisplayName = user.DisplayName,
					IsActive = user.IsActive,
					Roles = roles,
					Token = token
				};

				return op.ToSuccess("ورود موفق بود", dto);
			}
			catch (Exception ex)
			{
				return op.ToFail("خطای داخلی در ورود به سیستم. " + ex.Message);
			}
		}

		private bool IsAdministrator(User user) =>
			IsAdministratorName(user.UserName);

		private bool IsAdministratorName(string userName) =>
			userName.Equals("administrator", StringComparison.OrdinalIgnoreCase);

		public async Task<List<UserDto>> GetUsersByIdsAsync(List<Guid> userIds)
		{
			return await _context.Users
				.Where(u => userIds.Contains(u.UserId))
				.Include(u => u.Person)
				.Include(u => u.UserRoles)
					.ThenInclude(ur => ur.Role)
				.Select(u => new UserDto
				{
					UserId = u.UserId,
					PersonId = u.PersonId,
					DisplayName = u.DisplayName,
					IsActive = u.IsActive,
					UserName = u.UserName,
					TwoFactorEnabled = u.TwoFactorEnabled,
					LockedStartTime = u.LockedStartTime,
					LockedEndTime = u.LockedEndTime,
					PersonName = u.Person != null ? u.Person.PersonName : null,
					PersonFamily = u.Person != null ? u.Person.PersonFamily : null,
					CardNo = u.Person != null ? u.Person.CardNo : null,
					Roles = u.UserRoles
						.Select(ur => new RoleDto
						{
							RoleId = ur.Role.RoleId,
							RoleName = ur.Role.RoleName
						})
						.ToList()
				})
				.ToListAsync();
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
			foreach (var childRoleId in children)
			{
				all.AddRange(await GetAllChildRolesAsync(childRoleId));
			}

			return all;
		}

		public async Task<UserDto?> GetUserByPersonIdAsync(Guid personId)
		{
			return await _context.Users
				.Where(u => u.PersonId == personId)
				.ProjectTo<UserDto>(_mapper.ConfigurationProvider)
				.FirstOrDefaultAsync();
		}

	}
}
