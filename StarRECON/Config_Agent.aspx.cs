using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;

namespace StarRecon
{
    public partial class Config_AgentConfiguration : System.Web.UI.Page
    {
        public string ScreenName = "Agent Configuration Page";
        BL_Config_Agent objAgent = new BL_Config_Agent();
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
                    string group_type = string.Empty;
                    objAgent.GridPopulation(grvAgentID, HttpContext.Current.Session["FinID"].ToString());
                    objAgent.BindReasonCode(ddlReason, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                    objAgent.Write("Agent Configuration Screen", Session["LogFileName"].ToString());
                    objAgent.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "AgentConfig", "Agent Configuration Screen");
                    if (HttpContext.Current.Session["MODE"].ToString() == "C")
                    {
                        btnNew.Visible = false;
                        btnEdit.Visible = false;
                        btnSave.Visible = true;
                        btnCancel.Text = "Decline";
                        btnSave.Text = "Authorize";
                        btnDelete.Visible = false;
                        txtFinID.Enabled = false;
                        txtAgentName.Enabled = false;
                        txtAgentDesc.Enabled = false;
                        txtAgentAccount.Enabled = false;
                        rblSelectProcess.Enabled = false;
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
                        txtAgentName.Enabled = false;
                        txtAgentDesc.Enabled = false;
                        txtAgentAccount.Enabled = false;
                        rblSelectProcess.Enabled = false;
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        lblRemarks.Visible = false;
                        txtRemarks.Visible = false;
                    }
                    //lockTextBoxes();
                    //objAgent.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
                    //objAgent.GridPopulation(grvAgentID, HttpContext.Current.Session["FinID"].ToString());
                    //btnNew.Visible = true;
                    //btnEdit.Visible = false;
                    //btnSave.Visible = false;
                    //btnDelete.Visible = false;
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objAgent.Write("ExConfig -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    //lblMsg.Text = ex.Message;
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        void lockTextBoxes()
        {
            //txtAgentID.ReadOnly = true;
            txtAgentName.Enabled = false;
            txtAgentDesc.Enabled = false;
            txtAgentAccount.Enabled = false;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
            rblSelectProcess.Enabled = false;
        }
        void unlockTextBoxes()
        {
            //txtAgentID.ReadOnly = false;
            txtAgentName.Enabled = true;
            txtAgentDesc.Enabled = true;
            txtAgentAccount.Enabled = true;
            rblSelectProcess.Enabled = true;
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
            objAgent.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                txtFinID.Text = string.Empty;
                txtAgentName.Text = string.Empty;
                txtAgentDesc.Text = string.Empty;
                txtAgentAccount.Text = string.Empty;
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
                grvAgentID.Enabled = true;
                grvAgentID.SelectedIndex = -1;
            }
            else
            {
                txtAgentName.Focus();
                txtFinID.Text = string.Empty;
                txtAgentName.Text = string.Empty;
                txtAgentDesc.Text = string.Empty;
                txtAgentAccount.Text = string.Empty;
                lblFinID.Visible = false;
                txtFinID.Visible = false;
                btnNew.Visible = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;
                grvAgentID.Enabled = true;
                grvAgentID.SelectedIndex = -1;
            }
            btnNew.Visible = true;
            btnEdit.Visible = false;
            btnSave.Visible = false;
            btnDelete.Visible = false;
            txtAgentName.Text = "";
            txtAgentDesc.Text = "";
            txtAgentAccount.Text = "";
            grvAgentID.Enabled = true;
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            objAgent.AuditTrail("Config_AgentConfiguration.aspx", "New Button ClearAll Function Start");
            ClearAll();
            objAgent.AuditTrail("Config_AgentConfiguration.aspx", "New Button ClearAll Function End");
            objAgent.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());
            unlockTextBoxes();
            objAgent.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            txtAgentName.Focus();
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
            grvAgentID.Enabled = false;
            ViewState["Save_Flag"] = "";
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnDelete.Visible = false;
            //ViewState["Save_Flag"] = "Insert";
            ViewState["Save_FlagFin"] = 1;
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            int Save_Flag = 0;
            objAgent.AuditTrail("Config_AgentConfiguration.aspx", "Edit Button unlockTextBoxes() Function Start");
            unlockTextBoxes();
            objAgent.AuditTrail("Config_AgentConfiguration.aspx", "Edit Button unlockTextBoxes() Function End");
            objAgent.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            grvAgentID.Enabled = false;
            grvAgentID.Enabled = false;
            btnNew.Visible = false;
            btnDelete.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnCancel.Enabled = true;
            //txtAgentID.Enabled = true;
            txtAgentName.Enabled = true;
            txtAgentDesc.Enabled = true;
            txtAgentAccount.Enabled = true;
            Save_Flag = 2;
            ViewState["Save_FlagFin"] = Save_Flag;
           
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                //if ((HttpContext.Current.Session["MODE"].ToString() == "D") || (HttpContext.Current.Session["MODE"].ToString() == "M"))
                if (HttpContext.Current.Session["MODE"].ToString() == "D")
                {
                    ShowMsg(objAgent.ManipulateAgentConfiguration(string.Empty, string.Empty,string.Empty,string.Empty, string.Empty, "Delete", ViewState["KeyValue"].ToString(), ApproveRejectStatus, HReason.Value, HRemarks.Value));
                    if (ApproveRejectStatus == "D")
                    {
                        lblMsg.Text = "Agent Details Deleted Successfully";
                        lblMsg.ForeColor = System.Drawing.Color.Red;
                    }
                    objAgent.GridPopulation(grvAgentID, HttpContext.Current.Session["FinID"].ToString());
                    ClearAll();
                    lockTextBoxes();
                }

