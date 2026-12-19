using Application.Inventory.Dtos;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Inventory.Repositories
{
	public interface ISupplierRepository
	{
		Task<OperationResult<int>> AddNewSupplier(SupplierDto supplier);
		Task<OperationResult<int>> DeleteSupplier(int supplierId);
		Task<OperationResult<int>> UpdateSupplier(SupplierDto supplier);
		Task<List<SupplierDto>> GetAllSupplier();
		Task<List<SupplierDto>> GetSupplierByFilter(SupplierFilterDto filter);
		Task<SupplierDto?> GetSupplierById(int supplierId);
	}
}
