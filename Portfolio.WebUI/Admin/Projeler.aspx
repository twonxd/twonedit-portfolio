<%@ Page Title="Yönetim — Projeler" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Projeler.aspx.cs" Inherits="Portfolio.WebUI.Admin.Projeler" %>

<%@ Import Namespace="Business.Service.Constants" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <section class="container admin-hero">
        <p class="eyebrow">YÖNETİM PANELİ</p>
        <h1>Projeler<span class="accent">.</span></h1>
        <nav class="admin-nav"><a href="Profil.aspx">Profil</a><a class="active" href="Projeler.aspx">Projeler</a><a href="Yetenekler.aspx">Yetenekler</a><a href="Mesajlar.aspx">Mesajlar</a></nav>
    </section>

    <section class="container admin-section">
        <asp:Literal ID="litResult" runat="server" />

        <div class="admin-card">
            <h2 class="admin-title"><asp:Literal ID="litFormTitle" runat="server" Text="Yeni proje ekle" /></h2>
            <asp:HiddenField ID="hfId" runat="server" Value="0" />
            <div class="admin-form">
                <label>Proje adı<asp:TextBox ID="txtTitle" runat="server" MaxLength="100" /></label>
                <label>Alt başlık<asp:TextBox ID="txtSubtitle" runat="server" MaxLength="150" placeholder="Reklam filmi · Kurgu &amp; renk" /></label>
                <label>Yıl<asp:TextBox ID="txtYear" runat="server" TextMode="Number" /></label>
                <label>Sıra<asp:TextBox ID="txtOrder" runat="server" TextMode="Number" /></label>
                <label>Kategori
                    <asp:DropDownList ID="ddlCategory" runat="server" DataTextField="Value" DataValueField="Key" />
                </label>
                <label>Kart etiketi<asp:TextBox ID="txtLabel" runat="server" MaxLength="50" placeholder="COMMERCIAL" /></label>
                <label>Kart rengi
                    <asp:DropDownList ID="ddlArtTheme" runat="server" DataTextField="Value" DataValueField="Key" />
                </label>
                <label>Kart çizimi
                    <asp:DropDownList ID="ddlMockType" runat="server" DataTextField="Value" DataValueField="Key" />
                </label>
                <label>Kart yazısı <small>(yeni satır için Enter)</small><asp:TextBox ID="txtMockText" runat="server" TextMode="MultiLine" Rows="2" /></label>
                <label>Kart alt yazısı<asp:TextBox ID="txtMockSubText" runat="server" TextMode="MultiLine" Rows="2" /></label>
                <label>Video bağlantısı <small>(YouTube / Vimeo)</small><asp:TextBox ID="txtVideoUrl" runat="server" MaxLength="250" placeholder="https://youtu.be/..." /></label>
                <label>Süre<asp:TextBox ID="txtDuration" runat="server" MaxLength="10" placeholder="02:30" /></label>
                <label class="full">Açıklama<asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3" /></label>
                <div class="full check"><asp:CheckBox ID="chkFeatured" runat="server" Text="Ana sayfada göster" /></div>
            </div>
            <div class="admin-actions">
                <asp:Button ID="btnSave" runat="server" CssClass="btn btn-dark" Text="Kaydet" OnClick="btnSave_Click" />
                <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-outline" Text="Vazgeç" OnClick="btnCancel_Click" CausesValidation="false" />
            </div>
        </div>

        <table class="data-table">
            <thead>
                <tr><th>Sıra</th><th>Proje</th><th>Kategori</th><th>Yıl</th><th>Video</th><th>Ana sayfa</th><th></th></tr>
            </thead>
            <tbody>
                <asp:Repeater ID="rptProjects" runat="server" ItemType="Entities.DTO.ProjectDTO" OnItemCommand="rptProjects_ItemCommand">
                    <ItemTemplate>
                        <tr>
                            <td><%#: Item.DisplayOrder %></td>
                            <td><strong><%#: Item.Title %></strong><br><small><%#: Item.Subtitle %></small></td>
                            <td><%#: ProjectOptions.CategoryLabel(Item.Category) %></td>
                            <td><%#: Item.Year %></td>
                            <td><%#: string.IsNullOrEmpty(Item.VideoUrl) ? "—" : "▶ " + (Item.Duration ?? "") %></td>
                            <td><%#: Item.IsFeatured ? "Evet" : "—" %></td>
                            <td class="row-actions">
                                <asp:LinkButton ID="btnEdit" runat="server" CommandName="Duzenle" CommandArgument="<%# Item.Id %>" Text="Düzenle" />
                                <asp:LinkButton ID="btnDelete" runat="server" CommandName="Sil" CommandArgument="<%# Item.Id %>" Text="Sil" CssClass="danger" OnClientClick="return confirm('Bu proje silinsin mi?');" />
                            </td>
                        </tr>
                    </ItemTemplate>
                </asp:Repeater>
            </tbody>
        </table>
    </section>
</asp:Content>
