namespace Api.Persistence.DataInitialization;

/// <summary>
/// Sistemdə heç bir Admin istifadəçisi olmadıqda <see cref="DefaultAdminSettings"/> konfiqurasiyasından ilkin Admin hesabını yaradır.
/// </summary>
public class DefaultAdminInitializer(
    AppDbContext context,
    IPasswordHasher passwordHasher,
    IOptions<DefaultAdminSettings> adminOptions)
{
    private readonly DefaultAdminSettings _adminSettings = adminOptions.Value;

    /// <summary>
    /// Verilənlər bazasında Admin roluna malik istifadəçinin olub-olmadığını yoxlayır və yoxdursa yaradır.
    /// </summary>
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        var hasAdmin = await context.Users
            .AnyAsync(u => u.Role == UserRole.Admin, cancellationToken);

        if (hasAdmin)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(_adminSettings.Username) ||
            string.IsNullOrWhiteSpace(_adminSettings.Email) ||
            string.IsNullOrWhiteSpace(_adminSettings.Password))
        {
            return;
        }

        var adminUser = new User
        {
            Username = _adminSettings.Username.Trim(),
            Email = _adminSettings.Email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHasher.HashPassword(_adminSettings.Password),
            FullName = string.IsNullOrWhiteSpace(_adminSettings.FullName)
                ? "System Administrator"
                : _adminSettings.FullName.Trim(),
            Role = UserRole.Admin
        };

        await context.Users.AddAsync(adminUser, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}

