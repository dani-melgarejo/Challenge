namespace COTO.Factory.Challenge.DTOs;

public sealed record SaleCreatedResponseDto(
    Guid Id,
    DateOnly SaleDate,
    decimal SubtotalPrice,
    decimal TotalPrice);
