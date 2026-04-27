<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Club.Default" %>
<%@ Register Src="CaptchaControl.ascx" TagName="CaptchaControl" TagPrefix="uc1" %>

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

        <h2>Site Information (Global.asax - Bharath)</h2>
        <asp:Label ID="lblVisitors" runat="server"></asp:Label>
        <br />
        <asp:Label ID="lblStartTime" runat="server"></asp:Label>

        <hr />

        <h2>Cookie Demo (Bharath)</h2>
        <asp:Label ID="lblCookie" runat="server"></asp:Label>
        <br /><br />
        <asp:Button ID="btnSaveCookie" runat="server"
            Text="Save My Visit"
            OnClick="btnSaveCookie_Click" />

        <hr />

        <h2>Word Filter Service - TryIt (Bharath)</h2>
        <p>Type a club name or event name to check for bad words.</p>
        Enter text:
        <asp:TextBox ID="txtInput" runat="server" Width="200px"></asp:TextBox>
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
        <asp:Label ID="lblResult" runat="server" ForeColor="Blue"></asp:Label>

        <hr />

        <h2>Profile Cookie (Siddhant)</h2>
        <p>Stores a display name in cookie ClubProfile for 30 days.</p>
        <asp:Label ID="lblProfileCookieStatus" runat="server"></asp:Label>
        <br /><br />
        Display name:
        <asp:TextBox ID="txtProfileDisplayName" runat="server" Width="220px"></asp:TextBox>
        &nbsp;
        <asp:Button ID="btnSaveProfileCookie" runat="server"
            Text="Save profile cookie"
            OnClick="btnSaveProfileCookie_Click" />
        &nbsp;
        <asp:Button ID="btnClearProfileCookie" runat="server"
            Text="Clear profile cookie"
            OnClick="btnClearProfileCookie_Click" />

        <hr />

        <h2>Session State (Siddhant)</h2>
        <p>Session["WorkingTopic"] holds a short note for this visit only.</p>
        <asp:Label ID="lblSessionStatus" runat="server"></asp:Label>
        <br /><br />
        Working topic:
        <asp:TextBox ID="txtSessionTopic" runat="server" Width="280px"></asp:TextBox>
        &nbsp;
        <asp:Button ID="btnSaveSession" runat="server"
            Text="Save to session"
            OnClick="btnSaveSession_Click" />
        &nbsp;
        <asp:Button ID="btnClearSession" runat="server"
            Text="Clear session"
            OnClick="btnClearSession_Click" />

        <hr />

        <h2>Hash TryIt (HashLibrary DLL - Siddhant)</h2>
        <p>Type any password to see the SHA256 hash output.</p>
        Enter password:
        <asp:TextBox ID="txtHashInput" runat="server" Width="200px"></asp:TextBox>
        <br /><br />
        <asp:Button ID="btnHash" runat="server"
            Text="Hash Password"
            OnClick="btnHash_Click" />
        <br /><br />
        <asp:Label ID="lblHashResult" runat="server" ForeColor="Green"></asp:Label>

        <hr />

        <h2>CAPTCHA TryIt (User Control - Sherwin)</h2>
        <p>Test the CAPTCHA user control below.</p>
        <uc1:CaptchaControl ID="CaptchaControl1" runat="server" />
        <br />
        <asp:Button ID="btnVerifyCaptcha" runat="server"
            Text="Verify CAPTCHA"
            OnClick="btnVerifyCaptcha_Click" />
        <br /><br />
        <asp:Label ID="lblCaptchaResult" runat="server" ForeColor="Blue"></asp:Label>

        <hr />

        <h2>Weather Service TryIt (REST - Sherwin)</h2>
        <p>Enter a city name to get live weather data.</p>
        City:
        <asp:TextBox ID="txtCity" runat="server" Width="200px"></asp:TextBox>
        &nbsp;
        <asp:DropDownList ID="ddlUnits" runat="server">
            <asp:ListItem Value="metric" Text="Celsius (C)" />
            <asp:ListItem Value="imperial" Text="Fahrenheit (F)" />
        </asp:DropDownList>
        <br /><br />
        <asp:Button ID="btnWeather" runat="server"
            Text="Get Weather"
            OnClick="btnWeather_Click" />
        <br /><br />
        <asp:Label ID="lblWeatherResult" runat="server" ForeColor="DarkGreen"></asp:Label>

        <hr />

        <h2>ASU Calendar TryIt (WCF - Siddhant)</h2>
        <p>Get upcoming ASU academic highlights.</p>
        Max rows:
        <asp:TextBox ID="txtCalendarMax" runat="server" Width="50px" Text="10"></asp:TextBox>
        &nbsp;
        <asp:Button ID="btnCalendar" runat="server"
            Text="Load upcoming dates"
            OnClick="btnCalendar_Click" />
        <br /><br />
        <asp:Label ID="lblCalendarResult" runat="server"></asp:Label>

        <hr />

        <h2>Service Directory</h2>
