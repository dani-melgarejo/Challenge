using COTO.Factory.DomainLogic.Models;

namespace COTO.Factory.DomainLogic.Interfaces;

public interface ISaleReportService
{
    /// <summary>
    /// Obtiene el volumen de ventas total de la empresa
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<SalesVolume> GetTotalVolumeAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene el volumen de ventas de cada centro de distribución, también de los que no tienen ventas
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyCollection<DistributionCenterSalesVolume>> GetVolumeByDistributionCenterAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene el porcentaje de unidades de cada modelo vendido en cada centro sobre el total de ventas de la empresa
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyCollection<CarModelSalesPercentage>> GetCarModelPercentageByDistributionCenterAsync(CancellationToken cancellationToken);
}
