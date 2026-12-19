using Application.Organizations.Dtos;
using Application.Security.Dtos;
using Application.Security.Repositories;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Organizations.Entities;
using Domain.Security.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Infrastructure.Persistence.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;
        public RoleRepository(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<OperationResult<int>> AddNewRole(RoleDto role)
        {
            OperationResult<int> op = new OperationResult<int>("Add New Role");
            try
            {
                List<string> errors = new List<string>();

                if (await _context.Roles.AnyAsync(x => x.RoleName == role.RoleName))
                    errors.Add("نام نقش قبلاً ثبت شده است.");

                if (errors.Any())
                    return op.ToFail(string.Join(" ", errors));

                Role r = new Role
                {
                    RoleName = role.RoleName,
                    Description = role.Description,
                    ParentId = role.ParentId,
                    IsManagementRole = role.IsManagementRole
                };

                _context.Roles.Add(r);
                await _context.SaveChangesAsync();
                return op.ToSuccess("عملیات با موفقیت انجام شد.", r.RoleId);
            }
            catch (Exception ex)
            {
                return op.ToFail("عملیات ثبت انجام نشد." + ex.Message);
            }
        }

		public async Task<OperationResult<int>> AssignFunctionToRole(int roleId, int functionId)
		{
			OperationResult<int> op = new OperationResult<int>("Assign Function To Role");

			var role = await _context.Roles.Include(r => r.RoleFunctions)
				.FirstOrDefaultAsync(r => r.RoleId == roleId);

			if (role == null)
				return op.ToFail("رکوردی پیدا نشد.", roleId);

			if (role.RoleFunctions == null)
				role.RoleFunctions = new List<RoleFunction>();

			if (!role.RoleFunctions.Any(f => f.FunctionId == functionId))
			{
				role.RoleFunctions.Add(new RoleFunction
				{
					RoleId = roleId,
					FunctionId = functionId
				});

				await _context.SaveChangesAsync();
			}

			return op.ToSuccess("عملیات با موفقیت انجام شد.", role.RoleId);
		}

		public async Task<OperationResult<int>> DeleteRole(int roleId)
        {
            OperationResult<int> op = new OperationResult<int>("Delete Role");

            try
            {
                var r = await _context.Roles.AsNoTracking().FirstOrDefaultAsync(x => x.RoleId == roleId);
                if (r == null)
                {
                    return op.ToFail("موردی برای نمایش پیدا نشد", roleId);
                }

				bool hasUsers = await _context.UserRoles.AnyAsync(x => x.RoleId == roleId);

				if (hasUsers)
				{
					return op.ToFail("این نقش به یک یا چند کاربر اختصاص یافته است و قابل حذف نیست.", roleId);
				}

				bool hasChildRoles = await _context.Roles.AnyAsync(x => x.ParentId == roleId);

				if (hasChildRoles)
				{
					return op.ToFail("این نقش والد یک یا چند نقش دیگر است و قابل حذف نیست.", roleId);
				}

				_context.Roles.Remove(r);
                await _context.SaveChangesAsync();
                return op.ToSuccess("عملیات با موفقیت انجام شد.", roleId);
            }
			catch (Exception ex)
            {
                return op.ToFail("عملیات حذف انجام نشد." + ex.Message, roleId);

            }
        }

        public async Task<List<RoleDto>> GetAllRole()
        {
            var roles = await _context.Roles.AsNoTracking().Select(r => new RoleDto
            {
                RoleId = r.RoleId,
                RoleName = r.RoleName,
                Description = r.Description,
                ParentId = r.ParentId,
                IsManagementRole = r.IsManagementRole,
            }).ToListAsync();


            return roles;
        }

        public async Task<List<RoleDto>> GetRoleByFilter(RoleFilterDto filter)
        {
            var q = _context.Roles.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(filter.RoleNameLike))
            {
                q = q.Where(x => x.RoleName.Contains(filter.RoleNameLike));
            }
            var dto = await q.ProjectTo<RoleDto>(_mapper.ConfigurationProvider).ToListAsync();

            return dto;
        }

		public async Task<RoleDto?> GetRoleById(int roleId)
		{
			var r = await _context.Roles.FirstOrDefaultAsync(r => r.RoleId == roleId);

			if (r == null)
				return null;

			return new RoleDto
			{
				RoleId = r.RoleId,
                RoleName = r.RoleName,
                Description = r.Description,
                ParentId = r.ParentId,
                IsManagementRole = r.IsManagementRole

			};
		}

		public async Task<OperationResult<int>> RemoveFunctionFromRole(int roleId, int functionId)
		{
			OperationResult<int> op = new OperationResult<int>("Remove Function From Role");

			var role = await _context.Roles.Include(r => r.RoleFunctions)
				.FirstOrDefaultAsync(r => r.RoleId == roleId);

			if (role == null)
				return op.ToFail("رکوردی پیدا نشد.", roleId);

			if (role.RoleFunctions == null)
				role.RoleFunctions = new List<RoleFunction>();

			var relation = role.RoleFunctions.FirstOrDefault(f => f.FunctionId == functionId);
			if (relation != null)
			{
				role.RoleFunctions.Remove(relation);
				await _context.SaveChangesAsync();
			}

			return op.ToSuccess("عملیات با موفقیت انجام شد.", role.RoleId);
		}

		public async Task<OperationResult<int>> UpdateRole(RoleDto role)
        {
            OperationResult<int> op = new OperationResult<int>("Update Role");
            try
            {
                List<string> errors = new List<string>();

                if (await _context.Roles.AnyAsync(x => x.RoleName == role.RoleName && x.RoleId != role.RoleId))
                    errors.Add("نام نقش قبلاً ثبت شده است.");

                var r = await _context.Roles.FirstOrDefaultAsync(x => x.RoleId == role.RoleId);

                if (r == null)
                    return op.ToFail("رکوردی پیدا نشد.", role.RoleId);

                r.RoleName = role.RoleName;
                r.Description = role.Description;
                r.ParentId = role.ParentId;
                r.IsManagementRole = role.IsManagementRole;

                await _context.SaveChangesAsync();
                return op.ToSuccess("بروزرسانی با موفقیت انجام شد.", r.RoleId);
            }
            catch (Exception ex)
            {
                return op.ToFail("عملیات بروزرسانی انجام نشد." + ex.Message, role.RoleId);
            }
        }
    }
}
