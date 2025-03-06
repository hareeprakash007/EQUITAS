using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using StarRECON.App_Class;
using System.Drawing;
using System.IO;
using Spire.Xls;
using Excel;
using ClosedXML.Excel;
using System.Data.OleDb;
using System.Data;
using System.Xml;
using System.Net.Mail;
using System.Net;
using ReconDAL;


namespace StarRECON
{
    public partial class BankConfigurationStatus : System.Web.UI.Page
    {

        BankStatus_New bankStatus = new BankStatus_New();
        BankReportAdd_New bankReportConfig = new BankReportAdd_New();
        BL_Send_Mail ObjSendBankMail = new BL_Send_Mail();
        string pageState = "manage";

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


                string IssuerAcquirer = lblISSACQ.SelectedValue;
                txtMailPath1.Enabled = false;
                string MailFilesPath = Server.MapPath(@"Files\API_REPORT_FILES\");
                txtMailPath1.Text = MailFilesPath;
                //string IssuerAcquirer1 = ddlIssAcq_type1.Text;
                bankReportConfig.BindTxnType(ddltxn_type2);
                bankReportConfig.FinIdReportPopulation(ddlFinancialId2);
                bankStatus.REPORT_NAME(ddlReportName1);
                // string p = bankStatus.ExtractpathGrid(grvRoot);
                // ddlReportName.SelectedValue = "1";
                //ddltxn_type.Enabled = true;
                bankStatus.BindTxnType(ddltxn_type1);
                bankStatus.BankReportStatusGrid(gvBankStatus, HttpContext.Current.Session["FinID"].ToString(), ddltxn_type1.SelectedItem.ToString(), IssuerAcquirer);
                ViewState["Save_Flag"] = "Insert";
                lockTextBoxes();
                ObjSendBankMail.FinIdReportPopulation(ddlFinancialId3);
                ObjSendBankMail.BindTxnType(ddltxn_type3);
                ddlFinancialId3.SelectedValue = "1";
                enabledfalse();
                string filePath = Server.MapPath(@"Files\FileBrowse\Files\SRAPIBOT\");
                //FileGridView

                // string folderPath = @"C:\Reports";
                //string folderPath = p;
                DataTable filesTable = GetFilesFromFolder(filePath);
                // FileGridView.DataSource = filesTable;
                //FileGridView.DataBind();
                //foreach (DataRow row in filesTable.Rows)
                //{
                //    Console.WriteLine(row["FileName"]);
                //}


            }
        }



        protected void btnMoveFile_Click(object sender, EventArgs e)
        {
            if (FileUpload1.HasFile)
            {
                try
                {
                    // Get the uploaded file's name
                    string fileName = Path.GetFileName(FileUpload1.FileName);

                    // Define the source path (temporary upload folder)
                    string sourcePath = Server.MapPath("~/TempUploads/");
                    if (!Directory.Exists(sourcePath))
                    {
                        Directory.CreateDirectory(sourcePath);
                    }

                    // Save the file to the source folder
                    string sourceFile = Path.Combine(sourcePath, fileName);
                    FileUpload1.SaveAs(sourceFile);

                    // Define the destination path F:\230724src\08-07-2024\StarRecon\Files\FileBrowse\Files\SRAPIBOT
                    string selectedFolderName = ddlPaymentMethod.SelectedValue;
                    string BasePath = Server.MapPath("~/Files/FileBrowse/Files/SRAPIBOT/");
                    string destinationPath = System.IO.Path.Combine(BasePath, selectedFolderName);
                    if (!Directory.Exists(destinationPath))
                    {
                        Directory.CreateDirectory(destinationPath);
                    }

                    // Define the destination file
                    string destinationFile = Path.Combine(destinationPath, fileName);

                    // Move the file
                    File.Move(sourceFile, destinationFile);

                    // Inform the user
                    lblMessage.Text = "File moved successfully!";
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                }
                catch (Exception ex)
                {
                    // Handle exceptions
                    lblMessage.Text = "Error: " + ex.Message;
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
            else
            {
                lblMessage.Text = "Please select a file to upload.";
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void ddlPaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            string baseFolderPath = Server.MapPath("~/Files/FileBrowse/Files/SRAPIBOT/");

            // Get the selected folder name
            string selectedFolderName = ddlPaymentMethod.SelectedValue;

            if (!string.IsNullOrEmpty(selectedFolderName))
            {
                // Combine base path with selected folder name
                string folderPath = System.IO.Path.Combine(baseFolderPath, selectedFolderName);

                // Check if the directory exists
                if (System.IO.Directory.Exists(folderPath))
                {
                    // Get files from the folder
                    var files = System.IO.Directory.GetFiles(folderPath);

                    // Prepare data for binding
                    var fileData = files.Select(file => new
                    {
                        FileName = System.IO.Path.GetFileName(file),
                        FileSize = (new System.IO.FileInfo(file).Length / 1024).ToString(), // File size in KB
                        FilePath = file
                    }).ToList();

                    // Bind to GridView
                    gvFiles.DataSource = fileData;
                    gvFiles.DataBind();
                    lblMessage.Text = "";
                }
                else
                {
                    gvFiles.DataSource = null;
                    gvFiles.DataBind();
                    lblMessage.Text = "Selected folder does not exist.";
                }
            }
            else
            {
                gvFiles.DataSource = null;
                gvFiles.DataBind();
                lblMessage.Text = "Please select a valid folder";
            }
        }

        protected void gvFiles_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Download")
            {

                string filePath = e.CommandArgument.ToString();

                if (System.IO.File.Exists(filePath))
                {

                    string fileName = System.IO.Path.GetFileName(filePath);
                    string fileExtension = System.IO.Path.GetExtension(filePath).ToLower();


                    var mimeTypes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { ".csv", "text/csv" },
                { ".xls", "application/vnd.ms-excel" },
                { ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" },
                { ".txt", "text/plain" },
                { ".pdf", "application/pdf" },
                { ".zip", "application/zip" },
                { ".jpg", "image/jpeg" },
                { ".png", "image/png" },
                { ".doc", "application/msword" },
                { ".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" },
                { ".json", "application/json" },
                
            };

                    string contentType = mimeTypes.ContainsKey(fileExtension)
                        ? mimeTypes[fileExtension]
                        : "application/octet-stream";
                    Response.Clear();
                    Response.ContentType = contentType;

                    // Use string.Format for "Content-Disposition"
                    Response.AppendHeader("Content-Disposition", string.Format("attachment; filename=\"{0}\"", fileName));

                    // Transmit the file
                    Response.TransmitFile(filePath);
                    Response.Flush();
                    Response.End();
                }
                else
                {
                    lblMessage.Text = "File not found.";
                }
            }
        }


        protected void gvBankMailConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Button ib = e.Row.FindControl("btnDownload") as Button;
                ScriptManager.GetCurrent(this).RegisterPostBackControl(ib);
            }

        }

