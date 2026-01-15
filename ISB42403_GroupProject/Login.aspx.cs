using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ISB42403_GroupProject
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string sql = @"SELECT * FROM Users WHERE UserName = @username";
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["GameShopDB"].ConnectionString);
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@username", txtUserName.Text);

            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                // Username found
                string storedPasswordHash = dt.Rows[0]["PasswordHash"].ToString();
                string role = dt.Rows[0]["Role"].ToString().ToLower(); // normalize
                bool enabled = Convert.ToBoolean(dt.Rows[0]["Enabled"]);
                string password = txtPassword.Text;

                PBKDF2Hash hash = new PBKDF2Hash(password, storedPasswordHash);
                bool check = hash.PasswordCheck;

                if (check && enabled)
                {
                    // Login success
                    Session["UserName"] = txtUserName.Text;
                    Session["Role"] = role;

                    if (role == "admin")
                        Response.Redirect("~/AdminHome.aspx");
                    else if (role == "user")
                        Response.Redirect("~/HomePage.aspx");
                    else
                        lblStatus.Text = "Invalid role in database.";
                }
                else
                {
                    lblStatus.Text = "Incorrect password or account disabled.";
                }
            }
            else
            {
                // Username not found
                lblStatus.Text = "Incorrect username.";
            }
        }
    }
}