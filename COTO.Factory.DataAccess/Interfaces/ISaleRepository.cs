using COTO.Factory.DataAccess.Entities;

namespace COTO.FactoryDataAccess.Interfaces;

public interface ISaleRepository
{
    /// <summary>
    /// Inserta una venta
    /// </summary>
    /// <param name="saleId"></param>
    /// <param name="sale"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    Task CreateAsync(Guid saleId, Sale sale, CancellationToken cancellationToken);

    /// <summary>
    /// Obtiene todas las ventas registradas
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<IReadOnlyCollection<Sale>> GetAllAsync(CancellationToken cancellationToken);
}
