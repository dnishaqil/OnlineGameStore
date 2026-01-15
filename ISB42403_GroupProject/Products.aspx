<%@ Page Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Products.aspx.cs" Inherits="ISB42403_GroupProject.Products" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link href="Styles/ProductStyle.css" rel="stylesheet" type="text/css" />
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="product-page-container">

        <aside class="sidebar">
            <h2 class="sidebar-title">Browse by Platform</h2>
            <ul class="category-list">
                <li class="category-title">
                    PlayStation
                    <span class="expand-btn" onclick="toggleSubcategories(this)">+</span>
                    <ul class="subcategory-list">
                        <li><a href="Products.aspx?category=PlayStation&subcategory=Adventure">Adventure</a></li>
                        <li><a href="Products.aspx?category=PlayStation&subcategory=Action">Action</a></li>
                        <li><a href="Products.aspx?category=PlayStation&subcategory=Sports">Sports</a></li>
                    </ul>
                </li>
                <li class="category-title">
                    Nintendo
                    <span class="expand-btn" onclick="toggleSubcategories(this)">+</span>
                    <ul class="subcategory-list">
                        <li><a href="Products.aspx?category=Nintendo&subcategory=Adventure">Adventure</a></li>
                        <li><a href="Products.aspx?category=Nintendo&subcategory=Action">Action</a></li>
                        <li><a href="Products.aspx?category=Nintendo&subcategory=Sports">Sports</a></li>
                    </ul>
                </li>
                <li class="category-title">
                    PC
                    <span class="expand-btn" onclick="toggleSubcategories(this)">+</span>
                    <ul class="subcategory-list">
                        <li><a href="Products.aspx?category=PC&subcategory=Adventure">Adventure</a></li>
                        <li><a href="Products.aspx?category=PC&subcategory=Action">Action</a></li>
                        <li><a href="Products.aspx?category=PC&subcategory=Sports">Sports</a></li>
                    </ul>
                </li>
            </ul>
        </aside>

        <section class="main-content">
            <div class="product-header">
                <h2>All Games</h2>
                <div class="search-box">
                    <asp:TextBox ID="txtSearch" runat="server" CssClass="search-input" placeholder="Search games..." />
                    <asp:Button ID="btnSearch" runat="server" CssClass="search-btn" Text="Search" OnClick="btnSearch_Click" />
                </div>
            </div>

            <div class="product-grid">
                <asp:Repeater ID="ProductRepeater" runat="server">
                    <ItemTemplate>
                        <div class="game-card">
                            <div class="game-image">
                                <img src='<%# Eval("Image") %>' alt='<%# Eval("Name") %>' />
                            </div>
                            <div class="game-info">
                                <h3><%# Eval("Name") %></h3>
                                <p class="price">RM<%# Eval("Price", "{0:0.00}") %></p>
                                <div class="button-group">
                                    <asp:Button ID="btnAddToCart" runat="server" Text="Add to Cart"
                                                CommandArgument='<%# Eval("ProductID") %>'
                                                OnClick="btnAddToCart_Click"
                                                CssClass="button" />

                                    <asp:Button ID="btnViewDetails" runat="server" Text="View Details"
                                                CommandArgument='<%# Eval("ProductID") %>'
                                                OnClick="btnViewDetails_Click"
                                                CssClass="button details-btn" />
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </section>
    </div>

    <script>
        function toggleSubcategories(button) {
            const parentLi = button.parentElement;
            parentLi.classList.toggle('expanded');
        }
    </script>
</asp:Content>
