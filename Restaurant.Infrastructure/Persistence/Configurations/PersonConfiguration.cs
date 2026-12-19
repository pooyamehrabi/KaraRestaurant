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
    public class PersonConfiguration : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {
            builder.HasKey(x => x.PersonId);
            builder.Property(x => x.PersonName).HasMaxLength(100);
            builder.Property(x => x.PersonFamily).HasMaxLength(100);
            builder.Property(x => x.FatherName).HasMaxLength(50);
            builder.Property(x => x.BirthPlace).HasMaxLength(100);
            builder.Property(x => x.NationalCode).HasMaxLength(20);
            builder.Property(x => x.PhoneNo).HasMaxLength(50);
            builder.Property(x => x.Email).HasMaxLength(150);
            builder.Property(x => x.CardNo).HasMaxLength(20);
            builder.Property(x => x.PersonnelCode).HasMaxLength(50);
            builder.Property(x => x.PersonType).HasMaxLength(50);
            builder.Property(x => x.Balance).HasPrecision(18, 0);
        }
    }
}
