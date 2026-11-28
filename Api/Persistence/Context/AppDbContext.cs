namespace Api.Persistence.Context;

/// <summary>
/// QuickBite verilənlər bazası konteksti; konfiqurasiyaları, qlobal soft-delete filtrini və audit tarixlərini idarə edir.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>İstifadəçilər cədvəli.</summary>
    public DbSet<User> Users => Set<User>();

    /// <summary>Kateqoriyalar cədvəli.</summary>
    public DbSet<Category> Categories => Set<Category>();

    /// <summary>Məhsullar cədvəli.</summary>
    public DbSet<Product> Products => Set<Product>();

    /// <summary>İnqrediyentlər cədvəli.</summary>
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();

    /// <summary>Məhsul-inqrediyent qaydaları cədvəli.</summary>
    public DbSet<ProductIngredient> ProductIngredients => Set<ProductIngredient>();

    /// <summary>Sifarişlər cədvəli.</summary>
    public DbSet<Order> Orders => Set<Order>();

    /// <summary>Sifariş sətirləri cədvəli.</summary>
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    /// <summary>Sifariş sətri inqrediyent fərdiləşdirmələri cədvəli.</summary>
    public DbSet<OrderItemIngredient> OrderItemIngredients => Set<OrderItemIngredient>();

    /// <summary>
    /// Assembly daxilindəki bütün <see cref="IEntityTypeConfiguration{TEntity}"/> konfiqurasiyalarını və qlobal soft-delete filtrini tətbiq edir.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var isDeletedProperty = Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
                var filter = Expression.Lambda(Expression.Equal(isDeletedProperty, Expression.Constant(false)), parameter);
                entityType.SetQueryFilter(filter);
            }
        }
    }

    /// <summary>
    /// Dəyişiklikləri yadda saxlamazdan əvvəl <see cref="BaseEntity.CreatedAtUtc"/> və <see cref="BaseEntity.UpdatedAtUtc"/> sahələrini avtomatik yeniləyir.
    /// </summary>
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity.Id == Guid.Empty)
                {
                    entry.Entity.Id = Guid.CreateVersion7();
                }

                entry.Entity.CreatedAtUtc = utcNow;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAtUtc = utcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}

