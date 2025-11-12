using BarberBoss.Communication.Requests;
using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Repositories.Services;
using FluentValidation;

namespace BarberBoss.Application.UseCases.Sales;
public class SaleValidator : AbstractValidator<RequestSaleJson>
{
    private readonly IServicesReadOnlyRepository _repository;

    public SaleValidator(IServicesReadOnlyRepository repository)
    {
        _repository = repository;

        RuleFor(sale => sale.PaymentType)
            .IsInEnum().
            WithMessage("O tipo de pagamento não é valido");

        RuleFor(sale => sale.ServicesIds)
            .NotEmpty()
            .WithMessage("É obrigatorio selecionar um serviço");

        RuleForEach(x => x.ServicesIds)
            .GreaterThan(0)
            .WithMessage("ID de serviço inválido (deve ser maior que 0).")
            .When(x => x.ServicesIds != null);

        RuleFor(x => x.ServicesIds)
            .MustAsync(async (ids, cancellationToken) => await DoAllServicesExist(ids))
            .WithMessage("Um ou mais Serviços selecionados são inválidos ou não existem no banco de dados.")
            .When(x => x.ServicesIds != null && x.ServicesIds.Count != 0);
    }

    private async Task<bool> DoAllServicesExist(List<long> serviceIds)
    {
        if (serviceIds == null || serviceIds.Count == 0)
        {
            return true;
        }

        var distinctIds = serviceIds.Distinct();
        var distinctIdsCount = distinctIds.Count();

        var existingServicesCount = await _repository.CountByIds(serviceIds);

        return existingServicesCount == distinctIdsCount;
    }
}
