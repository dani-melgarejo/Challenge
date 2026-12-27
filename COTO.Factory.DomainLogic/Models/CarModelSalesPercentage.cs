namespace COTO.Factory.DomainLogic.Models;

/// <summary>
/// Unidades de un modelo vendidas en un centro y el porcentaje que representan sobre el total de unidades vendidas por la empresa
/// </summary>
/// <param name="DistributionCenter"></param>
/// <param name="CarType"></param>
/// <param name="Units"></param>
/// <param name="Percentage"></param>
public sealed record CarModelSalesPercentage(string DistributionCenter, string CarType, int Units, decimal Percentage);
