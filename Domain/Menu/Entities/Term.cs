using Domain.Common.EntitiesBase;
using Domain.Organizations.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Menu.Entities
{
    public class Term : BaseEntity
    {
        public int TermId { get; set; }
        public Guid RestaurantId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string MealType { get; set; }
        public bool IsActive { get; set; }
        public virtual List<MenuDaily> MenuDailies { get; set; }
        public virtual List<Restaurant> Restaurants { get; set; }
    }
}
