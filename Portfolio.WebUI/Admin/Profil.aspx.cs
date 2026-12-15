using Business.Service.Abstract;
using Business.Service.Concrete;
using Core.Utilities.Results;
using Entities.DTO;
using Portfolio.WebUI.Helpers;
using System;

namespace Portfolio.WebUI.Admin
{
    public partial class Profil : System.Web.UI.Page
    {
        private readonly IProfileService _profileService = new ProfileService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FillForm();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            var dto = new ProfileDTO
            {
                Id = int.Parse(hfId.Value),
                FullName = txtFullName.Text,
                ShortName = txtShortName.Text,
                JobTitle = txtJobTitle.Text,
                Location = txtLocation.Text,
                Initials = txtInitials.Text,
                LogoText = txtLogoText.Text,
                HeroText = txtHeroText.Text,
                AboutText1 = txtAbout1.Text,
                AboutText2 = txtAbout2.Text,
                Quote = txtQuote.Text,
                Email = txtEmail.Text,
                ShowreelUrl = txtShowreelUrl.Text,
                InstagramUrl = txtInstagram.Text,
                LinkedInUrl = txtLinkedIn.Text,
                YearsOfExperience = UiMessage.ToInt(txtYears.Text),
                CompletedProjects = UiMessage.ToInt(txtProjects.Text),
                HappyClients = UiMessage.ToInt(txtClients.Text),
                IsAvailable = chkAvailable.Checked
            };

            // Profil kaydı yoksa ekle, varsa güncelle.
            IResult result = dto.Id == 0 ? _profileService.Add(dto) : _profileService.Update(dto);
            litResult.Text = UiMessage.Alert(result);

            if (result.Success)
            {
                // Menü ve alt bilgideki ad/logo yeni bilgilerle görünsün.
                Response.Redirect(Request.RawUrl + (Request.RawUrl.Contains("?") ? "&" : "?") + "kaydedildi=1", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        private void FillForm()
        {
            if (Request.QueryString["kaydedildi"] == "1")
            {
                litResult.Text = UiMessage.Alert(new SuccessResult(Business.Service.Constants.Messages.Updated));
            }

            var result = _profileService.GetProfile();
            if (!result.Success || result.Data == null)
            {
                litResult.Text = UiMessage.Alert(result);
                return;
            }

            var p = result.Data;
            hfId.Value = p.Id.ToString();
            txtFullName.Text = p.FullName;
            txtShortName.Text = p.ShortName;
            txtJobTitle.Text = p.JobTitle;
            txtLocation.Text = p.Location;
            txtInitials.Text = p.Initials;
            txtLogoText.Text = p.LogoText;
            txtHeroText.Text = p.HeroText;
            txtAbout1.Text = p.AboutText1;
            txtAbout2.Text = p.AboutText2;
            txtQuote.Text = p.Quote;
            txtEmail.Text = p.Email;
            txtShowreelUrl.Text = p.ShowreelUrl;
            txtInstagram.Text = p.InstagramUrl;
            txtLinkedIn.Text = p.LinkedInUrl;
            txtYears.Text = p.YearsOfExperience.ToString();
            txtProjects.Text = p.CompletedProjects.ToString();
            txtClients.Text = p.HappyClients.ToString();
            chkAvailable.Checked = p.IsAvailable;
        }
    }
}
