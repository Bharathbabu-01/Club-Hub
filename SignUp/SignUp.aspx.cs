using System;
using System.Web.UI;
using System.Xml;
using HashLibrary;

namespace Club
{
    public partial class SignUp : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSignUp_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirmPassword.Text;

            // Check all fields filled
            if (username == "" || password == "" || confirm == "")
            {
                lblMessage.Text = "Please fill in all fields.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            // Check passwords match
            if (password != confirm)
            {
                lblMessage.Text = "Passwords do not match.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            // Check CAPTCHA
            bool captchaOk = CaptchaControl1.IsCaptchaValid();
            if (!captchaOk)
            {
                lblMessage.Text = "Wrong CAPTCHA code. Please try again.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            // Check if username already exists in Member.xml
            if (UsernameExists(username))
            {
                lblMessage.Text = "That username is already taken. Please pick another.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            // Hash the password using the DLL
            string hashedPassword = HashHelper.HashPassword(password);

            // Save the new member into Member.xml
            SaveNewMember(username, hashedPassword);

            lblMessage.Text = "Sign up done! You can now login.";
            lblMessage.ForeColor = System.Drawing.Color.Green;

            // Clear form
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
        }

        // Helper - checks if a username is already in Member.xml
        private bool UsernameExists(string username)
        {
            string path = Server.MapPath("~/App_Data/Member.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            XmlNodeList list = doc.SelectNodes("//Member");
            foreach (XmlNode node in list)
            {
                if (node["Username"].InnerText == username)
                {
                    return true;
                }
            }
            return false;
        }

        // Helper - writes a new Member node into Member.xml
        private void SaveNewMember(string username, string hashedPassword)
        {
            string path = Server.MapPath("~/App_Data/Member.xml");
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            XmlNode root = doc.SelectSingleNode("//Members");

            XmlElement member = doc.CreateElement("Member");

            XmlElement user = doc.CreateElement("Username");
            user.InnerText = username;
            member.AppendChild(user);

            XmlElement pass = doc.CreateElement("Password");
            pass.InnerText = hashedPassword;
            member.AppendChild(pass);

            root.AppendChild(member);
            doc.Save(path);
        }
    }
}