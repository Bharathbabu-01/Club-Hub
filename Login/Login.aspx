<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Club.Login" %>

<!DOCTYPE html>
<html>
<head>
    <title>Login - Club Hub</title>
</head>
<body>
    <form id="form1" runat="server">

        <h1>Login</h1>
        <p>Please login to access Member or Staff pages.</p>

        <hr />

        <h2>Login</h2>

        Login as:
        <br />
        <asp:RadioButtonList ID="rblLoginType" runat="server">
            <asp:ListItem Value="Member" Text="Member" Selected="True" />
            <asp:ListItem Value="Staff" Text="Staff" />
        </asp:RadioButtonList>

        <br />

        Username:
        <asp:TextBox ID="txtUsername" runat="server"></asp:TextBox>
        <br /><br />

        Password:
        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password"></asp:TextBox>
        <br /><br />

        <asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="btnLogin_Click" />

        <br /><br />

        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>

        <hr />

        <h3>Not a member yet?</h3>
        <asp:HyperLink ID="lnkSignUp" runat="server"
            NavigateUrl="~/SignUp/SignUp.aspx"
            Text="Sign up here" />

        <br /><br />

        <asp:HyperLink ID="lnkHome" runat="server"
            NavigateUrl="~/Default.aspx"
            Text="Back to Home" />

    </form>
</body>
</html>