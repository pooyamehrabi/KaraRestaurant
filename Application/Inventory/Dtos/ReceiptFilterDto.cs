using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Inventory.Dtos
{
	public class ReceiptFilterDto
	{
		public string? InventoryNameLike { get; set; }
		public string? SupplierNameLike { get; set; }
		public string? DocumentTypeNameLike { get; set; }
		public int? ReceiptNoLike { get; set; }
		public DateTime? ReceiptDateLike { get; set; }
	}
}
