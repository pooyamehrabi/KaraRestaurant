using Application.Inventory.Dtos;
using Application.Inventory.Repositories;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Domain.Inventory.Entities;
using Microsoft.EntityFrameworkCore;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Infrastructure.Persistence.Repositories
{
	public class ItemRepository : IItemRepository
	{
		private readonly ApplicationDbContext _context;
		private readonly IMapper _mapper;
		public ItemRepository(ApplicationDbContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}
		public async Task<OperationResult<int>> AddNewItem(ItemDto item)
		{
			OperationResult<int> op = new OperationResult<int>("Add New Item");
			try
			{
				List<string> errors = new List<string>();

				if (await _context.Items.AnyAsync(x => x.ItemName == item.ItemName))
					errors.Add("نام کالا قبلاً ثبت شده است.");

				if (errors.Any())
					return op.ToFail(string.Join(" ", errors));

				Item i = new Item
				{
					ItemName = item.ItemName,
					Amount = item.Amount,
					Unit = item.Unit,
					Calories = item.Calories,
					Description = item.Description,
					IsActive = item.IsActive
				};
				_context.Items.Add(i);
				await _context.SaveChangesAsync();
				return op.ToSuccess("عملیات با موفقیت انجام شد.", i.ItemId);
			}
			catch (Exception ex)
			{
				return op.ToFail("عملیات ثبت انجام نشد." + ex.Message);
			}
		}

		public async Task<OperationResult<int>> DeleteItem(int itemId)
		{
			OperationResult<int> op = new OperationResult<int>("Delete Item");

			try
			{
				var i = await _context.Items.AsNoTracking().FirstOrDefaultAsync(x => x.ItemId == itemId);
				if (i == null)
				{
					return op.ToFail("موردی برای نمایش پیدا نشد", itemId);
				}

				bool hasReceiptDetail = await _context.ReceiptDetails.AnyAsync(p => p.ItemId == itemId);

				if (hasReceiptDetail)
				{
					return op.ToFail("این کالا در رسید ورود کالا استفاده شده است و قابل حذف نیست.", itemId);
				}

				bool hasRemittanceDetail = await _context.RemittanceDetails.AnyAsync(r => r.ItemId == itemId);

				if (hasRemittanceDetail)
				{
					return op.ToFail("این کالا در رسید خروج کالا استفاده شده است و قابل حذف نیست.", itemId);
				}

				bool hasFoodItem = await _context.FoodItems.AnyAsync(r => r.ItemId == itemId);

				if (hasFoodItem)
				{
					return op.ToFail("این کالا در اقلام غذا استفاده شده است و قابل حذف نیست.", itemId);
				}

				_context.Items.Remove(i);
				await _context.SaveChangesAsync();
				return op.ToSuccess("عملیات با موفقیت انجام شد.", itemId);
			}
			catch (Exception ex)
			{
				return op.ToFail("عملیات حذف انجام نشد." + ex.Message, itemId);

			}
		}

		public async Task<List<ItemDto>> GetAllItem()
		{
			var item = await _context.Items.Select(i => new ItemDto
			{
				ItemId = i.ItemId,
				ItemName = i.ItemName,
				Amount = i.Amount,
				Unit = i.Unit,
				Calories = i.Calories,
				Description = i.Description,
				IsActive = i.IsActive
			}).ToListAsync();

			return item;
		}

		public async Task<List<ItemDto>> GetItemByFilter(ItemFilterDto filter)
		{
			var i = _context.Items.AsQueryable();
			if (!string.IsNullOrWhiteSpace(filter.ItemNameLike))
			{
				i = i.Where(x => x.ItemName.Contains(filter.ItemNameLike));
			}
			var dto = await i.ProjectTo<ItemDto>(_mapper.ConfigurationProvider).ToListAsync();

			return dto;
		}

		public async Task<ItemDto?> GetItemById(int itemId)
		{
			var i = await _context.Items.FirstOrDefaultAsync(x => x.ItemId == itemId);

			if (i == null)
				return null;

			return new ItemDto
			{
				ItemId = i.ItemId,
				ItemName = i.ItemName,
				Amount = i.Amount,
				Unit = i.Unit,
				Calories = i.Calories,
				Description = i.Description,
				IsActive = i.IsActive
			};
		}

		public async Task<OperationResult<int>> UpdateItem(ItemDto item)
		{
			OperationResult<int> op = new OperationResult<int>("Update Item");
			try
			{
				List<string> errors = new List<string>();

				if (await _context.Items.AnyAsync(x => x.ItemName == item.ItemName && x.ItemId != item.ItemId))
					errors.Add("نام کالا قبلاً ثبت شده است.");

				if (errors.Any())
					return op.ToFail(string.Join(" ", errors), item.ItemId);

				var i = await _context.Items.FirstOrDefaultAsync(x => x.ItemId == item.ItemId);

				if (i == null)
					return op.ToFail("رکوردی پیدا نشد.", item.ItemId);

				i.ItemName = item.ItemName;
				i.Amount = item.Amount;
				i.Unit = item.Unit;
				i.Calories = item.Calories;
				i.Description = item.Description;
				i.IsActive = item.IsActive;
				await _context.SaveChangesAsync();
				return op.ToSuccess("بروزرسانی با موفقیت انجام شد.", i.ItemId);
			}
			catch (Exception ex)
			{
				return op.ToFail("عملیات بروزرسانی انجام نشد." + ex.Message, item.ItemId);
			}
		}
	}
}
