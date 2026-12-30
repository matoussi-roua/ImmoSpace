namespace ImmoSpace.Application.Abstractions.Tenancy;

public interface ITenantResolver
{
    Task<TenantInfo?> ResolveAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default
    );
}