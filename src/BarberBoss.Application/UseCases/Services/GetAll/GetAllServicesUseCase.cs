using BarberBoss.Application.Extensions;
using BarberBoss.Communication.Responses;
using BarberBoss.Domain.Repositories.Services;

namespace BarberBoss.Application.UseCases.Services.GetAll;
public class GetAllServicesUseCase : IGetAllServicesUseCase
{
    private readonly IServicesReadOnlyRepository _repository;
    public GetAllServicesUseCase(IServicesReadOnlyRepository repository)
    {
        _repository = repository;
    }
    public async Task<ResponseServicesJson> Execute()
    {
        var result = await _repository.GetAll();

        return result.MapToResponse();
    }
}
