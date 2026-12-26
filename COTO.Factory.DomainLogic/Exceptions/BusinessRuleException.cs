namespace COTO.Factory.DomainLogic.Exceptions;

/// <summary>
/// Error de negocio atribuible a la solicitud: su mensaje se puede mostrar al cliente.
/// Cualquier otra excepción se considera una falla interna.
/// </summary>
public sealed class BusinessRuleException(string message) : Exception(message);
