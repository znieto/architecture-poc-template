using ArchitecturePoc.Application.Features.Quotations;
using Microsoft.Extensions.DependencyInjection;

namespace ArchitecturePoc.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services) =>
        services.AddSingleton(TimeProvider.System).AddScoped<CheckQuotation>();
}
