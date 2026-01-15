<%@ Page Title="Home - Online Game Store" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="HomePage.aspx.cs" Inherits="ISB42403_GroupProject.HomePage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <!-- SqlDataSource for Slideshow -->
    <asp:SqlDataSource ID="SqlSlideshow" runat="server"
        ConnectionString="<%$ ConnectionStrings:GameShopDB %>"
        SelectCommand="SELECT TOP 6 * FROM Products ORDER BY NEWID()">
    </asp:SqlDataSource>

    <!-- SqlDataSource for Game Grid -->
    <asp:SqlDataSource ID="sqlGameGrid" runat="server"
        ConnectionString="<%$ ConnectionStrings:GameShopDB %>"
        SelectCommand="SELECT TOP 6 * FROM Products ORDER BY Price DESC">
    </asp:SqlDataSource>

    <!-- ======= HERO SLIDESHOW ======= -->
    <div class="slideshow-container">
        <asp:Repeater ID="rptSlideshow" runat="server" DataSourceID="SqlSlideshow">
            <ItemTemplate>
                <div class="slide fade">
                    <asp:Image ID="imgProduct" runat="server" ImageUrl='<%# Eval("Image") %>' AlternateText='<%# Eval("Name") %>' />
                    <div class="slide-overlay"></div>
                    <div class="slide-text">
                        <h2><%# Eval("Name") %></h2>
                        <p>RM<%# Eval("Price", "{0:0.00}") %></p>
                        <asp:Button ID="btnDetails" runat="server" CssClass="btn-details" Text="View Details" CommandArgument='<%# Eval("ProductID") %>' OnClick="btnDetails_Click" />
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>

        <!-- Navigation Buttons -->
        <a class="prev" onclick="moveSlide(-1)">&#10094;</a>
        <a class="next" onclick="moveSlide(1)">&#10095;</a>
    </div>

    <!-- ======= FEATURED GAMES ======= -->
    <section class="featured-games">
        <h2>🔥 Top 6 Games</h2>
        <div class="game-grid">
            <asp:Repeater ID="rptGameGrid" runat="server" DataSourceID="sqlGameGrid">
                <ItemTemplate>
                    <div class="game-card">
                        <div class="game-image">
                            <asp:Image ID="imgProduct" runat="server" ImageUrl='<%# Eval("Image") %>' AlternateText='<%# Eval("Name") %>' />
                        </div>
                        <div class="game-info">
                            <h3><%# Eval("Name") %></h3>
                            <p class="price">RM<%# Eval("Price", "{0:0.00}") %></p>
                            <asp:Button ID="btnDetails" runat="server" CssClass="btn-details" Text="View Details" CommandArgument='<%# Eval("ProductID") %>' OnClick="btnDetails_Click" />
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </section>

    <script>
        // ====== Simple JavaScript Slideshow ======
        let slideIndex = 0;
        showSlides();

        function showSlides() {
            const slides = document.getElementsByClassName("slide");
            for (let i = 0; i < slides.length; i++) {
                slides[i].style.display = "none";
            }
            slideIndex++;
            if (slideIndex > slides.length) { slideIndex = 1; }
            slides[slideIndex - 1].style.display = "block";
            setTimeout(showSlides, 4000); // Change image every 4 seconds
        }

        function moveSlide(n) {
            slideIndex += n - 1;
            showSlides();
        }
    </script>
</asp:Content>
