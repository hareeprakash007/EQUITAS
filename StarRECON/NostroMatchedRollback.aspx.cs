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
using Recon_Configuration;


namespace StarRECON
{
    public partial class NostroMatchedRollback : System.Web.UI.Page
    {
        Config_ReconciliedRollback ReconciliedRollback = new Config_ReconciliedRollback();
        string PageName = "Pending Edit Txn";
        string LERGER_UNIQUE_ID, LERGER_DATE, LERGER_AMOUNT, LERGER_CURRENCY, LERGER_ACC_NO, LERGER_DR_CR, LERGER_OWN_REF, LERGER_TXN_REF, SWIFT_UNIQUE_ID, SWIFT_DATE, SWIFT_AMOUNT, SWIFT_CURRENCY, SWIFT_ACC_NO, SWIFT_DR_CR, SWIFT_OWN_REF, SWIFT_TXN_REF, LERGER_SEQ_NUM, SWIFT_SEQ_NUM, Diff_amount, tableseqno;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ReconciliedRollback.BindEntityNetwork(ddlentityname, Session["FinId"].ToString(), PageName);
                ReconciliedRollback.BindACCNO(ddlaccno, Session["FinId"].ToString(), PageName);
            }
        }
        protected void grvMatchedtxn_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            
        }
        protected void grvMatchedtxn_OnPageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            grvMatchedtxn.PageIndex = e.NewPageIndex;
            ReconciliedRollback.BindNostroMatchedTxn(grvMatchedtxn, Session["FinId"].ToString(), txtFromDate.Text, txtToDate.Text, ddlentityname.SelectedValue, ddlaccno.SelectedValue, ddlrecontype.SelectedValue);
        }
        protected void btnSaveTc_Click(object sender, EventArgs e)
        {
            MatchedTxnRollback();
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clear();
        }

        protected void btnfilter_Click(object sender, EventArgs e)
        {
            string Msg = string.Empty;
            ReconciliedRollback.BindNostroMatchedTxn(grvMatchedtxn, Session["FinId"].ToString(), txtFromDate.Text, txtToDate.Text, ddlentityname.SelectedValue, ddlaccno.SelectedValue, ddlrecontype.SelectedValue);
        }
        public void MatchedTxnRollback()
        {
            string Msg = string.Empty;
            foreach (GridViewRow GvRow in grvMatchedtxn.Rows)
            {
                if (((System.Web.UI.WebControls.CheckBox)GvRow.FindControl("chkSelect")).Checked)
                {                  

                    LERGER_UNIQUE_ID = GvRow.Cells[1].Text.Replace("&nbsp;", "");
                    LERGER_OWN_REF = GvRow.Cells[7].Text.Replace("&nbsp;", "");
                    LERGER_TXN_REF = GvRow.Cells[8].Text.Replace("&nbsp;", "");
                    LERGER_SEQ_NUM = GvRow.Cells[9].Text.Replace("&nbsp;", "");
                    SWIFT_UNIQUE_ID = GvRow.Cells[10].Text.Replace("&nbsp;", "");
                    SWIFT_OWN_REF = GvRow.Cells[16].Text.Replace("&nbsp;", "");
                    SWIFT_TXN_REF = GvRow.Cells[17].Text.Replace("&nbsp;", "");
                    SWIFT_SEQ_NUM = GvRow.Cells[18].Text.Replace("&nbsp;", "");
                    ReconciliedRollback.RollbackTransaction(LERGER_UNIQUE_ID, LERGER_OWN_REF, LERGER_TXN_REF, SWIFT_UNIQUE_ID, SWIFT_OWN_REF, SWIFT_TXN_REF, LERGER_SEQ_NUM, SWIFT_SEQ_NUM, out Msg);
                    if (Msg != string.Empty)
                    {
                        ShowMsg(Msg);
                    }
                }
            }
            //string Msg = string.Empty;
            //foreach (GridViewRow GVR in grvMatchedtxn.Rows)
            //{
            //    if (((System.Web.UI.WebControls.CheckBox)GVR.FindControl("chkSelect")).Checked)
            //    {
            //        DateTime Valuee, Entryy;
            //        Label Valuedate = GVR.FindControl("lblVALUE_DATE") as Label;
            //        Valuee = Convert.ToDateTime(Valuedate.Text);
            //        Valuedate.Text = Valuee.ToString("dd-MMM-yy");
            //        Label drcrflag = GVR.FindControl("txtDR_CR") as Label;
            //        Label txnamount = GVR.FindControl("txtAMOUNT") as Label;
            //        Label txnref = GVR.FindControl("txtTXN_REF") as Label;
            //        Label ownref = GVR.FindControl("txtOWN_REF") as Label;
            //        Label Currency = GVR.FindControl("txtCURRENCY") as Label;
            //        Label Txnuniqueid = GVR.FindControl("lblTXN_UNIQUE_ID") as Label;
            //        Label TXNSEQNO = GVR.FindControl("lblTXN_SEQ_NO") as Label;
            //        ReconciliedRollback.ModifyMatchedTxn(ddlentityname.SelectedValue, Valuedate.Text, drcrflag.Text, txnamount.Text, txnref.Text, ownref.Text, Currency.Text, Txnuniqueid.Text, out Msg);
            //    }
            //}
            //if (Msg != string.Empty)
            //{
            //    ShowMsg(Msg);
            //}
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
            grvMatchedtxn.DataSource = null;
            grvMatchedtxn.DataBind();
        }       

    }
}