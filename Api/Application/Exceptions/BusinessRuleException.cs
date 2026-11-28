namespace Api.Application.Exceptions;

/// <summary>
/// Domain və ya biznes qaydası pozulduqda atılan istisna (HTTP 400).
/// </summary>
public class BusinessRuleException(string message) : Exception(message);

