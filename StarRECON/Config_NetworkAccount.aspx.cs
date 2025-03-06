using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;
using ReconDAL;
using Recon_Configuration;
using System.Xml;
using System.IO;
using System.Text;
using Recon_Common;
using Recon_TaskOperations;
using System.Drawing;
namespace StarRecon
{
    //***************Created By Rajesh DT.13thAug'15**********************************
    public partial class Config_NetworkAccount : System.Web.UI.Page
    {
       
        private string ScreenName = "Network Account Configuration Page";
        BL_Config_NetworkAccount objNwAct = new BL_Config_NetworkAccount();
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

                    btnCancel.Attributes.Add("onclick", "return confirm('Do you want to Cancel?');");
                    objNwAct.BindFinancialWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, false);
                    objNwAct.GridPopulation(grvGLMaster, Session["FinId"].ToString());
                    objNwAct.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);

                    if (Session["Mode"].ToString() == "C")
                    {
                        lblReason.Visible = true;
                        ddlReason.Visible = true;
                        ddlReason.Enabled = true;
                        txtRemarks.Enabled = true;
                        txtRemarks.Visible = true;
                        lblRemark.Visible = true;
                    }
                    else
                    {
                        lblReason.Visible = false;
                        ddlReason.Visible = false;
                        ddlReason.Enabled = false;
                        txtRemarks.Enabled = false;
                        txtRemarks.Visible = false;
                        lblRemark.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objNwAct.Write("FinDetailConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }

        protected void grvGLMaster_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                if (Session["Mode"].ToString() == "C")
                {
                    e.Row.Cells[6].Text = "Select";
                }
                else
                {
                    e.Row.Cells[6].Text = "Select For Edit/Delete";
                }
            }
        }
        protected void grvGLMaster_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";
                ddlFinName.ClearSelection();
                ddlFinName.Items.FindByText(grvGLMaster.Rows[grvGLMaster.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                ddlEntityName.ClearSelection();
                objNwAct.BindEntityForBin(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
                ddlEntityName.Items.FindByText(grvGLMaster.Rows[grvGLMaster.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "")).Selected = true;

                txtGLName.Text = grvGLMaster.Rows[grvGLMaster.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                txtGLDescription.Text = grvGLMaster.Rows[grvGLMaster.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                txtGLAcctNo.Text = grvGLMaster.Rows[grvGLMaster.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");

                ViewState["KeyValue"] = grvGLMaster.Rows[grvGLMaster.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
                ViewState["DelFlag"] = grvGLMaster.Rows[grvGLMaster.SelectedIndex].Cells[14].Text.Replace("&nbsp;", "");
                Session["Status"] = grvGLMaster.SelectedRow.Cells[6].Text;
                
                lockTextBoxes();
                
                if (Session["Mode"].ToString() == "M")
                {
                    btnNew.Visible = false;
                    btnDelete.Visible = true;
                    btnDelete.Text = "Delete";
                    btnEdit.Visible = true;
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    btnNew.Visible = false;
                    btnEdit.Visible = false;
                    btnSave.Visible = true;
                    btnSave.Text = "Authorize";
                    btnDelete.Visible = true;
                    btnDelete.Text = "De-Authorize";
                    //btnCancel.Visible = true;
                }
                else
                {
                    btnNew.Visible = false;
                    btnEdit.Visible = true;
                    btnDelete.Visible = true;
                    btnCancel.Visible = true;
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objNwAct.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        protected void btnNew_Click(object sender, EventArgs e)
        {
            clearAll();
            //unlockTextBoxes();
            //ddlFinName.Enabled = false;
            grvGLMaster.Enabled = false;
            btnNew.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnDelete.Visible = false;
            ViewState["Save_Flag"] = "Insert";          

            unlockTextBoxes();

        }
        void lockTextBoxes()
        {
            if (Session["Mode"].ToString() == "M")
            {
                btnNew.Visible = true;
                btnNew.Enabled = true;
                btnEdit.Visible = false;
                btnSave.Visible = false;
                btnDelete.Visible = false;
            }
            else if (Session["Mode"].ToString() == "C")
            {
                btnSave.Visible = true;
                btnDelete.Visible = true;
                btnSave.Text = "Authorize";
                btnDelete.Text = "De-Authorize";
                btnNew.Visible = false;
                btnEdit.Visible = false;
                ddlFinName.Enabled = true;
                btnCancel.Visible = false;


            }
            else
            {
                btnEdit.Visible = false;
                btnDelete.Visible = false;
                btnSave.Visible = false;
            }
            ddlFinName.Enabled = false;
            txtGLName.Enabled = false;
            ddlEntityName.Enabled = false;
            txtGLDescription.Enabled = false;
            txtGLAcctNo.Enabled = false;
           
        }
        void unlockTextBoxes()
        {

            ddlFinName.Enabled = true;
            txtGLName.Enabled = true;
            ddlEntityName.Enabled = true;
            txtGLDescription.Enabled = true;
            txtGLAcctNo.Enabled = true;

        }
                    //objNwAct.BindReasonCode(ddlReason, Session["FinId"].ToString(), ScreenName);
                    //objNwAct.BindCardType(ddlCardType, ScreenName);


                    

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            
            ViewState["Save_Flag"] = "Update";
            unlockTextBoxes();
            
            grvGLMaster.Enabled = false;
            btnNew.Visible = false;
            btnDelete.Visible = false;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            btnSave.Text = "Update";
        }

        // Changed By Rajesh Dt.11thAug'15
        protected void btnSave_Click(object sender, EventArgs e)
        {

            try
            {
                if (Session["Mode"].ToString() == "M")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if (!objNwAct.checkNWGLAct(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtGLAcctNo.Text))
                        {
                            ShowMsg(objNwAct.ManipulateNwActConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtGLName.Text, txtGLDescription.Text, txtGLAcctNo.Text, "Insert", string.Empty, string.Empty, string.Empty, string.Empty));
                            objNwAct.GridPopulation(grvGLMaster, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Network Account Details Already Exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }

                    else
                    {

                        ShowMsg(objNwAct.ManipulateNwActConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtGLName.Text, txtGLDescription.Text, txtGLAcctNo.Text, "Update", ViewState["KeyValue"].ToString(), string.Empty, string.Empty, string.Empty));
                        objNwAct.GridPopulation(grvGLMaster, ddlFinName.SelectedValue);

                    }
                }

                 else if (Session["Mode"].ToString() == "D")
                {
                    if (ViewState["Save_Flag"].ToString() == "Insert")
                    {
                        if (!objNwAct.checkNWGLAct(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtGLAcctNo.Text))
                        {
                            ShowMsg(objNwAct.ManipulateNwActConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtGLName.Text, txtGLDescription.Text, txtGLAcctNo.Text, "Insert",string.Empty, string.Empty, string.Empty, string.Empty));
                            objNwAct.GridPopulation(grvGLMaster, ddlFinName.SelectedValue);
                        }
                        else
                        {
                            lblMsg.Visible = true;
                            lblMsg.Text = "Network Account Details Already Exist";
                            lblMsg.ForeColor = Color.Red;
                        }
                    }

                    else
                    {
                        ShowMsg(objNwAct.ManipulateNwActConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtGLName.Text, txtGLDescription.Text, txtGLAcctNo.Text, "Update",ViewState["KeyValue"].ToString(), string.Empty, string.Empty, string.Empty));
                        objNwAct.GridPopulation(grvGLMaster, ddlFinName.SelectedValue);
                    }
                }
                else if (Session["Mode"].ToString() == "C")
                {
                    if (ViewState["DelFlag"].ToString() == "P")
                    {
                        ShowMsg(objNwAct.ManipulateNwActConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtGLName.Text, txtGLDescription.Text, txtGLAcctNo.Text, "Delete", ViewState["KeyValue"].ToString(), string.Empty, string.Empty, "A"));
                        objNwAct.GridPopulation(grvGLMaster, ddlFinName.SelectedValue);
                    }
                    else
                    {
                        ShowMsg(objNwAct.ManipulateNwActConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtGLName.Text, txtGLDescription.Text, txtGLAcctNo.Text, "Update", ViewState["KeyValue"].ToString(), string.Empty, string.Empty, string.Empty));
                        objNwAct.GridPopulation(grvGLMaster, ddlFinName.SelectedValue);
                    }
                }
                else
                {
                    ShowMsg(objNwAct.ManipulateNwActConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtGLName.Text, txtGLDescription.Text, txtGLAcctNo.Text, "Update", ViewState["KeyValue"].ToString(), string.Empty, string.Empty, string.Empty));
                    objNwAct.GridPopulation(grvGLMaster, ddlFinName.SelectedValue);
                }
                clearAll();
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }


            }

            protected void btnDelete_Click(object sender, EventArgs e)
            {
                try
                {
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
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Enter Remark and select Reasoncode');", true);
                            return;
                        }
                        else
                        {


                            if (ViewState["DelFlag"].ToString() == "P")
                            {

                                ShowMsg(objNwAct.ManipulateNwActConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtGLName.Text, txtGLDescription.Text, txtGLAcctNo.Text, "Delete", ViewState["KeyValue"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "DA"));
                            }
                            else
                            {
                                ShowMsg(objNwAct.ManipulateNwActConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtGLName.Text, txtGLDescription.Text, txtGLAcctNo.Text, "Delete",ViewState["KeyValue"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "R"));
                            }
                            objNwAct.GridPopulation(grvGLMaster, ddlFinName.SelectedValue);                           
                            clearAll();
                        }
                    }

                    else if (Session["Mode"].ToString() == "D")
                    {
                        ShowMsg(objNwAct.ManipulateNwActConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtGLName.Text, txtGLDescription.Text, txtGLAcctNo.Text, "Delete", ViewState["KeyValue"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "A"));
                        objNwAct.GridPopulation(grvGLMaster, ddlFinName.SelectedValue);   
                        clearAll();
                    }

                    else if (Session["Mode"].ToString() == "M")
                    {
                        ShowMsg(objNwAct.ManipulateNwActConfiguration(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, txtGLName.Text, txtGLDescription.Text, txtGLAcctNo.Text, "Delete", ViewState["KeyValue"].ToString(), ddlReason.SelectedValue.ToString(), txtRemarks.Text.Trim(), "P"));
                        objNwAct.GridPopulation(grvGLMaster, ddlFinName.SelectedValue);   
                        clearAll();
                    }
                }

            catch (Exception ex)
                {
                    objNwAct.Write("Error Catched: On Deleting the Institution,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                    objNwAct.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Details", ex.Message.ToString());
                }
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
            private void clearAll()
            {
                lockTextBoxes();
                //objNwAct.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
                ddlFinName.Focus();
                txtGLName.Text = "";
                txtGLDescription.Text = "";
                txtGLAcctNo.Text = "";
                ddlEntityName.SelectedValue = "0";
                grvGLMaster.Enabled = true;
                ddlFinName.SelectedValue = "0";
                ddlEntityName.SelectedValue = "0";
                ddlEntityName.Enabled = false;


            }

            protected void btnCancel_Click(object sender, EventArgs e)
            {
                clearAll();
                lockTextBoxes();
                Response.Redirect("Recon.aspx", false);
            }

            protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
            {
                if (ddlFinName.SelectedValue != "0")
                {
                    grvGLMaster.Enabled = true;
                    grvGLMaster.SelectedIndex = -1;
                    objNwAct.BindEntityForBin(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
                }
                else
                {
                    ddlEntityName.SelectedIndex = -1;
                    txtGLName.Text = string.Empty;
                    txtGLDescription.Text = string.Empty;
                    txtGLAcctNo.Text = string.Empty;
                }
                grvGLMaster.Visible = true;                
                objNwAct.GridPopulation(grvGLMaster, ddlFinName.SelectedValue);
            }
            protected void grvFileGenMaster_SelectedIndexChanged(object sender, EventArgs e)
            {
            
            }           
        }            
    }
