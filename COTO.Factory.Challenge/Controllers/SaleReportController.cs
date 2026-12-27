using Microsoft.AspNetCore.Mvc;
using COTO.Factory.Challenge.DTOs;
using COTO.Factory.DomainLogic.Interfaces;

namespace COTO.Factory.Challenge.Controllers;

[Route("api/sales/reports")]
[ApiController]
public class SaleReportController : ControllerBase
{
    private readonly ISaleReportService _saleReportService;

    public SaleReportController(ISaleReportService saleReportService) => _saleReportService = saleReportService;

    /// <summary>
    /// Volumen de ventas total
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpGet("total-volume")]
    [ProducesResponseType<SalesVolumeResponseDto>(StatusCodes.Status200OK, "application/json")]
    public async Task<ActionResult<SalesVolumeResponseDto>> GetTotalVolumeAsync(CancellationToken cancellationToken)
    {
        var volume = await _saleReportService.GetTotalVolumeAsync(cancellationToken);

        return Ok(new SalesVolumeResponseDto(volume.Units, volume.TotalAmount));
    }

    /// <summary>
    /// Volumen de ventas por centro de distribución
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpGet("volume-by-distribution-center")]
    [ProducesResponseType<IReadOnlyCollection<DistributionCenterSalesVolumeResponseDto>>(StatusCodes.Status200OK, "application/json")]
    public async Task<ActionResult<IReadOnlyCollection<DistributionCenterSalesVolumeResponseDto>>> GetVolumeByDistributionCenterAsync(
        CancellationToken cancellationToken)
    {
        var volumes = await _saleReportService.GetVolumeByDistributionCenterAsync(cancellationToken);

        return Ok(volumes
            .Select(volume => new DistributionCenterSalesVolumeResponseDto(
                volume.DistributionCenter,
                volume.Units,
                volume.TotalAmount))
            .ToArray());
    }

    /// <summary>
    /// Porcentaje de unidades de cada modelo vendido en cada centro sobre el total de ventas
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpGet("car-model-percentage-by-distribution-center")]
    [ProducesResponseType<IReadOnlyCollection<CarModelSalesPercentageResponseDto>>(StatusCodes.Status200OK, "application/json")]
    public async Task<ActionResult<IReadOnlyCollection<CarModelSalesPercentageResponseDto>>> GetCarModelPercentageByDistributionCenterAsync(
        CancellationToken cancellationToken)
    {
        var percentages = await _saleReportService.GetCarModelPercentageByDistributionCenterAsync(cancellationToken);

        return Ok(percentages
            .Select(percentage => new CarModelSalesPercentageResponseDto(
                percentage.DistributionCenter,
                percentage.CarType,
                percentage.Units,
                percentage.Percentage))
            .ToArray());
    }
}
