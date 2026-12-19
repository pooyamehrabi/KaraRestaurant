using Application.Inventory.Dtos;
using Restaurant.Framework.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Inventory.Repositories
{
	public interface IItemRepository
	{
		Task<OperationResult<int>> AddNewItem(ItemDto item);
		Task<OperationResult<int>> DeleteItem(int itemId);
		Task<OperationResult<int>> UpdateItem(ItemDto item);
		Task<List<ItemDto>> GetAllItem();
		Task<List<ItemDto>> GetItemByFilter(ItemFilterDto filter);
		Task<ItemDto?> GetItemById(int itemId);
	}
}
