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
	public class ItemService : IItemService
	{
		private readonly IItemRepository _itemRepository;
		public ItemService(IItemRepository itemRepository)
		{
			_itemRepository = itemRepository;
		}
		public async Task<OperationResult<int>> AddNewItem(ItemDto item)
		{
			return await _itemRepository.AddNewItem(item);
		}

		public async Task<OperationResult<int>> DeleteItem(int itemId)
		{
			return await _itemRepository.DeleteItem(itemId);
		}

		public async Task<List<ItemDto>> GetAllItem()
		{
			return await _itemRepository.GetAllItem();
		}

		public async Task<List<ItemDto>> GetItemByFilter(ItemFilterDto filter)
		{
			return await _itemRepository.GetItemByFilter(filter);
		}

		public async Task<ItemDto?> GetItemById(int itemId)
		{
			return await _itemRepository.GetItemById(itemId);
		}

		public async Task<OperationResult<int>> UpdateItem(ItemDto item)
		{
			return await _itemRepository.UpdateItem(item);
		}
	}
}
