using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Drawing;


namespace StarRECON
{
    public partial class Config_ManualReconFilter : System.Web.UI.Page
    {
        private string ScreenName = "ManualreconFilter Configuration Page";
        BL_Config_Manualreconfilter objManrecfilter = new BL_Config_Manualreconfilter();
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
                    objManrecfilter.gridPopulate(grvReconfilterDetails);
                    objManrecfilter.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);
                    objManrecfilter.Write("SqlfunctionConfig:- Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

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
                    objManrecfilter.Write("ManrecontxnfilterConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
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
            txtFieldId.Focus();
            grvReconfilterDetails.Enabled = false;
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnDelete.Visible = false;
            lblMsg.Text = string.Empty;
            ViewState["Save_Flag"] = "Insert";
            //objSqlfunction.AuditTrail(Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Sqlfunction Adding New");
            txtFieldId.Text = objManrecfilter.GetSno();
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
            objManrecfilter.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            grvReconfilterDetails.Enabled = false;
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
                        if ((!objManrecfilter.CheckManualreconfilter(txtFieldName.Text, "BC")) && (!objManrecfilter.CheckManualreconfilter(txtFieldName.Text, "BN")))
                        {
                            ShowMsg(objManrecfilter.ManipulateManualreconfilterConfiguration(txtFieldId.Text, txtFieldName.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A",rbtnStatus.SelectedValue));
                            objManrecfilter.gridPopulate(grvReconfilterDetails);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "ReconFilter Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objManrecfilter.ManipulateManualreconfilterConfiguration(txtFieldId.Text, txtFieldName.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A", rbtnStatus.SelectedValue));
                        objManrecfilter.gridPopulate(grvReconfilterDetails);
                    }
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objManrecfilter.CheckManualreconfilter(txtFieldName.Text, "BC")) && (!objManrecfilter.CheckManualreconfilter(txtFieldName.Text, "BN")))
                        {
                            ShowMsg(objManrecfilter.ManipulateManualreconfilterConfiguration(txtFieldId.Text, txtFieldName.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A", rbtnStatus.SelectedValue));
                            objManrecfilter.gridPopulate(grvReconfilterDetails);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "ReconFilter Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objManrecfilter.ManipulateManualreconfilterConfiguration(txtFieldId.Text, txtFieldName.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A", rbtnStatus.SelectedValue));
                        objManrecfilter.gridPopulate(grvReconfilterDetails);
                    }
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    if (ViewState["DelFlag"].ToString() == "Approved")
                    {


                        ShowMsg(objManrecfilter.ManipulateManualreconfilterConfiguration(txtFieldId.Text, txtFieldName.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Delete", "A", rbtnStatus.SelectedValue));
                        objManrecfilter.gridPopulate(grvReconfilterDetails);

                    }
                    else if (ViewState["DelStFlag"].ToString() == "Pending" && ViewState["DelFlag"].ToString() == "Rejected")
                    {
                        ShowMsg(objManrecfilter.ManipulateManualreconfilterConfiguration(txtFieldId.Text, txtFieldName.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "A", rbtnStatus.SelectedValue));
                        objManrecfilter.gridPopulate(grvReconfilterDetails);
                        clearAll();
                    }
                    else
                    {
                        ShowMsg(objManrecfilter.ManipulateManualreconfilterConfiguration(txtFieldId.Text, txtFieldName.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty, rbtnStatus.SelectedValue));
                        objManrecfilter.gridPopulate(grvReconfilterDetails);
                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else
                {
                    ShowMsg(objManrecfilter.ManipulateManualreconfilterConfiguration(txtFieldId.Text, txtFieldName.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty, rbtnStatus.SelectedValue));
                    objManrecfilter.gridPopulate(grvReconfilterDetails);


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
                            ShowMsg(objManrecfilter.ManipulateManualreconfilterConfiguration(txtFieldId.Text, txtFieldName.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnStatus.SelectedValue));
                            objManrecfilter.gridPopulate(grvReconfilterDetails);
                            clearAll();
                        }

                        else if (ViewState["DelFlag"].ToString() == "Approved")
                        {
                            ShowMsg(objManrecfilter.ManipulateManualreconfilterConfiguration(txtFieldId.Text, txtFieldName.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "DA", rbtnStatus.SelectedValue));
                            objManrecfilter.gridPopulate(grvReconfilterDetails);
                            clearAll();
                        }
                        else
                        {
                            ShowMsg(objManrecfilter.ManipulateManualreconfilterConfiguration(txtFieldId.Text, txtFieldName.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnStatus.SelectedValue));
                            objManrecfilter.gridPopulate(grvReconfilterDetails);
                            clearAll();
                        }
                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg(objManrecfilter.ManipulateManualreconfilterConfiguration(txtFieldId.Text, txtFieldName.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnStatus.SelectedValue));
                    objManrecfilter.gridPopulate(grvReconfilterDetails);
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
                    ShowMsg(objManrecfilter.ManipulateManualreconfilterConfiguration(txtFieldId.Text, txtFieldName.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "P", rbtnStatus.SelectedValue));
                    objManrecfilter.gridPopulate(grvReconfilterDetails);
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
                    objManrecfilter.Write("ManreconfilterConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Config_ManualReconFilter.aspx", false);
        }

        protected void grvReconfilterDetails_SelectedIndexChanged(object sender, EventArgs e)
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
                txtFieldId.Text = grvReconfilterDetails.Rows[grvReconfilterDetails.SelectedIndex].Cells[0].Text.Trim();
                txtFieldName.Text = grvReconfilterDetails.Rows[grvReconfilterDetails.SelectedIndex].Cells[1].Text.Trim();
                ViewState["KeyValue"] = grvReconfilterDetails.Rows[grvReconfilterDetails.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
                ViewState["DelFlag"] = grvReconfilterDetails.Rows[grvReconfilterDetails.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                ViewState["DelStFlag"] = grvReconfilterDetails.Rows[grvReconfilterDetails.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                rbtnStatus.SelectedValue = grvReconfilterDetails.Rows[grvReconfilterDetails.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                objManrecfilter.gridPopulate(grvReconfilterDetails);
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

                objManrecfilter.Write("ManreconfilterConfig:- On grvReconfilterDetails_SelectedIndexChanged Showed the reconfilter Details in the corresponding Controls,'" + txtFieldId.Text.Trim() + "','" + txtFieldName.Text.Trim() + "'", Session["LogFileName"].ToString());
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objManrecfilter.Write("ManreconfilterConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void grvReconfilterDetails_RowDataBound(object sender, GridViewRowEventArgs e)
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
            objManrecfilter.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            //ddlFinName.Focus();
            grvReconfilterDetails.Enabled = true;
            grvReconfilterDetails.SelectedIndex = -1;
            //ddlFinName.SelectedValue = "0";
            txtFieldId.Text = "";
            txtFieldName.Text = "";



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
                txtFieldId.Enabled = false;
                txtFieldName.Enabled = false;
                rbtnStatus.Enabled = false;
            }
            else if (Session["Mode"].ToString() == "M")
            {
                btnNew.Visible = true;
                btnNew.Enabled = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;
                //ddlFinName.Enabled = false;
                txtFieldId.Enabled = false;
                txtFieldName.Enabled = false;
                rbtnStatus.Enabled = false;
            }
            else
            {
                //ddlFinName.Enabled = false;
                txtFieldId.Enabled = false;
                txtFieldName.Enabled = false;
                btnSave.Visible = false;
                btnNew.Visible = true;
                btnDelete.Visible = false;
                btnEdit.Visible = false;
                rbtnStatus.Enabled = false;
            }
        }
        void unlockTextBoxes()
        {
            rbtnStatus.Enabled = true;
            //txtDeviceid.Enabled = true;
            txtFieldName.Enabled = true;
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