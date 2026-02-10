using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Reimbersment.Data
{
    public class TenantDbContextFactory : ITenantDbContextFactory
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _connectionString;
        public readonly ITenantProvider _tenantProvider;
        public readonly IUserProvider _userProvider;
        public TenantDbContextFactory(IHttpContextAccessor httpContextAccessor, IConfiguration configuration, ITenantProvider tenantProvider, IUserProvider userProvider)
        {
            _userProvider = userProvider;
            _tenantProvider = tenantProvider;
            _httpContextAccessor = httpContextAccessor;
            _connectionString = configuration.GetConnectionString("ReimbersmentConnection");
        }

        public ReimbersmentDbContext CreateDbContext()
        {
            var builder = new DbContextOptionsBuilder<ReimbersmentDbContext>();
            builder.UseSqlServer(_connectionString);

            //  var schema = _httpContextAccessor.HttpContext?.Items["TenantSchema"] as string ?? "dbo";
            // var userEmail = _httpContextAccessor.HttpContext?.Items["UserEmail"] as string ?? "anonymous@user.com";

            //var schema = _httpContextAccessor.HttpContext?.Items["TenantSchema"] as string ;
            // var userEmail = _httpContextAccessor.HttpContext?.Items["UserEmail"] as string ;

            var context = new ReimbersmentDbContext(builder.Options, _tenantProvider, _userProvider);

            builder.ReplaceService<IModelCacheKeyFactory, CustomModelCacheKeyFactory>(); // Ensure Model Caching Works

            return context;
        }
    }
}
