using Domain.Common.EntitiesBase;
using Domain.Organizations.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Security.Entities
{
    public class Device : BaseEntity
    {
        public int DeviceId { get; set; }
        public Guid RestaurantId { get; set; }
        public string IPAddress { get; set; }
        public string PortNo { get; set; }
        public string? Description { get; set; }
        public string? DeviceName { get; set; }
        public string? SerialNo { get; set; }
        public bool IsActive { get; set; }
        public DateTime LastConnected { get; set; }
        public Restaurant Restaurant { get; set; }
    }
}
