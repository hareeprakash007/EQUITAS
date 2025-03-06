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
using System.Web.UI.HtmlControls;
using Recon_Common;
using System.Text.RegularExpressions;
using System.Drawing;
namespace StarRecon
{
    public partial class ManageMenu : System.Web.UI.Page
    {
        BL_Add_Menu objCur = new BL_Add_Menu();
        
        string ScreenName = "Manage Menu";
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
                HtmlGenericControl DivContent = (HtmlGenericControl)Master.FindControl("DivMasterContent");
                DivContent.Style.Add("height", "600px");
                if (!IsPostBack)
                {
                   
                    btnCancel.Attributes.Add("onclick", "return confirm('Do you want to Cancel Menu Details');");

                    lockTextBoxes();
                    objCur.BindMenu1(ddlMenuPID);
                    objCur.GridPopulation(grvMenuConfig);
                   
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
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            unlockTextBoxes();
            objCur.Write("Call the Function unlockTextBoxes(),", Session["LogFileName"].ToString());
            btnNew.Visible = false;
            btnEdit.Visible = false;
            //btnSave.Visible = true;
           // btnSave.Text = "Update";
            btnDelete.Visible = true;
            btnCancel.Visible = true;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string Save_Flag = "";
                Save_Flag = ViewState["Save_Flag"].ToString();
                if (HttpContext.Current.Session["Mode"].ToString() == "D")
                if (Save_Flag == "Insert")
                {
                    if (!objCur.IsMenuDetailExist(string.Empty, txtMenuName.Text, txtMenuDescription.Text, txtMenuURL.Text, rbtMenuStatus.Text.ToString(), ddlMenuPID.SelectedValue.ToString(), txtMenuOrder.Text))
                    {
                        lblMsg.Visible = true;
                        lblMsg.Text = "Menu Details Already Exist ...!";
                        lblMsg.ForeColor = Color.Red;
                        //ShowMsg(objCur.InsertMenu(string.Empty, txtMenuName.Text.ToUpper(), txtMenuDescription.Text.ToUpper(), txtMenuURL.Text.ToUpper(), rbtMenuStatus.Text.ToString(), ddlMenuPID.SelectedValue.ToString(), txtMenuOrder.Text.ToUpper()));
                        //objCur.GridPopulation(grvMenuConfig, ddlMenuPID.SelectedValue);
                        //ddlMenuPID.Enabled = false;
                    }
                    else
                    {
                        ShowMsg(objCur.InsertMenu(string.Empty, txtMenuName.Text, txtMenuDescription.Text, txtMenuURL.Text, rbtMenuStatus.Text.ToString(), ddlMenuPID.SelectedValue.ToString(), txtMenuOrder.Text));
                        objCur.GridPopulation(grvMenuConfig, ddlMenuPID.SelectedValue);
                        ddlMenuPID.Enabled = false;

                    }
                    
                }
                else
                {

                    ShowMsg(objCur.UpdateMenu(string.Empty, txtMenuName.Text, txtMenuDescription.Text, txtMenuURL.Text, rbtMenuStatus.Text.ToString(), ddlMenuPID.SelectedValue.ToString(), txtMenuOrder.Text, string.Empty));
                    objCur.GridPopulation(grvMenuConfig, ddlMenuPID.SelectedValue);
                }

               
                ClearAll();
                lockTextBoxes();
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
                  {
                    ShowMsg(objCur.DeleteMenu(string.Empty, txtMenuName.Text, txtMenuDescription.Text, txtMenuURL.Text, rbtMenuStatus.Text.ToString(), ddlMenuPID.SelectedValue.ToString(), txtMenuOrder.Text, string.Empty));
                    objCur.GridPopulation(grvMenuConfig, ddlMenuPID.SelectedValue);
                    ClearAll();
                }
            }

            catch (Exception ex)
            {
                objCur.Write("Error Catched: On Deleting the Institution,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objCur.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Menu Details", ex.Message.ToString());
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Recon.aspx", false);
        }

