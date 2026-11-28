namespace Api.Application.Exceptions;

/// <summary>
/// Autentifikasiya və ya icazə doğrulaması uğursuz olduqda atılan istisna (HTTP 401).
/// </summary>
public class UnauthorizedAccessException(string message) : Exception(message);

