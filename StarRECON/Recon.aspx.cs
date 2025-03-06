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

namespace StarRecon
{
    public partial class Recon : System.Web.UI.Page
    {
        ActivityLog activityLog = new ActivityLog();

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
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    activityLog.Write("Recon Page :-Exception: " + ex.Message);
                }
            }
        }
    }
}