using COTO.Factory.DataAccess.Entities;
using COTO.FactoryDataAccess.Enums;

namespace COTO.FactoryDataAccess.Interfaces;

public interface ICarRepository
{
    /// <summary>
    /// Obtiene la entidad Car x tipo para obtener el precio
    /// </summary>
    /// <param name="carType"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<Car?> GetByTypeAsync(CarTypeEnum carType, CancellationToken cancellationToken);
}
