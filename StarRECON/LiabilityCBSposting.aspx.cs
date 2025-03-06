using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Web;
using Recon_Reports;
using Microsoft.Reporting.WebForms;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using iTextSharp.text.pdf;
using System.Text;
using System.Reflection;
using System.Runtime.InteropServices;
using Excell = Microsoft.Office.Interop.Excel;
using System.Globalization;
using System.Threading;
using Recon_Configuration;
using ClosedXML.Excel;
using System.Web.Services;
using System.Web.Script.Services;
using System.Net;
using System.Xml;
using Newtonsoft.Json;

namespace StarRECON
{
    public partial class LiabilityCBSposting : System.Web.UI.Page
    {

        BL_LiabilityCBSposting ObjLiabilityCBSposting = new BL_LiabilityCBSposting();
        RECON_CBS_POSTING_API ObjCbsPosting = new RECON_CBS_POSTING_API();
        string Msg = string.Empty;
        string PageName = "Liability CBS Posting Page";
        string AlertMsg = string.Empty;
        string responseContentt = string.Empty;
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
                    DisableControl1();
                    DisableControl2();
                    if (Session["MODE"].ToString() == "C")
                    {
                        ddlProductName.Enabled = false;
                        DisableControl1();
                        EnableControl2();
                        btnDe_Authorize.Visible = true;
                        //DisableControl2();
                        //ObjCbsPosting.gridPopulateFileGenn(GridViewFileGenn);
                    }
                    else if (Session["MODE"].ToString() == "M")
                    {
                        DisableControl2();
                    }
                    else if (Session["MODE"].ToString() == "D")
                    {
                        // ObjCbsPosting.gridPopulateFileGenn(GridViewFileGenn);
                        EnableControl2();//For Check Testing Purpose
                    }
                }
                else
                {
                    RemoveCommasFromTextBoxes(this.Page.Controls);
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjLiabilityCBSposting.Write("Liability Posting Screen:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }

        }

        private void RemoveCommasFromTextBoxes(ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                // Check if the control is a TextBox
                TextBox textBox = control as TextBox;
                if (textBox != null) // Proceed if it's a TextBox
                {
                    // Remove commas from the TextBox value
                    textBox.Text = textBox.Text.Replace(",", "");
                }

                // If there are nested controls (like inside a panel, etc.), recurse
                if (control.HasControls())
                {
                    RemoveCommasFromTextBoxes(control.Controls);
                }
            }
        }


