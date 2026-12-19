using Domain.Configuration.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Infrastructure.Persistence.Configurations
{
    public class FeedbackConfiguration : IEntityTypeConfiguration<Feedback>
    {
        public void Configure(EntityTypeBuilder<Feedback> builder)
        {
            builder.HasKey(x => x.FeedbackId);
            builder.Property(x => x.Comments).HasMaxLength(500);
            builder.HasOne(x => x.Reservation).WithMany(x => x.Feedback).HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
