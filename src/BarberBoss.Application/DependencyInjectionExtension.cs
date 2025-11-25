using BarberBoss.Application.UseCases.Sales.Delete;
using BarberBoss.Application.UseCases.Sales.GetAll;
using BarberBoss.Application.UseCases.Sales.GetById;
using BarberBoss.Application.UseCases.Sales.Register;
using BarberBoss.Application.UseCases.Services.Delete;
using BarberBoss.Application.UseCases.Services.GetAll;
using BarberBoss.Application.UseCases.Services.GetById;
using BarberBoss.Application.UseCases.Services.Register;
using BarberBoss.Application.UseCases.Services.Update;
using Microsoft.Extensions.DependencyInjection;

namespace BarberBoss.Application;
public static class DependencyInjectionExtension
{
    public static void AddApplication(this IServiceCollection services)
    {
        AddUseCases(services);
    }

    private static void AddUseCases(IServiceCollection services)
    {
        services.AddScoped<IGetAllServicesUseCase, GetAllServicesUseCase>();
        services.AddScoped<IGetServiceByIdUseCase, GetServiceByIdUseCase>();
        services.AddScoped<IRegisterSaleUseCase, RegisterSaleUseCase>();
        services.AddScoped<IDeleteServiceUseCase, DeleteServiceUseCase>();
        services.AddScoped<IUpdateServiceUseCase, UpdateServiceUseCase>();
        services.AddScoped<IUpdateServiceUseCase, UpdateServiceUseCase>();
        services.AddScoped<IGetAllSalesUseCase, GetAllSalesUseCase>();
        services.AddScoped<IGetSaleByIdUseCase, GetSaleByIdUseCase>();
        services.AddScoped<IDeleteSaleUseCase, DeleteSaleUseCase>();
    }
}
