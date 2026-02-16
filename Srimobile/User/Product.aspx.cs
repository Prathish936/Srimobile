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
        private readonly Srimobile.Admin.ProductDAL dal = new Srimobile.Admin.ProductDAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadProducts();
            }
        }

        private void LoadProducts()
        {
            DataTable dt = dal.GetAllProducts();
            DataView dv = dt.DefaultView;

            string filter = string.Empty;

            // SEARCH
            string search = Request.QueryString["search"];
            if (!string.IsNullOrEmpty(search))
            {
                string keyword = search.Replace("'", "''");
                filter = "ProductName LIKE '%" + keyword + "%'";
            }

            // CATEGORY
            string catQuery = Request.QueryString["cat"];
            if (!string.IsNullOrEmpty(catQuery))
            {
                string cat = catQuery.Replace("'", "''");

                if (filter != string.Empty)
                    filter += " AND ";

                filter += "Category = '" + cat + "'";
            }

            if (filter != string.Empty)
                dv.RowFilter = filter;

            if (rpProducts != null)
            {
                rpProducts.DataSource = dv;
                rpProducts.DataBind();
            }
        }

        protected void rpProducts_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e == null) return;

            if (string.Equals(e.CommandName, "AddToCart", StringComparison.OrdinalIgnoreCase))
            {
                var arg = Convert.ToString(e.CommandArgument);
                if (int.TryParse(arg, out int pid))
                {
                    AddToCart(pid);
                }
            }
        }

        void AddToCart(int productId)
        {
            // Prefer dictionary: productId -> quantity
            Dictionary<int,int> dict = null;

            var sessionCart = Session["Cart"];
            if (sessionCart is Dictionary<int,int> existingDict)
            {
                dict = existingDict;
            }
            else if (sessionCart is List<int> oldList)
            {
                // migrate old list (each item quantity = 1)
                dict = oldList.GroupBy(id => id)
                              .ToDictionary(g => g.Key, g => g.Count());
            }
            else
            {
                dict = new Dictionary<int,int>();
            }

            if (dict.ContainsKey(productId))
                dict[productId]++;
            else
                dict[productId] = 1;

            Session["Cart"] = dict;
            Response.Redirect(Request.RawUrl);
        }
    }
}
