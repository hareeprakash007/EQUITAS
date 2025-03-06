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
    public partial class DeleteDispute : System.Web.UI.Page
    {
        private string ScreenName = "Dispute Management";
        BL_DisputeManagement objDispute = new BL_DisputeManagement();
        BL_MasterPage objMaster = new BL_MasterPage();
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
                btnClear.Attributes.Add("onclick", "return confirm('Do you want to Cancel');");
                hidden_RootPath.Value = ResolveUrl("~");
                if (!IsPostBack)
                {
                    if (Request.QueryString["Type"] != null)
                        SetTitle(Request.QueryString["Type"].ToString());
                    //BindUserControls();
                    objDispute.BindDeleteChargeBackID(Session["FinId"].ToString(), ddlChargebackID, Session["DisputeType"].ToString(), Session["Mode"].ToString());
                    objDispute.BindReasonCode(ddlreason, Session["FinId"].ToString(), ScreenName);
                    ChangeButton();
                    Clear();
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
            {
                btnRegister.Text = "Delete";
            }
            else if (Session["Mode"].ToString() == "C")
            {
                btnRegister.Text = "Authorize";
                btnReject.Visible = true;
            }
            else
                btnRegister.Text = "Save";
        }
        void SetTitle(string DisputeType)
        {
            Session["DisputeType"] = DisputeType;
            switch (DisputeType)
            {
                case "ICHBK":
                    divTitle.InnerText = "Incoming Chargeback";
                    trUser.InnerText = "Chargeback ID";
                    break;
                case "CRADJ":
                    divTitle.InnerText = "Credit Adjustment";
                    trUser.InnerText = "Credit Adjustment ID";
                    break;
                case "DRADJ":
                    divTitle.InnerText = "Debit Adjustment";
                    trUser.InnerText = "Debit Adjustment ID";
                    break;
                case "PREARB":
                    divTitle.InnerText = "Pre Arbitration";
                    trUser.InnerText = "Pre Arbitration ID";
                    break;
                case "GF":
                    divTitle.InnerText = "Good Faith";
                    trUser.InnerText = "Good Faith ID";
                    break;
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            Clear();
        }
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
                objDispute.PageMode = "DELETE";
                objDispute.DispTYPE = "UPDATE";
                if (btnRegister.Text == "Delete") { objDispute.UpdateStatus = "P"; }
                else { objDispute.UpdateStatus = "A"; }
                objDispute.ManipulateDispute();
                if (objDispute.ErrorMsg != "")
                    ShowMsg(objDispute.ErrorMsg);
                Clear();
            }
            catch (Exception Ex) { ShowMsg(Ex.Message); }
        }
        public void Clear()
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
            txtNetworkName.Enabled = false;
            txtRefNumber.Enabled = false;
            txtSwitchRspCode.Enabled = false;
            txtTerminalID.Enabled = false;
            txtTransactionDate.Enabled = false;

            txtAccountNumber.Text = string.Empty;
            txtAmountClaimed.Text = string.Empty;
            txtAmountDispensed.Text = string.Empty;
            txtAmountofTxn.Text = string.Empty;
            txtBank.Text = string.Empty;
            txtBranchCode.Text = string.Empty;
            txtBranchName.Text = string.Empty;
            txtCardHolderNumber.Text = string.Empty;
            txtDateOfClaim.Text = string.Empty;
            txtDescription.Text = string.Empty;
            txtDueDate.Text = string.Empty;
            txtMemberRspCode.Text = string.Empty;
            txtNameofCustomer.Text = string.Empty;
            txtNetworkName.Text = string.Empty;
            txtRefNumber.Text = string.Empty;
            txtSwitchRspCode.Text = string.Empty;
            txtTerminalID.Text = string.Empty;
            txtTransactionDate.Text = string.Empty;
        }
        private void ShowMsg(string Msg)
        {
            //ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
            if (Msg.ToString().Contains("^")) { lblMsg.ForeColor = System.Drawing.Color.Red; }
            else { lblMsg.ForeColor = System.Drawing.Color.Green; }
            lblMsg.Text = Msg.ToString().Replace("^", "");
            lblMsg.Visible = true;

            if (Session["Mode"].ToString() == "M")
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
                txtDescription.Text = dt.Rows[0][15].ToString();
                txtBranchCode.Text = dt.Rows[0][16].ToString();
                txtNetworkName.Text = dt.Rows[0][17].ToString();
                txtTransactionDate.Text = dt.Rows[0][11].ToString().Replace(" 12:00:00 AM", "");
                txtDateOfClaim.Text = dt.Rows[0][12].ToString().Replace(" 12:00:00 AM", "");
                txtNameofCustomer.Text = dt.Rows[0][13].ToString();
                txtDueDate.Text = dt.Rows[0][14].ToString().Replace(" 12:00:00 AM", "");
            }
        }
        protected void btnReject_Click(object sender, EventArgs e)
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
            objDispute.UpdateStatus = "R";
            objDispute.PageMode = "DELETE";
            objDispute.DispTYPE = "UPDATE";
            objDispute.ManipulateDispute();
            if (objDispute.ErrorMsg != "")
                ShowMsg(objDispute.ErrorMsg);
            Clear();
        }
    }
}