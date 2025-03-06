using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Drawing;

namespace StarRECON
{
    public partial class Config_Module : System.Web.UI.Page
    {
        private string ScreenName = "Module Configuration Page";
        BL_Config_Module objModule = new BL_Config_Module();
        string Msg = string.Empty;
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
                    lockTextBoxes();
                    //clearAll();
                    objModule.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Module Page Loaded");
                    objModule.BindFinancialWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, false);
                    objModule.gridPopulate(grvModuleDetails, Session["FinId"].ToString());
                    objModule.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);
                    objModule.BindEntity(ddlEntityName, Session["FinId"].ToString(), ScreenName);

                    objModule.Write("ModuleConfig:- Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

                    if (Session["Mode"].ToString() == "D")
                    {

                        btnNew.Visible = true;
                        btnSave.Visible = false;
                        btnCancel.Visible = true;
                        btnDelete.Visible = false;
                        btnEdit.Visible = false;
                    }
                    else if (Session["Mode"].ToString() == "C")
                    {
                        btnSave.Enabled = false;
                        btnDelete.Enabled = false;
                    }

                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objModule.Write("ModuleConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
   
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            clearAll();
            unlockTextBoxes();
            txtModuleid.Focus();
            ddlFinName.Enabled = false;
            ddlFinName.SelectedIndex = 1;
            grvModuleDetails.Enabled = false;
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnDelete.Visible = false;
            lblMsg.Text = string.Empty;

            ViewState["Save_Flag"] = "Insert";
            objModule.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Module Adding New");
            txtModuleid.Text = objModule.GetSno(Session["FinId"].ToString());
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {

            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            objModule.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Module Editing");
            unlockTextBoxes();
            objModule.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            grvModuleDetails.Enabled = false;
            btnNew.Visible = false;
            btnDelete.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnCancel.Visible = true;
            ddlFinName.Enabled = true;
            ViewState["Save_Flag"] = string.Empty;
            ViewState["Save_Flag"] = "Update";
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                objModule.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Device Type Saving");
                if (Session["Mode"].ToString() == "M")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objModule.CheckModule(ddlFinName.SelectedValue, txtModulename.Text, ddlEntityName.SelectedValue, "BC")) && (!objModule.CheckModule(ddlFinName.SelectedValue, txtModulename.Text, ddlEntityName.SelectedValue, "BN")))
                        {
                            ShowMsg(objModule.ManipulateModuleConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtModuleid.Text, txtModulename.Text,txtModuledesc.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A",rbtnStatus.SelectedValue));
                            objModule.gridPopulate(grvModuleDetails, ddlFinName.SelectedValue);
                           // objModule.gridPopulate(grvBranchDetails, ddlEntityName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Device Type Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objModule.ManipulateModuleConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtModuleid.Text, txtModulename.Text, txtModuledesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A", rbtnStatus.SelectedValue));
                        objModule.gridPopulate(grvModuleDetails, ddlFinName.SelectedValue);
                       // objModule.gridPopulate(grvBranchDetails, ddlEntityName.SelectedValue);
                    }
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objModule.CheckModule(ddlFinName.SelectedValue, txtModulename.Text, ddlEntityName.SelectedValue, "BC")) && (!objModule.CheckModule(ddlFinName.SelectedValue, txtModulename.Text,  ddlEntityName.SelectedValue, "BN")))
                        {
                            ShowMsg(objModule.ManipulateModuleConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtModuleid.Text, txtModulename.Text, txtModuledesc.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A", rbtnStatus.SelectedValue));
                            objModule.gridPopulate(grvModuleDetails, ddlFinName.SelectedValue);
                            //objModule.gridPopulate(grvBranchDetails, ddlEntityName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Device Type Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objModule.ManipulateModuleConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtModuleid.Text, txtModulename.Text, txtModuledesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A", rbtnStatus.SelectedValue));
                        objModule.gridPopulate(grvModuleDetails, ddlFinName.SelectedValue);
                        //objModule.gridPopulate(grvBranchDetails, ddlEntityName.SelectedValue);
                    }
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    if (ViewState["DelFlag"].ToString() == "Approved")
                    {


                        ShowMsg(objModule.ManipulateModuleConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtModuleid.Text, txtModulename.Text, txtModuledesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Delete", "A", rbtnStatus.SelectedValue));
                        objModule.gridPopulate(grvModuleDetails, ddlFinName.SelectedValue);
                       // objModule.gridPopulate(grvBranchDetails, ddlEntityName.SelectedValue);

                    }
                    else if (ViewState["DelStFlag"].ToString() == "Pending" && ViewState["DelFlag"].ToString() == "Rejected")
                    {
                        ShowMsg(objModule.ManipulateModuleConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtModuleid.Text, txtModulename.Text, txtModuledesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "A", rbtnStatus.SelectedValue));
                        objModule.gridPopulate(grvModuleDetails, ddlFinName.SelectedValue);
                        //objModule.gridPopulate(grvBranchDetails, ddlEntityName.SelectedValue);
                        clearAll();
                    }
                    else
                    {
                        ShowMsg(objModule.ManipulateModuleConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtModuleid.Text, txtModulename.Text, txtModuledesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty, rbtnStatus.SelectedValue));
                        objModule.gridPopulate(grvModuleDetails, ddlFinName.SelectedValue);
                        //objModule.gridPopulate(grvBranchDetails, ddlEntityName.SelectedValue);
                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else
                {
                    ShowMsg(objModule.ManipulateModuleConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtModuleid.Text, txtModulename.Text, txtModuledesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty, rbtnStatus.SelectedValue));
                    objModule.gridPopulate(grvModuleDetails, ddlFinName.SelectedValue);
                    //objModule.gridPopulate(grvBranchDetails, ddlEntityName.SelectedValue);
                }
                clearAll();
                objModule.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Device Type Saved Successfully");
            }

            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                objModule.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Module  Details trying to Delete");

                if (Session["Mode"].ToString() == "C")
                {
                    lblReason.Visible = true;
                    ddlReason.Visible = true;
                    ddlReason.Enabled = true;
                    txtRemarks.Enabled = true;
                    txtRemarks.Visible = true;
                    lblRemark.Visible = true;
                    if (ddlReason.SelectedItem.Text == "--Select--" && txtRemarks.Text == string.Empty)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Eneter Remarks and Reason');", true);
                        return;
                    }
                    else
                    {
                        if (ViewState["DelFlag"].ToString() == "Approved" && ViewState["DelStFlag"].ToString() == "Pending")
                        {
                            ShowMsg(objModule.ManipulateModuleConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtModuleid.Text, txtModulename.Text, txtModuledesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnStatus.SelectedValue));
                            objModule.gridPopulate(grvModuleDetails, ddlFinName.SelectedValue);
                            //objModule.gridPopulate(grvBranchDetails, ddlEntityName.SelectedValue);
                            clearAll();
                        }

                        else if (ViewState["DelFlag"].ToString() == "Approved")
                        {
                            ShowMsg(objModule.ManipulateModuleConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtModuleid.Text, txtModulename.Text, txtModuledesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "DA", rbtnStatus.SelectedValue));
                            objModule.gridPopulate(grvModuleDetails, ddlFinName.SelectedValue);
                           // objModule.gridPopulate(grvBranchDetails,ddlEntityName.SelectedValue);
                            clearAll();
                        }
                        else
                        {
                            ShowMsg(objModule.ManipulateModuleConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtModuleid.Text, txtModulename.Text, txtModuledesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnStatus.SelectedValue));
                            objModule.gridPopulate(grvModuleDetails, ddlFinName.SelectedValue);
                           // objModule.gridPopulate(grvBranchDetails, ddlEntityName.SelectedValue);
                            clearAll();
                        }
                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg(objModule.ManipulateModuleConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtModuleid.Text, txtModulename.Text, txtModuledesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnStatus.SelectedValue));
                    objModule.gridPopulate(grvModuleDetails, ddlFinName.SelectedValue);
                    //objModule.gridPopulate(grvBranchDetails, ddlEntityName.SelectedValue);
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    ddlReason.Enabled = false;
                    txtRemarks.Enabled = false;
                    txtRemarks.Visible = false;
                    lblRemark.Visible = false;
                    clearAll();
                }
                else if (Session["Mode"].ToString() == "M")
                {
                    ShowMsg(objModule.ManipulateModuleConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtModuleid.Text, txtModulename.Text, txtModuledesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "P", rbtnStatus.SelectedValue));
                    objModule.gridPopulate(grvModuleDetails, ddlFinName.SelectedValue);
                    //objModule.gridPopulate(grvBranchDetails, ddlEntityName.SelectedValue);
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    ddlReason.Enabled = false;
                    txtRemarks.Enabled = false;
                    txtRemarks.Visible = false;
                    lblRemark.Visible = false;
                    clearAll();
                }
                objModule.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Module Type  Deleted");
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objModule.Write("DevicetypeConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Config_Module.aspx", false);
        }


        protected void grvModuleDetails_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                objModule.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Module Type Binding");
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";
                ddlFinName.ClearSelection();
                ddlFinName.Items.FindByText(grvModuleDetails.Rows[grvModuleDetails.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                ddlEntityName.ClearSelection();
                //objModule.BindEntityForModule(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
                //ddlEntityName.Items.FindByText(grvBranchDetails.Rows[grvBranchDetails.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "")).Selected = true;
                ddlEntityName.Text = grvModuleDetails.Rows[grvModuleDetails.SelectedIndex].Cells[1].Text.Trim();
                txtModuleid.Text = grvModuleDetails.Rows[grvModuleDetails.SelectedIndex].Cells[2].Text.Trim();
                txtModulename.Text = grvModuleDetails.Rows[grvModuleDetails.SelectedIndex].Cells[3].Text.Trim();
                txtModuledesc.Text = grvModuleDetails.Rows[grvModuleDetails.SelectedIndex].Cells[4].Text.Trim();
                ViewState["KeyValue"] = grvModuleDetails.Rows[grvModuleDetails.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                ViewState["DelFlag"] = grvModuleDetails.Rows[grvModuleDetails.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "");
                ViewState["DelStFlag"] = grvModuleDetails.Rows[grvModuleDetails.SelectedIndex].Cells[7].Text.Replace("&nbsp;", "");
                rbtnStatus.SelectedValue = grvModuleDetails.Rows[grvModuleDetails.SelectedIndex].Cells[8].Text.Replace("&nbsp;", "");
               // objModule.gridPopulate(grvBranchDetails, ddlFinName.SelectedValue);
               // objModule.gridPopulate(grvBranchDetails,ddlEntityName.SelectedValue);
                btnEdit.Visible = true;
                btnNew.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = true;
                btnCancel.Visible = true;
                if (Session["Mode"].ToString() == "M")
                {
                    btnNew.Visible = false;
                    btnEdit.Visible = true;
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    btnNew.Visible = false;
                    btnEdit.Visible = false;
                    btnSave.Visible = true;
                    btnSave.Text = "Authorize";
                    btnSave.Enabled = true;
                    btnDelete.Visible = true;
                    btnDelete.Text = "De-Authorize";
                    btnDelete.Enabled = true;
                }

                objModule.Write("ModuleConfig:- On grvModuleDetails_SelectedIndexChanged Showed the Module Details in the corresponding Controls,'" + ddlFinName.SelectedItem.Text + "','" + ddlEntityName.SelectedItem.Text + "','" + txtModuleid.Text.Trim() + "','" + txtModulename.Text.Trim() + "','" + txtModuledesc.Text.Trim() + "'", Session["LogFileName"].ToString());
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objModule.Write("ModuleConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void grvModuleDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (Session["Mode"].ToString() == "M")
            {

            }
            else
            {

            }
        }

        private void clearAll()
        {
            lockTextBoxes();
            objModule.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            ddlFinName.Focus();
            grvModuleDetails.Enabled = true;
            grvModuleDetails.SelectedIndex = -1;
            ddlFinName.SelectedValue = "0";
            ddlEntityName.SelectedValue = "0";
            txtModuleid.Text = "";
            txtModulename.Text = "";
            txtModuledesc.Text = "";

        }

        void lockTextBoxes()
        {
            if (Session["Mode"].ToString() == "C")
            {
                btnSave.Visible = true;
                btnNew.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = true;
                btnDelete.Text = "De-Authorize";
                btnSave.Text = "Authorize";
                ddlFinName.Enabled = true;
                ddlReason.Enabled = false;
                txtRemarks.Enabled = false;
                btnCancel.Visible = false;
                lblReason.Enabled = false;
                lblRemark.Enabled = false;

                ddlReason.Visible = false;
                txtRemarks.Visible = false;
                lblReason.Visible = false;
                lblRemark.Visible = false;
                ddlReason.SelectedIndex = -1;
                txtRemarks.Text = string.Empty;

                ddlFinName.Enabled = false;
                ddlEntityName.Enabled = false;
                txtModuleid.Enabled = false;
                txtModulename.Enabled = false;
                txtModuledesc.Enabled = false;
                rbtnStatus.Enabled = false;



            }
            else if (Session["Mode"].ToString() == "M")
            {
                btnNew.Visible = true;
                btnNew.Enabled = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;
                ddlFinName.Enabled = false;
                ddlEntityName.Enabled = false;
                txtModuleid.Enabled = false;
                txtModulename.Enabled = false;
                txtModuledesc.Enabled = false;
                rbtnStatus.Enabled = false;

            }
            else
            {
                ddlFinName.Enabled = false;
                ddlEntityName.Enabled = false;
                txtModuleid.Enabled = false;
                txtModulename.Enabled = false;
                txtModuledesc.Enabled = false;


                btnSave.Visible = false;
                btnNew.Visible = true;
                btnDelete.Visible = false;
                btnEdit.Visible = false;
                rbtnStatus.Enabled = false;
            }
        }
        void unlockTextBoxes()
        {
            //txtDeviceid.Enabled = true;
            txtModulename.Enabled = true;
            txtModuledesc.Enabled = true;
            ddlEntityName.Enabled = true;
            rbtnStatus.Enabled = true;
            if (Session["PFinId"].ToString() == "")
                ddlFinName.Enabled = true;
            else
                ddlFinName.Enabled = false;
        }

        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlFinName.SelectedValue != "0")
            {
                grvModuleDetails.Enabled = true;
                grvModuleDetails.SelectedIndex = -1;
                //objBin.BindEntityForBin(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
            }
            grvModuleDetails.Visible = true;
            objModule.gridPopulate(grvModuleDetails, ddlFinName.SelectedValue);

        }

        protected void ddlEntityName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlEntityName.SelectedValue != "0")
            {
                grvModuleDetails.Enabled = true;
                grvModuleDetails.SelectedIndex = -1;
                //objModule.BindEntityForModule(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
            }
            grvModuleDetails.Visible = true;
           // objModule.gridPopulate(grvModuleDetails, ddlEntityName.SelectedValue);

        }

        private void ShowMsg(string Msg)
        {
            lblMsg.Visible = true;
            if (Msg.Contains("^")) { lblMsg.ForeColor = System.Drawing.Color.Red; }
            else { lblMsg.ForeColor = System.Drawing.Color.Green; }
            if (Session["Mode"].ToString() == "M")
            {
                lblMsg.Text = Msg.ToString().Replace("^", "");
            }
            else if (Session["Mode"].ToString() == "C")
            {
                if (ddlReason.SelectedValue == "0")
                { lblMsg.Text = Msg.ToString().Replace("^", ""); }
                else
                { lblMsg.Text = Msg.ToString().Replace("^", ""); }
            }
            else
            { lblMsg.Text = Msg.ToString().Replace("^", ""); }
        }
    }
}