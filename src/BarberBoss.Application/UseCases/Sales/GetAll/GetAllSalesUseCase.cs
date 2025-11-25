using BarberBoss.Application.Extensions;
using BarberBoss.Communication.Responses;
using BarberBoss.Domain.Repositories.Sales;

namespace BarberBoss.Application.UseCases.Sales.GetAll;
public class GetAllSalesUseCase : IGetAllSalesUseCase
{
    private readonly ISalesReadOnlyRepository _repository;
    public GetAllSalesUseCase(ISalesReadOnlyRepository repository)
    {
        _repository = repository;
    }
    public async Task<ResponseSalesJson> Execute()
    {
        var result = await _repository.GetAll();

        return result.MapToResponse();
    }
}
