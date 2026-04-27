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
                lblWhoAmI.Text = "Logged in as: " + Session["Username"].ToString() +
                    " (" + Session["Role"].ToString() + ")";
        }

        protected void btnChange_Click(object sender, EventArgs e)
        {
            if (Session["Username"] == null || Session["Role"] == null)
            {
                lblMessage.Text = "Your session expired. Please login again.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            string current = txtCurrentPassword.Text;
            string newPass = txtNewPassword.Text;
            string confirm = txtConfirmPassword.Text;

            if (current == "" || newPass == "" || confirm == "")
            {
                lblMessage.Text = "Please fill in all fields.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (newPass != confirm)
            {
                lblMessage.Text = "New passwords do not match.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (current == newPass)
            {
                lblMessage.Text = "New password must be different from current password.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            string username = Session["Username"].ToString();
            string role = Session["Role"].ToString();

            string xmlPath, nodeName;
            if (role == "Member") { xmlPath = "~/App_Data/Member.xml"; nodeName = "Member"; }
            else { xmlPath = "~/App_Data/staff.xml"; nodeName = "Staff"; }

            string hashedCurrent = HashHelper.HashPassword(current);
            string hashedNew = HashHelper.HashPassword(newPass);

            bool changed = ChangePasswordInXml(xmlPath, nodeName, username, hashedCurrent, hashedNew);

            if (changed)
            {
                lblMessage.Text = "Password changed successfully!";
                lblMessage.ForeColor = System.Drawing.Color.Green;
                txtCurrentPassword.Text = "";
                txtNewPassword.Text = "";
                txtConfirmPassword.Text = "";
            }
            else
            {
                lblMessage.Text = "Current password is wrong.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        private bool ChangePasswordInXml(string virtualPath, string nodeName,
            string username, string hashedCurrent, string hashedNew)
        {
            string path = Server.MapPath(virtualPath);
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            foreach (XmlNode node in doc.SelectNodes("//" + nodeName))
            {
                if (node["Username"].InnerText == username &&
                    node["Password"].InnerText == hashedCurrent)
                {
                    node["Password"].InnerText = hashedNew;
                    doc.Save(path);
                    return true;
                }
            }
            return false;
        }
    }
}