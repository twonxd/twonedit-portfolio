<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Projeler.aspx.cs" Inherits="Portfolio.WebUI.Projeler" %>
<%@ MasterType VirtualPath="~/Site.Master" %>
<%@ Import Namespace="Portfolio.WebUI.Helpers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <section class="page-hero container">
        <p class="eyebrow">02 / PORTFOLYO</p>
        <h1>Kurgu masasından<br><em>seçilmiş işler.</em></h1>
        <p class="lead">Reklam filmleri, müzik klipleri, belgeseller ve sosyal medya içerikleri. Videolu kartlara tıklayarak izleyebilirsin.</p>
    </section>

    <section class="container section">
        <div class="filter-row">
            <span>TOPLAM <asp:Literal ID="litCount" runat="server" /> PROJE</span>
            <div class="filters">
                <button type="button" class="filter-btn active" data-filter="all">Tümü</button>
                <asp:Repeater ID="rptCategories" runat="server">
                    <ItemTemplate><button type="button" class="filter-btn" data-filter="<%#: Eval("Key") %>"><%#: Eval("Value") %></button></ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
        <asp:Literal ID="litError" runat="server" />
        <div class="portfolio-grid">
            <asp:Repeater ID="rptProjects" runat="server" ItemType="Entities.DTO.ProjectDTO">
                <ItemTemplate><%# ProjectArt.Card(Item, Container.ItemIndex) %></ItemTemplate>
            </asp:Repeater>
        </div>
    </section>
</asp:Content>
