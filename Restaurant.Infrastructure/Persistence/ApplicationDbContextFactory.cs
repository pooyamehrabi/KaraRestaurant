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

            optionsBuilder.UseSqlServer(
                //"Data Source=10.1.1.151\\sql2019;User ID=sa;password=Aa123456;Connect Timeout=30;Initial Catalog=KaraRestaurant;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False"
                "Data Source=.;User ID=sa;password=Aa123456;Connect Timeout=30;Initial Catalog=KaraRestaurant;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False");

            var fakeUserService = new FakeCurrentUserService();

            return new ApplicationDbContext(optionsBuilder.Options, fakeUserService);
        }

        private class FakeCurrentUserService : ICurrentUserService
        {
            public Guid UserId => Guid.Parse("00000000-0000-0000-0000-000000000000");
        }
    }
}
