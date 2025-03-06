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
    public partial class Config_FilenameBrowse : System.Web.UI.Page
    {
        BL_Config_FnameBrowse objFnameBrowseConfig = new BL_Config_FnameBrowse();
        Recon_Common.Login objLog = new Recon_Common.Login(HttpContext.Current.Session);
        public string Screen_Name = "Filename Browse Configuration";
        public string beforeLoginLog = string.Empty;
        public static bool EditFlag;
        string Msg = string.Empty;
        string pageState = "manage";

        /*
         *   manage (Cancel)  =>  New , Select (view)  LockControls()   
         *   new   =>  Save (manage), Cancel   UnlockControls()
         *   view  =>  Edit,  Cancel           LockControls()  
         *   edit  =>  Save (manage), Cancel  UnlockControls()
         * 
         */

        BL_Config_Hardware.HardwareConfig _hardwareConfig = new BL_Config_Hardware.HardwareConfig();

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
                    objFnameBrowseConfig.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "General Configuration", "GenConfig:-General Configuration Screen");
                    
                    objFnameBrowseConfig.PopulateFileNameConfig(grvFnameBrowseConfig);
                    pageState = "manage";
                    hfPageState.Value = "manage";
                    ControlTheControls();
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objFnameBrowseConfig.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
            
        }


        private void ControlTheControls()
        {
            switch (pageState)
            {
                case "manage":
                    btnNew.Visible = true;
                    btnSave.Visible = false;
                    btnCancel.Visible = false;
                    btnEdit.Visible = false;
                    LockControls();
                    grvFnameBrowseConfig.SelectedIndex = -1;
                    ClearFields();
                    break;
                case "new":
                    btnNew.Visible = false;
                    btnSave.Visible = true;
                    btnCancel.Visible = true;
                    btnEdit.Visible = false;
                    UnlockControls();
                    break;
                case "edit":
                    btnNew.Visible = false;
                    btnSave.Visible = true;
                    btnCancel.Visible = true;
                    btnEdit.Visible = false;
                    UnlockControls();
                    break;
                case "view":
                    btnNew.Visible = false;
                    btnSave.Visible = false;
                    btnCancel.Visible = true;
                    btnEdit.Visible = true;
                    LockControls();
                    break;
            }
        }


        protected void btnNew_Click(object sender, EventArgs e)
        {
            try
            {
                objFnameBrowseConfig.Write("FirstLog:- SQL Connection Open", Session["LogFileName"].ToString());

                pageState = "new";
                hfPageState.Value = "new";
                ControlTheControls();
                objLog.PopulateLength(Screen_Name,beforeLoginLog);
            }

            catch (Exception ex)
            {
                objFnameBrowseConfig.Write("GenConfig:- Exception: " + ex.Message + "", Session["LogFileName"].ToString());
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                objFnameBrowseConfig.Write("FirstLog:- SQL Connection Open", Session["LogFileName"].ToString());

                if (hfPageState.Value == "new")
                {
                    BL_Config_FnameBrowse.FnameBrowseConfig fNameBrowseConfig = new BL_Config_FnameBrowse.FnameBrowseConfig();
                    fNameBrowseConfig.FileName = txtFilename.Text;
                    fNameBrowseConfig.FileExtension = txtFileExt.Text;
                    fNameBrowseConfig.Status = fbStatus.SelectedValue;
                    Msg=objFnameBrowseConfig.SaveFileNameConfig(fNameBrowseConfig, hfPageState.Value);
                    if (Msg == "")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Error occurred! Failed to add');", true);
                    }
                    else
                    {
                        objFnameBrowseConfig.PopulateFileNameConfig(grvFnameBrowseConfig);
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Added successfully!');", true);
                    }
                }
                else if (hfPageState.Value == "edit")
                {
                    BL_Config_FnameBrowse.FnameBrowseConfig fNameBrowseConfig = new BL_Config_FnameBrowse.FnameBrowseConfig();
                    fNameBrowseConfig.FileName = txtFilename.Text;
                    fNameBrowseConfig.FileExtension = txtFileExt.Text;
                    fNameBrowseConfig.Status = fbStatus.SelectedValue;
                    fNameBrowseConfig.fnb_id = hfSelectedId.Value;
                    objFnameBrowseConfig.SaveFileNameConfig(fNameBrowseConfig, hfPageState.Value);
                    Msg = objFnameBrowseConfig.SaveFileNameConfig(fNameBrowseConfig, hfPageState.Value);
                    if (Msg == "")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Error occurred! Failed to update');", true);
                    }
                    else
                    {
                        objFnameBrowseConfig.PopulateFileNameConfig(grvFnameBrowseConfig);
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Updated successfully!');", true);
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Error occurred!');", true);
                }

                pageState = "manage";
                hfPageState.Value = "manage";
                ControlTheControls();
            }

            catch (Exception ex)
            {
                objFnameBrowseConfig.Write("GenConfig:- Exception: " + ex.Message + "", Session["LogFileName"].ToString());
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
                objFnameBrowseConfig.Write("GenConfig:- Oracle Connection Open", Session["LogFileName"].ToString());
                if (hfPageState.Value=="new")
                {
                    pageState = "manage";
                    hfPageState.Value = "manage";
                    ControlTheControls();
                }
                else if (hfPageState.Value == "edit")
                {
                    pageState = "view";
                    hfPageState.Value = "view";
                    ControlTheControls();
                }
                else if (hfPageState.Value == "view")
                {
                    pageState = "manage";
                    hfPageState.Value = "manage";
                    ControlTheControls();
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objFnameBrowseConfig.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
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
                pageState = "edit";
                hfPageState.Value = "edit";
                ControlTheControls();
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

        public void UnlockControls()
        {
            txtFilename.Enabled = true;
            txtFilename.ReadOnly = false;
            txtFileExt.Enabled = true;
            txtFileExt.ReadOnly = false;
            fbStatus.Enabled = true;
        }

        public void LockControls()
        {
            txtFilename.Enabled = false;
            txtFilename.ReadOnly = true;
            txtFileExt.Enabled = false;
            txtFileExt.ReadOnly = true;
            fbStatus.Enabled = false;
        }

        public void ClearFields()
        {
            txtFilename.Text = "";
            txtFileExt.Text = "";
            fbStatus.SelectedIndex = 0;
        }


        protected void grvMenuConfig_SelectedIndexChanged(object sender, EventArgs e)
        {

            try
            {
                pageState = "view";
                hfPageState.Value = "view";
                ControlTheControls();
                hfSelectedId.Value = grvFnameBrowseConfig.SelectedRow.Cells[0].Text.Replace("&nbsp;", "");
                txtFilename.Text = grvFnameBrowseConfig.SelectedRow.Cells[1].Text.Replace("&nbsp;", "");
                txtFileExt.Text = grvFnameBrowseConfig.SelectedRow.Cells[2].Text.Replace("&nbsp;", "");
                fbStatus.ClearSelection();
                fbStatus.SelectedValue = grvFnameBrowseConfig.SelectedRow.Cells[3].Text.Replace("&nbsp;", "");
            }

            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }


        protected void grvMenuConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[4].Text = "Select For Edit";
            }
        }

    }
}