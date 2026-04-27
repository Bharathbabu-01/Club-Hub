using System;
using System.Collections.Generic;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace Club
{
    public partial class Member : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Member")
            {
                FormsAuthentication.SignOut();
                Session.Clear();
                Response.Redirect("~/Login/Login.aspx");
                return;
            }

            lblWelcome.Text = "Logged in as Member: " + Session["Username"].ToString();

            if (!IsPostBack)
            {
                LoadClubs();
                LoadEvents();
            }
        }

        private void LoadClubs()
        {
            string username = Session["Username"].ToString();
            string path = Server.MapPath("~/App_Data/Clubs.xml");

            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            XmlNodeList clubNodes = doc.SelectNodes("//Club");

            List<ClubRow> rows = new List<ClubRow>();
            foreach (XmlNode club in clubNodes)
            {
                string clubId = club["ClubId"].InnerText;
                string name = club["Name"].InnerText;
                string description = club["Description"].InnerText;
                string createdBy = club["CreatedBy"].InnerText;

                XmlNode membersNode = club["Members"];
                int memberCount = 0;
                bool userIsMember = false;
                if (membersNode != null)
                {
                    foreach (XmlNode m in membersNode.ChildNodes)
                    {
                        memberCount++;
                        if (m.InnerText == username)
                            userIsMember = true;
                    }
                }

                ClubRow row = new ClubRow();
                row.ClubId = clubId;
                row.Name = name;
                row.Description = description;
                row.CreatedBy = createdBy;
                row.MemberCount = memberCount;
                row.Action = userIsMember ? "Leave" : "Join";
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

        protected void rptClubs_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string action = e.CommandName;
            string clubId = e.CommandArgument.ToString();
            string username = Session["Username"].ToString();

            if (action == "Join")
            {
                JoinClub(clubId, username);
                lblClubMessage.Text = "You joined the club!";
            }
            else if (action == "Leave")
            {
                LeaveClub(clubId, username);
                RemoveUserRsvpsForClub(clubId, username);
                lblClubMessage.Text = "You left the club. Your RSVPs for that club's events were removed.";
            }

            LoadClubs();
            LoadEvents();
        }

        private void JoinClub(string clubId, string username)
        {
            string path = Server.MapPath("~/App_Data/Clubs.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            foreach (XmlNode club in doc.SelectNodes("//Club"))
            {
                if (club["ClubId"].InnerText == clubId)
                {
                    XmlNode membersNode = club["Members"];
                    if (membersNode == null)
                    {
                        membersNode = doc.CreateElement("Members");
                        club.AppendChild(membersNode);
                    }
                    foreach (XmlNode m in membersNode.ChildNodes)
                        if (m.InnerText == username) return;

                    XmlElement newMember = doc.CreateElement("MemberUsername");
                    newMember.InnerText = username;
                    membersNode.AppendChild(newMember);
                    doc.Save(path);
                    return;
                }
            }
        }

        private void LeaveClub(string clubId, string username)
        {
            string path = Server.MapPath("~/App_Data/Clubs.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            foreach (XmlNode club in doc.SelectNodes("//Club"))
            {
                if (club["ClubId"].InnerText == clubId)
                {
                    XmlNode membersNode = club["Members"];
                    if (membersNode == null) return;

                    XmlNode toRemove = null;
                    foreach (XmlNode m in membersNode.ChildNodes)
                        if (m.InnerText == username) { toRemove = m; break; }

                    if (toRemove != null) { membersNode.RemoveChild(toRemove); doc.Save(path); }
                    return;
                }
            }
        }

        private void RemoveUserRsvpsForClub(string clubId, string username)
        {
            string path = Server.MapPath("~/App_Data/Events.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);
            bool changed = false;

            foreach (XmlNode ev in doc.SelectNodes("//Event"))
            {
                if (ev["ClubId"].InnerText != clubId) continue;
                XmlNode attendeesNode = ev["Attendees"];
                if (attendeesNode == null) continue;

                XmlNode toRemove = null;
                foreach (XmlNode att in attendeesNode.ChildNodes)
                    if (att.InnerText == username) { toRemove = att; break; }

                if (toRemove != null) { attendeesNode.RemoveChild(toRemove); changed = true; }
            }
            if (changed) doc.Save(path);
        }

        private void LoadEvents()
        {
            string username = Session["Username"].ToString();

            XmlDocument clubsDoc = new XmlDocument();
            clubsDoc.Load(Server.MapPath("~/App_Data/Clubs.xml"));

            XmlDocument eventsDoc = new XmlDocument();
            eventsDoc.Load(Server.MapPath("~/App_Data/Events.xml"));

            HashSet<string> joinedClubIds = new HashSet<string>();
            Dictionary<string, string> clubNameMap = new Dictionary<string, string>();

            foreach (XmlNode club in clubsDoc.SelectNodes("//Club"))
            {
                string clubId = club["ClubId"].InnerText;
                clubNameMap[clubId] = club["Name"].InnerText;

                XmlNode membersNode = club["Members"];
                if (membersNode != null)
                    foreach (XmlNode m in membersNode.ChildNodes)
                        if (m.InnerText == username) { joinedClubIds.Add(clubId); break; }
            }

            List<EventRow> rows = new List<EventRow>();
            foreach (XmlNode ev in eventsDoc.SelectNodes("//Event"))
            {
                string clubId = ev["ClubId"].InnerText;
                if (!joinedClubIds.Contains(clubId)) continue;

                EventRow row = new EventRow();
                row.EventId = ev["EventId"].InnerText;
                row.ClubId = clubId;
                row.ClubName = clubNameMap.ContainsKey(clubId) ? clubNameMap[clubId] : "(unknown)";
                row.Name = ev["Name"].InnerText;
                row.Description = ev["Description"].InnerText;
                row.EventDate = ev["EventDate"].InnerText;

                XmlNode attendeesNode = ev["Attendees"];
                int count = 0; bool userAttending = false;
                if (attendeesNode != null)
                    foreach (XmlNode att in attendeesNode.ChildNodes)
                    { count++; if (att.InnerText == username) userAttending = true; }

                row.AttendeeCount = count;
                row.RsvpStatus = userAttending ? "Yes" : "No";
                row.Action = userAttending ? "Cancel" : "Attend";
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

        protected void rptEvents_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string action = e.CommandName;
            string eventId = e.CommandArgument.ToString();
            string username = Session["Username"].ToString();

            if (action == "Attend")
            {
                AttendEvent(eventId, username);
                lblEventMessage.Text = "RSVP confirmed - you are attending.";
            }
            else if (action == "Cancel")
            {
                CancelEventRsvp(eventId, username);
                lblEventMessage.Text = "RSVP canceled - you are no longer attending.";
            }
            LoadEvents();
        }

        private void AttendEvent(string eventId, string username)
        {
            string path = Server.MapPath("~/App_Data/Events.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            foreach (XmlNode ev in doc.SelectNodes("//Event"))
            {
                if (ev["EventId"].InnerText == eventId)
                {
                    XmlNode attendeesNode = ev["Attendees"];
                    if (attendeesNode == null)
                    {
                        attendeesNode = doc.CreateElement("Attendees");
                        ev.AppendChild(attendeesNode);
                    }
                    foreach (XmlNode att in attendeesNode.ChildNodes)
                        if (att.InnerText == username) return;

                    XmlElement newAtt = doc.CreateElement("AttendeeUsername");
                    newAtt.InnerText = username;
                    attendeesNode.AppendChild(newAtt);
                    doc.Save(path);
                    return;
                }
            }
        }

        private void CancelEventRsvp(string eventId, string username)
        {
            string path = Server.MapPath("~/App_Data/Events.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            foreach (XmlNode ev in doc.SelectNodes("//Event"))
            {
                if (ev["EventId"].InnerText == eventId)
                {
                    XmlNode attendeesNode = ev["Attendees"];
                    if (attendeesNode == null) return;

                    XmlNode toRemove = null;
                    foreach (XmlNode att in attendeesNode.ChildNodes)
                        if (att.InnerText == username) { toRemove = att; break; }

                    if (toRemove != null) { attendeesNode.RemoveChild(toRemove); doc.Save(path); }
                    return;
                }
            }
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
            public int MemberCount { get; set; }
            public string Action { get; set; }
        }

        public class EventRow
        {
            public string EventId { get; set; }
            public string ClubId { get; set; }
            public string ClubName { get; set; }
            public string Name { get; set; }
            public string Description { get; set; }
            public string EventDate { get; set; }
            public int AttendeeCount { get; set; }
            public string RsvpStatus { get; set; }
            public string Action { get; set; }
        }
    }
}