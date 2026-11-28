namespace Api.Domain.Entities;

/// <summary>
/// Menyu məhsullarının kateqoriyasını təmsil edən domain entity.
/// </summary>
public class Category : BaseEntity
{
    /// <summary>
    /// Kateqoriyanın adı.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Kateqoriya haqqında qısa təsvir.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Menyuda göstərilmə ardıcıllığı.
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Kateqoriyanın aktiv olub-olmadığını göstərir.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Bu kateqoriyaya daxil olan məhsullar.
    /// </summary>
    public ICollection<Product> Products { get; set; } = [];
}

/// <summary>
/// <see cref="Category"/> entity-si üçün EF Core verilənlər bazası konfiqurasiyası.
/// </summary>
public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    /// <summary>
    /// <see cref="Category"/> cədvəli, sütun məhdudiyyətləri və unikal indeksləri konfiqurasiya edir.
    /// </summary>
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);
        builder.HasQueryFilter(c => !c.IsDeleted);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.Description)
            .HasMaxLength(500);

        builder.HasIndex(c => c.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}

