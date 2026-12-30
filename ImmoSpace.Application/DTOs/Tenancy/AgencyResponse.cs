using ImmoSpace.Domain.Entities;

namespace ImmoSpace.Application.DTOs.Tenancy;

/// <summary>Represents a tenant agency returned by the API.</summary>
public sealed record AgencyResponse(
    Guid Id,
    string Name,
    string? Description,
    string Email,
    string PhoneNumber,
    string Address,
    string? LogoUrl,
    AgencyStatus Status,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
