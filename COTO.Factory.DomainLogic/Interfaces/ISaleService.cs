using COTO.Factory.DomainLogic.Models;

namespace COTO.Factory.DomainLogic.Interfaces;

public interface ISaleService
{
    /// <summary>
    /// Crea una venta en el sistema
    /// </summary>
    /// <param name="distributionCenter"></param>
    /// <param name="carType"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task<SaleCreationResult> CreateAsync(string distributionCenter, string carType, CancellationToken cancellationToken);

}
