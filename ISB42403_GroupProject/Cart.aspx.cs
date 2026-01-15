using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ISB42403_GroupProject.Products;

namespace ISB42403_GroupProject
{
    public partial class Cart : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCart();
                GenerateTransactionId();
            }
        }

        protected void CartRepeater_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "UpdateQuantity")
            {
                var productId = e.CommandArgument.ToString();
                var txtQuantity = (TextBox)e.Item.FindControl("txtQuantity");

                if (int.TryParse(txtQuantity.Text, out int newQuantity) && newQuantity > 0)
                {
                    UpdateCart(productId, newQuantity);
                    LoadCart();
                }
            }
            else if (e.CommandName == "RemoveItem")
            {
                var productId = e.CommandArgument.ToString();
                UpdateCart(productId, 0); // Setting quantity to 0 removes the item
                LoadCart();  // Reload cart to refresh Repeater with updated list
            }

        }

        private void LoadCart()
        {
            if (Session["Cart"] != null)
            {
                List<Product> cart = (List<Product>)Session["Cart"];
                CartRepeater.DataSource = cart;
                CartRepeater.DataBind();

                lblTotal.Text = cart.Sum(p => p.Price * p.Quantity).ToString("F2");

                // Store cart items to the database
                foreach (var item in cart)
                {
                    decimal totalPrice = item.Price * item.Quantity;

                    // Ensure ProductID is an integer
                    int productId = Convert.ToInt32(item.ProductID);

                    ExecuteCartProcedure(lblCartId.Text, productId, item.Quantity, totalPrice);
                }
            }
            else
            {
                lblTotal.Text = "0.00";
            }
        }


        private void UpdateCart(string productId, int quantity)
        {
            if (Session["Cart"] != null)
            {
                var cart = (List<Product>)Session["Cart"];
                var item = cart.FirstOrDefault(p => p.ProductID == productId);

                if (item != null)
                {
                    decimal totalPrice = item.Price * quantity;

                    // Convert productId to integer before passing
                    int productIdInt = Convert.ToInt32(productId);
                    ExecuteCartProcedure(lblCartId.Text, productIdInt, quantity, totalPrice);

                    if (quantity > 0)
                    {
                        item.Quantity = quantity;
                    }
                    else
                    {
                        cart.Remove(item);  // Remove the item if quantity is 0
                    }

                    Session["Cart"] = cart;

                    // Rebind the Repeater after updating the cart
                    CartRepeater.DataSource = cart;
                    CartRepeater.DataBind();
                }
            }
        }




        private void ExecuteCartProcedure(string transactionId, int productId, int quantity, decimal totalPrice)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["GameShopDB"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand("spLoadCart", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@TransactionID", transactionId);
                cmd.Parameters.AddWithValue("@productId", productId);
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                cmd.Parameters.AddWithValue("@TotalPrice", totalPrice);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        void GenerateTransactionId()
        {
            string hexTicks = DateTime.Now.Ticks.ToString("X");
            lblCartId.Text = hexTicks.Substring(hexTicks.Length - 15, 9); // Generate Cart ID
            lblDateTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"); // Format Date and Time
        }

        protected void btnCheckout_Click(object sender, EventArgs e)
        {
            string transactionId = lblCartId.Text; // Use transactionId instead of userId to match your table structure

            string query = "DELETE FROM Transactions WHERE transactionId = @transactionId";

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["GameShopDB"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@transactionId", transactionId);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            Response.Redirect("Summary.aspx");
        }

        private int GetUserId()
        {
            string username = User.Identity.Name; // Gets logged-in user's username

            string query = "SELECT userId FROM Users WHERE Username = @username";

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["GameShopDB"].ConnectionString))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@username", username);
                con.Open();
                object result = cmd.ExecuteScalar();
                return (result != DBNull.Value) ? Convert.ToInt32(result) : -1; // Return -1 if user not found
            }
        }
    }
}