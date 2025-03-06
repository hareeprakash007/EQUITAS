using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using StarRECON.App_Class;
using Spire.Xls;
using Excel;
using ClosedXML.Excel;
using System.Data.OleDb;
using System.Data;
using System.IO;
using System.Xml;
using System.Drawing;
using System.Net.Mail;
using System.Net;
using ReconDAL;




namespace StarRECON
{
    public partial class BankMailConfiguration : System.Web.UI.Page
    {
        BankConfiguration_New bankConfig = new BankConfiguration_New();
        Recon_Reports.Reports objRpt = new Recon_Reports.Reports();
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

                bankConfig.FinIdPopulation(ddlFinancialId);
                bankConfig.BindBankName(ddlBankName);
                ddlFinancialId.SelectedValue = "0";
                ddlBankName.SelectedValue = "0";
                //bankConfig.BankMailConfigurationGrid(gvBankConfig, HttpContext.Current.Session["FinID"].ToString());
                ViewState["Save_Flag"] = "Insert";
                txtFromDate.Enabled = false;
                txtToDate.Enabled = false;
                ddlReportType.Enabled = false;
                //lockTextBoxes();

            }
        }

        protected void ddlBankName_SelectedIndexChanged(object sender, EventArgs e)
        {
            string strBank = string.Empty;
            strBank = ddlBankName.SelectedItem.Value;
            if (strBank != "1")
            {
                DataTable dt = bankConfig.BindToMailID(strBank, ddltnxtype.SelectedItem.Text);
                ddlToMailID.DataSource = dt;
                ddlToMailID.DataValueField = "BANK_CODE";
                ddlToMailID.DataTextField = "TO_MAIL_ADDRESS";
                ddlToMailID.DataBind();
                ddlToMailID.Items.Insert(0, new ListItem("--Select--", "0"));
                ddlToMailID.SelectedIndex = 0;
                ddlToMailID.Enabled = true;

                DataTable dt1 = bankConfig.BindCCMailID(strBank, ddltnxtype.SelectedItem.Text);
                ddlCCMailID.DataSource = dt1;
                ddlCCMailID.DataValueField = "BANK_CODE";
                ddlCCMailID.DataTextField = "CC_MAIL_ADDRESS";
                ddlCCMailID.DataBind();
                ddlCCMailID.Items.Insert(0, new ListItem("--Select--", "0"));
                ddlCCMailID.SelectedIndex = 0;
                ddlCCMailID.Enabled = true;

            }
            else
            {
                ddlToMailID.Enabled = false;
                ddlCCMailID.Enabled = false;
            }
        }

        protected void ddlFileType_SelectedIndexChanged(object sender, EventArgs e)
        {
            string strFileType = string.Empty;
            strFileType = ddlFileType.SelectedItem.Value;

            if (strFileType == "1")
            {

                DataTable dt = bankConfig.BindReportName(ddltnxtype.SelectedItem.Text);
                ddlReportName.DataSource = dt;
                ddlReportName.DataValueField = "REPORT_ID";
                ddlReportName.DataTextField = "REPORT_NAME";
                ddlReportName.DataBind();
                ddlReportName.Items.Insert(0, new ListItem("--Select--", "0"));
                ddlReportName.SelectedIndex = 0;
                ddlReportName.Enabled = true;
                txtFromDate.Enabled = true;
                txtToDate.Enabled = true;
                ddlReportType.Enabled = true;
                fileUpload1.Enabled = false;
                btnFileGeneration.Text = "File Genration";
            }
            else if (strFileType == "0")
            {
                ddlReportName.Enabled = false;
                txtFromDate.Enabled = false;
                txtToDate.Enabled = false;
                lblFileUpload.Enabled = false;
                fileUpload1.Enabled = false;
                ddlReportType.Enabled = false;
            }
            else if (strFileType == "2")
            {
                ddlReportName.Enabled = false;
                txtFromDate.Enabled = false;
                txtToDate.Enabled = false;
                lblFileUpload.Enabled = true;
                fileUpload1.Enabled = true;
                ddlReportType.Enabled = false;
                btnFileGeneration.Text = "Upload File";
            }
        }

        private void ShowMsg(string Msg)
        {
            lblMsg.Visible = true;
            if (Msg.Contains("^")) { lblMsg.ForeColor = System.Drawing.Color.Red; }
            else { lblMsg.ForeColor = System.Drawing.Color.Green; }
            lblMsg.Text = Msg.ToString().Replace("^", "");

        }
        protected void btnFileGeneration_Click(object sender, EventArgs e)
        {
            if (ddlFileType.SelectedItem.Text != "FROM DATABASE")
            {
                if (fileUpload1.HasFile)
                {
                    string fileExtwnsion = Path.GetExtension(fileUpload1.FileName);
                    string SPath = Server.MapPath(@"Files\MAIL\Manual_Excel_File");
                    string UploadFileName = fileUpload1.FileName;
                    // string UploadBankCode = UploadFileName.Split('_')[0];
                    UploadFileName = ddlBankName.SelectedValue + "_" + UploadFileName;
                    var Uploadfullpath = Path.Combine(SPath, UploadFileName);
                    fileUpload1.SaveAs(Uploadfullpath);
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('File Uploaded successfully');", true);
                    Manualfileuploadgrid(gvBankConfig, SPath);

                }
            }
            else
            {

                if (ddlFinancialId.SelectedItem.Value != "" && ddlFinancialId.SelectedItem.Value != "0" && ddlBankName.SelectedItem.Value != "" && txtFromDate.Text != "" && txtToDate.Text != "")
                {
                    ///////////////////TABLE INSERT//////////////////////

                    string BankName = ddlBankName.SelectedItem.Value.ToString();
                    string strbankCode = ddlBankName.SelectedItem.Value;
                    if (strbankCode != "1")//Selected BANK
                    {
                        string strReport = ddlReportName.SelectedItem.Text;
                        string ccMailID = ddlCCMailID.SelectedItem.Text;
                        string FromDate = (txtFromDate.Text.Trim() != "") ? Convert.ToDateTime(txtFromDate.Text.Trim()).ToString("dd-MMM-yyyy") : "";
                        string ToDate = (txtToDate.Text.Trim() != "") ? Convert.ToDateTime(txtToDate.Text.Trim()).ToString("dd-MMM-yyyy") : "";
                        string FinID = ddlFinancialId.SelectedItem.Value.ToString();
                        DateTime dt = DateTime.Now;
                        string str1 = dt.ToString();
                        string a = str1.Substring(0, 10);
                        string fileName = strbankCode + "_" + a + "_" + strReport + ".XLS";// FIle Name

                        if (ViewState["Save_Flag"].ToString() == "Insert")
                        {

                            if (bankConfig.CheckBankCodeFileName(ddlBankName.SelectedItem.Value.ToString(), fileName))
                            {

                                string Fid = HttpContext.Current.Session["FinID"].ToString();
                                ShowMsg(bankConfig.UpdateBankMailConfig(Fid, ddlBankName.SelectedItem.Value, ddlBankName.SelectedItem.Text, ddlToMailID.SelectedItem.Text, ccMailID, ddlFileType.SelectedItem.Text, ddlReportName.SelectedItem.Text, txtMailSubject.Text, txtBodyContent.Text, FromDate, ToDate, fileName, ddltnxtype.SelectedItem.Text));

                            }
                            else
                            {
                                string Fid = HttpContext.Current.Session["FinID"].ToString();
                                ShowMsg(bankConfig.InsertBankMailConfig(Fid, ddlBankName.SelectedItem.Value, ddlBankName.SelectedItem.Text, ddlToMailID.SelectedItem.Text, ccMailID, ddlFileType.SelectedItem.Text, ddlReportName.SelectedItem.Text, txtMailSubject.Text, txtBodyContent.Text, FromDate, ToDate, fileName, ddltnxtype.SelectedItem.Text));

                            }
                        }
                        string strr = string.Empty;
                        string strPath = HttpContext.Current.Server.MapPath(@"Files\MAIL\Excel_File");
                        var fullpath = Path.Combine(strPath, fileName);

                        //////////////////////////////EXCEL SAVE TO DIRECTORY/////////////

                        DataTable dt2 = bankConfig.GetQueryResult1(FromDate, ToDate, FinID, ddltnxtype.SelectedItem.Text, strbankCode, ddlReportName.SelectedValue);

                        HttpResponse response = HttpContext.Current.Response;
                        if (ddlReportType.SelectedItem.Text == "EXCEL")
                        {

                            StreamWriter wr = new StreamWriter(fullpath);
                            try
                            {

                                for (int i = 0; i < dt2.Columns.Count; i++)
                                {
                                    wr.Write(dt2.Columns[i].ToString().ToUpper() + "\t");
                                }

                                wr.WriteLine();

                                //write rows to excel file
                                for (int i = 0; i < (dt2.Rows.Count); i++)
                                {
                                    for (int j = 0; j < dt2.Columns.Count; j++)
                                    {
                                        if (dt2.Rows[i][j] != null)
                                        {
                                            wr.Write(Convert.ToString(dt2.Rows[i][j]) + "\t");
                                        }
                                        else
                                        {
                                            wr.Write("\t");
                                        }
                                    }
                                    //go to next line
                                    wr.WriteLine();
                                }
                                //close file
                                wr.Close();
                            }
                            catch (Exception ex)
                            {
                                throw ex;
                            }
                        }

                    }
                    else if (strbankCode == "1")//ALL BANK
                    {
                        string strReport = ddlReportName.SelectedItem.Text;
                        string FromDate = (txtFromDate.Text.Trim() != "") ? Convert.ToDateTime(txtFromDate.Text.Trim()).ToString("dd-MMM-yyyy") : "";
                        string ToDate = (txtToDate.Text.Trim() != "") ? Convert.ToDateTime(txtToDate.Text.Trim()).ToString("dd-MMM-yyyy") : "";
                        string FinID = ddlFinancialId.SelectedItem.Value.ToString();
                        DataTable dtbank = bankConfig.BindBankNamedetails(ddltnxtype.SelectedItem.Text);
                        DateTime dt = DateTime.Now;
                        string str1 = dt.ToString();
                        string a = str1.Substring(0, 10);
                        foreach (DataRow dr in dtbank.Rows)
                        {
                            DataTable dt2 = bankConfig.GetQueryResult1(FromDate, ToDate, FinID, ddltnxtype.SelectedItem.Text, dr["BANK_CODE"].ToString(), ddlReportName.SelectedValue);
                            if (dt2.Rows.Count > 0)
                            {
                                string fileName = dr["BANK_CODE"].ToString() + "_" + a + "_" + strReport + ".XLS";// FIle Name

                                if (ViewState["Save_Flag"].ToString() == "Insert")
                                {

                                    if (bankConfig.CheckBankCodeFileName(ddlBankName.SelectedItem.Value.ToString(), fileName))
                                    {

                                        string Fid = HttpContext.Current.Session["FinID"].ToString();
                                        ShowMsg(bankConfig.UpdateBankMailConfig(Fid, dr["BANK_CODE"].ToString(), dr["BANK_NAME"].ToString(), dr["TO_MAIL_ADDRESS"].ToString(), dr["CC_MAIL_ADDRESS"].ToString(), ddlFileType.SelectedItem.Text, ddlReportName.SelectedItem.Text, txtMailSubject.Text, txtBodyContent.Text, FromDate, ToDate, fileName, ddltnxtype.SelectedItem.Text));

                                    }
                                    else
                                    {
                                        string Fid = HttpContext.Current.Session["FinID"].ToString();
                                        ShowMsg(bankConfig.InsertBankMailConfig(Fid, dr["BANK_CODE"].ToString(), dr["BANK_NAME"].ToString(), dr["TO_MAIL_ADDRESS"].ToString(), dr["CC_MAIL_ADDRESS"].ToString(), ddlFileType.SelectedItem.Text, ddlReportName.SelectedItem.Text, txtMailSubject.Text, txtBodyContent.Text, FromDate, ToDate, fileName, ddltnxtype.SelectedItem.Text));

                                    }
                                }
                                string strr = string.Empty;
                                string strPath = HttpContext.Current.Server.MapPath(@"Files\MAIL\Excel_File");
                                var fullpath = Path.Combine(strPath, fileName);

                                //////////////////////////////EXCEL SAVE TO DIRECTORY/////////////



                                HttpResponse response = HttpContext.Current.Response;
                                if (ddlReportType.SelectedItem.Text == "EXCEL")
                                {

                                    StreamWriter wr = new StreamWriter(fullpath);
                                    try
                                    {

                                        for (int i = 0; i < dt2.Columns.Count; i++)
                                        {
                                            wr.Write(dt2.Columns[i].ToString().ToUpper() + "\t");
                                        }

                                        wr.WriteLine();

                                        //write rows to excel file
                                        for (int i = 0; i < (dt2.Rows.Count); i++)
                                        {
                                            for (int j = 0; j < dt2.Columns.Count; j++)
                                            {
                                                if (dt2.Rows[i][j] != null)
                                                {
                                                    wr.Write(Convert.ToString(dt2.Rows[i][j]) + "\t");
                                                }
                                                else
                                                {
                                                    wr.Write("\t");
                                                }
                                            }
                                            //go to next line
                                            wr.WriteLine();
                                        }
                                        //close file
                                        wr.Close();
                                    }
                                    catch (Exception ex)
                                    {
                                        throw ex;
                                    }
                                }
                            }
                        }
                    }

                    //////////////////////////BIND GRID////////////////////////////
                    bankConfig.BankMailConfigGrid(gvBankConfig, HttpContext.Current.Session["FinID"].ToString(), ddlBankName.SelectedItem.Value, ddltnxtype.SelectedItem.Text);

                }
            }
        }
        public void Manualfileuploadgrid(GridView gv, string SPath)
        {
            try
            {

                string Status = string.Empty;
                string Qry = string.Empty;
                DataTable dt = new DataTable();
                DataTable dt1 = new DataTable();
                if (Directory.Exists(SPath))
                {
                    Qry = "Select '' AS FILE_NAME,'' AS BANK_CODE From Dual where 1=0";
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                    DirectoryInfo dir = new DirectoryInfo(SPath);
                    foreach (FileInfo fi in dir.GetFiles())
                    {
                        System.Data.DataRow drFile = dt.NewRow();
                        drFile["FILE_NAME"] = fi.Name;
                        drFile["BANK_CODE"] = ddlBankName.SelectedValue;
                        dt.Rows.Add(drFile);


                    }

                }
                if (dt.Rows.Count > 0)
                {
                    gv.DataSource = dt;
                    gv.DataBind();
                }
                else
                {
                    gv.DataSource = dt;
                    gv.DataBind();
                }
                dt.Clear();
                // }

            }
            catch (Exception Ex)
            {

            }
        }
        protected void btnSendMail_Click(object sender, EventArgs e)
        {




            foreach (GridViewRow row in gvBankConfig.Rows)
            {


                DataTable filede = bankConfig.BankMailConfigdetails(row.Cells[1].Text, row.Cells[0].Text, HttpContext.Current.Session["FinID"].ToString(), ddltnxtype.SelectedItem.Text);
                if (filede.Rows.Count > 0)
                {
                    string body = string.Empty;
                    string attach = HttpContext.Current.Server.MapPath(@"Files\MAIL\Excel_File\") + row.Cells[1].Text;
                    using (SmtpClient smtpClient = new SmtpClient())
                    {
                        var basicCredential = new NetworkCredential("sridhar@cashlinkglobal.com", "Recon@02");
                        using (MailMessage message = new MailMessage())
                        {
                            body = createEmailBody(filede.Rows[0]["BANK_NAME"].ToString(), ddlReportName.SelectedItem.Text, txtFromDate.Text, txtToDate.Text);
                            MailAddress fromAddress = new MailAddress("sridhar@cashlinkglobal.com");
                            smtpClient.Host = "mail.cashlinkglobal.com";
                            smtpClient.Port = 587;
                            smtpClient.UseDefaultCredentials = false;
                            smtpClient.Credentials = basicCredential;
                            message.From = fromAddress;
                            message.Subject = ddlReportName.SelectedItem.Text;
                            // Set IsBodyHtml to true means you can send HTML email.                            
                            message.Body = body;
                            message.IsBodyHtml = true;
                            System.Net.Mail.Attachment attachment;
                            attachment = new System.Net.Mail.Attachment(attach);
                            message.Attachments.Add(attachment);
                            // message.Body = filede.Rows[0]["MAIL_BODY_CONTENT"].ToString();
                            message.To.Add(filede.Rows[0]["TO_MAIL_ADDRESS"].ToString());
                            message.CC.Add(filede.Rows[0]["CC_MAIL_ADDRESS"].ToString());
                            smtpClient.Timeout = 100000;
                            try
                            {
                                smtpClient.Send(message);
                                bankConfig.UpdateBankMailStatus(HttpContext.Current.Session["FinID"].ToString(), row.Cells[0].Text, row.Cells[1].Text, ddltnxtype.SelectedItem.Text);
                            }
                            catch (Exception ex)
                            {
                                //Error, could not send the message
                                Response.Write(ex.Message);
                            }

                        }
                    }
                }






            }

            SendMailTeam();
            //DateTime dt = DateTime.Now;
            //string str1 = dt.ToString();
            //string a = str1.Substring(0, 10);
            //string strbankCode = ddlBankName.SelectedItem.Value;
            //string strReport = ddlReportName.SelectedItem.Text;
            //string fileName = strbankCode + "_" + a + strReport + ".XLS";// FIle Name
            //string FileName = string.Empty;
            //string strPath = HttpContext.Current.Server.MapPath(@"Files\Excel_File");
            //var fullpath = Path.Combine(strPath, fileName);
            //string ToMailAdd = ddlToMailID.SelectedItem.Text;
            //string CcMailID = ddlToMailID.SelectedItem.Text;
            //string MailSubject = txtMailSubject.Text;
            ////////

            //MailMessage mis = new MailMessage();
            //mis.From = new MailAddress("jeswanth@cashlinkglobal.com", "Report");
            //mis.IsBodyHtml = true;
            //mis.To.Add("jeswanth@cashlinkglobal.com");
            //mis.CC.Add(new MailAddress("jeswanth@cashlinkglobal.com"));
            //mis.Subject = MailSubject;
            //mis.Attachments.Add(new Attachment(fullpath, "application/vnd.ms-excel"));
            //SmtpClient smtpserver = new SmtpClient("smtp.gmail.com");
            //smtpserver.Credentials = new System.Net.NetworkCredential("jeswanth@cashlinkglobal.com", "mypassword");
            //smtpserver.Host = "smtp.gmail.com";
            //smtpserver.Port = 587;
            //smtpserver.UseDefaultCredentials = false;
            //smtpserver.EnableSsl = true;
            //smtpserver.Send(mis);

            ////////////////////////////////////////////////

            //MailMessage mail = new MailMessage();
            //SmtpClient SmtpServer = new SmtpClient("mail.orient-bank.com");
            //mail.From = new MailAddress("jeswanth@cashlinkglobal.com");
            //mail.To.Add("jeswanth@cashlinkglobal.com");
            //// mail.to.add("sathish@cashlinkglobal.com");                  
            //mail.Subject = "Merchant transaction report details  Date : ";
            ////mail.cc.add("sridhar@cashlinkglobal.com");               
            //mail.Body = "Hi";
            //mail.IsBodyHtml = true;
            ////Write("MAIL SESSION START");
            //System.Net.Mail.Attachment attachment;
            ////attachment = new System.Net.Mail.Attachment(attach);
            //mail.Attachments.Add(new Attachment(fullpath, "application/vnd.ms-excel"));
            //SmtpServer.Port = 25;
            //SmtpServer.Credentials = new System.Net.NetworkCredential("noreply@orient-bank.com", "");
            //SmtpServer.EnableSsl = true;
            ////Write("Enabled");
            //SmtpServer.UseDefaultCredentials = true;
            //SmtpServer.Timeout = 100000;

            //try
            //{
            //    SmtpServer.Send(mail);
            //    //return true;
            //}
            //catch (Exception ex)
            //{
            //    lblMsg.Text = "Exception While sending Email SendEmailwithoutCrdincial" + ex.ToString();
            //    //Write("Exception While sending Email SendEmailwithoutCrdincial" + ex.ToString());
            //    //return false;
            //}





        }


        //protected void gvBankDetailsConfig_RowCreated(object sender, GridViewRowEventArgs e)
        //{


        //    if (e.Row.RowType == DataControlRowType.DataRow)
        //    {

        //        TableCell submit_cell = new TableCell();
        //        var firstCell = e.Row.Cells[2];
        //        Button btn_Click = new Button();
        //        btn_Click.ID = "IDbtn_Click";
        //        btn_Click.Text = "Download";
        //        btn_Click.Click += new EventHandler(btn_Click_Download);
        //        firstCell.Controls.Add(btn_Click);


        //    }

        //}

        public void SendMailTeam()
        {


            using (SmtpClient smtpClient = new SmtpClient())
            {
                var basicCredential = new NetworkCredential("sridhar@cashlinkglobal.com", "Recon@02");
                using (MailMessage message = new MailMessage())
                {
                    //body = createEmailBody(filede.Rows[0]["BANK_NAME"].ToString(), ddlReportName.SelectedItem.Text, txtFromDate.Text, txtToDate.Text);
                    MailAddress fromAddress = new MailAddress("sridhar@cashlinkglobal.com");
                    smtpClient.Host = "mail.cashlinkglobal.com";
                    smtpClient.Port = 587;
                    smtpClient.UseDefaultCredentials = false;
                    smtpClient.Credentials = basicCredential;
                    message.From = fromAddress;
                    message.Subject = ddlReportName.SelectedItem.Text;
                    message.Body = "We have successfully sent the " + ddlReportName.SelectedItem.Text + " reports for date '" + txtFromDate.Text + "' - '" + txtToDate.Text + "'.";
                    message.IsBodyHtml = true;
                    // message.Body = filede.Rows[0]["MAIL_BODY_CONTENT"].ToString();
                    message.To.Add("sridhar@cashlinkglobal.com");
                    message.CC.Add("sridhar@cashlinkglobal.com");
                    smtpClient.Timeout = 100000;
                    try
                    {
                        smtpClient.Send(message);

                    }
                    catch (Exception ex)
                    {
                        //Error, could not send the message
                        Response.Write(ex.Message);
                    }

                }
            }
        }

        private void ExportExcelcontra(DataTable dt1, string fileName)
        {
            try
            {
                //DataTable dt1 = dtnewcontra();

                using (XLWorkbook wb = new XLWorkbook())
                {
                    wb.Worksheets.Add(dt1, fileName);
                    string ReportFileName = fileName + ".xlsx";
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
                //objBRManualUpload.Write("Exception in BR Manual Pending excel Download : " + ex.Message.ToString());
            }
            finally
            {
                Response.End();
            }

        }

        protected void gvBankConfig_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int rowIndex = Convert.ToInt32(e.CommandArgument);

            GridViewRow row = gvBankConfig.Rows[rowIndex];

            string FileName = gvBankConfig.Rows[rowIndex].Cells[1].Text;

            //string strbankCodee = ddlBankName.SelectedItem.Value;
            //string strReportt = ddlReportName.SelectedItem.Text;
            //DateTime dtime = DateTime.Now;
            //string strTime = dtime.ToString();
            //string Date = strTime.Substring(0, 10);
            //string fileNamee = strbankCodee + "_" + Date + strReportt + ".XLS";// FIle Name
            string strPath = HttpContext.Current.Server.MapPath(@"Files\MAIL\Excel_File");
            var fullpath = Path.Combine(strPath, FileName);

            //if (File.Exists(fullpath))
            //{
            FileInfo file = new FileInfo(fullpath);
            if (file.Exists)
            {
                Response.Clear();
                Response.ClearHeaders();
                Response.ClearContent();
                Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
                Response.AddHeader("Content-Type", "application/Excel");
                Response.ContentType = "application/vnd.xls";
                Response.AddHeader("Content-Length", file.Length.ToString());
                Response.WriteFile(file.FullName);
                Response.End();
            }
            else
            {
                Response.Write("This file does not exist.");
            }


        }


        private string createEmailBody(string Bankname, string reportname, string Fromdate, string Todate)
        {

            string body = string.Empty;
            //using streamreader for reading my htmltemplate   

            using (StreamReader reader = new StreamReader(("C:\\MailSent\\HtmlBody.htm")))
            {

                body = reader.ReadToEnd();

            }

            body = body.Replace("{UserName}", Bankname); //replacing the required things  

            body = body.Replace("{message}", reportname);
            body = body.Replace("{fromdate}", Fromdate);

            body = body.Replace("{todate}", Todate);

            return body;

        }
    }
}