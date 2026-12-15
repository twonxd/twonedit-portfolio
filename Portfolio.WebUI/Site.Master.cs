using Business.Service.Concrete;
using Entities.DTO;
using System;
using System.IO;

namespace Portfolio.WebUI
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        private ProfileDTO _profile;

        /// <summary>
        /// Profil bilgisi tüm sayfalarda lazım olduğundan bir kez yüklenip burada tutulur.
        /// Sayfalar Master.OwnerProfile ile erişir.
        /// </summary>
        public ProfileDTO OwnerProfile
        {
            get
            {
                if (_profile == null)
                {
                    var result = new ProfileService().GetProfile();
                    _profile = result.Data ?? new ProfileDTO { FullName = "Portfolyo", LogoText = "pf", Initials = "PF" };
                }

                return _profile;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            litLogo.Text = Server.HtmlEncode(OwnerProfile.LogoText);
            litFooterLogo.Text = Server.HtmlEncode(OwnerProfile.LogoText);
            litFooterName.Text = Server.HtmlEncode(OwnerProfile.FullName);
            lnkInstagram.NavigateUrl = string.IsNullOrEmpty(OwnerProfile.InstagramUrl) ? "#" : OwnerProfile.InstagramUrl;
            lnkLinkedIn.NavigateUrl = string.IsNullOrEmpty(OwnerProfile.LinkedInUrl) ? "#" : OwnerProfile.LinkedInUrl;
        }

        /// <summary>Menüde bulunulan sayfanın bağlantısını vurgular.</summary>
        protected string ActiveClass(string pageName)
        {
            string current = Path.GetFileName(Request.Path);
            if (string.IsNullOrEmpty(current))
            {
                current = "Default.aspx";
            }

            return string.Equals(current, pageName, StringComparison.OrdinalIgnoreCase) ? "active" : string.Empty;
        }
    }
}
