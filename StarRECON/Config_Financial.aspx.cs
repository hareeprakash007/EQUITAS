using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;
using Recon_Common;
using Recon_Configuration;
using Recon_TaskOperations;
using System.Xml;
using System.Text; 
namespace StarRecon
{
    public partial class Config_Financial : System.Web.UI.Page
    {
        BL_Config_Financial ObjFin = new BL_Config_Financial();
        ActivityLog log = new ActivityLog();
        public string ScreenName = "Financial Configuration";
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
                btnCancel1Fin.Attributes.Add("onclick", "return confirm('Do you want to Cancel');");

                if (!IsPostBack)

                {
                    ObjFin.PFinIdPopulation(ddlPartentFinId);
                    ObjFin.GridPopulation(grvFinancialInstitutions, Request.QueryString["Mode"].ToString(), Session["ISSUPERADMIN"].ToString());
                    ObjFin.BindReasonCode(ddlReason, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                    lblFinID.Visible = false;
                    txtFinID.Visible = false;
                    txtFinName.ReadOnly = true;
                    txtFinDesc.ReadOnly = true;
                    ddlPartentFinId.Enabled = false;
                    grvFinancialInstitutions.Visible = true;
                    pnlFinDetail.Visible = true;
                    btnCancel1Fin.Visible = true;
                    btnCancelFin.Visible = false;
                    btnCancelFin.Text = "De-Authorize";
                    ddlReason.Visible = false;
                    lblReason.Visible = false;
                    lblRemarks.Visible = false;
                    txtRemarks.Visible = false;
                    if (Request.QueryString["Mode"].ToString() == "1")
                    {

                        clearAll();
                        unlockTextBoxes();
                        ApproveRejectStatus = "P";
                        txtFinName.Focus();
                        btnNewFin.Visible = false;
                        btnEditFin.Visible = false;
                        btnSaveFin.Visible = true;
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        lblRemarks.Visible = false;
                        txtRemarks.Visible = false;
                        ddlPartentFinId.SelectedIndex = 0;
                        btnDeleteFin.Visible = false;
                        ViewState["Save_FlagFin"] = 1;
                        ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "New Click");
                        grvFinancialInstitutions.Visible = false;
                        btnSaveFin.Text = "Save";
                        btnSaveFin.Enabled = true;
                        btnCancelFin.Visible = false;
                    }
                    else if (Request.QueryString["Mode"].ToString() == "2")
                    {
                        unlockTextBoxes();
                       
                        btnNewFin.Visible = false;
                        btnDeleteFin.Visible = false;
                        btnEditFin.Visible = false;
                        btnSaveFin.Visible = true;
                        ddlPartentFinId.Enabled = true;
                        ViewState["Save_FlagFin"] = 2;
                        btnDeleteFin.Visible = false;
                        txtFinName.Enabled = false;
                        txtFinDesc.Enabled = false;
                        ddlPartentFinId.Enabled = false;
                        btnSaveFin.Visible = false;
                        ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "Edit Click");
                    }
                    else if (Request.QueryString["Mode"].ToString() == "3")
                    {
                        unlockTextBoxes();
                        btnNewFin.Visible = false;
                        btnDeleteFin.Visible = false;
                        btnEditFin.Visible = false;
                        btnSaveFin.Visible = true;
                        ddlPartentFinId.Enabled = true;
                        ViewState["Save_FlagFin"] = 2;
                        btnDeleteFin.Visible = false;
                        txtFinName.Enabled = false;
                        txtFinDesc.Enabled = false;
                        ddlPartentFinId.Enabled = false;
                        btnSaveFin.Visible = false;
                        ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "Delete Click");
                    }
                    else if (Request.QueryString["Mode"].ToString() == "6")
                    {
                        //txtFinName.Enabled = false;
                        //txtFinDesc.Enabled = false;
                        //txtFinID.Enabled = false;
                        //txtRemarks.Enabled = false;
                        //btnCancelFin.Visible = false;
                        //btnDeleteFin.Visible = false;
                        //btnEditFin.Visible = false;
                        //btnNewFin.Visible = false;
                        //btnSaveFin.Visible = false;
                        //ddlReason.Visible = false;
                        //lblReason.Visible = false;
                        //txtRemarks.Visible = false;
                        //lblRemarks.Visible = false;
                        pnlFinDetail.Visible = false;
                        grvFinancialInstitutions.Visible = true;
                    }
                    else if ((HttpContext.Current.Session["MODE"].ToString() == "C") || (Request.QueryString["Mode"].ToString() == "4"))
                    {
                        btnNewFin.Visible = false;
                        btnEditFin.Visible = false;
                        btnCancelFin.Visible = true;
                        btnSaveFin.Visible = true;
                        btnCancelFin.Text = "De-Authorize";
                        btnSaveFin.Text = "Authorize";
                        txtFinID.Enabled = false;
                        txtFinName.Enabled = false;
                        txtFinDesc.Enabled = false;
                       
                       
                        btnDeleteFin.Visible = false;
                        ObjFin.PFinIdPopulation(ddlPartentFinId);
                        ObjFin.GridPopulation(grvFinancialInstitutions, Request.QueryString["Mode"].ToString(), Session["ISSUPERADMIN"].ToString());
                        
                        grvFinancialInstitutions.DataSource=
                        grvFinancialInstitutions.Visible = true;

                        ObjFin.BindReasonCode(ddlReason, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                        ddlReason.Visible = true;
                        lblReason.Visible = true;
                        lblRemarks.Visible = true;
                        txtRemarks.Visible = true;
                    }
                    else if (Request.QueryString["Mode"].ToString() == "5")
                    {
                        btnNewFin.Visible = false;
                        btnEditFin.Visible = false;
                        btnCancelFin.Visible = true;
                        btnSaveFin.Visible = true;
                        btnCancelFin.Text = "De-Authorize";
                        btnSaveFin.Text = "Authorize";
                        txtFinID.Enabled = false;
                        txtFinName.Enabled = false;
                        txtFinDesc.Enabled = false;
                        ddlReason.Visible = true;
                        lblReason.Visible = true;
                        lblRemarks.Visible = true;
                        txtRemarks.Visible = true;
                        btnDeleteFin.Visible = false;

                        ObjFin.PFinIdPopulation(ddlPartentFinId);
                        ObjFin.GridPopulation(grvFinancialInstitutions, Request.QueryString["Mode"].ToString(), Session["ISSUPERADMIN"].ToString());
                        ObjFin.BindReasonCode(ddlReason, HttpContext.Current.Session["FinId"].ToString(), ScreenName);

                    }

                    else
                    {
                        btnNewFin.Visible = true;
                        btnEditFin.Visible = false;
                        btnSaveFin.Visible = false;
                        btnDeleteFin.Visible = false;
                        txtFinID.Enabled = false;
                        txtFinName.Enabled = false;
                        txtFinDesc.Enabled = false;
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        lblRemarks.Visible = false;
                        txtRemarks.Visible = false;
                    }
                    ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "Loaded");
                    ddlPartentFinId.Visible = false;
                    lblPartentFinId.Visible = false;
                }
                
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjFin.Write("FinDetailConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            clearAll();
            unlockTextBoxes();
            txtFinName.Focus();
            btnNewFin.Visible = false;
            btnEditFin.Visible = false;
            btnSaveFin.Visible = true;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
            ddlPartentFinId.SelectedIndex = 0;
            btnDeleteFin.Visible = false;
            ViewState["Save_FlagFin"] = 1;
            ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "New Click");
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            unlockTextBoxes();
            grvFinancialInstitutions.Enabled = false;
            btnNewFin.Visible = false;
            btnDeleteFin.Visible = false;
            btnEditFin.Visible = false;
            btnSaveFin.Visible = true;
            ddlPartentFinId.Enabled = true;
            ViewState["Save_FlagFin"] = 2;
            txtFinName.Enabled = false;

            ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "Edit Click");
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                ApproveRejectStatus = "P";
                if (HttpContext.Current.Session["MODE"].ToString() == "D" || HttpContext.Current.Session["MODE"].ToString() == "M")
                {
                    
                    ShowMsg(ObjFin.Manipulate(ViewState["FinID"].ToString(), string.Empty, string.Empty, "Delete", ddlPartentFinId.SelectedValue, "F", HReason.Value, HRemarks.Value,""));
                    if (ApproveRejectStatus == "D")
                    {
                        lblFinancialVal.ForeColor = System.Drawing.Color.Green;
                        lblFinancialVal.Text = "Financial Details Deleted Successfully";
                    }
                    if (ApproveRejectStatus == "M")
                    {
                        lblFinancialVal.ForeColor = System.Drawing.Color.Green;
                        lblFinancialVal.Text = "Financial has been Deleted Successfully  and waiting for Authorization...!";
                    }
                    ObjFin.GridPopulation(grvFinancialInstitutions, Request.QueryString["Mode"].ToString(), Session["ISSUPERADMIN"].ToString());
                    
                    clearAll();
                    lockTextBoxes();
                    ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "Deleted");
                    btnNewFin.Visible = false;
                    btnDeleteFin.Visible = false;
                    
                }
            }
            catch (Exception ex)
            {
                log.Write(ScreenName + "Delete Financial" + ex.Message);
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {

                string msg = string.Empty;
                int Save_FlagFin = 0;
                if ((Session["MODE"].ToString() == "C") || (Request.QueryString["Mode"].ToString() == "4"))
                {
                    btnSaveFin.Visible = true;
                    btnSaveFin.Text = "Authorize";
                    btnCancelFin.Visible = true;
                    btnCancelFin.Text = "De-Authorize";
                    ApproveRejectStatus = "A";
                    btnDeleteFin.Visible = false;
                    Save_FlagFin = 2;
                }
                else
                {
                    Save_FlagFin = Convert.ToInt32(ViewState["Save_FlagFin"].ToString());
                }
                if (Save_FlagFin == 1)
                {
                    if (txtFinName.Text.Trim() == "")
                    {
                        lblFinancialVal.ForeColor = System.Drawing.Color.Red;
                        lblFinancialVal.Text = "Financial Name Should not contain null value...!";
                        return;
                    }

                    if (txtFinName.Text.Trim().Contains("."))
                    {
                        lblFinancialVal.ForeColor = System.Drawing.Color.Red;
                        lblFinancialVal.Text = "Financial Name Should not contain dot character...!";
                        return;
                    }

                    if (txtFinDesc.Text.Trim() == "")
                    {
                        lblFinancialVal.ForeColor = System.Drawing.Color.Red;
                        lblFinancialVal.Text = "Financial Description Should not contain null value...!";
                        return;
                    }

                    if (!ObjFin.IsFinNameExist(txtFinName.Text.Trim().ToUpper()))
                    {
                        if (Session["MODE"].ToString() == "M")
                            ApproveRejectStatus = "P";
                        if (Session["MODE"].ToString() == "D")
                            ApproveRejectStatus = "D";
                        ShowMsg(ObjFin.Manipulate(txtFinID.Text, txtFinName.Text.Trim().ToUpper(), txtFinDesc.Text.Trim().ToUpper(), "Insert", ddlPartentFinId.SelectedValue, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text,""));
                        if (ApproveRejectStatus == "D")
                        {
                            lblFinancialVal.ForeColor = System.Drawing.Color.Green;
                            lblFinancialVal.Text = "Financial Details Inserted Successfully";
                            ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "Yet to Authorize");
                        }
                        if (ApproveRejectStatus == "P")
                        {
                            lblFinancialVal.ForeColor = System.Drawing.Color.Green;
                            lblFinancialVal.Text = "Financial has been Created and waiting for Authorization...!";
                            ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "Authorized");
                        }
                        ObjFin.GridPopulation(grvFinancialInstitutions, Request.QueryString["Mode"].ToString(), Session["ISSUPERADMIN"].ToString());
                        txtFinName.Text = string.Empty;
                        txtFinDesc.Text = string.Empty;
                        lockTextBoxes();
                        clearAll();
                        ddlPartentFinId.SelectedIndex = 0;
                    }
                    else
                    {
                      //ShowMsg("Financial Name already exists");
                        lblFinancialVal.ForeColor = System.Drawing.Color.Red;
                      lblFinancialVal.Text = "Financial Name already exists";
                    }
                    clearAll();
                }
                if (Save_FlagFin == 2)
                {
                    if (Session["MODE"].ToString() == "C")
                    {
                        if (ViewState["Fin_Name"].ToString() != txtFinName.Text)
                        {
                            if (!ObjFin.IsFinNameExist(txtFinName.Text.Trim().ToUpper()))
                            {
                                if (!ObjFin.IsFinIDExist(ViewState["FinID"].ToString()))
                                {
                                    ShowMsg(ObjFin.Manipulate(txtFinID.Text, txtFinName.Text.Trim().ToUpper(), txtFinDesc.Text.Trim().ToUpper(), "Update", ddlPartentFinId.SelectedValue, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, ""));
                                    if (ApproveRejectStatus == "A")
                                    {
                                        lblFinancialVal.ForeColor = System.Drawing.Color.Green;
                                        lblFinancialVal.Text = "Financial Details Approved Successfully";
                                        ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "Authorize");
                                    }
                                }
                                else
                                    ShowMsg(ObjFin.Manipulate(ViewState["FinID"].ToString(), txtFinName.Text.Trim().ToUpper(), txtFinDesc.Text.Trim().ToUpper(), "Update", ddlPartentFinId.SelectedValue, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, ""));
                                if (ApproveRejectStatus == "A")
                                {
                                    lblFinancialVal.ForeColor = System.Drawing.Color.Green;
                                    lblFinancialVal.Text = "Financial Details Approved Successfully";
                                    ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "Authorize");
                                }
                            }
                            else
                                //ShowMsg("Financial Name already exists");
                                lblFinancialVal.ForeColor = System.Drawing.Color.Red;
                                lblFinancialVal.Text = "Financial Name already exists";
                        }
                        
                        else
                        {
                            if (!ObjFin.IsFinIDExist(ViewState["FinID"].ToString()))
                                ShowMsg(ObjFin.Manipulate(txtFinID.Text, txtFinName.Text.Trim().ToUpper(), txtFinDesc.Text.Trim().ToUpper(), "Insert", ddlPartentFinId.SelectedValue, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, ""));
                            if (ApproveRejectStatus == "P")
                            {
                                lblFinancialVal.ForeColor = System.Drawing.Color.Green;
                                lblFinancialVal.Text = "Financial has been Updated Successfully  and waiting for Authorization...!";
                                ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "Yet to Authorize");
                            }
                            else
                                ShowMsg(ObjFin.Manipulate(ViewState["FinID"].ToString(), txtFinName.Text.Trim().ToUpper(), txtFinDesc.Text.Trim().ToUpper(), "Update", ddlPartentFinId.SelectedValue, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, ""));
                            if (ApproveRejectStatus == "A")
                            {
                                lblFinancialVal.ForeColor = System.Drawing.Color.Green;
                                lblFinancialVal.Text = "Financial Details Approved Successfully";
                                ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "Authorize");
                            }
                        }
                    }
                    else if (Request.QueryString["Mode"].ToString() == "4")
                    {
                        HttpContext.Current.Session["MODE"] = "C";
                        ShowMsg(ObjFin.Manipulate(txtFinID.Text, txtFinName.Text.Trim().ToUpper(), txtFinDesc.Text.Trim().ToUpper(), "Update", ddlPartentFinId.SelectedValue, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, ""));
                        if (ApproveRejectStatus == "A")
                            {
                                lblFinancialVal.ForeColor = System.Drawing.Color.Green;
                                lblFinancialVal.Text = "Financial Details Approved Successfully";
                                ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "Authorize");
                            }
                        btnSaveFin.Enabled = true;
                        btnCancelFin.Enabled = true;
                        btnSaveFin.Text = "Authorize";
                        btnCancelFin.Text = "De-Authorize";
                    }

                    else if (Request.QueryString["Mode"].ToString() == "5")
                    {
                        HttpContext.Current.Session["MODE"] = "C";
                        ApproveRejectStatus = "G";
                        HttpContext.Current.Session["MODE"] = "G";
                        ShowMsg(ObjFin.Manipulate(txtFinID.Text, txtFinName.Text.Trim().ToUpper(), txtFinDesc.Text.Trim().ToUpper(), "Update", ddlPartentFinId.SelectedValue, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, "D"));
                        if (ApproveRejectStatus == "G")
                        {
                            lblFinancialVal.Text = "Financial Delete Authorization Done Successfully...!";
                            lblFinancialVal.ForeColor = System.Drawing.Color.Green;
                            ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "Authorize");
                        }
                        HttpContext.Current.Session["MODE"] = "C";
                        btnSaveFin.Enabled = true;
                        btnCancelFin.Enabled = true;
                        btnSaveFin.Text = "Authorize";
                        btnCancelFin.Text = "De-Authorize";
                    }
                    else if (Session["MODE"].ToString() == "M")
                    {
                        if (!ObjFin.IsFinNameExist(txtFinName.Text.Trim().ToUpper()) && Save_FlagFin == 2)
                        {
                            ApproveRejectStatus = "P";
                            ShowMsg(ObjFin.Manipulate(ViewState["FinID"].ToString(), txtFinName.Text.Trim().ToUpper(), txtFinDesc.Text.Trim().ToUpper(), "Update", ddlPartentFinId.SelectedValue, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text,"")); 
                            //ShowMsg(ObjFin.Manipulate(txtFinID.Text, txtFinName.Text.Trim().ToUpper(), txtFinDesc.Text.Trim().ToUpper(), "Insert", ddlPartentFinId.SelectedValue, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text));
                            if (ApproveRejectStatus == "P")
                            {
                                //lblFinancialVal.Text = "Financial Details yet to Authorize";
                                ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "Yet to Authorize");
                            }
                        }
                        else
                        {
                            txtFinID.Enabled = false;
                            ApproveRejectStatus = "P";
                            ShowMsg(ObjFin.Manipulate(ViewState["FinID"].ToString(), txtFinName.Text.Trim().ToUpper(), txtFinDesc.Text.Trim().ToUpper(), "Update", ddlPartentFinId.SelectedValue, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text,""));
                            if (ApproveRejectStatus == "P")
                            {
                                //lblFinancialVal.Text = "Financial Details yet to Authorize";
                                ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "Yet to Authorize");
                            }
                        }
                    }
                    else if (Session["MODE"].ToString() == "D")
                    {
                        if (ViewState["Fin_Name"].ToString() != txtFinName.Text)
                        {
                            if (!ObjFin.IsFinNameExist(txtFinName.Text.Trim().ToUpper()))
                            {
                                ShowMsg(ObjFin.Manipulate(txtFinID.Text, txtFinName.Text.Trim().ToUpper(), txtFinDesc.Text.Trim().ToUpper(), "Update", ddlPartentFinId.SelectedValue, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, ""));
                                if (ApproveRejectStatus == "D")
                                {
                                    lblFinancialVal.ForeColor = System.Drawing.Color.Green;
                                    lblFinancialVal.Text = "Financial Details Inserted Successfully";
                                    ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "Saved");
                                }
                            }
                            else
                                //ShowMsg("Financial Name already exists");
                                lblFinancialVal.ForeColor = System.Drawing.Color.Red;
                                lblFinancialVal.Text = "Financial Name already exists";
                                ObjFin.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Configurtion", "Financial Already Exists");
                        }
                        else
                        {
                            txtFinID.Enabled = false;
                            ShowMsg(ObjFin.Manipulate(txtFinID.Text, txtFinName.Text.Trim().ToUpper(), txtFinDesc.Text.Trim().ToUpper(), "Update", ddlPartentFinId.SelectedValue, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, ""));
                        }
                        if (ApproveRejectStatus == "D")
                        {
                            lblFinancialVal.ForeColor = System.Drawing.Color.Green;
                            lblFinancialVal.Text = "Financial Details Inserted Successfully";
                        }
                    }


                    ObjFin.GridPopulation(grvFinancialInstitutions, Request.QueryString["Mode"].ToString(), Session["ISSUPERADMIN"].ToString());
                    clearAll();
                    lockTextBoxes();
                    if (Request.QueryString["Mode"].ToString() == "2")
                    { 
                        btnSaveFin.Visible = false;
                        btnNewFin.Visible = false;
                    }
                    else if ((Session["MODE"].ToString() == "C") || (Request.QueryString["Mode"].ToString() == "4") || (Request.QueryString["Mode"].ToString() == "5"))
                    {
                        btnSaveFin.Visible = true;
                        btnSaveFin.Text = "Authorize";
                        btnCancelFin.Visible = true;
                        btnCancelFin.Text = "De-Authorize";
                        btnSaveFin.Enabled = true;
                        btnCancelFin.Enabled = true;
                    }

                }
            }
            catch (Exception ex)
            {
                log.Write(ScreenName + "Financial Saved Successfully..." + ex.Message);
            }
        }
        protected void grvFinancialInstitutions_SelectedIndexChanged(object sender, EventArgs e)
        {
            lockTextBoxes();
            if ((HttpContext.Current.Session["MODE"].ToString() == "C") || (Request.QueryString["Mode"].ToString() == "4") || (Request.QueryString["Mode"].ToString() == "5"))
            {
                btnNewFin.Visible = false;
                btnEditFin.Visible = false;
                btnSaveFin.Visible = true;
                btnSaveFin.Text = "Authorize";
                btnDeleteFin.Visible = false;
                btnCancelFin.Visible = true;
                btnCancelFin.Text = "De-Authorize";
                ddlReason.Visible = true;
                lblReason.Visible = true;
                lblRemarks.Visible = true;
                txtRemarks.Visible = true;
                btnSaveFin.Enabled = true;
                btnCancelFin.Enabled = true;
                ViewState["Save_FlagFin"] = 2;

            }
            else if (Request.QueryString["Mode"].ToString() == "2")
            {
                btnEditFin.Visible = true;
                btnEditFin.Enabled = true;
                btnNewFin.Visible = false;
                btnDeleteFin.Visible = false;
                btnSaveFin.Visible = false;
            }
            else if (Request.QueryString["Mode"].ToString() == "3")
            {
                btnEditFin.Visible = false;
                btnEditFin.Enabled = false;
                btnNewFin.Visible = false;
                btnDeleteFin.Visible = true;
                btnDeleteFin.Enabled = true;
                btnSaveFin.Visible = false;
            }
            else
            {
                btnNewFin.Visible = false;
                btnEditFin.Visible = true;
                btnSaveFin.Visible = false;
                btnDeleteFin.Visible = true;
                lblFinID.Visible = true;
                txtFinID.Visible = true;
                lblReason.Visible = false;
                ddlReason.Visible = false;
                lblRemarks.Visible = false;
                txtRemarks.Visible = false;
                ViewState["Save_FlagFin"] = 2;
            }
            txtFinID.Text = grvFinancialInstitutions.Rows[grvFinancialInstitutions.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "");
            txtFinName.Text = grvFinancialInstitutions.Rows[grvFinancialInstitutions.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "");
            txtFinDesc.Text = grvFinancialInstitutions.Rows[grvFinancialInstitutions.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
            //ddlPartentFinId.SelectedValue = grvFinancialInstitutions.Rows[grvFinancialInstitutions.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
            HStatus.Value = grvFinancialInstitutions.Rows[grvFinancialInstitutions.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");

            //if (HttpContext.Current.Session["UserGroup"].ToString() == "2")
            //{
            //    ddlReason.SelectedValue = grvFinancialInstitutions.Rows[grvFinancialInstitutions.SelectedIndex].Cells[9].Text.Replace("&nbsp;", "");
            //    txtRemarks.Text= grvFinancialInstitutions.Rows[grvFinancialInstitutions.SelectedIndex].Cells[10].Text.Replace("&nbsp;", "");
            //    if (grvFinancialInstitutions.Rows[grvFinancialInstitutions.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "") == "REJECTED")
            //    {
            //        btnSaveFin.Enabled = false;
            //        btnSaveFin.Text = "Authorize";
            //    }
            //}
            ViewState["Fin_Name"] = txtFinName.Text;
            ViewState["FinID"] = txtFinID.Text;
        }
        protected void grvFinancialInstitutions_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                if (Request.QueryString["Mode"].ToString() == "2")
                {
                    e.Row.Cells[16].Text = "Select For Edit";
                }
                else if (Request.QueryString["Mode"].ToString() == "3")
                {
                    e.Row.Cells[16].Text = "Select For Delete";
                }
                else
                {
                    e.Row.Cells[16].Text = "Select For Edit/Delete";
                }
            }
            
                if (Session["MODE"].ToString() == "M")
                {
                    //e.Row.Cells[5].Style.Add("display", "none");
                    //e.Row.Cells[6].Style.Add("display", "none");
                    //e.Row.Cells[8].Style.Add("display", "none"); 
                }
                else if (Session["MODE"].ToString() == "C")
                {
                }
                else if (Session["MODE"].ToString() == "D")
                {
                    e.Row.Cells[4].Style.Add("display", "none");
                    e.Row.Cells[5].Style.Add("display", "none");
                    e.Row.Cells[6].Style.Add("display", "none");
                    e.Row.Cells[7].Style.Add("display", "none");
                    e.Row.Cells[8].Style.Add("display", "none");
                    e.Row.Cells[9].Style.Add("display", "none");
                    e.Row.Cells[10].Style.Add("display", "none");
                    e.Row.Cells[11].Style.Add("display", "none");
                    e.Row.Cells[12].Style.Add("display", "none");
                    e.Row.Cells[13].Style.Add("display", "none");
                    e.Row.Cells[14].Style.Add("display", "none");
                    e.Row.Cells[15].Style.Add("display", "none");
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    BL_Config_ReasonCode ObjReason = new BL_Config_ReasonCode();
                    string Reason_code = e.Row.Cells[14].ToString();
                    string Reason = ObjReason.BindReasonForGridCell(Reason_code);
                    e.Row.Cells[14].Text = Reason;
                }
                e.Row.Cells[16].Visible = true;
                if (Request.QueryString["Mode"].ToString() == "6")
                {
                    e.Row.Cells[16].Visible = false;
                }
                e.Row.Cells[3].Visible = false;
                e.Row.Cells[9].Visible = false;
                e.Row.Cells[10].Visible = false;
                e.Row.Cells[11].Visible = false;
                e.Row.Cells[12].Visible = false;
                e.Row.Cells[13].Visible = false;
        }
        private void clearAll()
        {
            lockTextBoxes();
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                txtFinID.Text = string.Empty;
                txtFinName.Text = string.Empty;
                txtFinDesc.Text = string.Empty;
                ddlPartentFinId.SelectedValue = "";
                lblFinID.Visible = false;
                txtFinID.Visible = false;
                btnNewFin.Visible = false;
                btnEditFin.Visible = false;
                btnSaveFin.Visible = true;
                btnDeleteFin.Visible = false;
                btnSaveFin.Text = "Authorize";
                ddlReason.SelectedValue = "0";
                txtRemarks.Text = "";
                btnSaveFin.Enabled = false;
                btnCancelFin.Visible = true;
                btnCancelFin.Text = "Reject";
                btnCancelFin.Enabled = false;
                grvFinancialInstitutions.Enabled = true;
                grvFinancialInstitutions.SelectedIndex = -1;
            }
            else
            {
                txtFinName.Focus();
                txtFinID.Text = string.Empty;
                txtFinName.Text = string.Empty;
                txtFinDesc.Text = string.Empty;
                ddlPartentFinId.SelectedValue = "";
                lblFinID.Visible = false;
                txtFinID.Visible = false;
                btnNewFin.Visible = true;
                btnEditFin.Visible = false;
                btnSaveFin.Visible = false;
                btnDeleteFin.Visible = false;
                grvFinancialInstitutions.Enabled = true;
                grvFinancialInstitutions.SelectedIndex = -1;
            }

            if (Request.QueryString["Mode"].ToString() == "1")
            {
                unlockTextBoxes();
                ApproveRejectStatus = "P";
                txtFinName.Focus();
                btnNewFin.Visible = false;
                btnEditFin.Visible = false;
                btnSaveFin.Visible = true;
                lblReason.Visible = false;
                ddlReason.Visible = false;
                lblRemarks.Visible = false;
                txtRemarks.Visible = false;
                ddlPartentFinId.SelectedIndex = 0;
                btnDeleteFin.Visible = false;
                ViewState["Save_FlagFin"] = 1;
            }

        }
        void lockTextBoxes()
        {
            txtFinName.ReadOnly = true;
            txtFinDesc.ReadOnly = true;
            txtFinID.Enabled = false;
            txtFinName.Enabled = false;
            txtFinDesc.Enabled = false;
            ddlPartentFinId.Enabled = false;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;


        }
        void unlockTextBoxes()
        {
            txtFinName.ReadOnly = false;
            txtFinDesc.ReadOnly = false;
            txtFinID.Enabled = false;
            txtFinName.Enabled = true;
            txtFinDesc.Enabled = true;
            ddlPartentFinId.Enabled = true;
            lblReason.Visible = false;
            ddlReason.Visible = false;
            lblRemarks.Visible = false;
            txtRemarks.Visible = false;
        }
        private void ShowMsg(string Msg)
        {
            lblFinancialVal.Text = Msg;
        }
        protected void btnCancel1Fin_Click(object sender, EventArgs e)
        {
            Response.Redirect("Recon.aspx", false);
        }
        protected void btnCancelFin_Click(object sender, EventArgs e)
        {

            if (txtFinName.Text.Trim() == "")
            {
                lblFinancialVal.ForeColor = System.Drawing.Color.Red;
                lblFinancialVal.Text = "Please Select Financial Name...!";
                return;
            }

            if ((Session["MODE"].ToString() == "C") || (Request.QueryString["Mode"].ToString() == "4") || (Request.QueryString["Mode"].ToString() == "5"))
            {
                btnDeleteFin.Visible = false;
                btnCancelFin.Visible = true;
                btnCancelFin.Text = "De-Authorize";
                ApproveRejectStatus = "P";
                if (Request.QueryString["Mode"].ToString() == "4") { ApproveRejectStatus = "R"; }
                else if (Request.QueryString["Mode"].ToString() == "5") { ApproveRejectStatus = "G"; }
                if (ddlReason.SelectedValue == "0" && txtRemarks.Text == "")
                {
                   
                    //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Reason & Remarks');", true);
                    lblFinancialVal.ForeColor = System.Drawing.Color.Red;
                    lblFinancialVal.Text = "Please Select the Reject Reason or Enter the Remarks. ...!";
                    return;
                }
                else
                {
                    HttpContext.Current.Session["MODE"] = "C";
                    ShowMsg(ObjFin.Manipulate(txtFinID.Text, txtFinName.Text.Trim().ToUpper(), txtFinDesc.Text.Trim().ToUpper(), "Update", ddlPartentFinId.SelectedValue, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text, HStatus.Value));
                    if ((ApproveRejectStatus == "P") || (ApproveRejectStatus == "R") || (ApproveRejectStatus == "G"))
                    {
                        lblFinancialVal.ForeColor = System.Drawing.Color.Green;
                        lblFinancialVal.Text = "Financial Details has been De-Authorized...!";
                    }
                    ObjFin.GridPopulation(grvFinancialInstitutions, Request.QueryString["Mode"].ToString(), Session["ISSUPERADMIN"].ToString());
                }
            }
                
            clearAll();
            lockTextBoxes();
            btnSaveFin.Visible = true;
            btnCancelFin.Text = "De-Authorize";
            btnSaveFin.Text = "Authorize";
            btnNewFin.Visible = false;
            btnCancelFin.Enabled = true;
            btnSaveFin.Enabled = true;
           
        }

        //private void ddlReason_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    System.Web.UI.WebControls.DropDownList lst =(System.Web.UI.WebControls.DropDownList)sender;
        //    DataGridItem dgi = lst.Parent as DataGridItem;
        //    var ddl1 = ((DropDownList)(grvFinancialInstitutions.FindControl("ddlReason")));
        //    ddl1 = (DropDownList)sender;
        //    HReason.Value = dgi.Cells[10].Text;
        //    ViewState["Hreason"] = HReason.Value;
        //}


        //private void txtRemarks_TextChanged(object sender, EventArgs e)
        //{
        //    var txtbx = ((TextBox)(grvFinancialInstitutions.FindControl("txtRemarks")));
        //    txtbx = (TextBox)sender;
        //    HRemarks.Value = txtbx.Text;
        //    ViewState["HRemarks"] = HRemarks.Value;

        //}
        ////    DropDownList ddl = (DropDownList)sender;
        //    DropDownList ddVP = new DropDownList();
        //    int ddlId = ((GridViewRow)(ddl.Parent.Parent)).RowIndex;
        //    ddVP.ID = "ddVP" + ddlId.ToString();
        //   // HReason.Value = "true"; // Hidden field which will let us know that 1st drop down list of a datarow has been selected
        //    HReason.Value = ddl.SelectedValue.ToString();// This is the value for that selected item
        //    ViewState["Hreason"]= HReason.Value;
        //}

    }
}