        protected void grvMenuConfig_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";
                btnNew.Visible = false;
                btnEdit.Visible = true;
                //btnSave.Visible = false;
                btnDelete.Visible = true;
                btnCancel.Visible = true;
               // ddlMenuPID.ClearSelection();
                Session["key"] = grvMenuConfig.SelectedRow.Cells[0].Text.Replace("&nbsp;", "");
                txtMenuName.Text = grvMenuConfig.Rows[grvMenuConfig.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "");
                txtMenuDescription.Text = grvMenuConfig.Rows[grvMenuConfig.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
                txtMenuURL.Text = grvMenuConfig.Rows[grvMenuConfig.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                txtMenuOrder.Text = grvMenuConfig.Rows[grvMenuConfig.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                ddlMenuPID.ClearSelection();
                ddlMenuPID.Items.FindByValue(grvMenuConfig.Rows[grvMenuConfig.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "")).Selected = true;
                rbtMenuStatus.ClearSelection();
                rbtMenuStatus.Items.FindByValue(grvMenuConfig.Rows[grvMenuConfig.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "")).Selected = true;
                //Session["Menu_PID"] = grvMenuConfig.Rows[grvMenuConfig.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
               // ListItem menuPid = ddlMenuPID.Items.FindByValue(grvMenuConfig.Rows[grvMenuConfig.SelectedIndex].Cells[5].Text.Replace("&nbsp;", ""));
               // menuPid.Selected = true;
 
            }
            
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }

        
        //TO CLEAR THE VALUES IN THIS PAGE
        private void clearAll(int viewIndx)
        {
            if (viewIndx == 0)
            {
                btnEdit.Visible = false;
               // btnSave.Visible = false;
                btnDelete.Visible = false;
                txtMenuName.Text = "";
                txtMenuURL.Text = "";
                txtMenuOrder.Text = "";
                rbtMenuStatus.Text = "";
                ddlMenuPID.Focus();
                //ddlFinName.SelectedIndex = 0;
                grvMenuConfig.Enabled = true;
                grvMenuConfig.SelectedIndex = -1;
                ViewState["Save_Flag"] = "1";
            }
            if (viewIndx == 1)
            {
                //btnEditCur.Enabled = false;
            }
        }
        protected void ddlMenuPID_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (ddlMenuPID.SelectedValue != "0")
            {
                grvMenuConfig.Enabled = true;
                grvMenuConfig.SelectedIndex = -1;

            }
            grvMenuConfig.Visible = true;
            objCur.GridPopulation(grvMenuConfig, ddlMenuPID.SelectedValue);
        }

        private void ShowMsg(string Msg)
        {
            lblMsg.Visible = true;
            if (Msg.Contains("^")) { lblMsg.ForeColor = System.Drawing.Color.Red; }
            else
            {
                lblMsg.ForeColor = System.Drawing.Color.Green;
                lblMsg.Text = Msg.ToString().Replace("^", "");
            }
        }
       

        public void ClearAll()
        {
            ddlMenuPID.ClearSelection();
            rbtMenuStatus.ClearSelection();
            txtMenuName.Text = string.Empty;
            txtMenuDescription.Text = string.Empty;
            txtMenuURL.Text = string.Empty;
            txtMenuOrder.Text = string.Empty;
           //rbtMenuStatus.Text = string.Empty;
           grvMenuConfig.SelectedIndex = -1;
           grvMenuConfig.Enabled = true;
            ViewState["Save_Flag"] = "1";
            txtMenuName.ReadOnly = true;
            txtMenuDescription.ReadOnly = true;
            txtMenuURL.ReadOnly = true;
            txtMenuOrder.ReadOnly = true;
            
   
        }
        void lockTextBoxes()
        {
          
                ddlMenuPID.Enabled = false;
                btnNew.Visible = true;
                btnEdit.Visible = false;
                btnCancel.Visible = true;
                btnDelete.Visible = false;
               // btnSave.Visible = false;
                txtMenuName.Enabled = false;
                txtMenuDescription.Enabled = false;
                txtMenuURL.Enabled = false;
                txtMenuOrder.Enabled = false;
                rbtMenuStatus.Enabled = false;
               
        }
        void unlockTextBoxes()
        {
            ddlMenuPID.Enabled = true;
            txtMenuName.Enabled = true;
            txtMenuDescription.Enabled = true;
            txtMenuURL.Enabled = true;
            txtMenuOrder.Enabled = true;
            rbtMenuStatus.Enabled = true;
        }

        protected void btnCancelCur_Click(object sender, EventArgs e)
        {
            ClearAll();
            btnEdit.Visible = false;
            btnDelete.Visible = false;
            //btnSaveCur.Visible = false;
            ddlMenuPID.Enabled = false;
            ddlMenuPID.Focus();
            ddlMenuPID.SelectedValue = "0";
         
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            ClearAll();
            unlockTextBoxes();
            ddlMenuPID.Enabled = true;
            //txtCurCode.Focus();
            grvMenuConfig.Enabled = true;
         //   txtMenuOrder.Visible = true;
              
            btnNew.Visible = false;
            btnEdit.Visible = false;
            //btnSave.Visible = true;
            btnCancel.Visible = true;
            btnDelete.Visible = false;
            txtMenuOrder.ReadOnly = false;
            txtMenuName.ReadOnly = false;
            txtMenuDescription.ReadOnly = false;
            txtMenuURL.ReadOnly = false;
         
            ViewState["Save_Flag"] = "Insert";
            //btnSave.Text = "Save";
        }

        protected void grvMenuConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
                {
                   e.Row.Cells[7].Text = "Select For Edit/Delete";
                }
            

        }

     
    }
}