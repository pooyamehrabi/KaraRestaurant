using Application.Security.Dtos;
using Application.Security.Repositories;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Security.Entities;
using Microsoft.EntityFrameworkCore;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Infrastructure.Persistence.Repositories
{
	public class FunctionRepository : IFunctionRepository
	{
		private readonly ApplicationDbContext _context;
		private readonly IMapper _mapper;
		public FunctionRepository(ApplicationDbContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}
		public async Task<OperationResult<int>> AddNewFunction(FunctionDto function)
		{
			OperationResult<int> op = new OperationResult<int>("Add New Function");
			try
			{
				List<string> errors = new List<string>();

				bool isDuplicate = await _context.Functions.AnyAsync(x => x.FunctionTitle == function.FunctionTitle &&
					(
						(function.ParentId == null && x.ParentId == null) ||
						(function.ParentId != null && x.ParentId == function.ParentId)
					)
				);

				if (isDuplicate)
				{
					errors.Add("نام منو قبلاً ثبت شده است.");
				}

				if (errors.Any())
					return op.ToFail(string.Join(" ", errors));

				Function f = new Function
				{
					FunctionTitle = function.FunctionTitle,
					ParentId = function.ParentId,
					Href = function.Href,
					IsActive = function.IsActive,
					IsMenu = function.IsMenu,
					Icon = function.Icon,
					Order = function.Order,
					Level = function.Level
				};

				_context.Functions.Add(f);
				await _context.SaveChangesAsync();
				return op.ToSuccess("عملیات با موفقیت انجام شد.", f.FunctionId);
			}
			catch (Exception ex)
			{
				return op.ToFail("عملیات ثبت انجام نشد." + ex.Message);
			}
		}

		public async Task<OperationResult<int>> DeleteFunction(int functionId)
		{
			OperationResult<int> op = new OperationResult<int>("Delete Function");

			try
			{
				var f = await _context.Functions.FirstOrDefaultAsync(x => x.FunctionId == functionId);
				if (f == null)
				{
					return op.ToFail("موردی برای نمایش پیدا نشد", functionId);
				}
				_context.Functions.Remove(f);
				await _context.SaveChangesAsync();
				return op.ToSuccess("عملیات با موفقیت انجام شد.", functionId);
			}
			catch (Exception ex)
			{
				return op.ToFail("عملیات حذف انجام نشد." + ex.Message, functionId);

			}
		}

		public async Task<List<FunctionDto>> GetAllFunction()
		{
			var functions = await _context.Functions.Select(r => new FunctionDto
			{
				FunctionId = r.FunctionId,
				ParentId = r.ParentId,
				FunctionTitle = r.FunctionTitle,
				Href = r.Href,
				IsActive = r.IsActive,
				IsMenu = r.IsMenu,
				Icon = r.Icon,
				Order = r.Order,
				Level = r.Level,
			}).ToListAsync();


			return functions;
		}

		public async Task<List<FunctionDto>> GetFunctionByFilter(FunctionFilterDto filter)
		{
			var q = _context.Functions.AsQueryable();
			if (!string.IsNullOrWhiteSpace(filter.FunctionTitleLike))
			{
				q = q.Where(x => x.FunctionTitle.Contains(filter.FunctionTitleLike));
			}
			var dto = await q.ProjectTo<FunctionDto>(_mapper.ConfigurationProvider).ToListAsync();

			return dto;
		}

		public async Task<FunctionDto?> GetFunctionById(int functionId)
		{
			var f = await _context.Functions.FirstOrDefaultAsync(f => f.FunctionId == functionId);

			if (f == null)
				return null;

			return new FunctionDto
			{
				FunctionId = f.FunctionId,
				ParentId = f.ParentId,
				FunctionTitle = f.FunctionTitle,
				Href = f.Href,
				IsActive = f.IsActive,
				IsMenu = f.IsMenu,
				Icon = f.Icon,
				Order = f.Order,
				Level = f.Level
			};
		}

		public async Task<OperationResult<int>> UpdateFunction(FunctionDto function)
		{
			OperationResult<int> op = new OperationResult<int>("Update Function");
			try
			{
				if (await _context.Functions.AnyAsync(x =>
					x.FunctionTitle == function.FunctionTitle &&
					x.FunctionId != function.FunctionId &&
					(
						(function.ParentId == null && x.ParentId == null) ||
						(function.ParentId != null && x.ParentId == function.ParentId)
					)
				))
				{
					return op.ToFail("نام منو قبلاً ثبت شده است.", function.FunctionId);
				}

				var f = await _context.Functions.FirstOrDefaultAsync(x => x.FunctionId == function.FunctionId);
				if (f == null)
					return op.ToFail("رکوردی پیدا نشد.", function.FunctionId);

				f.FunctionTitle = function.FunctionTitle;
				f.ParentId = function.ParentId;
				f.Href = function.Href;
				f.IsActive = function.IsActive;
				f.IsMenu = function.IsMenu;
				f.Icon = function.Icon;
				f.Order = function.Order;
				f.Level = function.Level;

				await _context.SaveChangesAsync();
				return op.ToSuccess("بروزرسانی با موفقیت انجام شد.", f.FunctionId);
			}
			catch (Exception ex)
			{
				return op.ToFail("عملیات بروزرسانی انجام نشد." + ex.Message, function.FunctionId);
			}
		}
		public async Task<List<int>> GetUserFunctionIdsAsync(Guid userId)
		{
			return await _context.UserFunctions
				.Where(x => x.UserId == userId)
				.Select(x => x.FunctionId)
				.ToListAsync();
		}

		public async Task<List<int>> GetRoleFunctionIdsAsync(List<int> roleIds)
		{
			return await _context.RoleFunctions
				.Where(x => roleIds.Contains(x.RoleId))
				.Select(x => x.FunctionId)
				.ToListAsync();
		}

		public async Task<List<FunctionAccessDto>> GetFunctionsByIdsAsync(List<int> functionIds)
		{
			return await _context.Functions
				.Where(f => functionIds.Contains(f.FunctionId) && f.IsActive && f.IsMenu)
				.OrderBy(f => f.Order)
				.Select(f => new FunctionAccessDto
				{
					FunctionId = f.FunctionId,
					ParentId = f.ParentId,
					FunctionTitle = f.FunctionTitle,
					Href = f.Href,
					Icon = f.Icon,
					Order = f.Order,
					IsMenu = f.IsMenu
				})
				.ToListAsync();
		}

		public async Task<List<FunctionAccessDto>> GetAllFunctionsAsync()
		{
			return await _context.Functions
				.Where(f => f.IsActive && f.IsMenu)
				.OrderBy(f => f.Order)
				.Select(f => new FunctionAccessDto
				{
					FunctionId = f.FunctionId,
					ParentId = f.ParentId,
					FunctionTitle = f.FunctionTitle,
					Href = f.Href,
					Icon = f.Icon,
					Order = f.Order,
					IsMenu = f.IsMenu
				})
				.ToListAsync();
		}

		public async Task<bool> HasUserDirectAccessAsync(Guid userId, string normalizedPath)
		{
			var hrefRawList = await _context
				.UserFunctions
				.AsNoTracking()
				.Where(uf => uf.UserId == userId &&
							 uf.Function != null &&
							 uf.Function.IsActive &&
							 !string.IsNullOrEmpty(uf.Function.Href))
				.Select(uf => uf.Function.Href)
				.ToListAsync();

			var hrefList = hrefRawList
				.Where(href => !string.IsNullOrWhiteSpace(href))
				.Select(href => href!.Trim().TrimEnd('/').ToLowerInvariant())
				.ToList();

			return hrefList.Any(href => normalizedPath.StartsWith(href, StringComparison.OrdinalIgnoreCase));
		}

		public async Task<bool> HasRoleAccessAsync(Guid userId, string normalizedPath)
		{
			var roleIds = await _context
				.UserRoles
				.AsNoTracking()
				.Where(ur => ur.UserId == userId)
				.Select(ur => ur.RoleId)
				.ToListAsync();

			if (!roleIds.Any())
				return false;

			var hrefRawList = await _context
				.RoleFunctions
				.AsNoTracking()
				.Where(rf => roleIds.Contains(rf.RoleId) &&
							 rf.Function != null &&
							 rf.Function.IsActive &&
							 !string.IsNullOrEmpty(rf.Function.Href))
				.Select(rf => rf.Function.Href)
				.ToListAsync();

			var hrefList = hrefRawList
				.Where(href => !string.IsNullOrWhiteSpace(href))
				.Select(href => href!.Trim().TrimEnd('/').ToLowerInvariant())
				.ToList();

			return hrefList.Any(href => normalizedPath.StartsWith(href, StringComparison.OrdinalIgnoreCase));
		}







	}
}
