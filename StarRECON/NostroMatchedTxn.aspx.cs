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
    public partial class NostroMatchedTxn : System.Web.UI.Page
    {
        Config_Nostromatched Nostromatched = new Config_Nostromatched();
        string PageName = "Matched Txn";
        string AlertMsg;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Nostromatched.BindEntityNetwork(ddlentityname, Session["FinId"].ToString(), PageName);
            }
        }
        protected void btnfilter_Click(object sender, EventArgs e)
        {
            Nostromatched.BindNostromatched(grvMatchedtxn, Session["FinId"].ToString(), txtFromDate.Text, txtToDate.Text, ddlentityname.SelectedValue);
        }

        protected void btnSaveTC_Click(object sender, EventArgs e)
        {
            NostroMATTXN();
        }        
        public void NostroMATTXN()
        {
            string Msg = string.Empty;
            string S_TXN_UNIQUE, S_TXN_SEQ, L_TXN_UNIQUE, L_TXN_SEQ ;
            foreach (GridViewRow GvRow in grvMatchedtxn.Rows)
            {
                if (((System.Web.UI.WebControls.CheckBox)GvRow.FindControl("chkSelect")).Checked)
                {
                    S_TXN_UNIQUE = GvRow.Cells[1].Text.Replace("&nbsp;", "");
                    S_TXN_SEQ = GvRow.Cells[2].Text.Replace("&nbsp;", "");
                    L_TXN_UNIQUE = GvRow.Cells[9].Text.Replace("&nbsp;", "");
                    L_TXN_SEQ = GvRow.Cells[10].Text.Replace("&nbsp;", "");
                    Nostromatched.NostroModiMatchedtxn(S_TXN_UNIQUE, S_TXN_SEQ, L_TXN_UNIQUE, L_TXN_SEQ, ddlentityname.SelectedValue, out Msg);
                    if (Msg != string.Empty)
                        AlertMsg = AlertMsg + Msg;
                    if (AlertMsg != "")
                        ShowMsg(AlertMsg);
                    Nostromatched.BindNostromatched(grvMatchedtxn, Session["FinId"].ToString(), txtFromDate.Text, txtToDate.Text, ddlentityname.SelectedValue);
                }
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            NostroDeleteMATTXN();
        }

        public void NostroDeleteMATTXN()
        {
            string Msg = string.Empty;
            string S_TXN_UNIQUE, S_TXN_SEQ, L_TXN_UNIQUE, L_TXN_SEQ;
            foreach (GridViewRow GvRow in grvMatchedtxn.Rows)
            {
                if (((System.Web.UI.WebControls.CheckBox)GvRow.FindControl("chkSelect")).Checked)
                {
                    S_TXN_UNIQUE = GvRow.Cells[1].Text.Replace("&nbsp;", "");
                    S_TXN_SEQ = GvRow.Cells[2].Text.Replace("&nbsp;", "");
                    L_TXN_UNIQUE = GvRow.Cells[9].Text.Replace("&nbsp;", "");
                    L_TXN_SEQ = GvRow.Cells[10].Text.Replace("&nbsp;", "");
                    Nostromatched.NostrodeleteMatchedtxn(S_TXN_UNIQUE, S_TXN_SEQ, L_TXN_UNIQUE, L_TXN_SEQ, ddlentityname.SelectedValue, out Msg);
                    if (Msg != string.Empty)
                        AlertMsg = AlertMsg + Msg;
                    if (AlertMsg != "")
                        ShowMsg(AlertMsg);
                    Nostromatched.BindNostromatched(grvMatchedtxn, Session["FinId"].ToString(), txtFromDate.Text, txtToDate.Text, ddlentityname.SelectedValue);
                }
            }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }

    }
}