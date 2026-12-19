using Domain.Common.EntitiesBase;
using Domain.Security.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Accounting.Entities
{
    public class Transaction : BaseEntity
    {
        public Guid TransactionId { get; set; }
        public Guid UserId { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public decimal Balance { get; set; }
        public string Type { get; set; }
        public string? Description { get; set; }
        public bool Status { get; set; }
        public User Users { get; set; }
    }
}
