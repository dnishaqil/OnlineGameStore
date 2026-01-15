using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace ISB42403_GroupProject
{
    public partial class AdminManageProducts : System.Web.UI.Page
    {
        string connectionString = ConfigurationManager.ConnectionStrings["GameShopDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindProducts();
            }
        }

        private void BindProducts()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Products";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                AdminProductRepeater.DataSource = dt;
                AdminProductRepeater.DataBind();
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int productId = Convert.ToInt32(btn.CommandArgument);
            RepeaterItem item = (RepeaterItem)btn.NamingContainer;

            string name = ((TextBox)item.FindControl("txtName")).Text;
            string price = ((TextBox)item.FindControl("txtPrice")).Text;
            string category = ((DropDownList)item.FindControl("ddlCategory")).SelectedValue;
            string subCategory = ((DropDownList)item.FindControl("ddlSubCategory")).SelectedValue;
            string description = ((TextBox)item.FindControl("txtDescription")).Text;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Products 
                                 SET Name=@Name, Price=@Price, Category=@Category, SubCategory=@SubCategory, Description=@Description 
                                 WHERE ProductID=@ProductID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@Category", category);
                cmd.Parameters.AddWithValue("@SubCategory", subCategory);
                cmd.Parameters.AddWithValue("@Description", description);
                cmd.Parameters.AddWithValue("@ProductID", productId);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            BindProducts();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int productId = Convert.ToInt32(btn.CommandArgument);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Products WHERE ProductID=@ProductID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@ProductID", productId);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            BindProducts();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            string name = txtAddName.Text.Trim();
            decimal price = 0;
            decimal.TryParse(txtAddPrice.Text, out price);
            string category = ddlAddCategory.SelectedValue;
            string subCategory = ddlAddSubCategory.SelectedValue;
            string description = txtAddDescription.Text.Trim();
            string imageUrl = "";

            // Handle file upload
            if (fuGameImage.HasFile)
            {
                string fileName = Path.GetFileName(fuGameImage.PostedFile.FileName);
                string savePath = Server.MapPath("~/Images/") + fileName;
                fuGameImage.SaveAs(savePath);
                imageUrl = "~/Images/" + fileName;
            }

            // Save to database
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["GameShopDB"].ConnectionString))
            {
                string sql = "INSERT INTO Products (Name, Price, Category, SubCategory, Description, Image) VALUES (@Name, @Price, @Category, @SubCategory, @Description, @Image)";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Category", category);
                    cmd.Parameters.AddWithValue("@SubCategory", subCategory);
                    cmd.Parameters.AddWithValue("@Description", description);
                    cmd.Parameters.AddWithValue("@Image", imageUrl);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
            }

            // Clear inputs and reload products
            txtAddName.Text = "";
            txtAddPrice.Text = "";
            ddlAddCategory.SelectedIndex = 0;
            ddlAddSubCategory.SelectedIndex = 0;
            txtAddDescription.Text = "";
            fuGameImage.Attributes.Clear();
            addImageDiv.InnerHtml = "➕";
            BindProducts(); // method to bind repeater again

        }
    }
}

