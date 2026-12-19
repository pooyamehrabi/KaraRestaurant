using Domain.Inventory.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Infrastructure.Persistence.Configurations
{
    public class ReceiptDetailConfiguration : IEntityTypeConfiguration<ReceiptDetail>
    {
        public void Configure(EntityTypeBuilder<ReceiptDetail> builder)
        {
            builder.HasKey(x => x.ReceiptDetailsId);
            builder.Property(x => x.Unit).HasMaxLength(200);
            builder.Property(x => x.Description).HasMaxLength(300);
            builder.Property(x => x.Amount).HasPrecision(18, 3);
        }
    }
}
