<%@ Page Title="Order Summary" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Summary.aspx.cs" Inherits="ISB42403_GroupProject.Summary" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="Styles/SummaryStyle.css" rel="stylesheet" type="text/css" />
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="summary-container">

        <div class="user-info">
            <strong>User:</strong> <asp:Label ID="lblUsername" runat="server"></asp:Label>
        </div>

        <h2><i class="fa-solid fa-receipt"></i> Order Summary</h2>

        <asp:Repeater ID="OrderRepeater" runat="server">
            <HeaderTemplate>
                <table class="summary-table">
                    <thead>
                        <tr>
                            <th>Product</th>
                            <th>Image</th>
                            <th>Price</th>
                            <th>Quantity</th>
                            <th>Subtotal</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>
            <ItemTemplate>
                <tr>
                    <td><%# Eval("Name") %></td>
                    <td><img src='<%# Eval("Image") %>' class="summary-product-img" /></td>
                    <td>RM <%# Eval("Price", "{0:0.00}") %></td>
                    <td><%# Eval("Quantity") %></td>
                    <td>RM <%# Convert.ToDecimal(Eval("Price")) * Convert.ToInt32(Eval("Quantity")) %></td>
                </tr>
            </ItemTemplate>
            <FooterTemplate>
                    </tbody>
                </table>
            </FooterTemplate>
        </asp:Repeater>

<div class="promo-section">
    <label for="txtPromo">Promo Code:</label>
    <asp:TextBox ID="txtPromo" runat="server" CssClass="notes-input" Placeholder="Enter promo code"></asp:TextBox>
    <asp:Button ID="btnApplyPromo" runat="server" Text="Apply" CssClass="summary-button" OnClick="btnApplyPromo_Click" />
    <asp:Label ID="lblPromoMessage" runat="server" CssClass="digital-info"></asp:Label>
</div>

        <div class="summary-total">
            <table>
                <tr>
                    <td>Subtotal:</td>
                    <td>RM <asp:Label ID="lblSubtotal" runat="server" /></td>
                </tr>
                <tr>
                    <td>Tax (7%):</td>
                    <td>RM <asp:Label ID="lblTax" runat="server" /></td>
                </tr>
                <tr>
                    <td>Service Fee:</td>
                    <td>RM <asp:Label ID="lblServiceFee" runat="server" /></td>
                </tr>
                <tr>
                    <td>Discount:</td>
                    <td>RM <asp:Label ID="lblDiscount" runat="server" Text="0.00"/></td>
                </tr>
                <tr class="total-row">
                    <td>Total:</td>
                    <td><strong>RM <asp:Label ID="lblTotal" runat="server" /></strong></td>
                </tr>
            </table>
        </div>

        <div class="payment-options">
            <h3>Select Payment Method</h3>
            <asp:RadioButtonList ID="rblPayment" runat="server" CssClass="payment-list">
                <asp:ListItem Text="Credit/Debit Card" Value="Card" Selected="True" />
                <asp:ListItem Text="PayPal" Value="PayPal" />
                <asp:ListItem Text="Touch 'n Go eWallet" Value="TnG" />
                <asp:ListItem Text="ShopeePay" Value="ShopeePay" />
            </asp:RadioButtonList>
        </div>

        <div class="digital-info">
            All purchases are instant digital downloads. You will receive access immediately after payment.
        </div>

        <div class="summary-buttons">
            <asp:Button 
                ID="btnProceedToPayment" 
                runat="server" 
                Text="Proceed to Payment →" 
                CssClass="summary-button" 
                OnClick="btnProceedToPayment_Click" />
        </div>

    </div>
</asp:Content>
