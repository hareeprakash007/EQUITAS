using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data.SqlClient;
using System.Data.OracleClient;
using System.Data;
using Recon_TaskOperations;
using Recon_Common;
using OtpDotNet;

namespace StarRecon
{
    public partial class SystemAdminAuth : System.Web.UI.Page
    {
        BL_Config_Hardware objHardwareConfig = new BL_Config_Hardware();
        Recon_Common.Login objLog = new Recon_Common.Login(HttpContext.Current.Session);
        public string Screen_Name = "System Admin Auth Configuration";
        public string beforeLoginLog = string.Empty;
        public static bool EditFlag;
        string Msg = string.Empty;
        public bool isSuperAdminAuthenticated = false;

        BL_Config_Hardware.HardwareConfig _hardwareConfig = new BL_Config_Hardware.HardwareConfig();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                beforeLoginLog = Request.PhysicalApplicationPath + "Log\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy~") + "B4Logon.txt";

                isSuperAdminAuthenticated = (Session["IsSuperAdmin_Auth"] != null);

                if (!IsPostBack)
                {
                   
                    objHardwareConfig.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "General Configuration", "GenConfig:-General Configuration Screen");

                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objHardwareConfig.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
            
        }
        protected void btnVerify_Click(object sender, EventArgs e)
        {
            try
            {
                var base32Bytes = Base32Encoding.ToBytes("64D3MC57H6X2UWYPMNNJ6KDLGN232Y5H");
                var totp = new Totp(base32Bytes, totpSize: 6);
                var totpCode = totp.ComputeTotp(DateTime.UtcNow);

                if (txtOtpCode.Text == totpCode)
                {
                    Session["IsSuperAdmin_Auth"] = "YES";
                    isSuperAdminAuthenticated = (Session["IsSuperAdmin_Auth"] != null);
                    ShowMsg("OTP verified successfully!");

                    string urlPathQuery = HttpContext.Current.Request.Url.AbsoluteUri;
                    Uri myUri = new Uri(urlPathQuery);
                    string redirect_url = HttpUtility.ParseQueryString(myUri.Query).Get("redirect_url");

                    if (redirect_url!=null)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyRedirect", "window.location.href='" + redirect_url + "';", true);
                    }
                }
                else
                {
                    ShowMsg("Invalid OTP!");
                }
            }

            catch (Exception ex)
            {
                objHardwareConfig.Write("GenConfig:- Exception: " + ex.Message + "", Session["LogFileName"].ToString());
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + ex.Message.ToString() + "');", true);
            }
        }

        protected void btnExit_Click(object sender, EventArgs e)
        {
            try
            {
                Session["IsSuperAdmin_Auth"] = null;
                isSuperAdminAuthenticated = (Session["IsSuperAdmin_Auth"] != null);
                ShowMsg("System Admin Authentication expired successfully!");
            }

            catch (Exception ex)
            {
                objHardwareConfig.Write("GenConfig:- Exception: " + ex.Message + "", Session["LogFileName"].ToString());
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + ex.Message.ToString() + "');", true);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                objHardwareConfig.Write("GenConfig:- Oracle Connection Open", Session["LogFileName"].ToString());
                //Clear();
                Response.Redirect("Recon.aspx", false);
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objHardwareConfig.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
    }
}