# QuickBite — Fast Food Ordering API (.NET 10)

Fast food restoranları üçün menyu idarəetməsi, inqrediyent səviyyəsində məhsul fərdiləşdirilməsi, dinamik qiymət/endirim hesablanması, sifariş axını və satış hesabatlarını təmin edən **ASP.NET Core (.NET 10) Web API** sistemi.

---

## Layihənin Məqsədi və Əhatə Dairəsi

- **Müştərilər (`Customer`):** Qeydiyyatdan keçmək, sistemə daxil olmaq, aktiv menyunu kateqoriyalar üzrə izləmək, məhsulların standart tərkibini fərdiləşdirmək (icazə verilən inqrediyentləri çıxarmaq və ya yenilərini əlavə etmək), sifariş yaratmaq və yalnız `Pending` statusunda olan öz sifarişlərini ləğv etmək.
- **Restoran Meneceri (`Admin`):** Kateqoriya, məhsul və inqrediyentləri idarə etmək, bütün sifarişləri filtrləyib izləmək, sifariş statuslarını mərhələli şəkildə yeniləmək və tarix intervalı üzrə satış hesabatlarına baxmaq.
- **API Yönümlü:** UI, real ödəniş şlüzü və xarici kuryer inteqrasiyası olmadan tam RESTful Web API və Scalar OpenAPI interfeysi.

---

## Texnoloji Stek

| Kateqoriya | Texnologiya / Paket |
| :--- | :--- |
| **Framework** | .NET 10 (`net10.0`), ASP.NET Core Web API |
| **Solution Formatı** | `.slnx` (`QuickBite.slnx`) |
| **Verilənlər Bazası** | Microsoft SQL Server |
| **ORM** | Entity Framework Core 10 (Code First & Migrations) |
| **Autentifikasiya** | JWT Bearer Authentication (`Customer` & `Admin` rolları) |
| **Şifrə Təhlükəsizliyi** | BCrypt (`BCrypt.Net-Next`) |
| **API Dokumentasiya** | OpenAPI + `Scalar.AspNetCore` (JWT Bearer Auth dəstəyi ilə) |

---

## Arxitektura və Qovluq Strukturu (Onion Architecture)

Asılılıqlar **xaricdən daxilə** (`Presentation -> Application -> Domain`) yönəlir; `Domain` qatı heç bir xarici kitabxana və ya qatdan asılı deyil:

```text
solution/
├── QuickBite.slnx
├── docs/
│   ├── PLAN.md                             # Texniki memarlıq, kodlaşdırma standartları və icra planı
│   └── README.md                           # Layihə sənədləşməsi, biznes qaydaları və işə salma təlimatı
└── Api/                                    # Presentation Qatı (ASP.NET Core Web API)
    ├── Controllers/                        # Auth, Users, Categories, Products, Ingredients, Orders, Reports
    ├── ExceptionHandlers/                  # GlobalExceptionHandler (IExceptionHandler)
    ├── Application/                        # Application Qatı (Biznes məntiqi və Use Case-lər)
    │   ├── DTOs/                           # Immutable record Request & Response modelləri
    │   ├── Exceptions/                     # NotFoundException, BusinessRuleException, UnauthorizedAccessException
    │   ├── Responses/                      # Standart ApiResponse<T> cavab strukturu
    │   └── Services/                       # Auth, Menu, Orders və Reports servisləri
    ├── Domain/                             # Domain Qatı (Soğanın mərkəzi)
    │   ├── Base/                           # BaseEntity (Guid Id, CreatedAtUtc, UpdatedAtUtc, IsDeleted)
    │   ├── Enums/                          # UserRole, OrderType, OrderStatus
    │   └── Entities/                       # User, Category, Product, Ingredient, ProductIngredient, Order, OrderItem, OrderItemIngredient
    ├── Persistence/                        # Persistence Qatı (Verilənlər bazası əməliyyatları)
    │   ├── Context/                        # AppDbContext
    │   ├── Repositories/                   # IGenericRepository<T>, GenericRepository<T>
    │   ├── DataInitialization/             # DefaultAdminInitializer
    │   └── Migrations/                     # EF Core migrations
    ├── Infrastructure/                     # Infrastructure Qatı (Təhlükəsizlik və Konfiqurasiya)
    │   ├── Settings/                       # JwtSettings, DefaultAdminSettings (IOptions pattern)
    │   └── Security/                       # IPasswordHasher, BCryptPasswordHasher, IJwtTokenService, JwtTokenService
    ├── GlobalUsing.cs                      # Mərkəzləşdirilmiş qlobal using direktivləri
    ├── appsettings.json                    # Verilənlər bazası, JWT və ilkin Admin konfiqurasiyası
    └── Program.cs                          # DI konteyner, Middleware pipeline və Scalar OpenAPI