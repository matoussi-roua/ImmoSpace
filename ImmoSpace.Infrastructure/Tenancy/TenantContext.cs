using ImmoSpace.Application.Abstractions.Tenancy;

namespace ImmoSpace.Infrastructure.Tenancy;

public class TenantContext : ITenantContext, ITenantContextSetter
{
    public TenantInfo? CurrentTenant { get; private set; }

    public void SetTenant(TenantInfo tenant)
    {
        CurrentTenant = tenant;
    }
}