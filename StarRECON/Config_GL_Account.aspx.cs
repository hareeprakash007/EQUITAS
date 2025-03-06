using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Drawing;

namespace StarRecon
{
    public partial class Config_GL_Account : System.Web.UI.Page
    {
        private string ScreenName = "GL ACCOUNT PAGE";
        BL_Config_GL_Account objectAct = new BL_Config_GL_Account();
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

                    objectAct.BindFinancial(ddlFinName, "Config_GL_Account.aspx", false);
                    objectAct.BindReconType(ddlrecontype, "Config_GL_Account.aspx", false);
                    objectAct.GridPopulation(GridGLAccount, Session["FinId"].ToString());



                    if (Session["Mode"].ToString() == "C")
                    {
                        ddlFinName.Enabled = true;
                        txtGLAccount.Enabled = true;
                        DropProductType.Enabled = true;
                        txtStatementAccount.Enabled = true;
                    }
                    else
                    {
                        ddlFinName.Enabled = false;
                        txtGLAccount.Enabled = false;
                        DropProductType.Enabled = false;
                        txtStatementAccount.Enabled = false;
                        ddlrecontype.Enabled = false;
                        ddlreporttype.Enabled = false;
                        txtBankName.Enabled = false;
                        btnNewInt.Visible = true;
                        btnCancelInt.Visible = true;
                        btnEditInt.Visible = false;
                        btnSaveInt.Visible = false;
                        btnDeleteInt.Visible = false;
                       
                       
                       
                    }
                }
               
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objectAct.Write("FinDetailConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
      
        protected void btnNew_Click(object sender, EventArgs e)
        {
            clearAll();
            GridGLAccount.Enabled = false;
            btnNewInt.Visible = false;
            btnEditInt.Visible = false;
            btnSaveInt.Visible = true;
            btnSaveInt.Text = "Save";
            btnDeleteInt.Visible = false;
            ViewState["Save_Flag"] = "Insert";
            unlockTextBoxes();
            lblMsg.Text = string.Empty;

        }
        void unlockTextBoxes()
        {

            ddlFinName.Enabled = true;
            txtGLAccount.Enabled = true;
            txtBankName.Enabled = true;
            DropProductType.Enabled = true;
            txtStatementAccount.Enabled = true;
            ddlrecontype.Enabled = true;
            //ddlreporttype.Enabled = true;

        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearAll();
            //lockTextBoxes();
            Response.Redirect("Recon.aspx", false);
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            ViewState["Save_Flag"] = "Update";
            unlockTextBoxes();
           // grvBin.SelectedIndex = -1;
            GridGLAccount.Enabled = false;
            btnNewInt.Visible = false;
            btnDeleteInt.Visible = false;
            btnEditInt.Visible = false;
            btnSaveInt.Visible = true;
            btnSaveInt.Text = "Update";
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {

            try
            {
                if (Session["Mode"].ToString() == "C")
                {
                    ShowMsg(objectAct.ManipulateGLAccountConfig(ddlFinName.SelectedItem.Text, ddlFinName.SelectedValue, txtStatementAccount.Text, txtGLAccount.Text, DropProductType.SelectedItem.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Delete", ddlrecontype.SelectedValue, ddlreporttype.SelectedItem.Text));
                    objectAct.GridPopulation(GridGLAccount, ddlFinName.SelectedValue);
                    clearAll();
          
                }

                else if (Session["Mode"].ToString() == "D")
                {
                    ShowMsg(objectAct.ManipulateGLAccountConfig(ddlFinName.SelectedItem.Text, ddlFinName.SelectedValue, txtStatementAccount.Text, txtGLAccount.Text, DropProductType.SelectedItem.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Delete", ddlrecontype.SelectedValue, ddlreporttype.SelectedItem.Text));
                    objectAct.GridPopulation(GridGLAccount, ddlFinName.SelectedValue);
                    clearAll();
                }

                else if (Session["Mode"].ToString() == "M")
                {
                    ShowMsg(objectAct.ManipulateGLAccountConfig(ddlFinName.SelectedItem.Text, ddlFinName.SelectedValue, txtStatementAccount.Text, txtGLAccount.Text, DropProductType.SelectedItem.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Delete", ddlrecontype.SelectedValue, ddlreporttype.SelectedItem.Text));
                    objectAct.GridPopulation(GridGLAccount, ddlFinName.SelectedValue);
                    clearAll();
                }
            }

                


            catch (Exception ex)
            {
                objectAct.Write("Error Catched: On Deleting the Institution,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objectAct.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Account Details", ex.Message.ToString());
            }
        }
        private void BindFinancial(DropDownList ddlFinName, string p, bool p_2)
        {
            throw new NotImplementedException();
        }

        private void clearAll()
        {
            GridGLAccount.Enabled = true;
           ddlFinName.Focus();
            txtGLAccount.Text = "";           
            ddlFinName.SelectedValue = "0";
            DropProductType.SelectedValue = "0";
            txtStatementAccount.Text = "";
            txtBankName.Text = "";
            ddlFinName.Enabled = false;
            txtGLAccount.Enabled = false;
            DropProductType.Enabled = false;
            txtStatementAccount.Enabled = false;
            txtBankName.Enabled = false;
            btnNewInt.Visible = true;
            btnCancelInt.Visible = true;
            btnEditInt.Visible = false;
            btnSaveInt.Visible = false;
            btnDeleteInt.Visible = false;
            ddlrecontype.SelectedValue = "0";
            ddlrecontype.Enabled = false;
            ddlreporttype.Enabled = false;
            ddlreporttype.SelectedValue = "0";

        }

        protected void ddlrecontype_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlrecontype.SelectedItem.Text == "BRS")
            {
               
                ddlreporttype.Enabled = true;
              
            }
            else
            {
                ddlreporttype.Enabled = false;
              
            }


        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
           
                try
                {
                    if (ddlrecontype.SelectedItem.Text != "BRS")
                    {

                        ddlreporttype.SelectedItem.Text = "";

                    }

                    if (Session["MODE"].ToString() == "C")
                    {
                        if (ViewState["Save_Flag"].ToString() == "Insert")
                        {
                            if (!objectAct.checkAccount(ddlFinName.SelectedValue,txtBankName.Text, txtStatementAccount.Text, txtGLAccount.Text, DropProductType.SelectedItem.Text))
                            {
                                ShowMsg(objectAct.ManipulateGLAccountConfig(ddlFinName.SelectedItem.Text, ddlFinName.SelectedValue, txtStatementAccount.Text, txtGLAccount.Text, DropProductType.SelectedItem.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", ddlrecontype.SelectedValue, ddlreporttype.SelectedItem.Text));
                                objectAct.GridPopulation(GridGLAccount, Session["FinId"].ToString());
                            }
                            else
                            {
                                lblMsg.Visible = true;
                                lblMsg.Text = "Account Details Already Exist";
                                lblMsg.ForeColor = Color.Red;
                            }
                        }
                        else
                        {

                            ShowMsg(objectAct.ManipulateGLAccountConfig(ddlFinName.SelectedItem.Text, ddlFinName.SelectedValue, txtStatementAccount.Text, txtGLAccount.Text, DropProductType.SelectedItem.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Update", ddlrecontype.SelectedValue, ddlreporttype.SelectedItem.Text));
                            objectAct.GridPopulation(GridGLAccount, Session["FinId"].ToString());
                        }

                    }

                    if (Session["MODE"].ToString() == "M")
                    {
                        if (ViewState["Save_Flag"].ToString() == "Insert")
                        {
                            if (!objectAct.checkAccount(ddlFinName.SelectedValue, txtBankName.Text, txtStatementAccount.Text, txtGLAccount.Text, DropProductType.SelectedItem.Text))
                            {
                                ShowMsg(objectAct.ManipulateGLAccountConfig(ddlFinName.SelectedItem.Text, txtBankName.Text, txtStatementAccount.Text, txtGLAccount.Text, DropProductType.SelectedItem.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", ddlrecontype.SelectedValue, ddlreporttype.SelectedItem.Text));
                                objectAct.GridPopulation(GridGLAccount, Session["FinId"].ToString());
                            }
                            else
                            {
                                lblMsg.Visible = true;
                                lblMsg.Text = "Account Details Already Exist";
                                lblMsg.ForeColor = Color.Red;
                            }
                        }
                        else
                        {

                            ShowMsg(objectAct.ManipulateGLAccountConfig(ddlFinName.SelectedItem.Text, txtBankName.Text, txtStatementAccount.Text, txtGLAccount.Text, DropProductType.SelectedItem.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Update", ddlrecontype.SelectedValue, ddlreporttype.SelectedItem.Text));
                            objectAct.GridPopulation(GridGLAccount, Session["FinId"].ToString());
                        }

                    }
                    if (Session["MODE"].ToString() == "D")
                    {
                        if (ViewState["Save_Flag"].ToString() == "Insert")
                        {
                            
                            if (!objectAct.checkAccount(ddlFinName.SelectedValue, txtBankName.Text, txtStatementAccount.Text, txtGLAccount.Text, DropProductType.SelectedItem.Text))
                            {
                                ShowMsg(objectAct.ManipulateGLAccountConfig(ddlFinName.SelectedValue.ToString(), txtBankName.Text, txtStatementAccount.Text, txtGLAccount.Text, DropProductType.SelectedItem.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Insert", ddlrecontype.SelectedValue, ddlreporttype.SelectedItem.Text));
                                objectAct.GridPopulation(GridGLAccount, Session["FinId"].ToString());
                            }
                            else
                            {
                                lblMsg.Visible = true;
                                lblMsg.Text = "Account Details Already Exist";
                                lblMsg.ForeColor = Color.Red;
                            }
                         }
                        else
                        {

                            ShowMsg(objectAct.ManipulateGLAccountConfig(ddlFinName.SelectedValue.ToString(), txtBankName.Text, txtStatementAccount.Text, txtGLAccount.Text, DropProductType.SelectedItem.Text, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, string.Empty, "Update", ddlrecontype.SelectedValue,ddlreporttype.SelectedItem.Text));
                            objectAct.GridPopulation(GridGLAccount, Session["FinId"].ToString());
                        }
                    }
                    clearAll();
                }
                catch (Exception Ex)
                {
                    ShowMsg(Ex.Message);
                }
        }
        void lockTextBoxes()
        {
            if (Session["Mode"].ToString() == "D")
            {
                btnNewInt.Visible = false;
                btnNewInt.Enabled = true;
                btnEditInt.Visible = true;
                btnSaveInt.Visible = false;
                btnDeleteInt.Visible = true;
                btnCancelInt.Visible = true;
                       
            }
            else
            {
                btnNewInt.Visible = false;
                btnNewInt.Enabled = false;
                btnEditInt.Visible = false;
                btnSaveInt.Visible = false;
                btnDeleteInt.Visible = false;
            }

        }
        protected void GridGLAccount_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
              
                lblMsg.Text = string.Empty;
               ViewState["Save_Flag"] = "Update";
      
                ddlFinName.ClearSelection();
                ddlrecontype.ClearSelection();
                txtStatementAccount.Text = GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
                txtBankName.Text = GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "");
                ddlFinName.Items.FindByText(GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                DropProductType.ClearSelection();
                DropProductType.Items.FindByText(GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "")).Selected = true;
                txtGLAccount.Text = GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                string created_date=GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                ddlrecontype.Items.FindByText(GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[7].Text.Replace("&nbsp;", "")).Selected = true;
                ddlreporttype.ClearSelection();
                if(GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[7].Text.Replace("&nbsp;", "")=="BRS")
                {
                ddlreporttype.Items.FindByText(GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[8].Text.Replace("&nbsp;", "")).Selected = true;
                ddlreporttype.Enabled = true;
                }
                ViewState["KeyValue"] = GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "");
                HttpContext.Current.Session["KeyValue"] = GridGLAccount.Rows[GridGLAccount.SelectedIndex].Cells[6].Text.Replace("&nbsp;", ""); 
                lockTextBoxes();
                //unlockTextBoxes();
                //btnNewInt.Visible = false;
                //btnEditInt.Visible = true;
                //btnDeleteInt.Visible = true;
                //btnCancelInt.Visible = true;
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objectAct.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        protected void GridGLAccount_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {

                if (e.Row.RowType == DataControlRowType.Header)
                {
                    if (Session["Mode"].ToString() == "C")
                    {
                        e.Row.Cells[9].Text = "Select";
                    }
                    else
                    {
                        e.Row.Cells[9].Text = "Select For Edit/Delete";
                    }
                }

               
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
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
            if (Session["Mode"].ToString() == "C")
            {
                lblMsg.Text = Msg.ToString().Replace("^", "");
            }
            else if (Session["Mode"].ToString() == "D" )
            {
                if ((DropProductType.SelectedValue == "0") && (ddlFinName.SelectedValue == "0"))
                { lblMsg.Text = Msg.ToString().Replace("^", ""); }
                else
                { lblMsg.Text = Msg.ToString().Replace("^", ""); }
            }
            else
            { lblMsg.Text = Msg.ToString().Replace("^", ""); }
        }
    }

}