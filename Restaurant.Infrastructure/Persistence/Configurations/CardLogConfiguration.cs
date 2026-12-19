using Domain.Security.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Infrastructure.Persistence.Configurations
{
    public class CardLogConfiguration : IEntityTypeConfiguration<CardLog>
    {
        public void Configure(EntityTypeBuilder<CardLog> builder)
        {
            builder.HasKey(x => x.CradLogsId);
            builder.Property(x => x.CardNo).HasMaxLength(20);
        }
    }
}
