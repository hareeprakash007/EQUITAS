using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Globalization;
using ClosedXML.Excel;
using System.IO;
using System.Text;
using System.Xml;

namespace StarRECON
{
    public partial class CBSPostingMaker : System.Web.UI.Page
    {
        RECON_CBS_POSTING_API ObjCbsPosting = new RECON_CBS_POSTING_API();
        RECON_CBS_POSTING_API objTask = new RECON_CBS_POSTING_API();
        string PageName = "CBS Posting Maker";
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
                if (!IsPostBack)
                {
                    DisableControl1();
                    //ObjCbsPosting.BindGridTxn(GridSearch);

                }
                else
                {

                }

            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {

                }
            }
        }
        private void ShowMsgg(string Msg)
        {
            lblMsg.Visible = true;
            if (Msg.Contains("^")) { lblMsg.ForeColor = System.Drawing.Color.Red; }
            else { lblMsg.ForeColor = System.Drawing.Color.Green; }
            lblMsg.Text = Msg.ToString().Replace("^", "");
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        private void DisableControl1()
        {

            //ddlDebitGL.Enabled = false;
            ddlTransactionStatus.Enabled = false;
            ddlIssAcq.Enabled = false;
            txtStartTxnDate.Enabled = false;
            txtTxnDate.Enabled = false;
            ddlEntryType.Enabled = false;
            txtDeviceType.Enabled = false;
            txtRefNUm.Enabled = false;
            txtAccNO.Enabled = false;
            TxtIfscCode.Enabled = false;
            btnFilterSearch.Visible = false;
            btnFileGen.Visible = false;
        }
        private void EnableControl()
        {
            //ddlDebitGL.Enabled = true;
            ddlTransactionStatus.Enabled = true;
            //ddlIssAcq.Enabled = true;
            //txtStartTxnDate.Enabled = true;
            txtTxnDate.Enabled = true;
            ddlEntryType.Enabled = true;
            //txtDeviceType.Enabled = true;
            //txtRefNUm.Enabled = true;
            //txtAccNO.Enabled = true;
            //TxtIfscCode.Enabled = true;
            btnFilterSearch.Visible = true;
        }
        protected void ddlProductName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlProductName.SelectedItem.Text == "N_NEFT")
            {
                EnableControl();
                ObjCbsPosting.Write("LOG ,'" + ddlProductName.SelectedItem.Text.ToString() + "'", Session["LogFileName"].ToString());
            }
        }

        protected void GridSearch_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (ddlEntryType.SelectedItem.Value == "MNSB")
                {
                    Label lblDebitGL = (Label)e.Row.FindControl("lblDebitGL");
                    string DEBIT_GL = lblDebitGL.Text;
                    lblDebitGL.Visible = true;

                    Label lblCreditGL = (Label)e.Row.FindControl("lblCreditGL");
                    string CREDIT_GL = lblDebitGL.Text;
                    lblCreditGL.Visible = true;
                      
                    //string debitGL = DataBinder.Eval(e.Row.DataItem, "DEBIT_GL") as string;
                    //string creditGL = DataBinder.Eval(e.Row.DataItem, "CREDIT_GL") as string;

                    //var lblDebitGL = e.Row.FindControl("lblDebitGL") as Label;
                    //var ddlDebitGL = e.Row.FindControl("ddlDebitGL") as DropDownList;

                    //var lblCreditGL = e.Row.FindControl("lblCreditGL") as Label;
                    //var ddlCreditGL = e.Row.FindControl("ddlCreditGL") as DropDownList;


                    //Label lblTxnDesc = (Label)e.Row.FindControl("lblTxnDesc");
                    //if (lblTxnDesc.Text == "EOD" || lblTxnDesc.Text == "SOD")
                    //{
                    //    lblDebitGL.Visible = true;
                    //    lblCreditGL.Visible = true;
                    //    ddlDebitGL.Visible = false;
                    //    ddlCreditGL.Visible = false;
                    //    //if (lblTxnDesc.Text == "EOD")
                    //    //{
                    //    //    ddlDebitGL.Visible = false;
                    //    //    lblDebitGL.Visible = true;
                    //    //    lblDebitGL.Text = "110040003";

                    //    //    ddlCreditGL.Visible = false;
                    //    //    lblCreditGL.Visible = true;
                    //    //    lblCreditGL.Text = "110040001";
                    //    //}
                    //    //else if (lblTxnDesc.Text == "SOD")
                    //    //{
                    //    //    ddlDebitGL.Visible = false;
                    //    //    lblDebitGL.Visible = true;
                    //    //    lblDebitGL.Text = "110040001";

                    //    //    ddlCreditGL.Visible = false;
                    //    //    lblCreditGL.Visible = true;
                    //    //    lblCreditGL.Text = "110040003";
                    //    //}
                    //    //if (!string.IsNullOrEmpty(debitGL))
                    //    //{
                    //    //    lblDebitGL.Visible = true;
                    //    //    lblDebitGL.Text = debitGL;
                    //    //}
                    //    //if (!string.IsNullOrEmpty(creditGL))
                    //    //{
                    //    //    lblCreditGL.Visible = true;
                    //    //    lblCreditGL.Text = creditGL;
                    //    //}
                    //    //if (ddlDebitGL != null && string.IsNullOrEmpty(debitGL))
                    //    //{
                    //    //    ObjCbsPosting.BindDebitGL(ddlDebitGL, Session["FinId"].ToString(), PageName, ddlProductName.SelectedItem.Text);
                    //    //    ddlDebitGL.Visible = true;
                    //    //}

                    //    //if (ddlCreditGL != null && string.IsNullOrEmpty(creditGL))
                    //    //{
                    //    //    ObjCbsPosting.BindCreditGL(ddlCreditGL, Session["FinId"].ToString(), PageName, ddlProductName.SelectedItem.Text);
                    //    //    ddlCreditGL.Visible = true;
                    //    //}
                    //}
                    //else
                    //{
                    //    lblDebitGL.Visible = true;
                    //    lblCreditGL.Visible = true;
                    //    ddlDebitGL.Visible = false;
                    //    ddlCreditGL.Visible = false;
                    //}
                }
                else if (ddlEntryType.SelectedItem.Value == "NORMAL")
                {
                    string debitGL = DataBinder.Eval(e.Row.DataItem, "DEBIT_GL") as string;
                    string creditGL = DataBinder.Eval(e.Row.DataItem, "CREDIT_GL") as string;
                    string ApiRemarks = DataBinder.Eval(e.Row.DataItem, "REMARKS") as string;

                    var lblDebitGL = e.Row.FindControl("lblDebitGL") as Label;
                    var ddlDebitGL = e.Row.FindControl("ddlDebitGL") as DropDownList;

                    var lblCreditGL = e.Row.FindControl("lblCreditGL") as Label;
                    var TextCreditGL = e.Row.FindControl("txt_CREDIT_GL") as TextBox;

                    var lblRemarks = e.Row.FindControl("lblRemarks") as Label;
                    var TextRemarks = e.Row.FindControl("txtRemarks") as TextBox;

                    string TXN_TYPE = ddlEntryType.Text;

                    if (TXN_TYPE == "NORMAL")
                    {
                        if (!string.IsNullOrEmpty(debitGL))
                        {
                            lblDebitGL.Visible = true;
                            lblDebitGL.Text = debitGL;
                        }



                        if (!string.IsNullOrEmpty(creditGL))
                        {

                            lblCreditGL.Visible = true;
                            lblCreditGL.Text = creditGL;
                        }

                        if (!string.IsNullOrEmpty(ApiRemarks))
                        {

                            lblRemarks.Visible = true;
                            lblRemarks.Text = ApiRemarks;
                            TextRemarks.Visible = false;
                        }



                        if (ddlDebitGL != null && string.IsNullOrEmpty(debitGL))
                        {

                            ObjCbsPosting.BindDebitGL(ddlDebitGL, Session["FinId"].ToString(), PageName, ddlProductName.SelectedItem.Text);
                            ddlDebitGL.Visible = true;
                        }

                        if (TextCreditGL != null && string.IsNullOrEmpty(creditGL))
                        {
                            TextCreditGL.Visible = true;
                        }

                    }
                    //else
                    //{                        
                    //    lblDebitGL.Visible = true;
                    //    lblCreditGL.Visible = true;
                    //    ddlDebitGL.Visible = false;
                    //    TextCreditGL.Visible = false;
                    //}
                }
            }
        }




        protected void ddlTransactionStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlTransactionStatus.SelectedItem.Text == "TO Be Authorize")
            {
                btnFileGen.Visible = false;
                btnCbsPosting.Visible = false;
            }
            else if (ddlTransactionStatus.SelectedItem.Text == "Authorized")
            {
                btnFileGen.Visible = true;
                btnCbsPosting.Visible = false;
            }
            else if (ddlTransactionStatus.SelectedItem.Text == "POSTED")
            {
                btnFileGen.Visible = false;
                btnCbsPosting.Visible = false;
            }
            else if (ddlTransactionStatus.SelectedItem.Text == "NOT POSTED")
            {
                btnFileGen.Visible = false;
                btnCbsPosting.Visible = false;
            }
            else if (ddlTransactionStatus.SelectedItem.Value == "")
            {
                btnFileGen.Visible = false;
                btnCbsPosting.Visible = true;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            objTask.Write("CBS POSTRING MAKER FILTER CLICK");
            DataTable dt = new DataTable();
            int errorCount = 1;
            string errorMessage = "";
            lblMessage.Text = "";
            if (string.IsNullOrEmpty(ddlEntryType.SelectedItem.Value))
            {
                objTask.Write("CBS POSTRING MAKER FILTER CLICK Please select an Transaction Type");
                errorMessage += errorCount++ + ") Please select a Transaction Type! \n";
                //errorMessage += "Please select a Transaction Type!";
            }
            if (string.IsNullOrEmpty(txtTxnDate.Text))
            {
                objTask.Write("CBS POSTRING MAKER FILTER CLICK Please enter a Transaction Date");
                errorMessage += errorCount++ + ") Please enter a Transaction Date!";
                //errorMessage += "   Please enter a Transaction Date!";
            }
            if (!string.IsNullOrEmpty(errorMessage))
            {
                ShowMsg(errorMessage);
                //lblMsg.Visible = true;
            }
            else
            {
                if (ddlTransactionStatus.SelectedItem.Value != "")
                {
                    objTask.Write("CBS POSTRING MAKER FILTER CLICK BASED ON TRANSACTION STATUS");
                    dt = ObjCbsPosting.gridPopulateTxnStatus(GridSearch, "F2", "", txtStartTxnDate.Text, txtTxnDate.Text, txtRefNUm.Text, txtAccNO.Text, ddlProductName.SelectedItem.Text, "", TxtIfscCode.Text, ddlEntryType.SelectedItem.Text, "", ddlTransactionStatus.SelectedItem.Value);
                    lblMsg.Text = "";
                }
                else
                {
                    objTask.Write("CBS POSTRING MAKER FILTER CLICK BIND GRID");
                    dt = ObjCbsPosting.gridPopulateFileGenMakerNew(GridSearch, "F2", "", txtStartTxnDate.Text, txtTxnDate.Text, txtRefNUm.Text, txtAccNO.Text, ddlProductName.SelectedItem.Text, "", TxtIfscCode.Text, ddlEntryType.SelectedItem.Text, "", ddlTransactionStatus.SelectedItem.Value);
                    lblMsg.Text = "";
                }
            }
        }
        

        protected void btnCbsPosting_Click(object sender, EventArgs e)
        {

            objTask.Write("CBS POSTRING MAKER POSTING INITIATED");
            string strMsg = "";
            string txnDate = "";
            lblMessage.Text = "";
            string Debit_GL = string.Empty;
            string Credit_GL = string.Empty;
            string TXN_TYPE = ddlEntryType.Text;
            bool isSelected = false;

            foreach (GridViewRow row in GridSearch.Rows)
            {
                CheckBox chkSelect = (CheckBox)row.FindControl("chkRow1");

                if (chkSelect != null && chkSelect.Checked)
                {
                    isSelected = true;
                    break;
                }
            }
            if (!isSelected)
            {
                objTask.Write("CBS POSTRING MAKER POSTING INITIATED Please select at least one transaction to process");
                ShowMsgg("Please select at least one transaction to process^.");
                return; // Stop the execution here
            }

            if (TXN_TYPE == "MNSB")
            {
                objTask.Write("CBS POSTRING MAKER MNSB TRANSACTIONS INITIATED");
                foreach (GridViewRow row in GridSearch.Rows)
                {
                    CheckBox chkSelect = (CheckBox)row.FindControl("chkRow1");

                    if (chkSelect != null && chkSelect.Checked)
                    {
                        string TxnUniqueID = string.Empty;
                        TxnUniqueID = ((Label)row.FindControl("lblTxnUniqueID")).Text;
                        string TxnDesc = ((Label)row.FindControl("lblTxnDesc")).Text;
                        if (TxnUniqueID == "")
                        {
                            if (TxnDesc == "CA DIFF")
                            {
                                string uniqueID = "DIF" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + Guid.NewGuid().ToString("N").Substring(0, 6);
                                TxnUniqueID = uniqueID;
                            }
                        }
                        string TxnIdentifier = ((Label)row.FindControl("lblTxnIdentifier")).Text;
                        string AccNO = ((Label)row.FindControl("lblAccNO")).Text;
                        string TxnStatus = ((Label)row.FindControl("lblTxnStatus")).Text;
                        string Acc_Iss = ((Label)row.FindControl("lblAccIss")).Text;
                        string Deb_Cre = ((Label)row.FindControl("lblDebCre")).Text;
                        string TxnDate = ((Label)row.FindControl("lblTxnDate")).Text;
                        string SettledDate = ((Label)row.FindControl("lblSettledDate")).Text;
                        string TxnAmount = ((Label)row.FindControl("lblTxnAmount")).Text;
                        if (TxnDesc == "CA DIFF")
                        {
                            if (TxnAmount.Contains("-"))
                            {
                                Deb_Cre = "C";
                            }
                            else
                            {
                                Deb_Cre = "D";
                            }
                        }
                        string SfmsBNO = ((Label)row.FindControl("lblSfmsBatchNO")).Text;
                        string Status = ((Label)row.FindControl("lblStatus_CODE")).Text;
                        string Remarks = ((TextBox)row.FindControl("txtRemarks")).Text;
                        string CbsPostingUniqueID = ((Label)row.FindControl("lblCbsPostingUniqueID")).Text;

                        if (TxnDesc == "SOD" || TxnDesc == "EOD")
                        {
                            Debit_GL = ((Label)row.FindControl("lblDebitGL")).Text;
                            Credit_GL = ((Label)row.FindControl("lblCreditGL")).Text;
                            //DropDownList ddlDebitGL = (DropDownList)row.FindControl("ddlDebitGL");
                            //DropDownList ddlCreditGL = (DropDownList)row.FindControl("ddlCreditGL");

                            //if (ddlDebitGL != null && ddlCreditGL != null)
                            //{
                            //    Debit_GL = ddlDebitGL.SelectedItem.Value;
                            //    if (Debit_GL == "")
                            //    {
                            //        Debit_GL = ((Label)row.FindControl("lblDebitGL")).Text;
                            //    }
                            //    Credit_GL = ddlCreditGL.SelectedItem.Value;
                            //    if (Credit_GL == "")
                            //    {
                            //        Credit_GL = ((Label)row.FindControl("lblCreditGL")).Text;
                            //    }
                            //}

                        }
                        else
                        {
                            Debit_GL = ((Label)row.FindControl("lblDebitGL")).Text;

                            Credit_GL = ((Label)row.FindControl("lblCreditGL")).Text;

                        }

                        //string Debit_GL = ddlDebitGL1.SelectedItem.Value;
                        //string Credit_GL = ddlCreditGL1.SelectedItem.Value;
                        string Product = ddlProductName.SelectedItem.Text;
                        string TxnDetailsType = ddlEntryType.SelectedItem.Value;
                        if (TxnDesc == "SOD" || TxnDesc == "EOD")
                        {
                            if (string.IsNullOrEmpty(Debit_GL) || string.IsNullOrEmpty(Credit_GL))
                            {
                                objTask.Write("CBS POSTRING MAKER POSTING INITIATED Please ensure Debit_GL and Credit_GL are provided for transactions 'SOD' or 'EOD'.");
                                ShowMsg("Please ensure Debit_GL and Credit_GL are provided for transactions 'SOD' or 'EOD'.");
                                return;
                            }
                            else
                            {
                                objTask.Write("CBS POSTRING MAKER MNSB TRANSACTIONS SOD EOD ");
                                ShowMsg(ObjCbsPosting.GridCBSPostingAuthorizeAdd_New(Product, TxnUniqueID, TxnDesc, TxnIdentifier, AccNO, TxnStatus, Acc_Iss, Deb_Cre, TxnDate, SettledDate, TxnAmount, SfmsBNO, Debit_GL, Credit_GL, "TO Be Authorize", "Insert", Status, Remarks, TxnDetailsType, "", CbsPostingUniqueID));
                                lblMsg.Text = "";
                            }
                        }
                        else
                        {
                            objTask.Write("CBS POSTRING MAKER MNSB TRANSACTIONS BIND GRID");
                            ShowMsg(ObjCbsPosting.GridCBSPostingAuthorizeAdd_New(Product, TxnUniqueID, TxnDesc, TxnIdentifier, AccNO, TxnStatus, Acc_Iss, Deb_Cre, TxnDate, SettledDate, TxnAmount, SfmsBNO, Debit_GL, Credit_GL, "TO Be Authorize", "Insert", Status, Remarks, TxnDetailsType, "", CbsPostingUniqueID));
                            lblMsg.Text = "";

                        }


                    }
                }
            }
            else if (TXN_TYPE == "NORMAL")
            {
                objTask.Write("CBS POSTRING MAKER NORMAL TRANSACTIONS INITIATED");
                foreach (GridViewRow row in GridSearch.Rows)
                {
                    CheckBox chkSelect = (CheckBox)row.FindControl("chkRow1");

                    if (chkSelect != null && chkSelect.Checked)
                    {
                        string TxnUniqueID = string.Empty;
                        TxnUniqueID = ((Label)row.FindControl("lblTxnUniqueID")).Text;
                        string TxnDesc = ((Label)row.FindControl("lblTxnDesc")).Text;
                        string TxnIdentifier = ((Label)row.FindControl("lblTxnIdentifier")).Text;
                        string AccNO = ((Label)row.FindControl("lblAccNO")).Text;
                        string TxnStatus = ((Label)row.FindControl("lblTxnStatus")).Text;
                        string Acc_Iss = ((Label)row.FindControl("lblAccIss")).Text;
                        string Deb_Cre = ((Label)row.FindControl("lblDebCre")).Text;
                        string TxnDate = ((Label)row.FindControl("lblTxnDate")).Text;
                        string SettledDate = ((Label)row.FindControl("lblSettledDate")).Text;
                        string TxnAmount = ((Label)row.FindControl("lblTxnAmount")).Text;
                        string SfmsBNO = ((Label)row.FindControl("lblSfmsBatchNO")).Text;
                        string Status = ((Label)row.FindControl("lblStatus_CODE")).Text;
                        string Remarks = ((TextBox)row.FindControl("txtRemarks")).Text;
                        string CbsPostingUniqueID = ((Label)row.FindControl("lblCbsPostingUniqueID")).Text;
                        DropDownList ddlDebitGL = (DropDownList)row.FindControl("ddlDebitGL");
                        TextBox txt_CREDIT_GL = (TextBox)row.FindControl("txt_CREDIT_GL");
                        string Product = ddlProductName.SelectedItem.Text;
                        string lblCreditGL = ((Label)row.FindControl("lblCreditGL")).Text;
                        string lblDebitGL = ((Label)row.FindControl("lblDebitGL")).Text;
                        string TxnDetailsType = ddlEntryType.SelectedItem.Value;
                        if (txt_CREDIT_GL != null && !string.IsNullOrEmpty(txt_CREDIT_GL.Text))
                        {
                            Credit_GL = txt_CREDIT_GL.Text;
                        }
                        else
                        {
                            Credit_GL = lblCreditGL;
                        }
                        if (ddlDebitGL != null && !string.IsNullOrEmpty(ddlDebitGL.SelectedItem.Value))
                        {
                            Debit_GL = ddlDebitGL.SelectedItem.Value;
                        }
                        else
                        {
                            Debit_GL = lblDebitGL;
                        }

                        //if (ddlDebitGL != null && txt_CREDIT_GL != null)
                        //{
                        //    Debit_GL = ddlDebitGL.SelectedItem.Value;
                        //    Credit_GL = txt_CREDIT_GL.Text;
                        //    if (Credit_GL == "")
                        //    {
                        //        Credit_GL = lblCreditGL;
                        //    }
                        //}

                        if (string.IsNullOrEmpty(Debit_GL) || string.IsNullOrEmpty(Credit_GL) || string.IsNullOrEmpty(Remarks))
                        {
                            objTask.Write("CBS POSTRING MAKER NORMAL TRANSACTIONS INITIATED Please ensure Debit_GL, Credit_GL and Remarks have values.");
                            ShowMsgg("Please ensure Debit_GL, Credit_GL and Remarks have values.^");
                            return;
                        }
                        else
                        {
                            objTask.Write("CBS POSTRING MAKER NORMAL TRANSACTIONS BIND GRID");
                            ShowMsg(ObjCbsPosting.GridCBSPostingAuthorizeAdd_New(Product, TxnUniqueID, TxnDesc, TxnIdentifier, AccNO, TxnStatus, Acc_Iss, Deb_Cre, TxnDate, SettledDate, TxnAmount, SfmsBNO, Debit_GL, Credit_GL, "TO Be Authorize", "Insert", Status, Remarks, TxnDetailsType, "", CbsPostingUniqueID));
                            lblMsg.Text = "";
                        }
                    }
                }
            }
            ObjCbsPosting.gridPopulateFileGenMakerNew(GridSearch, "F2", "", HttpContext.Current.Session["ValueDate"].ToString(), HttpContext.Current.Session["Txndate"].ToString(), HttpContext.Current.Session["Refnum"].ToString(), HttpContext.Current.Session["AccountNo"].ToString(), HttpContext.Current.Session["ProductType"].ToString(), "", HttpContext.Current.Session["IFSC_Code"].ToString(), HttpContext.Current.Session["Type"].ToString(), "", HttpContext.Current.Session["Transaction_Status"].ToString());
        }



        protected void btnDownload_Click(object sender, EventArgs e)
        {
            objTask.Write("CBS POSTRING MAKER BUTTON DOWNLOAD CLICK INITIATED");
            DataTable dt = new DataTable();
            lblMessage.Text = "";
            try
            {
                if (Session["Mode"].ToString() == "D")
                {
                    foreach (DataControlField column in GridSearch.Columns)
                    {
                        if (column is TemplateField)
                        {
                            dt.Columns.Add(column.HeaderText);
                        }
                    }

                    dt.Columns.Remove("Column1");
                    foreach (GridViewRow row in GridSearch.Rows)
                    {
                        CheckBox chkRow = (CheckBox)row.FindControl("chkRow1");
                        if (chkRow != null && chkRow.Checked)
                        {
                            DataRow dr = dt.NewRow();
                            dr["TXN_UNI_ID"] = ((Label)row.FindControl("lblTxnUniqueID")).Text;
                            //if (((Label)row.FindControl("lblTxnDesc")).Text == "CA DIFF")
                            //{
                            //    string uniqueID = "DIF" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + Guid.NewGuid().ToString("N").Substring(0, 6);
                            //    dr["TXN_UNI_ID"] = uniqueID.ToString();
                            //}
                            dr["TXN_DESC"] = ((Label)row.FindControl("lblTxnDesc")).Text;
                            dr["TXN_IDENTIFIER"] = ((Label)row.FindControl("lblTxnIdentifier")).Text;
                            dr["ACC_NO"] = ((Label)row.FindControl("lblAccNO")).Text;
                            dr["TXN_STATUS"] = ((Label)row.FindControl("lblTxnStatus")).Text;
                            dr["ACC_ISS"] = ((Label)row.FindControl("lblAccIss")).Text;
                            dr["DEB_CRE"] = ((Label)row.FindControl("lblDebCre")).Text;
                            dr["DEBIT_GL"] = ((Label)row.FindControl("lblDebitGL")).Text;
                            dr["CREDIT_GL"] = ((Label)row.FindControl("lblCreditGL")).Text;
                            dr["TXN_DATE"] = ((Label)row.FindControl("lblTxnDate")).Text;
                            dr["SETTLED_DATE"] = ((Label)row.FindControl("lblSettledDate")).Text;
                            dr["TXN_AMOUNT"] = ((Label)row.FindControl("lblTxnAmount")).Text;
                            dr["SFMS_BATCH_NO"] = ((Label)row.FindControl("lblSfmsBatchNO")).Text;
                            dr["CHECKER_REMARKS"] = ((Label)row.FindControl("lblCHECKER_REMARKS")).Text;
                            dr["STATUS"] = ((Label)row.FindControl("lblStatus_CODE")).Text;
                            dr["REMARKS"] = ((TextBox)row.FindControl("txtRemarks")).Text;
                            dt.Rows.Add(dr);
                        }
                    }
                    if (dt.Rows.Count == 0)
                    {
                        foreach (GridViewRow row in GridSearch.Rows)
                        {
                            DataRow dr = dt.NewRow();
                            dr["TXN_UNI_ID"] = ((Label)row.FindControl("lblTxnUniqueID")).Text;
                            //if (((Label)row.FindControl("lblTxnDesc")).Text == "CA DIFF")
                            //{
                            //    string uniqueID = "DIF" + DateTime.Now.ToString("yyyyMMddHHmmss") + "_" + Guid.NewGuid().ToString("N").Substring(0, 6);
                            //    dr["TXN_UNI_ID"] = uniqueID.ToString();
                            //}
                            dr["TXN_DESC"] = ((Label)row.FindControl("lblTxnDesc")).Text;
                            dr["TXN_IDENTIFIER"] = ((Label)row.FindControl("lblTxnIdentifier")).Text;
                            dr["ACC_NO"] = ((Label)row.FindControl("lblAccNO")).Text;
                            dr["TXN_STATUS"] = ((Label)row.FindControl("lblTxnStatus")).Text;
                            dr["ACC_ISS"] = ((Label)row.FindControl("lblAccIss")).Text;
                            dr["DEB_CRE"] = ((Label)row.FindControl("lblDebCre")).Text;
                            dr["DEBIT_GL"] = ((Label)row.FindControl("lblDebitGL")).Text;
                            dr["CREDIT_GL"] = ((Label)row.FindControl("lblCreditGL")).Text;
                            dr["TXN_DATE"] = ((Label)row.FindControl("lblTxnDate")).Text;
                            dr["SETTLED_DATE"] = ((Label)row.FindControl("lblSettledDate")).Text;
                            dr["TXN_AMOUNT"] = ((Label)row.FindControl("lblTxnAmount")).Text;
                            dr["SFMS_BATCH_NO"] = ((Label)row.FindControl("lblSfmsBatchNO")).Text;
                            dr["CHECKER_REMARKS"] = ((Label)row.FindControl("lblCHECKER_REMARKS")).Text;
                            dr["STATUS"] = ((Label)row.FindControl("lblStatus_CODE")).Text;
                            dr["REMARKS"] = ((TextBox)row.FindControl("txtRemarks")).Text;
                            dt.Rows.Add(dr);
                        }
                    }
                    ExportToExcel(dt, Session["ProductType"].ToString());

                }
            }
            catch (Exception ex)
            {
                ObjCbsPosting.Write("LOG ,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
            }
            finally
            {
                // Response.End();
            }
        }

        private void ExportToExcel(DataTable dt, string fileName)
        {
            objTask.Write("CBS POSTRING MAKER EXPORT TO EXCEL");
            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt, "Sheet1");
                HttpResponse response = HttpContext.Current.Response;
                string currentDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string fileNames = fileName + "_" + currentDateTime.Replace(":", "-").Replace(" ", "_"); // Format date-time for filenames
                response.Clear();
                response.Buffer = true;
                response.Charset = "";
                response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                response.AddHeader("content-disposition", "attachment;filename=" + fileNames + ".XLSX");

                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    stream.WriteTo(response.OutputStream);
                    response.Flush();
                    response.SuppressContent = true;
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
            }
        }
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            objTask.Write("CBS POSTRING MAKER BUTTON UPLOAD CLICK INITIATED");
            if (fuExcelUpload.HasFile)
            {
                string TXN_TYPE = ddlEntryType.Text;
                if (TXN_TYPE == "NORMAL")
                {



                    string filePath = Path.Combine(Server.MapPath("~/Files/CBS_Upload"), fuExcelUpload.FileName);
                    if (!Directory.Exists(Server.MapPath("~/Files/CBS_Upload")))
                    {
                        Directory.CreateDirectory(Server.MapPath("~/Files/CBS_Upload"));
                    }

                    fuExcelUpload.SaveAs(filePath);
                    DataTable dtExcel = new DataTable();
                    using (XLWorkbook workBook = new XLWorkbook(filePath))
                    {
                        IXLWorksheet worksheet = workBook.Worksheet(1);
                        bool firstRow = true;
                        List<string> columnNames = new List<string>();

                        foreach (IXLRow row in worksheet.RowsUsed())
                        {
                            if (firstRow)
                            {
                                foreach (IXLCell cell in row.CellsUsed())
                                {
                                    string columnName = cell.Value.ToString().Trim();
                                    columnNames.Add(columnName);
                                    dtExcel.Columns.Add(columnName);
                                }
                                firstRow = false;
                            }
                            else
                            {
                                DataRow dataRow = dtExcel.NewRow();
                                int columnIndex = 0;
                                foreach (string columnName in columnNames)
                                {
                                    IXLCell cell = row.Cell(columnIndex + 1);
                                    dataRow[columnName] = cell.Value.ToString().Trim();
                                    columnIndex++;
                                }

                                dtExcel.Rows.Add(dataRow);
                            }
                        }
                    }

                    //ObjCbsPosting.datatableUpdate(dtExcel, txtRefNUm.Text);

                    //DataTable dt = new DataTable();
                    //dt = ObjCbsPosting.gridPopulateFileGenMakerNew(GridSearch, "F2", "", "", HttpContext.Current.Session["Txndate"].ToString(), "", "", Session["ProductType"].ToString(), "", "", HttpContext.Current.Session["Type"].ToString(), "", HttpContext.Current.Session["Transaction_Status"].ToString());

                    //CheckGridRowsBasedOnDataTable(dtExcel);

                    //// Match TXN_UNIQUE_ID and update status
                    foreach (GridViewRow row in GridSearch.Rows)
                    {
                        Label lblTxnID = (Label)row.FindControl("lblTxnUniqueID");
                        Label lblAMount = (Label)row.FindControl("lblTxnAmount");
                        Label lblStatus = (Label)row.FindControl("lblStatus_CODE");
                        Label lblCreditGL = (Label)row.FindControl("lblCreditGL");
                        Label lblDebitGL = (Label)row.FindControl("lblDebitGL");
                        Label lblRemarks = (Label)row.FindControl("lblRemarks");

                        DropDownList ddlCreditGL = (DropDownList)row.FindControl("ddlCreditGL");
                        DropDownList ddlDebitGL = (DropDownList)row.FindControl("ddlDebitGL");
                        TextBox txtCreditGL = (TextBox)row.FindControl("txt_CREDIT_GL");
                        TextBox txtCbsRemarks = (TextBox)row.FindControl("txtRemarks");

                        if (lblTxnID != null && lblStatus != null)
                        {
                            string txnID = lblTxnID.Text.ToString().Trim();
                            string amount = lblAMount.Text.ToString().Trim();
                            string condition = "TXN_UNI_ID = '" + txnID + "' AND TXN_AMOUNT = '" + amount + "'";
                            DataRow[] matchingRows = dtExcel.Select(condition);

                            //DataRow[] matchingRows = dtExcel.Select("TXN_UNI_ID = '" + txnID + "'");

                            if (matchingRows.Length > 0)
                            {
                                lblStatus.Text = matchingRows[0]["STATUS"].ToString(); // Update Status
                                lblCreditGL.Text = matchingRows[0]["CREDIT_GL"].ToString();
                                lblDebitGL.Text = matchingRows[0]["DEBIT_GL"].ToString();
                                lblRemarks.Text = matchingRows[0]["REMARKS"].ToString();

                                if (!string.IsNullOrEmpty(matchingRows[0]["DEBIT_GL"].ToString()))
                                {
                                    ddlDebitGL.Visible = false;
                                    lblDebitGL.Visible = true;
                                    lblDebitGL.Text = matchingRows[0]["DEBIT_GL"].ToString();
                                }
                                else
                                {
                                    ddlDebitGL.Visible = true;
                                    lblDebitGL.Visible = false;
                                }

                                if (!string.IsNullOrEmpty(matchingRows[0]["CREDIT_GL"].ToString()))
                                {
                                    ddlCreditGL.Visible = false;
                                    lblCreditGL.Visible = true;
                                    lblCreditGL.Text = matchingRows[0]["CREDIT_GL"].ToString();
                                    txtCreditGL.Visible = false;
                                }
                                else
                                {
                                    ddlCreditGL.Visible = false;
                                    txtCreditGL.Text = string.Empty;
                                }

                                if (!string.IsNullOrEmpty(matchingRows[0]["REMARKS"].ToString()))
                                {
                                    lblRemarks.Visible = false;
                                    txtCbsRemarks.Text = matchingRows[0]["REMARKS"].ToString();
                                }
                                else
                                {
                                    lblRemarks.Visible = false;
                                    //txtCreditGL.Text = string.Empty;
                                }
                                //ddlCreditGL,txt_CREDIT_GL,lblCreditGL,lblDebitGL,ddlDebitGL
                            }
                        }
                    }
                    CheckGridRowsBasedOnDataTable(dtExcel);
                    objTask.Write("CBS POSTRING MAKER BUTTON UPLOAD CLICK Grid updated successfully!");
                    lblMessage.Text = "Grid updated successfully!";



                }
                else if (TXN_TYPE == "MNSB")
                {


                    string filePath = Path.Combine(Server.MapPath("~/Files/CBS_Upload"), fuExcelUpload.FileName);
                    if (!Directory.Exists(Server.MapPath("~/Files/CBS_Upload")))
                    {
                        Directory.CreateDirectory(Server.MapPath("~/Files/CBS_Upload"));
                    }

                    fuExcelUpload.SaveAs(filePath);
                    DataTable dtExcel = new DataTable();
                    using (XLWorkbook workBook = new XLWorkbook(filePath))
                    {
                        IXLWorksheet worksheet = workBook.Worksheet(1);
                        bool firstRow = true;
                        List<string> columnNames = new List<string>();

                        foreach (IXLRow row in worksheet.RowsUsed())
                        {
                            if (firstRow)
                            {
                                foreach (IXLCell cell in row.CellsUsed())
                                {
                                    string columnName = cell.Value.ToString().Trim();
                                    columnNames.Add(columnName);
                                    dtExcel.Columns.Add(columnName);
                                }
                                firstRow = false;
                            }
                            else
                            {
                                DataRow dataRow = dtExcel.NewRow();
                                int columnIndex = 0;
                                foreach (string columnName in columnNames)
                                {
                                    IXLCell cell = row.Cell(columnIndex + 1);
                                    dataRow[columnName] = cell.Value.ToString().Trim();
                                    columnIndex++;
                                }

                                dtExcel.Rows.Add(dataRow);
                            }
                        }
                    }

                    //ObjCbsPosting.datatableUpdate(dtExcel, txtRefNUm.Text);

                    //DataTable dt = new DataTable();
                    //dt = ObjCbsPosting.gridPopulateFileGenMakerNew(GridSearch, "F2", "", "", HttpContext.Current.Session["Txndate"].ToString(), "", "", Session["ProductType"].ToString(), "", "", HttpContext.Current.Session["Type"].ToString(), "", HttpContext.Current.Session["Transaction_Status"].ToString());

                    //CheckGridRowsBasedOnDataTable(dtExcel);

                    //// Match TXN_UNIQUE_ID and update status
                    foreach (GridViewRow row in GridSearch.Rows)
                    {
                        Label lblTxnID = (Label)row.FindControl("lblTxnUniqueID");
                        Label lblAMount = (Label)row.FindControl("lblTxnAmount");
                        Label lblTXN_DESC = (Label)row.FindControl("lblTxnDesc");

                        Label lblStatus = (Label)row.FindControl("lblStatus_CODE");
                        Label lblCreditGL = (Label)row.FindControl("lblCreditGL");
                        Label lblDebitGL = (Label)row.FindControl("lblDebitGL");
                        Label lblRemarks = (Label)row.FindControl("lblRemarks");

                        DropDownList ddlCreditGL = (DropDownList)row.FindControl("ddlCreditGL");
                        DropDownList ddlDebitGL = (DropDownList)row.FindControl("ddlDebitGL");
                        TextBox txtCreditGL = (TextBox)row.FindControl("txt_CREDIT_GL");
                        TextBox txtCbsRemarks = (TextBox)row.FindControl("txtRemarks");

                        if (lblTxnID != null && lblStatus != null)
                        {
                            string txnID = lblTxnID.Text.ToString().Trim();
                            string TXN_DESC = lblTXN_DESC.Text.ToString().Trim();
                            string amount = lblAMount.Text.ToString().Trim();
                            string condition = "TXN_UNI_ID = '" + txnID + "' AND TXN_AMOUNT = '" + amount + "'";
                            DataRow[] matchingRows = dtExcel.Select(condition);
                            //DataRow[] matchingRows = dtExcel.Select("TXN_UNI_ID = '" + txnID + "'");

                            if (TXN_DESC == "SOD" || TXN_DESC == "EOD")
                            {


                                if (matchingRows.Length > 0)
                                {
                                    lblStatus.Text = matchingRows[0]["STATUS"].ToString(); // Update Status
                                    lblCreditGL.Text = matchingRows[0]["CREDIT_GL"].ToString();
                                    lblDebitGL.Text = matchingRows[0]["DEBIT_GL"].ToString();
                                    lblRemarks.Text = matchingRows[0]["REMARKS"].ToString();

                                    if (!string.IsNullOrEmpty(matchingRows[0]["DEBIT_GL"].ToString()))
                                    {
                                        ddlDebitGL.Visible = false;
                                        lblDebitGL.Visible = true;
                                        lblDebitGL.Text = matchingRows[0]["DEBIT_GL"].ToString();
                                    }
                                    else
                                    {
                                        ddlDebitGL.Visible = true;

                                    }

                                    if (!string.IsNullOrEmpty(matchingRows[0]["CREDIT_GL"].ToString()))
                                    {
                                        ddlCreditGL.Visible = false;
                                        txtCreditGL.Visible = false;
                                        lblCreditGL.Visible = true;
                                        lblCreditGL.Text = matchingRows[0]["CREDIT_GL"].ToString();
                                    }
                                    else
                                    {
                                        ddlCreditGL.Visible = true;
                                        txtCreditGL.Visible = false;
                                    }

                                    if (!string.IsNullOrEmpty(matchingRows[0]["REMARKS"].ToString()))
                                    {
                                        lblRemarks.Visible = false;
                                        txtCbsRemarks.Visible = true;
                                        txtCbsRemarks.Text = matchingRows[0]["REMARKS"].ToString();

                                    }
                                    else
                                    {
                                        txtCbsRemarks.Visible = true;
                                        //lblRemarks.Visible = false;
                                        //txtCreditGL.Text = string.Empty;
                                    }
                                    //ddlCreditGL,txt_CREDIT_GL,lblCreditGL,lblDebitGL,ddlDebitGL
                                }


                            }
                            else
                            {


                                if (matchingRows.Length > 0)
                                {
                                    lblStatus.Text = matchingRows[0]["STATUS"].ToString();
                                    lblRemarks.Text = matchingRows[0]["REMARKS"].ToString();
                                    if (!string.IsNullOrEmpty(matchingRows[0]["REMARKS"].ToString()))
                                    {
                                        lblRemarks.Visible = false;
                                        txtCbsRemarks.Visible = true;
                                        txtCbsRemarks.Text = matchingRows[0]["REMARKS"].ToString();

                                    }
                                    else
                                    {
                                        txtCbsRemarks.Visible = true;
                                        //lblRemarks.Visible = false;
                                        //txtCreditGL.Text = string.Empty;
                                    }
                                }
                            }


                        }
                    }
                    CheckGridRowsBasedOnDataTable(dtExcel);
                    objTask.Write("CBS POSTRING MAKER BUTTON UPLOAD CLICK MNSB TXNS Grid updated successfully!");
                    lblMessage.Text = "Grid updated successfully!";





                }

            }
            else
            {
                lblMessage.Text = "Please upload an Excel file.";
            }
        }

        protected void CheckGridRowsBasedOnDataTable(DataTable dtExcel)
        {


            Dictionary<string, string> txnStatusDict = new Dictionary<string, string>();

            foreach (DataRow row in dtExcel.Rows)
            {
                string key = row["TXN_UNI_ID"].ToString().Trim();
                string value = row["STATUS"].ToString().Trim();

                if (!txnStatusDict.ContainsKey(key))
                {

                    txnStatusDict.Add(key, value);
                }
                else
                {


                }
            }


            foreach (GridViewRow row in GridSearch.Rows)
            {
                Label lblTxnID = (Label)row.FindControl("lblTxnUniqueID");
                CheckBox chkRow = (CheckBox)row.FindControl("chkRow1");

                if (lblTxnID != null && chkRow != null)
                {
                    string txnID = lblTxnID.Text.Trim();

                    string status;
                    if (txnStatusDict.TryGetValue(txnID, out status) && status.Equals("SUCCESS", StringComparison.OrdinalIgnoreCase))
                    {
                        chkRow.Checked = true;
                    }
                }
            }


            //foreach (GridViewRow row in GridSearch.Rows)
            //{
            //    Label lblTxnID = (Label)row.FindControl("lblTxnUniqueID"); // Find TXN_UNI_ID label
            //    CheckBox chkRow = (CheckBox)row.FindControl("chkRow1"); // Find checkbox

            //    if (lblTxnID != null && chkRow != null)
            //    {
            //        string txnID = lblTxnID.Text.Trim();

            //        // Check if TXN_UNI_ID exists in dtExcel
            //        DataRow[] matchingRows = dtExcel.Select("CONVERT(TXN_UNI_ID, 'System.String') = '" + txnID + "'");



            //        if (matchingRows.Length > 0)
            //        {
            //            chkRow.Checked = true; // Check the checkbox if TXN_UNI_ID exists
            //        }
            //    }
            //}
        }

        protected void BtnFileGenration_Click(object sender, EventArgs e)
        {
            List<string> txnUniqueIDList = new List<string>();

            //GEFULIST obj = new GEFULIST();


            //List<TransactionDetail> transactionDetails = new List<TransactionDetail>();
            bool isSelected = false;
            foreach (GridViewRow row in GridSearch.Rows)
            {
                CheckBox chkRow = (CheckBox)row.FindControl("chkRow1");

                if (chkRow != null && chkRow.Checked)
                {
                    isSelected = true;
                    break;
                }
            }
            if (!isSelected)
            {
                ShowMsg("Please select at least one transaction to process^.");
                return; // Stop the execution here
            }
            if (ddlEntryType.SelectedItem.Text != "--Select--" && ddlEntryType.SelectedItem.Text != "")
            {
                // Create a StringBuilder to store the GEFU file content
                StringBuilder gefuContent = new StringBuilder();
                string filePath = Server.MapPath("~/GeneratedFiles/");
                string batchNumber = DateTime.Now.ToString("yyyyMMddHHmm");
                string fileName = "NEFT_IW_OW_" + DateTime.Now.ToString("ddMMyyyy") + "_" + batchNumber + ".txt";

                string hearderfields = "";
                string rec_type = "";
                string date_create = "";
                string bodyLine = "";

                // Body Field variable declaration
                string B_rec_type = "";
                string B_typ_txn = "";
                string B_cod_acct_no = "";
                String B_D_cod_acct_no = "";
                string B_cod_cc_brn = "";
                string B_cod_txn = "";
                string B_dat_txn = "";
                string B_cod_drcr = "";
                string B_dat_value = "";
                string B_txn_currency = "";
                string B_amt_txn_lcy = "";
                string B_amt_txn_tcy = "";
                string B_conv_rate = "";
                string B_reference_no = "";
                string B_ref_doc_no = "";
                string B_txt_txn_desc = "";
                string B_benef_ic = "";
                string B_benef_name = "";
                string B_benef_add1 = "";
                string B_benef_add2 = "";
                string B_benef_add3 = "";
                string B_benef_city = "";
                string B_benef_state = "";
                string B_benef_cntry = "";
                string B_benef_zip = "";
                string B_flg_option = "";
                string B_cod_issuer = "";
                string B_cod_pay_brn = "";
                string B_flg_fdt = "";
                string B_cod_mis_code = "";
                string CA_DIFF_DESC = "";
                string DEBIT_GL = "";
                string CREDIT_GL = "";
                string B_EOS_DR_cod_acct_no = "";
                string B_EOS_CR_cod_acct_no = "";
                string B_Type_Txn_DR = "";
                string B_Type_Txn_CR = "";
                string B_cod_txn_open_DR = "";
                string B_cod_txn_open_CR = "";


                string bodyfields = "";

                double F_sumof_dr_amount = 0;
                double F_sumof_cr_amount = 0;

                int F_sumof_dr_count = 0;
                int F_sumof_cr_count = 0;
                double Amount = 0;

                // Footer Field variable declaration
                string footerfields = "";
                string F_rec_type = "";
                string F_no_of_dr = "";
                string F_amt_dr = "";
                string F_no_of_cr = "";
                string F_amt_cr = "";


                // Load the XML document once (not inside the loop)
                XmlDocument XMLDom = new XmlDocument();
                XMLDom.Load(HttpContext.Current.Request.PhysicalApplicationPath + "XmlFiles/NEFT_GEFU_GEN.xml");

                // Retrieve header fields and lengths from XML
                hearderfields = XMLDom.SelectSingleNode("CONFIGURATION/HEADER_MESSAGE/HEADER_MESSAGE_FIELD").InnerText.ToString();
                string[] Header_fld_split = hearderfields.Split(',');

                string fldLength = XMLDom.SelectSingleNode("CONFIGURATION/HEADER_MESSAGE/VALIDLENGTH").InnerText.ToString();
                int[] Header_split = Array.ConvertAll(fldLength.Split(','), int.Parse);

                // Prepare h_input (use appropriate values based on your actual data)
                string[] h_input = new string[2];
                h_input[0] = "1";
                h_input[1] = DateTime.Now.ToString("yyyyMMdd");

                int item1 = 0;

                // Loop through header fields and their corresponding lengths
                for (int i = 0; i < Header_fld_split.Length; i++)
                {
                    // Process based on the header name
                    if (Header_fld_split[i] == "rec_type")
                    {
                        item1 = Header_split[i] - h_input[0].Length;
                        rec_type = h_input[0] + new string(' ', item1); // Padding with spaces
                    }
                    else if (Header_fld_split[i] == "date_create")
                    {
                        item1 = Header_split[i] - h_input[1].Length;
                        date_create = h_input[1] + new string(' ', item1); // Padding with spaces

                        // Combine rec_type and date_create for the final body line
                        bodyLine = rec_type + date_create;

                        // Append the body line to the GEFU content
                        gefuContent.AppendLine(bodyLine);
                    }
                }

                // Iterate over selected rows in GridView
                foreach (GridViewRow row in GridSearch.Rows)
                {
                    CheckBox chkRow = (CheckBox)row.FindControl("chkRow1");

                    if (chkRow != null && chkRow.Checked)
                    {
                        // Body of the content
                        string TxnUniqueID = ((Label)row.FindControl("lblTxnUniqueID")).Text;
                        txnUniqueIDList.Add(TxnUniqueID);
                        //ObjCbsPosting.InsertBatchNumberGefu(batchNumber, TxnUniqueID, "GefuInitiated");
                        // Retrieve header fields and lengths from XML
                        bodyfields = XMLDom.SelectSingleNode("CONFIGURATION/BODYMSG/BODYMSG_MESSAGE_FIELD").InnerText.ToString();
                        string[] Bdy_fld_split = bodyfields.Split(',');

                        string Bdy_fldLength = XMLDom.SelectSingleNode("CONFIGURATION/BODYMSG/BDY_VALIDLENGTH").InnerText.ToString();
                        int[] Bdy_split = Array.ConvertAll(Bdy_fldLength.Split(','), int.Parse);

                        CA_DIFF_DESC = ((Label)row.FindControl("lblTxnDesc")).Text;
                        DEBIT_GL = ((Label)row.FindControl("lblDebitGL")).Text;
                        CREDIT_GL = ((Label)row.FindControl("lblCreditGL")).Text;

                        // Prepare h_input (use appropriate values based on your actual data)
                        string[] B_input = new string[30];
                        B_input[0] = "2";
                        if (ddlEntryType.SelectedItem.Text == "MNSB")
                        {
                            B_input[1] = "03";
                        }
                        else
                        {
                            B_input[1] = "01";
                        }
                        B_input[2] = ((Label)row.FindControl("lblAccNO")).Text; // Need to change 


                        B_input[3] = "09999";
                        B_input[4] = ""; //Need to Change

                        B_input[5] = DateTime.Now.ToString("yyyyMMdd");
                        B_input[6] = ((Label)row.FindControl("lblDebCre")).Text;
                        B_input[7] = DateTime.Now.ToString("yyyyMMdd");
                        B_input[8] = "1";
                        B_input[9] = ((Label)row.FindControl("lblTxnAmount")).Text;
                        //if (CA_DIFF_DESC == "CA DIFF")
                        //{
                        //    if (B_input[9].Contains("-"))
                        //    {
                        //        B_cod_drcr = "C";
                        //    }
                        //    else
                        //    {
                        //        B_cod_drcr = "D";
                        //    }
                        //}
                        B_input[10] = ((Label)row.FindControl("lblTxnAmount")).Text;
                        B_input[11] = "1";


                        string txnDateText = ((Label)row.FindControl("lblTxnDate")).Text;
                        DateTime txnDate;
                        if (DateTime.TryParse(txnDateText, out txnDate))
                        {
                            // If the date parsing is successful, format the date as "yyyyMMdd"
                            B_input[12] = txnDate.ToString("ddMMyyyy");
                        }
                        string valueDateText = ((Label)row.FindControl("lblSettledDate")).Text;
                        DateTime valueDate;
                        if (DateTime.TryParse(valueDateText, out valueDate))
                        {
                            // If the date parsing is successful, format the date as "yyyyMMdd"
                            B_input[13] = valueDate.ToString("ddMMyyyy");
                        }
                        if (CA_DIFF_DESC == "GL OPEN ENTRY" || CA_DIFF_DESC == "SFMS OPEN ENTRY")
                        {
                            B_input[14] = ((Label)row.FindControl("lblRemarks")).Text;
                        }
                        else
                        {
                            B_input[14] = ((Label)row.FindControl("lblTxnIdentifier")).Text;
                        }
                        B_input[15] = " ";
                        B_input[16] = " ";
                        B_input[17] = " ";
                        B_input[18] = " ";
                        B_input[19] = " ";
                        B_input[20] = " ";
                        B_input[21] = " ";
                        B_input[22] = " ";
                        B_input[23] = " ";
                        B_input[24] = "30";
                        B_input[25] = " ";
                        B_input[26] = " ";
                        B_input[27] = "N";
                        B_input[28] = " ";




                        // Loop through header fields and their corresponding lengths
                        for (int i = 0; i < Bdy_fld_split.Length; i++)
                        {
                            // Process based on the header name
                            if (Bdy_fld_split[i] == "rec_type")
                            {
                                item1 = Bdy_split[i] - B_input[0].Length;
                                B_rec_type = B_input[0] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "typ_txn")
                            {
                                item1 = Bdy_split[i] - B_input[1].Length;
                                B_typ_txn = B_input[1] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "cod_acct_no")
                            {
                                if (CA_DIFF_DESC == "EOD" || CA_DIFF_DESC == "SOD")
                                {
                                    if (DEBIT_GL != "")
                                    {
                                        B_input[2] = DEBIT_GL;
                                        item1 = Bdy_split[i] - B_input[2].Length;
                                        B_EOS_DR_cod_acct_no = B_input[2] + new string(' ', item1);
                                    }
                                    if (CREDIT_GL != "")
                                    {
                                        B_input[2] = CREDIT_GL;
                                        item1 = Bdy_split[i] - B_input[2].Length;
                                        B_EOS_CR_cod_acct_no = B_input[2] + new string(' ', item1);
                                    }
                                }
                                if (CA_DIFF_DESC == "GL OPEN ENTRY" || CA_DIFF_DESC == "SFMS OPEN ENTRY")
                                {
                                    if (DEBIT_GL != "")
                                    {
                                        B_input[2] = DEBIT_GL;
                                        item1 = Bdy_split[i] - B_input[2].Length;
                                        B_EOS_DR_cod_acct_no = B_input[2] + new string(' ', item1);
                                    }
                                    if (CREDIT_GL != "")
                                    {
                                        B_input[2] = CREDIT_GL;
                                        item1 = Bdy_split[i] - B_input[2].Length;
                                        B_EOS_CR_cod_acct_no = B_input[2] + new string(' ', item1);
                                    }
                                }
                                else
                                {
                                    item1 = Bdy_split[i] - B_input[2].Length;
                                    B_cod_acct_no = B_input[2] + new string(' ', item1); // Padding with spaces
                                }


                                //if (ddlDebitGL1.SelectedItem.Text != "--Select--")
                                //{
                                //    item1 = Bdy_split[i] - ddlDebitGL1.SelectedItem.Text.Length;
                                //    B_D_cod_acct_no = ddlDebitGL1.SelectedItem.Text + new string(' ', item1);
                                //}
                                //if (txtCreditGL.Text.ToString() != "")
                                //{
                                //    B_cod_acct_no = "";
                                //    item1 = Bdy_split[i] - txtCreditGL.Text.Length;
                                //    B_cod_acct_no = txtCreditGL.Text + new string(' ', item1);
                                //}
                            }
                            if (Bdy_fld_split[i] == "cod_cc_brn")
                            {
                                item1 = Bdy_split[i] - B_input[3].Length;
                                B_cod_cc_brn = B_input[3] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "cod_txn")
                            {
                                if (CA_DIFF_DESC == "CA DIFF" || ddlEntryType.SelectedItem.Text == "MNSB")
                                {
                                    if (B_input[6] == "C")
                                    {
                                        B_input[4] = "1460";
                                        item1 = Bdy_split[i] - B_input[4].Length;
                                        B_cod_txn = B_input[4] + new string(' ', item1); // Padding with spaces
                                    }
                                    else
                                    {
                                        B_input[4] = "1060";
                                        item1 = Bdy_split[i] - B_input[4].Length;
                                        B_cod_txn = B_input[4] + new string(' ', item1); // Padding with spaces
                                    }
                                }
                                if (CA_DIFF_DESC == "GL OPEN ENTRY" || CA_DIFF_DESC == "SFMS OPEN ENTRY")
                                {
                                    item1 = Bdy_split[i] - B_input[4].Length;
                                    B_cod_txn = B_input[4] + new string(' ', item1); // Padding with spaces
                                }
                            }
                            if (Bdy_fld_split[i] == "dat_txn")
                            {
                                item1 = Bdy_split[i] - B_input[5].Length;
                                B_dat_txn = B_input[5] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "cod_drcr")
                            {
                                item1 = Bdy_split[i] - B_input[6].Length;
                                B_cod_drcr = B_input[6] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "dat_value")
                            {
                                item1 = Bdy_split[i] - B_input[7].Length;
                                B_dat_value = B_input[7] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "txn_currency")
                            {
                                item1 = Bdy_split[i] - B_input[8].Length;
                                B_txn_currency = B_input[8] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "amt_txn_lcy")
                            {
                                if (CA_DIFF_DESC == "CA DIFF")
                                {
                                    if (B_input[9].Contains("-"))
                                    {
                                        B_input[9] = B_input[9].Replace("-", "");
                                        Amount = Convert.ToDouble(B_input[9]) * 100;
                                        B_input[9] = Convert.ToString(Amount);
                                        item1 = Bdy_split[i] - B_input[9].Length;
                                        B_amt_txn_lcy = B_input[9] + new string(' ', item1);
                                        B_cod_drcr = "C";
                                        //B_cod_txn = "1060";
                                    }
                                    else
                                    {
                                        Amount = Convert.ToDouble(B_input[9]) * 100;
                                        B_input[9] = Convert.ToString(Amount);
                                        //B_input[9] = B_input[9].Replace(".", "");
                                        item1 = Bdy_split[i] - B_input[9].Length;
                                        B_amt_txn_lcy = B_input[9] + new string(' ', item1);
                                        B_cod_drcr = "D";
                                        // B_cod_txn = "1460";
                                    }
                                }
                                else
                                {
                                    Amount = Convert.ToDouble(B_input[9]) * 100;
                                    B_input[9] = Convert.ToString(Amount);
                                    //B_input[9] = B_input[9].Replace(".", "");
                                    item1 = Bdy_split[i] - B_input[9].Length;
                                    B_amt_txn_lcy = B_input[9] + new string(' ', item1);
                                }
                            }
                            if (Bdy_fld_split[i] == "amt_txn_tcy")
                            {
                                if (CA_DIFF_DESC == "CA DIFF")
                                {
                                    if (B_input[10].Contains("-"))
                                    {
                                        B_input[10] = B_input[10].Replace("-", "");
                                        Amount = Convert.ToDouble(B_input[10]) * 100;
                                        B_input[10] = Convert.ToString(Amount);
                                        item1 = Bdy_split[i] - B_input[10].Length;
                                        B_amt_txn_tcy = B_input[10] + new string(' ', item1);
                                    }
                                    else
                                    {
                                        Amount = Convert.ToDouble(B_input[10]) * 100;
                                        B_input[10] = Convert.ToString(Amount);
                                        //B_input[10] = B_input[10].Replace(".", "");
                                        item1 = Bdy_split[i] - B_input[10].Length;
                                        B_amt_txn_tcy = B_input[10] + new string(' ', item1);
                                    }
                                }
                                else
                                {
                                    Amount = Convert.ToDouble(B_input[10]) * 100;
                                    B_input[10] = Convert.ToString(Amount);
                                    //B_input[10] = B_input[10].Replace(".", "");
                                    item1 = Bdy_split[i] - B_input[10].Length;
                                    B_amt_txn_tcy = B_input[10] + new string(' ', item1); // Padding with spaces
                                }
                            }
                            if (Bdy_fld_split[i] == "conv_rate")
                            {
                                item1 = Bdy_split[i] - B_input[11].Length;
                                B_conv_rate = B_input[11] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "reference_no")
                            {
                                item1 = Bdy_split[i] - B_input[12].Length;
                                B_reference_no = B_input[12] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "ref_doc_no")
                            {
                                item1 = Bdy_split[i] - B_input[13].Length;
                                B_ref_doc_no = B_input[13] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "txt_txn_desc")
                            {
                                item1 = Bdy_split[i] - B_input[14].Length;
                                B_txt_txn_desc = B_input[14] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "benef_ic")
                            {
                                item1 = Bdy_split[i] - B_input[15].Length;
                                B_benef_ic = B_input[15] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "benef_name")
                            {
                                item1 = Bdy_split[i] - B_input[16].Length;
                                B_benef_name = B_input[16] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "benef_add1")
                            {
                                item1 = Bdy_split[i] - B_input[17].Length;
                                B_benef_add1 = B_input[17] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "benef_add2")
                            {
                                item1 = Bdy_split[i] - B_input[18].Length;
                                B_benef_add2 = B_input[18] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "benef_add3")
                            {
                                item1 = Bdy_split[i] - B_input[19].Length;
                                B_benef_add3 = B_input[19] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "benef_city")
                            {
                                item1 = Bdy_split[i] - B_input[20].Length;
                                B_benef_city = B_input[20] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "benef_state")
                            {
                                item1 = Bdy_split[i] - B_input[21].Length;
                                B_benef_state = B_input[21] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "benef_cntry")
                            {
                                item1 = Bdy_split[i] - B_input[22].Length;
                                B_benef_cntry = B_input[22] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "benef_zip")
                            {
                                item1 = Bdy_split[i] - B_input[23].Length;
                                B_benef_zip = B_input[23] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "flg_option")
                            {
                                item1 = Bdy_split[i] - B_input[24].Length;
                                B_flg_option = B_input[24] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "cod_issuer")
                            {
                                item1 = Bdy_split[i] - B_input[25].Length;
                                B_cod_issuer = B_input[25] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "cod_pay_brn")
                            {
                                item1 = Bdy_split[i] - B_input[26].Length;
                                B_cod_pay_brn = B_input[26] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "flg_fdt")
                            {
                                item1 = Bdy_split[i] - B_input[27].Length;
                                B_flg_fdt = B_input[27] + new string(' ', item1); // Padding with spaces
                            }
                            if (Bdy_fld_split[i] == "cod_mis_code")
                            {
                                item1 = Bdy_split[i] - B_input[28].Length;
                                B_cod_mis_code = B_input[28] + new string(' ', item1); // Padding with spaces

                                if (CA_DIFF_DESC == "EOD" || CA_DIFF_DESC == "SOD")
                                {
                                    if (DEBIT_GL != "")
                                    {
                                        B_cod_drcr = "D";
                                        B_cod_txn = "1060 ";
                                        bodyLine = B_rec_type + B_typ_txn + B_EOS_DR_cod_acct_no + B_cod_cc_brn + B_cod_txn + B_dat_txn + B_cod_drcr + B_dat_value + B_txn_currency + B_amt_txn_lcy + B_amt_txn_tcy + B_conv_rate + B_reference_no + B_ref_doc_no + B_txt_txn_desc + B_benef_ic + B_benef_name + B_benef_add1 + B_benef_add2 + B_benef_add3 + B_benef_city + B_benef_state + B_benef_cntry + B_benef_zip + B_flg_option + B_cod_issuer + B_cod_pay_brn + B_flg_fdt + B_cod_mis_code;

                                        //Append the body line to the GEFU content
                                        gefuContent.AppendLine(bodyLine);

                                        F_sumof_dr_amount += Convert.ToDouble(B_input[9]);
                                        F_sumof_dr_count++;
                                    }
                                    if (CREDIT_GL != "")
                                    {
                                        B_cod_drcr = "C";
                                        B_cod_txn = "1040 ";
                                        bodyLine = B_rec_type + B_typ_txn + B_EOS_CR_cod_acct_no + B_cod_cc_brn + B_cod_txn + B_dat_txn + B_cod_drcr + B_dat_value + B_txn_currency + B_amt_txn_lcy + B_amt_txn_tcy + B_conv_rate + B_reference_no + B_ref_doc_no + B_txt_txn_desc + B_benef_ic + B_benef_name + B_benef_add1 + B_benef_add2 + B_benef_add3 + B_benef_city + B_benef_state + B_benef_cntry + B_benef_zip + B_flg_option + B_cod_issuer + B_cod_pay_brn + B_flg_fdt + B_cod_mis_code;

                                        //Append the body line to the GEFU content
                                        gefuContent.AppendLine(bodyLine);

                                        F_sumof_cr_amount += Convert.ToDouble(B_input[9]);
                                        F_sumof_cr_count++;
                                    }
                                    //bodyLine = B_rec_type + B_typ_txn + B_cod_acct_no + B_cod_cc_brn + B_cod_txn + B_dat_txn + B_cod_drcr + B_dat_value + B_txn_currency + B_amt_txn_lcy + B_amt_txn_tcy + B_conv_rate + B_reference_no + B_ref_doc_no + B_txt_txn_desc + B_benef_ic + B_benef_name + B_benef_add1 + B_benef_add2 + B_benef_add3 + B_benef_city + B_benef_state + B_benef_cntry + B_benef_zip + B_flg_option + B_cod_issuer + B_cod_pay_brn + B_flg_fdt + B_cod_mis_code;

                                    ////Append the body line to the GEFU content
                                    //gefuContent.AppendLine(bodyLine);
                                }
                                else if (CA_DIFF_DESC == "GL OPEN ENTRY" || CA_DIFF_DESC == "SFMS OPEN ENTRY")
                                {
                                    if (DEBIT_GL != "")
                                    {
                                        if (DEBIT_GL.Length == 9)
                                        {
                                            B_Type_Txn_DR = "03";
                                            B_cod_txn_open_DR = "1060" + " ";
                                        }

                                        B_cod_drcr = "D";
                                        bodyLine = B_rec_type + B_Type_Txn_DR + B_EOS_DR_cod_acct_no + B_cod_cc_brn + B_cod_txn_open_DR + B_dat_txn + B_cod_drcr + B_dat_value + B_txn_currency + B_amt_txn_lcy + B_amt_txn_tcy + B_conv_rate + B_reference_no + B_ref_doc_no + B_txt_txn_desc + B_benef_ic + B_benef_name + B_benef_add1 + B_benef_add2 + B_benef_add3 + B_benef_city + B_benef_state + B_benef_cntry + B_benef_zip + B_flg_option + B_cod_issuer + B_cod_pay_brn + B_flg_fdt + B_cod_mis_code;

                                        //Append the body line to the GEFU content
                                        gefuContent.AppendLine(bodyLine);

                                        F_sumof_dr_amount += Convert.ToDouble(B_input[9]);
                                        F_sumof_dr_count++;
                                    }
                                    if (CREDIT_GL != "")
                                    {

                                        if (CREDIT_GL.Length == 12)
                                        {
                                            B_Type_Txn_CR = "01";
                                            B_cod_txn_open_CR = "1408" + " ";
                                        }
                                        else if (CREDIT_GL.Length == 9)
                                        {
                                            B_Type_Txn_CR = "03";
                                            B_cod_txn_open_CR = "1460" + " ";
                                        }

                                        B_cod_drcr = "C";
                                        bodyLine = B_rec_type + B_Type_Txn_CR + B_EOS_CR_cod_acct_no + B_cod_cc_brn + B_cod_txn_open_CR + B_dat_txn + B_cod_drcr + B_dat_value + B_txn_currency + B_amt_txn_lcy + B_amt_txn_tcy + B_conv_rate + B_reference_no + B_ref_doc_no + B_txt_txn_desc + B_benef_ic + B_benef_name + B_benef_add1 + B_benef_add2 + B_benef_add3 + B_benef_city + B_benef_state + B_benef_cntry + B_benef_zip + B_flg_option + B_cod_issuer + B_cod_pay_brn + B_flg_fdt + B_cod_mis_code;

                                        //Append the body line to the GEFU content
                                        gefuContent.AppendLine(bodyLine);

                                        F_sumof_cr_amount += Convert.ToDouble(B_input[9]);
                                        F_sumof_cr_count++;
                                    }
                                    //bodyLine = B_rec_type + B_typ_txn + B_cod_acct_no + B_cod_cc_brn + B_cod_txn + B_dat_txn + B_cod_drcr + B_dat_value + B_txn_currency + B_amt_txn_lcy + B_amt_txn_tcy + B_conv_rate + B_reference_no + B_ref_doc_no + B_txt_txn_desc + B_benef_ic + B_benef_name + B_benef_add1 + B_benef_add2 + B_benef_add3 + B_benef_city + B_benef_state + B_benef_cntry + B_benef_zip + B_flg_option + B_cod_issuer + B_cod_pay_brn + B_flg_fdt + B_cod_mis_code;

                                    ////Append the body line to the GEFU content
                                    //gefuContent.AppendLine(bodyLine);
                                }
                                else
                                {
                                    bodyLine = B_rec_type + B_typ_txn + B_cod_acct_no + B_cod_cc_brn + B_cod_txn + B_dat_txn + B_cod_drcr + B_dat_value + B_txn_currency + B_amt_txn_lcy + B_amt_txn_tcy + B_conv_rate + B_reference_no + B_ref_doc_no + B_txt_txn_desc + B_benef_ic + B_benef_name + B_benef_add1 + B_benef_add2 + B_benef_add3 + B_benef_city + B_benef_state + B_benef_cntry + B_benef_zip + B_flg_option + B_cod_issuer + B_cod_pay_brn + B_flg_fdt + B_cod_mis_code;

                                    //Append the body line to the GEFU content
                                    gefuContent.AppendLine(bodyLine);

                                    if (B_cod_drcr == "D")
                                    {
                                        F_sumof_dr_amount += Convert.ToDouble(B_input[9]);
                                        F_sumof_dr_count++;
                                    }

                                    //B_cod_drcr = "C";
                                    //bodyLine = B_rec_type + B_typ_txn + B_cod_acct_no + B_cod_cc_brn + B_cod_txn + B_dat_txn + B_cod_drcr + B_dat_value + B_txn_currency + B_amt_txn_lcy + B_amt_txn_tcy + B_conv_rate + B_reference_no + B_ref_doc_no + B_txt_txn_desc + B_benef_ic + B_benef_name + B_benef_add1 + B_benef_add2 + B_benef_add3 + B_benef_city + B_benef_state + B_benef_cntry + B_benef_zip + B_flg_option + B_cod_issuer + B_cod_pay_brn + B_flg_fdt + B_cod_mis_code;

                                    ////Append the body line to the GEFU content
                                    //gefuContent.AppendLine(bodyLine);

                                    if (B_cod_drcr == "C")
                                    {
                                        F_sumof_cr_amount += Convert.ToDouble(B_input[9]);
                                        F_sumof_cr_count++;
                                    }
                                }
                            }
                        }

                        //else if (Header_fld_split[i] == "cod_acct_no")
                        //{
                        //    item1 = Bdy_split[i] - B_input[1].Length;
                        //    date_create = h_input[1] + new string(' ', item1); // Padding with spaces

                        //bodyLine = B_rec_type + B_typ_txn + B_cod_acct_no + B_cod_cc_brn + B_cod_txn + B_cod_txn + B_dat_txn;

                        // Append the body line to the GEFU content
                        //gefuContent.AppendLine(bodyLine);
                        //}
                        // }
                    }
                }


                // Footer Section (same as before)
                //string footer_rec_type = "3".PadRight(1);
                //string no_of_dr = "1".PadLeft(9, '0');
                //string amt_dr = (1001.10m * 100).ToString("000000000000000");
                //string no_of_cr = "0".PadLeft(9, '0');
                //string amt_cr = "0".PadLeft(15, '0');


                // Retrieve header fields and lengths from XML
                footerfields = XMLDom.SelectSingleNode("CONFIGURATION/FOOTER_MESSAGE/FOOTER_MESSAGE_FIELD").InnerText.ToString();
                string[] Footer_fld_split = footerfields.Split(',');

                string F_fldLength = XMLDom.SelectSingleNode("CONFIGURATION/FOOTER_MESSAGE/FOOTER_VALIDLENGTH").InnerText.ToString();
                int[] Footer_split = Array.ConvertAll(F_fldLength.Split(','), int.Parse);

                // Prepare h_input (use appropriate values based on your actual data)
                string[] f_input = new string[5];
                f_input[0] = "3";
                f_input[1] = Convert.ToString(F_sumof_dr_count);
                f_input[2] = Convert.ToString(F_sumof_dr_amount);
                f_input[3] = Convert.ToString(F_sumof_cr_count);
                f_input[4] = Convert.ToString(F_sumof_cr_amount);

                int item2 = 0;

                // Loop through header fields and their corresponding lengths
                for (int i = 0; i < Footer_fld_split.Length; i++)
                {
                    // Process based on the header name
                    if (Footer_fld_split[i] == "rec_type")
                    {
                        item1 = Footer_split[i] - f_input[0].Length;
                        F_rec_type = f_input[0] + new string(' ', item2); // Padding with spaces
                    }
                    if (Footer_fld_split[i] == "no_of_dr")
                    {
                        item2 = Footer_split[i] - f_input[1].Length;
                        F_no_of_dr = f_input[1] + new string(' ', item2); // Padding with spaces
                    }
                    if (Footer_fld_split[i] == "amt_dr")
                    {
                        item2 = Footer_split[i] - f_input[2].Length;
                        F_amt_dr = f_input[2] + new string(' ', item2); // Padding with spaces
                    }
                    if (Footer_fld_split[i] == "no_of_cr")
                    {
                        item2 = Footer_split[i] - f_input[3].Length;
                        F_no_of_cr = f_input[3] + new string(' ', item2); // Padding with spaces
                    }
                    else if (Footer_fld_split[i] == "amt_cr")
                    {
                        item2 = Footer_split[i] - f_input[4].Length;
                        F_amt_cr = f_input[4] + new string(' ', item2); // Padding with spaces

                        // Combine rec_type and date_create for the final body line
                        bodyLine = F_rec_type + F_no_of_dr + F_amt_dr + F_no_of_cr + F_amt_cr;

                        // Append the body line to the GEFU content
                        gefuContent.AppendLine(bodyLine);
                    }
                }

                // Create the footer line
                //string footerLine = footer_rec_type + no_of_dr + amt_dr + no_of_cr + amt_cr;

                //// Append the footer to the GEFU content
                //gefuContent.AppendLine(footerLine);

                if (F_sumof_dr_amount == F_sumof_cr_amount)
                {
                    foreach (var txnID in txnUniqueIDList)
                    {
                        string TransactionType = ddlEntryType.SelectedItem.Value;
                        string ProductType = ddlProductName.SelectedItem.Value;
                        //ObjCbsPosting.InsertBatchNumberGefu(batchNumber, txnID, "");
                        ObjCbsPosting.UpdateApiResponse(txnID, "POSTED", "CBS GEFU POSTING SUCCESS", "", TransactionType, ProductType, batchNumber);
                    }
                    string fullFilePath = filePath + fileName;
                    System.IO.File.WriteAllText(fullFilePath, gefuContent.ToString());
                    Response.Clear(); // Clear any previous content in the response
                    Response.ContentType = "application/octet-stream"; // This tells the browser to treat the file as a download
                    Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName); // Set the filename for download
                    Response.Write(gefuContent.ToString());
                    Response.Flush();
                    Response.End();
                    //// Complete the request (instead of Response.End())
                    //HttpContext.Current.ApplicationInstance.CompleteRequest();

                    //// Inject JavaScript to reload the page after file download
                    //ClientScript.RegisterStartupScript(this.GetType(), "reloadPage", "setTimeout(function() { window.location.reload(); }, 2000);", true);
                    ////Response.Flush(); // Ensures the response content is sent
                    //HttpContext.Current.Response.SuppressContent = true; // Prevent further content rendering
                    //System.Web.HttpContext.Current.ApplicationInstance.CompleteRequest();
                    //Session["ReloadGrid"] = true;
                    //ClientScript.RegisterStartupScript(this.GetType(), "reloadPage", "window.location.href='" + Request.Url.AbsoluteUri + "?reloadGrid=true';", true);

                    ////ClientScript.RegisterStartupScript(this.GetType(), "reloadPage", "window.location.reload();", true);

                    ////Response.End();

                    ////ShowMsg("Successfully generate the GEGU file ...!");
                }
                else
                {
                    //string script = "rebindGrid('The Debit and Credit sum of amount is different. Please check before generating the GEFU file...!');";
                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "showAlert", script, true);
                    //return;
                    ShowMsg("The Debit and Credit sum of amount is different. Please check before generate the GEFU file...!");
                }

            }
            else
            {
                ShowMsg("Please select the debit GL and generate the GEGU file ...!");
            }
        }
    }
}