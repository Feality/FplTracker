using FplTracker.Infrastructure.Data;
using FplTracker.Infrastructure.ExternalServices.Fpl;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using FplTracker.Infrastructure.Services;

namespace FplTracker.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default");

        services.AddDbContext<FplTrackerDbContext>(options => options.UseNpgsql(connectionString));
        services.AddScoped<FplSyncService>();
        services.AddHttpClient<IFplApiClient, FplApiClient>(client =>
        {
            client.BaseAddress = new Uri("https://fantasy.premierleague.com/api/");
        });

        return services;
    }
}
