using System.Net;
using System.Net.Http.Json;
using COTO.Factory.Challenge.DTOs;
using COTO.Factory.DataAccess.Entities;
using COTO.Factory.DataAccess.Repositories;
using COTO.FactoryDataAccess.Enums;
using Microsoft.AspNetCore.Mvc.Testing;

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
}
