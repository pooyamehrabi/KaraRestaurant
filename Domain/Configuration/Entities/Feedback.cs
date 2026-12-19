using Domain.Common.EntitiesBase;
using Domain.Menu.Entities;
using Domain.Orders.Entities;
using Domain.Security.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Configuration.Entities
{
    public class Feedback : BaseEntity
    {
        public int FeedbackId { get; set; }
        public Guid UserId { get; set; }
        public int FoodId { get; set; }
        public Guid ReservationId { get; set; }
        public int Rating { get; set; }
        public string Comments { get; set; }
        public User Users { get; set; }
        public Food Food { get; set; }
        public Reservation Reservation { get; set; }
    }
}
