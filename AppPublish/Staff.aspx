<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="Staff.aspx.cs" Inherits="Club.Staff" %>

<!DOCTYPE html>
<html>
<head><title>Staff Page</title></head>
<body>
    <form id="form1" runat="server">
        <h1>Staff Page</h1>
        <p>This page is for staff and admins only.</p>
        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
        <hr />
        <h2>Staff Login</h2>
        Username:
        <asp:TextBox ID="txtUsername" runat="server"></asp:TextBox>
        <br /><br />
        Password:
        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password"></asp:TextBox>
        <br /><br />
        <asp:Button ID="btnLogin" runat="server" Text="Login" OnClick="btnLogin_Click" />
        <hr />
        <asp:Panel ID="pnlLogin" runat="server" Visible="false">
        </asp:Panel>
        <asp:Panel ID="pnlDashboard" runat="server" Visible="false">
            <h2>Staff Dashboard</h2>
            <asp:Label ID="lblWelcome" runat="server"></asp:Label>
            <br /><br />
            <p>Welcome to the staff management area.</p>
            <p>Total visitors:
                <asp:Label ID="lblVisitors" runat="server"></asp:Label>
            </p>
            <br />
            <asp:Button ID="btnLogout" runat="server" Text="Logout" OnClick="btnLogout_Click" />
        </asp:Panel>
        <hr />
        <asp:Button ID="btnHome" runat="server" Text="Back to Home" OnClick="btnHome_Click" />
    </form>
</body>
</html>