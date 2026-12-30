using ImmoSpace.Application.Abstractions.Tenancy;
using ImmoSpace.Domain.Entities;
using ImmoSpace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ImmoSpace.Infrastructure.Tenancy;

public class TenantResolver(AppDbContext dbContext) : ITenantResolver
{
    public async Task<TenantResolutionResult?> ResolveAsync(
        Guid tenantId,
        CancellationToken cancellationToken = default)
    {
        var agency = await dbContext.Agencies
            .AsNoTracking()
            .FirstOrDefaultAsync(
                agency => agency.Id == tenantId,
                cancellationToken
            );

        if (agency is null)
        {
            return new TenantResolutionResult(
                TenantResolutionStatus.NotFound,
                null
            );
        }

        if (agency.Status != AgencyStatus.Active)
        {
            return new TenantResolutionResult(
                TenantResolutionStatus.Inactive,
                null
            );
        }

        return new TenantResolutionResult(
            TenantResolutionStatus.Resolved,
            new TenantInfo(agency.Id, agency.Name)
        );
    }
}