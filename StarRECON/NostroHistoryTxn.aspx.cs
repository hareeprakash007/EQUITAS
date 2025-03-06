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
    public partial class NostroHistoryTxn : System.Web.UI.Page
    {
        Config_Nostromovehist Nostromatched = new Config_Nostromovehist();
        BL_NOSTRO_Manual_Reconcile objManRec = new BL_NOSTRO_Manual_Reconcile();
        string PageName = "Nostromovehist";
        string AlertMsg;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    ddlaccno.Enabled = false;
                    ddlhisttorecon.Enabled = false;
                    Nostromatched.BindEntityNetwork(ddlentityname, Session["FinId"].ToString(), PageName);
                    objManRec.BindACCNO(ddlaccno, Session["FinId"].ToString(), PageName);
                }
            }
            catch (Exception ex)
            {
            }
        }
        protected void btnfilter_Click(object sender, EventArgs e)
        {
            string Msg = string.Empty;
            if (rbtnStatus.SelectedValue == "")
            {
                Msg = "Please select any one of type";
                if (Msg != string.Empty)
                    AlertMsg = AlertMsg + Msg;
                if (AlertMsg != "")
                    ShowMsg(AlertMsg);
            }
            else
            {
                Nostromatched.BindNostroHistmatched(grvMatchedtxn, Session["FinId"].ToString(), txtFromDate.Text, txtToDate.Text, ddlentityname.SelectedValue, ddlaccno.SelectedValue);
            }
            
        }

        protected void OnRadio_Changed(object sender, EventArgs e)
        {
            if (rbtnStatus.SelectedValue == "RectoHist")
            {
                btnfilter.Visible = false;
                grvMatchedtxn.Visible = false;
                grvMatchedtxn.DataSource = null;
                grvMatchedtxn.DataBind();
                clear();
                ddlaccno.Enabled = false;
                ddlhisttorecon.Enabled = false;
            }
            else
            {
                btnfilter.Visible = true;
                grvMatchedtxn.Visible = true;
                grvMatchedtxn.DataSource = null;
                grvMatchedtxn.DataBind();
                ddlaccno.Enabled = true;
                ddlhisttorecon.Enabled = true;
                clear();
            }
        }


        protected void btnSaveTC_Click(object sender, EventArgs e)
        {
            if (rbtnStatus.SelectedValue == "RectoHist")
            {
                RectoHist();
            }
            else
            {
                HisttoRec();
            }
        }
        public void RectoHist()
        {
            string Msg = string.Empty;
            Nostromatched.NostroHistorytxn(ddlentityname.SelectedValue, txtFromDate.Text, txtToDate.Text, " ", " ", rbtnStatus.SelectedValue, " ", " ", out Msg);
            if (Msg != string.Empty)
                AlertMsg = AlertMsg + Msg;
            if (AlertMsg != "")
                ShowMsg(AlertMsg);
            clear();
        }
        public void HisttoRec()
        {
            string Msg = string.Empty;
            string TXN_UNIQUE, TXN_SEQ;
            
                if (ddlhisttorecon.SelectedValue == "2")
                {
                    foreach (GridViewRow GvRow in grvMatchedtxn.Rows)
                    {
                        if (((System.Web.UI.WebControls.CheckBox)GvRow.FindControl("chkSelect")).Checked)
                        {
                            TXN_UNIQUE = GvRow.Cells[1].Text.Replace("&nbsp;", "");
                            TXN_SEQ = GvRow.Cells[2].Text.Replace("&nbsp;", "");

                            Nostromatched.NostroHistorytxn(ddlentityname.SelectedValue, txtFromDate.Text, txtToDate.Text, TXN_UNIQUE, TXN_SEQ, rbtnStatus.SelectedValue, ddlaccno.SelectedValue, ddlhisttorecon.SelectedValue, out Msg);
                            if (Msg != string.Empty)
                                AlertMsg = AlertMsg + Msg;
                            if (AlertMsg != "")
                                ShowMsg(AlertMsg);
                            Nostromatched.BindNostroHistmatched(grvMatchedtxn, Session["FinId"].ToString(), txtFromDate.Text, txtToDate.Text, ddlentityname.SelectedValue, ddlaccno.SelectedValue);
                        }
                    }
                }
                else if (ddlhisttorecon.SelectedValue == "1")
                {
                    Nostromatched.NostroHistorytxn(ddlentityname.SelectedValue, txtFromDate.Text, txtToDate.Text, " ", " ", rbtnStatus.SelectedValue, ddlaccno.SelectedValue, ddlhisttorecon.SelectedValue, out Msg);
                    if (Msg != string.Empty)
                        AlertMsg = AlertMsg + Msg;
                    if (AlertMsg != "")
                        ShowMsg(AlertMsg);
                    Nostromatched.BindNostroHistmatched(grvMatchedtxn, Session["FinId"].ToString(), txtFromDate.Text, txtToDate.Text, ddlentityname.SelectedValue, ddlaccno.SelectedValue);
                }
                else if (ddlhisttorecon.SelectedValue == "0")
                {
                    AlertMsg = "Select History to Reconcilie type !!! "; ;
                    if (AlertMsg != "")
                        ShowMsg(AlertMsg);
                }
            
            clear();
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        public void clear()
        {
            txtFromDate.Text = "";
            txtToDate.Text = "";
            txtSearch.Text = "";
            ddlentityname.SelectedValue = "0";
            ddlaccno.SelectedValue = "0";
            ddlhisttorecon.SelectedValue = "0";
            //rbtnStatus.SelectedValue = "";
        }

    }
}