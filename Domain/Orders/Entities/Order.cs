using Domain.Common.EntitiesBase;
using Domain.Inventory.Entities;
using Domain.Organizations.Entities;
using Domain.Security.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Orders.Entities
{
    public class Order : BaseEntity
    {
        public Guid OrderId { get; set; }
        public Guid UserId { get; set; }
        public Guid RestaurantId { get; set; }
        public int? InventoryId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
        public User Users { get; set; }
        public Restaurant Restaurant { get; set; }
        public Domain.Inventory.Entities.Inventory Inventory { get; set; }
    }
}
