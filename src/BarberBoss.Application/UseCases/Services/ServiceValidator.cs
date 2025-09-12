using BarberBoss.Communication.Requests;
using FluentValidation;

namespace BarberBoss.Application.UseCases.Services;
public class ServiceValidator : AbstractValidator<RequestServiceJson>
{
    public ServiceValidator()
    {
        RuleFor(service => service.Name)
            .NotEmpty()
            .WithMessage("Service name is required.");
  
        RuleFor(service => service.Price)
            .GreaterThan(0)
            .WithMessage("Service price must be greater than zero.");
    }
}
