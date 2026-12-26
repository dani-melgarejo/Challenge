using COTO.Factory.DataAccess.Entities;
using COTO.FactoryDataAccess.Interfaces;
using System.Collections.Concurrent;

namespace COTO.Factory.DataAccess.Repositories;

/// <summary>
/// Implementación temporal de persistencia de datos en memoria
/// </summary>
public sealed class InMemorySaleRepository : ISaleRepository
{
    private readonly ConcurrentDictionary<Guid, Sale> _sales = new();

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
