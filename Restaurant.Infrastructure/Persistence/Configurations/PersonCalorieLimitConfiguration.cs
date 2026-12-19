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
    public class PersonCalorieLimitConfiguration : IEntityTypeConfiguration<PersonCalorieLimit>
    {
        public void Configure(EntityTypeBuilder<PersonCalorieLimit> builder)
        {
            builder.HasKey(x => x.PersonCalorieLimitId);
        }
    }
}
