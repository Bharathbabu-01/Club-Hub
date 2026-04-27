using System;
using System.Web.UI;

namespace Club
{
    public partial class CaptchaControl : UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                GenerateNewCode();
            }
            else
            {
                if (Session["CaptchaCode"] != null)
                    lblCaptchaCode.Text = Session["CaptchaCode"].ToString();
                else
                    GenerateNewCode();
            }
        }

        private void GenerateNewCode()
        {
            string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            Random rng = new Random();
            string code = "";
            for (int i = 0; i < 5; i++)
                code = code + chars[rng.Next(chars.Length)];
            Session["CaptchaCode"] = code;
            lblCaptchaCode.Text = code;
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            GenerateNewCode();
            txtCaptchaInput.Text = "";
        }

        public bool IsCaptchaValid()
        {
            if (Session["CaptchaCode"] == null)
                return false;

            string entered = txtCaptchaInput.Text.Trim().ToUpper();
            string actual = Session["CaptchaCode"].ToString().ToUpper();
            bool match = (entered == actual);

            Session["CaptchaCode"] = null;
            GenerateNewCode();
            return match;
        }
    }
}