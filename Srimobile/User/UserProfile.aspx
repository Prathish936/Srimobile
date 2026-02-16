<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserProfile.aspx.cs" Inherits="Srimobile.User.UserProfile" %>


<!DOCTYPE html>
<html>
<head runat="server">
    <title>My Profile</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css"
          rel="stylesheet" />
</head>
<body>

<form runat="server">

<div class="container mt-5" style="max-width:500px;">

    <h3 class="mb-4">My Profile</h3>

    <asp:TextBox ID="txtName"
        runat="server"
        CssClass="form-control mb-3"
        placeholder="Your Name" />

    <asp:TextBox ID="txtMobile"
        runat="server"
        CssClass="form-control mb-3"
        ReadOnly="true" />

    <asp:Button ID="btnUpdate"
        runat="server"
        Text="Update Profile"
        CssClass="btn btn-warning"
        OnClick="btnUpdate_Click" />

</div>

</form>
</body>
</html>

