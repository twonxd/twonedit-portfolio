using Business.Service.Concrete;
using System;

namespace Portfolio.WebUI
{
    public partial class Yetenekler : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            Title = "Yetenekler — " + Master.OwnerProfile.FullName;

            rptSkills.DataSource = new SkillService().GetAll().Data;
            rptSkills.DataBind();

            rptTools.DataSource = new ToolService().GetAll().Data;
            rptTools.DataBind();
        }
    }
}
