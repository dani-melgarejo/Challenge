using COTO.FactoryDataAccess.Enums;

namespace COTO.Factory.DataAccess.Entities;

/// <summary>
/// 
/// </summary>
public class Sale
{
    public DistributionCenterEnum DistributionCenter { get; set; }
    
    public required Car Car { get; set; }

    public int Quantity { get; set; }

    public decimal TotalPrice { get; set; }

    public decimal SubtotalPrice { get; set; }

    public Tax? ApplyTax { get; set; }

    public DateOnly SaleDate { get; set; }
}
