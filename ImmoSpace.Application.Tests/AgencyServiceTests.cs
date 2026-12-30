using ImmoSpace.Application.Abstractions.Tenancy;
using ImmoSpace.Application.DTOs.Tenancy;
using ImmoSpace.Application.Services;
using ImmoSpace.Domain.Entities;

namespace ImmoSpace.Application.Tests;

/// <summary>
/// Contains unit tests for the <see cref="AgencyService"/> application service.
/// </summary>
public sealed class AgencyServiceTests
{
    /// <summary>
    /// Verifies that creating an agency trims input values, sets pending status,
    /// and adds the agency through the repository.
    /// </summary>
    [Fact]
    public async Task CreateAsync_CreatesPendingAgencyAndTrimsValues()
    {
        var repository = new FakeAgencyRepository();
        var service = new AgencyService(repository);
        var request = new CreateAgencyRequest
        {
            Name = "  Example Agency  ",
            Description = "  Description  ",
            Email = "  contact@example.com  ",
            PhoneNumber = "  +1-555-0100  ",
            Address = "  100 Main Street  ",
            LogoUrl = "  https://example.com/logo.png  "
        };

        var response = await service.CreateAsync(request, CancellationToken.None);

        Assert.Equal("Example Agency", response.Name);
        Assert.Equal("Description", response.Description);
        Assert.Equal("contact@example.com", response.Email);
        Assert.Equal(AgencyStatus.Pending, response.Status);
        Assert.NotEqual(Guid.Empty, response.Id);
        Assert.Equal(response.Id, repository.AddedAgency?.Id);
    }

    /// <summary>
    /// Verifies that creating an agency with an existing email throws an
    /// <see cref="InvalidOperationException"/>.
    /// </summary>
    [Fact]
    public async Task CreateAsync_ThrowsWhenEmailAlreadyExists()
    {
        var existing = CreateAgency(email: "contact@example.com");
        var repository = new FakeAgencyRepository(existing);
        var service = new AgencyService(repository);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(CreateRequest("contact@example.com"), CancellationToken.None));
    }

    /// <summary>
    /// Verifies that requesting an agency with an unknown ID returns no agency.
    /// </summary>
    [Fact]
    public async Task GetByIdAsync_ReturnsNullWhenAgencyDoesNotExist()
    {
        var service = new AgencyService(new FakeAgencyRepository());

        var response = await service.GetByIdAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Null(response);
    }

    /// <summary>
    /// Verifies that an existing agency can be updated and that its status changes.
    /// </summary>
    [Fact]
    public async Task UpdateAsync_UpdatesAgencyAndStatus()
    {
        var existing = CreateAgency();
        var repository = new FakeAgencyRepository(existing);
        var service = new AgencyService(repository);
        var request = new UpdateAgencyRequest
        {
            Name = "  Updated Agency  ",
            Description = "  Updated description  ",
            Email = "  updated@example.com  ",
            PhoneNumber = "  +1-555-0101  ",
            Address = "  200 Main Street  ",
            LogoUrl = "  https://example.com/new-logo.png  ",
            Status = AgencyStatus.Active
        };

        var response = await service.UpdateAsync(existing.Id, request, CancellationToken.None);

        Assert.NotNull(response);
        Assert.Equal("Updated Agency", response.Name);
        Assert.Equal("updated@example.com", response.Email);
        Assert.Equal(AgencyStatus.Active, response.Status);
        Assert.Same(existing, repository.UpdatedAgency);
    }

    /// <summary>
    /// Verifies that updating an unknown agency returns no agency.
    /// </summary>
    [Fact]
    public async Task UpdateAsync_ReturnsNullWhenAgencyDoesNotExist()
    {
        var service = new AgencyService(new FakeAgencyRepository());

        var response = await service.UpdateAsync(
            Guid.NewGuid(),
            new UpdateAgencyRequest
            {
                Name = "Missing",
                Email = "missing@example.com",
                PhoneNumber = "+1-555-0100",
                Address = "Unknown",
                Status = AgencyStatus.Pending
            },
            CancellationToken.None);

        Assert.Null(response);
    }

    /// <summary>
    /// Verifies that deleting an existing agency removes it from the repository.
    /// </summary>
    [Fact]
    public async Task DeleteAsync_RemovesExistingAgency()
    {
        var existing = CreateAgency();
        var repository = new FakeAgencyRepository(existing);
        var service = new AgencyService(repository);

        var deleted = await service.DeleteAsync(existing.Id, CancellationToken.None);

        Assert.True(deleted);
        Assert.Same(existing, repository.DeletedAgency);
    }

    /// <summary>
    /// Verifies that deleting an unknown agency reports that no agency was deleted.
    /// </summary>
    [Fact]
    public async Task DeleteAsync_ReturnsFalseWhenAgencyDoesNotExist()
    {
        var service = new AgencyService(new FakeAgencyRepository());

        var deleted = await service.DeleteAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.False(deleted);
    }

    /// <summary>
    /// Creates a valid agency registration request with the specified email.
    /// </summary>
    /// <param name="email">The email address to place in the request.</param>
    /// <returns>A create-agency request containing valid test values.</returns>
    private static CreateAgencyRequest CreateRequest(string email)
    {
        return new CreateAgencyRequest
        {
            Name = "Example Agency",
            Email = email,
            PhoneNumber = "+1-555-0100",
            Address = "100 Main Street"
        };
    }

    /// <summary>
    /// Creates an agency entity for use in repository-backed test scenarios.
    /// </summary>
    /// <param name="email">The optional email address. A default address is used when omitted.</param>
    /// <returns>A pending agency entity with valid test values.</returns>
    private static Agency CreateAgency(string? email = null)
    {
        var now = DateTime.UtcNow;
        return new Agency
        {
            Id = Guid.NewGuid(),
            Name = "Example Agency",
            Email = email ?? "example@example.com",
            PhoneNumber = "+1-555-0100",
            Address = "100 Main Street",
            Status = AgencyStatus.Pending,
            CreatedAt = now,
            UpdatedAt = now
        };
    }

    /// <summary>
    /// Provides an in-memory implementation of <see cref="IAgencyRepository"/> for unit tests.
    /// </summary>
    private sealed class FakeAgencyRepository(params Agency[] agencies) : IAgencyRepository
    {
        private readonly Dictionary<Guid, Agency> agencies =
            agencies.ToDictionary(agency => agency.Id);

        public Agency? AddedAgency { get; private set; }
        public Agency? UpdatedAgency { get; private set; }
        public Agency? DeletedAgency { get; private set; }

        public Task<IReadOnlyList<Agency>> GetAllAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<Agency>>(agencies.Values.ToList());
        }

        public Task<Agency?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            agencies.TryGetValue(id, out var agency);
            return Task.FromResult(agency);
        }

        public Task<bool> EmailExistsAsync(
            string email,
            Guid? excludedAgencyId,
            CancellationToken cancellationToken)
        {
            var exists = agencies.Values.Any(agency =>
                agency.Email.Equals(email, StringComparison.OrdinalIgnoreCase)
                && (!excludedAgencyId.HasValue || agency.Id != excludedAgencyId.Value));
            return Task.FromResult(exists);
        }

        public Task AddAsync(Agency agency, CancellationToken cancellationToken)
        {
            AddedAgency = agency;
            agencies.Add(agency.Id, agency);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Agency agency, CancellationToken cancellationToken)
        {
            UpdatedAgency = agency;
            agencies[agency.Id] = agency;
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Agency agency, CancellationToken cancellationToken)
        {
            DeletedAgency = agency;
            agencies.Remove(agency.Id);
            return Task.CompletedTask;
        }
    }
}
