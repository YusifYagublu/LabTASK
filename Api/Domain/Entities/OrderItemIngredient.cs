namespace Api.Domain.Entities;

/// <summary>
/// Sifariş sətrində edilən inqrediyent fərdiləşdirməsini (çıxarma və ya ekstra əlavə) saxlayan domain entity.
/// </summary>
public class OrderItemIngredient : BaseEntity
{
    /// <summary>
    /// Aid olduğu sifariş sətrinin identifikatoru.
    /// </summary>
    public Guid OrderItemId { get; set; }

    /// <summary>
    /// Aid olduğu sifariş sətri.
    /// </summary>
    public OrderItem OrderItem { get; set; } = null!;

    /// <summary>
    /// Fərdiləşdirilən inqrediyentin identifikatoru.
    /// </summary>
    public Guid IngredientId { get; set; }

    /// <summary>
    /// Fərdiləşdirilən inqrediyent.
    /// </summary>
    public Ingredient Ingredient { get; set; } = null!;

    /// <summary>
    /// Sifariş anındakı inqrediyent adı snapshot-ı.
    /// </summary>
    public string IngredientNameSnapshot { get; set; } = string.Empty;

    /// <summary>
    /// <c>true</c> olduqda ekstra əlavə edilib, <c>false</c> olduqda standart tərkibdən çıxarılıb.
    /// </summary>
    public bool IsAdded { get; set; }

    /// <summary>
    /// Sifariş anındakı ekstra qiymət snapshot-ı (çıxarılan inqrediyentlər üçün 0).
    /// </summary>
    public decimal ExtraPriceSnapshot { get; set; }
}

/// <summary>
/// <see cref="OrderItemIngredient"/> entity-si üçün EF Core verilənlər bazası konfiqurasiyası.
/// </summary>
public class OrderItemIngredientConfiguration : IEntityTypeConfiguration<OrderItemIngredient>
{
    /// <summary>
    /// <see cref="OrderItemIngredient"/> cədvəli, snapshot sütunları və əlaqələri konfiqurasiya edir.
    /// </summary>
    public void Configure(EntityTypeBuilder<OrderItemIngredient> builder)
    {
        builder.HasKey(oii => oii.Id);
        builder.HasQueryFilter(oii => !oii.IsDeleted);

        builder.Property(oii => oii.IngredientNameSnapshot)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(oii => oii.ExtraPriceSnapshot)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.HasOne(oii => oii.OrderItem)
            .WithMany(oi => oi.OrderItemIngredients)
            .HasForeignKey(oii => oii.OrderItemId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(oii => oii.Ingredient)
            .WithMany(i => i.OrderItemIngredients)
            .HasForeignKey(oii => oii.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

