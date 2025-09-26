
using BarberBoss.Domain.Repositories;
using BarberBoss.Domain.Repositories.Services;
using BarberBoss.Exception.ExceptionBase;

namespace BarberBoss.Application.UseCases.Services.Delete;
public class DeleteServiceUseCase : IDeleteServiceUseCase
{
    private readonly IServicesWriteOnlyRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    public DeleteServiceUseCase(
        IServicesWriteOnlyRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(long id)
    {
        var result = await _repository.Delete(id);

        if (result == false)
        {
            throw new NotFoundException("O valor não foi encontrado.");
        }

        await _unitOfWork.Commit();
    }
}
