using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace Club
{
    public partial class Member : Page
    {
        // reads one of our two auth cookies
        private string GetCookie(string name)
        {
            HttpCookie c = Request.Cookies[name];
            return c != null ? c.Value : null;
        }

        // null-safe XML child read - returns "" instead of crashing on missing nodes
        private static string T(XmlNode n, string tag)
        {
            XmlNode child = n[tag];
            return child != null ? child.InnerText : "";
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string role = Session["Role"] != null ? Session["Role"].ToString() : null;
            string user = Session["Username"] != null ? Session["Username"].ToString() : null;

            // kick anyone who isn't a Member back to login
            if (role == null || role != "Member")
            {
                Response.Redirect("~/Login/Login.aspx");
                return;
            }

            lblWelcome.Text = "Logged in as Member: " + user;

            // only runs on first load, not on button clicks
            if (!IsPostBack)
            {
                LoadClubs();
                LoadEvents();
            }
        }

        // Clubs

        private void LoadClubs()
        {
            string username = Session["Username"] != null ? Session["Username"].ToString() : null;
            XmlDocument doc = new XmlDocument();
            doc.Load(Server.MapPath("~/App_Data/Clubs.xml"));

            var rows = new List<ClubRow>();
            foreach (XmlNode c in doc.SelectNodes("//Club"))
            {
                int cnt = 0;
                bool isMember = false;
                XmlNode mn = c["Members"];
                if (mn != null)
                    foreach (XmlNode m in mn.ChildNodes)
                    { cnt++; if (m.InnerText == username) isMember = true; }

                rows.Add(new ClubRow
                {
                    ClubId = T(c, "ClubId"),
                    Name = T(c, "Name"),
                    Description = T(c, "Description"),
                    CreatedBy = T(c, "CreatedBy"),
                    MemberCount = cnt,
                    Action = isMember ? "Leave" : "Join"
                });
            }

            bool empty = rows.Count == 0;
            pnlNoClubs.Visible = empty;
            rptClubs.Visible = !empty;
            if (!empty) { rptClubs.DataSource = rows; rptClubs.DataBind(); }
        }

        protected void rptClubs_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string user = Session["Username"] != null ? Session["Username"].ToString() : null;
            string cid = e.CommandArgument.ToString();

            if (e.CommandName == "Join")
            {
                JoinClub(cid, user);
                lblClubMessage.Text = "You joined the club!";
            }
            else if (e.CommandName == "Leave")
            {
                LeaveClub(cid, user);
                RemoveRsvpsForClub(cid, user);  // clean up their RSVPs for this club too
                lblClubMessage.Text = "Left the club. Your RSVPs for its events were removed.";
            }

            LoadClubs();
            LoadEvents();
        }

        private void JoinClub(string clubId, string user)
        {
            string path = Server.MapPath("~/App_Data/Clubs.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            foreach (XmlNode c in doc.SelectNodes("//Club"))
                if (T(c, "ClubId") == clubId)
                {
                    XmlNode mn = c["Members"];
                    if (mn == null) { mn = doc.CreateElement("Members"); c.AppendChild(mn); }

                    // don't add the same person twice
                    foreach (XmlNode m in mn.ChildNodes)
                        if (m.InnerText == user) return;

                    XmlElement el = doc.CreateElement("MemberUsername");
                    el.InnerText = user;
                    mn.AppendChild(el);
                    doc.Save(path);
                    return;
                }
        }

        private void LeaveClub(string clubId, string user)
        {
            string path = Server.MapPath("~/App_Data/Clubs.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            foreach (XmlNode c in doc.SelectNodes("//Club"))
                if (T(c, "ClubId") == clubId)
                {
                    XmlNode mn = c["Members"];
                    if (mn == null) return;

                    XmlNode toRm = null;
                    foreach (XmlNode m in mn.ChildNodes)
                        if (m.InnerText == user) { toRm = m; break; }

                    if (toRm != null) { mn.RemoveChild(toRm); doc.Save(path); }
                    return;
                }
        }

        private void RemoveRsvpsForClub(string clubId, string user)
        {
            string path = Server.MapPath("~/App_Data/Events.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);
            bool changed = false;

            foreach (XmlNode ev in doc.SelectNodes("//Event"))
            {
                if (T(ev, "ClubId") != clubId) continue;
                XmlNode an = ev["Attendees"];
                if (an == null) continue;

                XmlNode toRm = null;
                foreach (XmlNode a in an.ChildNodes)
                    if (a.InnerText == user) { toRm = a; break; }

                if (toRm != null) { an.RemoveChild(toRm); changed = true; }
            }

            if (changed) doc.Save(path);
        }

        // Events
        // only shows events for clubs the user has actually joined

        private void LoadEvents()
        {
            string username = Session["Username"] != null ? Session["Username"].ToString() : null;

            XmlDocument cdoc = new XmlDocument();
            cdoc.Load(Server.MapPath("~/App_Data/Clubs.xml"));

            XmlDocument edoc = new XmlDocument();
            edoc.Load(Server.MapPath("~/App_Data/Events.xml"));

            var joined = new List<string>();
            var nameMap = new Dictionary<string, string>();

            foreach (XmlNode c in cdoc.SelectNodes("//Club"))
            {
                string cid = T(c, "ClubId");
                nameMap[cid] = T(c, "Name");
                XmlNode mn = c["Members"];
                if (mn != null)
                    foreach (XmlNode m in mn.ChildNodes)
                        if (m.InnerText == username) { joined.Add(cid); break; }
            }

            var rows = new List<EventRow>();
            foreach (XmlNode ev in edoc.SelectNodes("//Event"))
            {
                string cid = T(ev, "ClubId");
                if (!joined.Contains(cid)) continue;  // skip events for clubs they're not in

                int cnt = 0;
                bool attending = false;
                XmlNode an = ev["Attendees"];
                if (an != null)
                    foreach (XmlNode a in an.ChildNodes)
                    { cnt++; if (a.InnerText == username) attending = true; }

                rows.Add(new EventRow
                {
                    EventId = T(ev, "EventId"),
                    ClubId = cid,
                    ClubName = nameMap.ContainsKey(cid) ? nameMap[cid] : "(unknown)",
                    Name = T(ev, "Name"),
                    Description = T(ev, "Description"),
                    EventDate = T(ev, "EventDate"),
                    AttendeeCount = cnt,
                    RsvpStatus = attending ? "Yes" : "No",
                    Action = attending ? "Cancel" : "Attend"
                });
            }

            bool empty = rows.Count == 0;
            pnlNoEvents.Visible = empty;
            rptEvents.Visible = !empty;
            if (!empty) { rptEvents.DataSource = rows; rptEvents.DataBind(); }
        }

        protected void rptEvents_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string user = Session["Username"] != null ? Session["Username"].ToString() : null;
            string action = e.CommandName;
            string eventId = e.CommandArgument.ToString();
            string path = Server.MapPath("~/App_Data/Events.xml");

            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            foreach (XmlNode ev in doc.SelectNodes("//Event"))
            {
                if (T(ev, "EventId") != eventId) continue;

                XmlNode an = ev["Attendees"];
                if (an == null) { an = doc.CreateElement("Attendees"); ev.AppendChild(an); }

                if (action == "Attend")
                {
                    bool already = false;
                    foreach (XmlNode a in an.ChildNodes)
                        if (a.InnerText == user) { already = true; break; }

                    if (!already)
                    {
                        XmlElement el = doc.CreateElement("AttendeeUsername");
                        el.InnerText = user;
                        an.AppendChild(el);
                        doc.Save(path);
                    }
                    lblEventMessage.Text = already ? "Already attending." : "RSVP confirmed!";
                }
                else if (action == "Cancel")
                {
                    XmlNode toRm = null;
                    foreach (XmlNode a in an.ChildNodes)
                        if (a.InnerText == user) { toRm = a; break; }

                    if (toRm != null) { an.RemoveChild(toRm); doc.Save(path); }
                    lblEventMessage.Text = "RSVP canceled.";
                }
                break;
            }

            LoadEvents();
        }

        // Nav

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/ChangePassword/ChangePassword.aspx");
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            // expire both cookies by backdating them
            Response.Cookies.Add(new HttpCookie("ClubAuthUser") { Path = "/", Expires = DateTime.Now.AddDays(-1) });
            Response.Cookies.Add(new HttpCookie("ClubAuthRole") { Path = "/", Expires = DateTime.Now.AddDays(-1) });
            Response.Redirect("~/Default.aspx");
        }

        protected void btnHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Default.aspx");
        }

        // properties (not fields) so Eval() in the Repeater can find them via reflection
        public class ClubRow
        {
            public string ClubId { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public string CreatedBy { get; set; }
            public string Action { get; set; }
            public int MemberCount { get; set; }
        }

        public class EventRow
        {
            public string EventId { get; set; }
            public string ClubId { get; set; }
            public string ClubName { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public string EventDate { get; set; }
            public string RsvpStatus { get; set; }
            public string Action { get; set; }
            public int AttendeeCount { get; set; }
        }
    }
}