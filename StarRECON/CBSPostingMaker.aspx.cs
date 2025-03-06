using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Globalization;
using ClosedXML.Excel;
using System.IO;

namespace StarRECON
{
    public partial class CBSPostingMaker : System.Web.UI.Page
    {
        RECON_CBS_POSTING_API ObjCbsPosting = new RECON_CBS_POSTING_API();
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
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    //ObjLiabilityCBSposting.Write("Liability Posting Screen:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        private void DisableControl1()
        {

            ddlDebitGL.Enabled = false;
            ddlIssAcq.Enabled = false;
            txtStartTxnDate.Enabled = false;
            txtTxnDate.Enabled = false;
            ddlEntryType.Enabled = false;
            txtDeviceType.Enabled = false;
            txtRefNUm.Enabled = false;
            txtAccNO.Enabled = false;
            TxtIfscCode.Enabled = false;
            btnFilterSearch.Visible = false;
        }
        private void EnableControl()
        {
            ddlDebitGL.Enabled = true;
            ddlIssAcq.Enabled = true;
            txtStartTxnDate.Enabled = true;
            txtTxnDate.Enabled = true;
            ddlEntryType.Enabled = true;
            txtDeviceType.Enabled = true;
            txtRefNUm.Enabled = true;
            txtAccNO.Enabled = true;
            TxtIfscCode.Enabled = true;
            btnFilterSearch.Visible = true;
        }
        protected void ddlProductName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlProductName.SelectedItem.Text == "N_NEFT")
            {
                EnableControl();
                ObjCbsPosting.Write("LOG ,'" + ddlProductName.SelectedItem.Text.ToString() + "'", Session["LogFileName"].ToString());
                //ObjCbsPosting.BindDebitGL(ddlDebitGL1, Session["FinId"].ToString(), PageName, ddlProductName.SelectedItem.Text);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = ObjCbsPosting.gridPopulateFileGenMaker(GridSearch, "F2", "", txtStartTxnDate.Text, txtTxnDate.Text, txtRefNUm.Text, txtAccNO.Text, ddlProductName.SelectedItem.Text, "", TxtIfscCode.Text, "");
        }
        //private void ShowMsg(string Msg)
        //{
        //    lblMsg.Visible = true;
        //    if (Msg.Contains("^")) { lblMsg.ForeColor = System.Drawing.Color.Red; }
        //    else { lblMsg.ForeColor = System.Drawing.Color.Green; }
        //    lblMsg.Text = Msg.ToString().Replace("^", "");
        //}

