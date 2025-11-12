using BarberBoss.Application.Extensions;
using BarberBoss.Communication.Requests;
using BarberBoss.Communication.Responses;
using BarberBoss.Domain.Repositories;
using BarberBoss.Domain.Repositories.Sales;
using BarberBoss.Domain.Repositories.Services;
using BarberBoss.Exception.ExceptionBase;

namespace BarberBoss.Application.UseCases.Sales.Register;
public class RegisterSaleUseCase : IRegisterSaleUseCase
{
    private readonly ISalesWriteOnlyRepository _repository;
    private readonly IServicesReadOnlyRepository _serviceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterSaleUseCase(
        ISalesWriteOnlyRepository repository,
        IServicesReadOnlyRepository serviceRepository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _serviceRepository = serviceRepository;
    }

    public async Task<ResponseRegisteredSaleJson> Execute(RequestSaleJson request)
    {
        Validate(request);

        var services = await _serviceRepository.GetByIds(request.ServicesIds);

        var entity = request.MapToDomain(services);

        await _repository.Add(entity);
        await _unitOfWork.Commit();

        return entity.MapToResponse();
    }

    private async Task Validate(RequestSaleJson request)
    {
        var validator = new SaleValidator(_serviceRepository);
        var result = await validator.ValidateAsync(request);

        if (result.IsValid == false)
        {
            var errorMessage = result.Errors.Select(f => f.ErrorMessage).ToList();
            throw new ErrorOnValidationException(errorMessage);
        }
    }
}
