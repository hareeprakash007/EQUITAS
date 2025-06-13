using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ClosedXML.Excel;
using Recon_TaskOperations;
using System.IO;
using System.Data;
using System.Text;
using Excel;
using SpireXLS = Spire.Xls;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Xml;
using Spire.Xls;

namespace StarRECON.App_Class
{
    public class FileConverter
    {
        DataSet result = new DataSet();

        /*private string GetCellText(IXLCell cell)
        {
            string val = "";
            DateTime dtime;

            if (cell.DataType == XLDataType.DateTime)
            {
                
                if (cell.Style.DateFormat.Format != "General" && cell.Style.NumberFormat.NumberFormatId == -1)
                {
                    // libreOffice calc
                    
                    //val = cell.GetFormattedString(); // issue raised
                    val = cell.Value.ToString();
                }
                else if (cell.Style.DateFormat.Format == "" && cell.Style.NumberFormat.NumberFormatId != 0)
                {
                    // ms office excel 

                    //val = cell.GetFormattedString(); // issue raised
                    val = cell.Value.ToString();
                }
                else
                {
                    val = cell.Value.ToString();
                }
            }
            else
            {
                val = cell.Value.ToString();
            }

            
            if (val == null)
                val = "";

            return val;
        }*/

        public class BulkFileWriter
        {
            public string _fName;
            public int Loop;
            public List<string> listStr;

            public BulkFileWriter(string fileName)
            {
                _fName = fileName;
                listStr = new List<string>();
                Loop = 0;
            }

            public void insertLine(string _newLine)
            {
                Loop += 1;
                listStr.Add(_newLine);

                if (Loop == 1000)
                {
                    Loop = 0;
                    File.AppendAllLines(_fName, listStr.ToArray());
                    listStr.Clear();
                }
            }

            public void finishInsert()
            {
                if (listStr.Count > 0)
                {
                    File.AppendAllLines(_fName, listStr.ToArray());
                    listStr.Clear();
                    Loop = 0;
                }
            }
        }
        public void RoundFigureConvert(string file, string xLSavePath, string outputpath, string filename)
        {
            SpireXLS.Workbook workbook = new SpireXLS.Workbook();
            workbook.LoadFromFile(file);


            SpireXLS.Worksheet sheet = workbook.Worksheets[0];
            for (int row = 1; row <= sheet.LastRow; row++)
            {

                CellRange cell = sheet.Range[row, 9];
                if (cell.NumberValue != double.NaN)
                {
                    cell.NumberFormat = "0.00";
                }
            }
            sheet.SaveToFile(outputpath, "^", Encoding.UTF8);
            StreamReader file1 = new StreamReader(outputpath);
            string str = file1.ReadToEnd();
            file1.Close();
            str = str.Replace("\"", "");
            StreamWriter sw = File.CreateText(outputpath);
            sw.WriteLine(str);
            sw.Close();
        }
        public void rptvsglRoundFigureConvert(string file, string xLSavePath, string outputpath, string filename)
        {
            SpireXLS.Workbook workbook = new SpireXLS.Workbook();
            workbook.LoadFromFile(file);


            SpireXLS.Worksheet sheet = workbook.Worksheets[0];
            for (int row = 1; row <= sheet.LastRow; row++)
            {

                CellRange cell = sheet.Range[row, 3];
                if (cell.NumberValue != double.NaN)
                {
                    cell.NumberFormat = "0.00";
                }
            }
            sheet.SaveToFile(outputpath, "^", Encoding.UTF8);
            StreamReader file1 = new StreamReader(outputpath);
            string str = file1.ReadToEnd();
            file1.Close();
            str = str.Replace("\"", "");
            StreamWriter sw = File.CreateText(outputpath);
            sw.WriteLine(str);
            sw.Close();
        }
        public void rptvsglLoanRoundFigureConvert(string file, string xLSavePath, string outputpath, string filename)
        {
            SpireXLS.Workbook workbook = new SpireXLS.Workbook();
            workbook.LoadFromFile(file);


            SpireXLS.Worksheet sheet = workbook.Worksheets[0];
            int[] targetColumns = { 22, 24, 26, 28, 29, 30, 31, 36, 37, 78, 79 };

            for (int row = 1; row <= sheet.LastRow; row++)
            {

                //CellRange cell = sheet.Range[row, 3];
                //if (cell.NumberValue != double.NaN)
                //{
                //    cell.NumberFormat = "0.00";
                //}
                foreach (int col in targetColumns)
                {
                    CellRange cell = sheet.Range[row, col];

                    // Apply format if the cell contains a number and is not empty
                    if (!double.IsNaN(cell.NumberValue))
                    {
                        cell.NumberFormat = "0.00";
                    }
                }
            }
            sheet.SaveToFile(outputpath, "^", Encoding.UTF8);
            StreamReader file1 = new StreamReader(outputpath);
            string str = file1.ReadToEnd();
            file1.Close();
            str = str.Replace("\"", "");
            StreamWriter sw = File.CreateText(outputpath);
            sw.WriteLine(str);
            sw.Close();
        }
        //NEFT RBI STATEMENT
        public void NEFTRoundFigureConvert(string file, string xLSavePath, string outputpath, string filename)
        {
            SpireXLS.Workbook workbook = new SpireXLS.Workbook();
            workbook.LoadFromFile(file);

            SpireXLS.Worksheet sheet = workbook.Worksheets[0];

            // Define the range of columns you want to format (6, 7, 8, etc.)
            int[] columnsToFormat = { 6, 7, 8 };

            for (int row = 17; row <= sheet.LastRow; row++)
            {
                foreach (int column in columnsToFormat)
                {
                    CellRange cell = sheet.Range[row, column];
                    if (cell.NumberValue != double.NaN)
                    {
                        cell.NumberFormat = "0.00";
                    }
                }
            }

            sheet.SaveToFile(outputpath, "^", Encoding.UTF8);

            StreamReader file1 = new StreamReader(outputpath);
            string str = file1.ReadToEnd();
            file1.Close();
            str = str.Replace("\"", "");

            StreamWriter sw = File.CreateText(outputpath);
            sw.WriteLine(str);
            sw.Close();

        }

