using Core.Entities;

namespace Entities.Entity
{
    /// <summary>Portfolyodaki bir proje kartı.</summary>
    public class Project : EntityBase
    {
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string Description { get; set; }
        public int Year { get; set; }

        /// <summary>Filtre kategorisi: reklam, klip, belgesel, sosyal.</summary>
        public string Category { get; set; }

        /// <summary>Kartın sol üstündeki etiket (ör. BRANDING).</summary>
        public string Label { get; set; }

        /// <summary>Kart arka plan rengi: lime, lilac, peach, blue, dark.</summary>
        public string ArtTheme { get; set; }

        /// <summary>Kart içindeki çizim: player, timeline, filmstrip, phone, poster.</summary>
        public string MockType { get; set; }

        public string MockText { get; set; }
        public string MockSubText { get; set; }
        /// <summary>YouTube veya Vimeo bağlantısı; kartta oynatılır.</summary>
        public string VideoUrl { get; set; }

        /// <summary>Video süresi (ör. 02:30).</summary>
        public string Duration { get; set; }

        public bool IsFeatured { get; set; }
        public int DisplayOrder { get; set; }
    }
}
