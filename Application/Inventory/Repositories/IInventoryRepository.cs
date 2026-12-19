using Application.Inventory.Dtos;
using Application.Organizations.Dtos;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Inventory.Repositories
{
	public interface IInventoryRepository
	{
		Task<OperationResult<int>> AddNewInventory(InventoryDto inventory);
		Task<OperationResult<int>> DeleteInventory(int inventoryId);
		Task<OperationResult<int>> UpdateInventory(InventoryDto inventory);
		Task<List<InventoryDto>> GetAllInventory();
		Task<List<InventoryDto>> GetInventoryByFilter(InventoryFilterDto filter);
		Task<InventoryDto?> GetInventoryById(int inventoryId);
	}
}
