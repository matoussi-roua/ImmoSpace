using System.ComponentModel.DataAnnotations;
using ImmoSpace.Domain.Entities;

namespace ImmoSpace.Application.DTOs.Tenancy;

/// <summary>Payload for updating an existing tenant agency.</summary>
public sealed record UpdateAgencyRequest
{
    [Required, MaxLength(200)]
    public required string Name { get; init; }

    [MaxLength(1000)]
    public string? Description { get; init; }

    [Required, EmailAddress, MaxLength(320)]
    public required string Email { get; init; }

    [Required, Phone, MaxLength(50)]
    public required string PhoneNumber { get; init; }

    [Required, MaxLength(500)]
    public required string Address { get; init; }

    [Url, MaxLength(2000)]
    public string? LogoUrl { get; init; }

    [EnumDataType(typeof(AgencyStatus))]
    public AgencyStatus Status { get; init; }
}
