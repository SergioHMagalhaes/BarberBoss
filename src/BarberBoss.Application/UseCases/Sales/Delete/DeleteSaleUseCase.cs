using BarberBoss.Domain.Repositories;
using BarberBoss.Domain.Repositories.Sales;
using BarberBoss.Domain.Repositories.Services;
using BarberBoss.Exception.ExceptionBase;

namespace BarberBoss.Application.UseCases.Sales.Delete;
public class DeleteSaleUseCase : IDeleteSaleUseCase
{
    private readonly ISalesWriteOnlyRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    public DeleteSaleUseCase(
        ISalesWriteOnlyRepository repository,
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
