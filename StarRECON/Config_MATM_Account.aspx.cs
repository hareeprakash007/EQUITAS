using System;

using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Drawing;

namespace StarRECON
{
    public partial class Config_MATM_Account : System.Web.UI.Page
    {
        private string ScreenName = "MATM Account Configuration Page";
        BL_Config_MATM_Account objAccountConfig = new BL_Config_MATM_Account();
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
                    objAccountConfig.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "MATM Config Page Loaded");
                    objAccountConfig.BindFinancialWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, false);
                    objAccountConfig.gridPopulate(grvDevicetypedetails, Session["FinId"].ToString());
                    objAccountConfig.Write("MATMAccounttypeConfig:- Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());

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
                    objAccountConfig.Write("MATMAccounttypeConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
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
            objAccountConfig.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "MATM Account Adding New");
            //txtBCName.Text = objAccountConfig.GetSno(Session["FinId"].ToString());
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                objAccountConfig.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "MATM Account Saving");
                if (ViewState["Save_Flag"].ToString() == "Insert")
                {
                    if ((!objAccountConfig.CheckDevicetype(ddlFinName.SelectedValue, txtGLAccount.Text, txtBCName.Text)) && (!objAccountConfig.CheckDevicetype(ddlFinName.SelectedValue, txtGLAccount.Text, txtBCName.Text)))
                    {
                        ShowMsg(objAccountConfig.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtBCName.Text, txtGLAccount.Text, string.Empty, string.Empty, string.Empty, txtRemarks.Text, "Insert", "A", rbtnCR_DR.SelectedValue));
                        objAccountConfig.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                    }
                    else
                    {
                        lblMsg.Visible = true;
                        lblMsg.Text = "Account Details already exist";
                        lblMsg.ForeColor = Color.Red;
                    }
                }
                else
                {
                    ShowMsg(objAccountConfig.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtBCName.Text, txtGLAccount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), txtRemarks.Text, "Update", "A", rbtnCR_DR.SelectedValue));
                    objAccountConfig.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);

                }
                clearAll();
                objAccountConfig.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "MATM Account Saved Successfully");
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
                //if (Session["Mode"].ToString() == "M")
                //{
                //    //if (ViewState["Save_Flag"].ToString() == "Insert")
                //    //{
                //    //    if ((!objAccountConfig.CheckDevicetype(ddlFinName.SelectedValue, txtGLAccount.Text, txtBCName.Text)) && (!objAccountConfig.CheckDevicetype(ddlFinName.SelectedValue, txtGLAccount.Text, txtBCName.Text)))
                //    //    {
                //    //        ShowMsg(objAccountConfig.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtBCName.Text, txtGLAccount.Text, string.Empty, string.Empty, string.Empty, txtRemarks.Text, "Insert", "A", rbtnCR_DR.SelectedValue));
                //    //        objAccountConfig.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                //    //    }
                //    //    else
                //    //    {
                //    //        lblMsg.Visible = true;
                //    //        lblMsg.Text = "Account Details already exist";
                //    //        lblMsg.ForeColor = Color.Red;
                //    //    }
                //    //}
                //    //else
                //    //{
                //    //    ShowMsg(objAccountConfig.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtBCName.Text, txtGLAccount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), txtRemarks.Text, "Update", "A", rbtnCR_DR.SelectedValue));
                //        objAccountConfig.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                // //   }
                //}
                // if (Session["Mode"].ToString() == "D")
                //{
            
                //}
                //else if (Session["Mode"].ToString() == "C")
                //{
                    //if (ViewState["DelFlag"].ToString() == "Approved")
                    //{


                    //    ShowMsg(objAccountConfig.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtBCName.Text, txtGLAccount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), txtRemarks.Text, "Delete", "A", rbtnCR_DR.SelectedValue));
                    //    objAccountConfig.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);

                    //}
                    //else if (ViewState["DelStFlag"].ToString() == "Pending" && ViewState["DelFlag"].ToString() == "Rejected")
                    //{
                    //    ShowMsg(objAccountConfig.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtBCName.Text, txtGLAccount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(),  txtRemarks.Text.Trim(), "Delete", "A", rbtnCR_DR.SelectedValue));
                    //    objAccountConfig.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                    //    clearAll();
                    //}
                    //else
                    //{
                    //    ShowMsg(objAccountConfig.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtBCName.Text, txtGLAccount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), txtRemarks.Text, "Update", string.Empty, rbtnCR_DR.SelectedValue));
                       // objAccountConfig.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                    //}
                    //btnSave.Enabled = false;
                    //btnDelete.Enabled = false;
             //   }
                //else
                //{
                //  //  ShowMsg(objAccountConfig.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtBCName.Text, txtGLAccount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), txtRemarks.Text, "Update", string.Empty, rbtnCR_DR.SelectedValue));
                //    objAccountConfig.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                //}

               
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
                objAccountConfig.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "MATM Account  Details trying to Delete");
                ShowMsg(objAccountConfig.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtBCName.Text, txtGLAccount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), txtRemarks.Text.Trim(), "Delete", "R", rbtnCR_DR.SelectedValue));
                objAccountConfig.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                clearAll();
                objAccountConfig.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "MATM Account  Deleted");

                //lblReason.Visible = false;
                //ddlReason.Visible = false;
                //ddlReason.Enabled = false;

               
                //if (Session["Mode"].ToString() == "C")
                //{
                    //lblReason.Visible = true;
                    //ddlReason.Visible = true;
                    //ddlReason.Enabled = true;
                   
                    
                        //if (ViewState["DelFlag"].ToString() == "Approved" && ViewState["DelStFlag"].ToString() == "Pending")
                        //{
                        //    ShowMsg(objAccountConfig.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtBCName.Text, txtGLAccount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(),  txtRemarks.Text.Trim(), "Delete", "R", rbtnCR_DR.SelectedValue));
                        //    objAccountConfig.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                        //    clearAll();
                        //}

                        //else if (ViewState["DelFlag"].ToString() == "Approved")
                        //{
                        //    ShowMsg(objAccountConfig.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtBCName.Text, txtGLAccount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(), txtRemarks.Text.Trim(), "Delete", "DA", rbtnCR_DR.SelectedValue));
                        //    objAccountConfig.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                        //    clearAll();
                        //}
                        //else
                        //{
                        //    ShowMsg(objAccountConfig.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtBCName.Text, txtGLAccount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(),  txtRemarks.Text.Trim(), "Delete", "R", rbtnCR_DR.SelectedValue));
                        //    objAccountConfig.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                        //    clearAll();
                        //}

                    
                //    btnSave.Enabled = false;
                //    btnDelete.Enabled = false;
                //}
                // if (Session["Mode"].ToString() == "D")
                //{
                    
                //}
                //else if (Session["Mode"].ToString() == "M")
                //{
                //   // ShowMsg(objAccountConfig.ManipulateDevicetypeConfiguration(ddlFinName.SelectedValue, txtBCName.Text, txtGLAccount.Text, ViewState["KeyValue"].ToString(), System.DateTime.Now.ToString("dd-MMM-yyyy"), Session["UserName"].ToString(),  txtRemarks.Text.Trim(), "Delete", "P", rbtnCR_DR.SelectedValue));
                //    objAccountConfig.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                //    //lblReason.Visible = false;
                //    //ddlReason.Visible = false;
                //    //ddlReason.Enabled = false;
                  
                //    clearAll();
                //}
                        }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objAccountConfig.Write("MATMAccounttypeConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Recon.aspx", false);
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
                    objAccountConfig.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "MATM Account Binding");
                    lblMsg.Text = string.Empty;
                    ViewState["Save_Flag"] = "Update";
                    ddlFinName.ClearSelection();
                    ViewState["KeyValue"] = grvDevicetypedetails.Rows[grvDevicetypedetails.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "");
                    ddlFinName.Items.FindByText(grvDevicetypedetails.Rows[grvDevicetypedetails.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "")).Selected = true;
                    txtBCName.Text = grvDevicetypedetails.Rows[grvDevicetypedetails.SelectedIndex].Cells[3].Text.Trim();
                    txtGLAccount.Text = grvDevicetypedetails.Rows[grvDevicetypedetails.SelectedIndex].Cells[2].Text.Trim();
                    txtRemarks.Text = grvDevicetypedetails.Rows[grvDevicetypedetails.SelectedIndex].Cells[4].Text.Trim();
                    rbtnCR_DR.SelectedValue = grvDevicetypedetails.Rows[grvDevicetypedetails.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                  //  ViewState["DelFlag"] = grvDevicetypedetails.Rows[grvDevicetypedetails.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                  //  ViewState["DelStFlag"] = grvDevicetypedetails.Rows[grvDevicetypedetails.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                 
                    objAccountConfig.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);
                    btnEdit.Visible = true;
                    btnNew.Visible = false;
                    btnSave.Visible = false;
                    btnDelete.Visible = true;
                    btnCancel.Visible = true;
                    //if (Session["Mode"].ToString() == "M")
                    //{
                    //    btnNew.Visible = false;
                    //    btnEdit.Visible = true;
                    //}
                    //else if (Session["Mode"].ToString() == "C")
                    //{
                    //    btnNew.Visible = false;
                    //    btnEdit.Visible = false;
                    //    btnSave.Visible = true;
                    //    btnSave.Text = "Authorize";
                    //    btnSave.Enabled = true;
                    //    btnDelete.Visible = true;
                    //    btnDelete.Text = "De-Authorize";
                    //    btnDelete.Enabled = true;
                    //}
                    objAccountConfig.Write("MATMAccounttypeConfig:- On grvDevicetypeDetails_SelectedIndexChanged Showed the Devicetype Details in the corresponding Controls,'" + ddlFinName.SelectedItem.Text + "','" + txtBCName.Text.Trim() + "','" + txtGLAccount.Text.Trim() + "'", Session["LogFileName"].ToString());
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objAccountConfig.Write("MATMAccounttypeConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void grvDevicetypeDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
           
        }

        private void clearAll()
        {
            lockTextBoxes();
            objAccountConfig.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            ddlFinName.Focus();
            grvDevicetypedetails.Enabled = true;
            grvDevicetypedetails.SelectedIndex = -1;
            ddlFinName.SelectedValue = "0";
            txtBCName.Text = "";
            txtGLAccount.Text = "";
            txtRemarks.Text = "";

        }

        void lockTextBoxes()
        {
            //if (Session["Mode"].ToString() == "C")
            //{
            //    btnSave.Visible = true;
            //    btnNew.Visible = false;
            //    btnEdit.Visible = false;
            //    btnDelete.Visible = true;
            //    btnDelete.Text = "De-Authorize";
            //    btnSave.Text = "Authorize";
            //    ddlFinName.Enabled = true;
            //  //  ddlReason.Enabled = false;
            //    txtRemarks.Enabled = false;
            //    btnCancel.Visible = false;
            //  //  lblReason.Enabled = false;
            //    //lblRemark.Enabled = false;

            //  //  ddlReason.Visible = false;
               
            //  //  lblReason.Visible = false;
            // //   lblRemark.Visible = false;
            //   // ddlReason.SelectedIndex = -1;
            //  //  txtRemarks.Text = string.Empty;

            //    ddlFinName.Enabled = false;
            //    txtBCName.Enabled = false;
            //    txtGLAccount.Enabled = false;
            //    rbtnCR_DR.Enabled = false;
            //    txtRemarks.Enabled = false;


            //}
            //else if (Session["Mode"].ToString() == "M")
            //{
            //    btnNew.Visible = true;
            //    btnNew.Enabled = true;
            //    btnEdit.Visible = false;
            //    btnSave.Visible = false;
            //    btnDelete.Visible = false;
            //    ddlFinName.Enabled = false;
            //    txtBCName.Enabled = false;
            //    txtGLAccount.Enabled = false;
            //    rbtnCR_DR.Enabled = false;
            //    txtRemarks.Enabled = false;
            //}
            //else
            //{
                ddlFinName.Enabled = false;
                txtBCName.Enabled = false;
                txtGLAccount.Enabled = false;
                btnSave.Visible = false;
                btnNew.Visible = true;
                btnDelete.Visible = false;
                btnEdit.Visible = false;
                rbtnCR_DR.Enabled = false;
                txtRemarks.Enabled = false;
         //   }
        }
        void unlockTextBoxes()
        {
            txtBCName.Enabled = true;
            //txtCounterid.Enabled = true;
            txtGLAccount.Enabled = true;
            rbtnCR_DR.Enabled = true;
            txtRemarks.Enabled = true;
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
            objAccountConfig.gridPopulate(grvDevicetypedetails, ddlFinName.SelectedValue);

        }

        private void ShowMsg(string Msg)
        {
            lblMsg.Visible = true;
            if (Msg.Contains("^")) { lblMsg.ForeColor = System.Drawing.Color.Red; }
            else { lblMsg.ForeColor = System.Drawing.Color.Green; }
           lblMsg.Text = Msg.ToString().Replace("^", ""); 
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            objAccountConfig.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "MATM Account Editing");
            unlockTextBoxes();
            objAccountConfig.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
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