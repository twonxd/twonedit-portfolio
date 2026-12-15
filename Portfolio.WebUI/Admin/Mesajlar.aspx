<%@ Page Title="Yönetim — Mesajlar" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Mesajlar.aspx.cs" Inherits="Portfolio.WebUI.Admin.Mesajlar" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <section class="container admin-hero">
        <p class="eyebrow">YÖNETİM PANELİ</p>
        <h1>Mesajlar<span class="accent">.</span></h1>
        <nav class="admin-nav"><a href="Profil.aspx">Profil</a><a href="Projeler.aspx">Projeler</a><a href="Yetenekler.aspx">Yetenekler</a><a class="active" href="Mesajlar.aspx">Mesajlar</a></nav>
    </section>

    <section class="container admin-section">
        <asp:Literal ID="litResult" runat="server" />
        <asp:PlaceHolder ID="phEmpty" runat="server" Visible="false">
            <p class="admin-empty">Henüz mesaj yok. İletişim sayfasından gönderilen mesajlar burada listelenir.</p>
        </asp:PlaceHolder>

        <asp:Repeater ID="rptMessages" runat="server" ItemType="Entities.DTO.ContactMessageDTO" OnItemCommand="rptMessages_ItemCommand">
            <ItemTemplate>
                <article class="message-card <%#: Item.IsRead ? "is-read" : "" %>">
                    <header>
                        <div>
                            <strong><%#: Item.FullName %></strong>
                            <a href="mailto:<%#: Item.Email %>"><%#: Item.Email %></a>
                        </div>
                        <span><%#: Item.CreatedDate.ToString("dd.MM.yyyy HH:mm") %> · <%#: Item.IsRead ? "Okundu" : "Yeni" %></span>
                    </header>
                    <p><%#: Item.Message %></p>
                    <div class="row-actions">
                        <asp:LinkButton ID="btnRead" runat="server" CommandName="Okundu" CommandArgument="<%# Item.Id %>" Text="Okundu işaretle" Visible="<%# !Item.IsRead %>" />
                        <asp:LinkButton ID="btnDelete" runat="server" CommandName="Sil" CommandArgument="<%# Item.Id %>" Text="Sil" CssClass="danger" OnClientClick="return confirm('Bu mesaj silinsin mi?');" />
                    </div>
                </article>
            </ItemTemplate>
        </asp:Repeater>
    </section>
</asp:Content>
