using Domain.Common.EntitiesBase;
using Domain.Organizations.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Inventory.Entities
{
    public class Remittance : BaseEntity
    {
        public Guid RemittanceId { get; set; }
        public int InventoryId { get; set; }
        public Guid RestaurantId { get; set; }
        public int DocumentTypeId { get; set; }
        public int RemittanceNo { get; set; }
        public DateTime RemittanceDate { get; set; }
        public string? Description { get; set; }
        public Inventory Inventory { get; set; }
        public Restaurant Restaurant { get; set; }
        public List<RemittanceDetail> RemittanceDetails { get; set; }
        public DocumentType DocumentType { get; set; }
    }
}
