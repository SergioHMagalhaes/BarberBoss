using BarberBoss.Domain.Repositories;
using BarberBoss.Domain.Repositories.Sales;
using BarberBoss.Domain.Repositories.Services;
using BarberBoss.Infrastructure.DataAccess;
using BarberBoss.Infrastructure.DataAccess.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BarberBoss.Infrastructure;
public static class DependencyInjectionExtension
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        AddDbContext(services, configuration);
        AddRepositories(services);
    }

    private static void AddRepositories(IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IServicesWriteOnlyRepository, ServicesRepository>();
        services.AddScoped<IServicesReadOnlyRepository, ServicesRepository>();
        services.AddScoped<IServicesUpdateOnlyRepository, ServicesRepository>();
        services.AddScoped<ISalesWriteOnlyRepository, SalesRepository>();
        services.AddScoped<ISalesReadOnlyRepository, SalesRepository>();
    }

    private static void AddDbContext(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Connection");
        var serverVersion = new MySqlServerVersion(new Version(8, 1, 0));

        services.AddDbContext<BarberBossDbContext>(options => options.UseMySql(connectionString, serverVersion));
    }
}
