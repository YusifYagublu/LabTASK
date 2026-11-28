namespace Api.Infrastructure.Security;

/// <summary>
/// <see cref="IPasswordHasher"/> interfeysinin BCrypt alqoritmi əsaslı implementasiyası.
/// </summary>
public class BCryptPasswordHasher : IPasswordHasher
{
    /// <inheritdoc />
    public string HashPassword(string password)
        => BCryptNet.HashPassword(password);

    /// <inheritdoc />
    public bool VerifyPassword(string password, string passwordHash)
        => BCryptNet.Verify(password, passwordHash);
}

