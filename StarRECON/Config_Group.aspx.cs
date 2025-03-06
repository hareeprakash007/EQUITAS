using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;

namespace StarRecon
{
    public partial class Config_GroupConfiguration : System.Web.UI.Page
    {
        public string ScreenName = "Group Configuration Page";
        BL_Config_Group objGroup = new BL_Config_Group();
        string Msg = string.Empty;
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
                    lblDisputeVal.Text = "";
                    string group_type = string.Empty ;
                    objGroup.GridPopulation(grvGroupConfig, HttpContext.Current.Session["FinID"].ToString());
                    objGroup.BindReasonCode(ddlReason, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                    if (HttpContext.Current.Session["MODE"].ToString() == "C")
                    {
                        btnNew.Visible = false;
                        btnEdit.Visible = false;
                        btnSave.Visible = true;
                        btnSave.Visible = true;
                        btnCancel.Text = "De-Authorize";
                        btnSave.Text = "Authorize";
                        btnDelete.Visible = false;
                        txtFinID.Enabled = false;
                        txtGroupName.Enabled = false;
                        txtGroupDesc.Enabled = false;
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
                        txtFinID.Enabled = false;
                        txtGroupName.Enabled = false;
                        txtGroupDesc.Enabled = false;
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
                    objGroup.Write("ExConfig -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    //lblDisputeVal.Text = ex.Message;
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        void lockTextBoxes()
        {
            txtGroupName.Enabled = false;
            txtGroupDesc.Enabled = false;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
        }
        void unlockTextBoxes()
        {
            //txtGroupID.ReadOnly = false;
            txtGroupName.Enabled = true;
            txtGroupDesc.Enabled = true;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
        }
        public void Enable()
        {
            btnNew.Enabled = true;
            btnSave.Enabled = false;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
        }
        public void Disable()
        {
            btnNew.Enabled = false;
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
        }
        public void ClearAll()
        {
            lockTextBoxes();
            objGroup.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                txtFinID.Text = string.Empty;
                txtGroupName.Text = string.Empty;
                txtGroupDesc.Text = string.Empty;
                //ddlPartentFinId.SelectedValue = "";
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
                grvGroupConfig.Enabled = true;
                grvGroupConfig.SelectedIndex = -1;
            }
            else if (HttpContext.Current.Session["MODE"].ToString() == "M")
            {
                txtGroupName.Focus();
                txtFinID.Text = string.Empty;
                txtGroupName.Text = string.Empty;
                txtGroupDesc.Text = string.Empty;
                //ddlPartentFinId.SelectedValue = "";
                lblFinID.Visible = false;
                txtFinID.Visible = false;
                btnNew.Visible = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;
                grvGroupConfig.Enabled = true;
                grvGroupConfig.SelectedIndex = -1;
            }
            else
            {
                btnNew.Visible = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;
                txtGroupName.Text = "";
                txtGroupDesc.Text = "";
                grvGroupConfig.Enabled = true;
            }
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            objGroup.AuditTrail("Config_GroupConfiguration.aspx", "New Button ClearAll Function Start");
            ClearAll();
            objGroup.AuditTrail("Config_GroupConfiguration.aspx", "New Button ClearAll Function End");
            objGroup.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());
            objGroup.AuditTrail("Config_GroupConfiguration.aspx", "New Button unlockTextBoxes() Function Start");
            unlockTextBoxes();
            objGroup.AuditTrail("Config_GroupConfiguration.aspx", "New Button unlockTextBoxes() Function End");
            objGroup.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            txtGroupName.Focus();
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
            grvGroupConfig.Enabled = false;
            //ViewState["Save_Flag"] = "";
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnSave.Enabled = true;
            btnDelete.Visible = false;
            //ViewState["Save_Flag"] = "Insert";
            ViewState["Save_FlagFin"] = 1;
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            int Save_Flag = 2;
            objGroup.AuditTrail("Config_GroupConfiguration.aspx", "Edit Button unlockTextBoxes() Function Start");
            unlockTextBoxes();
            objGroup.AuditTrail("Config_GroupConfiguration.aspx", "Edit Button unlockTextBoxes() Function End");
            objGroup.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            grvGroupConfig.Enabled = false;
            btnNew.Visible = false;
            btnDelete.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnCancel.Enabled = true;

            txtGroupName.Enabled = true;
            txtGroupDesc.Enabled = true;
            //ViewState["Save_Flag"] = "";
            //ViewState["Save_Flag"] = "Update";
            ViewState["Save_FlagFin"] = Save_Flag;
            objGroup.Write("Call the ViewState Function for saveflag in Edit Button,", Session["LogFileName"].ToString());
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                //objGroup.AuditTrail("Config_GroupConfiguration.aspx", "Delete Button ManipulateGroupConfiguration Class Function Start");
                //Msg = objGroup.ManipulateGroupConfiguration(string.Empty, string.Empty, string.Empty, "Delete", ViewState["KeyValue"].ToString(), string.Empty, string.Empty, string.Empty);
                //objGroup.AuditTrail("Config_GroupConfiguration.aspx", "Delete Button ManipulateGroupConfiguration Class Function End");
                //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);
                //objGroup.AuditTrail("Config_GroupConfiguration.aspx", "Delete Button GridPopulation Class Function Start");
                //objGroup.GridPopulation(grvGroupConfig, HttpContext.Current.Session["FinID"].ToString());
                //objGroup.AuditTrail("Config_GroupConfiguration.aspx", "Delete Button GridPopulation Class Function End");
                //objGroup.AuditTrail("Config_GroupConfiguration.aspx", "Delete Button ClearAll Function Start");
                //ClearAll();
                //objGroup.AuditTrail("Config_GroupConfiguration.aspx", "Delete Button ClearAll Function End");
                if (HttpContext.Current.Session["MODE"].ToString() == "D")
                {
                    ShowMsg(objGroup.ManipulateGroupConfiguration(string.Empty, string.Empty, string.Empty, "Delete",  ViewState["KeyValue"].ToString(),  ApproveRejectStatus, HReason.Value, HRemarks.Value));
                    if (ApproveRejectStatus == "D")
                    {
                        lblDisputeVal.Text = "Group Details Deleted Successfully";
                        lblDisputeVal.ForeColor = System.Drawing.Color.Red;
                    }
                    objGroup.GridPopulation(grvGroupConfig, HttpContext.Current.Session["FinID"].ToString());
                    ClearAll();
                    lockTextBoxes();
                }
                //if (HttpContext.Current.Session["MODE"].ToString() == "M")
                //{
                //    ShowMsg(objGroup.ManipulateGroupConfiguration(string.Empty, string.Empty, string.Empty, "Delete", ViewState["KeyValue"].ToString(), ApproveRejectStatus, HReason.Value, HRemarks.Value));
                //    objGroup.GridPopulation(grvGroupConfig, HttpContext.Current.Session["FinID"].ToString());
                //    ClearAll();
                //    lockTextBoxes();
                //}
            }
            catch (Exception ex)
            {
                objGroup.Write("Error Catched: On Deleting the TerminalMake Config,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objGroup.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Group Configuration", ex.Message.ToString());
            }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            objGroup.AuditTrail("Config_DomesticFeeConfiguration.aspx", "Cancel Button ClearAll Function Start");
            if (Session["MODE"].ToString() == "C")
            {
                btnCancel.Visible = true;
                btnCancel.Text = "Decline";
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
                    //ShowMsg(objGroup.ManipulateGroupConfiguration(txtFinID.Text, txtFinName.Text.Trim().ToUpper(), txtFinDesc.Text.Trim().ToUpper(), "Update", ddlPartentFinId.SelectedValue, ApproveRejectStatus, HReason.Value, HRemarks.Value));
                    //ShowMsg(objGroup.ManipulateGroupConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtGroupName.Text, txtGroupDesc.Text, "Update", string.Empty, ApproveRejectStatus, HReason.Value, HRemarks.Value));
                    Msg = objGroup.ManipulateGroupConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtGroupName.Text, txtGroupDesc.Text, "Delete", ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedItem.ToString(), txtRemarks.Text);
                    if (ApproveRejectStatus == "R")
                    {
                        lblDisputeVal.Text = "Group Details has been De-Authorized";
                        lblDisputeVal.ForeColor = System.Drawing.Color.Red;
                    }
                    objGroup.GridPopulation(grvGroupConfig, HttpContext.Current.Session["FinID"].ToString());
                    btnNew.Visible = false;
                    btnSave.Visible = true;
                    btnSave.Enabled = true;
                    btnCancel.Visible = true;
                    btnCancel.Enabled = true;
                }
            }
            ddlReason.SelectedIndex = -1;
            txtRemarks.Text = string.Empty;
            ClearAll();
            lockTextBoxes();
            objGroup.AuditTrail("Config_DomesticFeeConfiguration.aspx", "Cancel Button ClearAll Function End");
            objGroup.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());
        }
        protected void grvGroupConfig_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblDisputeVal.Text = "";
            string getFinID = "";
            getFinID = Session["FinID"].ToString();
            objGroup.AuditTrail("Config_GroupConfiguration.aspx", "Cancel Button lockTextBoxes() Function Start");
            lockTextBoxes();
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                btnNew.Visible = false;
                btnEdit.Visible = false;
                btnSave.Visible = true;
                btnSave.Text = "Authorize";
                btnDelete.Visible = false;
                btnCancel.Visible = true;
                btnCancel.Text = "Decline";
                btnCancel.Enabled = true;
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
            txtGroupName.Text = grvGroupConfig.Rows[grvGroupConfig.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
            txtGroupDesc.Text = grvGroupConfig.Rows[grvGroupConfig.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
            ViewState["KeyValue"] = grvGroupConfig.Rows[grvGroupConfig.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
            objGroup.Write("GroupConfig:- On grvGroupConfig_SelectedIndexChanged Showed the Group Details in the corresponding Controls,'" + txtGroupName.Text.Trim() + "','" + txtGroupDesc.Text.Trim() + "'", Session["LogFileName"].ToString());
            //hStatus.Value = grvGroupConfig.Rows[grvGroupConfig.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
            //if (HttpContext.Current.Session["UserGroup"].ToString() == "2")
            //{
            //    HReason.Value = grvGroupConfig.Rows[grvGroupConfig.SelectedIndex].Cells[10].Text.Replace("&nbsp;", "");
            //    HRemarks.Value = grvGroupConfig.Rows[grvGroupConfig.SelectedIndex].Cells[11].Text.Replace("&nbsp;", "");
            //}
            //ViewState["Fin_Name"] = txtFinID.Text;
        }
        protected void grvGroupConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //e.Row.Cells[4].Style.Add("display", "none");
            if (e.Row.RowType == DataControlRowType.Header)
            {
            }
            if (Session["MODE"].ToString() == "M")
            {
                //e.Row.Cells[5].Style.Add("display", "none");
                
                //e.Row.Cells[6].Style.Add("display", "none");
                //e.Row.Cells[7].Style.Add("display", "none");
                //e.Row.Cells[8].Style.Add("display", "none");
                //e.Row.Cells[9].Style.Add("display", "none");
                
                //e.Row.Cells[10].Style.Add("display", "none");
                //e.Row.Cells[11].Style.Add("display", "none");
            }
            else if (Session["MODE"].ToString() == "C")
            {
                //e.Row.Cells[7].Style.Add("display", "none");
                
                //e.Row.Cells[8].Style.Add("display", "none");
                //e.Row.Cells[9].Style.Add("display", "none");
            }
            else if (Session["MODE"].ToString() == "D")
            {
                //e.Row.Cells[4].Style.Add("display", "none");
                e.Row.Cells[5].Style.Add("display", "none");
                e.Row.Cells[6].Style.Add("display", "none");
                e.Row.Cells[7].Style.Add("display", "none");
                e.Row.Cells[8].Style.Add("display", "none");
                e.Row.Cells[9].Style.Add("display", "none");
                e.Row.Cells[10].Style.Add("display", "none");
                e.Row.Cells[11].Style.Add("display", "none");
            }
            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    //DropDownList ddl = (DropDownList)e.Row.FindControl("ddlReason");
            //    //objGroup.BindReasonCode(ddl, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
            //    ////if(HttpContext.Current.Session["UserGroup"].ToString()=="2")
            //    ////    ddl.SelectedIndexChanged += new EventHandler(ddl_SelectedIndexChanged);
            //    //// TextBox tb = (TextBox)e.Row.FindControl("txtRemarks");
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
                    objGroup.AuditTrail("Config_GroupConfiguration.aspx", "Save Button checkGroupConfig() Function Start for Insert");
                    if (!objGroup.checkGroupConfig(HttpContext.Current.Session["FinID"].ToString(), txtGroupName.Text, txtGroupDesc.Text))
                    {
                        if (Session["MODE"].ToString() == "M")
                            ApproveRejectStatus = "P";
                        if (Session["MODE"].ToString() == "D")
                            ApproveRejectStatus = "D";
                        objGroup.AuditTrail("Config_GroupConfiguration.aspx", "Save Button ManipulateGroupConfiguration() Function Start for Insert");
                        Msg = objGroup.ManipulateGroupConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtGroupName.Text, txtGroupDesc.Text, "Insert", string.Empty, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text);
                        if (ApproveRejectStatus == "D")
                        {
                            lblDisputeVal.Text = "Group Details Inserted Successfully";
                            lblDisputeVal.ForeColor = System.Drawing.Color.Green;
                        }
                        if (ApproveRejectStatus == "P")
                        {
                            lblDisputeVal.Text = "Group Details Saved Successfull and waiting for Authorization";
                            lblDisputeVal.ForeColor = System.Drawing.Color.Green;
                        }
                        objGroup.AuditTrail("Config_GroupConfiguration.aspx", "Save Button ManipulateGroupConfiguration() Function End for Insert");
                        lockTextBoxes();
                        ClearAll();
                    }
                    else
                    {
                        //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Group details is already Exists ');", true);
                        lblDisputeVal.Text = "Group details is already Exists...";
                        lblDisputeVal.ForeColor = System.Drawing.Color.Red;
                    }
                    ClearAll();
                }
                if (Save_FlagFin == 2)
                {
                    objGroup.AuditTrail("Config_GroupConfiguration.aspx", "Save Button checkGroupConfig() Function Start  for Update");
                    if (!objGroup.checkGroupConfig(HttpContext.Current.Session["FinID"].ToString(), txtGroupName.Text, txtGroupDesc.Text))
                    {
                        if (Session["MODE"].ToString() == "M")
                            ApproveRejectStatus = "P";
                        if (Session["MODE"].ToString() == "D")
                            ApproveRejectStatus = "D";
                        objGroup.AuditTrail("Config_GroupConfiguration.aspx", "Save Button ManipulateGroupConfiguration() Function Start for Update");
                        Msg = objGroup.ManipulateGroupConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtGroupName.Text, txtGroupDesc.Text, "Update", ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text);

                        lockTextBoxes();
                        ClearAll();
                        if (ApproveRejectStatus == "D")
                        {
                            lblDisputeVal.Text = "Group Details Updated Successfully";
                            lblDisputeVal.ForeColor = System.Drawing.Color.Green;
                            btnNew.Visible = true;
                            btnCancel.Enabled = true;
                            btnSave.Enabled = false;
                            btnSave.Visible = false;
                        }
                        if (ApproveRejectStatus == "P")
                        {
                            lblDisputeVal.Text = "Group Detail Yet to Authorize";
                            lblDisputeVal.ForeColor = System.Drawing.Color.Green;
                            btnNew.Visible = true;
                            btnCancel.Enabled = true;
                            btnSave.Enabled = false;
                            btnSave.Visible = false;
                        }
                        if (ApproveRejectStatus == "A")
                        {
                            lblDisputeVal.Text="Group Details Approved Successfully";
                            lblDisputeVal.ForeColor = System.Drawing.Color.Green;
                            btnNew.Visible = false;
                            btnCancel.Enabled = false;
                            btnSave.Enabled = true;
                            btnSave.Visible = true;
                        }
                        if (ApproveRejectStatus == "R")
                        {
                            lblDisputeVal.Text = "Group Details has been De-Authorized";
                            lblDisputeVal.ForeColor = System.Drawing.Color.Red;
                            btnNew.Visible = true;
                            btnCancel.Enabled = true;
                            btnSave.Enabled = false;
                            btnSave.Visible = false;
                        }
                        objGroup.AuditTrail("Config_GroupConfiguration.aspx", "Save Button ManipulateGroupConfiguration() Function Start for Update");
                    }
                    else
                    {
                        //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Group details is already Exists ');", true);
                        lblDisputeVal.Text = "Group details is already Exists...";
                        lblDisputeVal.ForeColor = System.Drawing.Color.Red;
                    }
                }
                //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);
                objGroup.GridPopulation(grvGroupConfig, HttpContext.Current.Session["FinID"].ToString());
                //ClearAll();
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objGroup.Write("GroupConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                    //lblDisputeVal.Text = ex.Message;
                }
            }
        }
        //private void ddlReason_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    System.Web.UI.WebControls.DropDownList lst = (System.Web.UI.WebControls.DropDownList)sender;
        //    DataGridItem dgi = lst.Parent as DataGridItem;
        //    var ddl1 = ((DropDownList)(grvGroupConfig.FindControl("ddlReason")));
        //    ddl1 = (DropDownList)sender;
        //    HReason.Value = dgi.Cells[10].Text;
        //    ViewState["Hreason"] = HReason.Value;
        //}

        //private void txtRemarks_TextChanged(object sender, EventArgs e)
        //{
        //    var txtbx = ((TextBox)(grvGroupConfig.FindControl("txtRemarks")));
        //    txtbx = (TextBox)sender;
        //    HRemarks.Value = txtbx.Text;
        //    ViewState["HRemarks"] = HRemarks.Value;
        //}
    }
}