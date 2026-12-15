using Business.Service.Abstract;
using Business.Service.Concrete;
using Portfolio.WebUI.Helpers;
using System;
using System.Web.UI.WebControls;

namespace Portfolio.WebUI.Admin
{
    public partial class Mesajlar : System.Web.UI.Page
    {
        private readonly IContactMessageService _messageService = new ContactMessageService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindList();
            }
        }

        protected void rptMessages_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "Okundu")
            {
                litResult.Text = UiMessage.Alert(_messageService.MarkAsRead(id));
            }
            else if (e.CommandName == "Sil")
            {
                litResult.Text = UiMessage.Alert(_messageService.Delete(id));
            }

            BindList();
        }

        private void BindList()
        {
            var result = _messageService.GetAll();
            if (!result.Success)
            {
                litResult.Text = UiMessage.Alert(result);
            }

            rptMessages.DataSource = result.Data;
            rptMessages.DataBind();
            phEmpty.Visible = result.Success && result.Data.Count == 0;
        }
    }
}
