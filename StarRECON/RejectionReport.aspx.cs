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
using System.Drawing;

/* Rejection Records Report Generation:- Created By Rajesh */
/* The Rejected Files Are Downloaded From The Server To Local Machine */

namespace StarRECON
{
    public partial class RejectionReport : System.Web.UI.Page
    {
        BL_Task_Reject_Records objTask = new BL_Task_Reject_Records();
        string Msg = string.Empty;
        private static string ExtractRejFilesPath;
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

                ExtractRejFilesPath = HttpContext.Current.Server.MapPath(@"Files\Extraction\RejectedFiles\") + HttpContext.Current.Session["UserName"].ToString() + "\\";;
                // ExtractRejFilesPath = "~/Files/Extraction/RejectedFiles/";
                clearAll();
            }

        }
        /* The Grid Row command identifies the row which is selected :- Rajesh  */
        protected void gvFiles_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            objTask.Write("gvFiles_RowCommand start to download Rejected files");
            objTask.Write("gvFiles_RowCommand e.CommandName : " + e.CommandName);
            switch (e.CommandName)
            {
                case "DownloadRejectFile":
                    {
                        Stream download = null;
                        try
                        {
                            /* File Name and Date is Selected from the Table :- Rajesh */
                            DataTable dt = objTask.Gefileinfo(e.CommandArgument.ToString());
                            /* Checks for the file existance in the path. Furthur if the existance is confirmed, File Download is processed from the path :- Rajesh */
                            objTask.Write("gvFiles_RowCommand Rejected File path : " + ExtractRejFilesPath + dt.Rows[0][1] + "\\" + dt.Rows[0][0].ToString());
                            if (File.Exists(ExtractRejFilesPath + dt.Rows[0][1] + "\\" + dt.Rows[0][0].ToString()))
                            {
                              
                                string fileName = dt.Rows[0][0].ToString();
                                objTask.Write("gvFiles_RowCommand Rejected File Name : " + fileName);
                                string fileExtension = ".txt";

                                Response.Clear();
                                Response.BufferOutput = true;

                                // Set Response.ContentType
                                Response.ContentType = GetContentType(fileExtension);

                                // Append header
                                Response.AppendHeader("Content-Disposition", "attachment; filename=" + fileName);

                                // Write the file to the Response
                                const int bufferLength = 10000;
                                byte[] buffer = new Byte[bufferLength];
                                int length = 0;

                                FileStream fileStream = new FileStream(ExtractRejFilesPath + dt.Rows[0][1] + "//" + dt.Rows[0][0].ToString(), FileMode.Open, FileAccess.Read);

                                download = fileStream;

                                do
                                {
                                    if (Response.IsClientConnected)
                                    {
                                        length = download.Read(buffer, 0, bufferLength);
                                        Response.OutputStream.Write(buffer, 0, length);
                                        buffer = new Byte[bufferLength];
                                    }
                                    else
                                    {
                                        length = -1;
                                    }
                                }
                                while (length > 0);

                                Response.Flush();
                                Response.End();
                            }
                            else
                            {

                                download = null;

                            }
                        }
                        finally
                        {
                            if (download != null)
                            {


                                download.Close();

                            }
                            else
                            {
                                objTask.Write("The Requested File Doesn't Exist...!");
                                lblMsg.Visible = true;
                                lblMsg.Text = "The Requested File Doesn't Exist...!";
                                lblMsg.ForeColor = Color.Red;
                            }
                        }
                    }
                    break;
            }
        }
        /* File Content Type is Fetched :- Rajesh  */
        private string GetContentType(string fileExtension)
        {
            if (string.IsNullOrEmpty(fileExtension))
                return string.Empty;

            string contentType = string.Empty;
            switch (fileExtension)
            {
                case ".htm":
                case ".html":
                    contentType = "text/HTML";
                    break;

                case ".txt":
                    contentType = "text/plain";
                    break;

                case ".doc":
                case ".rtf":
                case ".docx":
                    contentType = "Application/msword";
                    break;

                case ".xls":
                case ".xlsx":
                    contentType = "Application/x-msexcel";
                    break;

                case ".jpg":
                case ".jpeg":
                    contentType = "image/jpeg";
                    break;

                case ".gif":
                    contentType = "image/GIF";
                    break;

                case ".pdf":
                    contentType = "application/pdf";
                    break;
            }

            return contentType;
        }

        /* Filter in accordance to Settlement Date :- Rajesh */
        protected void btnRejectFiles_Click(object sender, EventArgs e)
        {
            try
            {
                if ((txtStartSettlementDate.Text != string.Empty) && (txtEndSettlementDate.Text != string.Empty))
                {
                    objTask.GridPopulation(gvFiles, txtStartSettlementDate.Text, txtEndSettlementDate.Text);
                    ShowMsg("Please Select The Rejected File-Count Link To Download The File ...!");
                }
                else
                {
                    lblMsg.Visible = true;
                    lblMsg.Text = "Please Select The Settlement Date For Filtering...!";
                    lblMsg.ForeColor = Color.Red;
                }
            }
            catch (Exception Ex)
            {
                objTask.Write("Exception : " + Ex.Message.Replace("'", "").Replace(@"\", ""));
            }
        }

        /* Filter in accordance to File Date :- Rajesh */
        protected void btnRejectFilesFD_Click(object sender, EventArgs e)
        {
            try
            {

                if ((txtFileDtFrom.Text != string.Empty) && (txtFileDtTo.Text != string.Empty))
                {

                    objTask.GridPopulationFD(gvFiles, txtFileDtFrom.Text, txtFileDtTo.Text);
                    ShowMsg("Please Select The Rejected File-Count Link To Download The File ...!");
                }
                else
                {
                    lblMsg.Visible = true;
                    lblMsg.Text = "Please Select The File Date For Filtering...!";
                    lblMsg.ForeColor = Color.Red;

                }
            }
            catch (Exception Ex)
            {
                objTask.Write("Exception : " + Ex.Message.Replace("'", "").Replace(@"\", ""));
            }
        }

        private void clearAll()
        {
            txtStartSettlementDate.Text = String.Empty;
            txtEndSettlementDate.Text = String.Empty;
            txtFileDtFrom.Text = String.Empty;
            txtFileDtTo.Text = String.Empty;
            lblMsg.Text = String.Empty;


        }

        private void ShowMsg(string Msg)
        {
            lblMsg.Visible = true;
            if (Msg.Contains("^")) { lblMsg.ForeColor = System.Drawing.Color.Red; }
            else { lblMsg.ForeColor = System.Drawing.Color.Green; }
            if (Session["Mode"].ToString() == "M")
            {
                lblMsg.Text = Msg.ToString().Replace("^", "");
            }
            else if (Session["Mode"].ToString() == "C")
            {
                lblMsg.Text = Msg.ToString().Replace("^", "");
            }
            else
            { lblMsg.Text = Msg.ToString().Replace("^", ""); }
        }
    }
}