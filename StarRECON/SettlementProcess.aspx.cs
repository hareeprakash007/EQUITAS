using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Settlement;

namespace StarRecon
{
    public partial class SettlementProcess : System.Web.UI.Page
    {
        BL_Config_SettlementProcess objSettlement = new BL_Config_SettlementProcess();
        string PageName = "";
        public string ScreenName = "Settlement Process Page";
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
            if (!IsPostBack)
            {
                FetchLoadPageDetails();
                objSettlement.BindReasonCode(ddlReason, HttpContext.Current.Session["FinId"].ToString(), ScreenName);
                if (HttpContext.Current.Session["MODE"].ToString() == "C")
                {
                    btnProcess.Visible = true;
                    btnCancel.Visible = true;
                    btnCancel.Text = "Decline";
                    btnProcess.Text = "Authorize";
                    txtFinID.Enabled = false;
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    lblRemarks.Visible = false;
                    txtRemarks.Visible = false;
                }
                else
                {
                    btnProcess.Visible = true;
                    btnCancel.Visible = true;
                    txtFinID.Enabled = false;
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    lblRemarks.Visible = false;
                    txtRemarks.Visible = false;
                }
            }
        }
        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //============Old========================================
                //if (ddlFinName.SelectedValue != "0")
                //{
                //    chkSettlementFileDateProcess.Items.Clear();
                //    objSettlement.BindSettlementDateByFinId(chkSettlementFileDateProcess, ddlFinName.SelectedValue, PageName);
                //    if (chkSettlementFileDateProcess.SelectedValue != "")
                //    {
                //    }
                //    else
                //    {
                //        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('No Record Found...!');", true);
                //    }
                //}
                //=======================================================
                //===============New==================================
                if (HttpContext.Current.Session["MODE"].ToString() == "C")
                {
                    if (ddlFinName.SelectedValue != "0")
                    {
                        chkSettlementFileDateProcess.Items.Clear();
                        objSettlement.BindSettlementDateChecker(chkSettlementFileDateProcess, ddlFinName.SelectedValue, PageName);
                        if (chkSettlementFileDateProcess.SelectedValue != "")
                        {
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('No Record Found...!');", true);
                        }
                    }
                }
                else
                {
                    if (ddlFinName.SelectedValue != "0")
                    {
                        chkSettlementFileDateProcess.Items.Clear();
                        objSettlement.BindSettlementDateByFinId(chkSettlementFileDateProcess, ddlFinName.SelectedValue, PageName);
                        if (chkSettlementFileDateProcess.SelectedValue != "")
                        {
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('No Record Found...!');", true);
                        }
                    }
                }
                
