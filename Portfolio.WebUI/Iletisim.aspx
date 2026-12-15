<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Iletisim.aspx.cs" Inherits="Portfolio.WebUI.Iletisim" %>
<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <section class="page-hero container">
        <p class="eyebrow">04 / İLETİŞİM</p>
        <h1>Çekimin hazırsa,<br><em>kurgu</em> bende.</h1>
        <p class="lead">Reklam filmi, müzik klibi, belgesel ya da sosyal medya serisi; projeni anlat, birlikte planlayalım.</p>
    </section>

    <section class="container section contact-layout">
        <div class="contact-details">
            <p class="eyebrow">İLETİŞİM BİLGİLERİ</p>
            <h2>Konuşalım.</h2>
            <asp:HyperLink ID="lnkEmail" runat="server" CssClass="contact-email" />
            <div class="detail-item"><span>LOKASYON</span><b><asp:Literal ID="litLocation" runat="server" /></b></div>
            <div class="detail-item">
                <span>SOSYAL</span>
                <b><asp:HyperLink ID="lnkLinkedIn" runat="server" Text="LinkedIn ↗" Target="_blank" /> &nbsp; <asp:HyperLink ID="lnkInstagram" runat="server" Text="Instagram ↗" Target="_blank" /></b>
            </div>
            <asp:PlaceHolder ID="phAvailable" runat="server">
                <div class="availability"><span class="status-dot"></span> Yeni projelere açık</div>
            </asp:PlaceHolder>
        </div>

        <asp:Panel ID="pnlForm" runat="server" CssClass="contact-form">
            <asp:Literal ID="litResult" runat="server" />
            <label>Adın Soyadın
                <asp:TextBox ID="txtFullName" runat="server" MaxLength="100" placeholder="Adını yaz..." />
            </label>
            <label>E-posta adresin
                <asp:TextBox ID="txtEmail" runat="server" MaxLength="150" placeholder="ornek@mail.com" />
            </label>
            <label>Projen hakkında
                <asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine" Rows="5" MaxLength="2000" placeholder="Projenin türü, video süresi, teslim tarihi ve ham görüntü miktarı..." />
            </label>
            <button id="btnSend" runat="server" class="btn btn-dark" type="submit" onserverclick="btnSend_ServerClick">Mesajı gönder <span>↗</span></button>
            <p class="form-note">Mesajın veritabanına kaydedilir; yönetim panelinden okunur.</p>
        </asp:Panel>
    </section>
</asp:Content>
