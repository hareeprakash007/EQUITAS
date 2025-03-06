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
    public partial class Config_MerchantFee : System.Web.UI.Page
    {
        //New Object Initialization for classes
        BL_Config_Fee objFee = new BL_Config_Fee();
        ActivityLog objAct = new ActivityLog();
        public string Fee_Config_Type;
        private string PageName = "Config_MerchantFee";
        public static string FEE_TYPE = "M";
        public int SaveFlag = 1;
        public string ScreenName = "Merchant Fee Configuration Page";
        string ApproveRejectStatus = string.Empty;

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
                    //ViewState["SaveFlag"] = "1";
                    //btnSave.Enabled = true;
                    //btnEdit.Visible = false;
                    //txtTax.ReadOnly = false;
                    //txtAcquirer.ReadOnly = false;
                    //txtIssuer.ReadOnly = false;
                    objAct.BindFinancial(ddlFinName, "Config_Fee.aspx.cs", true);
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
                    objFee.BindReasonCode(ddlReason, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                    libMerchant.SelectedValue = "0";
                    if (HttpContext.Current.Session["MODE"].ToString() == "C")
                    {
                        btnEdit.Visible = false;
                        btnSave.Visible = true;
                        btnCancel.Text = "De-Authorize";
                        btnSave.Text = "Authorize";
                        txtFinID.Enabled = false;

                        lblFinID.Visible = false;
                        txtFinID.Visible = false;
                        //txtGroupName.Enabled = false;
                        //txtGroupDesc.Enabled = false;
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        lblRemarks.Visible = false;
                        txtRemarks.Visible = false;
                    }
                    else
                    {
                        //btnSave.Enabled = true;
                        btnSave.Visible = false;
                        btnEdit.Visible = true;
                        btnCancel.Visible = false;
                        txtTax.ReadOnly = false;
                        txtAcquirer.ReadOnly = false;
                        txtIssuer.ReadOnly = false;
                        lblFinID.Visible = false;
                        txtFinID.Visible = false;
                        txtFinID.Enabled = false;
                        //txtGroupName.Enabled = false;
                        //txtGroupDesc.Enabled = false;
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        lblRemarks.Visible = false;
                        txtRemarks.Visible = false;

                        ddlFinName.Enabled = false;
                        libMerchant.Enabled = false;
                        txtDate.Enabled = false;
                        txtTax.Enabled = false;
                        txtAcquirer.Enabled = false;
                        txtIssuer.Enabled = false;
                        ddlBCUR.Enabled = false;
                        ddlBISS.Enabled = false;
                    }
                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
                if (!Ex.Message.Contains("Thread was being aborted"))
                {
                    //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void rblPOSPurchase_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                lblBalabceEnquiry.Text = "POS Purchase";
                ddlFinName.SelectedValue = ViewState["Fin_ID"].ToString();
                ViewState["SaveFlag"] = 1;
                GetFeeInfo("BE", libMerchant.SelectedValue.ToString());
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message); 
            }
        }
        protected void rblCommision_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                btnSave.Enabled = true;
                ViewState["SaveFlag"] = 1;
                ddlFinName.SelectedValue = ViewState["Fin_ID"].ToString();
                lblBalabceEnquiry.Text = "Commision";
                GetFeeInfo("WDL", libMerchant.SelectedValue.ToString());
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void rblEncashment_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                btnSave.Enabled = true;
                ViewState["SaveFlag"] = 1;
                ddlFinName.SelectedValue = ViewState["Fin_ID"].ToString();
                lblBalabceEnquiry.Text = "Encashment";
                GetFeeInfo("PUR", libMerchant.SelectedValue.ToString());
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
                GetFeeInfo("SW", libMerchant.SelectedValue.ToString());
                CancelStructure();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void grvFeeConfig_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtDate.Enabled = false;
            txtAcquirer.Enabled = false;
            txtIssuer.Enabled = false;
            ddlBCUR.Enabled = false;
            ddlBISS.Enabled = false;
            txtTax.Enabled = false;
            //ViewState["ENTITY_ID"] = grvFeeConfig.SelectedRow.Cells[0].Text;
            objAct.BindFinancial(ddlFinName, PageName, false);
            objAct.BindCurrencyCode(ddlBCUR, Session["FinId"].ToString(), PageName);
            objAct.BindCurrencyCode(ddlBISS, Session["FinId"].ToString(), PageName);
            ddlFinName.ClearSelection();
            libMerchant.ClearSelection();
            ddlBCUR.ClearSelection();
            ddlBISS.ClearSelection();

            ViewState["Txn_Type"] = grvFeeConfig.SelectedRow.Cells[2].Text;
            ViewState["Fee_Type"] = grvFeeConfig.SelectedRow.Cells[1].Text;
            if (ViewState["Fee_Type"].ToString() != string.Empty)
                rblFeeConfig.Checked = true;
            if (ViewState["Txn_Type"].ToString() == "POSPUR")
                rblPOSPurchase.Checked = true;
            else if (ViewState["Txn_Type"].ToString() == "COMM")
                rblCommision.Checked = true;
            else if (ViewState["Txn_Type"].ToString() == "Encashment")
                rblEncashment.Checked = true;
            else if(ViewState["Txn_Type"].ToString() == "SwitchFees")
                rblSwitchFees.Checked = true;

            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                btnEdit.Visible = false;
                btnSave.Visible = true;
                btnSave.Text = "Authorize";
                btnCancel.Visible = true;
                btnCancel.Enabled = true;
                btnCancel.Text = "De-Authorize";
                lblReason.Visible = false;
                ddlReason.Visible = false;
                lblRemarks.Visible = false;
                txtRemarks.Visible = false;
            }
            else
            {
                btnEdit.Visible = true;
                btnSave.Visible = false;
                lblFinID.Visible = true;
                txtFinID.Visible = true;
                lblReason.Visible = false;
                ddlReason.Visible = false;
                lblRemarks.Visible = false;
                txtRemarks.Visible = false;
            }

            //libMerchant.Items.FindByValue(grvFeeConfig.SelectedRow.Cells[0].Text).Selected = true;
            //ddlBCUR.Items.FindByValue(grvFeeConfig.SelectedRow.Cells[6].Text).Selected = true;
            //ddlBISS.Items.FindByValue(grvFeeConfig.SelectedRow.Cells[6].Text).Selected = true;
            //txtTax.Text = grvFeeConfig.SelectedRow.Cells[7].Text;
            //txtDate.Text = grvFeeConfig.SelectedRow.Cells[3].Text.ToString();
            //txtAcquirer.Text = grvFeeConfig.SelectedRow.Cells[4].Text;
            //txtIssuer.Text = grvFeeConfig.SelectedRow.Cells[5].Text;
            //btnEdit.Visible = true;
            //btnSave.Visible = false;
            //txtAcquirer.ReadOnly = true;
            //txtIssuer.ReadOnly = true;
            //txtDate.ReadOnly = true;
            //txtTax.ReadOnly = true;

            rblFeeConfig.Text = grvFeeConfig.SelectedRow.Cells[0].Text;
            ddlFinName.Items.FindByValue(grvFeeConfig.SelectedRow.Cells[1].Text).Selected = true;
            //libMerchant.Items.FindByValue(grvFeeConfig.SelectedRow.Cells[2].Text).Selected = true;
            //libEntity.Items.FindByValue(ViewState["ENTITY_ID"].ToString()).Selected = true;
            txtTax.Text = grvFeeConfig.SelectedRow.Cells[5].Text;
            txtDate.Text = grvFeeConfig.SelectedRow.Cells[4].Text.ToString();
            txtAcquirer.Text = grvFeeConfig.SelectedRow.Cells[6].Text;
            txtIssuer.Text = grvFeeConfig.SelectedRow.Cells[7].Text;
            ddlBCUR.Items.FindByValue(grvFeeConfig.SelectedRow.Cells[8].Text).Selected = true;
            ddlBISS.Items.FindByValue(grvFeeConfig.SelectedRow.Cells[8].Text).Selected = true;
            ViewState["KeyValue"] = grvFeeConfig.Rows[grvFeeConfig.SelectedIndex].Cells[9].Text.Replace("&nbsp;", "");
            ViewState["Save_FlagFin"] = 2;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnSave.Enabled = true;
            lblFinID.Visible = false;
            txtFinID.Visible = false;

            txtDate.Enabled = true;
            txtAcquirer.Enabled = true;
            txtIssuer.Enabled = true;
            ddlBCUR.Enabled = true;
            ddlBISS.Enabled = true;
            txtTax.Enabled = true;
        }
        protected void grvFeeConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
            }
            if (Session["MODE"].ToString() == "M")
            {
                //e.Row.Cells[13].Style.Add("display", "none");
                //e.Row.Cells[14].Style.Add("display", "none");
                //e.Row.Cells[15].Style.Add("display", "none");
                //e.Row.Cells[16].Style.Add("display", "none");
            }
            else if (Session["MODE"].ToString() == "C")
            {
                //e.Row.Cells[15].Style.Add("display", "none");
                //e.Row.Cells[16].Style.Add("display", "none");
            }
            else if (Session["MODE"].ToString() == "D")
            {
                //e.Row.Cells[10].Style.Add("display", "none");
                //e.Row.Cells[11].Style.Add("display", "none");
                e.Row.Cells[12].Style.Add("display", "none");
                e.Row.Cells[13].Style.Add("display", "none");
                e.Row.Cells[14].Style.Add("display", "none");
                e.Row.Cells[15].Style.Add("display", "none");
                e.Row.Cells[16].Style.Add("display", "none");
                e.Row.Cells[17].Style.Add("display", "none");
                e.Row.Cells[18].Style.Add("display", "none");
            }
        }
        protected void GetFeeInfo(string TxnType, string Entity_ID)
        {
            try
            {
                objFee.FEE_CONFIG_TYPE = "F";
                Fee_Config_Type = objFee.FEE_CONFIG_TYPE;
                DataTable dt = objFee.GetFeeDetail(Fee_Config_Type, TxnType, FEE_TYPE, libMerchant.SelectedValue.ToString(),ddlFinName.SelectedValue);
                grvFeeConfig.DataSource = dt;
                grvFeeConfig.DataBind();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int Save_FlagFin = 0;
                if (rblFeeConfig.Checked == true)
                {
                    objFee.FEE_CONFIG_TYPE = "F";
                    objFee.FEE_TYPE = "M";
                    string Fee_Config_Type = objFee.FEE_CONFIG_TYPE;
                    string Txn_Type = string.Empty;
                    string Device = string.Empty;
                    if (rblPOSPurchase.Checked == true)
                    {
                        Txn_Type = "POSPUR"; Device = "POS";
                    }
                    if (rblCommision.Checked == true)
                    {
                        Txn_Type = "COMM"; Device = "POS";
                    }
                    if (rblEncashment.Checked == true)
                    {
                        Txn_Type = "ENC"; Device = "POS";
                    }
                    if (rblSwitchFees.Checked == true)
                    {
                        Txn_Type = "SW"; Device = "POS";
                    }
                    if (Session["MODE"].ToString() == "C")
                    {
                        btnSave.Visible = true;
                        btnSave.Text = "Authorize";
                        ApproveRejectStatus = "A";
                        Save_FlagFin = 2;
                    }
                    else
                    {
                        Save_FlagFin = Convert.ToInt32(ViewState["Save_FlagFin"].ToString());
                    }
                    //if (objFee.IsFeeExist(Fee_Config_Type, ddlFinName.SelectedValue.ToString(), libMerchant.SelectedValue.ToString().ToString(), Txn_Type, txtAcquirer.Text, txtIssuer.Text, txtDate.Text, FEE_TYPE, txtTax.Text))
                    //{
                        if (Save_FlagFin == 1)
                        {
                            if (Session["MODE"].ToString() == "M")
                                ApproveRejectStatus = "P";
                            if (Session["MODE"].ToString() == "D")
                                ApproveRejectStatus = "D";
                        //    ShowMsg(objFee.ManipulateFee(Fee_Config_Type, ddlFinName.SelectedValue.ToString(), libMerchant.SelectedValue.ToString(), Txn_Type, Device, txtAcquirer.Text, txtIssuer.Text, ddlBCUR.SelectedValue.ToString(), "GENERAL", txtDate.Text, FEE_TYPE, txtTax.Text, string.Empty, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text));
                            if (ApproveRejectStatus == "D")
                            {
                                lblMerchantFeeVal.Text = "Merchant Fee Details Inserted Successfully";
                                lblMerchantFeeVal.ForeColor = System.Drawing.Color.Green;
                            }
                            if (ApproveRejectStatus == "P")
                            {
                                lblMerchantFeeVal.Text = "Merchant Fee Details yet to Authorize";
                                lblMerchantFeeVal.ForeColor = System.Drawing.Color.Green;
                            }

                            btnSave.Visible = false;
                            btnEdit.Visible = true;
                            btnEdit.Enabled = true;
                        }
                        else if (Save_FlagFin == 2)
                        {
                            if (Session["MODE"].ToString() == "M")
                                ApproveRejectStatus = "P";
                            if (Session["MODE"].ToString() == "D")
                                ApproveRejectStatus = "D";
                           // ShowMsg(objFee.updateFee(Fee_Config_Type, ddlFinName.SelectedValue.ToString(), libMerchant.SelectedValue.ToString(), Txn_Type, txtAcquirer.Text, txtIssuer.Text, "GENERAL", FEE_TYPE, txtDate.Text, txtTax.Text, ddlBCUR.SelectedValue.ToString(), ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text));
                            if (ApproveRejectStatus == "D")
                            {
                                lblMerchantFeeVal.Text = "Merchant Fee Details Updated Successfully";
                                lblMerchantFeeVal.ForeColor = System.Drawing.Color.Green;
                            }
                            if (ApproveRejectStatus == "P")
                            {
                                lblMerchantFeeVal.Text = "Merchant Fee Detail Yet to Authorize";
                                lblMerchantFeeVal.ForeColor = System.Drawing.Color.Green;
                            }
                            if (ApproveRejectStatus == "A")
                            {
                                lblMerchantFeeVal.Text = "Merchant Fee Details Approved Successfully";
                                lblMerchantFeeVal.ForeColor = System.Drawing.Color.Green;
                            }
                            if (ApproveRejectStatus == "R")
                            {
                                lblMerchantFeeVal.Text = "Merchant Fee Details has been Rejected";
                                lblMerchantFeeVal.ForeColor = System.Drawing.Color.Red;
                            }
                            btnEdit.Enabled = false;
                            btnCancel.Enabled = false;
                            btnSave.Enabled = true;
                        }
                        DataTable dt = objFee.GetFeeDetail(Fee_Config_Type, Txn_Type, FEE_TYPE, libMerchant.SelectedValue.ToString(), ddlFinName.SelectedValue);
                        grvFeeConfig.DataSource = dt;
                        if (dt.Rows.Count > 0)
                        grvFeeConfig.DataBind();
                        libMerchant.ClearSelection();
                        CancelStructure();

                        ddlFinName.Enabled = false;
                        libMerchant.Enabled = false;
                        txtDate.Enabled = false;
                        txtTax.Enabled = false;
                        txtAcquirer.Enabled = false;
                        txtIssuer.Enabled = false;
                        ddlBCUR.Enabled = false;
                        ddlBISS.Enabled = false;
                    //}
                    //else
                    //{
                    //    //ShowMsg("AmountRange Already Exist");
                    //    lblMerchantFeeVal.Text = "AmountRange Already Exist";
                    //}
                    txtAcquirer.Text = string.Empty;
                    txtIssuer.Text = string.Empty;
                    rblPOSPurchase.Enabled = true;
                    rblCommision.Enabled = true;
                    rblSwitchFees.Enabled = true;
                    rblEncashment.Enabled = true;

                    txtDate.Text = "";
                    txtTax.Text = "";
                    txtAcquirer.Text = "";
                    txtIssuer.Text = "";
                    //ddlBCUR.SelectedIndex = -1;
                    //ddlBISS.SelectedIndex = -1;
                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            btnSave.Visible = true;
            btnCancel.Visible = true;
            btnCancel.Enabled = true;
            btnEdit.Visible = false;
            txtAcquirer.Enabled = true;
            txtIssuer.Enabled = true;
            txtDate.Enabled = true;
            txtTax.Enabled = true;
            ddlBISS.Enabled = true;
            ddlBCUR.Enabled = true;
            ddlFinName.Enabled = true;
            libMerchant.Enabled = true;

            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
            ViewState["Save_FlagFin"] = 1;
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (Session["MODE"].ToString() == "C")
            {
                btnCancel.Visible = true;
                btnCancel.Text = "De-Authorize";
                ApproveRejectStatus = "R";

                if (ddlReason.SelectedValue == "0" && txtRemarks.Text == "")
                {
                    ddlReason.Visible = true;
                    lblReason.Visible = true;
                    lblRemarks.Visible = true;
                    txtRemarks.Visible = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Reason & Remarks');", true);
                    //lblDisputeVal.Text = "Please Select Reason & Remarks";
                    btnSave.Visible = false;
                    return;
                }
                else
                {
                    //ShowMsg(objFee.DeleteFee(ViewState["KeyValue"].ToString(), ApproveRejectStatus));
                 //   ShowMsg(objFee.DeleteFee(Fee_Config_Type, ddlFinName.SelectedValue.ToString(), txtAcquirer.Text, txtIssuer.Text, "GENERAL", FEE_TYPE, txtDate.Text, txtTax.Text, ddlBISS.SelectedValue.ToString(), ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text));
                    if (ApproveRejectStatus == "R")
                    {
                        lblMerchantFeeVal.Text = "Merchant Fee Details has been Rejected";
                        lblMerchantFeeVal.ForeColor = System.Drawing.Color.Red;
                    }
                    //objFee.GridPopulation(grvGroupConfig, HttpContext.Current.Session["FinID"].ToString());
                    GridBind();
                }
            }
            ddlReason.SelectedIndex = -1;
            txtRemarks.Text = string.Empty;
            libMerchant.SelectedIndex = -1;
            CancelStructure();
            //grvFeeConfig.DataSource = null;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            if (rblPOSPurchase.Checked == true)
                rblPOSPurchase.Checked = false;
            if (rblCommision.Checked == true)
                rblCommision.Checked = false;
            if (rblEncashment.Checked == true)
                rblEncashment.Checked = false;
            if (rblSwitchFees.Checked == true)
                rblSwitchFees.Checked = false;

            txtDate.Enabled = true;
            txtAcquirer.Enabled = true;
            txtIssuer.Enabled = true;
            txtTax.Enabled = true;
            ddlBCUR.Enabled = true;
            ddlBISS.Enabled = true;


            ddlFinName.Enabled = false;
            libMerchant.Enabled = false;
            txtDate.Enabled = false;
            txtTax.Enabled = false;
            txtAcquirer.Enabled = false;
            txtIssuer.Enabled = false;
            ddlBCUR.Enabled = false;
            ddlBISS.Enabled = false;
            btnSave.Visible = false;
            btnEdit.Enabled = true;
            btnEdit.Visible = true;
        }
        private void CancelStructure()
        {
            txtAcquirer.Text = string.Empty;
            txtIssuer.Text = string.Empty;
            grvFeeConfig.SelectedIndex = -1;
            txtDate.Text = string.Empty;
            txtTax.Text = string.Empty;
            ddlBCUR.ClearSelection();
            ddlBISS.ClearSelection();
        }
        protected void libMerchant_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rblFeeConfig.Checked == true)
            {
                if (rblPOSPurchase.Checked == true)
                { GetFeeInfo("POSPUR", libMerchant.SelectedValue.ToString()); }
                if (rblCommision.Checked == true)
                { GetFeeInfo("COMM", libMerchant.SelectedValue.ToString()); }
                if (rblEncashment.Checked == true)
                { GetFeeInfo("ENC", libMerchant.SelectedValue.ToString()); }
                if (rblSwitchFees.Checked == true)
                { GetFeeInfo("SW", libMerchant.SelectedValue.ToString()); }
            }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        private void GridBind()
        {
            objFee.FEE_CONFIG_TYPE = "M";
            string Fee_Config_Type = objFee.FEE_CONFIG_TYPE;
            string Txn_Type = string.Empty;
            if (rblPOSPurchase.Checked == true)
                Txn_Type = "WDL";
            if (rblCommision.Checked == true)
                Txn_Type = "BE";
            if (rblEncashment.Checked == true)
                Txn_Type = "PUR";
            if (rblSwitchFees.Checked == true)
                Txn_Type = "SW";
            DataTable dt = objFee.GetFeeDetail(Fee_Config_Type, Txn_Type, FEE_TYPE, libMerchant.SelectedValue.ToString(),ddlFinName.SelectedValue);
            grvFeeConfig.DataSource = dt;
            if (dt.Rows.Count > 0)
            grvFeeConfig.DataBind();
        }
        protected void grvFeeConfig_RowCreated(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
                e.Row.Cells[0].Text = "MERCHANT_ID";
        }
        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            //ViewState["Fin_ID"] = ddlFinName.SelectedValue.ToString();
            //if (ddlFinName.SelectedValue != "0")
            //objAct.BindCurrencyCode(ddlBCUR, ddlFinName.SelectedValue, PageName);
            //objAct.BindCurrencyCode(ddlBISS, ddlFinName.SelectedValue, PageName);
            //objAct.BindMerchantName(libMerchant, ddlFinName.SelectedValue, "Config_MerchantFee.aspx.cs");
            if (ddlFinName.SelectedItem.ToString() == "--Select--")
            {
                libMerchant.Items.Clear();
                libMerchant.Enabled = false;
            }
            ViewState["Fin_ID"] = ddlFinName.SelectedValue.ToString();
            if (ddlFinName.SelectedValue != "0")
                //objAct.BindEntity(libMerchant, ddlFinName.SelectedValue, PageName);
                objAct.BindMerchantName(libMerchant, ddlFinName.SelectedValue, PageName);
            libMerchant.SelectedValue = "0";
            objAct.BindCurrencyCode(ddlBCUR, ddlFinName.SelectedValue, PageName);
            objAct.BindCurrencyCode(ddlBISS, ddlFinName.SelectedValue, PageName);
        }
    }
}