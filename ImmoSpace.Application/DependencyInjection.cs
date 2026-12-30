using Microsoft.Extensions.DependencyInjection;
using ImmoSpace.Application.Abstractions.Tenancy;
using ImmoSpace.Application.Services;

namespace ImmoSpace.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<IAgencyService, AgencyService>();

        return services;
    }
}