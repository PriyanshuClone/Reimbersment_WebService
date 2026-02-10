using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Reimbersment.Data
{
    public class CustomModelCacheKeyFactory : IModelCacheKeyFactory
    {
        public object Create(DbContext context, bool designTime)
        {
            if (context is ReimbersmentDbContext tenantDbContext)
            {
                return (tenantDbContext.__currentSchema, designTime); // Use schema as part of the cache key
            }

            return designTime;
        }
    }
}
