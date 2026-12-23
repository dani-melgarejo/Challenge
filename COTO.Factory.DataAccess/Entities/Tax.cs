namespace COTO.Factory.DataAccess.Entities;

/// <summary>
/// 
/// </summary>
public class Tax
{
    public Guid Id { get; set; }

    public required string Name { get; set; }

    public decimal Value { get; set; }
}
