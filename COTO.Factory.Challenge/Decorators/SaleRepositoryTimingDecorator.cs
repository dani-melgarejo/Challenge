using COTO.Factory.DataAccess.Entities;
using COTO.FactoryDataAccess.Interfaces;

namespace COTO.Factory.Challenge.Decorators;

/// <summary>
/// Decorador de <see cref="ISaleRepository"/>: delega en el repositorio real e imprime el tiempo de ejecución de cada método
/// </summary>
public sealed class SaleRepositoryTimingDecorator(ISaleRepository inner, ILogger<SaleRepositoryTimingDecorator> logger)
    : TimingDecorator<ISaleRepository>(inner, logger), ISaleRepository
{
    /// <inheritdoc />
    public Task CreateAsync(Guid saleId, Sale sale, CancellationToken cancellationToken) =>
        MeasureAsync(() => Inner.CreateAsync(saleId, sale, cancellationToken));

    /// <inheritdoc />
    public Task<IReadOnlyCollection<Sale>> GetAllAsync(CancellationToken cancellationToken) =>
        MeasureAsync(() => Inner.GetAllAsync(cancellationToken));
}
