using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;
using Recon_Common;
using Recon_Configuration;
using Recon_TaskOperations;
using System.IO;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Collections;
using System.Configuration;
using Spire.Xls;
using Spire.Pdf;
using Excel;
using ClosedXML.Excel;
using System.Text.RegularExpressions;
using System.Globalization;
using StarRECON.App_Class;
using System.Web.Services;
using System.Web.Script.Services;
using System.Net;


namespace StarRecon
{
    public partial class ExtractANDUpload : System.Web.UI.Page
    {
        BL_Task_Extract_Upload objTask = new BL_Task_Extract_Upload();
        BL_Task_EJRenaming ObjEJ = new BL_Task_EJRenaming();
        FileConverter fConvert = new FileConverter();
        private static string ExtractFilesPath;
        private static string SettlementFilesPath;
        private static string UploadFilesPath;
        private static string ExtractRejFilesPath;
        private static string UploadRejFilesPath;
        private static string NeftTempFilesPath;
        private static string NeftTempCSVFilesPath;
        string ExcelUploadPath = string.Empty;
        DataSet result = new DataSet();
        string ApproveRejectStatus = string.Empty;
        string Msg = string.Empty;
        public string ScreenName = "Extraction & Upload Page";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }

            //objTask.UpdateExtractFilePath(Server.MapPath(@"Files\Extraction\Files\") + "\\" + HttpContext.Current.Session["UserName"].ToString() + "\\");

            if (!IsPostBack)
            {
                objTask.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Page Load Extraction & Upload Page");
                objTask.Write("Page Load Extraction & Upload Page");
                objTask.createDirectory(new string[] { "Extraction", "Upload" }, "Files");
                objTask.createDirectory(new string[] { "Files", "ProcessedFiles", "RejectedFiles" }, @"Files\Extraction");
                objTask.createDirectory(new string[] { "Files", "ProcessedFiles", "ControlFiles", "ErrorLogs" }, @"Files\Upload");

                objTask.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\Extraction\Files\");
                objTask.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\Extraction\ProcessedFiles\");
                objTask.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\Extraction\RejectedFiles\");
                objTask.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\Upload\Files\");
                objTask.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\Upload\ProcessedFiles\");
                objTask.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\Upload\ErrorLogs\");
                objTask.createDirectory(new string[] { "SettlementFileUpload" }, "Files");
                objTask.createDirectory(new string[] { "Files", }, @"Files\SettlementFileUpload");
                objTask.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\SettlementFileUpload\Files\");

                objTask.createDirectory(new string[] { "NEFTTempUpload" }, "Files");
                objTask.createDirectory(new string[] { "NEFTTempCSVUpload" }, @"Files\NEFTTempUpload");

                objTask.createDirectory(new string[] { "ExcelUpload" }, "Files");
                objTask.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\ExcelUpload\");

                ExcelUploadPath = Server.MapPath(@"Files\ExcelUpload\") + HttpContext.Current.Session["UserName"].ToString() + "\\";

                NeftTempFilesPath = Server.MapPath(@"Files\NEFTTempUpload\");
                NeftTempCSVFilesPath = Server.MapPath(@"Files\NEFTTempUpload\NEFTTempCSVUpload\");

                SettlementFilesPath = Server.MapPath(@"Files\SettlementFileUpload\Files\") + "\\" + HttpContext.Current.Session["UserName"].ToString() + "\\";


                ExtractFilesPath = Server.MapPath(@"Files\Extraction\Files\") + "\\" + HttpContext.Current.Session["UserName"].ToString() + "\\";
                ExtractRejFilesPath = Server.MapPath(@"Files\Extraction\RejectedFiles\") + "\\" + HttpContext.Current.Session["UserName"].ToString() + "\\";
                UploadFilesPath = Server.MapPath(@"Files\Upload\Files\") + "\\" + HttpContext.Current.Session["UserName"].ToString() + "\\";
                UploadRejFilesPath = Server.MapPath(@"Files\Upload\ErrorLogs\") + "\\" + HttpContext.Current.Session["UserName"].ToString() + "\\";

                objTask.GetExtractUploadDetails("Extract", gvFiles);
                if (rblExtractUpload.SelectedItem.ToString() == "Extraction")
                {
                    btnExtract.Visible = true;
                    btnCancel.Visible = true;
                }
                else
                {
                    btnUpload.Visible = true;
                    btnCancel.Visible = true;
                }
                objTask.Write("Page Load Extraction & Upload Page Completed");
            }
            lblExtractUploadVal.Text = "";
        }

        protected void gvFiles_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lb = e.Row.FindControl("lbtnFileName") as LinkButton;
                ScriptManager.GetCurrent(this).RegisterAsyncPostBackControl(lb);
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HtmlTableCell tc = (HtmlTableCell)e.Row.FindControl("tdStatus");
                    if (rblExtractUpload.SelectedItem.ToString() == "Extraction")
                    {
                        if (tc.InnerText.Trim().Replace("\r\n", "") != "Not Extracted")
                        {
                            CheckBox cb = (CheckBox)e.Row.FindControl("chkFiles");
                            ImageButton imgBtn = (ImageButton)e.Row.FindControl("imgBtnDel");
                            cb.Enabled = false;
                            imgBtn.Enabled = false;
                        }
                        else if (tc.InnerText.Trim().Replace("\r\n", "") != "Extracted")
                        {
                            CheckBox cb = (CheckBox)e.Row.FindControl("chkFiles");
                            ImageButton imgBtn = (ImageButton)e.Row.FindControl("imgBtnDel");
                            cb.Enabled = true;
                            imgBtn.Enabled = true;
                        }
                        else if (tc.InnerText.Trim().Replace("\r\n", "") != "Not Uploaded")
                        {
                            CheckBox cb = (CheckBox)e.Row.FindControl("chkFiles");
                            ImageButton imgBtn = (ImageButton)e.Row.FindControl("imgBtnDel");
                            cb.Enabled = false;
                            imgBtn.Enabled = false;
                        }
                    }
                    else if (rblExtractUpload.SelectedItem.ToString() == "Upload")
                    {
                        if (tc.InnerText.Trim().Replace("\r\n", "") == "Rejected")
                        {
                            CheckBox cb = (CheckBox)e.Row.FindControl("chkFiles");
                            ImageButton imgBtn = (ImageButton)e.Row.FindControl("imgBtnDel");
                            cb.Enabled = false;
                            imgBtn.Enabled = false;
                            tc.InnerHtml = "<span style='color:red;font-weight: bold;'>" + tc.InnerText.Trim().Replace("\r\n", "") + "</span>";
                        }

                        else if (tc.InnerText.Trim().Replace("\r\n", "") == "Not Uploaded Properly")
                        {
                            CheckBox cb = (CheckBox)e.Row.FindControl("chkFiles");
                            ImageButton imgBtn = (ImageButton)e.Row.FindControl("imgBtnDel");
                            cb.Enabled = false;
                            imgBtn.Enabled = false;
                            tc.InnerHtml = "<span style='color:red;font-weight: bold;'>" + tc.InnerText.Trim().Replace("\r\n", "") + "</span>";
                        }
                        else if (tc.InnerText.Trim().Replace("\r\n", "") != "Uploaded")
                        {
                            CheckBox cb = (CheckBox)e.Row.FindControl("chkFiles");
                            ImageButton imgBtn = (ImageButton)e.Row.FindControl("imgBtnDel");
                            cb.Enabled = true;
                            imgBtn.Enabled = true;
                        }
                        else if (tc.InnerText.Trim().Replace("\r\n", "") != "Not Extracted")
                        {
                            CheckBox cb = (CheckBox)e.Row.FindControl("chkFiles");
                            ImageButton imgBtn = (ImageButton)e.Row.FindControl("imgBtnDel");
                            cb.Enabled = false;
                            imgBtn.Enabled = false;
                        }
                        else if (tc.InnerText.Trim().Replace("\r\n", "") != "Not Uploaded")
                        {
                            CheckBox cb = (CheckBox)e.Row.FindControl("chkFiles");
                            ImageButton imgBtn = (ImageButton)e.Row.FindControl("imgBtnDel");
                            cb.Enabled = true;
                            imgBtn.Enabled = true;
                        }
                        else if (tc.InnerText.Trim().Replace("\r\n", "") != "Extracted")
                        {
                            CheckBox cb = (CheckBox)e.Row.FindControl("chkFiles");
                            ImageButton imgBtn = (ImageButton)e.Row.FindControl("imgBtnDel");
                            cb.Enabled = true;
                            imgBtn.Enabled = true;
                        }
                    }
                }



            }

        }

        protected bool IsValidFileSupplied(string uploadedFileName)
        {
            Recon_Common.ActivityLog log = new Recon_Common.ActivityLog();

            uploadedFileName = uploadedFileName.ToUpper();

            string uploadFileName_NameOnly = Path.GetFileNameWithoutExtension(uploadedFileName);

            string uploadFileName_Extension = Path.GetExtension(uploadedFileName).Replace(".", "");

            string Qry = "";

            Qry = "SELECT FILE_NAME, FILE_EXTENSION FROM RECON_CONFIG_FNAME_BROWSE_F2 WHERE STATUS='A'";

            DataTable dt_browser_data = new DataTable();

            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                ReconDAL.OracleDAL DAL = new ReconDAL.OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt_browser_data);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                ReconDAL.SqlDAL DAL = new ReconDAL.SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt_browser_data);
            }

            string[] fNameListBrowse = dt_browser_data.Rows.OfType<DataRow>().Select(k => k[0].ToString().ToUpper()).ToArray();

            string[] fExtensionBrowse = dt_browser_data.Rows.OfType<DataRow>().Select(k => k[1].ToString().ToUpper()).ToArray();

            fNameListBrowse = fNameListBrowse.Distinct().ToArray();

            fExtensionBrowse = fExtensionBrowse.Distinct().ToArray();

            string tempfNameListBrowse = fNameListBrowse.FirstOrDefault(uploadFileName_NameOnly.Contains);
            string tempfExtensionListBrowse = fExtensionBrowse.FirstOrDefault(x => x.ToString() == uploadFileName_Extension);
            if (tempfNameListBrowse != null && tempfExtensionListBrowse != null)
            {
                return true;
            }
            else
            {
                Qry = "Select A.FIN_ID, ENTITY_ID,SOURCE_ID,DT_FILENAME_IN,DT_INPUT_FORMAT,DT_OUTPUT_FORMAT,DT_STARTPOS,DT_FLDPLACE,DT_DELIMETER,DT_REC_DESC,DT_IDENTIFIER,DT_CONTAIN_LINE,DT_READLINES_LIMIT,IP_FILENAME_IN,IP_FILE_IDENTIFIER,IP_STARTPOS,IP_LEN,IP_FLDPLACE,IP_DELIMETER,IP_REC_DESC,IP_CONTAIN_LINE,IP_READLINES_LIMIT,IP_CYCLE_END,IP_CYCLE_STARTPOS,UPPER(REPLACE(IP_EXTENSION,'.','')) AS IP_EXTENSION,IP_CHECK_DB,IP_DB_NAME,IP_DB_FLD,UPPER(OP_FILE_IDENTIFIER) AS OP_FILE_IDENTIFIER,OP_STARTPOS,UPPER(REPLACE(OP_EXTENSION,'.','')) AS OP_EXTENSION,(Select TXN_VIEWER_FLAG from recon_entity where entity_id=a.entity_id and FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' OR PFIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "')) as TXN_VIEWER_FLAG from RECON_ENTITY_FILE_CONFIG A WHERE A.FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' OR PFIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "') GROUP BY A.FIN_ID,ENTITY_ID,SOURCE_ID,DT_FILENAME_IN,DT_INPUT_FORMAT,DT_OUTPUT_FORMAT,DT_STARTPOS,DT_FLDPLACE,DT_DELIMETER,DT_REC_DESC,DT_IDENTIFIER,DT_CONTAIN_LINE,DT_READLINES_LIMIT,IP_FILENAME_IN,IP_FILE_IDENTIFIER,IP_STARTPOS,IP_LEN,IP_FLDPLACE,IP_DELIMETER,IP_REC_DESC,IP_CONTAIN_LINE,IP_READLINES_LIMIT, IP_EXTENSION,IP_CHECK_DB,IP_DB_NAME,IP_DB_FLD,OP_FILE_IDENTIFIER,OP_STARTPOS,OP_EXTENSION,entity_id,IP_CYCLE_END,IP_CYCLE_STARTPOS";

                DataTable dtFileName = new DataTable();

                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    ReconDAL.OracleDAL DAL = new ReconDAL.OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dtFileName);
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    ReconDAL.SqlDAL DAL = new ReconDAL.SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dtFileName);
                }

                DataRow[] drFileName = dtFileName.Select("IP_FILENAME_IN='FN'");
                DataRow[] drFileContent = dtFileName.Select("IP_FILENAME_IN='FC'");
                //commented on 05-03-2024
                //#region FileNameIdentifier
                //if (drFileName.Length > 0)
                //{
                //    bool isFileValid = false;
                //    log.Write("Browse File->FileValidation->Identifier in FileName->Start");
                //    foreach (DataRow dr in drFileName)
                //    {
                //        if (dr["IP_CHECK_DB"].ToString() == "0")
                //        {
                //            string tempUploadedFileName = "";
                //            try
                //            {
                //                if (uploadedFileName.Substring(Convert.ToInt16(dr["IP_STARTPOS"].ToString()) - 1, Convert.ToInt16(dr["IP_LEN"].ToString())) == dr["IP_FILE_IDENTIFIER"].ToString().ToUpper())
                //                {
                //                    //  Removing input file identifier from filename
                //                    tempUploadedFileName = uploadedFileName.Replace(uploadedFileName.Substring(Convert.ToInt16(dr["IP_STARTPOS"].ToString()) - 1, Convert.ToInt16(dr["IP_LEN"].ToString())), "");

                //                    //  Removing unnecessary things from file identifier end to file date start
                //                    int lengthOfUnnecessary = Convert.ToInt16(dr["DT_STARTPOS"].ToString()) - Convert.ToInt16(dr["IP_LEN"].ToString());

                //                    if (lengthOfUnnecessary > 0)
                //                    {
                //                        tempUploadedFileName = tempUploadedFileName.Replace(uploadedFileName.Substring(Convert.ToInt16(dr["IP_LEN"].ToString()), lengthOfUnnecessary), "");
                //                    }

                //                    //  Removing file extension
                //                    tempUploadedFileName = tempUploadedFileName.Replace("." + dr["IP_EXTENSION"].ToString(), "");

                //                    DateTime dateTime;
                //                    if (DateTime.TryParseExact(tempUploadedFileName, dr["DT_INPUT_FORMAT"].ToString(), CultureInfo.InvariantCulture,
                //                        DateTimeStyles.None, out dateTime))
                //                    {
                //                        isFileValid=true;
                //                    }

                //                }
                //            }
                //            catch (Exception ex)
                //            {

                //            }
                //        }
                //        else if (dr["IP_CHECK_DB"].ToString() == "1")
                //        {
                //            int Cnt = 0;
                //            string FinId = string.Empty;
                //            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                //            {
                //                ReconDAL.OracleDAL DAL = new ReconDAL.OracleDAL(HttpContext.Current.Session);
                //                Qry = "SELECT FIN_ID FROM " + dr["IP_DB_NAME"].ToString() + " WHERE UPPER(" + dr["IP_DB_FLD"].ToString() + ")='" + uploadedFileName.Substring(Convert.ToInt16(dr["IP_STARTPOS"].ToString()) - 1, Convert.ToInt16(dr["IP_LEN"].ToString())).Trim().ToUpper() + "' and FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' OR PFIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "')";
                //                FinId = DAL.ReturnScalar(Qry, CommandType.Text);
                //                if (FinId != "")
                //                {
                //                    Qry = "SELECT NVL(COUNT(1),0) FROM " + dr["IP_DB_NAME"].ToString() + " WHERE UPPER(" + dr["IP_DB_FLD"].ToString() + ")='" + uploadedFileName.Substring(Convert.ToInt16(dr["IP_STARTPOS"].ToString()) - 1, Convert.ToInt16(dr["IP_LEN"].ToString())).Trim().ToUpper() + "' and '" + dr["FIN_ID"].ToString() + "'='" + FinId + "'";
                //                    Cnt = Convert.ToInt16(DAL.ReturnScalar(Qry, CommandType.Text));
                //                }
                //            }
                //            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                //            {
                //                ReconDAL.SqlDAL DAL = new ReconDAL.SqlDAL(HttpContext.Current.Session);
                //                Qry = "SELECT ISNULL(COUNT(1),0) FROM " + dr["IP_DB_NAME"].ToString() + " WHERE UPPER(" + dr["IP_DB_FLD"].ToString() + ")='" + uploadedFileName.Substring(Convert.ToInt16(dr["IP_STARTPOS"].ToString()) - 1, Convert.ToInt16(dr["IP_LEN"].ToString())).Trim().ToUpper() + "' and FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' OR PFIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "')";
                //                Cnt = Convert.ToInt16(DAL.ReturnScalar(Qry, CommandType.Text));
                //            }
                //            if (Cnt > 0)
                //            {
                //                isFileValid = true;
                //            }
                //        }

                //        //--
                //    }
                //    if (isFileValid)
                //    {
                //        return isFileValid;
                //    }

                //}
                //#endregion
                //commented on 05-03-2024
                // Added on 05-03-2024
                #region FileNameIdentifier
                if (drFileName.Length > 0)
                {
                    bool isFileValid = false;
                    log.Write("Browse File->FileValidation->Identifier in FileName->Start");
                    foreach (DataRow dr in drFileName)
                    {
                        string result = string.Empty;

                        if (dr["IP_CHECK_DB"].ToString() == "0")
                        {

                            string tempUploadedFileName = "";
                            try
                            {

                                //string diss = dr["IP_FILE_IDENTIFIER"].ToString().ToUpper();



                                if (uploadedFileName.Substring(Convert.ToInt16(dr["IP_STARTPOS"].ToString()) - 1, Convert.ToInt16(dr["IP_LEN"].ToString())) == dr["IP_FILE_IDENTIFIER"].ToString().ToUpper())
                                {
                                    if (dr["IP_CYCLE_END"].ToString() == "_")
                                    {
                                        int startIndex = Convert.ToInt32(dr["IP_CYCLE_STARTPOS"].ToString());
                                        int endIndex = uploadedFileName.LastIndexOf(dr["IP_CYCLE_END"].ToString());
                                        string prefix = uploadedFileName.Substring(0, startIndex);
                                        string suffix = uploadedFileName.Substring(endIndex + 1);
                                        string processedFileName = prefix + suffix;
                                        uploadedFileName = processedFileName;
                                    }

                                    //  Removing input file identifier from filename
                                    tempUploadedFileName = uploadedFileName.Replace(uploadedFileName.Substring(Convert.ToInt16(dr["IP_STARTPOS"].ToString()) - 1, Convert.ToInt16(dr["IP_LEN"].ToString())), "");

                                    //  Removing unnecessary things from file identifier end to file date start
                                    int lengthOfUnnecessary = Convert.ToInt16(dr["DT_STARTPOS"].ToString()) - Convert.ToInt16(dr["IP_LEN"].ToString());

                                    if (lengthOfUnnecessary > 0)
                                    {
                                        tempUploadedFileName = tempUploadedFileName.Replace(uploadedFileName.Substring(Convert.ToInt16(dr["IP_LEN"].ToString()), lengthOfUnnecessary), "");
                                    }

                                    //  Removing file extension
                                    tempUploadedFileName = tempUploadedFileName.Replace("." + dr["IP_EXTENSION"].ToString(), "");

                                    DateTime dateTime;
                                    if (DateTime.TryParseExact(tempUploadedFileName, dr["DT_INPUT_FORMAT"].ToString(), CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out dateTime))
                                    {
                                        isFileValid = true;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                            }
                        }

                        else if (dr["IP_CHECK_DB"].ToString() == "1")
                        {
                            int Cnt = 0;
                            string FinId = string.Empty;
                            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                            {
                                ReconDAL.OracleDAL DAL = new ReconDAL.OracleDAL(HttpContext.Current.Session);
                                Qry = "SELECT FIN_ID FROM " + dr["IP_DB_NAME"].ToString() + " WHERE UPPER(" + dr["IP_DB_FLD"].ToString() + ")='" + uploadedFileName.Substring(Convert.ToInt16(dr["IP_STARTPOS"].ToString()) - 1, Convert.ToInt16(dr["IP_LEN"].ToString())).Trim().ToUpper() + "' and FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' OR PFIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "')";
                                FinId = DAL.ReturnScalar(Qry, CommandType.Text);
                                if (FinId != "")
                                {
                                    Qry = "SELECT NVL(COUNT(1),0) FROM " + dr["IP_DB_NAME"].ToString() + " WHERE UPPER(" + dr["IP_DB_FLD"].ToString() + ")='" + uploadedFileName.Substring(Convert.ToInt16(dr["IP_STARTPOS"].ToString()) - 1, Convert.ToInt16(dr["IP_LEN"].ToString())).Trim().ToUpper() + "' and '" + dr["FIN_ID"].ToString() + "'='" + FinId + "'";
                                    Cnt = Convert.ToInt16(DAL.ReturnScalar(Qry, CommandType.Text));
                                }
                            }
                            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                            {
                                ReconDAL.SqlDAL DAL = new ReconDAL.SqlDAL(HttpContext.Current.Session);
                                Qry = "SELECT ISNULL(COUNT(1),0) FROM " + dr["IP_DB_NAME"].ToString() + " WHERE UPPER(" + dr["IP_DB_FLD"].ToString() + ")='" + uploadedFileName.Substring(Convert.ToInt16(dr["IP_STARTPOS"].ToString()) - 1, Convert.ToInt16(dr["IP_LEN"].ToString())).Trim().ToUpper() + "' and FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' OR PFIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "')";
                                Cnt = Convert.ToInt16(DAL.ReturnScalar(Qry, CommandType.Text));
                            }
                            if (Cnt > 0)
                            {
                                isFileValid = true;
                            }
                        }

                        //--
                    }
                    if (isFileValid)
                    {
                        return isFileValid;
                    }

                }
                #endregion
                // Ended
                //Check Condition for FileContent
                #region FileContentIdentifier
                #endregion

            }
            return false;
        }



