using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.IO;
using System.Drawing;

namespace StarRecon
{
    public partial class Config_Exception : System.Web.UI.Page
    {
        //private string ScreenName = "Exception Configuration Page";
        BL_Config_Exception objException = new BL_Config_Exception();
        string Msg = string.Empty;
        string pagename = "";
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
                    //activityLog.Write("ExConfig:- Exception Configuration screen appear", Session["LogFileName"].ToString());
                    objException.Write("Exception Configuration Screen", Session["LogFileName"].ToString());
                    objException.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "ExConfig", "Exception Configuration Screen");
                    objException.BindFinancial(ddlFinName, HttpContext.Current.Session["FinID"].ToString(), true);
                    objException.BindReasonCode(ddlReason, Session["FinId"].ToString(), pagename);
                    objException.GridPopulation(grvExceptionConfig,ddlFinName.SelectedValue.ToString());
                    lockTextBoxes();
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objException.Write("ExConfig -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            ddlEntity.Focus();
            ddlExcFieldName.Enabled = true;
            txtExcFieldValue.Enabled = true;
            btnEdit.Visible = false;
            btnDelete.Visible = false;
            btnSave.Enabled = true;
            btnSave.Visible = true;
            ViewState["Save_Flag"] = "Update";
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearALL();
            lockTextBoxes();
            grvExceptionConfig.SelectedIndex = -1;
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["Mode"].ToString() != "M")
                {
                    lblReason.Visible = true;
                    ddlReason.Visible = true;
                    lblRemark.Visible = true;
                    txtRemarks.Visible = true;
                    if (ddlReason.SelectedItem.Text == "--Select--" && txtRemarks.Text == string.Empty)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Enter Remark and select Reasoncode');", true);
                        return;
                    }
                    else
                    {
                        ShowMsg(objException.DeleteException(ddlFinName.SelectedValue, ddlEntity.SelectedValue, ddlExcFieldName.SelectedItem.Text, txtExcFieldValue.Text, Session["UserName"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), ddlReason.SelectedValue.ToString(), txtRemarks.Text));
                        objException.GridPopulation(grvExceptionConfig, ddlFinName.SelectedValue);
                        clearALL();
                        lockTextBoxes();
                        //btnNew.Visible = true;
                        //btnEdit.Visible = false;
                        //btnDelete.Visible = false;
                    }
                }
                else
                {
                    ShowMsg(objException.DeleteException(ddlFinName.SelectedValue, ddlEntity.SelectedValue, ddlExcFieldName.SelectedItem.Text, txtExcFieldValue.Text, Session["UserName"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), ddlReason.SelectedValue.ToString(), txtRemarks.Text));
                    objException.GridPopulation(grvExceptionConfig, ddlFinName.SelectedValue);
                    clearALL();
                    btnNew.Visible = true;
                    btnEdit.Visible = false;
                    btnDelete.Visible = false;
                }
            }
            catch (Exception ex)
            {
                objException.Write("Error Catched: On Deleting the Exception Config,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objException.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Execption Configuration", ex.Message.ToString());
            }
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            unlockTextBoxes();
            ddlExcFieldName.Enabled = false;
            txtExcFieldValue.Enabled = false;
            ddlEntity.Focus();
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnDelete.Visible = false;
            btnCancel.Visible = true;
            ViewState["Save_Flag"] = "1";
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["Mode"].ToString() == "M")
                {
                    if (ViewState["Save_Flag"].ToString() == "1")
                    {
                        if (!objException.checkExceptionConfig(ddlFinName.SelectedValue, ddlEntity.SelectedValue, ddlExcFieldName.SelectedItem.Text,txtExcFieldValue.Text))
                        {
                            ShowMsg(objException.SaveException(ddlFinName.SelectedValue, ddlEntity.SelectedValue, ddlExcFieldName.SelectedItem.Text, txtExcFieldValue.Text, string.Empty, string.Empty, "Insert"));
                            objException.GridPopulation(grvExceptionConfig, ddlFinName.SelectedValue);
                        }
                        else
                        {
                        lblMsg.Visible = true;
                        lblMsg.Text = "Exception value already exist";
                        lblMsg.ForeColor = Color.Red;
                        }
                    }
                        else
                        {
                            ShowMsg(objException.UpdateException(ddlFinName.SelectedValue, ddlEntity.SelectedValue, ddlExcFieldName.SelectedItem.Text, txtExcFieldValue.Text, Session["UserName"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), ddlReason.SelectedValue.ToString(), txtRemarks.Text));
                            objException.GridPopulation(grvExceptionConfig, ddlFinName.SelectedValue);
                        }
                    }
                    else
                    {
                        ShowMsg(objException.UpdateException(ddlFinName.SelectedValue, ddlEntity.SelectedValue, ddlExcFieldName.SelectedItem.Text, txtExcFieldValue.Text, Session["UserName"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), ddlReason.SelectedValue.ToString(), txtRemarks.Text));
                        objException.GridPopulation(grvExceptionConfig, ddlFinName.SelectedValue);
                    }
               clearALL();
               lockTextBoxes();    
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objException.Write("ExceptionConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        void clearALL()
        {
            ddlFinName.SelectedIndex = -1;
            ddlEntity.Enabled = false;
            ddlEntity.SelectedIndex = -1;
            ddlExcFieldName.SelectedIndex = -1;
            ddlExcFieldName.Enabled = false;
            txtExcFieldValue.Text = "";
            txtExcFieldValue.Enabled = false;
            ddlFinName.Enabled = false;
            ddlEntity.Focus();
            grvExceptionConfig.SelectedIndex = -1;
            ddlReason.ClearSelection();
            txtRemarks.Text = string.Empty;
        }
        void buttonEnabled(bool flag)
        {
            btnEdit.Enabled = flag;
            btnSave.Enabled = flag;
            btnDelete.Enabled = flag;
        }
        void lockTextBoxes()
        {
            if (Session["Mode"].ToString() == "M")
            {
                btnNew.Visible = true;
                btnCancel.Visible = true;
                btnDelete.Visible = false;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                ddlFinName.Enabled = false;
                ddlExcFieldName.Enabled = false;
                txtExcFieldValue.Enabled = false;
                ddlEntity.Enabled = false;
                ddlExcFieldName.Enabled = false;
            }
            else if (Session["Mode"].ToString() == "C")
            {
                ddlFinName.Enabled = true;
                btnNew.Visible = false;
                btnSave.Visible = true;
                btnSave.Text = "Authorize";
                btnDelete.Text = "De-Authorize";
                btnDelete.Visible = true;
                btnCancel.Visible = true;
                btnEdit.Visible = false;
                //btnDelete.Enabled = false;
                ddlExcFieldName.Enabled = false;
                txtExcFieldValue.Enabled = false;
                ddlEntity.Enabled = false;
                ddlExcFieldName.Enabled = false;
            }
        }
        void unlockTextBoxes()
        {
            ddlExcFieldName.Enabled = true;
            txtExcFieldValue.Enabled = true;
            ddlFinName.Enabled = true;
           
        }
        protected void grvExceptionConfig_SelectedIndexChanged(object sender, EventArgs e)
       {
            string getFinID = "";
            objException.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            try
            {
                ViewState["Save_Flag"] = "Update";
                objException.BindReasonCode(ddlReason, ddlFinName.SelectedValue.ToString(), pagename);
                ddlFinName.ClearSelection();
                ddlFinName.Items.FindByText(grvExceptionConfig.SelectedRow.Cells[0].Text).Selected = true;
                getFinID = ddlFinName.SelectedValue;
                objException.BindEntityVal(ddlEntity, ddlFinName.SelectedValue, pagename);
                ddlEntity.Items.FindByText(grvExceptionConfig.SelectedRow.Cells[1].Text).Selected = true;
                //objException.BindExceptionTblField(ddlFinName.SelectedValue, ddlEntity.SelectedValue, ddlExcFieldName, pagename);
                ddlExcFieldName.ClearSelection();
                ddlExcFieldName.Items.FindByText(grvExceptionConfig.SelectedRow.Cells[2].Text).Selected = true;
                txtExcFieldValue.Text = grvExceptionConfig.Rows[grvExceptionConfig.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                Session["KeyValue"] = grvExceptionConfig.Rows[grvExceptionConfig.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                objException.Write("GroupConfig:- On grvExceptionConfig_SelectedIndexChanged Showed the Exception Details in the corresponding Controls,'" + ddlFinName.SelectedItem.Text + "','" + ddlEntity.SelectedItem.Text + "','" + ddlExcFieldName.SelectedItem.Text + "','" + txtExcFieldValue.Text + "'", Session["LogFileName"].ToString());
                lockTextBoxes();
                if (Session["Mode"].ToString() == "M")
                {
                    btnEdit.Visible = true;
                    btnNew.Visible = false;
                    btnSave.Visible = false;
                    btnDelete.Visible = false;
                    ddlEntity.Enabled = false;
                    ddlExcFieldName.Enabled = false;
                    txtExcFieldValue.Enabled = false;
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    ddlFinName.Enabled = false;
                    btnSave.Visible = true;
                    btnSave.Text = "Authorize";
                    btnDelete.Text = "De-Authorize";
                    btnDelete.Visible = true;
                }
            }
            catch (Exception ex)
            {
                string err = ex.Message;
            }
        }
        protected void grvExceptionConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            //if (Session["Mode"].ToString() == "M")
            //{
            //    e.Row.Cells[6].Style.Add("display", "none");
            //    e.Row.Cells[8].Style.Add("display", "none");
            //    e.Row.Cells[9].Style.Add("display", "none");
            //    e.Row.Cells[10].Style.Add("display", "none");
                
            //}
            //else
            //{
            //    e.Row.Cells[9].Style.Add("display", "none");
            //    e.Row.Cells[10].Style.Add("display", "none");
            //    //e.Row.Cells[13].Style.Add("display", "none");
            //    //e.Row.Cells[5].Style.Add("display", "none");
            //    ///e.Row.Cells[11].Style.Add("display", "none");
            //    //e.Row.Cells[12].Style.Add("display", "none");
            //    //e.Row.Cells[13].Style.Add("display", "none");
            //}
        }
        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlFinName.SelectedValue != "0")
            objException.BindEntityVal(ddlEntity, ddlFinName.SelectedValue, pagename);
            objException.GridPopulation(grvExceptionConfig, ddlFinName.SelectedValue.ToString());
            //ddlFinName.Enabled = false;
            if (Session["Mode"].ToString() == "M")
            {
                ddlEntity.Enabled = true;
                ddlExcFieldName.Enabled = true;
                txtExcFieldValue.Enabled = true;
            }
            if (Session["Mode"].ToString() == "C")
            {
                ddlEntity.Enabled = false;
                ddlExcFieldName.Enabled = false;
                txtExcFieldValue.Enabled = false;
            }
        }
        protected void ddlEntity_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlFinName.SelectedValue != "0" && ddlEntity.SelectedValue!="0")
                ddlExcFieldName.Enabled = true;
            //objException.BindExceptionTblField(ddlFinName.SelectedValue, ddlEntity.SelectedValue, ddlExcFieldName, pagename);
        }
        private void ShowMsg(string Msg)
        {
            lblMsg.Visible = true;
            if (Session["Mode"].ToString() == "M")
                lblMsg.Text = "Exception Details Saved Successfully and waiting for Authorization...!";
            else if (Session["Mode"].ToString() == "C")
            {
                if(ddlReason.SelectedValue =="0")
                    lblMsg.Text = "Exception Details Authorized Successfully...!";
                else
                    lblMsg.Text = "Exception Details De-Authorized Successfully...!"; 
            }
            else
                lblMsg.Text = "Exception Details Authorized Successfully...";
        }
        protected void ddlReason_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtRemarks.Enabled = true;
        }
    }
}