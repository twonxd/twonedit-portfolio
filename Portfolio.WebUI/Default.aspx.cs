using Business.Service.Concrete;
using Portfolio.WebUI.Helpers;
using System;

namespace Portfolio.WebUI
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            var profile = Master.OwnerProfile;
            Title = profile.FullName + " — " + (profile.JobTitle ?? "Portfolyo");
            litHeroText.Text = Server.HtmlEncode(profile.HeroText);
            litYears.Text = profile.YearsOfExperience.ToString("00");
            litProjects.Text = profile.CompletedProjects.ToString();
            litClients.Text = profile.HappyClients.ToString();
            litInitials.Text = Server.HtmlEncode(profile.Initials);
            litJobTitle.Text = Server.HtmlEncode(UpperTr(profile.JobTitle));
            litShowreel.Text = ProjectArt.VideoLink(profile.ShowreelUrl, "Showreel'i izle", "showreel-link");
            phContactLink.Visible = string.IsNullOrWhiteSpace(profile.ShowreelUrl);
            litCity.Text = Server.HtmlEncode(UpperTr(CityOf(profile.Location)));
            phAvailable.Visible = profile.IsAvailable;

            var projects = new ProjectService().GetFeatured(2);
            if (!projects.Success)
            {
                litError.Text = "<p class=\"alert alert-error\">" + Server.HtmlEncode(projects.Message) + "</p>";
            }

            rptFeatured.DataSource = projects.Data;
            rptFeatured.DataBind();
        }

        /// <summary>"İstanbul, Türkiye" -> "İstanbul"</summary>
        private static string CityOf(string location)
        {
            if (string.IsNullOrEmpty(location))
            {
                return string.Empty;
            }

            return location.Split(',')[0].Trim();
        }

        /// <summary>Kartvizit yazısı için büyük harf (İ -> I, şablondaki İngilizce stile uygun).</summary>
        private static string UpperTr(string value)
        {
            return (value ?? string.Empty).Replace('İ', 'I').Replace('ı', 'i').ToUpperInvariant();
        }
    }
}
