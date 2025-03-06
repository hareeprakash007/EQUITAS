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
using System.Net;
using Recon_Common;
using Recon_TaskOperations;

namespace StarRecon
{
    public partial class BulkUpload : System.Web.UI.Page
    {
        private static string BulkUploadProcessedFilePath = string.Empty;
        private static string BulkUploadRejectedFilePath = string.Empty;
        clsExtractANDUpload extractUpload = new clsExtractANDUpload();
        clsGetValues getValues = new clsGetValues();
        clsMsgBoxConfigcs msgConfig = new clsMsgBoxConfigcs();
        ActivityLog activityLog = new ActivityLog();
        
        clsUpload upload = new clsUpload();
        Database db = new Database();
        ValidationHandling validate = new ValidationHandling();

        //private static string UploadFilesPath = "Files\\BulkUpload\\Upload\\Files\\";
        //private static string UploadProcessFilesPath = "Files\\BulkUpload\\Upload\\ProcessedFiles\\";
        //private static string UploadBadFilesPath = "Files\\BulkUpload\\Upload\\BadFile\\";


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DefaultPath.Enabled = false;
                Browse.Enabled = false;
                FUExtraction.Enabled = false;
                txtPath.Enabled = false;
                BulkUploadProcessedFilePath = Server.MapPath("Files\\BulkUpload\\Upload\\ProcessedFiles");
                BulkUploadRejectedFilePath = Server.MapPath("Files\\BulkUpload\\Upload\\RejectedFiles");
                PopulateFiles(Server.MapPath("Files\\BulkUpload\\Upload\\Files"), chkExtractFiles);
                LoadUploadedFiles(gvExtractProcessedFiles, BulkUploadProcessedFilePath, lblTotalSizeProcFiles);
                LoadUploadedFiles(gvRejectedFiles, BulkUploadRejectedFilePath, lblTotalSizeRejFiles);
            }
        }
        private void PopulateFiles(string DirectoryPath, CheckBoxList cbl)
        {
            if (Directory.Exists(DirectoryPath))
            {
                DirectoryInfo DirInfo = new DirectoryInfo(DirectoryPath);
                FileInfo[] FileInfo = DirInfo.GetFiles();
                if (FileInfo.Length > 0)
                {
                    foreach (FileInfo Files in FileInfo)
                    {
                        cbl.Items.Add(new ListItem(Files.Name));
                    }
                }
            }
        }
        public DataTable GetFilesInDirectory(string sourcePath)
        {
            System.Data.DataTable dtFiles = new System.Data.DataTable();
            if ((Directory.Exists(sourcePath)))
            {
                dtFiles.Columns.Add(new System.Data.DataColumn("Name"));
                dtFiles.Columns.Add(new System.Data.DataColumn("Size"));
                dtFiles.Columns["Size"].DataType = typeof(double);
                dtFiles.Columns.Add(new System.Data.DataColumn("ConvertedSize"));
                DirectoryInfo dir = new DirectoryInfo(sourcePath);
                foreach (FileInfo files in dir.GetFiles("*.*"))
                {
                    System.Data.DataRow drFile = dtFiles.NewRow();
                    drFile["Name"] = files.Name;
                    drFile["Size"] = files.Length;
                    drFile["ConvertedSize"] = CalculateFileSize(files.Length);
                    dtFiles.Rows.Add(drFile);
                }
            }
            return dtFiles;
        }
        public void LoadUploadedFiles(GridView gv, string Path, Label lbl)
        {
            DataTable dtFiles = GetFilesInDirectory(Path);
            gv.DataSource = dtFiles;
            gv.DataBind();
            if (dtFiles != null && dtFiles.Rows.Count > 0)
            {
                double totalSize = Convert.ToDouble(dtFiles.Compute("SUM(Size)", ""));
                if (totalSize > 0) lbl.Text = CalculateFileSize(totalSize);
            }
        }
        public string CalculateFileSize(double FileInBytes)
        {
            string strSize = "00";
            if (FileInBytes < 1024)
                strSize = FileInBytes + " B";//Byte
            else if (FileInBytes > 1024 & FileInBytes < 1048576)
                strSize = Math.Round((FileInBytes / 1024), 2) + " KB";//Kilobyte
            else if (FileInBytes > 1048576 & FileInBytes < 107341824)
                strSize = Math.Round((FileInBytes / 1024) / 1024, 2) + " MB";//Megabyte
            else if (FileInBytes > 107341824 & FileInBytes < 1099511627776)
                strSize = Math.Round(((FileInBytes / 1024) / 1024) / 1024, 2) + " GB";//Gigabyte
            else
                strSize = Math.Round((((FileInBytes / 1024) / 1024) / 1024) / 1024, 2) + " TB";//Terabyte
            return strSize;
        }
        public string DeleteFile(string FileName, string path)
        {
            string strMessage = "";
            try
            {
                string strPath = Path.Combine(path, FileName);
                if (File.Exists(strPath))
                {
                    File.Delete(strPath);
                    strMessage = "File Deleted";
                }
                else
                    strMessage = "File Not Found";
            }
            catch (Exception ex)
            {
                strMessage = ex.Message;
            }
            return strMessage;
        }
        protected void gvExtractProcessedFiles_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "deleteFile":
                    DeleteFile(e.CommandArgument.ToString(), BulkUploadProcessedFilePath);
                    LoadUploadedFiles(gvExtractProcessedFiles, BulkUploadProcessedFilePath, lblTotalSizeProcFiles);
                    break;
                case "downloadFile":
                    ScriptManager.RegisterStartupScript(this, GetType(), "show alert", "windowopen('" + e.CommandArgument.ToString() + "');", true);
                    //string filePath = Path.Combine(ExtractProcessedFilePath, e.CommandArgument.ToString());
                    // DownloadFile(filePath);
                    break;
            }
        }
        public void DownloadFile(string filePath)
        {
            if (File.Exists(filePath))
            {
                string strFileName = Path.GetFileName(filePath).Replace(" ", "%20");
                Response.ContentType = "application/octet-stream";
                Response.AddHeader("Content-Disposition", "attachment; filename=" + strFileName);
                Response.Clear();
                Response.WriteFile(filePath);
                // Response.End();
            }
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
        }
        protected void chkFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
        protected void btnBrowseLoad_OnClick(object sender, EventArgs e)
        {
            if (FUExtraction.HasFile)
            {
                HttpFileCollection hfc = Request.Files;
                if (hfc.Count > 0)
                {
                    DataTable dt = new DataTable();
                    db.SqlConnectionOpen();
                    //db.SqlFillDataSet("select FILE_EXTRACT_CHK_VALUE from RECON_ENTITY_FILE_CONFIG where FIN_ID='" + Session["FinId"] + "'");
                    db.SqlFillDataSet("select BULK_UPLOAD_FILE_EXTRACT_VALUE from RECON_BULKUPLOAD_FILENAME_CONFIG where FIN_ID='" + Session["FinId"] + "'");
                    dt = db.SqlDS.Tables[0];
                    db.SqlConnectionClose();

                    string InvalidFiles = string.Empty;
                    for (int i = 0; i <= hfc.Count - 1; i++)
                    {
                        HttpPostedFile hpf = hfc[i];
                        int j = 0;
                        foreach (DataRow dr in dt.Rows)
                        {
                            j++;
                            if (hpf.FileName.Length >= dr[0].ToString().Length)
                            {
                                string fn = hpf.FileName.Substring(0, dr[0].ToString().Length);
                                if (fn == dr[0].ToString())
                                {
                                    if (!File.Exists(Server.MapPath("Files\\BulkUpload\\Upload\\Files\\") + Path.GetFileName(hpf.FileName)))
                                    {
                                        hpf.SaveAs(Server.MapPath("Files\\BulkUpload\\Upload\\Files\\") + Path.GetFileName(hpf.FileName));
                                        chkExtractFiles.Items.Add(new ListItem(hpf.FileName));
                                    }
                                }
                                else
                                {
                                    if (j == 1)
                                        InvalidFiles = InvalidFiles + "," + fn;
                                }
                            }
                        }
                    }
                    if (InvalidFiles != "")
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "show alert", "alert('File doesnt Match ->" + InvalidFiles + "');", true);
                }
            }
            DefaultPath.Enabled = true;
            Browse.Enabled = true;
        }
        protected void gvRejectedFiles_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "deleteFile":
                    DeleteFile(e.CommandArgument.ToString(), BulkUploadRejectedFilePath);
                    LoadUploadedFiles(gvRejectedFiles, BulkUploadRejectedFilePath, lblTotalSizeRejFiles);
                    break;
                case "downloadFile":
                    string filePath = Path.Combine(BulkUploadRejectedFilePath, e.CommandArgument.ToString());
                    DownloadFile(filePath);
                    break;
            }
        }
        private void BindGrid(int ProcessType)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            String Qry = string.Empty;
            if (ProcessType == 1)
                Qry = "Select b.entity_name AS Entity_Name,a.fname AS File_Name,A.Total_Rec_Count AS Total_Record_Count,A.Extract_Rec_Count AS Extract_Record_Count,A.Reject_Rec_Count AS Rejected_Record_Count,Upload_FName AS Upload_FileName,FDATE AS File_Date,EXTRACTDATE AS Extract_Date From recon_extractinfo A INNER JOIN recon_entity B ON a.fin_id=b.fin_id AND a.entity_id=b.entity_id WHERE A.Fin_Id='" + Session["FinId"] + "' AND A.EXTRACTDATE='" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") + "' ORDER BY FNAME";
            else
                Qry = "Select b.entity_name AS Entity_Name,a.fname AS File_Name,FDATE AS File_Date,A.Total_Rec_Count AS Total_Record_Count,A.Upload_Rec_Count AS Upload_Record_Count,A.Reject_Rec_Count AS Rejected_Record_Count From recon_Uploadinfo A INNER JOIN recon_entity B ON a.fin_id=b.fin_id AND a.entity_id=b.entity_id WHERE A.Fin_Id='" + Session["FinId"] + "' AND A.UPLOADDATE='" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") + "' ORDER BY FNAME";
            DataTable dtGrid = new DataTable();
            DAL.ReturnDataTable(Qry, CommandType.Text, dtGrid);
            gvRejectedFiles.DataSource = dtGrid;
            gvRejectedFiles.DataBind();
        }
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                string UploadFiles = string.Empty ;
                //string[] UploadedFiles;
                db.SqlConnectionOpen();
                //int Count = 0;
                activityLog.Write("BulkUpload:- SQL Connection Open", Session["LogFileName"].ToString());

                if (chkExtractFiles.Items.Count == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('No Files Found for Upload...!');", true);
                    return;
                }

                string BulkUploadName = "";
                string financialID = "";
                string DeviceType = "";
                string entityFileType = "";
                string updFileName = "";
                Boolean uploadFileSelectChk = false;
                int uploadCnt = 0;

                for (int cntFiles = 0; cntFiles < chkExtractFiles.Items.Count; cntFiles++)
                {
                    if (chkExtractFiles.Items[cntFiles].Selected == true)
                    {
                        updFileName = "";
                        UploadFiles = chkExtractFiles.Items[cntFiles].Value + ',' + UploadFiles;
                        uploadFileSelectChk = true;
                        updFileName = chkExtractFiles.Items[cntFiles].Value;

                        financialID = Session["FinID"].ToString();
                        FileInfo Finfo = new FileInfo(updFileName);

                        if (chkExtractFiles.SelectedItem.ToString().Contains("I"))
                        {
                            activityLog.Write("BulkUpload:-Check Upload Process completed or not... " + updFileName, Session["LogFileName"].ToString());
                            db.SqlCmd.CommandText = "SELECT FILE_NAME FROM RECON_CHARGEBACK_NEW WHERE FILE_NAME ='" + chkExtractFiles.SelectedItem.ToString().Contains("ICHBK").ToString().Trim() + "' AND FIN_ID='" + Session["FinID"].ToString().Trim() + "'";
                            activityLog.Write("Dispute Bulk Upload:- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                            SqlDataReader DR = db.SqlCmd.ExecuteReader();
                            if (DR.Read())
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Already completed Upload process in selected Filename...!');", true);
                                return;
                            }
                            DR.Dispose();
                            DR.Close();
                            db.SqlCommmandDispose();
                        }
                        else if (chkExtractFiles.SelectedItem.ToString().Contains("C"))
                        {
                            activityLog.Write("BulkUpload:-Check Upload Process completed or not... " + updFileName, Session["LogFileName"].ToString());
                            db.SqlCmd.CommandText = "SELECT FILE_NAME FROM RECON_CREDIT_ADJUSTMENT WHERE FILE_NAME ='" + chkExtractFiles.SelectedItem.ToString() + "' AND FIN_ID='" + Session["FinID"].ToString().Trim() + "'";
                            activityLog.Write("Dispute Bulk Upload:- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                            SqlDataReader DR = db.SqlCmd.ExecuteReader();
                            if (DR.Read())
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Already completed Upload process in selected Filename...!');", true);
                                return;
                            }
                            DR.Dispose();
                            DR.Close();
                            db.SqlCommmandDispose();
                        }
                        else if (chkExtractFiles.SelectedItem.ToString().Contains("D"))
                        {
                            activityLog.Write("BulkUpload:-Check Upload Process completed or not... " + updFileName, Session["LogFileName"].ToString());
                            db.SqlCmd.CommandText = "SELECT FILE_NAME FROM RECON_DEBIT_ADJUSTMENT WHERE FILE_NAME ='" + chkExtractFiles.SelectedItem.ToString() + "' AND FIN_ID='" + Session["FinID"].ToString().Trim() + "'";
                            activityLog.Write("Dispute Bulk Upload:- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                            SqlDataReader DR = db.SqlCmd.ExecuteReader();
                            if (DR.Read())
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Already completed Upload process in selected Filename...!');", true);
                                return;
                            }
                            DR.Dispose();
                            DR.Close();
                            db.SqlCommmandDispose();
                        }

                        db.SqlFillDataSet("SELECT BULK_FILENAME_CONFIG,DEVICETYPE,FILETYPE FROM RECON_BULKUPLOAD_FILENAME_CONFIG WHERE FIN_ID='" + financialID + "'");
                        SqlDataReader drBulkUpload = db.SqlCmd.ExecuteReader();
                        if (drBulkUpload.Read())
                        {
                            BulkUploadName = drBulkUpload["BULK_FILENAME_CONFIG"].ToString();
                            DeviceType = drBulkUpload["DEVICETYPE"].ToString();
                            entityFileType = drBulkUpload["FILETYPE"].ToString();

                            if ((BulkUploadName != "") && (DeviceType != ""))
                            {
                                string UploadFileName = "";
                                UploadFileName = Path.GetFileNameWithoutExtension(chkExtractFiles.Items[cntFiles].Value.ToString().Trim());
                                string FileDate = "";
                                if ((UploadFileName.Contains("ICHBK")) || (UploadFileName.Contains("CRADJ")) || (UploadFileName.Contains("DRADJ")))
                                {
                                    FileDate = UploadFileName.Substring(Convert.ToInt32(UploadFileName.ToString().IndexOf(DeviceType)) + DeviceType.Length);
                                    FileDate = FileDate.Replace("EJ", "");
                                    FileDate = FileDate.Substring(FileDate.Length - 6, 6);
                                }
                                else
                                {
                                    FileDate = UploadFileName.Substring(Convert.ToInt32(UploadFileName.ToString().IndexOf(DeviceType)) + DeviceType.Length);
                                    FileDate = FileDate.Replace("EJ", "");
                                }

                                drBulkUpload.Dispose();
                                drBulkUpload.Close();
                                db.SqlCommmandDispose();

                                FileDate = extractUpload.DateConversion("ddMMyy", FileDate, "dd-MMM-yy");
                                activityLog.Write("BulkUpload:- check File have valid date or not" + FileDate, Session["LogFileName"].ToString());
                                if (validate.IsDate(FileDate.Trim()))
                                {
                                    try
                                    {
                                        activityLog.Write("BulkUpload:- Loader Module Starts...", Session["LogFileName"].ToString());
                                        string uploadTBLNameTemp = string.Empty;
                                        string uploadTBLNameT = string.Empty;

                                        activityLog.Write("ExtractandUpload:- Calling Loader Module... " + updFileName, Session["LogFileName"].ToString());
                                        if (extractUpload.loaderFile_BulkUpload(financialID.ToString(), BulkUploadName.ToString(), Convert.ToString(chkExtractFiles.Items[cntFiles].Value), entityFileType, DeviceType, uploadTBLNameTemp, Session["LogFileName"].ToString(), FileDate) != "")
                                        {
                                            activityLog.Write("BulkUpload:- Error in Upload Process... " + updFileName, Session["LogFileName"].ToString());
                                            if (File.Exists(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\BulkUpload\\Upload\\BadFile\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") + "\\" + chkExtractFiles.Items[cntFiles].Value) == true)
                                            {
                                                File.Delete(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\BulkUpload\\Upload\\BadFile\\" + chkExtractFiles.Items[cntFiles].Value);
                                            }
                                            extractUpload.BulkUploadcopyFiles(chkExtractFiles.Items[cntFiles].Value, Request.PhysicalApplicationPath + "Files\\BulkUpload\\Upload\\Files\\", Request.PhysicalApplicationPath + "Files\\BulkUpload\\Upload\\BadFile\\");
                                            activityLog.Write("BulkUpload:- Calling Copy Files Module... " + updFileName, Session["LogFileName"].ToString());
                                            chkExtractFiles.Items[cntFiles].Text = chkExtractFiles.Items[cntFiles].Value + "   File Moved to BadFiles Folder ";
                                            LoadUploadedFiles(gvRejectedFiles, BulkUploadRejectedFilePath, lblTotalSizeRejFiles);
                                            btnUpload.Enabled = false;
                                            break;
                                        }
                                        else
                                        {
                                            activityLog.Write("Loader Module Completed...", Session["LogFileName"].ToString());
                                            if (UploadFileName.Contains("ICHBK"))
                                            {
                                                db.SqlCmd.CommandText = "SELECT COUNT(1) FROM RECON_CHARGEBACK_NEW WHERE FILE_NAME LIKE '" + chkExtractFiles.Items[cntFiles].Value.Substring(0, 1) + "%'";
                                            }
                                            else if (UploadFileName.Contains("CR"))
                                            {
                                                db.SqlCmd.CommandText = "SELECT COUNT(1) FROM RECON_CREDIT_ADJUSTMENT WHERE FILE_NAME LIKE '" + chkExtractFiles.Items[cntFiles].Value.Substring(0, 1) + "'";
                                            }
                                            else if (UploadFileName.Contains("DR"))
                                            {
                                                db.SqlCmd.CommandText = "SELECT COUNT(1) FROM RECON_DEBIT_ADJUSTMENT WHERE FILE_NAME LIKE '" + chkExtractFiles.Items[cntFiles].Value.Substring(0, 1) + "'";
                                            }
                                            activityLog.Write("BulkUpload: on Executing- " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                                            uploadCnt = (Int32)db.SqlCmd.ExecuteScalar();
                                            db.SqlCommmandDispose();
                                        }

                                        activityLog.Write("Move to Processed Folder..." + chkExtractFiles.Items[cntFiles].Value, Session["LogFileName"].ToString());
                                        //extractUpload.BulkUploadcopyFiles(chkExtractFiles.Items[cntFiles].Value, Request.PhysicalApplicationPath + "BulkUpload\\Upload\\Files\\", Request.PhysicalApplicationPath + "BulkUpload\\Upload\\ProcessedFiles\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy"));
                                        extractUpload.BulkUploadcopyFiles(chkExtractFiles.Items[cntFiles].Value, Request.PhysicalApplicationPath + "Files\\BulkUpload\\Upload\\Files\\", Request.PhysicalApplicationPath + "Files\\BulkUpload\\Upload\\ProcessedFiles\\");
                                        activityLog.Write("BulkUpload:- Grid Bind Started ", Session["LogFileName"].ToString());
                                        LoadUploadedFiles(gvExtractProcessedFiles, BulkUploadProcessedFilePath, lblTotalSizeProcFiles);
                                        LoadUploadedFiles(gvRejectedFiles, BulkUploadRejectedFilePath, lblTotalSizeRejFiles);
                                        gvExtractProcessedFiles.DataBind();
                                        gvExtractProcessedFiles.Visible = true;
                                        activityLog.Write("BulkUpload:- Grid Bind Completed ", Session["LogFileName"].ToString());
                                        activityLog.Write("BulkUpload:- Bulk Upload Process Completed..." + chkExtractFiles.Items[cntFiles].Value, Session["LogFileName"].ToString());
                                        chkExtractFiles.Items[cntFiles].Selected = false;
                                    }
                                    catch (Exception ex)
                                    {
                                        db.SqlTxnRollback();
                                        if (!ex.Message.Contains("Thread was being aborted"))
                                        {
                                            activityLog.Write("BulkUpload:- Exception--> " + ex.Message, Session["LogFileName"].ToString());
                                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "')", true);
                                        }
                                    }
                                }
                                else
                                {
                                    BulkUploadName = "";
                                    DeviceType = "";
                                    entityFileType = "";
                                    activityLog.Write("BulkUpload:- alert message-Invalid File Name..." + chkExtractFiles.Items[cntFiles].Value, Session["LogFileName"].ToString());
                                    chkExtractFiles.Items[cntFiles].Text = chkExtractFiles.Items[cntFiles].Value + "   Invalid File Name";
                                    break;
                                }
                            }
                        }
                        else
                        {
                            BulkUploadName = "";
                            DeviceType = "";
                            entityFileType = "";
                            activityLog.Write("BulkUpload:- alert message-Invalid File Name..." + chkExtractFiles.Items[cntFiles].Value, Session["LogFileName"].ToString());
                            chkExtractFiles.Items[cntFiles].Text = chkExtractFiles.Items[cntFiles].Value + "   Invalid File Name ";
                            break;
                        }
                        drBulkUpload.Dispose();
                        drBulkUpload.Close();
                        db.SqlCommmandDispose();

                        db.SqlDSClose();
                    }
                }
                if (uploadFileSelectChk == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select File for Upload...! ');", true);
                    return;
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    activityLog.Write("BulkUpload:- Exception--> " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "')", true);
                }
            }
            finally
            {
                db.SqlConnectionClose();
                activityLog.Write("BulkUpload:- SQL Connection Closed", Session["LogFileName"].ToString());
            }
        }
    }
}