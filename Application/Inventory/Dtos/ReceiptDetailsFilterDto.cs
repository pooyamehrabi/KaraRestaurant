using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Inventory.Dtos
{
	public class ReceiptDetailsFilterDto
	{
		public string? ItemNameLike { get; set; }
		public string? UnitLike { get; set; }
	}
}
