using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Srimobile.Admin
{
    public partial class AddProduct : System.Web.UI.Page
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

            // ----------------------------
            // SAVE / UPDATE
            // ----------------------------
            protected void btnSave_Click(object sender, EventArgs e)
            {
                try
                {
                    string i1 = SaveImage(fuMain, ViewState["i1"] as string);
                    string i2 = SaveImage(fuImg1, ViewState["i2"] as string);
                    string i3 = SaveImage(fuImg2, ViewState["i3"] as string);
                    string i4 = SaveImage(fuImg3, ViewState["i4"] as string);
                    string i5 = SaveImage(fuImg4, ViewState["i5"] as string);

                    int pid = 0;

                    if (Request.QueryString["id"] != null)
                        pid = Convert.ToInt32(Request.QueryString["id"]);

                    ProductDAL dal = new ProductDAL();
                    string msg;

                    bool result = dal.SaveProduct(
                        pid,
                        txtProductName.Text.Trim(),
                        txtBrand.Text.Trim(),
                        ddlCategory.SelectedValue,
                        Convert.ToDecimal(txtPrice.Text.Trim()),
                        Convert.ToInt32(txtQty.Text.Trim()),
                        txtDesc.Text.Trim(),
                        txtSpec.Text.Trim(),
                        i1, i2, i3, i4, i5,
                        out msg
                    );

                    if (result)
                    {
                        Session["toast"] = msg;

                        // ✅ Redirect to Admin product list
                        Response.Redirect("~/Admin/Product.aspx");
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(
                            this, GetType(),
                            "t", "showToast('" + msg.Replace("'", "") + "');", true);
                    }
                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(
                        this, GetType(),
                        "t", "showToast('Error : " + ex.Message.Replace("'", "") + "');", true);
                }
            }

            // ----------------------------
            // IMAGE SAVE
            // ----------------------------
            private string SaveImage(FileUpload fu, string oldImg)
            {
                if (fu != null && fu.HasFile)
                {
                    string name = Guid.NewGuid().ToString() +
                                  System.IO.Path.GetExtension(fu.FileName);

                    fu.SaveAs(Server.MapPath("~/ProductImages/" + name));
                    return name;
                }

                return oldImg;
            }

            // ----------------------------
            // LOAD PRODUCT (EDIT)
            // ----------------------------
            private void LoadProduct()
            {
                try
                {
                    ProductDAL dal = new ProductDAL();

                    DataTable dt = dal.GetProductById(
                        Convert.ToInt32(Request.QueryString["id"]));

                    if (dt.Rows.Count > 0)
                    {
                        DataRow dr = dt.Rows[0];

                        txtProductName.Text = dr["ProductName"].ToString();
                        txtBrand.Text = dr["Brand"].ToString();
                        ddlCategory.SelectedValue = dr["Category"].ToString();
                        txtPrice.Text = dr["Price"].ToString();
                        txtQty.Text = dr["Quantity"].ToString();
                        txtDesc.Text = dr["Description"].ToString();
                        txtSpec.Text = dr["Specifications"].ToString();

                        ViewState["i1"] = dr["Image1"].ToString();
                        ViewState["i2"] = dr["Image2"].ToString();
                        ViewState["i3"] = dr["Image3"].ToString();
                        ViewState["i4"] = dr["Image4"].ToString();
                        ViewState["i5"] = dr["Image5"].ToString();

                    // Image preview show pannum
                    if (!string.IsNullOrEmpty(dr["Image1"].ToString()))
                    {
                        imgPreview1.ImageUrl = "~/ProductImages/" + dr["Image1"].ToString();
                        imgPreview1.Visible = true;
                    }

                    if (!string.IsNullOrEmpty(dr["Image2"].ToString()))
                    {
                        imgPreview2.ImageUrl = "~/ProductImages/" + dr["Image2"].ToString();
                        imgPreview2.Visible = true;
                    }

                    if (!string.IsNullOrEmpty(dr["Image3"].ToString()))
                    {
                        imgPreview3.ImageUrl = "~/ProductImages/" + dr["Image3"].ToString();
                        imgPreview3.Visible = true;
                    }

                    if (!string.IsNullOrEmpty(dr["Image4"].ToString()))
                    {
                        imgPreview4.ImageUrl = "~/ProductImages/" + dr["Image4"].ToString();
                        imgPreview4.Visible = true;
                    }

                    if (!string.IsNullOrEmpty(dr["Image5"].ToString()))
                    {
                        imgPreview5.ImageUrl = "~/ProductImages/" + dr["Image5"].ToString();
                        imgPreview5.Visible = true;
                    }


                }
            }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(
                        this, GetType(),
                        "t", "showToast('Error : " + ex.Message.Replace("'", "") + "');", true);
                }
            }
        }
    }
