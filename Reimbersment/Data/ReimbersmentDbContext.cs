using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Reimbersment.Models;

namespace Reimbersment.Data
{
    public class ReimbersmentDbContext : DbContext
    {
        private readonly string _currentUserEmail;
        public readonly string __currentSchema;
        public readonly ITenantProvider _tenantProvider;
        public readonly IUserProvider _userProvider;

        public ReimbersmentDbContext(DbContextOptions<ReimbersmentDbContext> options, ITenantProvider tenantProvider, IUserProvider userProvider) : base(options)
        {
            _userProvider = userProvider;
            _tenantProvider = tenantProvider;
            _currentUserEmail = _userProvider.GetCurrentUser();
            __currentSchema = _tenantProvider.GetCurrentTenantSchema();

        }
        public DbSet<Company> Companies { get; set; }
        public DbSet<CompanyBranch> CompanyBranches { get; set; }
        public DbSet<Designation> Designations { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<EmployeeBasicDetail> EmployeeBasicDetails { get; set; }
        public DbSet<ReimburshmentMaster> ReimburshmentMasters { get; set; }
        public DbSet<ReimburshmentLimits> ReimburshmentLimits { get; set; }
        public DbSet<ReimbursementRequest> ReimbursementRequests { get; set; }
        public DbSet<ReimbursementsHead> ReimbursementsHeads { get; set; }




        protected override void OnModelCreating(ModelBuilder builder)
        {
            string __currentSchema = _tenantProvider.GetCurrentTenantSchema();
            builder.HasDefaultSchema(__currentSchema); // Apply __currentSchema dynamically

            builder.Entity<ReimburshmentMaster>().ToTable("ReimburshmentMasters", __currentSchema);
            builder.Entity<Company>().ToTable("Companies", __currentSchema);
            builder.Entity<CompanyBranch>().ToTable("CompanyBranches", __currentSchema);
            builder.Entity<ReimburshmentLimits>().ToTable("ReimburshmentLimits", __currentSchema);
            builder.Entity<Designation>().ToTable("Designations", __currentSchema);
            builder.Entity<ReimbursementRequest>().ToTable("ReimbursementRequests", __currentSchema);
            builder.Entity<ReimbursementsHead>().ToTable("ReimbursementsHeads", __currentSchema);
            builder.Entity<Department>().ToTable("Departments", __currentSchema);
            builder.Entity<EmployeeBasicDetail>().ToTable("EmployeeBasicDetailes", __currentSchema);



        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            AddCreatedByOrUpdatedBy();
            return await base.SaveChangesAsync(true, cancellationToken);
        }

        public override int SaveChanges()
        {
            AddCreatedByOrUpdatedBy();
            return base.SaveChanges();
        }

        private void AddCreatedByOrUpdatedBy()
        {
            ChangeTracker.DetectChanges();

            var processedEntities = new HashSet<object>();

            foreach (var entry in ChangeTracker.Entries())
            {
                if (entry.Entity is BaseClass && !processedEntities.Contains(entry.Entity))
                {
                    processedEntities.Add(entry.Entity);
                    SetAuditFields(entry, processedEntities);
                }
            }
        }

        private void SetAuditFields(EntityEntry entry, HashSet<object> processedEntities)
        {
            if (entry.Entity is BaseClass baseEntity)
            {
                if (entry.State == EntityState.Added)
                {
                    baseEntity.CreatedDate = DateTime.UtcNow;
                    baseEntity.CreatedBy = _currentUserEmail;
                    baseEntity.ModifiedDate = DateTime.UtcNow;
                    baseEntity.ModifiedBy = _currentUserEmail;
                }
                else if (entry.State == EntityState.Modified)
                {
                    Entry(baseEntity).Property(x => x.CreatedBy).IsModified = false;
                    Entry(baseEntity).Property(x => x.CreatedDate).IsModified = false;
                    baseEntity.ModifiedDate = DateTime.UtcNow;
                    baseEntity.ModifiedBy = _currentUserEmail;
                }

                // Recursively apply audit fields for loaded navigation properties
                foreach (var navigation in entry.Navigations)
                {
                    if (!navigation.IsLoaded) continue;

                    if (navigation.CurrentValue is IEnumerable<object> collection)
                    {
                        foreach (var item in collection)
                        {
                            if (item != null && !processedEntities.Contains(item))
                            {
                                var navEntry = Entry(item);
                                processedEntities.Add(item);
                                SetAuditFields(navEntry, processedEntities);
                            }
                        }
                    }
                    else if (navigation.CurrentValue != null && !processedEntities.Contains(navigation.CurrentValue))
                    {
                        var navEntry = Entry(navigation.CurrentValue);
                        processedEntities.Add(navigation.CurrentValue);
                        SetAuditFields(navEntry, processedEntities);
                    }
                }
            }
        }





    }
}
