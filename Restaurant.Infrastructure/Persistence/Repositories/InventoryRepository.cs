using Application.Inventory.Dtos;
using Application.Inventory.Repositories;
using Application.Organizations.Dtos;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Inventory.Entities;
using Domain.Organizations.Entities;
using Microsoft.EntityFrameworkCore;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Infrastructure.Persistence.Repositories
{
	public class InventoryRepository : IInventoryRepository
	{
		private readonly ApplicationDbContext _context;
		private readonly IMapper _mapper;
		public InventoryRepository(ApplicationDbContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}
		public async Task<OperationResult<int>> AddNewInventory(InventoryDto inventory)
		{
			OperationResult<int> op = new OperationResult<int>("Add New Inventory");
			try
			{
				List<string> errors = new List<string>();

				if (await _context.Inventories.AnyAsync(x => x.InventoryName == inventory.InventoryName && x.ParentId == inventory.ParentId))
					errors.Add("نام انبار قبلاً ثبت شده است.");

				if (errors.Any())
					return op.ToFail(string.Join(" ", errors));

				Inventory i = new Inventory
				{
					InventoryName = inventory.InventoryName,
					OrganizationId = inventory.OrganizationId,
					ParentId = inventory.ParentId,
					IsCentral = inventory.IsCentral,
					IsActive = inventory.IsActive
				};
				_context.Inventories.Add(i);
				await _context.SaveChangesAsync();
				return op.ToSuccess("عملیات با موفقیت انجام شد.", i.InventoryId);
			}
			catch (Exception ex)
			{
				return op.ToFail("عملیات ثبت انجام نشد." + ex.Message);
			}
		}

		public async Task<OperationResult<int>> DeleteInventory(int inventoryId)
		{
			OperationResult<int> op = new OperationResult<int>("Delete Inventory");

			try
			{
				var i = await _context.Inventories.AsNoTracking().FirstOrDefaultAsync(x => x.InventoryId == inventoryId);
				if (i == null)
				{
					return op.ToFail("موردی برای نمایش پیدا نشد", inventoryId);
				}

				bool hasReceipt = await _context.Receipts.AnyAsync(p => p.InventoryId == inventoryId);

				if (hasReceipt)
				{
					return op.ToFail("این انبار دارای رسید ورود کالا می باشد و قابل حذف نیست.", inventoryId);
				}

				bool hasRemittance = await _context.Remittances.AnyAsync(r => r.InventoryId == inventoryId);

				if (hasRemittance)
				{
					return op.ToFail("این انبار دارای رسید خروج کالا می باشد و قابل حذف نیست.", inventoryId);
				}

				_context.Inventories.Remove(i);
				await _context.SaveChangesAsync();
				return op.ToSuccess("عملیات با موفقیت انجام شد.", inventoryId);
			}
			catch (Exception ex)
			{
				return op.ToFail("عملیات حذف انجام نشد." + ex.Message, inventoryId);

			}
		}

		public async Task<List<InventoryDto>> GetAllInventory()
		{
			var inventory = await _context.Inventories.Select(i => new InventoryDto
			{
				InventoryId = i.InventoryId,
				OrganizationId = i.OrganizationId,
				OrganizationName = i.Organization.OrganizationName,
				InventoryName = i.InventoryName,
				ParentId = i.ParentId,
				IsCentral = i.IsCentral,
				IsActive = i.IsActive
			}).ToListAsync();

			return inventory;
		}

		public async Task<List<InventoryDto>> GetInventoryByFilter(InventoryFilterDto filter)
		{
			var i = _context.Inventories.AsQueryable();
			if (filter.InventoryIdLike.HasValue)
			{
				i = i.Where(x => x.InventoryId == filter.InventoryIdLike.Value);
			}
			if (!string.IsNullOrWhiteSpace(filter.InventoryNameLike))
			{
				i = i.Where(x => x.InventoryName.Contains(filter.InventoryNameLike));
			}
			var dto = await i.ProjectTo<InventoryDto>(_mapper.ConfigurationProvider).ToListAsync();

			return dto;
		}

		public async Task<InventoryDto?> GetInventoryById(int inventoryId)
		{
			var i = await _context.Inventories.Include(x => x.Organization).FirstOrDefaultAsync(x => x.InventoryId == inventoryId);

			if (i == null)
				return null;

			return new InventoryDto
			{
				InventoryId = i.InventoryId,
				InventoryName = i.InventoryName,
				OrganizationId = i.OrganizationId,
				OrganizationName = i.Organization.OrganizationName,
				ParentId = i.ParentId,
				IsCentral = i.IsCentral,
				IsActive = i.IsActive
			};
		}

		public async Task<OperationResult<int>> UpdateInventory(InventoryDto inventory)
		{
			OperationResult<int> op = new OperationResult<int>("Update Inventory");
			try
			{
				List<string> errors = new List<string>();

				if (await _context.Inventories.AnyAsync(x => x.InventoryName == inventory.InventoryName && x.ParentId == inventory.ParentId && x.InventoryId != inventory.InventoryId))
					errors.Add("نام انبار قبلاً ثبت شده است.");

				if (errors.Any())
					return op.ToFail(string.Join(" ", errors), inventory.InventoryId);

				var i = await _context.Inventories.FirstOrDefaultAsync(x => x.InventoryId == inventory.InventoryId);

				if (i == null)
					return op.ToFail("رکوردی پیدا نشد.", inventory.InventoryId);

				i.InventoryName = inventory.InventoryName;
				i.OrganizationId = inventory.OrganizationId;
				i.ParentId = inventory.ParentId;
				i.IsCentral = inventory.IsCentral;
				i.IsActive = inventory.IsActive;
				await _context.SaveChangesAsync();
				return op.ToSuccess("بروزرسانی با موفقیت انجام شد.", i.InventoryId);
			}
			catch (Exception ex)
			{
				return op.ToFail("عملیات بروزرسانی انجام نشد." + ex.Message, inventory.InventoryId);
			}
		}
	}
}