<table border="1" cellpadding="5" cellspacing="0">
    <tr>
        <th>Provider</th>
        <th>Component Type</th>
        <th>Description</th>
        <th>Operation Name</th>
        <th>Input</th>
        <th>Output</th>
        <th>TryIt</th>
    </tr>
    <tr>
        <td>Bharath</td>
        <td>Global.asax</td>
        <td>Counts visitors and records app start time</td>
        <td>Application_Start, Session_Start</td>
        <td>None</td>
        <td>Visitor count (int), Start time (string)</td>
        <td>See Site Information above</td>
    </tr>
    <tr>
        <td>Bharath</td>
        <td>Cookie</td>
        <td>Saves and reads last visit date from browser cookie</td>
        <td>btnSaveCookie_Click</td>
        <td>Button click</td>
        <td>Visit datetime (string) saved in cookie</td>
        <td>See Cookie Demo above</td>
    </tr>
    <tr>
        <td>Bharath</td>
        <td>WSDL Service</td>
        <td>Word filter - checks and cleans bad words</td>
        <td>FilterText, IsTextClean, GetBannedWords</td>
        <td>String text</td>
        <td>Filtered string, bool, string[]</td>
        <td>
            <a href="https://webstrarportal.fulton.asu.edu/sites/website22/Page1/Service1.svc">
                Service1.svc
            </a>
            |
            <a href="https://webstrarportal.fulton.asu.edu/sites/website22/Page1/Service1.svc?wsdl">
                WSDL
            </a>
        </td>
    </tr>
    <tr>
        <td>Siddhant</td>
        <td>DLL (HashLibrary)</td>
        <td>SHA256 password hashing</td>
        <td>HashPassword(string)</td>
        <td>String password</td>
        <td>64-char hex hash</td>
        <td>See Hash TryIt above</td>
    </tr>
    <tr>
        <td>Siddhant</td>
        <td>Cookie</td>
        <td>Profile display name stored in cookie ClubProfile</td>
        <td>btnSaveProfileCookie_Click, btnClearProfileCookie_Click</td>
        <td>Display name (string)</td>
        <td>Persisted profile string in browser cookie</td>
        <td>See Profile Cookie above</td>
    </tr>
    <tr>
        <td>Siddhant</td>
        <td>WCF / SOAP</td>
        <td>ASU academic calendar from registrar-linked Google iCal</td>
        <td>NextAcademicHighlights(int maxItems)</td>
        <td>max items (int, 1-50)</td>
        <td>string[]</td>
        <td>
            <a href="https://webstrarportal.fulton.asu.edu/sites/website22/Page3/AsuAcademicCalendarService.svc">
                Service.svc
            </a>
            |
            <a href="https://webstrarportal.fulton.asu.edu/sites/website22/Page3/AsuAcademicCalendarService.svc?wsdl">
                WSDL
            </a>
        </td>
    </tr>
    <tr>
        <td>Sherwin Vishesh Jathanna</td>
        <td>Session State</td>
        <td>Stores logged-in member and staff username in session after login</td>
        <td>Session["MemberUsername"], Session["StaffUsername"]</td>
        <td>Username string after login</td>
        <td>Session string - lost when session ends</td>
        <td>See Member and Staff pages</td>
    </tr>
    <tr>
        <td>Sherwin Vishesh Jathanna</td>
        <td>User Control (ASCX)</td>
        <td>CAPTCHA verification for new member registration</td>
        <td>IsCaptchaValid()</td>
        <td>User typed code (string)</td>
        <td>bool (true = match, false = wrong)</td>
        <td>See CAPTCHA TryIt above</td>
    </tr>
    <tr>
        <td>Sherwin Vishesh Jathanna</td>
        <td>WCF Service (.svc)</td>
        <td>Weather Service - live weather data by city using OpenWeatherMap</td>
        <td>GetWeather(string city, string units)</td>
        <td>City name (string), Units: metric or imperial (string)</td>
        <td>Weather summary string (temp, condition, humidity, wind)</td>
        <td>
            <a href="https://webstrarportal.fulton.asu.edu/sites/website22/Page2/Service1.svc">
                Service1.svc
            </a>
            |
            <a href="https://webstrarportal.fulton.asu.edu/sites/website22/Page2/Service1.svc?wsdl">
                WSDL
            </a>
        </td>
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