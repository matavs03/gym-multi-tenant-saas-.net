using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Teretane.Application.Common;

namespace Teretane.Infrastructure.Persistence


{
    public class TeretaneDbContextFactory : IDesignTimeDbContextFactory<TeretaneDbContext>
    {
        private sealed class DesignTimeTenantService : ICurrentTenantService
        {
            public int TeretanaId => 0;
        }

        public TeretaneDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<TeretaneDbContext>();
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=TeretaneDb;Trusted_Connection=True;MultipleActiveResultSets=true");

            return new TeretaneDbContext(optionsBuilder.Options, new DesignTimeTenantService());
        }
    }
}
