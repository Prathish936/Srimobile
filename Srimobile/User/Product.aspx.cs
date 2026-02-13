using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Srimobile.User
{
    public partial class Product : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
            
                if (!IsPostBack)
                {
                    LoadProducts();
                }
            }

            void LoadProducts()
            {
                try
                {
                    Srimobile.Admin.ProductDAL dal =
                        new Srimobile.Admin.ProductDAL();

                    DataTable dt = dal.GetAllProducts();

                    rpProducts.DataSource = dt;
                    rpProducts.DataBind();
                }
                catch
                {
                }
            }

        // ✅ Add To Cart button handler (for this page repeater)
        protected void rpProducts_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "AddToCart")
            {
                int productId = Convert.ToInt32(e.CommandArgument);

                // temporary logic – same as other pages
                Response.Redirect("ProductDetails.aspx?id=" + productId);
            }
        }
    }
    }



        