using Domain.Common.EntitiesBase;
using Domain.Menu.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Orders.Entities
{
    public class OrderDetail : BaseEntity
    {
        public int OrderDetailId { get; set; }
        public Guid OrderId { get; set; }
        public int FoodId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public Order Orders { get; set; }
        public Food Food { get; set; }
    }
}
