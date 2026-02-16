using Srimobile.Admin;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Srimobile.User
{
    public partial class CartPage : System.Web.UI.Page
    {
        // Use a single DAL instance (avoid shadowing)
        ProductDAL dal = new ProductDAL();

        protected void Page_Load(object sender, EventArgs e)
        {
           
                if (!IsPostBack)
                {
                    LoadCart();
                }
      }
       
            private void LoadCart()
            {
                Dictionary<int, int> cart = GetCart();

                if (cart.Count == 0)
                {
                    rptCart.DataSource = null;
                    rptCart.DataBind();
                    lblGrandTotal.Text = "0.00";
                    return;
                }

                DataTable dtAll = dal.GetAllProducts();
                DataTable dtCart = dtAll.Clone();

                dtCart.Columns.Add("Qty", typeof(int));
                dtCart.Columns.Add("RowTotal", typeof(decimal));

                decimal grandTotal = 0;

                foreach (var item in cart)
                {
                    int productId = item.Key;
                    int qty = item.Value;

                    DataRow[] rows = dtAll.Select("ProductID=" + productId);

                    if (rows.Length > 0)
                    {
                        DataRow dr = dtCart.NewRow();

                        dr["ProductID"] = rows[0]["ProductID"];
                        dr["ProductName"] = rows[0]["ProductName"];
                        dr["Price"] = rows[0]["Price"];
                        dr["Image1"] = rows[0]["Image1"];

                        dr["Qty"] = qty;

                        decimal rowTotal =
                            Convert.ToDecimal(rows[0]["Price"]) * qty;

                        dr["RowTotal"] = rowTotal;

                        grandTotal += rowTotal;

                        dtCart.Rows.Add(dr);
                    }
                }

                rptCart.DataSource = dtCart;
                rptCart.DataBind();

                lblGrandTotal.Text = grandTotal.ToString("0.00");
            }

            protected void rptCart_ItemCommand(object source,
                RepeaterCommandEventArgs e)
            {
                Dictionary<int, int> cart = GetCart();

                int productId = Convert.ToInt32(e.CommandArgument);

                if (e.CommandName == "plus")
                {
                    cart[productId]++;
                }
                else if (e.CommandName == "minus")
                {
                    cart[productId]--;

                    if (cart[productId] <= 0)
                        cart.Remove(productId);
                }
                else if (e.CommandName == "remove")
                {
                    cart.Remove(productId);
                }

                Session["Cart"] = cart;

                LoadCart();
            }

            private Dictionary<int, int> GetCart()
            {
                if (Session["Cart"] == null)
                {
                    Session["Cart"] = new Dictionary<int, int>();
                }

                return (Dictionary<int, int>)Session["Cart"];
            }

       
        protected void btncheckout_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/User/CheckoutPage.aspx");
        }
    }

    }
