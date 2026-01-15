<%@ Page Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AdminManageProducts.aspx.cs" Inherits="ISB42403_GroupProject.AdminManageProducts" MaintainScrollPositionOnPostback="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <link href="Styles/AdminManageProducts.css" rel="stylesheet" type="text/css" />
    <style>
        .game-card .button-group {
            justify-content: space-between;
        }

        .edit-btn { background: #f39c12; }
        .delete-btn { background: #e74c3c; }
        .update-btn { background: #2ecc71; }
        .cancel-btn { background: #95a5a6; }

        .button { font-size: 0.85rem; padding: 6px 10px; }
    </style>

    <h1 style="color:#66fcf1; margin-bottom:20px;">Manage Products</h1>

    <div class="admin-product-grid">
        <asp:Repeater ID="AdminProductRepeater" runat="server">
            <ItemTemplate>
                <div class="admin-game-card">
                    <div class="admin-game-image">
                         <img src='<%# ResolveUrl(Eval("Image").ToString()) %>' alt='<%# Eval("Name") %>' />
                    </div>
                    <div class="admin-game-info">
                        <p>
                            Name:
                            <asp:TextBox ID="txtName" runat="server" Text='<%# Eval("Name") %>' CssClass="edit-input" />
                        </p>
                        <p>
                            Price:
                            <asp:TextBox ID="txtPrice" runat="server" Text='<%# Eval("Price", "{0:0.00}") %>' CssClass="edit-input" />
                        </p>
                        <p>
                            Category:
                            <asp:DropDownList ID="ddlCategory" runat="server" CssClass="edit-input">
                                <asp:ListItem Value="PC">PC</asp:ListItem>
                                <asp:ListItem Value="PlayStation">PlayStation</asp:ListItem>
                                <asp:ListItem Value="Nintendo">Nintendo</asp:ListItem>
                            </asp:DropDownList>
                        </p>
                        <p>
                            SubCategory:
                            <asp:DropDownList ID="ddlSubCategory" runat="server" CssClass="edit-input">
                                <asp:ListItem Value="Action">Action</asp:ListItem>
                                <asp:ListItem Value="Adventure">Adventure</asp:ListItem>
                                <asp:ListItem Value="Sports">Sports</asp:ListItem>
                            </asp:DropDownList>
                        </p>
                        <p>
                            Description:
                            <asp:TextBox ID="txtDescription" runat="server" Text='<%# Eval("Description") %>' CssClass="edit-input" TextMode="MultiLine" Rows="2" />
                        </p>
                        <div class="admin-button-group">
                            <asp:Button ID="btnUpdate" runat="server" Text="Update" CommandArgument='<%# Eval("ProductID") %>' OnClick="btnUpdate_Click" CssClass="button update-btn" CausesValidation="false" /> 
                            <asp:Button ID="btnDelete" runat="server" Text="Delete" CommandArgument='<%# Eval("ProductID") %>' OnClick="btnDelete_Click" CssClass="button delete-btn" OnClientClick="return confirm('Are you sure you want to delete this product?');" CausesValidation="false" />
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
        <div class="admin-game-card add-game-card">
            <div id="addImageDiv" runat="server" class="admin-game-image add-image-card" onclick="triggerFileUpload()"> 
                <span id="plusSign">➕</span>
                <asp:FileUpload ID="fuGameImage" runat="server" style="display:none;" />
                <img id="previewImage" style="display:none" width:100%; height:200px; object-fit:cover; border-radius:12px;" />
            </div>
                <div class="admin-game-info">
                    <p>
                        Name:
                        <asp:TextBox ID="txtAddName" runat="server" CssClass="edit-input" />
                        <asp:RequiredFieldValidator ID="rfvName" runat="server"
                            ControlToValidate="txtAddName"
                            ErrorMessage="*Name is required"
                            ForeColor="Red"
                            Display="Dynamic" />
                    </p>
                    <p>
                        RM: 
                        <asp:TextBox ID="txtAddPrice" runat="server" CssClass="edit-input" />
                        <asp:RequiredFieldValidator ID="rfvPrice" runat="server"
                            ControlToValidate="txtAddPrice"
                            ErrorMessage="*Price is required"
                            ForeColor="Red"
                            Display="Dynamic" />
                         <asp:RegularExpressionValidator ID="revPrice" runat="server"
                            ControlToValidate="txtAddPrice"
                            ValidationExpression="^\d+(\.\d{1,2})?$"
                            ErrorMessage="*Enter a valid price (e.g., 99.99)"
                            ForeColor="Red"
                            Display="Dynamic" />
                    </p>
                     <p>
                     Category:
                     <asp:DropDownList ID="ddlAddCategory" runat="server" CssClass="edit-input">
                         <asp:ListItem Value="PC">PC</asp:ListItem>
                         <asp:ListItem Value="PlayStation">PlayStation</asp:ListItem>
                         <asp:ListItem Value="Nintendo">Nintendo</asp:ListItem>
                     </asp:DropDownList>
                 </p>
                 <p>
                     SubCategory:
                     <asp:DropDownList ID="ddlAddSubCategory" runat="server" CssClass="edit-input">
                         <asp:ListItem Value="Action">Action</asp:ListItem>
                         <asp:ListItem Value="Adventure">Adventure</asp:ListItem>
                         <asp:ListItem Value="Sports">Sports</asp:ListItem>
                     </asp:DropDownList>
                 </p>
                 <p>
                     Description:
                     <asp:TextBox ID="txtAddDescription" runat="server" CssClass="edit-input" TextMode="MultiLine" Rows="2" />
                 </p>
                 <div class="admin-button-group">
                     <asp:Button ID="btnAdd" runat="server" Text="Add" OnClick="btnAdd_Click" CssClass="button update-btn" OnClientClick="return confirm('Are you sure you want to add this game?');" />
                     <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click" CssClass="button delete-btn" OnClientClick="return confirm('Are you sure you want to delete this product?');" CausesValidation="false" /> 
                 </div>
        </div>      
        </div>
        </div>
    <script type="text/javascript">
        function triggerFileUpload() {
            var fileUpload = document.getElementById('<%= fuGameImage.ClientID %>');
            var preview = document.getElementById('previewImage');
            var plus = document.getElementById('plusSign');
            fileUpload.click();

            fileUpload.onchange = function () {
                if (fileUpload.files && fileUpload.files[0]) {
                    var reader = new FileReader();
                    reader.onload = function (e) {
                        preview.src = e.target.result;
                        preview.style.display = "block";
                        plus.style.display = "none";
                    }
                    reader.readAsDataURL(fileUpload.files[0]);
                }
            };
        }
    </script>
</asp:Content>