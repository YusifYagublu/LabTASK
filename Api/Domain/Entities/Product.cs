namespace Api.Domain.Entities;

/// <summary>
/// Restoran menyusundakı məhsulu təmsil edən domain entity.
/// </summary>
public class Product : BaseEntity
{
    /// <summary>
    /// Məhsulun aid olduğu kateqoriyanın identifikatoru.
    /// </summary>
    public Guid CategoryId { get; set; }

    /// <summary>
    /// Məhsulun aid olduğu kateqoriya.
    /// </summary>
    public Category Category { get; set; } = null!;

    /// <summary>
    /// Məhsulun adı.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Məhsul haqqında təsvir.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Məhsulun standart baza qiyməti.
    /// </summary>
    public decimal BasePrice { get; set; }

    /// <summary>
    /// Məhsulun şəkil URL-i.
    /// </summary>
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Məhsulun sifariş üçün mövcud olub-olmadığını göstərir.
    /// </summary>
    public bool IsAvailable { get; set; } = true;

    /// <summary>
    /// Məhsula bağlı standart və ya əlavə edilə bilən inqrediyent qaydaları.
    /// </summary>
    public ICollection<ProductIngredient> ProductIngredients { get; set; } = [];

    /// <summary>
    /// Bu məhsulun yer aldığı sifariş sətirləri.
    /// </summary>
    public ICollection<OrderItem> OrderItems { get; set; } = [];
}

/// <summary>
/// <see cref="Product"/> entity-si üçün EF Core verilənlər bazası konfiqurasiyası.
/// </summary>
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    /// <summary>
    /// <see cref="Product"/> cədvəli, dəqiqlik və kateqoriya əlaqəsini konfiqurasiya edir.
    /// </summary>
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);
        builder.HasQueryFilter(p => !p.IsDeleted);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.Description)
            .HasMaxLength(1000);

        builder.Property(p => p.BasePrice)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(p => p.ImageUrl)
            .HasMaxLength(500);

        builder.HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

