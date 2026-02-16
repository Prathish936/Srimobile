using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Srimobile.User
{
    public partial class UserLogin : System.Web.UI.Page
    {
       
            string conStr =
                ConfigurationManager.ConnectionStrings["con"].ConnectionString;

            protected void btnSendOTP_Click(object sender, EventArgs e)
            {
                string mobile = txtMobile.Text.Trim();

                if (mobile.Length != 10)
                    return;

                string otp = new Random().Next(100000, 999999).ToString();

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();

                    // Check user exists
                    SqlCommand cmdCheck = new SqlCommand(
                        "SELECT COUNT(*) FROM Users WHERE Mobile=@m", con);

                    cmdCheck.Parameters.AddWithValue("@m", mobile);

                    int exists = (int)cmdCheck.ExecuteScalar();

                    if (exists == 0)
                    {
                        SqlCommand cmdInsert = new SqlCommand(
                            "INSERT INTO Users(Mobile) VALUES(@m)", con);

                        cmdInsert.Parameters.AddWithValue("@m", mobile);
                        cmdInsert.ExecuteNonQuery();
                    }

                    SqlCommand cmdOTP = new SqlCommand(
                        "UPDATE Users SET OTP=@o, OTPExpiry=DATEADD(MINUTE,5,GETDATE()) WHERE Mobile=@m",
                        con);

                    cmdOTP.Parameters.AddWithValue("@o", otp);
                    cmdOTP.Parameters.AddWithValue("@m", mobile);

                    cmdOTP.ExecuteNonQuery();
                }

                pnlOTP.Visible = true;

                // ⚠️ For testing (production use SMS API)
                Response.Write("<script>alert('Your OTP: " + otp + "')</script>");
            }

            protected void btnVerify_Click(object sender, EventArgs e)
            {
                string mobile = txtMobile.Text.Trim();
                string otp = txtOTP.Text.Trim();

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "SELECT UserID FROM Users WHERE Mobile=@m AND OTP=@o AND OTPExpiry > GETDATE()",
                        con);

                    cmd.Parameters.AddWithValue("@m", mobile);
                    cmd.Parameters.AddWithValue("@o", otp);

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        Session["UserID"] = result.ToString();
                        Session["Mobile"] = mobile;

                        Response.Redirect("Home.aspx");
                    }
                    else
                    {
                        Response.Write("<script>alert('Invalid OTP')</script>");
                    }
                }
            }
        }
    }


 
