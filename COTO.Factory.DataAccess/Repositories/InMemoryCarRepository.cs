using COTO.Factory.DataAccess.Entities;
using COTO.FactoryDataAccess.Enums;
using COTO.FactoryDataAccess.Interfaces;

namespace COTO.Factory.DataAccess.Repositories;

/// <summary>
/// Implementación temporal del catálogo de autos en memoria
/// </summary>
public sealed class InMemoryCarRepository : ICarRepository
{
    private static readonly IReadOnlyDictionary<CarTypeEnum, Car> Cars =
        new Dictionary<CarTypeEnum, Car>
        {
            [CarTypeEnum.Sedan] = new() { CarType = CarTypeEnum.Sedan, Name = "Sedan", Price = 8000 },
            [CarTypeEnum.SVU] = new() { CarType = CarTypeEnum.SVU, Name = "SVU", Price = 9500 },
            [CarTypeEnum.Offroad] = new() { CarType = CarTypeEnum.Offroad, Name = "Offroad", Price = 12500 },
            [CarTypeEnum.Sport] = new()
            {
                CarType = CarTypeEnum.Sport,
                Name = "Sport",
                Price = 18200,
                Tax =
                [
                    new Tax
                    {
                        Id = Guid.Parse("f4f3f3a2-2dc9-4c1e-bf2d-63a6f4dc0a27"),
                        Name = "Sport extra tax",
                        Value = 7
                    }
                ]
            }
        };

    /// <inheritdoc />
    public Task<Car?> GetByTypeAsync(CarTypeEnum carType, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Cars.TryGetValue(carType, out var car);
        return Task.FromResult(car);
    }
}
