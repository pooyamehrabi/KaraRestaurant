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
	public class DocumentTypeRepository : IDocumentTypeRepository
	{
		private readonly ApplicationDbContext _context;
		private readonly IMapper _mapper;
		public DocumentTypeRepository(ApplicationDbContext context, IMapper mapper)
		{
			_context = context;
			_mapper = mapper;
		}
		public async Task<OperationResult<int>> AddNewDocumentType(DocumentTypeDto documentType)
		{
			OperationResult<int> op = new OperationResult<int>("Add New DocumentType");
			try
			{
				List<string> errors = new List<string>();

				if (await _context.DocumentTypes.AnyAsync(x => x.DocumentTypeName == documentType.DocumentTypeName))
					errors.Add("نام سند قبلاً ثبت شده است.");

				if (errors.Any())
					return op.ToFail(string.Join(" ", errors));

				DocumentType d = new DocumentType
				{
					DocumentTypeName = documentType.DocumentTypeName,
				};
				_context.DocumentTypes.Add(d);
				await _context.SaveChangesAsync();
				return op.ToSuccess("عملیات با موفقیت انجام شد.", d.DocumentTypeId);
			}
			catch (Exception ex)
			{
				return op.ToFail("عملیات ثبت انجام نشد." + ex.Message);
			}
		}

		public async Task<OperationResult<int>> DeleteDocumentType(int documentTypeId)
		{
			OperationResult<int> op = new OperationResult<int>("Delete DocumentType");

			try
			{
				var d = await _context.DocumentTypes.AsNoTracking().FirstOrDefaultAsync(x => x.DocumentTypeId == documentTypeId);
				if (d == null)
				{
					return op.ToFail("موردی برای نمایش پیدا نشد", documentTypeId);
				}

				bool hasReceipt = await _context.Receipts.AnyAsync(x => x.DocumentTypeId == documentTypeId);

				if (hasReceipt)
				{
					return op.ToFail("این سند در رسید ورود کالا استفاده شده است و قابل حذف نیست.", documentTypeId);
				}

				bool hasRemittance = await _context.Remittances.AnyAsync(x => x.DocumentTypeId == documentTypeId);

				if (hasRemittance)
				{
					return op.ToFail("این سند در رسید خروج کالا استفاده شده است و قابل حذف نیست.", documentTypeId);
				}

				_context.DocumentTypes.Remove(d);
				await _context.SaveChangesAsync();
				return op.ToSuccess("عملیات با موفقیت انجام شد.", documentTypeId);
			}
			catch (Exception ex)
			{
				return op.ToFail("عملیات حذف انجام نشد." + ex.Message, documentTypeId);

			}
		}

		public async Task<List<DocumentTypeDto>> GetAllDocumentType()
		{
			var documentType = await _context.DocumentTypes.Select(d => new DocumentTypeDto
			{
				DocumentTypeId = d.DocumentTypeId,
				DocumentTypeName = d.DocumentTypeName,
			}).ToListAsync();

			return documentType;
		}

		public async Task<List<DocumentTypeDto>> GetDocumentTypeByFilter(DocumentTypeFilterDto filter)
		{
			var d = _context.DocumentTypes.AsQueryable();
			if (!string.IsNullOrWhiteSpace(filter.DocumentTypeNameLike))
			{
				d = d.Where(x => x.DocumentTypeName.Contains(filter.DocumentTypeNameLike));
			}
			var dto = await d.ProjectTo<DocumentTypeDto>(_mapper.ConfigurationProvider).ToListAsync();

			return dto;
		}

		public async Task<DocumentTypeDto?> GetDocumentTypeById(int documentTypeId)
		{
			var d = await _context.DocumentTypes.FirstOrDefaultAsync(x => x.DocumentTypeId == documentTypeId);

			if (d == null)
				return null;

			return new DocumentTypeDto
			{
				DocumentTypeId = d.DocumentTypeId,
				DocumentTypeName = d.DocumentTypeName,
			};
		}

		public async Task<OperationResult<int>> UpdateDocumentType(DocumentTypeDto documentType)
		{
			OperationResult<int> op = new OperationResult<int>("Update DocumentType");
			try
			{
				List<string> errors = new List<string>();

				if (await _context.DocumentTypes.AnyAsync(x => x.DocumentTypeName == documentType.DocumentTypeName && x.DocumentTypeId != documentType.DocumentTypeId))
					errors.Add("نام سند قبلاً ثبت شده است.");

				if (errors.Any())
					return op.ToFail(string.Join(" ", errors), documentType.DocumentTypeId);

				var d = await _context.DocumentTypes.FirstOrDefaultAsync(x => x.DocumentTypeId == documentType.DocumentTypeId);

				if (d == null)
					return op.ToFail("رکوردی پیدا نشد.", documentType.DocumentTypeId);

				d.DocumentTypeName = documentType.DocumentTypeName;
				await _context.SaveChangesAsync();
				return op.ToSuccess("بروزرسانی با موفقیت انجام شد.", d.DocumentTypeId);
			}
			catch (Exception ex)
			{
				return op.ToFail("عملیات بروزرسانی انجام نشد." + ex.Message, documentType.DocumentTypeId);
			}
		}
	}
}
