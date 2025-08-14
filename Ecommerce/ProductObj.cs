using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Ecommerce
{
    public class ProductObj
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ShortDescription { get; set; }
        public string LongDescription { get; set; }
        public string AdditionalDescription { get; set; }
        public decimal Price { get; set; }
        public string Size { get; set; }
        public string Color { get; set; }


        public int Quantity { get; set; }
        public string CompanyName { get; set; }
        //public string Tags { get; set; }
        public int CategoryId { get; set; }
        public int SubCategoryId { get; set; }
        public bool IsCustomised { get; set; }
        public bool IsActive { get; set; }

        public DateTime CreatedDated { get; set; }

        public List<ProductImageObj> ProductImages { get; set; } = new List<ProductImageObj>();
        public int DefaultImagePosition { get; set; }
    }

    public class ProductImageObj
    {
        public int ImageId { get; set; }
        public string ImageUrl { get; set; }
        public int ProductId { get; set; }
        public bool DefaultImage { get; set; }
    }

    public class ProductDAL
    {
        SqlConnection conn;
        SqlCommand cmd;
        SqlDataReader sdr;
        SqlDataAdapter sda;
        DataTable dt;
        SqlTransaction transaction = null;

        public int AddUpdateProduct(ProductObj productBO)
        {
            int result = 0;
            int productId = 0;
            using(conn = new SqlConnection(Utils.getConnection()))
            {
                try
                {
                    var productImages = productBO.ProductImages;
                    #region inssert product
                    conn.Open();
                    transaction = conn.BeginTransaction();

                    cmd = new SqlCommand("Product_Crud", conn, transaction);
                    cmd.Parameters.AddWithValue("@Action", "INSERT");
                    cmd.Parameters.AddWithValue("@ProductName", productBO.ProductName);
                    cmd.Parameters.AddWithValue("@ShortDescription", productBO.ShortDescription);
                    cmd.Parameters.AddWithValue("@LongDescription", productBO.LongDescription);
                    cmd.Parameters.AddWithValue("@AdditionalDescription", productBO.AdditionalDescription);
                    cmd.Parameters.AddWithValue("@Price", productBO.Price);
                    cmd.Parameters.AddWithValue("@Quantity", productBO.Quantity);
                    cmd.Parameters.AddWithValue("@Size", productBO.Size);
                    cmd.Parameters.AddWithValue("@Color", productBO.Color);
                    cmd.Parameters.AddWithValue("@CompanyName", productBO.CompanyName);
                    cmd.Parameters.AddWithValue("@CategoryId", productBO.CategoryId);
                    cmd.Parameters.AddWithValue("@SubCategoryId", productBO.SubCategoryId);
                    cmd.Parameters.AddWithValue("@IsCustomized", productBO.IsCustomised);
                    cmd.Parameters.AddWithValue("@IsActive", productBO.IsActive);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.ExecuteNonQuery();

                    if (productId == 0)
                    {
                        cmd = new SqlCommand("Product_Crud", conn, transaction);
                        cmd.Parameters.AddWithValue("@Action", "RECENTPRODUCT");
                        cmd.CommandType = CommandType.StoredProcedure;
                        sdr = cmd.ExecuteReader();
                        while (sdr.Read())
                        {
                            productId = (int)sdr["ProductId"];
                        }
                        sdr.Close(); 
                    }
                    #endregion

                    #region product images
                    if (productId > 0)
                    {
                        foreach (var image in productImages)
                        {
                            cmd = new SqlCommand("Product_Crud", conn, transaction);
                            cmd.Parameters.AddWithValue("@Action", "INSERT_PROD_IMG");
                            cmd.Parameters.AddWithValue("@ImageUrl", image.ImageUrl);
                            cmd.Parameters.AddWithValue("@ProductId", productId);
                            cmd.Parameters.AddWithValue("@DefaultImage", image.DefaultImage);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.ExecuteNonQuery();
                            result = 1;
                        }
                    }
                    #endregion

                    transaction.Commit();

                }
                catch(Exception ex)
                {
                    try
                    {
                        transaction.Rollback();
                        result = 0;
                    }
                    catch (Exception e) 
                    {
                        throw;
                    }
                    
                }
            }
            return result;
        }
    }
}
        
