using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;

namespace StarRecon
{
    public partial class Config_ATMErrorCode : System.Web.UI.Page
    {
        private string ScreenName = "ATM Errorcode Configuration Page";
        BL_Config_ATMErrorCode objATMErrorCode = new BL_Config_ATMErrorCode();
        string Msg = string.Empty;
        string PageName = "ATM Errorcode Configuration Page";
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
                    string group_type = string.Empty;
                    objATMErrorCode.BindFinancialWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, true);
                    objATMErrorCode.GridPopulation(grvATMErrorCodeConfig, ddlFinName.SelectedValue);
                    objATMErrorCode.BindReasonCode(ddlReason, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                    //POPULATE TERMINALMAKE
                    objATMErrorCode.BindTerminalType(ddlEJType, HttpContext.Current.Session["FinID"].ToString(), PageName);
                    objATMErrorCode.Write("ErrConfig:- Call the Function BindTerminalType(),", Session["LogFileName"].ToString());
                    //btnEnable("PAGE");
                    if (HttpContext.Current.Session["MODE"].ToString() == "C")
                    {
                        btnNew.Visible = false;
                        btnEdit.Visible = false;
                        btnSave.Visible = true;
                        btnSave.Visible = true;
                        btnDelete.Visible = false;
                        btnCancel.Text = "Decline";
                        btnSave.Text = "Authorize";
                        txtFinID.Enabled = false;
                        ddlEJType.Enabled = false;
                        txtErrCode.Enabled = false;
                        txtErrCategory.Enabled = false;
                        txtErrDesc.Enabled = false;
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        lblRemarks.Visible = false;
                        txtRemarks.Visible = false;
                    }
                    else
                    {
                        btnNew.Visible = true;
                        btnEdit.Visible = false;
                        btnSave.Visible = false;
                        btnDelete.Visible = false;
                        ddlFinName.Enabled = false;
                        txtFinID.Enabled = false;
                        ddlEJType.Enabled = false;
                        txtErrCode.Enabled = false;
                        txtErrCategory.Enabled = false;
                        txtErrDesc.Enabled = false;
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        lblRemarks.Visible = false;
                        txtRemarks.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objATMErrorCode.Write("ExConfig -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    //lblATMErrorCodeVal.Text = ex.Message;
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlFinName.SelectedValue != "0")
            {
                grvATMErrorCodeConfig.Enabled = true;
                grvATMErrorCodeConfig.SelectedIndex = -1;
                //objBin.BindEntityForBin(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
            }
            grvATMErrorCodeConfig.Visible = true;
            objATMErrorCode.GridPopulation(grvATMErrorCodeConfig, ddlFinName.SelectedValue);
        }
        void lockTextBoxes()
        {
            ddlFinName.Enabled = false;
            ddlEJType.Enabled = false;
            txtErrCode.Enabled = false;
            txtErrCategory.Enabled = false;
            txtErrDesc.Enabled = false;
            txtErrCode.ReadOnly = true;
            txtErrCategory.ReadOnly = true;
            txtErrDesc.ReadOnly = true;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
        }
        void unlockTextBoxes()
        {
            ddlEJType.Enabled = true;
            txtErrCode.Enabled = true;
            txtErrCategory.Enabled = true;
            txtErrDesc.Enabled = true;
            txtErrCode.ReadOnly = false;
            txtErrCategory.ReadOnly = false;
            txtErrDesc.ReadOnly = false;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
        }
        private void btnEnable(string btnName)
        {
            btnName = btnName.ToUpper();
            if ("PAGE" == btnName)
            {
                btnNew.Visible = true;
                btnNew.Enabled = true;

                btnEdit.Visible = false;
                btnEdit.Enabled = false;

                btnSave.Visible = false;
                btnSave.Enabled = false;

                btnDelete.Visible = false;
                btnDelete.Enabled = false;

                btnCancel.Visible = true;
                btnCancel.Enabled = true;

                btnNew.Focus();
                ddlEJType.SelectedIndex = 0;
                ddlEJType.Enabled = false;
                grvATMErrorCodeConfig.Enabled = true;
                ViewState["Save_Flag"] = "";
                ViewState["ERR_ID"] = "";
                txtErrCode.Enabled = false;
            }
            else if ("NEW" == btnName)
            {
                btnNew.Visible = false;
                btnNew.Enabled = false;

                btnEdit.Visible = false;
                btnEdit.Enabled = false;

                btnSave.Visible = true;
                btnSave.Enabled = true;

                btnDelete.Visible = false;
                btnDelete.Enabled = false;

                btnCancel.Visible = true;
                btnCancel.Enabled = true;

                ddlEJType.Focus();
                ddlEJType.Enabled = true;
                ddlEJType.SelectedIndex = 0;
                ViewState["Save_Flag"] = "1";
                ViewState["ERR_ID"] = "";
                txtErrCode.Enabled = true;
            }
            else if ("EDIT" == btnName)
            {
                btnNew.Visible = false;
                btnNew.Enabled = false;

                btnEdit.Visible = false;
                btnEdit.Enabled = false;

                btnSave.Visible = true;
                btnSave.Enabled = true;

                btnDelete.Visible = false;
                btnDelete.Enabled = false;

                btnCancel.Visible = true;
                btnCancel.Enabled = true;

                txtErrCategory.Focus();
                ddlEJType.Enabled = false;
                ViewState["Save_Flag"] = "2";
                txtErrCode.Enabled = false;
            }
            else if ("DELETE" == btnName)
            {
                btnNew.Visible = true;
                btnNew.Enabled = true;

                btnEdit.Visible = false;
                btnEdit.Enabled = false;

                btnSave.Visible = false;
                btnSave.Enabled = false;

                btnDelete.Visible = false;
                btnDelete.Enabled = false;

                btnCancel.Visible = true;
                btnCancel.Enabled = true;

                btnNew.Focus();
                ddlEJType.Enabled = false;
                ddlEJType.SelectedIndex = 0;
                ViewState["Save_Flag"] = "";
                txtErrCode.Enabled = false;
                //ViewState["ERR_ID"] = "";
            }
            else if ("SAVE" == btnName)
            {
                btnNew.Visible = true;
                btnNew.Enabled = true;

                btnEdit.Visible = false;
                btnEdit.Enabled = false;

                btnSave.Visible = false;
                btnSave.Enabled = false;

                btnDelete.Visible = false;
                btnDelete.Enabled = false;

                btnCancel.Visible = true;
                btnCancel.Enabled = true;

                btnNew.Focus();
                ddlEJType.Enabled = false;
                ddlEJType.SelectedIndex = 0;
                ViewState["Save_Flag"] = "";
                ViewState["ERR_ID"] = "";
                txtErrCode.Enabled = false;
            }
            else if ("CANCEL" == btnName)
            {
                btnNew.Visible = true;
                btnNew.Enabled = true;

                btnEdit.Visible = false;
                btnEdit.Enabled = false;

                btnSave.Visible = false;
                btnSave.Enabled = false;

                btnDelete.Visible = false;
                btnDelete.Enabled = false;

                btnCancel.Visible = true;
                btnCancel.Enabled = true;

                btnNew.Focus();
                ddlEJType.Enabled = false;
                ddlEJType.SelectedIndex = 0;
                ViewState["Save_Flag"] = "";
                ViewState["ERR_ID"] = "";
                txtErrCode.Enabled = false;
            }
            else if ("GRID" == btnName)
            {
                btnNew.Visible = false;
                btnNew.Enabled = false;

                btnEdit.Visible = true;
                btnEdit.Enabled = true;

                btnSave.Visible = false;
                btnSave.Enabled = false;

                btnDelete.Visible = true;
                btnDelete.Enabled = true;

                btnCancel.Visible = true;
                btnCancel.Enabled = true;
                txtErrCode.Enabled = false;
                btnEdit.Focus();
                ViewState["Save_Flag"] = "";
            }
        }
        private void clearAll()
        {
            lockTextBoxes();
            objATMErrorCode.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                txtFinID.Text = string.Empty;
                ddlEJType.Enabled = true;
                txtErrCode.Text = string.Empty;
                txtErrCategory.Text = string.Empty;
                txtErrDesc.Text = string.Empty;
                lblFinID.Visible = false;
                txtFinID.Visible = false;
                btnNew.Visible = false;
                btnEdit.Visible = false;
                btnSave.Visible = true;
                btnDelete.Visible = false;
                btnSave.Text = "Authorize";
                btnSave.Enabled = false;
                btnCancel.Visible = true;
                btnCancel.Text = "Decline";
                btnCancel.Enabled = false;
                grvATMErrorCodeConfig.Enabled = true;
                grvATMErrorCodeConfig.SelectedIndex = -1;
            }
            else if (HttpContext.Current.Session["MODE"].ToString() == "M")
            {
                ddlEJType.Focus();
                txtFinID.Text = string.Empty;
                ddlEJType.Enabled = false;
                ddlEJType.SelectedIndex = -1;
                txtErrCode.Text = string.Empty;
                txtErrCategory.Text = string.Empty;
                txtErrDesc.Text = string.Empty;
                lblFinID.Visible = false;
                txtFinID.Visible = false;
                btnNew.Visible = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;
                grvATMErrorCodeConfig.Enabled = true;
                grvATMErrorCodeConfig.SelectedIndex = -1;
            }
            else
            {
                btnNew.Visible = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;
                grvATMErrorCodeConfig.Enabled = true;
                grvATMErrorCodeConfig.SelectedIndex = -1;
                //ddlFinName.SelectedValue = "0";
                txtErrCode.Text = "";
                txtErrCategory.Text = "";
                txtErrDesc.Text = "";
            }
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {          
            objATMErrorCode.Write("ATMErrConfig: New Button Click Start", Session["LogFileName"].ToString());
            clearAll();
            objATMErrorCode.AuditTrail("Config_ATMErrorCode.aspx", "New Button ClearAll Function End");
            objATMErrorCode.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());
            objATMErrorCode.AuditTrail("Config_ATMErrorCode.aspx", "New Button unlockTextBoxes() Function Start");
            unlockTextBoxes();
            objATMErrorCode.AuditTrail("Config_ATMErrorCode.aspx", "New Button unlockTextBoxes() Function End");
            objATMErrorCode.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            ddlEJType.Focus();
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
            grvATMErrorCodeConfig.Enabled = false;
            //ViewState["Save_Flag"] = "";
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnDelete.Visible = false;
            //ViewState["Save_Flag"] = "Insert";
            ViewState["Save_FlagFin"] = 1;
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            //objATMErrorCode.Write("ATMErrConfig: Edit Button Click Start,", Session["LogFileName"].ToString());
            //ViewState["Save_Flag"] = "";
            //unlockTextBoxes();
            //txtErrCode.Enabled = true;
            //ddlFinName.Enabled = false;
            //btnEnable("EDIT");
            //ViewState["Save_Flag"] = "Update";
            //objATMErrorCode.Write("ATMErrConfig: Edit Button Click End,", Session["LogFileName"].ToString());

            //int Save_Flag = 0;
            objATMErrorCode.AuditTrail("Config_GroupConfiguration.aspx", "Edit Button unlockTextBoxes() Function Start");
            unlockTextBoxes();
            objATMErrorCode.AuditTrail("Config_GroupConfiguration.aspx", "Edit Button unlockTextBoxes() Function End");
            objATMErrorCode.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            grvATMErrorCodeConfig.Enabled = false;
            btnNew.Visible = false;
            btnDelete.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnCancel.Enabled = true;
            ddlEJType.Enabled = true;
            txtErrCode.Enabled = true;
            txtErrCategory.Enabled = true;
            txtErrDesc.Enabled = true;
            //ViewState["Save_Flag"] = "";
            //ViewState["Save_Flag"] = "Update";
            ViewState["Save_FlagFin"] = 2;
            objATMErrorCode.Write("Call the ViewState Function for saveflag in Edit Button,", Session["LogFileName"].ToString());
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                //Msg = objATMErrorCode.ManipulateATMErrorCodeConfiguration(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Delete", ViewState["KeyValue"].ToString());
                //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);
                //objATMErrorCode.GridPopulation(grvATMErrorCodeConfig, ddlFinName.SelectedValue.ToString());
                //clearAll();

                if (HttpContext.Current.Session["MODE"].ToString() == "D")
                {
                    ShowMsg(objATMErrorCode.ManipulateATMErrorCodeConfiguration(string.Empty, string.Empty, string.Empty,string.Empty,string.Empty, "Delete", ViewState["KeyValue"].ToString(), ApproveRejectStatus, HReason.Value, HRemarks.Value));
                    if (ApproveRejectStatus == "D")
                    {
                        lblATMErrorCodeVal.Text = "ATMError Code Details Deleted Successfully";
                        lblATMErrorCodeVal.ForeColor = System.Drawing.Color.Red;
                    }
                    objATMErrorCode.GridPopulation(grvATMErrorCodeConfig, ddlFinName.SelectedValue.ToString());
                    clearAll();
                    lockTextBoxes();
                }
            }
            catch (Exception ex)
            {
                objATMErrorCode.Write("Error Catched: On Deleting the ATMErrorCode Config,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objATMErrorCode.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Group Configuration", ex.Message.ToString());
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            //btnEnable("CANCEL");
            //clearAll();
            //ddlFinName.Enabled = false;
            //btnNew.Enabled = true;
            ////grvATMErrorCodeConfig.Visible = false;
            //objATMErrorCode.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());

            objATMErrorCode.AuditTrail("Config_ATMErrorCodeConfiguration.aspx", "Cancel Button ClearAll Function Start");
            if (Session["MODE"].ToString() == "C")
            {
                btnCancel.Visible = true;
                btnCancel.Text = "Decline";
                ApproveRejectStatus = "R";

                //if (ddlReason.SelectedValue == "0" && txtRemarks.Text == "")
                if (ddlReason.SelectedItem.Text == "--Select--" && txtRemarks.Text == string.Empty)
                {
                    ddlReason.Visible = true;
                    lblReason.Visible = true;
                    lblRemarks.Visible = true;
                    txtRemarks.Visible = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Reason & Remarks');", true);
                    //lblATMErrorCodeVal.Text = "Please Select Reason & Remarks";
                    return;
                }
                else
                {
                    //ShowMsg(objGroup.ManipulateGroupConfiguration(txtFinID.Text, txtFinName.Text.Trim().ToUpper(), txtFinDesc.Text.Trim().ToUpper(), "Update", ddlPartentFinId.SelectedValue, ApproveRejectStatus, HReason.Value, HRemarks.Value));
                    //ShowMsg(objATMErrorCode.ManipulateATMErrorCodeConfiguration(HttpContext.Current.Session["FinID"].ToString(), ddlEJType.SelectedItem.ToString(), txtErrCode.Text, txtErrCategory.Text, txtErrDesc.Text, "Update", ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedItem.ToString(), txtRemarks.Text));
                    Msg = objATMErrorCode.ManipulateATMErrorCodeConfiguration(HttpContext.Current.Session["FinID"].ToString(), ddlEJType.SelectedItem.ToString(), txtErrCode.Text, txtErrCategory.Text, txtErrDesc.Text, "Delete", ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedItem.ToString(), txtRemarks.Text);
                    if (ApproveRejectStatus == "R")
                    {
                        lblATMErrorCodeVal.Text = "ATM Errorcode Details has been Rejected";
                        lblATMErrorCodeVal.ForeColor = System.Drawing.Color.Red;
                    }
                    btnNew.Visible = false;
                    btnSave.Visible = true;
                    btnSave.Enabled = true;
                    btnCancel.Visible = true;
                    btnCancel.Enabled = true;
                }
            }
            ddlReason.SelectedIndex = -1;
            txtRemarks.Text = string.Empty;
            clearAll();
            lockTextBoxes();
            objATMErrorCode.AuditTrail("Config_GroupConfiguration.aspx", "Cancel Button ClearAll Function End");
            objATMErrorCode.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());
            objATMErrorCode.GridPopulation(grvATMErrorCodeConfig, ddlFinName.SelectedValue.ToString());
        }
        protected void grvATMErrorCodeConfig_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblATMErrorCodeVal.Text = "";
            string getFinID = "";
            getFinID = Session["FinID"].ToString();
            objATMErrorCode.AuditTrail("Config_ATMErrorCodeConfiguration.aspx", "Cancel Button lockTextBoxes() Function Start");
            lockTextBoxes();
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                btnNew.Visible = false;
                btnEdit.Visible = false;
                btnSave.Visible = true;
                btnSave.Text = "Authorize";
                btnDelete.Visible = false;
                btnCancel.Visible = true;
                btnCancel.Enabled = true;
                btnCancel.Text = "Decline";
                lblReason.Visible = false;
                ddlReason.Visible = false;
                lblRemarks.Visible = false;
                txtRemarks.Visible = false;
            }
            else
            {
                btnNew.Visible = false;
                btnEdit.Visible = true;
                btnSave.Visible = false;
                btnCancel.Enabled = true;
                //btnDelete.Visible = true;
                lblFinID.Visible = false;
                txtFinID.Visible = false;
                lblReason.Visible = false;
                ddlReason.Visible = false;
                lblRemarks.Visible = false;
                txtRemarks.Visible = false;
            }

            ddlFinName.ClearSelection();
            ddlFinName.Items.FindByText(grvATMErrorCodeConfig.Rows[grvATMErrorCodeConfig.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
            ddlEJType.ClearSelection();
            ddlEJType.Items.FindByText(grvATMErrorCodeConfig.Rows[grvATMErrorCodeConfig.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "")).Selected = true;
            txtErrCode.Text = grvATMErrorCodeConfig.Rows[grvATMErrorCodeConfig.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
            txtErrCategory.Text = grvATMErrorCodeConfig.Rows[grvATMErrorCodeConfig.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
            txtErrDesc.Text = grvATMErrorCodeConfig.Rows[grvATMErrorCodeConfig.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
            //ViewState["ERR_ID"] = grvATMErrorCodeConfig.Rows[grvATMErrorCodeConfig.SelectedIndex].Cells[5].Text.Trim();
            ViewState["KeyValue"] = grvATMErrorCodeConfig.Rows[grvATMErrorCodeConfig.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
            objATMErrorCode.Write("ATMErrorCodeConfig:- On grvATMErrorCodeConfig_SelectedIndexChanged Showed the Exception Details in the corresponding Controls,'" + ddlFinName.SelectedItem.Text + "','" + ddlEJType.SelectedItem.Text + "','" + txtErrCode.Text + "','" + txtErrCategory.Text + "','" + txtErrDesc.Text + "'", Session["LogFileName"].ToString());
            ////btnEnable("GRID");
            //ddlFinName.Enabled = false;
            //ddlEJType.Enabled = false;
        }
        protected void grvATMErrorCodeConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //e.Row.Cells[5].Style.Add("display", "none");
            if (e.Row.RowType == DataControlRowType.Header)
            {
            }
            if (Session["MODE"].ToString() == "M")
            {
                //e.Row.Cells[7].Style.Add("display", "none");
                //e.Row.Cells[8].Style.Add("display", "none");
                //e.Row.Cells[9].Style.Add("display", "none");
                //e.Row.Cells[10].Style.Add("display", "none");
            }
            else if (Session["MODE"].ToString() == "C")
            {
                //e.Row.Cells[9].Style.Add("display", "none");
                //e.Row.Cells[10].Style.Add("display", "none");
            }
            else if (Session["MODE"].ToString() == "D")
            {
                e.Row.Cells[6].Style.Add("display", "none");
                e.Row.Cells[7].Style.Add("display", "none");
                e.Row.Cells[8].Style.Add("display", "none");
                e.Row.Cells[9].Style.Add("display", "none");
                e.Row.Cells[10].Style.Add("display", "none");
                e.Row.Cells[11].Style.Add("display", "none");
                e.Row.Cells[12].Style.Add("display", "none");

            }
            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    DropDownList ddl = (DropDownList)e.Row.FindControl("ddlReason");
            //    objATMErrorCode.BindReasonCode(ddl, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
            //    //if(HttpContext.Current.Session["UserGroup"].ToString()=="2")
            //    //    ddl.SelectedIndexChanged += new EventHandler(ddl_SelectedIndexChanged);
            //    // TextBox tb = (TextBox)e.Row.FindControl("txtRemarks");
            //}
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                int Save_FlagFin = 0;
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
                if (Save_FlagFin == 1)
                {
                    objATMErrorCode.AuditTrail("Config_ATMErrorCodeConfiguration.aspx", "Save Button checkGroupConfig() Function Start for Insert");
                    if (!objATMErrorCode.checkATMErrorCodeConfig(HttpContext.Current.Session["FinID"].ToString(), txtErrCode.Text, txtErrCategory.Text))
                    {
                        if (Session["MODE"].ToString() == "M")
                            ApproveRejectStatus = "P";
                        if (Session["MODE"].ToString() == "D")
                            ApproveRejectStatus = "D";
                        objATMErrorCode.AuditTrail("Config_ATMErrorCodeConfiguration.aspx", "Save Button ManipulateGroupConfiguration() Function Start for Insert");
                        Msg = objATMErrorCode.ManipulateATMErrorCodeConfiguration(HttpContext.Current.Session["FinID"].ToString(), ddlEJType.SelectedItem.ToString(),txtErrCode.Text,txtErrCategory.Text,txtErrDesc.Text, "Insert", string.Empty, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text);
                        if (ApproveRejectStatus == "D")
                        {
                            lblATMErrorCodeVal.Text = "ATM Error Code Details Inserted Successfully";
                            lblATMErrorCodeVal.ForeColor = System.Drawing.Color.Green;
                        }
                        if (ApproveRejectStatus == "P")
                        {
                            lblATMErrorCodeVal.Text = "ATM Error Code Details yet to Authorize";
                            lblATMErrorCodeVal.ForeColor = System.Drawing.Color.Green;
                        }
                        objATMErrorCode.AuditTrail("Config_ATMErrorCodeConfiguration.aspx", "Save Button ManipulateGroupConfiguration() Function End for Insert");
                        lockTextBoxes();
                        clearAll();
                    }
                    else
                    {
                        //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('ATM ErrorCode details is already Exists ');", true);
                        lblATMErrorCodeVal.Text = "ATM ErrorCode details is already Exists...";
                        lblATMErrorCodeVal.ForeColor = System.Drawing.Color.Red;
                    }
                    clearAll();
                }
                if (Save_FlagFin == 2)
                {
                    objATMErrorCode.AuditTrail("Config_ATMErrorCodeConfiguration.aspx", "Save Button checkGroupConfig() Function Start  for Update");
                    if (!objATMErrorCode.checkATMErrorCodeConfig(HttpContext.Current.Session["FinID"].ToString(), txtErrCode.Text, txtErrCategory.Text))
                    {
                        if (Session["MODE"].ToString() == "M")
                            ApproveRejectStatus = "P";
                        if (Session["MODE"].ToString() == "D")
                            ApproveRejectStatus = "D";
                        objATMErrorCode.AuditTrail("Config_ATMErrorCodeConfiguration.aspx", "Save Button ManipulateGroupConfiguration() Function Start for Update");
                        Msg = objATMErrorCode.ManipulateATMErrorCodeConfiguration(HttpContext.Current.Session["FinID"].ToString(), ddlEJType.SelectedItem.ToString(), txtErrCode.Text, txtErrCategory.Text, txtErrDesc.Text, "Update", ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text);
                        lockTextBoxes();
                        clearAll();
                        if (ApproveRejectStatus == "D")
                        {
                            lblATMErrorCodeVal.Text = "ATM Error Code Details Updated Successfully";
                            lblATMErrorCodeVal.ForeColor = System.Drawing.Color.Green;
                            btnNew.Visible = true;
                            btnCancel.Enabled = true;
                            btnSave.Enabled = false;
                            btnSave.Visible = false;
                        }
                        if (ApproveRejectStatus == "P")
                        {
                            lblATMErrorCodeVal.Text = "ATM Error Code Detail Yet to Authorize";
                            lblATMErrorCodeVal.ForeColor = System.Drawing.Color.Green;
                            btnNew.Visible = true;
                            btnCancel.Enabled = true;
                            btnSave.Enabled = false;
                            btnSave.Visible = false;
                        }
                        if (ApproveRejectStatus == "A")
                        {
                            lblATMErrorCodeVal.Text = "ATM Error Code Details Approved Successfully";
                            lblATMErrorCodeVal.ForeColor = System.Drawing.Color.Green;
                            btnNew.Visible = false;
                            btnCancel.Enabled = false;
                            btnSave.Enabled = true;
                            btnSave.Visible = true;
                        }
                        if (ApproveRejectStatus == "R")
                        {
                            lblATMErrorCodeVal.Text = "ATM Error Code Details has been Rejected";
                            lblATMErrorCodeVal.ForeColor = System.Drawing.Color.Red;
                            btnNew.Visible = true;
                            btnCancel.Enabled = true;
                            btnSave.Enabled = false;
                            btnSave.Visible = false;
                        }
                        objATMErrorCode.AuditTrail("Config_ATMErrorCodeConfiguration.aspx", "Save Button ManipulateGroupConfiguration() Function Start for Update");
                    }
                    else
                    {
                        //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('ATM ErrorCode details is already Exists ');", true);
                        lblATMErrorCodeVal.Text = "ATM ErrorCode details is already Exists";
                        lblATMErrorCodeVal.ForeColor = System.Drawing.Color.Red;
                    }
                }
                //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);
                objATMErrorCode.GridPopulation(grvATMErrorCodeConfig, ddlFinName.SelectedValue.ToString());
                //clearAll();
                //ClearAll();
                //==============================================================================
                //if (ViewState["Save_Flag"].ToString() == "Insert")
                //{
                //    objATMErrorCode.AuditTrail("Config_ATMErrorCode.aspx", "Save Button checkATMErrorcodeConfig() Function Start for Insert");
                //    if (!objATMErrorCode.checkATMErrorCodeConfig(ddlFinName.SelectedValue.ToString(), txtErrCategory.Text))
                //    {
                //        objATMErrorCode.AuditTrail("Config_ATMErrorCode.aspx", "Save Button ManipulateGroupConfiguration() Function Start for Insert");
                //        Msg = objATMErrorCode.ManipulateATMErrorCodeConfiguration(ddlFinName.SelectedValue.ToString(), ddlEJType.SelectedItem.Text, txtErrCode.Text, txtErrCategory.Text, txtErrDesc.Text, "Insert", string.Empty);
                //        objATMErrorCode.AuditTrail("Config_ATMErrorCode.aspx", "Save Button ManipulateGroupConfiguration() Function End for Insert");
                //    }
                //    else
                //    {
                //        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Group details is already Exists ');", true);
                //    }
                //}
                //else
                //{
                //    objATMErrorCode.AuditTrail("Config_ATMErrorCode.aspx", "Save Button checkATMErrorcodeConfig() Function Start  for Update");
                //    if (!objATMErrorCode.checkATMErrorCodeConfig(ddlFinName.SelectedValue.ToString(), txtErrCategory.Text))
                //    {
                //        objATMErrorCode.AuditTrail("Config_ATMErrorCode.aspx", "Save Button ManipulateGroupConfiguration() Function Start for Update");
                //        Msg = objATMErrorCode.ManipulateATMErrorCodeConfiguration(ddlFinName.SelectedValue.ToString(), ddlEJType.SelectedItem.Text, txtErrCode.Text, txtErrCategory.Text, txtErrDesc.Text, "Update", ViewState["KeyValue"].ToString());
                //        objATMErrorCode.AuditTrail("Config_ATMErrorCode.aspx", "Save Button ManipulateGroupConfiguration() Function Start for Update");
                //    }
                //    else
                //    {
                //        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('ATM ErrorCode details is already Exists ');", true);
                //    }
                //}
                //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);
                ////objATMErrorCode.GridPopulation(grvATMErrorCodeConfig, HttpContext.Current.Session["FinID"].ToString());
                //objATMErrorCode.GridPopulation(grvATMErrorCodeConfig, ddlFinName.SelectedValue.ToString());
                //clearAll();
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objATMErrorCode.Write("ATMErrorcodeConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                    //lblATMErrorCodeVal.Text = ex.Message;
                }
            }
        }
    }
}