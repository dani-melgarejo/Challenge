using System.Diagnostics.CodeAnalysis;

using COTO.Factory.DataAccess.Repositories;
using COTO.Factory.DomainLogic.Interfaces;
using COTO.Factory.DomainLogic.Services;
using COTO.FactoryDataAccess.Interfaces;

var builder = WebApplication.CreateBuilder(args);

/*
 Implementación provisoria de repositorio en memoria para fines de prueba y desarrollo
 es un singleton porque queremos que persista durante toda la vida de la aplicación
*/
builder.Services.AddSingleton<ISaleRepository, InMemorySaleRepository>();

//El catálogo de autos también está en memoria; son datos fijos, así que alcanza con una sola instancia
builder.Services.AddSingleton<ICarRepository, InMemoryCarRepository>();

//Utilizamos dependency injection para inyectar la implementación y no depender de la implementación concreta, sino de la interfaz
builder.Services.AddScoped<ISaleService, SaleService>();

builder.Services.AddControllers();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

[ExcludeFromCodeCoverage]
public partial class Program
{
}
