using System.Net;
using System.Net.Http.Json;
using COTO.Factory.Challenge.DTOs;
using COTO.Factory.DataAccess.Entities;
using COTO.Factory.DataAccess.Repositories;
using COTO.FactoryDataAccess.Enums;
using COTO.FactoryDataAccess.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace COTO.Factory.Test;

public sealed class SaleControllerIntegrationTests
{
    [Fact]
    public async Task CreateAsync_WithValidSale_ReturnsCreated()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var request = new CreateSaleRequestDto
        {
            DistributionCenter = "North",
            CarType = "Sedan"
        };

        var response = await client.PostAsJsonAsync("/api/sales", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var sale = await response.Content.ReadFromJsonAsync<SaleCreatedResponseDto>();
        Assert.NotNull(sale);
        Assert.NotEqual(Guid.Empty, sale.Id);
        Assert.Equal(DateOnly.FromDateTime(DateTime.UtcNow), sale.SaleDate);
        Assert.Equal(8000m, sale.SubtotalPrice);
        Assert.Equal(8000m, sale.TotalPrice);
    }

    [Fact]
    public async Task CreateAsync_WithSportCar_AppliesSevenPercentTax()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var request = new CreateSaleRequestDto
        {
            DistributionCenter = "North",
            CarType = "Sport"
        };

        var response = await client.PostAsJsonAsync("/api/sales", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var sale = await response.Content.ReadFromJsonAsync<SaleCreatedResponseDto>();
        Assert.NotNull(sale);
        Assert.Equal(18200m, sale.SubtotalPrice);
        Assert.Equal(19474m, sale.TotalPrice);
    }

    [Fact]
    public async Task CreateAsync_WithUnknownDistributionCenter_ReturnsBadRequest()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var request = new CreateSaleRequestDto
        {
            DistributionCenter = "Unknown",
            CarType = "Sedan"
        };

        var response = await client.PostAsJsonAsync("/api/sales", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(
            "Centro de distribución desconocido 'Unknown'",
            await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task CreateAsync_WithUnknownCarType_ReturnsBadRequestAsProblemDetails()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var request = new CreateSaleRequestDto
        {
            DistributionCenter = "North",
            CarType = "Unknown"
        };

        var response = await client.PostAsJsonAsync("/api/sales", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal("Tipo de auto desconocido 'Unknown'.", problem.Detail);
    }

    [Fact]
    public async Task CreateAsync_WhenCarTypeIsNotInCatalog_ReturnsBadRequest()
    {
        //El tipo existe pero el catálogo no tiene un auto cargado: con el repositorio en memoria no puede pasar, por eso lo reemplazamos
        await using var factory = CreateFactoryWith(services =>
            services.AddSingleton<ICarRepository>(new EmptyCarRepositoryStub()));
        using var client = factory.CreateClient();

        var request = new CreateSaleRequestDto
        {
            DistributionCenter = "North",
            CarType = "Sedan"
        };

        var response = await client.PostAsJsonAsync("/api/sales", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(
            "Tipo de auto desconocido 'Sedan'",
            await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task CreateAsync_WhenRepositoryFails_ReturnsInternalServerErrorWithoutDetails()
    {
        //Una falla interna no es culpa del cliente: no puede terminar como un 400 ni mostrar el mensaje de la excepción
        const string internalMessage = "Falla interna del repositorio";

        await using var factory = CreateFactoryWith(services =>
            services.AddSingleton<ISaleRepository>(
                new FailingSaleRepositoryStub(new InvalidOperationException(internalMessage))));
        using var client = factory.CreateClient();

        var request = new CreateSaleRequestDto
        {
            DistributionCenter = "North",
            CarType = "Sedan"
        };

        var response = await client.PostAsJsonAsync("/api/sales", request);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.DoesNotContain(internalMessage, await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateSaleId_ThrowsInvalidOperationException()
    {
        var repository = new InMemorySaleRepository();
        var saleId = Guid.NewGuid();
        var sale = new Sale
        {
            DistributionCenter = DistributionCenterEnum.North,
            Car = new Car
            {
                CarType = CarTypeEnum.Sedan,
                Name = "Sedan",
                Price = 8000
            },
            Quantity = 1,
            SubtotalPrice = 8000,
            TotalPrice = 8000,
            SaleDate = DateOnly.FromDateTime(DateTime.UtcNow)
        };

        await repository.CreateAsync(saleId, sale, CancellationToken.None);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => repository.CreateAsync(saleId, sale, CancellationToken.None));

        Assert.Contains(saleId.ToString(), exception.Message);
    }

    /// <summary>
    /// Levanta la API reemplazando solo los servicios indicados; el resto queda como en la aplicación real
    /// </summary>
    private static WebApplicationFactory<Program> CreateFactoryWith(Action<IServiceCollection> replaceServices) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(replaceServices));

    /// <summary>
    /// Catálogo falso que no tiene ningún auto cargado, algo que el repositorio en memoria no permite simular
    /// </summary>
    private sealed class EmptyCarRepositoryStub : ICarRepository
    {
        public Task<Car?> GetByTypeAsync(CarTypeEnum carType, CancellationToken cancellationToken) =>
            Task.FromResult<Car?>(null);
    }

    /// <summary>
    /// Repositorio de ventas falso que siempre falla al guardar
    /// </summary>
    private sealed class FailingSaleRepositoryStub(Exception saveError) : ISaleRepository
    {
        public Task CreateAsync(Guid saleId, Sale sale, CancellationToken cancellationToken) =>
            Task.FromException(saveError);
    }
}
