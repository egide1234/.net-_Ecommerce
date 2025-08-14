using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

namespace Ecommerce.Admin
{
    public partial class Product : System.Web.UI.Page
    {
        SqlConnection conn;
        SqlCommand cmd;
        SqlDataAdapter sda;
        DataTable dt, dt1;
        string[] imagePath;
        ProductObj productObj;
        ProductDAL productDAL;
        List<ProductImageObj> productImages = new List<ProductImageObj>();
        protected void Page_Load(object sender, EventArgs e)
        {
            Session["breadCumbTitle"] = " Product";
            Session["breadCumbPage"] = " Product";
            if (!IsPostBack) 
            {
                getCategories();
            }
           
            lblMsg.Visible = false;
        }

        void getCategories()
        {
            conn = new SqlConnection(Utils.getConnection());
            cmd = new SqlCommand("Category_Crud", conn);
            cmd.Parameters.AddWithValue("@Action", "GETALL");
            cmd.CommandType = CommandType.StoredProcedure;
            sda = new SqlDataAdapter(cmd);
            dt = new DataTable();
            sda.Fill(dt);
            ddlCategory.DataSource = dt;
            ddlCategory.DataTextField = "CategoryName";
            ddlCategory.DataValueField = "CategoryId";
            ddlCategory.DataBind();
        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            getSubCategories(Convert.ToInt32(ddlCategory.SelectedValue));
        }

        void getSubCategories(int categoryId)
        {
            conn = new SqlConnection(Utils.getConnection());
            cmd = new SqlCommand("SubCategory_Crud", conn);
            cmd.Parameters.AddWithValue("@Action", "SUBCATEGORYBYID");
            cmd.Parameters.AddWithValue("@CategoryId", categoryId);

            cmd.CommandType = CommandType.StoredProcedure;
            sda = new SqlDataAdapter(cmd);
            dt1 = new DataTable();
            sda.Fill(dt1);
            ddlSubCategory.Items.Clear();
            ddlSubCategory.DataSource = dt1;
            ddlSubCategory.DataTextField = "SubCategoryName";
            ddlSubCategory.DataValueField = "SubCategoryId";
            ddlSubCategory.DataBind();
            ddlSubCategory.Items.Insert(0, "select SubCategory");
        }

