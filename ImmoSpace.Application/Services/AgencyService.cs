using ImmoSpace.Application.Abstractions.Tenancy;
using ImmoSpace.Application.DTOs.Tenancy;
using ImmoSpace.Domain.Entities;

namespace ImmoSpace.Application.Services;

public sealed class AgencyService(IAgencyRepository repository) : IAgencyService
{
    public async Task<IReadOnlyList<AgencyResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var agencies = await repository.GetAllAsync(cancellationToken);
        return agencies.Select(ToResponse).ToList();
    }

    public async Task<AgencyResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var agency = await repository.GetByIdAsync(id, cancellationToken);
        return agency is null ? null : ToResponse(agency);
    }

    public async Task<AgencyResponse> CreateAsync(CreateAgencyRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();
        if (await repository.EmailExistsAsync(email, null, cancellationToken))
        {
            throw new InvalidOperationException("An agency with this email already exists.");
        }

        var now = DateTime.UtcNow;
        var agency = new Agency
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Email = email,
            PhoneNumber = request.PhoneNumber.Trim(),
            Address = request.Address.Trim(),
            LogoUrl = request.LogoUrl?.Trim(),
            Status = AgencyStatus.Pending,
            CreatedAt = now,
            UpdatedAt = now
        };

        await repository.AddAsync(agency, cancellationToken);
        return ToResponse(agency);
    }

    public async Task<AgencyResponse?> UpdateAsync(
        Guid id,
        UpdateAgencyRequest request,
        CancellationToken cancellationToken)
    {
        var agency = await repository.GetByIdAsync(id, cancellationToken);
        if (agency is null)
        {
            return null;
        }

        var email = request.Email.Trim();
        if (await repository.EmailExistsAsync(email, id, cancellationToken))
        {
            throw new InvalidOperationException("An agency with this email already exists.");
        }

        agency.Name = request.Name.Trim();
        agency.Description = request.Description?.Trim();
        agency.Email = email;
        agency.PhoneNumber = request.PhoneNumber.Trim();
        agency.Address = request.Address.Trim();
        agency.LogoUrl = request.LogoUrl?.Trim();
        agency.Status = request.Status;
        agency.UpdatedAt = DateTime.UtcNow;

        await repository.UpdateAsync(agency, cancellationToken);
        return ToResponse(agency);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var agency = await repository.GetByIdAsync(id, cancellationToken);
        if (agency is null)
        {
            return false;
        }

        await repository.DeleteAsync(agency, cancellationToken);
        return true;
    }

    private static AgencyResponse ToResponse(Agency agency)
    {
        return new AgencyResponse(
            agency.Id,
            agency.Name,
            agency.Description,
            agency.Email,
            agency.PhoneNumber,
            agency.Address,
            agency.LogoUrl,
            agency.Status,
            new DateTimeOffset(DateTime.SpecifyKind(agency.CreatedAt, DateTimeKind.Utc)),
            new DateTimeOffset(DateTime.SpecifyKind(agency.UpdatedAt, DateTimeKind.Utc)));
    }
}
