using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Web.UI;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using Recon_Configuration;
using System.Globalization;
using System.Data.SqlClient;
using System.Data.OracleClient;
using System.Drawing;
using ReconDAL;

namespace StarRECON
{
    public partial class Mf_Collections : System.Web.UI.Page
    {
        Mf_Collections_ENT manualentry = new Mf_Collections_ENT();
        public string fileViewFormIn = "dynamic";
        Config_Manualentry manualentrys = new Config_Manualentry();
        string PageName = "Mf Collections";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CreateDynamicControls();
                //UpdateButtonState();
                //form1.Visible = false;
                //form2.Visible = false;
            }

            b_diff_amt.Visible = false;
            
            //btnAdNew1.Visible = false;
            //btnAdNew.Visible = false;
            // btnSave.Visible = false;
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            // Always recreate dynamic controls on every request, including postbacks
            CreateDynamicControls();
        }

        private void CreateDynamicControls()
        {
            try
            {
                string TXN_DATE = ddlstmtdate.SelectedValue;
                DataTable dt = manualentry.GetForm(); // Get column definitions
                DataTable dt1 = manualentry.BindForm(TXN_DATE); // Get data to bind to columns

                // Set border for the entire table 1px solid #99BBE8
                tblDynamicForm.Style.Add("border", "3px solid #99BBE8"); // Add a thick border around the entire table
                tblDynamicForm.Style.Add("border-collapse", "collapse"); // Ensure borders do not overlap
                tblDynamicForm.Width = Unit.Percentage(100); // Optional: make the table take the full width

                // Divide data into groups of 4 for display
                int itemCount = 0;
                TableRow currentRow = null;

                // Iterate over rows of dt1 for data
                foreach (DataRow dataRow in dt1.Rows)
                {
                    // Loop through columns in dt to create form elements
                    foreach (DataRow columnRow in dt.Rows)
                    {
                        if (itemCount % 4 == 0)
                        {
                            // Start a new table row every 4 items
                            currentRow = new TableRow();
                            tblDynamicForm.Rows.Add(currentRow);
                        }

                        TableCell cellLabel = new TableCell();
                        TableCell cellControl = new TableCell();

                        // Add padding to each cell for better spacing
                        cellLabel.Style.Add("padding", "5px");
                        cellControl.Style.Add("padding", "5px");

                        string fileFld = columnRow["FILE_FLD"].ToString(); // Column definition
                        string tblFldValue = dataRow[fileFld].ToString(); // Data value for the column

                        Label lbl = new Label();
                        lbl.Text = fileFld; // Displaying column name
                        cellLabel.Controls.Add(lbl);

                        TextBox txt = new TextBox();
                        txt.ID = "txt" + fileFld.Replace(" ", "");
                        txt.Text = tblFldValue; // Setting the value from the DataTable to the TextBox
                        txt.Attributes.Add("data-dynamic", "true"); // Add a custom attribute
                        txt.CssClass = "dynamic-textbox"; // Add a class for easier selection
                        cellControl.Controls.Add(txt);

                        // Add label and textbox to the current row
                        currentRow.Cells.Add(cellLabel);
                        currentRow.Cells.Add(cellControl);

                        itemCount++;
                    }
                }

                pnlVirtualForm.Visible = true;
            }
            catch (Exception ex)
            {
                // Log the exception or display an error message
                System.Diagnostics.Debug.WriteLine("An error occurred while creating the dynamic controls: " + ex.Message);
                ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('An error occurred while creating the form: " + ex.Message + "');", true);

            }
        }

        protected void btnCancel1_Click1(object sender, EventArgs e)
        {

            Response.Redirect(Request.Url.ToString());

        }

        protected void ddlopengltype_SelectedIndexChanged(object sender, EventArgs e)
        {
            manualentry.Bindworldline(ddlFilename, ddlaccno, Session["FinId"].ToString(), PageName);
        }

        protected void ddlFilename_SelectedIndexChanged(object sender, EventArgs e)
        {
            manualentry.Bindworldlineacc(ddlaccno, Session["FinId"].ToString(), PageName);
        }

        public void BindAmountSource()
        {
            DataTable dt = new DataTable();
            string query = string.Empty;

            if (b_diff_amt == null)
            {
                throw new Exception("Label 'b_diff_amt' is not defined or not accessible.");
            }

            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL dal = new OracleDAL(HttpContext.Current.Session);
                query = "SELECT DISTINCT AMOUNT_SOURCE FROM RECON_MFCOLST_PENDING_F2 WHERE REFNUM_2 LIKE '%NEFT Cr-AIR%'";
                query = "select a.ACCOUNT_NUMBER,a.CREDIT_AMOUNT ,B.DEBIT as CMS_AMOUNT , a.CREDIT_AMOUNT - B.DEBIT as diff,  a.BRANCH_NAME from (SELECT a.AC_NUM1 AS ACCOUNT_NUMBER,  SUM(a.AMOUNT_SOURCE) AS CREDIT_AMOUNT, b.RESERVE_13 AS BRANCH_NAME, A.TXN_DATE FROM RECON_MFCOLST_PENDING_F2 a INNER JOIN RECON_MFCOLST_DATA_F2 b ON b.TXN_UNIQUE_ID = a.TXN_UNIQUE_ID WHERE a.REFNUM_2 LIKE '%AIRTEL%' and a.AMOUNT_SOURCE is not null and  a.AC_NUM1  = '200000042475' GROUP BY a.AC_NUM1,b.RESERVE_13, A.TXN_DATE) a inner join(SELECT sum(NETAMOUNTPAYABLECR) as DEBIT, fdate FROM RECON_CMS_TXN_REPORT where fdate ='21-AUG-24'  group by fdate) b  ON  a.TXN_DATE = b.fdate";
                dal.ReturnDataTable(query, CommandType.Text, dt);
            }

            if (dt.Rows.Count > 0)
            {
            //   string amountSource = dt.Rows[0]["AMOUNT_SOURCE"].ToString();
                string amountSource = dt.Rows[0]["diff"].ToString();
                b_diff_amt.Text = "Difference Amount: " + amountSource;
                txtdiffrence.Text = amountSource;
            }
            else
            {
                b_diff_amt.Text = "Difference Amount: No Data Found";
            }
        }

        protected void ddlstmtdate_SelectedIndexChanged(object sender, EventArgs e)
        {
            manualentry.Bindworldlinedate(ddlstmtdate, Session["FinId"].ToString(), PageName);
        }

        protected void ddlcrtype_SelectedIndexChanged(object sender, EventArgs e)
        {
            manualentry.BindworldlineAmt(ddlcrtype, Session["FinId"].ToString(), PageName);
        }

        protected void btnAddNew_Click(object sender, EventArgs e)
        {

            CreateDynamicControls();
            Dictionary<string, string> dynamicData = new Dictionary<string, string>();
            foreach (GridViewRow row in grvDetails.Rows)
            {
                // Find TextBox controls
                TextBox txtAdditionalAmount = row.FindControl("txtAdditionalAmount") as TextBox;
                TextBox txtDebAmount = row.FindControl("txtDebAmount") as TextBox;

                //Add values to dictionary
                if (txtAdditionalAmount != null)
                {
                    dynamicData["txtAdditionalAmount"] = txtAdditionalAmount.Text;
                }

                if (txtDebAmount != null)
                {
                    dynamicData["txtDebAmount"] = txtDebAmount.Text;
                }
            }

            foreach (TableRow row in tblDynamicForm.Rows)
            {
                foreach (TableCell cell in row.Cells)
                {
                    foreach (Control control in cell.Controls)
                    {
                        // Check if the control is a TextBox
                        if (control is TextBox)
                        {
                            TextBox txtBox = (TextBox)control;

                            // Check if the 'data-dynamic' attribute is set to "true"
                            if (txtBox.Attributes["data-dynamic"] == "true")
                            {
                                string id = txtBox.ID; // Get the ID of the TextBox
                                string value = txtBox.Text; // Get the value entered by the user

                                // Update or add key-value pair in the dictionary
                                if (dynamicData.ContainsKey(id))
                                {
                                    dynamicData[id] = value; // Update existing entry
                                }
                                else
                                {
                                    dynamicData.Add(id, value); // Add new entry
                                }
                            }
                        }
                    }
                }
            }

            string paymentAmtValue = string.Empty;

            //// Logic to choose which value to use for "txtPAYMENT_AMT"
            if (dynamicData.ContainsKey("txtAdditionalAmount"))
            {
                paymentAmtValue = dynamicData["txtAdditionalAmount"];
            }
            else if (dynamicData.ContainsKey("txtDebAmount"))
            {
                paymentAmtValue = dynamicData["txtDebAmount"];
            }

            // Update or add the value for "txtPAYMENT_AMT" in the dictionary
            if (!string.IsNullOrEmpty(paymentAmtValue))
            {
                dynamicData["txtPAYMENT_AMT"] = paymentAmtValue;
            }
            dynamicData.Remove("txtAdditionalAmount");
            dynamicData.Remove("txtDebAmount");
            SaveDataToDatabase(dynamicData);
            string date = ddlstmtdate.SelectedItem.Value;
            manualentry.Insert_recon_tables(date);
            manualentry.Insertr_Mfcoll_table(date);
            BindAmountSource();
            //manualentry.BindAmountSource();
            //manualentry.MoveUploadDataToHistory();
            manualentry.MovePendingDataToHistory(ddlstmtdate.SelectedValue, ddlcrtype.SelectedValue);
            Response.Redirect(Request.Url.ToString());
        }

        private void SaveDataToDatabase(Dictionary<string, string> data)
        {

            DataTable dataTable = ConvertDictionaryToDataTable(data);
            manualentry.InsertMFCollection(dataTable);
            btnSave.Visible = true;

        }

        public static DataTable ConvertDictionaryToDataTable(Dictionary<string, string> dictionary)
        {
            // Create a new DataTable
            DataTable dataTable = new DataTable();

            // Define columns
            dataTable.Columns.Add("Key", typeof(string));
            dataTable.Columns.Add("Value", typeof(string));

            // Add rows to the DataTable
            foreach (var kvp in dictionary)
            {
                DataRow row = dataTable.NewRow();
                row["Key"] = kvp.Key;
                row["Value"] = kvp.Value;
                dataTable.Rows.Add(row);
            }

            return dataTable;
        }

        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }

        protected void ddlCrd_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Check if the required selections are made
            if (!string.IsNullOrEmpty(ddlopengltype.SelectedValue) &&
                !string.IsNullOrEmpty(ddlFilename.SelectedValue) &&
                !string.IsNullOrEmpty(ddlaccno.SelectedValue) &&
                !string.IsNullOrEmpty(ddlstmtdate.SelectedValue))
            {
                // Clear existing rows if needed
                tblDynamicForm.Rows.Clear();

                // Bind the grids with the data
                //manualentry entry = new manualentry();
                BindAmountSource();
                decimal diffAmt = 0;
                manualentry.BindGridDetail(grvRoot, grvDetails);
                b_diff_amt.Visible = true;
                //string TXN_DATE = ddlstmtdate.SelectedValue;
                // Retrieve columns and data from the database

                CreateDynamicControls();
                //UpdateButtonState();
                // btnAdNew.Visible = true;
                // Make the panel visible
                //grvDetails.RowDataBound += new GridViewRowEventHandler(GridView_RowDataBound);
            }
            else
            {
                // If the required selections are not made, clear the GridView
                grvRoot.DataSource = null;
                grvRoot.DataBind();

                grvDetails.DataSource = null;
                grvDetails.DataBind();

                // Update both UpdatePanels to reflect the changes
                UpdatePanelRoot.Update();
                UpdatePanelDetails.Update();
                BindAmountSource();

                // Display an error message
                lblMsg.Visible = true;
                lblMsg.Text = "Please Fill Mandatory Fields";
                lblMsg.ForeColor = System.Drawing.Color.Red;

                // Hide the panel if the form is not shown
                pnlVirtualForm.Visible = false;
                // btnAdNew.Visible = true;

                // UpdateSaveButtonVisibility();
            }
        }

        //private void UpdateButtonState()
        //{
        //    // Extract the totalDifference from the label text
        //    string labelText = b_diff_amt.Text;

        //    // Remove the prefix "Difference Amount: " and trim any whitespace
        //    string valueText = labelText.Replace("Difference Amount:", "").Trim();

        //    // Parse the numeric value
        //    double totalDifference;
        //    if (double.TryParse(valueText, out totalDifference))
        //    {
        //        // Update button state based on totalDifference
        //        if (totalDifference == 0)
        //        {
        //            btnAdNew.Visible = true; // Show the button
        //            btnAdNew.Enabled = true; // Enable the button
        //        }
        //        else
        //        {
        //            btnAdNew.Visible = false; // Hide the button
        //            btnAdNew.Enabled = false; // Disable the button
        //        }
        //    }
        //    else
        //    {
        //        // Handle parsing error if needed
        //        btnAdNew.Visible = false;
        //        btnAdNew.Enabled = false;
        //    }
        //}
        //protected void GridView_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    if (e.Row.RowType == DataControlRowType.DataRow)
        //    {
        //        // Call UpdateButtonState after the GridView is bound
        //        UpdateButtonState();
        //    }
        //}

        //private double CalculateTotalDifference()
        //{
        //    // Your logic to calculate totalDifference
        //    // This is just a placeholder; replace with your actual calculation
        //    return 0; // Replace with actual difference calculation
        //}

        // Method to retrieve data from the Oracle database based on the provided query

        //protected void ddlCrd_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    // Check if the required selections are made
        //    if (!string.IsNullOrEmpty(ddlopengltype.SelectedValue) &&
        //        !string.IsNullOrEmpty(ddlFilename.SelectedValue) &&
        //        !string.IsNullOrEmpty(ddlaccno.SelectedValue) &&
        //        !string.IsNullOrEmpty(ddlstmtdate.SelectedValue))
        //    {
        //        // Bind the grids with the data
        //        manualentry.BindGridDetail(grvRoot, grvDetails);

        //        // Update both UpdatePanels to reflect the changes in the GridViews
        //        UpdatePanelRoot.Update();
        //        UpdatePanelDetails.Update();

        //        // Find the existing table by ID
        //        Table table = FindControlRecursive(this.Page, "YourExistingTableID") as Table;

        //        if (table != null)
        //        {
        //            // Create the dynamic form and add it as rows in the existing table

        //            // First row: Description and Account Number
        //            TableRow row1 = new TableRow();

        //            TableCell cell1 = new TableCell
        //            {
        //                Width = Unit.Percentage(50)
        //            };
        //            cell1.Controls.Add(new Literal { Text = "<label>Description:</label>" });
        //            cell1.Controls.Add(new TextBox { ID = "txtDescription", Width = 200 });
        //            row1.Cells.Add(cell1);

        //            TableCell cell2 = new TableCell
        //            {
        //                Width = Unit.Percentage(50)
        //            };
        //            cell2.Controls.Add(new Literal { Text = "<label>Account Number:</label>" });
        //            cell2.Controls.Add(new TextBox { ID = "txtAccountNumber", Width = 200 });
        //            row1.Cells.Add(cell2);

        //            table.Rows.Add(row1);

        //            // Second row: Account Title and Branch Name
        //            TableRow row2 = new TableRow();

        //            TableCell cell3 = new TableCell
        //            {
        //                Width = Unit.Percentage(50)
        //            };
        //            cell3.Controls.Add(new Literal { Text = "<label>Account Title:</label>" });
        //            cell3.Controls.Add(new TextBox { ID = "txtAccountTitle", Width = 200 });
        //            row2.Cells.Add(cell3);

        //            TableCell cell4 = new TableCell
        //            {
        //                Width = Unit.Percentage(50)
        //            };
        //            cell4.Controls.Add(new Literal { Text = "<label>Branch Name:</label>" });
        //            cell4.Controls.Add(new TextBox { ID = "txtBranchName", Width = 200 });
        //            row2.Cells.Add(cell4);

        //            table.Rows.Add(row2);
        //        }

        //        pnlVirtualForm.Visible = true; // Ensure the panel is visible
        //    }
        //    else
        //    {
        //        // If the required selections are not made, clear the GridView
        //        grvRoot.DataSource = null;
        //        grvRoot.DataBind();

        //        grvDetails.DataSource = null;
        //        grvDetails.DataBind();

        //        // Update both UpdatePanels to reflect the changes
        //        UpdatePanelRoot.Update();
        //        UpdatePanelDetails.Update();

        //        // Display an error message
        //        lblMsg.Visible = true;
        //        lblMsg.Text = "Please Fill Mandatory Fields";
        //        lblMsg.ForeColor = System.Drawing.Color.Red;

        //        pnlVirtualForm.Visible = false; // Hide the panel if the form is not shown
        //    }
        //}

        // Helper method to find a control recursively
        //public static Control FindControlRecursive(Control root, string id)
        //{
        //    if (root.ID == id) return root;

        //    foreach (Control control in root.Controls)
        //    {
        //        Control foundControl = FindControlRecursive(control, id);
        //        if (foundControl != null) return foundControl;
        //    }
        //    return null;
        //}
        //protected void ddlCrd_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    string s = "";
        //    DataTable dt = new DataTable();
        //    string AccNum = ddlaccno.SelectedItem.Value;
        //    string CrdAmt = ddlcrtype.SelectedItem.Value;
        //    dt = manualentry.BindFormData(AccNum, CrdAmt);
        //    if (dt.Rows.Count > 0)
        //    {

        //        DataRow row = dt.Rows[0];

        //        txtDescription.Text = row["Description"].ToString();
        //        txtAccountNumber.Text = row["AccountNumber"].ToString();
        //        txtAmount.Text = row["Amount"].ToString();
        //        txtAccountTitle.Text = row["Account_Title"].ToString();
        //        txtBranchName.Text = row["Branch"].ToString();
        //    }
        //    else
        //    {

        //        txtDescription.Text = string.Empty;
        //        txtAccountNumber.Text = string.Empty;
        //        txtAmount.Text = string.Empty;
        //        txtAccountTitle.Text = string.Empty;
        //        txtBranchName.Text = string.Empty;

        //    }
        //    //form1.Visible = true;
        //    //form2.Visible = true;
        //    if (!string.IsNullOrEmpty(ddlopengltype.SelectedValue) &&
        //        !string.IsNullOrEmpty(ddlFilename.SelectedValue) &&
        //        !string.IsNullOrEmpty(ddlaccno.SelectedValue) &&
        //        !string.IsNullOrEmpty(ddlstmtdate.SelectedValue))
        //    {
        //        manualentry.BindGridDetail(grvRoot, grvDetails);


        //        UpdatePanelRoot.Update();
        //        UpdatePanelDetails.Update();



        //        BindAmountSource();
        //        b_diff_amt.Visible = true;
        //    }
        //    else
        //    {
        //        grvRoot.DataSource = null;
        //        grvRoot.DataBind();

        //        grvDetails.DataSource = null;
        //        grvDetails.DataBind();
        //        UpdatePanelRoot.Update();
        //        UpdatePanelDetails.Update();
        //        BindAmountSource();
        //        lblMsg.Visible = true;
        //        lblMsg.Text = "Please Fill Mandatory Fields";
        //        lblMsg.ForeColor = System.Drawing.Color.Red;


        //    }
        //}
        //protected void btnFilter_Click(object sender, EventArgs e)
        //{
        //    // Check if the required selections are made
        //    if (!string.IsNullOrEmpty(ddlopengltype.SelectedValue) &&
        //        !string.IsNullOrEmpty(ddlFilename.SelectedValue) &&
        //        !string.IsNullOrEmpty(ddlaccno.SelectedValue) &&
        //        !string.IsNullOrEmpty(ddlstmtdate.SelectedValue))
        //    {
        //        manualentry.BindGridDetail(grvRoot, grvDetails);
        //    }
        //    else
        //    {
        //        // If the required selections are not made, clear the GridView
        //        grvRoot.DataSource = null;
        //        grvRoot.DataBind();
        //        lblMsg.Visible = true;
        //        lblMsg.Text = "Please Fill Manditory Fields";
        //        lblMsg.ForeColor = System.Drawing.Color.Red;
        //    }
        //}
        //protected void btnFilter_Click(object sender, EventArgs e)
        //{
        //    if (!string.IsNullOrEmpty(ddlopengltype.SelectedValue) &&
        //        !string.IsNullOrEmpty(ddlFilename.SelectedValue) &&
        //        !string.IsNullOrEmpty(ddlaccno.SelectedValue) &&
        //        !string.IsNullOrEmpty(ddlstmtdate.SelectedValue))
        //    {
        //        manualentry.BindGridDetail(grvRoot, grvDetails);

        //        UpdatePanelRoot.Update();
        //        UpdatePanelDetails.Update();

        //        BindAmountSource();

        //        b_diff_amt.Visible = true;
        //    }
        //    else
        //    {
        //        grvRoot.DataSource = null;
        //        grvRoot.DataBind();

        //        grvDetails.DataSource = null;
        //        grvDetails.DataBind();

        //        UpdatePanelRoot.Update();
        //        UpdatePanelDetails.Update();

        //        BindAmountSource();

        //        lblMsg.Visible = true;
        //        lblMsg.Text = "Please Fill Mandatory Fields";
        //        lblMsg.ForeColor = System.Drawing.Color.Red;

        //    }
        //}
        //private Dictionary<string, string> LoadMappedFromDbTordntwlForm(string fileId)
        //{
        //    //               ddlentityname.Items.FindByValue(fileId).Selected = true;

        //    Dictionary<string, string> formKeyVal2 = new Dictionary<string, string>();
        //    DataTable dt2 = manualentry.BindMappedFieldsForManual(fileId, Session["FinId"].ToString(), PageName);

        //    if (dt2.Rows.Count > 0)
        //    {

        //        for (int i = 0; i < dt2.Rows.Count; i++)
        //        {
        //            if (formKeyVal2.Count(x => x.Key == dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_")) == 0)
        //            {
        //                int fieldDuplicateCount = dt2.AsEnumerable().Count(x => x.Field<string>("FILE_FLD") == dt2.Rows[i]["FILE_FLD"].ToString());

        //                if (fieldDuplicateCount > 1)
        //                {
        //                    DataRow fieldDataRow1 = dt2.AsEnumerable().FirstOrDefault(x => x.Field<string>("FILE_FLD") == dt2.Rows[i]["FILE_FLD"].ToString() && x.Field<string>("DATA_TYPE") == "DATE");
        //                    DataRow fieldDataRow2 = dt2.AsEnumerable().FirstOrDefault(x => x.Field<string>("FILE_FLD") == dt2.Rows[i]["FILE_FLD"].ToString() && x.Field<string>("DATA_TYPE") != "DATE");
        //                    if (fieldDataRow1 != null)
        //                    {
        //                        if (fieldDataRow1.Field<string>("FLD_FUNC_SCRIPT") != "" && fieldDataRow1.Field<string>("FLD_FUNC_SCRIPT") != null)
        //                        {
        //                            formKeyVal2.Add(fieldDataRow2.Field<string>("FILE_FLD").ToString().Replace(" ", "_"), fieldDataRow2.Field<string>("TBL_FLD").ToString());
        //                        }
        //                        else
        //                        {
        //                            formKeyVal2.Add(fieldDataRow1.Field<string>("FILE_FLD").ToString().Replace(" ", "_"), fieldDataRow1.Field<string>("TBL_FLD").ToString());
        //                        }
        //                    }
        //                    else if (fieldDataRow2 != null)
        //                    {
        //                        formKeyVal2.Add(fieldDataRow2.Field<string>("FILE_FLD").ToString().Replace(" ", "_"), fieldDataRow2.Field<string>("TBL_FLD").ToString());
        //                    }
        //                }
        //                else
        //                {
        //                    formKeyVal2.Add(dt2.Rows[i]["FILE_FLD"].ToString().Replace(" ", "_"), dt2.Rows[i]["TBL_FLD"].ToString().Replace(" ", "_"));
        //                }
        //            }
        //        }
        //    }



        //    for (int j = 0; j < formKeyVal2.Count; j++)
        //    {
        //        var tempKeyVal = formKeyVal2.ElementAt(j);
        //        // var tempKeyVal2 = formKeyVal3.FirstOrDefault(x => x.Key == tempKeyVal.Value);
        //        // formKeyVal4.Add(tempKeyVal.Key, tempKeyVal2.Value);
        //    }

        //    return formKeyVal2;
        //}

        //protected void txtAdditionalAmount_TextChanged(object sender, EventArgs e)
        //{
        //    // Find the TextBox and Label in the GridView
        //    TextBox txtAdditionalAmount = (TextBox)sender;
        //    GridViewRow row = (GridViewRow)txtAdditionalAmount.NamingContainer;
        //    Label b_diff_amt = (Label)row.FindControl("b_diff_amt");

        //    // Assume you have logic to calculate the difference
        //    decimal differenceAmount = CalculateDifference(txtAdditionalAmount.Text);

        //    // Update the label with the new value
        //    b_diff_amt.Text = differenceAmount.ToString("0.00");

        //    // Check if the difference amount is 0.00 and show/hide the save button
        //    Button btnSave = (Button)FindControl("btnSave");
        //    if (differenceAmount == 0)
        //    {
        //        btnSave.Visible = true;
        //    }
        //    else
        //    {
        //        btnSave.Visible = false;
        //    }
        //}

        //private decimal CalculateDifference(string additionalAmountText)
        //{
        //    // Implement your logic to calculate the difference
        //    // For example:
        //    decimal additionalAmount;
        //    if (decimal.TryParse(additionalAmountText, out additionalAmount))
        //    {
        //        return additionalAmount;
        //    }
        //    return 0;
        //}

        //private string ChangeDateFormat(string inputFormat, string outputFormat, string inputDate)
        //{
        //    DateTime dateTime;
        //    if (DateTime.TryParseExact(inputDate, inputFormat, CultureInfo.InvariantCulture,
        //        DateTimeStyles.None, out dateTime))
        //    {
        //        return dateTime.ToString(outputFormat);
        //    }
        //    return inputDate;
        //}
       

    }
}