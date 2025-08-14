using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Ecommerce.Admin
{
    public partial class SubCategory : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session["breadCumbTitle"] = "Manage Category";
            Session["breadCumbPage"] = " Sub-Category";
            if (!IsPostBack)
            {
                getCategories();
                getSubCategories();
            }
            lblMsg.Visible = false;
        }

        void getCategories()
        {
            using (SqlConnection conn = new SqlConnection(Utils.getConnection()))
            using (SqlCommand cmd = new SqlCommand("Category_Crud", conn))
            {
                cmd.Parameters.AddWithValue("@Action", "GETALL");
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                ddlCategory.DataSource = dt;
                ddlCategory.DataTextField = "CategoryName";
                ddlCategory.DataValueField = "CategoryId";
                ddlCategory.DataBind();
            }
        }

        void getSubCategories()
        {
            using (SqlConnection conn = new SqlConnection(Utils.getConnection()))
            using (SqlCommand cmd = new SqlCommand("SubCategory_Crud", conn))
            {
                cmd.Parameters.AddWithValue("@Action", "GETALL");
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                rSubCategory.DataSource = dt;
                rSubCategory.DataBind();
            }
        }

        protected void btnAddOrUpdate_Click(object sender, EventArgs e)
        {
            int subCategoryId = Convert.ToInt32(hfSubCategoryId.Value);
            string action = subCategoryId == 0 ? "INSERT" : "UPDATE";

            using (SqlConnection conn = new SqlConnection(Utils.getConnection()))
            using (SqlCommand cmd = new SqlCommand("SubCategory_Crud", conn))
            {
                cmd.Parameters.AddWithValue("@Action", action);
                cmd.Parameters.AddWithValue("@SubCategoryId", subCategoryId);
                cmd.Parameters.AddWithValue("@SubCategoryName", txtSubCategoryName.Text.Trim());
                cmd.Parameters.AddWithValue("@CategoryId", Convert.ToInt32(ddlCategory.SelectedValue));
                cmd.Parameters.AddWithValue("@IsActive", cbIsActive.Checked);
                cmd.CommandType = CommandType.StoredProcedure;
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    lblMsg.Visible = true;
                    lblMsg.Text = $"Sub-Category {action.ToLower()}ed successfully!";
                    lblMsg.CssClass = "alert alert-success";
                    getSubCategories();
                    clear();
                }
                catch (Exception ex)
                {
                    lblMsg.Visible = true;
                    lblMsg.Text = "Error - " + ex.Message;
                    lblMsg.CssClass = "alert alert-danger";
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            clear();
        }

        void clear()
        {
            txtSubCategoryName.Text = string.Empty;
            cbIsActive.Checked = false;
            hfSubCategoryId.Value = "0";
            btnAddOrUpdate.Text = "Add";
            if (ddlCategory.Items.Count > 0) ddlCategory.SelectedIndex = 0;
        }

        protected void rSubCategory_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            lblMsg.Visible = false;
            if (e.CommandName == "edit")
            {
                using (SqlConnection conn = new SqlConnection(Utils.getConnection()))
                using (SqlCommand cmd = new SqlCommand("SubCategory_Crud", conn))
                {
                    cmd.Parameters.AddWithValue("@Action", "GETBYID");
                    cmd.Parameters.AddWithValue("@SubCategoryId", e.CommandArgument);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);

                    txtSubCategoryName.Text = dt.Rows[0]["SubCategoryName"].ToString();
                    cbIsActive.Checked = Convert.ToBoolean(dt.Rows[0]["IsActive"]);
                    ddlCategory.SelectedValue = dt.Rows[0]["CategoryId"].ToString();
                    hfSubCategoryId.Value = dt.Rows[0]["SubCategoryId"].ToString();
                    btnAddOrUpdate.Text = "Update";
                }
            }
            else if (e.CommandName == "delete")
            {
                using (SqlConnection conn = new SqlConnection(Utils.getConnection()))
                using (SqlCommand cmd = new SqlCommand("SubCategory_Crud", conn))
                {
                    cmd.Parameters.AddWithValue("@Action", "DELETE");
                    cmd.Parameters.AddWithValue("@SubCategoryId", e.CommandArgument);
                    cmd.CommandType = CommandType.StoredProcedure;
                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        lblMsg.Visible = true;
                        lblMsg.Text = "Sub-Category deleted successfully!";
                        lblMsg.CssClass = "alert alert-success";
                        getSubCategories();
                    }
                    catch (Exception ex)
                    {
                        lblMsg.Visible = true;
                        lblMsg.Text = "Error - " + ex.Message;
                        lblMsg.CssClass = "alert alert-danger";
                    }
                }
            }
        }
    }
}
