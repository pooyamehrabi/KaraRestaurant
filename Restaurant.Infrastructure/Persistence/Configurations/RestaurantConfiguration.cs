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
    public class RestaurantConfiguration : IEntityTypeConfiguration<Domain.Organizations.Entities.Restaurant>
    {
        public void Configure(EntityTypeBuilder<Domain.Organizations.Entities.Restaurant> builder)
        {
            builder.HasKey(x => x.RestaurantId);
            builder.Property(x => x.RestaurantName).HasMaxLength(100);
            builder.Property(x => x.PhoneNo).HasMaxLength(50);
            builder.Property(x => x.Address).HasMaxLength(300);
            builder.HasOne(x => x.Organization).WithMany(x => x.Restaurants).HasForeignKey(x => x.OrganizationId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
