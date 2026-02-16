using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Srimobile.User
{
    public partial class User : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            UpdateCartBadge();
            if (!IsPostBack)
            {
                string page = System.IO.Path.GetFileName(Request.Path);

                if (page == "Home.aspx" || page == "Product.aspx")
                {
                    searchBoxArea.Visible = true;
                }
                else
                {
                    searchBoxArea.Visible = false;
                }
            }
        }
        // CART BADGE

        
            private void UpdateCartBadge()
            {
               
            if (Session["Cart"] != null)
            {
                var cart = (Dictionary<int, int>)Session["Cart"];
                int totalQty = cart.Values.Sum();

                lblCartCount.Text = totalQty.ToString();
                lblCartCount.Visible = totalQty > 0;
            }
            else
            {
                lblCartCount.Text = "0";
                lblCartCount.Visible = false;
            }
        }





        // SEARCH
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (!string.IsNullOrEmpty(keyword))
            {
                Response.Redirect("Product.aspx?search=" + keyword);
            }
        }

        // NAVIGATION BUTTONS
        protected void btn_Home_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/User/Home.aspx");
        }

        protected void btn_About_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/User/About.aspx");
        }

        protected void btn_Products_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/User/Product.aspx");
        }

        protected void btn_Contact_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/User/Contact.aspx");
        }
        // FOOTER LINKS

        protected void btnFooterHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/User/Home.aspx");
        }

        protected void btnFooterAbout_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/User/About.aspx");
        }

        protected void btnFooterProducts_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/User/Product.aspx");
        }

        protected void btnFooterContact_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/User/Contact.aspx");
        }

        //CATEGORY LINKS
        protected void lnkMobiles_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/User/Product.aspx?category=Mobiles");
        }

        protected void lnkHeadphones_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/User/Product.aspx?category=Headphones");
        }

        protected void lnkTV_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/User/Product.aspx?category=TV");
        }

        protected void lnkBattery_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/User/Product.aspx?category=Accessories");
        }

        protected void lnkScreen_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/User/Product.aspx?category=Accessories");
        }

        protected void lnkGlass_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/User/Product.aspx?category=Accessories");
        }

        protected void lnkPouch_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/User/Product.aspx?category=Accessories");
        }


        protected void lnkProfile_Click(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
                Response.Redirect("~/User/UserLogin.aspx");
            else
                Response.Redirect("~/User/UserProfile.aspx");
        }

    }
}