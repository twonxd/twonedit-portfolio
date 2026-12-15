<%@ Page Title="Yönetim — Profil" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Profil.aspx.cs" Inherits="Portfolio.WebUI.Admin.Profil" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <section class="container admin-hero">
        <p class="eyebrow">YÖNETİM PANELİ</p>
        <h1>Profil<span class="accent">.</span></h1>
        <nav class="admin-nav"><a class="active" href="Profil.aspx">Profil</a><a href="Projeler.aspx">Projeler</a><a href="Yetenekler.aspx">Yetenekler</a><a href="Mesajlar.aspx">Mesajlar</a></nav>
    </section>

    <section class="container admin-section">
        <asp:Literal ID="litResult" runat="server" />
        <asp:HiddenField ID="hfId" runat="server" Value="0" />

        <div class="admin-card">
            <h2 class="admin-title">Kimlik</h2>
            <div class="admin-form">
                <label>Ad soyad<asp:TextBox ID="txtFullName" runat="server" MaxLength="100" /></label>
                <label>Kısa ad <small>("Selam, ben ..." yazısında)</small><asp:TextBox ID="txtShortName" runat="server" MaxLength="50" /></label>
                <label>Ünvan<asp:TextBox ID="txtJobTitle" runat="server" MaxLength="60" placeholder="Video Editör" /></label>
                <label>Lokasyon<asp:TextBox ID="txtLocation" runat="server" MaxLength="100" placeholder="İstanbul, Türkiye" /></label>
                <label>Baş harfler <small>(portre kartında)</small><asp:TextBox ID="txtInitials" runat="server" MaxLength="5" /></label>
                <label>Logo yazısı <small>(menüde)</small><asp:TextBox ID="txtLogoText" runat="server" MaxLength="10" /></label>
            </div>
        </div>

        <div class="admin-card">
            <h2 class="admin-title">Yazılar</h2>
            <div class="admin-form">
                <label class="full">Ana sayfa giriş yazısı<asp:TextBox ID="txtHeroText" runat="server" TextMode="MultiLine" Rows="2" /></label>
                <label class="full">Hakkımda — 1. paragraf<asp:TextBox ID="txtAbout1" runat="server" TextMode="MultiLine" Rows="3" /></label>
                <label class="full">Hakkımda — 2. paragraf<asp:TextBox ID="txtAbout2" runat="server" TextMode="MultiLine" Rows="3" /></label>
                <label class="full">Alıntı<asp:TextBox ID="txtQuote" runat="server" MaxLength="300" /></label>
            </div>
        </div>

        <div class="admin-card">
            <h2 class="admin-title">İletişim, showreel ve sayılar</h2>
            <div class="admin-form">
                <label>E-posta<asp:TextBox ID="txtEmail" runat="server" MaxLength="150" /></label>
                <label>Showreel bağlantısı <small>(YouTube / Vimeo)</small><asp:TextBox ID="txtShowreelUrl" runat="server" MaxLength="250" placeholder="https://vimeo.com/..." /></label>
                <label>Instagram adresi<asp:TextBox ID="txtInstagram" runat="server" MaxLength="250" /></label>
                <label>LinkedIn adresi<asp:TextBox ID="txtLinkedIn" runat="server" MaxLength="250" /></label>
                <label>Deneyim (yıl)<asp:TextBox ID="txtYears" runat="server" TextMode="Number" /></label>
                <label>Kurgulanan proje<asp:TextBox ID="txtProjects" runat="server" TextMode="Number" /></label>
                <label>Mutlu müşteri<asp:TextBox ID="txtClients" runat="server" TextMode="Number" /></label>
                <div class="check"><asp:CheckBox ID="chkAvailable" runat="server" Text="Yeni projelere açığım" /></div>
            </div>
            <div class="admin-actions">
                <asp:Button ID="btnSave" runat="server" CssClass="btn btn-dark" Text="Kaydet" OnClick="btnSave_Click" />
            </div>
        </div>
    </section>
</asp:Content>
