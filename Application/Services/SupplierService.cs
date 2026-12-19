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
	public class SupplierService : ISupplierService
	{
		private readonly ISupplierRepository _supplierRepository;
		public SupplierService(ISupplierRepository supplierRepository)
		{
			_supplierRepository = supplierRepository;
		}
		public async Task<OperationResult<int>> AddNewSupplier(SupplierDto supplier)
		{
			return await _supplierRepository.AddNewSupplier(supplier);
		}

		public async Task<OperationResult<int>> DeleteSupplier(int supplierId)
		{
			return await _supplierRepository.DeleteSupplier(supplierId);
		}

		public async Task<List<SupplierDto>> GetAllSupplier()
		{
			return await _supplierRepository.GetAllSupplier();
		}

		public async Task<List<SupplierDto>> GetSupplierByFilter(SupplierFilterDto filter)
		{
			return await _supplierRepository.GetSupplierByFilter(filter);
		}

		public async Task<SupplierDto?> GetSupplierById(int supplierId)
		{
			return await _supplierRepository.GetSupplierById(supplierId);
		}

		public async Task<OperationResult<int>> UpdateSupplier(SupplierDto supplier)
		{
			return await _supplierRepository.UpdateSupplier(supplier);
		}
	}
}
