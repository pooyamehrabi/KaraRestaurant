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
    public class RemittanceConfiguration : IEntityTypeConfiguration<Remittance>
    {
        public void Configure(EntityTypeBuilder<Remittance> builder)
        {
            builder.HasKey(x => x.RemittanceId);
            builder.Property(x => x.Description).HasMaxLength(300);
        }
    }
}
