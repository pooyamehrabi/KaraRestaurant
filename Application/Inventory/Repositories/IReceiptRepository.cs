using Application.Inventory.Dtos;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Inventory.Repositories
{
	public interface IReceiptRepository
	{
		Task<OperationResult<Guid>> AddNewReceiptWithDetails(ReceiptWithDetailsDto receipt);
		Task<OperationResult<Guid>> DeleteReceipt(Guid receiptId);
		Task<OperationResult<Guid>> UpdateReceiptWithDetails(ReceiptWithDetailsDto receipt);
		Task<List<ReceiptWithDetailsDto>> GetAllReceiptWithDetails();
		Task<List<ReceiptDto>> GetReceiptByFilter(ReceiptFilterDto filter);
		Task<List<ReceiptDetailDto>> GetReceiptDetailsByFilter(ReceiptDetailsFilterDto filter);
		Task<ReceiptWithDetailsDto?> GetReceiptWithDetailsById(Guid receiptId);
		Task<OperationResult<int>> DeleteReceiptDetails(Guid receiptId, int receiptDetailsId);
	}
}
