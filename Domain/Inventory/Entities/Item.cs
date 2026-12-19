using Domain.Common.EntitiesBase;
using Domain.Menu.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Inventory.Entities
{
    public class Item : BaseEntity
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; }
        public decimal? Amount { get; set; }
        public string Unit { get; set; }
        public decimal? Calories { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
		public virtual List<ReceiptDetail> ReceiptDetails { get; set; }
		public virtual List<RemittanceDetail> RemittanceDetails { get; set; }
		public virtual List<FoodItem> FoodItems { get; set; }
	}
}
