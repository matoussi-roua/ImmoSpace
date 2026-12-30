using ImmoSpace.Application.DTOs.Tenancy;

namespace ImmoSpace.Application.Abstractions.Tenancy;

public interface IAgencyService
{
    Task<IReadOnlyList<AgencyResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<AgencyResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<AgencyResponse> CreateAsync(CreateAgencyRequest request, CancellationToken cancellationToken);
    Task<AgencyResponse?> UpdateAsync(Guid id, UpdateAgencyRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
