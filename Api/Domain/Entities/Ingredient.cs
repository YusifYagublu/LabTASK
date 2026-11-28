namespace Api.Domain.Entities;

/// <summary>
/// Məhsulların tərkibində və ya ekstra əlavə kimi istifadə olunan inqrediyenti təmsil edən domain entity.
/// </summary>
public class Ingredient : BaseEntity
{
    /// <summary>
    /// İnqrediyentin adı.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Ekstra əlavə edildikdə tətbiq olunan standart əlavə qiymət.
    /// </summary>
    public decimal ExtraPrice { get; set; }

    /// <summary>
    /// İnqrediyentin mövcud olub-olmadığını göstərir.
    /// </summary>
    public bool IsAvailable { get; set; } = true;

    /// <summary>
    /// İnqrediyentin bağlı olduğu məhsul qaydaları.
    /// </summary>
    public ICollection<ProductIngredient> ProductIngredients { get; set; } = [];

    /// <summary>
    /// İnqrediyentin yer aldığı sifariş fərdiləşdirmələri.
    /// </summary>
    public ICollection<OrderItemIngredient> OrderItemIngredients { get; set; } = [];
}

/// <summary>
/// <see cref="Ingredient"/> entity-si üçün EF Core verilənlər bazası konfiqurasiyası.
/// </summary>
public class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    /// <summary>
    /// <see cref="Ingredient"/> cədvəli, sütun məhdudiyyətləri və unikal indeksi konfiqurasiya edir.
    /// </summary>
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.HasKey(i => i.Id);
        builder.HasQueryFilter(i => !i.IsDeleted);

        builder.Property(i => i.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(i => i.ExtraPrice)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.HasIndex(i => i.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}

