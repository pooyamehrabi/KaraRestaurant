using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Inventory.Dtos
{
	public class ReceiptDetailDto
	{
		public int ReceiptDetailsId { get; set; }
		public Guid ReceiptId { get; set; }
		public int ItemId { get; set; }
		public decimal Amount { get; set; }
		public string Unit { get; set; }
		public string? Description { get; set; }
	}
}
