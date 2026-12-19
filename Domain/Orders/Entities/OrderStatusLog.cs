using Domain.Common.EntitiesBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Orders.Entities
{
    public class OrderStatusLog : BaseEntity
    {
        public int LogId { get; set; }
        public Guid OrderId { get; set; }
        public string Status { get; set; }
        public Order Orders { get; set; }
    }
}
