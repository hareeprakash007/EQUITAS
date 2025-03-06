using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Drawing;

namespace StarRECON
{
    public partial class Config_terminaltype : System.Web.UI.Page
    {
       private string ScreenName = "Terminal Type  Configuration Page";
        BL_Config_Terminaltype objTerminaltype = new BL_Config_Terminaltype();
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
                    objTerminaltype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Terminaltype Page Loaded");
                    objTerminaltype.BindFinancialWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, false);
                    objTerminaltype.gridPopulate(grvTerminalTypeDetails, Session["FinId"].ToString());
                    objTerminaltype.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);
                    objTerminaltype.Write("TerminaltypeConfig:- Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
                    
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
                    objTerminaltype.Write("TerminaltypeConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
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
            //txtTerminaltypeid.Focus();
            ddlFinName.Enabled = false;
            ddlFinName.SelectedIndex = 1;
            grvTerminalTypeDetails.Enabled = false;
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnDelete.Visible = false;
            lblMsg.Text = string.Empty;
            ViewState["Save_Flag"] = "Insert";
            objTerminaltype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Terminaltype Adding New");
            txtTerminaltypeid.Text = objTerminaltype.GetSno(Session["FinId"].ToString());
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            objTerminaltype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Terminaltype  Editing");
            unlockTextBoxes();
            objTerminaltype.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            grvTerminalTypeDetails.Enabled = false;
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
                objTerminaltype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Terminal Typeid  Saving");
                if (Session["Mode"].ToString() == "M")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objTerminaltype.CheckTerminaltype(ddlFinName.SelectedValue, txtTerminaltypename.Text, "BC")) && (!objTerminaltype.CheckTerminaltype(ddlFinName.SelectedValue, txtTerminaltypename.Text, "BN")))
                        {
                            ShowMsg(objTerminaltype.ManipulateTerminaltypeConfiguration(ddlFinName.SelectedValue, txtTerminaltypeid.Text, txtTerminaltypename.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A",rbtnStatus.SelectedValue));
                            objTerminaltype.gridPopulate(grvTerminalTypeDetails, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Terminal Type Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objTerminaltype.ManipulateTerminaltypeConfiguration(ddlFinName.SelectedValue, txtTerminaltypeid.Text, txtTerminaltypename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A",rbtnStatus.SelectedValue));
                        objTerminaltype.gridPopulate(grvTerminalTypeDetails, ddlFinName.SelectedValue);
                    }
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objTerminaltype.CheckTerminaltype(ddlFinName.SelectedValue, txtTerminaltypename.Text, "BC")) && (!objTerminaltype.CheckTerminaltype(ddlFinName.SelectedValue, txtTerminaltypename.Text, "BN")))
                        {
                            ShowMsg(objTerminaltype.ManipulateTerminaltypeConfiguration(ddlFinName.SelectedValue, txtTerminaltypeid.Text, txtTerminaltypename.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A",rbtnStatus.SelectedValue));
                            objTerminaltype.gridPopulate(grvTerminalTypeDetails, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Terminal Type Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objTerminaltype.ManipulateTerminaltypeConfiguration(ddlFinName.SelectedValue, txtTerminaltypeid.Text, txtTerminaltypename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A",rbtnStatus.SelectedValue));
                        objTerminaltype.gridPopulate(grvTerminalTypeDetails, ddlFinName.SelectedValue);
                    }
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    if (ViewState["DelFlag"].ToString() == "Approved")
                    {


                        ShowMsg(objTerminaltype.ManipulateTerminaltypeConfiguration(ddlFinName.SelectedValue, txtTerminaltypeid.Text, txtTerminaltypename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Delete", "A",rbtnStatus.SelectedValue));
                        objTerminaltype.gridPopulate(grvTerminalTypeDetails, ddlFinName.SelectedValue);

                    }
                    else if (ViewState["DelStFlag"].ToString() == "Pending" && ViewState["DelFlag"].ToString() == "Rejected")
                    {
                        ShowMsg(objTerminaltype.ManipulateTerminaltypeConfiguration(ddlFinName.SelectedValue, txtTerminaltypeid.Text, txtTerminaltypename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "A",rbtnStatus.SelectedValue));
                        objTerminaltype.gridPopulate(grvTerminalTypeDetails, ddlFinName.SelectedValue);
                        clearAll();
                    }
                    else
                    {
                        ShowMsg(objTerminaltype.ManipulateTerminaltypeConfiguration(ddlFinName.SelectedValue, txtTerminaltypeid.Text, txtTerminaltypename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty,rbtnStatus.SelectedValue));
                        objTerminaltype.gridPopulate(grvTerminalTypeDetails, ddlFinName.SelectedValue);
                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else
                {
                    ShowMsg(objTerminaltype.ManipulateTerminaltypeConfiguration(ddlFinName.SelectedValue, txtTerminaltypeid.Text, txtTerminaltypename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty,rbtnStatus.SelectedValue));
                    objTerminaltype.gridPopulate(grvTerminalTypeDetails, ddlFinName.SelectedValue);


                }
                clearAll();
                objTerminaltype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Terminal Type Saved Successfully");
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
                objTerminaltype.AuditTrail(Session["FinID"].ToString(),Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Terminal Type Details trying to Delete");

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
                            ShowMsg(objTerminaltype.ManipulateTerminaltypeConfiguration(ddlFinName.SelectedValue, txtTerminaltypeid.Text, txtTerminaltypename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R",rbtnStatus.SelectedValue));
                            objTerminaltype.gridPopulate(grvTerminalTypeDetails, ddlFinName.SelectedValue);
                            clearAll();
                        }
                        else if (ViewState["DelFlag"].ToString() == "Approved")
                        {
                            ShowMsg(objTerminaltype.ManipulateTerminaltypeConfiguration(ddlFinName.SelectedValue, txtTerminaltypeid.Text, txtTerminaltypename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "DA",rbtnStatus.SelectedValue));
                            objTerminaltype.gridPopulate(grvTerminalTypeDetails, ddlFinName.SelectedValue);
                            clearAll();
                        }
                        else
                        {
                            ShowMsg(objTerminaltype.ManipulateTerminaltypeConfiguration(ddlFinName.SelectedValue, txtTerminaltypeid.Text, txtTerminaltypename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R",rbtnStatus.SelectedValue));
                            objTerminaltype.gridPopulate(grvTerminalTypeDetails, ddlFinName.SelectedValue);
                            clearAll();


                        }

                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg(objTerminaltype.ManipulateTerminaltypeConfiguration(ddlFinName.SelectedValue, txtTerminaltypeid.Text, txtTerminaltypename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R",rbtnStatus.SelectedValue));
                    objTerminaltype.gridPopulate(grvTerminalTypeDetails, ddlFinName.SelectedValue);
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
                    ShowMsg(objTerminaltype.ManipulateTerminaltypeConfiguration(ddlFinName.SelectedValue, txtTerminaltypeid.Text, txtTerminaltypename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "P",rbtnStatus.SelectedValue));
                    objTerminaltype.gridPopulate(grvTerminalTypeDetails, ddlFinName.SelectedValue);
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    ddlReason.Enabled = false;
                    txtRemarks.Enabled = false;
                    txtRemarks.Visible = false;
                    lblRemark.Visible = false;
                    clearAll();
                }
                objTerminaltype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Terminal Type Deleted");
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objTerminaltype.Write("TerminaltypeConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Config_terminaltype.aspx", false);
        }

        protected void grvTerminalTypeDetails_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                if (grvTerminalTypeDetails.Rows.Count > 0)
                {
                    objTerminaltype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Terminal Type Binding");
                    lblMsg.Text = string.Empty;
                    ViewState["Save_Flag"] = "Update";
                    ddlFinName.ClearSelection();
                    ddlFinName.Items.FindByText(grvTerminalTypeDetails.Rows[grvTerminalTypeDetails.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                    txtTerminaltypeid.Text = grvTerminalTypeDetails.Rows[grvTerminalTypeDetails.SelectedIndex].Cells[1].Text.Trim();
                    txtTerminaltypename.Text = grvTerminalTypeDetails.Rows[grvTerminalTypeDetails.SelectedIndex].Cells[2].Text.Trim();

                    ViewState["KeyValue"] = grvTerminalTypeDetails.Rows[grvTerminalTypeDetails.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                    ViewState["DelFlag"] = grvTerminalTypeDetails.Rows[grvTerminalTypeDetails.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                    ViewState["DelStFlag"] = grvTerminalTypeDetails.Rows[grvTerminalTypeDetails.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                    rbtnStatus.SelectedValue = grvTerminalTypeDetails.Rows[grvTerminalTypeDetails.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "");
                    objTerminaltype.gridPopulate(grvTerminalTypeDetails, ddlFinName.SelectedValue);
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

                    objTerminaltype.Write("TerminaltypeConfig:- On grvBranchDetails_SelectedIndexChanged Showed the Terminaltype Details in the corresponding Controls,'" + ddlFinName.SelectedItem.Text + "','" + txtTerminaltypeid.Text.Trim() + "','" + txtTerminaltypename.Text.Trim() + "'", Session["LogFileName"].ToString());
                }
            }

            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objTerminaltype.Write("TerminaltypeConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void grvTerminalTypeDetails_RowDataBound(object sender, GridViewRowEventArgs e)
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
            objTerminaltype.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            ddlFinName.Focus();
            grvTerminalTypeDetails.Enabled = true;
            grvTerminalTypeDetails.SelectedIndex = -1;
            ddlFinName.SelectedValue = "0";
            txtTerminaltypeid.Text = "";
            txtTerminaltypename.Text = "";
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
                txtTerminaltypeid.Enabled = false;
                txtTerminaltypename.Enabled = false;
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
                txtTerminaltypeid.Enabled = false;
                txtTerminaltypename.Enabled = false;
                rbtnStatus.Enabled = false;
            }
            else
            {
                ddlFinName.Enabled = false;
                txtTerminaltypeid.Enabled = false;
                txtTerminaltypename.Enabled = false;
                btnSave.Visible = false;
                btnNew.Visible = true;
                btnDelete.Visible = false;
                btnEdit.Visible = false;
                rbtnStatus.Enabled = false;
            }
        }
        void unlockTextBoxes()
        {
           // txtTerminaltypeid.Enabled = true;
            txtTerminaltypename.Enabled = true;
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
                grvTerminalTypeDetails.Enabled = true;
                grvTerminalTypeDetails.SelectedIndex = -1;
                //objBin.BindEntityForBin(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
            }
            grvTerminalTypeDetails.Visible = true;
            objTerminaltype.gridPopulate(grvTerminalTypeDetails, ddlFinName.SelectedValue);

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

