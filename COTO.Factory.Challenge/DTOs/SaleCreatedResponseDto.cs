namespace COTO.Factory.Challenge.DTOs;

/// <summary>
/// DTO de respuesta de la inserción de una venta
/// </summary>
public sealed record SaleCreatedResponseDto(
    Guid Id,
    DateOnly SaleDate,
    decimal SubtotalPrice,
    decimal TotalPrice);
