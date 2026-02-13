using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Srimobile.User
{
    public partial class Home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
                if (!IsPostBack)
                {
                    LoadRecentlyViewed();
                }
            }

            private void LoadRecentlyViewed()
            {
                if (Session["RecentProducts"] == null)
                    return;

                List<int> ids = Session["RecentProducts"] as List<int>;

                if (ids == null || ids.Count == 0)
                    return;

                Srimobile.Admin.ProductDAL dal =
                    new Srimobile.Admin.ProductDAL();

                DataTable dt = dal.GetProductsByIds(ids);

                rptRecent.DataSource = dt;
                rptRecent.DataBind();
            }
        // ✅ Add to cart button handler
        protected void rptRecent_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "AddToCart")
            {
                int productId = Convert.ToInt32(e.CommandArgument);

                // temporary action
                Response.Redirect("ProductDetails.aspx?id=" + productId);
            }
        }
    }
    }
