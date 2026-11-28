namespace Api.Domain.Entities;

/// <summary>
/// Məhsul və inqrediyent arasındakı standart tərkib və fərdiləşdirmə qaydalarını müəyyən edən domain entity.
/// </summary>
public class ProductIngredient : BaseEntity
{
    /// <summary>
    /// Məhsulun identifikatoru.
    /// </summary>
    public Guid ProductId { get; set; }

    /// <summary>
    /// Əlaqəli məhsul.
    /// </summary>
    public Product Product { get; set; } = null!;

    /// <summary>
    /// İnqrediyentin identifikatoru.
    /// </summary>
    public Guid IngredientId { get; set; }

    /// <summary>
    /// Əlaqəli inqrediyent.
    /// </summary>
    public Ingredient Ingredient { get; set; } = null!;

    /// <summary>
    /// İnqrediyentin məhsulun standart tərkibinə daxil olub-olmadığını göstərir.
    /// </summary>
    public bool IsDefault { get; set; }

    /// <summary>
    /// Standart inqrediyentin müştəri tərəfindən çıxarıla bilib-bilməyəcəyini göstərir.
    /// </summary>
    public bool IsRemovable { get; set; }

    /// <summary>
    /// İnqrediyentin məhsula ekstra olaraq əlavə edilə bilib-bilməyəcəyini göstərir.
    /// </summary>
    public bool IsAddableAsExtra { get; set; }

    /// <summary>
    /// Məhsula özəl ekstra qiymət; təyin edilməzsə inqrediyentin standart qiyməti istifadə olunur.
    /// </summary>
    public decimal? CustomExtraPrice { get; set; }
}

/// <summary>
/// <see cref="ProductIngredient"/> entity-si üçün EF Core verilənlər bazası konfiqurasiyası.
/// </summary>
public class ProductIngredientConfiguration : IEntityTypeConfiguration<ProductIngredient>
{
    /// <summary>
    /// <see cref="ProductIngredient"/> cədvəli, unikal cütlük indeksi və xarici açar əlaqələrini konfiqurasiya edir.
    /// </summary>
    public void Configure(EntityTypeBuilder<ProductIngredient> builder)
    {
        builder.HasKey(pi => pi.Id);
        builder.HasQueryFilter(pi => !pi.IsDeleted);

        builder.Property(pi => pi.CustomExtraPrice)
            .HasPrecision(18, 2);

        builder.HasIndex(pi => new { pi.ProductId, pi.IngredientId })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasOne(pi => pi.Product)
            .WithMany(p => p.ProductIngredients)
            .HasForeignKey(pi => pi.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(pi => pi.Ingredient)
            .WithMany(i => i.ProductIngredients)
            .HasForeignKey(pi => pi.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

