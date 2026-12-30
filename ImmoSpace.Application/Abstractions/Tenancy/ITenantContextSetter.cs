namespace ImmoSpace.Application.Abstractions.Tenancy;

public interface ITenantContextSetter
{
    void SetTenant(TenantInfo tenant);
}