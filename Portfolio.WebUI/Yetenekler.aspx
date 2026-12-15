<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Yetenekler.aspx.cs" Inherits="Portfolio.WebUI.Yetenekler" %>
<%@ MasterType VirtualPath="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <section class="page-hero container">
        <p class="eyebrow">03 / YETENEKLER</p>
        <h1>Kurgu, renk,<br><em>ses ve ritim.</em></h1>
        <p class="lead">Çekim sonrası sürecin her adımında projeye değer katan beceriler.</p>
    </section>

    <section class="container section skills-layout">
        <div class="skill-intro">
            <p class="eyebrow">POST-PRODÜKSİYON</p>
            <h2>Ham görüntüden<br>final teslimine.</h2>
            <p>Senkron ve ön kurgudan renk, ses ve motion graphics aşamasına, oradan da her platforma uygun teslim dosyalarına kadar tüm süreci yönetirim.</p>
        </div>
        <div class="skill-list">
            <asp:Repeater ID="rptSkills" runat="server" ItemType="Entities.DTO.SkillDTO">
                <ItemTemplate>
                    <div class="skill-row">
                        <div><span><%#: (Container.ItemIndex + 1).ToString("00") %></span><h3><%#: Item.Name %></h3></div>
                        <p><%#: Item.Description %></p>
                        <b><%#: Item.Level %>%</b>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </section>

    <section class="soft-section">
        <div class="container section">
            <p class="eyebrow">YAZILIMLARIM</p>
            <h2>Kullandığım araçlar<span class="accent">.</span></h2>
            <div class="tool-cloud">
                <asp:Repeater ID="rptTools" runat="server" ItemType="Entities.DTO.ToolDTO">
                    <ItemTemplate><span><%#: Item.Name %></span></ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </section>
</asp:Content>
