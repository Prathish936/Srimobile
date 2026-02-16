<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CheckoutPage.aspx.cs" Inherits="Srimobile.User.CheckoutPage" %>



<!DOCTYPE html>
<html>
<head runat="server">
    <title>Checkout | SriMobile</title>

    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <!-- Bootstrap -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />

    <style>
        body {
            background:#f5f7fa;
        }

        .checkout-card {
            background:#fff;
            padding:25px;
            border-radius:15px;
            box-shadow:0 10px 25px rgba(0,0,0,0.08);
        }

        .summary-box {
            background:#f9fafb;
            padding:20px;
            border-radius:12px;
        }
    </style>
</head>
<body>

<form id="form1" runat="server">

<div class="container mt-5 mb-5">

    <h3 class="fw-bold text-center mb-4">Checkout</h3>

    <div class="row">

        <!-- LEFT SIDE ADDRESS -->
        <div class="col-md-7">

            <div class="checkout-card">

                <h5 class="fw-bold mb-3">Delivery Details</h5>

                <div class="mb-3">
                    <label>Name</label>
                    <asp:TextBox ID="txtName" runat="server"
                        CssClass="form-control" />
                </div>

                <div class="mb-3">
                    <label>Mobile</label>
                    <asp:TextBox ID="txtMobile" runat="server"
                        CssClass="form-control" />
                </div>

                <div class="mb-3">
                    <label>Address</label>
                    <asp:TextBox ID="txtAddress" runat="server"
                        CssClass="form-control"
                        TextMode="MultiLine"
                        Rows="3" />
                </div>

                <div class="mb-3">
                    <label>Pincode</label>
                    <asp:TextBox ID="txtPincode" runat="server"
                        CssClass="form-control" />
                </div>

            </div>

        </div>

        <!-- RIGHT SIDE SUMMARY -->
        <div class="col-md-5">

            <div class="checkout-card">

                <h5 class="fw-bold mb-3">Order Summary</h5>

                <div class="summary-box">

                    <asp:Repeater ID="rptSummary" runat="server">
                        <ItemTemplate>
                            <div class="d-flex justify-content-between mb-2">
                                <span>
                                    <%# Eval("ProductName") %>
                                    (x<%# Eval("Qty") %>)
                                </span>
                                <span>
                                    ₹ <%# Eval("RowTotal") %>
                                </span>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>

                    <hr />

                    <div class="d-flex justify-content-between fw-bold">
                        <span>Total</span>
                        <span>
                            ₹ <asp:Label ID="lblGrandTotal" runat="server" />
                        </span>
                    </div>

                </div>

                <asp:Button ID="btnPlaceOrder" runat="server"
                    Text="Place Order"
                    CssClass="btn btn-success w-100 mt-4"
                    OnClick="btnPlaceOrder_Click" />

            </div>

        </div>

    </div>

</div>

</form>

</body>
</html>
