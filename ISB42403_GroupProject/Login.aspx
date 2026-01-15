<%@ Page Title="Login | Online Game Store" Language="C#" MasterPageFile="~/Account.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ISB42403_GroupProject.Login" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" rel="stylesheet" />
    <link href="Styles/LoginStyle.css" rel="stylesheet" type="text/css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="login-container">
        <div class="login-box">
            <h2><i class="fa-solid fa-user"></i> Sign In</h2>
            <p class="login-subtitle">Welcome back, gamer! Please log in to continue.</p>

            <div class="input-group">
                <label for="txtUserName"><i class="fa-solid fa-user"></i> Username</label>
                <asp:TextBox ID="txtUserName" runat="server" CssClass="login-input"></asp:TextBox>
            </div>

            <div class="input-group">
                <label for="txtPassword"><i class="fa-solid fa-lock"></i> Password</label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="login-input"></asp:TextBox>
            </div>

            <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="login-btn" OnClick="btnLogin_Click" />

            <p class="login-status">
                <asp:Label ID="lblStatus" runat="server" Text=""></asp:Label>
            </p>

            <div class="login-footer">
                <p>Don't have an account? <a href="Register.aspx">Create one</a></p>
            </div>
        </div>
    </div>
</asp:Content>