        protected void ddlProductName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlProductName.SelectedItem.Text == "N_NEFT")
            {
                if (Session["MODE"].ToString() == "D" || Session["MODE"].ToString() == "M")
                {
                    EnableControl();
                }
                ObjCbsPosting.BindDebitGL(ddlDebitGL1, Session["FinId"].ToString(), PageName, ddlProductName.SelectedItem.Text);
            }

        }
        protected void ddlProductName_Checker_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObjCbsPosting.BindDebitGL(ddlDebitGL1, Session["FinId"].ToString(), PageName, ddlProname2.SelectedItem.Text);
        }

        private void EnableControl()
        {
            ddlDebitGL.Enabled = true;
            ddlIssAcq.Enabled = true;
            txtStartTxnDate.Enabled = true;
            txtDeviceType.Enabled = true;
            txtRefNUm.Enabled = true;
            txtAccNO.Enabled = true;
            TxtIfscCode.Enabled = true;
            btnFilterSearch.Visible = true;
        }
        private void EnableControl2()
        {
            txtifsc2.Enabled = true;
            txtAcNo2.Enabled = true;
            txtRef2.Enabled = true;
            txtDevice2.Enabled = true;
            ddlAcIs2.Enabled = true;
            txtValudate2.Enabled = true;
            ddlDebitGl2.Enabled = true;
            ddlProname2.Enabled = true;
        }
        private void DisableControl1()
        {

            ddlDebitGL.Enabled = false;
            ddlIssAcq.Enabled = false;
            txtStartTxnDate.Enabled = false;
            txtDeviceType.Enabled = false;
            txtRefNUm.Enabled = false;
            txtAccNO.Enabled = false;
            TxtIfscCode.Enabled = false;
            btnFilterSearch.Visible = false;
        }

        private void DisableControl2()
        {
            txtifsc2.Enabled = false;
            txtAcNo2.Enabled = false;
            txtRef2.Enabled = false;
            txtDevice2.Enabled = false;
            ddlAcIs2.Enabled = false;
            txtValudate2.Enabled = false;
            ddlDebitGl2.Enabled = false;
            ddlProname2.Enabled = false;
        }
        protected void btnCbsPosting_Click(object sender, EventArgs e)
        {
            if (btnCbsPosting.Text == "Authorize")
            {
                string strMsg = "";
                foreach (GridViewRow row in GridSearch.Rows)
                {
                    CheckBox chkSelect = (CheckBox)row.FindControl("chkRow1");

                    if (chkSelect != null && chkSelect.Checked)
                    {
                        string txnUniqueID = ((Label)row.FindControl("lblTxnUniqueID")).Text;
                        string valueDate1 = ((Label)row.FindControl("lblValueDate")).Text;
                        //DateTime date = DateTime.ParseExact(valueDate1, "yyyyMMdd", CultureInfo.InvariantCulture);
                        //string valueDate = date.ToString("dd-MMM-yy", CultureInfo.InvariantCulture).ToUpper();

                        string debitCredit = ((Label)row.FindControl("lblDebitCredit")).Text;
                        string txnDate1 = ((Label)row.FindControl("lblTxnDate")).Text;
                        //DateTime date1 = DateTime.ParseExact(txnDate1, "yyyyMMdd", CultureInfo.InvariantCulture);
                        //string txnDate = date.ToString("dd-MMM-yy", CultureInfo.InvariantCulture).ToUpper();

                        string product = ((Label)row.FindControl("lblProduct")).Text;
                        string refNum = ((Label)row.FindControl("lblRefNum")).Text;
                        string amountSource = ((Label)row.FindControl("lblAmountSource")).Text;
                        string acNum1 = ((Label)row.FindControl("lblAcNum1")).Text;
                        string acNum2 = ((Label)row.FindControl("lblAcNum2")).Text;
                        strMsg = ObjCbsPosting.GridCBSPostingAuthorizeAdd(txnUniqueID, valueDate1, debitCredit, txnDate1, product, refNum, amountSource, acNum1, acNum2, "Authorized", "Update");

                    }
                }
                ObjCbsPosting.gridPopulateFileGen(GridSearch, "F2", "", HttpContext.Current.Session["Txndate"].ToString(), HttpContext.Current.Session["Refnum"].ToString(), HttpContext.Current.Session["AccountNo"].ToString(), HttpContext.Current.Session["ProductType"].ToString(), "", HttpContext.Current.Session["IFSC_Code"].ToString(), "");

            }
            else if (btnCbsPosting.Text == "CBS Posting")
            {
                string strMsg = "";
                foreach (GridViewRow row in GridSearch.Rows)
                {
                    CheckBox chkSelect = (CheckBox)row.FindControl("chkRow1");

                    if (chkSelect != null && chkSelect.Checked)
                    {
                        string txnUniqueID = ((Label)row.FindControl("lblTxnUniqueID")).Text;
                        string valueDate1 = ((Label)row.FindControl("lblValueDate")).Text;
                        DateTime date = DateTime.ParseExact(valueDate1, "yyyyMMdd", CultureInfo.InvariantCulture);
                        string valueDate = date.ToString("dd-MMM-yy", CultureInfo.InvariantCulture).ToUpper();

                        string debitCredit = ((Label)row.FindControl("lblDebitCredit")).Text;
                        string txnDate1 = ((Label)row.FindControl("lblTxnDate")).Text;
                        DateTime date1 = DateTime.ParseExact(txnDate1, "yyyyMMdd", CultureInfo.InvariantCulture);
                        string txnDate = date.ToString("dd-MMM-yy", CultureInfo.InvariantCulture).ToUpper();

                        string product = ((Label)row.FindControl("lblProduct")).Text;
                        string refNum = ((Label)row.FindControl("lblRefNum")).Text;
                        string amountSource = ((Label)row.FindControl("lblAmountSource")).Text;
                        string acNum1 = ((Label)row.FindControl("lblAcNum1")).Text;
                        string acNum2 = ((Label)row.FindControl("lblAcNum2")).Text;
                        strMsg = ObjCbsPosting.GridCBSPostingAuthorizeAdd(txnUniqueID, valueDate, debitCredit, txnDate, product, refNum, amountSource, acNum1, acNum2, "TO Be Authorize", "Insert");

                    }
                }
                ObjCbsPosting.gridPopulateFileGen(GridSearch, "F2", "", HttpContext.Current.Session["Txndate"].ToString(), HttpContext.Current.Session["Refnum"].ToString(), HttpContext.Current.Session["AccountNo"].ToString(), HttpContext.Current.Session["ProductType"].ToString(), "", HttpContext.Current.Session["IFSC_Code"].ToString(), "");

            }


        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string Mode = "M";
            if (Mode == "M")
            {
                //Session["Mode"].ToString() == "D" || Session["Mode"].ToString() == "M"
                DataTable dt = new DataTable();
                dt = ObjCbsPosting.gridPopulateFileGen(GridSearch, "F2", "", txtStartTxnDate.Text, txtRefNUm.Text, txtAccNO.Text, ddlProductName.SelectedItem.Text, "", TxtIfscCode.Text, "");
            }
            if (Mode == "C")
            {
                //Session["Mode"].ToString() == "C"
                btnDe_Authorize.Visible = true;
                btnCbsPosting.Text = "Authorize";
                DataTable dt = new DataTable();
                dt = ObjCbsPosting.gridPopulateFileGenn(GridSearch, "F2", "", txtStartTxnDate.Text, txtRefNUm.Text, txtAccNO.Text, ddlProductName.SelectedItem.Text, "", TxtIfscCode.Text, "");
            }
        }
        protected void btnDe_Authorize_Click(object sender, EventArgs e)
        {
            string Mode = "C";
            if (Mode == "C")
            {
                string strMsg = "";
                foreach (GridViewRow row in GridSearch.Rows)
                {
                    CheckBox chkSelect = (CheckBox)row.FindControl("chkRow1");

                    if (chkSelect != null && chkSelect.Checked)
                    {
                        string txnUniqueID = ((Label)row.FindControl("lblTxnUniqueID")).Text;
                        string valueDate = ((Label)row.FindControl("lblValueDate")).Text;
                        string debitCredit = ((Label)row.FindControl("lblDebitCredit")).Text;
                        string txnDate = ((Label)row.FindControl("lblTxnDate")).Text;
                        string product = ((Label)row.FindControl("lblProduct")).Text;
                        string refNum = ((Label)row.FindControl("lblRefNum")).Text;
                        string amountSource = ((Label)row.FindControl("lblAmountSource")).Text;
                        string acNum1 = ((Label)row.FindControl("lblAcNum1")).Text;
                        string acNum2 = ((Label)row.FindControl("lblAcNum2")).Text;
                        strMsg = ObjCbsPosting.GridCBSPostingAuthorizeAdd(txnUniqueID, valueDate, debitCredit, txnDate, product, refNum, amountSource, acNum1, acNum2, "TO Be Authorize", "Delete");

                    }
                }
                ObjCbsPosting.gridPopulateFileGenn(GridSearch, "F2", "", txtStartTxnDate.Text, txtRefNUm.Text, txtAccNO.Text, ddlProductName.SelectedItem.Text, "", TxtIfscCode.Text, "");
            }
        }

        protected void btnSearch_Checker_Click(object sender, EventArgs e)
        {
            string Mode = "C";
            if (Mode == "D" || Mode == "C")
            {
                //Session["Mode"].ToString() == "D"
                DataTable dt = new DataTable();
                dt = ObjCbsPosting.AuthorizedTxns(GridViewFileGenn, "F2", "", txtValudate2.Text, txtRef2.Text, txtAcNo2.Text, ddlProname2.SelectedItem.Text, "", txtifsc2.Text, "");

            }
        }
        protected void btnDownload_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            try
            {
                ObjLiabilityCBSposting.Write("btnExport_Click event is clicked");

                if (Session["Mode"].ToString() == "C")
                {

                    //  dt = ObjLiabilityCBSposting.gridPopulatedt(GridSearch, Session["FinId"].ToString(), Session["AcqIss_Flag"].ToString(), Session["Txndate"].ToString(), Session["Refnum"].ToString(), Session["AccountNo"].ToString(), Session["ProductType"].ToString(), Session["DebitGL"].ToString(), Session["IFSC_Code"].ToString());
                    ExportExcel(dt, Session["ProductType"].ToString());

                }

                if (Session["Mode"].ToString() == "M")
                {

                    //  dt = ObjLiabilityCBSposting.gridPopulatedt(GridSearch, Session["FinId"].ToString(), Session["AcqIss_Flag"].ToString(), Session["Txndate"].ToString(), Session["Refnum"].ToString(), Session["AccountNo"].ToString(), Session["ProductType"].ToString(), Session["DebitGL"].ToString(), Session["IFSC_Code"].ToString());
                    ExportExcel(dt, Session["ProductType"].ToString());

                }

                if (Session["Mode"].ToString() == "D")
                {

                    //  dt = ObjLiabilityCBSposting.gridPopulatedt(GridSearch, Session["FinId"].ToString(), Session["AcqIss_Flag"].ToString(), Session["Txndate"].ToString(), Session["Refnum"].ToString(), Session["AccountNo"].ToString(), Session["ProductType"].ToString(), Session["DebitGL"].ToString(), Session["IFSC_Code"].ToString());
                    ExportExcel(dt, Session["ProductType"].ToString());

                }
            }
            catch (Exception ex)
            {
                ObjLiabilityCBSposting.Write("Exception in CBS POSting Page event : " + ex.Message.ToString());
            }
            finally
            {
                // Response.End();
            }
        }

        protected void BtnFileGenration_Click(object sender, EventArgs e)
        {
            // Create a StringBuilder to store the GEFU file content
            StringBuilder gefuContent = new StringBuilder();
            string filePath = Server.MapPath("~/GeneratedFiles/GEFU_File.txt");
            string fldLength = "";
            XmlDocument XMLDom = new XmlDocument();

            // Start the body of the file
            foreach (GridViewRow row in GridViewFileGenn.Rows)
            {
                // Find the checkbox in the row
                CheckBox chkRow = (CheckBox)row.FindControl("chkRow1");

                // Check if the checkbox is selected
                if (chkRow != null && chkRow.Checked)
                {
                    // Prepare each field in the row and apply the required length, default values, and formatting
                    XMLDom.Load(HttpContext.Current.Request.PhysicalApplicationPath + "XmlFiles/NEFT_GEFU_GEN.xml");
                    fldLength = XMLDom.SelectSingleNode("CONFIGURATION/HEADER_MESSAGE/VALIDLENGTH").InnerText.ToString();
                    string[] Header_split = fldLength.Split(',');
                    // rec_type (Default value: 2)
                    string rec_type = "2".PadRight(1);

                    // typ_txn (2 - Valid txn types: 01, 02, 03)
                    string typ_txn = "01"; // Example: CASA

                    // cod_acct_no (16 for CASA, 10 for GL; API expects 13 for GL)
                    string cod_acct_no = "1234567890123456"; // Example

                    // cod_cc_brn (Default value: 09999)
                    string cod_cc_brn = "09999".PadRight(5);

                    // cod_txn (Transaction types: 1408, 1008, 1460, 1060, 1084)
                    string cod_txn = "1408"; // Example

                    // dat_txn (Transaction date in YYYYMMDD)
                    string dat_txn = DateTime.Now.ToString("yyyyMMdd");

                    // cod_drcr (D or C)
                    string cod_drcr = "D"; // Example: Debit

                    // dat_value (Value date in YYYYMMDD)
                    string dat_value = DateTime.Now.ToString("yyyyMMdd");

                    // txn_currency (Leave blank)
                    string txn_currency = "".PadRight(5);

                    // amt_txn_lcy (Amount with decimals, e.g., 1001.10 -> 100010)
                    string amt_txn_lcy = (1001.10m * 100).ToString("00000000000000");

                    // amt_txn_tcy (Amount with decimals, e.g., 1001.10 -> 100010)
                    string amt_txn_tcy = (1001.10m * 100).ToString("00000000000000");

                    // conv_rate (Leave blank)
                    string conv_rate = "".PadRight(8);

                    // reference_no (POSAQ"DDMM")
                    string reference_no = "POSAQ" + DateTime.Now.ToString("ddMM");

                    // ref_doc_no (POSAQ"DDMM")
                    string ref_doc_no = "POSAQ" + DateTime.Now.ToString("ddMM");

                    // txt_txn_desc (e.g., Merchant settlement TRXN followed by DDMM of transaction date)
                    string txt_txn_desc = "Merchant settlement TRXN " + DateTime.Now.ToString("ddMM");

                    // benef_ic (Leave blank)
                    string benef_ic = "".PadRight(16);

                    // benef_name (Leave blank)
                    string benef_name = "".PadRight(120);

                    // benef_add1, benef_add2, benef_add3 (Leave blank)
                    string benef_add1 = "".PadRight(35);
                    string benef_add2 = "".PadRight(35);
                    string benef_add3 = "".PadRight(35);

                    // benef_city, benef_state, benef_cntry, benef_zip (Leave blank)
                    string benef_city = "".PadRight(35);
                    string benef_state = "".PadRight(35);
                    string benef_cntry = "".PadRight(35);
                    string benef_zip = "".PadRight(35);

                    // flg_option (30)
                    string flg_option = "30".PadRight(2);

                    // cod_issuer (Leave blank)
                    string cod_issuer = "".PadRight(5);

                    // cod_pay_brn (Leave blank)
                    string cod_pay_brn = "".PadRight(4);

                    // flg_fdt (Default: N)
                    string flg_fdt = "N".PadRight(1);

                    // cod_mis_code (Leave blank)
                    string cod_mis_code = "".PadRight(16);

                    // Combine all fields for the body of the GEFU file
                    string bodyLine = rec_type + typ_txn + cod_acct_no + cod_cc_brn + cod_txn + dat_txn + cod_drcr + dat_value +
                                      txn_currency + amt_txn_lcy + amt_txn_tcy + conv_rate + reference_no + ref_doc_no + txt_txn_desc +
                                      benef_ic + benef_name + benef_add1 + benef_add2 + benef_add3 + benef_city + benef_state + benef_cntry +
                                      benef_zip + flg_option + cod_issuer + cod_pay_brn + flg_fdt + cod_mis_code + fldLength;

                    // Append the line to the GEFU content
                    gefuContent.AppendLine(bodyLine);

                    System.IO.File.WriteAllText(filePath, gefuContent.ToString());
                }
            }

            // Footer Section
            // rec_type (Default value: 3)
            string footer_rec_type = "3".PadRight(1);

            // no_of_dr (Count of Debit transactions)
            string no_of_dr = "1".PadLeft(9, '0'); // Example count

            // amt_dr (Total Debit amount)
            string amt_dr = (1001.10m * 100).ToString("000000000000000");

            // no_of_cr (Count of Credit transactions)
            string no_of_cr = "0".PadLeft(9, '0'); // Example count

            // amt_cr (Total Credit amount)
            string amt_cr = "0".PadLeft(15, '0'); // Example amount

            // Create the footer line
            string footerLine = footer_rec_type + no_of_dr + amt_dr + no_of_cr + amt_cr;

            // Append the footer to the GEFU content
            gefuContent.AppendLine(footerLine);

            // Save the GEFU file

            System.IO.File.WriteAllText(filePath, gefuContent.ToString());

            // Provide a download link or message
            //lblMessage.Text = "GEFU file generated successfully. <a href='/GeneratedFiles/GEFU_File.txt'>Download File</a>";
        }


        private void AddElementWithLength(XmlDocument doc, XmlElement parentElement, string elementName, string innerText, string length)
        {
            XmlElement element = doc.CreateElement(elementName);
            element.SetAttribute("length", length);
            element.InnerText = innerText.PadRight(int.Parse(length), ' '); // Ensure the text length matches
            parentElement.AppendChild(element);
        }

        private void ExportExcel(DataTable dt, string ReportName)
        {
            try
            {
                DataTable dt1 = new DataTable();

                dt1 = dt;

                HttpResponse response = HttpContext.Current.Response;
                using (XLWorkbook wb = new XLWorkbook())
                {
                    if (dt1.Rows.Count > 0)
                    {

                        wb.Worksheets.Add(dt1, ReportName);

                    }
                    string ReportFileName = ReportName + ".xlsx";
                    Response.Clear();
                    Response.Buffer = true;
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", "attachment;filename=" + ReportFileName);
                    HttpCookie MyCookie = new HttpCookie("DownloadTokenRpt");
                    DateTime now = DateTime.Now;
                    MyCookie.Value = now.ToString();
                    MyCookie.Expires = now.AddHours(1);
                    MyCookie.HttpOnly = false;
                    Response.Cookies.Add(MyCookie);
                    using (MemoryStream MyMemoryStream = new MemoryStream())
                    {
                        try
                        {
                            wb.SaveAs(MyMemoryStream);
                            MyMemoryStream.WriteTo(Response.OutputStream);
                            Response.Flush();
                            // Response.End();  -- to avoid System.Threading.ThreadAbortException
                            Response.SuppressContent = true;
                            HttpContext.Current.ApplicationInstance.CompleteRequest();
                        }
                        catch (Exception ex1)
                        {
                            ObjLiabilityCBSposting.Write("Exception in Reports page on button Export click event : " + ex1.Message.ToString());
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                ObjLiabilityCBSposting.Write("Exception in CBS POsting screen excel Download : " + ex.Message.ToString());
            }
            finally
            {
                //Response.End();
            }

        }




        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }

        protected void btnStatus_Click(object sender, EventArgs e)
        {

            try
            {
                GetStatusApiRes();
            }
            catch (Exception Ex)
            {
                ObjLiabilityCBSposting.Write("Exception in CBS POSting Page event : " + Ex.Message.ToString());
            }
        }


        public string GetStatusApiRes()
        {
            string UploadFilePath = string.Empty;
            string devicetype = string.Empty;
            string responseFromServer = string.Empty;
            //string refnum = hdnGLUnique.Value.TrimEnd(',');
            //string[] refnumArray = refnum.Split(',');
            var requestData = new
            {
                //UploadFilePath = refnumArray
                //,
                //devicetype=Session["ProductType"].ToString()
            };

            string apiUrlRequest = "http://localhost:65210/LiabilityCBSposting.aspx/GetStatusApi";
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
        public static string GetStatusApi(string[] items)
        {
            BL_LiabilityCBSposting ObjLiabilityCBSposting = new BL_LiabilityCBSposting();
            string RetMsg = "";
            for (int i = 0; i < items.Length; i++)
            {
                //RetMsg = "completed";
                RetMsg = ObjLiabilityCBSposting.checkstatement(items[i]);

            }

            return RetMsg;

        }


        protected void BtnFileupload_Click(object sender, EventArgs e)
        {
            string strMsg = "";
            if (fileUpload.HasFile)
            {
                string fileExtension = Path.GetExtension(fileUpload.FileName).ToLower();
                if (fileExtension == ".xlsx" || fileExtension == ".xls")
                {
                    try
                    {
                        string filePath = Server.MapPath("~/GeneratedFiles/") + fileUpload.FileName;
                        fileUpload.SaveAs(filePath);
                        using (var workbook = new XLWorkbook(filePath))
                        {
                            var worksheet = workbook.Worksheet(1);
                            int rowCount = worksheet.RowsUsed().Count();
                            for (int row = 2; row <= rowCount; row++)
                            {
                                string refNum = worksheet.Cell(row, 1).GetValue<string>();
                                string amountSource = worksheet.Cell(row, 2).GetValue<string>();
                                string acNum1 = worksheet.Cell(row, 3).GetValue<string>();
                                string statusFromCBS = worksheet.Cell(row, 4).GetValue<string>();
                                string statusFromNPCI = worksheet.Cell(row, 5).GetValue<string>();
                                strMsg = ObjCbsPosting.UploadExcelFiles(refNum, amountSource, acNum1, statusFromCBS, statusFromNPCI);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Handle any errors that occur
                        Response.Write("Error: " + ex.Message);
                    }
                }


            }
        }




        NEFT_API_CBS_POSTING InitiateDigiIFTRequest = new NEFT_API_CBS_POSTING();




        private string GenerateConversationID(string appId)
        {
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            Random rand = new Random();
            string randomNumber = rand.Next(10000, 99999).ToString();
            return appId + timestamp + randomNumber;
        }
        private string GenerateExternalReferenceId()
        {
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            Random rand = new Random();
            string randomNumber = rand.Next(10000, 99999).ToString();
            return timestamp + randomNumber;
        }
        BL_Config_KeyField obj = new BL_Config_KeyField();
        string responseContentToken = "";

        protected void btnApiTokenCall_Click(object sender, EventArgs e)
        {
            string tokenUrl = "https://10.107.10.207:9443/oauth2/token";
            string postData = "grant_type=client_credentials";
            string username = "VQfnljWC4flffWcO1_jfrapTssga";
            string password = "JoLcEafaifIGOaGw1Lm6_eZNjNwa";
            string authValue = Convert.ToBase64String(Encoding.ASCII.GetBytes(username + ":" + password));
            BL_Config_KeyField obj = new BL_Config_KeyField();

            // Ensure LogFileName exists in the session
            if (Session["LogFileName"] == null)
            {
                obj.Write("Error: Session LogFileName is null.", "default_log.txt");
                return;
            }

            try
            {
                // Set TLS 1.2 as the security protocol (numeric equivalent of TLS 1.2)
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; // TLS 1.2

                // Bypass SSL certificate validation (used for untrusted or self-signed certificates)
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

                // Create the HTTP request to get the token
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(tokenUrl);
                request.Method = "POST";
                request.ContentType = "application/x-www-form-urlencoded";
                request.Headers["Authorization"] = "Basic " + authValue;

                // Write POST data to the request stream
                using (StreamWriter writer = new StreamWriter(request.GetRequestStream()))
                {
                    writer.Write(postData);
                }

                // Get the response from the server
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    responseContentToken = reader.ReadToEnd();

                    // Log the response
                    obj.Write("API RESPONSE: " + responseContentToken, Session["LogFileName"].ToString());
                }
            }
            catch (WebException ex)
            {
                string errorResponse = string.Empty;

                // If there is a response with the exception, read it
                if (ex.Response != null)
                {
                    using (StreamReader reader = new StreamReader(ex.Response.GetResponseStream()))
                    {
                        errorResponse = reader.ReadToEnd();
                    }
                }

                // Log WebException details
                obj.Write("API RESPONSE: " + ex.Message, Session["LogFileName"].ToString());
                obj.Write("Error Response: " + errorResponse, Session["LogFileName"].ToString());
            }
            catch (Exception ex)
            {
                // Log any unexpected errors
                obj.Write("Unexpected Error: " + ex.Message, Session["LogFileName"].ToString());
            }

        }

        protected void btnApiIntCall_Click(object sender, EventArgs e)
        {

            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;


            string appId = "EQT";
            string conID = GenerateConversationID(appId);
            string exRefID = GenerateExternalReferenceId();
            string chanlID = "RCN";
            string remarks = "NEFT PROCESS CBS POSTING";
            string BalReq = "N";
            string apiUrl = "https://apibanking-uat.equitasbank.com/ift/v1.0.0/create";
            string bearerToken = responseContentToken;


            var requestObj = new
            {
                initiateDigiIFTReq = new
                {
                    msgHdr = new
                    {
                        channelID = chanlID,
                        transactionType = "details",
                        transactionSubType = "MADP",
                        conversationID = conID,
                        externalReferenceId = exRefID,
                        isAsync = false,
                        authInfo = new
                        {
                            branchID = "9999",
                            userID = "DIGIUSER",
                            token = "As1E4dhUj7H46"
                        }
                    },
                    msgBdy = new
                    {
                        fromAccountBranch = "3074",
                        preventiveFRMReq = new
                        {
                            channel = "IB",
                            eventType = "ft"
                        },
                        fromAccount = "107500006",
                        fromAccountCCY = 1,
                        toAccount = "107500005",
                        toAccountCCY = 1,
                        txnAmount = 7300,
                        txnType = 6,
                        glReferenceNo = "70000279",
                        toAccountBranch = "3074",
                        narrative = remarks,
                        balanceRequired = BalReq
                    }
                }
            };

            string requestBody = JsonConvert.SerializeObject(requestObj);

            try
            {

                HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(apiUrl);
                webRequest.Method = "POST";
                webRequest.ContentType = "application/json";
                webRequest.Headers["Authorization"] = "Bearer " + bearerToken;


                webRequest.Timeout = 60000;
                webRequest.ReadWriteTimeout = 60000;


                using (StreamWriter writer = new StreamWriter(webRequest.GetRequestStream()))
                {
                    writer.Write(requestBody);
                }
                if (Session["LogFileName"] != null)
                {
                    obj.Write("API REQUEST BODY: " + requestBody, Session["LogFileName"].ToString());
                }
                using (HttpWebResponse response = (HttpWebResponse)webRequest.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseContent = reader.ReadToEnd();
                    if (Session["LogFileName"] != null)
                    {
                        obj.Write("API RESPONSE: " + responseContent, Session["LogFileName"].ToString());
                    }
                }
            }
            catch (WebException ex)
            {
                string errorResponse = string.Empty;
                if (ex.Response != null)
                {
                    using (StreamReader reader = new StreamReader(ex.Response.GetResponseStream()))
                    {
                        errorResponse = reader.ReadToEnd();
                    }
                }
                if (Session["LogFileName"] != null)
                {
                    obj.Write("API CATCH ERROR: " + ex.Message, Session["LogFileName"].ToString());
                    obj.Write("Error Response: " + errorResponse, Session["LogFileName"].ToString());
                }
            }
            catch (Exception ex)
            {
                string errorMessage = "Unexpected Error: " + ex.Message;
                string stackTrace = "Stack Trace: " + ex.StackTrace;
                if (Session["LogFileName"] != null)
                {
                    obj.Write(errorMessage, Session["LogFileName"].ToString());
                    obj.Write(stackTrace, Session["LogFileName"].ToString());
                }

            }

        }

        protected void btnApiCall_Click(object sender, EventArgs e)
        {
            string appId = "EQT";
            string conID = GenerateConversationID(appId);
            string exRefID = GenerateExternalReferenceId();
            string chanlID = "RCN";
            string remarks = "NEFT PROCESS CBS POSTING";
            string BalReq = "N";

            string tokenUrl = "https://10.107.10.207:9443/oauth2/token";
            //string tokenUrl = "http://127.0.0.1:5000/oauth2/token";
            string postData = "grant_type=client_credentials";

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(tokenUrl);
            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";

            string username = "VQfnljWC4flffWcO1_jfrapTssga";
            string password = "JoLcEafaifIGOaGw1Lm6_eZNjNwa";
            string authValue = Convert.ToBase64String(Encoding.ASCII.GetBytes(username + ":" + password));
            request.Headers["Authorization"] = "Basic " + authValue;

            using (StreamWriter writer = new StreamWriter(request.GetRequestStream()))
            {
                writer.Write(postData);
                obj.Write("API RESPONSE:" + postData.ToString(), Session["LogFileName"].ToString());
            }
            try
            {
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    responseContentt = reader.ReadToEnd();
                    obj.Write("API RESPONSE:" + responseContentt.ToString(), Session["LogFileName"].ToString());
                    //Response.Write("Token: " + responseContentt);
                }
            }
            catch (WebException ex)
            {
                using (StreamReader reader = new StreamReader(ex.Response.GetResponseStream()))
                {
                    string errorResponse = reader.ReadToEnd();
                    obj.Write("API RESPONSE:" + ex.Message.ToString(), Session["LogFileName"].ToString());
                    //Response.Write("Error: " + errorResponse);
                }
            }

            string apiUrl = "https://apibanking-uat.equitasbank.com/ift/v1.0.0/create";
            //string apiUrl = "http://127.0.0.1:5000/ift/v1.0.0/create";
            string bearerToken = responseContentt;




            var requestObj = new
            {
                initiateDigiIFTReq = new
                {
                    msgHdr = new
                    {
                        channelID = chanlID,
                        transactionType = "details",
                        transactionSubType = "MADP",
                        conversationID = conID,
                        externalReferenceId = exRefID,
                        isAsync = false,
                        authInfo = new
                        {
                            branchID = "9999",
                            userID = "DIGIUSER",
                            token = "As1E4dhUj7H46"
                        }
                    },
                    msgBdy = new
                    {
                        fromAccountBranch = "3074",
                        preventiveFRMReq = new
                        {
                            channel = "IB",
                            eventType = "ft"
                        },
                        fromAccount = "107500006",
                        fromAccountCCY = 1,
                        toAccount = "107500005",
                        toAccountCCY = 1,
                        txnAmount = 7300,
                        txnType = 6,
                        glReferenceNo = "70000279",
                        toAccountBranch = "3074",
                        narrative = remarks,
                        balanceRequired = BalReq
                    }
                }
            };

            //var requestObj = new NEFT_API_CBS_POSTING.InitiateDigiIFTReq
            //{
            //    msgHdr = new NEFT_API_CBS_POSTING.MsgHdr
            //    {
            //        ChannelID = "NLOS",
            //        TransactionType = "details",
            //        TransactionSubType = "MADP",
            //        ConversationID = "Fu7dGyBs6poxXxvTy0TDJtNwZaI",
            //        ExternalReferenceId = "ID1738401940640",
            //        IsAsync = false,
            //        AuthInfo = new NEFT_API_CBS_POSTING.AuthInfo
            //        {
            //            BranchID = "9999",
            //            UserID = "DIGIUSER",
            //            Token = "As1E4dhUj7H46"
            //        }
            //    },
            //    msgBdy = new NEFT_API_CBS_POSTING.MsgBdy
            //    {
            //        FromAccountBranch = "3074",
            //        PreventiveFRMReq = new NEFT_API_CBS_POSTING.PreventiveFRMReq
            //        {
            //            Channel = "IB",
            //            EventType = "ft"
            //        },
            //        FromAccount = "107500006",
            //        ToAccount = "107500005",
            //        ToAccountCCY = 1,
            //        TxnAmount = 7300,
            //        TxnType = 6,
            //        GlReferenceNo = "70000279",
            //        ToAccountBranch = "3074",
            //        Narrative = "70000279 Cash 7300 20250131 3074",
            //        BalanceRequired = "N"
            //    }
            //};

            string requestBody = JsonConvert.SerializeObject(requestObj);
            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(apiUrl);
            webRequest.Method = "POST";
            webRequest.ContentType = "application/json";
            webRequest.Headers["Authorization"] = "Bearer " + bearerToken;
            using (StreamWriter writer = new StreamWriter(webRequest.GetRequestStream()))
            {
                writer.Write(requestBody);
                obj.Write("API RESPONSE:" + requestBody.ToString(), Session["LogFileName"].ToString());
            }

            try
            {
                HttpWebResponse response = (HttpWebResponse)webRequest.GetResponse();
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string responseContent = reader.ReadToEnd();
                    obj.Write("API RESPONSE:" + responseContent.ToString(), Session["LogFileName"].ToString());
                    //Response.Write("Response: " + responseContent);
                }
            }
            catch (WebException ex)
            {
                using (StreamReader reader = new StreamReader(ex.Response.GetResponseStream()))
                {
                    string errorResponse = reader.ReadToEnd();
                    obj.Write("API CATCH:" + ex.Message.ToString(), Session["LogFileName"].ToString());
                    //Response.Write("Error: " + errorResponse);
                }
            }
        }
    }
}

