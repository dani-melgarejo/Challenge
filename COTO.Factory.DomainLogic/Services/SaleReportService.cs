using COTO.Factory.DomainLogic.Interfaces;
using COTO.Factory.DomainLogic.Models;
using COTO.FactoryDataAccess.Enums;
using COTO.FactoryDataAccess.Interfaces;

namespace COTO.Factory.DomainLogic.Services;

public sealed class SaleReportService(ISaleRepository saleRepository) : ISaleReportService
{
    /// <inheritdoc />
    public async Task<SalesVolume> GetTotalVolumeAsync(CancellationToken cancellationToken)
    {
        var sales = await saleRepository.GetAllAsync(cancellationToken);

        return new SalesVolume(sales.Sum(sale => sale.Quantity), sales.Sum(sale => sale.TotalPrice));
    }

    /// <inheritdoc />
    public async Task<IReadOnlyCollection<DistributionCenterSalesVolume>> GetVolumeByDistributionCenterAsync(
        CancellationToken cancellationToken)
    {
        var sales = await saleRepository.GetAllAsync(cancellationToken);

        //Se recorren todos los centros para que también figuren, en cero, los que no tienen ventas
        return Enum.GetValues<DistributionCenterEnum>()
            .Select(center =>
            {
                var centerSales = sales.Where(sale => sale.DistributionCenter == center).ToArray();

                return new DistributionCenterSalesVolume(
                    center.ToString(),
                    centerSales.Sum(sale => sale.Quantity),
                    centerSales.Sum(sale => sale.TotalPrice));
            })
            .ToArray();
    }

    /// <inheritdoc />
    public async Task<IReadOnlyCollection<CarModelSalesPercentage>> GetCarModelPercentageByDistributionCenterAsync(
        CancellationToken cancellationToken)
    {
        var sales = await saleRepository.GetAllAsync(cancellationToken);
        var totalUnits = sales.Sum(sale => sale.Quantity);

        return Enum.GetValues<DistributionCenterEnum>()
            .SelectMany(center => Enum.GetValues<CarTypeEnum>().Select(carType =>
            {
                var units = sales
                    .Where(sale => sale.DistributionCenter == center && sale.Car.CarType == carType)
                    .Sum(sale => sale.Quantity);

                //Sin ventas no hay total sobre el cual calcular: el porcentaje queda en cero en vez de dividir por cero
                var percentage = totalUnits == 0 ? 0m : Math.Round(units * 100m / totalUnits, 2);

                return new CarModelSalesPercentage(center.ToString(), carType.ToString(), units, percentage);
            }))
            .ToArray();
    }
}
