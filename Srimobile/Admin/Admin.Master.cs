using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Srimobile.Admin
{
    public partial class Admin : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnDashboard_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Admin/Dashboard.aspx");
        }

        protected void btnProducts_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Admin/Product.aspx");
        }

        protected void btnOrders_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Admin/Order.aspx");
        }

        protected void btnPurchase_Click(object sender, EventArgs e)
        {
         Response.Redirect("~/Admin/Purchase.aspx");
        }

        protected void btnuserhome_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/User/Home.aspx");
        }

        protected void btnVendor_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Admin/Vendor.aspx");
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Login.aspx");
        }
    }
}