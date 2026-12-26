using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using COTO.Factory.Challenge.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace COTO.Factory.Test;

public sealed class ExecutionTimeTests
{
    [Fact]
    public async Task CreateAsync_WithValidSale_PrintsExecutionTimeOfEachMethod()
    {
        var printedLines = new PrintedLines();
        await using var factory = CreateFactoryWith(printedLines);
        using var client = factory.CreateClient();

        var request = new CreateSaleRequestDto
        {
            DistributionCenter = "North",
            CarType = "Sedan"
        };

        var response = await client.PostAsJsonAsync("/api/sales", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        AssertPrintedOnce(printedLines, "SaleService.CreateAsync");
        AssertPrintedOnce(printedLines, "InMemoryCarRepository.GetByTypeAsync");
        AssertPrintedOnce(printedLines, "InMemorySaleRepository.CreateAsync");
    }

    [Fact]
    public async Task CreateAsync_WhenMethodFails_StillPrintsItsExecutionTime()
    {
        var printedLines = new PrintedLines();
        await using var factory = CreateFactoryWith(printedLines);
        using var client = factory.CreateClient();

        //El tipo de auto no existe: el servicio lanza una excepción de negocio antes de llegar a los repositorios
        var request = new CreateSaleRequestDto
        {
            DistributionCenter = "North",
            CarType = "Unknown"
        };

        var response = await client.PostAsJsonAsync("/api/sales", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        AssertPrintedOnce(printedLines, "SaleService.CreateAsync");
        Assert.DoesNotContain(printedLines.All, line => line.StartsWith("InMemory"));
    }

    private static void AssertPrintedOnce(PrintedLines printedLines, string method) =>
        Assert.Single(
            printedLines.All,
            line => Regex.IsMatch(line, $@"^{Regex.Escape(method)} ejecutado en \d+\.\d{{4}} ms$"));

    private static WebApplicationFactory<Program> CreateFactoryWith(ILoggerProvider loggerProvider) =>
        new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services => services.AddSingleton(loggerProvider)));

    /// <summary>
    /// Proveedor de logs falso que guarda en memoria lo que la aplicación imprimiría por consola
    /// </summary>
    private sealed class PrintedLines : ILoggerProvider
    {
        private readonly ConcurrentQueue<string> _lines = new();

        public IReadOnlyCollection<string> All => _lines;

        public ILogger CreateLogger(string categoryName) => new LineCollector(_lines);

        public void Dispose()
        {
        }

        private sealed class LineCollector(ConcurrentQueue<string> lines) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(
                LogLevel logLevel,
                EventId eventId,
                TState state,
                Exception? exception,
                Func<TState, Exception?, string> formatter) =>
                lines.Enqueue(formatter(state, exception));
        }
    }
}
