using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;

namespace StarRecon
{
    public partial class Config_RegionConfiguration : System.Web.UI.Page
    {
        public string ScreenName = "Region Configuration Page";
        BL_Config_Region objRegion = new BL_Config_Region();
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
                    objRegion.Write("RegionConfig:- Region Configuration Screen", Session["LogFileName"].ToString());
                    objRegion.AuditTrail("Config_RegionConfiguration.aspx", "PageLoad Start");
                    objRegion.GridPopulation(grvRegionConfig, HttpContext.Current.Session["FinID"].ToString());
                    objRegion.BindReasonCode(ddlReason, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                    if (HttpContext.Current.Session["MODE"].ToString() == "C")
                    {
                        btnNew.Visible = false;
                        btnEdit.Visible = false;
                        btnSave.Visible = true;
                        btnSave.Visible = true;
                        btnCancel.Text = "Decline";
                        btnSave.Text = "Authorize";
                        btnDelete.Visible = false;
                        lblFinID.Visible = false;
                        txtFinID.Visible = false;
                        txtfeedbranch.Enabled = false;
                        txtregionname.Enabled = false;
                        txtregionacc.Enabled = false;
                        txtregiondesc.Enabled = false;
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        lblRemarks.Visible = false;
                        txtRemarks.Visible = false;
                    }
                    else
                    {
                        btnNew.Visible = true;
                        btnCancel.Visible = true;
                        btnSave.Visible = false;
                        btnDelete.Visible = false;
                        btnEdit.Visible = false;
                        txtfeedbranch.Enabled = false;
                        txtregionacc.Enabled = false;
                        txtregiondesc.Enabled = false;
                        txtregionname.Enabled = false;
                        //txtregionid.Enabled = false;
                        txtregionname.Enabled = false;
                        objRegion.AuditTrail("Config_RegionConfiguration.aspx", "PageLoad End");
                        lblFinID.Visible = false;
                        txtFinID.Visible = false;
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
                    objRegion.Write("ExConfig -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    //lblRegionVal.Text = ex.Message;
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        private void clearAll()
        {
            lockTextBoxes();
            objRegion.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                txtFinID.Text = string.Empty;
                txtregionname.Text = string.Empty;
                txtregionacc.Text = string.Empty;
                txtregiondesc.Text = string.Empty;
                txtfeedbranch.Text = string.Empty;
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
                grvRegionConfig.Enabled = true;
                grvRegionConfig.SelectedIndex = -1;
            }
            else
            {
                txtregionname.Focus();
                txtFinID.Text = string.Empty;
                txtregionname.Text = string.Empty;
                txtregionacc.Text = string.Empty;
                txtregiondesc.Text = string.Empty;
                txtfeedbranch.Text = string.Empty;
                lblFinID.Visible = false;
                txtFinID.Visible = false;
                btnNew.Visible = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;
                grvRegionConfig.Enabled = true;
                grvRegionConfig.SelectedIndex = -1;
            }
            btnNew.Visible = true;
            btnEdit.Visible = false;
            btnSave.Visible = false;
            btnDelete.Visible = false;
            txtregionname.Text = "";
            txtregionacc.Text = "";
            txtregiondesc.Text = "";
            txtfeedbranch.Text = "";
            grvRegionConfig.Enabled = true;
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            clearAll();
            unlockTextBoxes();
            objRegion.AuditTrail("Config_RegionConfiguration.aspx", "New Button Process Start");
            int Save_FlagFin = 1;
            txtregionname.Enabled = true;
            txtfeedbranch.Enabled = true;
            txtregionacc.Enabled = true;
            txtregiondesc.Enabled = true;
            //txtregionid.Enabled = false;
            txtregionname.Enabled = true;
            txtregionname.Focus();
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnSave.Enabled = true;
            btnDelete.Visible = false;

            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
            grvRegionConfig.Enabled = false;
            //ViewState["Save_Flag"] = "Insert";
            ViewState["Save_FlagFin"] = Save_FlagFin;
            objRegion.AuditTrail("Config_RegionConfiguration.aspx", "New Button Process End");
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            objRegion.AuditTrail("Config_RegionConfiguration.aspx", "Edit Button Process Start");
            int Save_Flag = 2;
            unlockTextBoxes();
            txtfeedbranch.Enabled = true;
            txtregionacc.Enabled = true;
            txtregiondesc.Enabled = true;
            //txtregionid.Enabled = false;
            txtregionname.Enabled = true;
            grvRegionConfig.Enabled = false;
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnDelete.Visible = false;
            btnCancel.Enabled = true;

            //ViewState["Save_Flag"] = "Update";
            ViewState["Save_FlagFin"] = Save_Flag;
            objRegion.AuditTrail("Config_RegionConfiguration.aspx", "Edit Button Process End");
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                //objRegion.AuditTrail("Config_RegionConfiguration.aspx", "Delete Button Process Start");
                //objRegion.AuditTrail("Config_RegionConfiguration.aspx", "Delete Button ManipulateRegionConfiguration Function Process Start");
                // if (!objRegion.CheckExsitingConfig(HttpContext.Current.Session["FinID"].ToString(), txtregionname.Text.Trim()))
                //{
                //Msg = objRegion.ManipulateRegionConfiguration(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Delete", ViewState["KeyValue"].ToString());
                //objRegion.AuditTrail("Config_RegionConfiguration.aspx", "Delete Button ManipulateRegionConfiguration Function Process End");
                //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);
                // }
                //else
                //{
                //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Already Terminal is configured for this Region');", true);
                //    return;
                //}
                //objRegion.AuditTrail("Config_RegionConfiguration.aspx", "Delete Button GridPopulation Function Process Start");
                //objRegion.GridPopulation(grvRegionConfig, HttpContext.Current.Session["FinID"].ToString());
                //objRegion.AuditTrail("Config_RegionConfiguration.aspx", "Delete Button GridPopulation Function Process End");
                //objRegion.AuditTrail("Config_RegionConfiguration.aspx", "Delete Button ClearAll Function Process Start");
                //clearAll();
                //objRegion.AuditTrail("Config_RegionConfiguration.aspx", "Delete Button ClearAll Function Process End");
                if (HttpContext.Current.Session["MODE"].ToString() == "D")
                {
                    ShowMsg(objRegion.ManipulateRegionConfiguration(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Delete", ViewState["KeyValue"].ToString(), ApproveRejectStatus, HReason.Value, HRemarks.Value));
                    if (ApproveRejectStatus == "D")
                    {
                        lblRegionVal.Text = "Region Details Deleted Successfully";
                        lblRegionVal.ForeColor = System.Drawing.Color.Red;
                    }
                    objRegion.GridPopulation(grvRegionConfig, HttpContext.Current.Session["FinID"].ToString());
                    clearAll();
                    lockTextBoxes();
                }
            }
            catch (Exception ex)
            {
                objRegion.Write("Error Catched: On Deleting the Region Config,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objRegion.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Region Details", ex.Message.ToString());
            }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            //objRegion.AuditTrail("Config_RegionConfiguration.aspx", "Cancel Button ClearAll Function Process Start");
            //clearAll();
            //objRegion.AuditTrail("Config_RegionConfiguration.aspx", "Cancel Button ClearAll Function Process End");
            //objRegion.Write("Call the Function clearAll() in Cancel Button,", Session["LogFileName"].ToString());
            objRegion.AuditTrail("Config_RegionConfiguration.aspx", "Cancel Button ClearAll Function Start");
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
                    //lblRegionVal.Text = "Please Select Reason & Remarks";
                    return;
                }
                else
                {
                    //ShowMsg(objGroup.ManipulateGroupConfiguration(txtFinID.Text, txtFinName.Text.Trim().ToUpper(), txtFinDesc.Text.Trim().ToUpper(), "Update", ddlPartentFinId.SelectedValue, ApproveRejectStatus, HReason.Value, HRemarks.Value));
                    //ShowMsg(objRegion.ManipulateRegionConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtregionname.Text, txtregionacc.Text, txtfeedbranch.Text, txtregiondesc.Text, "Update", ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedItem.ToString(), txtRemarks.Text));
                    Msg = objRegion.ManipulateRegionConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtregionname.Text, txtregionacc.Text, txtfeedbranch.Text, txtregiondesc.Text, "Delete", ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedItem.ToString(), txtRemarks.Text);
                    if (ApproveRejectStatus == "R")
                    {
                        lblRegionVal.Text = "Region Details has been Rejected";
                        lblRegionVal.ForeColor = System.Drawing.Color.Red;
                    }
                    objRegion.GridPopulation(grvRegionConfig, HttpContext.Current.Session["FinID"].ToString());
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
            objRegion.AuditTrail("Config_RegionConfiguration.aspx", "Cancel Button ClearAll Function End");
            objRegion.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());
        }
        protected void grvRegionConfig_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblRegionVal.Text = "";
            string getFinID = "";
            getFinID = Session["FinID"].ToString();
            objRegion.AuditTrail("Config_GroupConfiguration.aspx", "Cancel Button lockTextBoxes() Function Start");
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
                lblFinID.Visible = true;
                txtFinID.Visible = true;
                lblReason.Visible = false;
                ddlReason.Visible = false;
                lblRemarks.Visible = false;
                txtRemarks.Visible = false;
            }
            //txtregionid.Text = grvRegionConfig.Rows[grvRegionConfig.SelectedIndex].Cells[1].Text.Trim();
            txtregionname.Text = grvRegionConfig.Rows[grvRegionConfig.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
            txtregionacc.Text = grvRegionConfig.Rows[grvRegionConfig.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
            txtfeedbranch.Text = grvRegionConfig.Rows[grvRegionConfig.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
            txtregiondesc.Text = grvRegionConfig.Rows[grvRegionConfig.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
            ViewState["KeyValue"] = grvRegionConfig.Rows[grvRegionConfig.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "");
            objRegion.Write("On grvRegionConfig_SelectedIndexChanged Showed the Menu Details in the corresponding Controls,'" + txtregionname.Text + "','" + txtregionacc.Text + "','" + txtfeedbranch.Text + "','" + txtregiondesc.Text + "'", Session["LogFileName"].ToString());
            objRegion.AuditTrail("Config_RegionConfiguration.aspx", "grvRegionConfig_SelectedIndexChanged Process End");

            //if (HttpContext.Current.Session["UserGroup"].ToString() == "2")
            //{
            //    HReason.Value = grvGroupConfig.Rows[grvGroupConfig.SelectedIndex].Cells[10].Text.Replace("&nbsp;", "");
            //    HRemarks.Value = grvGroupConfig.Rows[grvGroupConfig.SelectedIndex].Cells[11].Text.Replace("&nbsp;", "");
            //}
            //ViewState["Fin_Name"] = txtFinID.Text;
        }
        protected void grvRegionConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //e.Row.Cells[6].Style.Add("display", "none");
            if (e.Row.RowType == DataControlRowType.Header)
            {
            }
            if (Session["MODE"].ToString() == "M")
            {
                //e.Row.Cells[8].Style.Add("display", "none");
                //e.Row.Cells[9].Style.Add("display", "none");
                //e.Row.Cells[10].Style.Add("display", "none");
                //e.Row.Cells[11].Style.Add("display", "none");
            }
            else if (Session["MODE"].ToString() == "C")
            {
                //e.Row.Cells[10].Style.Add("display", "none");
                //e.Row.Cells[11].Style.Add("display", "none");
            }
            else if (Session["MODE"].ToString() == "D")
            {
                e.Row.Cells[7].Style.Add("display", "none");
                e.Row.Cells[8].Style.Add("display", "none");
                e.Row.Cells[9].Style.Add("display", "none");
                e.Row.Cells[10].Style.Add("display", "none");
                e.Row.Cells[11].Style.Add("display", "none");
                e.Row.Cells[12].Style.Add("display", "none");
                e.Row.Cells[13].Style.Add("display", "none");
            }
            //if (e.Row.RowType == DataControlRowType.DataRow)
            //{
            //    DropDownList ddl = (DropDownList)e.Row.FindControl("ddlReason");
            //    objRegion.BindReasonCode(ddl, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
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
                    objRegion.AuditTrail("Config_RegionConfiguration.aspx", "Save Button checkRegionConfig() Function Process Start for Insert");
                    if (!objRegion.checkRegionConfig(HttpContext.Current.Session["FinID"].ToString(), txtregionname.Text, txtregionacc.Text))
                    {
                        if (Session["MODE"].ToString() == "M")
                            ApproveRejectStatus = "P";
                        if (Session["MODE"].ToString() == "D")
                            ApproveRejectStatus = "D";
                        objRegion.AuditTrail("Config_RegionConfiguration.aspx", "Save Button ManipulateRegionConfiguration() Function Process Start for Insert");
                        Msg = objRegion.ManipulateRegionConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtregionname.Text, txtregionacc.Text, txtfeedbranch.Text, txtregiondesc.Text, "Insert", string.Empty, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text);
                        if (ApproveRejectStatus == "D")
                        {
                            lblRegionVal.Text = "Region Details Inserted Successfully";
                            lblRegionVal.ForeColor = System.Drawing.Color.Green;
                        }
                        if (ApproveRejectStatus == "P")
                        {
                            lblRegionVal.Text = "Region Details yet to Authorize";
                            lblRegionVal.ForeColor = System.Drawing.Color.Green;
                        }
                        objRegion.AuditTrail("Config_RegionConfiguration.aspx", "Save Button ManipulateRegionConfiguration() Function Process End for Insert");
                        clearAll();
                        lockTextBoxes();
                    }
                    else
                    {
                        //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Region Configuration details is already Exists ');", true);
                        lblRegionVal.Text = "Region Configuration details is already Exists...";
                        lblRegionVal.ForeColor = System.Drawing.Color.Red;
                    }
                    clearAll();
                }
                if (Save_FlagFin == 2)
                {
                    objRegion.AuditTrail("Config_RegionConfiguration.aspx", "Save Button checkRegionConfig() Function Process Start for Update");
                    if (!objRegion.checkRegionConfig(HttpContext.Current.Session["FinID"].ToString(), txtregionname.Text, txtregionacc.Text))
                    {
                        if (Session["MODE"].ToString() == "M")
                            ApproveRejectStatus = "P";
                        if (Session["MODE"].ToString() == "D")
                            ApproveRejectStatus = "D";
                        objRegion.AuditTrail("Config_RegionConfiguration.aspx", "Save Button ManipulateRegionConfiguration() Function Process Start for Update");
                        Msg = objRegion.ManipulateRegionConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtregionname.Text, txtregionacc.Text, txtfeedbranch.Text, txtregiondesc.Text, "Update", ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text);
                        lockTextBoxes();
                        clearAll();
                        if (ApproveRejectStatus == "D")
                        {
                            lblRegionVal.Text = "Region Details Updated Successfully";
                            lblRegionVal.ForeColor = System.Drawing.Color.Green;
                            btnNew.Visible = true;
                            btnCancel.Enabled = true;
                            btnSave.Enabled = false;
                            btnSave.Visible = false;
                        }
                        if (ApproveRejectStatus == "P")
                        {
                            lblRegionVal.Text = "Region Detail Yet to Authorize";
                            lblRegionVal.ForeColor = System.Drawing.Color.Green;
                            btnNew.Visible = true;
                            btnCancel.Enabled = true;
                            btnSave.Enabled = false;
                            btnSave.Visible = false;
                        }
                        if (ApproveRejectStatus == "A")
                        {
                            lblRegionVal.Text = "Region Details Approved Successfully";
                            lblRegionVal.ForeColor = System.Drawing.Color.Green;
                            btnNew.Visible = false;
                            btnCancel.Enabled = false;
                            btnSave.Enabled = true;
                            btnSave.Visible = true;
                        }
                        if (ApproveRejectStatus == "R")
                        {
                            lblRegionVal.Text = "Region Details has been Rejected";
                            lblRegionVal.ForeColor = System.Drawing.Color.Red;
                            btnNew.Visible = true;
                            btnCancel.Enabled = true;
                            btnSave.Enabled = false;
                            btnSave.Visible = false;
                        }
                        objRegion.AuditTrail("Config_RegionConfiguration.aspx", "Save Button ManipulateRegionConfiguration() Function Process End for Update");
                    }
                    else
                    {
                        //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Region Configuration details is already Exists ');", true);
                        lblRegionVal.Text = "Region Configuration details is already...";
                        lblRegionVal.ForeColor = System.Drawing.Color.Red;
                    }
                }
                objRegion.AuditTrail("Config_RegionConfiguration.aspx", "Save Button Process End");
                //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);
                objRegion.GridPopulation(grvRegionConfig, HttpContext.Current.Session["FinID"].ToString());
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objRegion.Write("TerminalMakeConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                    lblRegionVal.Text = ex.Message;
                }
            }
        }
        void lockTextBoxes()
        {
            txtfeedbranch.Enabled = false;
            txtregionacc.Enabled = false;
            txtregiondesc.Enabled = false;
            txtregionname.Enabled = false;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
        }
        void unlockTextBoxes()
        {
            txtfeedbranch.Enabled = true;
            txtregionacc.Enabled = true;
            txtregiondesc.Enabled = true;
            txtregionname.Enabled = true;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
        }
    }
}