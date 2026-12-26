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
        if (!TryParseName<DistributionCenterEnum>(distributionCenter, out var parsedDistributionCenter))
        {
            throw new BusinessRuleException($"Centro de distribución desconocido '{distributionCenter}'.");
        }

        if (!TryParseName<CarTypeEnum>(carType, out var parsedCarType))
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

    /// <summary>
    /// Convierte el texto al valor del enum solo si coincide con uno de sus nombres, sin distinguir mayúsculas.
    /// No usamos Enum.TryParse porque también acepta números ("1") y listas separadas por comas ("North,South")
    /// </summary>
    private static bool TryParseName<TEnum>(string text, out TEnum value) where TEnum : struct, Enum
    {
        foreach (var candidate in Enum.GetValues<TEnum>())
        {
            if (string.Equals(candidate.ToString(), text, StringComparison.OrdinalIgnoreCase))
            {
                value = candidate;
                return true;
            }
        }

        value = default;
        return false;
    }
}
