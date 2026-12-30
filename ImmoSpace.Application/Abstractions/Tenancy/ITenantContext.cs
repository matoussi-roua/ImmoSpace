namespace ImmoSpace.Application.Abstractions.Tenancy;

// Represents the current tenant
public interface ITenantContext
{
    TenantInfo? CurrentTenant { get; }
}