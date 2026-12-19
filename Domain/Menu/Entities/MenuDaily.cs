using Domain.Common.EntitiesBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Menu.Entities
{
    public class MenuDaily : BaseEntity
    {
        public int MenuDailyId { get; set; }
        public int TermId { get; set; }
        public int FoodId { get; set; }
        public bool IsDefault { get; set; }
        public int QuantityAvailable { get; set; }
        public DateTime Date { get; set; }
        public Food Food { get; set; }
        public Term Term { get; set; }
    }
}
