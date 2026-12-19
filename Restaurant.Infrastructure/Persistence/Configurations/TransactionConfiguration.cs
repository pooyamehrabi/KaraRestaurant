using Domain.Accounting.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Infrastructure.Persistence.Configurations
{
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.HasKey(x => x.TransactionId);
            builder.Property(x => x.Type).HasMaxLength(50);
            builder.Property(x => x.Description).HasMaxLength(300);
            builder.Property(x => x.Amount).HasPrecision(18, 0);
            builder.Property(x => x.Balance).HasPrecision(18, 0);
        }
    }
}
