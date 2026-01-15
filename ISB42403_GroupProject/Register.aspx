<%@ Page Title="Register | Online Game Store" Language="C#" MasterPageFile="~/Account.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="ISB42403_GroupProject.Register" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" rel="stylesheet" />
    <link href="Styles/RegisterStyle.css" rel="stylesheet" type="text/css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="register-container">
        <div class="register-box">
            <h2><i class="fa-solid fa-user-plus"></i> Create Account</h2>
            <p class="register-subtitle">Join our gaming community today!</p>

            <div class="input-group">
                <label for="txtEmail"><i class="fa-solid fa-envelope"></i> Email</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="register-input"></asp:TextBox>
            </div>

            <div class="input-group">
                <label for="txtUserName"><i class="fa-solid fa-user"></i> Username</label>
                <asp:TextBox ID="txtUserName" runat="server" CssClass="register-input"></asp:TextBox>
            </div>

            <div class="input-group">
                <label for="txtPassword"><i class="fa-solid fa-lock"></i> Password</label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="register-input"></asp:TextBox>
            </div>

            <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="register-btn" OnClick="btnRegister_Click" />

            <p class="register-status">
                <asp:Label ID="lblStatus" runat="server" Text=""></asp:Label>
            </p>

            <div class="register-footer">
                <p>Already have an account? <a href="Login.aspx">Login here</a></p>
            </div>
        </div>
    </div>
</asp:Content>
