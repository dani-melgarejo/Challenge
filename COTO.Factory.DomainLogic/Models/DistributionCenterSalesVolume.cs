namespace COTO.Factory.DomainLogic.Models;

/// <summary>
/// Volumen de ventas de un centro de distribución
/// </summary>
/// <param name="DistributionCenter"></param>
/// <param name="Units"></param>
/// <param name="TotalAmount"></param>
public sealed record DistributionCenterSalesVolume(string DistributionCenter, int Units, decimal TotalAmount);
