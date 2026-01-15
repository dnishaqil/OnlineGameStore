<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="Admin.Master" AutoEventWireup="true" CodeBehind="AdminHome.aspx.cs" Inherits="ISB42403_GroupProject.AdminHome" %>

<asp:Content ID="c1" ContentPlaceHolderID="MainContent" runat="server">
    
    <h1>Admin Dashboard</h1>
    <p>Welcome, <strong><%= Session["UserName"] %></strong>.</p>

    <div class="cards-container">
        <div class="card">
            <h3>Total Users</h3>
            <p><asp:Label ID="lblTotalUsers" runat="server" Text="0"></asp:Label></p>
        </div>

        <div class="card">
            <h3>Admins</h3>
            <p><asp:Label ID="lblTotalAdmins" runat="server" Text="0"></asp:Label></p>
        </div>

        <div class="card">
            <h3>Total Products</h3>
            <p><asp:Label ID="lblTotalProducts" runat="server" Text="0"></asp:Label></p>
        </div>
    </div>
</asp:Content>
