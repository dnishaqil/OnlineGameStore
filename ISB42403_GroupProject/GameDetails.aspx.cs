using System;
using System.Data.SqlClient;
using System.Configuration;

namespace ISB42403_GroupProject
{
    public partial class GameDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string productId = Request.QueryString["ProductID"];
                if (!string.IsNullOrEmpty(productId))
                {
                    LoadGameDetails(productId);
                    LoadGameRatings(productId);
                }
            }
        }

        private void LoadGameDetails(string productId)
        {
            string connString = ConfigurationManager.ConnectionStrings["GameShopDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "SELECT Name, Price, Image, Description FROM Products WHERE ProductID = @ProductID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductID", productId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    lblName.Text = reader["Name"].ToString();
                    lblPrice.Text = string.Format("{0:0.00}", reader["Price"]);
                    imgGame.ImageUrl = reader["Image"].ToString();
                    lblDescription.Text = reader["Description"].ToString();
                }
            }
        }

        private void LoadGameRatings(string productId)
        {
            string connString = ConfigurationManager.ConnectionStrings["GameShopDB"].ConnectionString;
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = @"
            SELECT Username, Rating, Feedback, RatingDate
            FROM GameRatings 
            WHERE ProductID = @ProductID
            ORDER BY RatingDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductID", productId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                RepeaterRatings.DataSource = reader;
                RepeaterRatings.DataBind();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("Products.aspx");
        }
    }
}
