using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Srimobile.Admin;


namespace Srimobile.Admin
{
   
        public partial class Product : System.Web.UI.Page
        {
            ProductDAL dal = new ProductDAL();

            protected void Page_Load(object sender, EventArgs e)
            {
                if (!IsPostBack)
                {
                    LoadProducts();

                    if (Session["toast"] != null)
                    {
                        ScriptManager.RegisterStartupScript(
                            this, GetType(),
                            "t",
                            "showToast('" + Session["toast"].ToString().Replace("'", "") + "');",
                            true);

                        Session["toast"] = null;
                    }
                }
            }

            private void LoadProducts()
            {
                DataTable dt = dal.GetAllProducts();
                gvProducts.DataSource = dt;
                gvProducts.DataBind();
            }

            protected void btnAddProduct_Click(object sender, EventArgs e)
            {
                Response.Redirect("AddProduct.aspx");
            }

            protected void gvProducts_RowCommand(object sender, GridViewCommandEventArgs e)
            {
                if (e.CommandName == "EditRow")
                {
                    Response.Redirect("AddProduct.aspx?id=" + e.CommandArgument);
                }

                if (e.CommandName == "DeleteRow")
                {
                    string msg;
                    dal.DeleteProduct(Convert.ToInt32(e.CommandArgument), out msg);

                    Session["toast"] = msg;
                    LoadProducts();
                }
            }

            protected void txtSearch_TextChanged(object sender, EventArgs e)
            {
                DataTable dt = dal.GetAllProducts();

                if (!string.IsNullOrEmpty(txtSearch.Text))
                {
                    DataView dv = dt.DefaultView;
                    dv.RowFilter = "ProductName LIKE '%" +
                                   txtSearch.Text.Replace("'", "''") + "%'";
                    gvProducts.DataSource = dv;
                }
                else
                {
                    gvProducts.DataSource = dt;
                }

                gvProducts.DataBind();
            }
        }
    }
