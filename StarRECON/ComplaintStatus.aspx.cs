using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OracleClient;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using Recon_Common;
using Recon_Configuration;
using Recon_TaskOperations;
using System.Collections;

namespace StarRecon
{
    public partial class ComplaintStatus : System.Web.UI.Page
    {
        BL_ComplaintRegister objComplaint = new BL_ComplaintRegister();
        public string PageName = "Complaint Status";
        string AlertMsg = string.Empty;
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
                    objComplaint.BindReasonCode(ddlRemarks, Session["FinId"].ToString(), PageName);
                    objComplaint.BindComaplaintID(ddlSearchComplaintId, Session["FinId"].ToString());
                    objComplaint.BindComplaintStatus(gvComplaintStatus, txtStartTxnDate.Text.Trim(), txtEndTxnDate.Text.Trim(), txtStartRegisterDate.Text.Trim(), txtEndRegisterDate.Text.Trim());
                }
                if (Session["MODE"].ToString() == "M")
                {
                    btnAuthorize.Visible = false;
                    btnDeAuthorize.Visible = false;
                }
                else if (Session["MODE"].ToString() == "C")
                {
                    btnAuthorize.Visible = true;
                    btnDeAuthorize.Visible = true;
                }
                else
                {
                    btnAuthorize.Visible = false;
                    btnDeAuthorize.Visible = false;
                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        protected void btnDisputeStatus_Click(object sender, EventArgs e)
        {
            try
            {
                objComplaint.Complaint_ID = ddlSearchComplaintId.Text;
                objComplaint.CHN = txtPan.Text;
                objComplaint.RefNum = txtRefnum.Text;
                objComplaint.Complaint_status = ddlcompliantstatus.SelectedValue;

                objComplaint.BindComplaintStatus(gvComplaintStatus, txtStartTxnDate.Text.Trim(), txtEndTxnDate.Text.Trim(), txtStartRegisterDate.Text.Trim(), txtEndRegisterDate.Text.Trim());
            }
            catch (Exception ex)
            {
                objComplaint.Write("Complaint Status page load called" + ex.Message);
            }
        }
        private bool RootGridValidation()
        {
            if (gvComplaintStatus.Rows.Count == 0)
            {
                ShowMsg("No Records Available");
                return false;
            }
            //GridViewRow GvRow=gvTxn;
            var checkedRows = from GridViewRow msgRow in gvComplaintStatus.Rows
                              where ((CheckBox)msgRow.FindControl("chkSelect")).Checked
                              select (string)gvComplaintStatus.Rows[msgRow.RowIndex].Cells[2].Text.Replace("&nbsp;", "");
            if (checkedRows.Count() > 0)
                return true;
            else
            {
                ShowMsg("Select Transaction to process");
                return false;
            }
        }
        protected void btnAuthorize_Click(object sender, EventArgs e)
        {
            try
            {
                if (RootGridValidation())
                {
                    string Msg = string.Empty;
                    string CompliantStatus = "1";
                    foreach (GridViewRow GvRow in gvComplaintStatus.Rows)
                    {
                        if (((CheckBox)GvRow.FindControl("chkSelect")).Checked)
                        {
                            objComplaint.Complaint_ID = GvRow.Cells[3].Text.Replace("&nbsp;", "");
                            objComplaint.CHN = GvRow.Cells[5].Text.Replace("&nbsp;", "");
                            objComplaint.RefNum = GvRow.Cells[7].Text.Replace("&nbsp;", "");

                            objComplaint.ManipulateDisputestatus(CompliantStatus, ((ddlRemarks.SelectedItem.Text == "OTHERS") ? txtRemarks.Text.Trim() : ddlRemarks.SelectedItem.Text), out Msg);
                            if (Msg != string.Empty)
                                AlertMsg = AlertMsg + Msg;
                        }
                    }
                    objComplaint.BindComplaintStatus(gvComplaintStatus, txtStartTxnDate.Text.Trim(), txtEndTxnDate.Text.Trim(), txtStartRegisterDate.Text.Trim(), txtEndRegisterDate.Text.Trim());
                    if (AlertMsg != "")
                        ShowMsg(AlertMsg);
                }
            }
            catch (Exception ex)
            {
                objComplaint.Write("Exception in Compliant Status Screen : " + ex.ToString());
            }
        }
        protected void btnDeAuthorize_Click(object sender, EventArgs e)
        {
            try
            {
                if (RootGridValidation())
                {
                    string Msg = string.Empty;
                    string CompliantStatus = "2";
                    foreach (GridViewRow GvRow in gvComplaintStatus.Rows)
                    {
                        if (((CheckBox)GvRow.FindControl("chkSelect")).Checked)
                        {
                            objComplaint.Complaint_ID = GvRow.Cells[3].Text.Replace("&nbsp;", "");
                            objComplaint.CHN = GvRow.Cells[5].Text.Replace("&nbsp;", "");
                            objComplaint.RefNum = GvRow.Cells[7].Text.Replace("&nbsp;", "");

                            objComplaint.ManipulateDisputestatus(CompliantStatus, ((ddlRemarks.SelectedItem.Text == "OTHERS") ? txtRemarks.Text.Trim() : ddlRemarks.SelectedItem.Text), out Msg);
                            if (Msg != string.Empty)
                                AlertMsg = AlertMsg + Msg;
                        }
                    }
                    objComplaint.BindComplaintStatus(gvComplaintStatus, txtStartTxnDate.Text.Trim(), txtEndTxnDate.Text.Trim(), txtStartRegisterDate.Text.Trim(), txtEndRegisterDate.Text.Trim());
                    if (AlertMsg != "")
                        ShowMsg(AlertMsg);

                }
            }
            catch (Exception ex)
            {
                objComplaint.Write("Exception in Compliant Status Authorize screen" + ex.ToString());
            }
        }
        protected void gvComplaintStatus_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                RadioButton rbtn = (RadioButton)e.Row.FindControl("rbView");
                rbtn.Attributes.Add("onclick", "return SetComplaintStatus('" + e.Row.Cells[2].Text.Replace("&nbsp;", "") + "');");
            }
        }
        protected void rbView_OnCheckChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            foreach (GridViewRow oldrow in gvComplaintStatus.Rows)
                ((RadioButton)oldrow.FindControl("rbView")).Checked = false;
            //Set the new selected row
            RadioButton rb = (RadioButton)sender;
            GridViewRow row = (GridViewRow)rb.NamingContainer;
            ((RadioButton)row.FindControl("rbView")).Checked = true;
        }
    }
}