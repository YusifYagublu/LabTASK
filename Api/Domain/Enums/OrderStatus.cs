namespace Api.Domain.Enums;

/// <summary>
/// Sifarişin icra mərhələlərini və status axınını müəyyən edir.
/// </summary>
public enum OrderStatus
{
    /// <summary>
    /// Sifariş yaradılıb və təsdiq gözləyir.
    /// </summary>
    Pending = 1,

    /// <summary>
    /// Sifariş restoran tərəfindən təsdiqlənib.
    /// </summary>
    Confirmed = 2,

    /// <summary>
    /// Sifariş mətbəxdə hazırlanır.
    /// </summary>
    Preparing = 3,

    /// <summary>
    /// Sifariş təhvil və ya çatdırılma üçün hazırdır.
    /// </summary>
    Ready = 4,

    /// <summary>
    /// Sifariş müştəriyə təhvil verilib və tamamlanıb.
    /// </summary>
    Completed = 5,

    /// <summary>
    /// Sifariş ləğv edilib.
    /// </summary>
    Cancelled = 6
}

