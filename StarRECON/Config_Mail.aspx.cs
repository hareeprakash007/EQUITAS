using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using Recon_Common;

namespace StarRecon
{
    public partial class Config_Mail : System.Web.UI.Page
    {
        private string ScreenName = "Mail and SMS  Configuration Page";
        BL_Config_Mail_SMS objMailSMS = new BL_Config_Mail_SMS();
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
                    objMailSMS.BindFinancial(ddlFinName, ScreenName, true);
                    objMailSMS.BindFinancial(ddlFinMailName, ScreenName, true);
                    objMailSMS.BindCountry(ddlcountry, ScreenName);
                    objMailSMS.BindReasonCode(ddlReasonDetail, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                    objMailSMS.BindReasonCode(ddlReasonMail, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                    EnableDisable();

                    btnNew.Visible = true;
                    btnNewSMS.Visible = true;
                    btnCancel.Visible = true;
                    btnCancelSMS.Visible = true;

                    btnSave.Visible = false;
                    btnSaveSMS.Visible = false;
                    btnDelete.Visible = false;
                    btnDeleteSMS.Visible = false;

                    if (Session["MODE"].ToString() == "C")
                    {
                        btnNew.Visible = false;
                        btnNewSMS.Visible = false;
                        btnSave.Visible = false;
                        btnSaveSMS.Visible = false;
                        btnDelete.Visible = false;
                        btnDeleteSMS.Visible = false;
                        btnAuthorize.Visible = true;
                        btnAuthorizeSMS.Visible = true;
                        btnReject.Visible = true;
                        btnRejectSMS.Visible = true;
                    }
                }
                objMailSMS.BindGridMail(grvMail);
                objMailSMS.BindGridSMS(grvSMS);
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objMailSMS.Write("ExConfig -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        void EnableDisable()
        {

            if (Session["MODE"].ToString() == "M")
            {
                lblReasonDetail.Visible = false;
                lblReasonMail.Visible = false;
                ddlReasonMail.Visible = false;
                ddlReasonDetail.Visible = false;

                lblRemarksDetail.Visible = false;
                lblRemarksMail.Visible = false;
                txtRemarksDetail.Visible = false;
                txtRemarksMail.Visible = false;
            }
            else if (Session["MODE"].ToString() == "C")
            {
                lblReasonDetail.Visible = true;
                lblReasonMail.Visible = true;
                ddlReasonMail.Visible = true;
                ddlReasonDetail.Visible = true;

                lblRemarksDetail.Visible = true;
                lblRemarksMail.Visible = true;
                txtRemarksDetail.Visible = true;
                txtRemarksMail.Visible = true;
            }
            else
            {

                lblReasonDetail.Visible = false;
                lblReasonMail.Visible = false;
                ddlReasonMail.Visible = false;
                ddlReasonDetail.Visible = false;

                lblRemarksDetail.Visible = false;
                lblRemarksMail.Visible = false;
                txtRemarksDetail.Visible = false;
                txtRemarksMail.Visible = false;
            }

        }
        //        public void Enable()
        //        {
        //            ddlFinMailName.Enabled = true;
        //            txtsmtpserver.Enabled = true;
        //            txtSmtpPort.Enabled = true;
        //            txtFromAddress.Enabled = true;
        //            txtFromAddDisplay.Enabled = true;
        //            txtFromAddPwd.Enabled = true;
        //            ddlReasonMail.Enabled = true;
        //            txtRemarksMail.Enabled = true;
        //        }
        //        public void Disable()
        //        {
        //           ddlFinName
        //txtSMSGateway
        //txtSMSUserName
        //txtSMSserverPwd
        //txtMsgHeader
        //        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            if (ajaxTabContainer.ActiveTabIndex == 0)
            {
                btnNew.Visible = false;
                btnSave.Visible = true;
                btnDelete.Visible = false;
                btnCancel.Visible = true;
            }
            else
            {
                btnNewSMS.Visible = false;
                btnSaveSMS.Visible = true;
                btnDeleteSMS.Visible = false;
                btnCancelSMS.Visible = true;
            }

            objMailSMS.Write("Call the Save_Flag assign value of ViewState in Add Button,", Session["LogFileName"].ToString());
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string Msg = string.Empty;
                if (ajaxTabContainer.ActiveTabIndex == 0)
                {
                    btnNew.Visible = false;
                    btnSave.Visible = true;
                    btnDelete.Visible = false;
                    btnCancel.Visible = true;

                    if (Session["MODE"].ToString() == "M")
                        Msg = objMailSMS.Mail_Manupulation(ddlFinMailName.SelectedValue, txtsmtpserver.Text, txtSmtpPort.Text, txtFromAddress.Text, txtFromAddPwd.Text, txtFromAddDisplay.Text, Session["MODE"].ToString(), "P", ddlReasonMail.SelectedValue, txtRemarksMail.Text);
                    else if (Session["MODE"].ToString() == "C")
                        Msg = objMailSMS.Mail_Manupulation(ddlFinMailName.SelectedValue, txtsmtpserver.Text, txtSmtpPort.Text, txtFromAddress.Text, txtFromAddPwd.Text, txtFromAddDisplay.Text, Session["MODE"].ToString(), "A", ddlReasonMail.SelectedValue, txtRemarksMail.Text);
                    else
                        Msg = objMailSMS.Mail_Manupulation(ddlFinMailName.SelectedValue, txtsmtpserver.Text, txtSmtpPort.Text, txtFromAddress.Text, txtFromAddPwd.Text, txtFromAddDisplay.Text, Session["MODE"].ToString(), "A", ddlReasonMail.SelectedValue, txtRemarksMail.Text);

                }
                else
                {
                    btnNew.Visible = false;
                    btnSaveSMS.Visible = true;
                    btnDeleteSMS.Visible = false;
                    btnCancelSMS.Enabled = true;

                    if (Session["MODE"].ToString() == "M")
                        Msg = objMailSMS.Sms_Manupulation(ddlFinName.SelectedValue, txtSMSGateway.Text, txtSMSUserName.Text, txtSMSserverPwd.Text, ddlcountry.SelectedValue, txtMsgHeader.Text, Session["MODE"].ToString(), "P", ddlReasonDetail.SelectedValue, txtRemarksDetail.Text);
                    else if (Session["MODE"].ToString() == "C")
                        Msg = objMailSMS.Sms_Manupulation(ddlFinName.SelectedValue, txtSMSGateway.Text, txtSMSUserName.Text, txtSMSserverPwd.Text, ddlcountry.SelectedValue, txtMsgHeader.Text, Session["MODE"].ToString(), "A", ddlReasonDetail.SelectedValue, txtRemarksDetail.Text);
                    else
                        Msg = objMailSMS.Sms_Manupulation(ddlFinName.SelectedValue, txtSMSGateway.Text, txtSMSUserName.Text, txtSMSserverPwd.Text, ddlcountry.SelectedValue, txtMsgHeader.Text, Session["MODE"].ToString(), "A", ddlReasonDetail.SelectedValue, txtRemarksDetail.Text);

                }
                objMailSMS.BindGridMail(grvMail);
                objMailSMS.BindGridSMS(grvSMS);
                objMailSMS.LabelMessage(lblMsg, Msg, "S");
            }
            catch (Exception ex)
            {
                objMailSMS.Write("Exception-> Mail and SMS configuration" + ex.Message);
            }
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                objMailSMS.Write("Call the Save_Flag assign value of ViewState in Add Button,", Session["LogFileName"].ToString());
            }
            catch (Exception ex)
            {
                objMailSMS.Write("Exception-> Mail and SMS configuration" + ex.Message);
            }
        }
        protected void btnAuthorize_Click(object sender, EventArgs e)
        {
            try
            {
                string Msg = string.Empty;
                if (ajaxTabContainer.ActiveTabIndex == 0)
                {
                    ApproveRejectStatus = "A";
                    if (Session["MODE"].ToString() == "C")
                        Msg = objMailSMS.Mail_Manupulation(ddlFinMailName.SelectedValue, txtsmtpserver.Text, txtSmtpPort.Text, txtFromAddress.Text, txtFromAddPwd.Text, txtFromAddDisplay.Text, Session["MODE"].ToString(), ApproveRejectStatus, ddlReasonMail.SelectedValue, txtRemarksMail.Text);
                    objMailSMS.Write("Mail Configurations Authorized successfully");

                }
                else
                {
                    ApproveRejectStatus = "A";
                    if (Session["MODE"].ToString() == "C")
                        Msg = objMailSMS.Sms_Manupulation(ddlFinName.SelectedValue, txtSMSGateway.Text, txtSMSUserName.Text, txtSMSserverPwd.Text, ddlcountry.SelectedValue, txtMsgHeader.Text, Session["MODE"].ToString(), ApproveRejectStatus, ddlReasonDetail.SelectedValue, txtRemarksDetail.Text);
                    objMailSMS.Write("SMS Configurations Authorized successfully");

                }
                objMailSMS.BindGridMail(grvMail);
                objMailSMS.BindGridSMS(grvSMS);
                objMailSMS.LabelMessage(lblMsg, Msg, "S");
            }
            catch (Exception ex)
            {
                objMailSMS.Write("Mail or SMS Configurations Authorized Exception" + ex.Message.ToString());
            }
        }
        protected void btnReject_Click(object sender, EventArgs e)
        {
            try
            {
                string Msg = string.Empty;
                if (ajaxTabContainer.ActiveTabIndex == 0)
                {
                    ApproveRejectStatus = "P";
                    if (Session["MODE"].ToString() == "C")
                        Msg = objMailSMS.Mail_Manupulation(ddlFinMailName.SelectedValue, txtsmtpserver.Text, txtSmtpPort.Text, txtFromAddress.Text, txtFromAddPwd.Text, txtFromAddDisplay.Text, Session["MODE"].ToString(), ApproveRejectStatus, ddlReasonMail.SelectedValue, txtRemarksMail.Text);
                    objMailSMS.Write("Mail Configurations rejected successfully");

                }
                else
                {
                    ApproveRejectStatus = "P";
                    if (Session["MODE"].ToString() == "C")
                        Msg = objMailSMS.Sms_Manupulation(ddlFinName.SelectedValue, txtSMSGateway.Text, txtSMSUserName.Text, txtSMSserverPwd.Text, ddlcountry.SelectedValue, txtMsgHeader.Text, Session["MODE"].ToString(), ApproveRejectStatus, ddlReasonDetail.SelectedValue, txtRemarksDetail.Text);
                    objMailSMS.Write("SMS Configurations rejected successfully");

                }
                objMailSMS.BindGridMail(grvMail);
                objMailSMS.BindGridSMS(grvSMS);
                objMailSMS.LabelMessage(lblMsg, Msg, "");
            }
            catch (Exception ex)
            {
                objMailSMS.Write("Mail or SMS Configurations rejected Exception" + ex.Message.ToString());
            }
        }
    }
}