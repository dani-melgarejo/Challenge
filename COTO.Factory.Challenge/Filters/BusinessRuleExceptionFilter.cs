using COTO.Factory.DomainLogic.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace COTO.Factory.Challenge.Filters;

/// <summary>
/// Traduce los errores de negocio a un 400 con formato ProblemDetails, el mismo que usan los errores de validación.
/// El resto de las excepciones no se maneja acá: terminan como un 500 genérico, sin exponer detalles internos.
/// </summary>
public sealed class BusinessRuleExceptionFilter(ProblemDetailsFactory problemDetailsFactory) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not BusinessRuleException)
        {
            return;
        }

        var problemDetails = problemDetailsFactory.CreateProblemDetails(
            context.HttpContext,
            StatusCodes.Status400BadRequest,
            detail: context.Exception.Message);

        context.Result = new ObjectResult(problemDetails) { StatusCode = problemDetails.Status };
        context.ExceptionHandled = true;
    }
}
