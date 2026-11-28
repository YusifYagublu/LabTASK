namespace Api.Domain.Base;

/// <summary>
/// Bütün domain entity-ləri üçün ortaq baza sinif.
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Entity-nin unikal identifikatoru (UUID v7).
    /// </summary>
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>
    /// Qeydin yaradılma tarixi (UTC).
    /// </summary>
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Qeydin son yenilənmə tarixi (UTC).
    /// </summary>
    public DateTime? UpdatedAtUtc { get; set; }

    /// <summary>
    /// Yumşaq silmə (soft-delete) bayrağı.
    /// </summary>
    public bool IsDeleted { get; set; }
}

