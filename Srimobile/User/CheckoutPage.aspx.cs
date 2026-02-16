using Srimobile.Admin;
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
    public partial class CheckoutPage : System.Web.UI.Page
    {

        ProductDAL dal = new ProductDAL();
        string conStr = ConfigurationManager.ConnectionStrings["con"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
          if (!IsPostBack)
                {
                    LoadSummary();
                }

            if (Session["UserID"] == null)
            {
                Response.Redirect("~Admin/UserLogin.aspx");
            }

        }

        private void LoadSummary()
            {
                if (Session["Cart"] == null)
                    return;

                Dictionary<int, int> cart =
                    (Dictionary<int, int>)Session["Cart"];

                DataTable dtAll = dal.GetAllProducts();
                DataTable dtSummary = dtAll.Clone();

                dtSummary.Columns.Add("Qty", typeof(int));
                dtSummary.Columns.Add("RowTotal", typeof(decimal));

                decimal grandTotal = 0;

                foreach (var item in cart)
                {
                    int pid = item.Key;
                    int qty = item.Value;

                    DataRow[] rows = dtAll.Select("ProductID=" + pid);

                    if (rows.Length > 0)
                    {
                        DataRow dr = dtSummary.NewRow();

                        dr["ProductID"] = rows[0]["ProductID"];
                        dr["ProductName"] = rows[0]["ProductName"];
                        dr["Price"] = rows[0]["Price"];
                        dr["Qty"] = qty;

                        decimal rowTotal =
                            Convert.ToDecimal(rows[0]["Price"]) * qty;

                        dr["RowTotal"] = rowTotal;

                        grandTotal += rowTotal;

                        dtSummary.Rows.Add(dr);
                    }
                }

                rptSummary.DataSource = dtSummary;
                rptSummary.DataBind();

                lblGrandTotal.Text = grandTotal.ToString("0.00");

                ViewState["GrandTotal"] = grandTotal;
            }

            protected void btnPlaceOrder_Click(object sender, EventArgs e)
            {
                if (Session["Cart"] == null)
                    return;

                Dictionary<int, int> cart =
                    (Dictionary<int, int>)Session["Cart"];

                decimal grandTotal =
                    Convert.ToDecimal(ViewState["GrandTotal"]);

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();

                    // Insert Order
                    SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Orders(UserID,TotalAmount,PaymentStatus) " +
                    "OUTPUT INSERTED.OrderID " +
                    "VALUES(@uid,@total,'Paid')", con);

                    cmd.Parameters.AddWithValue("@uid", 1); // temporary user
                    cmd.Parameters.AddWithValue("@total", grandTotal);

                    int orderId = (int)cmd.ExecuteScalar();

                    foreach (var item in cart)
                    {
                        // Insert order items
                        SqlCommand cmd2 = new SqlCommand(
                        "INSERT INTO OrderItems(OrderID,ProductID,Quantity,Price) " +
                        "VALUES(@oid,@pid,@qty," +
                        "(SELECT Price FROM Products WHERE ProductID=@pid))", con);

                        cmd2.Parameters.AddWithValue("@oid", orderId);
                        cmd2.Parameters.AddWithValue("@pid", item.Key);
                        cmd2.Parameters.AddWithValue("@qty", item.Value);

                        cmd2.ExecuteNonQuery();

                        // Reduce stock
                        SqlCommand cmd3 = new SqlCommand(
                        "UPDATE Products SET Quantity = Quantity - @qty " +
                        "WHERE ProductID=@pid", con);

                        cmd3.Parameters.AddWithValue("@qty", item.Value);
                        cmd3.Parameters.AddWithValue("@pid", item.Key);

                        cmd3.ExecuteNonQuery();
                    }
                }

                Session["Cart"] = null;

                Response.Redirect("OrderSuccess.aspx");
            }
        }
    }


    
