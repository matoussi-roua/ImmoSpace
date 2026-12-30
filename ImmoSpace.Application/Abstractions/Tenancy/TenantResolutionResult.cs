namespace ImmoSpace.Application.Abstractions.Tenancy;

public enum TenantResolutionStatus
{
    NotFound,
    Inactive,
    Resolved
}

public record TenantResolutionResult(
    TenantResolutionStatus Status,
    TenantInfo? Tenant
);