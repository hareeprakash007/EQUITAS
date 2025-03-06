using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OracleClient;

using System.Data.SqlClient;
using Recon_Common;
using Recon_Configuration;
using Recon_TaskOperations;
using System.IO;
using System.Configuration;
using System.Web.Security;
using System.Text.RegularExpressions;
using ReconDAL;
using StarRECON.App_Class;
namespace StarRecon
{

    /// <summary>
    /// Modified By 04-01-2015
    /// Done By Sasi
    /// </summary>
    public partial class SessionExpired : System.Web.UI.Page
    {
        //Recon_Common.Login login = new Recon_Common.Login(HttpContext.Current.Session);
        //private string beforeLoginLog = "";
        //private string AlertMessage = "";
        //private string ScreenName = "Session Expired Page";
        //string Query;
        //string FrgtSalt;
        //clsMsgBoxConfigcs MsgConfig = new clsMsgBoxConfigcs();
        ChkLicense ChkLic = new ChkLicense();
        protected void Page_Load(object sender, EventArgs e)
        {

            //try
            //{
            //    beforeLoginLog = Request.PhysicalApplicationPath + "Log\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy~") + "B4Logon.txt";
            //    login.Write(ScreenName + "StarRECON Version : " + LabelVersionDetail.Text, beforeLoginLog);
            //   // txtFinancial.Text = "CBE";
            //    if (!IsPostBack)
            //    {

            //    }
            //    if (AlertMessage.Trim() != "SUCCESS")
            //    {
            //        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + AlertMessage + "');", true);
            //        return;
            //    }

            //}
            //catch (Exception ex)
            //{
            //    login.Write(ScreenName + "Page Load Exception -->" + ex.Message, beforeLoginLog);
            //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + MsgConfig.GetXMLValues("ERR_MSG_1") + "');", true);
            //    return;
            //}
        }
    }
}