using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Drawing;

namespace StarRECON
{
    public partial class Config_Outsource : System.Web.UI.Page
    {
        private string ScreenName = "Outsource Configuration Page";
        BL_Config_Outsource objOutsource = new BL_Config_Outsource();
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
                    objOutsource.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Outsource Page Loaded");
                    objOutsource.BindFinancialWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, false);
                    objOutsource.gridPopulate(grvOutsourceDetails, Session["FinId"].ToString());
                    objOutsource.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);
                    objOutsource.Write("OutsourceConfig:- Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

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
                    objOutsource.Write("OutsourceConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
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
            txtOutsourceid.Focus();
            grvOutsourceDetails.Enabled = false;
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnDelete.Visible = false;
            lblMsg.Text = string.Empty;

            ViewState["Save_Flag"] = "Insert";
            objOutsource.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Outsource Adding New");
            txtOutsourceid.Text = objOutsource.GetSno(Session["FinId"].ToString());
        }



        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                objOutsource.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Device Type Saving");
                if (Session["Mode"].ToString() == "M")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objOutsource.CheckOutsource(ddlFinName.SelectedValue, txtOutsourcename.Text, "BC")) && (!objOutsource.CheckOutsource(ddlFinName.SelectedValue, txtOutsourcename.Text, "BN")))
                        {
                            ShowMsg(objOutsource.ManipulateOutsourceConfiguration(ddlFinName.SelectedValue, txtOutsourceid.Text, txtOutsourcename.Text, txtAccountnumber.Text, txtRepaccountnumber.Text, txtFilenameprefix.Text,string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A",rbtnStatus.SelectedValue));
                            objOutsource.gridPopulate(grvOutsourceDetails, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Outsource Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objOutsource.ManipulateOutsourceConfiguration(ddlFinName.SelectedValue, txtOutsourceid.Text, txtOutsourcename.Text, txtAccountnumber.Text, txtRepaccountnumber.Text, txtFilenameprefix.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A", rbtnStatus.SelectedValue));
                        objOutsource.gridPopulate(grvOutsourceDetails, ddlFinName.SelectedValue);
                    }
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objOutsource.CheckOutsource(ddlFinName.SelectedValue, txtOutsourcename.Text, "BC")) && (!objOutsource.CheckOutsource(ddlFinName.SelectedValue, txtOutsourcename.Text, "BN")))
                        {
                            ShowMsg(objOutsource.ManipulateOutsourceConfiguration(ddlFinName.SelectedValue, txtOutsourceid.Text, txtOutsourcename.Text, txtAccountnumber.Text, txtRepaccountnumber.Text, txtFilenameprefix.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A", rbtnStatus.SelectedValue));
                            objOutsource.gridPopulate(grvOutsourceDetails, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Outsource Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objOutsource.ManipulateOutsourceConfiguration(ddlFinName.SelectedValue, txtOutsourceid.Text, txtOutsourcename.Text, txtAccountnumber.Text, txtRepaccountnumber.Text, txtFilenameprefix.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A", rbtnStatus.SelectedValue));
                        objOutsource.gridPopulate(grvOutsourceDetails, ddlFinName.SelectedValue);
                    }
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    if (ViewState["DelFlag"].ToString() == "Approved")
                    {


                        ShowMsg(objOutsource.ManipulateOutsourceConfiguration(ddlFinName.SelectedValue, txtOutsourceid.Text, txtOutsourcename.Text, txtAccountnumber.Text, txtRepaccountnumber.Text, txtFilenameprefix.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Delete", "A", rbtnStatus.SelectedValue));
                        objOutsource.gridPopulate(grvOutsourceDetails, ddlFinName.SelectedValue);

                    }
                    else if (ViewState["DelStFlag"].ToString() == "Pending" && ViewState["DelFlag"].ToString() == "Rejected")
                    {
                        ShowMsg(objOutsource.ManipulateOutsourceConfiguration(ddlFinName.SelectedValue, txtOutsourceid.Text, txtOutsourcename.Text, txtAccountnumber.Text, txtRepaccountnumber.Text, txtFilenameprefix.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "A", rbtnStatus.SelectedValue));
                        objOutsource.gridPopulate(grvOutsourceDetails, ddlFinName.SelectedValue);
                        clearAll();
                    }
                    else
                    {
                        ShowMsg(objOutsource.ManipulateOutsourceConfiguration(ddlFinName.SelectedValue, txtOutsourceid.Text, txtOutsourcename.Text, txtAccountnumber.Text, txtRepaccountnumber.Text, txtFilenameprefix.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty, rbtnStatus.SelectedValue));
                        objOutsource.gridPopulate(grvOutsourceDetails, ddlFinName.SelectedValue);
                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else
                {
                    ShowMsg(objOutsource.ManipulateOutsourceConfiguration(ddlFinName.SelectedValue, txtOutsourceid.Text, txtOutsourcename.Text, txtAccountnumber.Text, txtRepaccountnumber.Text, txtFilenameprefix.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty, rbtnStatus.SelectedValue));
                    objOutsource.gridPopulate(grvOutsourceDetails, ddlFinName.SelectedValue);


                }
                clearAll();
                objOutsource.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Outsource Details Saved Successfully");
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
                objOutsource.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Outsource  Details trying to Delete");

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
                            ShowMsg(objOutsource.ManipulateOutsourceConfiguration(ddlFinName.SelectedValue, txtOutsourceid.Text, txtOutsourcename.Text, txtAccountnumber.Text, txtRepaccountnumber.Text, txtFilenameprefix.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnStatus.SelectedValue));
                            objOutsource.gridPopulate(grvOutsourceDetails, ddlFinName.SelectedValue);
                            clearAll();
                        }

                        else if (ViewState["DelFlag"].ToString() == "Approved")
                        {
                            ShowMsg(objOutsource.ManipulateOutsourceConfiguration(ddlFinName.SelectedValue, txtOutsourceid.Text, txtOutsourcename.Text, txtAccountnumber.Text, txtRepaccountnumber.Text, txtFilenameprefix.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "DA", rbtnStatus.SelectedValue));
                            objOutsource.gridPopulate(grvOutsourceDetails, ddlFinName.SelectedValue);
                            clearAll();
                        }
                        else
                        {
                            ShowMsg(objOutsource.ManipulateOutsourceConfiguration(ddlFinName.SelectedValue, txtOutsourceid.Text, txtOutsourcename.Text, txtAccountnumber.Text, txtRepaccountnumber.Text, txtFilenameprefix.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnStatus.SelectedValue));
                            objOutsource.gridPopulate(grvOutsourceDetails, ddlFinName.SelectedValue);
                            clearAll();
                        }
                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg(objOutsource.ManipulateOutsourceConfiguration(ddlFinName.SelectedValue, txtOutsourceid.Text, txtOutsourcename.Text, txtAccountnumber.Text, txtRepaccountnumber.Text, txtFilenameprefix.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnStatus.SelectedValue));
                    objOutsource.gridPopulate(grvOutsourceDetails, ddlFinName.SelectedValue);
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
                    ShowMsg(objOutsource.ManipulateOutsourceConfiguration(ddlFinName.SelectedValue, txtOutsourceid.Text, txtOutsourcename.Text, txtAccountnumber.Text, txtRepaccountnumber.Text, txtFilenameprefix.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "P", rbtnStatus.SelectedValue));
                    objOutsource.gridPopulate(grvOutsourceDetails, ddlFinName.SelectedValue);
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    ddlReason.Enabled = false;
                    txtRemarks.Enabled = false;
                    txtRemarks.Visible = false;
                    lblRemark.Visible = false;
                    clearAll();
                }
                objOutsource.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Outsource details  Deleted");
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objOutsource.Write("OutsourceConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Config_Outsource.aspx", false);
        }


        protected void grvOutsourceDetails_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                objOutsource.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Outsource details Binding");
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";
                ddlFinName.ClearSelection();
                ddlFinName.Items.FindByText(grvOutsourceDetails.Rows[grvOutsourceDetails.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                txtOutsourceid.Text = grvOutsourceDetails.Rows[grvOutsourceDetails.SelectedIndex].Cells[1].Text.Trim();
                txtOutsourcename.Text = grvOutsourceDetails.Rows[grvOutsourceDetails.SelectedIndex].Cells[2].Text.Trim();
                txtAccountnumber.Text = grvOutsourceDetails.Rows[grvOutsourceDetails.SelectedIndex].Cells[3].Text.Trim();
                txtRepaccountnumber.Text = grvOutsourceDetails.Rows[grvOutsourceDetails.SelectedIndex].Cells[4].Text.Trim();
                txtFilenameprefix.Text = grvOutsourceDetails.Rows[grvOutsourceDetails.SelectedIndex].Cells[5].Text.Trim();

                ViewState["KeyValue"] = grvOutsourceDetails.Rows[grvOutsourceDetails.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "");
                ViewState["DelFlag"] = grvOutsourceDetails.Rows[grvOutsourceDetails.SelectedIndex].Cells[7].Text.Replace("&nbsp;", "");
                ViewState["DelStFlag"] = grvOutsourceDetails.Rows[grvOutsourceDetails.SelectedIndex].Cells[8].Text.Replace("&nbsp;", "");
                rbtnStatus.SelectedValue = grvOutsourceDetails.Rows[grvOutsourceDetails.SelectedIndex].Cells[9].Text.Replace("&nbsp;", "");
                objOutsource.gridPopulate(grvOutsourceDetails, ddlFinName.SelectedValue);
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

                objOutsource.Write("OutsourceConfig:- On grvOutsourceDetails_SelectedIndexChanged Showed the Outsource Details in the corresponding Controls,'" + ddlFinName.SelectedItem.Text + "','" + txtOutsourceid.Text.Trim() + "','" + txtOutsourcename.Text.Trim() + "','" + txtAccountnumber.Text.Trim() + "','" + txtRepaccountnumber.Text.Trim() + "','" + txtFilenameprefix.Text.Trim() + "'", Session["LogFileName"].ToString());
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objOutsource.Write("OutsourceConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void grvOutsourceDetails_RowDataBound(object sender, GridViewRowEventArgs e)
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
            objOutsource.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            ddlFinName.Focus();
            grvOutsourceDetails.Enabled = true;
            grvOutsourceDetails.SelectedIndex = -1;
            ddlFinName.SelectedValue = "0";
            txtOutsourceid.Text = "";
            txtOutsourcename.Text = "";
            txtAccountnumber.Text = "";
            txtRepaccountnumber.Text = "";
            txtFilenameprefix.Text = "";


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
                txtOutsourceid.Enabled = false;
                txtOutsourcename.Enabled = false;
                txtAccountnumber.Enabled = false;
                txtRepaccountnumber.Enabled = false;
                txtFilenameprefix.Enabled = false;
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
                txtOutsourceid.Enabled = false;
                txtOutsourcename.Enabled = false;
                txtAccountnumber.Enabled = false;
                txtRepaccountnumber.Enabled = false;
                txtFilenameprefix.Enabled = false;
                rbtnStatus.Enabled = false;
            }
            else
            {
                ddlFinName.Enabled = false;

                txtOutsourceid.Enabled = false;
                txtOutsourcename.Enabled = false;
                txtAccountnumber.Enabled = false;
                txtRepaccountnumber.Enabled = false;
                txtFilenameprefix.Enabled = false;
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
            txtOutsourcename.Enabled = true;
            txtAccountnumber.Enabled = true;
            txtRepaccountnumber.Enabled = true;
            txtFilenameprefix.Enabled = true;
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
                grvOutsourceDetails.Enabled = true;
                grvOutsourceDetails.SelectedIndex = -1;
                //objBin.BindEntityForBin(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
            }
            grvOutsourceDetails.Visible = true;
            objOutsource.gridPopulate(grvOutsourceDetails, ddlFinName.SelectedValue);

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
            objOutsource.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Outsource Details Editing");
            unlockTextBoxes();
            objOutsource.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            grvOutsourceDetails.Enabled = false;
            btnNew.Visible = false;
            btnDelete.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnCancel.Visible = true;
            ddlFinName.Enabled = true;
            ViewState["Save_Flag"] = string.Empty;
            ViewState["Save_Flag"] = "Update";
        }

        protected void txtOutsourcename_TextChanged(object sender, EventArgs e)
        {
            if (txtOutsourcename.Text.Length >= 3)
            {
                txtFilenameprefix.Text = txtOutsourcename.Text.Substring(0, 3);
            }
            else
            {
                lblMsg.Visible = true;
                lblMsg.Text = "OutsourceName details not valid";
                lblMsg.ForeColor = Color.Red;
            }
         }
    }
}