using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data.SqlClient;
using System.Data.OracleClient;
using System.Data;
using Recon_TaskOperations;
using Recon_Common;

namespace StarRecon
{
    public partial class GeneralConfig : System.Web.UI.Page
    {
        BL_Config_General ObjGenConfig = new BL_Config_General();
        Recon_Common.Login objLog = new Recon_Common.Login(HttpContext.Current.Session);
        public string Screen_Name = "Genral Configuration";
        public string beforeLoginLog = string.Empty;
        public static bool EditFlag;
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
                beforeLoginLog = Request.PhysicalApplicationPath + "Log\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy~") + "B4Logon.txt";
                btnSave.Attributes.Add("onclick", "return confirm('Are You Sure Do You want to SAVE?');");
                /******************************************************************************************************/
                /*                                    bind profilenames in dropdownlist                                  */
                /******************************************************************************************************/
                if (!IsPostBack)
                {
                    //btnEdit.Visible = false;
                    btnSave.Enabled = true;
                    EditFlag = false;
                    ObjGenConfig.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "General Configuration", "GenConfig:-General Configuration Screen");
                    //check = true;
                    ObjGenConfig.Bindvalues();
                    ObjGenConfig.User_GenerateValues("GeneralConfig");
                    ShowDetails();
                    ReadOnlyTrue();
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjGenConfig.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
            
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                ObjGenConfig.Write("FirstLog:- SQL Connection Open", Session["LogFileName"].ToString());
                if(!EditFlag)
                {
                    if (!ObjGenConfig.IsGeneralConfigExist())
                    {
                        if (ajaxTabContainer.ActiveTabIndex == 1)
                        {
                            Msg = ObjGenConfig.ManipulateGeneralUserConfigInsert(txtUNMinLen.Text.ToString().Trim(), txtUNMaxLen.Text.ToString().Trim(), txtNoRet.Text.ToString().Trim(), rbtUNChar.SelectedValue.Trim(), rbtUNNumber.SelectedValue.Trim(), rbtUNSplChar.SelectedValue.Trim(), "INSERT");
                        }
                        else
                        {
                            Msg = ObjGenConfig.ManipulateGeneralPasswdConfigInsert(txtPasswordrenewal.Text, rblcharacter.SelectedValue.ToString().Trim(), rblNumbers.SelectedValue.Trim(), rblSpecialCharacter.SelectedValue.Trim(), txtPasswordReminder.Text.ToString().Trim(), txtMinLen.Text.ToString().Trim(), txtMaxLen.Text.ToString().Trim(), "Insert");
                        }
                        ObjGenConfig.Write("password configuration added successfully", Session["LogFileName"].ToString());
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + Msg + "');", true);
                        ObjGenConfig.Write("User Management configuration added successfully", Session["LogFileName"].ToString());
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + Msg + "');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "Alert('User Already Configured');", true);
                        return;
                    }
                }
                else
                {
                    if (ajaxTabContainer.ActiveTabIndex == 0)
                    {

                        Msg = ObjGenConfig.ManipulateGeneralUserConfigUpdate(txtUNMinLen.Text,txtUNMaxLen.Text,txtNoRet.Text,rbtUNChar.SelectedValue.Trim(),rbtUNNumber.SelectedValue.Trim(), rbtUNSplChar.SelectedValue.Trim(),txtPasswordrenewal.Text, rblcharacter.SelectedValue.ToString().Trim(), rblNumbers.SelectedValue.Trim(), rblSpecialCharacter.SelectedValue.Trim(), txtPasswordReminder.Text.ToString().Trim(), txtMinLen.Text.ToString().Trim(), txtMaxLen.Text.ToString().Trim(), "UPDATE");
                    }
                    else  
                    {
                        Msg = ObjGenConfig.ManipulateGeneralUserConfigUpdate(txtUNMinLen.Text, txtUNMaxLen.Text, txtNoRet.Text, rbtUNChar.SelectedValue.Trim(), rbtUNNumber.SelectedValue.Trim(), rbtUNSplChar.SelectedValue.Trim(), txtPasswordrenewal.Text, rblcharacter.SelectedValue.ToString().Trim(), rblNumbers.SelectedValue.Trim(), rblSpecialCharacter.SelectedValue.Trim(), txtPasswordReminder.Text.ToString().Trim(), txtMinLen.Text.ToString().Trim(), txtMaxLen.Text.ToString().Trim(), "UPDATE");
                    }
                    ObjGenConfig.Write("password configuration added successfully", Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + Msg + "');", true);
                    ObjGenConfig.Write("User Management configuration added successfully", Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + Msg + "');", true);
                }
                objLog.PopulateLength(Screen_Name,beforeLoginLog);
                ReadOnlyTrue();
            }

            catch (Exception ex)
            {
                ObjGenConfig.Write("GenConfig:- Exception: " + ex.Message + "", Session["LogFileName"].ToString());
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + ex.Message.ToString() + "');", true);
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                ObjGenConfig.Write("GenConfig:- Oracle Connection Open", Session["LogFileName"].ToString());
                Clear();
                Response.Redirect("Recon.aspx", false);
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjGenConfig.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            EditFlag = true;
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                ReadOnlyFalse();
            }
            catch(Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        public void ShowDetails()
        {
            DataTable dt = ObjGenConfig.Bindvalues();
            if (dt.Rows.Count > 0)
            {
                txtPasswordrenewal.Text = dt.Rows[0][0].ToString();
                if (dt.Rows[0][1].ToString() != "")
                    rblcharacter.SelectedValue = dt.Rows[0][1].ToString().Trim();
                else
                    rblcharacter.Items[0].Selected = true;
                if (dt.Rows[0][2].ToString() != "")
                    rblNumbers.SelectedValue = dt.Rows[0][2].ToString().Trim();
                else
                    rblNumbers.Items[0].Selected = true;
                if (dt.Rows[0][3].ToString() != "")
                    rblSpecialCharacter.SelectedValue = dt.Rows[0][3].ToString().Trim();
                else
                    rblSpecialCharacter.Items[0].Selected = true;
                txtPasswordReminder.Text = dt.Rows[0][4].ToString().Trim();
                txtMinLen.Text = dt.Rows[0][5].ToString();
                txtMaxLen.Text = dt.Rows[0][6].ToString();
                txtUNMinLen.Text = dt.Rows[0][7].ToString();
                txtUNMaxLen.Text = dt.Rows[0][8].ToString();
                txtNoRet.Text = dt.Rows[0][9].ToString();
                if (dt.Rows[0][10].ToString() != "")
                    rbtUNChar.SelectedValue = dt.Rows[0][10].ToString().Trim();
                else
                    rbtUNChar.Items[0].Selected = true;
                if (dt.Rows[0][11].ToString() != "")
                    rbtUNNumber.SelectedValue = dt.Rows[0][11].ToString().Trim();
                else
                    rbtUNNumber.Items[0].Selected = true;
                if (dt.Rows[0][12].ToString() != "")
                    rbtUNSplChar.SelectedValue = dt.Rows[0][12].ToString().Trim();
                else
                    rbtUNSplChar.Items[0].Selected = true;
            }
        }
        public void ReadOnlyFalse()
        {
            txtUNMinLen.Enabled = true;
            txtUNMaxLen.Enabled = true;
            txtNoRet.Enabled = true;
            txtMaxLen.ReadOnly = false;
            txtMinLen.ReadOnly = false;
            txtPasswordReminder.ReadOnly = false;
            txtPasswordrenewal.ReadOnly = false;
            txtMaxLen.Enabled = true;
            txtMinLen.Enabled = true;
            txtPasswordReminder.Enabled = true;
            txtPasswordrenewal.Enabled = true;
            rblcharacter.Enabled = true;
            rblNumbers.Enabled = true;
            rblSpecialCharacter.Enabled = true;
            txtUNMinLen.ReadOnly = false;
            txtUNMaxLen.ReadOnly = false;
            txtNoRet.ReadOnly = false;
            rbtUNChar.Enabled = true;
            rbtUNNumber.Enabled = true;
            rbtUNSplChar.Enabled = true;
        }
        public void ReadOnlyTrue()
        {
            txtUNMinLen.Enabled = false;
            txtUNMaxLen.Enabled = false;
            txtNoRet.Enabled = false;
            txtUNMinLen.ReadOnly = true;
            txtUNMaxLen.ReadOnly = true;
            txtNoRet.ReadOnly = true;
            rbtUNChar.Enabled = false;
            rbtUNNumber.Enabled = false;
            rbtUNSplChar.Enabled = false;
            txtMaxLen.ReadOnly = true;
            txtMinLen.ReadOnly = true;
            txtPasswordReminder.ReadOnly = true;
            txtPasswordrenewal.ReadOnly = true;
            txtMaxLen.Enabled = false;
            txtMinLen.Enabled = false;
            txtPasswordReminder.Enabled = false;
            txtPasswordrenewal.Enabled = false;
            rblcharacter.Enabled = false;
            rblNumbers.Enabled = false;
            rblSpecialCharacter.Enabled = false;
        }
        public void Clear()
        {
            txtMinLen.Text =string.Empty;
            txtMaxLen.Text = string.Empty;
            txtPasswordReminder.Text = string.Empty;
            txtPasswordrenewal.Text = string.Empty;
            rblcharacter.Items[0].Selected = true;
            rblNumbers.Items[0].Selected = true;
            rblSpecialCharacter.Items[0].Selected = true;
            txtUNMinLen.Text = string.Empty;
            txtUNMaxLen.Text = string.Empty;
            txtNoRet.Text = string.Empty;
            rbtUNChar.Items[0].Selected = true;
            rbtUNNumber.Items[0].Selected = true;
            rbtUNSplChar.Items[0].Selected = true;
        }
    }
}