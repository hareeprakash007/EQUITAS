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
    public partial class ViewDispute : System.Web.UI.Page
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
                objDispute.Write("Page load for Dispute Managements : " + ScreenName);
                btnRegister.Attributes.Add("onclick", "return confirm('Do you want to Cancel');");
                hidden_RootPath.Value = ResolveUrl("~");
                if (!IsPostBack)
                {
                    if (Request.QueryString["Type"] != null)
                        SetTitle(Request.QueryString["Type"].ToString());
                    //BindUserControls();
                    //objDispute.BindChargeBackID(Session["FinId"].ToString(), TxtChargebackID.Text, Session["DisputeType"].ToString(), Session["Mode"].ToString());

                    btnRegister.Text = "Cancel";
                    btnRegister.Visible = true;
                    btnClear.Visible = false;
                    btnReject.Visible = false;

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

                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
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

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("Recon.aspx", false);
            }
            catch (Exception Ex) { ShowMsg(Ex.Message); }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        protected void Btnsearch_Click(object sender, EventArgs e)
        {
            if (TxtChargebackID.Text == "")
            {
                txtCardHolderNumber.Text = "";
                txtTerminalID.Text = "";
                txtRefNumber.Text = "";
                txtBranchName.Text = "";
                txtBank.Text = "";
                txtAccountNumber.Text = "";
                txtSwitchRspCode.Text = "";
                txtMemberRspCode.Text = "";
                txtAmountofTxn.Text = "";
                txtAmountDispensed.Text = "";
                txtAmountClaimed.Text = "";
                txtTransactionDate.Text = "";
                txtDateOfClaim.Text = "";
                txtNameofCustomer.Text = "";
                txtDueDate.Text = "";
                txtDescription.Text = "";
                txtBranchCode.Text = "";
                txtNetworkName.Text = "";

            }
            DataTable dt = objDispute.BindDetails(TxtChargebackID.Text);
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
                txtNetworkName.Text = dt.Rows[0][17].ToString();
            }
        }

        protected void btnReject_Click(object sender, EventArgs e)
        {

        }

    }
}