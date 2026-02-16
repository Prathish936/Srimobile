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
                    LoadLatestProducts();
                    LoadRecentProducts();
                }
            }

            private void LoadLatestProducts()
            {
                Srimobile.Admin.ProductDAL dal =
                    new Srimobile.Admin.ProductDAL();

                DataTable dt = dal.GetAllProducts();

                rptLatest.DataSource = dt;
                rptLatest.DataBind();
            }

            private void LoadRecentProducts()
            {
                if (Session["RecentProducts"] != null)
                {
                    List<int> ids =
                        (List<int>)Session["RecentProducts"];

                    Srimobile.Admin.ProductDAL dal =
                        new Srimobile.Admin.ProductDAL();

                    DataTable dt =
                        dal.GetProductsByIds(ids);

                    rptRecent.DataSource = dt;
                    rptRecent.DataBind();
                }
            }
        }
    }
