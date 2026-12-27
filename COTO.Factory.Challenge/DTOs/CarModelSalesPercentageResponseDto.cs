namespace COTO.Factory.Challenge.DTOs;

/// <summary>
/// DTO de respuesta con las unidades de un modelo vendidas en un centro
/// y el porcentaje que representan sobre el total de unidades vendidas
/// </summary>
public sealed record CarModelSalesPercentageResponseDto(
    string DistributionCenter,
    string CarType,
    int Units,
    decimal Percentage);
