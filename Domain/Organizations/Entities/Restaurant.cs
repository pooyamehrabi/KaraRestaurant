using Domain.Common.EntitiesBase;
using Domain.Inventory.Entities;
using Domain.Menu.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Organizations.Entities
{
    public class Restaurant : BaseEntity
    {
        public Guid RestaurantId { get; set; }
        public int? OrganizationId { get; set; }
        public string RestaurantName { get; set; }
        public string? PhoneNo { get; set; }
        public string? Address { get; set; }
        public bool IsActive { get; set; }
        public Organization Organization { get; set; }
        public List<Remittance> Remittances { get; set; }
    }
}
