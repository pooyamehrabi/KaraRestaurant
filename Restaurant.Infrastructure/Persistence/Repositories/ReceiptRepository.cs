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
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Restaurant.Infrastructure.Persistence.Repositories
{
	public class ReceiptRepository : IReceiptRepository
	{
		private readonly ApplicationDbContext _context;
		private readonly IMapper _mapper;
		public ReceiptRepository(ApplicationDbContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}
		public async Task<OperationResult<Guid>> AddNewReceiptWithDetails(ReceiptWithDetailsDto receipt)
		{
			OperationResult<Guid> op = new OperationResult<Guid>("Add New Receipt with Details");
			using var transaction = await _context.Database.BeginTransactionAsync();
			try
			{
				List<string> errors = new List<string>();

				if (await _context.Receipts.AnyAsync(x => x.ReceiptNo == receipt.ReceiptNo && x.SupplierId == receipt.SupplierId))
					errors.Add("این شماره سند با این تامین کننده قبلاً ثبت شده است.");

				if (errors.Any())
					return op.ToFail(string.Join(" ", errors));

				var r = new Receipt
				{
					ReceiptId = Guid.NewGuid(),
					InventoryId = receipt.InventoryId,
					SupplierId = receipt.SupplierId,
					DocumentTypeId = receipt.DocumentTypeId,
					ReceiptNo = receipt.ReceiptNo,
					ReceiptDate = receipt.ReceiptDate,
					Description = receipt.Description,
					ReceiptDetails = receipt.receiptDetailDtos.Select(d => new ReceiptDetail
					{
						ItemId = d.ItemId,
						Amount = d.Amount,
						Unit = d.Unit,
						Description = d.Description
					}).ToList()
				};

				_context.Receipts.Add(r);
				await _context.SaveChangesAsync();

				await transaction.CommitAsync();

				return op.ToSuccess("رسید و جزئیات آن با موفقیت ثبت شد.", receipt.ReceiptId);
			}
			catch (Exception ex)
			{
				await transaction.RollbackAsync();
				return op.ToFail("عملیات ثبت انجام نشد: " + ex.Message);
			}
		}

		public async Task<OperationResult<Guid>> DeleteReceipt(Guid receiptId)
		{
			OperationResult<Guid> op = new OperationResult<Guid>("Delete Receipt");

			try
			{
				var r = await _context.Receipts.AsNoTracking().FirstOrDefaultAsync(x => x.ReceiptId == receiptId);
				if (r == null)
				{
					return op.ToFail("موردی برای نمایش پیدا نشد", receiptId);
				}

				bool hasReceiptDetail = await _context.ReceiptDetails.AnyAsync(p => p.ReceiptId == receiptId);

				if (hasReceiptDetail)
				{
					return op.ToFail("این رسید دارای کالاهایی است که وارد انبار شده است و قابل حذف نیست.", receiptId);
				}

				_context.Receipts.Remove(r);
				await _context.SaveChangesAsync();
				return op.ToSuccess("عملیات با موفقیت انجام شد.", receiptId);
			}
			catch (Exception ex)
			{
				return op.ToFail("عملیات حذف انجام نشد." + ex.Message, receiptId);

			}
		}

		private async Task<OperationResult<int>> DeleteReceiptDetailInternal(Guid receiptId, int receiptDetailsId)
		{
			OperationResult<int> op = new OperationResult<int>("Delete Receipt Detail Internal");
			var rd = await _context.ReceiptDetails
				.Include(d => d.Receipt)
				.FirstOrDefaultAsync(x => x.ReceiptId == receiptId && x.ReceiptDetailsId == receiptDetailsId);

			if (rd == null)
				return op.ToFail("موردی یافت نشد.", receiptDetailsId);

			var itemId = rd.ItemId;
			var inventoryId = rd.Receipt.InventoryId;

			var totalIn = await _context.ReceiptDetails
				.Include(d => d.Receipt)
				.Where(d => d.ItemId == itemId
							&& d.Receipt.InventoryId == inventoryId) 
				.SumAsync(d => d.Amount);

			var totalOut = await _context.RemittanceDetails
				.Include(d => d.Remittance)
				.Where(d => d.ItemId == itemId
							&& d.Remittance.InventoryId == inventoryId)
				.SumAsync(d => d.Amount);

			var currentAmount = totalIn - totalOut;

			if (currentAmount < 0)
				return op.ToFail("موجودی کافی برای حذف این کالا در این انبار وجود ندارد.", receiptDetailsId);

			_context.ReceiptDetails.Remove(rd);
			return op.ToSuccess("جزئیات با موفقیت حذف شد.", receiptDetailsId);
		}


		public async Task<OperationResult<int>> DeleteReceiptDetails(Guid receiptId, int receiptDetailsId)
		{
			var op = await DeleteReceiptDetailInternal(receiptId, receiptDetailsId);
			if (!op.Success)
				return op;

			await _context.SaveChangesAsync();
			return op;
		}

		public async Task<List<ReceiptWithDetailsDto>> GetAllReceiptWithDetails()
		{
			var receipts = await _context.Receipts
				.Include(r => r.ReceiptDetails) 
				.ProjectTo<ReceiptWithDetailsDto>(_mapper.ConfigurationProvider)
				.ToListAsync();

			return receipts;
		}

		public async Task<List<ReceiptDto>> GetReceiptByFilter(ReceiptFilterDto filter)
		{
			var r = _context.Receipts.AsQueryable();
			
			if (!string.IsNullOrWhiteSpace(filter.InventoryNameLike))
			{
				r = r.Where(x => x.Inventory.InventoryName.Contains(filter.InventoryNameLike));
			}
			if (!string.IsNullOrWhiteSpace(filter.SupplierNameLike))
			{
				r = r.Where(x => x.Supplier.SupplierName.Contains(filter.SupplierNameLike));
			}
			if (!string.IsNullOrWhiteSpace(filter.DocumentTypeNameLike))
			{
				r = r.Where(x => x.DocumentType.DocumentTypeName.Contains(filter.DocumentTypeNameLike));
			}
			if (filter.ReceiptNoLike.HasValue)
			{
				r = r.Where(x => x.ReceiptNo == filter.ReceiptNoLike.Value);
			}
			if (filter.ReceiptDateLike.HasValue)
			{
				var targetDate = filter.ReceiptDateLike.Value.Date;

				r = r.Where(x =>
					x.ReceiptDate.HasValue &&
					x.ReceiptDate.Value.Date == targetDate
				);
			}
			var dto = await r.ProjectTo<ReceiptDto>(_mapper.ConfigurationProvider).ToListAsync();

			return dto;
		}

		public async Task<ReceiptWithDetailsDto?> GetReceiptWithDetailsById(Guid receiptId)
		{
			var entity = await _context.Receipts
				.Include(r => r.ReceiptDetails)
				.FirstOrDefaultAsync(x => x.ReceiptId == receiptId);

			if (entity == null)
				return null;

			return _mapper.Map<ReceiptWithDetailsDto>(entity);
		}

		public async Task<OperationResult<Guid>> UpdateReceiptWithDetails(ReceiptWithDetailsDto receipt)
		{
			OperationResult<Guid> op = new OperationResult<Guid>("Update Receipt with Details");

			using var transaction = await _context.Database.BeginTransactionAsync();

			try
			{
				if (await _context.Receipts.AnyAsync(x =>
					x.ReceiptNo == receipt.ReceiptNo &&
					x.SupplierId == receipt.SupplierId &&
					x.ReceiptId != receipt.ReceiptId))
				{
					return op.ToFail("این شماره سند با این تامین کننده قبلاً ثبت شده است.", receipt.ReceiptId);
				}

				var receiptEntity = await _context.Receipts
					.Include(r => r.ReceiptDetails)
					.FirstOrDefaultAsync(r => r.ReceiptId == receipt.ReceiptId);

				if (receiptEntity == null)
					return op.ToFail("رکوردی پیدا نشد.", receipt.ReceiptId);

				receiptEntity.InventoryId = receipt.InventoryId;
				receiptEntity.SupplierId = receipt.SupplierId;
				receiptEntity.DocumentTypeId = receipt.DocumentTypeId;
				receiptEntity.ReceiptNo = receipt.ReceiptNo;
				receiptEntity.ReceiptDate = receipt.ReceiptDate;
				receiptEntity.Description = receipt.Description;

				var existingDetails = receiptEntity.ReceiptDetails.ToList();
				var newDetails = receipt.receiptDetailDtos ?? new List<ReceiptDetailDto>();

				foreach (var detailDto in newDetails)
				{
					var existing = existingDetails
						.FirstOrDefault(d => d.ReceiptDetailsId == detailDto.ReceiptDetailsId);

					if (existing != null)
					{
						existing.ItemId = detailDto.ItemId;
						existing.Amount = detailDto.Amount;
						existing.Unit = detailDto.Unit;
						existing.Description = detailDto.Description;
					}
					else
					{
						receiptEntity.ReceiptDetails.Add(new ReceiptDetail
						{
							ItemId = detailDto.ItemId,
							Amount = detailDto.Amount,
							Unit = detailDto.Unit,
							Description = detailDto.Description,
							ReceiptId = receipt.ReceiptId
						});
					}
				}

				var toRemove = existingDetails
					.Where(dbDetail => !newDetails
						.Any(receiptDetail => receiptDetail.ReceiptDetailsId == dbDetail.ReceiptDetailsId))
					.ToList();

				foreach (var removeDetail in toRemove)
				{
					var deleteOp = await DeleteReceiptDetailInternal(receipt.ReceiptId, removeDetail.ReceiptDetailsId);
					if (!deleteOp.Success)
					{
						await transaction.RollbackAsync();
						return op.ToFail(deleteOp.Message, receipt.ReceiptId);
					}
				}

				await _context.SaveChangesAsync();
				await transaction.CommitAsync();

				return op.ToSuccess("رسید و جزئیات با موفقیت بروزرسانی شد.", receiptEntity.ReceiptId);
			}
			catch (Exception ex)
			{
				await transaction.RollbackAsync();
				return op.ToFail("عملیات بروزرسانی انجام نشد. " + ex.Message, receipt.ReceiptId);
			}
		}

		public async Task<List<ReceiptDetailDto>> GetReceiptDetailsByFilter(ReceiptDetailsFilterDto filter)
		{
			var rd = _context.ReceiptDetails.AsQueryable();

			if (!string.IsNullOrWhiteSpace(filter.ItemNameLike))
			{
				rd = rd.Where(x => x.Item.ItemName.Contains(filter.ItemNameLike));
			}
			if (!string.IsNullOrWhiteSpace(filter.UnitLike))
			{
				rd = rd.Where(x => x.Unit.Contains(filter.UnitLike));
			}
			var dto = await rd.ProjectTo<ReceiptDetailDto>(_mapper.ConfigurationProvider).ToListAsync();

			return dto;
		}
	}
}
