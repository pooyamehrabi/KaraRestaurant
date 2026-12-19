using Application.Inventory.Dtos;
using Application.Inventory.Repositories;
using Application.Inventory.Services;
using Application.Security.Repositories;
using AutoMapper;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
	public class ReceiptService : IReceiptService
	{
		private readonly IReceiptRepository _receiptRepository;
		private readonly IMapper _mapper;

		public ReceiptService(IReceiptRepository receiptRepository, IMapper mapper)
		{
			_receiptRepository = receiptRepository;
			_mapper = mapper;
		}
		public async Task<OperationResult<Guid>> AddNewReceiptWithDetails(ReceiptWithDetailsDto receipt)
		{
			return await _receiptRepository.AddNewReceiptWithDetails(receipt);
		}

		public async Task<OperationResult<Guid>> DeleteReceipt(Guid receiptId)
		{
			return await _receiptRepository.DeleteReceipt(receiptId);
		}

		public async Task<OperationResult<int>> DeleteReceiptDetails(Guid receiptId, int receiptDetailsId)
		{
			return await _receiptRepository.DeleteReceiptDetails(receiptId, receiptDetailsId);
		}

		public async Task<List<ReceiptWithDetailsDto>> GetAllReceiptWithDetails()
		{
			return await _receiptRepository.GetAllReceiptWithDetails();
		}

		public async Task<List<ReceiptDto>> GetReceiptByFilter(ReceiptFilterDto filter)
		{
			return await _receiptRepository.GetReceiptByFilter(filter);
		}

		public async Task<List<ReceiptDetailDto>> GetReceiptDetailsByFilter(ReceiptDetailsFilterDto filter)
		{
			return await _receiptRepository.GetReceiptDetailsByFilter(filter);
		}

		public async Task<ReceiptWithDetailsDto?> GetReceiptWithDetailsById(Guid receiptId)
		{
			return await _receiptRepository.GetReceiptWithDetailsById(receiptId);
		}

		public async Task<OperationResult<Guid>> UpdateReceiptWithDetails(ReceiptWithDetailsDto receipt)
		{
			return await _receiptRepository.UpdateReceiptWithDetails(receipt);
		}
	}
}
