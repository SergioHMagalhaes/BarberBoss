using BarberBoss.Application.Extensions;
using BarberBoss.Communication.Requests;
using BarberBoss.Domain.Repositories;
using BarberBoss.Domain.Repositories.Services;
using BarberBoss.Exception.ExceptionBase;

namespace BarberBoss.Application.UseCases.Services.Update;
public class UpdateServiceUseCase : IUpdateServiceUseCase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IServicesUpdateOnlyRepository _repository;
    public UpdateServiceUseCase(
        IUnitOfWork unitOfWork,
        IServicesUpdateOnlyRepository repository)
    {
        _unitOfWork = unitOfWork;
        _repository = repository;
    }

    public async Task Execute(long id, RequestServiceJson request)
    {
        Validate(request);

        var expense = await _repository.GetById(id);

        if (expense is null)
        {
            throw new NotFoundException("O serviço não foi encontrado.");
        }

        expense.MapToUpdatedDomain(request);

        _repository.Update(expense);

        await _unitOfWork.Commit();
    }

    private void Validate(RequestServiceJson request)
    {
        var validator = new ServiceValidator();
        var result = validator.Validate(request);

        if (result.IsValid == false)
        {
            var errorMessage = result.Errors.Select(f => f.ErrorMessage).ToList();
            throw new ErrorOnValidationException(errorMessage);
        }
    }
}
