using BarberBoss.Communication.Requests;
using BarberBoss.Communication.Responses;
using BarberBoss.Domain.Entities;

namespace BarberBoss.Application.Extensions;
public static class ServiceExtensions
{
    public static Service MapToDomain(this RequestServiceJson request)
    {
        return new Service
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price
        };
    }

    public static void MapToUpdatedDomain(this Service service, RequestServiceJson request)
    {
        service.Name = request.Name;
        service.Description = request.Description;
        service.Price = request.Price;
    }

    public static ResponseRegisteredServiceJson MapToResponse(this Service service)
    {
        return new ResponseRegisteredServiceJson
        {
            Name = service.Name
        };
    }

    public static ResponseServicesJson MapToResponse(this IEnumerable<Service> services)
    {
        return new ResponseServicesJson
        {
            Services = [.. services.Select(s => new ResponseShortServiceJson
            {
                Id = s.Id,
                Name = s.Name,
                Price = s.Price
            })]
        };
    }

    public static ResponseServiceJson MapToResponseDetailed(this Service service)
    {
        return new ResponseServiceJson
        {
            Id = service.Id,
            Name = service.Name,
            Description = service.Description,
            Price = service.Price
        };
    }
}
