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
	public class InventoryService : IInventoryService
	{
		private readonly IInventoryRepository _inventoryRepository;
		public InventoryService(IInventoryRepository inventoryRepository)
		{
			_inventoryRepository = inventoryRepository;			
		}
		public async Task<OperationResult<int>> AddNewInventory(InventoryDto inventory)
		{
			return await _inventoryRepository.AddNewInventory(inventory);
		}

		public async Task<OperationResult<int>> DeleteInventory(int inventoryId)
		{
			return await _inventoryRepository.DeleteInventory(inventoryId);
		}

		public async Task<List<InventoryDto>> GetAllInventory()
		{
			return await _inventoryRepository.GetAllInventory();
		}

		public async Task<List<InventoryDto>> GetInventoryByFilter(InventoryFilterDto filter)
		{
			return await _inventoryRepository.GetInventoryByFilter(filter);
		}

		public async Task<InventoryDto?> GetInventoryById(int inventoryId)
		{
			return await _inventoryRepository.GetInventoryById(inventoryId);
		}

		public async Task<OperationResult<int>> UpdateInventory(InventoryDto inventory)
		{
			return await _inventoryRepository.UpdateInventory(inventory);
		}
	}
}
