using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Inventory.Dtos
{
	public class InventoryFilterDto
	{
		public int? InventoryIdLike { get; set; }
		public string? InventoryNameLike { get; set; }
	}
}
