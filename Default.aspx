<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Club.Default" %>

<!DOCTYPE html>
<html>
<head>
    <title>Club Hub</title>
</head>
<body>
    <form id="form1" runat="server">

        <h1>Welcome to Club Hub</h1>
        <p>This website helps students manage clubs and events.</p>
        <p>You can sign up as a member or login as staff.</p>

        <hr />

        <h2>Site Information</h2>
        <asp:Label ID="lblVisitors" runat="server"></asp:Label>
        <br />
        <asp:Label ID="lblStartTime" runat="server"></asp:Label>

        <hr />

        <h2>Cookie Demo</h2>
        <asp:Label ID="lblCookie" runat="server"></asp:Label>
        <br /><br />
        <asp:Button ID="btnSaveCookie" runat="server" 
            Text="Save My Visit" 
            OnClick="btnSaveCookie_Click" />

        <hr />

        <h2>Word Filter Service - TryIt</h2>
        <p>Type a club name or event name to check for bad words.</p>
        Enter text: 
        <asp:TextBox ID="txtInput" runat="server" 
            Width="200px">
        </asp:TextBox>
        <br /><br />
        <asp:Button ID="btnFilter" runat="server" 
            Text="Filter Text" 
            OnClick="btnFilter_Click" />
        &nbsp;
        <asp:Button ID="btnCheck" runat="server" 
            Text="Check If Clean" 
            OnClick="btnCheck_Click" />
        &nbsp;
        <asp:Button ID="btnBanned" runat="server" 
            Text="Show Banned Words" 
            OnClick="btnBanned_Click" />
        <br /><br />
        <asp:Label ID="lblResult" runat="server" 
            ForeColor="Blue">
        </asp:Label>

        <hr />

        <h2>Service Directory</h2>
        <table border="1" cellpadding="5" cellspacing="0">
            <tr>
                <th>Provider</th>
                <th>Component Type</th>
                <th>Description</th>
                <th>Input</th>
                <th>Output</th>
            </tr>
            <tr>
                <td>Bharath</td>
                <td>Global.asax</td>
                <td>Counts visitors and records app start time</td>
                <td>None</td>
                <td>Visitor count, start time</td>
            </tr>
            <tr>
                <td>Bharath</td>
                <td>Cookie</td>
                <td>Saves and reads user visit information</td>
                <td>Button click</td>
                <td>Visit date saved in cookie</td>
            </tr>
            <tr>
                <td>Bharath</td>
                <td>WSDL Service</td>
                <td>Word filter - checks and cleans bad words</td>
                <td>String text</td>
                <td>Filtered string, bool, string array</td>
            </tr>
            <tr>
                <td>Teammate 2</td>
                <td>DLL</td>
                <td>Hashes passwords using SHA256</td>
                <td>String password</td>
                <td>Hashed string</td>
            </tr>
            <tr>
                <td>Teammate 3</td>
                <td>User Control</td>
                <td>CAPTCHA verification for registration</td>
                <td>User typed code</td>
                <td>True or false</td>
            </tr>
        </table>

        <hr />

        <h2>Navigation</h2>
        <asp:Button ID="btnMember" runat="server" 
            Text="Go to Member Page" 
            OnClick="btnMember_Click" />
        &nbsp;
        <asp:Button ID="btnStaff" runat="server" 
            Text="Go to Staff Page" 
            OnClick="btnStaff_Click" />

    </form>
</body>
</html>