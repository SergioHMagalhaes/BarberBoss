using BarberBoss.Communication.Responses;

namespace BarberBoss.Application.UseCases.Sales.GetAll;
public interface IGetAllSalesUseCase
{
    Task<ResponseSalesJson> Execute();
}
