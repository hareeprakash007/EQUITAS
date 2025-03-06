using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Drawing;
using System.Data;
namespace StarRecon
{
    public partial class Config_Merchant : System.Web.UI.Page
    {
        private string ScreenName = "Merchant Configuration Page";
        BL_Config_Merchant objMerchant = new BL_Config_Merchant();
        BL_Config_MerchantCategory objMerchantCategory = new BL_Config_MerchantCategory();
        string Msg = string.Empty;
        string PageName = "Merchant Configuration Page";
        string ApproveRejectStatus = string.Empty;
        string Checkmerchantid = string.Empty;
        string CheckmerchantPOSid = string.Empty;
        string CheckmerchantCategory = string.Empty;
        string CheckmerchantCategoryDescription = string.Empty;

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
                    btnCancelPos.Attributes.Add("onclick", "return confirm('Do you want to Cancel this OutFile Details');");
                    btnCancel.Attributes.Add("onclick", "return confirm('Do you want to Cancel this OutFile Details');");
                    string group_type = string.Empty;
                    objMerchant.GridPopulation(grvMerchantConfig, HttpContext.Current.Session["FinID"].ToString());
                    objMerchant.BindTerminalFinWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), PageName, true);
                    objMerchant.BindCurrencyCode(ddlCurAlias, HttpContext.Current.Session["FinID"].ToString(), PageName);
                    objMerchant.BindCurrencyCode(ddlcurrtype, HttpContext.Current.Session["FinID"].ToString(), PageName);
                    objMerchant.BindBranch(ddlBranchName, HttpContext.Current.Session["FinID"].ToString(), PageName);
                    objMerchant.BindMerchantCategory(ddlMerCategoryDesc, HttpContext.Current.Session["FinID"].ToString(), PageName);
                    objMerchant.BindReasonCode(ddlReasonMerchant, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                    //objMerchant.BindFinancialWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, true);

                    //================================Merchant POS==========================
                    objMerchant.GridPopulation_POS(grvPosID, HttpContext.Current.Session["FinID"].ToString());
                    objMerchant.BindMerchantPOSID(ddlMerchantID, HttpContext.Current.Session["FinID"].ToString(), PageName);
                   //objMerchant.BindMerchantID(ddlMerchantID, HttpContext.Current.Session["FinID"].ToString(), PageName);
                    objMerchant.BindReasonCode(ddlReasonMerCategory, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                    objMerchant.BindTerminalFinWithPFinId(ddlFinNamePos, Session["FinID"].ToString(), Session["PFinId"].ToString(), PageName, true);
                    //=======================================================================
                    
                    if (HttpContext.Current.Session["MODE"].ToString() == "C")
                    {
                        //=====Merchant Configuration=========
                        btnNew.Visible = false;
                        btnEdit.Visible = false;
                        btnSave.Visible = true;
                        btnCancel.Visible = false;
                        btnDelete.Visible = true;
                        btnDelete.Text = "De-Authorize";
                        btnSave.Text = "Authorize";
                        txtFinIDMerchant.Enabled = false;
                        txtMerID.Enabled = false;
                        txtMerName.Enabled = false;
                        txtAcctNo.Enabled = false;
                        ddlCurAlias.Enabled = false;
                        ddlMerCategoryDesc.Enabled = false;
                        ddlBranchName.Enabled = false;
                        txtStreet1.Enabled = false;
                        txtStreet2.Enabled = false;
                        txtCity.Enabled = false;
                        txtProvience.Enabled = false;
                        txtCountry.Enabled = false;
                        txtPinCode.Enabled = false;
                        txtMainCode.Enabled = false;
                        txtMainPhno.Enabled = false;
                        txtSecCode.Enabled = false;
                        txtSecPhno.Enabled = false;
                        txtMobileCode.Enabled = false;
                        txtMobileNo.Enabled = false;
                        txtFaxCode.Enabled = false;
                        txtFaxNo.Enabled = false;
                        txtEmailId.Enabled = false;
                        txtCreatedOn.Enabled = false;
                        txtMerDesc.Enabled = false;
                        rblMerchantStatus.Enabled = false;
                        ddlReasonMerchant.Enabled = false;
                        txtRemarksMerchant.Enabled = false;
                        lblReasonMerchant.Visible = false;
                        ddlReasonMerchant.Visible = false;
                        lblReasonMerchant.Visible = false;
                        txtRemarksMerchant.Visible = false;

                        //======================Merchant POS Configuration=========================
                        btnNewPos.Visible = false;
                        btnEditPos.Visible = false;
                        btnSavePos.Visible = true;
                        btnDeletePos.Visible = true;
                        btnDeletePos.Text = "De-Authorize";
                        btnSavePos.Text = "Authorize";
                        btnCancelPos.Visible = false;
                        txtFinIDMerCategory.Enabled = false;
                        ddlFinNamePos.Enabled = false;
                        ddlMerchantID.Enabled = false;
                        txtPosMachinId.Enabled = false;
                        txtPosMachineType.Enabled = false;
                        //==========================================================================

                        lblFinIDMerCategory.Visible = false;
                        txtFinIDMerCategory.Visible = false;
                        lblFinIDMerchant.Visible = false;
                        txtFinIDMerchant.Visible = false;
                        lblReasonMerCategory.Visible = false;
                        ddlReasonMerCategory.Visible = false;
                        lblRemarksMerCategory.Visible = false;
                        txtRemarksMerCategory.Visible = false;
                        lblRemarksMerchant.Visible = false;
                        txtRemarksMerchant.Visible = false;
                        lblReasonMerCategory.Visible = false;
                        txtRemarksMerchant.Visible = false;
                    }
                    else
                    {
                        //=====Merchant Configuration=========
                        btnNew.Visible = true;
                        btnEdit.Visible = false;
                        btnSave.Visible = false;
                        btnDelete.Visible = false;
                        txtFinIDMerchant.Enabled = false;
                        txtMerID.Enabled = false;
                        txtMerName.Enabled = false;
                        txtAcctNo.Enabled = false;
                        ddlCurAlias.Enabled = false;
                        ddlMerCategoryDesc.Enabled = false;
                        ddlBranchName.Enabled = false;
                        txtStreet1.Enabled = false;
                        txtStreet2.Enabled = false;
                        txtCity.Enabled = false;
                        txtProvience.Enabled = false;
                        txtCountry.Enabled = false;
                        txtPinCode.Enabled = false;
                        txtMainCode.Enabled = false;
                        txtMainPhno.Enabled = false;
                        txtSecCode.Enabled = false;
                        txtSecPhno.Enabled = false;
                        txtMobileCode.Enabled = false;
                        txtMobileNo.Enabled = false;
                        txtFaxCode.Enabled = false;
                        txtFaxNo.Enabled = false;
                        txtEmailId.Enabled = false;
                        txtCreatedOn.Enabled = false;
                        txtMerDesc.Enabled = false;
                        rblMerchantStatus.Enabled = false;
                        ddlReasonMerchant.Enabled = false;
                        txtRemarksMerchant.Enabled = false;

                        //=====================Merchant POS Configuration========================
                        btnNewPos.Visible = true;
                        btnEditPos.Visible = false;
                        btnSavePos.Visible = false;
                        btnDeletePos.Visible = false;
                        txtFinIDMerCategory.Enabled = false;
                        ddlFinNamePos.Enabled = false;
                        ddlMerchantID.Enabled = false;
                        ddlcurrtype.Enabled = false;
                        TxtFee.Enabled = false;
                        Txttax.Enabled = false;
                        txtPosMachinId.Enabled = false;
                        txtPosMachineType.Enabled = false;
                        //=======================================================================
                        lblFinIDMerCategory.Visible = false;
                        txtFinIDMerCategory.Visible = false;
                        lblFinIDMerchant.Visible = false;
                        txtFinIDMerchant.Visible = false;

                        lblReasonMerCategory.Visible = false;
                        ddlReasonMerCategory.Visible = false;
                        lblRemarksMerCategory.Visible = false;
                        txtRemarksMerCategory.Visible = false;

                        lblRemarksMerchant.Visible = false;
                        txtRemarksMerchant.Visible = false;
                        lblReasonMerchant.Visible = false;
                        ddlReasonMerchant.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objMerchant.Write("ExConfig -Exception: " + ex.Message, Session["LogFileName"].ToString());

                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
            try
            {
                if (!IsPostBack)
                {
                    //objMerchantCategory.Write("MerchantCategoryConfig", Session["LogFileName"].ToString());
                    lockTextBoxesC();
                    btnCancelC.Attributes.Add("onclick", "return confirm('Do you want to Cancel this OutFile Details');");
                    //objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                    objMerchantCategory.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);
                    string group_type = string.Empty;
                    objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                    if (HttpContext.Current.Session["MODE"].ToString() == "C")
                    {
                        btnNewC.Visible = false;
                        btnEditC.Visible = false;
                        btnSaveC.Visible = true;
                        btnSaveC.Visible = true;
                        //btnCancelC.Text = "De-Authorize";
                        btnCancelC.Visible = false;
                        btnSaveC.Text = "Authorize";
                        btnDeleteC.Text = "De-Authorize";
                        btnDeleteC.Visible = true;
                        txtFinID.Enabled = false;
                        txtMer_Catg_ID.Enabled = false;
                        txtDesc.Enabled = false;
                        txtRemarks.Enabled = false;
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        ddlReason.Enabled = false;
                        txtRemarks.Visible = false;
                        lblRemarks.Visible = false;

                    }
                    else
                    {
                        btnNewC.Visible = true;
                        btnEditC.Visible = false;
                        btnSaveC.Visible = false;
                        btnDeleteC.Visible = false;
                        txtFinID.Enabled = false;
                        txtMer_Catg_ID.Enabled = false;
                        txtDesc.Enabled = false;
                        txtRemarks.Enabled = false;
                        txtRemarks.Visible = false;
                        lblRemarks.Visible = false;
                        lblReason.Visible = false;
                        ddlReason.Visible = false;

                    }
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objMerchantCategory.Write("ExConfig -Exception: " + ex.Message, Session["LogFileName"].ToString());

                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlFinName.SelectedValue != "0")
            {
                grvMerchantConfig.Enabled = true;
                grvMerchantConfig.SelectedIndex = -1;
                //objBin.BindEntityForBin(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
            }
            grvMerchantConfig.Visible = true;
            objMerchant.GridPopulation(grvMerchantConfig, ddlFinName.SelectedValue);
            objMerchant.BindMerchantCategory(ddlMerCategoryDesc, HttpContext.Current.Session["FinID"].ToString(), PageName);
        }
        protected void ddlFinNamePos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlFinName.SelectedValue != "0")
            {
                grvPosID.Enabled = true;
                grvPosID.SelectedIndex = -1;
                //objBin.BindEntityForBin(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
            }
            grvPosID.Visible = true;
            objMerchant.GridPopulation_POS(grvPosID, ddlFinNamePos.SelectedValue);
            objMerchant.BindMerchantPOSID(ddlMerchantID, HttpContext.Current.Session["FinID"].ToString(), PageName);
        }
        void lockTextBoxes()
        {
            //ddlFinName.ReadOnly = true;
            txtMerID.ReadOnly = true;
            txtMerName.ReadOnly = true;
            txtAcctNo.ReadOnly = true;
            //ddlCurAlias.ReadOnly = true;
            //ddlMerCategoryDesc.ReadOnly = true;
            //ddlBranchName.ReadOnly = true;
            txtStreet1.ReadOnly = true;
            txtStreet2.ReadOnly = true;
            txtCity.ReadOnly = true;
            txtProvience.ReadOnly = true;
            txtCountry.ReadOnly = true;
            txtPinCode.ReadOnly = true;
            txtMainCode.ReadOnly = true;
            txtMainPhno.ReadOnly = true;
            txtSecCode.ReadOnly = true;
            txtSecPhno.ReadOnly = true;
            txtMobileCode.ReadOnly = true;
            txtMobileNo.ReadOnly = true;
            txtFaxCode.ReadOnly = true;
            txtFaxNo.ReadOnly = true;
            txtEmailId.ReadOnly = true;
            txtCreatedOn.ReadOnly = true;
            txtMerDesc.ReadOnly = true;
            //rblMerchantStatus.ReadOnly = true;

            ddlFinName.Enabled = false;
            txtMerID.Enabled = false;
            txtMerName.Enabled = false;
            txtAcctNo.Enabled = false;
            ddlCurAlias.Enabled = false;
            ddlMerCategoryDesc.Enabled = false;
            ddlBranchName.Enabled = false;
            txtStreet1.Enabled = false;
            txtStreet2.Enabled = false;
            txtCity.Enabled = false;
            txtProvience.Enabled = false;
            txtCountry.Enabled = false;
            txtPinCode.Enabled = false;
            txtMainCode.Enabled = false;
            txtMainPhno.Enabled = false;
            txtSecCode.Enabled = false;
            txtSecPhno.Enabled = false;
            txtMobileCode.Enabled = false;
            txtMobileNo.Enabled = false;
            txtFaxCode.Enabled = false;
            txtFaxNo.Enabled = false;
            txtEmailId.Enabled = false;
            txtCreatedOn.Enabled = false;
            txtMerDesc.Enabled = false;
            rblMerchantStatus.Enabled = false;

            lblReasonMerchant.Visible = false;
            ddlReasonMerchant.Visible = false;
            lblRemarksMerchant.Visible = false;
            txtRemarksMerchant.Visible = false;
        }
        void lockTerminalTextBoxes()
        {
            ddlFinNamePos.Enabled = false;
            ddlMerchantID.Enabled = false;
            txtPosMachinId.ReadOnly = true;
            txtPosMachineType.ReadOnly = true;
            TxtFee.Enabled=false;
            Txttax.Enabled = false;
            ddlcurrtype.Enabled = false;
            txtPosMachinId.Enabled = false;
            txtPosMachineType.Enabled = false;
          
            lblReasonMerCategory.Visible = false;
            ddlReasonMerCategory.Visible = false;
            lblRemarksMerCategory.Visible = false;
            txtRemarksMerCategory.Visible = false;
        }
        void unlockTextBoxes()
        {
            //ddlFinName.ReadOnly = false;
            txtMerID.ReadOnly = false;
            txtMerName.ReadOnly = false;
            txtAcctNo.ReadOnly = false;
            //ddlCurAlias.ReadOnly = false;
            //ddlMerCategoryDesc.ReadOnly = false;
            //ddlBranchName.ReadOnly = false;
            txtStreet1.ReadOnly = false;
            txtStreet2.ReadOnly = false;
            txtCity.ReadOnly = false;
            txtProvience.ReadOnly = false;
            txtCountry.ReadOnly = false;
            txtPinCode.ReadOnly = false;
            txtMainCode.ReadOnly = false;
            txtMainPhno.ReadOnly = false;
            txtSecCode.ReadOnly = false;
            txtSecPhno.ReadOnly = false;
            txtMobileCode.ReadOnly = false;
            txtMobileNo.ReadOnly = false;
            txtFaxCode.ReadOnly = false;
            txtFaxNo.ReadOnly = false;
            txtEmailId.ReadOnly = false;
            txtCreatedOn.ReadOnly = false;
            txtMerDesc.ReadOnly = false;
            //rblMerchantStatus.ReadOnly = false;

            ddlFinName.Enabled = true;
            txtMerID.Enabled = true;
            txtMerName.Enabled = true;
            txtAcctNo.Enabled = true;
            ddlCurAlias.Enabled = true;
            ddlMerCategoryDesc.Enabled = true;
            ddlBranchName.Enabled = true;
            txtStreet1.Enabled = true;
            txtStreet2.Enabled = true;
            txtCity.Enabled = true;
            txtProvience.Enabled = true;
            txtCountry.Enabled = true;
            txtPinCode.Enabled = true;
            txtMainCode.Enabled = true;
            txtMainPhno.Enabled = true;
            txtSecCode.Enabled = true;
            txtSecPhno.Enabled = true;
            txtMobileCode.Enabled = true;
            txtMobileNo.Enabled = true;
            txtFaxCode.Enabled = true;
            txtFaxNo.Enabled = true;
            txtEmailId.Enabled = true;
            txtCreatedOn.Enabled = true;
            txtMerDesc.Enabled = true;
            rblMerchantStatus.Enabled = true;

            lblReasonMerchant.Visible = false;
            ddlReasonMerchant.Visible = false;
            lblRemarksMerchant.Visible = false;
            txtRemarksMerchant.Visible = false;
        }
        void unlockTerminalTextBoxes()
        {
            ddlFinNamePos.Enabled = true;
            ddlMerchantID.Enabled = true;
            txtPosMachinId.ReadOnly = false;
            txtPosMachineType.ReadOnly = false;

            txtPosMachinId.Enabled = true;
            txtPosMachineType.Enabled = true;
            TxtFee.Enabled = true;
            Txttax.Enabled = true;
            ddlcurrtype.Enabled = true;
            lblReasonMerCategory.Visible = false;
            ddlReasonMerCategory.Visible = false;
            lblRemarksMerCategory.Visible = false;
            txtRemarksMerCategory.Visible = false;
        }
        public void Enable()
        {
            ddlFinName.Enabled = true;
            btnNew.Enabled = true;
            btnSave.Enabled = false;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
        }
        public void Disable()
        {
            ddlFinName.Enabled = true;
            btnNew.Enabled = false;
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
        }



        public void clearAll()
        {
            ddlFinName.SelectedValue = "0";
             ddlMerchantID.SelectedValue = "0";
            ddlMerchantID.Enabled = false;
            txtMerID.Text = string.Empty;
            txtMerName.Text = string.Empty;
            txtPosMachineType.Text = string.Empty;
            txtPosMachinId.Text = string.Empty;
            TxtFee.Text = string.Empty;
            Txttax.Text = string.Empty;
            ddlcurrtype.SelectedIndex=-1;
            grvPosID.SelectedIndex = -1;
            txtPosMachinId.Enabled = false;
            txtPosMachineType.Enabled = false;
            ddlFinName.Enabled = false;
            txtMerID.Enabled = false;

         

        }
            
            public void ClearAll()
        {
            lockTextBoxes();
            objMerchant.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                //==========Merchant Details===============
                txtFinIDMerchant.Text = string.Empty;
                txtMerID.Text = string.Empty;
                txtMerName.Text = string.Empty;
                txtAcctNo.Text = string.Empty;
                ddlCurAlias.SelectedIndex = -1;
                ddlMerCategoryDesc.SelectedIndex = -1;
                ddlBranchName.SelectedIndex = -1;
                txtStreet1.Text = string.Empty;
                txtStreet2.Text = string.Empty;
                txtCity.Text = string.Empty;
                txtProvience.Text = string.Empty;
                txtCountry.Text = string.Empty;
                txtPinCode.Text = string.Empty;
                txtMainCode.Text = string.Empty;
                txtMainPhno.Text = string.Empty;
                txtSecCode.Text = string.Empty;
                txtSecPhno.Text = string.Empty;
                txtMobileCode.Text = string.Empty;
                txtMobileNo.Text = string.Empty;
                txtFaxCode.Text = string.Empty;
                txtFaxNo.Text = string.Empty;
                txtEmailId.Text = string.Empty;
                txtCreatedOn.Text = string.Empty;
                txtMerDesc.Text = string.Empty;
                lblFinIDMerchant.Visible = false;
                txtFinIDMerchant.Visible = false;
                btnNew.Visible = false;
                btnEdit.Visible = false;
                btnSave.Visible = true;
                btnDelete.Visible = true;
                btnDelete.Text = "De-Authorize";
                btnSave.Text = "Authorize";
                btnSave.Enabled = false;
                //btnCancel.Visible = true;
                //btnCancel.Text = "Decline";
                btnCancel.Enabled = false;
                grvMerchantConfig.Enabled = true;
                grvMerchantConfig.SelectedIndex = -1;
                
            }
            else
            {
                //==========Merchant Details===============
                txtMerID.Focus();
                txtFinIDMerchant.Text = string.Empty;
                txtMerID.Text = string.Empty;
                txtMerName.Text = string.Empty;
                txtAcctNo.Text = string.Empty;
                ddlCurAlias.SelectedIndex = -1;
                ddlMerCategoryDesc.SelectedIndex = -1;
                ddlBranchName.SelectedIndex = -1;
                txtStreet1.Text = string.Empty;
                txtStreet2.Text = string.Empty;
                txtCity.Text = string.Empty;
                txtProvience.Text = string.Empty;
                txtCountry.Text = string.Empty;
                txtPinCode.Text = string.Empty;
                txtMainCode.Text = string.Empty;
                txtMainPhno.Text = string.Empty;
                txtSecCode.Text = string.Empty;
                txtSecPhno.Text = string.Empty;
                txtMobileCode.Text = string.Empty;
                txtMobileNo.Text = string.Empty;
                txtFaxCode.Text = string.Empty;
                txtFaxNo.Text = string.Empty;
                txtEmailId.Text = string.Empty;
                txtCreatedOn.Text = string.Empty;
                txtMerDesc.Text = string.Empty;
                //ddlDeviceType.SelectedIndex = -1;
                lblFinIDMerchant.Visible = false;
                txtFinIDMerchant.Visible = false;
                grvMerchantConfig.Enabled = true;
                grvMerchantConfig.SelectedIndex = -1;
                btnNew.Visible = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;
            }
            btnNew.Visible = true;
            btnEdit.Visible = false;
            btnSave.Visible = false;
            btnDelete.Visible = false;

            //ddlFinName.Enabled = true;
            txtMerID.Text = "";
            txtMerName.Text = "";
            txtAcctNo.Text = "";
            ddlCurAlias.SelectedIndex = -1;
            ddlMerCategoryDesc.SelectedIndex = -1;
            ddlBranchName.SelectedIndex = -1;
            txtStreet1.Text = "";
            txtStreet2.Text = "";
            txtCity.Text = "";
            txtProvience.Text = "";
            txtCountry.Text = "";
            txtPinCode.Text = "";
            txtMainCode.Text = "";
            txtMainPhno.Text = "";
            txtSecCode.Text = "";
            txtSecPhno.Text = "";
            txtMobileCode.Text = "";
            txtMobileNo.Text = "";
            txtFaxCode.Text = "";
            txtFaxNo.Text = "";
            txtEmailId.Text = "";
            txtCreatedOn.Text = "";
            txtMerDesc.Text = "";
            //rblMerchantStatus.Enabled = true;

            grvMerchantConfig.Enabled = true;
            grvMerchantConfig.SelectedIndex = -1;
        }
        private void clearAllTerminal()
        {
            lockTerminalTextBoxes();
            objMerchant.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                //==========Terminal Make Details===============
                txtFinIDMerCategory.Text = string.Empty;
                ddlFinNamePos.SelectedIndex = -1;
                ddlMerchantID.SelectedIndex = -1;
                txtPosMachinId.Text = "";
                txtPosMachineType.Text = "";
                 lblFinIDMerCategory.Visible = false;
                txtFinIDMerCategory.Visible = false;
                btnNew.Visible = false;
                btnEdit.Visible = false;
                btnSave.Visible = true;
                btnDelete.Visible = false;
                btnSave.Text = "Authorize";
                btnSave.Enabled = false;
                btnCancel.Visible = true;
                btnCancel.Text = "De-Authorize";
                btnCancel.Enabled = false;
                grvPosID.Enabled = true;
                grvPosID.SelectedIndex = -1;
            }
            else
            {
                //==========Terminal Make Details===============
                ddlMerchantID.Focus();
                txtFinIDMerCategory.Text = string.Empty;
                ddlFinNamePos.SelectedIndex = -1;
                ddlMerchantID.SelectedIndex = -1;
                txtPosMachinId.Text = "";
                txtPosMachineType.Text = "";
                ddlcurrtype.SelectedIndex = -1;
                Txttax.Text = "";
                TxtFee.Text = "";
                //ddlDeviceType.SelectedIndex = -1;
                lblFinIDMerCategory.Visible = false;
                txtFinIDMerCategory.Visible = false;
                grvPosID.Enabled = true;
                grvPosID.SelectedIndex = -1;
                btnNew.Visible = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;
            }
            btnNewPos.Visible = true;
            btnEditPos.Visible = false;
            btnSavePos.Visible = false;
            btnDeletePos.Visible = false;

            ddlFinNamePos.SelectedIndex = -1;
            ddlMerchantID.SelectedIndex = -1;
            txtPosMachinId.Text = "";
            txtPosMachineType.Text = "";
            //grvTermID.Enabled = true;
            //grvTermID.SelectedIndex = -1;
            ddlFinName.SelectedItem.Text = Session["FinName"].ToString().Trim();
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            ClearAll();
            unlockTextBoxes();
            ddlFinName.Focus();
            lblReasonMerchant.Visible = false;
            ddlReasonMerchant.Visible = false;
            lblRemarksMerchant.Visible = false;
            txtRemarksMerchant.Visible = false;
            grvMerchantConfig.Enabled = false;
            //ViewState["Save_Flag"] = "";
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnSave.Enabled = true; 
            btnDelete.Visible = false;
            ViewState["Save_Flag"] = "Insert";
           // ViewState["Save_FlagFin"] = 1;
            lblMerchantVal.Text = "";
            objMerchant.Write("Call the Save_Flag assign value of ViewState in Add Button,", Session["LogFileName"].ToString());
        }
        protected void btnNewPos_Click(object sender, EventArgs e)
        {
            lblMerchantVal.Text = "";
            clearAllTerminal();
            unlockTerminalTextBoxes();
            txtMerID.Focus();
            //ViewState["Save_Flag"] = "";
            btnNewPos.Visible = false;
            btnEditPos.Visible = false;
            btnSavePos.Visible = true;
            btnSavePos.Text = "Save";
            btnDeletePos.Visible = false;
            ViewState["Save_Flag"] = "Insert";
            ViewState["Save_FlagFin"] = 1;
            ViewState["DelFlag"] = "P";
            lblReasonMerCategory.Visible = false;
            ddlReasonMerCategory.Visible = false;
            lblRemarksMerCategory.Visible = false;
            txtRemarksMerCategory.Visible = false;
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            unlockTextBoxes();
            grvMerchantConfig.Enabled = false;
            //ViewState["Save_Flag"] = "";
            btnNew.Visible = false;
            btnDelete.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnSave.Enabled = true;
            btnSave.Text = "Update";
            btnCancel.Enabled = true;
            txtMerID.Enabled = false;
            txtMerName.Enabled = true;
            txtAcctNo.Enabled = true;
            ddlCurAlias.Enabled = true;
            ddlMerCategoryDesc.Enabled = true;
            ddlBranchName.Enabled = true;
            txtStreet1.Enabled = true;
            txtStreet2.Enabled = true;
            txtCity.Enabled = true;
            txtProvience.Enabled = true;
            txtCountry.Enabled = true;
            txtPinCode.Enabled = true;
            txtMainCode.Enabled = true;
            txtMainPhno.Enabled = true;
            txtSecCode.Enabled = true;
            txtSecPhno.Enabled = true;
            txtMobileCode.Enabled = true;
            txtMobileNo.Enabled = true;
            txtFaxCode.Enabled = true;
            txtFaxNo.Enabled = true;
            txtEmailId.Enabled = true;
            txtCreatedOn.Enabled = true;
            txtMerDesc.Enabled = true;
            rblMerchantStatus.Enabled = true;

            ViewState["Save_Flag"] = "Update";
            ViewState["Save_FlagFin"] = 2;
            objMerchant.Write("Call the Save_Flag assign value of ViewState in Edit Button,", Session["LogFileName"].ToString());
        }
        protected void btnEditPos_Click(object sender, EventArgs e)
        {
            unlockTerminalTextBoxes();

            ddlcurrtype.Enabled = false;
            ddlMerchantID.Enabled = false;
            btnNewPos.Visible = false;
            btnDeletePos.Visible = false;
            btnEditPos.Visible = false;
            btnSavePos.Visible = true;

            btnSavePos.Enabled = true;
            btnCancelPos.Enabled = true;
            //txtTermID.ReadOnly = true;
            ddlFinNamePos.Enabled = false;
            btnSavePos.Text = "Update";
            ViewState["Save_FlagFin"] = 2;
            ViewState["Save_Flag"] = "Update";
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblMerchantVal.Text = "";
            try
            {
                if (Session["Mode"].ToString() == "M")
                {
                    
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        ViewState["Save_FlagFin"] = 1;
                        ViewState["Save_Flag"] = "Insert";
                        if (!objMerchant.checkMerchantConfig(HttpContext.Current.Session["FinID"].ToString(), txtMerID.Text, ddlCurAlias.SelectedValue, txtAcctNo.Text))
                        {
                            ShowMsg(objMerchant.ManipulateMerchantConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtMerID.Text, txtMerName.Text, string.Empty, txtAcctNo.Text.Trim(), ddlCurAlias.SelectedValue, ddlMerCategoryDesc.SelectedValue, ddlBranchName.SelectedItem.Value, txtStreet1.Text.Trim(), txtStreet2.Text.Trim(), txtCity.Text.Trim(), txtProvience.Text.Trim(), txtCountry.Text.Trim(), txtPinCode.Text.Trim(), txtEmailId.Text.Trim(), txtMainCode.Text.Trim(), txtMainPhno.Text.Trim(), txtSecCode.Text.Trim(), txtSecPhno.Text.Trim(), txtFaxCode.Text.Trim(), txtFaxNo.Text.Trim(), txtMobileCode.Text.Trim(), txtMobileNo.Text.Trim(), txtMerDesc.Text.Trim(), rblMerchantStatus.SelectedValue, "Insert", string.Empty, "P", ddlReasonMerchant.SelectedValue, txtRemarksMerchant.Text));
                            objMerchant.GridPopulation(grvMerchantConfig, ddlFinName.SelectedValue);
                            ClearAll();
                            btnCancel.Visible = true;
                            btnNew.Visible = true;
                            
                        }
                        else
                        {
                            lblMerchantVal.Visible = true;
                            lblMerchantVal.Text = "Merchant Details Already Exist";
                            lblMerchantVal.ForeColor = Color.Red;
                        }
                    }

                    else
                    {
                        ViewState["Save_FlagFin"] = 2;
                        ViewState["Save_Flag"] = "Update";
                        ShowMsg(objMerchant.ManipulateMerchantConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtMerID.Text, txtMerName.Text, string.Empty, txtAcctNo.Text.Trim(), ddlCurAlias.SelectedValue, ddlMerCategoryDesc.SelectedValue, ddlBranchName.SelectedItem.Value, txtStreet1.Text.Trim(), txtStreet2.Text.Trim(), txtCity.Text.Trim(), txtProvience.Text.Trim(), txtCountry.Text.Trim(), txtPinCode.Text.Trim(), txtEmailId.Text.Trim(), txtMainCode.Text.Trim(), txtMainPhno.Text.Trim(), txtSecCode.Text.Trim(), txtSecPhno.Text.Trim(), txtFaxCode.Text.Trim(), txtFaxNo.Text.Trim(), txtMobileCode.Text.Trim(), txtMobileNo.Text.Trim(), txtMerDesc.Text.Trim(), rblMerchantStatus.SelectedValue, "Update", ViewState["KeyValue"].ToString(), "P", ddlReasonMerchant.SelectedValue, txtRemarksMerchant.Text));
                        objMerchant.GridPopulation(grvMerchantConfig, ddlFinName.SelectedValue);
                        ClearAll();
                        lockTextBoxes();
                    }
                }

                else if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if (!objMerchant.checkMerchantConfig(HttpContext.Current.Session["FinID"].ToString(), txtMerID.Text, txtMerName.Text, txtAcctNo.Text))
                        {
                            ShowMsg(objMerchant.ManipulateMerchantConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtMerID.Text, txtMerName.Text, string.Empty, txtAcctNo.Text.Trim(), ddlCurAlias.SelectedValue, ddlMerCategoryDesc.SelectedValue, ddlBranchName.SelectedItem.Value, txtStreet1.Text.Trim(), txtStreet2.Text.Trim(), txtCity.Text.Trim(), txtProvience.Text.Trim(), txtCountry.Text.Trim(), txtPinCode.Text.Trim(), txtEmailId.Text.Trim(), txtMainCode.Text.Trim(), txtMainPhno.Text.Trim(), txtSecCode.Text.Trim(), txtSecPhno.Text.Trim(), txtFaxCode.Text.Trim(), txtFaxNo.Text.Trim(), txtMobileCode.Text.Trim(), txtMobileNo.Text.Trim(), txtMerDesc.Text.Trim(), rblMerchantStatus.SelectedValue, "Insert", string.Empty, "P", ddlReasonMerchant.SelectedValue, txtRemarksMerchant.Text));
                            objMerchant.GridPopulation(grvMerchantConfig, ddlFinName.SelectedValue);
                            lblMerchantVal.Text = "Merchant Details Saved successfully...!";
                            ClearAll();
                            lockTextBoxes();
                        }
                        else
                        {
                            lblMerchantVal.Visible = true;
                            lblMerchantVal.Text = "Merchant Details Already Exist";
                            lblMerchantVal.ForeColor = Color.Red;
                        }
                    }

                    else
                    {
                        ShowMsg(objMerchant.ManipulateMerchantConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtMerID.Text, txtMerName.Text, string.Empty, txtAcctNo.Text.Trim(), ddlCurAlias.SelectedValue, ddlMerCategoryDesc.SelectedValue, ddlBranchName.SelectedItem.Value, txtStreet1.Text.Trim(), txtStreet2.Text.Trim(), txtCity.Text.Trim(), txtProvience.Text.Trim(), txtCountry.Text.Trim(), txtPinCode.Text.Trim(), txtEmailId.Text.Trim(), txtMainCode.Text.Trim(), txtMainPhno.Text.Trim(), txtSecCode.Text.Trim(), txtSecPhno.Text.Trim(), txtFaxCode.Text.Trim(), txtFaxNo.Text.Trim(), txtMobileCode.Text.Trim(), txtMobileNo.Text.Trim(), txtMerDesc.Text.Trim(), rblMerchantStatus.SelectedValue, "Update", ViewState["KeyValue"].ToString(), "P", ddlReasonMerchant.SelectedValue, txtRemarksMerchant.Text));
                        objMerchant.GridPopulation(grvMerchantConfig, ddlFinName.SelectedValue);
                        ClearAll();
                    }
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    if (ViewState["DelFlag"].ToString() == "P")
                    {
                        ShowMsg(objMerchant.ManipulateMerchantConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtMerID.Text, txtMerName.Text, string.Empty, txtAcctNo.Text.Trim(), ddlCurAlias.SelectedValue, ddlMerCategoryDesc.SelectedValue, ddlBranchName.SelectedItem.Value, txtStreet1.Text.Trim(), txtStreet2.Text.Trim(), txtCity.Text.Trim(), txtProvience.Text.Trim(), txtCountry.Text.Trim(), txtPinCode.Text.Trim(), txtEmailId.Text.Trim(), txtMainCode.Text.Trim(), txtMainPhno.Text.Trim(), txtSecCode.Text.Trim(), txtSecPhno.Text.Trim(), txtFaxCode.Text.Trim(), txtFaxNo.Text.Trim(), txtMobileCode.Text.Trim(), txtMobileNo.Text.Trim(), txtMerDesc.Text.Trim(), rblMerchantStatus.SelectedValue, "Delete", ViewState["KeyValue"].ToString(), "P", ddlReasonMerchant.SelectedValue, txtRemarksMerchant.Text));
                        objMerchant.GridPopulation(grvMerchantConfig, ddlFinName.SelectedValue);
                    }
                    else
                    {
                        ShowMsg(objMerchant.ManipulateMerchantConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtMerID.Text, txtMerName.Text, string.Empty, txtAcctNo.Text.Trim(), ddlCurAlias.SelectedValue, ddlMerCategoryDesc.SelectedValue, ddlBranchName.SelectedItem.Value, txtStreet1.Text.Trim(), txtStreet2.Text.Trim(), txtCity.Text.Trim(), txtProvience.Text.Trim(), txtCountry.Text.Trim(), txtPinCode.Text.Trim(), txtEmailId.Text.Trim(), txtMainCode.Text.Trim(), txtMainPhno.Text.Trim(), txtSecCode.Text.Trim(), txtSecPhno.Text.Trim(), txtFaxCode.Text.Trim(), txtFaxNo.Text.Trim(), txtMobileCode.Text.Trim(), txtMobileNo.Text.Trim(), txtMerDesc.Text.Trim(), rblMerchantStatus.SelectedValue, "Update", ViewState["KeyValue"].ToString(), "A", ddlReasonMerchant.SelectedValue, txtRemarksMerchant.Text));
                        objMerchant.GridPopulation(grvMerchantConfig, ddlFinName.SelectedValue);
                    }

                    ClearAll();
                    btnDelete.Visible = true;
                    btnDelete.Enabled = true;
                    btnDelete.Text = "De-Authorize";
                    btnSave.Visible = true;
                    btnNew.Visible = false;
                    btnSave.Text = "Authorize";
                }
                else
                {
                    ShowMsg(objMerchant.ManipulateMerchantConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtMerID.Text, txtMerName.Text, string.Empty, txtAcctNo.Text.Trim(), ddlCurAlias.SelectedValue, ddlMerCategoryDesc.SelectedValue, ddlBranchName.SelectedItem.Value, txtStreet1.Text.Trim(), txtStreet2.Text.Trim(), txtCity.Text.Trim(), txtProvience.Text.Trim(), txtCountry.Text.Trim(), txtPinCode.Text.Trim(), txtEmailId.Text.Trim(), txtMainCode.Text.Trim(), txtMainPhno.Text.Trim(), txtSecCode.Text.Trim(), txtSecPhno.Text.Trim(), txtFaxCode.Text.Trim(), txtFaxNo.Text.Trim(), txtMobileCode.Text.Trim(), txtMobileNo.Text.Trim(), txtMerDesc.Text.Trim(), rblMerchantStatus.SelectedValue, "Update", ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReasonMerchant.SelectedValue, txtRemarksMerchant.Text));
                    objMerchant.GridPopulation(grvMerchantConfig, ddlFinName.SelectedValue);
                }
                
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        //    try
        //    {
        //        int Save_FlagFin = 0;
        //        if (Session["MODE"].ToString() == "C")
        //        {
        //            btnSave.Visible = true;
        //            btnSave.Text = "Authorize";
        //            ApproveRejectStatus = "A";
        //            Save_FlagFin = 2;
        //        }
        //        else
        //        {
        //            Save_FlagFin = Convert.ToInt32(ViewState["Save_FlagFin"].ToString());
        //        }
        //        if (Save_FlagFin == 1)
        //        {
        //            if (!objMerchant.checkMerchantConfig(HttpContext.Current.Session["FinID"].ToString(), txtMerID.Text, txtMerName.Text,txtAcctNo.Text))
        //            {
        //                if (Session["MODE"].ToString() == "M")
        //                    ApproveRejectStatus = "P";
        //                if (Session["MODE"].ToString() == "D")
        //                    ApproveRejectStatus = "D";
        //                Msg = objMerchant.ManipulateMerchantConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtMerID.Text, txtMerName.Text, string.Empty, txtAcctNo.Text.Trim(), ddlCurAlias.SelectedValue, ddlMerCategoryDesc.SelectedValue, ddlBranchName.SelectedItem.Text, txtStreet1.Text.Trim(), txtStreet2.Text.Trim(), txtCity.Text.Trim(), txtProvience.Text.Trim(), txtCountry.Text.Trim(), txtPinCode.Text.Trim(), txtEmailId.Text.Trim(), txtMainCode.Text.Trim(), txtMainPhno.Text.Trim(), txtSecCode.Text.Trim(), txtSecPhno.Text.Trim(), txtFaxCode.Text.Trim(), txtFaxNo.Text.Trim(), txtMobileCode.Text.Trim(), txtMobileNo.Text.Trim(), txtMerDesc.Text.Trim(), rblMerchantStatus.SelectedValue, "Insert", string.Empty, ApproveRejectStatus, ddlReasonMerchant.SelectedValue, txtRemarksMerchant.Text);
        //                if (ApproveRejectStatus == "D")
        //                {
        //                    lblMerchantVal.Text = "Merchant Details Inserted Successfully";
        //                    lblMerchantVal.ForeColor = System.Drawing.Color.Green;
        //                }
        //                if (ApproveRejectStatus == "P")
        //                {
        //                    lblMerchantVal.Text = "Merchant Details yet to Authorize";
        //                    lblMerchantVal.ForeColor = System.Drawing.Color.Green;
        //                }
        //                ClearAll();
        //                lockTextBoxes();
        //            }
        //            else
        //            {
        //                //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Merchant details is already Exists ');", true);
        //                lblMerchantVal.Text = "Merchant details is already Exists";
        //                lblMerchantVal.ForeColor = System.Drawing.Color.Red;
        //            }
        //            ClearAll();
        //        }
        //        if (Save_FlagFin == 2)
        //        {
        //            if (Session["MODE"].ToString() == "M")
        //                ApproveRejectStatus = "P";
        //            if (Session["MODE"].ToString() == "D")
        //                ApproveRejectStatus = "D";
        //            Msg = objMerchant.ManipulateMerchantConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtMerID.Text, txtMerName.Text, string.Empty, txtAcctNo.Text.Trim(), ddlCurAlias.SelectedValue, ddlMerCategoryDesc.SelectedValue, ddlBranchName.SelectedItem.Text, txtStreet1.Text.Trim(), txtStreet2.Text.Trim(), txtCity.Text.Trim(), txtProvience.Text.Trim(), txtCountry.Text.Trim(), txtPinCode.Text.Trim(), txtEmailId.Text.Trim(), txtMainCode.Text.Trim(), txtMainPhno.Text.Trim(), txtSecCode.Text.Trim(), txtSecPhno.Text.Trim(), txtFaxCode.Text.Trim(), txtFaxNo.Text.Trim(), txtMobileCode.Text.Trim(), txtMobileNo.Text.Trim(), txtMerDesc.Text.Trim(), rblMerchantStatus.SelectedValue, "Update", ViewState["KeyValue"].ToString(),ApproveRejectStatus, ddlReasonMerchant.SelectedValue, txtRemarksMerchant.Text);
        //            clearAllTerminal();
        //            unlockTerminalTextBoxes();
        //            if (ApproveRejectStatus == "D")
        //            {
        //                lblMerchantVal.Text = "Merchant Details Updated Successfully";
        //                lblMerchantVal.ForeColor = System.Drawing.Color.Green;
        //                btnNew.Visible = true;
        //                btnCancel.Enabled = true;
        //                btnSave.Enabled = false;
        //                btnSave.Visible = false;
        //            }
        //            if (ApproveRejectStatus == "P")
        //            {
        //                lblMerchantVal.Text = "Merchant Detail Yet to Authorize";
        //                lblMerchantVal.ForeColor = System.Drawing.Color.Green;
        //                btnNew.Visible = true;
        //                btnCancel.Enabled = true;
        //                btnSave.Enabled = false;
        //                btnSave.Visible = false;
        //            }
        //            if (ApproveRejectStatus == "A")
        //            {
        //                lblMerchantVal.Text = "Merchant Details Approved Successfully";
        //                lblMerchantVal.ForeColor = System.Drawing.Color.Green;
        //                btnNew.Visible = false;
        //                btnCancel.Enabled = false;
        //                btnSave.Enabled = true;
        //                btnSave.Visible = true;
        //            }
        //            if (ApproveRejectStatus == "R")
        //            {
        //                lblMerchantVal.Text = "Merchant Details has been De-Authorized";
        //                lblMerchantVal.ForeColor = System.Drawing.Color.Red;
        //                btnNew.Visible = true;
        //                btnCancel.Enabled = true;
        //                btnSave.Enabled = false;
        //                btnSave.Visible = false;
        //            }
        //        }
        //        //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);
        //        objMerchant.GridPopulation(grvMerchantConfig, HttpContext.Current.Session["FinID"].ToString());
        //    }
        //    catch (Exception ex)
        //    {

        //        if (!ex.Message.Contains("Thread was being aborted"))
        //        {
        //            objMerchant.Write("TerminalMakeConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
        //            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
        //        }
        //    }
        //}
        protected void btnSavePos_Click(object sender, EventArgs e)
        {
            try
            {
                lblMerchantVal.Text = "";
                if (Session["Mode"].ToString() == "M")
                {
                   
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        ViewState["Save_Flag"] = 1;
                        ViewState["Save_Flag"] = "Insert";
                         if (!objMerchant.checkMerchantPosConfig(HttpContext.Current.Session["FinID"].ToString(), txtMerID.Text, txtPosMachinId.Text))
                        {
                            ShowMsg1(objMerchant.ManipulateMerchantPosConfiguration(HttpContext.Current.Session["FinID"].ToString(), ddlMerchantID.SelectedItem.Value, txtPosMachinId.Text.Trim(), txtPosMachineType.Text.Trim(), "Insert", string.Empty, ApproveRejectStatus, HReason.Value, HRemarks.Value,Txttax.Text,TxtFee.Text,ddlcurrtype.SelectedValue));
                            objMerchant.GridPopulation_POS(grvPosID, HttpContext.Current.Session["FinID"].ToString());
                            ClearAll();
                            lockTextBoxes();
                            btnNewPos.Visible = true;
                            btnCancelPos.Visible = true;
                            btnSavePos.Visible = false;
                            btnEditPos.Visible = false;
                            btnSavePos.Visible = false;
                            btnDeletePos.Visible = false;
                            txtFinIDMerCategory.Enabled = false;
                            ddlFinNamePos.Enabled = false;
                            ddlMerchantID.Enabled = false;
                            ddlcurrtype.Enabled = false;
                            TxtFee.Enabled = false;
                            Txttax.Enabled = false;
                            txtPosMachinId.Enabled = false;
                            txtPosMachineType.Enabled = false;
                        }
                        else
                        {
                            lblMerchantVal.Visible = true;
                            lblMerchantVal.Text = "MerchantPOS Details Already Exist";
                            lblMerchantVal.ForeColor = Color.Red;
                        }
                    }

                    else
                    {
                        ViewState["Save_Flag"] = 2;
                        ViewState["Save_Flag"] = "Update";
                        ShowMsg1(objMerchant.ManipulateMerchantPosConfiguration(HttpContext.Current.Session["FinID"].ToString(), ddlMerchantID.SelectedItem.Value, txtPosMachinId.Text.Trim(), txtPosMachineType.Text.Trim(), "Update", ViewState["KeyValue"].ToString(), ApproveRejectStatus, HReason.Value, HRemarks.Value, Txttax.Text, TxtFee.Text, ddlcurrtype.SelectedValue));
                        objMerchant.GridPopulation_POS(grvPosID, HttpContext.Current.Session["FinID"].ToString());
                        clearAll();
                        lockTextBoxes();
                        btnNewPos.Visible = true;
                        btnCancelPos.Visible = true;
                        btnSavePos.Visible = false;
                        btnEditPos.Visible = false;
                        TxtFee.Enabled = false;
                        Txttax.Enabled = false;
                    }
                }

                else if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if (!objMerchant.checkMerchantConfig(HttpContext.Current.Session["FinID"].ToString(), txtMerID.Text, txtMerName.Text, txtAcctNo.Text))
                        {
                            ShowMsg1(objMerchant.ManipulateMerchantPosConfiguration(HttpContext.Current.Session["FinID"].ToString(), ddlMerchantID.SelectedItem.Value, txtPosMachinId.Text.Trim(), txtPosMachineType.Text.Trim(), "Insert", string.Empty, "A", HReason.Value, HRemarks.Value, Txttax.Text, TxtFee.Text, ddlcurrtype.SelectedValue));
                            objMerchant.GridPopulation_POS(grvPosID, HttpContext.Current.Session["FinID"].ToString());
                            ClearAll();
                            btnNewPos.Visible = true;
                            btnCancel.Visible = true;
                            btnNewPos.Visible = true;
                            btnEditPos.Visible = false;
                            btnSavePos.Visible = false;
                            btnDeletePos.Visible = false;
                            txtFinIDMerCategory.Enabled = false;
                            ddlFinNamePos.Enabled = false;
                            ddlMerchantID.Enabled = false;
                            ddlcurrtype.Enabled = false;
                            TxtFee.Enabled = false;
                            Txttax.Enabled = false;
                            txtPosMachinId.Enabled = false;
                            txtPosMachineType.Enabled = false;


                        }
                        else
                        {
                            lblMerchantVal.Visible = true;
                            lblMerchantVal.Text = "Merchant Details Already Exist";
                            lblMerchantVal.ForeColor = Color.Red;
                        }
                    }

                    else
                    {

                        ShowMsg1(objMerchant.ManipulateMerchantPosConfiguration(HttpContext.Current.Session["FinID"].ToString(), ddlMerchantID.SelectedItem.Value, txtPosMachinId.Text.Trim(), txtPosMachineType.Text.Trim(), "Update", ViewState["KeyValue"].ToString(), "A", HReason.Value, HRemarks.Value, Txttax.Text, TxtFee.Text, ddlcurrtype.SelectedValue));
                            objMerchant.GridPopulation_POS(grvPosID, HttpContext.Current.Session["FinID"].ToString());
                            clearAll();
                            btnNewPos.Visible = true;
                            btnSavePos.Text = "Update";
                            btnSavePos.Visible = false;
                            TxtFee.Enabled = false;
                            Txttax.Enabled = false;
                            btnCancelPos.Visible = true;
                    }
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    if (ViewState["DelFlag"].ToString() == "P")
                    {
                        ShowMsg1(objMerchant.ManipulateMerchantPosConfiguration(HttpContext.Current.Session["FinID"].ToString(), ddlMerchantID.SelectedItem.Value, txtPosMachinId.Text.Trim(), txtPosMachineType.Text.Trim(), "Delete", ViewState["KeyValue"].ToString(), "P", HReason.Value, HRemarks.Value, Txttax.Text, TxtFee.Text, ddlcurrtype.SelectedValue));
                            objMerchant.GridPopulation_POS(grvPosID, HttpContext.Current.Session["FinID"].ToString());
                            clearAll();
                            lockTextBoxes();
                    }
                    else
                    {
                        ShowMsg1(objMerchant.ManipulateMerchantPosConfiguration(HttpContext.Current.Session["FinID"].ToString(), ddlMerchantID.SelectedItem.Value, txtPosMachinId.Text.Trim(), txtPosMachineType.Text.Trim(), "Update", ViewState["KeyValue"].ToString(), "A", HReason.Value, HRemarks.Value, Txttax.Text, TxtFee.Text, ddlcurrtype.SelectedValue));
                            objMerchant.GridPopulation_POS(grvPosID, HttpContext.Current.Session["FinID"].ToString());
                            clearAll();
                            lockTextBoxes();
                    }
                }
                else
                {
                    ShowMsg1(objMerchant.ManipulateMerchantPosConfiguration(HttpContext.Current.Session["FinID"].ToString(), ddlMerchantID.SelectedItem.Value, txtPosMachinId.Text.Trim(), txtPosMachineType.Text.Trim(), "Insert", string.Empty, ApproveRejectStatus, HReason.Value, HRemarks.Value, Txttax.Text, TxtFee.Text, ddlcurrtype.SelectedValue));
                            objMerchant.GridPopulation_POS(grvPosID, HttpContext.Current.Session["FinID"].ToString());
                            ClearAll();
                            lockTextBoxes();
                }
                clearAll();
            }
            catch (Exception Ex)
            {
                ShowMsg1(Ex.Message);
            }
        }
        //    try
        //    {
        //        int Save_FlagFin = 0;
        //        if (Session["MODE"].ToString() == "C")
        //        {
        //            btnSavePos.Visible = true;
        //            btnSavePos.Text = "Authorize";
        //            ApproveRejectStatus = "A";
        //            Save_FlagFin = 2;
        //        }
        //        else
        //        {
        //            Save_FlagFin = Convert.ToInt32(ViewState["Save_FlagFin"].ToString());
        //        }
        //        if (Save_FlagFin == 1)
        //        {
        //            if (!objMerchant.checkMerchantPosConfig(HttpContext.Current.Session["FinID"].ToString(), txtMerID.Text, txtPosMachinId.Text))
        //            {
        //                if (Session["MODE"].ToString() == "M")
        //                    ApproveRejectStatus = "P";
        //                if (Session["MODE"].ToString() == "D")
        //                    ApproveRejectStatus = "D";
        //                Msg = objMerchant.ManipulateMerchantPosConfiguration(HttpContext.Current.Session["FinID"].ToString(), ddlMerchantID.SelectedItem.Text, txtPosMachinId.Text.Trim(), txtPosMachineType.Text.Trim(), "Insert", string.Empty, ApproveRejectStatus, HReason.Value, HRemarks.Value);
        //                if (ApproveRejectStatus == "D")
        //                {
        //                    lblMerchantVal.Text = "Merchant POS Details Inserted Successfully";
        //                    lblMerchantVal.ForeColor = System.Drawing.Color.Green;
        //                }
        //                if (ApproveRejectStatus == "P")
        //                {
        //                    lblMerchantVal.Text = "Merchant POS Details yet to Authorize";
        //                    lblMerchantVal.ForeColor = System.Drawing.Color.Green;
        //                }
        //            }
        //            else
        //            {
        //                //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Merchant POS details is already Exists ');", true);
        //                lblMerchantVal.Text = "Merchant POS details is already Exists...";
        //                lblMerchantVal.ForeColor = System.Drawing.Color.Red;
        //            }
        //            clearAllTerminal();
        //            lockTerminalTextBoxes();
        //        }
        //        if (Save_FlagFin == 2)
        //        {
        //            if (Session["MODE"].ToString() == "M")
        //                ApproveRejectStatus = "P";
        //            if (Session["MODE"].ToString() == "D")
        //                ApproveRejectStatus = "D";
        //            Msg = objMerchant.ManipulateMerchantPosConfiguration(HttpContext.Current.Session["FinID"].ToString(), ddlMerchantID.SelectedItem.Text, txtPosMachinId.Text.Trim(), txtPosMachineType.Text.Trim(), "Update", ViewState["KeyValue"].ToString(), ApproveRejectStatus, HReason.Value, HRemarks.Value);
        //            clearAllTerminal();
        //            lockTerminalTextBoxes();
        //            if (ApproveRejectStatus == "D")
        //            {
        //                lblMerchantVal.Text = "Merchant POS Details Updated Successfully";
        //                lblMerchantVal.ForeColor = System.Drawing.Color.Green;
        //                btnNewPos.Visible = true;
        //                btnCancelPos.Enabled = true;
        //                btnSavePos.Enabled = false;
        //                btnSavePos.Visible = false;
        //            }
        //            if (ApproveRejectStatus == "P")
        //            {
        //                lblMerchantVal.Text = "Merchant POS Detail Yet to Authorize";
        //                lblMerchantVal.ForeColor = System.Drawing.Color.Green;
        //                btnNewPos.Visible = true;
        //                btnCancelPos.Enabled = true;
        //                btnSavePos.Enabled = false;
        //                btnSavePos.Visible = false;
        //            }
        //            if (ApproveRejectStatus == "A")
        //            {
        //                lblMerchantVal.Text = "Merchant POS Details Approved Successfully";
        //                lblMerchantVal.ForeColor = System.Drawing.Color.Green;
        //                btnNewPos.Visible = false;
        //                btnCancelPos.Enabled = false;
        //                btnSavePos.Enabled = true;
        //                btnSavePos.Visible = true;
        //            }
        //            if (ApproveRejectStatus == "R")
        //            {
        //                lblMerchantVal.Text = "Merchant POS Details has been De-Authorized";
        //                lblMerchantVal.ForeColor = System.Drawing.Color.Red;
        //                btnNewPos.Visible = true;
        //                btnCancelPos.Enabled = true;
        //                btnSavePos.Enabled = false;
        //                btnSavePos.Visible = false;
        //            }
        //        }
        //        //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);
        //        objMerchant.GridPopulation_POS(grvPosID, HttpContext.Current.Session["FinID"].ToString());
        //    }
        //    catch (Exception ex)
        //    {

        //        if (!ex.Message.Contains("Thread was being aborted"))
        //        {
        //            objMerchant.Write("MerchantPOSConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
        //            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
        //        }
        //    }
        //}
        private void ShowMsg(string Msg)
        {
            lblMerchantVal.Visible = true;
            if (Msg.Contains("^")) { lblMerchantVal.ForeColor = System.Drawing.Color.Red; }
            else { lblMerchantVal.ForeColor = System.Drawing.Color.Green; }
            if (Session["Mode"].ToString() == "M")
            {
                lblMerchantVal.Text = Msg.ToString().Replace("^", "");
            }
            else if (Session["Mode"].ToString() == "C")
            {
                if (ddlReasonMerchant.SelectedValue == "0")
                { lblMerchantVal.Text = Msg.ToString().Replace("^", ""); }
                else
                { lblMerchantVal.Text = Msg.ToString().Replace("^", ""); }
            }
            else
            { lblMerchantVal.Text = Msg.ToString().Replace("^", ""); }
        }

        private void ShowMsg1(string Msg)
        {
           
            lblMerchantVal.Visible = true;
            if (Msg.Contains("^")) { lblMerchantVal.ForeColor = System.Drawing.Color.Red; }
            else { lblMerchantVal.ForeColor = System.Drawing.Color.Green; }
            if (Session["Mode"].ToString() == "M")
            {
                lblMerchantVal.Text = Msg.ToString().Replace("^", "");
            }
            else if (Session["Mode"].ToString() == "C")
            {
                if (ddlReasonMerchant.SelectedValue == "0")
                { lblMerchantVal.Text = Msg.ToString().Replace("^", ""); }
                else
                { lblMerchantVal.Text = Msg.ToString().Replace("^", ""); }
            }
            else
            { lblMerchantVal.Text = Msg.ToString().Replace("^", ""); }
        }
        protected void btnDeletePos_Click(object sender, EventArgs e)
        {
             try
            {
                if (Session["Mode"].ToString() == "C")
                {
                    lblReasonMerCategory.Visible = true;
                    //lblRemarksMerCategory.Visible = true;
                    ddlReasonMerCategory.Visible = true;
                    ddlReasonMerCategory.Enabled = true;
                    txtRemarksMerCategory.Enabled = true;
                    txtRemarksMerCategory.Visible = true;
                    lblRemarksMerCategory.Visible = true;
                    if (ddlReasonMerCategory.SelectedItem.Text == "--Select--" && txtRemarksMerCategory.Text == string.Empty)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Enter Remark and select Reasoncode');", true);
                        return;
                    }
                    else
                    {

                        Checkmerposid();
                        if (ViewState["DelFlag"].ToString() == "P") 
                        {
                            ShowMsg1(objMerchant.ManipulateMerchantPosConfiguration(HttpContext.Current.Session["FinID"].ToString(), ddlMerchantID.SelectedItem.Value, txtPosMachinId.Text.Trim(), txtPosMachineType.Text.Trim(), "Delete", ViewState["KeyValue"].ToString(), "R", ddlReasonMerCategory.SelectedValue, txtRemarksMerCategory.Text, Txttax.Text, TxtFee.Text, ddlcurrtype.SelectedValue));
                        }
                        else 
                        {
                            if (CheckmerchantPOSid == "NoRecord")
                            {
                                ShowMsg1(objMerchant.ManipulateMerchantPosConfiguration(HttpContext.Current.Session["FinID"].ToString(), ddlMerchantID.SelectedItem.Value, txtPosMachinId.Text.Trim(), txtPosMachineType.Text.Trim(), "Update", ViewState["KeyValue"].ToString(), "IR", ddlReasonMerCategory.SelectedValue, txtRemarksMerCategory.Text, Txttax.Text, TxtFee.Text, ddlcurrtype.SelectedValue));
                            }
                            else
                            {
                                ShowMsg1(objMerchant.ManipulateMerchantPosConfiguration(HttpContext.Current.Session["FinID"].ToString(), ddlMerchantID.SelectedItem.Value, txtPosMachinId.Text.Trim(), txtPosMachineType.Text.Trim(), "Update", ViewState["KeyValue"].ToString(), "UR", ddlReasonMerCategory.SelectedValue, txtRemarksMerCategory.Text, Txttax.Text, TxtFee.Text, ddlcurrtype.SelectedValue));
                            }                           
       
                        }
                        objMerchant.GridPopulation_POS(grvPosID, HttpContext.Current.Session["FinID"].ToString());
                        clearAll();
                        btnDeletePos.Text = "De-Authorize";
                        btnDeletePos.Visible = true;
                        btnDeletePos.Enabled = true;
                        btnNewPos.Visible = false;
                        btnSavePos.Text = "Authorize";
                        btnSavePos.Visible = true;
                        btnSavePos.Enabled = true;
                    }
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg1(objMerchant.ManipulateMerchantPosConfiguration(string.Empty, string.Empty, string.Empty, string.Empty, "Delete", ViewState["KeyValue"].ToString(), ApproveRejectStatus, HReason.Value, HRemarks.Value, Txttax.Text, TxtFee.Text, ddlcurrtype.SelectedValue));
                    objMerchant.GridPopulation_POS(grvPosID, HttpContext.Current.Session["FinID"].ToString());
                    clearAll();
                    btnNewPos.Visible = true;
                    btnDeletePos.Visible = false;
                    btnSavePos.Visible = false;
                    btnCancelPos.Visible = true;
                    btnEditPos.Visible = true;

                }

                else if (Session["Mode"].ToString() == "M")
                     {
                         ShowMsg1(objMerchant.ManipulateMerchantPosConfiguration(string.Empty, string.Empty, string.Empty, string.Empty, "Delete", ViewState["KeyValue"].ToString(), "P", HReason.Value, HRemarks.Value, Txttax.Text, TxtFee.Text, ddlcurrtype.SelectedValue));
                         objMerchant.GridPopulation_POS(grvPosID, HttpContext.Current.Session["FinID"].ToString());
                         clearAll();
                     }
                }
            catch (Exception ex)
            {
                objMerchant.Write("Error Catched: On Deleting the Institution,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objMerchant.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Details", ex.Message.ToString());
            }
        }
        //    try
        //    {
                
        //        if (HttpContext.Current.Session["MODE"].ToString() == "D")
        //        {
        //            ShowMsg(objMerchant.ManipulateMerchantPosConfiguration(string.Empty, string.Empty, string.Empty, string.Empty, "Delete", ViewState["KeyValue"].ToString(), ApproveRejectStatus, HReason.Value, HRemarks.Value));
        //            if (ApproveRejectStatus == "D")
        //            {
        //                lblMerchantVal.Text = "Merchant POS Details Deleted Successfully";
        //                lblMerchantVal.ForeColor = System.Drawing.Color.Red;
        //            }
        //            objMerchant.GridPopulation(grvPosID, HttpContext.Current.Session["FinID"].ToString());
        //            ClearAll();
        //            lockTextBoxes();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        objMerchant.Write("Error Catched: On Deleting the Terminal Detail Configuration,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
        //        objMerchant.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Terminal Details", ex.Message.ToString());
        //    }
        //}
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["Mode"].ToString() == "C")
                {
                    lblReasonMerchant.Visible = true;
                    ddlReasonMerchant.Visible = true;
                    ddlReasonMerchant.Enabled = true;
                    txtRemarksMerchant.Enabled = true;
                    txtRemarksMerchant.Visible = true;
                    lblRemarksMerchant.Visible = true;
                    if (ddlReasonMerchant.SelectedItem.Text == "--Select--" && txtRemarksMerchant.Text == string.Empty)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Enter Remark and select Reasoncode');", true);
                        return;
                    }
                    else
                    {
                        Checkmerid();
                        if (ViewState["DelFlag"].ToString() == "P")
                        {
                            ShowMsg(objMerchant.ManipulateMerchantConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtMerID.Text, txtMerName.Text, string.Empty, txtAcctNo.Text.Trim(), ddlCurAlias.SelectedItem.Text, ddlMerCategoryDesc.SelectedItem.Text, ddlBranchName.SelectedItem.Text, txtStreet1.Text.Trim(), txtStreet2.Text.Trim(), txtCity.Text.Trim(), txtProvience.Text.Trim(), txtCountry.Text.Trim(), txtPinCode.Text.Trim(), txtEmailId.Text.Trim(), txtMainCode.Text.Trim(), txtMainPhno.Text.Trim(), txtSecCode.Text.Trim(), txtSecPhno.Text.Trim(), txtFaxCode.Text.Trim(), txtFaxNo.Text.Trim(), txtMobileCode.Text.Trim(), txtMobileNo.Text.Trim(), txtMerDesc.Text.Trim(), rblMerchantStatus.SelectedItem.Text, "Delete", ViewState["KeyValue"].ToString(), "R", ddlReasonMerchant.SelectedValue, txtRemarksMerchant.Text));
                        }
                        else
                        {
                            if (Checkmerchantid == "AlreadyRecord")
                            {
                                //UR=Update Reject
                                ShowMsg(objMerchant.ManipulateMerchantConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtMerID.Text, txtMerName.Text, string.Empty, txtAcctNo.Text.Trim(), ddlCurAlias.SelectedValue, ddlMerCategoryDesc.SelectedValue, ddlBranchName.SelectedItem.Text, txtStreet1.Text.Trim(), txtStreet2.Text.Trim(), txtCity.Text.Trim(), txtProvience.Text.Trim(), txtCountry.Text.Trim(), txtPinCode.Text.Trim(), txtEmailId.Text.Trim(), txtMainCode.Text.Trim(), txtMainPhno.Text.Trim(), txtSecCode.Text.Trim(), txtSecPhno.Text.Trim(), txtFaxCode.Text.Trim(), txtFaxNo.Text.Trim(), txtMobileCode.Text.Trim(), txtMobileNo.Text.Trim(), txtMerDesc.Text.Trim(), rblMerchantStatus.SelectedValue, "Update", ViewState["KeyValue"].ToString(), "UR", ddlReasonMerchant.SelectedValue, txtRemarksMerchant.Text));
                            }
                            else
                            {
                                //UR=Insert Reject
                                ShowMsg(objMerchant.ManipulateMerchantConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtMerID.Text, txtMerName.Text, string.Empty, txtAcctNo.Text.Trim(), ddlCurAlias.SelectedValue, ddlMerCategoryDesc.SelectedValue, ddlBranchName.SelectedItem.Text, txtStreet1.Text.Trim(), txtStreet2.Text.Trim(), txtCity.Text.Trim(), txtProvience.Text.Trim(), txtCountry.Text.Trim(), txtPinCode.Text.Trim(), txtEmailId.Text.Trim(), txtMainCode.Text.Trim(), txtMainPhno.Text.Trim(), txtSecCode.Text.Trim(), txtSecPhno.Text.Trim(), txtFaxCode.Text.Trim(), txtFaxNo.Text.Trim(), txtMobileCode.Text.Trim(), txtMobileNo.Text.Trim(), txtMerDesc.Text.Trim(), rblMerchantStatus.SelectedValue, "Update", ViewState["KeyValue"].ToString(), "IR", ddlReasonMerchant.SelectedValue, txtRemarksMerchant.Text));
                            }
                        }

                        objMerchant.GridPopulation(grvMerchantConfig, HttpContext.Current.Session["FinID"].ToString());
                        ClearAll();
                        btnDelete.Visible = true;
                        btnDelete.Enabled = true;
                        btnDelete.Text = "De-Authorize";
                        btnSave.Visible = true;
                        btnNew.Visible = false;
                        btnSave.Text = "Authorize";
                    }
                }

                else if (Session["Mode"].ToString() == "D")
                {

                    ShowMsg(objMerchant.ManipulateMerchantConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtMerID.Text, txtMerName.Text, string.Empty, txtAcctNo.Text.Trim(), ddlCurAlias.SelectedValue, ddlMerCategoryDesc.SelectedValue, ddlBranchName.SelectedItem.Text, txtStreet1.Text.Trim(), txtStreet2.Text.Trim(), txtCity.Text.Trim(), txtProvience.Text.Trim(), txtCountry.Text.Trim(), txtPinCode.Text.Trim(), txtEmailId.Text.Trim(), txtMainCode.Text.Trim(), txtMainPhno.Text.Trim(), txtSecCode.Text.Trim(), txtSecPhno.Text.Trim(), txtFaxCode.Text.Trim(), txtFaxNo.Text.Trim(), txtMobileCode.Text.Trim(), txtMobileNo.Text.Trim(), txtMerDesc.Text.Trim(), rblMerchantStatus.SelectedValue, "Delete", ViewState["KeyValue"].ToString(), "A", ddlReasonMerchant.SelectedValue, txtRemarksMerchant.Text));
                    objMerchant.GridPopulation(grvMerchantConfig, HttpContext.Current.Session["FinID"].ToString());
                    ClearAll();
                    btnNew.Visible = true;
                    btnNew.Enabled = true;
                    btnDelete.Visible = false;
                    btnEdit.Visible = false;
                    
                }

                else if (Session["Mode"].ToString() == "M")
                {
                    ShowMsg(objMerchant.ManipulateMerchantConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtMerID.Text, txtMerName.Text, string.Empty, txtAcctNo.Text.Trim(), ddlCurAlias.SelectedValue, ddlMerCategoryDesc.SelectedValue, ddlBranchName.SelectedItem.Text, txtStreet1.Text.Trim(), txtStreet2.Text.Trim(), txtCity.Text.Trim(), txtProvience.Text.Trim(), txtCountry.Text.Trim(), txtPinCode.Text.Trim(), txtEmailId.Text.Trim(), txtMainCode.Text.Trim(), txtMainPhno.Text.Trim(), txtSecCode.Text.Trim(), txtSecPhno.Text.Trim(), txtFaxCode.Text.Trim(), txtFaxNo.Text.Trim(), txtMobileCode.Text.Trim(), txtMobileNo.Text.Trim(), txtMerDesc.Text.Trim(), rblMerchantStatus.SelectedValue, "Delete", ViewState["KeyValue"].ToString(), "A", ddlReasonMerchant.SelectedValue, txtRemarksMerchant.Text));
                    objMerchant.GridPopulation(grvMerchantConfig, HttpContext.Current.Session["FinID"].ToString());
                    ClearAll();
                }
            }
            catch (Exception ex)
            {
                objMerchant.Write("Error Catched: On Deleting the Institution,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objMerchant.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Details", ex.Message.ToString());
            }
        }
       
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Recon.aspx", false);
        }
        protected void btnCancelPos_Click(object sender, EventArgs e)
        {
            Response.Redirect("Recon.aspx", false);
        }
        protected void grvPosID_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMerchantVal.Text = "";
            string getFinID = "";
            getFinID = Session["FinID"].ToString();
            objMerchant.AuditTrail("Config_MerchantConfiguration.aspx", "Cancel Button lockTextBoxes() Function Start");
            lockTerminalTextBoxes();
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                btnNewPos.Visible = false;
                btnEditPos.Visible = false;
                btnSavePos.Visible = true;
                btnSavePos.Text = "Authorize";
               // btnDeletePos.Visible = false;
                //btnCancelPos.Visible = true;
                //btnCancelPos.Text = "De-Authorize";
                ddlcurrtype.Enabled=false;
                ddlMerchantID.Enabled = false;
                btnDeletePos.Text = "De-Authorize";
                btnDeletePos.Visible = true;
                btnDeletePos.Enabled = true;
                btnCancelPos.Visible = false;
                lblReasonMerchant.Visible = false;
                ddlReasonMerchant.Visible = false;
                lblRemarksMerchant.Visible = false;
                txtRemarksMerchant.Visible = false;
            }
            else
            {
                btnNewPos.Visible = false;
                btnEditPos.Visible = true;
                btnEditPos.Enabled = true;
                btnSavePos.Visible = false;
                btnCancelPos.Enabled = true;
                btnDeletePos.Visible = true;
                btnDeletePos.Enabled = true;
                //btnDeletePos
                lblFinIDMerCategory.Visible = false;
                txtFinIDMerCategory.Visible = false;
                lblReasonMerchant.Visible = false;
                ddlReasonMerchant.Visible = false;
                lblRemarksMerchant.Visible = false;
                ViewState["DelFlag"] = "P";
                txtRemarksMerchant.Visible = false;
            }
            
            ddlFinNamePos.ClearSelection();
            //ddlFinNamePos.Items.FindByText(grvPosID.Rows[grvPosID.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
            ddlFinNamePos.Items.FindByText(grvPosID.Rows[grvPosID.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
            ddlMerchantID.ClearSelection();
            ddlMerchantID.Items.FindByText(grvPosID.Rows[grvPosID.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "")).Selected = true;
            txtPosMachinId.Text = grvPosID.Rows[grvPosID.SelectedIndex].Cells[2].Text.Trim();
            txtPosMachineType.Text = grvPosID.Rows[grvPosID.SelectedIndex].Cells[3].Text.Trim();
            //ddlcurrtype.ClearSelection();
            //ddlcurrtype.Items.FindByValue(grvPosID.Rows[grvPosID.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "")).Selected = true;
            //TxtFee.Text = grvPosID.Rows[grvPosID.SelectedIndex].Cells[6].Text.Trim();
            //Txttax.Text = grvPosID.Rows[grvPosID.SelectedIndex].Cells[7].Text.Trim();
            ViewState["KeyValue"] = grvPosID.Rows[grvPosID.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
            ViewState["DelFlag"] = grvPosID.Rows[grvPosID.SelectedIndex].Cells[13].Text.Replace("&nbsp;", "");
            objMerchant.Write("On grvPosID_SelectedIndexChanged Showed the Terminal Details in the corresponding Controls,'" + txtPosMachinId.Text.Trim() + "','" + txtPosMachineType.Text.Trim() + "'", Session["LogFileName"].ToString());
        }
        protected void grvMerchantConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //if (e.Row.RowType == DataControlRowType.DataRow || e.Row.RowType == DataControlRowType.Header)
            //    e.Row.Cells[3].Style.Add("display", "none");
            if (e.Row.RowType == DataControlRowType.Header)
            {
            }
            if (Session["MODE"].ToString() == "M")
            {
                //e.Row.Cells[30].Style.Add("display", "none");
                //e.Row.Cells[31].Style.Add("display", "none");
                //e.Row.Cells[32].Style.Add("display", "none");
                //e.Row.Cells[33].Style.Add("display", "none");
            }
            else if (Session["MODE"].ToString() == "C")
            {
                //e.Row.Cells[32].Style.Add("display", "none");
                //e.Row.Cells[33].Style.Add("display", "none");
            }
            else if (Session["MODE"].ToString() == "D")
            {
                //e.Row.Cells[4].Style.Add("display", "none");
                //e.Row.Cells[28].Style.Add("display", "none");
                //e.Row.Cells[29].Style.Add("display", "none");
                //e.Row.Cells[30].Style.Add("display", "none");
                //e.Row.Cells[31].Style.Add("display", "none");
                //e.Row.Cells[32].Style.Add("display", "none");
                //e.Row.Cells[33].Style.Add("display", "none");
                //e.Row.Cells[34].Style.Add("display", "none");
                //e.Row.Cells[35].Style.Add("display", "none");
            }
        }
        protected void grvMerchantConfig_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMerchantVal.Text = "";
            string getFinID = "";
            getFinID = Session["FinID"].ToString();
            objMerchant.AuditTrail("Config_GroupConfiguration.aspx", "Cancel Button lockTextBoxes() Function Start");
            lockTerminalTextBoxes();
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                btnNew.Visible = false;
                btnEdit.Visible = false;
                btnSave.Visible = true;
                btnSave.Text = "Authorize";
                btnDelete.Visible = false;
                btnCancel.Visible = false;
               // btnCancel.Text = "Decline";
                btnDelete.Visible = true;
                btnDelete.Text = "De-Authorize";
                btnDelete.Enabled = true;
                lblReasonMerchant.Visible = false;
                ddlReasonMerchant.Visible = false;
                lblRemarksMerchant.Visible = false;
                txtRemarksMerchant.Visible = false;
            }
            else
            {
                btnNew.Visible = false;
                btnNew.Enabled = false;
                btnEdit.Enabled = true;
                btnEdit.Visible = true;
                btnSave.Visible = false;
                btnSave.Enabled = false;
                btnCancel.Enabled = true;
                btnCancel.Visible = true;
                btnDelete.Visible = true;
                btnDelete.Enabled = true;
                lblFinIDMerchant.Visible = false;
                txtFinIDMerchant.Visible = false;
                lblReasonMerchant.Visible = false;
                ddlReasonMerchant.Visible = false;
                lblRemarksMerchant.Visible = false;
                txtRemarksMerchant.Visible = false;
                ViewState["Save_Flag"] = "Insert";
                ViewState["DelFlag"] = "P";
            }

            ddlFinName.ClearSelection();
            ddlFinName.Items.FindByText(grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
            txtMerID.Text = grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[1].Text.Trim();
            txtMerName.Text = grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[2].Text.Trim();
            txtAcctNo.Text = grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[4].Text.Trim();
            ddlCurAlias.ClearSelection();
           ddlCurAlias.Items.FindByValue(grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[24].Text.Replace("&nbsp;", "")).Selected = true;
           
            ddlMerCategoryDesc.ClearSelection();
            ddlMerCategoryDesc.Items.FindByValue(grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "")).Selected = true;
            ddlBranchName.ClearSelection();
            ddlBranchName.Items.FindByText(grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "")).Selected = true;
            txtStreet1.Text = grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[7].Text.Replace("&nbsp;", "").Trim();
            txtStreet2.Text = grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[8].Text.Replace("&nbsp;", "").Trim();
            txtCity.Text = grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[9].Text.Replace("&nbsp;", "").Trim();
            txtProvience.Text = grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[10].Text.Replace("&nbsp;", "").Trim();
            txtCountry.Text = grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[11].Text.Replace("&nbsp;", "").Trim();
            txtPinCode.Text = grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[12].Text.Replace("&nbsp;", "").Trim();
            txtEmailId.Text = grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[13].Text.Replace("&nbsp;", "").Trim();
            txtMainCode.Text = grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[14].Text.Replace("&nbsp;", "").Trim();
            txtMainPhno.Text = grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[15].Text.Replace("&nbsp;", "").Trim();
            txtSecCode.Text = grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[16].Text.Replace("&nbsp;", "").Trim();
            txtSecPhno.Text = grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[17].Text.Replace("&nbsp;", "").Trim();
            txtFaxCode.Text = grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[18].Text.Replace("&nbsp;", "").Trim();
            txtFaxNo.Text = grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[19].Text.Replace("&nbsp;", "").Trim();
            txtMobileCode.Text = grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[20].Text.Replace("&nbsp;", "").Trim();
            txtMobileNo.Text = grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[21].Text.Replace("&nbsp;", "").Trim();
            txtMerDesc.Text = grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[22].Text.Replace("&nbsp;", "").Trim();
            rblMerchantStatus.ClearSelection();
            rblMerchantStatus.Items.FindByValue(grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[26].Text.Replace("&nbsp;", "")).Selected = true;
            ViewState["KeyValue"] = grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[27].Text.Replace("&nbsp;", "");
            ViewState["DelFlag"] = grvMerchantConfig.Rows[grvMerchantConfig.SelectedIndex].Cells[36].Text.Replace("&nbsp;", "");
        }
        protected void grvPosID_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //if (e.Row.RowType == DataControlRowType.DataRow || e.Row.RowType == DataControlRowType.Header)
            //    e.Row.Cells[3].Style.Add("display", "none");
            if (e.Row.RowType == DataControlRowType.Header)
            {
            }
            if (Session["MODE"].ToString() == "M")
            {
                //e.Row.Cells[6].Style.Add("display", "none");
                //e.Row.Cells[7].Style.Add("display", "none");
                //e.Row.Cells[8].Style.Add("display", "none");
                //e.Row.Cells[9].Style.Add("display", "none");
            }
            else if (Session["MODE"].ToString() == "C")
            {
                //e.Row.Cells[8].Style.Add("display", "none");
                //e.Row.Cells[9].Style.Add("display", "none");
            }
            else if (Session["MODE"].ToString() == "D")
            {
                //e.Row.Cells[4].Style.Add("display", "none");
                //e.Row.Cells[5].Style.Add("display", "none");
                //e.Row.Cells[6].Style.Add("display", "none");
                //e.Row.Cells[7].Style.Add("display", "none");
                //e.Row.Cells[8].Style.Add("display", "none");
                //e.Row.Cells[9].Style.Add("display", "none");
                //e.Row.Cells[10].Style.Add("display", "none");
                //e.Row.Cells[11].Style.Add("display", "none");
                //e.Row.Cells[12].Style.Add("display", "none");
                //e.Row.Cells[13].Style.Add("display", "none");
            }
        }

          void lockTextBoxesC()
        {
            txtMer_Catg_ID.ReadOnly = true;
            txtDesc.ReadOnly = true;
            txtRemarks.ReadOnly = true;
            txtMer_Catg_ID.Enabled = false;
            txtDesc.Enabled = false;
            txtRemarks.Enabled = false;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            
        }
         void unlockTextBoxesC()
        {
            txtMer_Catg_ID.ReadOnly = false;
            txtDesc.ReadOnly = false;
            txtRemarks.ReadOnly = false;
            txtMer_Catg_ID.Enabled = true;
            txtDesc.Enabled = true;
            txtRemarks.Enabled = true;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            
        }
        public void EnableC()
        {
            btnNewC.Enabled = true;
            btnSaveC.Enabled = false;
            btnEditC.Enabled = false;
            btnDeleteC.Enabled = false;
        }
        public void DisableC()
        {
            btnNewC.Enabled = false;
            btnSaveC.Enabled = true;
            btnEditC.Enabled = false;
            btnDeleteC.Enabled = false;
        }
        public void ClearAllC()
        {
            lockTextBoxesC();
            objMerchantCategory.Write("Call the Function lockTextBoxesC(),", Session["LogFileName"].ToString());

            btnNewC.Visible = true;
            btnEditC.Visible = false;
            btnSaveC.Visible = false;
            btnDeleteC.Visible = false;
            
            txtMer_Catg_ID.Text = "";
            txtDesc.Text = "";
            txtRemarks.Text = "";

            grvMerID.Enabled = true;
            grvMerID.SelectedIndex = -1;
        }

        protected void grvMerID_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMerchantVal.Text = "";
            string getFinID = "";
            getFinID = Session["FinID"].ToString();
            objMerchantCategory.AuditTrail("Config_MerchantCategoryConfiguration.aspx", "Cancel Button lockTextBoxesC() Function Start");
            lockTextBoxesC();
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                btnNewC.Visible = false;
                btnEditC.Visible = false;
                btnSaveC.Visible = true;
                btnSaveC.Text = "Authorize";
                btnDeleteC.Visible = true;
                btnDeleteC.Text = "De-Authorize";
               btnCancelC.Visible = false;
               // btnCancelC.Text = "Decline";
               lblReason.Visible = false;
               ddlReason.Visible = false;
               ddlReason.Enabled = false;
               txtRemarks.Enabled = false;
                
            }
            else
            {
                btnNewC.Visible = false;
                btnEditC.Visible = true;
                btnSaveC.Visible = false;
                btnCancelC.Enabled = true;
                btnDeleteC.Visible = true;
                lblFinID.Visible = false;
                txtFinID.Visible = false;
                lblReason.Visible = false;
                ddlReason.Visible = false;
                
            }
            ViewState["KeyValue"] = grvMerID.Rows[grvMerID.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
            ViewState["DelFlag"] = grvMerID.Rows[grvMerID.SelectedIndex].Cells[11].Text.Replace("&nbsp;", "");
            txtMer_Catg_ID.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[0].Text.Trim();
            txtDesc.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[1].Text.Trim();
            txtRemarks.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[10].Text.Trim();

            objMerchantCategory.Write("On grvTerminalID_SelectedIndexChanged Showed the Terminal Details in the corresponding Controls,'" + txtMer_Catg_ID.Text.Trim() + "','" + txtDesc.Text.Trim() + "'", Session["LogFileName"].ToString());
        }
        protected void grvMerID_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //if (e.Row.RowType == DataControlRowType.DataRow || e.Row.RowType == DataControlRowType.Header)
            //    e.Row.Cells[3].Style.Add("display", "none");
            if (e.Row.RowType == DataControlRowType.Header)
            {

                if (Session["MODE"].ToString() == "M")
                {
                    
                }
                else if (Session["MODE"].ToString() == "C")
                {
                   
                }
                else if (Session["MODE"].ToString() == "D")
                {
                    
                }
            }
        }
        protected void btnNewC_Click(object sender, EventArgs e)
        {
            ClearAllC();
            unlockTextBoxesC();
            txtMer_Catg_ID.Focus();
            grvMerID.Enabled = false;
            //ViewState["Save_Flag"] = "";
            lblReason.Visible = false;
            ddlReason.Visible = false;
           
            btnNewC.Visible = false;
            btnEditC.Visible = false;
            btnSaveC.Visible = true;
            btnDeleteC.Visible = false;
            ViewState["Save_Flag"] = "Insert";
            lblMerchantVal.Text = "";
            ViewState["Save_FlagFin"] = 1;
            objMerchantCategory.Write("Call the Save_Flag assign value of ViewState in Add Button,", Session["LogFileName"].ToString());
        }
        protected void btnEditC_Click(object sender, EventArgs e)
        {
            unlockTextBoxesC();
            grvMerID.Enabled = false;
            ViewState["Save_Flag"] = "";
            btnNewC.Visible = false;
            btnDeleteC.Visible = false;
            btnEditC.Visible = false;
            btnSaveC.Text = "Update";
            btnSaveC.Visible = true;
            btnCancelC.Enabled = true;
            txtMer_Catg_ID.Enabled = false;
            txtDesc.Enabled = true;
            txtRemarks.Enabled = true;
           ViewState["Save_Flag"] = "Update";
            ViewState["Save_FlagFin"] = 2;
            objMerchantCategory.Write("Call the Save_Flag assign value of ViewState in Edit Button,", Session["LogFileName"].ToString());
        }
        protected void btnSaveC_Click(object sender, EventArgs e){
             try
            {
                lblMerchantVal.Text = "";
                if (Session["Mode"].ToString() == "M")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        ViewState["Save_Flag"] = "Insert";
                        ViewState["Save_FlagFin"] = 1;

                        if (!objMerchantCategory.checkMerchantCategoryConfig(txtMer_Catg_ID.Text, txtDesc.Text))
                        {
                            ShowMsgC(objMerchantCategory.ManipulateMerchantCategoryConfiguration(txtMer_Catg_ID.Text, txtDesc.Text, "Insert", string.Empty, "P", ddlReason.SelectedValue, string.Empty));
                            objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                            ClearAllC();
                        }
                        else
                        {
                             txtDesc.Text = "";
                            lblMerchantVal.Visible = true;
                             ViewState["Save_Flag"] = "Insert";
                             ViewState["Save_FlagFin"] = 1;
                            lblMerchantVal.Text = "Merchant Details Already Exist";
                            lblMerchantVal.ForeColor = Color.Red;
                        }
                    }
                    else if (ViewState["Save_Flag"].ToString() == "Update")
                    {
                        ViewState["Save_Flag"] = "Update";
                        ViewState["Save_FlagFin"] = 2;
                        if (!objMerchantCategory.checkMerchantCategoryConfig(txtMer_Catg_ID.Text, txtDesc.Text))
                        {
                            ShowMsgC(objMerchantCategory.ManipulateMerchantCategoryConfiguration(txtMer_Catg_ID.Text, txtDesc.Text, "Update", ViewState["KeyValue"].ToString(), "P", ddlReason.SelectedValue, string.Empty));
                            objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                            ClearAllC();
                        }
                        else
                        {
                            txtDesc.Text = "";
                            lblMerchantVal.Visible = true;
                            ViewState["Save_Flag"] = "Update";
                            ViewState["Save_FlagFin"] = 2;
                            lblMerchantVal.Text = "Merchant Details Already Exist";
                            lblMerchantVal.ForeColor = Color.Red;
                        }
                    }
                }

                else if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "")
                    {
                        ViewState["Save_Flag"] = "Insert";
                    }
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if (!objMerchantCategory.checkMerchantCategoryConfig(txtMer_Catg_ID.Text, txtDesc.Text))
                        {
                            ShowMsgC(objMerchantCategory.ManipulateMerchantCategoryConfiguration(txtMer_Catg_ID.Text, txtDesc.Text, "Insert","", "A", ddlReason.SelectedValue, string.Empty));
                            objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                            ClearAllC();
                            btnNewC.Visible = true;
                            btnCancelC.Visible = true;
                            btnSaveC.Visible = false;
                        }
                        else
                        {
                            txtDesc.Text = "";
                            ViewState["Save_Flag"] = "Insert";
                            ViewState["Save_FlagFin"] = 1;
                            lblMerchantVal.Visible = true;
                            lblMerchantVal.Text = "Merchant Details Already Exist";
                            lblMerchantVal.ForeColor = Color.Red;
                        }
                    }

                    else if (ViewState["Save_Flag"].ToString() == "Update")
                    {
                        if (!objMerchantCategory.checkMerchantCategoryConfig(txtMer_Catg_ID.Text, txtDesc.Text))
                        {
                        ShowMsgC(objMerchantCategory.ManipulateMerchantCategoryConfiguration(txtMer_Catg_ID.Text, txtDesc.Text, "Update", ViewState["KeyValue"].ToString(), "A", ddlReason.SelectedValue, string.Empty));
                        objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                        ClearAllC();
                        btnNewC.Visible = true;
                        btnCancelC.Visible = true;
                        btnSaveC.Visible = false;
                        btnDeleteC.Visible = false;
                        btnEditC.Visible = false;
                         }
                        else
                        {
                            txtDesc.Text = "";
                            lblMerchantVal.Visible = true;
                            ViewState["Save_Flag"] = "Update";
                            ViewState["Save_FlagFin"] = 2;
                            lblMerchantVal.Text = "Merchant Details Already Exist";
                            lblMerchantVal.ForeColor = Color.Red;
                        }
                    }
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    if (ViewState["DelFlag"].ToString() == "P")
                    {
                        ShowMsgC(objMerchantCategory.ManipulateMerchantCategoryConfiguration(txtMer_Catg_ID.Text, txtDesc.Text, "Delete", ViewState["KeyValue"].ToString(), "A", ddlReason.SelectedValue, string.Empty));
                        objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                    }
                    else
                    {
                        ShowMsgC(objMerchantCategory.ManipulateMerchantCategoryConfiguration(txtMer_Catg_ID.Text, txtDesc.Text, "Update", ViewState["KeyValue"].ToString(), "A", ddlReason.SelectedValue, string.Empty));
                        objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                        btnSaveC.Text = "Authorize";
                        btnDeleteC.Text = "De-Authorize";
                        btnNewC.Visible = false;
                        txtDesc.Text = "";
                        txtMer_Catg_ID.Text = "";
                        btnSaveC.Visible = true;
                        btnDeleteC.Visible = true;
                        
                        

                    }
                }
                else
                {
                    ShowMsgC(objMerchantCategory.ManipulateMerchantCategoryConfiguration(txtMer_Catg_ID.Text, txtDesc.Text,  "Insert", string.Empty, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text));
                    objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                    ClearAllC();
                }
                
            }
            catch (Exception Ex)
            {
                ShowMsgC(Ex.Message);
            }
        }
        
        protected void btnDeleteC_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["Mode"].ToString() == "C")
                {
                    lblReason.Visible = true;
                    ddlReason.Visible = true;
                    ddlReason.Enabled = true;
                    txtRemarks.ReadOnly = false;
                    txtRemarks.Enabled = true;
                    txtRemarks.Visible = true;
                    lblRemarks.Visible = true;
                    if (ddlReason.SelectedItem.Text == "--Select--" && txtRemarks.Text == "")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Enter Remark and select Reasoncode');", true);
                        return;
                    }
                    else
                    {
                        CheckmerCateory();
                        if (ViewState["DelFlag"].ToString() == "P")
                        {
                            ShowMsgC(objMerchantCategory.ManipulateMerchantCategoryConfiguration(string.Empty, string.Empty, "Delete", ViewState["KeyValue"].ToString(), "R", ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim()));
                        }
                        else
                        {
                            if(CheckmerchantCategory == "AlreadyRecord")
                            {
                                //UR=Upadte Reject
                                ShowMsgC(objMerchantCategory.ManipulateMerchantCategoryConfiguration(string.Empty, string.Empty, "Update", ViewState["KeyValue"].ToString(), "UR", ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim()));
                            }
                            else if(CheckmerchantCategory == "NoRecord")
                            {
                                //IR=Insert Reject
                                ShowMsgC(objMerchantCategory.ManipulateMerchantCategoryConfiguration(string.Empty, string.Empty, "Update", ViewState["KeyValue"].ToString(), "IR", ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim()));
                            }      
                        }
                        objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                        ClearAllC();
                        btnSaveC.Text = "Authorize";
                        btnSaveC.Visible = true;
                        btnDeleteC.Visible = true;
                        btnDeleteC.Text = "De-Authorize";
                        btnNewC.Visible = false;
                        btnCancelC.Visible = false;
                    }
                }

                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsgC(objMerchantCategory.ManipulateMerchantCategoryConfiguration(string.Empty, string.Empty,  "Delete",  ViewState["KeyValue"].ToString(),  "A", HReason.Value, HRemarks.Value));
                    objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                    ClearAllC();
                    btnNewC.Visible = true;
                    btnCancelC.Visible = true;
                    btnSaveC.Visible = false;
                    btnDeleteC.Visible = false;
                    btnEditC.Visible = false;
                }

                else if (Session["Mode"].ToString() == "M")
                {
                    ShowMsgC(objMerchantCategory.ManipulateMerchantCategoryConfiguration(string.Empty, string.Empty,  "Delete",  ViewState["KeyValue"].ToString(),  ApproveRejectStatus, HReason.Value, HRemarks.Value));
                    objMerchantCategory.GridPopulation(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                    ClearAllC();
                }
            }

                     //ShowMsgC(objBin.ManipulateBinConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtBinID.Text, ddlCardType.SelectedValue, "Delete", ViewState["KeyValue"].ToString(),ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim()));
            //objBin.GridPopulation(grvBin, ddlFinName.SelectedValue);
            //clearAll();
            //lblReason.Visible = false;
            //ddlReason.Visible = false;
            //lblRemark.Visible = false;
            //txtRemarks.Visible = false;
            //txtRemarks.Text = string.Empty;
            //ddlReason.SelectedValue = "0";


            catch (Exception ex)
            {
                objMerchantCategory.Write("Error Catched: On Deleting the Institution,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objMerchantCategory.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Details", ex.Message.ToString());
            }
        }
        private void ShowMsgC(string Msg)
        {
            lblMerchantVal.Visible = true;
            if (Msg.Contains("^")) { lblMerchantVal.ForeColor = System.Drawing.Color.Red; }
            else { lblMerchantVal.ForeColor = System.Drawing.Color.Green; }
            if (Session["Mode"].ToString() == "M")
            {
                lblMerchantVal.Text = Msg.ToString().Replace("^", "");
            }
            else if (Session["Mode"].ToString() == "C")
            {
                if (ddlReason.SelectedValue == "0")
                { lblMerchantVal.Text = Msg.ToString().Replace("^", ""); }
                else
                { lblMerchantVal.Text = Msg.ToString().Replace("^", ""); }
            }
            else
            { lblMerchantVal.Text = Msg.ToString().Replace("^", ""); }
        }
        protected void btnCancelC_Click(object sender, EventArgs e)
        {
            
                Response.Redirect("Recon.aspx", false);
            
        }
        protected void txtMerID_TextChanged(object sender, EventArgs e)
        {
            if (!objMerchant.checkMerchantidConfig(HttpContext.Current.Session["FinID"].ToString(), txtMerID.Text))
            {
                txtMerID.Text = "";
                lblMerchantVal.Visible = true;
                lblMerchantVal.Text = "Merchant  Details already exist";
                lblMerchantVal.ForeColor = Color.Red;

            }
            else
            {
                lblMerchantVal.Text = "";
                lblMerchantVal.Visible = false;
            }
        }
        protected void txtPosMachinId_TextChanged(object sender, EventArgs e)
        {
            if (!objMerchant.checkMerchantPOSIDConfig(HttpContext.Current.Session["FinID"].ToString(), txtPosMachinId.Text))
            {
                txtPosMachinId.Text = "";
                lblMerchantVal.Visible = true;
                lblMerchantVal.Text = "Pos Machine ID already exist";
                lblMerchantVal.ForeColor = Color.Red;

            }
            else
            {
                lblMerchantVal.Text = "";
                lblMerchantVal.Visible = false;
            }
        }
        protected void txtMer_Catg_ID_TextChanged(object sender, EventArgs e)
        {
            if (!objMerchantCategory.checkMerchantCategoryIDConfig(txtMer_Catg_ID.Text))
            {
                lblMerchantVal.Text = "";
                lblMerchantVal.Visible = false;
                txtDesc.Focus();

            }
            else
            {
                txtMer_Catg_ID.Text = "";
                lblMerchantVal.Visible = true;
                lblMerchantVal.Text = "Merchant Category Details already exist";
                lblMerchantVal.ForeColor = Color.Red;

            }
        }
        protected void txtDesc_TextChanged(object sender, EventArgs e)
        {
            //if (!objMerchantCategory.checkMerchantCategoryConfig(txtMer_Catg_ID.Text, txtDesc.Text))
            //{
            //    lblMerchantVal.Text = "";
            //    lblMerchantVal.Visible = false;
            //    btnSaveC.Focus();

            //}
            //else
            //{
            //    txtDesc.Text = "";
            //    lblMerchantVal.Visible = true;
            //    lblMerchantVal.Text = "Merchant Category Details already exist";
            //    lblMerchantVal.ForeColor = Color.Red;
            //}
        }
        public void Checkmerposid()
        {
            if (!objMerchant.checkMerchantPOSConfig(HttpContext.Current.Session["FinID"].ToString(), ViewState["KeyValue"].ToString()))
            {
                CheckmerchantPOSid = "AlreadyRecord";
            }
            else
            {
                CheckmerchantPOSid = "NoRecord";
            }
        }
        public void Checkmerid()
        {
            if (!objMerchant.checkMerchantSNOConfig(HttpContext.Current.Session["FinID"].ToString(), ViewState["KeyValue"].ToString()))
            {
                Checkmerchantid = "AlreadyRecord";
            }
            else
            {
                Checkmerchantid = "NoRecord";
            }
        }
        public void CheckmerCateory()
        {

            if (!objMerchantCategory.checkMerchantCategorySNOConfig(HttpContext.Current.Session["FinID"].ToString(), ViewState["KeyValue"].ToString()))
            {
                CheckmerchantCategory = "NoRecord";
            }
            else
            {          
                CheckmerchantCategory = "AlreadyRecord";
            }
        }

        public void checkdesc()
        {
           
            if (!objMerchantCategory.checkMerchantCategoryConfig(txtMer_Catg_ID.Text, txtDesc.Text))
            {
                CheckmerchantCategoryDescription = "NoRecord";

            }
            else
            {
                CheckmerchantCategoryDescription = "AlreadyRecord";
                txtDesc.Text = "";
                lblMerchantVal.Visible = true;
                lblMerchantVal.Text = "Merchant Category Details already exist";
                lblMerchantVal.ForeColor = Color.Red;
            }
        }
        protected void Btnexport_Click(object sender, EventArgs e)
        {
            char quates = '\'';
            Response.ClearContent();
            Response.Buffer = true;
            DataTable dt = new DataTable();
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "POSConfiguration" + ".xls" + "\""));
            Response.ContentType = "application/ms-excel";
            dt = objMerchant.GetPOSIDDetails(grvPosID, HttpContext.Current.Session["FinID"].ToString());
            string str = string.Empty;
            foreach (DataColumn dtcol in dt.Columns)
            {
                Response.Write(str + dtcol.ColumnName);
                str = "\t";
            }
            Response.Write("\n");
            foreach (DataRow dr in dt.Rows)
            {
                str = "";
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    Response.Write(str + quates.ToString().Trim() + Convert.ToString(dr[j]));
                    str = "\t";
                }
                Response.Write("\n");
            }
            Response.End();
        }
        protected void MerchantBtnexport_Click(object sender, EventArgs e)
        {
            char quates = '\'';
            Response.ClearContent();
            Response.Buffer = true;
            DataTable dt = new DataTable();
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "MerchantConfiguration" + ".xls" + "\""));
            Response.ContentType = "application/ms-excel";
            dt = objMerchant.GetMerchantDetails(grvPosID, HttpContext.Current.Session["FinID"].ToString());
            string str = string.Empty;
            foreach (DataColumn dtcol in dt.Columns)
            {
                Response.Write(str + dtcol.ColumnName);
                str = "\t";
            }
            Response.Write("\n");
            foreach (DataRow dr in dt.Rows)
            {
                str = "";
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    Response.Write(str + quates.ToString().Trim() + Convert.ToString(dr[j]));
                    str = "\t";
                }
                Response.Write("\n");
            }
            Response.End();
        }
        
    }

}