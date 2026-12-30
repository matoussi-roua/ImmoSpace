using ImmoSpace.Application.Abstractions.Tenancy;
using ImmoSpace.Domain.Entities;
using ImmoSpace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ImmoSpace.Infrastructure.Repositories;

public sealed class AgencyRepository(AppDbContext dbContext) : IAgencyRepository
{
    public async Task<IReadOnlyList<Agency>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Agencies
            .AsNoTracking()
            .OrderBy(agency => agency.Name)
            .ToListAsync(cancellationToken);
    }

    public Task<Agency?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return dbContext.Agencies
            .AsNoTracking()
            .FirstOrDefaultAsync(agency => agency.Id == id, cancellationToken);
    }

    public Task<bool> EmailExistsAsync(
        string email,
        Guid? excludedAgencyId,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = email.ToLower();
        return dbContext.Agencies
            .AsNoTracking()
            .AnyAsync(
                agency => agency.Email.ToLower() == normalizedEmail
                    && (!excludedAgencyId.HasValue || agency.Id != excludedAgencyId.Value),
                cancellationToken);
    }

    public async Task AddAsync(Agency agency, CancellationToken cancellationToken)
    {
        await dbContext.Agencies.AddAsync(agency, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Agency agency, CancellationToken cancellationToken)
    {
        dbContext.Agencies.Update(agency);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Agency agency, CancellationToken cancellationToken)
    {
        dbContext.Agencies.Remove(agency);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
