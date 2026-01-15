<%@ Page Title="Manage Users" Language="C#" MasterPageFile="Admin.Master" AutoEventWireup="true" CodeBehind="AdminManageUsers.aspx.cs" Inherits="ISB42403_GroupProject.AdminManageUsers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <link href="Styles/AdminManageUsers.css" rel="stylesheet" type="text/css" />

    <h1>Manage Users</h1>

    <asp:GridView ID="gvUsers" runat="server" AutoGenerateColumns="False" DataKeyNames="username"
        OnRowEditing="gvUsers_RowEditing"
        OnRowUpdating="gvUsers_RowUpdating"
        OnRowCancelingEdit="gvUsers_RowCancelingEdit"
        OnRowDeleting="gvUsers_RowDeleting"
        OnRowDataBound="gvUsers_RowDataBound"
        CssClass="gridview">

        <Columns>
            <asp:BoundField DataField="username" HeaderText="Username" ReadOnly="True" />
            <asp:BoundField DataField="email" HeaderText="Email" />
            <asp:TemplateField HeaderText="Role">
                <ItemTemplate>
                    <%# Eval("Role") %>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:DropDownList ID="ddlRole" runat="server">
                        <asp:ListItem Value="user">user</asp:ListItem>
                        <asp:ListItem Value="admin">admin</asp:ListItem>
                    </asp:DropDownList>
                </EditItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField>
                <ItemTemplate>
                    <asp:LinkButton ID="lnkEdit" runat="server" CommandName="Edit" Text="Edit" CssClass="edit-btn"></asp:LinkButton>
                    &nbsp;|&nbsp;
                    <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" Text="Delete" CssClass="delete-btn"
                        OnClientClick="return confirm('Are you sure you want to delete this user?');"></asp:LinkButton>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:LinkButton ID="lnkUpdate" runat="server" CommandName="Update" Text="Update" CssClass="update-btn"></asp:LinkButton>
                    &nbsp;|&nbsp;
                    <asp:LinkButton ID="lnkCancel" runat="server" CommandName="Cancel" Text="Cancel" CssClass="cancel-btn"></asp:LinkButton>
                </EditItemTemplate>
            </asp:TemplateField>

        </Columns>
    </asp:GridView>

</asp:Content>
