using Domain.Common.EntitiesBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Inventory.Entities
{
    public class DocumentType : BaseEntity
    {
        public int DocumentTypeId { get; set; }
        public String DocumentTypeName { get; set; }
        public List<Remittance> Remittances { get; set; }
        public List<Receipt> Receipts { get; set; }
    }
}
