using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;

namespace Club
{
    public class Global : System.Web.HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            // initialize the shared counters when the app first boots
            Application["VisitorCount"] = 0;
            Application["StartTime"] = DateTime.Now.ToString();
        }

        void Session_Start(object sender, EventArgs e)
        {
            // bump the visitor count each time a new browser session starts
            Application.Lock();
            Application["VisitorCount"] = (int)Application["VisitorCount"] + 1;
            Application.UnLock();
        }

        void Application_End(object sender, EventArgs e)
        {
            // nothing to clean up
        }
    }
}