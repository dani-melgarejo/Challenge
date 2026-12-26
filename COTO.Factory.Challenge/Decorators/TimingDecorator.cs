using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace COTO.Factory.Challenge.Decorators;

/// <summary>
/// Base de los decoradores que imprimen el tiempo de ejecución de cada método.
/// La medición está en un único lugar para no repetirla en cada decorador.
/// </summary>
public abstract class TimingDecorator<TService>(TService inner, ILogger logger) where TService : class
{
    /// <summary>
    /// Implementación real, a la que se delega cada llamada
    /// </summary>
    protected TService Inner { get; } = inner;

    /// <summary>
    /// Ejecuta un método que devuelve un resultado e imprime cuánto tardó
    /// </summary>
    protected async Task<TResult> MeasureAsync<TResult>(
        Func<Task<TResult>> method,
        [CallerMemberName] string methodName = "")
    {
        var startedAt = Stopwatch.GetTimestamp();

        try
        {
            //Se espera a que el método termine: si no, solo se mediría lo que tarda en devolver la tarea
            return await method();
        }
        finally
        {
            //El finally hace que el tiempo se imprima también cuando el método termina con una excepción
            PrintExecutionTime(methodName, startedAt);
        }
    }

    /// <summary>
    /// Ejecuta un método que no devuelve resultado e imprime cuánto tardó
    /// </summary>
    protected async Task MeasureAsync(
        Func<Task> method,
        [CallerMemberName] string methodName = "")
    {
        var startedAt = Stopwatch.GetTimestamp();

        try
        {
            await method();
        }
        finally
        {
            PrintExecutionTime(methodName, startedAt);
        }
    }

    private void PrintExecutionTime(string methodName, long startedAt) =>
        logger.LogInformation(
            "{Class}.{Method} ejecutado en {ElapsedMilliseconds:0.0000} ms",
            Inner.GetType().Name,
            methodName,
            Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds);
}
