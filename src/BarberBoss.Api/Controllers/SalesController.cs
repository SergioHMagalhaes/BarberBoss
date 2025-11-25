using BarberBoss.Application.UseCases.Sales.Delete;
using BarberBoss.Application.UseCases.Sales.GetAll;
using BarberBoss.Application.UseCases.Sales.GetById;
using BarberBoss.Application.UseCases.Sales.Register;
using BarberBoss.Application.UseCases.Services.Delete;
using BarberBoss.Application.UseCases.Services.GetAll;
using BarberBoss.Application.UseCases.Services.GetById;
using BarberBoss.Application.UseCases.Services.Register;
using BarberBoss.Application.UseCases.Services.Update;
using BarberBoss.Communication.Requests;
using BarberBoss.Communication.Responses;
using Microsoft.AspNetCore.Mvc;

namespace BarberBoss.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class SalesController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ResponseRegisteredSaleJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register(
        [FromServices] IRegisterSaleUseCase useCase,
        [FromBody] RequestSaleJson request)
    {
        var response = await useCase.Execute(request);

        return Created(string.Empty, response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(ResponseSalesJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAllSales([FromServices] IGetAllSalesUseCase useCase)
    {
        var response = await useCase.Execute();

        if (response.Sales.Count != 0)
            return Ok(response);

        return NoContent();
    }

    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(typeof(ResponseSaleJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetById(
        [FromServices] IGetSaleByIdUseCase useCase,
        [FromRoute] long id)
    {
        var response = await useCase.Execute(id);

        return Ok(response);

    }

    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        [FromServices] IDeleteSaleUseCase useCase,
        [FromRoute] long id)
    {
        await useCase.Execute(id);

        return NoContent();

    }

}
