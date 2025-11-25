using BarberBoss.Application.Extensions;
using BarberBoss.Communication.Responses;
using BarberBoss.Domain.Repositories.Sales;
using BarberBoss.Exception.ExceptionBase;

namespace BarberBoss.Application.UseCases.Sales.GetById;
public class GetSaleByIdUseCase : IGetSaleByIdUseCase
{
    private readonly ISalesReadOnlyRepository _repository;
    public GetSaleByIdUseCase(ISalesReadOnlyRepository repository)
    {
        _repository = repository;
    }

    public async Task<ResponseSaleJson> Execute(long id)
    {
        var result = await _repository.GetById(id);

        if (result is null)
            throw new NotFoundException("O valor não foi encontrado.");

        return result.MapToResponseDetailed();
    }
}
