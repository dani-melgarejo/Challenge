using COTO.Factory.DataAccess.Entities;
using COTO.FactoryDataAccess.Enums;
using COTO.FactoryDataAccess.Interfaces;

namespace COTO.Factory.Challenge.Decorators;

/// <summary>
/// Decorador de <see cref="ICarRepository"/>: delega en el repositorio real e imprime el tiempo de ejecución de cada método
/// </summary>
public sealed class CarRepositoryTimingDecorator(ICarRepository inner, ILogger<CarRepositoryTimingDecorator> logger)
    : TimingDecorator<ICarRepository>(inner, logger), ICarRepository
{
    /// <inheritdoc />
    public Task<Car?> GetByTypeAsync(CarTypeEnum carType, CancellationToken cancellationToken) =>
        MeasureAsync(() => Inner.GetByTypeAsync(carType, cancellationToken));
}
