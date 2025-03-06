using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Drawing;

namespace StarRECON
{
    public partial class Config_processcode : System.Web.UI.Page
    {
        private string ScreenName = "Process Code Configuration Page";
        BL_Config_Processcode objProcesscode = new BL_Config_Processcode();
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
                    objProcesscode.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Processcode Page Loaded");
                    objProcesscode.BindFinancialWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, false);
                    objProcesscode.gridPopulate(grvProcessCodeDetails, Session["FinId"].ToString());
                    objProcesscode.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);
                    objProcesscode.Write("ProcesscodeConfig:- Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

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
                    objProcesscode.Write("ProcesscodeConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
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
            ddlFinName.Enabled = false;
            ddlFinName.SelectedIndex = 1;
            txtProcesscode.Focus();
            grvProcessCodeDetails.Enabled = false;
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnDelete.Visible = false;
            lblMsg.Text = string.Empty;
            ViewState["Save_Flag"] = "Insert";
            objProcesscode.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Processcode Adding New");
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            objProcesscode.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Process Code Editing");
            unlockTextBoxes();
            objProcesscode.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            grvProcessCodeDetails.Enabled = false;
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
                objProcesscode.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Process Code Saving");
                if (Session["Mode"].ToString() == "M")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objProcesscode.CheckProcesscode(ddlFinName.SelectedValue, txtProcesscode.Text, "BC")) && (!objProcesscode.CheckProcesscode(ddlFinName.SelectedValue, txtProcesscode.Text, "BN")))
                        {
                            ShowMsg(objProcesscode.ManipulateProcesscodeConfiguration(ddlFinName.SelectedValue, txtProcesscode.Text, txtProcessdesc.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A",rbtnStatus.SelectedValue));
                            objProcesscode.gridPopulate(grvProcessCodeDetails, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Process Code Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objProcesscode.ManipulateProcesscodeConfiguration(ddlFinName.SelectedValue, txtProcesscode.Text, txtProcessdesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A", rbtnStatus.SelectedValue));
                        objProcesscode.gridPopulate(grvProcessCodeDetails, ddlFinName.SelectedValue);
                    }
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objProcesscode.CheckProcesscode(ddlFinName.SelectedValue, txtProcesscode.Text, "BC")) && (!objProcesscode.CheckProcesscode(ddlFinName.SelectedValue, txtProcesscode.Text, "BN")))
                        {
                            ShowMsg(objProcesscode.ManipulateProcesscodeConfiguration(ddlFinName.SelectedValue, txtProcesscode.Text, txtProcessdesc.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A", rbtnStatus.SelectedValue));
                            objProcesscode.gridPopulate(grvProcessCodeDetails, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Process Code Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objProcesscode.ManipulateProcesscodeConfiguration(ddlFinName.SelectedValue, txtProcesscode.Text, txtProcessdesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A", rbtnStatus.SelectedValue));
                        objProcesscode.gridPopulate(grvProcessCodeDetails, ddlFinName.SelectedValue);
                    }
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    if (ViewState["DelFlag"].ToString() == "Approved")
                    {
                        ShowMsg(objProcesscode.ManipulateProcesscodeConfiguration(ddlFinName.SelectedValue, txtProcesscode.Text, txtProcessdesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Delete", "A", rbtnStatus.SelectedValue));
                        objProcesscode.gridPopulate(grvProcessCodeDetails, ddlFinName.SelectedValue);
                    }

                        else if (ViewState["DelStFlag"].ToString()=="Pending" && ViewState["DelFlag"].ToString()=="Rejected")
                    {
                        ShowMsg(objProcesscode.ManipulateProcesscodeConfiguration(ddlFinName.SelectedValue, txtProcesscode.Text, txtProcessdesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "A", rbtnStatus.SelectedValue));
                       objProcesscode.gridPopulate(grvProcessCodeDetails, ddlFinName.SelectedValue);
                       clearAll();
                    }

                    else
                    {
                        ShowMsg(objProcesscode.ManipulateProcesscodeConfiguration(ddlFinName.SelectedValue, txtProcesscode.Text, txtProcessdesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty,rbtnStatus.SelectedValue));
                        objProcesscode.gridPopulate(grvProcessCodeDetails, ddlFinName.SelectedValue);
                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else
                {
                    ShowMsg(objProcesscode.ManipulateProcesscodeConfiguration(ddlFinName.SelectedValue, txtProcesscode.Text, txtProcessdesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty, rbtnStatus.SelectedValue));
                    objProcesscode.gridPopulate(grvProcessCodeDetails, ddlFinName.SelectedValue);


                }
                clearAll();
                objProcesscode.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Process Code Saved Successfully");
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
                objProcesscode.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Process Code Details trying to Delete");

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
                            ShowMsg(objProcesscode.ManipulateProcesscodeConfiguration(ddlFinName.SelectedValue, txtProcesscode.Text, txtProcessdesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnStatus.SelectedValue));
                            objProcesscode.gridPopulate(grvProcessCodeDetails, ddlFinName.SelectedValue);
                            clearAll();
                        }

                        else if (ViewState["DelFlag"].ToString() == "Approved")
                        {
                            ShowMsg(objProcesscode.ManipulateProcesscodeConfiguration(ddlFinName.SelectedValue, txtProcesscode.Text, txtProcessdesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "DA", rbtnStatus.SelectedValue));
                            objProcesscode.gridPopulate(grvProcessCodeDetails, ddlFinName.SelectedValue);
                            clearAll();
                        }                       
                        else
                        {
                            ShowMsg(objProcesscode.ManipulateProcesscodeConfiguration(ddlFinName.SelectedValue, txtProcesscode.Text, txtProcessdesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnStatus.SelectedValue));
                            objProcesscode.gridPopulate(grvProcessCodeDetails, ddlFinName.SelectedValue);
                            clearAll();
                        }               
                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg(objProcesscode.ManipulateProcesscodeConfiguration(ddlFinName.SelectedValue, txtProcesscode.Text, txtProcessdesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnStatus.SelectedValue));
                    objProcesscode.gridPopulate(grvProcessCodeDetails, ddlFinName.SelectedValue);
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
                    ShowMsg(objProcesscode.ManipulateProcesscodeConfiguration(ddlFinName.SelectedValue, txtProcesscode.Text, txtProcessdesc.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "P", rbtnStatus.SelectedValue));
                    objProcesscode.gridPopulate(grvProcessCodeDetails, ddlFinName.SelectedValue);
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    ddlReason.Enabled = false;
                    txtRemarks.Enabled = false;
                    txtRemarks.Visible = false;
                    lblRemark.Visible = false;
                    clearAll();
                }
                objProcesscode.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Process Code Deleted");
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objProcesscode.Write("ProcesscodeConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Config_processcode.aspx", false);
        }

        protected void grvProcessCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                if (grvProcessCodeDetails.Rows.Count > 0)
                {
                    objProcesscode.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Process Code Binding");
                    lblMsg.Text = string.Empty;
                    ViewState["Save_Flag"] = "Update";
                    ddlFinName.ClearSelection();
                    ddlFinName.Items.FindByText(grvProcessCodeDetails.Rows[grvProcessCodeDetails.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                    txtProcesscode.Text = grvProcessCodeDetails.Rows[grvProcessCodeDetails.SelectedIndex].Cells[1].Text.Trim();
                    txtProcessdesc.Text = grvProcessCodeDetails.Rows[grvProcessCodeDetails.SelectedIndex].Cells[2].Text.Trim();

                    ViewState["KeyValue"] = grvProcessCodeDetails.Rows[grvProcessCodeDetails.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                    ViewState["DelFlag"] = grvProcessCodeDetails.Rows[grvProcessCodeDetails.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                    ViewState["DelStFlag"] = grvProcessCodeDetails.Rows[grvProcessCodeDetails.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                    rbtnStatus.SelectedValue = grvProcessCodeDetails.Rows[grvProcessCodeDetails.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "");
                    objProcesscode.gridPopulate(grvProcessCodeDetails, ddlFinName.SelectedValue);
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

                    objProcesscode.Write("ProcesscodeConfig:- On grvBranchDetails_SelectedIndexChanged Showed the Processcode Details in the corresponding Controls,'" + ddlFinName.SelectedItem.Text + "','" + txtProcesscode.Text.Trim() + "','" + txtProcessdesc.Text.Trim() + "'", Session["LogFileName"].ToString());
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objProcesscode.Write("ProcesscodeConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }


        protected void grvProcessCode_RowDataBound(object sender, GridViewRowEventArgs e)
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
            objProcesscode.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            ddlFinName.Focus();
            grvProcessCodeDetails.Enabled = true;
            grvProcessCodeDetails.SelectedIndex = -1;
            ddlFinName.SelectedValue = "0";
            txtProcesscode.Text = "";
            txtProcessdesc.Text = "";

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
                txtProcesscode.Enabled = false;
                txtProcessdesc.Enabled = false;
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
                txtProcesscode.Enabled = false;
                txtProcessdesc.Enabled = false;
                rbtnStatus.Enabled = false;
            }
            else
            {
                ddlFinName.Enabled = false;
                txtProcesscode.Enabled = false;
                txtProcessdesc.Enabled = false;
                btnSave.Visible = false;
                btnNew.Visible = true;
                btnDelete.Visible = false;
                btnEdit.Visible = false;
                rbtnStatus.Enabled = false;
            }
        }
        void unlockTextBoxes()
        {
            txtProcesscode.Enabled = true;
            txtProcessdesc.Enabled = true;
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
                grvProcessCodeDetails.Enabled = true;
                grvProcessCodeDetails.SelectedIndex = -1;
                //objBin.BindEntityForBin(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
            }
            grvProcessCodeDetails.Visible = true;
            objProcesscode.gridPopulate(grvProcessCodeDetails, ddlFinName.SelectedValue);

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