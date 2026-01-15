<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="GameDetails.aspx.cs" Inherits="ISB42403_GroupProject.GameDetails" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Game Details | Online Game Store</title>
    <link href="Styles/ProductStyle.css" rel="stylesheet" type="text/css" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" rel="stylesheet" />
</head>
<body class="details-body">
    <form id="form1" runat="server">
        <div class="game-details-container">
            
            <div class="game-details-image">
                <asp:Image ID="imgGame" runat="server" CssClass="details-image" />
            </div>

            <div class="game-details-info">
                <h1 class="game-title">
                    <asp:Label ID="lblName" runat="server" />
                </h1>

                <p class="details-price">
                    RM <asp:Label ID="lblPrice" runat="server" />
                </p>

                <p class="details-description">
                    <asp:Label ID="lblDescription" runat="server" />
                </p>

                <h3>Customer Review</h3>

<asp:Repeater ID="RepeaterRatings" runat="server">
    <ItemTemplate>
        <div class="rating-box">
            <div class="rating-content">
                <div class="rating-header">
                    <div class="user-info">
                        <span class="rating-username"><%# Eval("Username") %></span>
                        <span class="rating-date"><%# Eval("RatingDate", "{0:dd MMM yyyy}") %></span>
                    </div>
                    <span class="rating-stars">
                        <%# new string('★', Convert.ToInt32(Eval("Rating"))) %>
                        <%# new string('☆', 5 - Convert.ToInt32(Eval("Rating"))) %>
                    </span>
                </div>
                <div class="rating-text"><%# Eval("Feedback") %></div>
            </div>
        </div>
    </ItemTemplate>
</asp:Repeater>

                <div class="details-buttons">

                    <asp:Button 
                        ID="btnBack" 
                        runat="server" 
                        Text="← Back to Products" 
                        CssClass="btn back-btn" 
                        OnClick="btnBack_Click" />
                </div>
            </div>
        </div>
    </form>
</body>
</html>
