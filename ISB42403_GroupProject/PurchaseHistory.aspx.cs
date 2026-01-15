using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ISB42403_GroupProject
{
    public partial class PurchaseHistory : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadPurchaseHistory();
        }

        private void LoadPurchaseHistory()
        {
            string username = Session["Username"]?.ToString();
            string connString = ConfigurationManager.ConnectionStrings["GameShopDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = @"SELECT ProductID, ProductName, PurchaseDate
                                 FROM PurchaseHistory
                                 WHERE Username=@Username
                                 ORDER BY PurchaseDate DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@Username", username);

                DataTable dt = new DataTable();
                da.Fill(dt);

                gvPurchaseHistory.DataSource = dt;
                gvPurchaseHistory.DataBind();
            }
        }

        protected void gvPurchaseHistory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.StartsWith("RateGame"))
            {
                string[] info = e.CommandArgument.ToString().Split('|');
                int productId = Convert.ToInt32(info[0]);
                string productName = info[1];

                Session["LastPurchasedProductID"] = productId;
                Session["LastPurchasedGameName"] = productName;

                lblGameName.Text = productName;

                // Run JS to open popup
                ScriptManager.RegisterStartupScript(this, GetType(),
                    "OpenModal", "openRatePopup();", true);
            }
        }

        protected void btnSubmitRating_Click(object sender, EventArgs e)
        {
            string username = Session["Username"]?.ToString();
            int productId = Convert.ToInt32(Session["LastPurchasedProductID"]);
            int rating = Convert.ToInt32(ddlRating.SelectedValue);
            string feedback = txtFeedback.Text.Trim();

            string connString = ConfigurationManager.ConnectionStrings["GameShopDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                string insert = @"INSERT INTO GameRatings
                                  (ProductID, Username, Rating, Feedback, RatingDate)
                                  VALUES (@ProductID, @Username, @Rating, @Feedback, GETDATE())";

                SqlCommand cmd = new SqlCommand(insert, conn);
                cmd.Parameters.AddWithValue("@ProductID", productId);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Rating", rating);
                cmd.Parameters.AddWithValue("@Feedback", feedback);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            lblMessage.Text = "Thank you! Your rating has been submitted.";

            ScriptManager.RegisterStartupScript(this, GetType(),
                "ShowAgain", "openRatePopup();", true);
        }
    }
}
