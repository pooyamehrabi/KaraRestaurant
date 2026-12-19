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
	public class SupplierRepository : ISupplierRepository
	{
		private readonly ApplicationDbContext _context;
		private readonly IMapper _mapper;
		public SupplierRepository(ApplicationDbContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}
		public async Task<OperationResult<int>> AddNewSupplier(SupplierDto supplier)
		{
			OperationResult<int> op = new OperationResult<int>("Add New Supplier");
			try
			{
				List<string> errors = new List<string>();

				if (await _context.Suppliers.AnyAsync(x => x.SupplierName == supplier.SupplierName))
					errors.Add("نام تامین کننده قبلاً ثبت شده است.");

				if (errors.Any())
					return op.ToFail(string.Join(" ", errors));

				Supplier s = new Supplier
				{
					SupplierName = supplier.SupplierName,
					ContactPerson = supplier.ContactPerson,
					PhoneNo = supplier.PhoneNo,
					Email = supplier.Email,
					Address = supplier.Address
				};
				_context.Suppliers.Add(s);
				await _context.SaveChangesAsync();
				return op.ToSuccess("عملیات با موفقیت انجام شد.", s.SupplierId);
			}
			catch (Exception ex)
			{
				return op.ToFail("عملیات ثبت انجام نشد." + ex.Message);
			}
		}

		public async Task<OperationResult<int>> DeleteSupplier(int supplierId)
		{
			OperationResult<int> op = new OperationResult<int>("Delete Supplier");

			try
			{
				var s = await _context.Suppliers.AsNoTracking().FirstOrDefaultAsync(x => x.SupplierId == supplierId);
				if (s == null)
				{
					return op.ToFail("موردی برای نمایش پیدا نشد", supplierId);
				}

				bool hasReceipt = await _context.Receipts.AnyAsync(x => x.SupplierId == supplierId);

				if (hasReceipt)
				{
					return op.ToFail("این تامین کننده در رسید ورود کالا استفاده شده است و قابل حذف نیست.", supplierId);
				}

				_context.Suppliers.Remove(s);
				await _context.SaveChangesAsync();
				return op.ToSuccess("عملیات با موفقیت انجام شد.", supplierId);
			}
			catch (Exception ex)
			{
				return op.ToFail("عملیات حذف انجام نشد." + ex.Message, supplierId);

			}
		}

		public async Task<List<SupplierDto>> GetAllSupplier()
		{
			var supplier = await _context.Suppliers.Select(s => new SupplierDto
			{
				SupplierId = s.SupplierId,
				SupplierName = s.SupplierName,
				ContactPerson = s.ContactPerson,
				PhoneNo = s.PhoneNo,
				Email = s.Email,
				Address = s.Address
			}).ToListAsync();

			return supplier;
		}

		public async Task<List<SupplierDto>> GetSupplierByFilter(SupplierFilterDto filter)
		{
			var s = _context.Suppliers.AsQueryable();
			if (!string.IsNullOrWhiteSpace(filter.SupplierNameLike))
			{
				s = s.Where(x => x.SupplierName.Contains(filter.SupplierNameLike));
			}
			var dto = await s.ProjectTo<SupplierDto>(_mapper.ConfigurationProvider).ToListAsync();

			return dto;
		}

		public async Task<SupplierDto?> GetSupplierById(int supplierId)
		{
			var s = await _context.Suppliers.FirstOrDefaultAsync(x => x.SupplierId == supplierId);

			if (s == null)
				return null;

			return new SupplierDto
			{
				SupplierId = s.SupplierId,
				SupplierName = s.SupplierName,
				ContactPerson = s.ContactPerson,
				PhoneNo = s.PhoneNo,
				Email = s.Email,
				Address = s.Address
			};
		}

		public async Task<OperationResult<int>> UpdateSupplier(SupplierDto supplier)
		{
			OperationResult<int> op = new OperationResult<int>("Update Supplier");
			try
			{
				List<string> errors = new List<string>();

				if (await _context.Suppliers.AnyAsync(x => x.SupplierName == supplier.SupplierName && x.SupplierId != supplier.SupplierId))
					errors.Add("نام تامین کننده قبلاً ثبت شده است.");

				if (errors.Any())
					return op.ToFail(string.Join(" ", errors), supplier.SupplierId);

				var s = await _context.Suppliers.FirstOrDefaultAsync(x => x.SupplierId == supplier.SupplierId);

				if (s == null)
					return op.ToFail("رکوردی پیدا نشد.", supplier.SupplierId);

				s.SupplierName = supplier.SupplierName;
				s.ContactPerson = supplier.ContactPerson;
				s.PhoneNo = supplier.PhoneNo;
				s.Email = supplier.Email;
				s.Address = supplier.Address;
				await _context.SaveChangesAsync();
				return op.ToSuccess("بروزرسانی با موفقیت انجام شد.", s.SupplierId);
			}
			catch (Exception ex)
			{
				return op.ToFail("عملیات بروزرسانی انجام نشد." + ex.Message, supplier.SupplierId);
			}
		}
	}
}
