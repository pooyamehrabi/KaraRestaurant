using Domain.Common.EntitiesBase;
using Domain.Configuration.Entities;
using Domain.Menu.Entities;
using Domain.Organizations.Entities;
using Domain.Security.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Orders.Entities
{
    public class Reservation : BaseEntity
    {
        public Guid ReservationId { get; set; }
        public Guid PersonId { get; set; }
        public int MenuDailyId { get; set; }
        public Guid CradLogsId { get; set; }
        public DateTime ReservationDate { get; set; }
        public int Quantity { get; set; }
        public decimal TotalCalories { get; set; }
        public int DangerType { get; set; }
        public bool Deliver { get; set; }
        public DateTime DeliverDateTime { get; set; }
        public Person Person { get; set; }
        public MenuDaily MenuDaily { get; set; }
        public CardLog CardLog { get; set; }
        public virtual List<Feedback> Feedback { get; set; }
    }
}
