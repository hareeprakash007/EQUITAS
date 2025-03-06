using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Drawing;

namespace StarRECON
{
    public partial class Config_Encrypt : System.Web.UI.Page
    {
        private string ScreenName = "Encrypt Configuration Page";
        BL_Config_Encrypt objEncrypt = new BL_Config_Encrypt();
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
                    objEncrypt.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Encrypt Page Loaded");
                    objEncrypt.BindFinancialWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, false);
                    objEncrypt.gridPopulate(grvEncryptDetails, Session["FinId"].ToString());
                    objEncrypt.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);
                    objEncrypt.Write("EncrypttypeConfig:- Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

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
                    objEncrypt.Write("EncrypttypeConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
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
            grvEncryptDetails.Enabled = false;
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnDelete.Visible = false;
            lblMsg.Text = string.Empty;


            ViewState["Save_Flag"] = "Insert";
            objEncrypt.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Encrypttype Adding New");
            txtEncryptid.Text = objEncrypt.GetSno(Session["FinId"].ToString());
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            objEncrypt.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Encrypttype  Editing");
            unlockTextBoxes();
            objEncrypt.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            grvEncryptDetails.Enabled = false;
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
                objEncrypt.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Encrypt Typeid  Saving");
                if (Session["Mode"].ToString() == "M")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objEncrypt.CheckEncrypt(ddlFinName.SelectedValue, txtEncryptename.Text, "BC")) && (!objEncrypt.CheckEncrypt(ddlFinName.SelectedValue, txtEncryptename.Text, "BN")))
                        {
                            ShowMsg(objEncrypt.ManipulateEncryptConfiguration(ddlFinName.SelectedValue, txtEncryptid.Text, txtEncryptename.Text,txtEncryptedesc.Text,txtEncryptekey.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A",rbtnStatus.SelectedValue));
                            objEncrypt.gridPopulate(grvEncryptDetails, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Encrypt Type Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objEncrypt.ManipulateEncryptConfiguration(ddlFinName.SelectedValue, txtEncryptid.Text, txtEncryptename.Text, txtEncryptedesc.Text, txtEncryptekey.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A", rbtnStatus.SelectedValue));
                        objEncrypt.gridPopulate(grvEncryptDetails, ddlFinName.SelectedValue);
                    }
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objEncrypt.CheckEncrypt(ddlFinName.SelectedValue, txtEncryptename.Text, "BC")) && (!objEncrypt.CheckEncrypt(ddlFinName.SelectedValue, txtEncryptename.Text, "BN")))
                        {
                            ShowMsg(objEncrypt.ManipulateEncryptConfiguration(ddlFinName.SelectedValue, txtEncryptid.Text, txtEncryptename.Text, txtEncryptedesc.Text, txtEncryptekey.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A", rbtnStatus.SelectedValue));
                            objEncrypt.gridPopulate(grvEncryptDetails, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Encrypt Type Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objEncrypt.ManipulateEncryptConfiguration(ddlFinName.SelectedValue, txtEncryptid.Text, txtEncryptename.Text, txtEncryptedesc.Text, txtEncryptekey.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A", rbtnStatus.SelectedValue));
                        objEncrypt.gridPopulate(grvEncryptDetails, ddlFinName.SelectedValue);
                    }
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    if (ViewState["DelFlag"].ToString() == "Approved")
                    {


                        ShowMsg(objEncrypt.ManipulateEncryptConfiguration(ddlFinName.SelectedValue, txtEncryptid.Text, txtEncryptename.Text, txtEncryptedesc.Text, txtEncryptekey.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Delete", "A", rbtnStatus.SelectedValue));
                        objEncrypt.gridPopulate(grvEncryptDetails, ddlFinName.SelectedValue);

                    }
                    else if (ViewState["DelStFlag"].ToString() == "Pending" && ViewState["DelFlag"].ToString() == "Rejected")
                    {
                        ShowMsg(objEncrypt.ManipulateEncryptConfiguration(ddlFinName.SelectedValue, txtEncryptid.Text, txtEncryptename.Text, txtEncryptedesc.Text, txtEncryptekey.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "A", rbtnStatus.SelectedValue));
                        objEncrypt.gridPopulate(grvEncryptDetails, ddlFinName.SelectedValue);
                        clearAll();
                    }
                    else
                    {
                        ShowMsg(objEncrypt.ManipulateEncryptConfiguration(ddlFinName.SelectedValue, txtEncryptid.Text, txtEncryptename.Text, txtEncryptedesc.Text, txtEncryptekey.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty, rbtnStatus.SelectedValue));
                        objEncrypt.gridPopulate(grvEncryptDetails, ddlFinName.SelectedValue);
                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else
                {
                    ShowMsg(objEncrypt.ManipulateEncryptConfiguration(ddlFinName.SelectedValue, txtEncryptid.Text, txtEncryptename.Text, txtEncryptedesc.Text, txtEncryptekey.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty, rbtnStatus.SelectedValue));
                    objEncrypt.gridPopulate(grvEncryptDetails, ddlFinName.SelectedValue);


                }
                clearAll();
                objEncrypt.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Encrypt Type Saved Successfully");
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
                objEncrypt.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Encrypt Type Details trying to Delete");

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
                            ShowMsg(objEncrypt.ManipulateEncryptConfiguration(ddlFinName.SelectedValue, txtEncryptid.Text, txtEncryptename.Text, txtEncryptedesc.Text, txtEncryptekey.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnStatus.SelectedValue));
                            objEncrypt.gridPopulate(grvEncryptDetails, ddlFinName.SelectedValue);
                            clearAll();
                        }
                        else if (ViewState["DelFlag"].ToString() == "Approved")
                        {
                            ShowMsg(objEncrypt.ManipulateEncryptConfiguration(ddlFinName.SelectedValue, txtEncryptid.Text, txtEncryptename.Text, txtEncryptedesc.Text, txtEncryptekey.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "DA", rbtnStatus.SelectedValue));
                            objEncrypt.gridPopulate(grvEncryptDetails, ddlFinName.SelectedValue);
                            clearAll();
                        }
                        else
                        {
                            ShowMsg(objEncrypt.ManipulateEncryptConfiguration(ddlFinName.SelectedValue, txtEncryptid.Text, txtEncryptename.Text, txtEncryptedesc.Text, txtEncryptekey.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnStatus.SelectedValue));
                            objEncrypt.gridPopulate(grvEncryptDetails, ddlFinName.SelectedValue);
                            clearAll();
                        }
                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg(objEncrypt.ManipulateEncryptConfiguration(ddlFinName.SelectedValue, txtEncryptid.Text, txtEncryptename.Text, txtEncryptedesc.Text, txtEncryptekey.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnStatus.SelectedValue));
                    objEncrypt.gridPopulate(grvEncryptDetails, ddlFinName.SelectedValue);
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
                    ShowMsg(objEncrypt.ManipulateEncryptConfiguration(ddlFinName.SelectedValue, txtEncryptid.Text, txtEncryptename.Text, txtEncryptedesc.Text, txtEncryptekey.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "P", rbtnStatus.SelectedValue));
                    objEncrypt.gridPopulate(grvEncryptDetails, ddlFinName.SelectedValue);
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    ddlReason.Enabled = false;
                    txtRemarks.Enabled = false;
                    txtRemarks.Visible = false;
                    lblRemark.Visible = false;
                    clearAll();
                }
                objEncrypt.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Encrypt Type Deleted");
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objEncrypt.Write("EncrypttypeConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Config_Encrypt.aspx", false);
        }

        protected void grvEncryptDetails_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                objEncrypt.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Encrypt Type Binding");
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";
                ddlFinName.ClearSelection();
                ddlFinName.Items.FindByText(grvEncryptDetails.Rows[grvEncryptDetails.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                txtEncryptid.Text = grvEncryptDetails.Rows[grvEncryptDetails.SelectedIndex].Cells[1].Text.Trim();
                txtEncryptename.Text = grvEncryptDetails.Rows[grvEncryptDetails.SelectedIndex].Cells[2].Text.Trim();
                txtEncryptedesc.Text = grvEncryptDetails.Rows[grvEncryptDetails.SelectedIndex].Cells[3].Text.Trim();
                txtEncryptekey.Text = grvEncryptDetails.Rows[grvEncryptDetails.SelectedIndex].Cells[4].Text.Trim();
                ViewState["KeyValue"] = grvEncryptDetails.Rows[grvEncryptDetails.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                ViewState["DelFlag"] = grvEncryptDetails.Rows[grvEncryptDetails.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "");
                ViewState["DelStFlag"] = grvEncryptDetails.Rows[grvEncryptDetails.SelectedIndex].Cells[7].Text.Replace("&nbsp;", "");
                rbtnStatus.SelectedValue = grvEncryptDetails.Rows[grvEncryptDetails.SelectedIndex].Cells[8].Text.Replace("&nbsp;", "");
                objEncrypt.gridPopulate(grvEncryptDetails, ddlFinName.SelectedValue);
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

                objEncrypt.Write("EncrypttypeConfig:- On grvEncryptDetails_SelectedIndexChanged Showed the Encrypttype Details in the corresponding Controls,'" + ddlFinName.SelectedItem.Text + "','" + txtEncryptid.Text.Trim() + "','" + txtEncryptename.Text.Trim() + "','" + txtEncryptedesc.Text.Trim() + "','" + txtEncryptekey.Text.Trim() + "'", Session["LogFileName"].ToString());
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objEncrypt.Write("EncrypttypeConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        protected void grvEncryptDetails_RowDataBound(object sender, GridViewRowEventArgs e)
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
            objEncrypt.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            ddlFinName.Focus();
            grvEncryptDetails.Enabled = true;
            grvEncryptDetails.SelectedIndex = -1;
            ddlFinName.SelectedValue = "0";
            txtEncryptid.Text = "";
            txtEncryptename.Text = "";
            txtEncryptedesc.Text = "";
            txtEncryptekey.Text = "";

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
                txtEncryptid.Enabled = false;
                txtEncryptename.Enabled = false;
                txtEncryptedesc.Enabled = false;
                txtEncryptekey.Enabled = false;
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
                txtEncryptid.Enabled = false;
                txtEncryptename.Enabled = false;
                txtEncryptedesc.Enabled = false;
                txtEncryptekey.Enabled = false;
                rbtnStatus.Enabled = false;
            }
            else
            {
                ddlFinName.Enabled = false;
                txtEncryptid.Enabled = false;
                txtEncryptename.Enabled = false;
                txtEncryptedesc.Enabled = false;
                txtEncryptekey.Enabled = false;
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
            txtEncryptename.Enabled = true;
            txtEncryptedesc.Enabled = true;
            txtEncryptekey.Enabled = true;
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
                grvEncryptDetails.Enabled = true;
                grvEncryptDetails.SelectedIndex = -1;
                //objBin.BindEntityForBin(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
            }
            grvEncryptDetails.Visible = true;
            objEncrypt.gridPopulate(grvEncryptDetails, ddlFinName.SelectedValue);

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