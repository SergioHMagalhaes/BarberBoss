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

    public static ResponseRegisteredServiceJson MapToResponse(this Service service)
    {
        return new ResponseRegisteredServiceJson
        {
            Name = service.Name
        };
    }
}
