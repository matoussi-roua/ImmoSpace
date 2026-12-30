using ImmoSpace.Domain.Entities;

namespace ImmoSpace.Application.Abstractions.Tenancy;

public interface IAgencyRepository
{
    Task<IReadOnlyList<Agency>> GetAllAsync(CancellationToken cancellationToken);
    Task<Agency?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> EmailExistsAsync(string email, Guid? excludedAgencyId, CancellationToken cancellationToken);
    Task AddAsync(Agency agency, CancellationToken cancellationToken);
    Task UpdateAsync(Agency agency, CancellationToken cancellationToken);
    Task DeleteAsync(Agency agency, CancellationToken cancellationToken);
}
