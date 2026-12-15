using Entities.Entity;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace DataProvider.Concrete.Context
{
    /// <summary>
    /// Entity Framework 6 veritabanı bağlamı.
    /// Bağlantı cümlesi UI katmanındaki Web.config içinde "PortfolioContext" adıyla durur.
    /// </summary>
    public class PortfolioContext : DbContext
    {
        static PortfolioContext()
        {
            // Veritabanı yoksa oluşturur ve örnek verilerle doldurur.
            Database.SetInitializer(new PortfolioDbInitializer());
        }

        public PortfolioContext() : base("name=PortfolioContext")
        {
        }

        public DbSet<Profile> Profiles { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<Skill> Skills { get; set; }
        public DbSet<Tool> Tools { get; set; }
        public DbSet<Experience> Experiences { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            var profile = modelBuilder.Entity<Profile>();
            profile.Property(p => p.FullName).IsRequired().HasMaxLength(100);
            profile.Property(p => p.ShortName).HasMaxLength(50);
            profile.Property(p => p.Initials).HasMaxLength(5);
            profile.Property(p => p.LogoText).HasMaxLength(10);
            profile.Property(p => p.JobTitle).HasMaxLength(60);
            profile.Property(p => p.HeroText).HasMaxLength(500);
            profile.Property(p => p.Quote).HasMaxLength(300);
            profile.Property(p => p.Location).HasMaxLength(100);
            profile.Property(p => p.Email).IsRequired().HasMaxLength(150);
            profile.Property(p => p.LinkedInUrl).HasMaxLength(250);
            profile.Property(p => p.InstagramUrl).HasMaxLength(250);
            profile.Property(p => p.ShowreelUrl).HasMaxLength(250);

            var project = modelBuilder.Entity<Project>();
            project.Property(p => p.Title).IsRequired().HasMaxLength(100);
            project.Property(p => p.Subtitle).HasMaxLength(150);
            project.Property(p => p.Category).IsRequired().HasMaxLength(20);
            project.Property(p => p.Label).HasMaxLength(50);
            project.Property(p => p.ArtTheme).HasMaxLength(20);
            project.Property(p => p.MockType).HasMaxLength(20);
            project.Property(p => p.MockText).HasMaxLength(100);
            project.Property(p => p.MockSubText).HasMaxLength(100);
            project.Property(p => p.VideoUrl).HasMaxLength(250);
            project.Property(p => p.Duration).HasMaxLength(10);

            var skill = modelBuilder.Entity<Skill>();
            skill.Property(s => s.Name).IsRequired().HasMaxLength(100);
            skill.Property(s => s.Description).HasMaxLength(300);

            modelBuilder.Entity<Tool>().Property(t => t.Name).IsRequired().HasMaxLength(50);

            var experience = modelBuilder.Entity<Experience>();
            experience.Property(e => e.Period).IsRequired().HasMaxLength(50);
            experience.Property(e => e.Title).IsRequired().HasMaxLength(150);
            experience.Property(e => e.Description).HasMaxLength(500);

            var message = modelBuilder.Entity<ContactMessage>();
            message.Property(m => m.FullName).IsRequired().HasMaxLength(100);
            message.Property(m => m.Email).IsRequired().HasMaxLength(150);
            message.Property(m => m.Message).IsRequired().HasMaxLength(2000);

            base.OnModelCreating(modelBuilder);
        }
    }
}
