using Core.Utilities.Results;
using System.Linq;
using System.Web;

namespace Portfolio.WebUI.Helpers
{
    /// <summary>Servisten dönen IResult'u ekranda gösterilecek uyarı kutusuna çevirir.</summary>
    public static class UiMessage
    {
        public static string Alert(IResult result)
        {
            string css = result.Success ? "alert alert-success" : "alert alert-error";
            string html = "<div class=\"" + css + "\"><strong>" + HttpUtility.HtmlEncode(result.Message) + "</strong>";

            if (result.Errors.Any())
            {
                html += "<ul>" + string.Concat(result.Errors.Select(e => "<li>" + HttpUtility.HtmlEncode(e) + "</li>")) + "</ul>";
            }

            return html + "</div>";
        }

        /// <summary>Boş metni 0, sayı olmayan metni -1 yapar; -1 değeri doğrulamada yakalanır.</summary>
        public static int ToInt(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return 0;
            }

            int value;
            return int.TryParse(text.Trim(), out value) ? value : -1;
        }
    }
}
