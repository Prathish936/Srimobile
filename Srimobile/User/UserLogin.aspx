<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserLogin.aspx.cs" Inherits="Srimobile.User.UserLogin" %>



<!DOCTYPE html>
<html>
<head runat="server">
    <title>Login</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css"
          rel="stylesheet" />
</head>
<body>

<form runat="server">

<div class="container mt-5" style="max-width:400px;">

    <h3 class="text-center mb-4">Login with Mobile</h3>

    <!-- Mobile -->
    <asp:TextBox ID="txtMobile"
        runat="server"
        CssClass="form-control mb-3"
        placeholder="Enter Mobile Number" />

    <asp:Button ID="btnSendOTP"
        runat="server"
        Text="Send OTP"
        CssClass="btn btn-warning w-100"
        OnClick="btnSendOTP_Click" />

    <!-- OTP Section -->
    <asp:Panel ID="pnlOTP"
        runat="server"
        Visible="false"
        CssClass="mt-3">

        <asp:TextBox ID="txtOTP"
            runat="server"
            CssClass="form-control mb-3"
            placeholder="Enter OTP" />

        <asp:Button ID="btnVerify"
            runat="server"
            Text="Verify OTP"
            CssClass="btn btn-success w-100"
            OnClick="btnVerify_Click" />

    </asp:Panel>

</div>

</form>
</body>
</html>
