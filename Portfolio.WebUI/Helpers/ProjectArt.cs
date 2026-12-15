using Entities.DTO;
using System;
using System.Linq;
using System.Text;
using System.Web;

namespace Portfolio.WebUI.Helpers
{
    /// <summary>
    /// Proje kartlarını (video oynatıcı, kurgu timeline'ı, film şeridi, telefon, afiş)
    /// veritabanındaki proje bilgisine göre HTML olarak üretir.
    /// </summary>
    public static class ProjectArt
    {
        /// <summary>Tam proje kartı. Video bağlantısı varsa kart tıklanınca video açılır.</summary>
        public static string Card(ProjectDTO p, int index)
        {
            bool hasVideo = !string.IsNullOrWhiteSpace(p.VideoUrl);
            string embed = EmbedUrl(p.VideoUrl);
            string tag = hasVideo ? "a" : "article";

            var html = new StringBuilder();
            html.Append("<").Append(tag).Append(" class=\"project-card\" data-category=\"").Append(Enc(p.Category)).Append("\"");
            html.Append(" title=\"").Append(Enc(p.Description)).Append("\"");
            if (hasVideo)
            {
                html.Append(" href=\"").Append(Enc(p.VideoUrl.Trim())).Append("\" target=\"_blank\" rel=\"noopener\"");
                if (embed != null)
                {
                    html.Append(" data-embed=\"").Append(Enc(embed)).Append("\"");
                }
            }

            html.Append(">");
            html.Append("<div class=\"project-art ").Append(Enc(ThemeClass(p))).Append("\">");
            html.Append("<span class=\"art-label\">").Append(Enc(Label(p, index))).Append("</span>");
            if (!string.IsNullOrWhiteSpace(p.Duration))
            {
                html.Append("<span class=\"duration\">").Append(Enc(p.Duration)).Append("</span>");
            }

            html.Append(Render(p));
            if (hasVideo)
            {
                html.Append("<span class=\"play-badge\" aria-hidden=\"true\">▶</span>");
            }

            html.Append("</div>");
            html.Append("<div class=\"project-info\"><div><h3>").Append(Enc(p.Title)).Append("</h3>");
            html.Append("<p>");
            if (!string.IsNullOrWhiteSpace(p.Subtitle))
            {
                html.Append(Enc(p.Subtitle)).Append(" · ");
            }

            html.Append(p.Year).Append("</p></div>");
            html.Append("<span class=\"round-arrow\">").Append(hasVideo ? "▶" : "↗").Append("</span></div>");
            html.Append("</").Append(tag).Append(">");
            return html.ToString();
        }

        /// <summary>Kartın içindeki çizim.</summary>
        public static string Render(ProjectDTO p)
        {
            string text = Lines(p.MockText);
            string sub = Lines(p.MockSubText);
            string subItalic = sub.Length > 0 ? "<i>" + sub + "</i>" : string.Empty;

            switch (p.MockType)
            {
                case "timeline":
                    return "<div class=\"timeline-mock\"><strong>" + text + "</strong>" +
                           Track("V2", "clip-v2", 30, 24) + Track("V1", "clip-v", 4, 80) +
                           Track("A1", "clip-a", 0, 92) + Track("A2", "clip-a2", 18, 52) +
                           "<i class=\"playhead\"></i></div>";
                case "filmstrip":
                    return "<div class=\"filmstrip-mock\"><div class=\"frames\"><span></span><span></span><span></span></div><strong>" +
                           text + subItalic + "</strong></div>";
                case "phone":
                    return "<div class=\"phone-mock\"><div class=\"phone-top\"></div><strong>" + text +
                           "</strong><div class=\"phone-lines\"></div><div class=\"phone-button\"></div></div>";
                case "poster":
                    return "<div class=\"poster-mock\">" + text + (sub.Length > 0 ? "<br>" + subItalic : "") + "</div>";
                default:
                    string end = string.IsNullOrWhiteSpace(p.Duration) ? "00:30" : Enc(p.Duration);
                    return "<div class=\"player-mock\"><strong>" + text + subItalic + "</strong>" +
                           "<div class=\"player-bar\">00:00<span></span>" + end + "</div></div>";
            }
        }

        /// <summary>
        /// YouTube / Vimeo bağlantısını sayfa içinde oynatılabilir adrese çevirir.
        /// Tanınmayan bağlantılar için null döner; o zaman video yeni sekmede açılır.
        /// </summary>
        public static string EmbedUrl(string url)
        {
            Uri uri;
            if (string.IsNullOrWhiteSpace(url) || !Uri.TryCreate(url.Trim(), UriKind.Absolute, out uri))
            {
                return null;
            }

            string host = uri.Host.ToLowerInvariant();
            if (host.StartsWith("www.")) host = host.Substring(4);
            if (host.StartsWith("m.")) host = host.Substring(2);
            string[] segments = uri.AbsolutePath.Trim('/').Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);

            if (host == "youtu.be" && segments.Length > 0)
            {
                return YouTube(segments[0]);
            }

            if (host == "youtube.com" || host == "youtube-nocookie.com")
            {
                string id = HttpUtility.ParseQueryString(uri.Query)["v"];
                if (id == null && segments.Length == 2 && (segments[0] == "shorts" || segments[0] == "embed" || segments[0] == "live"))
                {
                    id = segments[1];
                }

                return YouTube(id);
            }

            if (host == "vimeo.com" || host == "player.vimeo.com")
            {
                string id = segments.LastOrDefault(s => s.All(char.IsDigit));
                return id == null ? null : "https://player.vimeo.com/video/" + id + "?autoplay=1";
            }

            return null;
        }

        /// <summary>Showreel gibi tek bir video bağlantısı.</summary>
        public static string VideoLink(string url, string text, string cssClass)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return string.Empty;
            }

            string embed = EmbedUrl(url);
            return "<a class=\"" + cssClass + "\" href=\"" + Enc(url.Trim()) + "\" target=\"_blank\" rel=\"noopener\"" +
                   (embed != null ? " data-embed=\"" + Enc(embed) + "\"" : "") + ">" + text + "</a>";
        }

        /// <summary>Kart etiketi: "01 — COMMERCIAL".</summary>
        public static string Label(ProjectDTO p, int index)
        {
            return (index + 1).ToString("00") + " — " + (p.Label ?? string.Empty).ToUpperInvariant();
        }

        public static string ThemeClass(ProjectDTO p)
        {
            return "art-" + (string.IsNullOrEmpty(p.ArtTheme) ? "dark" : p.ArtTheme);
        }

        private static string YouTube(string id)
        {
            return IsSafeId(id) ? "https://www.youtube-nocookie.com/embed/" + id + "?autoplay=1&rel=0" : null;
        }

        private static bool IsSafeId(string id)
        {
            return !string.IsNullOrEmpty(id) && id.All(c => char.IsLetterOrDigit(c) || c == '-' || c == '_');
        }

        private static string Track(string name, string css, int startPercent, int widthPercent)
        {
            return "<div class=\"track\"><b>" + name + "</b><div><span class=\"" + css + "\" style=\"margin-left:" +
                   startPercent + "%;width:" + widthPercent + "%\"></span></div></div>";
        }

        private static string Enc(string value)
        {
            return HttpUtility.HtmlAttributeEncode(value ?? string.Empty);
        }

        private static string Lines(string value)
        {
            return string.IsNullOrEmpty(value)
                ? string.Empty
                : HttpUtility.HtmlEncode(value.Replace("\r", "")).Replace("\n", "<br>");
        }
    }
}
