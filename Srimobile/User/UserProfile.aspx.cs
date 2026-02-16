using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace Srimobile.User
{
    public partial class UserProfile : System.Web.UI.Page
    {
       

           
            string conStr =
                ConfigurationManager.ConnectionStrings["con"].ConnectionString;

            protected void Page_Load(object sender, EventArgs e)
            {
                if (Session["UserID"] == null)
                    Response.Redirect("Login.aspx");

                if (!IsPostBack)
                    LoadProfile();
            }

            private void LoadProfile()
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "SELECT Name, Mobile FROM Users WHERE UserID=@id",
                        con);

                    cmd.Parameters.AddWithValue("@id", Session["UserID"]);

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        txtName.Text = dr["Name"].ToString();
                        txtMobile.Text = dr["Mobile"].ToString();
                    }
                }
            }

            protected void btnUpdate_Click(object sender, EventArgs e)
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Users SET Name=@n WHERE UserID=@id",
                        con);

                    cmd.Parameters.AddWithValue("@n", txtName.Text);
                    cmd.Parameters.AddWithValue("@id", Session["UserID"]);

                    cmd.ExecuteNonQuery();
                }

                Response.Write("<script>alert('Profile Updated')</script>");
            }
        }
    }



    
