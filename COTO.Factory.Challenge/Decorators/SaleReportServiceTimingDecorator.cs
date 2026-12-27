using COTO.Factory.DomainLogic.Interfaces;
using COTO.Factory.DomainLogic.Models;

namespace COTO.Factory.Challenge.Decorators;

/// <summary>
/// Decorador de <see cref="ISaleReportService"/>: delega en el servicio real e imprime el tiempo de ejecución de cada método
/// </summary>
public sealed class SaleReportServiceTimingDecorator(ISaleReportService inner, ILogger<SaleReportServiceTimingDecorator> logger)
    : TimingDecorator<ISaleReportService>(inner, logger), ISaleReportService
{
    /// <inheritdoc />
    public Task<SalesVolume> GetTotalVolumeAsync(CancellationToken cancellationToken) =>
        MeasureAsync(() => Inner.GetTotalVolumeAsync(cancellationToken));

    /// <inheritdoc />
    public Task<IReadOnlyCollection<DistributionCenterSalesVolume>> GetVolumeByDistributionCenterAsync(
        CancellationToken cancellationToken) =>
        MeasureAsync(() => Inner.GetVolumeByDistributionCenterAsync(cancellationToken));

    /// <inheritdoc />
    public Task<IReadOnlyCollection<CarModelSalesPercentage>> GetCarModelPercentageByDistributionCenterAsync(
        CancellationToken cancellationToken) =>
        MeasureAsync(() => Inner.GetCarModelPercentageByDistributionCenterAsync(cancellationToken));
}
