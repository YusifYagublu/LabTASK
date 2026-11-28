namespace Api.Persistence.Repositories;

/// <summary>
/// Bütün <see cref="BaseEntity"/> törəmələri üçün ümumi verilənlər bazası əməliyyatlarını təyin edən interfeys.
/// </summary>
/// <typeparam name="T">Domain entity tipi.</typeparam>
public interface IGenericRepository<T> where T : BaseEntity
{
    /// <summary>Identifikatora görə entity-ni gətirir.</summary>
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Bütün aktiv entity-ləri gətirir.</summary>
    Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Verilmiş şərtə uyğun entity-ləri gətirir.</summary>
    Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

    /// <summary>Verilmiş şərtə uyğun ilk entity-ni və ya null qaytarır.</summary>
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

    /// <summary>Verilmiş şərtə uyğun ən azı bir qeydin olub-olmadığını yoxlayır.</summary>
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

    /// <summary>Mürəkkəb sorğular (Include, sıralama, səhifələmə) üçün <see cref="IQueryable{T}"/> qaytarır.</summary>
    IQueryable<T> Query(bool asNoTracking = true);

    /// <summary>Yeni entity əlavə edir.</summary>
    Task AddAsync(T entity, CancellationToken cancellationToken = default);

    /// <summary>Mövcud entity-ni yenilənmiş kimi işarələyir.</summary>
    void Update(T entity);

    /// <summary>Entity-ni yumşaq silmə (<see cref="BaseEntity.IsDeleted"/> = true) ilə silir.</summary>
    void SoftDelete(T entity);

    /// <summary>Kontekstdəki dəyişiklikləri verilənlər bazasına yazır.</summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

