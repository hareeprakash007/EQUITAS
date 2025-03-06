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
    public partial class NostroManualEditTXN : System.Web.UI.Page
    {
        Config_Manualentry manualentry = new Config_Manualentry();
        Config_ManualentryEdit manualentryEdit = new Config_ManualentryEdit();
        string PageName = "Manual Entry";
        string HTXN_REF, HACC_NUM, HCURRENCY, HOPEN_BAL_FLAG, HOPEN_BAL_DATE, HOPEN_BAL_AMT, HCLOSE_BAL_FLAG, HCLOSE_BAL_DATE, HCLOSE_BAL_AMT, HSEQ_NO;
        Decimal totamount;
        DataTable Dt;
        string txnref, accnum, Seqno;
        int ID;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                manualentry.BindEntityNetwork(ddlentityname, Session["FinId"].ToString(), PageName);
                grvManualentry.Visible = false;
                GridHeadertxn.Visible = false;
                Gridtxn.Visible = false;
                btnSaveTC.Visible = false;
                btnCancel.Visible = false;
            }
        }
        protected void ddlentityname_SelectedIndexChanged(object sender, EventArgs e)
        {
            grvManualentry.Visible = true;
            manualentryEdit.GetHeaderdetails(grvManualentry, ddlentityname.SelectedValue);
            GridHeadertxn.Visible = false;
            Gridtxn.Visible = false;
            btnSaveTC.Visible = false;
            btnCancel.Visible = false;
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
            GridHeadertxn.DataSource = null;
            Gridtxn.DataSource = null;
            Gettxndetails();
        }
        public void Gettxndetails()
        {
            Gridtxn.Dispose();
            GridHeadertxn.Dispose();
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
                    manualentryEdit.GetHeaderTxndetails(GridHeadertxn, ddlentityname.SelectedValue, txnref, accnum, Seqno);
                    manualentryEdit.GetTxndetails(Gridtxn, ddlentityname.SelectedValue, txnref, accnum, Seqno);
                    SumTotal();
                    break;
                }
            }
        }

        protected void SumTotal()
        {
            foreach (GridViewRow gvr in GridHeadertxn.Rows)
            {
                TextBox OPEN_BAL_FLAG = gvr.FindControl("txtOPEN_BAL_FLAG") as TextBox;
                TextBox OPEN_BAL_AMT = gvr.FindControl("txtOPEN_BAL_AMT") as TextBox;
                TextBox CLOSE_BAL_FLAG = gvr.FindControl("txtCLOSE_BAL_FLAG") as TextBox;
                TextBox CLOSE_BAL_AMT = gvr.FindControl("txtCLOSE_BAL_AMT") as TextBox;
                if (OPEN_BAL_FLAG.Text == "C" && CLOSE_BAL_FLAG.Text == "C")
                {
                    totamount = Convert.ToDecimal("-" + CLOSE_BAL_AMT.Text) - Convert.ToDecimal("-" + OPEN_BAL_AMT.Text);
                }
                else if (OPEN_BAL_FLAG.Text == "D" && CLOSE_BAL_FLAG.Text == "D")
                {
                    totamount = Convert.ToDecimal( CLOSE_BAL_AMT.Text) - Convert.ToDecimal( OPEN_BAL_AMT.Text);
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
                TextBox DR_CR_FLAG = gvr.FindControl("txtDR_CR_FLAG") as TextBox;
                TextBox TXN_AMOUNT = gvr.FindControl("txtTXN_AMOUNT") as TextBox;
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
        //    }   OnRowCommand="Gridtxn_RowCommand"
        //}

        public void delete(int txn_unique_ID)
        {
            string txnref, accnum, Seqno; 
            foreach (GridViewRow GvRow in grvManualentry.Rows)
            {
                if (((System.Web.UI.WebControls.RadioButton)GvRow.FindControl("rbView")).Checked)
                {
                    txnref = GvRow.Cells[1].Text.Replace("&nbsp;", "");
                    accnum = GvRow.Cells[2].Text.Replace("&nbsp;", "");
                    Seqno = GvRow.Cells[7].Text.Replace("&nbsp;", "");
                    manualentryEdit.deleteTXNdetails(HttpContext.Current.Session["FinID"].ToString(), txn_unique_ID, ddlentityname.SelectedValue, txnref, accnum, Seqno);
                    Gettxndetails();
                }
            }
        }
            //Gridtxn.DataSource = null;
            //Gridtxn.DataBind();
            
        protected void Gridtxn_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            //int index = Convert.ToInt32(e.RowIndex);
            //DataTable dt = (DataTable)ViewState["CurrentTable"];
            //dt.Rows[index].Delete();
            //ViewState["CurrentTable"] = dt;
            //Deleteaddnewrow();
            //SumTotal();

            string ID = Gridtxn.DataKeys[e.RowIndex].Value.ToString();
            if (ID != "")
            {
                int txn_unique_ID = Convert.ToInt32(Gridtxn.DataKeys[e.RowIndex].Value);                
                delete(txn_unique_ID);
                lblVal.Text = "";
                lblVal.Text = "Transcation Details Deleted sucessfully";
            }
            else if (ID == "")
            {
                int index = Convert.ToInt32(e.RowIndex);
                DataTable dt = ViewState["dt"] as DataTable;
                dt.Rows[index].Delete();
                ViewState["dt"] = dt;
                SumTotal();
                Gridtxn.DataSource = dt; // bind new datatable to grid
                Gridtxn.DataBind();
            }
        }
        protected void btnSaveTC_Click(object sender, EventArgs e)
        {
            string Msg = string.Empty;
            if (LblDiffamt.Text == "0.00" || LblDiffamt.Text == "0")
            {
                insertdetails();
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
            Deleteall();
            string Msg = "Transcation Deleted Scuessfully!!!!";
            if (Msg != string.Empty)
            {
                ShowMsg(Msg);
            }
            Clear();
        }
        public void insertdetails()
        {
            string Msg = string.Empty;
            int closebal = 0;
            Deleteall();
            foreach (GridViewRow gvr in GridHeadertxn.Rows)
            {
                TextBox txtTXN_REF = gvr.FindControl("txtTXN_REF") as TextBox;
                HTXN_REF = txtTXN_REF.Text;
                TextBox txtACC_NUM = gvr.FindControl("txtACC_NUM") as TextBox;
                HACC_NUM = txtACC_NUM.Text;
                TextBox txtCURRENCY = gvr.FindControl("txtCURRENCY") as TextBox;
                HCURRENCY = txtCURRENCY.Text;
                TextBox txtOPEN_BAL_FLAG = gvr.FindControl("txtOPEN_BAL_FLAG") as TextBox;
                HOPEN_BAL_FLAG = txtOPEN_BAL_FLAG.Text;
                TextBox txtOPEN_BAL_DATE = gvr.FindControl("txtOPEN_BAL_DATE") as TextBox;
                HOPEN_BAL_DATE = txtOPEN_BAL_DATE.Text;
                TextBox txtOPEN_BAL_AMT = gvr.FindControl("txtOPEN_BAL_AMT") as TextBox;
                HOPEN_BAL_AMT = txtOPEN_BAL_AMT.Text;
                TextBox txtCLOSE_BAL_FLAG = gvr.FindControl("txtCLOSE_BAL_FLAG") as TextBox;
                HCLOSE_BAL_FLAG = txtCLOSE_BAL_FLAG.Text;
                TextBox txtCLOSE_BAL_DATE = gvr.FindControl("txtCLOSE_BAL_DATE") as TextBox;
                HCLOSE_BAL_DATE = txtCLOSE_BAL_DATE.Text;
                TextBox txtCLOSE_BAL_AMT = gvr.FindControl("txtCLOSE_BAL_AMT") as TextBox;
                HCLOSE_BAL_AMT = txtCLOSE_BAL_AMT.Text;
                TextBox txtSEQ_NO = gvr.FindControl("txtSEQ_NO") as TextBox;
                HSEQ_NO = txtSEQ_NO.Text;
            }
            foreach (GridViewRow GVR in Gridtxn.Rows)
            {
                DateTime Valuee, Entryy;
                TextBox Valuedate = GVR.FindControl("txtVALUE_DATE") as TextBox;
                Valuee = Convert.ToDateTime(Valuedate.Text);
                Valuedate.Text = Valuee.ToString("dd-MMM-yy");
                TextBox entrydate = GVR.FindControl("txtENTRY_DATE") as TextBox;
                //if (entrydate.Text != "")
                //{
                //    Entryy = Convert.ToDateTime(entrydate.Text);
                //    entrydate.Text = Entryy.ToString("yyyyMMdd");
                //}   
                TextBox drcrflag = GVR.FindControl("txtDR_CR_FLAG") as TextBox;
                TextBox txnamount = GVR.FindControl("txtTXN_AMOUNT") as TextBox;
                TextBox txntype = GVR.FindControl("txtTXN_TYPE") as TextBox;
                TextBox ownref = GVR.FindControl("txtOWN_REF") as TextBox;
                TextBox txnref = GVR.FindControl("txtTXN_REF") as TextBox;
                TextBox suupplyinfo = GVR.FindControl("txtSUPPLYMENTRY_DET") as TextBox;

                if (txnref.Text == "")
                {
                    txnref.Text = ".";
                }
                if (ownref.Text == "")
                {
                    ownref.Text = ".";
                }
                if (closebal == 0)
                {
                    manualentry.ManualEntry(ddlentityname.SelectedValue, Valuedate.Text, entrydate.Text, drcrflag.Text, txnamount.Text, txntype.Text, txnref.Text, ownref.Text, suupplyinfo.Text, HTXN_REF, HACC_NUM, HCURRENCY, HOPEN_BAL_FLAG, HOPEN_BAL_DATE, HOPEN_BAL_AMT, HCLOSE_BAL_FLAG, HCLOSE_BAL_DATE, HCLOSE_BAL_AMT, HSEQ_NO, out Msg);
                    closebal = 1;
                }
                else
                {
                    manualentry.ManualEntry(ddlentityname.SelectedValue, Valuedate.Text, entrydate.Text, drcrflag.Text, txnamount.Text, txntype.Text, txnref.Text, ownref.Text, suupplyinfo.Text, HTXN_REF, HACC_NUM, HCURRENCY, HOPEN_BAL_FLAG, HOPEN_BAL_DATE, HOPEN_BAL_AMT, "", "", "", HSEQ_NO, out Msg);
                }
            }
            if (Msg != string.Empty)
            {
                ShowMsg(Msg);
            }
            Clear();
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }

        public void Deleteall()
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
                    manualentryEdit.deleteAllTXNdetails(ddlentityname.SelectedValue, txnref, accnum, Seqno);
                    SumTotal();
                    break;
                }
            }
        }

        public void Clear()
        {
            btnSaveTC.Visible = false;
            btnCancel.Visible = false;
            GridHeadertxn.Visible = false;
            Gridtxn.Visible = false;
            grvManualentry.Visible = false;
        }
        protected void txtCLOSE_BAL_AMT_OnTextChanged(object sender, EventArgs e)
        {
           SumTotal();
        }

        protected void txtTXN_AMOUNT_OnTextChanged(object sender, EventArgs e)
        {
            SumTotal();
        }
        protected void txtDR_CR_FLAG_OnTextChanged(object sender, EventArgs e)
        {
            SumTotal();
        }
        protected void txtOPEN_BAL_FLAG_OnTextChanged(object sender, EventArgs e)
        {
            SumTotal();
        }
        protected void txtOPEN_BAL_AMT_OnTextChanged(object sender, EventArgs e)
        {
            SumTotal();
        }
        protected void txtCLOSE_BAL_FLAG_OnTextChanged(object sender, EventArgs e)
        {
            SumTotal();
        }

        protected void btnAddRow_Click(object sender, EventArgs e)
        {
             
            //foreach (GridViewRow GvRow in grvManualentry.Rows)
            //{
            //    if (((System.Web.UI.WebControls.RadioButton)GvRow.FindControl("rbView")).Checked)
            //    {
            //        txnref = GvRow.Cells[1].Text.Replace("&nbsp;", "");
            //        accnum = GvRow.Cells[2].Text.Replace("&nbsp;", "");
            //        Seqno = GvRow.Cells[7].Text.Replace("&nbsp;", "");
            //        Dt = manualentryEdit.GetTxndetailsDt(ddlentityname.SelectedValue, txnref, accnum, Seqno);
            //        break;
            //    }
            //}
            Dt = GetTableWithNoData();
             // get select column header only records not required
            DataRow dr;

            foreach (GridViewRow gvr in Gridtxn.Rows)
            {
                dr = Dt.NewRow();
                TextBox VALUE_DATE = gvr.FindControl("txtVALUE_DATE") as TextBox;
                TextBox ENTRY_DATE = gvr.FindControl("txtENTRY_DATE") as TextBox;
                TextBox DR_CR_FLAG = gvr.FindControl("txtDR_CR_FLAG") as TextBox;
                TextBox TXN_AMOUNT = gvr.FindControl("txtTXN_AMOUNT") as TextBox;
                TextBox TXN_TYPE = gvr.FindControl("txtTXN_TYPE") as TextBox;
                TextBox OWN_REF = gvr.FindControl("txtOWN_REF") as TextBox;
                TextBox TXN_REF = gvr.FindControl("txtTXN_REF") as TextBox;
                TextBox SUPPLYMENTRY_DET = gvr.FindControl("txtSUPPLYMENTRY_DET") as TextBox;
                Label TXN_UNIQUE_ID = gvr.FindControl("txtTXN_UNIQUE_ID") as Label;

                dr[0] = VALUE_DATE.Text;
                dr[1] = ENTRY_DATE.Text;
                dr[2] = DR_CR_FLAG.Text;
                dr[3] = TXN_AMOUNT.Text;
                dr[4] = TXN_TYPE.Text;
                dr[5] = OWN_REF.Text;
                dr[6] = TXN_REF.Text;
                dr[7] = SUPPLYMENTRY_DET.Text;
                dr[8] = TXN_UNIQUE_ID.Text;
                //TXN_UNIQUE_ID.Text = "0";

                Dt.Rows.Add(dr); // add grid values in to row and add row to the blank table
            }

            dr = Dt.NewRow(); // add last empty row
            //dr[8] = "0";
            Dt.Rows.Add(dr);
            ViewState["dt"] = Dt;
            Gridtxn.DataSource = Dt; // bind new datatable to grid
            Gridtxn.DataBind();
        }
        public DataTable GetTableWithNoData() // returns only structure if the select columns
        {           

            DataTable table = new DataTable();
            table.Columns.Add("VALUE_DATE", typeof(string));
            table.Columns.Add("ENTRY_DATE", typeof(string));
            table.Columns.Add("DR_CR_FLAG", typeof(string));
            table.Columns.Add("TXN_AMOUNT", typeof(string));
            table.Columns.Add("TXN_TYPE", typeof(string));
            table.Columns.Add("OWN_REF", typeof(string));
            table.Columns.Add("TXN_REF", typeof(string));
            table.Columns.Add("SUPPLYMENTRY_DET", typeof(string));
            table.Columns.Add("TXN_UNIQUE_ID", typeof(string));
            return table;
        }




    }
}