Tech Stack
- Dotnet 10 (`net10.0`, mandatory)
- BCrypt Password Hashing (`BCrypt.Net-Next`)
- Jwt Token Authentication (`JwtBearer`)
- Scalar Api documentation (`Scalar.AspNetCore` + OpenAPI Bearer auth dəstəyi)
- Ms sql database
- Entity Framework Core 10

Architecture (Onion Architecture)

solution/
| QuickBite.slnx
| docs/
| | PLAN.md
| | README.md
| Api/ -- Presentation Qatı (C# ASP.NET Web Api project - Ən xarici halqa)
| | Controllers/ -- AuthController, UsersController, CategoriesController, ProductsController, IngredientsController, OrdersController, ReportsController
| | ExceptionHandlers/ -- GlobalExceptionHandler (IExceptionHandler)
| |
| | Application/ -- Application Qatı (Biznes məntiqi və Use Case-lər)
| | | DTOs/ -- Auth, Menu, Orders, Reports Request & Response records
| | | Exceptions/ -- NotFoundException, BusinessRuleException, UnauthorizedAccessException
| | | Responses/ -- ApiResponse<T> (vahid cavab modeli)
| | | Services/
| | | | Auth/ -- IAuthService, AuthService
| | | | Menu/ -- ICategoryService, CategoryService, IProductService, ProductService, IIngredientService, IngredientService
| | | | Orders/ -- IOrderService, OrderService
| | | | Reports/ -- IReportService, ReportService
| |
| | Domain/ -- Domain Qatı (Soğanın mərkəzi - Heç bir qatdan asılı deyil)
| | | Base/ -- BaseEntity (abstract class: Guid Id, CreatedAtUtc, UpdatedAtUtc, IsDeleted)
| | | Enums/ -- UserRole, OrderType, OrderStatus
| | | Entities/ -- User, Category, Product, Ingredient, ProductIngredient, Order, OrderItem, OrderItemIngredient (Entity + IEntityTypeConfiguration<T> eyni faylda)
| |
| | Persistence/ -- Persistence Qatı (Verilənlər bazası əməliyyatları)
| | | Context/ -- AppDbContext
| | | Repositories/ -- IGenericRepository<T>, GenericRepository<T>
| | | DataInitialization/ -- DefaultAdminInitializer (İlkin Admin hesabının yaradılması)
| | | Migrations/ -- EF Core migrations
| |
| | Infrastructure/ -- Infrastructure Qatı (Təhlükəsizlik və Konfiqurasiya)
| | | Settings/ -- JwtSettings, DefaultAdminSettings (IOptions pattern)
| | | Security/ -- IPasswordHasher, BCryptPasswordHasher, IJwtTokenService, JwtTokenService
| |
| | GlobalUsing.cs
| | appsettings.json
| | Program.cs

Qaydalar

[ ] Controller, Generic Repository Pattern (`where T : BaseEntity`), Service Pattern işlət;
[ ] Onion arxitektura prinsiplərinə əməl et: asılılıqlar yalnız xaricdən daxilə (`Controllers -> Application -> Domain`) yönəlsin, `Domain` qatı heç bir qatdan asılı olmasın;
[ ] Bütün siniflərdə (Controller, Service, Repository, DbContext, Handler) Primary constructor işlət, bütün `using`-ləri root folder-də olan `GlobalUsing.cs`-də tanıt (digər `.cs` fayllarında `using` olmasın);
[ ] `BaseEntity` abstract class işlət, bütün Request və Response DTO-ları `record` keyword-ü ilə və DataAnnotations validasiyası ilə yaz;
[ ] SOLID, Dependency Injection prinsipləri işlət, Controller-də biznes məntiqi saxlama;
[ ] Sensitive və ya secret datalar (ConnectionString, Jwt SecretKey, Issuer, Audience, Expiration, DefaultAdmin) hər zaman `appsettings.json` içində yazılmalı və `IOptions<T>` ilə oxunmalı, hardcode olmamalı (mandatory);
[ ] Global Exception Handling (`IExceptionHandler`) tətbiq et, xətaları `ApiResponse<T>` standart formatında qaytar;

Docs
- `BaseEntity` içində `Id` `Guid` tipində ver (`Guid.CreateVersion7()`), əlavə olaraq `CreatedAtUtc`, `UpdatedAtUtc` və `IsDeleted` (soft-delete) sahələri olsun;
- Solution file-ı `.slnx` ilə qur (`dotnet new sln --format slnx`);
- Biznes məntiqi olan hər bir sinif, metod və konfiqurasiyanın üzərində bu kodun nə etdiyini izah edən XML `<summary>` şərhi yaz;
- Scalar UI üzərindən JWT Bearer token daxil edib `[Authorize]` endpoint-ləri test etmək üçün OpenAPI Security Scheme konfiqurasiyasını qur;
- Bütün biznes qaydaları, qiymət/endirim hesablamaları və status axınları `docs/README.md` faylında təsvir olunan QuickBite spesifikasiyasına uyğun tətbiq edilsin.

Ediləcəklər

[ ] Bu arxitektura üzrə user sistemini qur (`User` entity və `IEntityTypeConfiguration<User>` eyni faylda, Email və Username unikal indeksləri ilə, qeydiyyatdan keçən istifadəçi yalnız `Customer` rolunu alsın, `Admin` isə `DefaultAdminInitializer` ilə yaradılsın);
[ ] BCrypt ilə şifrə hash-ləmə və doğrulama servisini qur;
[ ] JWT ilə Register (`POST /api/auth/register`), Login (`POST /api/auth/login`) və cari istifadəçi məlumatlarını gətirən (`GET /api/users/me` - `[Authorize]`) endpoint-lərini qur;
[ ] Menyu və inqrediyent idarəetməsini qur (`Category`, `Product`, `Ingredient`, `ProductIngredient` — Admin CRUD, Public aktiv menyu baxışı);
[ ] Məhsul fərdiləşdirmə (çıxarıla bilən və əlavə edilə bilən inqrediyent qaydaları, `decimal` qiymət hesablanması) və sifariş yaratma (`POST /api/orders` — `DineIn`, `Takeaway`, `Delivery`, avtomatik endirimlər, qiymət snapshot-ı) sistemini qur;
[ ] Sifariş statuslarının axınını (`Pending -> Confirmed -> Preparing -> Ready -> Completed` və `Cancelled` qaydaları) və satış hesabatlarını (`Admin` üçün tarix aralığına görə ümumi gəlir və top 5 məhsul) qur;
[ ] EF Core ilkin miqrasiyanı yarat və verilənlər bazası strukturunu hazır vəziyyətə gətir.