                //if (!objAgent.CheckExsitingConfig(HttpContext.Current.Session["FinID"].ToString(), txtAgentName.Text.Trim()))
                //{
                //    Msg = objAgent.ManipulateAgentConfiguration(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Delete", ViewState["KeyValue"].ToString());
                //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);
                //}
                //else
                //{
                //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Already Terminal is configured for this Agent');", true);
                //    return;
                //}
                //objAgent.GridPopulation(grvAgentID, HttpContext.Current.Session["FinID"].ToString());
                //ClearAll();
            }
            catch (Exception ex)
            {
                objAgent.Write("Error Catched: On Deleting the Agent Config,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objAgent.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Agent Details", ex.Message.ToString());
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            objAgent.AuditTrail("Config_AgentConfiguration.aspx", "Cancel Button ClearAll Function Start");
            if (Session["MODE"].ToString() == "C")
            {
                btnCancel.Visible = true;
                btnCancel.Text = "Decline";
                ApproveRejectStatus = "R";
                btnSave.Visible = false;

                if (ddlReason.SelectedValue == "0")
                //if ((ddlReason.SelectedItem.Text == "--Select--") && ((txtRemarks.Text.ToString() == string.Empty || txtRemarks.Text.ToString() == "")))
                {
                    ddlReason.Visible = true;
                    lblReason.Visible = true;
                    lblRemarks.Visible = true;
                    txtRemarks.Visible = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Reason for Reject');", true);
                    //lblMsg.Text = "Please Select Reason & Remarks";
                    return;
                }
                else if (txtRemarks.Text == "")
                //if ((ddlReason.SelectedItem.Text == "--Select--") && ((txtRemarks.Text.ToString() == string.Empty || txtRemarks.Text.ToString() == "")))
                {
                    ddlReason.Visible = true;
                    lblReason.Visible = true;
                    lblRemarks.Visible = true;
                    txtRemarks.Visible = true;
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please enter the Remarks for Reject');", true);
                    //lblMsg.Text = "Please Select Reason & Remarks";
                    return;
                }
                else
                {
                    string EnableDisable;
                    if (rblSelectProcess.SelectedItem.ToString() == "Yes")
                    {
                        EnableDisable = "E";
                    }
                    else
                    {
                        EnableDisable = "D";
                    }
                    //ShowMsg(objGroup.ManipulateGroupConfiguration(txtFinID.Text, txtFinName.Text.Trim().ToUpper(), txtFinDesc.Text.Trim().ToUpper(), "Update", ddlPartentFinId.SelectedValue, ApproveRejectStatus, HReason.Value, HRemarks.Value));
                    //ShowMsg(objAgent.ManipulateAgentConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtAgentName.Text, txtAgentDesc.Text, txtAgentAccount.Text, EnableDisable, "Update", ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedItem.ToString(), txtRemarks.Text));
                    Msg = objAgent.ManipulateAgentConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtAgentName.Text, txtAgentDesc.Text, txtAgentAccount.Text, EnableDisable, "Delete", ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedItem.ToString(), txtRemarks.Text);
                    if (ApproveRejectStatus == "R")
                    {
                        lblMsg.Text = "Agent Details has been Rejected";
                        lblMsg.ForeColor = System.Drawing.Color.Red;
                    }
                    objAgent.GridPopulation(grvAgentID, HttpContext.Current.Session["FinID"].ToString());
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
            objAgent.AuditTrail("Config_AgentConfiguration.aspx", "Cancel Button ClearAll Function End");
            objAgent.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());
            objAgent.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());
        }
        protected void grvAgentID_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            string getFinID = "";
            getFinID = Session["FinID"].ToString();
            lockTextBoxes();
            objAgent.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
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
            //txtAgentID.Text = grvAgentID.Rows[grvAgentID.SelectedIndex].Cells[0].Text.Trim();
            txtAgentName.Text = grvAgentID.Rows[grvAgentID.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
            txtAgentDesc.Text = grvAgentID.Rows[grvAgentID.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
            txtAgentAccount.Text = grvAgentID.Rows[grvAgentID.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
            //rblEnableDisable.Text = grvAgentID.Rows[grvAgentID.SelectedIndex].Cells[4].Text.Trim();
            ViewState["KeyValue"] = grvAgentID.Rows[grvAgentID.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "");
            objAgent.Write("AgentConfig:- On grvAgentID_SelectedIndexChanged Showed the Group Details in the corresponding Controls,'" + txtAgentName.Text.Trim() + "','" + txtAgentDesc.Text.Trim() + "','" + txtAgentAccount.Text.Trim() + "'", Session["LogFileName"].ToString());
        }
        protected void grvAgentID_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            ////e.Row.Cells[4].Style.Add("display", "none");
            ////e.Row.Cells[4].Style.Add("display", "none");
            //if (e.Row.RowType == DataControlRowType.Header)
            //{
            //}
            //if (Session["MODE"].ToString() == "M")
            //{
            //    //e.Row.Cells[8].Style.Add("display", "none");
            //    //e.Row.Cells[9].Style.Add("display", "none");
            //    //e.Row.Cells[10].Style.Add("display", "none");
            //    //e.Row.Cells[11].Style.Add("display", "none");
            //}
            //else if (Session["MODE"].ToString() == "C")
            //{
            //    //e.Row.Cells[10].Style.Add("display", "none");
            //    //e.Row.Cells[11].Style.Add("display", "none");
            //}
            //else if (Session["MODE"].ToString() == "D")
            //{
            //    e.Row.Cells[7].Style.Add("display", "none");
            //    e.Row.Cells[8].Style.Add("display", "none");
            //    e.Row.Cells[9].Style.Add("display", "none");
            //    e.Row.Cells[10].Style.Add("display", "none");
            //    e.Row.Cells[11].Style.Add("display", "none");
            //    e.Row.Cells[12].Style.Add("display", "none");
            //    e.Row.Cells[13].Style.Add("display", "none");
            //}
            ////if (e.Row.RowType == DataControlRowType.DataRow)
            ////{
            ////    DropDownList ddl = (DropDownList)e.Row.FindControl("ddlReason");
            ////    objAgent.BindReasonCode(ddl, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
            ////    //if(HttpContext.Current.Session["UserGroup"].ToString()=="2")
            ////    //    ddl.SelectedIndexChanged += new EventHandler(ddl_SelectedIndexChanged);
            ////    // TextBox tb = (TextBox)e.Row.FindControl("txtRemarks");
            ////}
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
                string EnableDisable;
                if (rblSelectProcess.SelectedItem.ToString() == "Yes")
                {
                    EnableDisable = "E";
                }
                else
                {
                    EnableDisable = "D";
                }
                if (Save_FlagFin == 1)
                {
                    objAgent.AuditTrail("Config_AgentConfiguration.aspx", "Save Button checkAgentfig() Function Start for Insert");
                    if (!objAgent.checkAgentConfig(HttpContext.Current.Session["FinID"].ToString(), txtAgentName.Text, txtAgentAccount.Text))
                    {
                        if (Session["MODE"].ToString() == "M")
                            ApproveRejectStatus = "P";
                        if (Session["MODE"].ToString() == "D")
                            ApproveRejectStatus = "A";
                        objAgent.AuditTrail("Config_AgentConfiguration.aspx", "Save Button ManipulateGroupConfiguration() Function Start for Insert");
                        Msg = objAgent.ManipulateAgentConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtAgentName.Text, txtAgentDesc.Text,txtAgentAccount.Text,EnableDisable, "Insert", string.Empty, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text);
                        if (ApproveRejectStatus == "D")
                        {
                            lblMsg.Text = "Agent Details Inserted Successfully";
                            lblMsg.ForeColor = System.Drawing.Color.Green;
                        }
                        if (ApproveRejectStatus == "P")
                        {
                            lblMsg.Text = "Agent Details yet to Authorize";
                            lblMsg.ForeColor = System.Drawing.Color.Green;
                        }
                        objAgent.AuditTrail("Config_AgentConfiguration.aspx", "Save Button ManipulateGroupConfiguration() Function End for Insert");
                        lockTextBoxes();
                        ClearAll();
                    }
                    else
                    {
                        //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Agent details is already Exists ');", true);
                        lblMsg.Text = "Agent details is already Exists...";
                        lblMsg.ForeColor = System.Drawing.Color.Red;
                    }
                    lblMsg.Text = Msg;
                    ClearAll();
                   
                }
                if (Save_FlagFin == 2)
                {
                    objAgent.AuditTrail("Config_AgentConfiguration.aspx", "Save Button checkGroupConfig() Function Start  for Update");
                    if (!objAgent.checkAgentConfig(HttpContext.Current.Session["FinID"].ToString(), txtAgentName.Text, txtAgentAccount.Text))
                    {
                        if (Session["MODE"].ToString() == "M")
                            ApproveRejectStatus = "P";
                        if (Session["MODE"].ToString() == "D")
                            ApproveRejectStatus = "A";
                        objAgent.AuditTrail("Config_AgentConfiguration.aspx", "Save Button ManipulateGroupConfiguration() Function Start for Update");
                        Msg = objAgent.ManipulateAgentConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtAgentName.Text, txtAgentDesc.Text, txtAgentAccount.Text, EnableDisable, "Update", ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text);
                        lockTextBoxes();
                        ClearAll();
                        if (ApproveRejectStatus == "D")
                        {
                            lblMsg.Text = "Agent Details Updated Successfully";
                            lblMsg.ForeColor = System.Drawing.Color.Green;
                            btnNew.Visible = true;
                            btnCancel.Enabled = true;
                            btnSave.Enabled = false;
                            btnSave.Visible = false;
                        }
                        if (ApproveRejectStatus == "P")
                        {
                            lblMsg.Text = "Agent Detail Yet to Authorize";
                            lblMsg.ForeColor = System.Drawing.Color.Green;
                            btnNew.Visible = true;
                            btnCancel.Enabled = true;
                            btnSave.Enabled = false;
                            btnSave.Visible = false;
                        }
                        if (ApproveRejectStatus == "A")
                        {
                            lblMsg.Text = "Agent Details Approved Successfully";
                            lblMsg.ForeColor = System.Drawing.Color.Green;
                            btnNew.Visible = false;
                            btnCancel.Enabled = false;
                            btnSave.Enabled = true;
                            btnSave.Visible = true;
                        }
                        if (ApproveRejectStatus == "R")
                        {
                            lblMsg.Text = "Agent Details has been Rejected";
                            lblMsg.ForeColor = System.Drawing.Color.Red;
                            btnNew.Visible = true;
                            btnCancel.Enabled = true;
                            btnSave.Enabled = false;
                            btnSave.Visible = false;
                        }
                        objAgent.AuditTrail("Config_AgentConfiguration.aspx", "Save Button ManipulateGroupConfiguration() Function Start for Update");
                    }
                    else
                    {
                        //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Agent details is already Exists ');", true);
                        lblMsg.Text = "Agent details is already Exists...";
                        lblMsg.ForeColor = System.Drawing.Color.Red;
                    }
                }
                //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);
                objAgent.GridPopulation(grvAgentID, HttpContext.Current.Session["FinID"].ToString());
                //ClearAll();
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objAgent.Write("AgentConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                    //lblMsg.Text = ex.Message;
                }
            }
        }
        protected void rblSelectProcess_OnTextChanged(object sender, EventArgs e)
        {
            if ((rblSelectProcess.SelectedItem.ToString() == "YES") || (rblSelectProcess.SelectedItem.ToString() == "Yes"))
            {
                
            }
            else
            {
                
            }
        }

    }
}