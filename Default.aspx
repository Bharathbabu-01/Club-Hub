<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Club.Default" %>
<%@ Register Src="~/CaptchaControl.ascx" TagName="CaptchaControl" TagPrefix="uc1" %>

<!DOCTYPE html>
<html>
<head>
    <title>Club Hub</title>
</head>
<body>
    <form id="form1" runat="server">

        <h1>Welcome to Club Hub</h1>
        <p>Club Hub is a service-oriented ASP.NET web application that helps students manage clubs and events.
           Members can sign up, browse and join clubs, and RSVP to events. Staff can create clubs and events and manage them.</p>
        <p><b>How to test:</b> Use the Account Tools section below to sign up as a new member, or log in as Staff with username
           <b>TA</b> and password <b>Cse445!</b>. Then use the Member or Staff page links at the bottom of this page.</p>

        <hr />

        <h2>Application and Components Summary Table</h2>
        <p><b>Deployment URL:</b>
           <a href="http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website22/Page0/Default.aspx">
              http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website22/Page0/Default.aspx
           </a>
        </p>
        <p><b>Team contributions:</b> Bharath 33.34%, Siddhant 33.34%, Sherwin Vishesh Jathanna 33.34%</p>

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
                    <a href="https://webstrarportal.fulton.asu.edu/sites/website22/Page1/Service1.svc">Service1.svc</a>
                    |
                    <a href="https://webstrarportal.fulton.asu.edu/sites/website22/Page1/Service1.svc?wsdl">WSDL</a>
                </td>
            </tr>
            <tr>
                <td>Siddhant</td>
                <td>DLL (HashLibrary)</td>
                <td>SHA256 password hashing - used to hash member and staff passwords before saving to XML</td>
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
                    <a href="https://webstrarportal.fulton.asu.edu/sites/website22/Page3/AsuAcademicCalendarService.svc">Service.svc</a>
                    |
                    <a href="https://webstrarportal.fulton.asu.edu/sites/website22/Page3/AsuAcademicCalendarService.svc?wsdl">WSDL</a>
                </td>
            </tr>
            <tr>
                <td>Sherwin Vishesh Jathanna</td>
                <td>Session State</td>
                <td>Stores logged-in role and username in session after login (used by Member and Staff pages for authorization)</td>
                <td>Session["Role"], Session["Username"]</td>
                <td>Role and Username string after login</td>
                <td>Session strings - cleared on logout</td>
                <td>See Member and Staff pages</td>
            </tr>
            <tr>
                <td>Sherwin Vishesh Jathanna</td>
                <td>User Control (ASCX)</td>
                <td>CAPTCHA verification for new member registration on SignUp.aspx</td>
                <td>IsCaptchaValid()</td>
                <td>User typed code (string)</td>
                <td>bool (true = match, false = wrong)</td>
                <td>See CAPTCHA TryIt above; also used on SignUp.aspx</td>
            </tr>
            <tr>
                <td>Sherwin Vishesh Jathanna</td>
                <td>WCF Service (.svc)</td>
                <td>Weather Service - live weather data by city using OpenWeatherMap</td>
                <td>GetWeather(string city, string units)</td>
                <td>City name (string), Units: metric or imperial (string)</td>
                <td>Weather summary string (temp, condition, humidity, wind)</td>
                <td>
                    <a href="https://webstrarportal.fulton.asu.edu/sites/website22/Page2/Service1.svc">Service1.svc</a>
                    |
                    <a href="https://webstrarportal.fulton.asu.edu/sites/website22/Page2/Service1.svc?wsdl">WSDL</a>
                </td>
            </tr>

            <tr>
                <td>Bharath</td>
                <td>ASPX Page + Forms Auth</td>
                <td>Login.aspx - unified Member and Staff login with hashed-password verification against XML files. SetAuthCookie issues the .ASPXAUTH cookie</td>
                <td>btnLogin_Click</td>
                <td>Username, Password, Role (Member/Staff)</td>
                <td>Forms Auth cookie + Session redirect</td>
                <td><a href="../Page4/Login.aspx">Login.aspx</a></td>
            </tr>
            <tr>
                <td>Bharath</td>
                <td>ASPX Page + XML write</td>
                <td>SignUp.aspx - new member self-enrollment with CAPTCHA. Hashes password via DLL and appends to Member.xml</td>
                <td>btnSignUp_Click</td>
                <td>Username, Password, Confirm, CAPTCHA</td>
                <td>New Member node added to Member.xml</td>
                <td><a href="../Page4/SignUp.aspx">SignUp.aspx</a></td>
            </tr>
            <tr>
                <td>Bharath</td>
                <td>ASPX Page + XML modify</td>
                <td>ChangePassword.aspx - logged-in users can change their password. Verifies old password and updates the hash in Member.xml or staff.xml</td>
                <td>btnChange_Click</td>
                <td>Current password, New password, Confirm</td>
                <td>Updated Password hash in XML</td>
                <td><a href="../Page4/ChangePassword.aspx">ChangePassword.aspx</a> (login required)</td>
            </tr>
            <tr>
                <td>Sherwin Vishesh Jathanna</td>
                <td>ASPX Page + XML CRUD</td>
                <td>Member.aspx - protected member dashboard. Lists clubs (join/leave), lists events for joined clubs (RSVP attend/cancel). Cascades RSVP cleanup on club leave</td>
                <td>JoinClub, LeaveClub, AttendEvent, CancelEventRsvp, RemoveUserRsvpsForClub</td>
                <td>ClubId / EventId via repeater button click</td>
                <td>Modified Clubs.xml and Events.xml</td>
                <td><a href="../Page6/Member.aspx">Member.aspx</a> (member login required)</td>
            </tr>
            <tr>
                <td>Siddhant</td>
                <td>ASPX Page + XML CRUD</td>
                <td>Staff.aspx - protected staff dashboard. Create/Delete clubs, Create/Delete events, dropdown picks target club. Cascades event deletion when a club is deleted</td>
                <td>btnCreateClub_Click, btnCreateEvent_Click, DeleteClub, DeleteEvent, DeleteEventsForClub</td>
                <td>Club name, Description, Event name, Event date</td>
                <td>Modified Clubs.xml and Events.xml</td>
                <td><a href="../Page5/Staff.aspx">Staff.aspx</a> (staff login required)</td>
            </tr>
            <tr>
                <td>Bharath</td>
                <td>XML File (App_Data)</td>
                <td>Permanent data storage - Member.xml (member accounts), staff.xml (staff accounts, TA pre-seeded), Clubs.xml (clubs + member rosters), Events.xml (events + RSVPs)</td>
                <td>read / write / modify operations across all four XML files</td>
                <td>XML node creation, deletion, attribute updates</td>
                <td>Persisted application state</td>
                <td>See Member, Staff, SignUp, ChangePassword pages</td>
            </tr>

        </table>

        <hr />


        <h2>Account Tools (Self-Enrollment)</h2>
        <asp:Label ID="lblLoginStatus" runat="server" Font-Bold="true"></asp:Label>
        <br /><br />

        <asp:Panel ID="pnlAnonymous" runat="server">
            <p><i>You are not logged in.</i></p>
            <asp:HyperLink ID="lnkSignUp" runat="server"
                NavigateUrl="~/SignUp/SignUp.aspx"
                Text="Sign up as a new member" />
            &nbsp;|&nbsp;
            <asp:HyperLink ID="lnkLogin" runat="server"
                NavigateUrl="~/Login/Login.aspx"
                Text="Login (Member or Staff)" />
        </asp:Panel>

        <asp:Panel ID="pnlLoggedIn" runat="server" Visible="false">
            <asp:HyperLink ID="lnkChangePassword" runat="server"
                NavigateUrl="../Page4/ChangePassword.aspx"
                Text="Change Password" />
            &nbsp;|&nbsp;
            <asp:LinkButton ID="lnkLogout" runat="server"
                Text="Logout"
                OnClick="lnkLogout_Click" />
        </asp:Panel>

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

        <h2>Navigation</h2>
        <p>Use the Account Tools section above to login first. Members and Staff get different page access.</p>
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