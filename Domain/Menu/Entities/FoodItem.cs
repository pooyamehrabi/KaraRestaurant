using Domain.Common.EntitiesBase;
using Domain.Inventory.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Menu.Entities
{
    public class FoodItem : BaseEntity
    {
        public int FoodItemId { get; set; }
        public int FoodId { get; set; }
        public int ItemId { get; set; }
        public decimal Amount { get; set; }
        public decimal Cost { get; set; }
        [NotMapped]
        public decimal? Calaories => Amount * Item.Calories / Item.Amount;
        public Food Food { get; set; }
        public Item Item { get; set; }
    }
}
