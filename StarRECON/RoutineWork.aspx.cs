using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Common;

namespace StarRECON
{
    public partial class RoutineWork : System.Web.UI.Page
    {
        BL_MasterPage objMaster = new BL_MasterPage();
        ActivityLog aLog=new ActivityLog();
        protected void Page_Load(object sender, EventArgs e)
        {
            string iAmAlive = "true";   //  session expired completely or not
            string iAmGone = "false";   //  tab session ended or not
            string value = string.Empty;
            if (Request.Cookies["AuthToken"] != null)
            {
                value = Request.Cookies["AuthToken"].Value;
            }
            if (Session["AuthToken"] == null)
            {
                iAmAlive = "false";
                iAmGone = "true";
                goto JumpMeHere;
            }
            if (Session["AuthToken"].ToString() == value)
            {
            }
            else if (value == "")
            {
                checksession();
                iAmAlive = "false";
                iAmGone = "true";
                goto JumpMeHere;
            }
            else if (value == "null" || value == "Null")
            {
                checksession();
                iAmAlive = "false";
                iAmGone = "true";
                goto JumpMeHere;
            }
            else
            {
                checksession();
                iAmAlive = "false";
                iAmGone = "true";
                goto JumpMeHere;
            }
            string ses = string.Empty;
            string tabID = string.Empty;
            ses = objMaster.GetSessionID();
            tabID = objMaster.GetCurrTabID();
         
            if (ses != "" && tabID != "")
            {
                if (ses != Session.SessionID.ToString())
                {
                    iAmAlive = "false";
                    iAmGone = "true";
                    goto JumpMeHere;
                }
                //if (Request.Cookies["SR_BTID"] != null)
                //{
                //    string starRecon_BrowserTabID = Request.Cookies["SR_BTID"].Value;
                //    if (tabID != starRecon_BrowserTabID)
                //    {
                //        iAmAlive = "true";
                //        iAmGone = "true";
                //        goto JumpMeHere;
                //    }
                //}

            }
            if (Session["UserName"] == null)
            {
                iAmAlive = "false";
                iAmGone = "true";
            }
            else
            {
               // aLog.Write("RoutineChk", Session["UserName"].ToString(),null);
            }

         JumpMeHere:
            string json = "{\"alive\":\"" + iAmAlive + "\",\"gone\":\"" + iAmGone + "\"}";
            Response.Clear();
            Response.ContentType = "application/json; charset=utf-8";
            Response.Write(json);
            Response.End();
        }

        public void checksession()
        {
            if (Session["LoggedIn"] != null && Session["AuthToken"] != null
           && Request.Cookies["AuthToken"] != null)
            {
                if (!Session["AuthToken"].ToString().Equals(
                   Request.Cookies["AuthToken"].Value))
                {
                    
                }
            }
        }
    }
}