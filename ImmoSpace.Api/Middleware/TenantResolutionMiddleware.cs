using ImmoSpace.Application.Abstractions.Tenancy;

namespace ImmoSpace.Api.Middleware;

public class TenantResolutionMiddleware(RequestDelegate next)
{
    private const string TenantHeader = "X-Tenant-Id";

    public async Task InvokeAsync(
        HttpContext context,
        ITenantResolver tenantResolver,
        ITenantContextSetter tenantContextSetter)
    {
        if (context.Request.Path.StartsWithSegments("/api/agencies"))
        {
            await next(context);
            return;
        }

        // 1. Read the tenant identifier
        if (!context.Request.Headers.TryGetValue(
                TenantHeader, out var tenantHeader))
        {
            await WriteError(context, 400, "Missing tenant identifier.");
            return;
        }

        // 2. Validate the Guid format
        if (!Guid.TryParse(tenantHeader.ToString(), out var tenantId))
        {
            await WriteError(context, 400, "Invalid tenant identifier.");
            return;
        }

        // 3. Resolve the tenant
        var result = await tenantResolver.ResolveAsync(
            tenantId,
            context.RequestAborted
        );

        // 4. Handle resolution results
        switch (result.Status)
        {
            case TenantResolutionStatus.NotFound:
                await WriteError(context, 404, "Tenant not found.");
                return;

            case TenantResolutionStatus.Inactive:
                await WriteError(context, 403, "Tenant is inactive.");
                return;

            case TenantResolutionStatus.Resolved:
                if (result.Tenant is null)
                {
                    await WriteError(context, 500, "Tenant resolution failed.");
                    return;
                }

                tenantContextSetter.SetTenant(result.Tenant);
                break;
        }

        // 5. Continue the HTTP request pipeline
        await next(context);
    }

    private static async Task WriteError(
        HttpContext context,
        int statusCode,
        string message)
    {
        context.Response.StatusCode = statusCode;

        await context.Response.WriteAsJsonAsync(new
        {
            statusCode,
            message
        });
    }
}