using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.OracleClient;
namespace StarRecon
{
    public partial class Config_Purge : System.Web.UI.Page
    {
        BL_Config_Purging ObjPurging = new BL_Config_Purging();
        public string ScreenName = "Purging Configuration";
        string Msg = string.Empty;
        string ApproveRejectStatus = string.Empty;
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
                btnSave.Attributes.Add("onclick", "return confirm('Are You Sure Do You want to SAVE?');");
                ObjPurging.Write("PurgeConfig:- Sql Connection Open", Session["LogFileName"].ToString());
                if (!IsPostBack)
                {
                    string group_type = string.Empty;
                    ObjPurging.BindFinancial(ddlFinName, ScreenName, true);
                    ObjPurging.GridPopulation(grvPurgeConfig, HttpContext.Current.Session["FinID"].ToString());
                    btnEdit.Enabled = true;
                    btnSave.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjPurging.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
            finally
            {
                ObjPurging.Write("PurgeConfig:- Sql Connection Closed", Session["LogFileName"].ToString());
                ObjPurging.Write("PurgeConfig:-GENERAL CONFIGURATION PAGE LOADING FINISHED", Session["LogFileName"].ToString());
            }
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                //ObjPurging.Write(Session.SessionID + " --> This Session ID has Expired Now Changing the Status", Request.PhysicalApplicationPath + "Log\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy~") + "B4Logon.txt");
                //us.UpdateUserStatus(Session.SessionID);
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            unlockTextBoxes();
            //ddlEntityName.Items.Insert(0, "--Select--");
            ddlEntityName.Enabled = true;
            ObjPurging.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            btnEdit.Enabled = false;
            btnEdit.Visible = false;
            btnSave.Enabled = true;
            btnSave.Visible = true;
            ViewState["Save_FlagFin"] = 1;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            string Msg = string.Empty;

            try
            {
                int Save_FlagFin = 0;

                Save_FlagFin = Convert.ToInt32(ViewState["Save_FlagFin"].ToString());

                if (Save_FlagFin == 1)
                {
                    ObjPurging.AuditTrail("Config_PurgingConfiguration.aspx", "Save Button checkGroupConfig() Function Start for Insert");
                    if (!ObjPurging.CheckPurgeInformation(ddlFinName.SelectedValue, ddlEntityName.SelectedValue))
                    {

                        ObjPurging.AuditTrail("Config_PurgingConfiguration.aspx", "Save Button ManipulateGroupConfiguration() Function Start for Insert");
                        Msg = ObjPurging.ManipulatePurgeingConfig(ddlFinName.SelectedValue, ddlEntityName.SelectedValue,txtPurgeMonth.Text, "Insert", string.Empty);
                        lblPurgeVal.Text = Msg;
                        ObjPurging.AuditTrail("Config_PurgingConfiguration.aspx", "Save Button ManipulateGroupConfiguration() Function End for Insert");
                        lockTextBoxes();
                        clearAll();
                    }
                    else
                    {
                        lblPurgeVal.Text = "Purging details is already Exists";
                    }
                }
                if (Save_FlagFin == 2)
                {
                    ObjPurging.AuditTrail("Config_PurgingConfiguration.aspx", "Save Button checkGroupConfig() Function Start  for Update");
                    if (!ObjPurging.CheckPurgeInformation(ddlFinName.SelectedValue, ddlEntityName.SelectedValue))
                    {
                        ObjPurging.AuditTrail("Config_PurgingConfiguration.aspx", "Save Button ManipulateGroupConfiguration() Function Start for Update");
                        Msg = ObjPurging.ManipulatePurgeingConfig(ddlFinName.SelectedValue, ddlEntityName.SelectedValue,txtPurgeMonth.Text, "Update", ViewState["KeyValue"].ToString());
                        lblPurgeVal.Text = Msg;
                        ObjPurging.AuditTrail("Config_PurgingConfiguration.aspx", "Save Button ManipulateGroupConfiguration() Function Start for Update");
                        lockTextBoxes();
                        clearAll();
                    }
                    else
                    {
                        lblPurgeVal.Text = "Purging details is already Exists";
                    }
                }
                ObjPurging.GridPopulation(grvPurgeConfig, HttpContext.Current.Session["FinID"].ToString());

            }
            catch (Exception ex)
            {
                ObjPurging.Write(ex.Message.ToString(), Session["LogFileName"].ToString());
                ObjPurging.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ObjPurging.GetScreenID("Upload.aspx"), "ER1");
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + ex.Message + "');", true);
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ObjPurging.AuditTrail("Config_PurgingConfiguration.aspx", "Cancel Button ClearAll Function Start");
            clearAll();
            lockTextBoxes();
            btnEdit.Enabled = true;
            btnSave.Enabled = false;
            ObjPurging.AuditTrail("Config_PurgingConfiguration.aspx", "Cancel Button ClearAll Function End");
            ObjPurging.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());
        }
        public void clearAll()
        {
            lockTextBoxes();
            ObjPurging.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());


            btnEdit.Visible = false;
            btnSave.Visible = false;          
            txtPurgeMonth.Text = "";
            ddlFinName.SelectedIndex = -1;
            ddlEntityName.SelectedIndex = -1;
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        protected void ddlEntityName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((ddlFinName.SelectedValue == "") || (ddlEntityName.SelectedValue == ""))
            {               
                txtPurgeMonth.Text = "0";
                txtPurgeMonth.Enabled = true;
                return;
            }
            selectData();           
            txtPurgeMonth.Enabled = true;           

        }
        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((ddlFinName.SelectedValue != "0"))
                ObjPurging.BindEntity(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
            ddlEntityName.Enabled = true;
        }
        void selectData()
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDataReader drVal = ObjPurging.Oracle_DisplayPurgeInfo(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, ScreenName);
                    if (drVal.Read())
                    {                       
                        txtPurgeMonth.Text = drVal["PURGE_LIMIT"].ToString();
                    }
                    else
                    {                       
                        txtPurgeMonth.Text = "0";
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Purging Detail is not configured...!');", true);
                        ViewState["Save_FlagFin"] = 1;
                    }
                    drVal.Dispose();
                    drVal.Close();
                    btnSave.Enabled = true;
                }
                else
                {
                    SqlDataReader drVal = ObjPurging.DisplayPurgeInfo(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, ScreenName);
                    if (drVal.Read())
                    {                       
                        txtPurgeMonth.Text = drVal["PURGE_LIMIT"].ToString();
                    }
                    else
                    {
                        txtPurgeMonth.Text = "0";
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Purging Detail is not configured...!');", true);
                    }
                    drVal.Dispose();
                    drVal.Close();
                }
            }
            catch (Exception ex)
            {
                ObjPurging.Write(ex.Message.ToString(), Session["LogFileName"].ToString());
                ObjPurging.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ObjPurging.GetScreenID("Upload.aspx"), "ER1");
            }
        }
        void lockTextBoxes()
        {
            txtPurgeMonth.ReadOnly = true;
            txtPurgeMonth.Enabled = false;
            //ddlFinName.SelectedValue = "0";
            //if (HttpContext.Current.Session["PFinId"].ToString() == "")
            //    ddlFinName.Enabled = true;
            //else
            //    ddlFinName.Enabled = true;
            ddlFinName.Enabled = false;
            ddlEntityName.Enabled = false;
        }
        void unlockTextBoxes()
        {
            txtPurgeMonth.ReadOnly = false;
            txtPurgeMonth.Enabled = true;
            //ddlEntityName.Enabled = true;
            ddlFinName.Enabled = true;
        }
        protected void grvPurgeConfig_SelectedIndexChanged(object sender, EventArgs e)
        {
            string getFinID = "";
            getFinID = Session["FinID"].ToString();
            ObjPurging.AuditTrail("Config_PurgingConfiguration.aspx", "Cancel Button lockTextBoxes() Function Start");
            lockTextBoxes();

            //btnNew.Visible = false;
            btnEdit.Visible = true;
            btnEdit.Enabled = true;
            btnSave.Visible = false;
            //btnDelete.Visible = true;
         
            ddlFinName.ClearSelection();
            ddlFinName.Items.FindByText(grvPurgeConfig.Rows[grvPurgeConfig.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
            ObjPurging.BindEntity(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
            ddlEntityName.Items.FindByText(grvPurgeConfig.Rows[grvPurgeConfig.SelectedIndex].Cells[1].Text).Selected = true;
            //ddlEntityName.Items.FindByText(grvPurgeConfig.Rows[grvPurgeConfig.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "")).Selected = true;
            txtPurgeMonth.Text = grvPurgeConfig.Rows[grvPurgeConfig.SelectedIndex].Cells[4].Text;
            ViewState["KeyValue"] = grvPurgeConfig.Rows[grvPurgeConfig.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
        }
   
    }
}