using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Inventory.Dtos
{
	public class InventoryDto
	{
		public int InventoryId { get; set; }
		public int? OrganizationId { get; set; }
		public string InventoryName { get; set; }
		public int? ParentId { get; set; }
		public bool IsCentral { get; set; }
		public bool IsActive { get; set; }
		public string? OrganizationName { get; set; }
	}
}
