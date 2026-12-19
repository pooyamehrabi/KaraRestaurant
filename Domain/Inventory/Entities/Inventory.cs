using Domain.Common.EntitiesBase;
using Domain.Organizations.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Inventory.Entities
{
    public class Inventory : BaseEntity
    {
        public int InventoryId { get; set; }
        public int? OrganizationId { get; set; }
        public string InventoryName { get; set; }
		public int? ParentId { get; set; }
		public bool IsCentral { get; set; }
        public bool IsActive { get; set; }
        public Organization Organization { get; set; }
		public virtual List<Receipt> Receipts { get; set; }
		public virtual List<Remittance> Remittances { get; set; }
	}
}
