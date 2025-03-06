using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Drawing;

namespace StarRECON
{
    public partial class Config_SQLFunction : System.Web.UI.Page
    {
        private string ScreenName = "SQL Functions Configuration Page";
        BL_Config_sqlfunction objSqlfunction = new BL_Config_sqlfunction();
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
                    objSqlfunction.gridPopulate(grvSqlFunctionDetails);
                    objSqlfunction.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);
                    objSqlfunction.Write("SqlfunctionConfig:- Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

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
                    objSqlfunction.Write("SqlfunctionConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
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

            txtId.Focus();
            grvSqlFunctionDetails.Enabled = false;
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnDelete.Visible = false;
            lblMsg.Text = string.Empty;

            ViewState["Save_Flag"] = "Insert";
            //objSqlfunction.AuditTrail(Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Sqlfunction Adding New");
            txtId.Text = objSqlfunction.GetSno();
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
            objSqlfunction.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            grvSqlFunctionDetails.Enabled = false;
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
                        if ((!objSqlfunction.CheckSqlfunction(txtName.Text, "BC")) && (!objSqlfunction.CheckSqlfunction(txtName.Text, "BN")))
                        {
                            ShowMsg(objSqlfunction.ManipulateSqlfunctionConfiguration(txtId.Text,txtName.Text,txtParamCnt.Text,txtDescription.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A",rbtnStatus.SelectedValue));
                            objSqlfunction.gridPopulate(grvSqlFunctionDetails);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "SqlFunction Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objSqlfunction.ManipulateSqlfunctionConfiguration(txtId.Text, txtName.Text, txtParamCnt.Text, txtDescription.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A", rbtnStatus.SelectedValue));
                        objSqlfunction.gridPopulate(grvSqlFunctionDetails);
                    }
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objSqlfunction.CheckSqlfunction(txtName.Text, "BC")) && (!objSqlfunction.CheckSqlfunction(txtName.Text, "BN")))
                        {
                            ShowMsg(objSqlfunction.ManipulateSqlfunctionConfiguration(txtId.Text, txtName.Text, txtParamCnt.Text, txtDescription.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A", rbtnStatus.SelectedValue));
                            objSqlfunction.gridPopulate(grvSqlFunctionDetails);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "SqlFunction Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objSqlfunction.ManipulateSqlfunctionConfiguration(txtId.Text, txtName.Text, txtParamCnt.Text, txtDescription.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A", rbtnStatus.SelectedValue));
                        objSqlfunction.gridPopulate(grvSqlFunctionDetails);
                    }
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    if (ViewState["DelFlag"].ToString() == "Approved")
                    {


                        ShowMsg(objSqlfunction.ManipulateSqlfunctionConfiguration(txtId.Text, txtName.Text, txtParamCnt.Text, txtDescription.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Delete", "A", rbtnStatus.SelectedValue));
                        objSqlfunction.gridPopulate(grvSqlFunctionDetails);

                    }
                    else if (ViewState["DelStFlag"].ToString() == "Pending" && ViewState["DelFlag"].ToString() == "Rejected")
                    {
                        ShowMsg(objSqlfunction.ManipulateSqlfunctionConfiguration(txtId.Text, txtName.Text, txtParamCnt.Text, txtDescription.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "A", rbtnStatus.SelectedValue));
                        objSqlfunction.gridPopulate(grvSqlFunctionDetails);
                        clearAll();
                    }
                    else
                    {
                        ShowMsg(objSqlfunction.ManipulateSqlfunctionConfiguration(txtId.Text, txtName.Text, txtParamCnt.Text, txtDescription.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty, rbtnStatus.SelectedValue));
                        objSqlfunction.gridPopulate(grvSqlFunctionDetails);
                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else
                {
                    ShowMsg(objSqlfunction.ManipulateSqlfunctionConfiguration(txtId.Text, txtName.Text, txtParamCnt.Text, txtDescription.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty, rbtnStatus.SelectedValue));
                    objSqlfunction.gridPopulate(grvSqlFunctionDetails);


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
                            ShowMsg(objSqlfunction.ManipulateSqlfunctionConfiguration(txtId.Text, txtName.Text, txtParamCnt.Text, txtDescription.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnStatus.SelectedValue));
                            objSqlfunction.gridPopulate(grvSqlFunctionDetails);
                            clearAll();
                        }

                        else if (ViewState["DelFlag"].ToString() == "Approved")
                        {
                            ShowMsg(objSqlfunction.ManipulateSqlfunctionConfiguration(txtId.Text, txtName.Text, txtParamCnt.Text, txtDescription.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "DA", rbtnStatus.SelectedValue));
                            objSqlfunction.gridPopulate(grvSqlFunctionDetails);
                            clearAll();
                        }
                        else
                        {
                            ShowMsg(objSqlfunction.ManipulateSqlfunctionConfiguration(txtId.Text, txtName.Text, txtParamCnt.Text, txtDescription.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnStatus.SelectedValue));
                            objSqlfunction.gridPopulate(grvSqlFunctionDetails);
                            clearAll();
                        }
                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg(objSqlfunction.ManipulateSqlfunctionConfiguration(txtId.Text, txtName.Text, txtParamCnt.Text, txtDescription.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnStatus.SelectedValue));
                    objSqlfunction.gridPopulate(grvSqlFunctionDetails);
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
                    ShowMsg(objSqlfunction.ManipulateSqlfunctionConfiguration(txtId.Text, txtName.Text, txtParamCnt.Text, txtDescription.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "P", rbtnStatus.SelectedValue));
                    objSqlfunction.gridPopulate(grvSqlFunctionDetails);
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
                    objSqlfunction.Write("SqlfunctionConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Config_SQLFunction.aspx", false);
        }
        protected void grvSqlFunctionDetails_SelectedIndexChanged(object sender, EventArgs e)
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
                txtId.Text = grvSqlFunctionDetails.Rows[grvSqlFunctionDetails.SelectedIndex].Cells[0].Text.Trim();
                txtName.Text = grvSqlFunctionDetails.Rows[grvSqlFunctionDetails.SelectedIndex].Cells[1].Text.Trim();
                txtParamCnt.Text = grvSqlFunctionDetails.Rows[grvSqlFunctionDetails.SelectedIndex].Cells[2].Text.Trim();
                txtDescription.Text = grvSqlFunctionDetails.Rows[grvSqlFunctionDetails.SelectedIndex].Cells[3].Text.Trim();

                ViewState["KeyValue"] = grvSqlFunctionDetails.Rows[grvSqlFunctionDetails.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                ViewState["DelFlag"] = grvSqlFunctionDetails.Rows[grvSqlFunctionDetails.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                ViewState["DelStFlag"] = grvSqlFunctionDetails.Rows[grvSqlFunctionDetails.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "");
                rbtnStatus.SelectedValue = grvSqlFunctionDetails.Rows[grvSqlFunctionDetails.SelectedIndex].Cells[7].Text.Replace("&nbsp;", "");
                objSqlfunction.gridPopulate(grvSqlFunctionDetails);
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

                objSqlfunction.Write("SqlfunctionConfig:- On grvSqlFunctionDetails_SelectedIndexChanged Showed the Sqlfunction Details in the corresponding Controls,'" + txtId.Text.Trim() + "','" + txtName.Text.Trim() + "','" + txtParamCnt.Text.Trim() + "','" + txtDescription.Text.Trim() + "'", Session["LogFileName"].ToString());
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objSqlfunction.Write("SqlfunctionConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void grvSqlFunctionDetails_RowDataBound(object sender, GridViewRowEventArgs e)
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
            objSqlfunction.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            //ddlFinName.Focus();
            grvSqlFunctionDetails.Enabled = true;
            grvSqlFunctionDetails.SelectedIndex = -1;
            //ddlFinName.SelectedValue = "0";
            txtId.Text = "";
            txtName.Text = "";
            txtParamCnt.Text = "";
            txtDescription.Text = "";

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
                txtId.Enabled = false;
                txtName.Enabled = false;
                txtParamCnt.Enabled = false;
                txtDescription.Enabled = false;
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
                txtId.Enabled = false;
                txtName.Enabled = false;
                txtParamCnt.Enabled = false;
                txtDescription.Enabled = false;
                rbtnStatus.Enabled = false;
            }
            else
            {
                //ddlFinName.Enabled = false;

                txtId.Enabled = false;
                txtName.Enabled = false;
                txtParamCnt.Enabled = false;
                txtDescription.Enabled = false;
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
            txtName.Enabled = true;
            txtParamCnt.Enabled = true;
            txtDescription.Enabled = true;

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
    
