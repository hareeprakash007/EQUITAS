using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Common;
using Recon_Configuration;
using Recon_Users;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Data;

namespace StarRECON
{
    public partial class Config_cardtype : System.Web.UI.Page
    {
        private string ScreenName = "Cardtype Configuration";
        BL_Config_cardtype objcardtype = new BL_Config_cardtype();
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
                    BindCardtname();
                    lockTextBoxes();
                    //clearAll();
                    objcardtype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Cardtype Page Loaded");
                    objcardtype.BindFinancialWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, false);
                    objcardtype.gridPopulate(grvCardTypeDetails, Session["FinId"].ToString());
                    objcardtype.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);
                    objcardtype.Write("CardtypeConfig:- Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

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
                    objcardtype.Write("CardtypeConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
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
            txtCardid.Focus();
            ddlFinName.Enabled = false;
            ddlFinName.SelectedIndex = 1;
            grvCardTypeDetails.Enabled = false;
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnDelete.Visible = false;
            lblMsg.Text = string.Empty;
            ViewState["Save_Flag"] = "Insert";
            objcardtype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Cardtype Adding New");
            txtCardid.Text = objcardtype.GetSno(Session["FinId"].ToString());
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {

            try
            {
                objcardtype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Device Type Saving");
                if (Session["Mode"].ToString() == "M")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objcardtype.CheckCardtype(ddlFinName.SelectedValue, txtCardtype.Text,ddlCardName.SelectedItem.Text, "BC")) && (!objcardtype.CheckCardtype(ddlFinName.SelectedValue, txtCardtype.Text,ddlCardName.SelectedItem.Text, "BN")))
                        {
                            ShowMsg(objcardtype.ManipulateCardtypeConfiguration(ddlFinName.SelectedValue, txtCardid.Text, txtCardtype.Text, ddlCardName.SelectedItem.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A",rbtnStatus.SelectedValue));
                            objcardtype.gridPopulate(grvCardTypeDetails, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Card Type Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        if ((!objcardtype.CheckCardtype(ddlFinName.SelectedValue, txtCardtype.Text, ddlCardName.SelectedItem.Text, "BC")) && (!objcardtype.CheckCardtype(ddlFinName.SelectedValue, txtCardtype.Text, ddlCardName.SelectedItem.Text, "BN")))
                        {
                            ShowMsg(objcardtype.ManipulateCardtypeConfiguration(ddlFinName.SelectedValue, txtCardid.Text, txtCardtype.Text, ddlCardName.SelectedItem.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A", rbtnStatus.SelectedValue));
                            objcardtype.gridPopulate(grvCardTypeDetails, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Card Type Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objcardtype.CheckCardtype(ddlFinName.SelectedValue, txtCardtype.Text,ddlCardName.SelectedItem.Text, "BC")) && (!objcardtype.CheckCardtype(ddlFinName.SelectedValue, txtCardtype.Text,ddlCardName.SelectedItem.Text ,"BN")))
                        {
                            ShowMsg(objcardtype.ManipulateCardtypeConfiguration(ddlFinName.SelectedValue, txtCardid.Text, txtCardtype.Text, ddlCardName.SelectedItem.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A",rbtnStatus.SelectedValue));
                            objcardtype.gridPopulate(grvCardTypeDetails, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Card Type Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }

                    else
                    {
                        if ((!objcardtype.CheckCardtype(ddlFinName.SelectedValue, txtCardtype.Text, ddlCardName.SelectedItem.Text, "BC")) && (!objcardtype.CheckCardtype(ddlFinName.SelectedValue, txtCardtype.Text, ddlCardName.SelectedItem.Text, "BN")))
                        {
                            ShowMsg(objcardtype.ManipulateCardtypeConfiguration(ddlFinName.SelectedValue, txtCardid.Text, txtCardtype.Text, ddlCardName.SelectedItem.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A",rbtnStatus.SelectedValue));
                            objcardtype.gridPopulate(grvCardTypeDetails, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Card Type Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }

                    }
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    if (ViewState["DelFlag"].ToString() == "Approved")
                    {


                        ShowMsg(objcardtype.ManipulateCardtypeConfiguration(ddlFinName.SelectedValue, txtCardid.Text, txtCardtype.Text, ddlCardName.SelectedItem.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Delete", "A",rbtnStatus.SelectedValue));
                        objcardtype.gridPopulate(grvCardTypeDetails, ddlFinName.SelectedValue);

                    }
                    else if (ViewState["DelStFlag"].ToString() == "Pending" && ViewState["DelFlag"].ToString() == "Rejected")
                    {
                        ShowMsg(objcardtype.ManipulateCardtypeConfiguration(ddlFinName.SelectedValue, txtCardid.Text, txtCardtype.Text, ddlCardName.SelectedItem.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "A",rbtnStatus.SelectedValue));
                        objcardtype.gridPopulate(grvCardTypeDetails, ddlFinName.SelectedValue);
                        clearAll();
                    }
                    else
                    {
                        ShowMsg(objcardtype.ManipulateCardtypeConfiguration(ddlFinName.SelectedValue, txtCardid.Text, txtCardtype.Text, ddlCardName.SelectedItem.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty,rbtnStatus.SelectedValue));
                        objcardtype.gridPopulate(grvCardTypeDetails, ddlFinName.SelectedValue);
                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else
                {
                    ShowMsg(objcardtype.ManipulateCardtypeConfiguration(ddlFinName.SelectedValue, txtCardid.Text, txtCardtype.Text, ddlCardName.SelectedItem.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty,rbtnStatus.SelectedValue));
                    objcardtype.gridPopulate(grvCardTypeDetails, ddlFinName.SelectedValue);


                }
                clearAll();
                objcardtype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Card Type Saved Successfully");
            }

            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            objcardtype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Card Type Editing");
            unlockTextBoxes();
            objcardtype.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            grvCardTypeDetails.Enabled = false;
            btnNew.Visible = false;
            btnDelete.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnCancel.Visible = true;
            ddlFinName.Enabled = true;
            ViewState["Save_Flag"] = string.Empty;
            ViewState["Save_Flag"] = "Update";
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
                objcardtype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Card Type  Details trying to Delete");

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
                            ShowMsg(objcardtype.ManipulateCardtypeConfiguration(ddlFinName.SelectedValue, txtCardid.Text, txtCardtype.Text, ddlCardName.SelectedItem.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R",rbtnStatus.SelectedValue));
                            objcardtype.gridPopulate(grvCardTypeDetails, ddlFinName.SelectedValue);
                            clearAll();
                        }

                        else if (ViewState["DelFlag"].ToString() == "Approved")
                        {
                            ShowMsg(objcardtype.ManipulateCardtypeConfiguration(ddlFinName.SelectedValue, txtCardid.Text, txtCardtype.Text, ddlCardName.SelectedItem.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "DA",rbtnStatus.SelectedValue));
                            objcardtype.gridPopulate(grvCardTypeDetails, ddlFinName.SelectedValue);
                            clearAll();
                        }
                        else
                        {
                            ShowMsg(objcardtype.ManipulateCardtypeConfiguration(ddlFinName.SelectedValue, txtCardid.Text, txtCardtype.Text, ddlCardName.SelectedItem.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R",rbtnStatus.SelectedValue));
                            objcardtype.gridPopulate(grvCardTypeDetails, ddlFinName.SelectedValue);
                            clearAll();
                        }

                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg(objcardtype.ManipulateCardtypeConfiguration(ddlFinName.SelectedValue, txtCardid.Text, txtCardtype.Text, ddlCardName.SelectedItem.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R",rbtnStatus.SelectedValue));
                    objcardtype.gridPopulate(grvCardTypeDetails, ddlFinName.SelectedValue);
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
                    ShowMsg(objcardtype.ManipulateCardtypeConfiguration(ddlFinName.SelectedValue, txtCardid.Text, txtCardtype.Text, ddlCardName.SelectedItem.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "P",rbtnStatus.SelectedValue));
                    objcardtype.gridPopulate(grvCardTypeDetails, ddlFinName.SelectedValue);
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    ddlReason.Enabled = false;
                    txtRemarks.Enabled = false;
                    txtRemarks.Visible = false;
                    lblRemark.Visible = false;
                    clearAll();
                }
                objcardtype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Card Type  Deleted");
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objcardtype.Write("CardtypeConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Config_cardtype.aspx", false);
        }
        protected void grvCardTypeDetails_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {

                if (grvCardTypeDetails.Rows.Count > 0)
                {
                    objcardtype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Card Type Binding");
                    lblMsg.Text = string.Empty;
                    ViewState["Save_Flag"] = "Update";
                    ddlFinName.ClearSelection();
                    ddlFinName.Items.FindByText(grvCardTypeDetails.Rows[grvCardTypeDetails.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                    txtCardid.Text = grvCardTypeDetails.Rows[grvCardTypeDetails.SelectedIndex].Cells[1].Text.Trim();
                    txtCardtype.Text = grvCardTypeDetails.Rows[grvCardTypeDetails.SelectedIndex].Cells[2].Text.Trim();
                    ddlCardName.Text = grvCardTypeDetails.Rows[grvCardTypeDetails.SelectedIndex].Cells[3].Text.Trim();

                    ViewState["KeyValue"] = grvCardTypeDetails.Rows[grvCardTypeDetails.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                    ViewState["DelFlag"] = grvCardTypeDetails.Rows[grvCardTypeDetails.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                    ViewState["DelStFlag"] = grvCardTypeDetails.Rows[grvCardTypeDetails.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "");
                    rbtnStatus.SelectedValue = grvCardTypeDetails.Rows[grvCardTypeDetails.SelectedIndex].Cells[7].Text.Replace("&nbsp;", "");
                    objcardtype.gridPopulate(grvCardTypeDetails, ddlFinName.SelectedValue);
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

                    objcardtype.Write("CardtypeConfig:- On grvCardTypeDetails_SelectedIndexChanged Showed the Cardtype Details in the corresponding Controls,'" + ddlFinName.SelectedItem.Text + "','" + txtCardid.Text.Trim() + "','" + txtCardtype.Text.Trim() + "','" + ddlCardName.SelectedItem.Text + "'", Session["LogFileName"].ToString());
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objcardtype.Write("CardtypeConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void grvCardTypeDetails_RowDataBound(object sender, GridViewRowEventArgs e)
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
            objcardtype.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            ddlFinName.Focus();
            grvCardTypeDetails.Enabled = true;
            grvCardTypeDetails.SelectedIndex = -1;
            ddlFinName.SelectedValue = "0";
            txtCardid.Text = "";
            txtCardtype.Text = "";
            ddlCardName.SelectedValue = "0";
            //ddlCardName.SelectedItem.Text = "";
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
                txtCardid.Enabled = false;
                txtCardtype.Enabled = false;
                ddlCardName.Enabled = false;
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
                txtCardid.Enabled = false;
                txtCardtype.Enabled = false;
                ddlCardName.Enabled = false;
                rbtnStatus.Enabled = false;

            }
            else
            {
                ddlFinName.Enabled = false;
                txtCardid.Enabled = false;
                txtCardtype.Enabled = false;
                ddlCardName.Enabled = false;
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
            txtCardtype.Enabled = true;
            ddlCardName.Enabled = true;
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
                grvCardTypeDetails.Enabled = true;
                grvCardTypeDetails.SelectedIndex = -1;

            }
            grvCardTypeDetails.Visible = true;
            objcardtype.gridPopulate(grvCardTypeDetails, ddlFinName.SelectedValue);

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

        private void BindCardtname()
        {
            ddlCardName.Items.Insert(0, new ListItem("--Select--", "0"));
            ddlCardName.Items.Add("Debit");
            ddlCardName.Items.Add("Credit");
        }
    }
}