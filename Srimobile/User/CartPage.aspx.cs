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
        protected void Page_Load(object sender, EventArgs e)
        {
          
                if (!IsPostBack)
                {
                    BindCart();
                }
            }

            // ------------------------------------
            // Bind cart to repeater
            // ------------------------------------
            private void BindCart()
            {
                if (Session["Cart"] == null)
                {
                    rptCart.DataSource = null;
                    rptCart.DataBind();
                    lblGrandTotal.Text = "0";
                    return;
                }

                DataTable cart = (DataTable)Session["Cart"];

                rptCart.DataSource = cart;
                rptCart.DataBind();

                decimal grandTotal = 0;

                foreach (DataRow row in cart.Rows)
                {
                    grandTotal += Convert.ToDecimal(row["RowTotal"]);
                }

                lblGrandTotal.Text = grandTotal.ToString("0.00");
            }

            // ------------------------------------
            // Repeater commands (+ , - , remove)
            // ------------------------------------
            protected void rptCart_ItemCommand(object source, RepeaterCommandEventArgs e)
            {
                if (Session["Cart"] == null)
                    return;

                DataTable cart = (DataTable)Session["Cart"];

                int productId = Convert.ToInt32(e.CommandArgument);

                DataRow row = cart.AsEnumerable()
                                  .FirstOrDefault(r => Convert.ToInt32(r["ProductID"]) == productId);

                if (row == null)
                    return;

                if (e.CommandName == "plus")
                {
                    int qty = Convert.ToInt32(row["Qty"]);
                    qty++;

                    row["Qty"] = qty;
                    row["RowTotal"] = qty * Convert.ToDecimal(row["Price"]);
                }
                else if (e.CommandName == "minus")
                {
                    int qty = Convert.ToInt32(row["Qty"]);

                    if (qty > 1)
                    {
                        qty--;
                        row["Qty"] = qty;
                        row["RowTotal"] = qty * Convert.ToDecimal(row["Price"]);
                    }
                }
                else if (e.CommandName == "remove")
                {
                    cart.Rows.Remove(row);
                }

                Session["Cart"] = cart;
                BindCart();
            }
        }
    }

