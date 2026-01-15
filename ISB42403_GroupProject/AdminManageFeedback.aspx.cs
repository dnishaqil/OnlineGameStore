using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ISB42403_GroupProject
{
    public partial class AdminManageFeedback : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadFeedback();
            }
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadFeedback();
        }


        private void ApplySorting()
        {
            string sortColumn = ddlSortColumn.SelectedValue;

            // Only sort if a valid column is selected
            if (!string.IsNullOrEmpty(sortColumn))
            {
                DataTable dt = GetFeedbackData();
                if (dt != null && dt.Rows.Count > 0)
                {
                    string sortDirection = "ASC"; // default sort order

                    DataView dv = dt.DefaultView;
                    dv.Sort = sortColumn + " " + sortDirection;

                    gvFeedback.DataSource = dv;
                    gvFeedback.DataBind();
                }
            }
        }


        protected void ddlSort_Changed(object sender, EventArgs e)
        {
            ApplySorting();
        }


        private void LoadFeedback()
        {
            lblStatus.Text = "";
            lblError.Text = "";

            string connectionString = ConfigurationManager.ConnectionStrings["GameShopDB"].ConnectionString;

            string query = @"
                SELECT
                    gr.RatingID,
                    gr.ProductID,
                    p.Name AS ProductName,
                    gr.Username,
                    gr.Rating,
                    gr.Feedback,
                    gr.RatingDate
                FROM GameRatings gr
                INNER JOIN Products p ON gr.ProductID = p.ProductID
                ORDER BY gr.RatingDate DESC;";


            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }

                gvFeedback.DataSource = dt;
                gvFeedback.DataBind();

                if (dt.Rows.Count == 0)
                {
                    lblStatus.CssClass = "status-label";
                    lblStatus.Text = "No feedback found yet.";
                }
                else
                {
                    lblStatus.CssClass = "status-label success-message";
                    lblStatus.Text = "Total feedback records: " + dt.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Error loading feedback: " + ex.Message;
            }
        }

        private DataTable GetFeedbackData()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["GameShopDB"].ConnectionString;

            string query = @"
        SELECT
            gr.RatingID,
            gr.ProductID,
            p.Name AS ProductName,
            gr.Username,
            gr.Rating,
            gr.Feedback,
            gr.RatingDate
        FROM GameRatings gr
        INNER JOIN Products p ON gr.ProductID = p.ProductID;";

            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            catch
            {
                // optionally handle errors
            }

            return dt;
        }


        // put GridView into edit mode
        protected void gvFeedback_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvFeedback.EditIndex = e.NewEditIndex;
            LoadFeedback();
        }

        // cancel edit
        protected void gvFeedback_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvFeedback.EditIndex = -1;
            LoadFeedback();
        }

        // update row in DB
        protected void gvFeedback_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            lblError.Text = "";
            lblStatus.Text = "";

            int ratingId = Convert.ToInt32(gvFeedback.DataKeys[e.RowIndex].Value);

            // BoundField names must match DataField
            int productId = Convert.ToInt32(gvFeedback.DataKeys[e.RowIndex]["ProductID"]);
            string username = (e.NewValues["Username"] ?? "").ToString();
            int rating = Convert.ToInt32(e.NewValues["Rating"]);
            string feedback = (e.NewValues["Feedback"] ?? "").ToString();

            string connectionString = ConfigurationManager.ConnectionStrings["GameShopDB"].ConnectionString;
            string updateQuery = @"
                UPDATE GameRatings
                SET ProductID = @ProductID,
                    Username = @Username,
                    Rating   = @Rating,
                    Feedback = @Feedback
                WHERE RatingID = @RatingID;";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                {
                    cmd.Parameters.AddWithValue("@ProductID", productId);
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Rating", rating);
                    cmd.Parameters.AddWithValue("@Feedback", feedback);
                    cmd.Parameters.AddWithValue("@RatingID", ratingId);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                gvFeedback.EditIndex = -1;
                LoadFeedback();

                lblStatus.CssClass = "status-label success-message";
                lblStatus.Text = "Review updated successfully.";
            }
            catch (Exception ex)
            {
                lblError.Text = "Error updating review: " + ex.Message;
            }
        }

        // delete row from DB
        protected void gvFeedback_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            lblError.Text = "";
            lblStatus.Text = "";

            int ratingId = Convert.ToInt32(gvFeedback.DataKeys[e.RowIndex].Value);

            string connectionString = ConfigurationManager.ConnectionStrings["GameShopDB"].ConnectionString;
            string deleteQuery = "DELETE FROM GameRatings WHERE RatingID = @RatingID;";

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(deleteQuery, con))
                {
                    cmd.Parameters.AddWithValue("@RatingID", ratingId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadFeedback();

                lblStatus.CssClass = "status-label success-message";
                lblStatus.Text = "Review deleted successfully.";
            }
            catch (Exception ex)
            {
                lblError.Text = "Error deleting review: " + ex.Message;
            }
        }
        }
    }