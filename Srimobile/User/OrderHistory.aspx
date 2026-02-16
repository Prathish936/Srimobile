<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="OrderHistory.aspx.cs" Inherits="Srimobile.User.OrderHistory" %>



<!DOCTYPE html>
<html>
<head runat="server">
    <title>My Orders</title>

    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css"
        rel="stylesheet" />
</head>
<body>

<form runat="server">

<div class="container mt-5">

    <h3 class="fw-bold mb-4">My Orders</h3>

    <asp:Repeater ID="rptOrders" runat="server">
        <ItemTemplate>

            <div class="card mb-3 shadow-sm">
                <div class="card-body">

                    <div class="d-flex justify-content-between">

                        <div>
                            <strong>Order ID:</strong>
                            <%# Eval("OrderID") %><br />

                            <strong>Date:</strong>
                            <%# Eval("OrderDate") %>
                        </div>

                        <div>
                            <strong>Total:</strong>
                            ₹ <%# Eval("TotalAmount") %><br />

                            <a href='Invoice.aspx?orderId=<%# Eval("OrderID") %>'
                               class="btn btn-sm btn-outline-dark mt-2">
                                Download Invoice
                            </a>
                        </div>

                    </div>

                </div>
            </div>

        </ItemTemplate>
    </asp:Repeater>

</div>

</form>
</body>
</html>
