<%@ Page Language="VB" AutoEventWireup="true" CodeFile="Login.aspx.vb" Inherits="Login" %>
<!DOCTYPE html>
<html lang="id">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>StokASP - Login</title>
    <link href="Site.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server" defaultbutton="btnLogin">
    <div class="card login">
        <h2 style="margin:0">StokASP - Login</h2>
        <asp:Label ID="lblError" runat="server" CssClass="alert err" Visible="false" style="display:block;margin-top:10px" />
        <label>Username
            <asp:TextBox ID="txtUsername" runat="server" MaxLength="50" />
        </label>
        <label>Password
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" />
        </label>
        <p><asp:Button ID="btnLogin" runat="server" Text="Masuk" CssClass="btn" OnClick="btnLogin_Click" /></p>
    </div>
</form>
</body>
</html>
