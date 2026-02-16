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
    public partial class OrderHistory : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
                if (!IsPostBack)
                {
                    LoadOrders();
                }
            }

            private void LoadOrders()
            {
                using (SqlConnection con =
                    new SqlConnection(
                    ConfigurationManager.ConnectionStrings["con"].ConnectionString))
                {
                    con.Open();

                    SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Orders WHERE UserID = 1 ORDER BY OrderDate DESC", con);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    rptOrders.DataSource = dt;
                    rptOrders.DataBind();
                }
            }
        }
    }


    
