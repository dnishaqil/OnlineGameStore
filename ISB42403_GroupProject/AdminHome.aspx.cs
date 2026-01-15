using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace ISB42403_GroupProject
{
    public partial class AdminHome : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadSummary();
            }
        }

        private void LoadSummary()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["GameShopDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Total Users
                SqlCommand cmdUsers = new SqlCommand("SELECT COUNT(*) FROM Users", conn);
                lblTotalUsers.Text = cmdUsers.ExecuteScalar().ToString();

                // Total Admins
                SqlCommand cmdAdmins = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Role='admin'", conn);
                lblTotalAdmins.Text = cmdAdmins.ExecuteScalar().ToString();

                // Total Products
                SqlCommand cmdProducts = new SqlCommand("SELECT COUNT(*) FROM Products", conn);
                lblTotalProducts.Text = cmdProducts.ExecuteScalar().ToString();
            }
        }
    }
}