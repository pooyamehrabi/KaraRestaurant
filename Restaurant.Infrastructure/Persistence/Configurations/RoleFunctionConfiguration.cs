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
    public class RoleFunctionConfiguration : IEntityTypeConfiguration<RoleFunction>
    {
        public void Configure(EntityTypeBuilder<RoleFunction> builder)
        {
            builder.HasKey(x => new { x.RoleId, x.FunctionId });
        }
    }
}
