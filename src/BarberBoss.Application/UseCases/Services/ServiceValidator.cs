using BarberBoss.Communication.Requests;
using FluentValidation;

namespace BarberBoss.Application.UseCases.Services;
public class ServiceValidator : AbstractValidator<RequestServiceJson>
{
    public ServiceValidator()
    {
        RuleFor(service => service.Name)
            .NotEmpty()
            .WithMessage("O nome é obrigatório.");
  
        RuleFor(service => service.Price)
            .GreaterThan(0)
            .WithMessage("O preço do serviço não pode ser igual ou menor que zero.");
    }
}
