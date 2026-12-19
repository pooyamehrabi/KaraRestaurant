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
    public class RemittanceDetailConfiguration : IEntityTypeConfiguration<RemittanceDetail>
    {
        public void Configure(EntityTypeBuilder<RemittanceDetail> builder)
        {
            builder.HasKey(x => x.RemittanceDetailsId);
            builder.Property(x => x.Unit).HasMaxLength(200);
            builder.Property(x => x.Description).HasMaxLength(300);
            builder.Property(x => x.Amount).HasPrecision(18, 3);
        }
    }
}
