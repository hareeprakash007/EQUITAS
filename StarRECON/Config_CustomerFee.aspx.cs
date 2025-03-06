using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;
using ReconDAL;
using Recon_Configuration;
using System.Xml;
using System.IO;
using System.Text;
using Recon_Common;
using Recon_TaskOperations;
namespace StarRecon
{
    public partial class Config_AccountFee : System.Web.UI.Page
    {
        //New Object Initialization for classes
        BL_Config_Fee objFee = new BL_Config_Fee();
        ActivityLog objAct = new ActivityLog();
        public string Fee_Config_Type;
        private string PageName = "Config_CustomerFee";
        public static string FEE_TYPE = "C";
        public int SaveFlag = 1;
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
                    ViewState["SaveFlag"] = "1";
                    btnSave.Enabled = true;
                    btnEdit.Visible = false;
                    txtTax.ReadOnly = false;
                    txtAcquirer.ReadOnly = false;
                    txtIssuer.ReadOnly = false;
                    objAct.BindFinancial(ddlFinName,PageName, true);
                    if (HttpContext.Current.Session["PFinId"].ToString() == "")
                    {
                        ddlFinName.SelectedValue = "0";
                        ddlFinName.Enabled = true;
                    }
                    else
                    {
                        ddlFinName.SelectedValue = Session["FinID"].ToString().Trim();
                        ddlFinName.Enabled = false;
                    }
                    objFee.FEE_CONFIG_TYPE = "F";
                    GridBind();
                    
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void rblBalanceEnquiry_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                lblBalabceEnquiry.Text = "Balance Enquiry Fees";
                ViewState["SaveFlag"] = 1;
                ddlFinName.SelectedValue = ViewState["Fin_ID"].ToString();
                GetFeeInfo("BE", libNetwork.SelectedValue.ToString());
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void rblATMCashWdl_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                btnSave.Enabled = true;
                ViewState["SaveFlag"] = 1;
                ddlFinName.SelectedValue = ViewState["Fin_ID"].ToString();
                lblBalabceEnquiry.Text = "ATM Cash Withdrawal";
                GetFeeInfo("WDL", libNetwork.SelectedValue.ToString());
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void rblPOS_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                btnSave.Enabled = true;
                ViewState["SaveFlag"] = 1;
                ddlFinName.SelectedValue = ViewState["Fin_ID"].ToString();
                lblBalabceEnquiry.Text = "Pos Purchase";
                GetFeeInfo("PUR", libNetwork.SelectedValue.ToString());
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void rblSwitchFees_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                lblBalabceEnquiry.Text = "Switching Fees";
                ddlFinName.SelectedValue = ViewState["Fin_ID"].ToString();
                ViewState["SaveFlag"] = 1;
                GetFeeInfo("SW", libNetwork.SelectedValue.ToString());
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void grvFeeConfig_SelectedIndexChanged(object sender, EventArgs e)
        {
            ddlBISS.ClearSelection();
            ddlBCUR.ClearSelection();
            ViewState["Txn_Type"] = grvFeeConfig.SelectedRow.Cells[2].Text;
            ViewState["Fee_Type"] = grvFeeConfig.SelectedRow.Cells[1].Text;
            if (ViewState["Fee_Type"].ToString() != string.Empty)
                rblFeeConfig.Checked = true;
            if (ViewState["Txn_Type"].ToString() == "BE")
                rblBalanceEnquiry.Checked = true;
            else if (ViewState["Txn_Type"].ToString() == "WDL")
                rblATMCashWdl.Checked = true;
            else if (ViewState["Txn_Type"].ToString() == "POSPUR")
                rblPOS.Checked = true;
            else
                rblSwitchFees.Checked = true;
            libNetwork.Items.FindByValue(grvFeeConfig.SelectedRow.Cells[0].Text).Selected = true;
            txtTax.Text = grvFeeConfig.SelectedRow.Cells[7].Text;
            txtDate.Text = grvFeeConfig.SelectedRow.Cells[3].Text.ToString();
            txtAcquirer.Text = grvFeeConfig.SelectedRow.Cells[4].Text;
            txtIssuer.Text = grvFeeConfig.SelectedRow.Cells[5].Text;
            ddlBCUR.Items.FindByValue(grvFeeConfig.SelectedRow.Cells[6].Text).Selected = true;
            ddlBISS.Items.FindByValue(grvFeeConfig.SelectedRow.Cells[6].Text).Selected = true;
            btnEdit.Visible = true;
            btnSave.Visible = false;
            txtAcquirer.ReadOnly = true;
            txtIssuer.ReadOnly = true;
            txtDate.ReadOnly = true;
            txtTax.ReadOnly = true;
        }
        protected void GetFeeInfo(string TxnType, string Entity_ID)
        {
            try
            {
                objFee.FEE_CONFIG_TYPE = "F";
                Fee_Config_Type = objFee.FEE_CONFIG_TYPE;
                DataTable dt = objFee.GetFeeDetail(Fee_Config_Type, TxnType, FEE_TYPE, libNetwork.SelectedValue.ToString(),ddlFinName.SelectedValue);
                grvFeeConfig.DataSource = dt;
                grvFeeConfig.DataBind();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
                //ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + msgConfig.GetXMLValues("ERR_MSG_1") + "');", true);
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {

            try
            {
                int SaveFlag = Convert.ToInt16(ViewState["SaveFlag"].ToString());
                if (rblFeeConfig.Checked == true)
                {
                    objFee.FEE_CONFIG_TYPE = "F";
                    objFee.FEE_TYPE = "C";
                    string Fee_Config_Type = objFee.FEE_CONFIG_TYPE;
                    string Txn_Type = string.Empty;
                    string Device = string.Empty;
                    if (rblATMCashWdl.Checked == true)
                    {
                        Txn_Type = "WDL"; Device = "ATM";
                    }
                    if (rblBalanceEnquiry.Checked == true)
                    {
                        Txn_Type = "BE"; Device = "ATM";
                    }
                    if (rblPOS.Checked == true)
                    {
                        Txn_Type = "PUR"; Device = "POS";
                    }
                    if (rblSwitchFees.Checked == true)
                    {
                        Txn_Type = "SW"; Device = "SW";
                    }
                    if (objFee.IsFeeExist(Fee_Config_Type, ddlFinName.SelectedValue.ToString(), libNetwork.SelectedValue.ToString().ToString(), Txn_Type, txtAcquirer.Text, txtIssuer.Text, txtDate.Text, FEE_TYPE, txtTax.Text))
                    {
                        if (SaveFlag == 1)
                            ShowMsg(objFee.ManipulateFee(Fee_Config_Type, ddlFinName.SelectedValue.ToString(), libNetwork.SelectedValue.ToString(), Txn_Type, Device, txtAcquirer.Text, txtIssuer.Text,ddlBCUR.SelectedValue.ToString(), "GENERAL", txtDate.Text, FEE_TYPE, txtTax.Text));
                        else
                            ShowMsg(objFee.updateFee(Fee_Config_Type, ddlFinName.SelectedValue.ToString(), libNetwork.SelectedValue.ToString(), Txn_Type, txtAcquirer.Text, txtIssuer.Text, "GENERAL", FEE_TYPE, txtDate.Text, txtTax.Text,ddlBCUR.SelectedValue.ToString()));
                        DataTable dt = objFee.GetFeeDetail(Fee_Config_Type, Txn_Type, FEE_TYPE, libNetwork.SelectedValue.ToString(),ddlFinName.SelectedValue);
                        grvFeeConfig.DataSource = dt;
                        grvFeeConfig.DataBind();
                        libNetwork.ClearSelection();
                        CancelStructure();
                    }
                    else
                        ShowMsg("AmountRange Already Exist");
                    txtAcquirer.Text = string.Empty;
                    txtIssuer.Text = string.Empty;
                    rblATMCashWdl.Enabled = true;
                    rblBalanceEnquiry.Enabled = true;
                    rblSwitchFees.Enabled = true;
                    rblPOS.Enabled = true;
                    btnSave.Enabled = true;
                }

            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            ViewState["SaveFlag"] = "2";
            btnSave.Visible = true;
            btnEdit.Visible = false;
            txtAcquirer.ReadOnly = false;
            txtIssuer.ReadOnly = false;
            txtDate.ReadOnly = false;
            txtTax.ReadOnly = false;
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            libNetwork.SelectedIndex = -1;
            CancelStructure();
            grvFeeConfig.DataSource = null;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            if (rblBalanceEnquiry.Checked == true)
                rblBalanceEnquiry.Checked = false;
            if (rblATMCashWdl.Checked == true)
                rblATMCashWdl.Checked = false;
            if (rblPOS.Checked == true)
                rblPOS.Checked = false;
            if (rblSwitchFees.Checked == true)
                rblSwitchFees.Checked = false;
        }
        private void CancelStructure()
        {
            txtAcquirer.Text = string.Empty;
            txtIssuer.Text = string.Empty;
            grvFeeConfig.SelectedIndex = -1;
            txtDate.Text = string.Empty;
            txtTax.Text = string.Empty;
        }
        protected void libNetwork_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rblFeeConfig.Checked == true)
            {
                if (rblATMCashWdl.Checked == true)
                { GetFeeInfo("WDL", libNetwork.SelectedValue.ToString()); }
                if (rblBalanceEnquiry.Checked == true)
                { GetFeeInfo("BE", libNetwork.SelectedValue.ToString()); }
                if (rblPOS.Checked == true)
                { GetFeeInfo("PUR", libNetwork.SelectedValue.ToString()); }
                if (rblSwitchFees.Checked == true)
                { GetFeeInfo("SW", libNetwork.SelectedValue.ToString()); }
            }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        private void GridBind()
        {
            objFee.FEE_CONFIG_TYPE = "D";
            string Fee_Config_Type = objFee.FEE_CONFIG_TYPE;
            string Txn_Type = string.Empty;
            if (rblATMCashWdl.Checked == true)
                Txn_Type = "WDL";
            if (rblBalanceEnquiry.Checked == true)
                Txn_Type = "BE";
            if (rblPOS.Checked == true)
                Txn_Type = "PUR";
            if (rblSwitchFees.Checked == true)
                Txn_Type = "SW";
            DataTable dt = objFee.GetFeeDetail(Fee_Config_Type, Txn_Type, FEE_TYPE, libNetwork.SelectedValue.ToString(),ddlFinName.SelectedValue);
            grvFeeConfig.DataSource = dt;
            grvFeeConfig.DataBind();
        }

        protected void grvFeeConfig_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
                e.Row.Cells[0].Text = "NETWORK_ID";

        }

        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            ViewState["Fin_ID"] = ddlFinName.SelectedValue.ToString();
            if (ddlFinName.SelectedValue != "0")
            objAct.BindCurrencyCode(ddlBCUR, ddlFinName.SelectedValue, PageName);
            objAct.BindCurrencyCode(ddlBISS, ddlFinName.SelectedValue, PageName);
            ddlBCUR.SelectedValue = "0";
            ddlBISS.SelectedValue = "0";
            objAct.BindOtherEntity(libNetwork, ddlFinName.SelectedValue, PageName);
            libNetwork.SelectedValue = "0";
        }
        
    }
}