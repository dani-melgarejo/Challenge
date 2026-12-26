using COTO.Factory.DataAccess.Entities;
using COTO.FactoryDataAccess.Enums;
using COTO.FactoryDataAccess.Interfaces;
using System.Collections.Concurrent;

namespace COTO.Factory.DataAccess.Repositories;

/// <summary>
/// Implementación temporal de persistencia de datos en memoria
/// </summary>
public sealed class InMemorySaleRepository : ISaleRepository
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

    private readonly ConcurrentDictionary<Guid, Sale> _sales = new();

    /// <inheritdoc />
    public Task<Car?> GetCarByTypeAsync(CarTypeEnum carType, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Cars.TryGetValue(carType, out var car);
        return Task.FromResult(car);
    }

    /// <inheritdoc />
    public Task CreateAsync(Guid saleId, Sale sale, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!_sales.TryAdd(saleId, sale))
        {
            throw new InvalidOperationException($"Ya existe una venta con ID '{saleId}'.");
        }

        return Task.CompletedTask;
    }
}
