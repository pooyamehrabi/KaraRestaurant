using Domain.Common.EntitiesBase;
using Domain.Organizations.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Security.Entities
{
    public class CardLog : BaseEntity
    {
        public Guid CradLogsId { get; set; }
        public Guid PersonId { get; set; }
        public string CardNo { get; set; }
        public DateTime Dates { get; set; }
        public TimeOnly Time { get; set; }
        public bool ReadFromClock { get; set; }
        public int? DeviceId { get; set; }
        public DateTime InsertDate { get; set; }
        public bool Allowed { get; set; }
        public Person Person { get; set; }
        public Device Devices { get; set; }
    }
}
