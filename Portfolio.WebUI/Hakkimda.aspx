<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Hakkimda.aspx.cs" Inherits="Portfolio.WebUI.Hakkimda" %>
<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <section class="page-hero container">
        <p class="eyebrow">01 / HAKKIMDA</p>
        <h1>Her kesme bir<br><em>karardır.</em></h1>
        <p class="lead">İyi kurgunun görünmediğine, yalnızca hissedildiğine inanıyorum.</p>
    </section>

    <section class="about-layout container section">
        <div class="about-portrait">
            <div class="portrait-art">
                <span class="portrait-initials"><asp:Literal ID="litInitials" runat="server" /></span>
                <span class="portrait-caption"><asp:Literal ID="litJobTitle" runat="server" /><br><asp:Literal ID="litLocation" runat="server" /></span>
            </div>
            <p class="image-note">Kulaklık takılı, timeline açık. ✳</p>
        </div>
        <div class="about-copy">
            <p class="eyebrow">KISACA BEN</p>
            <h2>Selam, ben <asp:Literal ID="litShortName" runat="server" />.</h2>
            <p><asp:Literal ID="litAbout1" runat="server" /></p>
            <p><asp:Literal ID="litAbout2" runat="server" /></p>
            <blockquote>“<asp:Literal ID="litQuote" runat="server" />”</blockquote>
            <a class="btn btn-dark" href="Iletisim.aspx">Projeni anlat <span>↗</span></a>
        </div>
    </section>

    <section class="soft-section">
        <div class="container section">
            <p class="eyebrow">YOLCULUĞUM</p>
            <h2>Deneyim &amp; eğitim<span class="accent">.</span></h2>
            <div class="timeline">
                <asp:Repeater ID="rptExperiences" runat="server" ItemType="Entities.DTO.ExperienceDTO">
                    <ItemTemplate>
                        <div class="timeline-item">
                            <span><%#: Item.Period %></span>
                            <div>
                                <h3><%#: Item.Title %></h3>
                                <p><%#: Item.Description %></p>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </section>
</asp:Content>