        public DataTable GetFilesFromFolder(string folderPath)
        {
            // Create a new DataTable to store file names
            DataTable dt = new DataTable();
            dt.Columns.Add("FileName", typeof(string));

            // Check if the folder exists
            if (Directory.Exists(folderPath))
            {
                // Get all files in the folder
                string[] files = Directory.GetFiles(folderPath);

                // Add each file name to the DataTable
                foreach (string file in files)
                {
                    dt.Rows.Add(Path.GetFileName(file));
                }
            }
            else
            {
                // If the folder doesn't exist, you may want to handle this case
                throw new DirectoryNotFoundException("Folder does not exist.");
            }

            return dt;
        }


        public void enabledfalse()
        {

            txtToMailAddress3.Enabled = false;
            txtCCMailAddress3.Enabled = false;
            txtMailpath3.Enabled = false;

        }

        void lockTextBoxes()
        {
            Button2.Visible = false;
            ddlFinancialId2.Enabled = false;
            ddltxn_type1.Enabled = false;
            ddlReportName1.Enabled = false;
            txtMailPath1.Enabled = false;
            rblBankStatus1.Enabled = false;
            btnUpdate.Visible = false;
            btnUpdate.Enabled = false;
            btnCancel.Visible = false;
            btnCancel.Enabled = false;
            ddltxn_type2.Enabled = false;
            txtSubject2.Enabled = false;
            txtbody2.Enabled = false;
            ddlStatus2.Enabled = false;
            //ddlBankName.Enabled = false;
            txtToMailAddress2.Enabled = false;
            txtCCMailAddress2.Enabled = false;
            btnSave.Visible = false;
            // ddlIssAcq_type1.Enabled = false;
            lblISSACQ.Enabled = false;
            btnSave.Enabled = false;
            ddlReportName2.Enabled = false;

        }
        void UnlockTextBoxes()
        {

            txtMailPath1.Enabled = false;
            ddltxn_type1.Enabled = true;
            ddlReportName1.Enabled = true;
            rblBankStatus1.Enabled = true;
            btnNew.Visible = false;
            btnNew.Enabled = false;
            lblISSACQ.Enabled = true;
            //ddlBankName.Enabled = true;
            //txtToMailAddress2.Enabled = true;
            //txtCCMailAddress2.Enabled = true;
        }
        void UnlockTextBoxes1()
        {

            Button2.Visible = false;
            ddlFinancialId2.Enabled = true;
            btnSave.Enabled = true;
            ddlReportName2.Enabled = true;
            ddlFinancialId2.Enabled = true;
            txtSubject2.Enabled = true;
            txtbody2.Enabled = true;
            ddltxn_type2.Enabled = true;
            ddlStatus2.Enabled = true;
            txtToMailAddress2.Enabled = true;
            txtCCMailAddress2.Enabled = true;
        }
        private void ClearAll()
        {

            ddlReportName1.ClearSelection();
            ddltxn_type2.ClearSelection();
            ddltxn_type1.ClearSelection();
            //txtMailPath1.Text = "";
            this.ddlFinancialId2.ClearSelection();
            ddlFinancialId2.Enabled = true;
            ddlFinancialId2.Focus();
            ddlReportName2.ClearSelection();
            txtToMailAddress2.Text = "";
            txtCCMailAddress2.Text = "";
            //ddlIssAcq_type1.Text = "";
            txtSubject2.Text = "";
            txtbody2.Text = "";
            ddlStatus2.ClearSelection();
            ddltxn_type2.ClearSelection();
            //ddlBankName.ClearSelection();

        }
        private void Clear()
        {
            ddlReportName2.ClearSelection();
            txtMailPath1.Enabled = false;
            txtToMailAddress2.Text = "";
            txtCCMailAddress2.Text = "";
            txtSubject2.Text = "";
            txtbody2.Text = "";
            ddlStatus2.ClearSelection();
            // ddlBankName.ClearSelection();
            ddlReportName3.ClearSelection();
            //ddlbankname.ClearSelection();
            txtToMailAddress3.Text = "";
            txtCCMailAddress3.Text = "";
            //ddlIssAcq_type1.Text = "";
            txtSubject3.Text = "";
            txtbody3.Text = "";
            txtMailpath3.Text = "";

        }
        protected void ddlFinName_SelectedIndexChanged2(object sender, EventArgs e)
        {
            if (ddlFinancialId2.SelectedValue != "0")
            {
                ddltxn_type2.Enabled = true;
                txtToMailAddress2.Enabled = true;
                txtCCMailAddress2.Enabled = true;
                txtSubject2.Enabled = true;
                // ddlBankName.Enabled = true;
                txtbody2.Enabled = true;
                ddlReportName2.Enabled = true;
            }
        }



