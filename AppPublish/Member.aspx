<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Member.aspx.cs" Inherits="Club.Member" %>
<%@ Register Src="CaptchaControl.ascx"
    TagName="CaptchaControl" TagPrefix="uc1" %>

<!DOCTYPE html>
<html>
<head><title>Member Page</title></head>
<body>
    <form id="form1" runat="server">
        <h1>Member Page</h1>
        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
        <hr />
        <h2>Member Login</h2>
        Username:
        <asp:TextBox ID="txtUsername" runat="server"></asp:TextBox>
        <br /><br />
        Password:
        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password"></asp:TextBox>
        <br /><br />
        <asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="btnLogin_Click" />
        <hr />
        <h2>New Member Registration</h2>
        Username:
        <asp:TextBox ID="txtNewUsername" runat="server"></asp:TextBox>
        <br /><br />
        Password:
        <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password"></asp:TextBox>
        <br /><br />
        <uc1:CaptchaControl ID="CaptchaControl1" runat="server" />
        <br />
        <asp:Button ID="btnRegister" runat="server" Text="Register" OnClick="btnRegister_Click" />
        <hr />
        <asp:Panel ID="pnlMember" runat="server" Visible="false">
            <h2>Member Dashboard</h2>
            <asp:Label ID="lblWelcome" runat="server"></asp:Label>
            <br /><br />
            <asp:Button ID="btnLogout" runat="server" Text="Logout" OnClick="btnLogout_Click" />
        </asp:Panel>
        <hr />
        <asp:Button ID="btnHome" runat="server" Text="Back to Home" OnClick="btnHome_Click" />
    </form>
</body>
</html>