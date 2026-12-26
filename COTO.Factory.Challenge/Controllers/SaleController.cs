using Microsoft.AspNetCore.Mvc;
using COTO.Factory.Challenge.DTOs;
using COTO.Factory.DomainLogic.Interfaces;

namespace COTO.Factory.Challenge.Controllers;

[ApiController]
[Route("api/sales")]
public class SaleController : ControllerBase
{
    private readonly ISaleService _saleService;

    public SaleController(ISaleService saleService) => _saleService = saleService;

    /// <summary>
    /// Post de creacion de venta
    /// </summary>
    /// <param name="request"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost]
    [ProducesResponseType<SaleCreatedResponseDto>(StatusCodes.Status201Created, "application/json")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, "application/problem+json")]
    public async Task<ActionResult<SaleCreatedResponseDto>> CreateAsync(
        [FromBody] CreateSaleRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _saleService.CreateAsync(
            request.DistributionCenter,
            request.CarType,
            cancellationToken);

        //En el caso exitoso devolvemos un 201 Created por convención
        return StatusCode(StatusCodes.Status201Created, new SaleCreatedResponseDto(
            result.Id,
            result.SaleDate,
            result.SubtotalPrice,
            result.TotalPrice));
    }
}
