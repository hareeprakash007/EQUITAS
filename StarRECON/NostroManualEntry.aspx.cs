using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data.OracleClient;
using Microsoft.Reporting.WebForms;
using Recon_TaskOperations;
using System.Data;
using System.Text;
using System.IO;
using Recon_Common;
using ReconDAL;
using iTextSharp;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Threading.Tasks;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using StarRecon;
using System.Windows.Forms;
using Recon_Configuration;

namespace StarRECON
{
    public partial class NostroManualEntry : System.Web.UI.Page
    {
        Config_Manualentryauthze manualauth = new Config_Manualentryauthze();
        string PageName = "Manual Entry";
        string Txn_Unique, entityid, AlertMsg;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                manualauth.BindEntityNetwork(ddlentityname, Session["FinId"].ToString(), PageName);
            }
        }
        protected void ddlentityname_SelectedIndexChanged(object sender, EventArgs e)
        {
            manualauth.GridPopulation(grvManualentry, ddlentityname.SelectedValue);
        }
        private void ManualEntryTranscation()
        {
            
            string Msg = string.Empty;
            foreach (GridViewRow GvRow in grvManualentry.Rows)
            {
                if (((System.Web.UI.WebControls.CheckBox)GvRow.FindControl("chkSelect")).Checked)
                {
                    Txn_Unique = GvRow.Cells[1].Text.Replace("&nbsp;", "");
                    entityid = GvRow.Cells[4].Text.Replace("&nbsp;", "");
                    manualauth.ManualEntryAuth(Txn_Unique, entityid,"A", out Msg);
                    if (Msg != string.Empty)
                        AlertMsg = AlertMsg + Msg;
                    if (AlertMsg != "")
                        ShowMsg(AlertMsg);
                    manualauth.GridPopulation(grvManualentry, ddlentityname.SelectedValue);
                }                
            }
        }
        protected void btnSaveTC_Click(object sender, EventArgs e)
        {
            ManualEntryTranscation();
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            DeclineManualEntryTranscation();
        }
        private void DeclineManualEntryTranscation()
        {

            string Msg = string.Empty;
            foreach (GridViewRow GvRow in grvManualentry.Rows)
            {
                if (((System.Web.UI.WebControls.CheckBox)GvRow.FindControl("chkSelect")).Checked)
                {
                    Txn_Unique = GvRow.Cells[1].Text.Replace("&nbsp;", "");
                    entityid = GvRow.Cells[4].Text.Replace("&nbsp;", "");
                    manualauth.ManualEntryAuth(Txn_Unique, entityid, "D",out Msg);
                    if (Msg != string.Empty)
                        AlertMsg = AlertMsg + Msg;
                    if (AlertMsg != "")
                        ShowMsg(AlertMsg);
                    manualauth.GridPopulation(grvManualentry, ddlentityname.SelectedValue);
                }
            }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        protected void chkSelect_OnCheckChanged(object sender, EventArgs e)
        {
            int count = 0;
            AlertMsg = "";
            foreach (GridViewRow GvRow in grvManualentry.Rows)
            {
                if (((System.Web.UI.WebControls.CheckBox)GvRow.FindControl("chkSelect")).Checked)
                {
                    count++;
                }
                lblcount.Text = " No Of Transcation selected :" + Convert.ToString(count);
            }
        }

        protected void CheckBox_Header_OnCheckChanged(object sender, EventArgs e)
        {
            int count = 0;
            AlertMsg = "";
            foreach (GridViewRow GvRow in grvManualentry.Rows)
            {
                if (((System.Web.UI.WebControls.CheckBox)GvRow.FindControl("chkSelect")).Checked)
                {
                    count++;
                }
                lblcount.Text = " No Of Transcation selected :"+ Convert.ToString(count);
            }
        }
    }
}