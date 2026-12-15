<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Portfolio.WebUI.Default" %>
<%@ MasterType VirtualPath="~/Site.Master" %>
<%@ Import Namespace="Portfolio.WebUI.Helpers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <section class="hero container">
        <div class="hero-copy">
            <p class="eyebrow"><span class="status-dot"></span> MERHABA, PORTFOLYOMA HOŞ GELDİN</p>
            <h1>Görüntüleri<br><em>hikâyeye</em><br>dönüştürüyorum.</h1>
            <p class="lead"><asp:Literal ID="litHeroText" runat="server" /></p>
            <div class="hero-actions">
                <a class="btn btn-dark" href="Projeler.aspx">İşlerimi izle <span>↗</span></a>
                <asp:Literal ID="litShowreel" runat="server" />
                <asp:PlaceHolder ID="phContactLink" runat="server">
                    <a class="text-link" href="Iletisim.aspx">Birlikte çalışalım <span>→</span></a>
                </asp:PlaceHolder>
            </div>
            <div class="hero-meta">
                <div><strong><asp:Literal ID="litYears" runat="server" />+</strong><span>Yıl deneyim</span></div>
                <div><strong><asp:Literal ID="litProjects" runat="server" /></strong><span>Kurgulanan proje</span></div>
                <div><strong><asp:Literal ID="litClients" runat="server" /></strong><span>Mutlu müşteri</span></div>
            </div>
        </div>
        <div class="hero-visual">
            <div class="visual-orbit orbit-one"></div>
            <div class="visual-orbit orbit-two"></div>
            <div class="portrait-card">
                <div class="portrait-art">
                    <span class="portrait-initials"><asp:Literal ID="litInitials" runat="server" /></span>
                    <span class="portrait-caption"><asp:Literal ID="litJobTitle" runat="server" /><br>BASED IN <asp:Literal ID="litCity" runat="server" /></span>
                </div>
            </div>
            <div class="floating-note note-top">✦ Kurgu + Renk + Ses</div>
            <asp:PlaceHolder ID="phAvailable" runat="server">
                <div class="floating-note note-bottom">Yeni projelere açık <span class="status-dot"></span></div>
            </asp:PlaceHolder>
        </div>
    </section>

    <section class="ticker">
        <div class="ticker-track">KURGU <span>✳</span> RENK <span>✳</span> SES <span>✳</span> MOTION <span>✳</span> HİKÂYE <span>✳</span> KURGU <span>✳</span> RENK <span>✳</span></div>
    </section>

    <section class="section container intro-section">
        <div>
            <p class="eyebrow">01 / NE YAPIYORUM?</p>
            <h2>Ham görüntüyle başlar,<br><em>duyguyla</em> biter.</h2>
        </div>
        <div class="intro-text">
            <p>İyi bir kurgu izleyiciye fark ettirmeden yol gösterir. Reklam filmlerinden müzik kliplerine, belgesellerden sosyal medya içeriklerine kadar her projede doğru ritmi, doğru rengi ve doğru sesi arıyorum.</p>
            <a class="text-link" href="Hakkimda.aspx">Hikâyemi oku <span>→</span></a>
        </div>
    </section>

    <section class="section container">
        <div class="section-heading">
            <div>
                <p class="eyebrow">02 / SEÇİLİ İŞLER</p>
                <h2>Son projeler<span class="accent">.</span></h2>
            </div>
            <a class="text-link" href="Projeler.aspx">Tüm projeler <span>↗</span></a>
        </div>
        <asp:Literal ID="litError" runat="server" />
        <div class="project-grid">
            <asp:Repeater ID="rptFeatured" runat="server" ItemType="Entities.DTO.ProjectDTO">
                <ItemTemplate><%# ProjectArt.Card(Item, Container.ItemIndex) %></ItemTemplate>
            </asp:Repeater>
        </div>
    </section>

    <section class="contact-band">
        <div class="container contact-band-inner">
            <div>
                <p class="eyebrow">ÇEKİMİN BİTTİ Mİ?</p>
                <h2>Gerisini kurguda<br>birlikte halledelim.</h2>
            </div>
            <a class="btn btn-light" href="Iletisim.aspx">İletişime geç <span>↗</span></a>
        </div>
    </section>
</asp:Content>