                //=======================================================
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        protected void btnProcess_Click(object sender, EventArgs e)
        {
            try
            {
                string ChildFin = string.Empty;
                string Acqbin = string.Empty;
                string Issbin = string.Empty;
                string BinName = string.Empty;
                string ErrorMsg = string.Empty;
                int a = 0;
                for (int i = 0; i < chkSettlementFileDateProcess.Items.Count; i++)
                {
                    if (chkSettlementFileDateProcess.Items[i].Selected == true)
                    {
                        a = 1;
                    }
                }
                if (a == 0)
                {
                    Msg = "Please Select Settlement Date For Settlement Process....";
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
                }
                //objSettlement.ExecuteProcess(Session["FinId"].ToString(), Session["PFinId"].ToString(), ddlFinName.SelectedValue, Session["Txn_Settled_Date"].ToString(), PageName);
                //Msg = "Settlement Process has been saved successfully..... ";
                //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);

                if (Session["MODE"].ToString() == "C")
                {
                    if (Session["MODE"].ToString() == "M")
                        ApproveRejectStatus = "P";
                    if (Session["MODE"].ToString() == "D")
                        ApproveRejectStatus = "D";

                    //objSettlement.ExecuteProcess(Session["FinId"].ToString(), Session["PFinId"].ToString(), ddlFinName.SelectedValue, Session["Txn_Settled_Date"].ToString(), PageName, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text);
                    //Record move from temp table to original table
                    objSettlement.ManipulateSettlementInsert(chkSettlementFileDateProcess, HttpContext.Current.Session["FinId"].ToString(), ApproveRejectStatus);
                    
                    if (ApproveRejectStatus == "D")
                    {
                        lblSettlementVal.Text = "Settlement Process Details Generated Successfully";
                        lblSettlementVal.ForeColor = System.Drawing.Color.Green;
                    }
                    if (ApproveRejectStatus == "A")
                    {
                        lblSettlementVal.Text = "Settlement Process Details Generated Successfully";
                        lblSettlementVal.ForeColor = System.Drawing.Color.Green;
                    }
                    if (ApproveRejectStatus == "R")
                    {
                        lblSettlementVal.Text = "Settlement Process Details has been Rejected";
                        lblSettlementVal.ForeColor = System.Drawing.Color.Red;
                    }
                }
                else
                {
                    btnProcess.Visible = true;
                    btnProcess.Text = "Authorize";
                    ApproveRejectStatus = "A";
                    if (Session["MODE"].ToString() == "M")
                        ApproveRejectStatus = "P";
                    if (Session["MODE"].ToString() == "D")
                        ApproveRejectStatus = "D";

                    //objSettlement.ExecuteProcess(Session["FinId"].ToString(), Session["PFinId"].ToString(), ddlFinName.SelectedValue, Session["Txn_Settled_Date"].ToString(), PageName, ApproveRejectStatus, ddlReason.SelectedValue, txtRemarks.Text);
                    objSettlement.ExecuteProcess(Session["FinId"].ToString(), Session["PFinId"].ToString(), ddlFinName.SelectedValue, Session["Txn_Settled_Date"].ToString(), PageName, ApproveRejectStatus, Session["UserName"].ToString(), string.Empty, string.Empty, string.Empty, ddlReason.SelectedValue, txtRemarks.Text);
                    
                    if (ApproveRejectStatus == "P")
                    {
                        lblSettlementVal.Text = "Settlement Process Detail Yet to Authorize";
                        lblSettlementVal.ForeColor = System.Drawing.Color.Green;
                    }
                    if (ApproveRejectStatus == "D")
                    {
                        lblSettlementVal.Text = "Settlement Process Details Generated Successfully";
                        lblSettlementVal.ForeColor = System.Drawing.Color.Green;
                    }
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
                Msg = "Error Occured In Settlement Process..... ";
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);
            }
        }
        private void FetchLoadPageDetails()
        {
            try
            {
                objSettlement.BindFinancialList(ddlFinName, PageName);
                if (HttpContext.Current.Session["PFinId"].ToString() == null || HttpContext.Current.Session["PFinId"].ToString() == "")
                {
                    ddlFinName.Enabled = true;
                }
                else
                {
                    ddlFinName.SelectedValue = HttpContext.Current.Session["FinId"].ToString();
                    ddlFinName.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        protected void chkSettlementFileDateProcess_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string Txn_Settled_Date = string.Join(",", chkSettlementFileDateProcess.Items.Cast<ListItem>()
                                        .Where(li => li.Selected)
                                        .Select(li => li.Text));
                Session["Txn_Settled_Date"] = Txn_Settled_Date;
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            objSettlement.AuditTrail("SettlementProcess.aspx", "Cancel Button ClearAll Function Start");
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
                    btnProcess.Visible = false;
                    return;
                }
                else
                {
                    //ShowMsg(objSettlement.ManipulateGroupConfiguration(HttpContext.Current.Session["FinID"].ToString(), txtGroupName.Text, txtGroupDesc.Text, "Update", ViewState["KeyValue"].ToString(), ApproveRejectStatus, ddlReason.SelectedItem.ToString(), txtRemarks.Text));
                    objSettlement.ExecuteProcess(Session["FinId"].ToString(), Session["PFinId"].ToString(), ddlFinName.SelectedValue, Session["Txn_Settled_Date"].ToString(), PageName, ApproveRejectStatus, string.Empty, string.Empty, string.Empty, string.Empty, ddlReason.SelectedValue, txtRemarks.Text);
                    if (ApproveRejectStatus == "R")
                    {
                        lblSettlementVal.Text = "Settlement Process has been Rejected";
                        lblSettlementVal.ForeColor = System.Drawing.Color.Red;
                    }
                    //objSettlement.GridPopulation(grvGroupConfig, HttpContext.Current.Session["FinID"].ToString());
                }
            }
            ddlFinName.SelectedIndex = -1;
            chkSettlementFileDateProcess.Items.Clear();
        }
    }
}