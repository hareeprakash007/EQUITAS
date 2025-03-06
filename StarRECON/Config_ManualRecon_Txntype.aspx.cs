using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Drawing;

namespace StarRECON
{
    public partial class Config_ManualRecon_Txntype : System.Web.UI.Page
    {
        private string ScreenName = "ManualreconTxntype Configuration Page";
        BL_Config_Manualrecontxntype objManrectxntype = new BL_Config_Manualrecontxntype();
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
                    //objSqlfunction.AuditTrail(Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Sqlfunction Page Loaded");
                    // objSqlfunction.BindFinancialWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, false);
                    objManrectxntype.gridPopulate(grvTxntypeDetails);
                    objManrectxntype.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);
                    objManrectxntype.Write("SqlfunctionConfig:- Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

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
                    objManrectxntype.Write("ManrecontxntypeConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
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
            txtTypeId.Focus();
            grvTxntypeDetails.Enabled = false;
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnDelete.Visible = false;
            lblMsg.Text = string.Empty;

            ViewState["Save_Flag"] = "Insert";
            //objSqlfunction.AuditTrail(Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Sqlfunction Adding New");
            txtTypeId.Text = objManrectxntype.GetSno();
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            //objSqlfunction.AuditTrail(Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Sqlfunction Editing");
            unlockTextBoxes();
            objManrectxntype.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            grvTxntypeDetails.Enabled = false;
            btnNew.Visible = false;
            btnDelete.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnCancel.Visible = true;
            ViewState["Save_Flag"] = string.Empty;
            ViewState["Save_Flag"] = "Update";
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                //objSqlfunction.AuditTrail(Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Sqlfunction Saving");
                if (Session["Mode"].ToString() == "M")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objManrectxntype.CheckManualrecontxntype(txtTypeName.Text, "BC")) && (!objManrectxntype.CheckManualrecontxntype(txtTypeName.Text, "BN")))
                        {
                            ShowMsg(objManrectxntype.ManipulateManualrecontxntypeConfiguration(txtTypeId.Text, txtTypeName.Text,  string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A"));
                            objManrectxntype.gridPopulate(grvTxntypeDetails);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Transactiontype Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objManrectxntype.ManipulateManualrecontxntypeConfiguration(txtTypeId.Text, txtTypeName.Text,  ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A"));
                        objManrectxntype.gridPopulate(grvTxntypeDetails);
                    }
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objManrectxntype.CheckManualrecontxntype(txtTypeName.Text, "BC")) && (!objManrectxntype.CheckManualrecontxntype(txtTypeName.Text, "BN")))
                        {
                            ShowMsg(objManrectxntype.ManipulateManualrecontxntypeConfiguration(txtTypeId.Text, txtTypeName.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A"));
                            objManrectxntype.gridPopulate(grvTxntypeDetails);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Transactiontype Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objManrectxntype.ManipulateManualrecontxntypeConfiguration(txtTypeId.Text, txtTypeName.Text,  ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A"));
                        objManrectxntype.gridPopulate(grvTxntypeDetails);
                    }
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    if (ViewState["DelFlag"].ToString() == "Approved")
                    {


                        ShowMsg(objManrectxntype.ManipulateManualrecontxntypeConfiguration(txtTypeId.Text, txtTypeName.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Delete", "A"));
                        objManrectxntype.gridPopulate(grvTxntypeDetails);

                    }
                    else if (ViewState["DelStFlag"].ToString() == "Pending" && ViewState["DelFlag"].ToString() == "Rejected")
                    {
                        ShowMsg(objManrectxntype.ManipulateManualrecontxntypeConfiguration(txtTypeId.Text, txtTypeName.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "A"));
                        objManrectxntype.gridPopulate(grvTxntypeDetails);
                        clearAll();
                    }
                    else
                    {
                        ShowMsg(objManrectxntype.ManipulateManualrecontxntypeConfiguration(txtTypeId.Text, txtTypeName.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty));
                        objManrectxntype.gridPopulate(grvTxntypeDetails);
                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else
                {
                    ShowMsg(objManrectxntype.ManipulateManualrecontxntypeConfiguration(txtTypeId.Text, txtTypeName.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty));
                    objManrectxntype.gridPopulate(grvTxntypeDetails);


                }
                clearAll();
                //objSqlfunction.AuditTrail(Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Sqlfunction Saved Successfully");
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
                //objSqlfunction.AuditTrail(Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, " Sqlfunction Details trying to Delete");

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
                            ShowMsg(objManrectxntype.ManipulateManualrecontxntypeConfiguration(txtTypeId.Text, txtTypeName.Text,  ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R"));
                            objManrectxntype.gridPopulate(grvTxntypeDetails);
                            clearAll();
                        }

                        else if (ViewState["DelFlag"].ToString() == "Approved")
                        {
                            ShowMsg(objManrectxntype.ManipulateManualrecontxntypeConfiguration(txtTypeId.Text, txtTypeName.Text,  ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "DA"));
                            objManrectxntype.gridPopulate(grvTxntypeDetails);
                            clearAll();
                        }
                        else
                        {
                            ShowMsg(objManrectxntype.ManipulateManualrecontxntypeConfiguration(txtTypeId.Text, txtTypeName.Text,  ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R"));
                            objManrectxntype.gridPopulate(grvTxntypeDetails);
                            clearAll();
                        }
                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg(objManrectxntype.ManipulateManualrecontxntypeConfiguration(txtTypeId.Text, txtTypeName.Text,  ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R"));
                    objManrectxntype.gridPopulate(grvTxntypeDetails);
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
                    ShowMsg(objManrectxntype.ManipulateManualrecontxntypeConfiguration(txtTypeId.Text, txtTypeName.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "P"));
                    objManrectxntype.gridPopulate(grvTxntypeDetails);
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    ddlReason.Enabled = false;
                    txtRemarks.Enabled = false;
                    txtRemarks.Visible = false;
                    lblRemark.Visible = false;
                    clearAll();
                }
                //objSqlfunction.AuditTrail( Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Sqlfunction  Deleted");
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objManrectxntype.Write("ManrecontxntypeConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Config_ManualRecon_Txntype.aspx", false);
        }

        protected void grvTxntypeDetails_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                //objSqlfunction.AuditTrail(Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Sqlfunction Binding");
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";
                //ddlFinName.ClearSelection();
                //ddlFinName.Items.FindByText(grvBranchDetails.Rows[grvBranchDetails.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                txtTypeId.Text = grvTxntypeDetails.Rows[grvTxntypeDetails.SelectedIndex].Cells[0].Text.Trim();
                txtTypeName.Text = grvTxntypeDetails.Rows[grvTxntypeDetails.SelectedIndex].Cells[1].Text.Trim();
                ViewState["KeyValue"] = grvTxntypeDetails.Rows[grvTxntypeDetails.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
                ViewState["DelFlag"] = grvTxntypeDetails.Rows[grvTxntypeDetails.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                ViewState["DelStFlag"] = grvTxntypeDetails.Rows[grvTxntypeDetails.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                objManrectxntype.gridPopulate(grvTxntypeDetails);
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

                objManrectxntype.Write("ManrecontxntypeConfig:- On grvTxntypeDetails_SelectedIndexChanged Showed the recontxntype Details in the corresponding Controls,'" + txtTypeId.Text.Trim() + "','" + txtTypeName.Text.Trim() + "'", Session["LogFileName"].ToString());
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objManrectxntype.Write("ManrecontxntypeConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void grvTxntypeDetails_RowDataBound(object sender, GridViewRowEventArgs e)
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
            objManrectxntype.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            //ddlFinName.Focus();
            grvTxntypeDetails.Enabled = true;
            grvTxntypeDetails.SelectedIndex = -1;
            //ddlFinName.SelectedValue = "0";
            txtTypeId.Text = "";
            txtTypeName.Text = "";
            
            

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
                //ddlFinName.Enabled = true;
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
                //ddlFinName.Enabled = false;
                txtTypeId.Enabled = false;
                txtTypeName.Enabled = false;                                
            }
            else if (Session["Mode"].ToString() == "M")
            {
                btnNew.Visible = true;
                btnNew.Enabled = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;
                //ddlFinName.Enabled = false;
                txtTypeId.Enabled = false;
                txtTypeName.Enabled = false;
            }
            else
            {
                //ddlFinName.Enabled = false;
                txtTypeId.Enabled = false;
                txtTypeName.Enabled = false;
                btnSave.Visible = false;
                btnNew.Visible = true;
                btnDelete.Visible = false;
                btnEdit.Visible = false;
            }
        }
        void unlockTextBoxes()
        {
            //txtDeviceid.Enabled = true;
            txtTypeName.Enabled = true;
            //if (Session["PFinId"].ToString() == "")
            //    ddlFinName.Enabled = true;
            //else
            //    ddlFinName.Enabled = false;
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