        protected void btnBrowseClick_Click
            (object sender, EventArgs e)
        {
            ExtractFilesPath = "";
            ExtractFilesPath = Server.MapPath(@"Files\Extraction\Files\") + HttpContext.Current.Session["UserName"].ToString() + "\\";
            ExcelUploadPath = Server.MapPath(@"Files\ExcelUpload\") + HttpContext.Current.Session["UserName"].ToString() + "\\";
            objTask.Write("btnBrowseClick_Click for Getting files");
            objTask.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Browse for Getting files");
            if (BrowseFile.HasFile)
            {
                HttpFileCollection hfcFiles = Request.Files;
                if (hfcFiles.Count > 0)
                {
                    string[] fileNamesBrowsed = new string[hfcFiles.Count];
                    string[,] Files = new string[2, hfcFiles.Count];
                    string[,] ErrorOnPage_Files = new string[2, hfcFiles.Count];
                    DataTable dt = objTask.GetAllValidExtension();
                    DataRow dr = dt.NewRow();
                    DataRow dr1 = dt.NewRow();
                    DataRow dr2 = dt.NewRow();
                    dr[0] = "XLSX";
                    dr1[0] = "XLSB";
                    dr2[0] = "XML";
                    dt.Rows.Add(dr);
                    dt.Rows.Add(dr1);
                    dt.Rows.Add(dr2);
                    for (int i = 0; i < hfcFiles.Count; i++)
                    {

                        HttpPostedFile hpfPostedFile = hfcFiles[i];
                        int count = dt.AsEnumerable().Count(row => row.Field<string>("EXTENSION").Equals(Path.GetExtension(hpfPostedFile.FileName.Trim().ToUpper()).Replace(".", "")));
                        if (!IsValidFileSupplied(hpfPostedFile.FileName.Trim().ToUpper()))
                        {
                            ErrorOnPage_Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                            ErrorOnPage_Files[1, i] = "Invalid file name";
                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                            Files[1, i] = "Invalid file name";
                        }
                        else
                        {
                            if (count > 0)
                            {
                                if (!File.Exists(ExtractFilesPath + hpfPostedFile.FileName.Trim()))
                                {
                                    if (hpfPostedFile.FileName.Trim().Contains("SVS Closed Loan Receipt Report"))
                                    {
                                        if (hpfPostedFile.FileName.Trim().ToUpper().EndsWith(".CSV"))
                                        {
                                            Files[1, i] = "Please Upload in Excel Format";
                                        }
                                        else
                                        {
                                            objTask.Write("Files Name & Path : " + ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                            hpfPostedFile.SaveAs(ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                        }
                                    }
                                    else if (hpfPostedFile.FileName.Contains("ETCTransactionReport_"))
                                    {
                                        if (hpfPostedFile.FileName.ToUpper().EndsWith(".CSV"))
                                        {
                                            Files[1, i] = "Please Upload in Excel Format";
                                        }
                                        else
                                        {
                                            objTask.Write("Files Name & Path : " + ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                            hpfPostedFile.SaveAs(ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                        }
                                    }
                                    else if (hpfPostedFile.FileName.Trim().Contains("GL_DUMP_NEW_RPRT"))
                                    {
                                        //  File Convertion & Name Conversion


                                        //   string date1 = "12032022";
                                        //  string date = convert.todatetime(date1).tostring("ddmmyyyy");
                                        // hpfPostedFile.SaveAs(ExcelUploadPath + _browsedFileNameSelected.Trim().ToUpper());
                                        string date = hpfPostedFile.FileName.Trim().Substring(17, 11).ToString();
                                        string filedat = objTask.glchecker(date);
                                        filedat = "1";
                                        // getexceldata(exceluploadpath + _browsedFileNameSelected.trim().toupper(), extractfilespath + "neft_receipt_report" + "120322" + ".csv", _browsedFileNameSelected.trim().toupper());
                                        //if (filedat != "")
                                        //{
                                        //    getExcelData(ExcelUploadPath + _browsedFileNameSelected.Trim().ToUpper(), ExtractFilesPath + _browsedFileNameSelected.Replace(".xlsx", "").Trim() + ".csv", _browsedFileNameSelected.Trim().ToUpper());
                                        //    //getexceldata(extractfilespath + _browsedFileNameSelected.trim().toupper(), extractfilespath + "boaethswitch" + date + ".csv", date, _browsedFileNameSelected.trim().toupper());
                                        //}

                                        if (filedat == "")
                                        {
                                            Files[1, i] = "Please upload GL open close file first";
                                        }
                                        //else if (_browsedFileNameSelected.ToUpper().EndsWith(".csv"))
                                        // {
                                        //     Files[1, i] = "please upload in excel format";
                                        // }
                                        else if (filedat != "")
                                        {
                                            objTask.Write("Files Name & Path : " + ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                            hpfPostedFile.SaveAs(ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                        }
                                    }
                                    else if (hpfPostedFile.FileName.Trim().Contains("NTSLEQT"))
                                    {
                                        //  File Convertion & Name Conversion

                                        objTask.Write("Files Name & Path : " + SettlementFilesPath + hpfPostedFile.FileName.Trim().ToUpper());

                                        int chkIsDailySettle = objTask.IsDailySettlementPresent(hpfPostedFile.FileName.Trim().ToUpper());
                                        if (chkIsDailySettle == 3)
                                        {
                                            //  error occurred
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "Error occurred!";
                                        }
                                        else if (chkIsDailySettle == 1)
                                        {
                                            //  exist
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "File is already uploaded!";
                                        }
                                        else if (chkIsDailySettle == 2)
                                        {
                                            //  new one
                                            hpfPostedFile.SaveAs(SettlementFilesPath + hpfPostedFile.FileName.Trim().ToUpper().Replace(".XLS", ".XLSX"));
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                            string[] dateAndCycle = GetDateAndCycleAndType(hpfPostedFile.FileName.Trim().ToUpper());
                                            if (dateAndCycle[0] != "" && dateAndCycle[1] != "" && dateAndCycle[2] != "")
                                            {
                                                bool readerResult = fConvert.ExcelReader(SettlementFilesPath + hpfPostedFile.FileName.Trim().ToUpper().Replace(".XLS", ".XLSX"), dateAndCycle, hpfPostedFile.FileName.Trim().ToUpper(), objTask);
                                                if (readerResult)
                                                {
                                                    Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                                    Files[1, i] = "NTSL File Saved Successfully";
                                                }
                                                else
                                                {
                                                    Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                                    Files[1, i] = "NTSL File Saved Successfully";
                                                }
                                            }
                                            else
                                            {
                                                Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                                Files[1, i] = "Invalid file name";
                                            }
                                        }
                                        else
                                        {
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "Unknown Error Occurred!";
                                        }
                                    }

                                        //MATM
                                    else if (hpfPostedFile.FileName.Trim().Contains("MATM_NTSLESF"))
                                    {
                                        //  File Convertion & Name Conversion

                                        objTask.Write("Files Name & Path : " + SettlementFilesPath + hpfPostedFile.FileName.Trim().ToUpper());

                                        int chkIsDailySettle = objTask.IsDailySettlementPresent(hpfPostedFile.FileName.Trim().ToUpper());
                                        if (chkIsDailySettle == 3)
                                        {
                                            //  error occurred
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "Error occurred!";
                                        }
                                        else if (chkIsDailySettle == 1)
                                        {
                                            //  exist
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "File is already uploaded!";
                                        }
                                        else if (chkIsDailySettle == 2)
                                        {
                                            //  new one .Replace(".XLS", ".XLSX")
                                            hpfPostedFile.SaveAs(SettlementFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                            string[] dateAndCycle = GetDateAndCycleAndType(hpfPostedFile.FileName.Trim().ToUpper());
                                            if (dateAndCycle[0] != "" && dateAndCycle[1] != "" && dateAndCycle[2] != "")
                                            {
                                                bool readerResult = fConvert.ExcelReader(SettlementFilesPath + hpfPostedFile.FileName.Trim().ToUpper(), dateAndCycle, hpfPostedFile.FileName.Trim().ToUpper(), objTask);
                                                if (readerResult)
                                                {
                                                    Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                                    Files[1, i] = "NTSL File Saved Successfully";
                                                }
                                                else
                                                {
                                                    Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                                    Files[1, i] = "NTSL File Saved Successfully";
                                                }
                                            }
                                            else
                                            {
                                                Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                                Files[1, i] = "Invalid file name";
                                            }
                                        }
                                        else
                                        {
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "Unknown Error Occurred!";
                                        }
                                    }

                                       // MATM
                                    //
                                    else if (hpfPostedFile.FileName.Trim().Contains("GL007_Report_"))
                                    {
                                        //  File Convertion & Name Conversion

                                        objTask.Write("Files Name & Path : " + SettlementFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                        hpfPostedFile.SaveAs(SettlementFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                        Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                        Files[1, i] = "File Saved Successfully";

                                        string date = hpfPostedFile.FileName.Trim().Substring(19, 10).ToString();

                                        string filedate = objTask.glchecker(date);
                                        string filedat = objTask.glcheckerprevious(date);

                                        bool reader = false;
                                        if (filedate == "")
                                        {
                                            reader = fConvert.ExcelReadergl(SettlementFilesPath + hpfPostedFile.FileName.Trim().ToUpper(), date, objTask);
                                        }

                                        if (filedate != "")
                                        {
                                            Files[1, i] = " gl open close file already exist";
                                        }
                                        //else if(filedat=="")
                                        //{
                                        //    Files[1, i] = "please upload previous day gl open close file";
                                        //}

                                        else if (reader)
                                        {
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                        }
                                        else
                                        {
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                        }

                                    }
                                    else if (hpfPostedFile.FileName.Contains("NeftIncomingTransactionReport"))
                                    {
                                        objTask.Write("Files Name & Path : " + NeftTempFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                        hpfPostedFile.SaveAs(NeftTempFilesPath + hpfPostedFile.FileName.Trim().Replace(" ", "_").ToUpper());

                                        string file = hpfPostedFile.FileName.Trim().ToUpper();
                                        var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([A-Z]+)\.([A-Za-z]+)$");
                                        //var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)\.([A-Za-z]+)$");
                                        var result = regex.Match(file);
                                        string _fileNameCreditTxn = "NEFT_IN_CREDIT_TXN";
                                        string _fileName = "";
                                        string _fileDate = "";
                                        string _fileExt = "";
                                        if (result.Success)
                                        {
                                            _fileName = result.Groups[1].Value;
                                            _fileDate = result.Groups[2].Value;
                                            var tempDt = DateTime.ParseExact(_fileDate, new string[] { "d-M-yyyy", "dd-MM-yyyy" }, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                                            _fileDate = tempDt.ToString("dd-MMM-yyyy").ToUpper();
                                            _fileExt = result.Groups[3].Value;

                                            objTask.Write("Files Name & Path : " + ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                            hpfPostedFile.SaveAs(ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                        }
                                        else
                                        {
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "Invalid filename!";
                                        }
                                    }
                                    else if (hpfPostedFile.FileName.Contains("NeftISOIncomingTransactionReport"))
                                    {
                                        objTask.Write("Files Name & Path : " + NeftTempFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                        hpfPostedFile.SaveAs(NeftTempFilesPath + hpfPostedFile.FileName.Trim().Replace(" ", "_").ToUpper());

                                        string file = hpfPostedFile.FileName.Trim().ToUpper();
                                        var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([0-9_]+)\.([A-Za-z]+)$");
                                        //var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)\.([A-Za-z]+)$");
                                        var result = regex.Match(file);
                                        string _fileNameCreditTxn = "NEFT_ISO_IN_CREDIT_TXN";
                                        string _fileName = "";
                                        string _fileDate = "";
                                        string _fileExt = "";
                                        if (result.Success)
                                        {
                                            _fileName = result.Groups[1].Value;
                                            _fileDate = result.Groups[2].Value;
                                            var tempDt = DateTime.ParseExact(_fileDate, new string[] { "d-M-yyyy", "dd-MM-yyyy" }, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                                            _fileDate = tempDt.ToString("dd-MMM-yyyy").ToUpper();
                                            _fileExt = result.Groups[3].Value;

                                            objTask.Write("Files Name & Path : " + ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                            hpfPostedFile.SaveAs(ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                        }
                                        else
                                        {
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "Invalid filename!";
                                        }
                                    }
                                    else if (hpfPostedFile.FileName.Contains("NeftOutgoingTransactionReport"))
                                    {
                                        objTask.Write("Files Name & Path : " + NeftTempFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                        hpfPostedFile.SaveAs(NeftTempFilesPath + hpfPostedFile.FileName.Trim().Replace(" ", "_").ToUpper());

                                        string file = hpfPostedFile.FileName.Trim().ToUpper();
                                        var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([0-9_]+)\.([A-Za-z]+)$");
                                        //var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)\.([A-Za-z]+)$");
                                        var result = regex.Match(file);
                                        string _fileNameDebitTxn = "NEFT_OUT_DEBIT_TXN";
                                        string _fileNameReturnTxn = "NEFT_OUT_RETURN_TXN";
                                        string _fileName = "";
                                        string _fileDate = "";
                                        string _fileExt = "";
                                        if (result.Success)
                                        {
                                            _fileName = result.Groups[1].Value;
                                            _fileDate = result.Groups[2].Value;
                                            var tempDt = DateTime.ParseExact(_fileDate, new string[] { "d-M-yyyy", "dd-MM-yyyy" }, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                                            _fileDate = tempDt.ToString("dd-MMM-yyyy").ToUpper();
                                            _fileExt = result.Groups[3].Value;

                                            objTask.Write("Files Name & Path : " + ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                            hpfPostedFile.SaveAs(ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                        }
                                        else
                                        {
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "Invalid filename!";
                                        }
                                    }
                                    else if (hpfPostedFile.FileName.Contains("NEFTISOOutgoingTransactionReport"))
                                    {
                                        objTask.Write("Files Name & Path : " + NeftTempFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                        hpfPostedFile.SaveAs(NeftTempFilesPath + hpfPostedFile.FileName.Trim().Replace(" ", "_").ToUpper());

                                        string file = hpfPostedFile.FileName.Trim().ToUpper();
                                        var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([0-9_]+)\.([A-Za-z]+)$");
                                        // var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([A-Z]+)\.([A-Za-z]+)$");
                                        //var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)\.([A-Za-z]+)$");
                                        var result = regex.Match(file);
                                        string _fileNameDebitTxn = "NEFT_ISO_OUT_DEBIT_TXN";
                                        string _fileNameReturnTxn = "NEFT_ISO_OUT_RETURN_TXN";
                                        string _fileName = "";
                                        string _fileDate = "";
                                        string _fileExt = "";
                                        if (result.Success)
                                        {
                                            _fileName = result.Groups[1].Value;
                                            _fileDate = result.Groups[2].Value;
                                            var tempDt = DateTime.ParseExact(_fileDate, new string[] { "d-M-yyyy", "dd-MM-yyyy" }, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                                            _fileDate = tempDt.ToString("dd-MMM-yyyy").ToUpper();
                                            _fileExt = result.Groups[3].Value;

                                            objTask.Write("Files Name & Path : " + ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                            hpfPostedFile.SaveAs(ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                        }
                                        else
                                        {
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "Invalid filename!";
                                        }
                                    }
                                    else if (hpfPostedFile.FileName.Contains("VF-AXIS"))
                                    {
                                        objTask.Write("Files Name & Path : " + NeftTempFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                        hpfPostedFile.SaveAs(NeftTempFilesPath + hpfPostedFile.FileName.Trim().Replace(" ", "_").ToUpper());

                                        string file = hpfPostedFile.FileName.Trim().ToUpper();
                                        var regex = new Regex(@"^[0-9]+ VF-AXIS ([0-9]{2}-[0-9]{2}-[0-9]{4}).XLSX$");
                                        var result = regex.Match(file);
                                        string fileDate = "";
                                        if (result.Success)
                                        {
                                            DateTime dateTime;
                                            if (DateTime.TryParseExact(result.Groups[1].Value, "dd-MM-yyyy", CultureInfo.InvariantCulture,
                                                                        DateTimeStyles.None, out dateTime))
                                            {
                                                objTask.Write("Files Name & Path : " + ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                                hpfPostedFile.SaveAs(ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                                Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                                Files[1, i] = "File Saved Successfully";
                                            }
                                            else
                                            {
                                                Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                                Files[1, i] = "Invalid filename!";
                                            }
                                        }
                                        else
                                        {
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "Invalid filename!";
                                        }
                                    }
                                    else if (hpfPostedFile.FileName.Contains("SME AXIS"))
                                    {
                                        objTask.Write("Files Name & Path : " + NeftTempFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                        hpfPostedFile.SaveAs(NeftTempFilesPath + hpfPostedFile.FileName.Trim().Replace(" ", "_").ToUpper());

                                        string file = hpfPostedFile.FileName.Trim().ToUpper();
                                        var regex = new Regex(@"^[0-9]+ SME AXIS ([0-9]{2}-[0-9]{2}-[0-9]{4}).XLSX$");
                                        var result = regex.Match(file);
                                        string fileDate = "";
                                        if (result.Success)
                                        {
                                            DateTime dateTime;
                                            if (DateTime.TryParseExact(result.Groups[1].Value, "dd-MM-yyyy", CultureInfo.InvariantCulture,
                                                                        DateTimeStyles.None, out dateTime))
                                            {
                                                objTask.Write("Files Name & Path : " + ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                                hpfPostedFile.SaveAs(ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                                Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                                Files[1, i] = "File Saved Successfully";
                                            }
                                            else
                                            {
                                                Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                                Files[1, i] = "Invalid filename!";
                                            }

                                        }
                                        else
                                        {
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "Invalid filename!";
                                        }
                                    }
                                    else if (hpfPostedFile.FileName.Contains("VF SBI"))
                                    {
                                        objTask.Write("Files Name & Path : " + NeftTempFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                        hpfPostedFile.SaveAs(NeftTempFilesPath + hpfPostedFile.FileName.Trim().Replace(" ", "_").ToUpper());

                                        string file = hpfPostedFile.FileName.Trim().ToUpper();
                                        var regex = new Regex(@"^VF SBI ([0-9]{2}-[0-9]{2}-[0-9]{4}).XLSX$");
                                        var result = regex.Match(file);
                                        string fileDate = "";
                                        if (result.Success)
                                        {
                                            DateTime dateTime;
                                            if (DateTime.TryParseExact(result.Groups[1].Value, "dd-MM-yyyy", CultureInfo.InvariantCulture,
                                                                        DateTimeStyles.None, out dateTime))
                                            {
                                                objTask.Write("Files Name & Path : " + ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                                hpfPostedFile.SaveAs(ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                                Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                                Files[1, i] = "File Saved Successfully";
                                            }
                                            else
                                            {
                                                Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                                Files[1, i] = "Invalid filename!";
                                            }

                                        }
                                        else
                                        {
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "Invalid filename!";
                                        }
                                    }
                                    else if (hpfPostedFile.FileName.Contains("OpTransactionHistory"))
                                    {
                                        objTask.Write("Files Name & Path : " + NeftTempFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                        hpfPostedFile.SaveAs(NeftTempFilesPath + hpfPostedFile.FileName.Trim().Replace(" ", "_").ToUpper());

                                        string file = hpfPostedFile.FileName.Trim().ToUpper();
                                        var regex = new Regex(@"^OPTRANSACTIONHISTORYUX3([0-9]{2}-[0-9]{2}-[0-9]{4}).XLS$");
                                        var result = regex.Match(file);
                                        string fileDate = "";
                                        if (result.Success)
                                        {
                                            DateTime dateTime;
                                            if (DateTime.TryParseExact(result.Groups[1].Value, "dd-MM-yyyy", CultureInfo.InvariantCulture,
                                                                        DateTimeStyles.None, out dateTime))
                                            {
                                                objTask.Write("Files Name & Path : " + ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                                hpfPostedFile.SaveAs(ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                                Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                                Files[1, i] = "File Saved Successfully";
                                            }
                                            else
                                            {
                                                Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                                Files[1, i] = "Invalid filename!";
                                            }

                                        }
                                        else
                                        {
                                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                            Files[1, i] = "Invalid filename!";
                                        }
                                    }
                                    else if (hpfPostedFile.FileName.ToUpper().Contains("RADIANT_VF") || hpfPostedFile.FileName.ToUpper().Contains("RADIANT_SME"))
                                    {
                                        objTask.Write("Files Name & Path : " + ExcelUploadPath + hpfPostedFile.FileName.Trim().ToUpper());

                                        string actualName = hpfPostedFile.FileName.Trim().ToUpper();

                                        var regex = new Regex(@"^([0-9]{1})([A-Z_]+)([A-Z_]+)([0-9]{2})-([0-9]{2})-([0-9]{4})\.([A-Za-z]+)$");

                                        var result = regex.Match(actualName);

                                        if (result.Success)
                                        {

                                            string fileDate = ChangeDateFormat("dd-MM-yyyy", "dd-MM-yy", result.Groups[2].Value + "-" + result.Groups[3].Value + "-" + result.Groups[4].Value);

                                            int chkStmtRad = objTask.ChkStatementRadiantWL(hpfPostedFile.FileName.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV"), fileDate);

                                            switch (chkStmtRad)
                                            {
                                                case 1:
                                                    Files[0, i] = hpfPostedFile.FileName.Trim();
                                                    Files[1, i] = "File is already uploaded!";
                                                    break;
                                                case 2:
                                                    objTask.Write("Files Name & Path : " + ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                                    hpfPostedFile.SaveAs(ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                                    Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                                    Files[1, i] = "File Saved Successfully";
                                                    break;
                                                case 3:
                                                    Files[0, i] = hpfPostedFile.FileName.Trim();
                                                    Files[1, i] = "We could not find statement data. Please upload respective statement data!";
                                                    break;
                                                case 4:
                                                    Files[0, i] = hpfPostedFile.FileName.Trim();
                                                    Files[1, i] = "Error occurred!";
                                                    break;
                                                default:
                                                    Files[0, i] = hpfPostedFile.FileName.Trim();
                                                    Files[1, i] = "Unknown Error Occurred!";
                                                    break;
                                            }
                                        }
                                        else
                                        {
                                            Files[0, i] = hpfPostedFile.FileName.Trim();
                                            Files[1, i] = "Invalid filename format";
                                        }


                                    }


                                    else if (hpfPostedFile.FileName.ToUpper().Contains("WORLDLINE"))
                                    {
                                        objTask.Write("Files Name & Path : " + ExcelUploadPath + hpfPostedFile.FileName.Trim().ToUpper());
                                        //hpfPostedFile.SaveAs(ExcelUploadPath + hpfPostedFile.FileName.Trim().Replace(" ", "_").ToUpper());

                                        string actualName = hpfPostedFile.FileName.Trim().ToUpper();

                                        var regex = new Regex(@"^([0-9]{1})([A-Z_]+)([A-Z_]+)([0-9]{2})-([0-9]{2})-([0-9]{4})\.([A-Za-z]+)$");

                                        var result = regex.Match(actualName);



                                        if (result.Success)
                                        {

                                            string fileDate = ChangeDateFormat("dd-MM-yyyy", "dd-MM-yy", result.Groups[4].Value + "-" + result.Groups[5].Value + "-" + result.Groups[6].Value);

                                            int chkStmtRad = objTask.ChkStatementRadiantWL(hpfPostedFile.FileName.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV"), fileDate);

                                            switch (chkStmtRad)
                                            {
                                                case 1:
                                                    Files[0, i] = hpfPostedFile.FileName.Trim();
                                                    Files[1, i] = "File is already uploaded!";
                                                    break;
                                                case 2:
                                                    objTask.Write("Files Name & Path : " + ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                                    hpfPostedFile.SaveAs(ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                                    Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                                    Files[1, i] = "File Saved Successfully";
                                                    break;
                                                case 3:
                                                    Files[0, i] = hpfPostedFile.FileName.Trim();
                                                    Files[1, i] = "We could not find statement data. Please upload respective statement data!";
                                                    break;
                                                case 4:
                                                    Files[0, i] = hpfPostedFile.FileName.Trim();
                                                    Files[1, i] = "Error occurred!";
                                                    break;
                                                default:
                                                    Files[0, i] = hpfPostedFile.FileName.Trim();
                                                    Files[1, i] = "Unknown Error Occurred!";
                                                    break;
                                            }
                                        }
                                        else
                                        {
                                            Files[0, i] = hpfPostedFile.FileName.Trim();
                                            Files[1, i] = "Invalid filename format";
                                        }
                                    }
                                    else
                                    {
                                        objTask.Write("Files Name & Path : " + ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                        hpfPostedFile.SaveAs(ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                        Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                        Files[1, i] = "File Saved Successfully";
                                    }

                                }
                                else
                                {
                                    Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                    Files[1, i] = "File already exists in the path";
                                }
                            }
                            else
                            {
                                Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                Files[1, i] = "Invalid Extension";
                            }
                        }
                    }
                    if (ErrorOnPage_Files.Length > 0)
                    {
                        string AlertMsg1 = string.Empty;
                        int j1 = 0;
                        for (j1 = 0; j1 < ErrorOnPage_Files.GetLength(1); j1++)
                        {
                            if (ErrorOnPage_Files[0, j1] != "" && ErrorOnPage_Files[0, j1] != null)
                            {
                                AlertMsg1 = AlertMsg1 + (j1 + 1) + "." + ErrorOnPage_Files[0, j1] + " - " + ErrorOnPage_Files[1, j1] + "<br/>";
                            }
                        }

                        if (AlertMsg1 != "")
                        {
                            AlertMsg1 = "The below files could not upload: <br/>" + AlertMsg1;
                            ShowMsg(AlertMsg1);
                        }
                    }
                    if (Files.Length > 0)
                    {
                        string AlertMsg = string.Empty;
                        AlertMsg = "The Selected files are.\\n";
                        AlertMsg = AlertMsg + "*********************\\n";
                        int j = 0;
                        for (j = 0; j < Files.GetLength(1); j++)
                        {
                            AlertMsg = AlertMsg + (j + 1) + "." + Files[0, j] + " - " + Files[1, j] + "\\n";
                        }


                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + AlertMsg + "');", true);

                    }
                }
            }
            objTask.Write("btnBrowseClick_Click Files saved Successfully");
            objTask.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Browsed Successfully");
            objTask.GetExtractUploadDetails("Extract", gvFiles);
        }

        private string ChangeDateFormat(string inputFormat, string outputFormat, string inputDate)
        {
            DateTime dateTime;
            if (DateTime.TryParseExact(inputDate, inputFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out dateTime))
            {
                return dateTime.ToString(outputFormat);
            }
            return "";
        }

        private string[] GetDateAndCycleAndType(String filename)
        {
            string[] obj = new string[3];
            if (filename.Contains("IMPSNTSLEQT"))
            {
                var regex = new Regex(@"^([A-Z]+)([0-9]{2})([0-9]{2})([0-9]{2})_([0-9]+[A-Z]+)\.([A-Za-z]+)$");
                var result = regex.Match(filename);
                var temp_date = "";
                var cycle = "";
                var type = "";
                if (result.Success)
                {
                    temp_date = result.Groups[2].Value + "-" + result.Groups[3].Value + "-" + result.Groups[4].Value;
                    cycle = result.Groups[5].Value;
                    type = result.Groups[1].Value;
                }
                obj[0] = temp_date;
                obj[1] = cycle;
                obj[2] = type;
            }
            else if (filename.Contains("UPI_NTSLEQT"))
            {
                var regex = new Regex(@"^([A-Z]+)_([A-Z]+)([0-9]{2})([0-9]{2})([0-9]{2})_([0-9]+[A-Z]+)\.([A-Za-z]+)$");
                var result = regex.Match(filename);
                var temp_date = "";
                var cycle = "";
                var type = "";
                if (result.Success)
                {
                    temp_date = result.Groups[3].Value + "-" + result.Groups[4].Value + "-" + result.Groups[5].Value;
                    cycle = result.Groups[6].Value;
                    type = result.Groups[1].Value + "_" + result.Groups[2].Value;
                }
                obj[0] = temp_date;
                obj[1] = cycle;
                obj[2] = type;
            }

            else if (filename.Contains("MATM_NTSLESF"))
            {
                var regex = new Regex(@"^([A-Z]+)_([A-Z]+)([0-9]{2})([0-9]{2})([0-9]{2})_([0-9]+[A-Z]+)\.([A-Za-z]+)$");
                var result = regex.Match(filename);
                var temp_date = "";
                var cycle = "";
                var type = "";
                if (result.Success)
                {
                    temp_date = result.Groups[3].Value + "-" + result.Groups[4].Value + "-" + result.Groups[5].Value;
                    cycle = result.Groups[6].Value;
                    type = result.Groups[1].Value + "_" + result.Groups[2].Value;
                }
                obj[0] = temp_date;
                obj[1] = cycle;
                obj[2] = type;
            }


            // {
            //    temp_date,
            //    cycle,
            //    type
            //};
            return obj;
        }

        protected void gvFiles_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                objTask.Write("gvFiles_RowCommand start to View files for Extraction & Upload");
                switch (e.CommandName)
                {
                    case "DeleteFile":
                        {
                            objTask.Write("Button Delete Click event. File Name : " + e.CommandArgument.ToString());
                            if (rblExtractUpload.Items[0].Selected)
                            {
                                if (File.Exists(ExtractFilesPath + e.CommandArgument.ToString()))
                                {
                                    objTask.Write("Button Delete Click event. File Name : " + ExtractFilesPath + e.CommandArgument.ToString());
                                    File.Delete(ExtractFilesPath + e.CommandArgument.ToString());
                                    objTask.GetExtractUploadDetails("Extract", gvFiles);
                                    objTask.LabelMessage(lblExtractUploadVal, e.CommandArgument.ToString() + " has been Deleted Successfully...!", "S");
                                    objTask.Write("Button Delete Click event. File Name : " + e.CommandArgument.ToString() + "has been Deleted Successfully...!");
                                }
                                else
                                {
                                    objTask.LabelMessage(lblExtractUploadVal, e.CommandArgument.ToString() + " has been Extracted Successfully. Hence can't be deleted...!", "");
                                }
                            }
                            else
                            {
                                if (File.Exists(UploadFilesPath + e.CommandArgument.ToString()))
                                {
                                    objTask.Write("Button Delete Click event. File Name : " + UploadFilesPath + e.CommandArgument.ToString());
                                    File.Delete(UploadFilesPath + e.CommandArgument.ToString());
                                    objTask.GetExtractUploadDetails("Upload", gvFiles);
                                    objTask.LabelMessage(lblExtractUploadVal, e.CommandArgument.ToString() + " has been Deleted Successfully...!", "S");
                                    objTask.Write("Button Delete Click event. File Name : " + e.CommandArgument.ToString() + "has been Deleted Successfully...!");
                                }
                                else
                                {
                                    objTask.LabelMessage(lblExtractUploadVal, e.CommandArgument.ToString() + " has been Uploaded Successfully. Hence can't be deleted...!", "");
                                }
                            }
                            break;
                        }
                    case "ViewFile":
                        {
                            objTask.Write("Button ViewFile Click event. File Name : " + e.CommandArgument.ToString());
                            if (rblExtractUpload.Items[0].Selected)
                            {
                                if (File.Exists(ExtractFilesPath + e.CommandArgument.ToString()))
                                {
                                    objTask.Write("Button ViewFile Click event. File Name : " + ExtractFilesPath + e.CommandArgument.ToString());
                                    string filePath = e.CommandArgument.ToString() + "|" + "Files~Extraction~Files~" + HttpContext.Current.Session["UserName"].ToString();
                                    OpenFilePopUp(filePath);
                                    objTask.Write("Button ViewFile Click event Completed successfully...!");
                                }
                                else
                                {
                                    objTask.LabelMessage(lblExtractUploadVal, e.CommandArgument.ToString() + " has been Extracted Successfully. Hence can't be View...!", "");
                                }
                            }
                            else
                            {
                                if (File.Exists(UploadFilesPath + e.CommandArgument.ToString()))
                                {
                                    objTask.Write("Button ViewFile Click event. File Name : " + UploadFilesPath + e.CommandArgument.ToString());
                                    string filePath = e.CommandArgument.ToString() + "|" + "Files~Upload~Files~" + HttpContext.Current.Session["UserName"].ToString();
                                    OpenFilePopUp(filePath);
                                    objTask.Write("Button ViewFile Click event Completed successfully...!");
                                }
                                else
                                {
                                    objTask.LabelMessage(lblExtractUploadVal, e.CommandArgument.ToString() + " has been Uploaded Successfully. Hence can't be View...!", "");
                                }
                            }
                            break;
                        }
                    case "ViewExtractFile":
                        {
                            DataTable dt = objTask.Gefileinfo(e.CommandArgument.ToString());

                            if (rblExtractUpload.Items[0].Selected)
                            {
                                if (dt.Rows.Count > 0)
                                {
                                    objTask.Write("Button ViewExtractFile Click event. File Name : " + UploadFilesPath + dt.Rows[0][0].ToString());
                                    if (File.Exists(UploadFilesPath + dt.Rows[0][0].ToString()))
                                    {
                                        objTask.Write("File Name : " + UploadFilesPath + dt.Rows[0][0].ToString());
                                        string filePath = dt.Rows[0][0].ToString() + "|" + "Files~Upload~Files~" + HttpContext.Current.Session["UserName"].ToString();
                                        OpenFilePopUp(filePath);
                                        objTask.Write("Button ViewExtractFile Click event Completed successfully...!");
                                    }
                                }
                                else
                                {
                                    objTask.LabelMessage(lblExtractUploadVal, e.CommandArgument.ToString() + " has been Uploaded Successfully. Hence can't be View...!", "");
                                }
                            }
                            else
                            {
                                objTask.LabelMessage(lblExtractUploadVal, e.CommandArgument.ToString() + " has been Uploaded Successfully. Hence can't be View...!", "");
                            }

                            break;
                        }
                    case "ViewRejectFile":
                        {

                            if (rblExtractUpload.Items[0].Selected)
                            {
                                DataTable dt = objTask.Gefileinfo(e.CommandArgument.ToString());
                                if (dt.Rows.Count > 0)
                                {
                                    objTask.Write("File Name : " + ExtractRejFilesPath + Convert.ToDateTime(dt.Rows[0][1].ToString()).ToString("dd-MMM-yy") + "\\" + e.CommandArgument.ToString());
                                    if (File.Exists(ExtractRejFilesPath + Convert.ToDateTime(dt.Rows[0][1].ToString()).ToString("dd-MMM-yy") + "\\" + e.CommandArgument.ToString()))
                                    {
                                        string filePath = e.CommandArgument.ToString() + "|" + "Files~Extraction~RejectedFiles~" + HttpContext.Current.Session["UserName"].ToString() + "~" + Convert.ToDateTime(dt.Rows[0][1].ToString()).ToString("dd-MMM-yy");
                                        objTask.Write("File Path & File Name : " + filePath);
                                        OpenFilePopUp(filePath);
                                        objTask.Write("Rejected Records viewed successfully......!!!");
                                    }
                                }
                                else
                                {
                                    objTask.LabelMessage(lblExtractUploadVal, e.CommandArgument.ToString() + " Files are not Found...!", "");
                                }
                            }

                            else if (rblExtractUpload.Items[1].Selected)
                            {
                                DataTable dt = objTask.GetfileUploadinfo(e.CommandArgument.ToString());
                                if (rblExtractUpload.Items[1].Selected)
                                {
                                    //if (!File.Exists(UploadRejFilesPath + "Merge_" + e.CommandArgument.ToString()))
                                    //{
                                    //    string[] file1 = File.ReadAllLines(UploadRejFilesPath + "Bad_" + e.CommandArgument.ToString());
                                    //    string[] file2 = File.ReadAllLines(UploadRejFilesPath + "Error_" + e.CommandArgument.ToString());

                                    //    using (StreamWriter writer = File.CreateText(UploadRejFilesPath + "Merge_" + e.CommandArgument.ToString()))
                                    //    {
                                    //        int lineNum = 0;
                                    //        int lineNum1 = 0;
                                    //        while (lineNum < file1.Length)
                                    //        {
                                    //            if (lineNum < file1.Length)
                                    //                writer.WriteLine(file1[lineNum]);

                                    //            lineNum++;
                                    //        }
                                    //        while (lineNum1 < file2.Length)
                                    //        {

                                    //            if (lineNum1 < file2.Length)
                                    //                writer.WriteLine(file2[lineNum1]);
                                    //            lineNum1++;
                                    //        }
                                    //    }
                                    //}
                                    /* GIVEN BY VICKY*/
                                    if (!File.Exists(UploadRejFilesPath + "Merge_" + e.CommandArgument.ToString()))
                                    {
                                        string[] file1 = File.ReadAllLines(UploadRejFilesPath + "Bad_" + e.CommandArgument.ToString());
                                        string[] file2 = File.ReadAllLines(UploadRejFilesPath + "Error_" + e.CommandArgument.ToString());


                                        string line;

                                        using (var sr = new StreamReader(UploadRejFilesPath + "Error_" + e.CommandArgument.ToString()))
                                            for (int i = 0; i < 15; i++)
                                            {
                                                line = sr.ReadLine();
                                                if (line == null)
                                                    break; // there are less than 15 lines in the file
                                            }

                                        StreamReader FileReader = new StreamReader(UploadRejFilesPath + "Error_" + e.CommandArgument.ToString());
                                        string Current_Line = string.Empty;
                                        string write_line = string.Empty;
                                        bool check = true;
                                        int counter = 0;
                                        while (!FileReader.EndOfStream)
                                        {
                                            Current_Line = FileReader.ReadLine();

                                            if (Current_Line.Trim() == "")
                                            { continue; }
                                            if (Current_Line.Contains("Record"))
                                            {
                                                Array.Clear(file2, 0, file2.Length);
                                                file2[counter] = Current_Line;
                                                counter++;
                                                while (check)
                                                {
                                                    Current_Line = FileReader.ReadLine();
                                                    if (Current_Line.Trim() == "")
                                                    { continue; }


                                                    file2[counter] = Current_Line;
                                                    counter++;

                                                    if (Current_Line.Contains("Table U_"))
                                                    {
                                                        break;
                                                    }


                                                }

                                            }


                                        }
                                        using (StreamWriter writer = File.CreateText(UploadRejFilesPath + "Merge_" + e.CommandArgument.ToString()))
                                        {
                                            int lineNum = 0;
                                            int lineNum1 = 0;
                                            while (lineNum < file1.Length)
                                            {
                                                if (lineNum < file1.Length)
                                                    writer.WriteLine(file1[lineNum]);

                                                lineNum++;
                                            }
                                            while (lineNum1 < file2.Length)
                                            {

                                                if (lineNum1 < file2.Length)
                                                    writer.WriteLine(file2[lineNum1]);
                                                lineNum1++;
                                            }
                                        }
                                    }
                                    /* GIVEN BY VICKY*/

                                    if (dt.Rows.Count > 0)
                                    {
                                        objTask.Write("File Name : " + UploadRejFilesPath + Convert.ToDateTime(dt.Rows[0][1].ToString()).ToString("dd-MMM-yy") + "\\" + e.CommandArgument.ToString());
                                        //if (File.Exists(UploadRejFilesPath + Convert.ToDateTime(dt.Rows[0][1].ToString()).ToString("dd-MMM-yy") + "\\" + e.CommandArgument.ToString()))
                                        if (File.Exists(UploadRejFilesPath + "Bad_" + e.CommandArgument.ToString()))
                                        {
                                            //string filePath = e.CommandArgument.ToString() + "|" + "Files~Upload~ErrorLogs~" + Convert.ToDateTime(dt.Rows[0][1].ToString()).ToString("dd-MMM-yy");
                                            string filePath = "Merge_" + e.CommandArgument.ToString() + "|" + "Files~Upload~ErrorLogs~" + HttpContext.Current.Session["UserName"].ToString() + "~";
                                            objTask.Write("File Path & File Name : " + filePath);
                                            OpenFilePopUp(filePath);
                                            objTask.Write("Rejected Records viewed successfully......!!!");
                                        }
                                    }
                                    else
                                    {
                                        objTask.LabelMessage(lblExtractUploadVal, e.CommandArgument.ToString() + " Files are not Found...!", "");
                                    }
                                }
                            }

                            break;
                        }
                }

            }
            catch (Exception Ex)
            {
                objTask.Write("Exception : " + Ex.Message.Replace("'", "").Replace(@"\", ""));
                ShowMsg(Ex.Message.Replace("'", "").Replace(@"\", ""));
            }
        }

        protected void rblExtractUpload_SelectedIndexChanged(object sender, EventArgs e)
        {
            objTask.Write("rblExtractUpload_SelectedIndexChanged button clicked : ");
            chkAllFile.Checked = false;
            if (rblExtractUpload.Items[0].Selected)
            {


                btnExtract.Visible = true;
                btnExtract.Text = "Extract";
                btnUpload.Visible = false;
                BrowseFile.Enabled = true;
                tdSuccessCnt.InnerText = "Extracted Count";
                lblListFile.Text = "List of Extracted/Not Extracted Files";
                objTask.GetExtractUploadDetails("Extract", gvFiles);

            }
            else if (rblExtractUpload.Items[1].Selected)
            {
                rblExtractUpload.Enabled = true;
                rbtnPathType.Enabled = false;
                BrowseFile.Enabled = false;
                btnExtract.Visible = false;
                btnUpload.Visible = true;
                btnUpload.Text = "Upload";
                tdSuccessCnt.InnerText = "Uploaded Count";
                lblListFile.Text = "List of Uploaded/Not Uploaded Files";
                objTask.GetExtractUploadDetails("Upload", gvFiles);
            }
            //else
            //{
            //    btnExtract.Visible = true;
            //    btnExtract.Text = "Decryption";
            //    btnUpload.Visible = false;
            //    BrowseFile.Enabled = true;
            //    objTask.GetExtractUploadDetails("Decryption", gvFiles);
            //}
        }
        protected void rbtnPathType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rbtnPathType.Items[0].Selected)
            {
                BrowseFile.Enabled = false;
            }
            else
            {
                BrowseFile.Enabled = true;
            }
        }
        protected void btnExtract_Click(object sender, EventArgs e)
        {
            objTask.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Extraction Process Started");
            objTask.Write("btnExtract_Click button clicked Extraction Process Started");
            int count = 0;
            if (gvFiles.Rows.Count > 0)
            {

                //  --- Cycle Wise File name checking for MATM  -- Started

                String[] str;
                List<string> list = new List<string>();
                List<string> dtList = new List<string>();
                List<string> rjFiles = new List<string>();

                foreach (GridViewRow gvRow in gvFiles.Rows)
                {
                    if (((CheckBox)gvRow.FindControl("chkFiles")).Checked)
                    {

                        List_Files_Details objFiles1 = new List_Files_Details();
                        LinkButton lbtn = ((LinkButton)gvRow.FindControl("lbtnFileName"));
                        list.Add(lbtn.Text);
                    }
                }

                DataTable dt = new DataTable();
                string combinedString = string.Join(",", list);
                string rejectedString = "";
                if (combinedString.Contains("C_MATM_RPRT_AS_ON_") || combinedString.Contains("ACQRPESF") || combinedString.Contains("AEPS_CARD_PIN_DAILY_REPORT_") || combinedString.Contains("EQT_MATM_TXN_REPORT_"))
                {

                    dt = objTask.checkcycle("F2", combinedString);
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        dtList.Add(dt.Rows[i]["FILELIST"].ToString());

                    }
                    foreach (GridViewRow gvRow1 in gvFiles.Rows)
                    {

                        CheckBox chkSelect = (CheckBox)gvRow1.FindControl("chkFiles");
                        if (chkSelect.Checked)
                        {
                            LinkButton lbtn = ((LinkButton)gvRow1.FindControl("lbtnFileName"));
                            HtmlTableCell tc = (HtmlTableCell)gvRow1.FindControl("tdStatus");
                            if (dtList.Contains(lbtn.Text) && dtList != null)
                            {
                                chkSelect.Checked = true;
                            }
                            else
                            {
                                chkSelect.Checked = false;
                                count = 1;
                                //tc.InnerText = "";
                                //tc.InnerHtml = "<span style='color:red;font-weight: bold;'>" + "Upload All Cycle Files" + "</span>";
                                rjFiles.Add(lbtn.Text);

                            }

                        }
                    }
                    rejectedString = string.Join(",", rjFiles);
                }

                //        //  --- Cycle Wise File name checking for MATM  -- Ended


                //  ---  File name conversion & file conversion -- Started

                List<List_Files_Details> lstFiles = DoFileNameAndFileConversion(gvFiles);

                //  ---  File name conversion & file conversion -- Ended


                //  ---  Extraction Process Begin

                lblExtractUploadVal.Text = "";
                DataTable genConfig = objTask.GetGeneralConfig();
                int e_threadCount = 16;
                int e_fWriteCount = 1000;
                string e_Method = "N";
                string source_id = string.Empty;
                if (genConfig.Rows.Count > 0)
                {
                    DataRow row = genConfig.Rows[0];
                    e_threadCount = Convert.ToInt32(row["EXTRACT_T_COUNT"].ToString());
                    e_fWriteCount = Convert.ToInt32(row["EXTRACT_FWRITE_COUNT"].ToString());
                    e_Method = row["EXTRACT_METHOD"].ToString();
                }
                if (e_Method == "N")
                {
                    Msg = objTask.Extraction_New(gvFiles, lstFiles, e_threadCount, e_fWriteCount);
                }
                else
                {
                    // TODO: Need to apply extraction level conversion and renaming 
                    // source_id=
                    Msg = objTask.Extraction(gvFiles, lstFiles);
                }
                if (count == 0)
                {
                    ShowMsg(Msg);
                    return;
                }
                else
                {
                    //  ---  MATM Alert shown -- Started
                    string AlertMsg = string.Empty;
                    AlertMsg = "Please Upload Remaining Cycle Files:\\n";
                    AlertMsg = AlertMsg + "\\n";
                    int j = 0;
                    for (j = 0; j < rjFiles.Count; j++)
                    {
                        AlertMsg = AlertMsg + (j + 1) + "." + rjFiles[j] + "\\n";
                    }
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + AlertMsg + "');", true);
                    //  ---  MATM Alert shown -- Ended
                }


                objTask.Write("Extraction Process Completed");
                objTask.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Extraction Process Completed");
            }
            else
            {

                if (count == 0)
                {
                    ShowMsg("No Files Available");
                }

            }
            count = 0;
        }
        //protected void btnExtract_Click(object sender, EventArgs e)
        //{
        //    objTask.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Extraction Process Started");
        //    objTask.Write("btnExtract_Click button clicked Extraction Process Started");
        //    int count = 0;
        //    if (gvFiles.Rows.Count > 0)
        //    {

        //        //  --- Cycle Wise File name checking for MATM  -- Started

        //        String[] str;
        //        List<string> list = new List<string>();
        //        List<string> dtList = new List<string>();
        //        List<string> rjFiles = new List<string>();

        //        foreach (GridViewRow gvRow in gvFiles.Rows)
        //        {
        //            if (((CheckBox)gvRow.FindControl("chkFiles")).Checked)
        //            {

        //                List_Files_Details objFiles1 = new List_Files_Details();
        //                LinkButton lbtn = ((LinkButton)gvRow.FindControl("lbtnFileName"));
        //                list.Add(lbtn.Text);
        //            }
        //        }

        //        DataTable dt = new DataTable();
        //        string combinedString = string.Join(",", list);
        //          string rejectedString="";
        //        if (combinedString.Contains("C_MATM_RPRT_AS_ON_") || combinedString.Contains("ACQRPESF") || combinedString.Contains("AEPS_CARD_PIN_DAILY_REPORT_") || combinedString.Contains("EQT_MATM_TXN_REPORT_"))
        //        {

        //            dt = objTask.checkcycle("F2", combinedString);
        //            for (int i = 0; i < dt.Rows.Count; i++)
        //            {
        //                dtList.Add(dt.Rows[i]["FILELIST"].ToString());

        //            }
        //            foreach (GridViewRow gvRow1 in gvFiles.Rows)
        //            {

        //                CheckBox chkSelect = (CheckBox)gvRow1.FindControl("chkFiles");
        //                if (chkSelect.Checked)
        //                {
        //                    LinkButton lbtn = ((LinkButton)gvRow1.FindControl("lbtnFileName"));
        //                    HtmlTableCell tc = (HtmlTableCell)gvRow1.FindControl("tdStatus");
        //                    if (dtList.Contains(lbtn.Text) && dtList != null)
        //                    {
        //                        chkSelect.Checked = true;
        //                    }
        //                    else
        //                    {
        //                        chkSelect.Checked = false;
        //                        count = 1;
        //                        //tc.InnerText = "";
        //                        //tc.InnerHtml = "<span style='color:red;font-weight: bold;'>" + "Upload All Cycle Files" + "</span>";
        //                        rjFiles.Add(lbtn.Text);

        //                    }

        //                }
        //            }
        //              rejectedString=string.Join(",", rjFiles);
        //        }

        //        //  --- Cycle Wise File name checking for MATM  -- Ended

        //        //  ---  File name conversion & file conversion -- Started

        //        List<List_Files_Details> lstFiles = DoFileNameAndFileConversion(gvFiles);

        //        //  ---  File name conversion & file conversion -- Ended

        //        //  ---  Extraction Process Begin

        //        lblExtractUploadVal.Text = "";
        //        DataTable genConfig = objTask.GetGeneralConfig();
        //        int e_threadCount = 16;
        //        int e_fWriteCount = 1000;
        //        string e_Method = "N";

        //        if (genConfig.Rows.Count > 0)
        //        {
        //            DataRow row = genConfig.Rows[0];
        //            e_threadCount = Convert.ToInt32(row["EXTRACT_T_COUNT"].ToString());
        //            e_fWriteCount = Convert.ToInt32(row["EXTRACT_FWRITE_COUNT"].ToString());
        //            e_Method = row["EXTRACT_METHOD"].ToString();
        //        }

        //        if (e_Method == "N")
        //        {
        //            Msg = objTask.Extraction_New(gvFiles, lstFiles, e_threadCount, e_fWriteCount);
        //        }
        //        else
        //        {
        //            // TODO: Need to apply extraction level conversion and renaming 
        //            Msg = objTask.Extraction(gvFiles, lstFiles);
        //        }

        //        if (count == 0)
        //        {
        //            ShowMsg(Msg);
        //            return;
        //        }
        //        else
        //        {
        //            //  ---  MATM Alert shown -- Started
        //            string AlertMsg = string.Empty;
        //            AlertMsg = "Please Upload Remaining Cycle Files:\\n";
        //            AlertMsg = AlertMsg + "\\n";
        //            int j = 0;
        //            for (j = 0; j < rjFiles.Count; j++)
        //            {
        //                AlertMsg = AlertMsg + (j + 1) + "." + rjFiles[j] + "\\n";
        //            }
        //            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + AlertMsg + "');", true);
        //            //  ---  MATM Alert shown -- Ended
        //        }

        //        objTask.Write("Extraction Process Completed");
        //        objTask.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Extraction Process Completed");
        //    }
        //    else
        //    {
        //        if (count == 0)
        //        {
        //            ShowMsg("No Files Available");
        //        }

        //    }
        //    count = 0;
        //}

        private void checkCycleWise(GridView _gvFiles)
        {
            foreach (GridViewRow gr in _gvFiles.Rows)
            {
                if (((CheckBox)gr.FindControl("chkFiles")).Checked)
                {
                    LinkButton lbtn = ((LinkButton)gr.FindControl("lbtnFileName"));
                    string _browsedFileNameSelected = lbtn.Text;  //  old file name
                    string _newFile = "";
                    bool performDeleteOnExtract = true;
                    string uploadFileName_Extension = Path.GetExtension(_browsedFileNameSelected).Replace(".", "");
                    if (_browsedFileNameSelected.ToUpper().Contains("SVS CLOSED LOAN RECEIPT REPORT"))
                    {
                    }
                }
            }
        }

        protected List<List_Files_Details> DoFileNameAndFileConversion(GridView _gvFiles)
        {
            List<List_Files_Details> _lstFiles = new List<List_Files_Details>();
            foreach (GridViewRow gr in _gvFiles.Rows)
            {
                if (((CheckBox)gr.FindControl("chkFiles")).Checked)
                {
                    LinkButton lbtn = ((LinkButton)gr.FindControl("lbtnFileName"));
                    string _browsedFileNameSelected = lbtn.Text;  //  old file name
                    string _newFile = "";
                    bool performDeleteOnExtract = true;
                    string uploadFileName_Extension = Path.GetExtension(_browsedFileNameSelected).Replace(".", "");
                    if (_browsedFileNameSelected.ToUpper().Contains("SVS CLOSED LOAN RECEIPT REPORT"))
                    {
                        //  File Convertion & Name Conversion
                        _newFile = ExtractFilesPath + "SVS_CLOSED_LOAN_RECEIPT_REPORT" + "120322" + ".CSV";
                        fConvert.getExcelData(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(), ExtractFilesPath, _newFile, _browsedFileNameSelected.Trim().ToUpper());

                    }

                    else if (_browsedFileNameSelected.ToUpper().Contains("ETCTRANSACTIONREPORT_"))
                    {
                        //  File Convertion & Name Conversion
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(".XLSX", "").Trim().ToUpper() + ".CSV";
                        fConvert.getExcelData(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(), ExtractFilesPath, _newFile, _browsedFileNameSelected.Trim().ToUpper());

                    }
                    //name_conversion(_browsedFileNameSelected.Trim());
                    //_browsedFileNameSelected.ToUpper().Contains("ISSRPEQT") || _browsedFileNameSelected.ToUpper().Contains("ACQRPEQT") ||
                    else if ( _browsedFileNameSelected.ToUpper().Contains("ISSRPEQ1"))
                    {
                        //  Name Conversion
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(15, 2) + "_" + _browsedFileNameSelected.Substring(0, 14) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                        File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);
                    }
                    //else if (_browsedFileNameSelected.ToUpper().Contains("ISSRPEQ1"))
                    //{
                    //    //  Name Conversion
                    //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(15, 2) + "_" + _browsedFileNameSelected.Substring(0, 14) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                    //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);
                    //}
                    //else if (_browsedFileNameSelected.ToUpper().Contains("IMPS_INWARD"))
                    //{
                    //    //  Name Conversion
                    //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(0, 11) + _browsedFileNameSelected.Substring(26, 11) + "_" + _browsedFileNameSelected.Substring(12, 2) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                    //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);
                    //}
                    //else if (_browsedFileNameSelected.ToUpper().Contains("IMPS_OUTWARD"))
                    //{
                    //    //  Name Conversion
                    //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(0, 12) + _browsedFileNameSelected.Substring(27, 11) + "_" + _browsedFileNameSelected.Substring(13, 2) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                    //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);

                    //}
                    //else if (_browsedFileNameSelected.ToUpper().Contains("UPI_INWARD"))
                    //{
                    //    // Name Conversion
                    //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(11, 2) + "_" + _browsedFileNameSelected.Substring(0, 10) + _browsedFileNameSelected.Substring(25, 11) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                    //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);

                    //}
                    else if (_browsedFileNameSelected.ToUpper().Contains("UPIMANDATER"))
                    {
                        //  Name Conversion
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(0, 10) + _browsedFileNameSelected.Substring(20, 6) + "_" + _browsedFileNameSelected.Substring(27, 2) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                        File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);

                    }
                    //else if (_browsedFileNameSelected.ToUpper().Contains("UPI_OUTWARD"))
                    //{
                    //    //   Name Conversion
                    //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(12, 2) + "_" + _browsedFileNameSelected.Substring(0, 11) + _browsedFileNameSelected.Substring(26, 11) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                    //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);

                    //}
                    //else if (_browsedFileNameSelected.ToUpper().Contains("UPIRAWDATAACQ") || _browsedFileNameSelected.ToUpper().Contains("UPIRAWDATAISS"))
                    //{
                    //    //  Name Conversion
                    //    // _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(23, 2) + "_" + _browsedFileNameSelected.Substring(0, 22) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                    //    //NEW FORMAT 3.0
                    //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(23, 2) + "_" + _browsedFileNameSelected.Substring(0, 22) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                    //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);


                    //}
                        //upi iccw
                    //else if (_browsedFileNameSelected.ToUpper().Contains("UPINFSRAWDATAACQEQT"))
                    //{
                    //    //  Name Conversion
                    //    // _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(23, 2) + "_" + _browsedFileNameSelected.Substring(0, 22) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                    //    //NEW FORMAT 3.0
                    //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(26, 2) + "_" + _browsedFileNameSelected.Substring(0, 25) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                    //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);


                    //}
                    //Upi Global
                    //else if (_browsedFileNameSelected.ToUpper().Contains("UPIGLOBALRAWDATAACQEQT"))
                    //{
                    //    //  Name Conversion
                    //    // _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(23, 2) + "_" + _browsedFileNameSelected.Substring(0, 22) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                    //    //NEW FORMAT 3.0
                    //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(29, 2) + "_" + _browsedFileNameSelected.Substring(0, 28) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                    //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);


                    //}
                    //else if (_browsedFileNameSelected.ToUpper().Contains("UPIMERCHANTRAWDATAACQEQT") || _browsedFileNameSelected.ToUpper().Contains("UPIMERCHANTRAWDATAISSEQT"))
                    //{
                    //    //  Name Conversion
                    //    // _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(31, 2) + "_" + _browsedFileNameSelected.Substring(0, 30) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                    //    //NEW FORMAT 3.0
                    //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(31, 2) + "_" + _browsedFileNameSelected.Substring(0, 30) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                    //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);


                    //}
                    //else if (_browsedFileNameSelected.ToUpper().Contains("UPIBBPMERCHANTRAWDATAACQEQT") || _browsedFileNameSelected.ToUpper().Contains("UPIBBPMERCHANTRAWDATAISSEQT"))
                    //{
                    //    //  Name Conversion
                    //    //NEW FORMAT 3.0 ---- NEW UPI BBP MERCHANT FILE
                    //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(34, 2) + "_" + _browsedFileNameSelected.Substring(0, 33) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                    //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);


                    //}
                    else if (_browsedFileNameSelected.ToUpper().Contains("UPI_RAWDATAACQ") || _browsedFileNameSelected.ToUpper().Contains("UPI_RAWDATAISS"))
                    {
                        //  Name Conversion
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(24, 2) + "_" + _browsedFileNameSelected.Substring(0, 23) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                        File.Move(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);

                    }
                    else if (_browsedFileNameSelected.ToUpper().Contains("UPI_MERCHANTRAWDATAACQEQT") || _browsedFileNameSelected.ToUpper().Contains("UPI_MERCHANTRAWDATAISSEQT"))
                    {
                        //  Name Conversion 
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(32, 2) + "_" + _browsedFileNameSelected.Substring(0, 31) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                        File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);

                    }

                    //else if (_browsedFileNameSelected.ToUpper().Contains("UPI ADJUSTMENT REPORT"))
                    //{
                    //       Name Conversion
                    //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(36, 2) + "_" + _browsedFileNameSelected.Substring(0, 35).Replace(" ", "_").ToUpper() + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4).ToUpper();
                    //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);

                    //}
                    else if (_browsedFileNameSelected.ToUpper().Contains("NEFTINCOMINGTRANSACTIONREPORT"))
                    {
                        //  File Convertion & Name Conversion
                        string file = _browsedFileNameSelected.Trim().ToUpper();
                        var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([A-Z]+)\.([A-Za-z]+)$");
                        //var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)\.([A-Za-z]+)$");
                        var result = regex.Match(file);
                        string _fileNameCreditTxn = "NEFT_IN_CREDIT_TXN";
                        string _fileName = "";
                        string _fileDate = "";
                        string _fileExt = "";
                        if (result.Success)
                        {
                            _fileName = result.Groups[1].Value;
                            _fileDate = result.Groups[2].Value;
                            var tempDt = DateTime.ParseExact(_fileDate, new string[] { "d-M-yyyy", "dd-MM-yyyy" }, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                            _fileDate = tempDt.ToString("dd-MMM-yyyy").ToUpper();
                            _fileExt = result.Groups[3].Value;
                            _newFile = ExtractFilesPath + _fileNameCreditTxn.ToUpper() + "_" + _fileDate + ".CSV";
                            bool reader = fConvert.ExcelReader_NEFTInward(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                                  _newFile);
                        }
                        else
                        {
                            objTask.Write("Files Name & Path : ");
                        }

                    }
                    else if (_browsedFileNameSelected.ToUpper().Contains("NEFTOUTGOINGTRANSACTIONREPORT"))
                    {
                        //  File Convertion & Name Conversion
                        string file = _browsedFileNameSelected.Trim().ToUpper();
                        var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([A-Z]+)\.([A-Za-z]+)$");
                        //var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)\.([A-Za-z]+)$");
                        var result = regex.Match(file);
                        string _fileNameDebitTxn = "NEFT_OUT_DEBIT_TXN";
                        string _fileNameReturnTxn = "NEFT_OUT_RETURN_TXN";
                        string _fileName = "";
                        string _fileDate = "";
                        string _fileExt = "";
                        if (result.Success)
                        {
                            _fileName = result.Groups[1].Value;
                            _fileDate = result.Groups[2].Value;
                            var tempDt = DateTime.ParseExact(_fileDate, new string[] { "d-M-yyyy", "dd-MM-yyyy" }, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                            _fileDate = tempDt.ToString("dd-MMM-yyyy").ToUpper();
                            _fileExt = result.Groups[3].Value;
                            string _newFile1 = ExtractFilesPath + _fileNameDebitTxn.ToUpper() + "_" + _fileDate + ".CSV";
                            string _newFile2 = ExtractFilesPath + _fileNameReturnTxn.ToUpper() + "_" + _fileDate + ".CSV";
                            _newFile = _newFile1 + ";" + _newFile2;
                            bool reader = fConvert.ExcelReader_NEFTOutward(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                                  _newFile1,
                                                  _newFile2);

                        }
                        else
                        {
                            objTask.Write("Files Name & Path : ");
                        }
                    }
                    else if (_browsedFileNameSelected.ToUpper().Contains("NEFTISOINCOMINGTRANSACTIONREPORT"))
                    {
                        //  File Convertion & Name Conversion
                        string file = _browsedFileNameSelected.Trim().ToUpper();
                        //var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([A-Z]+)\.([A-Za-z]+)$");
                        var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([0-9_]+)\.([A-Za-z]+)$");
                        //var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)\.([A-Za-z]+)$");
                        var result = regex.Match(file);
                        string _fileNameCreditTxn = "NEFT_ISO_IN_CREDIT_TXN";
                        string _fileName = "";
                        string _fileDate = "";
                        string _fileTime = "";
                        string _fileExt = "";
                        if (result.Success)
                        {
                            _fileName = result.Groups[1].Value;
                            _fileDate = result.Groups[2].Value;
                            _fileTime = result.Groups[3].Value;
                            var tempDt = DateTime.ParseExact(_fileDate, new string[] { "ddMMyyyy", "dd-MM-yyyy" }, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                            _fileDate = tempDt.ToString("dd-MMM-yyyy").ToUpper();
                            // _fileExt = result.Groups[3].Value;
                            _newFile = ExtractFilesPath + _fileNameCreditTxn.ToUpper() + "_" + _fileDate + "_" + _fileTime + ".CSV";
                            bool reader = fConvert.ExcelReader_NEFTInward(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                                  _newFile);
                        }
                        else
                        {
                            objTask.Write("Files Name & Path : ");
                        }

                    }
                    else if (_browsedFileNameSelected.ToUpper().Contains("NEFTISOOUTGOINGTRANSACTIONREPORT"))
                    {
                        //  File Convertion & Name Conversion
                        string file = _browsedFileNameSelected.Trim().ToUpper();
                        var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([0-9_]+)\.([A-Za-z]+)$");
                        //var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([A-Z]+)\.([A-Za-z]+)$");
                        //var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)\.([A-Za-z]+)$");
                        var result = regex.Match(file);
                        string _fileNameDebitTxn = "NEFT_ISO_OUT_DEBIT_TXN";
                        string _fileNameReturnTxn = "NEFT_ISO_OUT_RETURN_TXN";
                        string _fileName = "";
                        string _fileDate = "";
                        string _fileTime = "";
                        string _fileExt = "";
                        if (result.Success)
                        {
                            _fileName = result.Groups[1].Value;
                            _fileDate = result.Groups[2].Value;
                            var tempDt = DateTime.ParseExact(_fileDate, new string[] { "d-M-yyyy", "dd-MM-yyyy" }, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                            _fileDate = tempDt.ToString("dd-MMM-yyyy").ToUpper();
                            _fileTime = result.Groups[3].Value;
                            _fileExt = result.Groups[4].Value;
                            string _newFile1 = ExtractFilesPath + _fileNameDebitTxn.ToUpper() + "_" + _fileDate + "_" + _fileTime + ".CSV";
                            string _newFile2 = ExtractFilesPath + _fileNameReturnTxn.ToUpper() + "_" + _fileDate + "_" + _fileTime + ".CSV";
                            _newFile = _newFile1 + ";" + _newFile2;
                            bool reader = fConvert.ExcelReader_NEWNEFTOutward(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                                  _newFile1,
                                                  _newFile2);

                        }
                        else
                        {
                            objTask.Write("Files Name & Path : ");
                        }
                    }

                    else if (_browsedFileNameSelected.ToUpper().Contains("VF-AXIS"))
                    {
                        //  File Convertion & Name Conversion


                        string file = _browsedFileNameSelected.Trim().ToUpper();
                        var regex = new Regex(@"^[0-9]+ VF-AXIS ([0-9]{2}-[0-9]{2}-[0-9]{4}).XLSX$");
                        var result = regex.Match(file);
                        string fileDate = "";
                        if (result.Success)
                        {
                            DateTime dateTime;
                            if (DateTime.TryParseExact(result.Groups[1].Value, "dd-MM-yyyy", CultureInfo.InvariantCulture,
                                                        DateTimeStyles.None, out dateTime))
                            {
                                fileDate = result.Groups[1].Value;
                                string _fileName = "NON_ESFB_VF_AXIS_" + fileDate;
                                _newFile = ExtractFilesPath + _fileName.ToUpper() + ".CSV";
                                bool reader = fConvert.ExcelReader_NonESFB(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                                  _newFile);
                            }
                            else
                            {
                                objTask.Write("Files Name & Path : ");
                            }
                        }
                        else
                        {
                            objTask.Write("Files Name & Path : ");
                        }
                    }
                    else if (_browsedFileNameSelected.ToUpper().Contains("SME AXIS"))
                    {
                        //  File Convertion & Name Conversion

                        string file = _browsedFileNameSelected.Trim().ToUpper();
                        var regex = new Regex(@"^[0-9]+ SME AXIS ([0-9]{2}-[0-9]{2}-[0-9]{4}).XLSX$");
                        var result = regex.Match(file);
                        string fileDate = "";
                        if (result.Success)
                        {
                            DateTime dateTime;
                            if (DateTime.TryParseExact(result.Groups[1].Value, "dd-MM-yyyy", CultureInfo.InvariantCulture,
                                                        DateTimeStyles.None, out dateTime))
                            {
                                fileDate = result.Groups[1].Value;
                                string _fileName = "NON_ESFB_SME_AXIS_" + fileDate;
                                _newFile = ExtractFilesPath + _fileName.ToUpper() + ".CSV";
                                bool reader = fConvert.ExcelReader_NonESFB(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                                  _newFile);
                            }
                            else
                            {
                                objTask.Write("Files Name & Path : ");
                            }

                        }
                        else
                        {
                            objTask.Write("Files Name & Path : ");
                        }
                    }
                    else if (_browsedFileNameSelected.ToUpper().Contains("VF SBI"))
                    {
                        //  File Convertion & Name Conversion


                        string file = _browsedFileNameSelected.Trim().ToUpper();
                        var regex = new Regex(@"^VF SBI ([0-9]{2}-[0-9]{2}-[0-9]{4}).XLSX$");
                        var result = regex.Match(file);
                        string fileDate = "";
                        if (result.Success)
                        {
                            DateTime dateTime;
                            if (DateTime.TryParseExact(result.Groups[1].Value, "dd-MM-yyyy", CultureInfo.InvariantCulture,
                                                        DateTimeStyles.None, out dateTime))
                            {
                                fileDate = result.Groups[1].Value;
                                string _fileName = "NON_ESFB_VF_SBI_" + fileDate;
                                _newFile = ExtractFilesPath + _fileName.ToUpper() + ".CSV";
                                bool reader = fConvert.ExcelReader_NonESFB(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                                          _newFile);

                            }
                            else
                            {
                                objTask.Write("Files Name & Path : ");
                            }

                        }
                        else
                        {
                            objTask.Write("Files Name & Path : ");
                        }
                    }
                    else if (_browsedFileNameSelected.ToUpper().Contains("OPTRANSACTIONHISTORY"))
                    {
                        //  File Convertion & Name Conversion

                        string file = _browsedFileNameSelected.Trim().ToUpper();
                        var regex = new Regex(@"^OPTRANSACTIONHISTORYUX3([0-9]{2}-[0-9]{2}-[0-9]{4}).XLS$");
                        var result = regex.Match(file);
                        string fileDate = "";
                        if (result.Success)
                        {
                            DateTime dateTime;
                            if (DateTime.TryParseExact(result.Groups[1].Value, "dd-MM-yyyy", CultureInfo.InvariantCulture,
                                                        DateTimeStyles.None, out dateTime))
                            {
                                fileDate = result.Groups[1].Value;
                                string _fileName = "OPTRANSACTIONHISTORYUX3" + fileDate;
                                _newFile = ExtractFilesPath + _fileName.ToUpper() + ".CSV";
                                using (Workbook workbook = new Workbook())
                                {
                                    workbook.LoadFromFile(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper());
                                    Worksheet sheet = workbook.Worksheets[0];
                                    sheet.SaveToFile(ExtractFilesPath + _fileName.ToUpper() + ".CSV", "^", Encoding.UTF8);
                                    StreamReader file1 = new StreamReader(NeftTempCSVFilesPath + _fileName.ToUpper() + ".CSV");
                                    string str = file1.ReadToEnd();
                                    file1.Close();
                                    str = str.Replace("\"", "");
                                    StreamWriter sw = File.AppendText(_newFile);
                                    sw.WriteLine(str);
                                    sw.Close();
                                }

                            }
                            else
                            {
                                objTask.Write("Files Name & Path : ");
                            }

                        }
                        else
                        {
                            objTask.Write("Files Name & Path : ");
                        }
                    }
                    else if (_browsedFileNameSelected.ToUpper().Contains("RADIANT_VF") || _browsedFileNameSelected.ToUpper().Contains("RADIANT_SME"))
                    {
                        //  File Convertion & Name Conversion

                        objTask.Write("Files Name & Path : " + ExcelUploadPath + _browsedFileNameSelected.Trim().ToUpper());

                        string actualName = _browsedFileNameSelected.Trim().ToUpper();

                        var regex = new Regex(@"^([0-9]{1})([A-Z_]+)([A-Z_]+)([0-9]{2})-([0-9]{2})-([0-9]{4})\.([A-Za-z]+)$");

                        var result = regex.Match(actualName);

                        if (result.Success)
                        {
                            string fileDate = ChangeDateFormat("dd-MM-yyyy", "dd-MM-yy", result.Groups[2].Value + "-" + result.Groups[3].Value + "-" + result.Groups[4].Value);
                            _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV");
                            fConvert.ExcelReader_Radiant(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                   _newFile);
                        }
                        else
                        {
                            objTask.Write("Files Name & Path : ");
                        }

                    }
                    else if (_browsedFileNameSelected.ToUpper().Contains("WORLDLINE"))
                    {
                        //  File Convertion & Name Conversion

                        objTask.Write("Files Name & Path : " + ExcelUploadPath + _browsedFileNameSelected.Trim().ToUpper());
                        //hpfPostedFile.SaveAs(ExcelUploadPath + _browsedFileNameSelected.Trim().Replace(" ", "_").ToUpper());

                        string actualName = _browsedFileNameSelected.Trim().ToUpper();

                        var regex = new Regex(@"^([0-9]{1})([A-Z_]+)([A-Z_]+)([0-9]{2})-([0-9]{2})-([0-9]{4})\.([A-Za-z]+)$");

                        var result = regex.Match(actualName);

                        if (result.Success)
                        {

                            string fileDate = ChangeDateFormat("dd-MM-yyyy", "dd-MM-yy", result.Groups[4].Value + "-" + result.Groups[5].Value + "-" + result.Groups[6].Value);
                            _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV");
                            fConvert.ExcelReader_WL(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                   _newFile);
                        }
                        else
                        {
                            objTask.Write("Files Name & Path : ");
                        }
                    }

                    else if (_browsedFileNameSelected.ToUpper().Contains("RMU_BR_") || _browsedFileNameSelected.ToUpper().Contains("RMU_VR_"))
                    {
                        objTask.Write("Files Name & Path : " + ExcelUploadPath + _browsedFileNameSelected.Trim().ToUpper());
                        string folderPath = HttpContext.Current.Session["UserName"] != null ? HttpContext.Current.Session["UserName"].ToString() : "DefaultUsername";
                        string ExtractFilePath = Path.Combine(Server.MapPath(@"Files\Extraction\Files\"), folderPath);
                        string brFilepathIp = ExtractFilePath;
                        string brFilepathOp = ExcelUploadPath;
                        string exFileName = _browsedFileNameSelected.Trim().ToUpper();
                        string basePath = Path.Combine(Server.MapPath(@"Files\Extraction\Files\"), folderPath);

                        try
                        {
                            string b = string.Empty;
                            b = fConvert.ExcelReader_RAWBR(brFilepathIp, basePath, exFileName);
                            _newFile = b;
                        }
                        catch (Exception ex)
                        {
                            objTask.Write("Files Name & Path : ");
                        }

                    }
                    //else if (_browsedFileNameSelected.ToUpper().Contains("_BR_"))
                    //{
                    //    //  File Convertion & Name Conversion

                    //    objTask.Write("Files Name & Path : " + ExcelUploadPath + _browsedFileNameSelected.Trim().ToUpper());
                    //    //hpfPostedFile.SaveAs(ExcelUploadPath + _browsedFileNameSelected.Trim().Replace(" ", "_").ToUpper());

                    //    string actualName = _browsedFileNameSelected.Trim().ToUpper();

                    //    string file = _browsedFileNameSelected.Trim().ToUpper();

                    //    try
                    //    {
                    //        _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV");
                    //        fConvert.ExcelReader_RAWOutputRMU(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                    //             _newFile, "|");
                    //    }
                    //    catch (Exception ex)
                    //    {
                    //        objTask.Write("Files Name & Path : ");
                    //    }
                    //}
                    //////////////

                 //else if (_browsedFileNameSelected.ToUpper().Contains("_BR_"))
                    //{
                    //    List<string> browsedFileNameSelected = new List<string>();
                    //    foreach (GridViewRow grs in _gvFiles.Rows)
                    //    {


                 //        CheckBox chkFiles = (CheckBox)grs.FindControl("chkFiles");
                    //        LinkButton lbtnFileName = (LinkButton)grs.FindControl("lbtnFileName");
                    //        // Check if the CheckBox is checked
                    //        if (chkFiles.Checked)
                    //        {
                    //            // Append the filename to _browsedFileNameSelected
                    //            browsedFileNameSelected.Add(lbtnFileName.Text); // You can use a delimiter like ';' if you have multiple filenames
                    //        }
                    //    }
                    //    if (!string.IsNullOrEmpty(_browsedFileNameSelected))
                    //    {
                    //        _browsedFileNameSelected = _browsedFileNameSelected.TrimEnd(';');
                    //    }
                    //    string[] fileNames = browsedFileNameSelected.ToArray();
                    //     string sourceFilePath = "path_to_source_file.xlsx";
                    //    //_browsedFileNameSelected.Split(';');
                    //    //string sheetName1 = "Sheet1";
                    //    //string sheetName2 = "Sheet2";
                    //    string outputFileName = "CombinedOutput.xlsx";
                    //    string outputFolderPath = Server.MapPath(@"Files\RMU_NEW\");
                    //    //string[] fileNames = _browsedFileNameSelected.Trim().ToUpper();
                    //    ExcelSplitter combiner = new ExcelSplitter();
                    //    combiner.SplitSheets(sourceFilePath, outputFolderPath);
                    //}

                     //////////////

                 //else if (_browsedFileNameSelected.ToUpper().Contains("_MAN_"))
                    //{
                    //    //  File Convertion & Name Conversion

                 //    objTask.Write("Files Name & Path : " + ExcelUploadPath + _browsedFileNameSelected.Trim().ToUpper());
                    //    //hpfPostedFile.SaveAs(ExcelUploadPath + _browsedFileNameSelected.Trim().Replace(" ", "_").ToUpper());

                 //    string actualName = _browsedFileNameSelected.Trim().ToUpper();

                 //    string file = _browsedFileNameSelected.Trim().ToUpper();

                 //    try
                    //    {
                    //        _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV");
                    //        fConvert.ExcelReader_RAWOutput(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                    //             _newFile, "|");
                    //    }
                    //    catch (Exception ex)
                    //    {
                    //        objTask.Write("Files Name & Path : ");
                    //    }
                    //}
                    else if (_browsedFileNameSelected.ToUpper().Contains("_MAN_"))
                    {
                        //  File Convertion & Name Conversion

                        objTask.Write("Files Name & Path : " + ExcelUploadPath + _browsedFileNameSelected.Trim().ToUpper());
                        //hpfPostedFile.SaveAs(ExcelUploadPath + _browsedFileNameSelected.Trim().Replace(" ", "_").ToUpper());

                        string actualName = _browsedFileNameSelected.Trim().ToUpper();

                        string file = _browsedFileNameSelected.Trim().ToUpper();

                        try
                        {
                            _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV");
                            fConvert.ExcelReader_RAWOutput(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                 _newFile, "|");
                        }
                        catch (Exception ex)
                        {
                            objTask.Write("Files Name & Path : ");
                        }
                    }


                    else if (_browsedFileNameSelected.ToUpper().Contains("SVS_UNO"))
                    {
                        //  File Convertion & Name Conversion

                        objTask.Write("Files Name & Path : " + ExcelUploadPath + _browsedFileNameSelected.Trim().ToUpper());
                        //hpfPostedFile.SaveAs(ExcelUploadPath + _browsedFileNameSelected.Trim().Replace(" ", "_").ToUpper());

                        string actualName = _browsedFileNameSelected.Trim().ToUpper();

                        string file = _browsedFileNameSelected.Trim().ToUpper();

                        try
                        {
                            _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV");
                            fConvert.ExcelReader_RAWOutput(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                 _newFile, "|");
                        }
                        catch (Exception ex)
                        {
                            objTask.Write("Files Name & Path : ");
                        }
                    }
                    else if (_browsedFileNameSelected.ToUpper().Contains("GL_ACCT_") || _browsedFileNameSelected.ToUpper().Contains("SELF_REGISTRATION-CBS") || _browsedFileNameSelected.Contains("TAG_ISSUANCE-CBS") || _browsedFileNameSelected.Contains("TAG_RECHARGE-CBS"))
                    {
                        //  File Convertion & Name Conversion

                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(".XLSX", "").Trim().ToUpper() + ".CSV";
                        fConvert.getExcelData(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(), ExtractFilesPath, _newFile, _browsedFileNameSelected.Trim().ToUpper());

                    }
                    else if (_browsedFileNameSelected.ToUpper().Contains("PV_EQUITASETC_"))
                    {
                        //  File Convertion & Name Conversion

                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(".XLS", "").Trim().ToUpper() + ".CSV";
                        fConvert.getExcelData(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(), ExtractFilesPath, _newFile, _browsedFileNameSelected.Trim().ToUpper());

                    }
                    else if (_browsedFileNameSelected.ToUpper().Contains("ACQRPESF"))
                    {
                        //  Name Conversion
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(15, 2) + "_" + _browsedFileNameSelected.Substring(0, 14) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                        File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);
                    }
                    else if (_browsedFileNameSelected.ToUpper().Contains("ISSRPESF"))
                    {
                        //  Name Conversion
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(15, 2) + "_" + _browsedFileNameSelected.Substring(0, 14) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                        File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);
                    }
                    else if (_browsedFileNameSelected.ToUpper().Contains("AEPS_CARD_PIN_DAILY_REPORT"))
                    {
                        //  Name Conversion
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(27, 2) + "_" + _browsedFileNameSelected.Substring(0, 26) + "_" + _browsedFileNameSelected.Substring(30, 10) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                        File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);
                    }


                    //else if (_browsedFileNameSelected.ToUpper().Contains("ACQRPESU"))
                    //{
                    //    //  Name Conversion
                    //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(15, 2) + "_" + _browsedFileNameSelected.Substring(0, 14) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                    //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);
                    //}
                    //else if (_browsedFileNameSelected.ToUpper().Contains("ISSRPESU"))
                    //{
                    //    //  Name Conversion
                    //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(15, 2) + "_" + _browsedFileNameSelected.Substring(0, 14) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                    //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);
                    //}
                    //else if (_browsedFileNameSelected.ToUpper().Contains("AEPS_DAILY_TXN_REPORT_"))
                    //{
                    //    //  Name Conversion
                    //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(0, 30) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                    //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);
                    //}
                    else if (_browsedFileNameSelected.ToUpper().Contains("GRIDDATA_CH"))
                    {
                        //  Name Conversion
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(0, 11) + "_" + _browsedFileNameSelected.Substring(19, 6) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                        File.Move(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);

                    }
                    else if (_browsedFileNameSelected.ToUpper().Contains("EQT_MATM_TXN_REPORT"))
                    {
                        //   Name Conversion
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(20, 2) + "_" + _browsedFileNameSelected.Substring(0, 19).Replace(" ", "_").ToUpper() + "_" + _browsedFileNameSelected.Substring(23, 8) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4).ToUpper();
                        File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);

                    }

                   // else if (_browsedFileNameSelected.ToUpper().Contains("EQT_MATM_TXN_REPORT_"))
                    //{
                    //   Name Conversion
                    //   _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(20, 2) + "_" + _browsedFileNameSelected.Substring(0, 19).Replace(" ", "_").ToUpper() + "_" + _browsedFileNameSelected.Substring(23, 8) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4).ToUpper();
                    //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);

                  //  }
                    else if (_browsedFileNameSelected.ToUpper().Contains("EQT_CONSOLIDATED_MATM_TXN_REPORT_"))
                    {
                        //  Name Conversion
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(0, 41) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                        File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);
                    }
                    //else if (_browsedFileNameSelected.ToUpper().Contains("ACCOUNT_STATEMENT_OF_TXN_"))
                    //{
                    //    try
                    //    {
                    //        _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV");
                    //        fConvert.ExcelReader_RAWOutput(ExtractFilesPath + _browsedFileNameSelected.Trim().Replace(" ", "_").ToUpper(),
                    //             _newFile, "^");
                    //    }
                    //    catch (Exception ex)
                    //    {
                    //        objTask.Write("Files Name & Path : ");
                    //    }
                    //}
                    else if (_browsedFileNameSelected.ToUpper().Contains("RTGSINCOMINGREPORT"))
                    {
                        try
                        {
                            if (_browsedFileNameSelected.Contains("EOD"))
                            {
                                _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV").Replace("_EOD", "");
                                //fConvert.ExcelReaderByOpenXML(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                //     _newFile, "|");
                                fConvert.ExcelReader_RAWOutput(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                          _newFile, "|");
                            }
                            else
                            {
                                _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "-").ToUpper().Replace(".XLSX", ".CSV");
                                //fConvert.ExcelReaderByOpenXML(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                //     _newFile, "|");
                                fConvert.ExcelReader_RAWOutput(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                          _newFile, "|");
                            }

                        }
                        catch (Exception ex)
                        {
                            objTask.Write("Files Name & Path : ");
                        }
                    }
                    else if (_browsedFileNameSelected.ToUpper().Contains("RTGSOUTGOINGREPORT"))
                    {
                        try
                        {
                            if (_browsedFileNameSelected.Contains("EOD"))
                            {
                                _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV").Replace("_EOD", "");
                                //fConvert.ExcelReaderByOpenXML(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                //     _newFile, "|");
                                fConvert.ExcelReader_RAWOutput(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                          _newFile, "|");
                            }
                            else
                            {
                                _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "-").ToUpper().Replace(".XLSX", ".CSV");
                                fConvert.ExcelReader_RAWOutput(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                           _newFile, "|");
                            }
                        }
                        catch (Exception ex)
                        {
                            objTask.Write("Files Name & Path : ");
                        }
                    }
                    //else if (_browsedFileNameSelected.ToUpper().Contains("TRANSACTIONREPORT"))
                    //{
                    //    try
                    //    {

                    //        _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(0, 17) + _browsedFileNameSelected.Substring(18, 10) + ".CSV";
                    //        fConvert.getExcelData(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(), ExtractFilesPath, _newFile, _browsedFileNameSelected.Trim().ToUpper());
                    //        File.Delete(ExtractFilesPath + _browsedFileNameSelected.Trim());
                    //    }
                    //    catch (Exception ex)
                    //    {
                    //        objTask.Write("Files Name & Path : ");
                    //    }
                    //}
                    else if (_browsedFileNameSelected.ToUpper().Contains("NGRTGS"))
                    {
                        try
                        {
                            _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "_").ToUpper().Replace(".XLS", ".CSV");
                            fConvert.ExcelReaderBySpireXLS2(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                 _newFile, "|", new int[] { 2, 4, 5, 9, 14, 17 });
                        }
                        catch (Exception ex)
                        {
                            objTask.Write("Files Name & Path : ");
                        }
                    }
                    else if (_browsedFileNameSelected.ToUpper().Contains("RGBALCONS"))
                    {
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(".XLS", "").Trim().ToUpper() + ".CSV";
                        fConvert.RoundFigureConvert(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(), ExtractFilesPath, _newFile, _browsedFileNameSelected.Trim().ToUpper());

                    }
                    else if (_browsedFileNameSelected.ToUpper().Contains("GL_SET"))
                    {
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(".XLSX", "").Trim().ToUpper() + ".CSV";
                        fConvert.rptvsglRoundFigureConvert(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(), ExtractFilesPath, _newFile, _browsedFileNameSelected.Trim().ToUpper());

                    }
                    else if (_browsedFileNameSelected.ToUpper().Contains("LOAN_ACCOUNT_BALANCE_DPD_"))
                    {
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(".XLSB", "").Trim().ToUpper() + ".CSV";
                        fConvert.rptvsglLoanRoundFigureConvert(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(), ExtractFilesPath, _newFile, _browsedFileNameSelected.Trim().ToUpper());

                    }
                    //NEFT RBI

                    else if (_browsedFileNameSelected.ToUpper().Contains("RBI_STATEMENT_39655101001_"))
                    {
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(".XLS", "").Trim().ToUpper() + ".CSV";
                        fConvert.NEFTRoundFigureConvert(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(), ExtractFilesPath, _newFile, _browsedFileNameSelected.Trim().ToUpper());

                    }

                    /********** 
                    Default Excel File Convert into CSV format.
                    *********/
                    else if (uploadFileName_Extension == "XLSX" || uploadFileName_Extension == "XLS" || uploadFileName_Extension == "XLSB" || uploadFileName_Extension == "XML" )
                    {
                        if (uploadFileName_Extension == "XLSX")
                        {
                            _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(".XLSX", "").Trim().ToUpper() + ".CSV";
                        }
                        else if (uploadFileName_Extension == "XLS")
                        {
                            _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(".XLS", "").Trim().ToUpper() + ".CSV";

                        }
                        else if (uploadFileName_Extension == "XLSB")
                        {
                            _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(".XLSB", "").Trim().ToUpper() + ".CSV";
                        }
                        else if (uploadFileName_Extension == "XML")
                        {
                            _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(".XML", "").Trim().ToUpper() + ".CSV";
                        }



                        fConvert.getExcelData(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(), ExtractFilesPath, _newFile, _browsedFileNameSelected.Trim().ToUpper());

                    }

                  //End
                    else
                    {
                        if (_browsedFileNameSelected.ToUpper().Contains("AEPS_ISSUER_TXN_REPORT_"))
                        {
                            File.Move(ExtractFilesPath + _browsedFileNameSelected.Trim(), ExtractFilesPath + "Temp_" + _browsedFileNameSelected.Trim());
                            FileConverter.BulkFileWriter bFileWriter = new FileConverter.BulkFileWriter(ExtractFilesPath + _browsedFileNameSelected.Trim());
                            StreamReader newFileWrite = new StreamReader(ExtractFilesPath + "Temp_" + _browsedFileNameSelected.Trim());
                            string recordLine = string.Empty;
                            while (!newFileWrite.EndOfStream)
                            {
                                recordLine = newFileWrite.ReadLine();
                                bFileWriter.insertLine(recordLine.Replace("\"", ""));
                            }
                            bFileWriter.finishInsert();
                            newFileWrite.Dispose();
                            newFileWrite.Close();
                            File.Delete(ExtractFilesPath + "Temp_" + _browsedFileNameSelected.Trim());
                        }
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Trim();
                        performDeleteOnExtract = false;
                    }

                    if (_newFile.Contains(";"))
                    {
                        foreach (string _nFile in _newFile.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            _lstFiles.Add(new List_Files_Details()
                            {
                                FileName = Path.GetFileName(_nFile),
                                OriginalFileName = _browsedFileNameSelected,
                                PerformDeleteOnExtract = performDeleteOnExtract,
                                IsMoreThanOneNewFile = true
                            });
                        }
                    }
                    else
                    {
                        _lstFiles.Add(new List_Files_Details()
                        {
                            FileName = Path.GetFileName(_newFile),
                            OriginalFileName = _browsedFileNameSelected,
                            PerformDeleteOnExtract = performDeleteOnExtract
                        });
                    }
                }
            }

            //  verification 

            List<List_Files_Details> _tempToRemoved = new List<List_Files_Details>();

            foreach (var _lFile in _lstFiles)
            {
                if (!File.Exists(ExtractFilesPath + _lFile.FileName))
                {
                    _tempToRemoved.Add(_lFile);
                }
            }

            // Removed Error

            foreach (var _tRemove in _tempToRemoved)
            {
                _lstFiles.Remove(_tRemove);
            }

            return _lstFiles;
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
           // UploadApiRes();
            objTask.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Upload Process Started");
            objTask.Write("btnUpload_Click button clicked Upload Process Started");
            DataTable genConfig = objTask.GetGeneralConfig();
            int u_threadCount = 16;
            int u_fWriteCount = 1000;
            string u_Method = "N";
            if (genConfig.Rows.Count > 0)
            {
                DataRow row = genConfig.Rows[0];
                u_threadCount = Convert.ToInt32(row["UPLOAD_T_COUNT"].ToString());
                u_fWriteCount = Convert.ToInt32(row["UPLOAD_TINSERT"].ToString());
                u_Method = row["UPLOAD_METHOD"].ToString();
            }
            if (u_Method == "N")
            {
                Msg = objTask.Upload_New(gvFiles, u_threadCount, u_fWriteCount);
            }
            else
            {
                Msg = objTask.Upload(gvFiles);
            }
            ShowMsg(Msg);
            objTask.Write("Upload Process Completed");
            objTask.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Upload Process Completed");

        }

        public string UploadApiRes()
        {
            string UploadFilePath = string.Empty;
            string responseFromServer = string.Empty;
            var requestData = new
            {
                UploadFilePath = UploadFilePath
            };

            string apiUrlRequest = "http://localhost:49816/ExtractANDUpload.aspx/UploadListApi";
            try
            {
                WebRequest request = WebRequest.Create(apiUrlRequest);
                request.Method = "GET";
                request.ContentType = "application/json";

                using (WebResponse response = request.GetResponse())
                {

                    using (Stream dataStream = response.GetResponseStream())
                    {

                        StreamReader reader = new StreamReader(dataStream);
                        responseFromServer = reader.ReadToEnd();


                        Console.WriteLine(responseFromServer);
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return responseFromServer;
        }

        [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
        public static string UploadListApi(List<string> _items)
        {
            string RetMsg = "";
            API_Upload objTask = new API_Upload();
            DataTable genConfig = objTask.GetGeneralConfig();
            int u_threadCount = 16;
            int u_fWriteCount = 1000;
            string u_Method = "N";
            if (genConfig.Rows.Count > 0)
            {
                DataRow row = genConfig.Rows[0];
                u_threadCount = Convert.ToInt32(row["UPLOAD_T_COUNT"].ToString());
                u_fWriteCount = Convert.ToInt32(row["UPLOAD_TINSERT"].ToString());
                u_Method = row["UPLOAD_METHOD"].ToString();
            }
            string user_Name = "SRAPIBOT";
            string filedatee = DateTime.Now.ToString("dd-MMM-yy");
            string filePath = HttpContext.Current.Server.MapPath(@"Files\Upload\Files");
            string uploadFileSrcPath = Path.Combine(filePath, user_Name);
            BL_Task_Extract_Upload objTaskk = new BL_Task_Extract_Upload();
            RetMsg = objTask.Upload_NewAPI(uploadFileSrcPath, u_threadCount, _items, user_Name);
            return RetMsg;
            
        }
        //public static string ExtractDateFromFileName(string fileName, string pattern)
        //{
        //string datePattern = @"\d{2}-[A-Za-z]{3}-\d{2}";
        //string date1 = ExtractDateFromFileName(fileName1, datePattern);
        //string date2 = ExtractDateFromFileName(fileName2, datePattern);

        //    Match match = Regex.Match(fileName, pattern);
        //    if (match.Success)
        //    {
        //        return match.Value;
        //    }
        //    else
        //    {
        //        // Handle the case where the date pattern is not found in the filename
        //        return "Date not found";
        //    }
        //}

        [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]

        public static List<Api_return> ApiExtraction(List<string> _items, string recontype)
        {
            string RetMsg = "";
            List<Api_return> return_files = new List<Api_return>();
            try
            {
                HttpContext.Current.Session["General_DB"] = "1";

                // List<string> filename = JsonConvert.DeserializeObject<List<string>>(Filenames);
                HttpContext.Current.Session["LogFileName"] = "SRAPIBOT" + recontype  + ".txt";
                HttpContext.Current.Session["LogReconType"] = recontype;
                BL_Task_Extract_Uploadapi objTask = new BL_Task_Extract_Uploadapi();

                // objTask.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Extraction Process Started");
                objTask.AuditTrailapi("F2", "777", "777", "EXTRACTION", "Extraction Process Started");
                objTask.Write("btnExtract_Click button clicked Extraction Process Started");
                BrowseFileConvert(_items, recontype);
                List<List_Files_Details> lstFiles = new List<List_Files_Details>();
                int count = 0;
                string extractionpath = HttpContext.Current.Server.MapPath(@"Files\Extraction\Files\") + "\\" + "SRAPIBOT" + "\\";
                //HashSet<string> _items = new HashSet<string>(Directory.GetFiles(extractionpath, "*.*").Select(Path.GetFileName).ToList());
                //_items.Add(extractionpath);
                if (_items.Count > 0)
                {

                    // only for MATM
                    String[] str;
                    List<string> list = new List<string>();
                    List<string> dtList = new List<string>();
                    List<string> rjFiles = new List<string>();
                    string[] extensions = { "C_MATM_RPRT_AS_ON_", "ACQRPESF", "AEPS_CARD_PIN_DAILY_REPORT_", "EQT_MATM_TXN_REPORT_" };
                    list = Directory.GetFiles(extractionpath)
                                    .Where(file => extensions.Any(ext => Path.GetFileNameWithoutExtension(file).Contains(ext)))
                                    .Select(file => Path.GetFileName(file))
                                       .ToList();

                    DataTable dt = new DataTable();
                    string combinedString = string.Join(",", list);
                    string rejectedString = "";
                    bool check;
                    if (combinedString.Contains("C_MATM_RPRT_AS_ON_") || combinedString.Contains("ACQRPESF") || combinedString.Contains("AEPS_CARD_PIN_DAILY_REPORT_") || combinedString.Contains("EQT_MATM_TXN_REPORT_"))
                    {
                        dt = objTask.checkcycle("F2", combinedString);
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            dtList.Add(dt.Rows[i]["FILELIST"].ToString());

                        }
                        foreach (var sublst in list)
                        {
                            if (dtList.Contains(sublst.ToString()) && dtList != null)
                            {
                                check = true;
                            }
                            else
                            {
                                check = false;
                                list.Clear();
                                rjFiles.Add(sublst.ToString());
                            }

                        }
                        rejectedString = string.Join(",", rjFiles);
                    }
                    _items.Except(list).ToList();

                    _items = _items.Where(f => !f.StartsWith("GL007_Report") && !f.Contains("NTSL")).ToList();
 
                    lstFiles = DoFileNameAndFileConversionAPI(_items);

                    //  ---  File name conversion & file conversion -- Ended


                    //  ---  Extraction Process Begin


                    DataTable genConfig = objTask.GetGeneralConfig();
                    int e_threadCount = 16;
                    int e_fWriteCount = 1000;
                    string e_Method = "N";
                    string Msg = "";

                    if (genConfig.Rows.Count > 0)
                    {
                        DataRow row = genConfig.Rows[0];
                        e_threadCount = Convert.ToInt32(row["EXTRACT_T_COUNT"].ToString());
                        e_fWriteCount = Convert.ToInt32(row["EXTRACT_FWRITE_COUNT"].ToString());
                        e_Method = row["EXTRACT_METHOD"].ToString();
                    }
                    if (e_Method == "N")
                    {
                        Msg = objTask.Extraction_NewAPI(lstFiles, e_threadCount, e_fWriteCount);
                    }
                    else
                    {
                        // TODO: Need to apply extraction level conversion and renaming 
                        Msg = objTask.ExtractionAPI(lstFiles);
                    }

                    if (count == 1)
                    {
                        objTask.Write(Msg);

                    }



                    objTask.Write("Extraction Process Completed");
                    objTask.AuditTrailapi("F2", "777", "777", "EXTRACTION", "Extraction Process Started");


                }
                else
                {

                    if (count == 0)
                    {
                        //ShowMsg1("No Files Available");
                    }


                }


                count = 0;
                return_files.Add(new Api_return()
                {
                    Filenames = lstFiles
                                 .Where(f => string.IsNullOrEmpty(f.ErrorMsg))
                                   .Select(f => f.OutFileName)
                                                     .ToList(),
                    returnmsg = "Extraction Process finished"
                });

                RetMsg = "Extraction Process finished";

            }
            catch (Exception ex)
            {
                RetMsg = "Exception Happened in Extraction" + ex.Message+ "TRACE" +ex.StackTrace.ToString();

                return_files.Add(new Api_return()
                {
                    Filenames = null,
                    returnmsg = RetMsg
                });

            }

            return return_files;
        }


        public static void BrowseFileConvert(List<string> _items, string recontype)
        {
            BL_Task_Extract_Uploadapi objTask = new BL_Task_Extract_Uploadapi();
            try
            {


                string browsepath = HttpContext.Current.Server.MapPath(@"Files\FileBrowse\Files\") + "\\" + "SRAPIBOT" + "\\" + recontype + "\\";
                string extractionpath = HttpContext.Current.Server.MapPath(@"Files\Extraction\Files\") + "\\" + "SRAPIBOT" + "\\";
                objTask.createDirectory(new string[] { "Extraction", "Upload" }, "Files");
                objTask.createDirectory(new string[] { "Files", "ProcessedFiles", "RejectedFiles" }, @"Files\Extraction");
                objTask.createDirectory(new string[] { "Files", "ProcessedFiles", "ControlFiles", "ErrorLogs" }, @"Files\Upload");

                objTask.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\Extraction\Files\");
                objTask.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\Extraction\ProcessedFiles\");
                objTask.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\Extraction\RejectedFiles\");
                objTask.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\Upload\Files\");
                objTask.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\Upload\ProcessedFiles\");
                objTask.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\Upload\ErrorLogs\");
                objTask.createDirectory(new string[] { "SettlementFileUpload" }, "Files");
                objTask.createDirectory(new string[] { "Files", }, @"Files\SettlementFileUpload");
                objTask.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\SettlementFileUpload\Files\");

                objTask.createDirectory(new string[] { "NEFTTempUpload" }, "Files");
                objTask.createDirectory(new string[] { "NEFTTempCSVUpload" }, @"Files\NEFTTempUpload");

                objTask.createDirectory(new string[] { "ExcelUpload" }, "Files");
                objTask.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\ExcelUpload\");

                string ExcelUploadPath = HttpContext.Current.Server.MapPath(@"Files\ExcelUpload\") + HttpContext.Current.Session["UserName"].ToString() + "\\";

                string NeftTempFilesPath = HttpContext.Current.Server.MapPath(@"Files\NEFTTempUpload\");
                string NeftTempCSVFilesPath = HttpContext.Current.Server.MapPath(@"Files\NEFTTempUpload\NEFTTempCSVUpload\");

                string SettlementFilesPath = HttpContext.Current.Server.MapPath(@"Files\SettlementFileUpload\Files\") + "\\" + HttpContext.Current.Session["UserName"].ToString() + "\\";


                string ExtractFilesPath = HttpContext.Current.Server.MapPath(@"Files\Extraction\Files\") + "\\" + HttpContext.Current.Session["UserName"].ToString() + "\\";
                ExtractRejFilesPath = HttpContext.Current.Server.MapPath(@"Files\Extraction\RejectedFiles\") + "\\" + HttpContext.Current.Session["UserName"].ToString() + "\\";
                UploadFilesPath = HttpContext.Current.Server.MapPath(@"Files\Upload\Files\") + "\\" + HttpContext.Current.Session["UserName"].ToString() + "\\";
                UploadRejFilesPath = HttpContext.Current.Server.MapPath(@"Files\Upload\ErrorLogs\") + "\\" + HttpContext.Current.Session["UserName"].ToString() + "\\";
                // List<string> _items = new List<string>(Directory.GetFiles(browsepath, "*.*").Select(Path.GetFileName).ToList());
                List<string> filepath = new List<string>(Directory.GetFiles(extractionpath));
                List<HttpPostedFileBase> fileCollection = new List<HttpPostedFileBase>();
                // BL_Task_Extract_Upload objTask = new BL_Task_Extract_Upload();
                FileConverter fConvertapi = new FileConverter();
                objTask.AuditTrailapi("F2", "777", "777", "EXTRACTION", "Extraction Process Started");
                objTask.Write("btnExtract_Click button clicked Extraction Process Started");
                if (_items.Count > 0)
                {

                    string[] fileNamesBrowsed = new string[_items.Count];
                    string[,] Files = new string[2, _items.Count];
                    string[,] ErrorOnPage_Files = new string[2, _items.Count];
                    DataTable dt = objTask.GetAllValidExtension();
                    DataRow dr = dt.NewRow();
                    DataRow dr1 = dt.NewRow();
                    DataRow dr2 = dt.NewRow();
                    dr[0] = "XLSX";
                    dr1[0] = "XLSB";
                    dr2[0] = "XML";
                    dt.Rows.Add(dr);
                    dt.Rows.Add(dr1);
                    dt.Rows.Add(dr2);
                    for (int i = 0; i < _items.Count; i++)
                    {

                        string Filename = _items[i];
                        int count = dt.AsEnumerable().Count(row => row.Field<string>("EXTENSION").Equals(Path.GetExtension(Filename.Trim().ToUpper()).Replace(".", "")));
                        if (!IsValidFileSuppliedapi(Filename.Trim().ToUpper()))
                        {
                            ErrorOnPage_Files[0, i] = Filename.Trim().ToUpper();
                            ErrorOnPage_Files[1, i] = "Invalid file name";
                            Files[0, i] = Filename.Trim().ToUpper();
                            Files[1, i] = "Invalid file name";
                        }
                        else
                        {
                            if (count > 0)
                            {
                                if (File.Exists(browsepath + Filename.Trim()))
                                {
                                    if (Filename.Trim().Contains("SVS Closed Loan Receipt Report"))
                                    {
                                        if (Filename.Trim().ToUpper().EndsWith(".CSV"))
                                        {
                                            Files[1, i] = "Please Upload in Excel Format";
                                        }
                                        else
                                        {
                                            objTask.Write("Files Name & Path : " + ExtractFilesPath + Filename.Trim().ToUpper());
                                            CopyPasteFile(browsepath + Filename.Trim().ToUpper(), ExtractFilesPath, Filename.Trim().ToUpper());
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                        }
                                    }
                                    else if (Filename.Contains("ETCTransactionReport_"))
                                    {
                                        if (Filename.ToUpper().EndsWith(".CSV"))
                                        {
                                            Files[1, i] = "Please Upload in Excel Format";
                                        }
                                        else
                                        {
                                            objTask.Write("Files Name & Path : " + ExtractFilesPath + Filename.Trim().ToUpper());
                                            CopyPasteFile(browsepath + Filename.Trim().ToUpper(), ExtractFilesPath, Filename.Trim().ToUpper());
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                        }
                                    }
                                    else if (Filename.Trim().Contains("GL_DUMP_NEW_RPRT"))
                                    {
                                        //  File Convertion & Name Conversion


                                        //   string date1 = "12032022";
                                        //  string date = convert.todatetime(date1).tostring("ddmmyyyy");
                                        // hpfPostedFile.SaveAs(ExcelUploadPath + _browsedFileNameSelected.Trim().ToUpper());
                                        string date = Filename.Trim().Substring(17, 11).ToString();
                                        string filedat = objTask.glchecker(date);
                                        filedat = "1";
                                        // getexceldata(exceluploadpath + _browsedFileNameSelected.trim().toupper(), extractfilespath + "neft_receipt_report" + "120322" + ".csv", _browsedFileNameSelected.trim().toupper());
                                        //if (filedat != "")
                                        //{
                                        //    getExcelData(ExcelUploadPath + _browsedFileNameSelected.Trim().ToUpper(), ExtractFilesPath + _browsedFileNameSelected.Replace(".xlsx", "").Trim() + ".csv", _browsedFileNameSelected.Trim().ToUpper());
                                        //    //getexceldata(extractfilespath + _browsedFileNameSelected.trim().toupper(), extractfilespath + "boaethswitch" + date + ".csv", date, _browsedFileNameSelected.trim().toupper());
                                        //}

                                        if (filedat == "")
                                        {
                                            Files[1, i] = "Please upload GL open close file first";
                                        }
                                        //else if (_browsedFileNameSelected.ToUpper().EndsWith(".csv"))
                                        // {
                                        //     Files[1, i] = "please upload in excel format";
                                        // }
                                        else if (filedat != "")
                                        {
                                            objTask.Write("Files Name & Path : " + ExtractFilesPath + Filename.Trim().ToUpper());
                                            CopyPasteFile(browsepath + Filename.Trim().ToUpper(), ExtractFilesPath, Filename.Trim().ToUpper());
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                        }
                                    }
                                    else if (Filename.Trim().Contains("NTSLEQT"))
                                    {
                                        //  File Convertion & Name Conversion

                                        objTask.Write("Files Name & Path : " + SettlementFilesPath + Filename.Trim().ToUpper());

                                        int chkIsDailySettle = objTask.IsDailySettlementPresent(Filename.Trim().ToUpper());
                                        if (chkIsDailySettle == 3)
                                        {
                                            //  error occurred
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "Error occurred!";
                                        }
                                        else if (chkIsDailySettle == 1)
                                        {
                                            //  exist
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "File is already uploaded!";
                                        }
                                        else if (chkIsDailySettle == 2)
                                        {
                                            //  new one
                                            CopyPasteFile(browsepath + Filename.Trim().ToUpper(), SettlementFilesPath, Filename.Trim().ToUpper().Replace(".XLS", ".XLSX"));
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                            string[] dateAndCycle = GetDateAndCycleAndTypeapi(Filename.Trim().ToUpper());
                                            if (dateAndCycle[0] != "" && dateAndCycle[1] != "" && dateAndCycle[2] != "")
                                            {
                                                bool readerResult = fConvertapi.ExcelReaderapi(SettlementFilesPath + Filename.Trim().ToUpper().Replace(".XLS", ".XLSX"), dateAndCycle, Filename.Trim().ToUpper(), objTask);
                                                if (readerResult)
                                                {
                                                    Files[0, i] = Filename.Trim().ToUpper();
                                                    Files[1, i] = "NTSL File Saved Successfully";
                                                    File.Delete(browsepath + Filename);
                                                }
                                                else
                                                {
                                                    Files[0, i] = Filename.Trim().ToUpper();
                                                    Files[1, i] = "NTSL File Saved Successfully";
                                                }
                                            }
                                            else
                                            {
                                                Files[0, i] = Filename.Trim().ToUpper();
                                                Files[1, i] = "Invalid file name";
                                            }
                                        }
                                        else
                                        {
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "Unknown Error Occurred!";
                                        }
                                    }

                                        //MATM
                                    else if (Filename.Trim().Contains("MATM_NTSLESF"))
                                    {
                                        //  File Convertion & Name Conversion

                                        objTask.Write("Files Name & Path : " + SettlementFilesPath + Filename.Trim().ToUpper());

                                        int chkIsDailySettle = objTask.IsDailySettlementPresent(Filename.Trim().ToUpper());
                                        if (chkIsDailySettle == 3)
                                        {
                                            //  error occurred
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "Error occurred!";
                                        }
                                        else if (chkIsDailySettle == 1)
                                        {
                                            //  exist
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "File is already uploaded!";
                                        }
                                        else if (chkIsDailySettle == 2)
                                        {
                                            //  new one .Replace(".XLS", ".XLSX")
                                            CopyPasteFile(browsepath + Filename.Trim().ToUpper(), SettlementFilesPath, Filename.Trim().ToUpper());
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                            string[] dateAndCycle = GetDateAndCycleAndTypeapi(Filename.Trim().ToUpper());
                                            if (dateAndCycle[0] != "" && dateAndCycle[1] != "" && dateAndCycle[2] != "")
                                            {
                                                bool readerResult = fConvertapi.ExcelReaderapi(SettlementFilesPath + Filename.Trim().ToUpper(), dateAndCycle, Filename.Trim().ToUpper(), objTask);
                                                if (readerResult)
                                                {
                                                    Files[0, i] = Filename.Trim().ToUpper();
                                                    Files[1, i] = "NTSL File Saved Successfully";
                                                    File.Delete(browsepath + Filename);
                                                }
                                                else
                                                {
                                                    Files[0, i] = Filename.Trim().ToUpper();
                                                    Files[1, i] = "NTSL File Saved Successfully";
                                                }
                                            }
                                            else
                                            {
                                                Files[0, i] = Filename.Trim().ToUpper();
                                                Files[1, i] = "Invalid file name";
                                            }
                                        }
                                        else
                                        {
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "Unknown Error Occurred!";
                                        }
                                    }

                                       // MATM
                                    //
                                    else if (Filename.Trim().Contains("GL007_Report_"))
                                    {
                                        //  File Convertion & Name Conversion

                                        objTask.Write("Files Name & Path : " + SettlementFilesPath + Filename.Trim().ToUpper());
                                        CopyPasteFile(browsepath + Filename.Trim().ToUpper(), SettlementFilesPath, Filename.Trim().ToUpper());
                                        Files[0, i] = Filename.Trim().ToUpper();
                                        Files[1, i] = "File Saved Successfully";

                                        string date = Filename.Trim().Substring(19, 10).ToString();

                                        string filedate = objTask.glchecker(date);
                                        string filedat = objTask.glcheckerprevious(date);

                                        bool reader = false;
                                        if (filedate == "")
                                        {
                                            reader = fConvertapi.ExcelReaderglapi(SettlementFilesPath + Filename.Trim().ToUpper(), date, objTask);
                                        }

                                        if (filedate != "")
                                        {
                                            Files[1, i] = " gl open close file already exist";
                                        }
                                        //else if(filedat=="")
                                        //{
                                        //    Files[1, i] = "please upload previous day gl open close file";
                                        //}

                                        else if (reader)
                                        {
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                            File.Delete(browsepath + Filename);
                                        }
                                        else
                                        {
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                            File.Delete(browsepath + Filename);
                                        }

                                    }
                                    else if (Filename.Contains("NeftIncomingTransactionReport"))
                                    {
                                        objTask.Write("Files Name & Path : " + NeftTempFilesPath + Filename.Trim().ToUpper());
                                        CopyPasteFile(browsepath + Filename.Trim().ToUpper(), NeftTempFilesPath, Filename.Trim().Replace(" ", "_").ToUpper());

                                        string file = Filename.Trim().ToUpper();
                                        var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([A-Z]+)\.([A-Za-z]+)$");
                                        //var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)\.([A-Za-z]+)$");
                                        var result = regex.Match(file);
                                        string _fileNameCreditTxn = "NEFT_IN_CREDIT_TXN";
                                        string _fileName = "";
                                        string _fileDate = "";
                                        string _fileExt = "";
                                        if (result.Success)
                                        {
                                            _fileName = result.Groups[1].Value;
                                            _fileDate = result.Groups[2].Value;
                                            var tempDt = DateTime.ParseExact(_fileDate, new string[] { "d-M-yyyy", "dd-MM-yyyy" }, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                                            _fileDate = tempDt.ToString("dd-MMM-yyyy").ToUpper();
                                            _fileExt = result.Groups[3].Value;

                                            objTask.Write("Files Name & Path : " + ExtractFilesPath + Filename.Trim().ToUpper());
                                            CopyPasteFile(browsepath + Filename.Trim().ToUpper(), ExtractFilesPath, Filename.Trim().ToUpper());
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                        }
                                        else
                                        {
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "Invalid filename!";
                                        }
                                    }
                                    else if (Filename.Contains("NeftISOIncomingTransactionReport"))
                                    {
                                        objTask.Write("Files Name & Path : " + NeftTempFilesPath + Filename.Trim().ToUpper());
                                        CopyPasteFile(browsepath + Filename.Trim().ToUpper(), NeftTempFilesPath, Filename.Trim().Replace(" ", "_").ToUpper());

                                        string file = Filename.Trim().ToUpper();
                                        var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([0-9_]+)\.([A-Za-z]+)$");
                                        //var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)\.([A-Za-z]+)$");
                                        var result = regex.Match(file);
                                        string _fileNameCreditTxn = "NEFT_ISO_IN_CREDIT_TXN";
                                        string _fileName = "";
                                        string _fileDate = "";
                                        string _fileExt = "";
                                        if (result.Success)
                                        {
                                            _fileName = result.Groups[1].Value;
                                            _fileDate = result.Groups[2].Value;
                                            var tempDt = DateTime.ParseExact(_fileDate, new string[] { "d-M-yyyy", "dd-MM-yyyy" }, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                                            _fileDate = tempDt.ToString("dd-MMM-yyyy").ToUpper();
                                            _fileExt = result.Groups[3].Value;

                                            objTask.Write("Files Name & Path : " + ExtractFilesPath + Filename.Trim().ToUpper());
                                            CopyPasteFile(browsepath + Filename.Trim().ToUpper(), ExtractFilesPath, Filename.Trim().ToUpper());
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                            File.Delete(browsepath + Filename);
                                        }
                                        else
                                        {
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "Invalid filename!";
                                        }
                                    }
                                    else if (Filename.Contains("NeftOutgoingTransactionReport"))
                                    {
                                        objTask.Write("Files Name & Path : " + NeftTempFilesPath + Filename.Trim().ToUpper());
                                        CopyPasteFile(browsepath + Filename.Trim().ToUpper(), NeftTempFilesPath, Filename.Trim().Replace(" ", "_").ToUpper());

                                        string file = Filename.Trim().ToUpper();
                                        var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([0-9_]+)\.([A-Za-z]+)$");
                                        //var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)\.([A-Za-z]+)$");
                                        var result = regex.Match(file);
                                        string _fileNameDebitTxn = "NEFT_OUT_DEBIT_TXN";
                                        string _fileNameReturnTxn = "NEFT_OUT_RETURN_TXN";
                                        string _fileName = "";
                                        string _fileDate = "";
                                        string _fileExt = "";
                                        if (result.Success)
                                        {
                                            _fileName = result.Groups[1].Value;
                                            _fileDate = result.Groups[2].Value;
                                            var tempDt = DateTime.ParseExact(_fileDate, new string[] { "d-M-yyyy", "dd-MM-yyyy" }, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                                            _fileDate = tempDt.ToString("dd-MMM-yyyy").ToUpper();
                                            _fileExt = result.Groups[3].Value;

                                            objTask.Write("Files Name & Path : " + ExtractFilesPath + Filename.Trim().ToUpper());
                                            CopyPasteFile(browsepath + Filename.Trim().ToUpper(), ExtractFilesPath, Filename.Trim().ToUpper());
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                        }
                                        else
                                        {
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "Invalid filename!";
                                        }
                                    }
                                    else if (Filename.Contains("NEFTISOOutgoingTransactionReport"))
                                    {
                                        objTask.Write("Files Name & Path : " + NeftTempFilesPath + Filename.Trim().ToUpper());
                                        CopyPasteFile(browsepath + Filename.Trim().ToUpper(), NeftTempFilesPath, Filename.Trim().Replace(" ", "_").ToUpper());

                                        string file = Filename.Trim().ToUpper();
                                        var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([0-9_]+)\.([A-Za-z]+)$");
                                        // var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([A-Z]+)\.([A-Za-z]+)$");
                                        //var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)\.([A-Za-z]+)$");
                                        var result = regex.Match(file);
                                        string _fileNameDebitTxn = "NEFT_ISO_OUT_DEBIT_TXN";
                                        string _fileNameReturnTxn = "NEFT_ISO_OUT_RETURN_TXN";
                                        string _fileName = "";
                                        string _fileDate = "";
                                        string _fileExt = "";
                                        if (result.Success)
                                        {
                                            _fileName = result.Groups[1].Value;
                                            _fileDate = result.Groups[2].Value;
                                            var tempDt = DateTime.ParseExact(_fileDate, new string[] { "d-M-yyyy", "dd-MM-yyyy" }, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                                            _fileDate = tempDt.ToString("dd-MMM-yyyy").ToUpper();
                                            _fileExt = result.Groups[3].Value;

                                            objTask.Write("Files Name & Path : " + ExtractFilesPath + Filename.Trim().ToUpper());
                                            CopyPasteFile(browsepath + Filename.Trim().ToUpper(), ExtractFilesPath, Filename.Trim().ToUpper());
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "File Saved Successfully";
                                            File.Delete(browsepath + Filename);
                                        }
                                        else
                                        {
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "Invalid filename!";
                                        }
                                    }
                                    else if (Filename.Contains("VF-AXIS"))
                                    {
                                        objTask.Write("Files Name & Path : " + NeftTempFilesPath + Filename.Trim().ToUpper());
                                        CopyPasteFile(browsepath + Filename.Trim().ToUpper(), NeftTempFilesPath, Filename.Trim().Replace(" ", "_").ToUpper());

                                        string file = Filename.Trim().ToUpper();
                                        var regex = new Regex(@"^[0-9]+ VF-AXIS ([0-9]{2}-[0-9]{2}-[0-9]{4}).XLSX$");
                                        var result = regex.Match(file);
                                        string fileDate = "";
                                        if (result.Success)
                                        {
                                            DateTime dateTime;
                                            if (DateTime.TryParseExact(result.Groups[1].Value, "dd-MM-yyyy", CultureInfo.InvariantCulture,
                                                                        DateTimeStyles.None, out dateTime))
                                            {
                                                objTask.Write("Files Name & Path : " + ExtractFilesPath + Filename.Trim().ToUpper());
                                                CopyPasteFile(browsepath + Filename.Trim().ToUpper(), ExtractFilesPath, Filename.Trim().ToUpper());
                                                Files[0, i] = Filename.Trim().ToUpper();
                                                Files[1, i] = "File Saved Successfully";
                                            }
                                            else
                                            {
                                                Files[0, i] = Filename.Trim().ToUpper();
                                                Files[1, i] = "Invalid filename!";
                                            }
                                        }
                                        else
                                        {
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "Invalid filename!";
                                        }
                                    }
                                    else if (Filename.Contains("SME AXIS"))
                                    {
                                        objTask.Write("Files Name & Path : " + NeftTempFilesPath + Filename.Trim().ToUpper());
                                        CopyPasteFile(browsepath + Filename.Trim().ToUpper(), NeftTempFilesPath, Filename.Trim().Replace(" ", "_").ToUpper());

                                        string file = Filename.Trim().ToUpper();
                                        var regex = new Regex(@"^[0-9]+ SME AXIS ([0-9]{2}-[0-9]{2}-[0-9]{4}).XLSX$");
                                        var result = regex.Match(file);
                                        string fileDate = "";
                                        if (result.Success)
                                        {
                                            DateTime dateTime;
                                            if (DateTime.TryParseExact(result.Groups[1].Value, "dd-MM-yyyy", CultureInfo.InvariantCulture,
                                                                        DateTimeStyles.None, out dateTime))
                                            {
                                                objTask.Write("Files Name & Path : " + ExtractFilesPath + Filename.Trim().ToUpper());
                                                CopyPasteFile(browsepath + Filename.Trim().ToUpper(), ExtractFilesPath, Filename.Trim().ToUpper());
                                                Files[0, i] = Filename.Trim().ToUpper();
                                                Files[1, i] = "File Saved Successfully";
                                            }
                                            else
                                            {
                                                Files[0, i] = Filename.Trim().ToUpper();
                                                Files[1, i] = "Invalid filename!";
                                            }

                                        }
                                        else
                                        {
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "Invalid filename!";
                                        }
                                    }
                                    else if (Filename.Contains("VF SBI"))
                                    {
                                        objTask.Write("Files Name & Path : " + NeftTempFilesPath + Filename.Trim().ToUpper());
                                        CopyPasteFile(browsepath + Filename.Trim().ToUpper(), NeftTempFilesPath, Filename.Trim().Replace(" ", "_").ToUpper());

                                        string file = Filename.Trim().ToUpper();
                                        var regex = new Regex(@"^VF SBI ([0-9]{2}-[0-9]{2}-[0-9]{4}).XLSX$");
                                        var result = regex.Match(file);
                                        string fileDate = "";
                                        if (result.Success)
                                        {
                                            DateTime dateTime;
                                            if (DateTime.TryParseExact(result.Groups[1].Value, "dd-MM-yyyy", CultureInfo.InvariantCulture,
                                                                        DateTimeStyles.None, out dateTime))
                                            {
                                                objTask.Write("Files Name & Path : " + ExtractFilesPath + Filename.Trim().ToUpper());
                                                CopyPasteFile(browsepath + Filename.Trim().ToUpper(), ExtractFilesPath, Filename.Trim().ToUpper());
                                                Files[0, i] = Filename.Trim().ToUpper();
                                                Files[1, i] = "File Saved Successfully";
                                            }
                                            else
                                            {
                                                Files[0, i] = Filename.Trim().ToUpper();
                                                Files[1, i] = "Invalid filename!";
                                            }

                                        }
                                        else
                                        {
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "Invalid filename!";
                                        }
                                    }
                                    else if (Filename.Contains("OpTransactionHistory"))
                                    {
                                        objTask.Write("Files Name & Path : " + NeftTempFilesPath + Filename.Trim().ToUpper());
                                        CopyPasteFile(browsepath + Filename.Trim().ToUpper(), NeftTempFilesPath, Filename.Trim().Replace(" ", "_").ToUpper());

                                        string file = Filename.Trim().ToUpper();
                                        var regex = new Regex(@"^OPTRANSACTIONHISTORYUX3([0-9]{2}-[0-9]{2}-[0-9]{4}).XLS$");
                                        var result = regex.Match(file);
                                        string fileDate = "";
                                        if (result.Success)
                                        {
                                            DateTime dateTime;
                                            if (DateTime.TryParseExact(result.Groups[1].Value, "dd-MM-yyyy", CultureInfo.InvariantCulture,
                                                                        DateTimeStyles.None, out dateTime))
                                            {
                                                objTask.Write("Files Name & Path : " + ExtractFilesPath + Filename.Trim().ToUpper());
                                                CopyPasteFile(browsepath + Filename.Trim().ToUpper(), ExtractFilesPath, Filename.Trim().ToUpper());
                                                Files[0, i] = Filename.Trim().ToUpper();
                                                Files[1, i] = "File Saved Successfully";
                                            }
                                            else
                                            {
                                                Files[0, i] = Filename.Trim().ToUpper();
                                                Files[1, i] = "Invalid filename!";
                                            }

                                        }
                                        else
                                        {
                                            Files[0, i] = Filename.Trim().ToUpper();
                                            Files[1, i] = "Invalid filename!";
                                        }
                                    }
                                    else if (Filename.ToUpper().Contains("RADIANT_VF") || Filename.ToUpper().Contains("RADIANT_SME"))
                                    {
                                        objTask.Write("Files Name & Path : " + ExcelUploadPath + Filename.Trim().ToUpper());

                                        string actualName = Filename.Trim().ToUpper();

                                        var regex = new Regex(@"^([0-9]{1})([A-Z_]+)([A-Z_]+)([0-9]{2})-([0-9]{2})-([0-9]{4})\.([A-Za-z]+)$");

                                        var result = regex.Match(actualName);

                                        if (result.Success)
                                        {

                                            string fileDate = ChangeDateFormatapi("dd-MM-yyyy", "dd-MM-yy", result.Groups[2].Value + "-" + result.Groups[3].Value + "-" + result.Groups[4].Value);

                                            int chkStmtRad = objTask.ChkStatementRadiantWL(Filename.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV"), fileDate);

                                            switch (chkStmtRad)
                                            {
                                                case 1:
                                                    Files[0, i] = Filename.Trim();
                                                    Files[1, i] = "File is already uploaded!";
                                                    break;
                                                case 2:
                                                    objTask.Write("Files Name & Path : " + ExtractFilesPath + Filename.Trim().ToUpper());
                                                    CopyPasteFile(browsepath + Filename.Trim().ToUpper(), ExtractFilesPath, Filename.Trim().ToUpper());
                                                    Files[0, i] = Filename.Trim().ToUpper();
                                                    Files[1, i] = "File Saved Successfully";
                                                    break;
                                                case 3:
                                                    Files[0, i] = Filename.Trim();
                                                    Files[1, i] = "We could not find statement data. Please upload respective statement data!";
                                                    break;
                                                case 4:
                                                    Files[0, i] = Filename.Trim();
                                                    Files[1, i] = "Error occurred!";
                                                    break;
                                                default:
                                                    Files[0, i] = Filename.Trim();
                                                    Files[1, i] = "Unknown Error Occurred!";
                                                    break;
                                            }
                                        }
                                        else
                                        {
                                            Files[0, i] = Filename.Trim();
                                            Files[1, i] = "Invalid filename format";
                                        }


                                    }


                                    else if (Filename.ToUpper().Contains("WORLDLINE"))
                                    {
                                        objTask.Write("Files Name & Path : " + ExcelUploadPath + Filename.Trim().ToUpper());
                                        //CopyPasteFile(browsepath + Filename.Trim().ToUpper(),ExcelUploadPath + Filename.Trim().Replace(" ", "_").ToUpper());

                                        string actualName = Filename.Trim().ToUpper();

                                        var regex = new Regex(@"^([0-9]{1})([A-Z_]+)([A-Z_]+)([0-9]{2})-([0-9]{2})-([0-9]{4})\.([A-Za-z]+)$");

                                        var result = regex.Match(actualName);



                                        if (result.Success)
                                        {

                                            string fileDate = ChangeDateFormatapi("dd-MM-yyyy", "dd-MM-yy", result.Groups[4].Value + "-" + result.Groups[5].Value + "-" + result.Groups[6].Value);

                                            int chkStmtRad = objTask.ChkStatementRadiantWL(Filename.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV"), fileDate);

                                            switch (chkStmtRad)
                                            {
                                                case 1:
                                                    Files[0, i] = Filename.Trim();
                                                    Files[1, i] = "File is already uploaded!";
                                                    break;
                                                case 2:
                                                    objTask.Write("Files Name & Path : " + ExtractFilesPath + Filename.Trim().ToUpper());
                                                    CopyPasteFile(browsepath + Filename.Trim().ToUpper(), ExtractFilesPath, Filename.Trim().ToUpper());
                                                    Files[0, i] = Filename.Trim().ToUpper();
                                                    Files[1, i] = "File Saved Successfully";
                                                    break;
                                                case 3:
                                                    Files[0, i] = Filename.Trim();
                                                    Files[1, i] = "We could not find statement data. Please upload respective statement data!";
                                                    break;
                                                case 4:
                                                    Files[0, i] = Filename.Trim();
                                                    Files[1, i] = "Error occurred!";
                                                    break;
                                                default:
                                                    Files[0, i] = Filename.Trim();
                                                    Files[1, i] = "Unknown Error Occurred!";
                                                    break;
                                            }
                                        }
                                        else
                                        {
                                            Files[0, i] = Filename.Trim();
                                            Files[1, i] = "Invalid filename format";
                                        }
                                    }
                                    else
                                    {
                                        objTask.Write("Files Name & Path : " + ExtractFilesPath + Filename.Trim().ToUpper());
                                        CopyPasteFile(browsepath + Filename.Trim().ToUpper(), ExtractFilesPath, Filename.Trim().ToUpper());
                                        Files[0, i] = Filename.Trim().ToUpper();
                                        Files[1, i] = "File Saved Successfully";
                                        File.Delete(browsepath + Filename);
                                    }

                                }
                                else
                                {
                                    Files[0, i] = Filename.Trim().ToUpper();
                                    Files[1, i] = "File already exists in the path";
                                }
                            }
                            else
                            {
                                Files[0, i] = Filename.Trim().ToUpper();
                                Files[1, i] = "Invalid Extension";
                            }
                        }
                    }
                    if (ErrorOnPage_Files.Length > 0)
                    {
                        string AlertMsg1 = string.Empty;
                        int j1 = 0;
                        for (j1 = 0; j1 < ErrorOnPage_Files.GetLength(1); j1++)
                        {
                            if (ErrorOnPage_Files[0, j1] != "" && ErrorOnPage_Files[0, j1] != null)
                            {
                                AlertMsg1 = AlertMsg1 + (j1 + 1) + "." + ErrorOnPage_Files[0, j1] + " - " + ErrorOnPage_Files[1, j1] + "<br/>";
                            }
                        }

                        if (AlertMsg1 != "")
                        {
                            AlertMsg1 = "The below files could not upload: <br/>" + AlertMsg1;
                            //ShowMsg(AlertMsg1);
                            objTask.Write("alert('" + AlertMsg1 + "')");
                        }
                    }
                    if (Files.Length > 0)
                    {
                        string AlertMsg = string.Empty;
                        AlertMsg = "The Selected files are.\\n";
                        AlertMsg = AlertMsg + "*********************\\n";
                        int j = 0;
                        for (j = 0; j < Files.GetLength(1); j++)
                        {
                            AlertMsg = AlertMsg + (j + 1) + "." + Files[0, j] + " - " + Files[1, j] + "\\n";
                        }

                        objTask.Write("alert('" + AlertMsg + "')");
                        //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + AlertMsg + "');", true);

                    }

                }
                objTask.Write("btnBrowseClick_Click Files saved Successfully");
                objTask.AuditTrail("F2", "777", "777", "EXTRACTION", "Extraction Process Started");
                // objTask.GetExtractUploadDetails("Extract", gvFiles);
            }
            catch (Exception ex)
            {

                objTask.Write("exception happend in browse stage" + ex);
            }
        }

        protected static List<List_Files_Details> DoFileNameAndFileConversionAPI(List<string> files)
        {
            List<List_Files_Details> _lstFiles = new List<List_Files_Details>();
            BL_Task_Extract_Uploadapi objTask = new BL_Task_Extract_Uploadapi();
            FileConverter fConvert = new FileConverter();
            string ExcelUploadPath = HttpContext.Current.Server.MapPath(@"Files\ExcelUpload\") + HttpContext.Current.Session["UserName"].ToString() + "\\";

            string SettlementFilesPath = HttpContext.Current.Server.MapPath(@"Files\SettlementFileUpload\Files\") + "\\" + HttpContext.Current.Session["UserName"].ToString() + "\\";


            string ExtractFilesPath = HttpContext.Current.Server.MapPath(@"Files\Extraction\Files\") + "\\" + HttpContext.Current.Session["UserName"].ToString() + "\\";
            ExtractRejFilesPath = HttpContext.Current.Server.MapPath(@"Files\Extraction\RejectedFiles\") + "\\" + HttpContext.Current.Session["UserName"].ToString() + "\\";
            UploadFilesPath = HttpContext.Current.Server.MapPath(@"Files\Upload\Files\") + "\\" + HttpContext.Current.Session["UserName"].ToString() + "\\";
            UploadRejFilesPath = HttpContext.Current.Server.MapPath(@"Files\Upload\ErrorLogs\") + "\\" + HttpContext.Current.Session["UserName"].ToString() + "\\";
            foreach (var filecheck in files)
            {


                string _browsedFileNameSelected = filecheck.ToString();  //  old file name
                string _newFile = "";
                bool performDeleteOnExtract = true;
                string uploadFileName_Extension = Path.GetExtension(_browsedFileNameSelected).Replace(".", "");
                if (_browsedFileNameSelected.ToUpper().Contains("SVS CLOSED LOAN RECEIPT REPORT"))
                {
                    //  File Convertion & Name Conversion
                    _newFile = ExtractFilesPath + "SVS_CLOSED_LOAN_RECEIPT_REPORT" + "120322" + ".CSV";
                    fConvert.getExcelData(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(), ExtractFilesPath, _newFile, _browsedFileNameSelected.Trim().ToUpper());

                }

                else if (_browsedFileNameSelected.ToUpper().Contains("ETCTRANSACTIONREPORT_"))
                {
                    //  File Convertion & Name Conversion
                    _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(".XLSX", "").Trim().ToUpper() + ".CSV";
                    fConvert.getExcelData(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(), ExtractFilesPath, _newFile, _browsedFileNameSelected.Trim().ToUpper());

                }
                //name_conversion(_browsedFileNameSelected.Trim());
                //_browsedFileNameSelected.ToUpper().Contains("ISSRPEQT") || _browsedFileNameSelected.ToUpper().Contains("ACQRPEQT") ||
                else if ( _browsedFileNameSelected.ToUpper().Contains("ISSRPEQ1"))
                {
                    //  Name Conversion
                    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(15, 2) + "_" + _browsedFileNameSelected.Substring(0, 14) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);
                }
                //else if (_browsedFileNameSelected.ToUpper().Contains("ISSRPEQ1"))
                //{
                //    //  Name Conversion
                //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(15, 2) + "_" + _browsedFileNameSelected.Substring(0, 14) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);
                ////}
                //else if (_browsedFileNameSelected.ToUpper().Contains("IMPS_INWARD"))
                //{
                //    //  Name Conversion
                //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(0, 11) + _browsedFileNameSelected.Substring(26, 11) + "_" + _browsedFileNameSelected.Substring(12, 2) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);
                //}
                //else if (_browsedFileNameSelected.ToUpper().Contains("IMPS_OUTWARD"))
                //{
                //    //  Name Conversion
                //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(0, 12) + _browsedFileNameSelected.Substring(27, 11) + "_" + _browsedFileNameSelected.Substring(13, 2) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);

                //}
                //else if (_browsedFileNameSelected.ToUpper().Contains("UPI_INWARD"))
                //{
                //    // Name Conversion
                //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(11, 2) + "_" + _browsedFileNameSelected.Substring(0, 10) + _browsedFileNameSelected.Substring(25, 11) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);

                //}
                else if (_browsedFileNameSelected.ToUpper().Contains("UPIMANDATER"))
                {
                    //  Name Conversion
                    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(0, 10) + _browsedFileNameSelected.Substring(20, 6) + "_" + _browsedFileNameSelected.Substring(27, 2) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);

                }
                //else if (_browsedFileNameSelected.ToUpper().Contains("UPI_OUTWARD"))
                //{
                //    //   Name Conversion
                //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(12, 2) + "_" + _browsedFileNameSelected.Substring(0, 11) + _browsedFileNameSelected.Substring(26, 11) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);

                //}
                //else if (_browsedFileNameSelected.ToUpper().Contains("UPIRAWDATAACQ") || _browsedFileNameSelected.ToUpper().Contains("UPIRAWDATAISS"))
                //{
                //    //  Name Conversion
                //    // _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(23, 2) + "_" + _browsedFileNameSelected.Substring(0, 22) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                //    //NEW FORMAT 3.0
                //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(23, 2) + "_" + _browsedFileNameSelected.Substring(0, 22) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);


                //}
                //else if (_browsedFileNameSelected.ToUpper().Contains("UPIMERCHANTRAWDATAACQEQT") || _browsedFileNameSelected.ToUpper().Contains("UPIMERCHANTRAWDATAISSEQT"))
                //{
                //    //  Name Conversion
                //    // _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(31, 2) + "_" + _browsedFileNameSelected.Substring(0, 30) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                //    //NEW FORMAT 3.0
                //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(31, 2) + "_" + _browsedFileNameSelected.Substring(0, 30) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);


                //}
                //else if (_browsedFileNameSelected.ToUpper().Contains("UPIBBPMERCHANTRAWDATAACQEQT") || _browsedFileNameSelected.ToUpper().Contains("UPIBBPMERCHANTRAWDATAISSEQT"))
                //{
                //    //  Name Conversion
                //    //NEW FORMAT 3.0 ---- NEW UPI BBP MERCHANT FILE
                //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(34, 2) + "_" + _browsedFileNameSelected.Substring(0, 33) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);


                //}
                else if (_browsedFileNameSelected.ToUpper().Contains("UPI_RAWDATAACQ") || _browsedFileNameSelected.ToUpper().Contains("UPI_RAWDATAISS"))
                {
                    //  Name Conversion
                    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(24, 2) + "_" + _browsedFileNameSelected.Substring(0, 23) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                    File.Move(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);

                }
                else if (_browsedFileNameSelected.ToUpper().Contains("UPI_MERCHANTRAWDATAACQEQT") || _browsedFileNameSelected.ToUpper().Contains("UPI_MERCHANTRAWDATAISSEQT"))
                {
                    //  Name Conversion 
                    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(32, 2) + "_" + _browsedFileNameSelected.Substring(0, 31) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);

                }

                //else if (_browsedFileNameSelected.ToUpper().Contains("UPI ADJUSTMENT REPORT"))
                //{
                //    //   Name Conversion
                //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(36, 2) + "_" + _browsedFileNameSelected.Substring(0, 35).Replace(" ", "_").ToUpper() + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4).ToUpper();
                //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);

                //}
                else if (_browsedFileNameSelected.ToUpper().Contains("NEFTINCOMINGTRANSACTIONREPORT"))
                {
                    //  File Convertion & Name Conversion
                    string file = _browsedFileNameSelected.Trim().ToUpper();
                    var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([A-Z]+)\.([A-Za-z]+)$");
                    //var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)\.([A-Za-z]+)$");
                    var result = regex.Match(file);
                    string _fileNameCreditTxn = "NEFT_IN_CREDIT_TXN";
                    string _fileName = "";
                    string _fileDate = "";
                    string _fileExt = "";
                    if (result.Success)
                    {
                        _fileName = result.Groups[1].Value;
                        _fileDate = result.Groups[2].Value;
                        var tempDt = DateTime.ParseExact(_fileDate, new string[] { "d-M-yyyy", "dd-MM-yyyy" }, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                        _fileDate = tempDt.ToString("dd-MMM-yyyy").ToUpper();
                        _fileExt = result.Groups[3].Value;
                        _newFile = ExtractFilesPath + _fileNameCreditTxn.ToUpper() + "_" + _fileDate + ".CSV";
                        bool reader = fConvert.ExcelReader_NEFTInward(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                              _newFile);
                    }
                    else
                    {
                        objTask.Write("Files Name & Path : ");
                    }

                }
                else if (_browsedFileNameSelected.ToUpper().Contains("NEFTOUTGOINGTRANSACTIONREPORT"))
                {
                    //  File Convertion & Name Conversion
                    string file = _browsedFileNameSelected.Trim().ToUpper();
                    var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([A-Z]+)\.([A-Za-z]+)$");
                    //var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)\.([A-Za-z]+)$");
                    var result = regex.Match(file);
                    string _fileNameDebitTxn = "NEFT_OUT_DEBIT_TXN";
                    string _fileNameReturnTxn = "NEFT_OUT_RETURN_TXN";
                    string _fileName = "";
                    string _fileDate = "";
                    string _fileExt = "";
                    if (result.Success)
                    {
                        _fileName = result.Groups[1].Value;
                        _fileDate = result.Groups[2].Value;
                        var tempDt = DateTime.ParseExact(_fileDate, new string[] { "d-M-yyyy", "dd-MM-yyyy" }, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                        _fileDate = tempDt.ToString("dd-MMM-yyyy").ToUpper();
                        _fileExt = result.Groups[3].Value;
                        string _newFile1 = ExtractFilesPath + _fileNameDebitTxn.ToUpper() + "_" + _fileDate + ".CSV";
                        string _newFile2 = ExtractFilesPath + _fileNameReturnTxn.ToUpper() + "_" + _fileDate + ".CSV";
                        _newFile = _newFile1 + ";" + _newFile2;
                        bool reader = fConvert.ExcelReader_NEFTOutward(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                              _newFile1,
                                              _newFile2);

                    }
                    else
                    {
                        objTask.Write("Files Name & Path : ");
                    }
                }
                else if (_browsedFileNameSelected.ToUpper().Contains("NEFTISOINCOMINGTRANSACTIONREPORT"))
                {
                    //  File Convertion & Name Conversion
                    string file = _browsedFileNameSelected.Trim().ToUpper();
                    //var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([A-Z]+)\.([A-Za-z]+)$");
                    var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([0-9_]+)\.([A-Za-z]+)$");
                    //var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)\.([A-Za-z]+)$");
                    var result = regex.Match(file);
                    string _fileNameCreditTxn = "NEFT_ISO_IN_CREDIT_TXN";
                    string _fileName = "";
                    string _fileDate = "";
                    string _fileTime = "";
                    string _fileExt = "";
                    if (result.Success)
                    {
                        _fileName = result.Groups[1].Value;
                        _fileDate = result.Groups[2].Value;
                        _fileTime = result.Groups[3].Value;
                        var tempDt = DateTime.ParseExact(_fileDate, new string[] { "ddMMyyyy", "dd-MM-yyyy" }, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                        _fileDate = tempDt.ToString("dd-MMM-yyyy").ToUpper();
                        // _fileExt = result.Groups[3].Value;
                        _newFile = ExtractFilesPath + _fileNameCreditTxn.ToUpper() + "_" + _fileDate + "_" + _fileTime + ".CSV";
                        bool reader = fConvert.ExcelReader_NEFTInward(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                              _newFile);
                    }
                    else
                    {
                        objTask.Write("Files Name & Path : ");
                    }

                }
                else if (_browsedFileNameSelected.ToUpper().Contains("NEFTISOOUTGOINGTRANSACTIONREPORT"))
                {
                    //  File Convertion & Name Conversion
                    string file = _browsedFileNameSelected.Trim().ToUpper();
                    var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([0-9_]+)\.([A-Za-z]+)$");
                    //var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)[\s]+([A-Z]+)\.([A-Za-z]+)$");
                    //var regex = new Regex(@"^([A-Za-z]+)[\s]+([0-9\-]+)\.([A-Za-z]+)$");
                    var result = regex.Match(file);
                    string _fileNameDebitTxn = "NEFT_ISO_OUT_DEBIT_TXN";
                    string _fileNameReturnTxn = "NEFT_ISO_OUT_RETURN_TXN";
                    string _fileName = "";
                    string _fileDate = "";
                    string _fileTime = "";
                    string _fileExt = "";
                    if (result.Success)
                    {
                        _fileName = result.Groups[1].Value;
                        _fileDate = result.Groups[2].Value;
                        var tempDt = DateTime.ParseExact(_fileDate, new string[] { "d-M-yyyy", "dd-MM-yyyy" }, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None);
                        _fileDate = tempDt.ToString("dd-MMM-yyyy").ToUpper();
                        _fileTime = result.Groups[3].Value;
                        _fileExt = result.Groups[4].Value;
                        string _newFile1 = ExtractFilesPath + _fileNameDebitTxn.ToUpper() + "_" + _fileDate + "_" + _fileTime + ".CSV";
                        string _newFile2 = ExtractFilesPath + _fileNameReturnTxn.ToUpper() + "_" + _fileDate + "_" + _fileTime + ".CSV";
                        _newFile = _newFile1 + ";" + _newFile2;
                        bool reader = fConvert.ExcelReader_NEWNEFTOutward(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                              _newFile1,
                                              _newFile2);

                    }
                    else
                    {
                        objTask.Write("Files Name & Path : ");
                    }
                }

                else if (_browsedFileNameSelected.ToUpper().Contains("VF-AXIS"))
                {
                    //  File Convertion & Name Conversion


                    string file = _browsedFileNameSelected.Trim().ToUpper();
                    var regex = new Regex(@"^[0-9]+ VF-AXIS ([0-9]{2}-[0-9]{2}-[0-9]{4}).XLSX$");
                    var result = regex.Match(file);
                    string fileDate = "";
                    if (result.Success)
                    {
                        DateTime dateTime;
                        if (DateTime.TryParseExact(result.Groups[1].Value, "dd-MM-yyyy", CultureInfo.InvariantCulture,
                                                    DateTimeStyles.None, out dateTime))
                        {
                            fileDate = result.Groups[1].Value;
                            string _fileName = "NON_ESFB_VF_AXIS_" + fileDate;
                            _newFile = ExtractFilesPath + _fileName.ToUpper() + ".CSV";
                            bool reader = fConvert.ExcelReader_NonESFB(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                              _newFile);
                        }
                        else
                        {
                            objTask.Write("Files Name & Path : ");
                        }
                    }
                    else
                    {
                        objTask.Write("Files Name & Path : ");
                    }
                }
                else if (_browsedFileNameSelected.ToUpper().Contains("SME AXIS"))
                {
                    //  File Convertion & Name Conversion

                    string file = _browsedFileNameSelected.Trim().ToUpper();
                    var regex = new Regex(@"^[0-9]+ SME AXIS ([0-9]{2}-[0-9]{2}-[0-9]{4}).XLSX$");
                    var result = regex.Match(file);
                    string fileDate = "";
                    if (result.Success)
                    {
                        DateTime dateTime;
                        if (DateTime.TryParseExact(result.Groups[1].Value, "dd-MM-yyyy", CultureInfo.InvariantCulture,
                                                    DateTimeStyles.None, out dateTime))
                        {
                            fileDate = result.Groups[1].Value;
                            string _fileName = "NON_ESFB_SME_AXIS_" + fileDate;
                            _newFile = ExtractFilesPath + _fileName.ToUpper() + ".CSV";
                            bool reader = fConvert.ExcelReader_NonESFB(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                              _newFile);
                        }
                        else
                        {
                            objTask.Write("Files Name & Path : ");
                        }

                    }
                    else
                    {
                        objTask.Write("Files Name & Path : ");
                    }
                }
                else if (_browsedFileNameSelected.ToUpper().Contains("VF SBI"))
                {
                    //  File Convertion & Name Conversion


                    string file = _browsedFileNameSelected.Trim().ToUpper();
                    var regex = new Regex(@"^VF SBI ([0-9]{2}-[0-9]{2}-[0-9]{4}).XLSX$");
                    var result = regex.Match(file);
                    string fileDate = "";
                    if (result.Success)
                    {
                        DateTime dateTime;
                        if (DateTime.TryParseExact(result.Groups[1].Value, "dd-MM-yyyy", CultureInfo.InvariantCulture,
                                                    DateTimeStyles.None, out dateTime))
                        {
                            fileDate = result.Groups[1].Value;
                            string _fileName = "NON_ESFB_VF_SBI_" + fileDate;
                            _newFile = ExtractFilesPath + _fileName.ToUpper() + ".CSV";
                            bool reader = fConvert.ExcelReader_NonESFB(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                                                      _newFile);

                        }
                        else
                        {
                            objTask.Write("Files Name & Path : ");
                        }

                    }
                    else
                    {
                        objTask.Write("Files Name & Path : ");
                    }
                }
                else if (_browsedFileNameSelected.ToUpper().Contains("OPTRANSACTIONHISTORY"))
                {
                    //  File Convertion & Name Conversion

                    string file = _browsedFileNameSelected.Trim().ToUpper();
                    var regex = new Regex(@"^OPTRANSACTIONHISTORYUX3([0-9]{2}-[0-9]{2}-[0-9]{4}).XLS$");
                    var result = regex.Match(file);
                    string fileDate = "";
                    if (result.Success)
                    {
                        DateTime dateTime;
                        if (DateTime.TryParseExact(result.Groups[1].Value, "dd-MM-yyyy", CultureInfo.InvariantCulture,
                                                    DateTimeStyles.None, out dateTime))
                        {
                            fileDate = result.Groups[1].Value;
                            string _fileName = "OPTRANSACTIONHISTORYUX3" + fileDate;
                            _newFile = ExtractFilesPath + _fileName.ToUpper() + ".CSV";
                            using (Workbook workbook = new Workbook())
                            {
                                workbook.LoadFromFile(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper());
                                Worksheet sheet = workbook.Worksheets[0];
                                sheet.SaveToFile(ExtractFilesPath + _fileName.ToUpper() + ".CSV", "^", Encoding.UTF8);
                                StreamReader file1 = new StreamReader(NeftTempCSVFilesPath + _fileName.ToUpper() + ".CSV");
                                string str = file1.ReadToEnd();
                                file1.Close();
                                str = str.Replace("\"", "");
                                StreamWriter sw = File.AppendText(_newFile);
                                sw.WriteLine(str);
                                sw.Close();
                            }

                        }
                        else
                        {
                            objTask.Write("Files Name & Path : ");
                        }

                    }
                    else
                    {
                        objTask.Write("Files Name & Path : ");
                    }
                }
                else if (_browsedFileNameSelected.ToUpper().Contains("RADIANT_VF") || _browsedFileNameSelected.ToUpper().Contains("RADIANT_SME"))
                {
                    //  File Convertion & Name Conversion

                    objTask.Write("Files Name & Path : " + ExcelUploadPath + _browsedFileNameSelected.Trim().ToUpper());

                    string actualName = _browsedFileNameSelected.Trim().ToUpper();

                    var regex = new Regex(@"^([0-9]{1})([A-Z_]+)([A-Z_]+)([0-9]{2})-([0-9]{2})-([0-9]{4})\.([A-Za-z]+)$");

                    var result = regex.Match(actualName);

                    if (result.Success)
                    {
                        string fileDate = ChangeDateFormatapi("dd-MM-yyyy", "dd-MM-yy", result.Groups[2].Value + "-" + result.Groups[3].Value + "-" + result.Groups[4].Value);
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV");
                        fConvert.ExcelReader_Radiant(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                               _newFile);
                    }
                    else
                    {
                        objTask.Write("Files Name & Path : ");
                    }

                }
                else if (_browsedFileNameSelected.ToUpper().Contains("WORLDLINE"))
                {
                    //  File Convertion & Name Conversion

                    objTask.Write("Files Name & Path : " + ExcelUploadPath + _browsedFileNameSelected.Trim().ToUpper());
                    //CopyPasteFile(browsepath + Filename.Trim().ToUpper(),ExcelUploadPath + _browsedFileNameSelected.Trim().Replace(" ", "_").ToUpper());

                    string actualName = _browsedFileNameSelected.Trim().ToUpper();

                    var regex = new Regex(@"^([0-9]{1})([A-Z_]+)([A-Z_]+)([0-9]{2})-([0-9]{2})-([0-9]{4})\.([A-Za-z]+)$");

                    var result = regex.Match(actualName);

                    if (result.Success)
                    {

                        string fileDate = ChangeDateFormatapi("dd-MM-yyyy", "dd-MM-yy", result.Groups[4].Value + "-" + result.Groups[5].Value + "-" + result.Groups[6].Value);
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV");
                        fConvert.ExcelReader_WL(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                               _newFile);
                    }
                    else
                    {
                        objTask.Write("Files Name & Path : ");
                    }
                }

                else if (_browsedFileNameSelected.ToUpper().Contains("RMU_BR_") || _browsedFileNameSelected.ToUpper().Contains("RMU_VR_"))
                {
                    objTask.Write("Files Name & Path : " + ExcelUploadPath + _browsedFileNameSelected.Trim().ToUpper());
                    string folderPath = HttpContext.Current.Session["UserName"] != null ? HttpContext.Current.Session["UserName"].ToString() : "DefaultUsername";
                    string ExtractFilePath = Path.Combine(HttpContext.Current.Server.MapPath(@"Files\Extraction\Files\"), folderPath);
                    string brFilepathIp = ExtractFilePath;
                    string brFilepathOp = ExcelUploadPath;
                    string exFileName = _browsedFileNameSelected.Trim().ToUpper();
                    string basePath = Path.Combine(HttpContext.Current.Server.MapPath(@"Files\Extraction\Files\"), folderPath);

                    try
                    {
                        string b = string.Empty;
                        b = fConvert.ExcelReader_RAWBR(brFilepathIp, basePath, exFileName);
                        _newFile = b;
                    }
                    catch (Exception ex)
                    {
                        objTask.Write("Files Name & Path : ");
                    }

                }
                //else if (_browsedFileNameSelected.ToUpper().Contains("_BR_"))
                //{
                //    //  File Convertion & Name Conversion

                //    objTask.Write("Files Name & Path : " + ExcelUploadPath + _browsedFileNameSelected.Trim().ToUpper());
                //    //CopyPasteFile(browsepath + Filename.Trim().ToUpper(),ExcelUploadPath + _browsedFileNameSelected.Trim().Replace(" ", "_").ToUpper());

                //    string actualName = _browsedFileNameSelected.Trim().ToUpper();

                //    string file = _browsedFileNameSelected.Trim().ToUpper();

                //    try
                //    {
                //        _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV");
                //        fConvert.ExcelReader_RAWOutputRMU(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                //             _newFile, "|");
                //    }
                //    catch (Exception ex)
                //    {
                //        objTask.Write("Files Name & Path : ");
                //    }
                //}
                //////////////

             //else if (_browsedFileNameSelected.ToUpper().Contains("_BR_"))
                //{
                //    List<string> browsedFileNameSelected = new List<string>();
                //    foreach (GridViewRow grs in _gvFiles.Rows)
                //    {


             //        CheckBox chkFiles = (CheckBox)grs.FindControl("chkFiles");
                //        LinkButton lbtnFileName = (LinkButton)grs.FindControl("lbtnFileName");
                //        // Check if the CheckBox is checked
                //        if (chkFiles.Checked)
                //        {
                //            // Append the filename to _browsedFileNameSelected
                //            browsedFileNameSelected.Add(lbtnFileName.Text); // You can use a delimiter like ';' if you have multiple filenames
                //        }
                //    }
                //    if (!string.IsNullOrEmpty(_browsedFileNameSelected))
                //    {
                //        _browsedFileNameSelected = _browsedFileNameSelected.TrimEnd(';');
                //    }
                //    string[] fileNames = browsedFileNameSelected.ToArray();
                //     string sourceFilePath = "path_to_source_file.xlsx";
                //    //_browsedFileNameSelected.Split(';');
                //    //string sheetName1 = "Sheet1";
                //    //string sheetName2 = "Sheet2";
                //    string outputFileName = "CombinedOutput.xlsx";
                //    string outputFolderPath = Server.MapPath(@"Files\RMU_NEW\");
                //    //string[] fileNames = _browsedFileNameSelected.Trim().ToUpper();
                //    ExcelSplitter combiner = new ExcelSplitter();
                //    combiner.SplitSheets(sourceFilePath, outputFolderPath);
                //}

                 //////////////

             //else if (_browsedFileNameSelected.ToUpper().Contains("_MAN_"))
                //{
                //    //  File Convertion & Name Conversion

             //    objTask.Write("Files Name & Path : " + ExcelUploadPath + _browsedFileNameSelected.Trim().ToUpper());
                //    //CopyPasteFile(browsepath + Filename.Trim().ToUpper(),ExcelUploadPath + _browsedFileNameSelected.Trim().Replace(" ", "_").ToUpper());

             //    string actualName = _browsedFileNameSelected.Trim().ToUpper();

             //    string file = _browsedFileNameSelected.Trim().ToUpper();

             //    try
                //    {
                //        _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV");
                //        fConvert.ExcelReader_RAWOutput(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                //             _newFile, "|");
                //    }
                //    catch (Exception ex)
                //    {
                //        objTask.Write("Files Name & Path : ");
                //    }
                //}
                else if (_browsedFileNameSelected.ToUpper().Contains("_MAN_"))
                {
                    //  File Convertion & Name Conversion

                    objTask.Write("Files Name & Path : " + ExcelUploadPath + _browsedFileNameSelected.Trim().ToUpper());
                    //CopyPasteFile(browsepath + Filename.Trim().ToUpper(),ExcelUploadPath + _browsedFileNameSelected.Trim().Replace(" ", "_").ToUpper());

                    string actualName = _browsedFileNameSelected.Trim().ToUpper();

                    string file = _browsedFileNameSelected.Trim().ToUpper();

                    try
                    {
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV");
                        fConvert.ExcelReader_RAWOutput(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                             _newFile, "|");
                    }
                    catch (Exception ex)
                    {
                        objTask.Write("Files Name & Path : ");
                    }
                }


                else if (_browsedFileNameSelected.ToUpper().Contains("SVS_UNO"))
                {
                    //  File Convertion & Name Conversion

                    objTask.Write("Files Name & Path : " + ExcelUploadPath + _browsedFileNameSelected.Trim().ToUpper());
                    //CopyPasteFile(browsepath + Filename.Trim().ToUpper(),ExcelUploadPath + _browsedFileNameSelected.Trim().Replace(" ", "_").ToUpper());

                    string actualName = _browsedFileNameSelected.Trim().ToUpper();

                    string file = _browsedFileNameSelected.Trim().ToUpper();

                    try
                    {
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV");
                        fConvert.ExcelReader_RAWOutput(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                             _newFile, "|");
                    }
                    catch (Exception ex)
                    {
                        objTask.Write("Files Name & Path : ");
                    }
                }
                else if (_browsedFileNameSelected.ToUpper().Contains("GL_ACCT_") || _browsedFileNameSelected.ToUpper().Contains("SELF_REGISTRATION-CBS") || _browsedFileNameSelected.Contains("TAG_ISSUANCE-CBS") || _browsedFileNameSelected.Contains("TAG_RECHARGE-CBS"))
                {
                    //  File Convertion & Name Conversion

                    _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(".XLSX", "").Trim().ToUpper() + ".CSV";
                    fConvert.getExcelData(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(), ExtractFilesPath, _newFile, _browsedFileNameSelected.Trim().ToUpper());

                }
                else if (_browsedFileNameSelected.ToUpper().Contains("PV_EQUITASETC_"))
                {
                    //  File Convertion & Name Conversion

                    _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(".XLS", "").Trim().ToUpper() + ".CSV";
                    fConvert.getExcelData(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(), ExtractFilesPath, _newFile, _browsedFileNameSelected.Trim().ToUpper());

                }
                else if (_browsedFileNameSelected.ToUpper().Contains("ACQRPESF"))
                {
                    //  Name Conversion
                    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(15, 2) + "_" + _browsedFileNameSelected.Substring(0, 14) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);
                }
                else if (_browsedFileNameSelected.ToUpper().Contains("ISSRPESF"))
                {
                    //  Name Conversion
                    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(15, 2) + "_" + _browsedFileNameSelected.Substring(0, 14) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);
                }
                else if (_browsedFileNameSelected.ToUpper().Contains("AEPS_CARD_PIN_DAILY_REPORT"))
                {
                    //  Name Conversion
                    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(27, 2) + "_" + _browsedFileNameSelected.Substring(0, 26) + "_" + _browsedFileNameSelected.Substring(30, 10) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);
                }


                //else if (_browsedFileNameSelected.ToUpper().Contains("ACQRPESU"))
                //{
                //    //  Name Conversion
                //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(15, 2) + "_" + _browsedFileNameSelected.Substring(0, 14) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);
                //}
                //else if (_browsedFileNameSelected.ToUpper().Contains("ISSRPESU"))
                //{
                //    //  Name Conversion
                //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(15, 2) + "_" + _browsedFileNameSelected.Substring(0, 14) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 5);
                //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);
                //}
                //else if (_browsedFileNameSelected.ToUpper().Contains("AEPS_DAILY_TXN_REPORT_"))
                //{
                //    //  Name Conversion
                //    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(0, 30) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);
                //}
                else if (_browsedFileNameSelected.ToUpper().Contains("GRIDDATA_CH"))
                {
                    //  Name Conversion
                    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(0, 11) + "_" + _browsedFileNameSelected.Substring(19, 6) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                    File.Move(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);

                }
                else if (_browsedFileNameSelected.ToUpper().Contains("EQT_MATM_TXN_REPORT"))
                {
                    //   Name Conversion
                    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(20, 2) + "_" + _browsedFileNameSelected.Substring(0, 19).Replace(" ", "_").ToUpper() + "_" + _browsedFileNameSelected.Substring(23, 8) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4).ToUpper();
                    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);

                }

               // else if (_browsedFileNameSelected.ToUpper().Contains("EQT_MATM_TXN_REPORT_"))
                //{
                //   Name Conversion
                //   _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(20, 2) + "_" + _browsedFileNameSelected.Substring(0, 19).Replace(" ", "_").ToUpper() + "_" + _browsedFileNameSelected.Substring(23, 8) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4).ToUpper();
                //    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);

              //  }
                else if (_browsedFileNameSelected.ToUpper().Contains("EQT_CONSOLIDATED_MATM_TXN_REPORT_"))
                {
                    //  Name Conversion
                    _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(0, 41) + _browsedFileNameSelected.Substring(_browsedFileNameSelected.Length - 4);
                    File.Copy(ExtractFilesPath + _browsedFileNameSelected.Trim(), _newFile);
                }
                //else if (_browsedFileNameSelected.ToUpper().Contains("ACCOUNT_STATEMENT_OF_TXN_"))
                //{
                //    try
                //    {
                //        _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV");
                //        fConvert.ExcelReader_RAWOutput(ExtractFilesPath + _browsedFileNameSelected.Trim().Replace(" ", "_").ToUpper(),
                //             _newFile, "^");
                //    }
                //    catch (Exception ex)
                //    {
                //        objTask.Write("Files Name & Path : ");
                //    }
                //}
                else if (_browsedFileNameSelected.ToUpper().Contains("RTGSINCOMINGREPORT"))
                {
                    try
                    {
                        if (_browsedFileNameSelected.Contains("EOD"))
                        {
                            _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV").Replace("_EOD", "");
                            //fConvert.ExcelReaderByOpenXML(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                            //     _newFile, "|");
                            fConvert.ExcelReader_RAWOutput(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                       _newFile, "|");
                        }
                        else
                        {
                            _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "-").ToUpper().Replace(".XLSX", ".CSV");
                          //    fConvert.ExcelReader_RAWOutput(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                          //_newFile, "|");
                            fConvert.ExcelReader_RAWOutput(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                       _newFile, "|");
                        }

                    }
                    catch (Exception ex)
                    {
                        objTask.Write("Files Name & Path : ");
                    }
                }
                else if (_browsedFileNameSelected.ToUpper().Contains("RTGSOUTGOINGREPORT"))
                {
                    try
                    {
                        if (_browsedFileNameSelected.Contains("EOD"))
                        {
                            _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "_").ToUpper().Replace(".XLSX", ".CSV").Replace("_EOD", "");
                            //fConvert.ExcelReaderByOpenXML(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                            //     _newFile, "|");
                            fConvert.ExcelReader_RAWOutput(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                       _newFile, "|");
                        }
                        else
                        {
                            _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "-").ToUpper().Replace(".XLSX", ".CSV");
                            //fConvert.ExcelReaderByOpenXML(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                            //     _newFile, "|");
                            fConvert.ExcelReader_RAWOutput(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                       _newFile, "|");
                        }
                    }
                    catch (Exception ex)
                    {
                        objTask.Write("Files Name & Path : ");
                    }
                }
                //else if (_browsedFileNameSelected.ToUpper().Contains("TRANSACTIONREPORT"))
                //{
                //    try
                //    {

                //        _newFile = ExtractFilesPath + _browsedFileNameSelected.Substring(0, 17) + _browsedFileNameSelected.Substring(18, 10) + ".CSV";
                //        fConvert.getExcelData(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(), ExtractFilesPath, _newFile, _browsedFileNameSelected.Trim().ToUpper());
                //        File.Delete(ExtractFilesPath + _browsedFileNameSelected.Trim());
                //    }
                //    catch (Exception ex)
                //    {
                //        objTask.Write("Files Name & Path : ");
                //    }
                //}
                else if (_browsedFileNameSelected.ToUpper().Contains("NGRTGS"))
                {
                    try
                    {
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Replace(" ", "_").ToUpper().Replace(".XLS", ".CSV");
                        fConvert.ExcelReaderBySpireXLS2(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(),
                             _newFile, "|", new int[] { 2, 4, 5, 9, 14, 17 });
                    }
                    catch (Exception ex)
                    {
                        objTask.Write("Files Name & Path : ");
                    }
                }
                /********** 
                Default Excel File Convert into CSV format.
                *********/
                else if (uploadFileName_Extension == "XLSX" || uploadFileName_Extension == "XLS" || uploadFileName_Extension == "XLSB" || uploadFileName_Extension == "XML" || uploadFileName_Extension == "xlsx")
                {
                    if (uploadFileName_Extension == "XLSX" || uploadFileName_Extension == "xlsx")
                    {
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper().Replace(".XLSX", "") + ".CSV";
                    }
                    else if (uploadFileName_Extension == "XLS")
                    {
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper().Replace(".XLS", "") + ".CSV";

                    }
                    else if (uploadFileName_Extension == "XLSB")
                    {
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper().Replace(".XLSB", "") + ".CSV";
                    }
                    else if (uploadFileName_Extension == "XML")
                    {
                        _newFile = ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper().Replace(".XML", "") + ".CSV";
                    }



                    fConvert.getExcelData(ExtractFilesPath + _browsedFileNameSelected.Trim().ToUpper(), ExtractFilesPath, _newFile, _browsedFileNameSelected.Trim().ToUpper());

                }

              //End
                else
                {
                    if (_browsedFileNameSelected.ToUpper().Contains("AEPS_ISSUER_TXN_REPORT_"))
                    {
                        File.Move(ExtractFilesPath + _browsedFileNameSelected.Trim(), ExtractFilesPath + "Temp_" + _browsedFileNameSelected.Trim());
                        FileConverter.BulkFileWriter bFileWriter = new FileConverter.BulkFileWriter(ExtractFilesPath + _browsedFileNameSelected.Trim());
                        StreamReader newFileWrite = new StreamReader(ExtractFilesPath + "Temp_" + _browsedFileNameSelected.Trim());
                        string recordLine = string.Empty;
                        while (!newFileWrite.EndOfStream)
                        {
                            recordLine = newFileWrite.ReadLine();
                            bFileWriter.insertLine(recordLine.Replace("\"", ""));
                        }
                        bFileWriter.finishInsert();
                        newFileWrite.Dispose();
                        newFileWrite.Close();
                        File.Delete(ExtractFilesPath + "Temp_" + _browsedFileNameSelected.Trim());
                    }
                    _newFile = ExtractFilesPath + _browsedFileNameSelected.Trim();
                    performDeleteOnExtract = false;
                }

                if (_newFile.Contains(";"))
                {
                    foreach (string _nFile in _newFile.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                    {
                        _lstFiles.Add(new List_Files_Details()
                        {
                            FileName = Path.GetFileName(_nFile),
                            OriginalFileName = _browsedFileNameSelected,
                            PerformDeleteOnExtract = performDeleteOnExtract,
                            IsMoreThanOneNewFile = true
                        });
                    }
                }
                else
                {
                    _lstFiles.Add(new List_Files_Details()
                    {
                        FileName = Path.GetFileName(_newFile),
                        OriginalFileName = _browsedFileNameSelected,
                        PerformDeleteOnExtract = performDeleteOnExtract
                    });
                }

            }

            //  verification 



            return _lstFiles;
        }

        public static string CopyPasteFile(string sourcePath, string destinationPath, string filename)
        {
            BL_Task_Extract_Uploadapi objTask = new BL_Task_Extract_Uploadapi();
            DirectoryInfo createFolder = new DirectoryInfo(destinationPath);
            if (!createFolder.Exists)
                createFolder.Create();
            // string filename = Path.GetFileName(sourcePath);
            objTask.Write("FIle name " + filename + "copy started");
            string extractionpath = Path.Combine(destinationPath, filename);
            if (File.Exists(extractionpath))
                File.Delete(extractionpath);
            System.IO.File.Copy((sourcePath), (extractionpath));
            objTask.Write("FIle name " + filename + "copy Finished");
            return string.Empty;
        }

        private static string ChangeDateFormatapi(string inputFormat, string outputFormat, string inputDate)
        {
            DateTime dateTime;
            if (DateTime.TryParseExact(inputDate, inputFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out dateTime))
            {
                return dateTime.ToString(outputFormat);
            }
            return "";
        }

        private static string[] GetDateAndCycleAndTypeapi(String filename)
        {
            string[] obj = new string[3];
            if (filename.Contains("IMPSNTSLEQT"))
            {
                var regex = new Regex(@"^([A-Z]+)([0-9]{2})([0-9]{2})([0-9]{2})_([0-9]+[A-Z]+)\.([A-Za-z]+)$");
                var result = regex.Match(filename);
                var temp_date = "";
                var cycle = "";
                var type = "";
                if (result.Success)
                {
                    temp_date = result.Groups[2].Value + "-" + result.Groups[3].Value + "-" + result.Groups[4].Value;
                    cycle = result.Groups[5].Value;
                    type = result.Groups[1].Value;
                }
                obj[0] = temp_date;
                obj[1] = cycle;
                obj[2] = type;
            }
            else if (filename.Contains("UPI_NTSLEQT"))
            {
                var regex = new Regex(@"^([A-Z]+)_([A-Z]+)([0-9]{2})([0-9]{2})([0-9]{2})_([0-9]+[A-Z]+)\.([A-Za-z]+)$");
                var result = regex.Match(filename);
                var temp_date = "";
                var cycle = "";
                var type = "";
                if (result.Success)
                {
                    temp_date = result.Groups[3].Value + "-" + result.Groups[4].Value + "-" + result.Groups[5].Value;
                    cycle = result.Groups[6].Value;
                    type = result.Groups[1].Value + "_" + result.Groups[2].Value;
                }
                obj[0] = temp_date;
                obj[1] = cycle;
                obj[2] = type;
            }

            else if (filename.Contains("MATM_NTSLESF"))
            {
                var regex = new Regex(@"^([A-Z]+)_([A-Z]+)([0-9]{2})([0-9]{2})([0-9]{2})_([0-9]+[A-Z]+)\.([A-Za-z]+)$");
                var result = regex.Match(filename);
                var temp_date = "";
                var cycle = "";
                var type = "";
                if (result.Success)
                {
                    temp_date = result.Groups[3].Value + "-" + result.Groups[4].Value + "-" + result.Groups[5].Value;
                    cycle = result.Groups[6].Value;
                    type = result.Groups[1].Value + "_" + result.Groups[2].Value;
                }
                obj[0] = temp_date;
                obj[1] = cycle;
                obj[2] = type;
            }


            // {
            //    temp_date,
            //    cycle,
            //    type
            //};
            return obj;
        }

        private static string ChangeDateFormatAPI(string inputFormat, string outputFormat, string inputDate)
        {
            DateTime dateTime;
            if (DateTime.TryParseExact(inputDate, inputFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out dateTime))
            {
                return dateTime.ToString(outputFormat);
            }
            return "";
        }

        protected static bool IsValidFileSuppliedapi(string uploadedFileName)
        {
            Recon_Common.ActivityLog log = new Recon_Common.ActivityLog();

            uploadedFileName = uploadedFileName.ToUpper();

            string uploadFileName_NameOnly = Path.GetFileNameWithoutExtension(uploadedFileName);

            string uploadFileName_Extension = Path.GetExtension(uploadedFileName).Replace(".", "");

            string Qry = "";

            Qry = "SELECT FILE_NAME, FILE_EXTENSION FROM RECON_CONFIG_FNAME_BROWSE_F2 WHERE STATUS='A'";

            DataTable dt_browser_data = new DataTable();

            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDALAPI DAL = new OracleDALAPI();
                DAL.ReturnDataTable(Qry, CommandType.Text, dt_browser_data, null);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                ReconDAL.SqlDAL DAL = new ReconDAL.SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt_browser_data);
            }

            string[] fNameListBrowse = dt_browser_data.Rows.OfType<DataRow>().Select(k => k[0].ToString().ToUpper()).ToArray();

            string[] fExtensionBrowse = dt_browser_data.Rows.OfType<DataRow>().Select(k => k[1].ToString().ToUpper()).ToArray();

            fNameListBrowse = fNameListBrowse.Distinct().ToArray();

            fExtensionBrowse = fExtensionBrowse.Distinct().ToArray();

            string tempfNameListBrowse = fNameListBrowse.FirstOrDefault(uploadFileName_NameOnly.Contains);
            string tempfExtensionListBrowse = fExtensionBrowse.FirstOrDefault(x => x.ToString() == uploadFileName_Extension);
            if (tempfNameListBrowse != null && tempfExtensionListBrowse != null)
            {
                return true;
            }
            else
            {
                Qry = "Select A.FIN_ID, ENTITY_ID,SOURCE_ID,DT_FILENAME_IN,DT_INPUT_FORMAT,DT_OUTPUT_FORMAT,DT_STARTPOS,DT_FLDPLACE,DT_DELIMETER,DT_REC_DESC,DT_IDENTIFIER,DT_CONTAIN_LINE,DT_READLINES_LIMIT,IP_FILENAME_IN,IP_FILE_IDENTIFIER,IP_STARTPOS,IP_LEN,IP_FLDPLACE,IP_DELIMETER,IP_REC_DESC,IP_CONTAIN_LINE,IP_READLINES_LIMIT,IP_CYCLE_END,IP_CYCLE_STARTPOS,UPPER(REPLACE(IP_EXTENSION,'.','')) AS IP_EXTENSION,IP_CHECK_DB,IP_DB_NAME,IP_DB_FLD,UPPER(OP_FILE_IDENTIFIER) AS OP_FILE_IDENTIFIER,OP_STARTPOS,UPPER(REPLACE(OP_EXTENSION,'.','')) AS OP_EXTENSION,(Select TXN_VIEWER_FLAG from recon_entity where entity_id=a.entity_id and FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' OR PFIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "')) as TXN_VIEWER_FLAG from RECON_ENTITY_FILE_CONFIG A WHERE A.FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' OR PFIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "') GROUP BY A.FIN_ID,ENTITY_ID,SOURCE_ID,DT_FILENAME_IN,DT_INPUT_FORMAT,DT_OUTPUT_FORMAT,DT_STARTPOS,DT_FLDPLACE,DT_DELIMETER,DT_REC_DESC,DT_IDENTIFIER,DT_CONTAIN_LINE,DT_READLINES_LIMIT,IP_FILENAME_IN,IP_FILE_IDENTIFIER,IP_STARTPOS,IP_LEN,IP_FLDPLACE,IP_DELIMETER,IP_REC_DESC,IP_CONTAIN_LINE,IP_READLINES_LIMIT, IP_EXTENSION,IP_CHECK_DB,IP_DB_NAME,IP_DB_FLD,OP_FILE_IDENTIFIER,OP_STARTPOS,OP_EXTENSION,entity_id,IP_CYCLE_END,IP_CYCLE_STARTPOS";

                DataTable dtFileName = new DataTable();

                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDALAPI DAL = new OracleDALAPI();
                    DAL.ReturnDataTable(Qry, CommandType.Text, dtFileName, null);
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    ReconDAL.SqlDAL DAL = new ReconDAL.SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dtFileName);
                }

                DataRow[] drFileName = dtFileName.Select("IP_FILENAME_IN='FN'");
                DataRow[] drFileContent = dtFileName.Select("IP_FILENAME_IN='FC'");
               
                #region FileNameIdentifier
                if (drFileName.Length > 0)
                {
                    bool isFileValid = false;
                    log.Write("Browse File->FileValidation->Identifier in FileName->Start");
                    foreach (DataRow dr in drFileName)
                    {
                        string result = string.Empty;

                        if (dr["IP_CHECK_DB"].ToString() == "0")
                        {

                            string tempUploadedFileName = "";
                            try
                            {

                                //string diss = dr["IP_FILE_IDENTIFIER"].ToString().ToUpper();



                                if (uploadedFileName.Substring(Convert.ToInt16(dr["IP_STARTPOS"].ToString()) - 1, Convert.ToInt16(dr["IP_LEN"].ToString())) == dr["IP_FILE_IDENTIFIER"].ToString().ToUpper())
                                {
                                    if (dr["IP_CYCLE_END"].ToString() == "_")
                                    {
                                        int startIndex = Convert.ToInt32(dr["IP_CYCLE_STARTPOS"].ToString());
                                        int endIndex = uploadedFileName.LastIndexOf(dr["IP_CYCLE_END"].ToString());
                                        string prefix = uploadedFileName.Substring(0, startIndex);
                                        string suffix = uploadedFileName.Substring(endIndex + 1);
                                        string processedFileName = prefix + suffix;
                                        uploadedFileName = processedFileName;
                                    }

                                    //  Removing input file identifier from filename
                                    tempUploadedFileName = uploadedFileName.Replace(uploadedFileName.Substring(Convert.ToInt16(dr["IP_STARTPOS"].ToString()) - 1, Convert.ToInt16(dr["IP_LEN"].ToString())), "");

                                    //  Removing unnecessary things from file identifier end to file date start
                                    int lengthOfUnnecessary = Convert.ToInt16(dr["DT_STARTPOS"].ToString()) - Convert.ToInt16(dr["IP_LEN"].ToString());

                                    if (lengthOfUnnecessary > 0)
                                    {
                                        tempUploadedFileName = tempUploadedFileName.Replace(uploadedFileName.Substring(Convert.ToInt16(dr["IP_LEN"].ToString()), lengthOfUnnecessary), "");
                                    }

                                    //  Removing file extension
                                    tempUploadedFileName = tempUploadedFileName.Replace("." + dr["IP_EXTENSION"].ToString(), "");

                                    DateTime dateTime;
                                    if (DateTime.TryParseExact(tempUploadedFileName, dr["DT_INPUT_FORMAT"].ToString(), CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out dateTime))
                                    {
                                        isFileValid = true;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                            }
                        }

                        else if (dr["IP_CHECK_DB"].ToString() == "1")
                        {
                            int Cnt = 0;
                            string FinId = string.Empty;
                            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                            {
                                OracleDALAPI DAL = new OracleDALAPI();
                                Qry = "SELECT FIN_ID FROM " + dr["IP_DB_NAME"].ToString() + " WHERE UPPER(" + dr["IP_DB_FLD"].ToString() + ")='" + uploadedFileName.Substring(Convert.ToInt16(dr["IP_STARTPOS"].ToString()) - 1, Convert.ToInt16(dr["IP_LEN"].ToString())).Trim().ToUpper() + "' and FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' OR PFIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "')";
                                FinId = DAL.ReturnScalar(Qry, CommandType.Text);
                                if (FinId != "")
                                {
                                    Qry = "SELECT NVL(COUNT(1),0) FROM " + dr["IP_DB_NAME"].ToString() + " WHERE UPPER(" + dr["IP_DB_FLD"].ToString() + ")='" + uploadedFileName.Substring(Convert.ToInt16(dr["IP_STARTPOS"].ToString()) - 1, Convert.ToInt16(dr["IP_LEN"].ToString())).Trim().ToUpper() + "' and '" + dr["FIN_ID"].ToString() + "'='" + FinId + "'";
                                    Cnt = Convert.ToInt16(DAL.ReturnScalar(Qry, CommandType.Text));
                                }
                            }
                            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                            {
                                ReconDAL.SqlDAL DAL = new ReconDAL.SqlDAL(HttpContext.Current.Session);
                                Qry = "SELECT ISNULL(COUNT(1),0) FROM " + dr["IP_DB_NAME"].ToString() + " WHERE UPPER(" + dr["IP_DB_FLD"].ToString() + ")='" + uploadedFileName.Substring(Convert.ToInt16(dr["IP_STARTPOS"].ToString()) - 1, Convert.ToInt16(dr["IP_LEN"].ToString())).Trim().ToUpper() + "' and FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' OR PFIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "')";
                                Cnt = Convert.ToInt16(DAL.ReturnScalar(Qry, CommandType.Text));
                            }
                            if (Cnt > 0)
                            {
                                isFileValid = true;
                            }
                        }

                        //--
                    }
                    if (isFileValid)
                    {
                        return isFileValid;
                    }

                }
                #endregion
                // Ended
                //Check Condition for FileContent
                #region FileContentIdentifier
                #endregion

            }
            return false;
        }


        protected void btnDecrypt_Click(object sender, EventArgs e)
        {
            //BL_Task_Extract_Upload Decrpt = new BL_Task_Extract_Upload();
            //objTask.Write("btnDecrypt_Click button clicked Extraction Process Started");
            //lblExtractUploadVal.Text = "";
            //Msg = Decrpt.Decryption(gvFiles);
            //ShowMsg(Msg);
            //objTask.Write("Decryption Process Completed");

            objTask.Write("btnExtract_Click button clicked Extraction Process Started");
            lblExtractUploadVal.Text = "";
            //Msg = objTask.Extraction(gvFiles,);
            ShowMsg(Msg);
            objTask.Write("Extraction Process Completed");
        }
        private void ShowMsg(string Msg)
        {
            if (Msg != "")
            {
                //ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
                lblExtractUploadVal.Text = Msg;
                if (Msg.Contains("Saved Successfully") == true) { lblExtractUploadVal.ForeColor = System.Drawing.Color.Green; }
                else
                {
                    lblExtractUploadVal.ForeColor = System.Drawing.Color.Red;
                }
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {

        }
        protected void btnDummy_Click(object sender, EventArgs e)
        {
            OpenFilePopUp(hfFilePath.Value.Trim());
        }
        private void OpenFilePopUp(string FilePathDetails)
        {
            try
            {
                objTask.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Started to View Files");
                objTask.Write("Started to View Files");
                string[] FilePath = null;
                string ReadFilePath = string.Empty;
                if (FilePathDetails != string.Empty)
                {
                    //HttpContext.Current.Session["UserName"].ToString()
                    FilePath = FilePathDetails.Split('|');
                    ReadFilePath = Server.MapPath(FilePath[1].Replace("~", "\\")) + "\\" + FilePath[0];
                    objTask.Write("File View Path : " + ReadFilePath);
                    lblFileNameCaption.Text = "File From : " + FilePath[1].Replace("~", "\\") + "\\" + FilePath[0];
                    lblFileNameCaption.ForeColor = System.Drawing.Color.White;
                    StreamReader sr = new StreamReader(ReadFilePath);
                    txtFileContent.Text = sr.ReadToEnd();
                    this.ModalPopupViewFile.Show();

                }
                objTask.Write("View Files Completed");
                objTask.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "View Files Completed");
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message.Replace("'", "") + "After Upload Process you have not view the Extraction Files!!!");
            }
        }


    }
    //    public class ExcelSplitter : System.Web.UI.Page
    //         {
    //    public void SplitSheets(string sourceFilePath, string outputFolderPath)
    //    {
    //        // Check if the source file exists
    //        if (!File.Exists(sourceFilePath))
    //        {
    //            throw new FileNotFoundException($"Source file '{sourceFilePath}' not found.");
    //        }

    //        // Create an instance of Excel application
    //        var excelApp = new Excel.Application();

    //        // Disable alerts and visibility to speed up the process
    //        excelApp.DisplayAlerts = false;
    //        excelApp.Visible = false;

    //        // Open the source workbook
    //        var workbook = excelApp.Workbooks.Open(sourceFilePath);

    //        try
    //        {
    //            // Get the SR sheet
    //            Excel.Worksheet srSheet = (Excel.Worksheet)workbook.Sheets["SR"];
    //            if (srSheet != null)
    //            {
    //                // Create a new workbook for SR sheet
    //                var srWorkbook = excelApp.Workbooks.Add();
    //                var srSheetCopy = srWorkbook.Sheets[1] as Excel.Worksheet;
    //                srSheet.Copy(srSheetCopy);

    //                // Set the output file path for SR sheet
    //                string srOutputFilePath = Path.Combine(outputFolderPath, Path.GetFileNameWithoutExtension(sourceFilePath) + "_SR.xlsx");

    //                // Save the SR workbook as a separate Excel file
    //                srWorkbook.SaveAs(srOutputFilePath);
    //                srWorkbook.Close();
    //            }
    //            else
    //            {
    //                throw new InvalidOperationException("SR sheet not found in the source workbook.");
    //            }

    //            // Get the AOF sheet
    //            Excel.Worksheet aofSheet = (Excel.Worksheet)workbook.Sheets["AOF"];
    //            if (aofSheet != null)
    //            {
    //                // Create a new workbook for AOF sheet
    //                var aofWorkbook = excelApp.Workbooks.Add();
    //                var aofSheetCopy = aofWorkbook.Sheets[1] as Excel.Worksheet;
    //                aofSheet.Copy(aofSheetCopy);

    //                // Set the output file path for AOF sheet
    //                string aofOutputFilePath = Path.Combine(outputFolderPath, Path.GetFileNameWithoutExtension(sourceFilePath) + "_AOF.xlsx");

    //                // Save the AOF workbook as a separate Excel file
    //                aofWorkbook.SaveAs(aofOutputFilePath);
    //                aofWorkbook.Close();
    //            }
    //            else
    //            {
    //                throw new InvalidOperationException("AOF sheet not found in the source workbook.");
    //            }
    //        }
    //        finally
    //        {
    //            // Close and quit Excel application
    //            workbook.Close(false);
    //            excelApp.Quit();

    //            // Release COM objects
    //            System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
    //            System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);

    //            GC.Collect();
    //            GC.WaitForPendingFinalizers();
    //        }
    //    }
    //}
    // public class ExcelCombiner : System.Web.UI.Page
    //{
    //    public void CombineFiles(string[] fileNames, string outputFileName, string outputFolderPath)
    //    {
    //        // Create a new output Excel file
    //        string outputFilePath = Path.Combine(outputFolderPath, outputFileName);

    //        string[] individualFileNames = fileNames[0].Split(new string[] { "XLSX" }, StringSplitOptions.RemoveEmptyEntries);
    //        string appPath = Server.MapPath(@"Files\Extraction\Files\") + HttpContext.Current.Session["UserName"].ToString() + "\\";

    //        using (StreamWriter outputFile = new StreamWriter(outputFilePath))
    //        {
    //            foreach (var fileName in fileNames)
    //            {
    //                string sheetName = Path.GetFileNameWithoutExtension(fileName);
    //                ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add(sheetName);
    //            }
    //        }


    //        Console.WriteLine("Files combined successfully and saved in folder: " + outputFolderPath);
    //    }

    //    private void WriteDataToSheet(StreamWriter outputFile, string fileName, string sheetName)
    //    {
    //        // Open the input file
    //        using (StreamReader inputFile = new StreamReader(fileName))
    //        {
    //            string line;
    //            while ((line = inputFile.ReadLine()) != null)
    //            {
    //                // Write the line to the output file
    //                outputFile.WriteLine(sheetName + "\t" + line); // Append sheet name to each line for differentiation
    //            }
    //        }
    //    }
    //}

    //public class ExcelCombiner
    //{
    //    public void CombineFiles(string[] fileNames, string outputFileName)
    //    {
    //        // Create a DataTable to hold combined data
    //        DataTable combinedDataTable = new DataTable();

    //        // Iterate through each file
    //        foreach (var fileName in fileNames)
    //        {
    //            if (Path.GetFileName(fileName).Contains("_BR_"))
    //            {
    //                // Read data from Excel file into a DataTable
    //                DataTable dataTable = ReadExcelFile(fileName);

    //                // Merge the DataTable with the combined DataTable
    //                combinedDataTable.Merge(dataTable);
    //            }
    //        }

    //        // Export combined DataTable to Excel file
    //        ExportToExcel(combinedDataTable, outputFileName);

    //        Console.WriteLine("Files combined successfully.");
    //    }

    //    // Read data from Excel file into a DataTable
    //    private DataTable ReadExcelFile(string fileName)
    //    {
    //        // Implementation of reading data from Excel file into a DataTable (not using EPPlus)
    //        // You can use other libraries or methods to read Excel files into a DataTable
    //        throw new NotImplementedException();
    //    }

    //    // Export DataTable to Excel file
    //    private void ExportToExcel(DataTable dataTable, string outputFileName)
    //    {
    //        // Implementation of exporting DataTable to Excel file (not using EPPlus)
    //        // You can use other libraries or methods to export DataTable to Excel
    //        throw new NotImplementedException();
    //    }
    //}
}