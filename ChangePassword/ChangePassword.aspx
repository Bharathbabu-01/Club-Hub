<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ChangePassword.aspx.cs" Inherits="Club.ChangePassword" %>

<!DOCTYPE html>
<html>
<head>
    <title>Change Password - Club Hub</title>
</head>
<body>
    <form id="form1" runat="server">

        <h1>Change Password</h1>
        <asp:Label ID="lblWhoAmI" runat="server"></asp:Label>

        <hr />

        Current Password:
        <asp:TextBox ID="txtCurrentPassword" runat="server" TextMode="Password"></asp:TextBox>
        <br /><br />

        New Password:
        <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password"></asp:TextBox>
        <br /><br />

        Confirm New Password:
        <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password"></asp:TextBox>
        <br /><br />

        <asp:Button ID="btnChange" runat="server" Text="Change Password" OnClick="btnChange_Click" />

        <br /><br />

        <asp:Label ID="lblMessage" runat="server"></asp:Label>

        <hr />

        <asp:HyperLink ID="lnkHome" runat="server"
            NavigateUrl="~/Default.aspx"
            Text="Back to Home" />

    </form>
</body>
</html>