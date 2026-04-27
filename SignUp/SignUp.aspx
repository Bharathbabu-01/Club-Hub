<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SignUp.aspx.cs" Inherits="Club.SignUp" %>
<%@ Register Src="~/CaptchaControl.ascx" TagName="CaptchaControl" TagPrefix="uc1" %>

<!DOCTYPE html>
<html>
<head>
    <title>Sign Up - Club Hub</title>
</head>
<body>
    <form id="form1" runat="server">

        <h1>New Member Sign Up</h1>
        <p>Create a new member account. Staff accounts are added by admin only.</p>

        <hr />

        Username:
        <asp:TextBox ID="txtUsername" runat="server"></asp:TextBox>
        <br /><br />

        Password:
        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password"></asp:TextBox>
        <br /><br />

        Confirm Password:
        <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password"></asp:TextBox>
        <br /><br />

        <uc1:CaptchaControl ID="CaptchaControl1" runat="server" />
        <br />

        <asp:Button ID="btnSignUp" runat="server" Text="Sign Up" OnClick="btnSignUp_Click" />

        <br /><br />

        <asp:Label ID="lblMessage" runat="server"></asp:Label>

        <hr />

        <asp:HyperLink ID="lnkLogin" runat="server"
            NavigateUrl="~/Login/Login.aspx"
            Text="Already have an account? Login" />

        <br /><br />

        <asp:HyperLink ID="lnkHome" runat="server"
            NavigateUrl="~/Default.aspx"
            Text="Back to Home" />

    </form>
</body>
</html>