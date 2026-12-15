using Business.Service.Concrete;
using System;

namespace Portfolio.WebUI
{
    public partial class Hakkimda : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            var profile = Master.OwnerProfile;
            Title = "Hakkımda — " + profile.FullName;
            litInitials.Text = Server.HtmlEncode(profile.Initials);
            litJobTitle.Text = Server.HtmlEncode((profile.JobTitle ?? string.Empty).ToUpper());
            litLocation.Text = Server.HtmlEncode((profile.Location ?? string.Empty).ToUpper());
            litShortName.Text = Server.HtmlEncode(profile.ShortName);
            litAbout1.Text = Server.HtmlEncode(profile.AboutText1);
            litAbout2.Text = Server.HtmlEncode(profile.AboutText2);
            litQuote.Text = Server.HtmlEncode(profile.Quote);

            rptExperiences.DataSource = new ExperienceService().GetAll().Data;
            rptExperiences.DataBind();
        }
    }
}
