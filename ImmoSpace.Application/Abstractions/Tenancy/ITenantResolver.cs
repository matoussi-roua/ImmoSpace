namespace ImmoSpace.Application.Abstractions.Tenancy;

public interface ITenantResolver
{
    Task<TenantResolutionResult?> ResolveAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default
    );
}