<%@ Page Title="Payment Successful" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Payment.aspx.cs" Inherits="ISB42403_GroupProject.Payment" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="Styles/PaymentStyle.css" rel="stylesheet" type="text/css" />
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="payment-container">
        <div class="payment-box">
            <div class="payment-icon">
                <i class="fa-solid fa-circle-check"></i>
            </div>

            <h2>Payment Successful</h2>
            <p>Your payment has been processed successfully.</p>
            <p class="payment-note">A confirmation email will be sent to your registered account.</p>

            <asp:Button 
                ID="btnContinue" 
                runat="server" 
                Text="Continue →" 
                CssClass="payment-button"
                OnClick="btnContinue_Click" />
        </div>
    </div>
</asp:Content>
