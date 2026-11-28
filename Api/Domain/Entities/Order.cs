namespace Api.Domain.Entities;

/// <summary>
/// Müştəri sifarişini təmsil edən domain entity.
/// </summary>
public class Order : BaseEntity
{
    /// <summary>
    /// Sifarişin insan tərəfindən oxuna bilən unikal nömrəsi.
    /// </summary>
    public string OrderNumber { get; set; } = string.Empty;

    /// <summary>
    /// Sifarişi verən istifadəçinin identifikatoru.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Sifarişi verən istifadəçi.
    /// </summary>
    public User User { get; set; } = null!;

    /// <summary>
    /// Sifarişin növü (DineIn, Takeaway, Delivery).
    /// </summary>
    public OrderType OrderType { get; set; }

    /// <summary>
    /// Sifarişin cari statusu.
    /// </summary>
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    /// <summary>
    /// Endirim və çatdırılma haqqından əvvəlki məhsul cəmi.
    /// </summary>
    public decimal Subtotal { get; set; }

    /// <summary>
    /// Tətbiq olunan avtomatik endirim məbləği.
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// Çatdırılma xidməti haqqı.
    /// </summary>
    public decimal DeliveryFee { get; set; }

    /// <summary>
    /// Yekun ödəniləcək məbləğ.
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Çatdırılma ünvanı (yalnız Delivery sifarişləri üçün).
    /// </summary>
    public string? DeliveryAddress { get; set; }

    /// <summary>
    /// Müştərinin sifarişlə bağlı əlavə qeydləri.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Sifarişə daxil olan məhsul sətirləri.
    /// </summary>
    public ICollection<OrderItem> OrderItems { get; set; } = [];
}

/// <summary>
/// <see cref="Order"/> entity-si üçün EF Core verilənlər bazası konfiqurasiyası.
/// </summary>
public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    /// <summary>
    /// <see cref="Order"/> cədvəli, məbləğ dəqiqliyi, enum çevrilmələri və istifadəçi əlaqəsini konfiqurasiya edir.
    /// </summary>
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.Id);
        builder.HasQueryFilter(o => !o.IsDeleted);

        builder.Property(o => o.OrderNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(o => o.OrderType)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(o => o.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(o => o.Subtotal)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(o => o.DiscountAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(o => o.DeliveryFee)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(o => o.TotalAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(o => o.DeliveryAddress)
            .HasMaxLength(500);

        builder.Property(o => o.Notes)
            .HasMaxLength(500);

        builder.HasIndex(o => o.OrderNumber)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasOne(o => o.User)
            .WithMany(u => u.Orders)
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

