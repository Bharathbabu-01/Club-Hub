using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace Club
{
    public partial class Staff : Page
    {
        // reads one of our two auth cookies
        private string GetCookie(string name)
        {
            HttpCookie c = Request.Cookies[name];
            return c != null ? c.Value : null;
        }

        // null-safe XML child read — returns "" instead of crashing on missing nodes
        private static string T(XmlNode n, string tag)
        {
            XmlNode child = n[tag];
            return child != null ? child.InnerText : "";
        }

        // create a child element and append it in one line
        private static void Append(XmlDocument doc, XmlElement parent, string tag, string val)
        {
            XmlElement el = doc.CreateElement(tag);
            el.InnerText = val;
            parent.AppendChild(el);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            string role = Session["Role"] != null ? Session["Role"].ToString() : null;
            string user = Session["Username"] != null ? Session["Username"].ToString() : null;

            // kick anyone who isn't Staff back to login
            if (role == null || role != "Staff")
            {
                Response.Redirect("~/Login/Login.aspx");
                return;
            }

            lblWelcome.Text = "Logged in as Staff: " + user;

            // only runs on first load, not on button clicks
            if (!IsPostBack)
            {
                LoadClubs();
                LoadDropdown();
                LoadEvents();
            }
        }

        // Clubs

        private void LoadClubs()
        {
            string path = Server.MapPath("~/App_Data/Clubs.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            var rows = new List<ClubRow>();
            foreach (XmlNode c in doc.SelectNodes("//Club"))
            {
                XmlNode mn = c["Members"];
                int cnt = mn != null ? mn.ChildNodes.Count : 0;

                rows.Add(new ClubRow
                {
                    ClubId = T(c, "ClubId"),
                    Name = T(c, "Name"),
                    Description = T(c, "Description"),
                    CreatedBy = T(c, "CreatedBy"),
                    CreatedDate = T(c, "CreatedDate"),
                    MemberCount = cnt
                });
            }

            bool empty = rows.Count == 0;
            pnlNoClubs.Visible = empty;
            rptClubs.Visible = !empty;
            if (!empty) { rptClubs.DataSource = rows; rptClubs.DataBind(); }
        }

        // fills the "For Club" dropdown on the event creation form
        private void LoadDropdown()
        {
            string path = Server.MapPath("~/App_Data/Clubs.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            ddlClubForEvent.Items.Clear();
            foreach (XmlNode c in doc.SelectNodes("//Club"))
                ddlClubForEvent.Items.Add(new ListItem(T(c, "Name"), T(c, "ClubId")));
        }

        protected void btnCreateClub_Click(object sender, EventArgs e)
        {
            string name = txtClubName.Text.Trim();
            string desc = txtDescription.Text.Trim();

            if (name == "" || desc == "")
            { SetClubMsg("Fill in name and description.", false); return; }

            string path = Server.MapPath("~/App_Data/Clubs.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            XmlNodeList existing = doc.SelectNodes("//Club");

            // duplicate name check (case-insensitive)
            foreach (XmlNode c in existing)
                if (T(c, "Name").ToLower() == name.ToLower())
                { SetClubMsg("A club with that name already exists.", false); return; }

            // find the next available ID
            int next = 1;
            foreach (XmlNode c in existing)
            {
                int id;
                if (int.TryParse(T(c, "ClubId"), out id) && id >= next)
                    next = id + 1;
            }

            XmlNode root = doc.SelectSingleNode("//Clubs");
            XmlElement club = doc.CreateElement("Club");
            Append(doc, club, "ClubId", next.ToString());
            Append(doc, club, "Name", name);
            Append(doc, club, "Description", desc);
            Append(doc, club, "CreatedBy", Session["Username"] != null ? Session["Username"].ToString() : null);
            Append(doc, club, "CreatedDate", DateTime.Now.ToString("yyyy-MM-dd"));
            club.AppendChild(doc.CreateElement("Members"));
            root.AppendChild(club);
            doc.Save(path);

            SetClubMsg("Club created: " + name, true);
            txtClubName.Text = "";
            txtDescription.Text = "";

            LoadClubs();
            LoadDropdown();
            LoadEvents();
        }

        protected void rptClubs_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                string cid = e.CommandArgument.ToString();
                DeleteClub(cid);
                DeleteEventsForClub(cid);
                SetClubMsg("Club deleted.", true);
                LoadClubs();
                LoadDropdown();
                LoadEvents();
            }
        }

        private void DeleteClub(string clubId)
        {
            string path = Server.MapPath("~/App_Data/Clubs.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);
            XmlNode root = doc.SelectSingleNode("//Clubs");
            foreach (XmlNode c in doc.SelectNodes("//Club"))
                if (T(c, "ClubId") == clubId) { root.RemoveChild(c); doc.Save(path); return; }
        }

        private void DeleteEventsForClub(string clubId)
        {
            string path = Server.MapPath("~/App_Data/Events.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);
            XmlNode root = doc.SelectSingleNode("//Events");

            // collect first, then remove, because can't remove while iterating
            var rem = new List<XmlNode>();
            foreach (XmlNode ev in doc.SelectNodes("//Event"))
                if (T(ev, "ClubId") == clubId) rem.Add(ev);

            foreach (XmlNode ev in rem) root.RemoveChild(ev);
            if (rem.Count > 0) doc.Save(path);
        }

        // Events

        private void LoadEvents()
        {
            XmlDocument edoc = new XmlDocument();
            edoc.Load(Server.MapPath("~/App_Data/Events.xml"));

            XmlDocument cdoc = new XmlDocument();
            cdoc.Load(Server.MapPath("~/App_Data/Clubs.xml"));

            // build a quick ClubId -> ClubName lookup for the table
            var nameMap = new Dictionary<string, string>();
            foreach (XmlNode c in cdoc.SelectNodes("//Club"))
                nameMap[T(c, "ClubId")] = T(c, "Name");

            var rows = new List<EventRow>();
            foreach (XmlNode ev in edoc.SelectNodes("//Event"))
            {
                XmlNode an = ev["Attendees"];
                int cnt = an != null ? an.ChildNodes.Count : 0;
                string cid = T(ev, "ClubId");

                rows.Add(new EventRow
                {
                    EventId = T(ev, "EventId"),
                    ClubId = cid,
                    Name = T(ev, "Name"),
                    Description = T(ev, "Description"),
                    EventDate = T(ev, "EventDate"),
                    CreatedBy = T(ev, "CreatedBy"),
                    ClubName = nameMap.ContainsKey(cid) ? nameMap[cid] : "(unknown)",
                    AttendeeCount = cnt
                });
            }

            bool empty = rows.Count == 0;
            pnlNoEvents.Visible = empty;
            rptEvents.Visible = !empty;
            if (!empty) { rptEvents.DataSource = rows; rptEvents.DataBind(); }
        }

        protected void btnCreateEvent_Click(object sender, EventArgs e)
        {
            string name = txtEventName.Text.Trim();
            string desc = txtEventDescription.Text.Trim();
            string date = txtEventDate.Text.Trim();

            if (name == "" || desc == "" || date == "")
            { SetEventMsg("Fill in all event fields.", false); return; }

            if (ddlClubForEvent.Items.Count == 0)
            { SetEventMsg("Create a club first.", false); return; }

            string path = Server.MapPath("~/App_Data/Events.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            XmlNodeList existing = doc.SelectNodes("//Event");

            int next = 1;
            foreach (XmlNode ev in existing)
            {
                int id;
                if (int.TryParse(T(ev, "EventId"), out id) && id >= next)
                    next = id + 1;
            }

            XmlNode root = doc.SelectSingleNode("//Events");
            XmlElement evEl = doc.CreateElement("Event");
            Append(doc, evEl, "EventId", next.ToString());
            Append(doc, evEl, "ClubId", ddlClubForEvent.SelectedValue);
            Append(doc, evEl, "Name", name);
            Append(doc, evEl, "Description", desc);
            Append(doc, evEl, "EventDate", date);
            Append(doc, evEl, "CreatedBy", Session["Username"] != null ? Session["Username"].ToString() : null);
            evEl.AppendChild(doc.CreateElement("Attendees"));
            root.AppendChild(evEl);
            doc.Save(path);

            SetEventMsg("Event created: " + name, true);
            txtEventName.Text = txtEventDescription.Text = txtEventDate.Text = "";
            LoadEvents();
        }

        protected void rptEvents_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteEvent")
            {
                string path = Server.MapPath("~/App_Data/Events.xml");
                XmlDocument doc = new XmlDocument();
                doc.Load(path);
                XmlNode root = doc.SelectSingleNode("//Events");
                foreach (XmlNode ev in doc.SelectNodes("//Event"))
                    if (T(ev, "EventId") == e.CommandArgument.ToString())
                    { root.RemoveChild(ev); doc.Save(path); break; }

                SetEventMsg("Event deleted.", true);
                LoadEvents();
            }
        }

        // Nav Buttons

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

        private void SetClubMsg(string t, bool ok)
        {
            lblClubMessage.Text = t;
            lblClubMessage.ForeColor = ok ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }

        private void SetEventMsg(string t, bool ok)
        {
            lblEventMessage.Text = t;
            lblEventMessage.ForeColor = ok ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }

        // properties (not fields) so Eval() in the Repeater can find them via reflection
        public class ClubRow
        {
            public string ClubId { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public string CreatedBy { get; set; }
            public string CreatedDate { get; set; }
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
            public string CreatedBy { get; set; }
            public int AttendeeCount { get; set; }
        }
    }
}