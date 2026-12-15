using Entities.Entity;
using System.Data.Entity;

namespace DataProvider.Concrete.Context
{
    /// <summary>
    /// Veritabanını oluşturur ve örnek içerikle doldurur.
    /// Geliştirme kolaylığı için tablo yapısı (entity sınıfları) değişirse
    /// veritabanı silinip yeniden oluşturulur; bu durumda girilen veriler de silinir.
    /// </summary>
    public class PortfolioDbInitializer : DropCreateDatabaseIfModelChanges<PortfolioContext>
    {
        protected override void Seed(PortfolioContext context)
        {
            context.Profiles.Add(new Profile
            {
                FullName = "twonedit",
                ShortName = "twonedit",
                Initials = "TW",
                LogoText = "twonedit",
                JobTitle = "Video Editör",
                HeroText = "Ben twonedit; reklam filmleri, müzik klipleri ve belgeseller için kurgu, renk ve ses düzenlemesi yapan bir video editörüyüm.",
                AboutText1 = "Ham görüntüyü izleyiciyi ilk kareden son kareye kadar tutan bir hikâyeye dönüştürmeyi seviyorum. Ritim, tempo ve geçişler benim için anlatının kendisi.",
                AboutText2 = "Çekim sonrası sürecin tamamında çalışıyorum: kurgu, renk düzenleme, ses miksajı ve motion graphics. Yönetmen ve markalarla yakın çalışıp fikri ekrana en doğru şekilde taşımayı önemsiyorum.",
                Quote = "Kurgu, görünmeyen yönetmenliktir.",
                Location = "İstanbul, Türkiye",
                Email = "hello@example.com",
                LinkedInUrl = "https://www.linkedin.com/in/huseyinkesk1n",
                InstagramUrl = "https://www.instagram.com/huseyinkesk1n/",
                ShowreelUrl = null,
                YearsOfExperience = 6,
                CompletedProjects = 120,
                HappyClients = 45,
                IsAvailable = true
            });

            context.Projects.Add(new Project { Title = "Kuzey Kahve — Lansman Filmi", Subtitle = "Reklam filmi · Kurgu & renk", Description = "Yeni ürün lansmanı için 30 saniyelik TV ve dijital reklam filmi.", Year = 2025, Category = "reklam", Label = "COMMERCIAL", ArtTheme = "dark", MockType = "player", MockText = "KUZEY", MockSubText = "kahve", Duration = "00:30", IsFeatured = true, DisplayOrder = 1 });
            context.Projects.Add(new Project { Title = "Gece Yarısı — Müzik Klibi", Subtitle = "Müzik klibi · Kurgu & efekt", Description = "Bağımsız bir grup için ritim odaklı müzik klibi kurgusu.", Year = 2025, Category = "klip", Label = "MUSIC VIDEO", ArtTheme = "lilac", MockType = "timeline", MockText = "gece\nyarısı", Duration = "03:48", IsFeatured = true, DisplayOrder = 2 });
            context.Projects.Add(new Project { Title = "Ege'nin Sesi", Subtitle = "Kısa belgesel · Kurgu & ses", Description = "Ege kıyılarındaki zanaatkârları anlatan kısa belgesel.", Year = 2024, Category = "belgesel", Label = "DOCUMENTARY", ArtTheme = "peach", MockType = "filmstrip", MockText = "EGE'NİN", MockSubText = "sesi.", Duration = "14:20", IsFeatured = false, DisplayOrder = 3 });
            context.Projects.Add(new Project { Title = "Run Club — Reels Serisi", Subtitle = "Sosyal medya · Dikey video", Description = "Bir spor markası için 12 bölümlük Instagram Reels ve TikTok serisi.", Year = 2024, Category = "sosyal", Label = "SOCIAL", ArtTheme = "lime", MockType = "phone", MockText = "run.", Duration = "00:45", IsFeatured = false, DisplayOrder = 4 });
            context.Projects.Add(new Project { Title = "Son Durak", Subtitle = "Kısa film · Kurgu & renk", Description = "Festival seçkisine giren kısa filmin kurgu ve renk düzenlemesi.", Year = 2023, Category = "belgesel", Label = "SHORT FILM", ArtTheme = "blue", MockType = "poster", MockText = "SON\nDURAK", MockSubText = "kısa film.", Duration = "18:05", IsFeatured = false, DisplayOrder = 5 });

            context.Skills.Add(new Skill { Name = "Kurgu & Montaj", Description = "Hikâye kurgusu, tempo, ritim ve çok kameralı montaj.", Level = 95, DisplayOrder = 1 });
            context.Skills.Add(new Skill { Name = "Renk Düzenleme", Description = "Color correction, color grading ve sahneler arası renk uyumu.", Level = 88, DisplayOrder = 2 });
            context.Skills.Add(new Skill { Name = "Ses Tasarımı & Miks", Description = "Diyalog temizliği, efekt, müzik kurgusu ve final miks.", Level = 82, DisplayOrder = 3 });
            context.Skills.Add(new Skill { Name = "Motion Graphics", Description = "Başlık animasyonları, alt yazılar ve logo animasyonları.", Level = 78, DisplayOrder = 4 });
            context.Skills.Add(new Skill { Name = "Sosyal Medya Kurgusu", Description = "Reels, TikTok ve YouTube Shorts için dikey video kurgusu.", Level = 90, DisplayOrder = 5 });

            var tools = new[] { "Adobe Premiere Pro", "DaVinci Resolve", "After Effects", "Final Cut Pro", "Adobe Audition", "Photoshop", "Frame.io", "CapCut" };
            for (int i = 0; i < tools.Length; i++)
            {
                context.Tools.Add(new Tool { Name = tools[i], DisplayOrder = i + 1 });
            }

            context.Experiences.Add(new Experience { Period = "2023 — ŞİMDİ", Title = "Serbest Video Editör", Description = "Ajanslar, markalar ve yönetmenler için reklam, klip ve belgesel kurgusu.", DisplayOrder = 1 });
            context.Experiences.Add(new Experience { Period = "2020 — 2023", Title = "Video Editör · Studio One Prodüksiyon", Description = "Reklam filmleri ve kurumsal videolarda kurgu ve renk düzenleme.", DisplayOrder = 2 });
            context.Experiences.Add(new Experience { Period = "2019 — 2020", Title = "Kurgu Asistanı", Description = "Arşiv düzeni, senkron, ön kurgu ve teslim dosyalarının hazırlanması.", DisplayOrder = 3 });
            context.Experiences.Add(new Experience { Period = "2015 — 2019", Title = "Radyo, Televizyon ve Sinema", Description = "Lisans eğitimi; kurgu, görüntü yönetimi ve belgesel sinema.", DisplayOrder = 4 });

            context.SaveChanges();
            base.Seed(context);
        }
    }
}
