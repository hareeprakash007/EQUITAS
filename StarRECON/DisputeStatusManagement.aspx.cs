using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Linq;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;
using ReconDAL;
using System.Xml;
using System.IO;
using System.Text;
using System.Net;
using Recon_Common;
using System.Web.UI.HtmlControls;
using System.Collections;
using Recon_TaskOperations;

namespace StarRecon
{
    public partial class DisputeStatusManagement : System.Web.UI.Page
    {
        public string ScreenName = "Dispute Status Management";
        BL_DisputeStatusManagement objDisputestatus = new BL_DisputeStatusManagement();
        BL_DisputeManagement objDispute = new BL_DisputeManagement();
        BL_Task_Manual_Reconcile objManRec = new BL_Task_Manual_Reconcile();
        string SeqNo = string.Empty;
        string AlertMsg = string.Empty;
        string DisputeTable = string.Empty;
        string DisputeTbl = string.Empty;
        int Max_Days = 0;
        protected void Page_Load(object sender, EventArgs e)
        {

            //TO CHECK SESSION IS EMPTY OR NOT
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                if (IsPostBack != true)
                {
                    lblDisputeIdN.Visible = false;
                    lblDisputeId.Visible = false;
                    lblDisputeDateN.Visible = false;
                    lblDisputeDate.Visible = false;
                    lblDisputeRaiseN.Visible = false;
                    lblDisputeRaise.Visible = false;
                    lblDisputeAmtN.Visible = false;
                    lblDisputeAmt.Visible = false;
                    lblStatusN.Visible = false;
                    lblStatus.Visible = false;

                    if ((HttpContext.Current.Session["PFinId"].ToString() != null) || (HttpContext.Current.Session["FinId"].ToString() != ""))
                    {
                        objDispute.BindChildBank(ddlBankName, Session["FinId"].ToString(), ScreenName, false);
                    }
                    else
                    {

                        objDispute.BindChildBank(ddlBankName, Session["FinId"].ToString(), ScreenName, true);
                    }

                    objDispute.BindNetwork(ddlNetworkName, Session["FinID"].ToString(), ScreenName);
                    Session["EJL_Flag"] = "";
                    objDisputestatus.Write("DisputeStatusUpdateScreen", Session["LogFileName"].ToString());
                    //objDisputestatus.BindBankDec(ddlBankName, Session["FinId"].ToString(), ScreenName);
                    gvDisp_status.DataSource = null;
                    gvDisp_status.DataBind();

                    objDispute.BindReasonCode(ddlReason, Session["FinId"].ToString(), "");

                    if (Session["MODE"].ToString() == "M")
                    {
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        EnterRemarks.Visible = false;
                        txtRemarks.Visible = false;
                        btnAuthorize.Visible = false;
                        btnReject.Visible = false;
                    }
                    else if (Session["MODE"].ToString() == "C")
                    {
                        lblReason.Visible = true;
                        ddlReason.Visible = true;
                        EnterRemarks.Visible = true;
                        txtRemarks.Visible = true;
                        btnAuthorize.Visible = true;
                        btnReject.Visible = true;
                    }
                    else
                    {
                        lblReason.Visible = true;
                        ddlReason.Visible = true;
                        EnterRemarks.Visible = true;
                        txtRemarks.Visible = true;
                        btnAuthorize.Visible = true;
                        btnReject.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objDispute.Write("ExConfig -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void rbView_OnCheckChanged(object sender, EventArgs e)
        {

            foreach (GridViewRow oldrow in gvDisp_status.Rows)
                ((RadioButton)oldrow.FindControl("rbView")).Checked = false;
            //Set the new selected row
            RadioButton rb = (RadioButton)sender;
            GridViewRow row = (GridViewRow)rb.NamingContainer;
            ((RadioButton)row.FindControl("rbView")).Checked = true;
            GridViewRow grRow;
            for (int i = 0; i < gvDisp_status.Rows.Count; i++)
            {
                grRow = gvDisp_status.Rows[i];
                if (((RadioButton)grRow.FindControl("rbView")).Checked == true)
                {
                    lblDisputeIdN.Visible = true;
                    lblDisputeId.Visible = true;
                    lblDisputeDateN.Visible = true;
                    lblDisputeDate.Visible = true;
                    lblDisputeRaiseN.Visible = true;
                    lblDisputeRaise.Visible = true;
                    lblDisputeAmtN.Visible = true;
                    lblDisputeAmt.Visible = true;
                    lblStatusN.Visible = true;
                    lblStatus.Visible = true;
                    lblDisputeId.Text = gvDisp_status.Rows[i].Cells[2].Text.ToString();
                    lblDisputeDate.Text = gvDisp_status.Rows[i].Cells[5].Text.ToString();
                    lblDisputeRaise.Text = gvDisp_status.Rows[i].Cells[23].Text.ToString();
                    lblDisputeAmt.Text = gvDisp_status.Rows[i].Cells[13].Text.ToString();
                    lblStatus.Text = gvDisp_status.Rows[i].Cells[4].Text.ToString();
                    ddlRuling.Visible = false;
                    btnUpdate.Visible = false;
                    lblRuling.Visible = false;
                }
            }

        }
        protected void gvTxn_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }
        protected void gvDisp_status_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            //Cancellation();
            //btnTxnDetails.Visible = true;
            //btnUpdateClick.Visible = true;
            //btnViewDetails.Visible = true;
            //CheckBox rb = (CheckBox)sender;
            //GridViewRow row = (GridViewRow)rb.NamingContainer;
            //((CheckBox)row.FindControl("chkDisputeStatus")).Checked = true;
            //if (ddlDisputeType.SelectedValue == "1" || ddlDisputeType.SelectedValue == "7" || ddlDisputeType.SelectedValue == "8")
            if (ddlDisputeType.SelectedValue == "ICHBK" || ddlDisputeType.SelectedValue == "PREARB" || ddlDisputeType.SelectedValue == "GF")
            {
                //btnEJLog.Visible = true;
                if (ddlDisputeType.SelectedValue == "PREARB")
                {
                    //btnFCR.Visible = true;
                    //btnCash.Visible = true;
                }
            }
            else
            {
                //btnEJLog.Visible = false;
                //btnCash.Visible = false;
                //btnFCR.Visible = false;
            }

            foreach (GridViewRow oldrow in gvDisp_status.Rows)
            {
                ((CheckBox)oldrow.FindControl("chkDisputeStatus")).Checked = false;
            }

            //Set the new selected row
            //CheckBox rb = (CheckBox)sender;
            //GridViewRow row = (GridViewRow)rb.NamingContainer;
            //((CheckBox)row.FindControl("chkDisputeStatus")).Checked = true;

        }
        private bool RootGridValidation()
        {
            if (gvDisp_status.Rows.Count == 0)
            {
                ShowMsg("No Records Available");
                return false;
            }
            //GridViewRow GvRow=gvTxn;
            var checkedRows = from GridViewRow msgRow in gvDisp_status.Rows
                              where ((CheckBox)msgRow.FindControl("chkSelect")).Checked
                              select (string)gvDisp_status.Rows[msgRow.RowIndex].Cells[2].Text.Replace("&nbsp;", "");
            if (checkedRows.Count() > 0)
                return true;
            else
            {
                ShowMsg("Select Transaction to process");
                return false;
            }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        protected void btnAuthorize_Click(object sender, EventArgs e)
        {
            try
            {
                string Msg = string.Empty;
                if (Session["UserName"] == null)
                {
                    Session.Abandon();
                    Response.Redirect("Default.aspx");
                    return;
                }
                objDispute.Write("DS: Update Button Click Process Started ", Session["LogFileName"].ToString());
                if (RootGridValidation())
                {
                    string DisputeStatus = "1";
                    foreach (GridViewRow GvRow in gvDisp_status.Rows)
                    {
                        if (((CheckBox)GvRow.FindControl("chkSelect")).Checked)
                        {
                            objDispute.ChargebackType = GvRow.Cells[3].Text.Replace("&nbsp;", "");
                            objDispute.ChargebackID = GvRow.Cells[2].Text.Replace("&nbsp;", "");
                            objDispute.ManipulateDisputestatus(Session["FinId"].ToString(), ((ddlReason.SelectedItem.Text == "OTHERS") ? txtRemarks.Text.Trim() : ddlReason.SelectedItem.Text), DisputeStatus, out Msg);
                            if (Msg != string.Empty)
                                AlertMsg = AlertMsg + Msg;
                        }
                    }
                    objDisputestatus.gridBind(ddlDisputeType.SelectedValue.ToString(), ddlStatus.SelectedValue.ToString(), txtFromDate.Text.Trim(), txtToDate.Text.Trim(), ddlBankName.SelectedValue, Session["FinId"].ToString(), txtCHN.Text, txtDptId.Text, txtRefNo.Text, txtStartTxnDate.Text, txtEndTxnDate.Text, txtAmtSrc.Text, txtTrcNo.Text, ddlNetworkName.SelectedItem.Text, gvDisp_status);
                    if (AlertMsg != "")
                        ShowMsg(AlertMsg);
                }
                objDispute.Write("DS: Update Button Click Process Completed ", Session["LogFileName"].ToString());
            }
            catch (Exception ex)
            {
                objDispute.Write("Exception Dispute Status update : " + ex.ToString());
            }

        }
        protected void ddlDisputeType_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["Type"] = ddlDisputeType.SelectedItem.Text;
            if (ddlDisputeType.SelectedIndex == 0)
            {
                ddlStatus.Items.Clear();
                ddlStatus.Items.Add(new ListItem("All", "All"));
                ddlStatus.Items.Add(new ListItem("Maker User Approved", "0"));
                ddlStatus.Items.Add(new ListItem("Maker User Represent", "1"));
                ddlStatus.Items.Add(new ListItem("Checker User Approved", "2"));
                ddlStatus.Items.Add(new ListItem("Checker User Reject", "3"));
                ddlStatus.Items.Add(new ListItem("Fund Transfer", "4"));
                ddlStatus.SelectedIndex = 0;
            }
            else if (ddlDisputeType.SelectedIndex == 1)
            {
                Session["EJL_Flag"] = "";

                ddlStatus.Items.Clear();
                ddlStatus.Items.Add(new ListItem("All", "All"));
                ddlStatus.Items.Add(new ListItem("Pending", "0"));
                ddlStatus.Items.Add(new ListItem("Approved", "1"));
                ddlStatus.Items.Add(new ListItem("Rejected", "2"));
                ddlStatus.SelectedIndex = 0;
            }
            else if (ddlDisputeType.SelectedIndex == 2)
            {
                Session["EJL_Flag"] = "";
                ddlStatus.Items.Clear();
                ddlStatus.Items.Add(new ListItem("All", "All"));
                ddlStatus.Items.Add(new ListItem("Pending", "0"));
                ddlStatus.Items.Add(new ListItem("Approved", "1"));
                ddlStatus.Items.Add(new ListItem("Rejected", "2"));
                ddlStatus.SelectedIndex = 0;
            }
            else if (ddlDisputeType.SelectedIndex == 3)
            {
                //btnEJLog.Visible = false;
                Session["EJL_Flag"] = "";

                ddlStatus.Items.Clear();
                ddlStatus.Items.Add(new ListItem("All", "All"));
                ddlStatus.Items.Add(new ListItem("Pending", "0"));
                ddlStatus.Items.Add(new ListItem("Approved", "1"));
                ddlStatus.Items.Add(new ListItem("Rejected", "2"));
                ddlStatus.SelectedIndex = 0;
            }
            else if (ddlDisputeType.SelectedIndex == 4)
            {
                Session["EJL_Flag"] = "";

                ddlStatus.Items.Clear();
                ddlStatus.Items.Add(new ListItem("All", "All"));
                ddlStatus.Items.Add(new ListItem("Pending", "0"));
                ddlStatus.Items.Add(new ListItem("Approved", "1"));
                ddlStatus.Items.Add(new ListItem("Rejected", "2"));
                ddlStatus.SelectedIndex = 0;
            }
            else if (ddlDisputeType.SelectedIndex == 5)
            {
                Session["EJL_Flag"] = "";

                ddlStatus.Items.Clear();
                ddlStatus.Items.Add(new ListItem("All", "All"));
                ddlStatus.Items.Add(new ListItem("Pending", "0"));
                ddlStatus.Items.Add(new ListItem("Approved", "1"));
                ddlStatus.Items.Add(new ListItem("Rejected", "2"));
                ddlStatus.SelectedIndex = 0;
            }
            else if (ddlDisputeType.SelectedIndex == 6)
            {
                Session["EJL_Flag"] = "N";
                ddlStatus.Items.Clear();
                ddlStatus.Items.Add(new ListItem("All", "All"));
                ddlStatus.Items.Add(new ListItem("Pending", "0"));
                ddlStatus.Items.Add(new ListItem("Approved", "1"));
                ddlStatus.Items.Add(new ListItem("Rejected", "2"));
                ddlStatus.SelectedIndex = 0;
            }
            else if (ddlDisputeType.SelectedIndex == 7)
            {
                Session["EJL_Flag"] = "N";

                ddlStatus.Items.Clear();
                ddlStatus.Items.Add(new ListItem("All", "All"));
                ddlStatus.Items.Add(new ListItem("Pending", "0"));
                ddlStatus.Items.Add(new ListItem("Approved", "1"));
                ddlStatus.Items.Add(new ListItem("Rejected", "2"));
                ddlStatus.SelectedIndex = 0;
            }
            else if (ddlDisputeType.SelectedIndex == 8)
            {
                Session["EJL_Flag"] = "";
                ddlStatus.Items.Clear();
                ddlStatus.Items.Add(new ListItem("All", "All"));
                ddlStatus.Items.Add(new ListItem("Pending", "0"));
                ddlStatus.Items.Add(new ListItem("Approved", "1"));
                ddlStatus.Items.Add(new ListItem("Rejected", "2"));
                ddlStatus.SelectedIndex = 0;
            }
            gvDisp_status.DataSource = null;
            gvDisp_status.DataBind();
        }
        protected void btnFilter_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                gvDisp_status.DataSource = null;
                gvDisp_status.DataBind();                             
                    objDisputestatus.MaxDays(Max_Days, gvDisp_status);
                    objDisputestatus.gridBind(ddlDisputeType.SelectedValue.ToString(), ddlStatus.SelectedValue.ToString(), txtFromDate.Text.Trim(), txtToDate.Text.Trim(), ddlBankName.SelectedValue, Session["FinId"].ToString(), txtCHN.Text, txtDptId.Text, txtRefNo.Text, txtStartTxnDate.Text, txtEndTxnDate.Text, txtAmtSrc.Text, txtTrcNo.Text, ddlNetworkName.SelectedItem.Text, gvDisp_status);
                    if (gvDisp_status.Rows.Count > 0)
                    {
                        gvDisp_status.Enabled = true;
                        //GridStatus.Disabled = false;
                    }
               
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objDisputestatus.Write("DisputeStatusManagement:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        public void Cancellation()
        {
            //divFilter.Disabled = false;
            //GridStatus.Visible = true;
            //GridStatus.Disabled = false;
            ddlDisputeType.Enabled = true;
            ddlStatus.Enabled = true;
            txtFromDate.Enabled = true;
            txtToDate.Enabled = true;
            btnFilter.Enabled = true;
            //divElapDate.Disabled = false;
            rbtElapsedDate.Visible = true;
            //divShowDisputeDetail.Visible = true;
            //divShowDetails.Visible = false;
            //div//btnExit.Visible = false;
            //divStatusList.Visible = true;
            //divEditRemark.Visible = false;
            //divUpdate.Visible = false;
            //divTxn.Visible = false;

        }
        protected void btnReject_Click(object sender, EventArgs e)
        {
            try
            {
                string Msg = string.Empty;
                if (Session["UserName"] == null)
                {
                    Session.Abandon();
                    Response.Redirect("Default.aspx");
                    return;
                }
                objDisputestatus.Write("DS: Update Button Click Process Started ", Session["LogFileName"].ToString());
                if (RootGridValidation())
                {
                    string DisputeStatus = "2";
                    foreach (GridViewRow GvRow in gvDisp_status.Rows)
                    {
                        if (((CheckBox)GvRow.FindControl("chkSelect")).Checked)
                        {
                            objDispute.ChargebackType = GvRow.Cells[3].Text.Replace("&nbsp;", "");
                            objDispute.ChargebackID = GvRow.Cells[2].Text.Replace("&nbsp;", "");
                            objDispute.ManipulateDisputestatus(Session["FinId"].ToString(), ((ddlReason.SelectedItem.Text == "OTHERS") ? txtRemarks.Text.Trim() : ddlReason.SelectedItem.Text), DisputeStatus, out Msg);
                            if (Msg != string.Empty)
                                AlertMsg = AlertMsg + Msg;
                        }
                    }
                    objDisputestatus.gridBind(ddlDisputeType.SelectedValue.ToString(), ddlStatus.SelectedValue.ToString(), txtFromDate.Text.Trim(), txtToDate.Text.Trim(), ddlBankName.SelectedValue, Session["FinId"].ToString(), txtCHN.Text, txtDptId.Text, txtRefNo.Text, txtStartTxnDate.Text, txtEndTxnDate.Text, txtAmtSrc.Text, txtTrcNo.Text, ddlNetworkName.SelectedItem.Text, gvDisp_status);
                    if (AlertMsg != "")
                        ShowMsg(AlertMsg);
                }
                objDisputestatus.Write("DS: Update Button Click Process Completed ", Session["LogFileName"].ToString());
            }
            catch (Exception ex)
            {
                objDisputestatus.Write("Exception Dispute Status update : " + ex.ToString());
            }
        }
        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string msg=string.Empty;
            if (string.IsNullOrEmpty(ddlRuling.SelectedValue) || (string.IsNullOrEmpty(lblDisputeId.Text)))
                ShowMsg("Please Select Ruling and Dispute");
            else
                msg=objDispute.UpdateRuling(ddlRuling.SelectedValue, lblDisputeId.Text);
                objDisputestatus.gridBind(ddlDisputeType.SelectedValue.ToString(), ddlStatus.SelectedValue.ToString(), txtFromDate.Text.Trim(), txtToDate.Text.Trim(), ddlBankName.SelectedValue, Session["FinId"].ToString(), txtCHN.Text, txtDptId.Text, txtRefNo.Text, txtStartTxnDate.Text, txtEndTxnDate.Text, txtAmtSrc.Text, txtTrcNo.Text, ddlNetworkName.SelectedItem.Text, gvDisp_status);
                ShowMsg(msg);
        }
        protected void Btnexport_Click(object sender, EventArgs e)
        {
            char quates = '\'';
            Response.ClearContent();
            Response.Buffer = true;
            DataTable dt = new DataTable();
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "DisputeStatus" + ".xls" + "\""));
            Response.ContentType = "application/ms-excel";
            gvDisp_status.DataSource = null;
            gvDisp_status.DataBind();          
            dt=objDisputestatus.gridBindForExport(ddlDisputeType.SelectedValue.ToString(), ddlStatus.SelectedValue.ToString(), txtFromDate.Text.Trim(), txtToDate.Text.Trim(), ddlBankName.SelectedValue, Session["FinId"].ToString(), txtCHN.Text, txtDptId.Text, txtRefNo.Text, txtStartTxnDate.Text, txtEndTxnDate.Text, txtAmtSrc.Text, txtTrcNo.Text, ddlNetworkName.SelectedItem.Text, gvDisp_status);        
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