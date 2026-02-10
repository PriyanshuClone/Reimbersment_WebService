namespace Reimbersment.Data
{
    public interface ITenantProvider
    {
        string GetCurrentTenantSchema();
        void SetCurrentTenant(string tenant);
    }
}
