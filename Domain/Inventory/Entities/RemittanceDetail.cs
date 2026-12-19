using Domain.Common.EntitiesBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Inventory.Entities
{
    public class RemittanceDetail : BaseEntity
    {
        public int RemittanceDetailsId { get; set; }
        public Guid RemittanceId { get; set; }
        public int ItemId { get; set; }
        public decimal Amount { get; set; }
        public string Unit { get; set; }
        public string? Description { get; set; }
        public Remittance Remittance { get; set; }
        public Item Item { get; set; }
    }
}
