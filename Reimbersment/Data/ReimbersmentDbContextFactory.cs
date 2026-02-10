using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Reimbersment.Data
{
    public class ReimbersmentDbContextFactory : IDesignTimeDbContextFactory<ReimbersmentDbContext>
    {
        public ReimbersmentDbContext CreateDbContext(string[] args)
        {
            var schema = args?.Length > 0 ? args[0] : "dbo"; // Default schema if none is provided

            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.Development.json")
                .Build();

            var optionalBuilder = new DbContextOptionsBuilder<ReimbersmentDbContext>();
            var connectionString = configuration.GetConnectionString("ReimbersmentConnection");
            optionalBuilder.UseSqlServer(connectionString);

            ITenantProvider tenantProvider = new TenantProvider();
            tenantProvider.SetCurrentTenant(schema);
            IUserProvider? userService = new UserProvider();

            return new ReimbersmentDbContext(optionalBuilder.Options, tenantProvider, userService);
        }



    }
}
