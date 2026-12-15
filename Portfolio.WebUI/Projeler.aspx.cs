using Business.Service.Concrete;
using Business.Service.Constants;
using System;

namespace Portfolio.WebUI
{
    public partial class Projeler : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            Title = "Projeler — " + Master.OwnerProfile.FullName;

            var result = new ProjectService().GetAll();
            if (!result.Success)
            {
                litError.Text = "<p class=\"alert alert-error\">" + Server.HtmlEncode(result.Message) + "</p>";
            }

            litCount.Text = result.Data.Count.ToString("00");
            rptCategories.DataSource = ProjectOptions.Categories;
            rptCategories.DataBind();

            rptProjects.DataSource = result.Data;
            rptProjects.DataBind();
        }
    }
}
