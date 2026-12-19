using Domain.Menu.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Infrastructure.Persistence.Configurations
{
    public class MenuDailyConfiguration : IEntityTypeConfiguration<MenuDaily>
    {
        public void Configure(EntityTypeBuilder<MenuDaily> builder)
        {
            builder.HasKey(x => x.MenuDailyId);
        }
    }
}
