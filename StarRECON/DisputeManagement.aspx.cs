using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Linq;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;
using ReconDAL;
using System.Xml;
using System.IO;
using System.Text;
using System.Net;
using Recon_Common;
using System.Web.UI.HtmlControls;
using System.Collections;
using Recon_TaskOperations;

namespace StarRecon
{
    public partial class DisputeManagement : System.Web.UI.Page
    {

        private string ScreenName = "DisputeManagement";
        BL_DisputeManagement objDispute = new BL_DisputeManagement();
        BL_MasterPage objMaster = new BL_MasterPage();
        Recon_Reports.Reports objRpt = new Recon_Reports.Reports();
        string Pan = string.Empty;
        string Number = string.Empty;
        string PageName = "DisputeManagement";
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
                objDispute.Write("Dispute Management page load called" + PageName);
                hidden_RootPath.Value = ResolveUrl("~");
                if (!IsPostBack)
                {
                    if (Request.QueryString["Type"] != null) { SetTitle(Request.QueryString["Type"].ToString()); }                 
                    objRpt.BindNetwork(ddlnetworkname, Session["FinId"].ToString(), PageName);
                    objDispute.BindChargeBackID(Session["FinId"].ToString(), ddlChargebackID, Session["DisputeType"].ToString(), Session["Mode"].ToString());
                    BindUserControls();
                }
                ChangeButton();
                RS_txtBranchName.Text = Session["UserName"].ToString();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void ddlChargebackID_SelecttedChanged(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            DataTable dt = objDispute.BindDetails(ddlChargebackID.SelectedValue);
            if (dt.Rows.Count > 0)
            {
                txtCardHolderNumber.Text = dt.Rows[0][0].ToString();
                txtTerminalID.Text = dt.Rows[0][1].ToString();
                txtRefNumber.Text = dt.Rows[0][2].ToString();
                txtBranchName.Text = dt.Rows[0][3].ToString();
                txtBank.Text = dt.Rows[0][4].ToString();
                txtAccountNumber.Text = dt.Rows[0][5].ToString();
                txtSwitchRspCode.Text = dt.Rows[0][6].ToString();
                txtMemberRspCode.Text = dt.Rows[0][7].ToString();
                txtAmountofTxn.Text = dt.Rows[0][8].ToString();
                txtAmountDispensed.Text = dt.Rows[0][9].ToString();
                txtAmountClaimed.Text = dt.Rows[0][10].ToString();
                txtTransactionDate.Text = dt.Rows[0][11].ToString().Replace(" 12:00:00 AM", "");
                txtDateOfClaim.Text = dt.Rows[0][12].ToString().Replace(" 12:00:00 AM", "");
                txtNameofCustomer.Text = dt.Rows[0][13].ToString();
                txtDueDate.Text = dt.Rows[0][14].ToString().Replace(" 12:00:00 AM", "");
                txtDescription.Text = dt.Rows[0][15].ToString();
                txtBranchCode.Text = dt.Rows[0][16].ToString();
                ddlnetworkname.SelectedValue = dt.Rows[0][17].ToString();
            }
        }
        void ChangeButton()
        {
            if (Session["MODE"].ToString() == "M")
            {
                btnRegister.Visible = true;
                txtChargebackType.Visible = true;
                ddlChargebackID.Visible = false;
                RS_txtCardHolderNumber.Visible = true;
                RS_txtBranchName.Visible = true;
                RS_txtRefNumber.Visible = true;
                RS_txtTerminalID.Visible = true;
                txtCardHolderNumber.Visible = false;
                txtBranchName.Visible = false;
                txtRefNumber.Visible = false;
                txtTerminalID.Visible = false;
            }
            else if (Session["MODE"].ToString() == "C")
            {
                btnRegister.Text = "Authorize";
                objDispute.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);
                trddlReason.Visible = true;
                trtxtRemaks.Visible = true;
                btnReject.Visible = true;
                btnClear.Visible = true;
                txtChargebackType.Visible = false;
                ddlChargebackID.Visible = true;
                RS_txtCardHolderNumber.Visible = false;
                RS_txtBranchName.Visible = false;
                RS_txtRefNumber.Visible = false;
                RS_txtTerminalID.Visible = false;
                txtCardHolderNumber.Visible = true;
                txtBranchName.Visible = true;
                txtRefNumber.Visible = true;
                txtTerminalID.Visible = true;
                Enablefalse();
            }

        }
        void SetTitle(string DisputeType)
        {
            Session["DisputeType"] = DisputeType;
            switch (DisputeType)
            {
                case "ICHBK":
                    divTitle.InnerText = "Incoming Chargeback";
                    txtChargebackType.Text = "Incoming Chargeback";
                    trUser.InnerText = "Chargeback ID";
                    Pan = "DR_PAN";
                    Number = "DR_REFNUM";
                    BindUserControls();
                    break;
                case "OCHBK":
                    divTitle.InnerText = "Outgoing Chargeback";
                    txtChargebackType.Text = "Outgoing Chargeback";
                    trUser.InnerText = "Chargeback ID";
                    Pan = "CR_PAN";
                    Number = "CR_REFNUM";
                    BindUserControls();
                    break;
                case "CRADJ":
                    divTitle.InnerText = "Credit Adjustment";
                    txtChargebackType.Text = "Credit Adjustment";
                    trUser.InnerText = "Credit Adjustment ID";
                    Pan = "DR_PAN";
                    Number = "DR_REFNUM";
                    BindUserControls();
                    break;
                case "DRADJ":
                    divTitle.InnerText = "Debit Adjustment";
                    txtChargebackType.Text = "Debit Adjustment";
                    trUser.InnerText = "Debit Adjustment ID";
                    Pan = "CR_PAN";
                    Number = "CR_REFNUM";
                    BindUserControls();
                    break;
                case "PREARB":
                    divTitle.InnerText = "Pre Arbitration";
                    txtChargebackType.Text = "Pre Arbitration";
                    trUser.InnerText = "Pre Arbitration ID";
                    Pan = "DR_PAN";
                    Number = "DR_REFNUM";
                    BindUserControls();
                    break;
                case "GF":
                    divTitle.InnerText = "Good Faith";
                    txtChargebackType.Text = "Good Faith";
                    trUser.InnerText = "Good Faith ID";
                    Pan = "DR_PAN";
                    Number = "DR_REFNUM";
                    BindUserControls();
                    break;
            }
        }
        void BindUserControls()
        {

            //if (Session["PFinId"].ToString() == "" || Session["PFinId"].ToString() == string.Empty)
            //    RS_txtCardHolderNumber.SearchString = "Proc_Recon_Search<%%>," + Session["FinId"].ToString() + "," + Session["FinId"].ToString() + "," + Pan;
            //else
            //    RS_txtCardHolderNumber.SearchString = "Proc_Recon_Search<%%>," + Session["FinId"].ToString() + "," + Session["PFinId"].ToString() + "," + Pan;
            //RS_txtCardHolderNumber.BindColums = "CHN,RefNum,AccNo,TxnDate,TerminalId,BankName,Switch_ResponseCode,Member_ResponseCode,AmountRequested";
            //RS_txtCardHolderNumber.BindObjects = RS_txtCardHolderNumber.ClientID + "," + RS_txtRefNumber.ClientID + "," + txtAccountNumber.ClientID + ","+ txtTransactionDate.ClientID + "," + RS_txtTerminalID.ClientID + "," + txtBank.ClientID + "," + txtSwitchRspCode.ClientID + "," + txtMemberRspCode.ClientID + "," + txtAmountofTxn.ClientID;
            //RS_txtCardHolderNumber.BindObjectClear = false;
            //RS_txtCardHolderNumber.BindObjectHiddenClear = true;
            //RS_txtCardHolderNumber.GridWidth = 600;
            //RS_txtCardHolderNumber.GridHeight = 120;
            //RS_txtCardHolderNumber.BindColPosition = 0;

            //if (Session["PFinId"].ToString() == "" || Session["PFinId"].ToString() == string.Empty)
            //    RS_txtRefNumber.SearchString = "Proc_Recon_Search<%%>," + Session["FinId"].ToString() + "," + Session["FinId"].ToString() + "," + Number;
            //else
            //    RS_txtRefNumber.SearchString = "Proc_Recon_Search<%%>," + Session["FinId"].ToString() + "," + Session["PFinId"].ToString() + "," + Number;
            //RS_txtRefNumber.BindColums = "CHN,RefNum,AccNo,TxnDate,TerminalId,BankName,Switch_ResponseCode,Member_ResponseCode,AmountRequested";
            //RS_txtRefNumber.BindObjects = RS_txtCardHolderNumber.ClientID + "," + RS_txtRefNumber.ClientID + "," + txtAccountNumber.ClientID + "," + txtTransactionDate.ClientID + "," + RS_txtTerminalID.ClientID + "," + txtBank.ClientID + "," + txtSwitchRspCode.ClientID + "," + txtMemberRspCode.ClientID + "," + txtAmountofTxn.ClientID;
            //RS_txtRefNumber.BindObjectClear = false;
            //RS_txtRefNumber.BindObjectHiddenClear = true;
            //RS_txtRefNumber.GridLeft = 20;
            //RS_txtRefNumber.GridWidth = 600;
            //RS_txtRefNumber.GridHeight = 120;
            //RS_txtRefNumber.BindColPosition = 0;
            ////Session["Seq_No"] = txtSeqNo.ClientID;

            //if (Session["PFinId"].ToString() == "" || Session["PFinId"].ToString() == string.Empty)
            //    RS_txtBranchName.SearchString = "Proc_Recon_Search<%%>," + Session["FinId"].ToString() + "," + Session["FinId"].ToString() + ", + CR_BRANCH";
            //else
            //    RS_txtBranchName.SearchString = "Proc_Recon_Search<%%>," + Session["FinId"].ToString() + "," + Session["PFinId"].ToString() + ",+ CR_BRANCH";
            //RS_txtBranchName.BindColums = "BranchName,BIC";
            //RS_txtBranchName.BindObjects = RS_txtBranchName.ClientID + "," + txtBranchCode.ClientID;
            //RS_txtBranchName.BindObjectClear = false;
            //RS_txtBranchName.BindObjectHiddenClear = true;
            //RS_txtBranchName.GridWidth = 300;
            //RS_txtBranchName.GridHeight = 120;
            //RS_txtBranchName.BindColPosition = 0;

            //if (Session["PFinId"].ToString() == "" || Session["PFinId"].ToString() == string.Empty)
            //    RS_txtTerminalID.SearchString = "Proc_Recon_Search<%%>," + Session["FinId"].ToString() + "," + Session["FinId"].ToString() + ", + CR_TERMINALID";
            //else
            //    RS_txtTerminalID.SearchString = "Proc_Recon_Search<%%>," + Session["FinId"].ToString() + "," + Session["PFinId"].ToString() + ",+ CR_TERMINALID";
            //RS_txtTerminalID.BindColums = "TerminalId,TerminalLocation";
            //RS_txtTerminalID.BindObjects = RS_txtTerminalID.ClientID;
            //RS_txtTerminalID.BindObjectClear = false;
            //RS_txtTerminalID.BindObjectHiddenClear = true;
            //RS_txtTerminalID.GridTop = 30;
            //RS_txtTerminalID.GridLeft = -100;
            //RS_txtTerminalID.GridWidth = 300;
            //RS_txtTerminalID.GridHeight = 120;
            //RS_txtTerminalID.BindColPosition = 0;
            //txtSeqNo.Visible = false;


        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string networkname = string.Empty;
            DataTable GetData = new DataTable();
            if (Session["DisputeType"].ToString() == "ICHBK" || Session["DisputeType"].ToString() == "OCHBK")
                GetData = objDispute.GetData(RS_txtRefNumber.Text, txtTransactionDate.Text, txtAmountofTxn.Text, ddlnetworkname.SelectedItem.Text, Session["DisputeType"].ToString(), txtAccountNumber.Text, txtMemberRspCode.Text);
            if (GetData.Rows.Count > 0)
            {
                RS_txtCardHolderNumber.Text = GetData.Rows[0]["PAN"].ToString();                
                RS_txtTerminalID.Text = GetData.Rows[0]["TERMINAL_ID"].ToString();              
                RS_txtRefNumber.Text = GetData.Rows[0]["REFNUM"].ToString();
                if (!string.IsNullOrEmpty(GetData.Rows[0]["AC_NUM1"].ToString()))
                {
                    txtAccountNumber.Text = GetData.Rows[0]["AC_NUM1"].ToString();
                    txtAccountNumber.Enabled = false;
                }
               // txtSwitchRspCode.Text = GetData.Rows[0]["AUTH_CODE"].ToString();
                txtMemberRspCode.Text = GetData.Rows[0]["AUTH_CODE"].ToString();
                txtAmountofTxn.Text = GetData.Rows[0]["AMOUNT_SOURCE"].ToString();
                txtAmountofTxn.Enabled = false;
                txtAmountClaimed.Text = GetData.Rows[0]["AMOUNT_SOURCE"].ToString();
                txtAmountClaimed.Enabled = false;
                DateTime dt= Convert.ToDateTime(GetData.Rows[0]["TXN_DATE"].ToString());
                txtTransactionDate.Text = Convert.ToString(dt.ToString("dd-MMM-yy").Replace(" 00:00:00", ""));
                txtTransactionDate.Enabled = false;
                objRpt.BindNetwork(ddlnetworkname, Session["FinId"].ToString(), PageName);
                try
                {
                    if (!string.IsNullOrEmpty(GetData.Rows[0]["NETWORK_NAME"].ToString()))
                    {
                        ddlnetworkname.Items.FindByText(GetData.Rows[0]["NETWORK_NAME"].ToString()).Selected = true;
                        networkname = GetData.Rows[0]["NETWORK_NAME"].ToString();
                    }

                }
                catch (Exception ex)
                {
                }
               // ddlnetworkname.SelectedItem.Value = GetData.Rows[0]["NETWORK_NAME"].ToString();
                txtAmountDispensed.Text = "0";
                txtTransactionDate.Enabled = false;
                txtDateOfClaim.Text = Convert.ToString(DateTime.Today.ToString("dd-MMM-yy").Replace(" 00:00:00", ""));
                txtDateOfClaim.Enabled = false;
                //if (networkname == "ENS")
                //{
                //    txtDueDate.Text = Convert.ToString(DateTime.Today.AddDays(15).ToString("dd-MMM-yy").Replace(" 00:00:00", ""));
                //    txtDueDate.Enabled = false;
                //}
                //else if (networkname == "PSS" || networkname == "AIB" || networkname == "ADIB" || networkname == "BIB" || networkname == "NIB" || networkname == "CBO")
                //{
                //    txtDueDate.Text = Convert.ToString(DateTime.Today.AddDays(5).ToString("dd-MMM-yy").Replace(" 00:00:00", ""));
                //    txtDueDate.Enabled = false;
                //}
                //else
                //    txtDueDate.Text = Convert.ToString(DateTime.Today.ToString("dd-MMM-yy").Replace(" 00:00:00", ""));
                txtBranchCode.Text = "0";
                txtBranchCode.Enabled = false;

            }
           

        }
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                objDispute.ChargebackID = string.Empty;
                objDispute.ChargebackType = Session["DisputeType"].ToString();
                objDispute.Date_Of_Claim = txtDateOfClaim.Text;
                objDispute.BankName = txtBank.Text;
                objDispute.Network = ddlnetworkname.SelectedItem.Text;
                objDispute.Pan = RS_txtCardHolderNumber.Text;
                objDispute.AccountNumber = txtAccountNumber.Text;
                objDispute.NameofCustomer = txtNameofCustomer.Text;
                objDispute.AmountofTxn = txtAmountofTxn.Text;
                objDispute.AmountDispensed = txtAmountDispensed.Text;
                objDispute.AmountClaimed = txtAmountClaimed.Text;
                objDispute.TransactionDate = txtTransactionDate.Text;
                objDispute.TerminalID = RS_txtTerminalID.Text;
                objDispute.SwitchRspCode = txtSwitchRspCode.Text;
                objDispute.MemberRspCode = txtMemberRspCode.Text;
                objDispute.RefNumber = RS_txtRefNumber.Text;
                objDispute.Description = txtDescription.Text;
                objDispute.BranchName = RS_txtBranchName.Text;
                objDispute.BranchCode = txtBranchCode.Text;
                objDispute.DueDate = txtDueDate.Text;
                objDispute.RefNumber = RS_txtRefNumber.Text;
                objDispute.REASON_CODE = string.Empty;
                objDispute.REMARK = string.Empty;
                objDispute.UpdateStatus = "A";
                objDispute.PageMode="ADD";
                if (objDispute.Validate(objDispute.TransactionDate, objDispute.Pan, objDispute.TerminalID, objDispute.AmountofTxn, objDispute.RefNumber))
                {
                    if (btnRegister.Text == "Authorize")
                    {
                        objDispute.DispTYPE = "UPDATE";
                        objDispute.ChargebackID = ddlChargebackID.SelectedItem.Text;
                    }
                    else 
                    {
                        objDispute.DispTYPE = "INSERT";
                    }
                    objDispute.ManipulateDispute();                  
                    if (objDispute.ErrorMsg.Contains("PA"))
                    {
                        string msg=objDispute.GetDisputeid();
                        objDispute.Write("Before" + objDispute.ErrorMsg);
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('DisputeID:" + msg + "');", true);
                        objDispute.Write("After" + objDispute.ErrorMsg);                       
                        //ShowMsg(objDispute.ErrorMsg);
                        clear();
                        //txtDescription.Text = objDispute.ErrorMsg;
                        //lblMsg.Text = objDispute.ErrorMsg;
                       // ScriptManager.RegisterStartupScript(this, GetType(), "ClearFields", "ClearFields();", true);
                    }
                    else
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('DisputeID:" + objDispute.ErrorMsg + "');", true);
                }
                else
                {
                    ShowMsg("Transaction was already exists.");
                }

            }
            catch (Exception Ex) { ShowMsg(Ex.Message); }
        }
        private void ShowMsg(string Msg)
        {
            //ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
            lblMsg.Visible = true;
            if (Session["Mode"].ToString() == "M" || Session["Mode"].ToString() == "D")
            {
                if (Msg.ToString().Contains("^")) { lblMsg.ForeColor = System.Drawing.Color.Red; }
                else { lblMsg.ForeColor = System.Drawing.Color.Green; }
                lblMsg.Text = Msg.ToString().Replace("^", "");
            }
            else if (Session["Mode"].ToString() == "C")
            {

                if (Msg.ToString().Contains("^")) { lblMsg.ForeColor = System.Drawing.Color.Red; }
                else { lblMsg.ForeColor = System.Drawing.Color.Green; }
                lblMsg.Text = Msg.ToString().Replace("^", "");
            }
        }
        private void Enablefalse()
        {
            txtAccountNumber.Enabled = false;
            txtAmountClaimed.Enabled = false;
            txtAmountDispensed.Enabled = false;
            txtAmountofTxn.Enabled = false;
            txtBank.Enabled = false;
            txtBranchCode.Enabled = false;
            txtBranchName.Enabled = false;
            txtCardHolderNumber.Enabled = false;
            txtDateOfClaim.Enabled = false;
            txtDescription.Enabled = false;
            txtDueDate.Enabled = false;
            txtMemberRspCode.Enabled = false;
            txtNameofCustomer.Enabled = false;
            ddlnetworkname.Enabled = false;
            txtRefNumber.Enabled = false;
            txtSwitchRspCode.Enabled = false;
            txtTerminalID.Enabled = false;
            txtTransactionDate.Enabled = false;
        }
        private void clear()
        {
            txtAccountNumber.Text = "";
            txtAmountClaimed.Text = "";
            txtAmountDispensed.Text = "";
            txtAmountofTxn.Text = "";
            txtBank.Text = "";
            txtBranchCode.Text = "";
            txtBranchName.Text = "";
            txtCardHolderNumber.Text = "";
            txtDateOfClaim.Text = "";
            txtDescription.Text = "";
            txtDueDate.Text = "";
            txtMemberRspCode.Text = "";
            txtNameofCustomer.Text = "";
            ddlnetworkname.ClearSelection();
            txtRefNumber.Text = "";
            txtSwitchRspCode.Text = "";
            txtTerminalID.Text = "";
            txtTransactionDate.Text = "";
            RS_txtBranchName.Text = "";
            RS_txtCardHolderNumber.Text = "";
            RS_txtRefNumber.Text = "";
            txtTransactionDate.Text = "";
            RS_txtTerminalID.Text = "";            
            txtAccountNumber.Enabled = true;
            txtAmountClaimed.Enabled = true;
            txtAmountDispensed.Enabled = true;
            txtAmountofTxn.Enabled = true;
            txtBank.Enabled = true;
            txtBranchCode.Enabled = true;
            txtBranchName.Enabled = true;
            txtCardHolderNumber.Enabled = true;
            txtDateOfClaim.Enabled = true;
            txtDescription.Enabled = true;
            txtDueDate.Enabled = true;
            txtMemberRspCode.Enabled = true;
            txtNameofCustomer.Enabled = true;
            ddlnetworkname.Enabled = true;
            txtRefNumber.Enabled = true;
            txtSwitchRspCode.Enabled = true;
            txtTerminalID.Enabled = true;
            txtTransactionDate.Enabled = true;
        }
        protected void btnReject_Click(object sender, EventArgs e)
        {
            try
            {
                objDispute.ChargebackID = string.Empty;
                objDispute.ChargebackType = Session["DisputeType"].ToString();
                objDispute.Date_Of_Claim = txtDateOfClaim.Text;
                objDispute.BankName = txtBank.Text;
                objDispute.Network = ddlnetworkname.SelectedItem.Text;
                objDispute.Pan = RS_txtCardHolderNumber.Text;
                objDispute.AccountNumber = txtAccountNumber.Text;
                objDispute.NameofCustomer = txtNameofCustomer.Text;
                objDispute.AmountofTxn = txtAmountofTxn.Text;
                objDispute.AmountDispensed = txtAmountDispensed.Text;
                objDispute.AmountClaimed = txtAmountClaimed.Text;
                objDispute.TransactionDate = txtTransactionDate.Text;
                objDispute.TerminalID = RS_txtTerminalID.Text;
                objDispute.SwitchRspCode = txtSwitchRspCode.Text;
                objDispute.MemberRspCode = txtMemberRspCode.Text;
                objDispute.RefNumber = RS_txtRefNumber.Text;
                objDispute.Description = txtDescription.Text;
                objDispute.BranchName = RS_txtBranchName.Text;
                objDispute.BranchCode = txtBranchCode.Text;
                objDispute.DueDate = txtDueDate.Text;
                objDispute.RefNumber = RS_txtRefNumber.Text;
                objDispute.REASON_CODE = ddlReason.SelectedItem.Text;
                objDispute.REMARK = txtRemarks.Text;
                objDispute.UpdateStatus = "R";
                objDispute.DispTYPE = "UPDATE";
                objDispute.PageMode = "ADD";
                objDispute.ChargebackID = ddlChargebackID.SelectedItem.Text;
                objDispute.ManipulateDispute();
                if (objDispute.ErrorMsg != "")
                {
                    ShowMsg(objDispute.ErrorMsg);
                    ScriptManager.RegisterStartupScript(this, GetType(), "ClearFields", "ClearFields();", true);
                }

            }
            catch (Exception Ex) { ShowMsg(Ex.Message); }
        }
    }
}