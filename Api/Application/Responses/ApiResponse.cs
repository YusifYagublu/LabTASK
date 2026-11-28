namespace Api.Application.Responses;

/// <summary>
/// Bütün API endpoint-ləri və xəta cavabları üçün vahid standart cavab modeli.
/// </summary>
/// <typeparam name="T">Cavab məlumatının tipi.</typeparam>
public record ApiResponse<T>
{
    /// <summary>Əməliyyatın uğurlu olub-olmadığını göstərir.</summary>
    public bool Success { get; init; }

    /// <summary>İstifadəçiyə və ya klientə yönəlik qısa mesaj.</summary>
    public string? Message { get; init; }

    /// <summary>Qaytarılan əsas məlumat yükü.</summary>
    public T? Data { get; init; }

    /// <summary>Xəta baş verdikdə ətraflı xəta siyahısı.</summary>
    public IReadOnlyList<string>? Errors { get; init; }

    /// <summary>
    /// Uğurlu əməliyyat üçün standart cavab yaradır.
    /// </summary>
    public static ApiResponse<T> SuccessResponse(T data, string? message = null)
        => new()
        {
            Success = true,
            Message = message,
            Data = data
        };

    /// <summary>
    /// Uğursuz əməliyyat və ya xəta üçün standart cavab yaradır.
    /// </summary>
    public static ApiResponse<T> FailureResponse(string message, IReadOnlyList<string>? errors = null)
        => new()
        {
            Success = false,
            Message = message,
            Errors = errors
        };
}

