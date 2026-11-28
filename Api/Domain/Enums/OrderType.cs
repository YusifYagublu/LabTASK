namespace Api.Domain.Enums;

/// <summary>
/// Sifarişin çatdırılma və ya xidmət növünü müəyyən edir.
/// </summary>
public enum OrderType
{
    /// <summary>
    /// Restoranda masa arxasında xidmət.
    /// </summary>
    DineIn = 1,

    /// <summary>
    /// Müştərinin özünün götürdüyü sifariş.
    /// </summary>
    Takeaway = 2,

    /// <summary>
    /// Ünvana çatdırılma sifarişi.
    /// </summary>
    Delivery = 3
}

