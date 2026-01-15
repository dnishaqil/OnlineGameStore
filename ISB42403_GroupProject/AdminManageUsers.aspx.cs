using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ISB42403_GroupProject
{
    public partial class AdminManageUsers : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["GameShopDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindUsers();
            }
        }

        private void BindUsers()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT username, email, Role FROM Users";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                gvUsers.DataSource = dt;
                gvUsers.DataBind();
            }
        }

        // Set selected value of Role dropdown during edit
        protected void gvUsers_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && gvUsers.EditIndex == e.Row.RowIndex)
            {
                DropDownList ddlRole = (DropDownList)e.Row.FindControl("ddlRole");
                string role = DataBinder.Eval(e.Row.DataItem, "Role").ToString();
                string username = DataBinder.Eval(e.Row.DataItem, "username").ToString();

                if (ddlRole != null)
                {
                    ddlRole.SelectedValue = role;

                    // Disable dropdown if this is the currently logged-in admin
                    if (username == Session["UserName"].ToString())
                    {
                        ddlRole.Enabled = false;
                    }
                }
            }
        }

        protected void gvUsers_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvUsers.EditIndex = e.NewEditIndex;
            BindUsers();
        }

        protected void gvUsers_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvUsers.EditIndex = -1;
            BindUsers();
        }

        protected void gvUsers_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            string username = gvUsers.DataKeys[e.RowIndex].Value.ToString();
            GridViewRow row = gvUsers.Rows[e.RowIndex];
            string email = ((TextBox)row.Cells[1].Controls[0]).Text;

            DropDownList ddlRole = (DropDownList)row.FindControl("ddlRole");
            string role = ddlRole.SelectedValue;

            // Prevent admin from changing their own role
            if (username == Session["UserName"].ToString() && role != "admin")
            {
                // Show error message and cancel update
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('You cannot change your own role!');", true);
                return;
            }

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "UPDATE Users SET email=@Email, Role=@Role WHERE username=@Username";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Role", role);
                cmd.Parameters.AddWithValue("@Username", username);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            gvUsers.EditIndex = -1;
            BindUsers();
        }

        protected void gvUsers_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            string username = gvUsers.DataKeys[e.RowIndex].Value.ToString();

            // Prevent admin from deleting themselves
            if (username == Session["UserName"].ToString())
            {
                ClientScript.RegisterStartupScript(this.GetType(), "alert", "alert('You cannot delete your own account!');", true);
                return;
            }

            // Optional: delete confirmation
            bool confirmDelete = false;
            if (Page.Request.Form["__EVENTTARGET"] != null)
                confirmDelete = true; // already triggered by client-side confirmation

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Users WHERE username=@Username";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", username);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            BindUsers();
        }
    }
}
