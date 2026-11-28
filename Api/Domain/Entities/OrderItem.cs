namespace Api.Domain.Entities;

/// <summary>
/// Sifariş daxilindəki konkret məhsul sətrini və qiymət snapshot-ını saxlayan domain entity.
/// </summary>
public class OrderItem : BaseEntity
{
    /// <summary>
    /// Aid olduğu sifarişin identifikatoru.
    /// </summary>
    public Guid OrderId { get; set; }

    /// <summary>
    /// Aid olduğu sifariş.
    /// </summary>
    public Order Order { get; set; } = null!;

    /// <summary>
    /// Sifariş edilən məhsulun identifikatoru.
    /// </summary>
    public Guid ProductId { get; set; }

    /// <summary>
    /// Sifariş edilən məhsul.
    /// </summary>
    public Product Product { get; set; } = null!;

    /// <summary>
    /// Sifariş anındakı məhsul adı snapshot-ı.
    /// </summary>
    public string ProductNameSnapshot { get; set; } = string.Empty;

    /// <summary>
    /// Sifariş anındakı vahid baza qiymət snapshot-ı.
    /// </summary>
    public decimal UnitBasePriceSnapshot { get; set; }

    /// <summary>
    /// Vahid məhsul üçün ekstra inqrediyentlərdən gələn əlavə qiymət.
    /// </summary>
    public decimal UnitCustomizationPrice { get; set; }

    /// <summary>
    /// Vahid məhsulun fərdiləşdirmə daxil yekun qiyməti.
    /// </summary>
    public decimal UnitFinalPrice { get; set; }

    /// <summary>
    /// Sifariş edilən ədəd sayı.
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Sətir üzrə ümumi məbləğ (<see cref="UnitFinalPrice"/> * <see cref="Quantity"/>).
    /// </summary>
    public decimal LineTotal { get; set; }

    /// <summary>
    /// Bu sifariş sətri üçün tətbiq olunan inqrediyent fərdiləşdirmələri.
    /// </summary>
    public ICollection<OrderItemIngredient> OrderItemIngredients { get; set; } = [];
}

/// <summary>
/// <see cref="OrderItem"/> entity-si üçün EF Core verilənlər bazası konfiqurasiyası.
/// </summary>
public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    /// <summary>
    /// <see cref="OrderItem"/> cədvəli, qiymət dəqiqliyi və əlaqələri konfiqurasiya edir.
    /// </summary>
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.HasKey(oi => oi.Id);
        builder.HasQueryFilter(oi => !oi.IsDeleted);

        builder.Property(oi => oi.ProductNameSnapshot)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(oi => oi.UnitBasePriceSnapshot)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(oi => oi.UnitCustomizationPrice)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(oi => oi.UnitFinalPrice)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(oi => oi.LineTotal)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.HasOne(oi => oi.Order)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(oi => oi.Product)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(oi => oi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

