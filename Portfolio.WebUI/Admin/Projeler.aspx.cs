using Business.Service.Abstract;
using Business.Service.Concrete;
using Business.Service.Constants;
using Core.Utilities.Results;
using Entities.DTO;
using Portfolio.WebUI.Helpers;
using System;
using System.Web.UI.WebControls;

namespace Portfolio.WebUI.Admin
{
    public partial class Projeler : System.Web.UI.Page
    {
        private readonly IProjectService _projectService = new ProjectService();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindOptions();
                ClearForm();
                BindList();
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            var dto = new ProjectDTO
            {
                Id = int.Parse(hfId.Value),
                Title = txtTitle.Text,
                Subtitle = txtSubtitle.Text,
                Year = UiMessage.ToInt(txtYear.Text),
                DisplayOrder = UiMessage.ToInt(txtOrder.Text),
                Category = ddlCategory.SelectedValue,
                Label = txtLabel.Text,
                ArtTheme = ddlArtTheme.SelectedValue,
                MockType = ddlMockType.SelectedValue,
                MockText = txtMockText.Text,
                MockSubText = txtMockSubText.Text,
                VideoUrl = txtVideoUrl.Text,
                Duration = txtDuration.Text.Trim(),
                Description = txtDescription.Text,
                IsFeatured = chkFeatured.Checked
            };

            IResult result = dto.Id == 0 ? _projectService.Add(dto) : _projectService.Update(dto);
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

        protected void rptProjects_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "Duzenle")
            {
                var result = _projectService.GetById(id);
                if (!result.Success)
                {
                    litResult.Text = UiMessage.Alert(result);
                    return;
                }

                FillForm(result.Data);
                litResult.Text = string.Empty;
            }
            else if (e.CommandName == "Sil")
            {
                litResult.Text = UiMessage.Alert(_projectService.Delete(id));
                ClearForm();
                BindList();
            }
        }

        private void BindList()
        {
            var result = _projectService.GetAll();
            if (!result.Success)
            {
                litResult.Text = UiMessage.Alert(result);
            }

            rptProjects.DataSource = result.Data;
            rptProjects.DataBind();
        }

        private void FillForm(ProjectDTO p)
        {
            hfId.Value = p.Id.ToString();
            litFormTitle.Text = "Projeyi düzenle";
            txtTitle.Text = p.Title;
            txtSubtitle.Text = p.Subtitle;
            txtYear.Text = p.Year.ToString();
            txtOrder.Text = p.DisplayOrder.ToString();
            txtLabel.Text = p.Label;
            txtMockText.Text = p.MockText;
            txtMockSubText.Text = p.MockSubText;
            txtVideoUrl.Text = p.VideoUrl;
            txtDuration.Text = p.Duration;
            SelectIfExists(ddlCategory, p.Category);
            SelectIfExists(ddlArtTheme, p.ArtTheme);
            SelectIfExists(ddlMockType, p.MockType);
            txtDescription.Text = p.Description;
            chkFeatured.Checked = p.IsFeatured;
        }

        /// <summary>Açılır listeler Business katmanındaki ProjectOptions'tan doldurulur.</summary>
        private void BindOptions()
        {
            ddlCategory.DataSource = ProjectOptions.Categories;
            ddlCategory.DataBind();
            ddlArtTheme.DataSource = ProjectOptions.ArtThemes;
            ddlArtTheme.DataBind();
            ddlMockType.DataSource = ProjectOptions.MockTypes;
            ddlMockType.DataBind();
        }

        /// <summary>Eski kayıtta artık listede olmayan bir değer varsa hata vermeden ilk seçeneği bırakır.</summary>
        private static void SelectIfExists(DropDownList list, string value)
        {
            list.ClearSelection();
            var item = list.Items.FindByValue(value ?? string.Empty);
            if (item != null)
            {
                item.Selected = true;
            }
        }

        private void ClearForm()
        {
            hfId.Value = "0";
            litFormTitle.Text = "Yeni proje ekle";
            txtTitle.Text = txtSubtitle.Text = txtLabel.Text = txtMockText.Text = txtMockSubText.Text = txtDescription.Text = txtVideoUrl.Text = txtDuration.Text = string.Empty;
            txtYear.Text = DateTime.Now.Year.ToString();
            txtOrder.Text = "0";
            ddlCategory.SelectedIndex = ddlArtTheme.SelectedIndex = ddlMockType.SelectedIndex = 0;
            chkFeatured.Checked = false;
        }
    }
}
