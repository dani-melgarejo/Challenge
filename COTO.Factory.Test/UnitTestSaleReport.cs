using System.Net;
using System.Net.Http.Json;
using COTO.Factory.Challenge.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;

namespace COTO.Factory.Test;

public sealed class SaleReportControllerIntegrationTests
{
    private const string TotalVolumeUrl = "/api/sales/reports/total-volume";
    private const string VolumeByCenterUrl = "/api/sales/reports/volume-by-distribution-center";
    private const string PercentageUrl = "/api/sales/reports/car-model-percentage-by-distribution-center";

    [Fact]
    public async Task GetTotalVolumeAsync_WithoutSales_ReturnsZero()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var volume = await client.GetFromJsonAsync<SalesVolumeResponseDto>(TotalVolumeUrl);

        Assert.Equal(new SalesVolumeResponseDto(0, 0m), volume);
    }

    [Fact]
    public async Task GetTotalVolumeAsync_WithSales_ReturnsUnitsAndAmountWithTaxes()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        await CreateSampleSalesAsync(client);

        var volume = await client.GetFromJsonAsync<SalesVolumeResponseDto>(TotalVolumeUrl);

        //8000 + 8000 + 19474 (Sport con el 7 %) + 9500
        Assert.Equal(new SalesVolumeResponseDto(4, 44974m), volume);
    }

    [Fact]
    public async Task GetVolumeByDistributionCenterAsync_WithSales_ReturnsEveryCenter()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        await CreateSampleSalesAsync(client);

        var volumes = await client.GetFromJsonAsync<DistributionCenterSalesVolumeResponseDto[]>(VolumeByCenterUrl);

        Assert.Equal(
            new[]
            {
                new DistributionCenterSalesVolumeResponseDto("North", 3, 35474m),
                new DistributionCenterSalesVolumeResponseDto("South", 1, 9500m),
                new DistributionCenterSalesVolumeResponseDto("East", 0, 0m),
                new DistributionCenterSalesVolumeResponseDto("West", 0, 0m)
            },
            volumes);
    }

    [Fact]
    public async Task GetCarModelPercentageByDistributionCenterAsync_WithSales_ReturnsPercentageOverTotalUnits()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        await CreateSampleSalesAsync(client);

        var percentages = await client.GetFromJsonAsync<CarModelSalesPercentageResponseDto[]>(PercentageUrl);

        Assert.NotNull(percentages);
        //Una fila por cada combinación de centro y modelo: 4 centros x 4 modelos
        Assert.Equal(16, percentages.Length);
        Assert.Contains(new CarModelSalesPercentageResponseDto("North", "Sedan", 2, 50m), percentages);
        Assert.Contains(new CarModelSalesPercentageResponseDto("North", "Sport", 1, 25m), percentages);
        Assert.Contains(new CarModelSalesPercentageResponseDto("South", "SUV", 1, 25m), percentages);
        Assert.Contains(new CarModelSalesPercentageResponseDto("West", "Offroad", 0, 0m), percentages);
        Assert.Equal(100m, percentages.Sum(percentage => percentage.Percentage));
    }

    [Fact]
    public async Task GetCarModelPercentageByDistributionCenterAsync_WithoutSales_ReturnsZeroPercentages()
    {
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var percentages = await client.GetFromJsonAsync<CarModelSalesPercentageResponseDto[]>(PercentageUrl);

        Assert.NotNull(percentages);
        Assert.Equal(16, percentages.Length);
        Assert.All(percentages, percentage => Assert.Equal(0m, percentage.Percentage));
    }

    /// <summary>
    /// Carga cuatro ventas: dos Sedan y un Sport en North, y un SUV en South
    /// </summary>
    private static async Task CreateSampleSalesAsync(HttpClient client)
    {
        (string DistributionCenter, string CarType)[] sales =
        [
            ("North", "Sedan"),
            ("North", "Sedan"),
            ("North", "Sport"),
            ("South", "SUV")
        ];

        foreach (var (distributionCenter, carType) in sales)
        {
            var request = new CreateSaleRequestDto
            {
                DistributionCenter = distributionCenter,
                CarType = carType
            };

            var response = await client.PostAsJsonAsync("/api/sales", request);
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        }
    }
}
