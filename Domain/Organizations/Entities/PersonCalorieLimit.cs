using Domain.Common.EntitiesBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Organizations.Entities
{
    public class PersonCalorieLimit : BaseEntity
    {
        public int PersonCalorieLimitId { get; set; }
        public Guid PersonId { get; set; }
        public int DailyCalorieLimit { get; set; }
        public Person Person { get; set; }
    }
}
