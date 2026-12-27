namespace COTO.Factory.DomainLogic.Models;

/// <summary>
/// Volumen de ventas: unidades vendidas e importe total, con impuestos incluidos
/// </summary>
/// <param name="Units"></param>
/// <param name="TotalAmount"></param>
public sealed record SalesVolume(int Units, decimal TotalAmount);
