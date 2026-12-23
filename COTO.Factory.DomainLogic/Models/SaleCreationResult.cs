namespace COTO.Factory.DomainLogic.Models;

/// <summary>
/// DTO de creacion de una Venta
/// </summary>
/// <param name="Id"></param>
/// <param name="SaleDate"></param>
/// <param name="SubtotalPrice"></param>
/// <param name="TotalPrice"></param>
public sealed record SaleCreationResult(
    Guid Id,
    DateOnly SaleDate,
    decimal SubtotalPrice,
    decimal TotalPrice);
