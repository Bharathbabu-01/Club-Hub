using System;
using System.Web.Security;
using System.Web.UI;
using System.Xml;
using HashLibrary;

namespace Club
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string loginType = rblLoginType.SelectedValue;

            if (username == "" || password == "")
            {
                lblMessage.Text = "Please enter username and password.";
                return;
            }

            // Hash the password using the DLL
            string hashedPassword = HashHelper.HashPassword(password);

            // Check the right XML file based on what they picked
            bool valid = false;
            if (loginType == "Member")
            {
                valid = CheckXmlLogin("~/App_Data/Member.xml", "Member",
                    username, hashedPassword);
            }
            else
            {
                valid = CheckXmlLogin("~/App_Data/staff.xml", "Staff",
                    username, hashedPassword);
            }

            if (valid)
            {
                // Store role in session so Member.aspx and Staff.aspx
                Session["Role"] = loginType;
                Session["Username"] = username;

                // Tell Forms Authentication this user is logged in.
                FormsAuthentication.SetAuthCookie(username, false);

                // If user was redirected here from a protected page, go back there.
                string returnUrl = Request.QueryString["ReturnUrl"];
                if (!string.IsNullOrEmpty(returnUrl))
                {
                    Response.Redirect(returnUrl);
                }
                else if (loginType == "Member")
                {
                    Response.Redirect("~/Member/Member.aspx");
                }
                else
                {
                    Response.Redirect("~/Staff/Staff.aspx");
                }
            }
            else
            {
                lblMessage.Text = "Wrong username or password.";
            }
        }

        private bool CheckXmlLogin(string virtualPath, string nodeName,
            string username, string hashedPassword)
        {
            string path = Server.MapPath(virtualPath);
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            XmlNodeList list = doc.SelectNodes("//" + nodeName);
            foreach (XmlNode node in list)
            {
                if (node["Username"].InnerText == username &&
                    node["Password"].InnerText == hashedPassword)
                {
                    return true;
                }
            }
            return false;
        }
    }
}