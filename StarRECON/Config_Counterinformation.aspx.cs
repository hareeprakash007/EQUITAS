using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Drawing;

namespace StarRECON
{
    public partial class Config_Counterinformation : System.Web.UI.Page
    {

        private string ScreenName = "Counter Information Configuration Page";
        BL_Config_Counterinformation objCounterinformation = new BL_Config_Counterinformation();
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
                    objCounterinformation.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Counterinformation Page Loaded");
                    objCounterinformation.BindFinancialWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, false);
                    objCounterinformation.gridPopulate(grvCounterinfo, Session["FinId"].ToString());
                    objCounterinformation.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);
                    objCounterinformation.Write("CounterinformationConfig:- Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

                    if (Session["Mode"].ToString() == "D")
                    {
                        //lblReason.Visible = true;
                        //ddlReason.Visible = true;
                        //ddlReason.Enabled = true;
                        //txtRemarks.Enabled = true;
                        //txtRemarks.Visible = true;
                        //lblRemark.Visible = true;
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
                    objCounterinformation.Write("CounterinformationConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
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
            grvCounterinfo.Enabled = false;
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnDelete.Visible = false;
            lblMsg.Text = string.Empty;
            ViewState["Save_Flag"] = "Insert";
            objCounterinformation.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Counterinformation Adding New");
            txtCounterid.Text = objCounterinformation.GetSno(Session["FinId"].ToString());
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            objCounterinformation.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Counter Information Editing");
            unlockTextBoxes();
            objCounterinformation.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            grvCounterinfo.Enabled = false;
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
                objCounterinformation.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Counter Information Saving");
                if (Session["Mode"].ToString() == "M")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objCounterinformation.CheckCounterinformation(ddlFinName.SelectedValue, txtDenoamount.Text, "BC")) && (!objCounterinformation.CheckCounterinformation(ddlFinName.SelectedValue, txtDenoamount.Text, "BN")))
                        {
                            ShowMsg(objCounterinformation.ManipulateCounterConfiguration(ddlFinName.SelectedValue, txtCounterid.Text, txtDenoamount.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A",rbtnStatus.SelectedValue));
                            objCounterinformation.gridPopulate(grvCounterinfo, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Counter Information already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objCounterinformation.ManipulateCounterConfiguration(ddlFinName.SelectedValue, txtCounterid.Text, txtDenoamount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A",rbtnStatus.SelectedValue));
                        objCounterinformation.gridPopulate(grvCounterinfo, ddlFinName.SelectedValue);                   
                    }
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if ((!objCounterinformation.CheckCounterinformation(ddlFinName.SelectedValue, txtDenoamount.Text, "BC")) && (!objCounterinformation.CheckCounterinformation(ddlFinName.SelectedValue, txtDenoamount.Text, "BN")))
                        {
                            ShowMsg(objCounterinformation.ManipulateCounterConfiguration(ddlFinName.SelectedValue, txtCounterid.Text, txtDenoamount.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", "A",rbtnStatus.SelectedValue));
                            objCounterinformation.gridPopulate(grvCounterinfo, ddlFinName.SelectedValue);
                        
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Counter Information Details already exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }
                    else
                    {
                        ShowMsg(objCounterinformation.ManipulateCounterConfiguration(ddlFinName.SelectedValue, txtCounterid.Text, txtDenoamount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", "A",rbtnStatus.SelectedValue));
                        objCounterinformation.gridPopulate(grvCounterinfo, ddlFinName.SelectedValue);
                        
                    }

                }
                else if (Session["Mode"].ToString() == "C")
                {
                    if (ViewState["DelFlag"].ToString() == "Approved")
                    {
                        ShowMsg(objCounterinformation.ManipulateCounterConfiguration(ddlFinName.SelectedValue, txtCounterid.Text, txtDenoamount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Delete", "A",rbtnStatus.SelectedValue));
                        objCounterinformation.gridPopulate(grvCounterinfo, ddlFinName.SelectedValue);                      
                    }
                    else if (ViewState["DelStFlag"].ToString() == "Pending" && ViewState["DelFlag"].ToString() == "Rejected")
                    {
                        ShowMsg(objCounterinformation.ManipulateCounterConfiguration(ddlFinName.SelectedValue, txtCounterid.Text, txtDenoamount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "A",rbtnStatus.SelectedValue));
                        objCounterinformation.gridPopulate(grvCounterinfo, ddlFinName.SelectedValue);
                        clearAll();            
                    }
                    else
                    {
                        ShowMsg(objCounterinformation.ManipulateCounterConfiguration(ddlFinName.SelectedValue, txtCounterid.Text, txtDenoamount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty,rbtnStatus.SelectedValue));
                        objCounterinformation.gridPopulate(grvCounterinfo, ddlFinName.SelectedValue);       
                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else
                {
                    ShowMsg(objCounterinformation.ManipulateCounterConfiguration(ddlFinName.SelectedValue, txtCounterid.Text, txtDenoamount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), string.Empty, string.Empty, "Update", string.Empty,rbtnStatus.SelectedValue));
                    objCounterinformation.gridPopulate(grvCounterinfo, ddlFinName.SelectedValue);
                  
                }
              
                clearAll();
                objCounterinformation.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Counter Information Saved Successfully");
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
                objCounterinformation.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Counter Information trying to Delete");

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
                            ShowMsg(objCounterinformation.ManipulateCounterConfiguration(ddlFinName.SelectedValue, txtCounterid.Text, txtDenoamount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R",rbtnStatus.SelectedValue));
                            objCounterinformation.gridPopulate(grvCounterinfo, ddlFinName.SelectedValue);
                            clearAll();
                           
                        }
                        else if (ViewState["DelFlag"].ToString() == "Approved")
                        {
                            ShowMsg(objCounterinformation.ManipulateCounterConfiguration(ddlFinName.SelectedValue, txtCounterid.Text, txtDenoamount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "DA",rbtnStatus.SelectedValue));
                            objCounterinformation.gridPopulate(grvCounterinfo, ddlFinName.SelectedValue);
                            clearAll();                          
                        }
                        else
                        {
                            ShowMsg(objCounterinformation.ManipulateCounterConfiguration(ddlFinName.SelectedValue, txtCounterid.Text, txtDenoamount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R",rbtnStatus.SelectedValue));
                            objCounterinformation.gridPopulate(grvCounterinfo, ddlFinName.SelectedValue);
                            clearAll();                            
                        }
                    }
                    btnSave.Enabled = false;
                    btnDelete.Enabled = false;
                }
                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg(objCounterinformation.ManipulateCounterConfiguration(ddlFinName.SelectedValue, txtCounterid.Text, txtDenoamount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "R",rbtnStatus.SelectedValue));
                    objCounterinformation.gridPopulate(grvCounterinfo, ddlFinName.SelectedValue);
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
                    ShowMsg(objCounterinformation.ManipulateCounterConfiguration(ddlFinName.SelectedValue, txtCounterid.Text, txtDenoamount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "Delete", "P",rbtnStatus.SelectedValue));
                    objCounterinformation.gridPopulate(grvCounterinfo, ddlFinName.SelectedValue);
                    lblReason.Visible = false;
                    ddlReason.Visible = false;
                    ddlReason.Enabled = false;
                    txtRemarks.Enabled = false;
                    txtRemarks.Visible = false;
                    lblRemark.Visible = false;
                    clearAll();
                  
                }
                objCounterinformation.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Counter Information Deleted");
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objCounterinformation.Write("CounterinfoConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Config_Counterinformation.aspx", false);
        }

        protected void grvCounterinfo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                if (grvCounterinfo.Rows.Count > 0)
                {
                    objCounterinformation.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Counter Information Binding");
                    lblMsg.Text = string.Empty;
                    ViewState["Save_Flag"] = "Update";
                    ddlFinName.ClearSelection();
                    ddlFinName.Items.FindByText(grvCounterinfo.Rows[grvCounterinfo.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                    txtCounterid.Text = grvCounterinfo.Rows[grvCounterinfo.SelectedIndex].Cells[1].Text.Trim();
                    txtDenoamount.Text = grvCounterinfo.Rows[grvCounterinfo.SelectedIndex].Cells[2].Text.Trim();
                    ViewState["KeyValue"] = grvCounterinfo.Rows[grvCounterinfo.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                    //ViewState["KeyValue"] = grvCounterinfo.Rows[grvCounterinfo.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                    ViewState["DelFlag"] = grvCounterinfo.Rows[grvCounterinfo.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                    ViewState["DelStFlag"] = grvCounterinfo.Rows[grvCounterinfo.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                    rbtnStatus.SelectedValue = grvCounterinfo.Rows[grvCounterinfo.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "");
                    objCounterinformation.gridPopulate(grvCounterinfo, ddlFinName.SelectedValue);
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
                        //lblReason.Visible = true;
                        //ddlReason.Visible = true;
                        //ddlReason.Enabled = true;
                        //txtRemarks.Enabled = true;
                        //txtRemarks.Visible = true;
                        //lblRemark.Visible = true;
                        //btnCancel.Visible = true;
                    }
                    //btnSave.Visible = true;
                    //btnSave.Text = "Authorize";
                    //btnDelete.Visible = true;
                    //btnDelete.Text = "Reject";
                    objCounterinformation.Write("CounterinfoConfig:- On grvCounterinfo_SelectedIndexChanged Showed the Counterinformation Details in the corresponding Controls,'" + ddlFinName.SelectedItem.Text + "','" + txtCounterid.Text.Trim() + "','" + txtDenoamount.Text.Trim() + "'", Session["LogFileName"].ToString());
                }
                
            }
           
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objCounterinformation.Write("CounterinfoConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }


        protected void grvCounterinfo_RowDataBound(object sender, GridViewRowEventArgs e)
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
            objCounterinformation.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            ddlFinName.Focus();
            grvCounterinfo.Enabled = true;
            grvCounterinfo.SelectedIndex = -1;
            ddlFinName.SelectedValue = "0";
            txtCounterid.Text = "";
            txtDenoamount.Text = "";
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
                txtCounterid.Enabled = false;
                txtDenoamount.Enabled = false;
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
                txtCounterid.Enabled = false;
                txtDenoamount.Enabled = false;
                rbtnStatus.Enabled = false;
            }
            else
            {
                ddlFinName.Enabled = false;
                txtCounterid.Enabled = false;
                txtDenoamount.Enabled = false;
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
            txtDenoamount.Enabled = true;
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
                grvCounterinfo.Enabled = true;
                grvCounterinfo.SelectedIndex = -1;
                //objBin.BindEntityForBin(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
            }
            grvCounterinfo.Visible = true;
            objCounterinformation.gridPopulate(grvCounterinfo, ddlFinName.SelectedValue);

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



