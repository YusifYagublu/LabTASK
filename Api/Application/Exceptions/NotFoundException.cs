namespace Api.Application.Exceptions;

/// <summary>
/// Axtarılan resurs verilənlər bazasında tapılmadıqda atılan istisna (HTTP 404).
/// </summary>
public class NotFoundException(string message) : Exception(message);

