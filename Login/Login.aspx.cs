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

            string hashedPassword = HashHelper.HashPassword(password);

            bool valid = false;
            if (loginType == "Member")
                valid = CheckXmlLogin("~/App_Data/Member.xml", "Member", username, hashedPassword);
            else
                valid = CheckXmlLogin("~/App_Data/staff.xml", "Staff", username, hashedPassword);

            if (valid)
            {
                // keep the role in session so the dashboard pages know who's logged in
                Session["Role"] = loginType;
                Session["Username"] = username;
                FormsAuthentication.SetAuthCookie(username, false);

                // go back to wherever they were trying to reach, or the right dashboard
                string returnUrl = Request.QueryString["ReturnUrl"];
                if (!string.IsNullOrEmpty(returnUrl))
                    Response.Redirect(returnUrl);
                else if (loginType == "Member")
                    Response.Redirect("~/Member/Member.aspx");
                else
                    Response.Redirect("~/Staff/Staff.aspx");
            }
            else
            {
                lblMessage.Text = "Wrong username or password.";
            }
        }

        // walks the XML file and checks if username + hashed password match any row
        private bool CheckXmlLogin(string virtualPath, string nodeName,
            string username, string hashedPassword)
        {
            string path = Server.MapPath(virtualPath);
            XmlDocument doc = new XmlDocument();
            doc.Load(path);

            foreach (XmlNode node in doc.SelectNodes("//" + nodeName))
            {
                if (node["Username"].InnerText == username &&
                    node["Password"].InnerText == hashedPassword)
                    return true;
            }
            return false;
        }
    }
}