using System;
using System.Web.UI;
using System.Xml;
using HashLibrary;

namespace Club
{
    public partial class ChangePassword : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Username"] != null && Session["Role"] != null)
                lblWhoAmI.Text = "Logged in as: " + Session["Username"] + " (" + Session["Role"] + ")";
        }

        protected void btnChange_Click(object sender, EventArgs e)
        {
            if (Session["Username"] == null || Session["Role"] == null)
            {
                SetMsg("Your session expired. Please login again.", false);
                return;
            }

            string current = txtCurrentPassword.Text;
            string newPass = txtNewPassword.Text;
            string confirm = txtConfirmPassword.Text;

            if (current == "" || newPass == "" || confirm == "")
            { SetMsg("Please fill in all fields.", false); return; }

            if (newPass != confirm)
            { SetMsg("New passwords do not match.", false); return; }

            if (current == newPass)
            { SetMsg("New password must be different from current password.", false); return; }

            string username = Session["Username"].ToString();
            string role = Session["Role"].ToString();

            // pick the right file based on whether they're a Member or Staff
            string xmlPath, nodeName;
            if (role == "Member") { xmlPath = "~/App_Data/Member.xml"; nodeName = "Member"; }
            else { xmlPath = "~/App_Data/staff.xml"; nodeName = "Staff"; }

            bool changed = UpdateXml(xmlPath, nodeName, username,
                HashHelper.HashPassword(current),
                HashHelper.HashPassword(newPass));

            if (changed)
            {
                SetMsg("Password changed successfully!", true);
                txtCurrentPassword.Text = txtNewPassword.Text = txtConfirmPassword.Text = "";
            }
            else
            {
                SetMsg("Current password is wrong.", false);
            }
        }

        // finds the matching row, checks the old hash, writes the new one
        private bool UpdateXml(string virtualPath, string nodeName,
            string username, string oldHash, string newHash)
        {
            string path = Server.MapPath(virtualPath);
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            foreach (XmlNode node in doc.SelectNodes("//" + nodeName))
            {
                if (node["Username"].InnerText == username &&
                    node["Password"].InnerText == oldHash)
                {
                    node["Password"].InnerText = newHash;
                    doc.Save(path);
                    return true;
                }
            }
            return false;
        }

        private void SetMsg(string text, bool ok)
        {
            lblMessage.Text = text;
            lblMessage.ForeColor = ok ? System.Drawing.Color.Green : System.Drawing.Color.Red;
        }
    }
}