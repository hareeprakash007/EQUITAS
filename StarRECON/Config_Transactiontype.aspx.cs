using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Drawing;

namespace StarRECON
{
    public partial class Config_Transactiontype : System.Web.UI.Page
    {
        private string ScreenName = "Transaction Type Configuration Page";
        BL_Config_Transactiontype objTransactiontype = new BL_Config_Transactiontype();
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
                    objTransactiontype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Transactiontype Page Loaded");
                    objTransactiontype.BindFinancialWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, false);
                    objTransactiontype.gridPopulate(grvTransactiontypedetails, Session["FinId"].ToString());
                    objTransactiontype.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);
                    objTransactiontype.Write("TransactiontypeConfig:- Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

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
                    objTransactiontype.Write("TransactiontypeConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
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
            grvTransactiontypedetails.Enabled = false;
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnDelete.Visible = false;
            lblMsg.Text = string.Empty;
            rbtnStatus.Enabled = true;
            ViewState["Save_Flag"] = "Insert";
            objTransactiontype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Transactiontype Details Adding New");
            txtTxntypeid.Text = objTransactiontype.GetSno(Session["FinId"].ToString());
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            objTransactiontype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Transaction Type Editing");
            unlockTextBoxes();
            objTransactiontype.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            grvTransactiontypedetails.Enabled = false;
            btnNew.Visible = false;
            btnDelete.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnCancel.Visible = true;
            ddlFinName.Enabled = true;
            rbtnStatus.Enabled = true;
            ViewState["Save_Flag"] = string.Empty;
            ViewState["Save_Flag"] = "Update";
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                objTransactiontype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Device Type Saving");
                if (Session["Mode"].ToString() == "M")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objTransactiontype.CheckTransactiontype(ddlFinName.SelectedValue, txtTxntypename.Text, "BC")) && (!objTransactiontype.CheckTransactiontype(ddlFinName.SelectedValue, txtTxntypename.Text, "BN")))
                        {
                            ShowMsg(objTransactiontype.ManipulateTransactiontypeConfiguration(ddlFinName.SelectedValue, txtTxntypeid.Text, txtTxntypename.Text,rbtnStatus.SelectedValue.Trim(), string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A"));
                            objTransactiontype.gridPopulate(grvTransactiontypedetails, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Transaction Type Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objTransactiontype.ManipulateTransactiontypeConfiguration(ddlFinName.SelectedValue, txtTxntypeid.Text, txtTxntypename.Text, rbtnStatus.SelectedValue.Trim(), ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A"));
                        objTransactiontype.gridPopulate(grvTransactiontypedetails, ddlFinName.SelectedValue);
                    }
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objTransactiontype.CheckTransactiontype(ddlFinName.SelectedValue, txtTxntypename.Text, "BC")) && (!objTransactiontype.CheckTransactiontype(ddlFinName.SelectedValue, txtTxntypename.Text, "BN")))
                        {
                            ShowMsg(objTransactiontype.ManipulateTransactiontypeConfiguration(ddlFinName.SelectedValue, txtTxntypeid.Text, txtTxntypename.Text, rbtnStatus.SelectedValue.Trim(), string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A"));
                            objTransactiontype.gridPopulate(grvTransactiontypedetails, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Transaction Type Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objTransactiontype.ManipulateTransactiontypeConfiguration(ddlFinName.SelectedValue, txtTxntypeid.Text, txtTxntypename.Text, rbtnStatus.SelectedValue.Trim(), ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A"));
                        objTransactiontype.gridPopulate(grvTransactiontypedetails, ddlFinName.SelectedValue);

                    }
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    if (ViewState["DelFlag"].ToString() == "Approved")
                    {
                        ShowMsg(objTransactiontype.ManipulateTransactiontypeConfiguration(ddlFinName.SelectedValue, txtTxntypeid.Text, txtTxntypename.Text, rbtnStatus.SelectedValue.Trim(), ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Delete", "A"));
                        objTransactiontype.gridPopulate(grvTransactiontypedetails, ddlFinName.SelectedValue);

                    }
                    else if (ViewState["DelStFlag"].ToString() == "Pending" && ViewState["DelFlag"].ToString() == "Rejected")
                    {
                        ShowMsg(objTransactiontype.ManipulateTransactiontypeConfiguration(ddlFinName.SelectedValue, txtTxntypeid.Text, txtTxntypename.Text, rbtnStatus.SelectedValue.Trim(), ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "A"));
                        objTransactiontype.gridPopulate(grvTransactiontypedetails, ddlFinName.SelectedValue);
                        clearAll();
                    }
                    else
                    {
                        ShowMsg(objTransactiontype.ManipulateTransactiontypeConfiguration(ddlFinName.SelectedValue, txtTxntypeid.Text, txtTxntypename.Text, rbtnStatus.SelectedValue.Trim(), ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty));
                        objTransactiontype.gridPopulate(grvTransactiontypedetails, ddlFinName.SelectedValue);
                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else
                {
                    ShowMsg(objTransactiontype.ManipulateTransactiontypeConfiguration(ddlFinName.SelectedValue, txtTxntypeid.Text, txtTxntypename.Text, rbtnStatus.SelectedValue.Trim(), ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty));
                    objTransactiontype.gridPopulate(grvTransactiontypedetails, ddlFinName.SelectedValue);
                }
                clearAll();
                objTransactiontype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Transaction Type Saved Successfully");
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
                objTransactiontype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Transaction Type  Details trying to Delete");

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
                            ShowMsg(objTransactiontype.ManipulateTransactiontypeConfiguration(ddlFinName.SelectedValue, txtTxntypeid.Text, txtTxntypename.Text, rbtnStatus.SelectedValue.Trim(), ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R"));
                            objTransactiontype.gridPopulate(grvTransactiontypedetails, ddlFinName.SelectedValue);
                            clearAll();
                        }

                        else if (ViewState["DelFlag"].ToString() == "Approved")
                        {
                            ShowMsg(objTransactiontype.ManipulateTransactiontypeConfiguration(ddlFinName.SelectedValue, txtTxntypeid.Text, txtTxntypename.Text, rbtnStatus.SelectedValue.Trim(), ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "DA"));
                            objTransactiontype.gridPopulate(grvTransactiontypedetails, ddlFinName.SelectedValue);
                            clearAll();
                        }
                        else
                        {
                            ShowMsg(objTransactiontype.ManipulateTransactiontypeConfiguration(ddlFinName.SelectedValue, txtTxntypeid.Text, txtTxntypename.Text, rbtnStatus.SelectedValue.Trim(), ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R"));
                            objTransactiontype.gridPopulate(grvTransactiontypedetails, ddlFinName.SelectedValue);
                            clearAll();
                        }

                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg(objTransactiontype.ManipulateTransactiontypeConfiguration(ddlFinName.SelectedValue, txtTxntypeid.Text, txtTxntypename.Text, rbtnStatus.SelectedValue.Trim(), ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R"));
                    objTransactiontype.gridPopulate(grvTransactiontypedetails, ddlFinName.SelectedValue);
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
                    ShowMsg(objTransactiontype.ManipulateTransactiontypeConfiguration(ddlFinName.SelectedValue, txtTxntypeid.Text, txtTxntypename.Text, rbtnStatus.SelectedValue.Trim(), ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "P"));
                    objTransactiontype.gridPopulate(grvTransactiontypedetails, ddlFinName.SelectedValue);
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    ddlReason.Enabled = false;
                    txtRemarks.Enabled = false;
                    txtRemarks.Visible = false;
                    lblRemark.Visible = false;
                    clearAll();
                }
                objTransactiontype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Transaction Type  Deleted");
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objTransactiontype.Write("TransactiontypeConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Config_Transactiontype.aspx", false);
        }

        protected void grvTransactiontypeDetails_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                if (grvTransactiontypedetails.Rows.Count > 0)
                {
                    objTransactiontype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Transaction Type Binding");
                    lblMsg.Text = string.Empty;
                    ViewState["Save_Flag"] = "Update";
                    ddlFinName.ClearSelection();
                    ddlFinName.Items.FindByText(grvTransactiontypedetails.Rows[grvTransactiontypedetails.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                    txtTxntypeid.Text = grvTransactiontypedetails.Rows[grvTransactiontypedetails.SelectedIndex].Cells[1].Text.Trim();
                    txtTxntypename.Text = grvTransactiontypedetails.Rows[grvTransactiontypedetails.SelectedIndex].Cells[2].Text.Trim();
                    ViewState["KeyValue"] = grvTransactiontypedetails.Rows[grvTransactiontypedetails.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                    ViewState["DelFlag"] = grvTransactiontypedetails.Rows[grvTransactiontypedetails.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                    ViewState["DelStFlag"] = grvTransactiontypedetails.Rows[grvTransactiontypedetails.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                    objTransactiontype.gridPopulate(grvTransactiontypedetails, ddlFinName.SelectedValue);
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
                    objTransactiontype.Write("TransactiontypeConfig:- On grvTransactiontypeDetails_SelectedIndexChanged Showed the Transactiontype Details in the corresponding Controls,'" + ddlFinName.SelectedItem.Text + "','" + txtTxntypeid.Text.Trim() + "','" + txtTxntypename.Text.Trim() + "'", Session["LogFileName"].ToString());
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objTransactiontype.Write("TransactiontypeConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void grvTransactiontypeDetails_RowDataBound(object sender, GridViewRowEventArgs e)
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
            objTransactiontype.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            ddlFinName.Focus();
            grvTransactiontypedetails.Enabled = true;
            grvTransactiontypedetails.SelectedIndex = -1;
            ddlFinName.SelectedValue = "0";
            txtTxntypeid.Text = "";
            txtTxntypename.Text = "";
            rbtnStatus.Enabled = false;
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
                txtTxntypeid.Enabled = false;
                txtTxntypename.Enabled = false;
            }
            else if (Session["Mode"].ToString() == "M")
            {
                btnNew.Visible = true;
                btnNew.Enabled = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;
                ddlFinName.Enabled = false;
                txtTxntypeid.Enabled = false;
                txtTxntypename.Enabled = false;
                rbtnStatus.Enabled = false;
            }
            else
            {
                ddlFinName.Enabled = false;
                txtTxntypeid.Enabled = false;
                txtTxntypename.Enabled = false;
                btnSave.Visible = false;
                btnNew.Visible = true;
                btnDelete.Visible = false;
                btnEdit.Visible = false;
                rbtnStatus.Enabled = false;
            }
        }
        void unlockTextBoxes()
        {
            //txtCounterid.Enabled = true;
            txtTxntypename.Enabled = true;

            if (Session["PFinId"].ToString() == "")
                ddlFinName.Enabled = true;
            else
                ddlFinName.Enabled = false;
        }
        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlFinName.SelectedValue != "0")
            {
                grvTransactiontypedetails.Enabled = true;
                grvTransactiontypedetails.SelectedIndex = -1;
                //objBin.BindEntityForBin(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
            }
            grvTransactiontypedetails.Visible = true;
            objTransactiontype.gridPopulate(grvTransactiontypedetails, ddlFinName.SelectedValue);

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