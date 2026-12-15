<%@ Page Title="Yönetim — Yetenekler" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Yetenekler.aspx.cs" Inherits="Portfolio.WebUI.Admin.Yetenekler" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <section class="container admin-hero">
        <p class="eyebrow">YÖNETİM PANELİ</p>
        <h1>Yetenekler<span class="accent">.</span></h1>
        <nav class="admin-nav"><a href="Profil.aspx">Profil</a><a href="Projeler.aspx">Projeler</a><a class="active" href="Yetenekler.aspx">Yetenekler</a><a href="Mesajlar.aspx">Mesajlar</a></nav>
    </section>

    <section class="container admin-section">
        <asp:Literal ID="litResult" runat="server" />

        <div class="admin-card">
            <h2 class="admin-title"><asp:Literal ID="litFormTitle" runat="server" Text="Yeni yetenek ekle" /></h2>
            <asp:HiddenField ID="hfId" runat="server" Value="0" />
            <div class="admin-form">
                <label>Yetenek adı<asp:TextBox ID="txtName" runat="server" MaxLength="100" /></label>
                <label>Seviye (%)<asp:TextBox ID="txtLevel" runat="server" TextMode="Number" /></label>
                <label>Sıra<asp:TextBox ID="txtOrder" runat="server" TextMode="Number" /></label>
                <label class="full">Açıklama<asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="2" /></label>
            </div>
            <div class="admin-actions">
                <asp:Button ID="btnSave" runat="server" CssClass="btn btn-dark" Text="Kaydet" OnClick="btnSave_Click" />
                <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-outline" Text="Vazgeç" OnClick="btnCancel_Click" />
            </div>
        </div>

        <table class="data-table">
            <thead>
                <tr><th>Sıra</th><th>Yetenek</th><th>Seviye</th><th></th></tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptSkills" runat="server" ItemType="Entities.DTO.SkillDTO" OnItemCommand="rptSkills_ItemCommand">
                    <ItemTemplate>
                        <tr>
                            <td><%#: Item.DisplayOrder %></td>
                            <td><strong><%#: Item.Name %></strong><br><small><%#: Item.Description %></small></td>
                            <td><%#: Item.Level %>%</td>
                            <td class="row-actions">
                                <asp:LinkButton ID="btnEdit" runat="server" CommandName="Duzenle" CommandArgument="<%# Item.Id %>" Text="Düzenle" />
                                <asp:LinkButton ID="btnDelete" runat="server" CommandName="Sil" CommandArgument="<%# Item.Id %>" Text="Sil" CssClass="danger" OnClientClick="return confirm('Bu yetenek silinsin mi?');" />
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </section>
</asp:Content>
