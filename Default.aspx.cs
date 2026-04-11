using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Club
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            lblVisitors.Text = "Total visitors: " + Application["VisitorCount"].ToString();
            lblStartTime.Text = "Application started at: " + Application["StartTime"].ToString();

            if (Request.Cookies["MyVisit"] != null)
            {
                string last = Request.Cookies["MyVisit"]["LastVisit"];
                lblCookie.Text = "Welcome back! Last visit: " + last;
            }
            else
            {
                lblCookie.Text = "This is your first visit.";
            }
        }

        protected void btnSaveCookie_Click(object sender, EventArgs e)
        {
            HttpCookie cookie = new HttpCookie("MyVisit");
            cookie["LastVisit"] = DateTime.Now.ToString();
            cookie.Expires = DateTime.Now.AddDays(7);
            Response.Cookies.Add(cookie);
            lblCookie.Text = "Cookie saved! Visit time: " + DateTime.Now.ToString();
        }

        protected void btnFilter_Click(object sender, EventArgs e)
        {
            WordFilterRef.WordFilterServiceClient client = new WordFilterRef.WordFilterServiceClient();
            string result = client.FilterText(txtInput.Text);
            lblResult.Text = "Filtered text: " + result;
        }

        protected void btnCheck_Click(object sender, EventArgs e)
        {
            WordFilterRef.WordFilterServiceClient client = new WordFilterRef.WordFilterServiceClient();
            bool clean = client.IsTextClean(txtInput.Text);
            if (clean)
            {
                lblResult.Text = "Text is clean!";
            }

            else
            {
                lblResult.Text = "Text contains inappropriate words.";
            }
        }

            protected void btnBanned_Click(object sender, EventArgs e)
        {
            WordFilterRef.WordFilterServiceClient client = new WordFilterRef.WordFilterServiceClient();
            string[] words = client.GetBannedWords();
            lblResult.Text = "Banned words: " + string.Join(", ", words);
        }

        protected void btnMember_Click(object sender, EventArgs e)
        {
            Response.Redirect("Member.aspx");
        }

        protected void btnStaff_Click(object sender, EventArgs e)
        {
            Response.Redirect("Staff.aspx");
        }
        }
    }
