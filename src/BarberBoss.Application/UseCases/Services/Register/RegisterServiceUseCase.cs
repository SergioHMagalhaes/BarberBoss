using BarberBoss.Application.Extensions;
using BarberBoss.Communication.Requests;
using BarberBoss.Communication.Responses;
using BarberBoss.Domain.Repositories;
using BarberBoss.Domain.Repositories.Services;
using BarberBoss.Exception.ExceptionBase;

namespace BarberBoss.Application.UseCases.Services.Register;
public class RegisterServiceUseCase : IRegisterServiceUseCase
{
    private readonly  IServicesWriteOnlyRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterServiceUseCase(
        IServicesWriteOnlyRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }
    public async Task<ResponseRegisteredServiceJson> Execute(RequestServiceJson request)
    {
        Validate(request);

        var entity = request.MapToDomain();

        await _repository.Add(entity);
        await _unitOfWork.Commit();

        return entity.MapToResponse();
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
