using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace ISB42403_GroupProject
{
    public partial class Payment : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnContinue_Click(object sender, EventArgs e)
        {
            if (Session["Cart"] != null)
            {
                var cart = (List<Products.Product>)Session["Cart"];
                string username = Session["Username"]?.ToString();

                string connStr = ConfigurationManager.ConnectionStrings["GameShopDB"].ConnectionString;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    foreach (var item in cart)
                    {
                        string insert = "INSERT INTO PurchaseHistory (Username, ProductID, ProductName, Price) VALUES (@Username, @ProductID, @ProductName, @Price)";

                        SqlCommand cmd = new SqlCommand(insert, conn);
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@ProductID", item.ProductID);
                        cmd.Parameters.AddWithValue("@ProductName", item.Name);
                        cmd.Parameters.AddWithValue("@Price", item.Price);

                        cmd.ExecuteNonQuery();
                    }
                }

                Session["Cart"] = null;
            }

            Response.Redirect("PurchaseHistory.aspx");
        }
    }
}