using Dapper;
using MediaAsset.Application.Ports.Driven;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;
using ProcessingJob.Application.Ports.Driven;
using Shared.Infrastructure.Persistence.Postgres.Queries;
using Shared.Infrastructure.Persistence.Postgres.Repositories;
using Billing.Domain.Ports; // NOVO

namespace Shared.Infrastructure.Persistence.Postgres;

public static class DependencyInjection
{
    public static IServiceCollection AddPostgresPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        SqlMapper.AddTypeHandler(new JsonTaskListTypeHandler());
        SqlMapper.AddTypeHandler(new JsonStringListTypeHandler());

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
        dataSourceBuilder.EnableDynamicJson();
        var dataSource = dataSourceBuilder.Build();

        services.AddDbContext<FluxoMidiaDbContext>(options =>
        {
            options.UseNpgsql(dataSource);
            _ = typeof(Microsoft.EntityFrameworkCore.RelationalDatabaseFacadeExtensions);
        });

        services.AddScoped<IProcessingJobRepository, ProcessingJobRepository>();
        services.AddScoped<IMediaAssetRepository, MediaAssetRepository>();
        services.AddScoped<IVoucherRepository, VoucherRepository>(); // NOVO

        return services;
    }
}