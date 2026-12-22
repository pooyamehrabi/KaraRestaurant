using Application.Common.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Infrastructure.Persistence
{
    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();

            var connectionString =
    Environment.GetEnvironmentVariable("KaraRestaurantConnectionString");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "KaraRestaurantConnectionString environment variable is not configured.");
}

optionsBuilder.UseSqlServer(connectionString);
            var fakeUserService = new FakeCurrentUserService();

            return new ApplicationDbContext(optionsBuilder.Options, fakeUserService);
        }

        private class FakeCurrentUserService : ICurrentUserService
        {
            public Guid UserId => Guid.Parse("00000000-0000-0000-0000-000000000000");
        }
    }
}
