<%@ Page Title="Purchase History" Language="C#" MasterPageFile="~/Site1.Master"
    AutoEventWireup="true" CodeBehind="PurchaseHistory.aspx.cs"
    Inherits="ISB42403_GroupProject.PurchaseHistory" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="Styles/PurchaseHistoryStyle.css" rel="stylesheet" type="text/css" />

    <script>
        function openRatePopup() {
            document.getElementById("rateGameModal").classList.add("show-modal");
        }

        function closeRatePopup() {
            document.getElementById("rateGameModal").classList.remove("show-modal");
        }
    </script>
</asp:Content>


<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <div class="main-content">
        <h2 class="page-title">Purchase History</h2>

        <asp:GridView ID="gvPurchaseHistory" runat="server"
            AutoGenerateColumns="False"
            CssClass="purchase-table"
            OnRowCommand="gvPurchaseHistory_RowCommand">

            <Columns>
                <asp:BoundField DataField="ProductName" HeaderText="Game Title" />
                <asp:BoundField DataField="PurchaseDate" HeaderText="Purchased On"
                    DataFormatString="{0:dd/MM/yyyy}" />

                <asp:TemplateField HeaderText="Action">
                    <ItemTemplate>
                       <asp:LinkButton ID="btnRate" runat="server" Text="Rate" CssClass="rate-btn" CommandName="RateGame"
                           CommandArgument='<%# Eval("ProductID") + "|" + Eval("ProductName") %>'> </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>

        </asp:GridView>
    </div>

    <div id="rateGameModal" class="custom-modal">

        <div class="modal-content-box">
            <span class="close-btn" onclick="closeRatePopup()">&times;</span>

            <h3 class="modal-title">Rate This Game</h3>

            <asp:Label ID="lblGameName" runat="server" CssClass="game-title"></asp:Label>

            <div class="form-group">
                <label>Rating (1–5):</label>
                <asp:DropDownList ID="ddlRating" runat="server" CssClass="dropdown-rating">
                    <asp:ListItem Value="1">★</asp:ListItem>
                    <asp:ListItem Value="2">★★</asp:ListItem>
                    <asp:ListItem Value="3">★★★</asp:ListItem>
                    <asp:ListItem Value="4">★★★★</asp:ListItem>
                    <asp:ListItem Value="5">★★★★★</asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="form-group">
                <label>Your Feedback:</label>
                <asp:TextBox ID="txtFeedback" runat="server" TextMode="MultiLine" Rows="4"
                    CssClass="feedback-box"></asp:TextBox>
            </div>

            <asp:Button ID="btnSubmitRating" runat="server"
                Text="Submit Rating" CssClass="submit-rating-btn"
                OnClick="btnSubmitRating_Click" />

            <asp:Label ID="lblMessage" runat="server" CssClass="success-message"></asp:Label>
        </div>

    </div>
</asp:Content>
