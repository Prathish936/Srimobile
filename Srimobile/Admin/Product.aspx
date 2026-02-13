<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Product.aspx.cs" Inherits="Srimobile.Admin.Product" %>
<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
  
 
<div class="container mt-4">

    <!-- TITLE LEFT | BUTTON RIGHT -->
    <div class="d-flex justify-content-between align-items-center mb-3">
        <h2 class="mb-0">
            <i class="fa fa-box"></i> Product List
        </h2>

        <!-- TOP RIGHT BUTTON -->
        <asp:Button ID="btnAddProduct"
            runat="server"
            Text="Add Product"
            CssClass="btn btn-warning" OnClick="btnAddProduct_Click" />
    </div>

    <!-- SEARCH BAR (UI ONLY) -->
    <div class="row mb-3">
        <div class="col-md-4">
            <input type="text"
                   class="form-control"
                   placeholder="Search product..." />
        </div>
    </div>

    <!-- PRODUCT TABLE -->
    <div class="card shadow-sm">
        <div class="card-body">

            <div class="table-responsive">
                <asp:GridView ID="gv" runat="server" AutoGenerateColumns="False"
    CssClass="table table-bordered"
    OnRowCommand="gv_RowCommand">
                    <Columns>
                       
        <asp:BoundField DataField="ProductName" HeaderText="Product Name" />
        <asp:BoundField DataField="Brand" HeaderText="Brand" />
        <asp:BoundField DataField="Category" HeaderText="Category" />
        <asp:BoundField DataField="Price" HeaderText="Price (₹)" />

       
        <asp:TemplateField HeaderText="Edit">
            <ItemTemplate>
                <asp:LinkButton
                    runat="server"
                    Text="Edit"
                    CssClass="btn btn-sm btn-primary"
                    CommandName="EditRow"
                    CommandArgument='<%# Eval("ProductId") %>' />
            </ItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Delete">
            <ItemTemplate>
                <asp:LinkButton
                    runat="server"
                    Text="Delete"
                    CssClass="btn btn-sm btn-danger"
                    CommandName="DeleteRow"
                    CommandArgument='<%# Eval("ProductId") %>' />
            </ItemTemplate>
        </asp:TemplateField>

    </Columns>
</asp:GridView>
                 
            </div>

        </div>
    </div>

</div>
    <div id="toast" style="display:none;
position:fixed;bottom:20px;right:20px;
background:#16a34a;color:white;
padding:10px 18px;border-radius:8px;">
</div>

<script>
function showToast(msg) {
    var t = document.getElementById("toast");
    t.innerHTML = msg;
    t.style.display = "block";

    setTimeout(function () {
        t.style.display = "none";
    }, 2000);
}
</script>


</asp:Content>


