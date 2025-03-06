using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Drawing;

namespace StarRECON
{
    public partial class Config_Devicetype : System.Web.UI.Page
    {

        private string ScreenName = "Device Type Configuration Page";
        BL_Config_Devicetype objDevicetype = new BL_Config_Devicetype();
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
                    objDevicetype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Devicetype Page Loaded");
                    objDevicetype.BindFinancialWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, false);
                    objDevicetype.gridPopulate(grvDevicetypedetails, Session["FinId"].ToString());
                    objDevicetype.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);
                    objDevicetype.Write("DevicetypeConfig:- Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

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
                    objDevicetype.Write("DevicetypeConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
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
            grvDevicetypedetails.Enabled = false;
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnDelete.Visible = false;
            lblMsg.Text = string.Empty;
            ViewState["Save_Flag"] = "Insert";
            objDevicetype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "DeviceTypeDetails Adding New");
            txtDeviceid.Text = objDevicetype.GetSno(Session["FinId"].ToString());
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                objDevicetype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Device Type Saving");
                if (Session["Mode"].ToString() == "M")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objDevicetype.CheckDevicetype(ddlFinName.SelectedValue, txtDevicename.Text, "BC")) && (!objDevicetype.CheckDevicetype(ddlFinName.SelectedValue, txtDevicename.Text, "BN")))
                        {
                            ShowMsg(objDevicetype.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtDeviceid.Text, txtDevicename.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A", rbtnStatus.SelectedValue, rbtnRollback.SelectedValue));
                            objDevicetype.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Device Type Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objDevicetype.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtDeviceid.Text, txtDevicename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A", rbtnStatus.SelectedValue, rbtnRollback.SelectedValue));
                        objDevicetype.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                    }
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objDevicetype.CheckDevicetype(ddlFinName.SelectedValue, txtDevicename.Text, "BC")) && (!objDevicetype.CheckDevicetype(ddlFinName.SelectedValue, txtDevicename.Text, "BN")))
                        {
                            ShowMsg(objDevicetype.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtDeviceid.Text, txtDevicename.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A", rbtnStatus.SelectedValue, rbtnRollback.SelectedValue));
                            objDevicetype.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Device Type Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objDevicetype.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtDeviceid.Text, txtDevicename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A", rbtnStatus.SelectedValue, rbtnRollback.SelectedValue));
                        objDevicetype.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);

                    }
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    if (ViewState["DelFlag"].ToString() == "Approved")
                    {


                        ShowMsg(objDevicetype.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtDeviceid.Text, txtDevicename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Delete", "A", rbtnStatus.SelectedValue, rbtnRollback.SelectedValue));
                        objDevicetype.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);

                    }
                    else if (ViewState["DelStFlag"].ToString() == "Pending" && ViewState["DelFlag"].ToString() == "Rejected")
                    {
                        ShowMsg(objDevicetype.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtDeviceid.Text, txtDevicename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "A", rbtnStatus.SelectedValue, rbtnRollback.SelectedValue));
                        objDevicetype.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                        clearAll();
                    }
                    else
                    {
                        ShowMsg(objDevicetype.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtDeviceid.Text, txtDevicename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty, rbtnStatus.SelectedValue, rbtnRollback.SelectedValue));
                        objDevicetype.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else
                {
                    ShowMsg(objDevicetype.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtDeviceid.Text, txtDevicename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty, rbtnStatus.SelectedValue, rbtnRollback.SelectedValue));
                    objDevicetype.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                }
              
                clearAll();
                objDevicetype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Device Type Saved Successfully");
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
                objDevicetype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Device Type  Details trying to Delete");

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
                            ShowMsg(objDevicetype.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtDeviceid.Text, txtDevicename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnStatus.SelectedValue, rbtnRollback.SelectedValue));
                            objDevicetype.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                            clearAll();
                        }

                        else if (ViewState["DelFlag"].ToString() == "Approved")
                        {
                            ShowMsg(objDevicetype.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtDeviceid.Text, txtDevicename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "DA", rbtnStatus.SelectedValue, rbtnRollback.SelectedValue));
                            objDevicetype.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                            clearAll();
                        }
                        else
                        {
                            ShowMsg(objDevicetype.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtDeviceid.Text, txtDevicename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnStatus.SelectedValue, rbtnRollback.SelectedValue));
                            objDevicetype.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                            clearAll();
                        }
                       
                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg(objDevicetype.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtDeviceid.Text, txtDevicename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnStatus.SelectedValue, rbtnRollback.SelectedValue));
                    objDevicetype.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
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
                    ShowMsg(objDevicetype.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtDeviceid.Text, txtDevicename.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "P", rbtnStatus.SelectedValue, rbtnRollback.SelectedValue));
                    objDevicetype.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    ddlReason.Enabled = false;
                    txtRemarks.Enabled = false;
                    txtRemarks.Visible = false;
                    lblRemark.Visible = false;
                    clearAll();
                }
                objDevicetype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Device Type  Deleted");
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objDevicetype.Write("DevicetypeConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Config_Devicetype.aspx", false);
        }


        protected void grvDevicetypeDetails_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                if (grvDevicetypedetails.Rows.Count > 0)
                {
                    objDevicetype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Device Type Binding");
                    lblMsg.Text = string.Empty;
                    ViewState["Save_Flag"] = "Update";
                    ddlFinName.ClearSelection();
                    ddlFinName.Items.FindByText(grvDevicetypedetails.Rows[grvDevicetypedetails.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                    txtDeviceid.Text = grvDevicetypedetails.Rows[grvDevicetypedetails.SelectedIndex].Cells[1].Text.Trim();
                    txtDevicename.Text = grvDevicetypedetails.Rows[grvDevicetypedetails.SelectedIndex].Cells[2].Text.Trim();

                    ViewState["KeyValue"] = grvDevicetypedetails.Rows[grvDevicetypedetails.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                    ViewState["DelFlag"] = grvDevicetypedetails.Rows[grvDevicetypedetails.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                    ViewState["DelStFlag"] = grvDevicetypedetails.Rows[grvDevicetypedetails.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                    rbtnStatus.SelectedValue = grvDevicetypedetails.Rows[grvDevicetypedetails.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "");
                    rbtnRollback.SelectedValue = grvDevicetypedetails.Rows[grvDevicetypedetails.SelectedIndex].Cells[7].Text.Replace("&nbsp;", "");
                    objDevicetype.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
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
                    objDevicetype.Write("DevicetypeConfig:- On grvDevicetypeDetails_SelectedIndexChanged Showed the Devicetype Details in the corresponding Controls,'" + ddlFinName.SelectedItem.Text + "','" + txtDeviceid.Text.Trim() + "','" + txtDevicename.Text.Trim() + "'", Session["LogFileName"].ToString());
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objDevicetype.Write("DevicetypeConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void grvDevicetypeDetails_RowDataBound(object sender, GridViewRowEventArgs e)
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
            objDevicetype.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            ddlFinName.Focus();
            grvDevicetypedetails.Enabled = true;
            grvDevicetypedetails.SelectedIndex = -1;
            ddlFinName.SelectedValue = "0";
            txtDeviceid.Text = "";
            txtDevicename.Text = "";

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
                txtDeviceid.Enabled = false;
                txtDevicename.Enabled = false;
                rbtnStatus.Enabled = false;
                rbtnRollback.Enabled = false;


            }
            else if (Session["Mode"].ToString() == "M")
            {
                btnNew.Visible = true;
                btnNew.Enabled = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;
                ddlFinName.Enabled = false;
                txtDeviceid.Enabled = false;
                txtDevicename.Enabled = false;
                rbtnStatus.Enabled = false;
                rbtnRollback.Enabled = false;
            }
            else
            {
                ddlFinName.Enabled = false;
                txtDeviceid.Enabled = false;
                txtDevicename.Enabled = false;
                btnSave.Visible = false;
                btnNew.Visible = true;
                btnDelete.Visible = false;
                btnEdit.Visible = false;
                rbtnStatus.Enabled = false;
                rbtnRollback.Enabled = false;
            }
        }
        void unlockTextBoxes()
        {
            //txtCounterid.Enabled = true;
            txtDevicename.Enabled = true;
            rbtnStatus.Enabled = true;
            rbtnRollback.Enabled = true;
            if (Session["PFinId"].ToString() == "")
                ddlFinName.Enabled = true;
            else
                ddlFinName.Enabled = false;
        }
        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlFinName.SelectedValue != "0")
            {
                grvDevicetypedetails.Enabled = true;
                grvDevicetypedetails.SelectedIndex = -1;
                //objBin.BindEntityForBin(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
            }
            grvDevicetypedetails.Visible = true;
            objDevicetype.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);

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

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            objDevicetype.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Device Type Editing");
            unlockTextBoxes();
            objDevicetype.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            grvDevicetypedetails.Enabled = false;
            btnNew.Visible = false;
            btnDelete.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnCancel.Visible = true;
            ddlFinName.Enabled = true;
            ViewState["Save_Flag"] = string.Empty;
            ViewState["Save_Flag"] = "Update";

        }
    }
}