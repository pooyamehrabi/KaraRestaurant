using Domain.Common.EntitiesBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Inventory.Entities
{
    public class Receipt : BaseEntity
    {
        public Guid ReceiptId { get; set; }
        public int InventoryId { get; set; }
        public int SupplierId { get; set; }
        public int DocumentTypeId { get; set; }
        public int ReceiptNo { get; set; }
        public DateTime? ReceiptDate { get; set; }
        public string? Description { get; set; }
        public Inventory Inventory { get; set; }
        public Supplier Supplier { get; set; }
        public List<ReceiptDetail> ReceiptDetails { get; set; }
        public DocumentType DocumentType { get; set; }
    }
}
