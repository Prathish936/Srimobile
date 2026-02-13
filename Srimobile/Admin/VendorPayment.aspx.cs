using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Srimobile.Admin
{
    public partial class VendorPayment : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["con"].ConnectionString);
        protected void Page_Load(object sender, EventArgs e)
        {
            

    
      
                if (!IsPostBack)
                {
                    BindInvoiceDropdown();
                    BindPaymentsGrid();
                    txtPaymentDate.Text = DateTime.Now.ToString("yyyy-MM-dd");

                    txtBalanceAmount.Text = "";   // 🔥 Load time la balance empty
                }
            }

            // ===============================
            // 1️⃣ Invoice Dropdown Bind
            // ===============================
            void BindInvoiceDropdown()
            {
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT DISTINCT InvoiceNo FROM Purchase_Master_Table WHERE InvoiceNo IS NOT NULL", con))
                {
                    con.Open();
                    ddlInvoice.DataSource = cmd.ExecuteReader();
                    ddlInvoice.DataTextField = "InvoiceNo";
                    ddlInvoice.DataValueField = "InvoiceNo";
                    ddlInvoice.DataBind();
                    con.Close();
                }

                ddlInvoice.Items.Insert(0, new ListItem("SELECT INVOICE", ""));
            }

            // ===============================
            // 2️⃣ Invoice Selected
            // ===============================
            protected void ddlInvoice_SelectedIndexChanged(object sender, EventArgs e)
            {
                if (ddlInvoice.SelectedValue == "") return;

                decimal originalBill = 0;
                decimal alreadyPaid = 0;

                // 🔹 1️⃣ Get Original Bill Amount
                using (SqlCommand cmd = new SqlCommand(
                    @"SELECT TOP 1
            BillAmount,
            NetMargin,
            VendorId,
            VendorName,
            MobileNo
          FROM Purchase_Master_Table
          WHERE InvoiceNo=@InvoiceNo
          AND VendorId IS NOT NULL", con))
                {
                    cmd.Parameters.AddWithValue("@InvoiceNo", ddlInvoice.SelectedValue);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        txtVendorCode.Text = dr["VendorId"].ToString();
                        txtVendorName.Text = dr["VendorName"].ToString();
                        txtMobile.Text = dr["MobileNo"].ToString();

                        decimal bill = dr["BillAmount"] != DBNull.Value ? Convert.ToDecimal(dr["BillAmount"]) : 0;
                        decimal margin = dr["NetMargin"] != DBNull.Value ? Convert.ToDecimal(dr["NetMargin"]) : 0;

                        originalBill = bill - margin;
                    }

                    con.Close();
                }

                // 🔹 2️⃣ Get Already Paid Amount
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT ISNULL(SUM(PaidAmount),0) FROM VendorPayment_Master_Table WHERE InvoiceNo=@InvoiceNo", con))
                {
                    cmd.Parameters.AddWithValue("@InvoiceNo", ddlInvoice.SelectedValue);

                    con.Open();
                    alreadyPaid = Convert.ToDecimal(cmd.ExecuteScalar());
                    con.Close();
                }

                // 🔹 3️⃣ Calculate Remaining
                decimal remaining = originalBill - alreadyPaid;

                if (remaining < 0)
                    remaining = 0;

                // 🔥 4️⃣ Bind Remaining To TotalAmount
                txtTotalAmount.Text = remaining.ToString("0.00");

                txtPaidAmount.Text = "";
                txtBalanceAmount.Text = "";
            }

            // ===============================
            // 3️⃣ Paid Amount Change
            // ===============================
            protected void txtPaidAmount_TextChanged(object sender, EventArgs e)
            {
                decimal total = 0;
                decimal paid = 0;

                decimal.TryParse(txtTotalAmount.Text, out total);
                decimal.TryParse(txtPaidAmount.Text, out paid);

                if (paid > total)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(),
                        "alert", "alert('Paid amount cannot exceed total amount!');", true);

                    txtPaidAmount.Text = "";
                    txtBalanceAmount.Text = "";
                    return;
                }

                decimal balance = total - paid;
                txtBalanceAmount.Text = balance.ToString("0.00");
            }

            // ===============================
            // 4️⃣ Save Payment
            // ===============================
            protected void btnSave_Click(object sender, EventArgs e)
            {
                try
                {
                    if (ddlInvoice.SelectedValue == "")
                    {
                        ShowToast("Please select invoice", "error");
                        return;
                    }

                    decimal total = Convert.ToDecimal(txtTotalAmount.Text);
                    decimal paid = Convert.ToDecimal(txtPaidAmount.Text);

                    if (paid > total)
                    {
                        ShowToast("Paid amount cannot exceed total amount!", "error");
                        return;
                    }

                    con.Open();

                    SqlCommand checkCmd = new SqlCommand(
                        "SELECT PaidAmount, BalanceAmount FROM VendorPayment_Master_Table WHERE InvoiceNo=@InvoiceNo", con);
                    checkCmd.Parameters.AddWithValue("@InvoiceNo", ddlInvoice.SelectedValue);

                    SqlDataReader dr = checkCmd.ExecuteReader();

                    if (dr.Read())
                    {
                        decimal existingPaid = Convert.ToDecimal(dr["PaidAmount"]);
                        decimal existingBalance = Convert.ToDecimal(dr["BalanceAmount"]);
                        dr.Close();

                        decimal newPaid = existingPaid + paid;
                        decimal newBalance = existingBalance - paid;

                        SqlCommand updateCmd = new SqlCommand(
                            @"UPDATE VendorPayment_Master_Table
                  SET PaidAmount=@PaidAmount,
                      BalanceAmount=@BalanceAmount,
                      PaymentDate=@PaymentDate,
                      PaymentMode=@PaymentMode,
                      Remarks=@Remarks
                  WHERE InvoiceNo=@InvoiceNo", con);

                        updateCmd.Parameters.AddWithValue("@PaidAmount", newPaid);
                        updateCmd.Parameters.AddWithValue("@BalanceAmount", newBalance);
                        updateCmd.Parameters.AddWithValue("@PaymentDate", Convert.ToDateTime(txtPaymentDate.Text));
                        updateCmd.Parameters.AddWithValue("@PaymentMode", ddlPaymentMode.SelectedValue);
                        updateCmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text.Trim());
                        updateCmd.Parameters.AddWithValue("@InvoiceNo", ddlInvoice.SelectedValue);

                        updateCmd.ExecuteNonQuery();

                        ShowToast("Payment Updated Successfully", "success");
                    }
                    else
                    {
                        dr.Close();

                        decimal balance = total - paid;

                        using (SqlCommand cmd = new SqlCommand("sp_SaveVendorPayment", con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue("@VendorId", txtVendorCode.Text.Trim());
                            cmd.Parameters.AddWithValue("@VendorName", txtVendorName.Text.Trim());
                            cmd.Parameters.AddWithValue("@InvoiceNo", ddlInvoice.SelectedValue);
                            cmd.Parameters.AddWithValue("@PaymentDate", Convert.ToDateTime(txtPaymentDate.Text));
                            cmd.Parameters.AddWithValue("@PaymentMode", ddlPaymentMode.SelectedValue);
                            cmd.Parameters.AddWithValue("@TotalAmount", total);
                            cmd.Parameters.AddWithValue("@PaidAmount", paid);
                            cmd.Parameters.AddWithValue("@BalanceAmount", balance);
                            cmd.Parameters.AddWithValue("@Remarks", txtRemarks.Text.Trim());

                            cmd.ExecuteNonQuery();
                        }

                        ShowToast("Payment Saved Successfully", "success");
                    }

                    con.Close();

                    BindPaymentsGrid();

                    txtPaidAmount.Text = "";
                    txtBalanceAmount.Text = "";
                }
                catch (Exception ex)
                {
                    if (con.State == ConnectionState.Open)
                        con.Close();

                    ShowToast("Error: " + ex.Message.Replace("'", ""), "error");
                }
            }
            protected void gvPayments_RowDataBound(object sender, GridViewRowEventArgs e)
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    decimal balance = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "BalanceAmount"));
                    Label lbl = (Label)e.Row.FindControl("lblStatus");

                    if (balance == 0)
                    {
                        lbl.Text = "Payment Complete";
                        lbl.CssClass = "badge bg-success";
                    }
                    else
                    {
                        lbl.Text = "Payment Pending";
                        lbl.CssClass = "badge bg-danger";
                    }
                }
            }
            private void ShowToast(string message, string type)
            {
                string bgColor = type == "success" ? "#28a745" : "#dc3545";

                string script = $@"
    <script>
        var toast = document.createElement('div');
        toast.innerHTML = '{message}';
        toast.style.position = 'fixed';
        toast.style.top = '20px';
        toast.style.right = '20px';
        toast.style.padding = '12px 20px';
        toast.style.background = '{bgColor}';
        toast.style.color = 'white';
        toast.style.borderRadius = '6px';
        toast.style.zIndex = '9999';
        toast.style.boxShadow = '0 4px 8px rgba(0,0,0,0.2)';
        document.body.appendChild(toast);
        setTimeout(function() {{
            toast.remove();
        }}, 3000);
    </script>";

                ScriptManager.RegisterStartupScript(this, GetType(), "toast", script, false);
            }

            // ===============================
            // 5️⃣ Grid Bind
            // ===============================
            void BindPaymentsGrid()
            {
                using (SqlDataAdapter da = new SqlDataAdapter(
                    @"SELECT 
                    VendorName,
                    InvoiceNo,
                    PaymentDate,
                    TotalAmount,
                    PaidAmount,
                    BalanceAmount
                  FROM VendorPayment_Master_Table
                  ORDER BY PaymentDate DESC", con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvPayments.DataSource = dt;
                    gvPayments.DataBind();
                }
            }
            protected void gvPayments_RowCommand(object sender, GridViewCommandEventArgs e)
            {
                try
                {
                    string invoiceNo = e.CommandArgument.ToString();

                    if (e.CommandName == "EditPay")
                    {
                        // 🔹 1️⃣ Get Payment Table Data
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT * FROM VendorPayment_Master_Table WHERE InvoiceNo=@InvoiceNo", con))
                        {
                            cmd.Parameters.AddWithValue("@InvoiceNo", invoiceNo);

                            con.Open();
                            SqlDataReader dr = cmd.ExecuteReader();

                            if (dr.Read())
                            {
                                ddlInvoice.SelectedValue = dr["InvoiceNo"].ToString();
                                txtVendorCode.Text = dr["VendorId"].ToString();
                                txtVendorName.Text = dr["VendorName"].ToString();
                                txtPaymentDate.Text = Convert.ToDateTime(dr["PaymentDate"]).ToString("yyyy-MM-dd");
                                ddlPaymentMode.SelectedValue = dr["PaymentMode"].ToString();
                                txtTotalAmount.Text = dr["TotalAmount"].ToString();
                                txtPaidAmount.Text = dr["PaidAmount"].ToString();
                                txtBalanceAmount.Text = dr["BalanceAmount"].ToString();
                                txtRemarks.Text = dr["Remarks"].ToString();
                            }

                            dr.Close();
                            con.Close();
                        }

                        // 🔹 2️⃣ Get Mobile From Purchase Table
                        using (SqlCommand cmd2 = new SqlCommand(
                            "SELECT TOP 1 MobileNo FROM Purchase_Master_Table WHERE InvoiceNo=@InvoiceNo", con))
                        {
                            cmd2.Parameters.AddWithValue("@InvoiceNo", invoiceNo);

                            con.Open();
                            object mobile = cmd2.ExecuteScalar();

                            if (mobile != null)
                                txtMobile.Text = mobile.ToString();

                            con.Close();
                        }

                        ShowToast("Record Loaded Successfully", "success");
                    }

                    if (e.CommandName == "DeletePay")
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "DELETE FROM VendorPayment_Master_Table WHERE InvoiceNo=@InvoiceNo", con))
                        {
                            cmd.Parameters.AddWithValue("@InvoiceNo", invoiceNo);

                            con.Open();
                            cmd.ExecuteNonQuery();
                            con.Close();
                        }

                        BindPaymentsGrid();
                        ShowToast("Payment Deleted Successfully", "success");
                    }
                }
                catch (Exception ex)
                {
                    if (con.State == ConnectionState.Open)
                        con.Close();

                    ShowToast("Error: " + ex.Message.Replace("'", ""), "error");
                }
            }

            protected void btnClear_Click(object sender, EventArgs e)
            {
                try
                {
                    ddlInvoice.SelectedIndex = 0;

                    txtVendorCode.Text = "";
                    txtVendorName.Text = "";
                    txtMobile.Text = "";

                    txtPaymentDate.Text = DateTime.Now.ToString("yyyy-MM-dd");

                    ddlPaymentMode.SelectedIndex = 0;

                    txtTotalAmount.Text = "";
                    txtPaidAmount.Text = "";
                    txtBalanceAmount.Text = "";
                    txtRemarks.Text = "";

                    ShowToast("Form Cleared Successfully", "success");
                }
                catch (Exception ex)
                {
                    ShowToast("Error: " + ex.Message.Replace("'", ""), "error");
                }
            }
        }
    }

    
