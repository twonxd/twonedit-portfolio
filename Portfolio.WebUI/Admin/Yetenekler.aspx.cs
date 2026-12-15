using Business.Service.Abstract;
using Business.Service.Concrete;
using Core.Utilities.Results;
using Entities.DTO;
using Portfolio.WebUI.Helpers;
using System;
using System.Web.UI.WebControls;

namespace Portfolio.WebUI.Admin
{
    public partial class Yetenekler : System.Web.UI.Page
    {
        private readonly ISkillService _skillService = new SkillService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ClearForm();
                BindList();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            var dto = new SkillDTO
            {
                Id = int.Parse(hfId.Value),
                Name = txtName.Text,
                Level = UiMessage.ToInt(txtLevel.Text),
                DisplayOrder = UiMessage.ToInt(txtOrder.Text),
                Description = txtDescription.Text
            };

            IResult result = dto.Id == 0 ? _skillService.Add(dto) : _skillService.Update(dto);
            litResult.Text = UiMessage.Alert(result);

            if (result.Success)
            {
                ClearForm();
                BindList();
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
            litResult.Text = string.Empty;
        }

        protected void rptSkills_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "Duzenle")
            {
                var result = _skillService.GetById(id);
                if (!result.Success)
                {
                    litResult.Text = UiMessage.Alert(result);
                    return;
                }

                hfId.Value = result.Data.Id.ToString();
                litFormTitle.Text = "Yeteneği düzenle";
                txtName.Text = result.Data.Name;
                txtLevel.Text = result.Data.Level.ToString();
                txtOrder.Text = result.Data.DisplayOrder.ToString();
                txtDescription.Text = result.Data.Description;
                litResult.Text = string.Empty;
            }
            else if (e.CommandName == "Sil")
            {
                litResult.Text = UiMessage.Alert(_skillService.Delete(id));
                ClearForm();
                BindList();
            }
        }

        private void BindList()
        {
            var result = _skillService.GetAll();
            if (!result.Success)
            {
                litResult.Text = UiMessage.Alert(result);
            }

            rptSkills.DataSource = result.Data;
            rptSkills.DataBind();
        }

        private void ClearForm()
        {
            hfId.Value = "0";
            litFormTitle.Text = "Yeni yetenek ekle";
            txtName.Text = txtDescription.Text = string.Empty;
            txtLevel.Text = "50";
            txtOrder.Text = "0";
        }
    }
}
