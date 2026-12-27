namespace COTO.Factory.Challenge.DTOs;

/// <summary>
/// DTO de respuesta del volumen de ventas de un centro de distribución
/// </summary>
public sealed record DistributionCenterSalesVolumeResponseDto(
    string DistributionCenter,
    int Units,
    decimal TotalAmount);
