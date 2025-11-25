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

    public static ResponseSalesJson MapToResponse(this IEnumerable<Sale> sales)
    {
        return new ResponseSalesJson
        {
            Sales = [.. sales.Select(s => new ResponseShortSaleJson
            {
                Id = s.Id,
                ServiceName = [.. s.Services.Select(s => s.Name)],
                Price = s.Price
            })]
        };
    }
    public static ResponseSaleJson MapToResponseDetailed(this Sale sale)
    {
        return new ResponseSaleJson
        {
            Id = sale.Id,
            Description = sale.Description,
            Price = sale.Price,
            PaymentType = (Communication.Enums.PaymentType)sale.PaymentType,
            Date = sale.Date,
            Services = [.. sale.Services.Select(sevice => new ResponseShortServiceJson
            {
                Id = sevice.Id,
                Name = sevice.Name,
                Price = sevice.Price
            })]
        };
    }
}
