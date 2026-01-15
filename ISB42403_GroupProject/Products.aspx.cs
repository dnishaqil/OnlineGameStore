using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Linq;
using System.Web.UI;

namespace ISB42403_GroupProject
{
    public partial class Products : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindProducts(); // Load products on initial page load
            }
        }

        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            // ===== Check if user is logged in =====
            // Update this to match the session variable your login page sets
            if (Session["User"] == null && Session["Username"] == null)
            {
                // Store the current URL so we can redirect back after login
                Session["ReturnUrl"] = Request.RawUrl;

                // Redirect to login page
                Response.Redirect("Login.aspx");
                return;
            }

            // ===== User is logged in, proceed with adding to cart =====
            var button = (System.Web.UI.WebControls.Button)sender;
            var productId = button.CommandArgument;
            var product = GetProductById(productId);

            if (product != null)
            {
                if (Session["Cart"] == null)
                    Session["Cart"] = new List<Product>();

                var cart = (List<Product>)Session["Cart"];
                var existingProduct = cart.FirstOrDefault(p => p.ProductID == product.ProductID);

                if (existingProduct != null)
                    existingProduct.Quantity += 1;
                else
                {
                    product.Quantity = 1;
                    cart.Add(product);
                }

                Session["Cart"] = cart;
                Response.Redirect("Cart.aspx");
            }
        }

        // ===== VIEW DETAILS =====
        protected void btnViewDetails_Click(object sender, EventArgs e)
        {
            var button = (System.Web.UI.WebControls.Button)sender;
            var productId = button.CommandArgument;
            Response.Redirect("GameDetails.aspx?ProductID=" + productId);
        }

        // ===== SEARCH FUNCTION =====
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindProducts(txtSearch.Text.Trim());
        }

        // ===== BIND PRODUCTS =====
        private void BindProducts(string keyword = "")
        {
            string category = Request.QueryString["category"];
            string subcategory = Request.QueryString["subcategory"];

            using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["GameShopDB"].ConnectionString))
            {
                conn.Open();

                string query = @"SELECT ProductID, Name, Category, SubCategory, Price, Image
                                 FROM Products
                                 WHERE (@Category IS NULL OR @Category = '' OR Category = @Category)
                                   AND (@SubCategory IS NULL OR @SubCategory = '' OR SubCategory = @SubCategory)";

                if (!string.IsNullOrEmpty(keyword))
                    query += " AND (Name LIKE @Keyword OR Category LIKE @Keyword OR SubCategory LIKE @Keyword)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Category", (object)category ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SubCategory", (object)subcategory ?? DBNull.Value);

                    if (!string.IsNullOrEmpty(keyword))
                        cmd.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    ProductRepeater.DataSource = dt;
                    ProductRepeater.DataBind();
                }
            }
        }

        // ===== GET PRODUCT BY ID =====
        private Product GetProductById(string productId)
        {
            using (var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["GameShopDB"].ConnectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT ProductID, Name, Price, Image FROM Products WHERE ProductID = @ProductID", connection);
                command.Parameters.AddWithValue("@ProductID", productId);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Product
                        {
                            ProductID = reader["ProductID"].ToString(),
                            Name = reader["Name"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"]),
                            Image = reader["Image"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        // ===== PRODUCT CLASS =====
        public class Product
        {
            public string ProductID { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
            public string Image { get; set; }
            public int Quantity { get; set; } = 1;
            public double TotalPrice => (double)(Price * Quantity);
        }
    }
}
