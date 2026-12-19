using Application.Inventory.Dtos;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Inventory.Repositories
{
	public interface IDocumentTypeRepository
	{
		Task<OperationResult<int>> AddNewDocumentType(DocumentTypeDto documentType);
		Task<OperationResult<int>> DeleteDocumentType(int documentTypeId);
		Task<OperationResult<int>> UpdateDocumentType(DocumentTypeDto documentType);
		Task<List<DocumentTypeDto>> GetAllDocumentType();
		Task<List<DocumentTypeDto>> GetDocumentTypeByFilter(DocumentTypeFilterDto filter);
		Task<DocumentTypeDto?> GetDocumentTypeById(int documentTypeId);
	}
}
