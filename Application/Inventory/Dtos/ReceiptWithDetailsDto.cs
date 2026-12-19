using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Inventory.Dtos
{
	public class ReceiptWithDetailsDto
	{
		public Guid ReceiptId { get; set; }
		public int InventoryId { get; set; }
		public int SupplierId { get; set; }
		public int DocumentTypeId { get; set; }
		public int ReceiptNo { get; set; }
		public DateTime? ReceiptDate { get; set; }
		public string? Description { get; set; }
		public List<ReceiptDetailDto> receiptDetailDtos { get; set; }
	}
}
