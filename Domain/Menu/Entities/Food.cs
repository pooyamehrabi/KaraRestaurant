using Domain.Common.EntitiesBase;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Menu.Entities
{
    public class Food : BaseEntity
    {
        public int FoodId { get; set; }
        public int CategoryId { get; set; }
        public string FoodName { get; set; }
        public string FoodType { get; set; }
        public string? Description { get; set; }
        public string? ImageURL { get; set; }
        public decimal? BasePrice { get; set; }
        public bool IsActive { get; set; }
        [NotMapped]
        public decimal? TotalCalories => FoodItems.Sum(a => a.Calaories);

        public List<FoodItem> FoodItems { get; set; }
        public Category Categories { get; set; }
    }
}
