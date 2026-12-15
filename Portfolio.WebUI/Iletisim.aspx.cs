using Business.Service.Concrete;
using Core.Utilities.Results;
using Entities.DTO;
using Portfolio.WebUI.Helpers;
using System;

namespace Portfolio.WebUI
{
    public partial class Iletisim : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var profile = Master.OwnerProfile;
            Title = "İletişim — " + profile.FullName;

            if (IsPostBack)
            {
                return;
            }

            lnkEmail.Text = Server.HtmlEncode(profile.Email) + " ↗";
            lnkEmail.NavigateUrl = "mailto:" + profile.Email;
            litLocation.Text = Server.HtmlEncode(profile.Location);
            lnkLinkedIn.NavigateUrl = string.IsNullOrEmpty(profile.LinkedInUrl) ? "#" : profile.LinkedInUrl;
            lnkInstagram.NavigateUrl = string.IsNullOrEmpty(profile.InstagramUrl) ? "#" : profile.InstagramUrl;
            phAvailable.Visible = profile.IsAvailable;
        }

        protected void btnSend_ServerClick(object sender, EventArgs e)
        {
            var dto = new ContactMessageDTO
            {
                FullName = txtFullName.Text,
                Email = txtEmail.Text,
                Message = txtMessage.Text
            };

            // Doğrulama (FluentValidation) ve kayıt Business katmanında yapılır.
            IResult result = new ContactMessageService().Add(dto);
            litResult.Text = UiMessage.Alert(result);

            if (result.Success)
            {
                txtFullName.Text = txtEmail.Text = txtMessage.Text = string.Empty;
            }
        }
    }
}
