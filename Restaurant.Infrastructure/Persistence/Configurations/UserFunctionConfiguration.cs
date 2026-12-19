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
    public class UserFunctionConfiguration : IEntityTypeConfiguration<UserFunction>
    {
        public void Configure(EntityTypeBuilder<UserFunction> builder)
        {
            builder.HasKey(x => new { x.UserId, x.FunctionId });
        }
    }
}
