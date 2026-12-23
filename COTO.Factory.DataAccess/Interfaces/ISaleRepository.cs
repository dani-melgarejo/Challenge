using COTO.Factory.DataAccess.Entities;
using COTO.FactoryDataAccess.Enums;

namespace COTO.FactoryDataAccess.Interfaces;

public interface ISaleRepository
{
    /// <summary>
    /// Obtiene la entidad Car x tipo para obtener el precio
    /// </summary>
    /// <param name="carType"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Car?> GetCarByTypeAsync(CarTypeEnum carType, CancellationToken cancellationToken);

    /// <summary>
    /// Inserta una venta
    /// </summary>
    /// <param name="saleId"></param>
    /// <param name="sale"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    Task CreateAsync(Guid saleId, Sale sale, CancellationToken cancellationToken);
}
