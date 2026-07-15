using Alarme.Domain.Interfaces;
using Alarme.Infrastructure.Http;
using Alarme.Infrastructure.Options;
using Alarme.Infrastructure.Persistence;
using Alarme.Infrastructure.Persistence.Repositories;
using Alarme.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Alarme.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("Default"),
                npgsql => npgsql.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorCodesToAdd: null)));

        services.AddScoped<ILembreteRepository, LembreteRepository>();
        services.AddScoped<ILogDisparoRepository, LogDisparoRepository>();
        services.AddScoped<IAgendadorService, AgendadorService>();

        services.Configure<AlarmeOptions>(
            opts => configuration.GetSection("Alarme").Bind(opts));

        services.Configure<EvolutionApiOptions>(
            opts => configuration.GetSection("EvolutionApi").Bind(opts));

        services.AddHttpClient<IEvolutionApiClient, EvolutionApiClient>((sp, client) =>
        {
            var opts = sp.GetRequiredService<IOptions<EvolutionApiOptions>>().Value;
            client.BaseAddress = new Uri(opts.BaseUrl);
            client.DefaultRequestHeaders.Add("apikey", opts.ApiKey);
        });

        return services;
    }
}
