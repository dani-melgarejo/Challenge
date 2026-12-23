using COTO.FactoryDataAccess.Enums;

namespace COTO.Factory.DataAccess.Entities;

public class Car
{
    public Car()
    {
        Tax = []; //Instanciar listas es una buena práctica para evitar errores de referencia nula
    }
    public List<Tax> Tax { get; set; }

    public CarTypeEnum CarType { get; set; }

    public decimal Price { get; set; }

    public Guid Id { get; set; }

    public required string Name { get; set; }

}
