using Domain.Common.EntitiesBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Inventory.Entities
{
    public class Supplier : BaseEntity
    {
        public int SupplierId { get; set; }
        public string SupplierName { get; set; }
        public string? ContactPerson { get; set; }
        public string? PhoneNo { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public virtual List<Receipt> Receipts { get; set; }
    }
}
