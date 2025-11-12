using BarberBoss.Communication.Requests;
using BarberBoss.Communication.Responses;
using BarberBoss.Domain.Entities;

namespace BarberBoss.Application.Extensions;
public static class SaleExtensions
{
    public static Sale MapToDomain(this RequestSaleJson request, List<Service> services)
    {
        var price = services.Sum(s => s.Price);
        return new Sale
        {
            Description = request.Description,
            Date = request.Date,
            Price = price,
            PaymentType = (Domain.Enums.PaymentType)request.PaymentType,
            Services = services
        };
    }

    public static ResponseRegisteredSaleJson MapToResponse(this Sale service)
    {
        return new ResponseRegisteredSaleJson
        {
            Date = service.Date
        };
    }
}
