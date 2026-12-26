using COTO.Factory.DomainLogic.Interfaces;
using COTO.Factory.DomainLogic.Models;

namespace COTO.Factory.Challenge.Decorators;

/// <summary>
/// Decorador de <see cref="ISaleService"/>: delega en el servicio real e imprime el tiempo de ejecución de cada método
/// </summary>
public sealed class SaleServiceTimingDecorator(ISaleService inner, ILogger<SaleServiceTimingDecorator> logger)
    : TimingDecorator<ISaleService>(inner, logger), ISaleService
{
    /// <inheritdoc />
    public Task<SaleCreationResult> CreateAsync(
        string distributionCenter,
        string carType,
        CancellationToken cancellationToken) =>
        MeasureAsync(() => Inner.CreateAsync(distributionCenter, carType, cancellationToken));
}
