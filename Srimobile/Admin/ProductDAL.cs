using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Srimobile.Admin
{
    public class ProductDAL
   
        {
            private readonly string conStr =
                ConfigurationManager.ConnectionStrings["con"].ConnectionString;

            // =========================================
            // SAVE / UPDATE PRODUCT
            // =========================================
            public bool SaveProduct(
                int productId,
                string name,
                string brand,
                string category,
                decimal price,
                int quantity,
                string description,
                string specifications,
                string image1,
                string image2,
                string image3,
                string image4,
                string image5,
                out string message
            )
            {
                message = "";

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    try
                    {
                        SqlCommand cmd = new SqlCommand("sp_ProductSave", con);
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@ProductID", productId);
                        cmd.Parameters.AddWithValue("@ProductName", name);
                        cmd.Parameters.AddWithValue("@Brand", brand);
                        cmd.Parameters.AddWithValue("@Category", category);
                        cmd.Parameters.AddWithValue("@Price", price);
                        cmd.Parameters.AddWithValue("@Quantity", quantity);
                        cmd.Parameters.AddWithValue("@Description", description ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Specifications", specifications ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Image1", image1 ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Image2", image2 ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Image3", image3 ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Image4", image4 ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Image5", image5 ?? (object)DBNull.Value);

                        con.Open();
                        cmd.ExecuteNonQuery();

                        message = (productId == 0)
                            ? "Product added successfully"
                            : "Product updated successfully";

                        return true;
                    }
                    catch (Exception ex)
                    {
                        message = ex.Message;
                        return false;
                    }
                }
            }

            // =========================================
            // GET PRODUCT BY ID
            // =========================================
            public DataTable GetProductById(int productId)
            {
                DataTable dt = new DataTable();

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    try
                    {
                        SqlCommand cmd =
                            new SqlCommand("SELECT * FROM Products WHERE ProductID=@id", con);

                        cmd.Parameters.AddWithValue("@id", productId);

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }
                    catch
                    {
                    }
                }

                return dt;
            }

            // =========================================
            // GET ALL PRODUCTS
            // =========================================
            public DataTable GetAllProducts()
            {
                DataTable dt = new DataTable();

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    try
                    {
                        SqlDataAdapter da =
                            new SqlDataAdapter("SELECT * FROM Products ORDER BY ProductID DESC", con);

                        da.Fill(dt);
                    }
                    catch
                    {
                    }
                }

                return dt;
            }
        // =========================================
        // GET PRODUCTS BY IDS (Recently Viewed)
        // =========================================
        public DataTable GetProductsByIds(List<int> ids)
        {
            DataTable dt = new DataTable();

            if (ids == null || ids.Count == 0)
                return dt;

            string idList = string.Join(",", ids);

            string query = @"
        SELECT ProductID, ProductName, Price, Image1
        FROM Products
        WHERE ProductID IN (" + idList + @")
        ORDER BY ProductID DESC";

            using (SqlConnection con = new SqlConnection(conStr))
            using (SqlCommand cmd = new SqlCommand(query, con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }

            return dt;
        }


        // =========================================
        // DELETE PRODUCT
        // =========================================
        public bool DeleteProduct(int productId, out string message)
            {
                message = "";

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    try
                    {
                        SqlCommand cmd =
                            new SqlCommand("sp_ProductDelete", con);

                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@ProductID", productId);

                        con.Open();
                        cmd.ExecuteNonQuery();

                        message = "Product deleted successfully";
                        return true;
                    }
                    catch (Exception ex)
                    {
                        message = ex.Message;
                        return false;
                    }
                }
            }
        }
    }
