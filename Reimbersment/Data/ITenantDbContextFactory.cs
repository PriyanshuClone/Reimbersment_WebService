namespace Reimbersment.Data
{
    public interface ITenantDbContextFactory
    {
        ReimbersmentDbContext CreateDbContext();

    }
}
