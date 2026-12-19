using Domain.Organizations.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Infrastructure.Persistence.Configurations
{
    public class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
    {
        public void Configure(EntityTypeBuilder<Organization> builder)
        {
            builder.HasKey(x => x.OrganizationId);
            builder.Property(x => x.OrganizationName).HasMaxLength(200);
            builder.Property(x => x.Address).HasMaxLength(500);
            builder.Property(x => x.PhoneNo).HasMaxLength(50);
            builder.Property(x => x.Email).HasMaxLength(150);
			builder.HasMany(x => x.Person).WithOne(p => p.Organization)
                .HasForeignKey(p => p.OrganizationId).OnDelete(DeleteBehavior.NoAction);
			builder.HasMany(x => x.Restaurants).WithOne(r => r.Organization)
                .HasForeignKey(r => r.OrganizationId).OnDelete(DeleteBehavior.NoAction);
		}
    }
}
