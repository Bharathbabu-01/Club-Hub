using System;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using HashLibrary;

namespace Club
{
    public partial class Default : System.Web.UI.Page
    {
        private const string WEATHER_API_KEY = "6ac7a2ad9e9705723d60bcc00cca0b9d";
        private const string ProfileCookieName = "ClubProfile";
        private const string ProfileDisplayKey = "DisplayName";
        private const string SessionTopicKey = "WorkingTopic";
        private const string AsuCalendarSvc =
            "https://webstrarportal.fulton.asu.edu/sites/website22/Page3/AsuAcademicCalendarService.svc";

        protected void Page_Load(object sender, EventArgs e)
        {
            lblVisitors.Text = "Total visitors: " + Application["VisitorCount"].ToString();
            lblStartTime.Text = "Application started at: " + Application["StartTime"].ToString();

            // show when they last visited, or tell them it's their first time
            if (Request.Cookies["MyVisit"] != null)
                lblCookie.Text = "Welcome back! Last visit: " + Request.Cookies["MyVisit"]["LastVisit"];
            else
                lblCookie.Text = "This is your first visit.";

            HttpCookie profile = Request.Cookies[ProfileCookieName];
            if (profile != null && !string.IsNullOrWhiteSpace(profile[ProfileDisplayKey]))
                lblProfileCookieStatus.Text = "Saved display name: " + Server.HtmlEncode(profile[ProfileDisplayKey]);
            else
                lblProfileCookieStatus.Text = "No profile cookie yet.";

            object topic = Session[SessionTopicKey];
            lblSessionStatus.Text = topic != null && topic.ToString().Length > 0
                ? "Session note: " + Server.HtmlEncode(topic.ToString())
                : "No session note set for this visit.";

            if (Session["Username"] != null && Session["Role"] != null)
            {
                lblLoginStatus.Text = "Logged in as " + Session["Role"] + ": " + Session["Username"];
                pnlAnonymous.Visible = false;
                pnlLoggedIn.Visible = true;
            }
            else
            {
                lblLoginStatus.Text = "Not logged in";
                pnlAnonymous.Visible = true;
                pnlLoggedIn.Visible = false;
            }
        }

        // Visit cookie

        protected void btnSaveCookie_Click(object sender, EventArgs e)
        {
            HttpCookie cookie = new HttpCookie("MyVisit");
            cookie["LastVisit"] = DateTime.Now.ToString();
            cookie.Expires = DateTime.Now.AddDays(7);
            Response.Cookies.Add(cookie);
            lblCookie.Text = "Cookie saved! Visit time: " + DateTime.Now.ToString();
        }

        // Word filter

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            WordFilterRef.WordFilterServiceClient client = new WordFilterRef.WordFilterServiceClient();
            lblResult.Text = "Filtered text: " + client.FilterText(txtInput.Text);
        }

        protected void btnCheck_Click(object sender, EventArgs e)
        {
            WordFilterRef.WordFilterServiceClient client = new WordFilterRef.WordFilterServiceClient();
            lblResult.Text = client.IsTextClean(txtInput.Text)
                ? "Text is clean!"
                : "Text contains inappropriate words.";
        }

        protected void btnBanned_Click(object sender, EventArgs e)
        {
            WordFilterRef.WordFilterServiceClient client = new WordFilterRef.WordFilterServiceClient();
            lblResult.Text = "Banned words: " + string.Join(", ", client.GetBannedWords());
        }

        // Profile cookie

        protected void btnSaveProfileCookie_Click(object sender, EventArgs e)
        {
            string name = (txtProfileDisplayName.Text ?? "").Trim();
            if (name.Length == 0) { lblProfileCookieStatus.Text = "Enter a display name before saving."; return; }

            var cookie = new HttpCookie(ProfileCookieName);
            cookie.Values[ProfileDisplayKey] = name;
            cookie.Expires = DateTime.Now.AddDays(30);
            cookie.HttpOnly = true;
            Response.Cookies.Add(cookie);
            lblProfileCookieStatus.Text = "Profile cookie saved: " + Server.HtmlEncode(name);
        }