        private void ShowMsg(string Msg)
        {
            string alertMsg = string.Empty;

            if (Session["Mode"].ToString() == "M")
            {
                alertMsg = Msg.ToString().Replace("^", "");
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + alertMsg + "');", true);
            }
            else if (Session["Mode"].ToString() == "C")
            {
                //  if (rblBankStatus.SelectedValue == "0")
                // {
                // alertMsg = Msg.ToString().Replace("^", "");
                //ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + alertMsg + "');", true);
                //  }
                // else
                // {
                alertMsg = Msg.ToString().Replace("^", "");
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + alertMsg + "');", true);
                // }
            }
            else
            {
                alertMsg = Msg.ToString().Replace("^", "");
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + alertMsg + "');", true);
            }
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            btnUpdate.Visible = true;
            btnUpdate.Enabled = true;
            btnCancel.Visible = true;
            btnCancel.Enabled = true;
            UnlockTextBoxes();

        }
        protected void btnNew_Click1(object sender, EventArgs e)
        {
            btnSave.Visible = true;
            btnSave.Enabled = true;
            btnCancel.Visible = true;
            btnCancel.Enabled = true;
            UnlockTextBoxes1();
            //lblMsg.Visible = true;
            //lblMsg.Enabled = true;
            ddlReportName2.Enabled = false;
            Button1.Visible = false;
        }
        protected void ddltxn_type_SelectedIndexChanged1(object sender, EventArgs e)
        {
            if (ddltxn_type1.SelectedValue != "0")
            {
                gvBankStatus.Enabled = true;

            }
            gvBankStatus.Visible = true;
            string IssuerAcquirer = "";
            //string IssuerAcquirer1 = "";
            //bankStatus.REPORT_NAME(ddlReportName1, ddltxn_type1.SelectedItem.ToString());
            bankStatus.BankReportStatusGrid(gvBankStatus, HttpContext.Current.Session["FinID"].ToString(), ddltxn_type1.SelectedItem.ToString(), IssuerAcquirer);
            // bankStatus.BankReportStatusGrid(gvBankStatus, HttpContext.Current.Session["FinID"].ToString(), ddltxn_type1.SelectedItem.ToString(), IssuerAcquirer);

        }
        protected void ddltxn_type_SelectedIndexChanged2(object sender, EventArgs e)
        {
            if (ddltxn_type2.SelectedValue != "0")
            {
                ddlReportName2.Enabled = true;
                gvBankReportConfig.Enabled = true;
                gvBankReportConfig.SelectedIndex = -1;
            }
            bankReportConfig.Report_Name(ddlReportName2, ddltxn_type2.SelectedItem.Text);
            gvBankReportConfig.Visible = true;
            bankReportConfig.BankReportMailGrid(gvBankReportConfig, HttpContext.Current.Session["FinID"].ToString(), ddltxn_type2.SelectedItem.ToString());
            Clear();

        }


        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string IssuerAcquirer = "";


            string MailFilesPath = Server.MapPath(@"Files\API_REPORT_FILES\");
            //  string IssuerAcquirer1 = "";
            //txtMailPath1.Text.ToString()
            ShowMsg(bankStatus.UpdateBankStatus(ddlReportName1.SelectedItem.ToString(), ddltxn_type1.SelectedItem.ToString(), txtMailPath1.Text.ToString(), rblBankStatus1.SelectedValue, lblISSACQ.SelectedValue));
            bankStatus.BankReportStatusGrid(gvBankStatus, HttpContext.Current.Session["FinID"].ToString(), ddltxn_type1.SelectedItem.ToString(), IssuerAcquirer);
            ddlFinancialId2.Enabled = false;
            ClearAllBankStatusConfiguration();
            ControlBankStatusConfiguration();

        }
        private void ClearAllBankStatusConfiguration()
        {
            ddlReportName1.ClearSelection();
            ddltxn_type1.ClearSelection();
            rblBankStatus1.ClearSelection();
            lblISSACQ.ClearSelection();

        }
        private void ControlBankStatusConfiguration()
        {
            ddlReportName1.Enabled = false;
            ddltxn_type1.Enabled = false;
            rblBankStatus1.Enabled = false;
            lblISSACQ.Enabled = false;
            btnUpdate.Visible = false;
            btnNew.Visible = true;
            btnNew.Enabled = true;



        }
        protected void btnSave_Click1(object sender, EventArgs e)
        {
            // string s = ddlFinancialId2.SelectedItem.Value;
            string FromAddress = "";
            string FromaddPswd = "";
            string SmtpHost = "";
            string SmtpPort = "";
            try
            {
                if (!bankReportConfig.CheckBankCodeReport(ddlFinancialId2.SelectedValue, ddlReportName2.SelectedItem.ToString(), ddltxn_type2.SelectedItem.ToString()))
                {
                    string Fid = HttpContext.Current.Session["FinID"].ToString();
                    DataTable dt = new DataTable();
                    dt = bankReportConfig.GetSmtpConfig();
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            FromAddress = dr["FROM_ADDRESS"].ToString();
                            FromaddPswd = dr["SENDER_PASSWORD"].ToString();
                            SmtpHost = dr["SMTP_HOST"].ToString();
                            SmtpPort = dr["SMTP_PORT"].ToString();
                        }
                        ShowMsg(bankReportConfig.InsertReportMail(ddlFinancialId2.SelectedValue, ddltxn_type2.SelectedItem.ToString(), txtToMailAddress2.Text, txtCCMailAddress2.Text, ddlStatus2.SelectedItem.ToString(), ddlReportName2.SelectedItem.ToString(), txtSubject2.Text, txtbody2.Text, FromAddress, FromaddPswd, SmtpHost, SmtpPort));
                        bankReportConfig.BankReportMailGrid(gvBankReportConfig, HttpContext.Current.Session["FinID"].ToString(), ddltxn_type2.SelectedItem.ToString());
                        ClearAllBAnkDetalConfiguration();
                        ControlBAnkDetalConfigurationBtnSave();
                    }
                    //lblMsg.Visible = true;
                    //lblMsg.Enabled = true;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Bank Report Details Already Exist...!');", true);
                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }

        }
        protected void btnUpdate_Click1(object sender, EventArgs e)
        {
            string FromAddress = "";
            string FromaddPswd = "";
            string SmtpHost = "";
            string SmtpPort = "";
            DataTable dt = new DataTable();
            dt = bankReportConfig.GetSmtpConfig();
            if (dt.Rows.Count > 0)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    FromAddress = dr["FROM_ADDRESS"].ToString();
                    FromaddPswd = dr["SENDER_PASSWORD"].ToString();
                    SmtpHost = dr["SMTP_HOST"].ToString();
                    SmtpPort = dr["SMTP_PORT"].ToString();
                }
                ShowMsg(bankReportConfig.UpdateReportMail(ddlFinancialId2.SelectedValue, ddltxn_type2.SelectedItem.ToString(), txtToMailAddress2.Text, txtCCMailAddress2.Text, ddlStatus2.SelectedItem.ToString(), ddlReportName2.SelectedItem.ToString(), txtSubject2.Text, txtbody2.Text, FromAddress, FromaddPswd, SmtpHost, SmtpPort));
                bankReportConfig.BankReportMailGrid(gvBankReportConfig, HttpContext.Current.Session["FinID"].ToString(), ddltxn_type2.SelectedItem.ToString());
                ClearAllBAnkDetalConfiguration();
                ControlBAnkDetalConfiguration();
                //lblMsg.Visible = true;
                //lblMsg.Enabled = true;
            }
        }
        private void ClearAllBAnkDetalConfiguration()
        {
            ddlFinancialId2.ClearSelection();
            ddltxn_type2.ClearSelection();
            txtSubject2.Text = "";
            txtbody2.Text = "";
            txtToMailAddress2.Text = "";
            txtCCMailAddress2.Text = "";
            ddlReportName2.ClearSelection();
            ddlStatus2.ClearSelection();

        }
        private void ControlBAnkDetalConfigurationBtnSave()
        {
            ddlFinancialId2.Enabled = false;
            ddltxn_type2.Enabled = false;
            txtSubject2.Enabled = false;
            txtbody2.Enabled = false;
            txtToMailAddress2.Enabled = false;
            txtCCMailAddress2.Enabled = false;
            ddlReportName2.Enabled = false;
            ddlStatus2.Enabled = false;
            Button2.Visible = false;
            btnSave.Visible = false;
            Button1.Visible = true;
            Button1.Enabled = true;
            gvBankReportConfig.Visible = true;

            //switch (pageState)
            //{
            //    case "manage":
            //        btnNew.Visible = true;
            //        btnSave.Visible = false;
            //        btnCancel.Visible = false;
            //        btnEdit.Visible = false;
            //        LockControls();
            //        grvFnameBrowseConfig.SelectedIndex = -1;
            //        ClearFields();
            //        break;
            //    case "new":
            //        btnNew.Visible = false;
            //        btnSave.Visible = true;
            //        btnCancel.Visible = true;
            //        btnEdit.Visible = false;
            //        UnlockControls();
            //        break;
            //    case "edit":
            //        btnNew.Visible = false;
            //        btnSave.Visible = true;
            //        btnCancel.Visible = true;
            //        btnEdit.Visible = false;
            //        UnlockControls();
            //        break;
            //    case "view":
            //        btnNew.Visible = false;
            //        btnSave.Visible = false;
            //        btnCancel.Visible = true;
            //        btnEdit.Visible = true;
            //        LockControls();
            //        break;
            //}
        }

        private void ControlBAnkDetalConfiguration()
        {
            ddlFinancialId2.Enabled = false;
            ddltxn_type2.Enabled = false;
            txtSubject2.Enabled = false;
            txtbody2.Enabled = false;
            txtToMailAddress2.Enabled = false;
            txtCCMailAddress2.Enabled = false;
            ddlReportName2.Enabled = false;
            ddlStatus2.Enabled = false;
            Button2.Visible = false;

            Button1.Visible = true;
            Button1.Enabled = true;
            gvBankReportConfig.Visible = true;


        }

        protected void gvBankReportConfig_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                Button1.Visible = false;
                Button2.Visible = true;
                ViewState["Save_Flag"] = "Update";
                btnUpdate.Visible = true;
                btnUpdate.Enabled = true;
                btnSave.Visible = false;
                btnSave.Enabled = false;
                btnNew.Visible = false;
                btnCancel.Visible = true;
                btnCancel.Enabled = true;
                ddlFinancialId2.ClearSelection();
                ddlFinancialId2.Items.FindByValue(gvBankReportConfig.Rows[gvBankReportConfig.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                ddltxn_type2.ClearSelection();
                ddltxn_type2.Items.FindByText(gvBankReportConfig.Rows[gvBankReportConfig.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "")).Selected = true;
                //ddlBankName.ClearSelection();
                //ddlBankName.Items.FindByText(gvBankReportConfig.Rows[gvBankReportConfig.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "")).Selected = true;
                txtToMailAddress2.Text = gvBankReportConfig.Rows[gvBankReportConfig.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
                txtCCMailAddress2.Text = gvBankReportConfig.Rows[gvBankReportConfig.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                txtSubject2.Text = gvBankReportConfig.Rows[gvBankReportConfig.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                txtbody2.Text = gvBankReportConfig.Rows[gvBankReportConfig.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                ddlReportName2.ClearSelection();
                ddlReportName2.Items.FindByText(gvBankReportConfig.Rows[gvBankReportConfig.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "")).Selected = true;
                ddlStatus2.ClearSelection();
                ddlStatus2.Items.FindByText(gvBankReportConfig.Rows[gvBankReportConfig.SelectedIndex].Cells[7].Text.Replace("&nbsp;", "")).Selected = true;
                UnlockTextBox();
                //lblMsg.Visible = true;
                //lblMsg.Enabled = true;
                //ClearAllBAnkDetalConfiguration();
                //ControlBAnkDetalConfiguration();

            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    bankReportConfig.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        void UnlockTextBox()
        {
            ddlFinancialId2.Enabled = true;
            ddltxn_type2.Enabled = true;
            txtSubject2.Enabled = true;
            txtbody2.Enabled = true;
            txtToMailAddress2.Enabled = true;
            txtCCMailAddress2.Enabled = true;
            ddlReportName2.Enabled = true;
            ddlStatus2.Enabled = true;
           
        }

        protected void btnCancel_Click1(object sender, EventArgs e)
        {

            Response.Redirect(Request.Url.ToString());

        }
        protected void gvBankReportConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }

        protected void gvBankStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {

                ViewState["Save_Flag"] = "Update";

                ddlReportName1.ClearSelection();
                ddlReportName1.Items.FindByText(gvBankStatus.Rows[gvBankStatus.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                ddltxn_type1.ClearSelection();
                ddltxn_type1.Items.FindByText(gvBankStatus.Rows[gvBankStatus.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "")).Selected = true;
                txtMailPath1.Text = gvBankStatus.Rows[gvBankStatus.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
                rblBankStatus1.ClearSelection();
                rblBankStatus1.Enabled = true;
                rblBankStatus1.Items.FindByValue(gvBankStatus.Rows[gvBankStatus.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "")).Selected = true;
                //ddlIssAcq_type1.ClearSelection();
                // ddlIssAcq_type1.Items.FindByText(gvBankStatus.Rows[gvBankStatus.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                btnUpdate.Visible = true;
                btnUpdate.Enabled = true;
                UnlockTextBoxes();
                btnNew.Visible = false;
                btnCancel.Visible = true;
                btnCancel.Enabled = true;
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    bankStatus.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {

            Response.Redirect(Request.Url.ToString());

        }


        protected void ddlReportName_SelectedIndexChanged1(object sender, EventArgs e)
        {

        }
        protected void ddlReportName_SelectedIndexChanged(object sender, EventArgs e)
        {

        }


        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        //protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        //{

        //}


        protected void gvBankStatus_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }
        protected void ImageButton_Click(object sender, EventArgs e)
        {


        }
        protected void btnFetch_Click(object sender, EventArgs e)  //Fetching the files from Path
        {
            try
            {
                if (ddlReportName3.SelectedItem.ToString() != "")
                {
                    string path = string.Empty;
                    path = ObjSendBankMail.BindPathDetails(ddltxn_type3.SelectedItem.ToString(), ddlReportName3.SelectedItem.ToString());

                    // DataTable dtBankCode = ObjSendBankMail.BindBankCodeDetails(ddltxn_type.SelectedItem.ToString(), ddlReportName.SelectedItem.ToString());

                    // List<string> bankIds = (from row in dtBankCode.AsEnumerable() select Convert.ToString(row["BANK_CODE"])).ToList();

                    DataTable dt = new DataTable();
                    string Qry = string.Empty;

                    string path2 = string.Empty;
                    //if (ddltxn_type3.SelectedItem.ToString() == "POS" && txtFsettlementvalue.Text != "")
                    //{
                    //    string SetVal = txtFsettlementvalue.Text;
                    //    path2 = path + "\\" + SetVal;
                    //}
                    //else
                    //{

                    //}

                    string date = txtfiledate.Text;
                    path2 = path + date + "\\" + ddltxn_type3.SelectedItem.Text;

                    if (Directory.Exists(path2))
                    {
                        Qry = "Select '' AS FILE_NAME From Dual where 1=0";
                        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                        DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                        DirectoryInfo dir = new DirectoryInfo(path2);
                        foreach (FileInfo fi in dir.GetFiles())
                        {
                            System.Data.DataRow drFile = dt.NewRow();

                            // if (bankIds.IndexOf(fi.Name.Substring(0, 4)) > -1)
                            // {
                            drFile["FILE_NAME"] = fi.Name;
                            dt.Rows.Add(drFile);
                            // }
                        }

                        if (dt.Rows.Count > 0)
                        {
                            gvBankMailConfig.DataSource = dt;
                            gvBankMailConfig.DataBind();
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('No Files for Selected Date...');", true);
                        }
                    }
                    else
                    {
                        ObjSendBankMail.Write("NO PATH");
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('No Path > (The Directory not exists)...');", true);
                    }
                }

                //else
                //{
                //    //DataTable dt = new DataTable();
                //    //string Qry = string.Empty;
                //    //string date = txtfiledate.Text;
                //    //string path = txtMailpath3.Text;
                //   // string SetVal = txtFsettlementvalue.Text;
                //    //string Bank_code = ObjSendBankMail.BindBankCodeDetails(ddlbankname.SelectedItem.ToString());
                //    //string path2 = path + "\\" + date;
                //    string path2 = string.Empty;


                //    //if (ddltxn_type3.SelectedItem.ToString() == "ATM-POS" && txtFsettlementvalue.Text != "")
                //    //{

                //    //    path2 = path + "\\" + SetVal;
                //    //}
                //    //else
                //    //{
                //    //    date = txtfiledate.Text;
                //    //    path2 = path + "\\" + date;
                //    //}

                //    ObjSendBankMail.Write(path2);
                //    if (Directory.Exists(path2))
                //    {
                //        ObjSendBankMail.Write("rrrrr");
                //        Qry = "Select '' AS FILE_NAME From Dual where 1=0";
                //        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                //        DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                //        DirectoryInfo dir = new DirectoryInfo(path2);
                //        if (ddltxn_type3.SelectedItem.ToString() == "ATM-POS" && txtFsettlementvalue.Text != "")
                //        {
                //            ObjSendBankMail.Write("eeeeee");
                //            // ObjSendBankMail.Write(Bank_code);
                //            foreach (FileInfo fi in dir.GetFiles("Report" + "_" + SetVal + ".XLS"))
                //            {
                //                System.Data.DataRow drFile = dt.NewRow();
                //                drFile["FILE_NAME"] = fi.Name;
                //                dt.Rows.Add(drFile);

                //            }
                //        }
                //        else
                //        {
                //            ObjSendBankMail.Write("ggggggg");
                //            foreach (FileInfo fi in dir.GetFiles("Report" + "_" + date + ".XLS"))
                //            {
                //                System.Data.DataRow drFile = dt.NewRow();
                //                drFile["FILE_NAME"] = fi.Name;
                //                dt.Rows.Add(drFile);

                //            }
                //        }
                //        if (dt.Rows.Count > 0)
                //        {
                //            gvBankMailConfig.DataSource = dt;
                //            gvBankMailConfig.DataBind();
                //        }
                //        else
                //        {
                //            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('No Files for Selected Date...');", true);
                //        }
                //    }
                //    else
                //    {
                //        ObjSendBankMail.Write("NO PATH");
                //        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('No Path > (The Directory not exists)...');", true);
                //    }
                //}
            }
            catch (Exception ex)
            {
                ObjSendBankMail.Write(ex.ToString());
            }

        }
        protected void ddltxn_type_SelectedIndexChanged3(object sender, EventArgs e)
        {
            Clear();
            ObjSendBankMail.Report_Name(ddlReportName3, ddltxn_type3.SelectedItem.ToString());

        }
        protected void ddlReportName_SelectedIndexChanged3(object sender, EventArgs e)
        {
            enabledfalse();
            DataTable dt = ObjSendBankMail.BindBankDetails(ddltxn_type3.SelectedItem.Text, ddlReportName3.SelectedItem.Text);
            if (ddlReportName3.SelectedItem.ToString() != "")
            {
                //txtToMailAddress.Text = "";
                //txtCCMailAddress.Text = "";
                //txtSubject.Text = "";
                //txtbody.Text = "";
                //txtMailpath.Text = "";
                txtToMailAddress3.Text = dt.Rows[0][0].ToString();
                txtCCMailAddress3.Text = dt.Rows[0][1].ToString();
                txtSubject3.Text = dt.Rows[0][2].ToString();
                txtbody3.Text = dt.Rows[0][3].ToString();
                txtMailpath3.Text = dt.Rows[0][4].ToString();
            }
            else
            {
                //txtToMailAddress.Text = dt.Rows[0][0].ToString();
                //txtCCMailAddress.Text = dt.Rows[0][1].ToString();
                //txtSubject.Text = dt.Rows[0][2].ToString();
                //txtbody.Text = dt.Rows[0][3].ToString();
                //txtMailpath.Text = dt.Rows[0][4].ToString();
            }
        }
        //protected void ddlbankname_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    enabledfalse();
        //    DataTable dt = ObjSendBankMail.BindBankDetails(ddltxn_type.SelectedItem.Text, ddlReportName.SelectedItem.Text);
        //    if (ddlbankname.SelectedItem.ToString() == "---All---")
        //    {
        //        txtToMailAddress.Text = "";
        //        txtCCMailAddress.Text = "";
        //        txtSubject.Text = "";
        //        txtbody.Text = "";
        //        txtMailpath2.Text = "";
        //    }
        //    else
        //    {
        //        txtToMailAddress.Text = dt.Rows[0][0].ToString();
        //        txtCCMailAddress.Text = dt.Rows[0][1].ToString();
        //        txtSubject.Text = dt.Rows[0][2].ToString();
        //        txtbody.Text = dt.Rows[0][3].ToString();
        //        txtMailpath2.Text = dt.Rows[0][4].ToString();
        //    }
        //}
        private string createEmailBody(string reportname, string Fromdate, string Todate)
        {

            string body = string.Empty;
            //using streamreader for reading my htmltemplate   
            //if (ddlbankname.SelectedItem.ToString() != "---All---")
            //{
            using (StreamReader reader = new StreamReader((txtMailpath3.Text)))
            {

                body = reader.ReadToEnd();

            }
            // }

            //  body = body.Replace("{UserName}", Bankname); //replacing the required things  

            body = body.Replace("{message}", reportname);
            body = body.Replace("{fromdate}", Fromdate);

            body = body.Replace("{todate}", Todate);

            return body;

        }

        private string createEmailBody(string mbody, string reportname, string Fromdate, string Todate)
        {

            string body = mbody;

            //using streamreader for reading my htmltemplate   

            //using streamreader for reading my htmltemplate   

            using (StreamReader reader = new StreamReader(Server.MapPath("Images\\HtmlBody.htm")))
            {

                body = reader.ReadToEnd();

            }



            //  body = body.Replace("{UserName}", ""); //replacing the required things  

            body = body.Replace("{message}", mbody);
            body = body.Replace("{fromdate}", Fromdate);

            body = body.Replace("{todate}", Todate);

            return body;

        }

        protected void RowCommandHandler(Object sender, GridViewCommandEventArgs e)
        {

            int index = Convert.ToInt32(e.CommandArgument);
            GridViewRow row = gvBankMailConfig.Rows[index];
            int k = row.RowIndex;
            string text = row.Cells[1].Text;
        }

        public class SendMailLoop
        {

            public string FileName { get; set; }
            public string toMail { get; set; }
            public string fromMail { get; set; }
            public string pswd { get; set; }
            public string ccMail { get; set; }
            public string subjMail { get; set; }
            public string bodyMail { get; set; }
            public string RptName { get; set; }
            public string filePath { get; set; }
        }


        public DataTable GetMailDetails(string txnTypes, string RptName)
        {
            //List<string>
            DataTable dt = new DataTable();
            try
            {
                OracleDALAPI DAL = new OracleDALAPI();
                string inClause = string.Join(",", txnTypes.Select(t => "'" + t + "'"));
                String Qry = "";
                Qry = "SELECT * FROM RECON_MAIL_BANK_CONFIGURATION where TXN_TYPE ='" + txnTypes + "' and REPORT_NAME ='" + RptName + "'";
                //IN (" + txnTypes + ")";
                DAL.ReturnDataTable(Qry, CommandType.Text, dt, null);
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return dt;
        }


        protected void btnSendMail_Click(object sender, EventArgs e)
        {
            //string responseFromServer = string.Empty;
            ////string RetrunRes = "";

            //string s = "";
            //string ToEmail = "";
            //string ccEmail = "";
            //string Subject = "";
            //string MailBody = "";
            //string FromAdd = "";
            //string SmtpHost = "";
            //string FrmMailPswd = "";
            //int SmtpPort = 0;
            //string Rpt_Name = "";
            //DataTable dtMailLst = GetMailDetails(ddlReportName3.SelectedItem.Text, ddltxn_type3.SelectedItem.Text);

            //if (dtMailLst.Rows.Count > 0)
            //{
            //    foreach (DataRow dr in dtMailLst.Rows)
            //    {
            //        ToEmail = dr["TO_MAIL_ADDRESS"].ToString();
            //        ccEmail = dr["CC_MAIL_ADDRESS"].ToString();
            //        Subject = dr["SUBJECT"].ToString();
            //        MailBody = dr["MAILBODY"].ToString();
            //        FromAdd = dr["FROM_ADDRESS"].ToString();
            //        SmtpHost = dr["SMTP_HOST"].ToString();
            //        SmtpPort = Convert.ToInt32(dr["SMTP_PORT"]);
            //        FrmMailPswd = dr["SENDER_PASSWORD"].ToString();
            //        Rpt_Name = dr["REPORT_NAME"].ToString();

            //    }
            //}


            List<SendMailLoop> sendMailLoop = new List<SendMailLoop>();
            foreach (GridViewRow gvrow in gvBankMailConfig.Rows)
            {
                CheckBox chk = (CheckBox)gvrow.FindControl("cb_ind");
                if (chk.Checked == true)
                {
                    string str = gvrow.Cells[1].Text;
                    //string bankId = str.Substring(0, 4);
                    string rptName = string.Empty;
                    rptName = ddlReportName3.SelectedItem.Text;
                    sendMailLoop.Add(new SendMailLoop()
                    {
                        // BankId = bankId,
                        RptName = rptName,
                        FileName = str.Trim()
                    });
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Mail Sending Files...');", true);
                }
            }

            string[] RptName = sendMailLoop.Select(x => x.RptName).Distinct().ToArray();
            string[] filename = sendMailLoop.Select(x => x.FileName).Distinct().ToArray();
            DataTable dtMail = ObjSendBankMail.GetMailInfoDetails(ddlReportName3.SelectedItem.Text, ddltxn_type3.SelectedItem.Text);

            foreach (SendMailLoop sLoop in sendMailLoop)
            {
                //TO_MAIL_ADDRESS,CC_MAIL_ADDRESS,SUBJECT,MAILBODY,REPORT_NAME,BANK_CODE


                DataRow[] result = dtMail.Select("REPORT_NAME = '" + sLoop.RptName + "'");
                sLoop.toMail = result[0].ItemArray[0].ToString();
                sLoop.ccMail = result[0].ItemArray[1].ToString();
                sLoop.subjMail = result[0].ItemArray[2].ToString();
                sLoop.bodyMail = result[0].ItemArray[3].ToString();
                sLoop.RptName = result[0].ItemArray[4].ToString();
                //  sLoop.bankName = result[0].ItemArray[5].ToString();
                sLoop.filePath = result[0].ItemArray[5].ToString();
                sLoop.fromMail = result[0].ItemArray[6].ToString();
                sLoop.pswd = result[0].ItemArray[7].ToString();

                string body = string.Empty;
                string attach = string.Empty;
                string date = txtfiledate.Text;
                //  string SetVal = txtFsettlementvalue.Text;
                //if (ddltxn_type3.SelectedItem.ToString() == "POS" && txtFsettlementvalue.Text != "")
                // {
                // attach = sLoop.filePath + "\\" + SetVal + "\\" + sLoop.FileName;
                // }
                //  else
                //  {
                attach = sLoop.filePath + date + "\\" + ddltxn_type3.SelectedItem.Text + "\\" + sLoop.FileName;
                //}
                using (SmtpClient smtpClient = new SmtpClient())
                {
                    var basicCredential = new NetworkCredential(sLoop.fromMail, sLoop.pswd);
                    using (MailMessage message = new MailMessage())
                    {
                        body = createEmailBody(sLoop.bodyMail, sLoop.RptName, date, date);
                        MailAddress fromAddress = new MailAddress(sLoop.fromMail);
                        smtpClient.Host = "mail.cashlinkglobal.com";
                        //smtpClient.Host = "smtppro.zoho.com";
                        smtpClient.Port = 587;
                        smtpClient.UseDefaultCredentials = false;
                        smtpClient.Credentials = basicCredential;
                        smtpClient.EnableSsl = true;
                        message.From = fromAddress;
                        message.Subject = sLoop.subjMail;
                        // Set IsBodyHtml to true means you can send HTML email.                            
                        message.Body = body;
                        message.IsBodyHtml = true;
                        System.Net.Mail.Attachment attachment;
                        attachment = new System.Net.Mail.Attachment(attach);
                        message.Attachments.Add(attachment);
                        // message.Body = filede.Rows[0]["MAIL_BODY_CONTENT"].ToString();
                        string[] ToMuliId = sLoop.toMail.Split(',');
                        foreach (string ToEMailId in ToMuliId)
                        {
                            message.To.Add(new MailAddress(ToEMailId.Trim()));
                        }
                        string[] CCId = sLoop.ccMail.Split(',');
                        foreach (string CCEmail in CCId)
                        {
                            message.CC.Add(new MailAddress(CCEmail.Trim())); //Adding Multiple CC email Id  
                        }

                        smtpClient.Timeout = 100000;
                        try
                        {
                            //Write("MAILSEND START_2");
                            smtpClient.Send(message);
                            message.Dispose();  // Clean up the MailMessage object
                            smtpClient.Dispose(); // Clean up the SmtpClient object

                        }
                        catch (Exception ex)
                        {
                            ShowMsg(ex.Message);
                            //Write(ex.ToString());
                            //Error, could not send the message

                        }
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Mail Sended...');", true);
                    }
                }
            }



            foreach (SendMailLoop sLoop in sendMailLoop)
            {
                
            }
        }
        protected void gvBankMailConfig_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            List<SendMailLoop> sendMailLoop = new List<SendMailLoop>();
            int rowIndex = Convert.ToInt32(e.CommandArgument);
            string PathDetails = string.Empty;
            GridViewRow row = gvBankMailConfig.Rows[rowIndex];
            string FileName = gvBankMailConfig.Rows[rowIndex].Cells[1].Text;
            string rptName = ddlReportName3.SelectedItem.Text;
            string bankId = FileName.Substring(0, 4);
            sendMailLoop.Add(new SendMailLoop()
            {
                //BankId = bankId,
                RptName = rptName,
                FileName = FileName.Trim()
            });
            // string[] bankIds = sendMailLoop.Select(x => x.BankId).Distinct().ToArray();
            DataTable dtMail = ObjSendBankMail.GetMailInfoDetails(ddlReportName3.SelectedItem.Text, ddltxn_type3.SelectedItem.Text);
            string[] RptName = sendMailLoop.Select(x => x.RptName).Distinct().ToArray();
            foreach (SendMailLoop sLoop in sendMailLoop)
            {
                //TO_MAIL_ADDRESS,CC_MAIL_ADDRESS,SUBJECT,MAILBODY,REPORT_NAME,BANK_CODE


                DataRow[] result = dtMail.Select("REPORT_NAME = '" + sLoop.RptName + "'");
                sLoop.toMail = result[0].ItemArray[0].ToString();
                sLoop.ccMail = result[0].ItemArray[1].ToString();
                sLoop.subjMail = result[0].ItemArray[2].ToString();
                sLoop.bodyMail = result[0].ItemArray[3].ToString();
                sLoop.RptName = result[0].ItemArray[4].ToString();
                //sLoop.bankName = result[0].ItemArray[5].ToString();
                sLoop.filePath = result[0].ItemArray[5].ToString();
                PathDetails = sLoop.filePath;
            }
            string strPath = PathDetails + txtfiledate.Text + "\\" + ddltxn_type3.SelectedItem.Text;
            var fullpath = Path.Combine(strPath, FileName);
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
                Response.Flush();
                Response.End();
            }
            else
            {
                Response.Write("This file does not exist.");
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('This file does not exist...');", true);
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Downloading...');", true);
        }
        protected void ddlFinName_SelectedIndexChanged3(object sender, EventArgs e)
        {

        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string searchQuery = txtSearch.Text.Trim();
            bankStatus.REPORT_NAMES(ddlReportName1, searchQuery);
        }

        
        protected void gvBankMailConfig_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        public void filevalidate()
        {

        }

        //protected void FileGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        //{
        //    if (e.CommandName == "Select")
        //    {
        //        int index = Convert.ToInt32(e.CommandArgument);
        //        GridViewRow row = FileGridView.Rows[index];
        //        string fileName = row.Cells[0].Text; // Assuming the file name is in the first column

        //        // Modify this path as necessary
        //        string folderPath = @"C:\Reports";

        //        string filePath = Path.Combine(folderPath, fileName);

        //        // Check if the file exists before initiating the download
        //        if (File.Exists(filePath))
        //        {
        //            byte[] fileBytes = File.ReadAllBytes(filePath);
        //            string base64File = Convert.ToBase64String(fileBytes);
        //            string downloadUrl = "data:application/octet-stream;base64," + base64File;

        //            // Execute JavaScript to initiate the download
        //            ScriptManager.RegisterStartupScript(this, GetType(), "DownloadScript", "window.location.href = '" + downloadUrl + "';", true);
        //        }
        //        else
        //        {
        //            // Handle case where file does not exist
        //            Response.Write("File not found.");
        //        }
        //    }
        //}
        //protected void filegridview_rowcommand(object sender, gridviewcommandeventargs e)
        //{
        //    if (e.commandname == "select")
        //    {
        //        // retrieve the row index stored in the commandargument property.
        //        int index = convert.toint32(e.commandargument);

        //        // retrieve the row that contains the button clicked 
        //        // by the user from the rows collection.
        //        gridviewrow row = filegridview.rows[index];

        //        // now find the filename from this row and start the download process.
        //        string filename = row.cells[0].text; // adjust the cell index based on where the filename is bound.
        //        //string physicalpath = @"c:\reports\report1.xlsx";
        //        // string filepath = server.mappath(physicalpath + filename); // update the path as needed.
        //        string filepath = server.mappath("~/reports/report1.xlsx");
        //        fileinfo file = new fileinfo(filepath);
        //        response.clear();
        //        response.clearheaders();
        //        response.clearcontent();
        //        response.addheader("content-disposition", "attachment; filename=" + filename);
        //        response.addheader("content-type", "application/excel");
        //        response.contenttype = "application/vnd.xls";
        //        response.addheader("content-length", file.length.tostring());
        //        response.writefile(file.fullname);
        //        response.end();
        //    }
        //}
        //protected void FileGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        //{
        //    if (e.CommandName == "Select")
        //    {
        //        // Retrieve the row index stored in the CommandArgument property.
        //        int index = Convert.ToInt32(e.CommandArgument);

        //        // Retrieve the row that contains the button clicked 
        //        // by the user from the Rows collection.
        //        GridViewRow row = FileGridView.Rows[index];

        //        // Now find the FileName from this row and start the download process.
        //        string fileName = row.Cells[0].Text; // Adjust the cell index based on where the FileName is bound.
        //        //string physicalPath = @"C:\Reports\Report1.xlsx";
        //        // string filePath = Server.MapPath(physicalPath + fileName); // Update the path as needed.
        //        //Files\FileBrowse\Files\SRAPIBOT
        //        string filePath = Server.MapPath(@"Files\FileBrowse\Files\SRAPIBOT\");
        //        FileInfo file = new FileInfo(filePath);
        //        Response.Clear();
        //        Response.ClearHeaders();
        //        Response.ClearContent();
        //        Response.AddHeader("content-disposition", "attachment; filename=" + fileName);
        //        Response.AddHeader("Content-Type", "application/Excel");
        //        Response.ContentType = "application/vnd.xls";
        //        Response.AddHeader("Content-Length", file.Length.ToString());
        //        Response.WriteFile(file.FullName);
        //        Response.End();
        //    }
        //}
        // protected void FileGridView_RowCommand(object sender, GridViewCommandEventArgs e)
        //{
        //    int rowIndex = Convert.ToInt32(e.CommandArgument);
        //    GridViewRow row = FileGridView.Rows[rowIndex];

        //    if (e.CommandName == "UploadFile")
        //    {
        //        FileUpload fileUploadControl = (FileUpload)row.FindControl("FileUploadControl");

        //        if (fileUploadControl.HasFile)
        //        {
        //            // Define the server path where the file should be saved
        //            string serverPath = Server.MapPath(@"Files\FileBrowse\Files\SRAPIBOT\");
        //            string fileName = Path.GetFileName(fileUploadControl.PostedFile.FileName);

        //            // Ensure the directory exists
        //            if (!Directory.Exists(serverPath))
        //            {
        //                Directory.CreateDirectory(serverPath);
        //            }

        //            // Save the file to the server path
        //            fileUploadControl.PostedFile.SaveAs(Path.Combine(serverPath, fileName));

        //            // Provide feedback to the user (optional)
        //            Response.Write("File uploaded successfully!");
        //        }
        //        else
        //        {
        //            Response.Write("Please select a file to upload.");
        //        }
        //    }
        //    else if (e.CommandName == "DownloadFile")
        //    {
        //        // Define the server path where the file is stored
        //        string serverPath = Server.MapPath(@"Files\FileBrowse\Files\SRAPIBOT\");
        //        string fileName = row.Cells[0].Text;  // Replace with the actual file name

        //        string filePath = Path.Combine(serverPath, fileName);

        //        if (File.Exists(filePath))
        //        {
        //            Response.Clear();
        //            Response.ContentType = "application/octet-stream";
        //            Response.AppendHeader("Content-Disposition", "attachment; filename=" + fileName);
        //            Response.TransmitFile(filePath);
        //            Response.End();
        //        }
        //        else
        //        {
        //            Response.Write("File not found.");
        //        }
        //    }
        //}




    }

    public class FileItem
    {
        public string FileName { get; set; }
    }
}