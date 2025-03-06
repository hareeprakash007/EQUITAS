using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Spire.Xls;
using Spire.Pdf;
using Excel;
using ClosedXML.Excel;
using System.Text.RegularExpressions;
using System.Web.UI.HtmlControls;
using System.Data.OracleClient;
using Recon_Configuration;
using System.Data;
using System.Text;
using System.IO;
using Recon_Common;
using ReconDAL;
using System.Threading.Tasks;
using StarRecon;
using System.Data.OleDb;
using Recon_TaskOperations;

namespace StarRECON
{
    public partial class Liability_Manual_Upload : System.Web.UI.Page
    {
        string text;
        BL_Liability_ManualUpload ObjLiabilityManualUpload = new BL_Liability_ManualUpload();
        private string ScreenName = "LiabilityManualUpload";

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
                    ObjLiabilityManualUpload.RollbackBindEntity(ddlEntityName, Session["FinId"].ToString(), Session["UserId"].ToString(), ScreenName);
                    ObjLiabilityManualUpload.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "LIABILITY Manual Upload Page");
                    ObjLiabilityManualUpload.Write("LIABILITY MANUAL UPLOAD Page ");
                    ObjLiabilityManualUpload.createDirectory(new string[] { "LiabilityExcelUpload" }, "Files");
                    ObjLiabilityManualUpload.createDirectory(new string[] { "Convert" }, @"Files\LiabilityExcelUpload");
                    ObjLiabilityManualUpload.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\LiabilityExcelUpload\Convert\");
                    ObjLiabilityManualUpload.createDirectory(new string[] { Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") }, @"Files\LiabilityExcelUpload\Convert\" + HttpContext.Current.Session["UserName"].ToString() + "");
                    ObjLiabilityManualUpload.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\LiabilityExcelUpload\");
                    ObjLiabilityManualUpload.createDirectory(new string[] { Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") }, @"Files\LiabilityExcelUpload\" + HttpContext.Current.Session["UserName"].ToString() + "");
                    ddlexceltype.Items.Insert(0, new ListItem("--Select Excel Type--", "0"));
                    ddlexceltype.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjLiabilityManualUpload.Write("BRMANUALUPLOAD:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
           
        }
        protected void ddl_Entity(object sender, EventArgs e)
        {
            ddlexceltype.Items.Clear(); 
            if (ddlEntityName.SelectedItem.Text == "N_RTGS")
            {
                ddlexceltype.Enabled = true;
                ddlexceltype.Items.Add(new ListItem("Select Excel Type", "0"));
                ddlexceltype.Items.Add(new ListItem("Manual", "1"));
                ddlexceltype.Items.Add(new ListItem("Contra", "2"));
            }
            else if (ddlEntityName.SelectedItem.Text == "N_NEFT")
            {
                ddlexceltype.Enabled = true;
                ddlexceltype.Items.Add(new ListItem("Select Excel Type", "0"));
                ddlexceltype.Items.Add(new ListItem("Contra", "2"));
                ddlexceltype.Items.Add(new ListItem("Manual", "1"));
                ddlexceltype.Items.Add(new ListItem("SFMSVSGL", "3"));

            }
            else
            {
                ddlexceltype.Items.Add(new ListItem("Select Excel Type", "0"));
                ddlexceltype.Enabled = false;
            }
        }
        protected void btnDownloadExcl_Click(object sender, EventArgs e)
        {
        
             try
            {
                ObjLiabilityManualUpload.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Download button clicked");

                ExportExcel( ddlEntityName.SelectedItem.Text,ddlexceltype.SelectedItem.Text);
            }
             catch (Exception ex)
             {
                 ObjLiabilityManualUpload.Write("Exception in Download Button click : " + ex.Message.ToString());
             }
           
        }
     
        private void ExportExcel(string ReportName,string Exceltype)
        {
            try
            {
                ObjLiabilityManualUpload.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Export excel Function called..");

                DataTable dt1 = ObjLiabilityManualUpload.getExcelColumnname(ReportName, Exceltype);
                if (dt1.Rows.Count > 0)
                {

                    DataTable dt2 = Transpose(dt1);
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        wb.Worksheets.Add(dt2, ReportName);
                        string ReportFileName = ReportName + "-" + Exceltype + ".xlsx";
                        Response.Clear();
                        Response.Buffer = true;
                        Response.Charset = "";
                        Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        Response.AddHeader("content-disposition", "attachment;filename=" + ReportFileName);
                        using (MemoryStream MyMemoryStream = new MemoryStream())
                        {
                            wb.SaveAs(MyMemoryStream);
                            MyMemoryStream.WriteTo(Response.OutputStream);
                            Response.Flush();
                            Response.End();
                        }
                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + "The recon type is not configured. Please configure.." + "');", true);
                    return;
                }
            }
            catch (Exception ex)
            {
                ObjLiabilityManualUpload.Write("Exception in Export Excel function : " + ex.Message.ToString());
            }
            finally
            {
               // Response.End();
            }

        }
        public static DataTable Transpose(DataTable dt)
        {
            DataTable dtNew = new DataTable();
           
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dtNew.Columns.Add(i.ToString());
                }
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    dtNew.Columns[i].ColumnName = dt.Rows[i].ItemArray[0].ToString();
                }
          
            return dtNew;

        }
        protected void btnProcess_Click(object sender, EventArgs e)
            {
            try
            {
                ObjLiabilityManualUpload.Write("btnProcess_Click event is clicked,Liability Manual Upload Process Started");

                int filecount = Request.Files.Count;
                if (filecount > 1)
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert Message", "alert('Please select only one file');", true);

                }
                else
                {                   
                    string splitFilename = Request.Files[0].FileName;
                    string[] splittedfilename = splitFilename.Split('-');
                    string[] trnType = splittedfilename[1].Split('.');
                    if (splitFilename.Contains("Manual") || splitFilename.Contains("Contra") || splitFilename.Contains("SFMSVSGL"))
                    {
                        DataTable dt = ObjLiabilityManualUpload.CHKRECPROCESS(splittedfilename[0].ToString(), trnType[0].ToString(), Session["FinId"].ToString());
                        if (dt.Rows.Count == 0)
                        {
                            btnProcess.Visible = true;
                            btnupload(ddlexceltype.SelectedItem.Text, ddlEntityName.SelectedItem.Text);
                        }
                        else
                        {
                            btnProcess.Visible = false;
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert Message", "alert('Upload Process still Running');", true);
                        }
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert Message", "alert('Please Upload Correct file');", true);

                    }
                }
            }
            catch (Exception ex)
            {
                ObjLiabilityManualUpload.Write("Exception in Liability Manual Upload Button Click event. : " + ex.Message.ToString());
            }
        }
        public void btnupload(string ExcelType,string EntityName)
        {
            ObjLiabilityManualUpload.Write("btnUpload_Click event is clicked");
            HttpFileCollection uploadedFiles = Request.Files;
            List<string> RejFiles = new List<string>();
            List<string> UploadFiles = new List<string>();
            List<string> checkempty = new List<string>();
            List<string> checkdata = new List<string>();
            List<string> checkseqNo = new List<string>();
            bool messageShown = false;
            //
          
            try
            {
               
                for (int i = 0; i < uploadedFiles.Count; i++)
                {
                    HttpPostedFile userPostedFile = uploadedFiles[i];

                    if (userPostedFile.ContentLength > 0)
                    {
                        string filename = Path.GetFileName(userPostedFile.FileName);

                        string UploadFilePath1 = Server.MapPath(@"Files\LiabilityExcelUpload\") + HttpContext.Current.Session["UserName"].ToString() + "\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") + "\\";
                        string fullpath = UploadFilePath1 + userPostedFile.FileName;
                        System.Data.DataTable dtt = new System.Data.DataTable();
                        if (File.Exists(fullpath))
                        {
                            File.Delete(fullpath);
                        }
                        userPostedFile.SaveAs(Path.Combine(UploadFilePath1, filename));
                        string UploadFilePath = Server.MapPath(@"Files\LiabilityExcelUpload\") + HttpContext.Current.Session["UserName"].ToString() + "\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") + "\\";
                        string SaveFilePath = Server.MapPath(@"Files\LiabilityExcelUpload\Convert\") + HttpContext.Current.Session["UserName"].ToString() + "\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") + "\\";
                        string splitFilename = userPostedFile.FileName.Remove(userPostedFile.FileName.LastIndexOf("."));
                        if (splitFilename.Contains("Contra"))
                        {
                            ObjLiabilityManualUpload.datatableDeletContra(filename);
                            excelreader_contratxn(UploadFilePath + userPostedFile.FileName, SaveFilePath + userPostedFile.FileName);
                            DataTable ExceldataContra = ConvertCSVtoDataTablecontra(SaveFilePath + userPostedFile.FileName, splitFilename);
                            if (ExceldataContra.Rows.Count > 0 && ExceldataContra.Rows.Count <= 201)
                            {

                                ObjLiabilityManualUpload.datatableInsertcontra(ExceldataContra, userPostedFile.FileName);
                                UploadFiles.Add(userPostedFile.FileName);
                                DataTable dt11 = new DataTable();
                                dt11 = ObjLiabilityManualUpload.GETSEQ_NO_TBL_CONTRA();
                                if (dt11.Rows.Count > 0)
                                {
                                    for (int j = 0; j < dt11.Rows.Count; j++)
                                    {

                                        string ch;
                                        ch = dt11.Rows[j]["BANK_SEQ_NO"].ToString();
                                        checkseqNo.Add(ch);

                                    }

                                }

                            }
                            else if (ExceldataContra.Rows.Count <= 0 && ExceldataContra.Columns.Count > 0)
                            {
                                checkempty.Add(userPostedFile.FileName);
                                // objBRManualUpload.Write("Uploaded Contra File Empty:", userPostedFile.FileName);

                            }

                            else if (ExceldataContra.Rows.Count > 201)
                            {
                                checkdata.Add(userPostedFile.FileName);
                                // objBRManualUpload.Write("Uploaded Contra File Empty:", userPostedFile.FileName);

                            }
                            else if (ExceldataContra.Rows.Count <= 0 && ExceldataContra.Columns.Count <= 0)
                            {
                                RejFiles.Add(userPostedFile.FileName);
                                //  objBRManualUpload.Write("Uploaded  Contra File Rejected:", userPostedFile.FileName);
                            }
                        }
                        else if (splitFilename.Contains("Manual"))
                        {
                            //   objBRManualUpload.Write("Uploaded Sample File:", userPostedFile.FileName);
                            ObjLiabilityManualUpload.datatableDeletManual(filename);
                            excelreader_manualtxn(UploadFilePath + userPostedFile.FileName, SaveFilePath + userPostedFile.FileName);
                            DataTable Exceldata = ConvertCSVtoDataTablemanual(SaveFilePath + userPostedFile.FileName, splitFilename);
                            if (Exceldata.Rows.Count > 0 && Exceldata.Rows.Count <= 201)
                            {
                                ObjLiabilityManualUpload.datatableInsertmanual(Exceldata, userPostedFile.FileName);
                                UploadFiles.Add(userPostedFile.FileName);
                                DataTable dt11 = new DataTable();
                                dt11 = ObjLiabilityManualUpload.GETSEQ_NO_TBL(filename);
                                if (dt11.Rows.Count > 0)
                                {
                                    for (int j = 0; j < dt11.Rows.Count; j++)
                                    {

                                        string ch;
                                        ch = dt11.Rows[j]["BANK_SEQ_NO"].ToString();
                                        checkseqNo.Add(ch);

                                    }

                                }

                            }
                            else if (Exceldata.Rows.Count <= 0 && Exceldata.Columns.Count > 0)
                            {
                                checkempty.Add(userPostedFile.FileName);
                                //  objBRManualUpload.Write("Uploaded Sample File Empty:", userPostedFile.FileName);
                            }

                            else if (Exceldata.Rows.Count > 201)
                            {
                                checkdata.Add(userPostedFile.FileName);
                                // objBRManualUpload.Write("Uploaded Contra File Empty:", userPostedFile.FileName);

                            }
                            else if (Exceldata.Rows.Count <= 0 && Exceldata.Columns.Count <= 0)
                            {
                                RejFiles.Add(userPostedFile.FileName);
                                //  objBRManualUpload.Write("Uploaded Sample File Rejected:", userPostedFile.FileName);

                            }
                        }
                        else if (splitFilename.Contains("SFMSVSGL"))
                        {
                            //   objBRManualUpload.Write("Uploaded Sample File:", userPostedFile.FileName);
                            ObjLiabilityManualUpload.datatableDeletManual(filename);
                            excelreader_manualtxn(UploadFilePath + userPostedFile.FileName, SaveFilePath + userPostedFile.FileName);
                            DataTable Exceldata = ConvertCSVtoDataTablemanual(SaveFilePath + userPostedFile.FileName, splitFilename);
                            if (Exceldata.Rows.Count > 0 && Exceldata.Rows.Count <= 201)
                            {
                                ObjLiabilityManualUpload.datatableInsertmanual(Exceldata, userPostedFile.FileName);
                                UploadFiles.Add(userPostedFile.FileName);
                                DataTable dt11 = new DataTable();
                                dt11 = ObjLiabilityManualUpload.GETSEQ_NO_TBL(filename);
                                if (dt11.Rows.Count > 0)
                                {
                                    for (int j = 0; j < dt11.Rows.Count; j++)
                                    {

                                        string ch;
                                        ch = dt11.Rows[j]["BANK_SEQ_NO"].ToString();
                                        checkseqNo.Add(ch);

                                    }

                                }

                            }
                            else if (Exceldata.Rows.Count <= 0 && Exceldata.Columns.Count > 0)
                            {
                                checkempty.Add(userPostedFile.FileName);
                                //  objBRManualUpload.Write("Uploaded Sample File Empty:", userPostedFile.FileName);
                            }

                            else if (Exceldata.Rows.Count > 201)
                            {
                                checkdata.Add(userPostedFile.FileName);
                                // objBRManualUpload.Write("Uploaded Contra File Empty:", userPostedFile.FileName);

                            }
                            else if (Exceldata.Rows.Count <= 0 && Exceldata.Columns.Count <= 0)
                            {
                                RejFiles.Add(userPostedFile.FileName);
                                //  objBRManualUpload.Write("Uploaded Sample File Rejected:", userPostedFile.FileName);

                            }
                        }
                    }
                }
                CheckAlert(RejFiles, UploadFiles, checkempty, checkseqNo, checkdata);
            }

             catch (Exception ex)
             {

                 ObjLiabilityManualUpload.Write("LIABILITY_MANUALUPLOAD:- Exception: " + ex.Message, Session["LogFileName"].ToString());

             }
        }
        public void CheckAlert(List<string> RejFiles, List<string> UploadFiles, List<string> checkempty, List<string> checkseqNo, List<string> checkdata)
        {
            string[] RejarrFinal = RejFiles.ToArray();
            string[] checkemptyarrFinal = checkempty.ToArray();
            string[] UploadarrFinal = UploadFiles.ToArray();
            string[] checkseqfinal = checkseqNo.ToArray();
            string[] checkdatafinal = checkdata.ToArray();

            string RejName = "";
            string UploadName = "";
            string checkemptyname = "";
            string checkseqno = "";
            string checkdatacountname = "";

            string Rejmsg = "";
            string Uploadmsg = "";
            string checkemptymsg = "";
            string checkseqmsg = "";
            string checkdatacountmsg = "";

            if (checkseqfinal.Length > 0)
            {
                checkseqno = string.Join(",", checkseqfinal);
                checkseqmsg = "Rejected Bank_Seq_No  : \\n " + checkseqno + "\\n";
            }
            else
            {
                checkseqno = "";
                checkseqmsg = "";
            }
            if (RejarrFinal.Length > 0)
            {
                RejName = string.Join(",", RejarrFinal);
                Rejmsg = "Upload Wrong File Format : \\n " + RejName + "\\n";
            }
            else
            {
                RejName = "";
                Rejmsg = "";
            }
            if (checkemptyarrFinal.Length > 0)
            {
                checkemptyname = string.Join(",", checkemptyarrFinal);
                checkemptymsg = "Excel is Empty : \\n " + checkemptyname + "\\n";
            }
            else
            {
                checkemptyname = "";
                checkemptymsg = "";
            }

            if (checkdatafinal.Length > 0)
            {
                checkdatacountname = string.Join(",", checkdatafinal);
                checkdatacountmsg = "Excel has more than 200 count : \\n " + checkdatacountname + "\\n";
            }
            else
            {
                checkdatacountname = "";
                checkdatacountmsg = "";
            }
            if (UploadarrFinal.Length > 0)
            {
                UploadName = string.Join(",", UploadarrFinal);
                Uploadmsg = "File Uploaded  Successfully :   \\n " + UploadName + "\\n";

            }
            else
            {
                UploadName = "";
                Uploadmsg = "";
            }

            if (RejarrFinal.Length > 0 || UploadarrFinal.Length > 0 || checkemptyarrFinal.Length > 0 || checkdatafinal.Length > 0)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert Message", "alert('" + Uploadmsg + Rejmsg + checkemptymsg + checkseqmsg + "');", true);

            }
        }
        private bool excelreader_manualtxn(string srcFilePath, string destFilePath)
        {
            try
            {
                if (File.Exists(destFilePath))
                {
                    File.Delete(destFilePath);
                }

                string[] inforow = new string[]{   
                     "AMOUNT",
                "BANK_SEQ_NO",               
                 "GL_UNIQUE_ID",
				 "NGRTGS_UNIQUE_ID",
                "REMARKS"
                };

                using (XLWorkbook workbook = new XLWorkbook(srcFilePath))
                {
                    //Read the first Sheet from Excel file.

                    IXLWorksheet workSheet = workbook.Worksheet(1);

                    //foreach (IXLRow row in workSheet.Rows())
                    //{

                    //    foreach (IXLCell cell in row.Cells(1, 5))
                    //    {
                    //        var tempTxt = GetCellText(cell).Trim();

                    //        if (text == "" || text == null)
                    //        {
                    //            if (tempTxt == "" || tempTxt == null)
                    //            {
                    //                tempTxt = "0";
                    //            }
                    //            text = tempTxt;
                    //        }
                    //        else
                    //        {
                    //            if (tempTxt == "" || tempTxt == null)
                    //            {
                    //                tempTxt = "0";
                    //            }
                    //            text = text + "^" + tempTxt;
                    //        }

                    //    }
                    //    text = text.Trim().Replace("\n", "");
                    //    if (text == "0^0^0^0^0^0")
                    //    {

                    //    }
                    //    else
                    //    {
                    //        WriteExtractedLine(text, destFilePath);

                    //    }
                    //    text = "";
                    //}
                    foreach (IXLRow row in workSheet.RowsUsed())
                    {
                        int Startindex = 1;
                        int Endindex = row.LastCellUsed().Address.ColumnNumber;
                        foreach (IXLCell cell in row.Cells(Startindex, Endindex))
                        {
                            var tempTxt = GetCellText(cell).Trim();

                            if (text == "" || text == null)
                            {
                                if (tempTxt == "" || tempTxt == null)
                                {
                                    tempTxt = "0";
                                }
                                text = tempTxt;
                            }
                            else
                            {
                                if (tempTxt == "" || tempTxt == null)
                                {
                                    tempTxt = "0";
                                }
                                text = text + "^" + tempTxt;
                            }

                        }
                        text = text.Trim().Replace("\n", "");
                        if (text == "0^0^0^0^0^0")
                        {

                        }
                        else
                        {
                            WriteExtractedLine(text, destFilePath);

                        }
                        text = "";
                    }
                }
            }

            catch (Exception ex)
            {
                ObjLiabilityManualUpload.Write("BRMANUALUPLOAD:- Exception: " + ex.Message, Session["LogFileName"].ToString());

                return false;

            }
            return true;


        }
        private bool excelreader_contratxn(string srcFilePath, string destFilePath)
        {
            try
            {
                if (File.Exists(destFilePath))
                {
                    File.Delete(destFilePath);
                }

                string[] inforow = new string[]{
                    
               
                "BANK_SEQ_NO",
                "CREDIT_AMOUNT",
                "DEBIT_AMOUNT",
                 "GL_UNIQUE_ID",
                "REMARKS"
                };

                using (XLWorkbook workbook = new XLWorkbook(srcFilePath))
                {
                    //Read the first Sheet from Excel file.

                    IXLWorksheet workSheet = workbook.Worksheet(1);

                    //foreach (IXLRow row in workSheet.Rows())
                    //{

                    //    foreach (IXLCell cell in row.Cells(1, 5))
                    //    {
                    //        var tempTxt = GetCellText(cell).Trim();

                    //        if (text == "" || text == null)
                    //        {
                    //            if (tempTxt == "" || tempTxt == null)
                    //            {
                    //                tempTxt = "0";
                    //            }
                    //            text = tempTxt;
                    //        }
                    //        else
                    //        {
                    //            if (tempTxt == "" || tempTxt == null)
                    //            {
                    //                tempTxt = "0";
                    //            }
                    //            text = text + "^" + tempTxt;
                    //        }

                    //    }
                    //    text = text.Trim().Replace("\n", "");
                    //    if (text == "0^0^0^0^0^0")
                    //    {

                    //    }
                    //    else
                    //    {
                    //        WriteExtractedLine(text, destFilePath);

                    //    }
                    //    text = "";
                    //}
                    foreach (IXLRow row in workSheet.RowsUsed())
                    {
                        int Startindex = 1;
                        int Endindex = row.LastCellUsed().Address.ColumnNumber;
                        foreach (IXLCell cell in row.Cells(Startindex, Endindex))
                        {
                            var tempTxt = GetCellText(cell).Trim();

                            if (text == "" || text == null)
                            {
                                if (tempTxt == "" || tempTxt == null)
                                {
                                    tempTxt = "0";
                                }
                                text = tempTxt;
                            }
                            else
                            {
                                if (tempTxt == "" || tempTxt == null)
                                {
                                    tempTxt = "0";
                                }
                                text = text + "^" + tempTxt;
                            }

                        }
                        text = text.Trim().Replace("\n", "");
                        if (text == "0^0^0^0^0^0")
                        {

                        }
                        else
                        {
                            WriteExtractedLine(text, destFilePath);

                        }
                        text = "";
                    }
                }
            }

            catch (Exception ex)
            {
                ObjLiabilityManualUpload.Write("BRMANUALUPLOAD:- Exception: " + ex.Message, Session["LogFileName"].ToString());

                return false;

            }
            return true;


        }
        //get file dynamically
        public List<string> getcolumndynamically(string splitFilename)
        {
            List<string> columnNames = new List<string>();

            try
            {
                // Step 1: Extract DEVICE_TYPE and Exceltype from the filename
                string[] parts = splitFilename.Split('-');
                string DEVICE_TYPE = parts[0];  // First part of filename
                string Exceltype = parts[1];    // Second part of filename

                // Step 2: Simple SQL query to get column names as a single string
                string query = "SELECT distinct TRIM(REGEXP_SUBSTR(EXCEL_COLUMN_NAME, '[^,]+', 1, LEVEL)) AS EXCEL_COLUMN_NAME FROM RECON_CONFIG_MANUAL_UPLOAD WHERE DEVICE_TYPE='" + DEVICE_TYPE + "' AND  EXCEL_TYPE='" + Exceltype + "' CONNECT BY LEVEL <= LENGTH(EXCEL_COLUMN_NAME) - LENGTH(REPLACE(EXCEL_COLUMN_NAME, ',', '')) + 1  ORDER BY  EXCEL_COLUMN_NAME ASC";

                // Step 3: Execute the query
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                DAL.ReturnDataTable(query, CommandType.Text, dt);


                // Step 4: Collect column names dynamically
                foreach (DataRow row in dt.Rows)
                {
                    string columnName = row["EXCEL_COLUMN_NAME"].ToString();
                    if (!string.IsNullOrEmpty(columnName)) // Ensure no empty column names are added
                    {
                        columnNames.Add(columnName);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the error
                ObjLiabilityManualUpload.Write("Error fetching columns: " + ex.Message, Session["LogFileName"].ToString());
            }

            return columnNames; // Return the list of column names
        }
        public DataTable ConvertCSVtoDataTablecontra(string strFilePath, string splitFilename)
        {
            List<string> columnNames = new List<string>();
            DataTable dt = new DataTable();
            try
            {
                bool areEqual = false;
                using (StreamReader sr = new StreamReader(strFilePath))
                {
                    string[] headers = sr.ReadLine().Split('^');
                    columnNames = getcolumndynamically(splitFilename);
                    string[] headers1 = columnNames.ToArray();
                    //string[] header1 = { "BANK_SEQ_NO", "CREDIT_AMOUNT", "DEBIT_AMOUNT","DEVICE_TYPE","GL_UNIQUE_ID","REMARKS" };
                    areEqual = headers.SequenceEqual(headers1);
                    if (!areEqual)
                    {


                    }
                    else
                    {
                        foreach (string header in headers)
                        {
                            dt.Columns.Add(header);

                        }
                        while (!sr.EndOfStream)
                        {
                            string[] rows = sr.ReadLine().Split('^');
                            DataRow dr = dt.NewRow();
                            for (int i = 0; i <= headers.Length - 1; i++)
                            {
                                dr[i] = rows[i];

                            }
                            dt.Rows.Add(dr);
                        }

                        return dt;

                    }
                }

                CheckAll(areEqual, strFilePath);
                return dt;
            }

            catch (Exception ex)
            {

                ObjLiabilityManualUpload.Write("BRMANUALUPLOAD:- Exception: " + ex.Message, Session["LogFileName"].ToString());

            }
            return dt;

        }
        public DataTable ConvertCSVtoDataTablemanual(string strFilePath, string splitFilename)
        {
            List<string> columnNames = new List<string>();
            DataTable dt = new DataTable();
            try
            {
                bool areEqual = false;
                using (StreamReader sr = new StreamReader(strFilePath))
                {
                    string[] headers = sr.ReadLine().Split('^');

                    //string[] header1 = { "AMOUNT", "BANK_SEQ_NO", "GL_UNIQUE_ID", "NGRTGS_UNIQUE_ID", "REMARKS" };
                    columnNames = getcolumndynamically(splitFilename);
                    string[] header1 = columnNames.ToArray();
                    areEqual = headers.SequenceEqual(header1);
                    if (!areEqual)
                    {


                    }
                    else
                    {
                        foreach (string header in headers)
                        {
                            dt.Columns.Add(header);

                        }
                        while (!sr.EndOfStream)
                        {
                            string[] rows = sr.ReadLine().Split('^');
                            DataRow dr = dt.NewRow();
                            for (int i = 0; i <= headers.Length - 1; i++)
                            {
                                dr[i] = rows[i];

                            }
                            dt.Rows.Add(dr);
                        }

                        return dt;

                    }
                }

                CheckAll(areEqual, strFilePath);
                return dt;
            }

            catch (Exception ex)
            {

                ObjLiabilityManualUpload.Write("BRMANUALUPLOAD:- Exception: " + ex.Message, Session["LogFileName"].ToString());

            }
            return dt;

        }
        private void CheckAll(bool areEqualCheck, string checkPath)
        {
            if (!areEqualCheck)
            {
                if (File.Exists(checkPath))
                {
                    File.Delete(checkPath);
                }
            }
            else
            {

            }

        }
        private void WriteExtractedLine(string LineText, string destfilename)
        {
            StreamWriter swExtractFile;
            if (File.Exists(destfilename))
            {
                swExtractFile = File.AppendText(destfilename);
            }
            else
            {
                swExtractFile = File.CreateText(destfilename);
            }
            swExtractFile.WriteLine(LineText);
            swExtractFile.Close();
        }
        private string GetCellText(IXLCell cell)
        {
            string val = "";

            if (cell.Style.DateFormat.Format == "General" || cell.Style.DateFormat.Format == "")
            {
                val = cell.Value.ToString().Trim();
            }
            else
            {

                val = cell.Value.ToString().Trim();

            }
            if (val == null)
            {
                val = "";
            }
            return val;
        }

    }
}