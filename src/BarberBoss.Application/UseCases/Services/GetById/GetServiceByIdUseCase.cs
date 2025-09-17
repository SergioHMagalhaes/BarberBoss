using BarberBoss.Application.Extensions;
using BarberBoss.Communication.Responses;
using BarberBoss.Domain.Repositories.Services;
using BarberBoss.Exception.ExceptionBase;

namespace BarberBoss.Application.UseCases.Services.GetById;
public class GetServiceByIdUseCase : IGetServiceByIdUseCase
{
    private readonly IServicesReadOnlyRepository _repository;
    public GetServiceByIdUseCase(IServicesReadOnlyRepository repository)
    {
        _repository = repository;
    }

    public async Task<ResponseServiceJson> Execute(long id)
    {
        var result = await _repository.GetById(id);

        if (result is null)
            throw new NotFoundException("O valor não foi encontrado.");

        return result.MapToResponseDetailed();
    }
}
