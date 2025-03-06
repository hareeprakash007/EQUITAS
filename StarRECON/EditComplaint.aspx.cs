using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace StarRecon
{
    public partial class EditComplaint : System.Web.UI.Page
    {
        BL_ComplaintRegister objComplaint = new BL_ComplaintRegister();
        string PageName = "EditComplaint";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            objComplaint.Write("Page load for Edit compliant : "+PageName);
            hidden_RootPath.Value = ResolveUrl("~");
            if (!IsPostBack)
            {
                objComplaint.BindComaplaintID(ddlComplaintID, Session["FinId"].ToString());
                ChangeButton();
                objComplaint.BindReasonCode(ddlreason, Session["FinId"].ToString(), "");
                trSeq.Style.Add("display", "none");
                //BindUserControls();
            }

        }
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            objComplaint.Cust_Name = txtCustomerName.Text.Trim().ToUpper();
            objComplaint.CHN = txtCardNo.Text.Trim();
            objComplaint.Ac_No = txtAccNo.Text.Trim();
            objComplaint.Cust_MailID = txtEmail.Text.Trim();
            objComplaint.Cust_MobileNo = txtPhoneNo.Text.Trim();
            objComplaint.Date_Of_Claim = txtComplaintDate.Text.Replace(" 12:00:00 AM", "");
            objComplaint.Txn_Date = txtTransactionDate.Text.Replace(" 12:00:00 AM", "");
            objComplaint.Narration = txtComments.Text.Trim().ToUpper();
            objComplaint.Network = txtNetworkName.Text.Trim().ToUpper();
            objComplaint.Bank = txtBankName.Text.Trim().ToUpper();
            objComplaint.Branch_Name = txtBranchName.Text.Trim().ToUpper();
            objComplaint.Term_ID = txtTerminalId.Text.Trim().ToUpper();
            objComplaint.RefNum = txtRefNo.Text.Trim();
            objComplaint.Txn_Amount = txtAmountRequest.Text.Trim();
            objComplaint.Disp_Amt = txtAmountDispense.Text.Trim();
            objComplaint.Claim_Amt = txtAmountClaimed.Text.Trim();
            objComplaint.Complaint_ID = ddlComplaintID.SelectedValue.ToString();
            objComplaint.DeviceType = txtDeviceType.Text.Trim().ToUpper();
            objComplaint.SeqNo = txtSeq.Text.Trim();
            objComplaint.TYPE = "UPDATE";

            objComplaint.ManipulateComplaint();
            if (objComplaint.ErrorMsg != "")
            {
                ShowMsg(objComplaint.ErrorMsg);
                ScriptManager.RegisterStartupScript(this, GetType(), "ClearFields", "ClearFields();", true);
            }
        }
        private void ShowMsg(string Msg)
        {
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

        protected void btnReject_Click(object sender, EventArgs e)
        {
            objComplaint.Cust_Name = txtCustomerName.Text.Trim().ToUpper();
            objComplaint.CHN = txtCardNo.Text.Trim();
            objComplaint.Ac_No = txtAccNo.Text.Trim();
            objComplaint.Cust_MailID = txtEmail.Text.Trim();
            objComplaint.Cust_MobileNo = txtPhoneNo.Text.Trim();
            objComplaint.Date_Of_Claim = txtComplaintDate.Text.Trim();
            objComplaint.Txn_Date = txtTransactionDate.Text.Trim();
            objComplaint.Narration = txtComments.Text.Trim().ToUpper();
            objComplaint.Network = txtNetworkName.Text.Trim().ToUpper();
            objComplaint.Bank = txtBankName.Text.Trim().ToUpper();
            objComplaint.Branch_Name = txtBranchName.Text.Trim().ToUpper();
            objComplaint.Term_ID = txtTerminalId.Text.Trim().ToUpper();
            objComplaint.RefNum = txtRefNo.Text.Trim();
            objComplaint.Txn_Amount = txtAmountRequest.Text.Trim();
            objComplaint.Disp_Amt = txtAmountDispense.Text.Trim();
            objComplaint.Claim_Amt = txtAmountClaimed.Text.Trim();
            objComplaint.Complaint_ID = ddlComplaintID.SelectedValue.ToString();
            objComplaint.DeviceType = txtDeviceType.Text.Trim().ToUpper();
            objComplaint.SeqNo = txtSeq.Text.Trim();
            objComplaint.TYPE = "DELETE";
            objComplaint.ManipulateComplaint();
            if (objComplaint.ErrorMsg != "")
            {
                ShowMsg(objComplaint.ErrorMsg);
                ScriptManager.RegisterStartupScript(this, GetType(), "ClearFields", "ClearFields();", true);
            }
        }
        void ChangeButton()
        {
            if (Session["Mode"].ToString() == "M")
            {
                btnRegister.Text = "Update";
                trReason.Visible = false;
                trRemark.Visible = false;
            }
            else if (Session["Mode"].ToString() == "C")
            {
                btnReject.Visible = true;
                btnRegister.Text = "Authorize";
                trReason.Visible = true;
                trRemark.Visible = true;
            }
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
                txtTransactionDate.Text = dt.Tables[0].Rows[0][10].ToString().Replace(" 12:00:00 AM", "");
                txtComplaintDate.Text = dt.Tables[0].Rows[0][11].ToString().Replace(" 12:00:00 AM", "");
                txtCustomerName.Text = dt.Tables[0].Rows[0][12].ToString();
                txtEmail.Text = dt.Tables[0].Rows[0][13].ToString();
                txtPhoneNo.Text = dt.Tables[0].Rows[0][14].ToString();
                txtAmountClaimed.Text = dt.Tables[0].Rows[0][15].ToString();
                txtSeq.Text = dt.Tables[0].Rows[0][16].ToString();
                txtComments.Text = dt.Tables[0].Rows[0][17].ToString();
            }

        }
    }
}