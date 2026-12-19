using Domain.Common.EntitiesBase;
using Domain.Organizations.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Menu.Entities
{
    public class RestFood : BaseEntity
    {
        public int RestFoodId { get; set; }
        public Guid RestaurantId { get; set; }
        public int FoodId { get; set; }
        public int QuantityAvailable { get; set; }
        public Restaurant Restaurant { get; set; }
        public Food Food { get; set; }
    }
}
