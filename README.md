# Video Editör Portfolyosu — Katmanlı Mimari (ASP.NET Web Forms + Entity Framework 6)

**twonedit** — video editör portfolyo sitesi (karanlık tema). Statik portfolyo şablonunun, örnek projedeki katmanlı yapıyla ASPX'e taşınmış hâli.
Factory pattern ve MVC **yok**; veri erişimi **Entity Framework 6** ile (ADO.NET yok).
Hata kontrolleri **FluentValidation** NuGet paketiyle yapılır.

## Katmanlar (6 proje)

| Katman | Görevi | Referans verdiği katmanlar |
|---|---|---|
| **Core** | Ortak altyapı: `IEntity`, `EntityBase`, generic `IEntityRepository<T>`, `EfRepositoryBase<TEntity,TContext>`, `IResult`/`IDataResult<T>`, `ValidationTool` | — (NuGet: EntityFramework, FluentValidation) |
| **Entities** | Veritabanı tabloları: `Profile`, `Project`, `Skill`, `Tool`, `Experience`, `ContactMessage` | Core |
| **Entities.DTO** | UI'ya taşınan veri nesneleri (`ProjectDTO` vb.) | — |
| **DataProvider** | EF6 `PortfolioContext`, örnek veri (seed), `IProjectDAL` → `EfProjectDAL` gibi DAL sınıfları | Core, Entities |
| **Business.Service** | `IBaseService<T>` ve servisler (`ProjectService` …), DTO ↔ Entity dönüşümü, FluentValidation kuralları, mesajlar | Core, Entities, Entities.DTO, DataProvider |
| **Portfolio.WebUI** | ASPX arayüz: `Site.Master`, 5 site sayfası + `Admin/` yönetim sayfaları | Business.Service, Entities.DTO (+ derleme için Core, Entities) |

Akış: **ASPX sayfa → Service (doğrulama + DTO) → DAL → EfRepositoryBase → EF6 → SQL Server**

```
Core
 ├─ Entities/                IEntity, EntityBase
 ├─ DataAccess/EntityFramework/
 │   ├─ Abstract/            IEntityRepository<T>
 │   └─ EfRepositoryBase.cs
 ├─ Utilities/Results/       Result, DataResult
 └─ CrossCuttingConcerns/Validation/ValidationTool.cs
DataProvider
 ├─ Abstract/                IProjectDAL, ISkillDAL ...
 └─ Concrete/
     ├─ Context/             PortfolioContext, PortfolioDbInitializer, PortfolioDbConfiguration
     └─ EntityFramework/     EfProjectDAL, EfSkillDAL ...
Business.Service
 ├─ Abstract/                IBaseService<T>, IProjectService ...
 ├─ Concrete/                ServiceBase, ProjectService ...
 ├─ ValidationRules/FluentValidation/   ProjectValidator, ContactMessageValidator ...
 └─ Constants/Messages.cs
```

## Sayfalar

- `Default.aspx` (Ana sayfa, showreel düğmesi), `Hakkimda.aspx`, `Projeler.aspx`, `Yetenekler.aspx`, `Iletisim.aspx`
  — tüm içerik veritabanından gelir; iletişim formu mesajı veritabanına kaydeder.
- Proje kategorileri: Reklam, Müzik Klibi, Belgesel & Kısa Film, Sosyal Medya
  (`Business.Service/Constants/ProjectOptions.cs` — filtreler, form listeleri ve doğrulama buradan beslenir).
- Proje kartları video temalıdır (oynatıcı, kurgu timeline'ı, film şeridi, dikey video, film afişi).
  Projeye YouTube veya Vimeo bağlantısı girilirse karta tıklayınca video sayfadan çıkmadan açılır.
- `Admin/Profil.aspx` — ad, ünvan, yazılar, e-posta, sosyal medya, showreel bağlantısı, sayılar
- `Admin/Projeler.aspx` — proje ekle / düzenle / sil (video bağlantısı ve süre dahil)
- `Admin/Yetenekler.aspx` — yetenek ekle / düzenle / sil
- `Admin/Mesajlar.aspx` — gelen mesajları oku, okundu işaretle, sil

> Yönetim sayfalarında giriş (şifre) yoktur; ödev/demo amaçlıdır.

## Çalıştırma

1. Visual Studio Installer'da **"ASP.NET and web development"** iş yükü kurulu olmalı
   (IIS Express ve SQL Server LocalDB bununla gelir). .NET Framework 4.8 gerekir.
2. `Portfolio.sln` dosyasını açın, **Portfolio.WebUI**'yi başlangıç projesi yapın, **F5**.
3. NuGet paketleri otomatik iner. Veritabanı (`PortfolioDb`) ilk açılışta Entity Framework
   tarafından **otomatik oluşturulur** ve şablondaki örnek verilerle doldurulur.
   Bağlantı cümlesi: `Portfolio.WebUI/Web.config` → `PortfolioContext`
   (varsayılan `(localdb)\MSSQLLocalDB`; farklı SQL Server için burayı değiştirin).
4. Kendi bilgilerini **Yönetim → Profil** sayfasından gir (alt bilgideki "Yönetim ↗" bağlantısı).

> Not: Entity sınıflarına alan eklenirse veritabanı **silinip yeniden oluşturulur**
> (`DropCreateDatabaseIfModelChanges`). Girdiğin veriler de silinir; bu yüzden tablo yapısını
> bitirdikten sonra içerik girmek en iyisi.
