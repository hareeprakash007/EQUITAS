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
    public partial class DeleteAuthDeAuthDispute : System.Web.UI.Page
    {
       
        private string ScreenName = "Dispute Management";
        BL_DisputeManagement objDispute = new BL_DisputeManagement();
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
                hidden_RootPath.Value = ResolveUrl("~");
                if (!IsPostBack)
                {
                    if (Request.QueryString["Type"] != null)
                        SetTitle(Request.QueryString["Type"].ToString());
                    //BindUserControls();
                    objDispute.BindChargeBackID(Session["FinId"].ToString(), ddlChargebackID, Session["DisputeType"].ToString(), Session["Mode"].ToString());
                    objDispute.BindReasonCode(ddlreason, Session["FinId"].ToString(), ScreenName);
                    ChangeButton();
                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        void ChangeButton()
        {
            if (Session["Mode"].ToString() == "M")
                btnRegister.Text = "Update";
            else if (Session["Mode"].ToString() == "C")
                btnRegister.Text = "Authorize";
        }
        void SetTitle(string DisputeType)
        {
            Session["DisputeType"] = DisputeType;
            switch (DisputeType)
            {
                case "ICHBK":
                    divTitle.InnerText = "Incoming Chargeback";
                    break;
                case "CRADJ":
                    divTitle.InnerText = "Credit Adjustment";
                    break;
                case "DRADJ":
                    divTitle.InnerText = "Debit Adjustment";
                    break;
                case "PREARB":
                    divTitle.InnerText = "Pre Arbitration";
                    break;
                case "GF":
                    divTitle.InnerText = "Good Faith";
                    break;
            }
        }
        //void BindUserControls()
        //{
        //    objDispute.BindNetwork(ddlNetworkName, Session["FinId"].ToString(), ScreenName);


        //    RS_ChargebackId.SearchString = "Proc_Recon_Search<%%>," + Session["FinId"].ToString() + "," + Session["PFinId"].ToString() + ",DRE_COMPID," + Session["DisputeType"].ToString();
        //    RS_ChargebackId.BindColums = "ChargebackId,CHN,RefNum,AccNo,Network,CustomerName,TxnDate,TerminalId,DateofClaim,BankName,AmountRequested,AmountDispensed,AmountClaimed,BranchName,DueDate,SwitchRspCode,MemberRspCode,Description";
        //    RS_ChargebackId.BindObjects =RS_ChargebackId.ClientID+","+RS_txtCardHolderNumber.ClientID + "," + RS_txtRefNumber.ClientID + "," + txtAccountNumber.ClientID + "," + hfNetworkName.ClientID + ","+txtNameofCustomer.ClientID+"," + txtTransactionDate.ClientID + "," + RS_txtTerminalID.ClientID + ","+txtDateOfClaim.ClientID+"," + txtBankName.ClientID + ","+txtAmountofTxn.ClientID+","+txtAmountDispensed.ClientID+","+txtAmountClaimed.ClientID+","+RS_txtBranchName.ClientID+","+txtDueDate.ClientID+"," + txtSwitchRspCode.ClientID + "," + txtMemberRspCode.ClientID+","+txtDescription.ClientID;
        //    RS_ChargebackId.BindObjectClear = false;
        //    RS_ChargebackId.BindObjectHiddenClear = true;
        //    RS_ChargebackId.GridWidth = 600;
        //    RS_ChargebackId.GridHeight = 120;
        //    RS_ChargebackId.BindColPosition = 0;


        //    RS_txtCardHolderNumber.SearchString = "Proc_Recon_Search<%%>," + Session["FinId"].ToString() + "," + Session["PFinId"].ToString() + ",DRE_CHN," + Session["DisputeType"].ToString();
        //    RS_txtCardHolderNumber.BindColums = "CHN,ChargebackId,RefNum,AccNo,Network,CustomerName,TxnDate,TerminalId,DateofClaim,BankName,AmountRequested,AmountDispensed,AmountClaimed,BranchName,DueDate,SwitchRspCode,MemberRspCode,Description";
        //    RS_txtCardHolderNumber.BindObjects = RS_txtCardHolderNumber.ClientID + "," +RS_ChargebackId.ClientID + "," + RS_txtRefNumber.ClientID + "," + txtAccountNumber.ClientID + "," + hfNetworkName.ClientID + "," + txtNameofCustomer.ClientID + "," + txtTransactionDate.ClientID + "," + RS_txtTerminalID.ClientID + "," + txtDateOfClaim.ClientID + "," + txtBankName.ClientID + "," + txtAmountofTxn.ClientID + "," + txtAmountDispensed.ClientID + "," + txtAmountClaimed.ClientID + "," + RS_txtBranchName.ClientID + "," + txtDueDate.ClientID + "," + txtSwitchRspCode.ClientID + "," + txtMemberRspCode.ClientID + "," + txtDescription.ClientID;
        //    RS_txtCardHolderNumber.BindObjectClear = false;
        //    RS_txtCardHolderNumber.BindObjectHiddenClear = true;
        //    RS_txtCardHolderNumber.GridWidth = 600;
        //    RS_txtCardHolderNumber.GridHeight = 120;
        //    RS_txtCardHolderNumber.BindColPosition = 0;

        //    RS_txtRefNumber.SearchString = "Proc_Recon_Search<%%>," + Session["FinId"].ToString() + "," + Session["PFinId"].ToString() + ",DRE_REFNUM," + Session["DisputeType"].ToString();
        //    RS_txtRefNumber.BindColums = "CHN,ChargebackId,RefNum,AccNo,Network,CustomerName,TxnDate,TerminalId,DateofClaim,BankName,AmountRequested,AmountDispensed,AmountClaimed,BranchName,DueDate,SwitchRspCode,MemberRspCode,Description";
        //    RS_txtRefNumber.BindObjects = RS_txtCardHolderNumber.ClientID + "," + RS_ChargebackId.ClientID + "," + RS_txtRefNumber.ClientID + "," + txtAccountNumber.ClientID + "," + hfNetworkName.ClientID + "," + txtNameofCustomer.ClientID + "," + txtTransactionDate.ClientID + "," + RS_txtTerminalID.ClientID + "," + txtDateOfClaim.ClientID + "," + txtBankName.ClientID + "," + txtAmountofTxn.ClientID + "," + txtAmountDispensed.ClientID + "," + txtAmountClaimed.ClientID + "," + RS_txtBranchName.ClientID + "," + txtDueDate.ClientID + "," + txtSwitchRspCode.ClientID + "," + txtMemberRspCode.ClientID + "," + txtDescription.ClientID;
        //    RS_txtRefNumber.BindObjectClear = false;
        //    RS_txtRefNumber.BindObjectHiddenClear = true;
        //    RS_txtRefNumber.GridLeft = 20;
        //    RS_txtRefNumber.GridWidth = 600;
        //    RS_txtRefNumber.GridHeight = 120;
        //    RS_txtRefNumber.BindColPosition = 0;

        //    RS_txtBranchName.SearchString = "Proc_Recon_Search<%%>," + Session["FinId"].ToString() + "," + Session["PFinId"].ToString() + ",CR_BRANCH";
        //    RS_txtBranchName.BindColums = "BranchName,BIC";
        //    RS_txtBranchName.BindObjects = RS_txtBranchName.ClientID+","+hfBranchCode.ClientID;
        //    RS_txtBranchName.BindObjectClear = false;
        //    RS_txtBranchName.BindObjectHiddenClear = true;
        //    RS_txtBranchName.GridWidth = 300;
        //    RS_txtBranchName.GridHeight = 120;
        //    RS_txtBranchName.BindColPosition = 0;

        //    RS_txtTerminalID.SearchString = "Proc_Recon_Search<%%>," + Session["FinId"].ToString() + "," + Session["PFinId"].ToString() + ",CR_TERMINALID";
        //    RS_txtTerminalID.BindColums = "TerminalId,TerminalLocation";
        //    RS_txtTerminalID.BindObjects = RS_txtTerminalID.ClientID;
        //    RS_txtTerminalID.BindObjectClear = false;
        //    RS_txtTerminalID.BindObjectHiddenClear = true;
        //    RS_txtTerminalID.GridTop = 30;
        //    RS_txtTerminalID.GridLeft = -100;
        //    RS_txtTerminalID.GridWidth = 300;
        //    RS_txtTerminalID.GridHeight = 120;
        //    RS_txtTerminalID.BindColPosition = 0;
        //}
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                objDispute.ChargebackID = ddlChargebackID.SelectedItem.Text;
                objDispute.ChargebackType = Session["DisputeType"].ToString();
                objDispute.Date_Of_Claim = txtDateOfClaim.Text;
                objDispute.BankName = txtBank.Text;
                objDispute.Network = txtNetworkName.Text;
                objDispute.Pan = txtCardHolderNumber.Text;
                objDispute.AccountNumber = txtAccountNumber.Text;
                objDispute.NameofCustomer = txtNameofCustomer.Text;
                objDispute.AmountofTxn = txtAmountofTxn.Text;
                objDispute.AmountDispensed = txtAmountDispensed.Text;
                objDispute.AmountClaimed = txtAmountClaimed.Text;
                objDispute.TransactionDate = txtTransactionDate.Text;
                objDispute.TerminalID = txtTerminalID.Text;
                objDispute.SwitchRspCode = txtSwitchRspCode.Text;
                objDispute.MemberRspCode = txtMemberRspCode.Text;
                objDispute.Description = txtDescription.Text;
                objDispute.BranchCode = txtBranchCode.Text;
                objDispute.BranchName = txtBranchName.Text;
                objDispute.DueDate = txtDueDate.Text;
                objDispute.RefNumber = txtRefNumber.Text;
                objDispute.REASON_CODE = ddlreason.SelectedItem.Text;
                objDispute.REMARK = txtRemark.Text;
                objDispute.DispTYPE = "UPDATE"; //Added by Prabhu
                objDispute.ManipulateDispute();
                if (objDispute.ErrorMsg != "")
                    ShowMsg(objDispute.ErrorMsg);
            }
            catch (Exception Ex) { ShowMsg(Ex.Message); }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        protected void ddlChargebackID_SelecttedChanged(object sender, EventArgs e)
        {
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
                txtTransactionDate.Text = dt.Rows[0][11].ToString();
                txtDateOfClaim.Text = dt.Rows[0][12].ToString();
                txtNameofCustomer.Text = dt.Rows[0][13].ToString();
                txtDueDate.Text = dt.Rows[0][14].ToString();
                txtDescription.Text = dt.Rows[0][15].ToString();
                txtBranchCode.Text = dt.Rows[0][16].ToString();
                txtNetworkName.Text = dt.Rows[0][17].ToString();
            }
        }

        protected void btnReject_Click(object sender, EventArgs e)
        {

        }

    }
}