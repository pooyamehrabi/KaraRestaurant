using Domain.Common.EntitiesBase;
using Domain.Organizations.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Inventory.Entities
{
    public class PurchaseOrder : BaseEntity
    {
        public int PurchaseOrderId { get; set; }
        public Guid RestaurantId { get; set; }
        public DateTime OrderDate { get; set; }
        public string? Description { get; set; }
        public Restaurant Restaurant { get; set; }
    }
}
