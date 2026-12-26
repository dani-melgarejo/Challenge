using COTO.Factory.DataAccess.Entities;
using COTO.Factory.DomainLogic.Exceptions;
using COTO.Factory.DomainLogic.Interfaces;
using COTO.Factory.DomainLogic.Models;
using COTO.FactoryDataAccess.Enums;
using COTO.FactoryDataAccess.Interfaces;

namespace COTO.Factory.DomainLogic.Services;

public sealed class SaleService(ISaleRepository saleRepository, ICarRepository carRepository) : ISaleService
{

    /// <inheritdoc />
    public async Task<SaleCreationResult> CreateAsync(
        string distributionCenter,
        string carType,
        CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<DistributionCenterEnum>(distributionCenter, true, out var parsedDistributionCenter)
            || !Enum.IsDefined(parsedDistributionCenter))
        {
            throw new BusinessRuleException($"Centro de distribución desconocido '{distributionCenter}'.");
        }

        if (!Enum.TryParse<CarTypeEnum>(carType, true, out var parsedCarType)
            || !Enum.IsDefined(parsedCarType))
        {
            throw new BusinessRuleException($"Tipo de auto desconocido '{carType}'.");
        }

        //No nos interesa la hora de la venta, solo la fecha, por eso usamos DateOnly
        var saleDate = DateOnly.FromDateTime(DateTime.UtcNow);
        
        //Normalmente el id de la venta lo genera la base de datos, pero como estamos trabajando con un repositorio en memoria, lo generamos aca
        var saleId = Guid.NewGuid();
        var car = await carRepository.GetByTypeAsync(parsedCarType, cancellationToken)
            ?? throw new BusinessRuleException($"Tipo de auto desconocido '{parsedCarType}'.");

        var price = car.Price;
        var appliedTax = car.Tax.FirstOrDefault();
        var taxRate = appliedTax == null ? 0m : appliedTax.Value / 100m;
        var totalPrice = price + price * taxRate;
        var sale = new Sale
        {
            DistributionCenter = parsedDistributionCenter,
            Car = car,
            Quantity = 1,//Asumimos que siempre es una unidad de venta
            SubtotalPrice = price,
            TotalPrice = totalPrice,
            ApplyTax = appliedTax,
            SaleDate = saleDate
        };

        await saleRepository.CreateAsync(saleId, sale, cancellationToken);
        return new SaleCreationResult(saleId, saleDate, price, totalPrice);
    }
}
