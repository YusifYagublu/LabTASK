namespace Api.Application.Services.Auth;

/// <summary>
/// <see cref="IAuthService"/> interfeysinin biznes məntiqi implementasiyası.
/// </summary>
public class AuthService(
    IGenericRepository<User> userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService,
    IOptions<JwtSettings> jwtOptions) : IAuthService
{
    private readonly JwtSettings _jwtSettings = jwtOptions.Value;

    /// <inheritdoc />
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var normalizedUsername = request.Username.Trim();

        var exists = await userRepository.AnyAsync(
            u => u.Email == normalizedEmail || u.Username == normalizedUsername,
            cancellationToken);

        if (exists)
        {
            throw new BusinessRuleException("Bu istifadəçi adı və ya e-poçt ünvanı artıq mövcuddur.");
        }

        var user = new User
        {
            Username = normalizedUsername,
            Email = normalizedEmail,
            PasswordHash = passwordHasher.HashPassword(request.Password),
            FullName = request.FullName.Trim(),
            Role = UserRole.Customer
        };

        await userRepository.AddAsync(user, cancellationToken);
        await userRepository.SaveChangesAsync(cancellationToken);

        return CreateAuthResponse(user);
    }

    /// <inheritdoc />
    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var identifier = request.EmailOrUsername.Trim();
        var identifierLower = identifier.ToLowerInvariant();

        var user = await userRepository.FirstOrDefaultAsync(
            u => u.Email == identifierLower || u.Username == identifier,
            cancellationToken);

        if (user is null || !passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("İstifadəçi adı/e-poçt və ya şifrə yanlışdır.");
        }

        return CreateAuthResponse(user);
    }

    /// <inheritdoc />
    public async Task<UserProfileResponse> GetCurrentUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException("İstifadəçi tapılmadı.");

        return MapToProfile(user);
    }

    private AuthResponse CreateAuthResponse(User user)
    {
        var token = jwtTokenService.GenerateToken(user);
        var expiresAtUtc = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes);

        return new AuthResponse(token, expiresAtUtc, MapToProfile(user));
    }

    private static UserProfileResponse MapToProfile(User user)
        => new(
            user.Id,
            user.Username,
            user.Email,
            user.FullName,
            user.Role.ToString(),
            user.CreatedAtUtc);
}

