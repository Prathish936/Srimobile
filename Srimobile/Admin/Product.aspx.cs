using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Srimobile.Admin
{
    public partial class Product : System.Web.UI.Page
    {
      
        protected void Page_Load(object sender, EventArgs e)
        {
            
        
                if (!IsPostBack)
                {
                    LoadData();

                    if (Session["toast"] != null)
                    {
                        ScriptManager.RegisterStartupScript(
                            this, GetType(),
                            "t", "showToast('" + Session["toast"].ToString().Replace("'", "") + "');", true);

                        Session["toast"] = null;
                    }
                }
            }

            // -------------------------
            // Load product list
            // -------------------------
            void LoadData()
            {
                try
                {
                    ProductDAL dal = new ProductDAL();
                    gv.DataSource = dal.GetAllProducts();
                    gv.DataBind();
                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(
                        this, GetType(),
                        "t", "showToast('Error : " + ex.Message.Replace("'", "") + "');", true);
                }
            }

            // -------------------------
            // Edit / Delete
            // -------------------------
            protected void gv_RowCommand(object sender, GridViewCommandEventArgs e)
            {
                // EDIT
                if (e.CommandName == "editrow")
                {
                    Response.Redirect("AddProduct.aspx?id=" + e.CommandArgument);
                }

                // DELETE
                if (e.CommandName == "delrow")
                {
                    try
                    {
                        ProductDAL dal = new ProductDAL();
                        string msg;

                        bool result = dal.DeleteProduct(
                            Convert.ToInt32(e.CommandArgument),
                            out msg
                        );

                        Session["toast"] = msg;

                        LoadData();
                    }
                    catch (Exception ex)
                    {
                        ScriptManager.RegisterStartupScript(
                            this, GetType(),
                            "t", "showToast('Error : " + ex.Message.Replace("'", "") + "');", true);
                    }
                }
            }

            // -------------------------
            // Add new product button
            // -------------------------
            protected void btnAddProduct_Click(object sender, EventArgs e)
            {
                Response.Redirect("~/Admin/AddProduct.aspx");
            }
        }
    }