        protected void btnAddOrUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                string selecteColor = string.Empty;
                string selecteSize = string.Empty;
                bool isValid = false;
                List<string> list = new List<string>();
                bool isImageSaved = false;
                if (fuFirstImage.HasFile && fuSecondImage.HasFile && fuThirdImage.HasFile && fuFourthImage.HasFile)
                {
                    list.Add(fuFirstImage.FileName);
                    list.Add(fuSecondImage.FileName);
                    list.Add(fuThirdImage.FileName);
                    list.Add(fuFourthImage.FileName);
                    string[] fu = list.ToArray();

                    #region validate images 
                    for (int i = 0; i <= fu.Length - 1; i++)
                    {
                        if (Utils.isValidExtension(fu[i])) // valdating image type
                        {
                            isValid = true;
                        }
                        else
                        {
                            isValid = false;
                            break;
                        }

                    }
                    #endregion
                    #region after image valiadation proceeding to add product
                    if (isValid)
                    {
                        imagePath = Utils.getImagePath(fu); 
                        for (int i = 0; i < imagePath.Length - 1; i++)
                        {
                            for (int j = i; j <= rblDefaultImage.Items.Count - 1;)
                            {
                                productImages.Add
                                    (
                                       new ProductImageObj()
                                       {
                                           ImageUrl = imagePath[i],
                                           DefaultImage = Convert.ToBoolean(rblDefaultImage.Items[j].Selected)// getting default image
                                       }
                                    );
                                break;
                            }
                            #region save all images
                            if (i == 0)
                            {
                                fuFirstImage.PostedFile.SaveAs(Server.MapPath("~/Images/Product/") + imagePath[i].Replace("~/Images/Product/", ""));
                                isImageSaved = true;
                            }
                            else if (i == 1)
                            {
                                fuSecondImage.PostedFile.SaveAs(Server.MapPath("~/Images/Product/") + imagePath[i].Replace("~/Images/Product/", ""));
                                isImageSaved = true;
                            }

                            else if (i == 2)
                            {
                                fuThirdImage.PostedFile.SaveAs(Server.MapPath("~/Images/Product/") + imagePath[i].Replace("~/Images/Product/", ""));
                                isImageSaved = true;
                            }

                            else if (i ==3 )
                            {
                                fuFourthImage.PostedFile.SaveAs(Server.MapPath("~/Images/Product/") + imagePath[i].Replace("~/Images/Product/", ""));
                                isImageSaved = true;
                            }
                            #endregion
                        }
                        if (isImageSaved)
                        {
                            #region saving new product
                            selecteColor = Utils.getItemWithCommaSeparator(lboxColor);
                            selecteSize = Utils.getItemWithCommaSeparator(lboxSize);
                            productDAL = new ProductDAL();
                            productObj = new ProductObj()
                            {
                                ProductId = 0,
                                ProductName = txtProductName.Text.Trim(),
                                ShortDescription = txtShortDescription.Text.Trim(),
                                LongDescription = txtLongDescription.Text.Trim(),
                                AdditionalDescription = txtAdditionalDecription.Text.Trim(),
                                Price = Convert.ToDecimal(txtPrice.Text.Trim()),
                                Quantity = Convert.ToInt32(txtQuantity.Text.Trim()),
                                Size = selecteSize,
                                Color = selecteColor,
                                CompanyName = txtCompanyName.Text.Trim(),
                                CategoryId = Convert.ToInt32(ddlCategory.SelectedValue),
                                SubCategoryId = Convert.ToInt32(ddlSubCategory.SelectedValue),
                                IsCustomised = cbIsCustomized.Checked,
                                IsActive = cbIsActive.Checked,
                                ProductImages = productImages
                            };
                            int r = productDAL.AddUpdateProduct(productObj);
                            if (r > 0)
                            {
                                DisplayMessage("Product saved successfull!", "success");
                            }
                            else
                            {
                                DisplayMessage("Product not saved !", "warning");
                            }
                            #endregion
                        }
                        else
                        {
                            DeleteFile(imagePath);
                            DisplayMessage("please select .jpg, .jpeg, .png files", "warning");
                        } 
                    }
                    else
                    {
                        DeleteFile(imagePath);
                    }
                    #endregion


                }
                else 
                {
                    DisplayMessage("please select all product images", "warning");
                }
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('"+ ex.Message + "');</script>");
            }
             
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
        }

        void DeleteFile(string[] filePath)
        {
            for (int i = 0; i <= filePath.Length-1; i++)
            {
                if(File.Exists(Server.MapPath("~/" + filePath[i])))
                {
                    File.Delete(Server.MapPath("~/" + filePath[i]));
                }
            }
        }

        void DisplayMessage(string message, string cssClass)
        {
            lblMsg.Visible = true;
            lblMsg.Text = message;
            lblMsg.CssClass ="alert alert" + cssClass;
        }

        private void Clear()
        {
            txtProductName.Text = string.Empty;
            txtShortDescription.Text = string.Empty;
            txtLongDescription.Text = string.Empty;
            txtAdditionalDecription.Text = string.Empty;
            txtPrice.Text = string.Empty;
            txtQuantity.Text = string.Empty;
            txtCompanyName.Text = string.Empty;
            lboxColor.ClearSelection();
            lboxSize.ClearSelection();
            ddlCategory.ClearSelection();
            ddlSubCategory.ClearSelection();
            rblDefaultImage.ClearSelection();
            cbIsActive.Checked = false;
            cbIsCustomized.Checked = false;
            hfDefImagPos.Value = "0";
           
        }
       
    }

}