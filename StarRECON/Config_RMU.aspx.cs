using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.IO.Compression;
using Ionic.Zip;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.IO;
using ClosedXML.Excel;

namespace StarRECON
{
    public partial class Config_RMU : System.Web.UI.Page
    {
        string SourcePath = string.Empty;
        string DestPath = string.Empty;
        string SrcIpaddress = string.Empty;
        string SrcUserName = string.Empty;
        string SrcPassword = string.Empty;
        string ENTITY_ID = string.Empty;
        //   DataSet result = new DataSet();
        string outfilename, dateformart, Filedate, date, Year, Month;
        string ExtractFilesPath = string.Empty;
        string ExcelUploadPath = string.Empty;
        //   [DllImport("advapi32.DLL", SetLastError = true)]
        Config_Branch_RMU objRMU = new Config_Branch_RMU();




        //////ENTITY//////
        string ProcessDate = string.Empty;
        string ServiceType = string.Empty;
        string actuallPath = string.Empty;

        string FName = string.Empty;

        string basePath = string.Empty;
        string folderName = string.Empty;
        string folderPath = string.Empty;
        string fileName = string.Empty;
        string BranchName = string.Empty;
        string stringBranchName = string.Empty;
        //////ENTITY//////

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
                    objRMU.BindGridDetail(grvRoot);

                }

            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {

                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }

        }

        protected void btnProcess_Click(object sender, EventArgs e)
        {

            if (txtdate.Text != "" && txtdate.Text != null && ddlServicetype.SelectedItem.Value != "0" && ddlServicetype.SelectedItem.Value != "")
            {
                ProcessDate = txtdate.Text;
                ServiceType = ddlServicetype.SelectedItem.Value;
                DataTable dt = objRMU.GetDetails(ProcessDate, ServiceType);
                dt.DefaultView.Sort = "AUTH_CODE";
                DataTable sortedTable = dt.DefaultView.ToTable();
                Dictionary<string, DataTable> reserveDataTables = new Dictionary<string, DataTable>();

                foreach (DataRow row in sortedTable.Rows)
                {
                    string reserveValue = row["AUTH_CODE"].ToString();

                    string refNum3Value = row["REFNUM_3"].ToString();
                    string reserve4Value = row["RESERVE_4"].ToString();
                    string reserve5Value = row["RESERVE_5"].ToString();
                    string customerName = refNum3Value + " " + reserve4Value + " " + reserve5Value;


                    if (ServiceType == "SR")
                    {
                        if (!reserveDataTables.ContainsKey(reserveValue))
                        {
                            DataTable reserveDataTable = new DataTable();
                            reserveDataTable.Columns.Add("Box Barcode", typeof(string));
                            reserveDataTable.Columns.Add("FILE Barcode", typeof(string));
                            reserveDataTable.Columns.Add("REFNUM", typeof(string));
                            reserveDataTable.Columns.Add("RESERVE_1", typeof(string));
                            reserveDataTable.Columns.Add("AC_NUM1", typeof(string));
                            reserveDataTable.Columns.Add("RESERVE_5", typeof(string));
                            reserveDataTable.Columns.Add("TXN_DATE", typeof(string));
                            reserveDataTable.Columns.Add("RESERVE_6", typeof(string));
                            reserveDataTable.Columns.Add("AUTH_CODE", typeof(string));
                            reserveDataTable.Columns.Add("REFNUM_2", typeof(string));
                            reserveDataTable.Columns.Add("REMARKS", typeof(string));
                            //  reserveDataTable.Columns.Add("RESERVE_1", typeof(string));
                            reserveDataTable.Columns.Add("Not Available-Reason", typeof(string));
                            reserveDataTables[reserveValue] = reserveDataTable;
                        }
                        reserveDataTables[reserveValue].Rows.Add(null, null, row["REFNUM"], row["RESERVE_1"], row["AC_NUM1"], row["RESERVE_5"], row["TXN_DATE"], row["RESERVE_6"], row["AUTH_CODE"], row["REFNUM_2"], null, null);
                    }
                    else if (ServiceType == "AOF")
                    {
                        if (!reserveDataTables.ContainsKey(reserveValue))
                        {
                            DataTable reserveDataTable = new DataTable();
                            reserveDataTable.Columns.Add("Box Barcode", typeof(string));
                            reserveDataTable.Columns.Add("FILE Barcode", typeof(string));
                            reserveDataTable.Columns.Add("ARN", typeof(string));
                            reserveDataTable.Columns.Add("AC_NUM1", typeof(string));
                            reserveDataTable.Columns.Add("REFNUM_3", typeof(string));
                            reserveDataTable.Columns.Add("AUTH_CODE", typeof(string));
                            //reserveDataTable.Columns.Add("RETAILER_ID", typeof(string));
                            reserveDataTable.Columns.Add("REFNUM_2", typeof(string));
                            //reserveDataTable.Columns.Add("AC_NUM1", typeof(string));
                            //  reserveDataTable.Columns.Add("NETWORK_NAME", typeof(string));
                            //reserveDataTable.Columns.Add("DEVICE_TYPE", typeof(string));
                            //reserveDataTable.Columns.Add("REFNUM_3", typeof(string));
                            //reserveDataTable.Columns.Add("TRACE_NO", typeof(string));
                            //reserveDataTable.Columns.Add("REFNUM_2", typeof(string));
                            //reserveDataTable.Columns.Add("RESERVE_8", typeof(string));
                            reserveDataTable.Columns.Add("RESERVE_2", typeof(string));
                            reserveDataTable.Columns.Add("RESERVE_3", typeof(string));
                            //reserveDataTable.Columns.Add("RESERVE_4", typeof(string));
                            //reserveDataTable.Columns.Add("RESERVE_5", typeof(string));
                            reserveDataTable.Columns.Add("REMARKS", typeof(string));
                            reserveDataTable.Columns.Add("Not Available-Reason", typeof(string));
                            //reserveDataTable.Columns.Add("TRACE_NO", typeof(string));
                            //reserveDataTable.Columns.Add("REFNUM_2", typeof(string));
                            reserveDataTables[reserveValue] = reserveDataTable;
                        }
                        reserveDataTables[reserveValue].Rows.Add(null, null, row["ARN"], row["AC_NUM1"], customerName, row["AUTH_CODE"], row["REFNUM_2"], row["RESERVE_2"], row["RESERVE_3"], null, null);
                    }



                    
                    
                }
                string userName = Session["Username"].ToString();
                string FolderPathName = string.Empty;
                string Folderusername = string.Empty;
                string currentPathName = string.Empty;
                string CurrentDatePath = string.Empty;
                string result = string.Empty;

                foreach (var kvp in reserveDataTables)
                {
                    DataTable dt1 = new DataTable();
                    List<string> value = new List<string>();
                    dt1 = kvp.Value;
                    BranchName = kvp.Key;
                    stringBranchName = BranchName.Replace(" ", "");
                    basePath = Server.MapPath(@"Files\RMU_NEW\");

                    if (ServiceType == "SR")
                    {
                        folderName = "SR";
                        FolderPathName = Path.Combine(basePath, folderName);
                        Folderusername = Session["Username"].ToString();
                        currentPathName = Path.Combine(FolderPathName, Folderusername);
                        CurrentDatePath = ProcessDate;
                        currentPathName = Path.Combine(currentPathName, CurrentDatePath);
                        FName = String.Format("SR_BR_" + stringBranchName + "_" + ProcessDate + ".xlsx", kvp.Key);

                        actuallPath = Path.Combine(currentPathName, FName);
                        SaveDataTableToFile(kvp.Value, actuallPath, ServiceType);
                    }
                    else if (ServiceType == "AOF")
                    {
                        folderName = "AOF";
                        FolderPathName = Path.Combine(basePath, folderName);
                        Folderusername = Session["Username"].ToString();
                        currentPathName = Path.Combine(FolderPathName, Folderusername);
                        CurrentDatePath = ProcessDate;
                        currentPathName = Path.Combine(currentPathName, CurrentDatePath);
                        FName = String.Format("AOF_BR_" + stringBranchName + "_" + ProcessDate + ".xlsx", kvp.Key);
                        actuallPath = Path.Combine(currentPathName, FName);
                        SaveDataTableToFile(kvp.Value, actuallPath, ServiceType);
                    }

                    //folderName = String.Format(userName + "_" + ServiceType + "_" + stringBranchName + "_" + ProcessDate);

                    //folderName = String.Format(userName + "_" + ServiceType + "_" +  ProcessDate);
                    //folderPath = Path.Combine(basePath, folderName);
                    //fileName = FName;
                    //actuallPath = Path.Combine(folderPath, fileName);
                    //SaveDataTableToFile(kvp.Value, actuallPath);
                    //string msg = objRMU.InsertRMUDetails(ProcessDate, ServiceType, folderPath, userName);

                }
                lblMsg.Visible = true;
                lblMsg.Text = objRMU.InsertRMUDetails(ProcessDate, ServiceType, currentPathName, userName);
                objRMU.BindGridDetail(grvRoot);
            }
            else
            {
                lblMsg.Visible = true;
                lblMsg.Text = "Please Fill Manditory Fields";
                lblMsg.ForeColor = System.Drawing.Color.Red;
            }


            //List<object[]> dataList = objRMU.BindGridDetails(ProcessDate, ServiceType, folderPath, userName);
            //DataTable dt1 = objRMU.ConvertListToDataTable(dataList);


            //if (dt1 != null && dt1.Rows.Count > 0)
            //{
            //    grvRoot.DataSource = dt1;
            //    grvRoot.DataBind();
            //}
            //else
            //{
            //    grvRoot.Visible = false;
            //}
        }

        public void SaveDataTableToFile(DataTable dt, string fileName, string ServiceType)
        {
            HttpResponse response = HttpContext.Current.Response;
            try
            {
                //DataTable dt1 = DS.Tables[0];

                using (XLWorkbook wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("Sheet1");

                    // Create a mapping between original column names and alias names
                    Dictionary<string, string> columnAliasMap = new Dictionary<string, string>
    {
        { "REFNUM", "SR.No" },
        { "REFNUM_3", "Customer Name" },
        { "AC_NUM1", "Account number" },
       // { "NETWORK_NAME", "Type of Request" },
        { "RESERVE_5", "Type of Request" },
        { "TXN_DATE", "SR Creation Date" },
        { "RESERVE_6", "SR Closed Date" },
        { "AUTH_CODE", "Branch Code" },
        { "ARN", "Customer ID" },
         // { "RETAILER_ID", "Customer ID" },
        { "RESERVE_2", "Product" },
        { "REFNUM_2", "Branch name"},
         // {"AUTH_CODE", "Customer ID"},
        { "RESERVE_3", "A/C Open Date" },
        { "RESERVE_1", "Customer Name" }
    };

                    // Adding column headers with alias names
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        string columnName = dt.Columns[i].ColumnName;
                        // Use alias name if it's available, otherwise use original column name
                        string columnAlias = columnAliasMap.ContainsKey(columnName) ? columnAliasMap[columnName] : columnName;
                        ws.Cell(1, i + 1).Value = columnAlias;

                        // Check if the column represents numeric data and set the number format
                        if (columnName == "AC_NUM1" || columnName == "REFNUM")
                        {
                            ws.Column(i + 1).Style.NumberFormat.Format = "0"; // Set number format for the column
                        }
                    }

                    // Adding data rows
                    for (int row = 0; row < dt.Rows.Count; row++)
                    {
                        for (int col = 0; col < dt.Columns.Count; col++)
                        {
                            ws.Cell(row + 2, col + 1).Value = dt.Rows[row][col].ToString();
                        }
                    }

                    // Save the workbook to the file path
                    wb.SaveAs(fileName);
                }




                //string ProcessDate = string.Empty;
                //string ServiceType = string.Empty;
                //string directoryPath = Path.GetDirectoryName(fileName);


                //if (!Directory.Exists(directoryPath))
                //{
                //    Directory.CreateDirectory(directoryPath);
                //}


                //using (StreamWriter sw = new StreamWriter(fileName))
                //{

                //  //  sw.WriteLine("ACCOUNT_NUMBER,CUSTOMER NAME,BRANCH CODE,BRANCH NAME,SR.NO,SR CREATION DATE,SR CLOSED DATE, REMARKS, Not Available-Reason")
                //  //   sw.WriteLine(row["AC_NUM1"] + "," + row["REFNUM_3"] + "," + row["TRACE_NO"] + "," + row["REFNUM_2"] + "," + row["REFNUM"] + "," + row["TXN_DATETIME"] + "," + row["TXN_SETTLED_DATE"] + "," + null + "," + null);


                //    sw.WriteLine("Box Barcode, FILE Barcode, SR.No, Customer Name, Account number, Type of Request, SR Creation Date, SR Closed Date, Branch Code, Branch name, REMARKS, Not Available-Reason");

                //    foreach (DataRow row in dt.Rows)
                //    {
                //        sw.WriteLine(null + "," + null + "," + row["REFNUM"] + "," + row["REFNUM_3"] + "," + row["AC_NUM1"] + "," + row["DEVICE_TYPE"] + "," + row["TXN_DATETIME"] + "," + row["TXN_SETTLED_DATE"] + "," + row["TRACE_NO"] + "," + row["REFNUM_2"] + "," + null + "," + null);
                //        //     sw.WriteLine(row["AC_NUM1"] + "," + row["REFNUM_3"] + "," + row["TRACE_NO"] + "," + row["REFNUM_2"] + "," + row["REFNUM"] + "," + row["TXN_DATETIME"] + "," + row["TXN_SETTLED_DATE"] + "," + null + "," + null);
                //    }

                //}

            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }


        public string GetValueForCell(DataRow row, DataColumn column)
        {
            switch (column.ColumnName)
            {
                case "Box Barcode":
                    return null;
                case "FILE Barcode":
                    return null;
                case "SR.No":
                    return row["REFNUM"].ToString();
                case "Customer Name":
                    return row["REFNUM_3"].ToString();
                case "Account number":
                    return row["AC_NUM1"].ToString();
                case "Type of Request":
                    return row["RESERVE_5"].ToString();
                case "SR Creation Date":
                    return row["TXN_DATE"].ToString();
                case "SR Closed Date":
                    return row["RESERVE_6"].ToString();
                case "Branch Code":
                    return row["TRACE_NO"].ToString();
                case "Branch name":
                    return row["REFNUM_2"].ToString();
                case "REMARKS":
                    return null;
                case "Not Available-Reason":
                    return null;
                default:
                    return null;
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {


        }

        static void SaveToReconRmuGen(string ProcessDate, string ServiceType, HttpContext context)
        {
            //// Get the username from the session or any other source where you store it
            //string UserName = context.Session["UserId"].ToString();

            //// Construct your SQL query to insert data into the Recon_Rmu_Gen table
            //string connectionString = "YourConnectionStringHere"; // Replace this with your actual connection string

            //using (SqlConnection connection = new SqlConnection(connectionString))
            //{
            //    string query = "INSERT INTO Recon_Rmu_Gen (ProcessDate, UserName, ServiceType) VALUES (@ProcessDate, @UserName, @ServiceType)";

            //    using (SqlCommand command = new SqlCommand(query, connection))
            //    {
            //        // Add parameters to prevent SQL injection
            //        command.Parameters.AddWithValue("@ProcessDate", ProcessDate);
            //        command.Parameters.AddWithValue("@UserName", UserName);
            //        command.Parameters.AddWithValue("@ServiceType", ServiceType);

            //        try
            //        {
            //            connection.Open();
            //            command.ExecuteNonQuery();
            //        }
            //        catch (Exception ex)
            //        {
            //            // Handle any exceptions, such as logging the error or displaying a message to the user
            //            // For example:
            //            // Response.Write("An error occurred while saving data: " + ex.Message);
            //        }
            //    }
            //}
        }

        protected void grvRoot_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            //try
            //{
            //    if (e.CommandName == "DownloadFile")
            //    {
            //        string zipFileName = string.Empty;
            //        string FileName = e.CommandArgument.ToString();
            //        string PathName = Path.Combine(FileName);

            //        string[] parts = PathName.Split('\\');
            //        zipFileName = parts[parts.Length - 1];
            //        string  zipFileNames = zipFileName + ".zip";
            //        //int rowIndex = Convert.ToInt32(e.CommandArgument);
            //        //string PDate = grvRoot.Rows[rowIndex].Cells[0].Text;

            //         //int rowIndex;
            //         //if (int.TryParse(e.CommandArgument.ToString(), out rowIndex))
            //         //{
            //         //    string PDate = grvRoot.Rows[rowIndex].Cells[0].Text;
            //         //    zipFileName = PDate + ".zip";
            //         //}
            //        if (Directory.Exists(PathName))
            //        {


            //            using (MemoryStream memoryStream = new MemoryStream())
            //            {
            //                using (ZipFile zip = new ZipFile())
            //                {
            //                    zip.AddDirectory(PathName);
            //                    zip.Save(memoryStream);
            //                }

            //                Response.Clear();
            //                Response.ContentType = "application/zip";
            //                Response.AppendHeader("Content-Disposition", "attachment; filename=" + zipFileNames);

            //                // Write the content of the memory stream to the response stream
            //                memoryStream.Seek(0, SeekOrigin.Begin);
            //                memoryStream.CopyTo(Response.OutputStream);

            //                lblMsg.Visible = true;
            //                lblMsg.Text = "The file has been Zipped and Downloaded";
            //                Response.Flush();
            //                Response.Close();
            //            }
            //            //string zipFileName = txtdate.Text + ".zip";
            //        //    using (MemoryStream memoryStream = new MemoryStream())
            //        //    {
            //        //    string basePathZip = @"E:\";
            //        //    string zipFilePathh = basePathZip;
            //        //    string zipFilePath = Server.MapPath("~/RMU/ZIP/" + zipFileName); // Path to the zip file
            //        //    using (ZipFile zip = new ZipFile())
            //        //    {
            //        //        zip.AddDirectory(PathName);
            //        //        zip.Save(memoryStream);
            //        //    }


            //        //    Response.Clear();
            //        //    Response.ContentType = "application/zip";
            //        //    Response.AppendHeader("Content-Disposition", "attachment; filename=" + zipFileNames);
            //        //    //Response.TransmitFile(memoryStream);
            //        //    lblMsg.Visible = true;
            //        //    lblMsg.Text = "The file  has been Zipped and Downloaded";
            //        //    Response.Flush();
            //        //    Response.End();

            //        //    File.Delete(zipFilePath);
            //        //}
            //        }
            //        else
            //        {
            //            // Response.Write("Folder does not exist.");
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    lblMsg.Visible = true;
            //    lblMsg.Text = ex.Message.ToString();

            //}
            try
            {
                if (e.CommandName == "DownloadFile")
                {
                    string zipFileName = string.Empty;
                    string FileName = e.CommandArgument.ToString(); // Assuming FileName is the full path.

                    if (Directory.Exists(FileName))
                    {
                        zipFileName = Path.GetFileName(FileName) + ".zip"; // Get only the file name for the zip file.

                        using (MemoryStream memoryStream = new MemoryStream())
                        {
                            using (ZipFile zip = new ZipFile())
                            {
                                zip.AddDirectory(FileName); // Add the directory to the zip file.
                                zip.Save(memoryStream); // Save the zip file to the memory stream.
                            }

                            Response.Clear();
                            Response.ContentType = "application/zip";
                            Response.AppendHeader("Content-Disposition", "attachment; filename=" + zipFileName);

                            // Write the content of the memory stream to the response stream
                            memoryStream.Seek(0, SeekOrigin.Begin);
                            memoryStream.CopyTo(Response.OutputStream);


                            lblMsg.Visible = true;
                            lblMsg.Text = "The file has been Zipped and Downloaded";

                            // Flush the response and close it.
                            Response.Flush();
                            Response.SuppressContent = true;
                            HttpContext.Current.ApplicationInstance.CompleteRequest();
                        }
                    }
                    else
                    {
                        lblMsg.Visible = true;
                        lblMsg.Text = "Folder does not exist.";
                    }
                }
            }
            catch (Exception ex)
            {
                lblMsg.Visible = true;
                lblMsg.Text = ex.Message.ToString();
            }
        }





    }
}