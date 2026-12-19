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
    public class FunctionConfiguration : IEntityTypeConfiguration<Function>
    {
        public void Configure(EntityTypeBuilder<Function> builder)
        {
            builder.HasKey(x => x.FunctionId);
            builder.Property(x => x.FunctionTitle).HasMaxLength(100);
            builder.Property(x => x.Href).HasMaxLength(200);
            builder.Property(x => x.Icon).HasMaxLength(100);
        }
    }
}
