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
    public partial class Config_Hardware : System.Web.UI.Page
    {
        BL_Config_Hardware objHardwareConfig = new BL_Config_Hardware();
        Recon_Common.Login objLog = new Recon_Common.Login(HttpContext.Current.Session);
        public string Screen_Name = "Hardware Configuration";
        public string beforeLoginLog = string.Empty;
        public static bool EditFlag;
        string Msg = string.Empty;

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
                    //btnEdit.Visible = false;
                    btnSave.Enabled = true;
                    EditFlag = false;
                    objHardwareConfig.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "General Configuration", "GenConfig:-General Configuration Screen");
                    //check = true;
                    _hardwareConfig=objHardwareConfig.GetGeneralConfig();
                    ShowDetails();
                    ReadOnlyTrue();
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objHardwareConfig.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
            
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                objHardwareConfig.Write("FirstLog:- SQL Connection Open", Session["LogFileName"].ToString());

                BL_Config_Hardware.HardwareConfig _temp_HardwareConfig = new BL_Config_Hardware.HardwareConfig();
                _temp_HardwareConfig.Extract_Thread_Count = Convert.ToInt32(txtXtractThreadCount.Text.Trim());
                _temp_HardwareConfig.Extract_File_Write_Count = Convert.ToInt32(txtXtractFWrite.Text.Trim());
                _temp_HardwareConfig.Upload_Thread_Count = Convert.ToInt32(txtUpldThreadCount.Text.Trim());
                _temp_HardwareConfig.Upload_Bulk_Insert_Count = Convert.ToInt32(txtUpldBulkInsert.Text.Trim());
                _temp_HardwareConfig.Extract_Method = xtractMethod.SelectedValue;
                _temp_HardwareConfig.Upload_Method = upldMethod.SelectedValue;
                Msg=objHardwareConfig.SaveGeneralConfig(_temp_HardwareConfig);

                if (Msg != "")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + Msg + "');", true);
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Error occurred while updating configuration!');", true);
                }
                objLog.PopulateLength(Screen_Name,beforeLoginLog);
                ReadOnlyTrue();
            }

            catch (Exception ex)
            {
                objHardwareConfig.Write("GenConfig:- Exception: " + ex.Message + "", Session["LogFileName"].ToString());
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
                objHardwareConfig.Write("GenConfig:- Oracle Connection Open", Session["LogFileName"].ToString());
                //Clear();
                Response.Redirect("Recon.aspx", false);
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objHardwareConfig.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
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
            txtXtractThreadCount.Text = _hardwareConfig.Extract_Thread_Count.ToString();
            txtXtractFWrite.Text = _hardwareConfig.Extract_File_Write_Count.ToString();
            txtUpldThreadCount.Text = _hardwareConfig.Upload_Thread_Count.ToString();
            txtUpldBulkInsert.Text = _hardwareConfig.Upload_Bulk_Insert_Count.ToString();
            xtractMethod.SelectedValue = _hardwareConfig.Extract_Method.ToString();
            upldMethod.SelectedValue = _hardwareConfig.Upload_Method.ToString();
        }
        public void ReadOnlyFalse()
        {
            txtXtractThreadCount.Enabled = true;
            txtXtractFWrite.Enabled = true;
            txtUpldThreadCount.Enabled = true;
            txtUpldBulkInsert.Enabled = true;
            xtractMethod.Enabled = true;
            upldMethod.Enabled = true;
            txtXtractThreadCount.ReadOnly = false;
            txtXtractFWrite.ReadOnly = false;
            txtUpldThreadCount.ReadOnly = false;
            txtUpldBulkInsert.ReadOnly = false;
            btnSave.Enabled = true;
        }
        public void ReadOnlyTrue()
        {
            txtXtractThreadCount.Enabled = false;
            btnSave.Enabled = false;
            txtXtractFWrite.Enabled = false;
            txtUpldThreadCount.Enabled = false;
            txtUpldBulkInsert.Enabled = false;
            xtractMethod.Enabled = false;
            upldMethod.Enabled = false;
            txtXtractThreadCount.ReadOnly = true;
            txtXtractFWrite.ReadOnly = true;
            txtUpldThreadCount.ReadOnly = true;
            txtUpldBulkInsert.ReadOnly = true;
        }
    }
}