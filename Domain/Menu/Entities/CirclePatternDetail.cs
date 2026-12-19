using Domain.Common.EntitiesBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Menu.Entities
{
    public class CirclePatternDetail : BaseEntity
    {
        public int CirclePatternDetailId { get; set; }
        public int CirclePatternId { get; set; }
        public int TermId { get; set; }
        public int FoodId { get; set; }
        public int Day { get; set; }
        public bool IsDefault { get; set; }
        public CirclePattern CirclePattern { get; set; }
        public Term Term { get; set; }
        public Food Food { get; set; }
    }
}