        protected void btnCbsPosting_Click(object sender, EventArgs e)
        {
            string strMsg = "";
            string txnDate = "";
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
                    if (!string.IsNullOrEmpty(txnDate1))
                    {
                        DateTime date1 = DateTime.ParseExact(txnDate1, "yyyyMMdd", CultureInfo.InvariantCulture);
                        txnDate = date.ToString("dd-MMM-yy", CultureInfo.InvariantCulture).ToUpper();
                    }

                    string product = ((Label)row.FindControl("lblProduct")).Text;
                    string refNum = ((Label)row.FindControl("lblRefNum")).Text;
                    string amountSource = ((Label)row.FindControl("lblAmountSource")).Text;
                    string acNum1 = ((Label)row.FindControl("lblAcNum1")).Text;
                    string acNum2 = ((Label)row.FindControl("lblAcNum2")).Text;
                    string txnStatus = ((Label)row.FindControl("lblStatus")).Text;
                    string remarks = ((TextBox)row.FindControl("txtRemarks")).Text;
                    strMsg = ObjCbsPosting.GridCBSPostingAuthorizeAdd(txnUniqueID, valueDate, debitCredit, txnDate, product, refNum, amountSource, acNum1, acNum2, txnStatus, remarks, "TO Be Authorize", "Insert");
                }
            }
            ObjCbsPosting.gridPopulateFileGenMaker(GridSearch, "F2", "", HttpContext.Current.Session["ValueDate"].ToString(), HttpContext.Current.Session["Txndate"].ToString(), HttpContext.Current.Session["Refnum"].ToString(), HttpContext.Current.Session["AccountNo"].ToString(), HttpContext.Current.Session["ProductType"].ToString(), "", HttpContext.Current.Session["IFSC_Code"].ToString(), "");
        }



        protected void btnDownload_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            try
            {
                if (Session["Mode"].ToString() == "D")
                {

                    //  dt = ObjLiabilityCBSposting.gridPopulatedt(GridSearch, Session["FinId"].ToString(), Session["AcqIss_Flag"].ToString(), Session["Txndate"].ToString(), Session["Refnum"].ToString(), Session["AccountNo"].ToString(), Session["ProductType"].ToString(), Session["DebitGL"].ToString(), Session["IFSC_Code"].ToString());
                    // ExportExcel(dt, Session["ProductType"].ToString());

                    //DataTable dt1 = new DataTable();

                    // Add Columns
                    foreach (DataControlField column in GridSearch.Columns)
                    {
                        if (column is TemplateField)
                        {
                            dt.Columns.Add(column.HeaderText);
                        }
                    }

                    dt.Columns.Remove("Column1");

                    // Add Rows (Only Checked Items)
                    foreach (GridViewRow row in GridSearch.Rows)
                    {
                        CheckBox chkRow = (CheckBox)row.FindControl("chkRow1");
                        if (chkRow != null && chkRow.Checked)
                        {
                            DataRow dr = dt.NewRow();
                            dr["TXN_UNI_ID"] = ((Label)row.FindControl("lblTxnUniqueID")).Text;
                            dr["VALUE DATE"] = ((Label)row.FindControl("lblValueDate")).Text;
                            dr["REMARKS"] = ((TextBox)row.FindControl("txtRemarks")).Text;
                            dr["CR/DR"] = ((Label)row.FindControl("lblDebitCredit")).Text;
                            dr["TXN DATE"] = ((Label)row.FindControl("lblTxnDate")).Text;
                            dr["PRODUCT"] = ((Label)row.FindControl("lblProduct")).Text;
                            dr["UTR NUMBER"] = ((Label)row.FindControl("lblRefNum")).Text;
                            dr["AMOUNT"] = ((Label)row.FindControl("lblAmountSource")).Text;
                            dr["AC NO 1"] = ((Label)row.FindControl("lblAcNum1")).Text;
                            dr["AC NO 2"] = ((Label)row.FindControl("lblAcNum2")).Text;
                            dr["Status"] = ((Label)row.FindControl("lblStatus")).Text;
                            dt.Rows.Add(dr);
                        }
                    }

                    // If No Checkbox Checked, Export All
                    if (dt.Rows.Count == 0)
                    {
                        foreach (GridViewRow row in GridSearch.Rows)
                        {
                            DataRow dr = dt.NewRow();
                            dr["TXN_UNI_ID"] = ((Label)row.FindControl("lblTxnUniqueID")).Text;
                            dr["VALUE DATE"] = ((Label)row.FindControl("lblValueDate")).Text;
                            dr["REMARKS"] = ((TextBox)row.FindControl("txtRemarks")).Text;
                            dr["CR/DR"] = ((Label)row.FindControl("lblDebitCredit")).Text;
                            dr["TXN DATE"] = ((Label)row.FindControl("lblTxnDate")).Text;
                            dr["PRODUCT"] = ((Label)row.FindControl("lblProduct")).Text;
                            dr["UTR NUMBER"] = ((Label)row.FindControl("lblRefNum")).Text;
                            dr["AMOUNT"] = ((Label)row.FindControl("lblAmountSource")).Text;
                            dr["AC NO 1"] = ((Label)row.FindControl("lblAcNum1")).Text;
                            dr["AC NO 2"] = ((Label)row.FindControl("lblAcNum2")).Text;
                            dr["Status"] = ((Label)row.FindControl("lblStatus")).Text;
                            dt.Rows.Add(dr);
                        }
                    }

                    // Export to Excel
                    ExportToExcel(dt, Session["ProductType"].ToString());

                }
            }
            catch (Exception ex)
            {
                ObjCbsPosting.Write("LOG ,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                //ObjLiabilityCBSposting.Write("Exception in CBS POSting Page event : " + ex.Message.ToString());
            }
            finally
            {
                // Response.End();
            }
        }

        private void ExportToExcel(DataTable dt, string fileName)
        {
            using (XLWorkbook wb = new XLWorkbook())
            {
                wb.Worksheets.Add(dt, "Sheet1");
                HttpResponse response = HttpContext.Current.Response;

                response.Clear();
                response.Buffer = true;
                response.Charset = "";
                response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                response.AddHeader("content-disposition", "attachment;filename=" + fileName + ".XLSX");

                using (MemoryStream stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    stream.WriteTo(response.OutputStream);
                    response.Flush();
                    response.SuppressContent = true;
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
            }
        }
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            if (fuExcelUpload.HasFile)
            {
                string filePath = Path.Combine(Server.MapPath("~/Files/CBS_Upload"), fuExcelUpload.FileName);

                // Ensure folder exists
                if (!Directory.Exists(Server.MapPath("~/Files/CBS_Upload")))
                {
                    Directory.CreateDirectory(Server.MapPath("~/Files/CBS_Upload"));
                }

                fuExcelUpload.SaveAs(filePath);

                // Load Excel file into DataTable
                DataTable dtExcel = new DataTable();
                using (XLWorkbook workBook = new XLWorkbook(filePath))
                {
                    IXLWorksheet worksheet = workBook.Worksheet(1); // Read first sheet
                    bool firstRow = true;
                    List<string> columnNames = new List<string>();

                    foreach (IXLRow row in worksheet.RowsUsed())
                    {
                        if (firstRow)
                        {
                            // Read column headers exactly as they are in Excel
                            foreach (IXLCell cell in row.CellsUsed())
                            {
                                string columnName = cell.Value.ToString().Trim();
                                columnNames.Add(columnName);
                                dtExcel.Columns.Add(columnName); // Add column to DataTable
                            }
                            firstRow = false;
                        }
                        else
                        {
                            // Create a new DataRow
                            DataRow dataRow = dtExcel.NewRow();
                            int columnIndex = 0;

                            // Read data according to column positions
                            foreach (string columnName in columnNames)
                            {
                                IXLCell cell = row.Cell(columnIndex + 1); // Get cell from correct column index
                                dataRow[columnName] = cell.Value.ToString().Trim(); // Assign value
                                columnIndex++;
                            }

                            dtExcel.Rows.Add(dataRow);
                        }
                    }
                }

                ObjCbsPosting.datatableUpdate(dtExcel, txtRefNUm.Text);

                DataTable dt = new DataTable();
                dt = ObjCbsPosting.gridPopulateFileGenMaker(GridSearch, "F2", "", txtStartTxnDate.Text, txtTxnDate.Text, txtRefNUm.Text, txtAccNO.Text, ddlProductName.SelectedItem.Text, "", TxtIfscCode.Text, "");

                CheckGridRowsBasedOnDataTable(dtExcel);

                //// Match TXN_UNIQUE_ID and update status
                //foreach (GridViewRow row in GridSearch.Rows)
                //{
                //    Label lblTxnID = (Label)row.FindControl("lblTxnUniqueID");
                //    Label lblStatus = (Label)row.FindControl("lblStatus");

                //    if (lblTxnID != null && lblStatus != null)
                //    {
                //        string txnID = lblTxnID.Text.ToString().Trim();

                //        DataRow[] matchingRows = dtExcel.Select("TXN_UNI_ID = '" + txnID + "'");

                //        if (matchingRows.Length > 0)
                //        {
                //            lblStatus.Text = matchingRows[0]["Status"].ToString(); // Update Status
                //        }
                //    }
                //}

                lblMessage.Text = "Grid updated successfully!";
            }
            else
            {
                lblMessage.Text = "Please upload an Excel file.";
            }
        }

        protected void CheckGridRowsBasedOnDataTable(DataTable dtExcel)
        {
            /// Step 1: Create a Dictionary to store TXN_UNI_ID and STATUS (ensuring string conversion)
            Dictionary<string, string> txnStatusDict = dtExcel.AsEnumerable()
                .ToDictionary(row => row["TXN_UNI_ID"].ToString().Trim(), row => row["STATUS"].ToString().Trim());

            // Step 2: Iterate over GridView and check if TXN_UNI_ID exists with STATUS = 'SUCCESS'
            foreach (GridViewRow row in GridSearch.Rows)
            {
                Label lblTxnID = (Label)row.FindControl("lblTxnUniqueID");
                CheckBox chkRow = (CheckBox)row.FindControl("chkRow1");

                if (lblTxnID != null && chkRow != null)
                {
                    string txnID = lblTxnID.Text.Trim();

                    string status; // Declare status variable
                    if (txnStatusDict.TryGetValue(txnID, out status) && status.Equals("SUCCESS", StringComparison.OrdinalIgnoreCase))
                    {
                        chkRow.Checked = true; // Check checkbox only if STATUS is SUCCESS
                    }
                }
            }


            //foreach (GridViewRow row in GridSearch.Rows)
            //{
            //    Label lblTxnID = (Label)row.FindControl("lblTxnUniqueID"); // Find TXN_UNI_ID label
            //    CheckBox chkRow = (CheckBox)row.FindControl("chkRow1"); // Find checkbox

            //    if (lblTxnID != null && chkRow != null)
            //    {
            //        string txnID = lblTxnID.Text.Trim();

            //        // Check if TXN_UNI_ID exists in dtExcel
            //        DataRow[] matchingRows = dtExcel.Select("CONVERT(TXN_UNI_ID, 'System.String') = '" + txnID + "'");



            //        if (matchingRows.Length > 0)
            //        {
            //            chkRow.Checked = true; // Check the checkbox if TXN_UNI_ID exists
            //        }
            //    }
            //}
        }
    }
}