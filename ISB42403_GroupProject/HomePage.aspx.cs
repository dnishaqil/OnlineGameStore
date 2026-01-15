using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;

namespace ISB42403_GroupProject
{
    public partial class HomePage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // You can load initial data here if needed
            }
        }

        private void BindSlideshow()
        {
            string query = "SELECT ProductID, Name, Price, Image FROM Products WHERE Category = 'Featured'";
            DataTable dt = GetData(query);
            rptSlideshow.DataSource = dt;
            rptSlideshow.DataBind();
        }

        private void BindGameGrid()
        {
            string query = "SELECT ProductID, Name, Price, Image FROM Products WHERE Category = 'Games'";
            DataTable dt = GetData(query);
            rptGameGrid.DataSource = dt;
            rptGameGrid.DataBind();
        }

        private DataTable GetData(string query)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["GameShopDB"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        // NEW: Redirect to Game Details Page
        protected void btnDetails_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string productID = btn.CommandArgument;
            Response.Redirect("GameDetails.aspx?ProductID=" + productID);
        }
    }
}
