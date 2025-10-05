using System;
using System.Net.Http; // <-- needed
using App_service.Infrastructure.Pesistance.DataAcess.Interfaces;
using App_service.Infrastructure.Pesistance.DataAcess.Repositories;
using App_service.Infrastructure.Pesistance.Database;
using App_service.Infrastructure.Services.External_Services.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace App_service.Infrastructure
{
    public static class Dependncies
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDatabase(configuration);
            services.AddExternalStorageHttpClient(configuration); 
            services.ConfigureServices();
            return services;
        }

        private static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Database")
                                 ?? throw new InvalidOperationException("Missing ConnectionStrings:Database");

            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(connectionString, npgsql => {
                    // keep migrations in Infrastructure
                    npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                    // put __EFMigrationsHistory in the SAME schema you set in OnModelCreating
                    npgsql.MigrationsHistoryTable(HistoryRepository.DefaultTableName, "app");
                })
            // .UseSnakeCaseNamingConvention() // optional
            );

            return services;
        }

        // Renamed to avoid confusion with the GetUrl class; must be static
        private static IServiceCollection AddExternalStorageHttpClient(this IServiceCollection services, IConfiguration configuration)
        {
            var baseUrl = configuration["BaseURL"]; // or configuration.GetValue<string>("ExternalServices:StorageBaseUrl")
            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new InvalidOperationException("Missing configuration key 'BaseURL'.");

            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri))
                throw new InvalidOperationException($"'BaseURL' must be an absolute URL. Current value: '{baseUrl}'");

            services
                .AddHttpClient<GetUrl>(client => {
                    client.BaseAddress = uri;
                    client.Timeout = TimeSpan.FromSeconds(30);
                });

            return services;
        }
        private static IServiceCollection ConfigureServices(this IServiceCollection service)
        {
            //Configure all services in this layer here 
            service.AddScoped<IProductInterface, Product>();

            return service;
        }
    }
}
