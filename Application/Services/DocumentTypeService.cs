using Application.Inventory.Dtos;
using Application.Inventory.Repositories;
using Application.Inventory.Services;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
	public class DocumentTypeService : IDocumentTypeService
	{
		private readonly IDocumentTypeRepository _documentTypeRepository;
		public DocumentTypeService(IDocumentTypeRepository documentTypeRepository)
		{
			_documentTypeRepository = documentTypeRepository;
		}
		public async Task<OperationResult<int>> AddNewDocumentType(DocumentTypeDto documentType)
		{
			return await _documentTypeRepository.AddNewDocumentType(documentType);
		}

		public async Task<OperationResult<int>> DeleteDocumentType(int documentTypeId)
		{
			return await _documentTypeRepository.DeleteDocumentType(documentTypeId);
		}

		public async Task<List<DocumentTypeDto>> GetAllDocumentType()
		{
			return await _documentTypeRepository.GetAllDocumentType();
		}

		public async Task<List<DocumentTypeDto>> GetDocumentTypeByFilter(DocumentTypeFilterDto filter)
		{
			return await _documentTypeRepository.GetDocumentTypeByFilter(filter);
		}

		public async Task<DocumentTypeDto?> GetDocumentTypeById(int documentTypeId)
		{
			return await _documentTypeRepository.GetDocumentTypeById(documentTypeId);
		}

		public async Task<OperationResult<int>> UpdateDocumentType(DocumentTypeDto documentType)
		{
			return await _documentTypeRepository.UpdateDocumentType(documentType);
		}
	}
}
