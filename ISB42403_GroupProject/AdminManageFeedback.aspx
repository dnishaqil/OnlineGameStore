<%@ Page Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AdminManageFeedback.aspx.cs" Inherits="ISB42403_GroupProject.AdminManageFeedback" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="Styles/AdminManageFeedback.css" rel="stylesheet" type="text/css" />

    <h1>Manage Feedback</h1>
    <div class="subtitle">
        View, edit, and delete user feedback submitted for games (from the <strong>GameRatings</strong> table).
    </div>

    <div class="toolbar">
        <asp:Label ID="lblStatus" runat="server" CssClass="status-label"></asp:Label>
   
    <div class="sorting-toolbar">
        <asp:DropDownList ID="ddlSortColumn" runat="server"  CssClass="filter-dropdown" AutoPostBack="true" OnSelectedIndexChanged="ddlSort_Changed">
            <asp:ListItem Text="Choose Filter..." Value="" />
            <asp:ListItem Text="ID" Value="RatingID" />
            <asp:ListItem Text="Product" Value="ProductName" />
            <asp:ListItem Text="User" Value="Username" />
            <asp:ListItem Text="Rating" Value="Rating" />
            <asp:ListItem Text="Date" Value="RatingDate" />
        </asp:DropDownList>

        <asp:Button ID="btnRefresh" runat="server" CssClass="refresh-button"
            Text="Refresh Feedback" OnClick="btnRefresh_Click" />
        </div>
    </div>

    <div class="grid-wrapper">
        <asp:GridView ID="gvFeedback" runat="server"
            CssClass="gridview"
            AutoGenerateColumns="False"
            DataKeyNames="RatingID, ProductID"
            EmptyDataText="No feedback records available."
            OnRowEditing="gvFeedback_RowEditing"
            OnRowCancelingEdit="gvFeedback_RowCancelingEdit"
            OnRowUpdating="gvFeedback_RowUpdating"
            OnRowDeleting="gvFeedback_RowDeleting">
            <Columns>
                <asp:BoundField DataField="RatingID" HeaderText="ID" ReadOnly="True"/>
                <asp:BoundField DataField="ProductName" HeaderText="Product" ReadOnly="True"/>
                <asp:BoundField DataField="ProductID" HeaderText="Product ID" Visible="false"/>
                <asp:BoundField DataField="Username" HeaderText="User"/>
                <asp:BoundField DataField="Rating" HeaderText="Rating" ItemStyle-CssClass="rating-cell"/>
                <asp:BoundField DataField="Feedback" HeaderText="Feedback" ItemStyle-CssClass="comment-cell"/>
                <asp:BoundField DataField="RatingDate" HeaderText="Date"
                    DataFormatString="{0:dd/MM/yyyy HH:mm}" ReadOnly="True" ItemStyle-CssClass="date-cell"/>
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" runat="server"
                            CommandName="Edit" Text="Edit" CssClass="edit-btn" />
                        <asp:LinkButton ID="lnkDelete" runat="server"
                            CommandName="Delete" Text="Delete" CssClass="delete-btn"
                            OnClientClick="return confirm('Are you sure you want to delete this review?');" />
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:LinkButton ID="lnkUpdate" runat="server"
                            CommandName="Update" Text="Update" CssClass="update-btn" />
                        <asp:LinkButton ID="lnkCancel" runat="server"
                            CommandName="Cancel" Text="Cancel" CssClass="cancel-btn" />
                    </EditItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <asp:Label ID="lblError" runat="server" CssClass="error-message"></asp:Label>
</asp:Content>
