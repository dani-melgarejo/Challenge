using System.Diagnostics.CodeAnalysis;

using COTO.Factory.Challenge.Decorators;
using COTO.Factory.Challenge.Filters;
using COTO.Factory.DataAccess.Repositories;
using COTO.Factory.DomainLogic.Interfaces;
using COTO.Factory.DomainLogic.Services;
using COTO.FactoryDataAccess.Interfaces;

var builder = WebApplication.CreateBuilder(args);

/*
 Implementación provisoria de repositorio en memoria para fines de prueba y desarrollo
 es un singleton porque queremos que persista durante toda la vida de la aplicación
*/
builder.Services.AddSingleton<InMemorySaleRepository>();

//El catálogo de autos también está en memoria; son datos fijos, así que alcanza con una sola instancia
builder.Services.AddSingleton<InMemoryCarRepository>();

builder.Services.AddScoped<SaleService>();
builder.Services.AddScoped<SaleReportService>();

/*
 Utilizamos dependency injection para inyectar la implementación y no depender de la implementación concreta, sino de la interfaz.
 Cada interfaz se resuelve con un decorador, que envuelve a la clase real e imprime el tiempo de ejecución de cada método
*/
builder.Services.AddSingleton<ISaleRepository>(provider => new SaleRepositoryTimingDecorator(
    provider.GetRequiredService<InMemorySaleRepository>(),
    provider.GetRequiredService<ILogger<SaleRepositoryTimingDecorator>>()));

builder.Services.AddSingleton<ICarRepository>(provider => new CarRepositoryTimingDecorator(
    provider.GetRequiredService<InMemoryCarRepository>(),
    provider.GetRequiredService<ILogger<CarRepositoryTimingDecorator>>()));

builder.Services.AddScoped<ISaleService>(provider => new SaleServiceTimingDecorator(
    provider.GetRequiredService<SaleService>(),
    provider.GetRequiredService<ILogger<SaleServiceTimingDecorator>>()));

builder.Services.AddScoped<ISaleReportService>(provider => new SaleReportServiceTimingDecorator(
    provider.GetRequiredService<SaleReportService>(),
    provider.GetRequiredService<ILogger<SaleReportServiceTimingDecorator>>()));

//Los errores de negocio se traducen a un 400 en un único lugar, en vez de atrapar excepciones en cada controller
builder.Services.AddControllers(options => options.Filters.Add<BusinessRuleExceptionFilter>());

//Todas las respuestas de error usan el mismo formato (ProblemDetails), también el 500 de una excepción inesperada
builder.Services.AddProblemDetails();

builder.Services.AddOpenApi();

var app = builder.Build();

//Una excepción inesperada responde un 500 genérico, sin exponer detalles internos
app.UseExceptionHandler();

//Los errores que no tienen cuerpo, como un 404 o un 405, también responden ProblemDetails
app.UseStatusCodePages();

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
