using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_TaskOperations;
using System.Data.OracleClient;


namespace StarRecon
{
    public partial class Purging : System.Web.UI.Page
    {
        BL_Task_Purge ObjPurge = new BL_Task_Purge();
        public string ScreenName = "Purging";
        string SourceTxtPath = string.Empty;
        string SourceDmpPath = string.Empty;
        string source_path = string.Empty;
        string Count = string.Empty;
        string[] tbl_names_split;
        string dt_date = Microsoft.VisualBasic.Strings.Format(DateTime.Now, "ddMMyy");
        protected void Page_Load(object sender, EventArgs e)
        {

            if (Session["UserName"] == null)
            {
                Server.Transfer("Default.aspx");
            }
            try
            {
                ObjPurge.Write("Purging:- Sql Connection Open", Session["LogFileName"].ToString());
                ObjPurge.createDirectory(new string[] { "Purging" }, "Files");
                ObjPurge.createDirectory(new string[] { "Text_File" }, @"Files\Purging");
                ObjPurge.createDirectory(new string[] { dt_date }, @"Files\Purging\Text_File");
                SourceTxtPath = Server.MapPath(@"Files\Purging\Text_File\" + dt_date);

                if (!IsPostBack)
                {
                    ObjPurge.Write("Purging Screen", Session["LogFileName"].ToString());
                    ObjPurge.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Purging", "Purging Screen");
                    ObjPurge.BindFinancial(ddlFinName, ScreenName, true);
                    ObjPurge.BindEntity(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
                    chkTables.Enabled = false;
                    btnPurge.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjPurge.Write("Purging:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void chkTables_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnPurge_Click(object sender, EventArgs e)
        {
            string Tbl_names = "";           
            string backupMode = "";
            string File_Name = string.Empty;
            try
            {
                OracleDataReader Drval = ObjPurge.Oracle_FetchPurgeInfo(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, ScreenName);

                if (Drval.Read())
                {
                    backupMode = "TABLES";
                }
                Drval.Dispose();
                Drval.Close();


                Tbl_names = findFinEntityTables(ddlFinName.SelectedValue, ddlEntityName.SelectedItem.Text);
                if (!string.IsNullOrEmpty(Tbl_names))
                {
                    if (Tbl_names.Trim().Contains(","))
                    {
                        tbl_names_split = Tbl_names.Trim().Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    }
                    else
                    {
                        Tbl_names = "," + Tbl_names;
                        tbl_names_split = Tbl_names.Trim().Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    }
                }
                else
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please select check box');", true);

                //OracleDataReader drVal = ObjPurge.Oracle_FetchPurgeInfo(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, ScreenName);
                //if (drVal.Read())
                //{
                //    if (drVal["PURGE_LIMIT"].ToString() != "0") //PURGE CONFIGURATION IS 0 THEN ENALE THE DATE FOR PURGING
                //    {
                //        txtPurgeDate.Text = "";
                //    }
                //}
                //else
                //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Configure Purge.');", true);
                if (backupMode.Trim().ToUpper() == "TABLES")
                {                   
                    //TableBackup(tbl_names_split);
                    Count = ObjPurge.PurgeData(tbl_names_split, ddlEntityName.SelectedItem.Text, source_path, Convert.ToDateTime(txtPurgeDate.Text.Trim()), dt_date, Session["UserName"].ToString().Trim(), "TABLE", ScreenName,txtMonth.Text,ddlDeviceType.SelectedValue);
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Purging Table Process Completed Successfully !!!" + Count + " Rows Affected');", true);
                }
                else if (backupMode.Trim().ToUpper() == "TEXTFILES")
                {
                    source_path = SourceTxtPath + "\\" + Session["UserName"].ToString().ToUpper() + dt_date + ".txt";
                    Count = ObjPurge.PurgeData(tbl_names_split, ddlEntityName.SelectedItem.Text, source_path, Convert.ToDateTime(txtPurgeDate.Text.Trim()), dt_date, Session["UserName"].ToString().Trim(), "TEXTFILES", ScreenName,txtMonth.Text,ddlDeviceType.SelectedValue);
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Purging Textfile Process Completed Successfully !!!" + Count + " Rows Affected');", true);
                }
                else if (backupMode.Trim().ToUpper() == "DUMP")
                {
                    File_Name = Session["UserName"].ToString().ToUpper() + "_";
                    Count = ObjPurge.PurgeData(tbl_names_split, ddlEntityName.SelectedItem.Text, File_Name, Convert.ToDateTime(txtPurgeDate.Text.Trim()), dt_date, Session["UserName"].ToString().Trim(), "DUMP", ScreenName,txtMonth.Text,ddlDeviceType.SelectedValue);
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Purging Dump Process Completed Successfully!!');", true);
                }

            }
            catch (Exception ex)
            {
                ObjPurge.Write("Error Catched: On ddlFinNameInt_SelectedIndexChanged,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                ObjPurge.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Financial Details", ex.Message.ToString());
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ddlFinName.SelectedIndex = 0;
            ddlEntityName.SelectedIndex = 0;
            txtPurgeDate.Text = "";
            chkTables.SelectedValue = "0";
        }

        protected void ddlEntityName_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (ddlEntityName.SelectedValue != "--Select--")
                {
                    OracleDataReader drVal = ObjPurge.Oracle_FetchPurgeInfo(ddlFinName.SelectedValue, ddlEntityName.SelectedValue, ScreenName);
                    if (drVal.Read())
                    {
                        if (drVal["PURGE_LIMIT"].ToString() != "0") //PURGE CONFIGURATION IS 0 THEN ENALE THE DATE FOR PURGING
                        {
                           txtMonth.Text = drVal["PURGE_LIMIT"].ToString();
                        }
                        else if (drVal["PURGE_OPTION"].ToString() == "DUMP")
                        {
                            chkTables.Enabled = false;
                        }
                    }
                    else
                    {
                        txtPurgeDate.Text = "";
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Purging is not Configured for this Entity....!!!');", true);
                        chkTables.Enabled = false;
                        btnPurge.Enabled = false;
                    }

                    drVal.Dispose();
                    drVal.Close();
                    chkTables.Enabled = true;
                    btnPurge.Enabled = true;
                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        private void writeFile(string extractLine, string outFileName, string outFilePath)
        {
            //WRITING THE EXTRACTED LINES
            StreamWriter swExtractFile;
            if (File.Exists(Request.PhysicalApplicationPath + outFilePath + outFileName))
            {
                swExtractFile = File.AppendText(Request.PhysicalApplicationPath + outFilePath + outFileName);
            }
            else
            {
                swExtractFile = File.CreateText(Request.PhysicalApplicationPath + outFilePath + outFileName);
            }
            swExtractFile.WriteLine(extractLine);
            swExtractFile.Close();
        }

        private void createDirec(string folderName)
        {
            DirectoryInfo createFolder = new DirectoryInfo(Request.PhysicalApplicationPath + folderName.Trim());
            if (createFolder.Exists == false)
            {
                createFolder.Create();
            }
        }

        private string findFinEntityTables(string fin_id,string entity_name)
        {
            string tblList = "";
            for (int cntTableList = 0; cntTableList < chkTables.Items.Count; cntTableList++)
            {
                //USER ACTIVITY 
                //if ((cntTableList == 0) && (chkTables.Items[cntTableList].Selected == true))
                //{
                //    tblList = tblList + "," + "RECON_AUDIT_TRAIL";
                //}
                ////PENDING
                //else if ((cntTableList == 1) && (chkTables.Items[cntTableList].Selected == true))
                //{
                //    if (entity_name.Trim().ToUpper() == "SWITCH")
                //    {
                //        tblList = tblList + "," + "RECON_SWITCH_PENDING_" + fin_id.Trim();
                //    }
                //    else if (entity_name.Trim().ToUpper() == "HOST")
                //    {
                //        tblList = tblList + "," + "RECON_HOST_PENDING_" + fin_id.Trim();
                //    }
                //    else if ((entity_name.Trim().ToUpper().Contains("ATM")) || (entity_name.Trim().ToUpper().Contains("EJ")))
                //    {
                //        tblList = tblList + "," + "RECON_ATM_PENDING_" + fin_id.Trim();
                //    }
                //    else
                //    {
                //        tblList = tblList + "," + "RECON_MEMBER_PENDING_" + fin_id.Trim();
                //    }
                //}
                ////MATCHED_TEMP
                //else if ((cntTableList == 2) && (chkTables.Items[cntTableList].Selected == true))
                //{
                //    if (entity_name.Trim().ToUpper() == "SWITCH")
                //    {
                //        tblList = tblList + "," + "RECON_SWITCH_MATCHED_TEMP_" + fin_id.Trim();
                //    }
                //    else if (entity_name.Trim().ToUpper() == "HOST")
                //    {
                //        tblList = tblList + "," + "RECON_HOST_MATCHED_TEMP_" + fin_id.Trim();
                //    }
                //    else if ((entity_name.Trim().ToUpper().Contains("ATM")) || (entity_name.Trim().ToUpper().Contains("EJ")))
                //    {
                //        tblList = tblList + "," + "RECON_ATM_MATCHED_TEMP_" + fin_id.Trim();
                //    }
                //    else
                //    {
                //        tblList = tblList + "," + "RECON_MEMBER_MATCHED_TEMP_" + fin_id.Trim();
                //    }
                //}
                ////MATCHED
                //else 
                if ((cntTableList == 0) && (chkTables.Items[cntTableList].Selected == true))
                {
                    if (entity_name.Trim().ToUpper() == "SWITCH")
                    {
                        tblList = tblList + "," + "RECON_SWITCH_MATCHED_" + fin_id.Trim();
                    }
                    else if (entity_name.Trim().ToUpper() == "HOST")
                    {
                        tblList = tblList + "," + "RECON_HOST_MATCHED_" + fin_id.Trim();
                    }
                    else if ((entity_name.Trim().ToUpper().Contains("ATM")) || (entity_name.Trim().ToUpper().Contains("EJ")))
                    {
                        tblList = tblList + "," + "RECON_ATM_MATCHED_" + fin_id.Trim();
                    }
                    else
                    {
                        tblList = tblList + "," + "RECON_MEMBER_MATCHED_" + fin_id.Trim();
                    }
                }
            }
            return tblList;
        }

        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((ddlFinName.SelectedValue != "0"))
                ObjPurge.BindEntity(ddlEntityName, ddlFinName.SelectedValue, ScreenName);
        }
    }
}