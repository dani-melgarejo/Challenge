namespace COTO.Factory.Challenge.DTOs;

/// <summary>
/// DTO de respuesta del volumen de ventas total: unidades vendidas e importe con impuestos incluidos
/// </summary>
public sealed record SalesVolumeResponseDto(
    int Units,
    decimal TotalAmount);
