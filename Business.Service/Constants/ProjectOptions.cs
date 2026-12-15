using System.Collections.Generic;

namespace Business.Service.Constants
{
    /// <summary>
    /// Proje kartı seçenekleri tek yerde tanımlanır: doğrulama kuralları,
    /// filtre düğmeleri ve yönetim formundaki açılır listeler buradan beslenir.
    /// </summary>
    public static class ProjectOptions
    {
        public static readonly IReadOnlyDictionary<string, string> Categories = new Dictionary<string, string>
        {
            { "reklam", "Reklam" },
            { "klip", "Müzik Klibi" },
            { "belgesel", "Belgesel & Kısa Film" },
            { "sosyal", "Sosyal Medya" }
        };

        public static readonly IReadOnlyDictionary<string, string> ArtThemes = new Dictionary<string, string>
        {
            { "dark", "Sinema (koyu)" },
            { "lime", "Yeşil" },
            { "lilac", "Lila" },
            { "peach", "Şeftali" },
            { "blue", "Mavi" }
        };

        public static readonly IReadOnlyDictionary<string, string> MockTypes = new Dictionary<string, string>
        {
            { "player", "Video oynatıcı" },
            { "timeline", "Kurgu timeline'ı" },
            { "filmstrip", "Film şeridi" },
            { "phone", "Dikey video (telefon)" },
            { "poster", "Film afişi" }
        };

        public static string CategoryLabel(string key)
        {
            string label;
            return key != null && Categories.TryGetValue(key, out label) ? label : key;
        }
    }
}
