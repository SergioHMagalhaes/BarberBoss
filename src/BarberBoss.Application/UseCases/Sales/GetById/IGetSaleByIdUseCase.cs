using BarberBoss.Communication.Responses;

namespace BarberBoss.Application.UseCases.Sales.GetById;
public interface IGetSaleByIdUseCase
{
    Task<ResponseSaleJson> Execute(long id);

}
