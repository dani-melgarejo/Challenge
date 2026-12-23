using System.ComponentModel.DataAnnotations;

namespace COTO.Factory.Challenge.DTOs;

/// <summary>
/// DTO de requerimiento para la inserción de una venta
/// no quiero que se herede esta clase ni que se le cambien los valores una vez creado
/// </summary>
public sealed class CreateSaleRequestDto
{
    [Required]
    public required string DistributionCenter { get; init; }

    [Required]
    public required string CarType { get; init; }
}
