using Domain.Orders.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Infrastructure.Persistence.Configurations
{
    public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
    {
        public void Configure(EntityTypeBuilder<Reservation> builder)
        {
            builder.HasKey(x => x.ReservationId);
            builder.Property(x => x.TotalCalories).HasPrecision(18, 1);
            builder.HasOne(x => x.Person).WithMany(x => x.Reservation).HasForeignKey(x => x.PersonId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