        public bool ExcelReader_Radiant(String srcFilePath, string destFilePath)
        {
            if (!System.IO.File.Exists(srcFilePath))
            {
                return false;
            }

            string singleLine = "";
            bool Isfirstcell = false;

            string traceStartIdentifier = "S.No";

            string deviceType = "";

            string lineIs = "Unnecessary";

            string[] skipRow = new string[]{
                "RADIANT",
                "CLIENT NAME",
                "PICKUP DATE"
            };

            string[] skipCol = new string[]{
                "A",
                "M",
                "N",
                "O",
                "P",
                "Q",
                "R",
                "S",
                "T",
                "U"
            };

            string traceOn = "not";

            BulkFileWriter bulkFileWriter = new BulkFileWriter(destFilePath);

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
                            var tempTxt = GetCellText(cell).Replace("\n", "").Replace("\r", "").Trim();
                            if (skipRow.Contains(tempTxt))
                            {
                                break;
                            }

                            if (Isfirstcell)
                            {
                                Isfirstcell = false;
                                if (tempTxt == "")
                                {
                                    break;
                                }
                            }

                            if (tempTxt == traceStartIdentifier)
                            {
                                traceOn = "started";
                            }

                            if (skipCol.Contains(cell.Address.ColumnLetter))
                            {
                                continue;
                            }

                            if (traceOn == "started")
                            {
                                singleLine += "^" + tempTxt;
                            }
                        }
                        if (singleLine != "")
                        {
                            singleLine = singleLine.Remove(0, 1);
                            bulkFileWriter.insertLine(singleLine);
                            singleLine = "";
                        }
                    }
                    bulkFileWriter.finishInsert();
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public bool ExcelReader_WL(String srcFilePath, string destFilePath)
        {
            if (!System.IO.File.Exists(srcFilePath))
            {
                return false;
            }

            string singleLine = "";
            bool Isfirstcell = false;

            string traceStartIdentifier = "InvoiceID";

            string deviceType = "";

            string lineIs = "Unnecessary";

            string[] skipRow = new string[]{
               
            };

            string[] skipCol = new string[]{
              
            };

            string traceOn = "not";

            BulkFileWriter bulkFileWriter = new BulkFileWriter(destFilePath);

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
                            var tempTxt = GetCellText(cell).Replace("\n", "").Replace("\r", "").Trim();
                            if (skipRow.Contains(tempTxt))
                            {
                                break;
                            }

                            if (Isfirstcell)
                            {
                                Isfirstcell = false;
                                if (tempTxt == "")
                                {
                                    break;
                                }
                            }

                            if (tempTxt == traceStartIdentifier)
                            {
                                traceOn = "started";
                            }

                            if (skipCol.Contains(cell.Address.ColumnLetter))
                            {
                                continue;
                            }

                            if (traceOn == "started")
                            {
                                singleLine += "^" + tempTxt;
                            }
                        }
                        if (singleLine != "")
                        {
                            singleLine = singleLine.Remove(0, 1);
                            bulkFileWriter.insertLine(singleLine);
                            singleLine = "";
                        }
                    }
                    bulkFileWriter.finishInsert();
                }
            }
            catch (Exception ex)
            {
                var tt = ex.Message;
                return false;
            }
            return true;
        }

        public bool ExcelReader_RAWOutputsheet(IXLWorksheet worksheet, string destFilePath, string fieldSep = "^")
        {


            string singleLine = "";

            BulkFileWriter bulkFileWriter = new BulkFileWriter(destFilePath);

            try
            {

                IXLWorksheet workSheet = worksheet;
                int lastrow = workSheet.LastRowUsed().RowNumber();
                int lastcol = workSheet.LastColumnUsed().ColumnNumber();
                foreach (IXLRow row in workSheet.Rows(1, lastrow))
                {
                    if (!row.IsEmpty())
                    {
                        //(IXLCell cell in row.Cells(1,lastcol)
                        // foreach (IXLCell cell in row.Cells(false))
                        foreach (IXLCell cell in row.Cells(1, lastcol))
                        {
                            var tempTxt = GetCellText(cell).Replace("\n", "").Replace("\r", "").Trim();
                            singleLine += fieldSep + tempTxt;
                        }
                        if (singleLine != "")
                        {
                            singleLine = singleLine.Remove(0, 1);
                            bulkFileWriter.insertLine(singleLine);
                            singleLine = "";
                        }
                    }
                }
                bulkFileWriter.finishInsert();

            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        public bool ExcelReader_RAWOutput(String srcFilePath, string destFilePath, string fieldSep = "^")
        {
            if (!System.IO.File.Exists(srcFilePath))
            {
                return false;
            }

            string singleLine = "";

            BulkFileWriter bulkFileWriter = new BulkFileWriter(destFilePath);

            try
            {
                using (XLWorkbook workBook = new XLWorkbook(srcFilePath))
                {
                    IXLWorksheet workSheet = workBook.Worksheet(1);
                    int lastrow = workSheet.LastRowUsed().RowNumber();
                    int lastcol = workSheet.LastColumnUsed().ColumnNumber();
                    foreach (IXLRow row in workSheet.Rows(1, lastrow))
                    {
                        if (!row.IsEmpty())
                        {
                            //(IXLCell cell in row.Cells(1,lastcol)
                            // foreach (IXLCell cell in row.Cells(false))
                            foreach (IXLCell cell in row.Cells(1, lastcol))
                            {
                                var tempTxt = GetCellText(cell).Replace("\n", "").Replace("\r", "").Trim();
                                singleLine += fieldSep + tempTxt;
                            }
                            if (singleLine != "")
                            {
                                singleLine = singleLine.Remove(0, 1);
                                bulkFileWriter.insertLine(singleLine);
                                singleLine = "";
                            }
                        }
                    }
                    bulkFileWriter.finishInsert();
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public string ExcelReader_RAWBR(String srcFilePath, string destFilePath1, string fName)
        {
            string _newFile = string.Empty;
            string sheetFileName = string.Empty;
            string sheetFileName1 = string.Empty;

            try
            {
                srcFilePath = Path.Combine(srcFilePath, fName);
                using (XLWorkbook workBook = new XLWorkbook(srcFilePath))
                {
                    // Check if the workbook contains at least two sheets
                    if (workBook.Worksheets.Count >= 2)
                    {
                        // Fetch the names of the first two sheets
                        string firstSheetName = workBook.Worksheet(1).Name;
                        string secondSheetName = workBook.Worksheet(2).Name;

                        if (firstSheetName == "SR")
                        {
                            string[] parts = fName.Split('_');
                            if (parts.Length >= 2)
                            {
                                string separatedPart = string.Join("_", parts, 1, parts.Length - 1);
                                //parts[parts.Length - 1];
                                sheetFileName = "SR_" + separatedPart;
                                //sheetFileName = sheetFileName.Replace(".XLSX", ".csv");
                            }
                        }
                        if (secondSheetName == "AOF")
                        {
                            string[] parts = fName.Split('_');
                            if (parts.Length >= 2)
                            {
                                string separatedPart = string.Join("_", parts, 1, parts.Length - 1);
                                //parts[parts.Length - 1];
                                sheetFileName1 = "AOF_" + separatedPart;
                                //sheetFileName1 = sheetFileName1.Replace(".XLSX", ".csv");
                            }
                        }




                    }
                    else
                    {
                        Console.WriteLine("The workbook does not contain at least two sheets.");
                    }


                    // SeparateSheetIntoNewFile(workBook.Worksheet(1), Path.Combine(destFilePath1, sheetFileName));
                    string _newFile1 = Path.Combine(destFilePath1, sheetFileName);

                    string s1 = string.Empty;
                    string s2 = string.Empty;

                    if (_newFile1 != "")
                    {
                        s1 = _newFile1.Replace(".XLSX", ".CSV");

                        ExcelReader_RAWOutputsheet(workBook.Worksheet(1), s1);
                        // getExcelData(destFilePath1 + "\\" + sheetFileName.Trim().ToUpper(), destFilePath1, s1, sheetFileName.Trim().ToUpper());
                    }
                    // SeparateSheetIntoNewFile(workBook.Worksheet(2), Path.Combine(destFilePath1, sheetFileName1));
                    string _newFile2 = Path.Combine(destFilePath1, sheetFileName1);
                    if (_newFile2 != "")
                    {
                        s2 = _newFile2.Replace(".XLSX", ".CSV");
                        ExcelReader_RAWOutputsheet(workBook.Worksheet(2), s2);
                        // getExcelData(destFilePath1 + "\\" + sheetFileName1.Trim().ToUpper(), destFilePath1, s2, sheetFileName1.Trim().ToUpper());
                    }
                    _newFile = s1 + ";" + s2;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
            return _newFile;
        }
        public void SeparateSheetIntoNewFile(IXLWorksheet worksheet, string filePath)
        {
            try
            {
                using (XLWorkbook newWorkbook = new XLWorkbook())
                {
                    // Add the worksheet data to the new workbook
                    var newWorksheet = newWorkbook.Worksheets.Add("Sheet1");
                    var sourceRange = worksheet.RangeUsed();
                    var destinationCell = newWorksheet.Cell(1, 1);
                    sourceRange.CopyTo(destinationCell);

                    // Save the new workbook to a file
                    newWorkbook.SaveAs(filePath);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }



        public bool ExcelReader_RAWOutputRMU(String srcFilePath, string destFilePath1, string destFilePath2, string fieldSep = "^")
        {
            if (!System.IO.File.Exists(srcFilePath))
            {
                return false;
            }

            string singleLine = "";

            BulkFileWriter bulkFileWriter1 = new BulkFileWriter(destFilePath1);
            BulkFileWriter bulkFileWriter2 = new BulkFileWriter(destFilePath2); // Create a writer for the second destination file

            try
            {
                using (XLWorkbook workBook = new XLWorkbook(srcFilePath))
                {
                    // Read data from the first sheet
                    IXLWorksheet workSheet1 = workBook.Worksheet(1);
                    int lastrow1 = workSheet1.LastRowUsed().RowNumber();
                    int lastcol1 = workSheet1.LastColumnUsed().ColumnNumber();
                    foreach (IXLRow row in workSheet1.Rows(1, lastrow1))
                    {
                        if (!row.IsEmpty())
                        {
                            foreach (IXLCell cell in row.Cells(1, lastcol1))
                            {
                                var tempTxt = GetCellText(cell).Replace("\n", "").Replace("\r", "").Trim();
                                singleLine += fieldSep + tempTxt;
                            }
                            if (singleLine != "")
                            {
                                singleLine = singleLine.Remove(0, 1);
                                bulkFileWriter1.insertLine(singleLine);
                                singleLine = "";
                            }
                        }
                    }

                    // Read data from the second sheet
                    IXLWorksheet workSheet2 = workBook.Worksheet(2);
                    int lastrow2 = workSheet2.LastRowUsed().RowNumber();
                    int lastcol2 = workSheet2.LastColumnUsed().ColumnNumber();
                    foreach (IXLRow row in workSheet2.Rows(1, lastrow2))
                    {
                        if (!row.IsEmpty())
                        {
                            foreach (IXLCell cell in row.Cells(1, lastcol2))
                            {
                                var tempTxt = GetCellText(cell).Replace("\n", "").Replace("\r", "").Trim();
                                singleLine += fieldSep + tempTxt;
                            }
                            if (singleLine != "")
                            {
                                singleLine = singleLine.Remove(0, 1);
                                bulkFileWriter2.insertLine(singleLine);
                                singleLine = "";
                            }
                        }
                    }

                    bulkFileWriter1.finishInsert();
                    bulkFileWriter2.finishInsert();
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        //public bool ExcelReader_RAWOutputRMUAOF(String srcFilePath, string destFilePath2, string fieldSep = "^")
        //{
        //    if (!System.IO.File.Exists(srcFilePath))
        //    {
        //        return false;
        //    }

        //    string singleLine = "";

        //    BulkFileWriter bulkFileWriter2 = new BulkFileWriter(destFilePath2);
        //    //BulkFileWriter bulkFileWriter2 = new BulkFileWriter(destFilePath2);

        //    try
        //    {
        //        using (XLWorkbook workBook = new XLWorkbook(srcFilePath))
        //        {
        //            IXLWorksheet workSheet = workBook.Worksheet(1);
        //            int lastrow = workSheet.LastRowUsed().RowNumber();
        //            int lastcol = workSheet.LastColumnUsed().ColumnNumber();
        //            foreach (IXLRow row in workSheet.Rows(2, lastrow))
        //            {
        //                if (!row.IsEmpty())
        //                {
        //                    //(IXLCell cell in row.Cells(1,lastcol)
        //                    // foreach (IXLCell cell in row.Cells(false))
        //                    foreach (IXLCell cell in row.Cells(1, lastcol))
        //                    {
        //                        var tempTxt = GetCellText(cell).Replace("\n", "").Replace("\r", "").Trim();
        //                        singleLine += fieldSep + tempTxt;
        //                    }
        //                    if (singleLine != "")
        //                    {
        //                        singleLine = singleLine.Remove(0, 1);
        //                        bulkFileWriter2.insertLine(singleLine);
        //                        singleLine = "";
        //                    }
        //                }
        //            }
        //            bulkFileWriter2.finishInsert();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return false;
        //    }
        //    return true;
        //}

        public string GetCellText(IXLCell cell)
        {
            string val = "";
            DateTime dtime;
            if (cell.Style.DateFormat.Format == "General" || cell.Style.DateFormat.Format == "")
            {
                if (cell.DataType == XLDataType.DateTime)
                {
                    DateTime cellDate = cell.GetDateTime();
                    val = cellDate.ToString("dd-MM-yyyy HH:mm:ss");
                }
                else
                {
                    val = cell.Value.ToString().Trim();
                }
            }
            else
            {
                if (cell.DataType == XLDataType.DateTime)
                {
                    DateTime cellDate = cell.GetDateTime();
                    val = cellDate.ToString("dd-MM-yyyy HH:mm:ss");
                }
                else
                {
                    double number;
                    if (double.TryParse(cell.Value.ToString(), out number))
                    {
                        if (cell.TryGetValue<DateTime>(out dtime))
                        {
                            val = DateTime.FromOADate(double.Parse(cell.Value.ToString())).ToString("dd-MM-yyyy HH:mm:ss");
                        }
                        else
                        {
                            val = cell.Value.ToString().Trim();
                        }
                    }
                    else
                    {
                        val = cell.Value.ToString().Trim();
                    }
                }
            }
            if (val == null)
                val = "";

            return val;
        }

        private string GetCellTextForOpenXML(Cell c, SharedStringItem[] saSST)
        {
            if (c == null)
            {
                return string.Empty;
            }
            string val = "";

            if ((c.DataType != null) && (c.DataType == CellValues.SharedString))
            {
                int ssid;
                if (int.TryParse(c.CellValue.Text, out ssid))
                {
                    if (saSST != null && ssid >= 0 && ssid < saSST.Length)
                    {
                        val = saSST[ssid].InnerText;
                    }
                }
            }
            else if ((c.DataType != null) && c.DataType == CellValues.InlineString)
            {
                val = c.InnerText;
            }
            else if (c.CellValue != null)
            {
                val = c.CellValue.Text;
            }

            if (val == null)
                val = "";

            return val;
        }


     

        public bool ExcelReader_NonESFB(string srcFilePath, string destFilePath)
        {
            try
            {
                string singleLine = "";
                bool Isfirstcell = false;


                string traceStartIdentifier = "Description";
                string traceEndIdentifier = "Final Settlement Amount";

                string lineIs = "Unnecessary";

                string excelStage = "INFO";

                /**
                 *  INFO -  ROW LIKE EMPTY, SOME INFO ABOUT REPORT/DATA BEFORE TABLE 
                 *  ENDOFINFO  -  SEEKING FOR START TRACER
                 *  STARTTRACER  -  ON ROW OF START TRACER
                 *  DATA  - ON DATA ROW
                 *  ENDOFDATA
                 *  ENDTRACER 
                 *  UNNECESSARY
                 */

                string[] infoRow = new string[]{
                "Login Details:",
                "User Id:",
                "IFSC:",
                "Report Generated Time:",
                "Search Criteria:",
                "Batch Number:"
                };

                string[] eofInfo = new string[] { "Transaction Form:" };

                //Open the Excel file using ClosedXML.
                using (XLWorkbook workBook = new XLWorkbook(srcFilePath))
                {
                    //Read the first Sheet from Excel file.
                    IXLWorksheet workSheet = workBook.Worksheet(1);
                    DateTime dtime;
                    string text;
                    bool exitForLoopLvl2 = false;
                    string markDelStartAddressColumnLetter = "A";
                    int markDelStartAddressRowNumber = 1;
                    string markDelEndAddressColumnLetter = "";
                    int markDelEndAddressRowNumber = 1;

                    var rangeUsed = workSheet.RangeUsed();
                    IXLCell lastCellUsed = rangeUsed.LastCellUsed();
                    File.WriteAllLines(destFilePath, workSheet.Rows(1, lastCellUsed.Address.RowNumber)
                            .Select(r => string.Join("^", r.Cells("A", lastCellUsed.Address.ColumnLetter)
                            .Select(cell =>
                            {
                                var cellValue = GetCellText(cell).Replace("\n", "").Replace("\r", "").Trim();
                                return cellValue.Contains(",") ? "" + cellValue + "" : cellValue;
                            }))));
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }


        public bool ExcelReader_NEFTInward(string srcFilePath, string destFilePath)
        {
            try
            {
                string singleLine = "";
                bool Isfirstcell = false;


                string traceStartIdentifier = "Description";
                string traceEndIdentifier = "Final Settlement Amount";

                string lineIs = "Unnecessary";

                string excelStage = "INFO";

                /**
                 *  INFO -  ROW LIKE EMPTY, SOME INFO ABOUT REPORT/DATA BEFORE TABLE 
                 *  ENDOFINFO  -  SEEKING FOR START TRACER
                 *  STARTTRACER  -  ON ROW OF START TRACER
                 *  DATA  - ON DATA ROW
                 *  ENDOFDATA
                 *  ENDTRACER 
                 *  UNNECESSARY
                 */

                string[] infoRow = new string[]{
                "Login Details:",
                "User Id:",
                "IFSC:",
                "Report Generated Time:",
                "Search Criteria:",
                "Batch Number:"
                };

                string[] eofInfo = new string[] { "Transaction From:" };

                //Open the Excel file using ClosedXML.
                using (XLWorkbook workBook = new XLWorkbook(srcFilePath))
                {
                    //Read the first Sheet from Excel file.
                    IXLWorksheet workSheet = workBook.Worksheet(1);
                    DateTime dtime;
                    string text;
                    bool exitForLoopLvl2 = false;
                    string markDelStartAddressColumnLetter = "A";
                    int markDelStartAddressRowNumber = 1;
                    string markDelEndAddressColumnLetter = "";
                    int markDelEndAddressRowNumber = 1;
                    foreach (IXLRow row in workSheet.Rows())
                    {
                        exitForLoopLvl2 = false;
                        foreach (IXLCell cell in row.Cells())
                        {
                            var tempTxt = GetCellText(cell).Trim();

                            switch (excelStage)
                            {
                                case "INFO":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        if (infoRow.Contains(tempTxt))
                                        {
                                            //r.Remove();
                                            exitForLoopLvl2 = true;
                                        }

                                        if (eofInfo.Contains(tempTxt))
                                        {
                                            excelStage = "ENDOFINFO";
                                            //r.Remove();
                                            exitForLoopLvl2 = true;
                                        }
                                    }
                                    else
                                    {
                                        //r.Remove();
                                        exitForLoopLvl2 = true;
                                    }
                                    break;
                                case "ENDOFINFO":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        if (tempTxt.ToLower() == "inward credit transactions")
                                        {
                                            excelStage = "STARTTRACER";
                                            // r.Remove();
                                            //IXLCell lCell = row.LastCell();
                                            //markDelEndAddress = lCell.Address.ColumnLetter + lCell.Address.RowNumber;
                                            //workSheet.Range(markDelStartAddress + ":" + markDelEndAddress).Delete(XLShiftDeletedCells.ShiftCellsUp);
                                            exitForLoopLvl2 = true;
                                        }
                                    }
                                    break;
                                case "STARTTRACER":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        IXLCell sCell = row.FirstCell();
                                        markDelStartAddressColumnLetter = sCell.Address.ColumnLetter;
                                        markDelStartAddressRowNumber = sCell.Address.RowNumber;
                                        excelStage = "DATA";
                                        exitForLoopLvl2 = true;
                                    }
                                    break;
                                case "DATA":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        exitForLoopLvl2 = true;
                                        IXLCell lCell = row.LastCellUsed();
                                        markDelEndAddressColumnLetter = lCell.Address.ColumnLetter;
                                        markDelEndAddressRowNumber = lCell.Address.RowNumber;
                                    }
                                    else
                                    {
                                        excelStage = "ENDOFDATA";
                                        //markDelStartAddress = cell.Address.ColumnLetter + cell.Address.RowNumber;
                                    }
                                    break;
                                case "ENDOFDATA":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        if (tempTxt.ToLower() == "end of records")
                                        {
                                            excelStage = "UNNECESSARY";
                                            //r.Remove();
                                            exitForLoopLvl2 = true;
                                        }
                                    }
                                    break;
                                case "UNNECESSARY":
                                    //r.Remove();
                                    exitForLoopLvl2 = true;
                                    break;
                            }

                            if (exitForLoopLvl2) break;
                        }

                        if (excelStage == "UNNECESSARY")
                        {
                            break;
                        }

                    }
                    //IXLRange iRange = workSheet.RangeUsed();
                    //IXLRangeAddress iRAddress = iRange.RangeAddress;
                    //IXLAddress iAddress = iRAddress.LastAddress;
                    //markDelEndAddress = iAddress.ColumnLetter + iAddress.RowNumber;
                    //workSheet.Range(markDelStartAddress + ":" + markDelEndAddress).Delete(XLShiftDeletedCells.ShiftCellsUp);
                    //workBook.Save();
                    File.WriteAllLines(destFilePath, workSheet.Rows(markDelStartAddressRowNumber, markDelEndAddressRowNumber)
                            .Select(r => string.Join("^", r.Cells(markDelStartAddressColumnLetter, markDelEndAddressColumnLetter)
                            .Select(cell =>
                            {
                                var cellValue = GetCellText(cell).Replace("\n", "").Replace("\r", "").Trim();
                                return cellValue.Contains(",") ? "" + cellValue + "" : cellValue;
                            }))));
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public bool ExcelReader_NEFTOutward(string srcFilePath, string destFilePath_debit, string destFilePath_return)
        {
            try
            {
                string singleLine = "";
                bool Isfirstcell = false;


                string traceStartIdentifier = "Description";
                string traceEndIdentifier = "Final Settlement Amount";

                string lineIs = "Unnecessary";

                string excelStage = "INFO";

                /**
                 *  INFO -  ROW LIKE EMPTY, SOME INFO ABOUT REPORT/DATA BEFORE TABLE 
                 *  ENDOFINFO  -  SEEKING FOR START TRACER
                 *  DEBIT_STARTTRACER  -  ON ROW OF START TRACER FOR DEBIT
                 *  DEBIT_DATA  - ON DATA ROW OF DEBIT
                 *  DEBIT_ENDOFDATA  - OF DEBIT
                 *  DEBIT_ENDTRACER - DEBIT TRACER END
                 *  CALCINFO -  INFO ABOUT DEBIT 
                 *  ENDOFCALCINFO -  INFO ABOUT DEBIT 
                 *  RETURN_STARTTRACER -  ON ROW OF START TRACER FOR RETURN
                 *  RETURN_DATA  - ON DATA ROW OF RETURN
                 *  RETURN_ENDOFDATA  - OF RETURN
                 *  RETURN_ENDTRACER - RETURN TRACER END
                 *  UNNECESSARY
                 */

                string[] infoRow = new string[]{
                "Login Details:",
                "User Id:",
                "IFSC:",
                "Report Generated Time:",
                "Search Criteria:",
                "App Id/User Id:",
                "Batch Number:"
                };

                string[] eofInfo = new string[] { "Transaction Form:" };

                //Open the Excel file using ClosedXML.
                using (XLWorkbook workBook = new XLWorkbook(srcFilePath))
                {
                    //Read the first Sheet from Excel file.
                    IXLWorksheet workSheet = workBook.Worksheet(1);
                    DateTime dtime;
                    string text;
                    bool exitForLoopLvl2 = false;
                    string markDelStartAddressColumnLetter_Debit = "A";
                    int markDelStartAddressRowNumber_Debit = 1;
                    string markDelEndAddressColumnLetter_Debit = "";
                    int markDelEndAddressRowNumber_Debit = 1;
                    string markDelStartAddressColumnLetter_Return = "A";
                    int markDelStartAddressRowNumber_Return = 1;
                    string markDelEndAddressColumnLetter_Return = "";
                    int markDelEndAddressRowNumber_Return = 1;
                    foreach (IXLRow row in workSheet.Rows())
                    {
                        exitForLoopLvl2 = false;
                        foreach (IXLCell cell in row.Cells())
                        {
                            var tempTxt = GetCellText(cell).Trim();

                            switch (excelStage)
                            {
                                case "INFO":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        if (infoRow.Contains(tempTxt))
                                        {
                                            //r.Remove();
                                            exitForLoopLvl2 = true;
                                        }

                                        if (eofInfo.Contains(tempTxt))
                                        {
                                            excelStage = "ENDOFINFO";
                                            //r.Remove();
                                            exitForLoopLvl2 = true;
                                        }
                                    }
                                    else
                                    {
                                        //r.Remove();
                                        exitForLoopLvl2 = true;
                                    }
                                    break;
                                case "ENDOFINFO":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        if (tempTxt.ToLower() == "outward debit transactions")
                                        {
                                            excelStage = "DEBIT_STARTTRACER";
                                            // r.Remove();
                                            //IXLCell lCell = row.LastCell();
                                            //markDelEndAddress = lCell.Address.ColumnLetter + lCell.Address.RowNumber;
                                            //workSheet.Range(markDelStartAddress + ":" + markDelEndAddress).Delete(XLShiftDeletedCells.ShiftCellsUp);
                                            exitForLoopLvl2 = true;
                                        }
                                    }
                                    break;
                                case "DEBIT_STARTTRACER":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        IXLCell sCell = row.FirstCell();
                                        markDelStartAddressColumnLetter_Debit = sCell.Address.ColumnLetter;
                                        markDelStartAddressRowNumber_Debit = sCell.Address.RowNumber;
                                        excelStage = "DEBIT_DATA";
                                        exitForLoopLvl2 = true;
                                    }
                                    break;
                                case "DEBIT_DATA":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        exitForLoopLvl2 = true;
                                        IXLCell lCell = row.LastCellUsed();
                                        markDelEndAddressColumnLetter_Debit = lCell.Address.ColumnLetter;
                                        markDelEndAddressRowNumber_Debit = lCell.Address.RowNumber;
                                    }
                                    else
                                    {
                                        excelStage = "DEBIT_ENDOFDATA";
                                        //markDelStartAddress = cell.Address.ColumnLetter + cell.Address.RowNumber;
                                    }
                                    break;
                                case "DEBIT_ENDOFDATA":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        if (tempTxt.ToLower() == "end of records")
                                        {
                                            excelStage = "CALCINFO";
                                            //r.Remove();
                                            exitForLoopLvl2 = true;
                                        }
                                    }
                                    break;
                                case "CALCINFO":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        exitForLoopLvl2 = true;
                                    }
                                    else
                                    {
                                        excelStage = "ENDOFCALCINFO";
                                    }
                                    break;
                                case "ENDOFCALCINFO":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        if (tempTxt.ToLower() == "outward return transactions")
                                        {
                                            excelStage = "RETURN_STARTTRACER";
                                            // r.Remove();
                                            //IXLCell lCell = row.LastCell();
                                            //markDelEndAddress = lCell.Address.ColumnLetter + lCell.Address.RowNumber;
                                            //workSheet.Range(markDelStartAddress + ":" + markDelEndAddress).Delete(XLShiftDeletedCells.ShiftCellsUp);
                                            exitForLoopLvl2 = true;
                                        }
                                    }
                                    break;
                                case "RETURN_STARTTRACER":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        IXLCell sCell = row.FirstCell();
                                        markDelStartAddressColumnLetter_Return = sCell.Address.ColumnLetter;
                                        markDelStartAddressRowNumber_Return = sCell.Address.RowNumber;
                                        excelStage = "RETURN_DATA";
                                        exitForLoopLvl2 = true;
                                    }
                                    break;
                                case "RETURN_DATA":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        exitForLoopLvl2 = true;
                                        IXLCell lCell = row.LastCellUsed();
                                        markDelEndAddressColumnLetter_Return = lCell.Address.ColumnLetter;
                                        markDelEndAddressRowNumber_Return = lCell.Address.RowNumber;
                                    }
                                    else
                                    {
                                        excelStage = "RETURN_ENDOFDATA";
                                        //markDelStartAddress = cell.Address.ColumnLetter + cell.Address.RowNumber;
                                    }
                                    break;
                                case "RETURN_ENDOFDATA":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        if (tempTxt.ToLower() == "end of records")
                                        {
                                            excelStage = "UNNECESSARY";
                                            //r.Remove();
                                            exitForLoopLvl2 = true;
                                        }
                                    }
                                    break;
                                case "UNNECESSARY":
                                    //r.Remove();
                                    exitForLoopLvl2 = true;
                                    break;
                            }

                            if (exitForLoopLvl2) break;
                        }

                        if (excelStage == "UNNECESSARY")
                        {
                            break;
                        }

                    }
                    //IXLRange iRange = workSheet.RangeUsed();
                    //IXLRangeAddress iRAddress = iRange.RangeAddress;
                    //IXLAddress iAddress = iRAddress.LastAddress;
                    //markDelEndAddress = iAddress.ColumnLetter + iAddress.RowNumber;
                    //workSheet.Range(markDelStartAddress + ":" + markDelEndAddress).Delete(XLShiftDeletedCells.ShiftCellsUp);
                    //workBook.Save();
                    File.WriteAllLines(destFilePath_debit, workSheet.Rows(markDelStartAddressRowNumber_Debit, markDelEndAddressRowNumber_Debit)
                            .Select(r => string.Join("^", r.Cells(markDelStartAddressColumnLetter_Debit, markDelEndAddressColumnLetter_Debit)
                            .Select(cell =>
                            {
                                var cellValue = GetCellText(cell).Replace("\n", "").Replace("\r", "").Trim();
                                return cellValue.Contains(",") ? "" + cellValue + "" : cellValue;
                            }))));
                    File.WriteAllLines(destFilePath_return, workSheet.Rows(markDelStartAddressRowNumber_Return, markDelEndAddressRowNumber_Return)
                           .Select(r => string.Join("^", r.Cells(markDelStartAddressColumnLetter_Return, markDelEndAddressColumnLetter_Return)
                           .Select(cell =>
                           {
                               var cellValue = GetCellText(cell).Replace("\n", "").Replace("\r", "").Trim();
                               return cellValue.Contains(",") ? "" + cellValue + "" : cellValue;
                           }))));
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        //COMMENTED BY DIVYA ON 12.03.2024
        //public bool ExcelReader_NEWNEFTOutward(string srcFilePath, string destFilePath_debit, string destFilePath_return)
        //{
        //    try
        //    {
        //        string singleLine = "";
        //        bool Isfirstcell = false;


        //        string traceStartIdentifier = "Description";
        //        string traceEndIdentifier = "Final Settlement Amount";

        //        string lineIs = "Unnecessary";

        //        string excelStage = "INFO";

        //        /**
        //         *  INFO -  ROW LIKE EMPTY, SOME INFO ABOUT REPORT/DATA BEFORE TABLE 
        //         *  ENDOFINFO  -  SEEKING FOR START TRACER
        //         *  DEBIT_STARTTRACER  -  ON ROW OF START TRACER FOR DEBIT
        //         *  DEBIT_DATA  - ON DATA ROW OF DEBIT
        //         *  DEBIT_ENDOFDATA  - OF DEBIT
        //         *  DEBIT_ENDTRACER - DEBIT TRACER END
        //         *  CALCINFO -  INFO ABOUT DEBIT 
        //         *  ENDOFCALCINFO -  INFO ABOUT DEBIT 
        //         *  RETURN_STARTTRACER -  ON ROW OF START TRACER FOR RETURN
        //         *  RETURN_DATA  - ON DATA ROW OF RETURN
        //         *  RETURN_ENDOFDATA  - OF RETURN
        //         *  RETURN_ENDTRACER - RETURN TRACER END
        //         *  UNNECESSARY
        //         */

        //        string[] infoRow = new string[]{
        //        "Login Details:",
        //        "User Id:",
        //        "IFSC:",
        //        "Report Generated Time:",
        //        "Search Criteria:",
        //        "App Id/User Id:",
        //        "Batch Number:"
        //        };

        //        string[] eofInfo = new string[] { "Transaction Form:", "Transaction From:" };

        //        //Open the Excel file using ClosedXML.
        //        using (XLWorkbook workBook = new XLWorkbook(srcFilePath))
        //        {
        //            //Read the first Sheet from Excel file.
        //            IXLWorksheet workSheet = workBook.Worksheet(1);
        //            DateTime dtime;
        //            string text;
        //            bool exitForLoopLvl2 = false;
        //            string markDelStartAddressColumnLetter_Debit = "A";
        //            int markDelStartAddressRowNumber_Debit = 1;
        //            string markDelEndAddressColumnLetter_Debit = "";
        //            int markDelEndAddressRowNumber_Debit = 1;
        //            string markDelStartAddressColumnLetter_Return = "A";
        //            int markDelStartAddressRowNumber_Return = 1;
        //            string markDelEndAddressColumnLetter_Return = "";
        //            int markDelEndAddressRowNumber_Return = 1;
        //            foreach (IXLRow row in workSheet.Rows())
        //            {
        //                exitForLoopLvl2 = false;



        //                foreach (IXLCell cell in row.Cells())
        //                {


        //                    var tempTxt = GetCellText(cell).Trim();
        //                    //int count=0;

        //                    switch (excelStage)
        //                    {
        //                        case "INFO":
        //                            if (tempTxt != "" && tempTxt != null)
        //                            {
        //                                if (infoRow.Contains(tempTxt))
        //                                {
        //                                    //r.Remove();
        //                                    exitForLoopLvl2 = true;
        //                                }

        //                                if (eofInfo.Contains(tempTxt))
        //                                {
        //                                    excelStage = "ENDOFINFO";
        //                                    //r.Remove();
        //                                    exitForLoopLvl2 = true;
        //                                }
        //                                //count++;

        //                            }
        //                            else
        //                            {
        //                                //r.Remove();
        //                                // if(count==2)
        //                                exitForLoopLvl2 = true;
        //                            }
        //                            break;
        //                        case "ENDOFINFO":
        //                            if (tempTxt != "" && tempTxt != null)
        //                            {
        //                                if (tempTxt.ToLower() == "outward debit transactions")
        //                                {
        //                                    excelStage = "DEBIT_STARTTRACER";
        //                                    // r.Remove();
        //                                    //IXLCell lCell = row.LastCell();
        //                                    //markDelEndAddress = lCell.Address.ColumnLetter + lCell.Address.RowNumber;
        //                                    //workSheet.Range(markDelStartAddress + ":" + markDelEndAddress).Delete(XLShiftDeletedCells.ShiftCellsUp);
        //                                    exitForLoopLvl2 = true;
        //                                }
        //                            }
        //                            break;
        //                        case "DEBIT_STARTTRACER":
        //                            if (tempTxt != "" && tempTxt != null)
        //                            {
        //                                IXLCell sCell = row.FirstCell();
        //                                markDelStartAddressColumnLetter_Debit = sCell.Address.ColumnLetter;
        //                                markDelStartAddressRowNumber_Debit = sCell.Address.RowNumber;
        //                                excelStage = "DEBIT_DATA";
        //                                exitForLoopLvl2 = true;
        //                            }
        //                            break;
        //                        case "DEBIT_DATA":
        //                            if (tempTxt != "" && tempTxt != null)
        //                            {
        //                                exitForLoopLvl2 = true;
        //                                IXLCell lCell = row.LastCellUsed();
        //                                markDelEndAddressColumnLetter_Debit = lCell.Address.ColumnLetter;
        //                                markDelEndAddressRowNumber_Debit = lCell.Address.RowNumber;
        //                            }
        //                            else
        //                            {
        //                                excelStage = "DEBIT_ENDOFDATA";
        //                                //markDelStartAddress = cell.Address.ColumnLetter + cell.Address.RowNumber;
        //                            }
        //                            break;
        //                        case "DEBIT_ENDOFDATA":
        //                            if (tempTxt != "" && tempTxt != null)
        //                            {
        //                                if (tempTxt.ToLower() == "end of records")
        //                                {
        //                                    excelStage = "CALCINFO";
        //                                    //r.Remove();
        //                                    exitForLoopLvl2 = true;
        //                                }
        //                            }
        //                            break;
        //                        case "CALCINFO":
        //                            if (tempTxt != "" && tempTxt != null)
        //                            {
        //                                exitForLoopLvl2 = true;
        //                            }
        //                            else
        //                            {
        //                                excelStage = "ENDOFCALCINFO";
        //                            }
        //                            break;
        //                        case "ENDOFCALCINFO":
        //                            if (tempTxt != "" && tempTxt != null)
        //                            {
        //                                if (tempTxt.ToLower().Contains("outward return transactions"))
        //                                {
        //                                    excelStage = "RETURN_STARTTRACER";
        //                                    // r.Remove();
        //                                    //IXLCell lCell = row.LastCell();
        //                                    //markDelEndAddress = lCell.Address.ColumnLetter + lCell.Address.RowNumber;
        //                                    //workSheet.Range(markDelStartAddress + ":" + markDelEndAddress).Delete(XLShiftDeletedCells.ShiftCellsUp);
        //                                    exitForLoopLvl2 = true;
        //                                }
        //                            }
        //                            break;
        //                        case "RETURN_STARTTRACER":
        //                            if (tempTxt != "" && tempTxt != null)
        //                            {
        //                                IXLCell sCell = row.FirstCell();
        //                                markDelStartAddressColumnLetter_Return = sCell.Address.ColumnLetter;
        //                                markDelStartAddressRowNumber_Return = sCell.Address.RowNumber;
        //                                excelStage = "RETURN_DATA";
        //                                exitForLoopLvl2 = true;
        //                            }
        //                            break;
        //                        case "RETURN_DATA":
        //                            if (tempTxt != "" && tempTxt != null)
        //                            {
        //                                exitForLoopLvl2 = true;
        //                                IXLCell lCell = row.LastCellUsed();
        //                                markDelEndAddressColumnLetter_Return = lCell.Address.ColumnLetter;
        //                                markDelEndAddressRowNumber_Return = lCell.Address.RowNumber;
        //                            }
        //                            else
        //                            {
        //                                excelStage = "RETURN_ENDOFDATA";
        //                                //markDelStartAddress = cell.Address.ColumnLetter + cell.Address.RowNumber;
        //                            }
        //                            break;
        //                        case "RETURN_ENDOFDATA":
        //                            if (tempTxt != "" && tempTxt != null)
        //                            {
        //                                if (tempTxt.ToLower() == "end of records")
        //                                {
        //                                    excelStage = "UNNECESSARY";
        //                                    //r.Remove();
        //                                    exitForLoopLvl2 = true;
        //                                }
        //                            }
        //                            break;
        //                        case "UNNECESSARY":
        //                            //r.Remove();
        //                            exitForLoopLvl2 = true;
        //                            break;
        //                    }

        //                    if (exitForLoopLvl2) break;
        //                }

        //                if (excelStage == "UNNECESSARY")
        //                {
        //                    break;
        //                }

        //            }
        //            //IXLRange iRange = workSheet.RangeUsed();
        //            //IXLRangeAddress iRAddress = iRange.RangeAddress;
        //            //IXLAddress iAddress = iRAddress.LastAddress;
        //            //markDelEndAddress = iAddress.ColumnLetter + iAddress.RowNumber;
        //            //workSheet.Range(markDelStartAddress + ":" + markDelEndAddress).Delete(XLShiftDeletedCells.ShiftCellsUp);
        //            //workBook.Save();

        //            var rowsss = workSheet.Rows(markDelStartAddressRowNumber_Debit, markDelEndAddressRowNumber_Debit)
        //                    .Select(r => string.Join("^", r.Cells(markDelStartAddressColumnLetter_Debit, markDelEndAddressColumnLetter_Debit)
        //                    .Select(cell =>
        //                    {
        //                        var cellValue = GetCellText(cell).Replace("\n", "").Replace("\r", "").Trim();
        //                        return cellValue.Contains(",") ? "" + cellValue + "" : cellValue;
        //                    }))).ToArray();

        //            DataTable dttt = LinqToDataTable(rowsss, "^", new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 16, 18, 20, 22 });
        //            DataTableToCSV(dttt, "^", destFilePath_debit);


        //            var rowsss1 = workSheet.Rows(markDelStartAddressRowNumber_Return, markDelEndAddressRowNumber_Return)
        //                   .Select(r => string.Join("^", r.Cells(markDelStartAddressColumnLetter_Return, markDelEndAddressColumnLetter_Return)
        //                   .Select(cell =>
        //                   {
        //                       var cellValue = GetCellText(cell).Replace("\n", "").Replace("\r", "").Trim();
        //                       return cellValue.Contains(",") ? "" + cellValue + "" : cellValue;
        //                   }))).ToArray();

        //            DataTable dttt1 = LinqToDataTable(rowsss1, "^", new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 17, 19, 21, 23, 24, 25 });
        //            DataTableToCSV(dttt1, "^", destFilePath_return);
        //            //File.WriteAllLines(destFilePath_debit, workSheet.Rows(markDelStartAddressRowNumber_Debit, markDelEndAddressRowNumber_Debit)
        //            //        .Select(r => string.Join("^", r.Cells(markDelStartAddressColumnLetter_Debit, markDelEndAddressColumnLetter_Debit)
        //            //        .Select(cell =>
        //            //        {
        //            //            var cellValue = GetCellText(cell).Replace("\n", "").Replace("\r", "").Trim();
        //            //            return cellValue.Contains(",") ? "" + cellValue + "" : cellValue;
        //            //        }))));
        //            //File.WriteAllLines(destFilePath_return, workSheet.Rows(markDelStartAddressRowNumber_Return, markDelEndAddressRowNumber_Return)
        //            //       .Select(r => string.Join("^", r.Cells(markDelStartAddressColumnLetter_Return, markDelEndAddressColumnLetter_Return)
        //            //       .Select(cell =>
        //            //       {
        //            //           var cellValue = GetCellText(cell).Replace("\n", "").Replace("\r", "").Trim();
        //            //           return cellValue.Contains(",") ? "" + cellValue + "" : cellValue;
        //            //       }))));
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return false;
        //    }
        //    return true;
        //}
        //ENDED

        //ADDED BY DIVYA ON 12.03.2024
        public bool ExcelReader_NEWNEFTOutward(string srcFilePath, string destFilePath_debit, string destFilePath_return)
        {
            try
            {
                string singleLine = "";
                bool Isfirstcell = false;


                string traceStartIdentifier = "Description";
                string traceEndIdentifier = "Final Settlement Amount";

                string lineIs = "Unnecessary";

                string excelStage = "INFO";

                /**
                 *  INFO -  ROW LIKE EMPTY, SOME INFO ABOUT REPORT/DATA BEFORE TABLE 
                 *  ENDOFINFO  -  SEEKING FOR START TRACER
                 *  DEBIT_STARTTRACER  -  ON ROW OF START TRACER FOR DEBIT
                 *  DEBIT_DATA  - ON DATA ROW OF DEBIT
                 *  DEBIT_ENDOFDATA  - OF DEBIT
                 *  DEBIT_ENDTRACER - DEBIT TRACER END
                 *  CALCINFO -  INFO ABOUT DEBIT 
                 *  ENDOFCALCINFO -  INFO ABOUT DEBIT 
                 *  RETURN_STARTTRACER -  ON ROW OF START TRACER FOR RETURN
                 *  RETURN_DATA  - ON DATA ROW OF RETURN
                 *  RETURN_ENDOFDATA  - OF RETURN
                 *  RETURN_ENDTRACER - RETURN TRACER END
                 *  UNNECESSARY
                 */

                string[] infoRow = new string[]{
                "Login Details:",
                "User Id:",
                "IFSC:",
                "Report Generated Time:",
                "Search Criteria:",
                "App Id/User Id:",
                "Batch Number:"
                };

                string[] eofInfo = new string[] { "Transaction Form:", "Transaction From:" };

                //Open the Excel file using ClosedXML.
                using (XLWorkbook workBook = new XLWorkbook(srcFilePath))
                {
                    //Read the first Sheet from Excel file.
                    IXLWorksheet workSheet = workBook.Worksheet(1);
                    DateTime dtime;
                    string text;
                    bool exitForLoopLvl2 = false;
                    string markDelStartAddressColumnLetter_Debit = "A";
                    int markDelStartAddressRowNumber_Debit = 1;
                    string markDelEndAddressColumnLetter_Debit = "";
                    int markDelEndAddressRowNumber_Debit = 1;
                    string markDelStartAddressColumnLetter_Return = "A";
                    int markDelStartAddressRowNumber_Return = 1;
                    string markDelEndAddressColumnLetter_Return = "";
                    int markDelEndAddressRowNumber_Return = 1;

                    var rangeUsed = workSheet.RangeUsed();
                    IXLCell lastCellUsed = rangeUsed.LastCellUsed();

                    var lastAddrNum = lastCellUsed.Address.RowNumber;
                    var lastAddrLtr = lastCellUsed.Address.ColumnLetter;

                    // Stopwatch stopWatch = new Stopwatch();
                    //stopWatch.Start();

                    foreach (IXLRow row in workSheet.Rows(1, lastCellUsed.Address.RowNumber))
                    //foreach (IXLRow row in workSheet.Rows())
                    {
                        exitForLoopLvl2 = false;

                        foreach (IXLCell cell in row.Cells("A", lastCellUsed.Address.ColumnLetter))

                        //foreach (IXLCell cell in row.Cells()) 
                        {


                            var tempTxt = GetCellText(cell).Trim();
                            //int count=0;

                            switch (excelStage)
                            {
                                case "INFO":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        if (infoRow.Contains(tempTxt))
                                        {
                                            //r.Remove();
                                            exitForLoopLvl2 = true;
                                        }

                                        if (eofInfo.Contains(tempTxt))
                                        {
                                            excelStage = "ENDOFINFO";
                                            //r.Remove();
                                            exitForLoopLvl2 = true;
                                        }
                                        //count++;

                                    }
                                    else
                                    {
                                        //r.Remove();
                                        // if(count==2)
                                        exitForLoopLvl2 = true;
                                    }
                                    break;
                                case "ENDOFINFO":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        if (tempTxt.ToLower() == "outward debit transactions")
                                        {
                                            excelStage = "DEBIT_STARTTRACER";
                                            // r.Remove();
                                            //IXLCell lCell = row.LastCell();
                                            //markDelEndAddress = lCell.Address.ColumnLetter + lCell.Address.RowNumber;
                                            //workSheet.Range(markDelStartAddress + ":" + markDelEndAddress).Delete(XLShiftDeletedCells.ShiftCellsUp);
                                            exitForLoopLvl2 = true;
                                        }
                                    }
                                    break;
                                case "DEBIT_STARTTRACER":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        IXLCell sCell = row.FirstCell();
                                        markDelStartAddressColumnLetter_Debit = sCell.Address.ColumnLetter;
                                        markDelStartAddressRowNumber_Debit = sCell.Address.RowNumber;
                                        excelStage = "DEBIT_DATA";
                                        exitForLoopLvl2 = true;
                                    }
                                    break;
                                case "DEBIT_DATA":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        exitForLoopLvl2 = true;
                                        IXLCell lCell = row.LastCellUsed();
                                        markDelEndAddressColumnLetter_Debit = lCell.Address.ColumnLetter;
                                        markDelEndAddressRowNumber_Debit = lCell.Address.RowNumber;
                                    }
                                    else
                                    {
                                        excelStage = "DEBIT_ENDOFDATA";
                                        //markDelStartAddress = cell.Address.ColumnLetter + cell.Address.RowNumber;
                                    }
                                    break;
                                case "DEBIT_ENDOFDATA":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        if (tempTxt.ToLower() == "end of records")
                                        {
                                            excelStage = "CALCINFO";
                                            //r.Remove();
                                            exitForLoopLvl2 = true;
                                        }
                                    }
                                    break;
                                case "CALCINFO":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        exitForLoopLvl2 = true;
                                    }
                                    else
                                    {
                                        excelStage = "ENDOFCALCINFO";
                                    }
                                    break;
                                case "ENDOFCALCINFO":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        if (tempTxt.ToLower().Contains("outward return transactions"))
                                        {
                                            excelStage = "RETURN_STARTTRACER";
                                            // r.Remove();
                                            //IXLCell lCell = row.LastCell();
                                            //markDelEndAddress = lCell.Address.ColumnLetter + lCell.Address.RowNumber;
                                            //workSheet.Range(markDelStartAddress + ":" + markDelEndAddress).Delete(XLShiftDeletedCells.ShiftCellsUp);
                                            exitForLoopLvl2 = true;
                                        }
                                    }
                                    break;
                                case "RETURN_STARTTRACER":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        IXLCell sCell = row.FirstCell();
                                        markDelStartAddressColumnLetter_Return = sCell.Address.ColumnLetter;
                                        markDelStartAddressRowNumber_Return = sCell.Address.RowNumber;
                                        excelStage = "RETURN_DATA";
                                        exitForLoopLvl2 = true;
                                    }
                                    break;
                                case "RETURN_DATA":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        exitForLoopLvl2 = true;
                                        IXLCell lCell = row.LastCellUsed();
                                        markDelEndAddressColumnLetter_Return = lCell.Address.ColumnLetter;
                                        markDelEndAddressRowNumber_Return = lCell.Address.RowNumber;
                                    }
                                    else
                                    {
                                        excelStage = "RETURN_ENDOFDATA";
                                        //markDelStartAddress = cell.Address.ColumnLetter + cell.Address.RowNumber;
                                    }
                                    break;
                                case "RETURN_ENDOFDATA":
                                    if (tempTxt != "" && tempTxt != null)
                                    {
                                        if (tempTxt.ToLower() == "end of records")
                                        {
                                            excelStage = "UNNECESSARY";
                                            //r.Remove();
                                            exitForLoopLvl2 = true;
                                        }
                                    }
                                    break;
                                case "UNNECESSARY":
                                    //r.Remove();
                                    exitForLoopLvl2 = true;
                                    break;
                            }

                            if (exitForLoopLvl2) break;
                        }

                        if (excelStage == "UNNECESSARY")
                        {
                            break;
                        }

                    }
                    // stopWatch.Stop();
                    // TimeSpan ts = stopWatch.Elapsed;
                    // string ss= String.Format(" {0:00}:{1:00}:{2:00}.{3:00}", ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);
                    //IXLRange iRange = workSheet.RangeUsed();
                    //IXLRangeAddress iRAddress = iRange.RangeAddress;
                    //IXLAddress iAddress = iRAddress.LastAddress;
                    //markDelEndAddress = iAddress.ColumnLetter + iAddress.RowNumber;
                    //workSheet.Range(markDelStartAddress + ":" + markDelEndAddress).Delete(XLShiftDeletedCells.ShiftCellsUp);
                    //workBook.Save();

                    //var rowsss = workSheet.Rows(markDelStartAddressRowNumber_Debit, markDelEndAddressRowNumber_Debit)
                    //        .Select(r => string.Join("^", r.Cells(markDelStartAddressColumnLetter_Debit, markDelEndAddressColumnLetter_Debit)
                    //        .Select(cell =>
                    //        {
                    //            var cellValue = GetCellText(cell).Replace("\n", "").Replace("\r", "").Trim();
                    //            return cellValue.Contains(",") ? "" + cellValue + "" : cellValue;
                    //        }))).ToArray();

                    //DataTable dttt = LinqToDataTable(rowsss, "^", new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 16, 18, 20, 22 });
                    //DataTableToCSV(dttt, "^", destFilePath_debit);


                    //var rowsss1 = workSheet.Rows(markDelStartAddressRowNumber_Return, markDelEndAddressRowNumber_Return)
                    //       .Select(r => string.Join("^", r.Cells(markDelStartAddressColumnLetter_Return, markDelEndAddressColumnLetter_Return)
                    //       .Select(cell =>
                    //       {
                    //           var cellValue = GetCellText(cell).Replace("\n", "").Replace("\r", "").Trim();
                    //           return cellValue.Contains(",") ? "" + cellValue + "" : cellValue;
                    //       }))).ToArray();

                    //DataTable dttt1 = LinqToDataTable(rowsss1, "^", new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 17, 19, 21, 23, 24, 25 });
                    //DataTableToCSV(dttt1, "^", destFilePath_return);
                    File.WriteAllLines(destFilePath_debit, workSheet.Rows(markDelStartAddressRowNumber_Debit, markDelEndAddressRowNumber_Debit)
                            .Select(r => string.Join("^", r.Cells(markDelStartAddressColumnLetter_Debit, markDelEndAddressColumnLetter_Debit)
                            .Select(cell =>
                            {
                                var cellValue = GetCellText(cell).Replace("\n", "").Replace("\r", "").Trim();
                                return cellValue.Contains(",") ? "" + cellValue + "" : cellValue;
                            }))));
                    File.WriteAllLines(destFilePath_return, workSheet.Rows(markDelStartAddressRowNumber_Return, markDelEndAddressRowNumber_Return)
                           .Select(r => string.Join("^", r.Cells(markDelStartAddressColumnLetter_Return, markDelEndAddressColumnLetter_Return)
                           .Select(cell =>
                           {
                               var cellValue = GetCellText(cell).Replace("\n", "").Replace("\r", "").Trim();
                               return cellValue.Contains(",") ? "" + cellValue + "" : cellValue;
                           }))));
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        //ENDED
        public DataTable LinqToDataTable(IEnumerable<string> items, string separator, int[] includeCols)
        {
            DataTable dt = new DataTable("TempTable");

            var dataArr = items.ToArray();

            var data = dataArr[0];

            var singleDataArr = data.Split(new string[] { separator }, StringSplitOptions.None);

            //PropertyInfo[] propInfos = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            for (int dtLoop = 0; dtLoop < singleDataArr.Length; dtLoop++)
            {
                if (includeCols.Contains(dtLoop + 1))
                {
                    dt.Columns.Add(new DataColumn("C" + (dtLoop + 1), typeof(string)));
                }
            }

            foreach (string item in items)
            {
                DataRow dr = dt.Rows.Add();

                var singleDataArr1 = item.Split(new string[] { separator }, StringSplitOptions.None);

                for (int dtLoop = 0; dtLoop < singleDataArr1.Length; dtLoop++)
                {
                    if (includeCols.Contains(dtLoop + 1))
                    {
                        dr["C" + (dtLoop + 1)] = singleDataArr1[dtLoop];
                    }
                }
            }

            return dt;
        }
        public bool ExcelReader(String srcFilePath, string[] dateAndCycle, string fName, BL_Task_Extract_Upload objTask)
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
                    {
                        deviceType = "IMPS";
                        break;
                    }

                case "UPI_NTSLEQT":
                    {
                        deviceType = "UPI";
                        break;
                    }
                case "MATM_NTSLESF":
                    {
                        deviceType = "MATM";
                        break;
                    }
                case "GLOBALUPI_NTSLEQT":
                    {
                        deviceType = "UPIGLOBAL";
                        break;
                    }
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
                                if (lineIs == "Data" && innerLoop < 5)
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
                            string[] tempLine = singleLine.Split('^');
                            objTask.SaveDailySettlement(dateAndCycle[0], dateAndCycle[1], tempLine[0], tempLine[1], tempLine[2], tempLine[3], deviceType, fName);
                            singleLine = "";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public bool ExcelReadergl(String srcFilePath, string dateAndCycle, BL_Task_Extract_Upload objTask)
        {
            if (!System.IO.File.Exists(srcFilePath))
            {
                return false;
            }

            string singleLine = "";
            bool Isfirstcell = false;
            bool IsSecondCell = false;
            string glcodes = objTask.glcodes();

            string gl = "208320006,111010230,111010241,208320002,111010233,111010243,111010156";
            string[] array = glcodes.Split(',');
            int passed = 0;
            int passed1 = 0;
            try
            {
                //Response.Clear();
                //Response.ContentType = "text/html;charset=utf-8";


                using (XLWorkbook workBook = new XLWorkbook(srcFilePath, XLEventTracking.Disabled))
                {
                    IXLWorksheet workSheet = workBook.Worksheet(1);
                    Isfirstcell = true;
                    IsSecondCell = false;
                    int innerLoop = 0;

                    foreach (IXLRow row in workSheet.Rows())
                    {
                        singleLine = "";
                        innerLoop = 0;
                        Isfirstcell = true;
                        IsSecondCell = false;
                        foreach (IXLCell cell in row.Cells())
                        {
                            innerLoop++; ;
                            if (IsSecondCell && !array.Contains(cell.Value.ToString().Trim()))
                            {
                                singleLine = "";
                                break;
                            }

                            if (IsSecondCell)
                            {
                                IsSecondCell = false;
                                passed1++;
                            }

                            if (Isfirstcell && cell.Value.ToString().Trim() != "0")
                            {
                                singleLine = "";
                                break;
                            }

                            if (Isfirstcell)
                            {
                                Isfirstcell = false;
                                IsSecondCell = true;
                                passed++;
                            }
                            singleLine += "^" + cell.Value.ToString().Trim();

                        }

                        if (singleLine != "" && singleLine != "^0")
                        {
                            singleLine = singleLine.Remove(0, 1);
                            //PrintForTest(singleLine);
                            string[] tempLine = singleLine.Split('^');
                            objTask.glopenclose(dateAndCycle, tempLine[0], tempLine[1], tempLine[2], tempLine[3], tempLine[4], tempLine[5], tempLine[6], "GL");
                            singleLine = "";

                        }
                    }



                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public bool ExcelReaderapi(String srcFilePath, string[] dateAndCycle, string fName, BL_Task_Extract_Uploadapi objTask)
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
                    {
                        deviceType = "IMPS";
                        break;
                    }

                case "UPI_NTSLEQT":
                    {
                        deviceType = "UPI";
                        break;
                    }
                case "MATM_NTSLESF":
                    {
                        deviceType = "MATM";
                        break;
                    }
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
                                if (lineIs == "Data" && innerLoop < 5)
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
                            string[] tempLine = singleLine.Split('^');
                            objTask.SaveDailySettlement(dateAndCycle[0], dateAndCycle[1], tempLine[0], tempLine[1], tempLine[2], tempLine[3], deviceType, fName);
                            singleLine = "";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        public bool ExcelReaderglapi(String srcFilePath, string dateAndCycle, BL_Task_Extract_Uploadapi objTask)
        {
            if (!System.IO.File.Exists(srcFilePath))
            {
                return false;
            }

            string singleLine = "";
            bool Isfirstcell = false;
            bool IsSecondCell = false;
            string glcodes = objTask.glcodes();

            string gl = "208320006,111010230,111010241,208320002,111010233,111010243,111010156";
            string[] array = glcodes.Split(',');
            int passed = 0;
            int passed1 = 0;
            try
            {
                //Response.Clear();
                //Response.ContentType = "text/html;charset=utf-8";


                using (XLWorkbook workBook = new XLWorkbook(srcFilePath, XLEventTracking.Disabled))
                {
                    IXLWorksheet workSheet = workBook.Worksheet(1);
                    Isfirstcell = true;
                    IsSecondCell = false;
                    int innerLoop = 0;

                    foreach (IXLRow row in workSheet.Rows())
                    {
                        singleLine = "";
                        innerLoop = 0;
                        Isfirstcell = true;
                        IsSecondCell = false;
                        foreach (IXLCell cell in row.Cells())
                        {
                            innerLoop++; ;
                            if (IsSecondCell && !array.Contains(cell.Value.ToString().Trim()))
                            {
                                singleLine = "";
                                break;
                            }

                            if (IsSecondCell)
                            {
                                IsSecondCell = false;
                                passed1++;
                            }

                            if (Isfirstcell && cell.Value.ToString().Trim() != "0")
                            {
                                singleLine = "";
                                break;
                            }

                            if (Isfirstcell)
                            {
                                Isfirstcell = false;
                                IsSecondCell = true;
                                passed++;
                            }
                            singleLine += "^" + cell.Value.ToString().Trim();

                        }

                        if (singleLine != "" && singleLine != "^0")
                        {
                            singleLine = singleLine.Remove(0, 1);
                            //PrintForTest(singleLine);
                            string[] tempLine = singleLine.Split('^');
                            objTask.glopenclose(dateAndCycle, tempLine[0], tempLine[1], tempLine[2], tempLine[3], tempLine[4], tempLine[5], tempLine[6], "GL");
                            singleLine = "";

                        }
                    }



                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        //public void getExcelData(string file, string xLSavePath, string outputpath, string filename)
        //{
        //    //  file =  original file 
        //    //  xLSavePath  =  extract path
        //    //  outputpath  =   new file
        //    //  filename = original filename

        //    if (file.ToUpper().EndsWith(".XLSX") || file.ToUpper().EndsWith(".XLS") || file.ToUpper().EndsWith(".XLSB"))
        //    {

        //        string SourcePath, localfilepath;
        //        try
        //        {
        //            System.Data.DataTable dtt = new System.Data.DataTable();
        //            string FilePath = outputpath;
        //            string SaveFilePath = xLSavePath;
        //            string localfilename = filename.Remove(filename.LastIndexOf("."));
        //            localfilepath = SaveFilePath + localfilename + ".CSV";


        //            SpireXLS.Workbook workbook = new SpireXLS.Workbook();
        //            workbook.LoadFromFile(file);

        //            SpireXLS.Worksheet sheet = workbook.Worksheets[0];
        //            sheet.SaveToFile(outputpath, "^", Encoding.UTF8);
        //            StreamReader file1 = new StreamReader(outputpath);
        //            string str = file1.ReadToEnd();
        //            file1.Close();
        //            str = str.Replace("\"", "");
        //            StreamWriter sw = File.CreateText(outputpath);
        //            sw.WriteLine(str);
        //            sw.Close();


        //            //for (int i = 0; i < workbook.Worksheets.Count; i++)
        //            //{

        //            //    //if (File.Exists(localfilepath))
        //            //    //    File.Delete(localfilepath);
        //            //}
        //            //if (File.Exists(SaveFilePath + filename))
        //            //    File.Delete(SaveFilePath + filename);
        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex;
        //        }
        //    }

        //    //if (file.ToUpper().EndsWith(".XLSSSS"))
        //    //{
        //    //    // Reading from a binary Excel file ('97-2003 format; *.xls)
        //    //    FileStream stream = File.Open(file, FileMode.Open, FileAccess.Read);
        //    //    IExcelDataReader excelReader = ExcelReaderFactory.CreateBinaryReader(stream);
        //    //    result = excelReader.AsDataSet();
        //    //    excelReader.Close();
        //    //}
        //    //if (file.ToUpper().EndsWith(".XLSSSS"))
        //    //{
        //    //    List<string> items = new List<string>();
        //    //    for (int i = 0; i < result.Tables.Count; i++)
        //    //        items.Add(result.Tables[i].TableName.ToString());
        //    //    converToCSV(0, outputpath, file);
        //    //}

        //    //if (file.ToUpper().EndsWith(".XLSX"))
        //    //{
        //    //    // Reading from a binary Excel file ('97-2003 format; *.xls)
        //    //    FileStream stream = File.Open(file, FileMode.Open, FileAccess.Read);
        //    //    IExcelDataReader excelReader = ExcelReaderFactory.CreateBinaryReader(stream);
        //    //    result = excelReader.AsDataSet();
        //    //    excelReader.Close();
        //    //}
        //    //if (file.ToUpper().EndsWith(".XLSX"))
        //    //{
        //    //    List<string> items = new List<string>();
        //    //    for (int i = 0; i < result.Tables.Count; i++)
        //    //        items.Add(result.Tables[i].TableName.ToString());
        //    //    converToCSV(0, outputpath, file);
        //    //}
        //    //if (file.ToUpper().EndsWith(".XLS"))
        //    //{
        //    //    // Reading from a binary Excel file ('97-2003 format; *.xls)
        //    //    FileStream stream = File.Open(file, FileMode.Open, FileAccess.Read);
        //    //    IExcelDataReader excelReader = ExcelReaderFactory.CreateBinaryReader(stream);
        //    //    result = excelReader.AsDataSet();
        //    //    excelReader.Close();
        //    //}
        //    //if (file.ToUpper().EndsWith(".XLS"))
        //    //{
        //    //    List<string> items = new List<string>();
        //    //    for (int i = 0; i < result.Tables.Count; i++)
        //    //        items.Add(result.Tables[i].TableName.ToString());
        //    //    converToCSV(0, outputpath, file);
        //    //}
        //    //if (file.ToUpper().EndsWith(".XLSB"))
        //    //{
        //    //    // Reading from a binary Excel file ('97-2003 format; *.xls)
        //    //    FileStream stream = File.Open(file, FileMode.Open, FileAccess.Read);
        //    //    IExcelDataReader excelReader = ExcelReaderFactory.CreateBinaryReader(stream);
        //    //    result = excelReader.AsDataSet();
        //    //    excelReader.Close();
        //    //}
        //    //if (file.ToUpper().EndsWith(".XLSB"))
        //    //{
        //    //    List<string> items = new List<string>();
        //    //    for (int i = 0; i < result.Tables.Count; i++)
        //    //        items.Add(result.Tables[i].TableName.ToString());
        //    //    converToCSV(0, outputpath, file);
        //    //}
        //}
        public void getExcelData(string file, string xLSavePath, string outputpath, string filename)
        {
            //  file =  original file 
            //  xLSavePath  =  extract path
            //  outputpath  =   new file
            //  filename = original filename
            string SourcePath, localfilepath;
            System.Data.DataTable dtt = new System.Data.DataTable();
            string FilePath = outputpath;
            string SaveFilePath = xLSavePath;
            string localfilename = filename.Remove(filename.LastIndexOf("."));
            localfilepath = SaveFilePath + localfilename + ".CSV";
            if (file.ToUpper().EndsWith(".XLSX") || file.ToUpper().EndsWith(".XLS") || file.ToUpper().EndsWith(".XLSB"))
            {
                try
                {


                    SpireXLS.Workbook workbook = new SpireXLS.Workbook();
                    workbook.LoadFromFile(file);

                    SpireXLS.Worksheet sheet = workbook.Worksheets[0];
                    sheet.SaveToFile(outputpath, "^", Encoding.UTF8);
                    StreamReader file1 = new StreamReader(outputpath);
                    string str = file1.ReadToEnd();
                    file1.Close();
                    str = str.Replace("\"", "");
                    StreamWriter sw = File.CreateText(outputpath);
                    sw.WriteLine(str);
                    sw.Close();

                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            else if (file.ToUpper().EndsWith(".XML"))
            {
                try
                {

                    if (filename.Contains("EQ11"))
                    {
                        XmlDocument xDoc = new XmlDocument();
                        xDoc.Load(file);
                        BulkFileWriter bFW = new BulkFileWriter(FilePath);

                        string hLine = "MSGID|REFID|ORIGREFID|MTI|TXNREFERENCEID|TXNTYPE|TXNDATE|CUSTOMEROUID|BILLEROUID|RESPONSECODE|TXNCURRENCYCODE|TXNAMOUNT|CUSTOMERCONVENIENCEFEE|BILLERFEE|BILLEROUSWITCHINGFEE|PENALTYFEE|CLEARINGTIMESTAMP|PAYMENTCHANNEL|PAYMENTMODE|BILLEROUCOUNTMONTH|BILLERID|BILLERCATEGORY|SPLITPAY|REVERSAL|DECLINE|CASPROCESSED|SETTLEMENTCYCLEID|CUSTOMERCONVENIENCEFEECGST|CUSTOMERCONVENIENCEFEEIGST|CUSTOMERCONVENIENCEFEESUTGST|BILLERFEECGST|BILLERFEEIGST|BILLERFEESUTGST|BILLEROUSWITCHINGFEECGST|BILLEROUSWITCHINGFEEIGST|BILLEROUSWITCHINGFEESUTGST|PENALTYFEECGST|PENALTYFEEIGST|PENALTYFEESUTGST|OFFUSPAY|REMARKS";
                        //string hLine = "MSGID|REFID|ORIGREFID|MTI|TXNREFERENCEID|TXNTYPE|TXNDATE|CUSTOMEROUID|AGENTID|RESPONSECODE|TXNCURRENCYCODE|TXNAMOUNT|CUSTOMERCONVENIENCEFEE|CUSTOMEROUSWITCHINGFEE|BILLERFEE|PENALTYFEE|CLEARINGTIMESTAMP|PAYMENTCHANNEL|PAYMENTMODE|CUSTOMEROUCOUNTMONTH|BILLERID|BILLERCATEGORY|SPLITPAY|CUSTOMERMOBILENUMBER|REVERSAL|DECLINE|CASPROCESSED|SETTLEMENTCYCLEID|CUSTOMERCONVENIENCEFEECGST|CUSTOMERCONVENIENCEFEEIGST|CUSTOMERCONVENIENCEFEESUTGST|BILLERFEECGST|BILLERFEEIGST|BILLERFEESUTGST|CUSTOMEROUSWITCHINGFEECGST|CUSTOMEROUSWITCHINGFEEIGST|CUSTOMEROUSWITCHINGFEESUTGST|PENALTYFEECGST|PENALTYFEEIGST|PENALTYFEESUTGST|OFFUSPAY|COUCUSTCONVFEE|REMARKS";

                        string[] hLineArr = hLine.Split(new string[] { "|" }, StringSplitOptions.None);
                        string strLine = hLine;
                        bFW.insertLine(strLine);
                        strLine = "";

                        int iLoop = 0;

                        // cycle through each child noed 
                        foreach (XmlNode node in xDoc.DocumentElement.SelectNodes("/RAWFile/transactions"))
                        {
                            iLoop = 0;

                            string[] eLine = new string[hLineArr.Length];

                            // first node is the url ... have to go to nexted loc node 
                            foreach (XmlNode locNode in node)
                            {
                                eLine[Array.IndexOf(hLineArr, locNode.Name.ToUpper())] = locNode.InnerText.Replace("\n", "=").Replace("\n\r", "=").Replace("\r\n", "=");
                                iLoop++;
                            }
                            strLine = string.Join("|", eLine);
                            bFW.insertLine(strLine);
                            strLine = "";
                        }

                        bFW.finishInsert();
                    }
                    else
                    {
                        XmlDocument xDoc = new XmlDocument();
                        xDoc.Load(file);
                        BulkFileWriter bFW = new BulkFileWriter(FilePath);

                        string hLine = "MSGID|REFID|ORIGREFID|MTI|TXNREFERENCEID|TXNTYPE|TXNDATE|CUSTOMEROUID|AGENTID|RESPONSECODE|TXNCURRENCYCODE|TXNAMOUNT|CUSTOMERCONVENIENCEFEE|CUSTOMEROUSWITCHINGFEE|BILLERFEE|PENALTYFEE|CLEARINGTIMESTAMP|PAYMENTCHANNEL|PAYMENTMODE|CUSTOMEROUCOUNTMONTH|BILLERID|BILLERCATEGORY|SPLITPAY|CUSTOMERMOBILENUMBER|REVERSAL|DECLINE|CASPROCESSED|SETTLEMENTCYCLEID|CUSTOMERCONVENIENCEFEECGST|CUSTOMERCONVENIENCEFEEIGST|CUSTOMERCONVENIENCEFEESUTGST|BILLERFEECGST|BILLERFEEIGST|BILLERFEESUTGST|CUSTOMEROUSWITCHINGFEECGST|CUSTOMEROUSWITCHINGFEEIGST|CUSTOMEROUSWITCHINGFEESUTGST|PENALTYFEECGST|PENALTYFEEIGST|PENALTYFEESUTGST|OFFUSPAY|COUCUSTCONVFEE|REMARKS";

                        string[] hLineArr = hLine.Split(new string[] { "|" }, StringSplitOptions.None);
                        string strLine = hLine;
                        bFW.insertLine(strLine);
                        strLine = "";

                        int iLoop = 0;

                        // cycle through each child noed 
                        foreach (XmlNode node in xDoc.DocumentElement.SelectNodes("/RAWFile/transactions"))
                        {
                            iLoop = 0;

                            string[] eLine = new string[hLineArr.Length];

                            // first node is the url ... have to go to nexted loc node 
                            foreach (XmlNode locNode in node)
                            {
                                eLine[Array.IndexOf(hLineArr, locNode.Name.ToUpper())] = locNode.InnerText.Replace("\n", "=").Replace("\n\r", "=").Replace("\r\n", "=");
                                iLoop++;
                            }
                            strLine = string.Join("|", eLine);
                            bFW.insertLine(strLine);
                            strLine = "";
                        }

                        bFW.finishInsert();
                    }

                }
                catch (Exception ex)
                {
                    throw ex;
                }

            }

            //if (file.ToUpper().EndsWith(".XLSSSS"))
            //{
            //    // Reading from a binary Excel file ('97-2003 format; *.xls)
            //    FileStream stream = File.Open(file, FileMode.Open, FileAccess.Read);
            //    IExcelDataReader excelReader = ExcelReaderFactory.CreateBinaryReader(stream);
            //    result = excelReader.AsDataSet();
            //    excelReader.Close();
            //}
            //if (file.ToUpper().EndsWith(".XLSSSS"))
            //{
            //    List<string> items = new List<string>();
            //    for (int i = 0; i < result.Tables.Count; i++)
            //        items.Add(result.Tables[i].TableName.ToString());
            //    converToCSV(0, outputpath, file);
            //}

            //if (file.ToUpper().EndsWith(".XLSX"))
            //{
            //    // Reading from a binary Excel file ('97-2003 format; *.xls)
            //    FileStream stream = File.Open(file, FileMode.Open, FileAccess.Read);
            //    IExcelDataReader excelReader = ExcelReaderFactory.CreateBinaryReader(stream);
            //    result = excelReader.AsDataSet();
            //    excelReader.Close();
            //}
            //if (file.ToUpper().EndsWith(".XLSX"))
            //{
            //    List<string> items = new List<string>();
            //    for (int i = 0; i < result.Tables.Count; i++)
            //        items.Add(result.Tables[i].TableName.ToString());
            //    converToCSV(0, outputpath, file);
            //}
            //if (file.ToUpper().EndsWith(".XLS"))
            //{
            //    // Reading from a binary Excel file ('97-2003 format; *.xls)
            //    FileStream stream = File.Open(file, FileMode.Open, FileAccess.Read);
            //    IExcelDataReader excelReader = ExcelReaderFactory.CreateBinaryReader(stream);
            //    result = excelReader.AsDataSet();
            //    excelReader.Close();
            //}
            //if (file.ToUpper().EndsWith(".XLS"))
            //{
            //    List<string> items = new List<string>();
            //    for (int i = 0; i < result.Tables.Count; i++)
            //        items.Add(result.Tables[i].TableName.ToString());
            //    converToCSV(0, outputpath, file);
            //}
            //if (file.ToUpper().EndsWith(".XLSB"))
            //{
            //    // Reading from a binary Excel file ('97-2003 format; *.xls)
            //    FileStream stream = File.Open(file, FileMode.Open, FileAccess.Read);
            //    IExcelDataReader excelReader = ExcelReaderFactory.CreateBinaryReader(stream);
            //    result = excelReader.AsDataSet();
            //    excelReader.Close();
            //}
            //if (file.ToUpper().EndsWith(".XLSB"))
            //{
            //    List<string> items = new List<string>();
            //    for (int i = 0; i < result.Tables.Count; i++)
            //        items.Add(result.Tables[i].TableName.ToString());
            //    converToCSV(0, outputpath, file);
            //}
        }

        public bool ExcelReaderByOpenXML(String srcFilePath, string destFilePath, string fieldSep = "^")
        {
            if (!System.IO.File.Exists(srcFilePath))
            {
                return false;
            }

            string singleLine = "";

            BulkFileWriter bulkFileWriter = new BulkFileWriter(destFilePath);

            try
            {
                using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(srcFilePath, false))
                {
                    WorkbookPart workbookPart = spreadsheetDocument.WorkbookPart;
                    WorksheetPart worksheetPart = workbookPart.WorksheetParts.First();
                    SheetData sheetData = worksheetPart.Worksheet.Elements<SheetData>().First();

                    SharedStringItem[] _SharedStringItem = new SharedStringItem[] { };
                    SharedStringTablePart _SharedStringTablePart = spreadsheetDocument.WorkbookPart.GetPartsOfType<SharedStringTablePart>().FirstOrDefault();
                    if (_SharedStringTablePart != null)
                        _SharedStringItem = _SharedStringTablePart.SharedStringTable.Elements<SharedStringItem>().ToArray();

                    foreach (Row r in sheetData.Elements<Row>())
                    {
                        foreach (Cell c in r.Elements<Cell>())
                        {

                            singleLine += fieldSep + GetCellTextForOpenXML(c, _SharedStringItem).Replace("\n", "").Replace("\r", "").Trim();
                        }
                        if (singleLine != "")
                        {
                            singleLine = singleLine.Remove(0, 1);
                            bulkFileWriter.insertLine(singleLine);
                            singleLine = "";
                        }
                    }
                    bulkFileWriter.finishInsert();
                }
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }

        public bool ExcelReaderBySpireXLS2(string srcFilePath,
                                          string destFilePath,
                                          string fieldSep,
                                          int[] includeCols)
        {
            if (!System.IO.File.Exists(srcFilePath))
            {
                return false;
            }

            try
            {
                SpireXLS.Workbook workbook = new SpireXLS.Workbook();
                workbook.LoadFromFile(srcFilePath);

                SpireXLS.Worksheet sheet = workbook.Worksheets[0];

                DataTable datatable = sheet.ExportDataTable();

                for (int dtLoop = datatable.Columns.Count - 1; dtLoop > -1; dtLoop--)
                {
                    datatable.Columns[dtLoop].ColumnName = "C" + (dtLoop + 1);
                    if (!includeCols.Contains(dtLoop + 1))
                    {
                        datatable.Columns.RemoveAt(dtLoop);
                    }
                    else
                    {
                        datatable.Columns[dtLoop].ColumnName = "C" + (dtLoop + 1);
                    }
                }
                datatable.AcceptChanges();

                DataTable datable = datatable.Clone();

                datable.Clear();

                var qry = from DataRow row in datatable.Rows
                          let arr = row.ItemArray
                          select Array.ConvertAll(arr, s =>
                          {
                              var innerItem = s.ToString().Replace("\n", "=").Replace("\n\r", "=").Replace("\r\n", "=");
                              return innerItem;
                          });
                foreach (object[] arr in qry)
                {
                    datable.Rows.Add(arr);
                }

                DataTableToCSV(datable, fieldSep, destFilePath);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private void DataTableToCSV(DataTable dataTable, string fieldSep, string outputFilename)
        {
            StringBuilder sbData = new StringBuilder();

            string strLine = "";

            BulkFileWriter bFW = new BulkFileWriter(outputFilename);

            if (dataTable.Columns.Count == 0)
                return;

            //foreach (var col in dataTable.Columns)
            //{
            //    if (col == null)
            //        strLine += "|";
            //    else
            //        strLine += "|" + col.ToString();
            //}
            //strLine = strLine.Remove(0, 1);
            //bFW.insertLine(strLine);
            //strLine = "";

            foreach (DataRow dr in dataTable.Rows)
            {
                foreach (var column in dr.ItemArray)
                {
                    if (column == null)
                        strLine += fieldSep;
                    else
                        strLine += fieldSep + column.ToString();
                }
                if (strLine != "")
                {
                    strLine = strLine.Remove(0, 1);
                    bFW.insertLine(strLine);
                    strLine = "";
                }

            }
            bFW.finishInsert();
        }



        //public void getExcelDatabulk(string file, string outputpath, string filename)
        //{


        //    if (file.ToUpper().EndsWith(".XLSX") || file.ToUpper().EndsWith(".XLS") || file.ToUpper().EndsWith(".XLSB"))
        //    {
        //        // Reading from a binary Excel file (format; *.xlsx)
        //        //DataTable dtdtd = new DataTable();
        //        //FileStream stream = File.Open(file, FileMode.Open, FileAccess.Read);
        //        //IExcelDataReader excelReader = ExcelReaderFactory.CreateOpenXmlReader(stream);
        //        //result = excelReader.AsDataSet();
        //        //excelReader.Close();
        //        //////////////
        //        string SourcePath, localfilepath;
        //        try
        //        {
        //            System.Data.DataTable dtt = new System.Data.DataTable();
        //            //DateTime outdate = Convert.ToDateTime(txtfiledate.Text);
        //            string FilePath = outputpath; //Server.MapPath(@"Files\Extraction\Files\");
        //            string SaveFilePath = Server.MapPath(@"Files\ExcelUpload\") + HttpContext.Current.Session["UserName"].ToString() + "\\";
        //            //string filedate = outdate.ToString("ddMMyyyy");
        //            //string outputfile = "BOAETHSWITCH" + filedate + ".CSV";
        //            //FilePath = FilePath; +outputfile;
        //            // if (fileUpload1.PostedFile.FileName != "")
        //            // {
        //            //filename = Path.GetFileName(fileUpload1.FileName);
        //            //if (File.Exists(SaveFilePath + filename))
        //            //    File.Delete(SaveFilePath + filename);
        //            //fileUpload1.SaveAs(SaveFilePath + filename);
        //            string localfilename = filename.Remove(filename.LastIndexOf("."));
        //            // localfilepath = SaveFilePath + localfilename + ".xlsx";
        //            localfilepath = SaveFilePath + localfilename + ".csv";
        //            XLWorkbook workbook = new XLWorkbook();
        //            workbook.LoadFromFile(SaveFilePath + filename);
        //            //workbook.SaveToFile(localfilepath, ExcelVersion.Version2007);
        //            for (int i = 0; i < workbook.Worksheets.Count; i++)
        //            {
        //                Worksheet sheet = workbook.Worksheets[i];
        //                // string val = ((Spire.Xls.RichTextObject)((sheet.Rows[3].Cells[7]).RichText)).Text.Replace(" ", "");
        //                //if (!string.IsNullOrEmpty(val))
        //                // sheet.InsertColumn(8);
        //                sheet.SaveToFile(localfilepath, "^", Encoding.UTF8);
        //                StreamReader file1 = new StreamReader(localfilepath);
        //                string str = file1.ReadToEnd();
        //                file1.Close();
        //                str = str.Replace("\"", "");
        //                StreamWriter sw = File.AppendText(FilePath);
        //                sw.WriteLine(str);
        //                sw.Close();
        //                if (File.Exists(localfilepath))
        //                    File.Delete(localfilepath);
        //            }
        //            if (File.Exists(SaveFilePath + filename))
        //                File.Delete(SaveFilePath + filename);
        //            //ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Ethswitch file Renamed Sucessfully...');", true);
        //            //ddltxntype.SelectedIndex = 0;
        //            //txtfiledate.Text = "";
        //            // }
        //            //else
        //            //{
        //            //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Kindly brows the Renaming File...');", true);
        //            //}
        //        }
        //        catch (Exception ex)
        //        {
        //            throw ex;
        //            //ObjEJ.LabelMessage(lblMsg, ex.ToString(), "S");
        //        }
        //    }

        //    if (file.ToUpper().EndsWith(".XLSSSS"))
        //    {
        //        // Reading from a binary Excel file ('97-2003 format; *.xls)
        //        FileStream stream = File.Open(file, FileMode.Open, FileAccess.Read);
        //        IExcelDataReader excelReader = ExcelReaderFactory.CreateBinaryReader(stream);
        //        result = excelReader.AsDataSet();
        //        excelReader.Close();
        //    }
        //    if (file.ToUpper().EndsWith(".XLSSSS"))
        //    {
        //        List<string> items = new List<string>();
        //        for (int i = 0; i < result.Tables.Count; i++)
        //            items.Add(result.Tables[i].TableName.ToString());
        //        converToCSV(0, outputpath, file);
        //    }


        //}

        public void converToCSV(int ind, string outputpath, string file)
        {
            // sheets in excel file becomes tables in dataset
            //result.Tables[0].TableName.ToString(); // to get sheet name (table name)
            DataSet newresult = new DataSet();
            // string a = "";
            int row_no = 0;
            StringBuilder sb = new StringBuilder();
            //result.Tables[0].DefaultView.RowFilter = "column4 = '1442'";
            DataTable dt = (result.Tables[0].DefaultView).ToTable();

            newresult.Tables.Add(dt);
            while (row_no < newresult.Tables[ind].Rows.Count)
            {
                for (int i = 0; i < newresult.Tables[ind].Columns.Count; i++)
                {
                    //if ( i == 7)
                    //{
                    //    DateTime date = Convert.ToDateTime(result.Tables[ind].Rows[row_no][i].ToString());
                    //    string date1 = date.ToString("dd-MMM-yy");
                    //    a += date1 + "|";
                    //}
                    //else
                    //{
                    if (i == 7 && newresult.Tables[ind].Rows[row_no][i].ToString() != "")
                    {
                        sb.Append("^" + newresult.Tables[ind].Rows[row_no][i].ToString() + "^");
                    }
                    else
                        sb.Append(newresult.Tables[ind].Rows[row_no][i].ToString() + "^");
                    //}
                }
                row_no++;
                //ObjEJ.Write("" + row_no.ToString());
                // a += "\n";
                sb.Append("\n");

            }
            string output = outputpath;
            StreamWriter csv = new StreamWriter(@output, false);
            csv.Write(sb.ToString());
            csv.Close();
            if (File.Exists(file))
            {
                File.Delete(file);
            }
            return;
        }
    }
}