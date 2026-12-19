using Domain.Common.EntitiesBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Menu.Entities
{
    public class CirclePattern : BaseEntity
    {
        public int CirclePatternId { get; set; }
        public int DayCount { get; set; }
    }
}
