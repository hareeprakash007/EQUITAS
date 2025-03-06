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
    public partial class NostroManualApproveTXN : System.Web.UI.Page
    {
        Config_Manualentry manualentry = new Config_Manualentry();
        Config_Manualentryauthze manualauth = new Config_Manualentryauthze();
        string PageName = "Manual Entry Approve";
        string Txn_Unique, entityid, AlertMsg;
        //string HTXN_REF, HACC_NUM, HCURRENCY, HOPEN_BAL_FLAG, HOPEN_BAL_DATE, HOPEN_BAL_AMT, HCLOSE_BAL_FLAG, HCLOSE_BAL_DATE, HCLOSE_BAL_AMT, HSEQ_NO;
        Decimal totamount;
        int ID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                manualauth.BindUserName(ddlusername, Session["FinId"].ToString(), PageName);
                manualentry.BindEntityNetwork(ddlentityname, Session["FinId"].ToString(), PageName);
                grvManualentry.Visible = false;
                GridHeadertxn.Visible = false;
                Gridtxn.Visible = false;
                btnSaveTC.Visible = false;
                btnCancel.Visible = false;
            }
        }
        protected void ddlusername_SelectedIndexChanged(object sender, EventArgs e)
        {
            grvManualentry.Visible = true;
            manualauth.GetHeaderdetails(grvManualentry, ddlentityname.SelectedValue, ddlusername.SelectedItem.Text);
        }
        protected void rbView_OnCheckChanged(object sender, EventArgs e)
        {
            foreach (GridViewRow oldrow in grvManualentry.Rows)
                ((RadioButton)oldrow.FindControl("rbView")).Checked = false;
            //Set the new selected row
            RadioButton rb = (RadioButton)sender;
            GridViewRow row = (GridViewRow)rb.NamingContainer;
            ((RadioButton)row.FindControl("rbView")).Checked = true;
            GridViewRow grRow;
            GridHeadertxn.DataSource = "0";
            Gridtxn.DataSource = "0";
            Gettxndetails();
        }
        public void Gettxndetails()
        {
            string txnref, accnum, Seqno;
            foreach (GridViewRow GvRow in grvManualentry.Rows)
            {
                if (((System.Web.UI.WebControls.RadioButton)GvRow.FindControl("rbView")).Checked)
                {
                    txnref = GvRow.Cells[1].Text.Replace("&nbsp;", "");
                    accnum = GvRow.Cells[2].Text.Replace("&nbsp;", "");
                    Seqno = GvRow.Cells[7].Text.Replace("&nbsp;", "");
                    GridHeadertxn.Visible = true;
                    Gridtxn.Visible = true;
                    btnSaveTC.Visible = true;
                    btnCancel.Visible = true;
                    manualauth.GetHeaderTxndetails(GridHeadertxn, ddlentityname.SelectedValue, txnref, accnum, Seqno);
                    manualauth.GetTxndetails(Gridtxn, ddlentityname.SelectedValue, txnref, accnum, Seqno);
                    SumTotal();
                    break;
                }
            }
        }
        protected void SumTotal()
        {
            foreach (GridViewRow gvr in GridHeadertxn.Rows)
            {
                Label OPEN_BAL_FLAG = gvr.FindControl("txtOPEN_BAL_FLAG") as Label;
                Label OPEN_BAL_AMT = gvr.FindControl("txtOPEN_BAL_AMT") as Label;
                Label CLOSE_BAL_FLAG = gvr.FindControl("txtCLOSE_BAL_FLAG") as Label;
                Label CLOSE_BAL_AMT = gvr.FindControl("txtCLOSE_BAL_AMT") as Label;
                if (OPEN_BAL_FLAG.Text == "C" && CLOSE_BAL_FLAG.Text == "C")
                {
                    totamount = Convert.ToDecimal("-" + CLOSE_BAL_AMT.Text) - Convert.ToDecimal("-" + OPEN_BAL_AMT.Text);
                }
                else if (OPEN_BAL_FLAG.Text == "D" && CLOSE_BAL_FLAG.Text == "D")
                {
                    totamount = Convert.ToDecimal(CLOSE_BAL_AMT.Text) - Convert.ToDecimal(OPEN_BAL_AMT.Text);
                }
                else if (OPEN_BAL_FLAG.Text == "D" && CLOSE_BAL_FLAG.Text == "C")
                {
                    totamount = Convert.ToDecimal("-" + CLOSE_BAL_AMT.Text) - Convert.ToDecimal(OPEN_BAL_AMT.Text);
                }
                else if (OPEN_BAL_FLAG.Text == "C" && CLOSE_BAL_FLAG.Text == "D")
                {
                    totamount = Convert.ToDecimal(CLOSE_BAL_AMT.Text) - Convert.ToDecimal("-" + OPEN_BAL_AMT.Text);
                }
            }

            foreach (GridViewRow gvr in Gridtxn.Rows)
            {
                Label DR_CR_FLAG = gvr.FindControl("txtDR_CR_FLAG") as Label;
                Label TXN_AMOUNT = gvr.FindControl("txtTXN_AMOUNT") as Label;
                if (DR_CR_FLAG.Text == "D")
                {
                    if (TXN_AMOUNT.Text != "")
                    {
                        totamount = totamount + Convert.ToDecimal("-" + TXN_AMOUNT.Text);
                    }
                }
                if (DR_CR_FLAG.Text == "C")
                {
                    if (TXN_AMOUNT.Text != "")
                    {
                        totamount = totamount + Convert.ToDecimal(TXN_AMOUNT.Text);
                    }
                }

            }
            LblDiffamt.Text = totamount.ToString();
        }
        //protected void Gridtxn_RowCommand(object sender, GridViewCommandEventArgs e)
        //{
        //    if (e.CommandName == "Delete")
        //    {
        //        ID = Convert.ToInt32(e.CommandArgument);
        //        delete(ID);
        //        //objATMTicketdetails.GridPopulation(SettlementGrid);
        //    }
        //}

        //public void delete(int txn_unique_ID)
        //{
        //    manualauth.deleteTXNdetails(HttpContext.Current.Session["FinID"].ToString(), txn_unique_ID);
        //    Gettxndetails();
        //    lblVal.Text = "";
        //    lblVal.Text = "Transcation Details Deleted sucessfully";

        //}

        protected void btnSaveTC_Click(object sender, EventArgs e)
        {
            string Msg = string.Empty;
            if (LblDiffamt.Text == "0.00" || LblDiffamt.Text == "0")
            {
                ApproveManualEntryTranscation();
            }
            else
            {
                Msg = "Still Amount Difference!!!";
                if (Msg != string.Empty)
                {
                    ShowMsg(Msg);
                }
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            DeclineManualEntryTranscation();
            string Msg = "Transcation Declined Scuessfully!!!!";
            if (Msg != string.Empty)
            {
                ShowMsg(Msg);
            }
            Clear();
        }

        protected void btndelete_Click(object sender, EventArgs e)
        {
            Deleteall(ddlusername.SelectedItem.Text);
            string Msg = "Transcation Deleted Scuessfully!!!!";
            if (Msg != string.Empty)
            {
                ShowMsg(Msg);
            }
            Clear();
        }
        //public void insertdetails()
        //{
        //    string Msg = string.Empty;
        //    int closebal = 0;
        //    Deleteall();
        //    foreach (GridViewRow gvr in GridHeadertxn.Rows)
        //    {
        //        Label txtTXN_REF = gvr.FindControl("txtTXN_REF") as Label;
        //        HTXN_REF = txtTXN_REF.Text;
        //        Label txtACC_NUM = gvr.FindControl("txtACC_NUM") as Label;
        //        HACC_NUM = txtACC_NUM.Text;
        //        Label txtCURRENCY = gvr.FindControl("txtCURRENCY") as Label;
        //        HCURRENCY = txtCURRENCY.Text;
        //        Label txtOPEN_BAL_FLAG = gvr.FindControl("txtOPEN_BAL_FLAG") as Label;
        //        HOPEN_BAL_FLAG = txtOPEN_BAL_FLAG.Text;
        //        Label txtOPEN_BAL_DATE = gvr.FindControl("txtOPEN_BAL_DATE") as Label;
        //        HOPEN_BAL_DATE = txtOPEN_BAL_DATE.Text;
        //        Label txtOPEN_BAL_AMT = gvr.FindControl("txtOPEN_BAL_AMT") as Label;
        //        HOPEN_BAL_AMT = txtOPEN_BAL_AMT.Text;
        //        Label txtCLOSE_BAL_FLAG = gvr.FindControl("txtCLOSE_BAL_FLAG") as Label;
        //        HCLOSE_BAL_FLAG = txtCLOSE_BAL_FLAG.Text;
        //        Label txtCLOSE_BAL_DATE = gvr.FindControl("txtCLOSE_BAL_DATE") as Label;
        //        HCLOSE_BAL_DATE = txtCLOSE_BAL_DATE.Text;
        //        Label txtCLOSE_BAL_AMT = gvr.FindControl("txtCLOSE_BAL_AMT") as Label;
        //        HCLOSE_BAL_AMT = txtCLOSE_BAL_AMT.Text;
        //        Label txtSEQ_NO = gvr.FindControl("txtSEQ_NO") as Label;
        //        HSEQ_NO = txtSEQ_NO.Text;
        //    }
        //    foreach (GridViewRow GVR in Gridtxn.Rows)
        //    {
        //        DateTime Valuee, Entryy;
        //        Label Valuedate = GVR.FindControl("txtVALUE_DATE") as Label;
        //        Valuee = Convert.ToDateTime(Valuedate.Text);
        //        Valuedate.Text = Valuee.ToString("dd-MMM-yy");
        //        Label entrydate = GVR.FindControl("txtENTRY_DATE") as Label;
        //        Entryy = Convert.ToDateTime(entrydate.Text);
        //        entrydate.Text = Entryy.ToString("dd-MMM-yy");
        //        Label drcrflag = GVR.FindControl("txtDR_CR_FLAG") as Label;
        //        Label txnamount = GVR.FindControl("txtTXN_AMOUNT") as Label;
        //        Label txntype = GVR.FindControl("txtTXN_TYPE") as Label;
        //        Label txnref = GVR.FindControl("txtOWN_REF") as Label;
        //        Label ownref = GVR.FindControl("txtTXN_REF") as Label;
        //        Label suupplyinfo = GVR.FindControl("txtSUPPLYMENTRY_DET") as Label;
        //        if (closebal == 0)
        //        {
        //            manualentry.ManualEntry(ddlentityname.SelectedValue, Valuedate.Text, entrydate.Text, drcrflag.Text, txnamount.Text, txntype.Text, txnref.Text, ownref.Text, suupplyinfo.Text, HTXN_REF, HACC_NUM, HCURRENCY, HOPEN_BAL_FLAG, HOPEN_BAL_DATE, HOPEN_BAL_AMT, HCLOSE_BAL_FLAG, HCLOSE_BAL_DATE, HCLOSE_BAL_AMT, HSEQ_NO, out Msg);
        //            closebal = 1;
        //        }
        //        else
        //        {
        //            manualentry.ManualEntry(ddlentityname.SelectedValue, Valuedate.Text, entrydate.Text, drcrflag.Text, txnamount.Text, txntype.Text, txnref.Text, ownref.Text, suupplyinfo.Text, HTXN_REF, HACC_NUM, HCURRENCY, HOPEN_BAL_FLAG, HOPEN_BAL_DATE, HOPEN_BAL_AMT, "", "", "", HSEQ_NO, out Msg);
        //        }
        //    }
        //    if (Msg != string.Empty)
        //    {
        //        ShowMsg(Msg);
        //    }
        //    Clear();
        //}
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }

        private void ApproveManualEntryTranscation()
        {

            string Msg = string.Empty;
            foreach (GridViewRow GvRow in Gridtxn.Rows)
            {
               
                    Label txtTXN_UNIQUE_ID = GvRow.FindControl("txtTXN_UNIQUE_ID") as Label;
                    Txn_Unique = txtTXN_UNIQUE_ID.Text;
                    //Txn_Unique = GvRow.Cells[8].Text.Replace("&nbsp;", "");
                    entityid = ddlentityname.SelectedValue;
                    manualauth.ManualEntryAuth(Txn_Unique, entityid, "A", out Msg);
                    //manualauth.GridPopulation(grvManualentry, ddlentityname.SelectedValue);
            }
            if (Msg != string.Empty)
                AlertMsg = AlertMsg + Msg;
            if (AlertMsg != "")
                ShowMsg(AlertMsg);
            Clear();
        }


        private void DeclineManualEntryTranscation()
        {

            string Msg = string.Empty;
            foreach (GridViewRow GvRow in Gridtxn.Rows)
            {
                
                    Label txtTXN_UNIQUE_ID = GvRow.FindControl("txtTXN_UNIQUE_ID") as Label;
                    Txn_Unique = txtTXN_UNIQUE_ID.Text;
                    entityid = ddlentityname.SelectedValue;
                    manualauth.ManualEntryAuth(Txn_Unique, entityid, "D", out Msg);                   
                    //manualauth.GridPopulation(grvManualentry, ddlentityname.SelectedValue);
                
            }
            if (Msg != string.Empty)
                AlertMsg = AlertMsg + Msg;
            if (AlertMsg != "")
                ShowMsg(AlertMsg);
            Clear();
        }

        public void Deleteall( string Username)
        {
            manualauth.deletetxnnostro(ddlentityname.SelectedValue, Username);
        }

        public void Clear()
        {
            btnSaveTC.Visible = false;
            btnCancel.Visible = false;
            GridHeadertxn.Visible = false;
            Gridtxn.Visible = false;
            grvManualentry.Visible = false;
            ddlentityname.SelectedValue = "0";
            ddlusername.SelectedValue = "0";
        }
        protected void chkSelect_OnCheckChanged(object sender, EventArgs e)
        {
            int count = 0;
            AlertMsg = "";
            foreach (GridViewRow GvRow in Gridtxn.Rows)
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
            foreach (GridViewRow GvRow in Gridtxn.Rows)
            {
                if (((System.Web.UI.WebControls.CheckBox)GvRow.FindControl("chkSelect")).Checked)
                {
                    count++;
                }
                lblcount.Text = " No Of Transcation selected :" + Convert.ToString(count);
            }
        }
    }
}