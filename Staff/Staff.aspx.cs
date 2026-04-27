using System;
using System.Collections.Generic;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace Club
{
    public partial class Staff : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Staff")
            {
                FormsAuthentication.SignOut();
                Session.Clear();
                Response.Redirect("~/Login/Login.aspx");
                return;
            }

            lblWelcome.Text = "Logged in as Staff: " + Session["Username"].ToString();

            if (!IsPostBack)
            {
                LoadClubs();
                LoadClubsIntoDropdown();
                LoadEvents();
            }
        }

        private void LoadClubs()
        {
            string path = Server.MapPath("~/App_Data/Clubs.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            List<ClubRow> rows = new List<ClubRow>();
            foreach (XmlNode club in doc.SelectNodes("//Club"))
            {
                ClubRow row = new ClubRow();
                row.ClubId = club["ClubId"].InnerText;
                row.Name = club["Name"].InnerText;
                row.Description = club["Description"].InnerText;
                row.CreatedBy = club["CreatedBy"].InnerText;
                row.CreatedDate = club["CreatedDate"].InnerText;

                XmlNode membersNode = club["Members"];
                row.MemberCount = membersNode != null ? membersNode.ChildNodes.Count : 0;
                rows.Add(row);
            }

            if (rows.Count == 0)
            {
                pnlNoClubs.Visible = true;
                rptClubs.Visible = false;
            }
            else
            {
                pnlNoClubs.Visible = false;
                rptClubs.Visible = true;
                rptClubs.DataSource = rows;
                rptClubs.DataBind();
            }
        }

        private void LoadClubsIntoDropdown()
        {
            string path = Server.MapPath("~/App_Data/Clubs.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            ddlClubForEvent.Items.Clear();
            foreach (XmlNode club in doc.SelectNodes("//Club"))
                ddlClubForEvent.Items.Add(new ListItem(club["Name"].InnerText, club["ClubId"].InnerText));
        }

        protected void btnCreateClub_Click(object sender, EventArgs e)
        {
            string name = txtClubName.Text.Trim();
            string description = txtDescription.Text.Trim();

            if (name == "" || description == "")
            {
                lblClubMessage.Text = "Please enter both a club name and description.";
                lblClubMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            string path = Server.MapPath("~/App_Data/Clubs.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            XmlNodeList existingClubs = doc.SelectNodes("//Club");
            foreach (XmlNode c in existingClubs)
            {
                if (c["Name"].InnerText.ToLower() == name.ToLower())
                {
                    lblClubMessage.Text = "A club with that name already exists.";
                    lblClubMessage.ForeColor = System.Drawing.Color.Red;
                    return;
                }
            }

            int nextId = 1;
            foreach (XmlNode c in existingClubs)
            {
                int existingId;
                if (int.TryParse(c["ClubId"].InnerText, out existingId))
                    if (existingId >= nextId) nextId = existingId + 1;
            }

            XmlNode root = doc.SelectSingleNode("//Clubs");
            XmlElement club = doc.CreateElement("Club");

            XmlElement idEl = doc.CreateElement("ClubId"); idEl.InnerText = nextId.ToString(); club.AppendChild(idEl);
            XmlElement nameEl = doc.CreateElement("Name"); nameEl.InnerText = name; club.AppendChild(nameEl);
            XmlElement descEl = doc.CreateElement("Description"); descEl.InnerText = description; club.AppendChild(descEl);
            XmlElement createdByEl = doc.CreateElement("CreatedBy"); createdByEl.InnerText = Session["Username"].ToString(); club.AppendChild(createdByEl);
            XmlElement createdDateEl = doc.CreateElement("CreatedDate"); createdDateEl.InnerText = DateTime.Now.ToString("yyyy-MM-dd"); club.AppendChild(createdDateEl);
            club.AppendChild(doc.CreateElement("Members"));

            root.AppendChild(club);
            doc.Save(path);

            lblClubMessage.Text = "Club created! Name: " + name;
            lblClubMessage.ForeColor = System.Drawing.Color.Green;
            txtClubName.Text = "";
            txtDescription.Text = "";

            LoadClubs();
            LoadClubsIntoDropdown();
            LoadEvents();
        }

        protected void rptClubs_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                string clubId = e.CommandArgument.ToString();
                DeleteClub(clubId);
                DeleteEventsForClub(clubId);
                lblClubMessage.Text = "Club deleted.";
                lblClubMessage.ForeColor = System.Drawing.Color.Blue;
                LoadClubs();
                LoadClubsIntoDropdown();
                LoadEvents();
            }
        }

        private void DeleteClub(string clubId)
        {
            string path = Server.MapPath("~/App_Data/Clubs.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);
            XmlNode root = doc.SelectSingleNode("//Clubs");
            foreach (XmlNode club in doc.SelectNodes("//Club"))
                if (club["ClubId"].InnerText == clubId) { root.RemoveChild(club); doc.Save(path); return; }
        }

        private void DeleteEventsForClub(string clubId)
        {
            string path = Server.MapPath("~/App_Data/Events.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);
            XmlNode root = doc.SelectSingleNode("//Events");
            List<XmlNode> toRemove = new List<XmlNode>();
            foreach (XmlNode ev in doc.SelectNodes("//Event"))
                if (ev["ClubId"].InnerText == clubId) toRemove.Add(ev);
            foreach (XmlNode ev in toRemove) root.RemoveChild(ev);
            if (toRemove.Count > 0) doc.Save(path);
        }

        private void LoadEvents()
        {
            XmlDocument eventsDoc = new XmlDocument();
            eventsDoc.Load(Server.MapPath("~/App_Data/Events.xml"));
            XmlDocument clubsDoc = new XmlDocument();
            clubsDoc.Load(Server.MapPath("~/App_Data/Clubs.xml"));

            Dictionary<string, string> clubNameMap = new Dictionary<string, string>();
            foreach (XmlNode c in clubsDoc.SelectNodes("//Club"))
                clubNameMap[c["ClubId"].InnerText] = c["Name"].InnerText;

            List<EventRow> rows = new List<EventRow>();
            foreach (XmlNode ev in eventsDoc.SelectNodes("//Event"))
            {
                EventRow row = new EventRow();
                row.EventId = ev["EventId"].InnerText;
                row.ClubId = ev["ClubId"].InnerText;
                row.Name = ev["Name"].InnerText;
                row.EventDate = ev["EventDate"].InnerText;
                row.Description = ev["Description"].InnerText;
                row.CreatedBy = ev["CreatedBy"].InnerText;
                row.ClubName = clubNameMap.ContainsKey(row.ClubId) ? clubNameMap[row.ClubId] : "(unknown)";

                XmlNode attendeesNode = ev["Attendees"];
                row.AttendeeCount = attendeesNode != null ? attendeesNode.ChildNodes.Count : 0;
                rows.Add(row);
            }

            if (rows.Count == 0)
            {
                pnlNoEvents.Visible = true;
                rptEvents.Visible = false;
            }
            else
            {
                pnlNoEvents.Visible = false;
                rptEvents.Visible = true;
                rptEvents.DataSource = rows;
                rptEvents.DataBind();
            }
        }

        protected void btnCreateEvent_Click(object sender, EventArgs e)
        {
            string name = txtEventName.Text.Trim();
            string description = txtEventDescription.Text.Trim();
            string eventDate = txtEventDate.Text.Trim();

            if (name == "" || description == "" || eventDate == "")
            {
                lblEventMessage.Text = "Please fill in all event fields.";
                lblEventMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (ddlClubForEvent.SelectedValue == "")
            {
                lblEventMessage.Text = "Please create a club first before adding events.";
                lblEventMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            string clubId = ddlClubForEvent.SelectedValue;
            string path = Server.MapPath("~/App_Data/Events.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            XmlNodeList existingEvents = doc.SelectNodes("//Event");
            int nextId = 1;
            foreach (XmlNode ev in existingEvents)
            {
                int existingId;
                if (int.TryParse(ev["EventId"].InnerText, out existingId))
                    if (existingId >= nextId) nextId = existingId + 1;
            }

            XmlNode root = doc.SelectSingleNode("//Events");
            XmlElement evEl = doc.CreateElement("Event");

            XmlElement idEl = doc.CreateElement("EventId"); idEl.InnerText = nextId.ToString(); evEl.AppendChild(idEl);
            XmlElement clubIdEl = doc.CreateElement("ClubId"); clubIdEl.InnerText = clubId; evEl.AppendChild(clubIdEl);
            XmlElement nameEl = doc.CreateElement("Name"); nameEl.InnerText = name; evEl.AppendChild(nameEl);
            XmlElement descEl = doc.CreateElement("Description"); descEl.InnerText = description; evEl.AppendChild(descEl);
            XmlElement dateEl = doc.CreateElement("EventDate"); dateEl.InnerText = eventDate; evEl.AppendChild(dateEl);
            XmlElement createdByEl = doc.CreateElement("CreatedBy"); createdByEl.InnerText = Session["Username"].ToString(); evEl.AppendChild(createdByEl);
            evEl.AppendChild(doc.CreateElement("Attendees"));

            root.AppendChild(evEl);
            doc.Save(path);

            lblEventMessage.Text = "Event created! Name: " + name;
            lblEventMessage.ForeColor = System.Drawing.Color.Green;
            txtEventName.Text = "";
            txtEventDescription.Text = "";
            txtEventDate.Text = "";
            LoadEvents();
        }

        protected void rptEvents_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteEvent")
            {
                DeleteEvent(e.CommandArgument.ToString());
                lblEventMessage.Text = "Event deleted.";
                lblEventMessage.ForeColor = System.Drawing.Color.Blue;
                LoadEvents();
            }
        }

        private void DeleteEvent(string eventId)
        {
            string path = Server.MapPath("~/App_Data/Events.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);
            XmlNode root = doc.SelectSingleNode("//Events");
            foreach (XmlNode ev in doc.SelectNodes("//Event"))
                if (ev["EventId"].InnerText == eventId) { root.RemoveChild(ev); doc.Save(path); return; }
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/ChangePassword/ChangePassword.aspx");
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Default.aspx");
        }

        protected void btnHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Default.aspx");
        }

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