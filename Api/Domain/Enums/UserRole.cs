namespace Api.Domain.Enums;

/// <summary>
/// Sistemdəki istifadəçi rollarını müəyyən edir.
/// </summary>
public enum UserRole
{
    /// <summary>
    /// Sifariş verə bilən müştəri.
    /// </summary>
    Customer = 1,

    /// <summary>
    /// Menyu, sifariş və hesabatları idarə edən restoran meneceri.
    /// </summary>
    Admin = 2
}

