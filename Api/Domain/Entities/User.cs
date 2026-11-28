namespace Api.Domain.Entities;

/// <summary>
/// Sistem istifadəçisini (Müştəri və ya Admin) təmsil edən domain entity.
/// </summary>
public class User : BaseEntity
{
    /// <summary>
    /// İstifadəçinin unikal istifadəçi adı.
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// İstifadəçinin unikal elektron poçt ünvanı.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// BCrypt ilə hash-lənmiş şifrə.
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// İstifadəçinin tam adı.
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// İstifadəçinin sistemdəki rolu.
    /// </summary>
    public UserRole Role { get; set; } = UserRole.Customer;

    /// <summary>
    /// İstifadəçiyə məxsus sifarişlər.
    /// </summary>
    public ICollection<Order> Orders { get; set; } = [];
}

/// <summary>
/// <see cref="User"/> entity-si üçün EF Core verilənlər bazası konfiqurasiyası.
/// </summary>
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    /// <summary>
    /// <see cref="User"/> cədvəli, sütun məhdudiyyətləri və unikal indeksləri konfiqurasiya edir.
    /// </summary>
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasKey(u => u.Id);
        builder.HasQueryFilter(u => !u.IsDeleted);

        builder.Property(u => u.Username)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(u => u.FullName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(u => u.Role)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasIndex(u => u.Username)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasIndex(u => u.Email)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");
    }
}