        protected void btnClearProfileCookie_Click(object sender, EventArgs e)
        {
            Response.Cookies.Add(new HttpCookie(ProfileCookieName) { Expires = DateTime.Now.AddDays(-1) });
            lblProfileCookieStatus.Text = "Profile cookie cleared.";
        }

        // Session state

        protected void btnSaveSession_Click(object sender, EventArgs e)
        {
            string note = (txtSessionTopic.Text ?? "").Trim();
            Session[SessionTopicKey] = note.Length > 0 ? note : null;
            lblSessionStatus.Text = note.Length > 0
                ? "Session note: " + Server.HtmlEncode(note)
                : "Session note cleared.";
        }

        protected void btnClearSession_Click(object sender, EventArgs e)
        {
            Session[SessionTopicKey] = null;
            lblSessionStatus.Text = "Session note cleared.";
        }

        // Hash DLL

        protected void btnHash_Click(object sender, EventArgs e)
        {
            string input = txtHashInput.Text.Trim();
            if (input == "") { lblHashResult.Text = "Please enter a password to hash."; return; }
            lblHashResult.Text = "SHA256 Hash: " + HashHelper.HashPassword(input);
        }

        // CAPTCHA

        protected void btnVerifyCaptcha_Click(object sender, EventArgs e)
        {
            lblCaptchaResult.Text = CaptchaControl1.IsCaptchaValid()
                ? "CAPTCHA correct! Verification passed."
                : "Wrong CAPTCHA code. Try again.";
        }

        // Weather

        protected void btnWeather_Click(object sender, EventArgs e)
        {
            string city = txtCity.Text.Trim();
            string units = ddlUnits.SelectedValue;
            if (city == "") { lblWeatherResult.Text = "Please enter a city name."; return; }

            try
            {
                string unitSymbol = units == "metric" ? "C" : "F";
                string speedUnit = units == "metric" ? "m/s" : "mph";
                string url = string.Format(
                    "https://api.openweathermap.org/data/2.5/weather?q={0}&units={1}&appid={2}",
                    Uri.EscapeDataString(city), units, WEATHER_API_KEY);

                string json = new WebClient().DownloadString(url);
                dynamic data = new JavaScriptSerializer().DeserializeObject(json);

                string cityName = data["name"].ToString();
                string country = data["sys"]["country"].ToString();
                double temp = Convert.ToDouble(data["main"]["temp"]);
                int humidity = Convert.ToInt32(data["main"]["humidity"]);
                double wind = Convert.ToDouble(data["wind"]["speed"]);
                string condition = data["weather"][0]["description"].ToString();
                condition = char.ToUpper(condition[0]) + condition.Substring(1);

                lblWeatherResult.Text = string.Format(
                    "{0}, {1} | Temp: {2}{3} | {4} | Humidity: {5}% | Wind: {6} {7}",
                    cityName, country, Math.Round(temp, 1), unitSymbol,
                    condition, humidity, wind, speedUnit);
            }
            catch (Exception ex)
            {
                lblWeatherResult.Text = "Error: " + ex.Message;
            }
        }

        // ASU Calendar

        protected void btnCalendar_Click(object sender, EventArgs e)
        {
            int max = 10;
            int.TryParse(txtCalendarMax.Text.Trim(), out max);

            var binding = new BasicHttpBinding(BasicHttpSecurityMode.Transport)
            { MaxReceivedMessageSize = 10485760 };
            var factory = new ChannelFactory<IAsuAcademicCalendarService>(
                binding, new EndpointAddress(AsuCalendarSvc));
            IAsuAcademicCalendarService channel = factory.CreateChannel();

            try
            {
                string[] lines = channel.NextAcademicHighlights(max);
                lblCalendarResult.Text = string.Join("<br/>",
                    lines.Select(line => Server.HtmlEncode(line)));
            }
            catch (Exception ex)
            {
                lblCalendarResult.Text = "Calendar error: " + ex.Message;
            }
            finally
            {
                // always close the channel, abort if close fails
                var com = channel as ICommunicationObject;
                if (com != null) { try { com.Close(); } catch { com.Abort(); } }
                try { factory.Close(); } catch { factory.Abort(); }
            }
        }

        // Nav Buttons

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Default.aspx");
        }

        protected void btnMember_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Member/Member.aspx");
        }

        protected void btnStaff_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Staff/Staff.aspx");
        }
    }
}