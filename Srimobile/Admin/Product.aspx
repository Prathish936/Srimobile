<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Product.aspx.cs" Inherits="Srimobile.Admin.Product" %>
<asp:Content ID="Content1" ContentPlaceHolderID="AdminContent" runat="server">
  



<style>
.table th {
    background-color: #f8fafc;
    font-weight: 600;
}
.table td {
    vertical-align: middle;
}
</style>

<div class="container mt-4">

    <!-- TITLE LEFT | BUTTON RIGHT -->
    <div class="d-flex justify-content-between align-items-center mb-3">
        <h2 class="mb-0">
            <i class="fa fa-box"></i> Product List
        </h2>

        <asp:Button ID="btnAddProduct"
            runat="server"
            Text="Add Product"
            CssClass="btn btn-warning"
            OnClick="btnAddProduct_Click" />
    </div>

    <!-- SEARCH BAR -->
    <asp:TextBox ID="txtSearch"
        runat="server"
        CssClass="form-control mb-3"
        placeholder="Search product..."
        AutoPostBack="true"
        OnTextChanged="txtSearch_TextChanged" />

    <!-- PRODUCT TABLE -->
    <div class="card shadow-sm">
        <div class="card-body">

            <div class="table-responsive">

                <asp:GridView ID="gvProducts" runat="server"
                    CssClass="table table-bordered table-hover align-middle"
                    AutoGenerateColumns="false"
                    DataKeyNames="ProductID"
                    OnRowCommand="gvProducts_RowCommand">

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
                                    CommandArgument='<%# Eval("ProductID") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Delete">
                            <ItemTemplate>
                                <asp:LinkButton
                                    runat="server"
                                    Text="Delete"
                                    CssClass="btn btn-sm btn-danger"
                                    CommandName="DeleteRow"
                                    CommandArgument='<%# Eval("ProductID") %>'
                                    OnClientClick="return confirm('Delete this product?');" />
                            </ItemTemplate>
                        </asp:TemplateField>

                    </Columns>
                </asp:GridView>

            </div>
        </div>
    </div>

</div>

<!-- TOP TOAST -->
<div id="toast" style="
display:none;
position:fixed;
top:20px;
left:50%;
transform:translateX(-50%);
background:#16a34a;
color:white;
padding:12px 25px;
border-radius:8px;
font-weight:600;
box-shadow:0 4px 10px rgba(0,0,0,0.2);
z-index:9999;">
</div>

<script>
    function showToast(msg) {
        var t = document.getElementById("toast");
        t.innerHTML = msg;
        t.style.display = "block";
        setTimeout(function () { t.style.display = "none"; }, 2000);
    }
</script>

</asp:Content>

