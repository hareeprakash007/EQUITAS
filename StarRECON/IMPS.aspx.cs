using System;
using System.Text.RegularExpressions;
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


namespace StarRecon
{
    public partial class IMPS : System.Web.UI.Page
    {
        BL_Task_Extract_Upload objTask = new BL_Task_Extract_Upload();
        private static string SettlementFilesPath;
        string ApproveRejectStatus = string.Empty;
        string Msg = string.Empty;
        public string ScreenName = "Daily Settlement Statement Upload Page";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            if (!IsPostBack)
            {
                objTask.createDirectory(new string[] { "SettlementFileUpload"}, "Files");
                objTask.createDirectory(new string[] { "Files", }, @"Files\SettlementFileUpload");
                objTask.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\SettlementFileUpload\Files\");

                SettlementFilesPath = Server.MapPath(@"Files\SettlementFileUpload\Files\") + "\\" + HttpContext.Current.Session["UserName"].ToString() + "\\";


                objTask.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Page Load Extraction & Upload Page");

                objTask.Write("Page Load Extraction & Upload Page");
               
        }
        }


        protected void btnBrowseClick_Click(object sender, EventArgs e)
        {
            objTask.Write("btnBrowseClick_Click for Getting files");
            objTask.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), ScreenName, "Browse for Getting files");
            if (BrowseFile.HasFile)
            {
                HttpFileCollection hfcFiles = Request.Files;
                if (hfcFiles.Count > 0)
                {
                    string[,] Files = new string[2, hfcFiles.Count];
                    DataTable dt = objTask.GetAllValidExtension();
                    for (int i = 0; i < hfcFiles.Count; i++)
                    {
                        string[] validFilesExtension = new string[]{
                            "XLS",
                            "XLSX"
                        };
                        HttpPostedFile hpfPostedFile = hfcFiles[i];

                        bool IsValidFile = validFilesExtension.Contains(Path.GetExtension(hpfPostedFile.FileName.Trim().ToUpper()).Replace(".", ""));


                        if (IsValidFile)
                        {
                            if (!File.Exists(SettlementFilesPath + hpfPostedFile.FileName.Trim()))
                            {
                                objTask.Write("Files Name & Path : " + SettlementFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                hpfPostedFile.SaveAs(SettlementFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                Files[1, i] = "File Saved Successfully";
                                string[] dateAndCycle=GetDateAndCycleAndType(hpfPostedFile.FileName.Trim().ToUpper());
                                if (dateAndCycle[0] != "" && dateAndCycle[1] != "" && dateAndCycle[2] != "")
                                {
                                    bool readerResult=ExcelReader(SettlementFilesPath + hpfPostedFile.FileName.Trim().ToUpper(), dateAndCycle);
                                    if (readerResult)
                                    {
                                        ShowMsg("Processed successfully!");
                                    }
                                    else
                                    {
                                        ShowMsg("Process failed!",false);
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
                                Files[1, i] = "File already exists in the path";
                            }
                        }
                        else
                        {
                            Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                            Files[1, i] = "Invalid Extension";
                        }
                    }
                    if (Files.Length > 0)
                    {
                        string AlertMsg = string.Empty;
                        AlertMsg = "The Selected files are.\\n";
                        AlertMsg = AlertMsg + "*********\\n";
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
           
        }

        private bool ExcelReader(String srcFilePath, string[] dateAndCycle)
        {
            if (!System.IO.File.Exists(srcFilePath))
            {
                return false;
            }

            string singleLine = "";
            bool Isfirstcell = false;

            string traceStartIdentifier = "Description";
            string traceEndIdentifier = "Final Settlement Amount";

            string deviceType = "";

            switch (dateAndCycle[2])
            {
                case "IMPSNTSLEQT":
                    deviceType = "IMPS";
                    break;
            }

            string lineIs = "Unnecessary";

            try
            {
                using (XLWorkbook workBook = new XLWorkbook(srcFilePath))
                {
                    IXLWorksheet workSheet = workBook.Worksheet(1);
                    int innerLoop = 0;
                    foreach (IXLRow row in workSheet.Rows())
                    {
                        innerLoop = 0;
                        Isfirstcell = true;
                        foreach (IXLCell cell in row.Cells())
                        {
                            innerLoop++;
                            if (Isfirstcell && cell.Value.ToString().Trim() == "")
                            {
                                break;
                            }
                            else
                            {
                                if (Isfirstcell)
                                {
                                    Isfirstcell = false;
                                }
                                if (cell.Value.ToString().Trim() == traceStartIdentifier)
                                {
                                    lineIs = "Header";
                                }
                                if (cell.Value.ToString().Trim() == traceEndIdentifier)
                                {
                                    lineIs = "EOT"; // End Of Trace
                                    break;
                                }
                                if (lineIs == "Data" && innerLoop<5)
                                {
                                    singleLine += "^" + cell.Value.ToString().Trim();
                                }
                            }
                        }
                        if (lineIs == "EOT")
                        {
                            break;
                        }
                        if (lineIs == "Header")
                            lineIs = "Data";
                        if (singleLine != "")
                        {
                            singleLine = singleLine.Remove(0, 1);
                            //PrintForTest(singleLine);
                            string[] tempLine=singleLine.Split('^');
                            objTask.SaveDailySettlement(dateAndCycle[0], dateAndCycle[1], tempLine[0], tempLine[1], tempLine[2], tempLine[3], deviceType);
                            singleLine = "";
                        }
                    }
                }
            }
            catch(Exception ex){
                return false; 
            }
            return true; 
        }

        private string[] GetDateAndCycleAndType(String filename)
        {
            var regex = new Regex(@"^([A-Z]+)([0-9]{2})([0-9]{2})([0-9]{2})_([0-9]+)([A-Z]+\.[A-Za-z]+)$");
            var result = regex.Match(filename);
            var temp_date = "";
            var cycle = "";
            var type = "";
            if (result.Success)
            {
                temp_date=result.Groups[2].Value+"-"+result.Groups[3].Value+"-"+result.Groups[4].Value;
                cycle = result.Groups[5].Value;
                type = result.Groups[1].Value;
            }


            string[] obj = new string[] {
                temp_date,
                cycle,
                type
            };
            return obj;
        }

        private void ShowMsg(string Msg,bool isSuccess=true)
        {
            if (Msg != "")
            {
                //ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
                lblExtractUploadVal.Text = Msg;
                if (isSuccess) { 
                    lblExtractUploadVal.ForeColor = System.Drawing.Color.Green; 
                }
                else
                {
                    lblExtractUploadVal.ForeColor = System.Drawing.Color.Red;
                }
            }
        }


        private void PrintForTest(string Line)
        {
            if (Line != "")
            {
                Label2.Text += "<br/>" + Line;
            }
        }

    }
}