using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Common;
using System.Data;

namespace StarRecon
{
    public partial class ComplaintRegister : System.Web.UI.Page
    {
        BL_ComplaintRegister objComplaint = new BL_ComplaintRegister();
        BL_MasterPage objMaster = new BL_MasterPage();
        string PageName = "ComplaintRegister";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            BtnCancel.Attributes.Add("onclick", "return confirm('Do you want to Cancel');");
            hidden_RootPath.Value = ResolveUrl("~");
            if (!IsPostBack)
            {
                objComplaint.BindComaplaintID(ddlComplaintID, Session["FinId"].ToString());
                txtCustomerName.Enabled = true;
                objComplaint.BindReasonCode(ddlReason, Session["FinId"].ToString(), PageName);
                BindUserControls();
            }
            ChangeButton();
        }
        void BindUserControls()
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            objComplaint.BindDeviceType(ddlDeviceType, Session["FinId"].ToString(), PageName);
            objComplaint.BindNetwork(ddlNetworkName, Session["FinId"].ToString(), PageName);
            if (Session["PFinId"].ToString() == "" || Session["PFinId"].ToString() == string.Empty)
            {
                RS_txtCardNo.SearchString = "Proc_Recon_Search<%%>," + Session["FinId"].ToString() + "," + Session["FinId"].ToString() + ",CRM_PAN";
            }
            else
                RS_txtCardNo.SearchString = "Proc_Recon_Search<%%>," + Session["FinId"].ToString() + "," + Session["PFinId"].ToString() + ",CRM_PAN";
            txtBankName.Text = Session["FInName"].ToString() + " BANK";
            RS_txtCardNo.BindColums = "Pan,AccNo,TransactionDate,CompliantDate,NetworkName,BankName,DeviceType,TerminalId,RefNum,AmountSource,TXN_SEQ_NO";
            RS_txtCardNo.BindObjects = RS_txtCardNo.ClientID + "," + txtAccNo.ClientID + "," + txtTransactionDate.ClientID + "," + txtComplaintDate.ClientID + "," + hfNetworkName.ClientID + "," + txtBankName.ClientID + "," + hfDeviceType.ClientID + "," + RS_txtTerminalId.ClientID + "," + RS_txtRefNo.ClientID + "," + txtAmountRequest.ClientID + "," + txtSeqNo.ClientID;
            RS_txtCardNo.BindObjectClear = false;
            RS_txtCardNo.BindObjectHiddenClear = true;
            RS_txtCardNo.GridWidth = 600;
            RS_txtCardNo.GridTop = 40;
            RS_txtCardNo.GridHeight = 120;
            RS_txtCardNo.BindColPosition = 0;

            RS_txtRefNo.SearchString = "Proc_Recon_Search<%%>," + Session["FinId"].ToString() + ",CRM_REFNUM";
            RS_txtRefNo.BindColums = "Pan,AccNo,TransactionDate,NetworkName,BankName,DeviceType,TerminalId,RefNum,AmountSource,TXN_SEQ_NO";
            RS_txtRefNo.BindObjects = RS_txtCardNo.ClientID + "," + txtAccNo.ClientID + "," + txtTransactionDate.ClientID + "," + hfNetworkName.ClientID + "," + txtBankName.ClientID + "," + hfDeviceType.ClientID + "," + RS_txtTerminalId.ClientID + "," + RS_txtRefNo.ClientID + "," + txtAmountRequest.ClientID + "," + txtSeqNo.ClientID;
            RS_txtRefNo.BindObjectClear = false;
            RS_txtRefNo.BindObjectHiddenClear = true;
            RS_txtRefNo.GridLeft = -300;
            RS_txtRefNo.GridWidth = 600;
            RS_txtRefNo.GridHeight = 120;
            RS_txtRefNo.BindColPosition = 0;

            RS_txtBranchName.SearchString = "Proc_Recon_Search<%%>," + Session["FinId"].ToString() + ",CRM_BRANCH";
            RS_txtBranchName.BindColums = "BranchName,BIC";
            RS_txtBranchName.BindObjects = RS_txtBranchName.ClientID + "," + hfBranchCode.ClientID;
            RS_txtBranchName.BindObjectClear = false;
            RS_txtBranchName.BindObjectHiddenClear = true;
            RS_txtBranchName.GridWidth = 300;
            RS_txtBranchName.GridHeight = 120;
            RS_txtBranchName.BindColPosition = 0;

