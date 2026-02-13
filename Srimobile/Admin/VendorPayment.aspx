<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="VendorPayment.aspx.cs" Inherits="Srimobile.Admin.VendorPayment" %>
<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
  

<link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css" rel="stylesheet" />

<div class="container-fluid">

<h4 class="fw-bold mb-3">
<i class="fa fa-indian-rupee-sign text-success me-1"></i>
Vendor Payment
</h4>

<div class="card">
<div class="card-body">

<div class="row g-3">

<!-- Invoice No -->
<div class="col-md-4">
<label class="form-label">Invoice No</label>
<asp:DropDownList ID="ddlInvoice" runat="server"
CssClass="form-select" OnSelectedIndexChanged="ddlInvoice_SelectedIndexChanged"
AutoPostBack="true" />
</div>

<!-- Vendor Name -->
<div class="col-md-4">
<label class="form-label">Vendor Name</label>
<asp:TextBox ID="txtVendorName" runat="server"
CssClass="form-control" ReadOnly="true"/>
</div>
<!-- Vendor Code -->
<div class="col-md-4">
<label class="form-label">Vendor ID</label>
<asp:TextBox ID="txtVendorCode" runat="server" CssClass="form-control"
 ReadOnly="true" />
</div>

<!-- Mobile -->
<div class="col-md-4">
<label class="form-label">Mobile</label>
<asp:TextBox ID="txtMobile" runat="server"
CssClass="form-control" ReadOnly="true" />
</div>

<!-- Payment Date -->
<div class="col-md-4">
<label class="form-label">Payment Date</label>
<asp:TextBox ID="txtPaymentDate" runat="server"
TextMode="Date" CssClass="form-control" />
</div>

<!-- Payment Mode -->
<div class="col-md-4">
<label class="form-label">Payment Mode</label>
<asp:DropDownList ID="ddlPaymentMode" runat="server" CssClass="form-select">
<asp:ListItem Value="">SELECT</asp:ListItem>
<asp:ListItem>Cash</asp:ListItem>
<asp:ListItem>Bank Transfer</asp:ListItem>
<asp:ListItem>UPI</asp:ListItem>
<asp:ListItem>Cheque</asp:ListItem>
</asp:DropDownList>
</div>

<!-- Total -->
<div class="col-md-4">
<label class="form-label">Total Amount</label>
<asp:TextBox ID="txtTotalAmount" runat="server"
ReadOnly="true" CssClass="form-control" />
</div>

<!-- Paid -->
<div class="col-md-4">
<label class="form-label">Paid Amount</label>
<asp:TextBox ID="txtPaidAmount" runat="server" OnTextChanged="txtPaidAmount_TextChanged"
CssClass="form-control"
AutoPostBack="true"/>
</div>

<!-- Balance -->
<div class="col-md-4">
<label class="form-label">Balance Amount</label>
<asp:TextBox ID="txtBalanceAmount" runat="server"
ReadOnly="true" CssClass="form-control" />
</div>

<!-- Remarks -->
<div class="col-md-12">
<label class="form-label">Remarks</label>
<asp:TextBox ID="txtRemarks" runat="server"
TextMode="MultiLine" Rows="2"
CssClass="form-control" />
</div>

</div>

<div class="text-end mt-3">
<asp:Button ID="btnSave" runat="server"
Text="Save Payment"
CssClass="btn btn-success" OnClick="btnSave_Click"
 />

<asp:Button ID="btnClear" runat="server"
Text="Clear"
CssClass="btn btn-secondary ms-2" OnClick="btnClear_Click"
 />
</div>

</div>
</div>

<!-- Payment List -->
<div class="card mt-4">
<div class="card-body">

<h6 class="fw-bold mb-2">Payment List</h6>

<asp:GridView ID="gvPayments" runat="server"
AutoGenerateColumns="False"
CssClass="table table-bordered table-hover table-sm"  OnRowCommand="gvPayments_RowCommand" >

<Columns>

<asp:BoundField DataField="VendorName" HeaderText="Vendor" />
<asp:BoundField DataField="InvoiceNo" HeaderText="Invoice" />
<asp:BoundField DataField="PaymentDate" HeaderText="Date" 
    DataFormatString="{0:dd-MM-yyyy}" />
<asp:BoundField DataField="TotalAmount" HeaderText="Total" />
<asp:BoundField DataField="PaidAmount" HeaderText="Paid" />
<asp:BoundField DataField="BalanceAmount" HeaderText="Balance" />

    <asp:TemplateField HeaderText="Status">
    <ItemTemplate>
        <asp:Label ID="lblStatus" runat="server"
            Text='<%# Convert.ToDecimal(Eval("BalanceAmount")) == 0 ? "Payment Complete" : "Payment Pending" %>'
            CssClass='<%# Convert.ToDecimal(Eval("BalanceAmount")) == 0 ? "badge bg-success" : "badge bg-danger" %>'>
        </asp:Label>
    </ItemTemplate>
</asp:TemplateField>

<asp:TemplateField HeaderText="Edit">
    <ItemTemplate>
        <asp:LinkButton runat="server"
            CommandName="EditPay"
            CommandArgument='<%# Eval("InvoiceNo") %>'
            CssClass="text-primary"
            ToolTip="Edit">
            <i class="fa fa-pen-to-square"></i>
        </asp:LinkButton>
    </ItemTemplate>
</asp:TemplateField>

<asp:TemplateField HeaderText="Delete">
    <ItemTemplate>
        <asp:LinkButton runat="server"
            CommandName="DeletePay"
            CommandArgument='<%# Eval("InvoiceNo") %>'
            CssClass="text-danger"
            ToolTip="Delete"
            OnClientClick="return confirm('Delete this payment?');">
            <i class="fa fa-trash"></i>
        </asp:LinkButton>
    </ItemTemplate>
</asp:TemplateField>

</Columns>
</asp:GridView>

</div>
</div>

</div>

</asp:Content>
