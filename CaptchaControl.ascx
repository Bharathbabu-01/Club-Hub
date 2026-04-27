<%@ Control Language="C#" AutoEventWireup="true" 
    CodeBehind="CaptchaControl.ascx.cs" 
    Inherits="Club.CaptchaControl" %>

<div style="border: 1px solid #ccc; padding: 10px; 
            display: inline-block; background-color: #f9f9f9;">
    <b>CAPTCHA Verification</b>
    <br /><br />

    <asp:Label ID="lblCaptchaCode" runat="server"
        Font-Size="18pt"
        Font-Bold="true"
        ForeColor="DarkBlue"
        Font-Names="Courier New"
        style="letter-spacing: 6px; 
               background-color: #dce8ff; 
               padding: 4px 10px;">
    </asp:Label>

    <br /><br />

    Enter the code above:
    <asp:TextBox ID="txtCaptchaInput" runat="server" 
        Width="120px">
    </asp:TextBox>

    &nbsp;

    <asp:Button ID="btnRefresh" runat="server"
        Text="↻ New Code"
        OnClick="btnRefresh_Click" />
</div>