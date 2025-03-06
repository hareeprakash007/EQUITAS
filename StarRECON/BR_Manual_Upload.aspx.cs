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

namespace StarRECON
{
    public partial class BR_Manual_Upload : System.Web.UI.Page
    {
        string text;
        BL_BR_Manual_Upload objBRManualUpload = new BL_BR_Manual_Upload();
        public string ScreenName = "BR Manual Upload";
      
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
                    objBRManualUpload.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "BR Manual Upload Page");
                    objBRManualUpload.Write("BR MANUAL UPLOAD Page ");
                    objBRManualUpload.createDirectory(new string[] { "ExcelUpload" }, "Files");
                    objBRManualUpload.createDirectory(new string[] { "Convert" }, @"Files\ExcelUpload");
                    objBRManualUpload.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\ExcelUpload\Convert\" );
                    objBRManualUpload.createDirectory(new string[] { Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") }, @"Files\ExcelUpload\Convert\"+ HttpContext.Current.Session["UserName"].ToString() + "");
                    objBRManualUpload.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\ExcelUpload\");
                    objBRManualUpload.createDirectory(new string[] { Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") }, @"Files\ExcelUpload\" + HttpContext.Current.Session["UserName"].ToString() + "");

                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objBRManualUpload.Write("BRMANUALUPLOAD:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        protected void btnProcess_Click(object sender, EventArgs e)
        {
            try
            {
                objBRManualUpload.Write("btnProcess_Click event is clicked, Manual Upload Process Started");

                int filecount = Request.Files.Count;
                if (filecount > 1)
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert Message", "alert('Please select only one file');", true);

                }
                else
                {
                    string splitFilename = Request.Files[0].FileName;


                    if (Session["Mode"].ToString() == "C")
                    {
                        if (splitFilename.Contains("Sample"))
                        {
                            DataTable dt = objBRManualUpload.CHKRECPROCESS("MANUALUPLOAD");
                            if (dt.Rows.Count == 0)
                            {
                                btnProcess.Visible = true;
                                btnupload();
                            }
                            else
                            {
                                btnProcess.Visible = false;
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert Message", "alert('Upload Process still Running');", true);
                            }
                        }
                        else if (splitFilename.Contains("Contra"))
                        {
                            DataTable dt = objBRManualUpload.CHKRECPROCESS("CONTRAUPLOAD");
                            if (dt.Rows.Count == 0)
                            {
                                btnProcess.Visible = true;
                                btnupload();
                            }
                            else
                            {
                                btnProcess.Visible = false;
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert Message", "alert('Upload Process still Running');", true);
                            }
                        }


                    }
                    if (Session["Mode"].ToString() == "M")
                    {
                        if (splitFilename.Contains("Sample"))
                        {
                            DataTable dt = objBRManualUpload.CHKRECPROCESS("MANUALUPLOAD");
                            if (dt.Rows.Count == 0)
                            {
                                btnProcess.Visible = true;
                                btnupload();
                            }
                            else
                            {
                                btnProcess.Visible = false;
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert Message", "alert('Upload Process still Running');", true);
                            }
                        }
                        else if (splitFilename.Contains("Contra"))
                        {
                            DataTable dt = objBRManualUpload.CHKRECPROCESS("CONTRAUPLOAD");
                            if (dt.Rows.Count == 0)
                            {
                                btnProcess.Visible = true;
                                btnupload();
                            }
                            else
                            {
                                btnProcess.Visible = false;
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert Message", "alert('Upload Process still Running');", true);
                            }
                        }
                    }
                    if (Session["Mode"].ToString() == "D")
                    {
                        if (splitFilename.Contains("Sample"))
                        {
                            DataTable dt = objBRManualUpload.CHKRECPROCESS("MANUALUPLOAD");
                            if (dt.Rows.Count == 0)
                            {
                                btnProcess.Visible = true;
                                btnupload();
                            }
                            else
                            {
                                btnProcess.Visible = false;
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert Message", "alert('Upload Process still Running');", true);
                            }
                        }
                        else if (splitFilename.Contains("Contra"))
                        {
                            DataTable dt = objBRManualUpload.CHKRECPROCESS("CONTRAUPLOAD");
                            if (dt.Rows.Count == 0)
                            {
                                btnProcess.Visible = true;
                                btnupload();
                            }
                            else
                            {
                                btnProcess.Visible = false;
                                ScriptManager.RegisterStartupScript(this, this.GetType(), "Alert Message", "alert('Upload Process still Running');", true);
                            }
                        }
                    }
                    objBRManualUpload.Write("Manual Upload Process Ended");

                }
            }
            catch (Exception ex)
            {
                objBRManualUpload.Write("Exception in BR Upload Button Click event. : " + ex.Message.ToString());
            }
        }

        public void btnupload()
        {
            //string fileName = Path.GetFileName(fileUpload1.PostedFile.FileName);
            //string folder = Server.MapPath(@"Files\ExcelUpload\");
            //Directory.CreateDirectory(folder);
            //fileUpload1.PostedFile.SaveAs(Path.Combine(folder, fileName));
            //  if (ddlexceltype.SelectedValue == "1")
            //{

            objBRManualUpload.Write("btnUpload_Click event is clicked");
            HttpFileCollection uploadedFiles = Request.Files;
            List<string> RejFiles = new List<string>();
            List<string> UploadFiles = new List<string>();
            List<string> checkempty = new List<string>();
            List<string> checkdata = new List<string>();
            List<string> checkseqNo = new List<string>();
            bool messageShown = false;
            objBRManualUpload.datatableDelet();
            objBRManualUpload.datatableDeletContra();
            try
            {
                for (int i = 0; i < uploadedFiles.Count; i++)
                {
                    HttpPostedFile userPostedFile = uploadedFiles[i];

                    if (userPostedFile.ContentLength > 0)
                    {
                        string filename = Path.GetFileName(userPostedFile.FileName);
                        //  objBRManualUpload.Write("Uploaded File name", filename);
                        string UploadFilePath1 = Server.MapPath(@"Files\ExcelUpload\") + HttpContext.Current.Session["UserName"].ToString() + "\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") +"\\";
                        string fullpath = UploadFilePath1 + userPostedFile.FileName;
                        System.Data.DataTable dtt = new System.Data.DataTable();
                        if (File.Exists(fullpath))
                        {
                            File.Delete(fullpath);
                        }
                        userPostedFile.SaveAs(Path.Combine(UploadFilePath1, filename));
                        string UploadFilePath = Server.MapPath(@"Files\ExcelUpload\") + HttpContext.Current.Session["UserName"].ToString() + "\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") + "\\";
                        string SaveFilePath = Server.MapPath(@"Files\ExcelUpload\Convert\") + HttpContext.Current.Session["UserName"].ToString() + "\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") + "\\";
                        string splitFilename = userPostedFile.FileName.Remove(userPostedFile.FileName.LastIndexOf("."));
                        if (splitFilename.Contains("Contra"))
                        {
                            //  objBRManualUpload.Write("Uploaded Contra File:", userPostedFile.FileName);
                            excelreader_contratxn(UploadFilePath + userPostedFile.FileName, SaveFilePath + userPostedFile.FileName);
                            DataTable ExceldataContra = ConvertCSVtoDataTablecontra(SaveFilePath + userPostedFile.FileName, splitFilename);
                            if (ExceldataContra.Rows.Count > 0 && ExceldataContra.Rows.Count <= 501)
                            {
                                objBRManualUpload.datatableInsertcontra(ExceldataContra, userPostedFile.FileName);
                                UploadFiles.Add(userPostedFile.FileName);
                                DataTable dt11 = new DataTable();
                                dt11 = objBRManualUpload.GETSEQ_NO_TBL_CONTRA();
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
                        else if (splitFilename.Contains("Sample"))
                        {
                            //   objBRManualUpload.Write("Uploaded Sample File:", userPostedFile.FileName);

                            ExcelReader_NEFTInward(UploadFilePath + userPostedFile.FileName, SaveFilePath + userPostedFile.FileName);
                            DataTable Exceldata = ConvertCSVtoDataTable(SaveFilePath + userPostedFile.FileName, splitFilename);
                            if (Exceldata.Rows.Count > 0 && Exceldata.Rows.Count <= 201)
                            {
                                objBRManualUpload.datatableInsert(Exceldata, userPostedFile.FileName);
                                UploadFiles.Add(userPostedFile.FileName);
                                DataTable dt11 = new DataTable();
                                dt11 = objBRManualUpload.GETSEQ_NO_TBL();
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
                //     objBRManualUpload.Write("Uploaded Sample File Rejected:", userPostedFile.FileName);
            }

            catch (Exception ex)
            {
             
                    objBRManualUpload.Write("BRMANUALUPLOAD:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                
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
        public DataTable ConvertCSVtoDataTablecontra(string strFilePath, string splitFilename)
        {

            DataTable dt = new DataTable();
            try
            {
                bool areEqual = false;
                using (StreamReader sr = new StreamReader(strFilePath))
                {
                    string[] headers = sr.ReadLine().Split('^');

                    string[] header1 = { "STATEMENT_UNIQUE_ID", "GL_UNIQUE_ID", "BANK_SEQ_NO", "CREDIT_AMOUNT", "DEBIT_AMOUNT", "REMARKS" };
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
                
                    objBRManualUpload.Write("BRMANUALUPLOAD:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                
            }
            return dt;

        }
        public DataTable ConvertCSVtoDataTable(string strFilePath, string splitFilename)
        {

            DataTable dt = new DataTable();
            try
            {
                bool areEqual = false;
                using (StreamReader sr = new StreamReader(strFilePath))
                {
                    string[] headers = sr.ReadLine().Split('^');

                    string[] header1 = { "ENCOLLECT_UNIQUE_ID", "STATEMENT_UNIQUE_ID", "GL_UNIQUE_ID", "BANK_SEQ_NO", "AMOUNT", "REMARKS" };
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
               
                    objBRManualUpload.Write("BRMANUALUPLOAD:- Exception: " + ex.Message, Session["LogFileName"].ToString());
               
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
        private bool excelreader_contratxn(string srcFilePath, string destFilePath)
        {
            try
            {
                if (File.Exists(destFilePath))
                {
                    File.Delete(destFilePath);
                }

                string[] inforow = new string[]{
                       "STATEMENT_UNIQUE_ID",
                "GL_UNIQUE_ID",
                "BANK_SEQ_NO",
                "CREDIT_AMOUNT",
                "DEBIT_AMOUNT",
                "REMARKS"
                };




                using (XLWorkbook workbook = new XLWorkbook(srcFilePath))
                {
                    //Read the first Sheet from Excel file.

                    IXLWorksheet workSheet = workbook.Worksheet(1);

                    foreach (IXLRow row in workSheet.Rows())
                    {

                        foreach (IXLCell cell in row.Cells(1, 6))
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
                    objBRManualUpload.Write("BRMANUALUPLOAD:- Exception: " + ex.Message, Session["LogFileName"].ToString());
               
                return false;

            }
            return true;


        }
        private bool ExcelReader_NEFTInward(string srcFilePath, string destFilePath)
        {
            try
            {
                if (File.Exists(destFilePath))
                {
                    File.Delete(destFilePath);
                }


                string[] infoRow = new string[]{
                "ENCOLLECT_UNIQUE_ID",
                "STATEMENT_UNIQUE_ID",
                "GL_UNIQUE_ID",
                "BANK_SEQ_NO",
                "AMOUNT",
                "REMARKS"
                };

                string[] eofInfo = new string[] { "Transaction Form:" };

                //Open the Excel file using ClosedXML.
                using (XLWorkbook workBook = new XLWorkbook(srcFilePath))
                {
                    //Read the first Sheet from Excel file.

                    IXLWorksheet workSheet = workBook.Worksheet(1);

                    foreach (IXLRow row in workSheet.Rows())
                    {

                        foreach (IXLCell cell in row.Cells(1, 6))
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
                    objBRManualUpload.Write("BRMANUALUPLOAD:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                
                return false;

            }
            return true;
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

        protected void btnDownloadExcl_Click(object sender, EventArgs e)
        {

            if (ddlexceltype.SelectedValue == "1")
            {
                string reportname = "Sample";
                ExportExcel(reportname);
            }
            else if (ddlexceltype.SelectedValue == "2")
            {
                string reportname = "Contra";
                ExportExcelcontra(reportname);
            }
        }


        private void ExportExcel(string ReportName)
        {
            try
            {
                DataTable dt1 = dtnew();

                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt1, ReportName);
                    string ReportFileName = ReportName + ".xlsx";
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
            catch (Exception ex)
            {
                objBRManualUpload.Write("Exception in BR Manual Pending excel Download : " + ex.Message.ToString());
            }
            finally
            {
                Response.End();
            }

        }
        public DataTable dtnew()
        {
            DataTable dt2 = new DataTable();
            dt2.Columns.Add("ENCOLLECT_UNIQUE_ID", typeof(int));
            dt2.Columns.Add("STATEMENT_UNIQUE_ID", typeof(int));
            dt2.Columns.Add("GL_UNIQUE_ID", typeof(int));
            dt2.Columns.Add("BANK_SEQ_NO", typeof(int));
            dt2.Columns.Add("AMOUNT", typeof(int));
            dt2.Columns.Add("REMARKS", typeof(string));
            return dt2;
        }
        private void ExportExcelcontra(string ReportName)
        {
            try
            {
                DataTable dt1 = dtnewcontra();

                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt1, ReportName);
                    string ReportFileName = ReportName + ".xlsx";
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
            catch (Exception ex)
            {
                objBRManualUpload.Write("Exception in BR Manual Pending excel Download : " + ex.Message.ToString());
            }
            finally
            {
                Response.End();
            }

        }
        public DataTable dtnewcontra()
        {
            DataTable dt2 = new DataTable();
            dt2.Columns.Add("STATEMENT_UNIQUE_ID", typeof(int));
            dt2.Columns.Add("GL_UNIQUE_ID", typeof(int));
            dt2.Columns.Add("BANK_SEQ_NO", typeof(int));
            dt2.Columns.Add("CREDIT_AMOUNT", typeof(int));
            dt2.Columns.Add("DEBIT_AMOUNT", typeof(int));
            dt2.Columns.Add("REMARKS", typeof(string));
            return dt2;
        }

    }
}