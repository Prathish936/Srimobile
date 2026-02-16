using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Srimobile.User
{
    public partial class ProductDetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           
                if (!IsPostBack)
                {
                    if (Request.QueryString["id"] != null)
                    {
                        LoadProduct();
                    }
                }
            }

            // -------------------------------
            // Load product details
            // -------------------------------
            void LoadProduct()
            {
                try
                {
                    int pid = Convert.ToInt32(Request.QueryString["id"]);

                    // ✅ add to recently viewed
                    AddToRecentlyViewed(pid);

                    Srimobile.Admin.ProductDAL dal =
                        new Srimobile.Admin.ProductDAL();

                    DataTable dt = dal.GetProductById(pid);

                    if (dt.Rows.Count > 0)
                    {
                        DataRow dr = dt.Rows[0];

                        // main labels
                        lblName.Text = dr["ProductName"].ToString();
                        lblBrand.Text = dr["Brand"].ToString();
                        lblPrice.Text = dr["Price"].ToString();
                        lblDesc.Text = dr["Description"].ToString();
                        lblSpec.Text = dr["Specifications"].ToString();

                        // highlight section
                        lblHBrand.Text = dr["Brand"].ToString();
                        lblHCategory.Text = dr["Category"].ToString();
                        lblHQty.Text = dr["Quantity"].ToString();

                        // detail table
                        lblDName.Text = dr["ProductName"].ToString();
                        lblDBrand.Text = dr["Brand"].ToString();
                        lblDCategory.Text = dr["Category"].ToString();
                        lblDPrice.Text = dr["Price"].ToString();
                        lblDQty.Text = dr["Quantity"].ToString();

                        // images
                        string img1 = dr["Image1"].ToString();
                        string img2 = dr["Image2"].ToString();
                        string img3 = dr["Image3"].ToString();
                        string img4 = dr["Image4"].ToString();
                        string img5 = dr["Image5"].ToString();

                        imgMain.ImageUrl = "../ProductImages/" + img1;

                        imgT1.ImageUrl = "../ProductImages/" + img1;
                        imgT2.ImageUrl = "../ProductImages/" + img2;
                        imgT3.ImageUrl = "../ProductImages/" + img3;
                        imgT4.ImageUrl = "../ProductImages/" + img4;
                        imgT5.ImageUrl = "../ProductImages/" + img5;
                    }
                }
                catch
                {
                }
            }

        // -------------------------------
        // ✅ Recently viewed method
        // -------------------------------
        private void AddToRecentlyViewed(int productId)
        {
            List<int> list;

            if (Session["RecentProducts"] == null)
                list = new List<int>();
            else
                list = (List<int>)Session["RecentProducts"];

            // Remove duplicate
            list.Remove(productId);

            // Add latest at top
            list.Insert(0, productId);

            // ✅ Keep only 4 products
            if (list.Count > 4)
                list = list.Take(4).ToList();

            Session["RecentProducts"] = list;
        }


        // -------------------------------
        // Thumbnail click
        // -------------------------------
        protected void Thumb_Click(object sender, EventArgs e)
            {
                ImageButton imgBtn = sender as ImageButton;

                if (imgBtn != null)
                {
                    imgMain.ImageUrl = imgBtn.ImageUrl;
                }
            }

            // -------------------------------
            // Close button
            // -------------------------------
            protected void btnClose_Click(object sender, EventArgs e)
            {
            Response.Redirect("~/User/Product.aspx");
        }

            // -------------------------------
            // Add to cart (placeholder)
            // -------------------------------
            protected void btnAddToCart_Click(object sender, EventArgs e)
            {
                int productId = Convert.ToInt32(Request.QueryString["id"]);

                Dictionary<int,int> cart;

                if (Session["Cart"] == null)
                    cart = new Dictionary<int,int>();
                else
                    cart = (Dictionary<int,int>)Session["Cart"];

                if (cart.ContainsKey(productId))
                    cart[productId]++; // increment quantity
                else
                    cart[productId] = 1; // add first unit

                Session["Cart"] = cart;
                Response.Redirect(Request.RawUrl); // Refresh page
      
        }

            // -------------------------------
            // Buy now (placeholder)
            // -------------------------------
            protected void btnBuyNow_Click(object sender, EventArgs e)
            {
            }
        }
    }