            RS_txtTerminalId.SearchString = "Proc_Recon_Search<%%>," + Session["FinId"].ToString() + ",CRM_TERMINALID";
            RS_txtTerminalId.BindColums = "TerminalId,TerminalLocation";
            RS_txtTerminalId.BindObjects = RS_txtTerminalId.ClientID;
            RS_txtTerminalId.BindObjectClear = false;
            RS_txtTerminalId.BindObjectHiddenClear = true;
            RS_txtTerminalId.GridTop = 30;
            RS_txtTerminalId.GridLeft = -100;
            RS_txtTerminalId.GridWidth = 300;
            RS_txtTerminalId.GridHeight = 120;
            RS_txtTerminalId.BindColPosition = 0;
        }
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {

                if ((ddlComplaintID.SelectedIndex == 0) && (btnRegister.Text == "Authorize"))
                {
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                    lblMsg.Text = "Please Select Compliant ID...!";
                    return;
                }

                DataTable MenuUserMode = objMaster.BindUserMenuMode(Session["UserGroup"].ToString(), Session["MenuId"].ToString());
                objMaster.Write("Finding menu maker or checker : " + Session["UserGroup"].ToString() + " Menu Id : " + Session["MenuId"].ToString());
                if (MenuUserMode.Rows.Count > 0)
                {
                    objMaster.Write("Binding  MenuUserMode  : " + MenuUserMode.Rows[0][0].ToString());
                    Session["MODE"] = MenuUserMode.Rows[0][0].ToString();
                }

                objComplaint.Complaint_ID = ddlComplaintID.SelectedValue;
                objComplaint.Cust_Name = txtCustomerName.Text.Trim().ToUpper();
                objComplaint.CHN = RS_txtCardNo.Text.Trim();
                objComplaint.Ac_No = txtAccNo.Text.Trim();
                objComplaint.Cust_MailID = txtEmail.Text.Trim();
                objComplaint.Cust_MobileNo = txtPhoneNo.Text.Trim();
                objComplaint.Date_Of_Claim = txtComplaintDate.Text.Trim();
                objComplaint.Txn_Date = txtTransactionDate.Text.Trim();
                objComplaint.Narration = txtComments.Text.Trim().ToUpper();
                objComplaint.Network = ddlNetworkName.SelectedItem.Text.Trim().ToUpper();
                objComplaint.Bank = txtBankName.Text.Trim().ToUpper();
                objComplaint.Branch_Name = RS_txtBranchName.Text.Trim().ToUpper();
                objComplaint.Term_ID = RS_txtTerminalId.Text.Trim().ToUpper();
                objComplaint.RefNum = RS_txtRefNo.Text.Trim();
                objComplaint.Txn_Amount = txtAmountRequest.Text.Trim();
                objComplaint.Disp_Amt = txtAmountDispense.Text.Trim();
                objComplaint.Claim_Amt = txtAmountClaimed.Text.Trim();
                objComplaint.DeviceType = ddlDeviceType.SelectedItem.Text.Trim().ToUpper();
                objComplaint.SeqNo = txtSeqNo.Text.Trim();
                if (btnRegister.Text == "Authorize") { objComplaint.TYPE = "UPDATE"; }
                else { objComplaint.TYPE = "INSERT"; }
                objComplaint.REASONCODE = ddlReason.SelectedItem.Text.ToString().Trim();
                objComplaint.REMARKS = txtRemarks.Text.ToString().Trim();
                objComplaint.ManipulateComplaint();
                if (objComplaint.ErrorMsg != "")
                {
                    ShowMsg(objComplaint.ErrorMsg);
                    ScriptManager.RegisterStartupScript(this, GetType(), "ClearFields", "ClearFields();", true);
                }
            }
            catch (Exception Ex) { ShowMsg(Ex.Message); }
        }
        protected void ddlComplaintID_SelecttedChanged(object sender, EventArgs e)
        {
            DataSet dt = objComplaint.BindDetails(ddlComplaintID.SelectedValue);
            if (dt.Tables[0].Rows.Count > 0)
            {
                txtCardNo.Text = dt.Tables[0].Rows[0][0].ToString();
                txtTerminalId.Text = dt.Tables[0].Rows[0][1].ToString();
                txtRefNo.Text = dt.Tables[0].Rows[0][2].ToString();
                txtBranchName.Text = dt.Tables[0].Rows[0][3].ToString();
                txtNetworkName.Text = dt.Tables[0].Rows[0][4].ToString();
                txtBankName.Text = dt.Tables[0].Rows[0][5].ToString();
                txtAccNo.Text = dt.Tables[0].Rows[0][6].ToString();
                txtDeviceType.Text = dt.Tables[0].Rows[0][7].ToString();
                txtAmountRequest.Text = dt.Tables[0].Rows[0][8].ToString();
                txtAmountDispense.Text = dt.Tables[0].Rows[0][9].ToString();
                txtTransactionDate.Text = dt.Tables[0].Rows[0][10].ToString();
                txtComplaintDate.Text = dt.Tables[0].Rows[0][11].ToString();
                txtCustomerName.Text = dt.Tables[0].Rows[0][12].ToString();
                txtEmail.Text = dt.Tables[0].Rows[0][13].ToString();
                txtPhoneNo.Text = dt.Tables[0].Rows[0][14].ToString();
                txtAmountClaimed.Text = dt.Tables[0].Rows[0][15].ToString();
                txtSeqNo.Text = dt.Tables[0].Rows[0][16].ToString();
                txtComments.Text = dt.Tables[0].Rows[0][17].ToString();
            }

        }
        private void ShowMsg(string Msg)
        {
            lblMsg.Visible = true;
            lblMsg.Text = string.Empty;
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
            else
            {

                if (Msg.ToString().Contains("^")) { lblMsg.ForeColor = System.Drawing.Color.Red; }
                else { lblMsg.ForeColor = System.Drawing.Color.Green; }
                lblMsg.Text = Msg.ToString().Replace("^", "");
            }
        }
        void ChangeButton()
        {
            DataTable MenuUserMode = objMaster.BindUserMenuMode(Session["UserGroup"].ToString(), Session["MenuId"].ToString());
            objMaster.Write("Finding menu maker or checker : " + Session["UserGroup"].ToString() + " Menu Id : " + Session["MenuId"].ToString());
            if (MenuUserMode.Rows.Count > 0)
            {
                objMaster.Write("Binding  MenuUserMode  : " + MenuUserMode.Rows[0][0].ToString());
                Session["MODE"] = MenuUserMode.Rows[0][0].ToString();
            }
            if (Session["MODE"].ToString() == "M")
            {
                btnRegister.Visible = true;
                btnRegister.Text = "Save";
                btnReject.Visible = false;
                BtnCancel.Visible = true;
                RS_txtCardNo.Visible = true;
                RS_txtBranchName.Visible = true;
                RS_txtRefNo.Visible = true;
                RS_txtTerminalId.Visible = true;
                ddlNetworkName.Visible = true;
                ddlDeviceType.Visible = true;
                trddlcompliantid.Visible = false;
                txtCardNo.Visible = false;
                txtBranchName.Visible = false;
                txtTerminalId.Visible = false;
                txtRefNo.Visible = false;
                txtNetworkName.Visible = false;
                txtDeviceType.Visible = false;
                Enable();
                btnClear.Visible = true;
                trreason.Visible = false;
                trremarks.Visible = false;
            }
            else if (Session["MODE"].ToString() == "C")
            {
                RS_txtCardNo.Visible = false;
                RS_txtBranchName.Visible = false;
                RS_txtRefNo.Visible = false;
                RS_txtTerminalId.Visible = false;
                ddlNetworkName.Visible = false;
                ddlDeviceType.Visible = false;
                trddlcompliantid.Visible = true;
                txtCardNo.Visible = true;
                txtBranchName.Visible = true;
                txtTerminalId.Visible = true;
                txtRefNo.Visible = true;
                txtNetworkName.Visible = true;
                txtDeviceType.Visible = true;
                Disable();
                btnRegister.Text = "Authorize";
                btnReject.Visible = true;
                btnReject.Visible = true;
                BtnCancel.Visible = true;
                btnClear.Visible = false;
                trreason.Visible = true;
                trremarks.Visible = true;
            }

            else
            {
                btnRegister.Visible = true;
                btnRegister.Text = "Save";
                btnReject.Visible = false;
                BtnCancel.Visible = true;
                RS_txtCardNo.Visible = true;
                RS_txtBranchName.Visible = true;
                RS_txtRefNo.Visible = true;
                RS_txtTerminalId.Visible = true;
                ddlNetworkName.Visible = true;
                ddlDeviceType.Visible = true;
                trddlcompliantid.Visible = false;
                txtCardNo.Visible = false;
                txtBranchName.Visible = false;
                txtTerminalId.Visible = false;
                txtRefNo.Visible = false;
                txtNetworkName.Visible = false;
                txtDeviceType.Visible = false;
                Enable();
                btnClear.Visible = true;
                trreason.Visible = false;
                trremarks.Visible = false;
            }
        }
        public void Disable()
        {
            txtCardNo.Enabled = false;
            txtTerminalId.Enabled = false;
            txtRefNo.Enabled = false;
            txtBranchName.Enabled = false;
            txtNetworkName.Enabled = false;
            txtAccNo.Enabled = false;
            txtDeviceType.Enabled = false;
            txtAmountRequest.Enabled = false;
            txtAmountDispense.Enabled = false;
            txtTransactionDate.Enabled = false;
            txtComplaintDate.Enabled = false;
            txtCustomerName.Enabled = false;
            txtEmail.Enabled = false;
            txtPhoneNo.Enabled = false;
            txtAmountClaimed.Enabled = false;
            txtBankName.Enabled = false;
            txtComments.Enabled = false;
            txtSeqNo.Enabled = false;
        }
        public void Enable()
        {

            txtCardNo.Enabled = true;
            txtTerminalId.Enabled = true;
            txtRefNo.Enabled = true;
            txtBranchName.Enabled = true;
            txtNetworkName.Enabled = true;
            txtAccNo.Enabled = true;
            txtDeviceType.Enabled = true;
            txtAmountRequest.Enabled = true;
            txtAmountDispense.Enabled = true;
            txtTransactionDate.Enabled = true;
            txtComplaintDate.Enabled = true;
            txtCustomerName.Enabled = true;
            txtEmail.Enabled = true;
            txtPhoneNo.Enabled = true;
            txtAmountClaimed.Enabled = true;
            txtBankName.Enabled = true;
            txtComments.Enabled = true;
            txtSeqNo.Enabled = true;
        }
        protected void btnReject_Click(object sender, EventArgs e)
        {


            try
            {
                if (ddlComplaintID.SelectedIndex == 0)
                {
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                    lblMsg.Text = "Please Select Compliant ID...!";
                    return;
                }

                DataTable MenuUserMode = objMaster.BindUserMenuMode(Session["UserGroup"].ToString(), Session["MenuId"].ToString());
                objMaster.Write("Finding menu maker or checker : " + Session["UserGroup"].ToString() + " Menu Id : " + Session["MenuId"].ToString());
                if (MenuUserMode.Rows.Count > 0)
                {
                    objMaster.Write("Binding  MenuUserMode  : " + MenuUserMode.Rows[0][0].ToString());
                    Session["MODE"] = MenuUserMode.Rows[0][0].ToString();
                }

                objComplaint.Complaint_ID = string.Empty;
                objComplaint.Cust_Name = txtCustomerName.Text.Trim().ToUpper();
                objComplaint.CHN = RS_txtCardNo.Text.Trim();
                objComplaint.Ac_No = txtAccNo.Text.Trim();
                objComplaint.Cust_MailID = txtEmail.Text.Trim();
                objComplaint.Cust_MobileNo = txtPhoneNo.Text.Trim();
                objComplaint.Date_Of_Claim = txtComplaintDate.Text.Trim();
                objComplaint.Txn_Date = txtTransactionDate.Text.Trim();
                objComplaint.Narration = txtComments.Text.Trim().ToUpper();
                objComplaint.Network = ddlNetworkName.SelectedItem.Text.Trim().ToUpper();
                objComplaint.Bank = txtBankName.Text.Trim().ToUpper();
                objComplaint.Branch_Name = RS_txtBranchName.Text.Trim().ToUpper();
                objComplaint.Term_ID = RS_txtTerminalId.Text.Trim().ToUpper();
                objComplaint.RefNum = RS_txtRefNo.Text.Trim();
                objComplaint.Txn_Amount = txtAmountRequest.Text.Trim();
                objComplaint.Disp_Amt = txtAmountDispense.Text.Trim();
                objComplaint.Claim_Amt = txtAmountClaimed.Text.Trim();
                objComplaint.DeviceType = ddlDeviceType.SelectedItem.Text.Trim().ToUpper();
                objComplaint.SeqNo = txtSeqNo.Text.Trim();
                objComplaint.TYPE = "DEAUTH";
                objComplaint.ManipulateComplaint();
                if (objComplaint.ErrorMsg != "")
                {
                    ShowMsg(objComplaint.ErrorMsg);
                    ScriptManager.RegisterStartupScript(this, GetType(), "ClearFields", "ClearFields();", true);
                }
            }
            catch (Exception Ex) { ShowMsg(Ex.Message); }


        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Recon.aspx", false);
        }
    }
}