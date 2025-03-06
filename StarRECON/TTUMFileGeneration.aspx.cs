using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;
using ReconDAL;
using Recon_Configuration;
using System.Xml;
using System.IO;
using System.Text;
using Recon_Common;using Recon_TaskOperations;

namespace StarRecon
{
    public partial class TTUMFileGeneration : System.Web.UI.Page
    {
        Database db = new Database();
        clsMsgBoxConfigcs msgConfig = new clsMsgBoxConfigcs();
        ActivityLog activityLog = new ActivityLog();
        XmlDocument XMLDom = new XmlDocument();
        clsExtractANDUpload extractupload = new clsExtractANDUpload();
        clsGLPosting gl_Posting = new clsGLPosting();
        bool GL_Flag;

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
                db.SqlConnectionOpen();
                activityLog.Write("TTUMGen:- Sql Connection Open", Session["LogFileName"].ToString());

                if (!IsPostBack)
                {
                    if (Directory.Exists(HttpContext.Current.Request.PhysicalApplicationPath + "TTUM") == false)
                    {
                        Directory.CreateDirectory(HttpContext.Current.Request.PhysicalApplicationPath + "TTUM");
                    }
                    GridBind();
                    //txtTTUMGenDate.ReadOnly = true;
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    activityLog.Write("TTUMGen:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
            finally
            {
                db.SqlConnectionClose();
                activityLog.Write("TTUMGen:- Sql Connection Closed", Session["LogFileName"].ToString());
            }
        }
        private void GridBind()
        {
            db.SqlConnectionOpen();
            db.SqlFillDataSet("SELECT FILE_NAME,FILE_SETTLE_DATE,FILE_GENERATE_DATE,TOTAL_COUNT,STATUS FROM RECON_TTUMFILE_INFO WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "'");
            db.SqlDS.Tables[0].TableName = "TTUM";
            if (db.SqlDS.Tables["TTUM"].Rows.Count != 0)
            {
                grdTTUMGen.DataSource = db.SqlDS.Tables["TTUM"].DefaultView;
                grdTTUMGen.DataBind();
                grdTTUMGen.Visible = true;
            }
            else
            {
                grdTTUMGen.Visible = false;
            }

        }

        public void writeFile(string extractLine, string outFileName)
        {
            //WRITING THE EXTRACTED LINES
            StreamWriter swExtractFile;
            if (File.Exists(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\TTUM\\" + outFileName + ".txt"))
            {
                swExtractFile = File.AppendText(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\TTUM\\" + outFileName + ".txt");
            }
            else
            {
                swExtractFile = File.CreateText(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\TTUM\\" + outFileName + ".txt");
            }
            swExtractFile.WriteLine(extractLine);
            swExtractFile.Close();
        }

        //protected void btnGenerateTTUM_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        db.SqlConnectionOpen();
        //        activityLog.Write("TTUMGen:- Sql Connection Open", Session["LogFileName"].ToString());

        //        string entityID = "";
        //        string financialID = "";
        //        string outFilePath = "";
        //        string writeLine = "";
        //        string fileNMFlag = "TTUM";
        //        string tblField = "FILEGEN_ID,FILEGEN_NAME,FILEGEN_DESC,ENTITY_ID,FILENAME,TBL_NAME,TBL_FLD_NAME";
        //        string defaultVAL = "0,0,0,0,0";
        //        string tblName = "RECON_FILEGEN_VIEW";
        //        string fileExtn = "txt";
        //        string[] tblFieldSplit = tblField.Split(',');
        //        string[] defaultVALSplit = defaultVAL.Split(',');
        //        string filegenID = "";

        //        financialID = Session["FinID"].ToString();
        //        entityID = "E1";
        //        outFilePath = "\\TTUM\\";

        //        if (txtTTUMGenDate.Text == "")
        //        {
        //            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please enter date....')", true);
        //            return;
        //        }

        //        DateTime StartDate = Convert.ToDateTime(txtTTUMGenDate.Text.Trim());
        //        fileNMFlag = fileNMFlag + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "ddMMyy") + "_" + Session["UserName"].ToString() + "." + fileExtn;

        //        //recon.ConnectionOpen();
        //        db.SqlCmd.CommandText = "SELECT " + tblField + " FROM " + tblName + " WHERE FIN_ID='" + financialID + "' ";
        //        activityLog.Write("TTUMGen:- on Executing(SQL): " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
        //        SqlDataReader drRecordChk = db.SqlCmd.ExecuteReader();
        //        if (drRecordChk.HasRows)
        //        {
        //            while (drRecordChk.Read())
        //            {
        //                filegenID = drRecordChk["FILEGEN_ID"].ToString();
        //                for (int loopCount = 0; loopCount < tblFieldSplit.Length - 1; loopCount++)
        //                {
        //                    if (writeLine == "")
        //                    {
        //                        if (drRecordChk[loopCount].ToString() == "")
        //                        { writeLine = defaultVALSplit[loopCount].ToString(); }
        //                        else
        //                        { writeLine = drRecordChk[loopCount].ToString(); }
        //                    }
        //                    else
        //                    {
        //                        if (drRecordChk[loopCount].ToString() == "")
        //                        { writeLine = writeLine + "~" + defaultVALSplit[loopCount].ToString(); }
        //                        else
        //                        { writeLine = writeLine + "~" + drRecordChk[loopCount].ToString(); }
        //                    }
        //                }
        //                writeFile(writeLine, fileNMFlag, outFilePath);
        //            }
        //            drRecordChk.Dispose();
        //            db.SqlCommmandDispose();
        //            //recon.ConnectionClose();
        //            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('File Generated Sucessfully....')", true);
        //        }
        //        else
        //        {
        //            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('No Records Found....')", true);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        if (!ex.Message.Contains("Thread was being aborted"))
        //        {
        //            activityLog.Write("TTUMGen:- Exception: " + ex.Message, Session["LogFileName"].ToString());
        //        }
        //    }
        //    finally
        //    {
        //        db.SqlConnectionClose();
        //        activityLog.Write("TTUMGen:- Sql Connection Closed", Session["LogFileName"].ToString());
        //    }
        //}

        //public Boolean clsVISAExtract(string financialID, string entityID, string entityTYPE, string fullFileName, string fileName, string filePath, string networkNM, string outFileName, string outFilePath, string fileSplitter, string uploadSettleDT, string deviceType, out Int32 totalRECCount, out Int32 ExtractCount)
        //{
        protected void btnGenerateTTUM_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                string MsgFields = "";
                string TabFields = "";
                string Fld_Format = "";
                string FldReq = "";
                string DefaulVal = "";
                string Table_Fld_Name = "";
                string FileGenDate = "";
                string Validlength;
                string DetailLine = "";
                string ExtractedLine = "";
                char PadValue = ' ';
                string FileDate = "";
                string Bcode = "";
                string FileName = "";
                Int32 FldLength;
                string Migration_Date = "";
                Int32 i;
                Int32 FileID = 00;
                Int32 Count = 0;
                string Total_Amount = "0.00";
                Int32 TotalRecordCount = 0;
                int Amount_Source_fld_Length = 0;
                string[] MsgFldSplit;
                string[] FldLengthSplit;
                string[] FldReqFlagSplit;
                string[] FldFormatSplit;
                string[] TblFieldsSplit;
                string[] DefaultSplitVal;
                string fetchSqlQRY = string.Empty;
                string tblName = string.Empty;

                Double TotalSumAmount = 0;
                Double TotalTxnCount = 0;


                string OrgFileName = "TATA_ACQ_TTUM_";
                FileGenDate = extractupload.DateConversion("dd/MM/yyyy", txtTTUMGenDate.Text.ToString().Trim(), "dd-MMM-yy");
                DateTime dt = Convert.ToDateTime(FileGenDate.ToString().Trim());
                FileDate = dt.ToString("ddMMyy");
                //Migration_Date = dt.AddDays(1).ToString("dd-MM-yyyy");
                //Migration_Date = Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy~");
                //Migration_Date = Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy");
                Migration_Date = Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MM-yyyy");
                OrgFileName = OrgFileName + FileDate.ToString().Trim();

                db.SqlConnectionOpen();

                db.SqlCmd.CommandText = "SELECT FILE_NAME FROM RECON_TTUMFILE_INFO WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND FILE_NAME='" + OrgFileName.Trim() + "'";
                activityLog.Write("TTUM - " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                SqlDataReader drChkFile = db.SqlCmd.ExecuteReader();
                if (drChkFile.HasRows)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Already File Generated for this Settlement Date..!')", true);
                    return;
                }
                drChkFile.Dispose();
                drChkFile.Close();

                db.SqlCommmandDispose();
                Table_Fld_Name = "";
                XmlDocument XMLDom = new XmlDocument();
                XMLDom.Load(HttpContext.Current.Request.PhysicalApplicationPath + "XmlFiles/XMLTTUMFILE.xml");
                MsgFields = XMLDom.SelectSingleNode("Configuration/Detail_Message_Segment/MsgFields").InnerText.ToString();
                TabFields = XMLDom.SelectSingleNode("Configuration/Detail_Message_Segment/TabFields").InnerText.ToString();
                Validlength = XMLDom.SelectSingleNode("Configuration/Detail_Message_Segment/Validlength").InnerText.ToString();
                Fld_Format = XMLDom.SelectSingleNode("Configuration/Detail_Message_Segment/format").InnerText.ToString();
                FldReq = XMLDom.SelectSingleNode("Configuration/Detail_Message_Segment/FlDREQ").InnerText.ToString();
                DefaulVal = XMLDom.SelectSingleNode("Configuration/Detail_Message_Segment/DEFAULTVAL").InnerText.ToString();

                MsgFldSplit = MsgFields.ToString().Trim().Split(',');
                TblFieldsSplit = TabFields.ToString().Trim().Split(',');
                FldLengthSplit = Validlength.ToString().Trim().Split(',');
                FldFormatSplit = Fld_Format.ToString().Trim().Split(',');
                FldReqFlagSplit = FldReq.ToString().Trim().Split(',');
                DefaultSplitVal = DefaulVal.ToString().Trim().Split(',');

                for (int tabfld = 0; tabfld < TblFieldsSplit.Length; tabfld++)
                {
                    if (TblFieldsSplit[tabfld] != "")
                    {
                        Table_Fld_Name = Table_Fld_Name.Trim() + "," + TblFieldsSplit[tabfld].Trim();
                    }
                }

                Table_Fld_Name = Table_Fld_Name.Substring(1);
                fetchSqlQRY = "";
                if (rblExtractUpload.SelectedIndex == 0)
                { fetchSqlQRY = "SELECT COUNT(1) FROM MEMBER_3WAY_TTUM_F4 WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND TXN_SETTLED_DATE='" + FileGenDate.ToString().Trim() + "' AND MEM_RESPONSE_CODE IN ('0','26') AND ACQ_ISS_FLAG='A'"; }
                else
                { fetchSqlQRY = "SELECT COUNT(1) FROM MEMBER_4WAY_TTUM_F4 WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND TXN_SETTLED_DATE='" + FileGenDate.ToString().Trim() + "' AND MEM_RESPONSE_CODE IN ('0','26') AND ACQ_ISS_FLAG='A'"; }
                db.SqlCmd.CommandText = fetchSqlQRY;
                activityLog.Write("TTUM - " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                TotalRecordCount = Convert.ToInt32(db.SqlCmd.ExecuteScalar());
                if (TotalRecordCount > 0)
                {
                    try
                    {
                        if (rblExtractUpload.SelectedIndex == 0)
                        {
                            OrgFileName = OrgFileName + "_0";
                            //OrgFileName = "3WAY_" + OrgFileName + ""; 
                        }
                        else
                        {
                            OrgFileName = OrgFileName + "_1";
                            //OrgFileName = "4WAY_" + OrgFileName + ""; 
                        }
                        //db.SqlTransaction();

                        db.SqlCmd.CommandText = "SELECT FILE_NAME FROM RECON_TTUMFILE_INFO WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND FILE_NAME='" + OrgFileName.Trim() + "'";
                        activityLog.Write("TTUM - " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                        drChkFile = db.SqlCmd.ExecuteReader();
                        if (drChkFile.HasRows)
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Already File Generated for this Settlement Date..!')", true);
                            return;
                        }
                        drChkFile.Dispose();
                        drChkFile.Close();


                        db.SqlCmd.CommandText = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + Session["FinID"].ToString().Trim() + "','" + FileGenDate.ToString().Trim() + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "','" + OrgFileName.Trim() + "','" + TotalRecordCount.ToString().Trim() + "','NOT COMPLETED')";
                        activityLog.Write("TTUM - " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                        db.SqlCmd.ExecuteNonQuery();
                        db.SqlCommmandDispose();

                        db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "','" + FileGenDate.ToString().Trim() + "','" + OrgFileName.Trim() + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                        activityLog.Write("TTUM - " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                        db.SqlCmd.ExecuteNonQuery();
                        db.SqlCommmandDispose();

                        //db.SqlTxnCommit();
                        GridBind();
                    }
                    catch (Exception ex)
                    {
                        activityLog.Write(ex.Message.ToString(), Session["LogFileName"].ToString());
                        // db.SqlTxnRollback();
                    }

                    //Table_Fld_Name = Table_Fld_Name.Replace("AC_NUM1", "SUBSTRING (TERMINAL_ID,3,4) + '1032220001'  AS AC_NUM1");
                    //Table_Fld_Name = Table_Fld_Name.Replace("AC_NUM1", "'17351060115299'  AS AC_NUM1");
                    if (rblExtractUpload.SelectedIndex == 0)
                    {
                        tblName = "MEMBER_3WAY_TTUM_F4";
                        fetchSqlQRY = "SELECT " + Table_Fld_Name + " FROM " + tblName + " WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND TXN_SETTLED_DATE='" + FileGenDate.ToString().Trim() + "' AND MEM_RESPONSE_CODE IN ('0','26') AND ACQ_ISS_FLAG='A' ORDER BY TXN_SEQUENCE_NUMBER";
                    }
                    else
                    {
                        tblName = "MEMBER_4WAY_TTUM_F4";
                        fetchSqlQRY = "SELECT " + Table_Fld_Name + " FROM " + tblName + " WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND TXN_SETTLED_DATE='" + FileGenDate.ToString().Trim() + "' AND MEM_RESPONSE_CODE IN ('0','26') AND ACQ_ISS_FLAG='A' ORDER BY TXN_SEQUENCE_NUMBER";
                    }
                    activityLog.Write("TTUM - FETCHING TXN DETAILS FROM TABLE ", HttpContext.Current.Session["LogFileName"].ToString());
                    db.SqlFillDataSet(fetchSqlQRY);
                    db.SqlDS.Tables[0].TableName = tblName;
                    if (db.SqlDS.Tables[tblName].Rows.Count != 0)
                    {
                        foreach (DataRow drFileGen in db.SqlDS.Tables[tblName].Rows)
                        {
                            if (rblExtractUpload.SelectedValue == "3Way TTUM")
                            {

                                //if (Count <= TotalRecordCount)
                                //{
                                FileName = OrgFileName.Trim() + "_0" + FileID.ToString().Trim();
                                ExtractedLine = "";
                                DetailLine = "";
                                Bcode = "";
                                for (i = 0; i < MsgFldSplit.Length; i++)
                                {
                                    FldLength = Convert.ToInt32(FldLengthSplit[i].ToString().Trim());
                                    if (FldFormatSplit[i].ToString().Trim() == "N")
                                    {
                                        PadValue = '0';
                                    }
                                    else
                                    {
                                        PadValue = ' ';
                                    }

                                    if (FldReqFlagSplit[i].ToString().Trim() == "Y")
                                    {
                                        if (TblFieldsSplit[i].ToString().Trim() == "CURRENCY_CODE")
                                        {
                                            //db.SqlCmd.CommandText = "SELECT CUR_NAME FROM RECON_CURRENCY_CODE WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND CUR_CODE='" + drFileGen[TblFieldsSplit[i]].ToString().Trim() + "'";
                                            //SqlDataReader drCurCode = db.SqlCmd.ExecuteReader();
                                            //if (drCurCode.Read())
                                            //{
                                            //    DetailLine = drCurCode["CUR_NAME"].ToString().Trim();
                                            //}
                                            DetailLine = "INR";
                                        }

                                        if (TblFieldsSplit[i].ToString().Trim() == "REFNUM")
                                        {
                                            //DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim();
                                            DetailLine = Bcode.Substring(0, 4);
                                            DetailLine = DetailLine + "1040010002";
                                        }

                                        if (FldFormatSplit[i].ToString().Trim() == "N")
                                        {
                                            if (TblFieldsSplit[i].ToString().Trim() == "AMOUNT_SETTLEMENT")
                                            {
                                                Amount_Source_fld_Length = FldLength;
                                                Decimal TempVal = Convert.ToDecimal(drFileGen[TblFieldsSplit[i]].ToString().Trim());
                                                DetailLine = (TempVal).ToString();
                                                Decimal Tot_Amount = 0;
                                                Tot_Amount = Convert.ToDecimal(Total_Amount.ToString()) + Convert.ToDecimal(DetailLine.Trim());
                                                Total_Amount = Tot_Amount.ToString().Trim();

                                            }
                                            if (TblFieldsSplit[i].ToString().Trim() == "AC_NUM1")
                                            {
                                                Bcode = drFileGen[TblFieldsSplit[i]].ToString().Trim();
                                            }
                                        }

                                        if (DetailLine == "")
                                        {
                                            if (drFileGen[TblFieldsSplit[i]].ToString().Trim().Length == Convert.ToInt32(FldLengthSplit[i].ToString().Trim()))
                                            {
                                                DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim();
                                            }
                                            else
                                            {
                                                if (TblFieldsSplit[i].ToString().Trim() == "AC_NUM1")
                                                {
                                                    DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim().PadLeft(14, PadValue);
                                                    DetailLine = DetailLine.PadRight(Convert.ToInt32(FldLength), ' ');
                                                }
                                                else
                                                {
                                                    DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim().PadLeft(Convert.ToInt32(FldLength), PadValue);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (DetailLine.Length != Convert.ToInt32(FldLengthSplit[i].ToString().Trim()))
                                            {
                                                DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim().PadLeft(Convert.ToInt32(FldLength), PadValue);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        DetailLine = "";
                                        if (MsgFldSplit[i].ToString().Trim() == "SERVICE OUTLET")
                                        {
                                            DetailLine = Bcode.ToString().Trim().Substring(0, 4);
                                            DetailLine = DetailLine.PadRight(Convert.ToInt32(FldLength), PadValue);
                                        }

                                        if (MsgFldSplit[i].ToString().Trim() == "PART TRAN TYPE")
                                        {
                                            DetailLine = "C";
                                        }

                                        //if (MsgFldSplit[i].ToString().Trim() == "TXN PARTICULARS")
                                        //{
                                        //    DetailLine = ("NFS TXN" + FileDate.ToString().Trim() + " - " + (drFileGen["REFNUM"].ToString().Trim().PadLeft(12, '0'))).ToString().Trim().PadRight(Convert.ToInt32(FldLength), PadValue);
                                        //}

                                        //Changed by Bala 15Mar12 - Narration Format
                                        //17351060115299  INR1735    C00000000000100.00NFS TXN030312 - 000000006378       17351040010002
                                        if (MsgFldSplit[i].ToString().Trim() == "TXN PARTICULARS")
                                        {
                                            DetailLine = (FileDate.ToString().Trim() + "/" + (drFileGen["REFNUM"].ToString().Trim().PadLeft(4, '0')) + "/" + (drFileGen["TERMINAL_ID"].ToString().Trim()) + "NOTINHOST").ToString().Trim().PadRight(Convert.ToInt32(FldLength), PadValue);
                                            DetailLine.Replace("NFS TXN", "").Trim();
                                        }


                                        if (MsgFldSplit[i].ToString().Trim() == "VALUE DATE")
                                        {
                                            DetailLine = Migration_Date;

                                        }

                                        if (DetailLine == "")
                                        {
                                            DetailLine = DetailLine.ToString().Trim().PadRight(Convert.ToInt32(FldLength), PadValue);

                                        }
                                    }

                                    ExtractedLine = ExtractedLine + DetailLine;

                                }

                                writeFile(ExtractedLine, FileName);
                                Count = Count + 1;

                                if ((Count % 7999) == 0 || (Count == TotalRecordCount))
                                {
                                    //cHANGED BY BALA 15Mar12   -   File Generation Format Change
                                    //ExtractedLine = "17351040030007  INR1735    D" + Total_Amount.Trim().PadLeft(Amount_Source_fld_Length, '0') + "NFS TXN" + FileDate.Trim() + "                                                                                                                " + Migration_Date.Trim();
                                    ExtractedLine = "17351040030007  INR1735    D" + Total_Amount.Trim().PadLeft(Amount_Source_fld_Length, '0') + "NFS MISSING TXN" + FileDate.Trim() + "                                                                                                        " + Migration_Date.Trim();

                                    writeFile(ExtractedLine, FileName);
                                    Total_Amount = "0.00";

                                    FileID = FileID + 1;
                                    continue;
                                }
                            }
                            else
                            {
                                //if (Count <= TotalRecordCount)
                                //{
                                FileName = OrgFileName.Trim() + "_0" + FileID.ToString().Trim();
                                ExtractedLine = "";
                                DetailLine = "";
                                Bcode = "";
                                for (i = 0; i < MsgFldSplit.Length; i++)
                                {
                                    FldLength = Convert.ToInt32(FldLengthSplit[i].ToString().Trim());
                                    if (FldFormatSplit[i].ToString().Trim() == "N")
                                    {
                                        PadValue = '0';
                                    }
                                    else
                                    {
                                        PadValue = ' ';
                                    }

                                    if (FldReqFlagSplit[i].ToString().Trim() == "Y")
                                    {
                                        if (TblFieldsSplit[i].ToString().Trim() == "CURRENCY_CODE")
                                        {
                                            //db.SqlCmd.CommandText = "SELECT CUR_NAME FROM RECON_CURRENCY_CODE WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND CUR_CODE='" + drFileGen[TblFieldsSplit[i]].ToString().Trim() + "'";
                                            //SqlDataReader drCurCode = db.SqlCmd.ExecuteReader();
                                            //if (drCurCode.Read())
                                            //{
                                            //    DetailLine = drCurCode["CUR_NAME"].ToString().Trim();
                                            //}
                                            DetailLine = "INR";
                                        }

                                        if (TblFieldsSplit[i].ToString().Trim() == "REFNUM")
                                        {
                                            //DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim();
                                            DetailLine = Bcode.Substring(0, 4);
                                            DetailLine = DetailLine + "1040010002";
                                        }

                                        if (FldFormatSplit[i].ToString().Trim() == "N")
                                        {
                                            if (TblFieldsSplit[i].ToString().Trim() == "AMOUNT_SETTLEMENT")
                                            {
                                                Amount_Source_fld_Length = FldLength;
                                                Decimal TempVal = Convert.ToDecimal(drFileGen[TblFieldsSplit[i]].ToString().Trim());
                                                DetailLine = (TempVal).ToString();
                                                Decimal Tot_Amount = 0;
                                                Tot_Amount = Convert.ToDecimal(Total_Amount.ToString()) + Convert.ToDecimal(DetailLine.Trim());
                                                Total_Amount = Tot_Amount.ToString().Trim();

                                            }
                                            if (TblFieldsSplit[i].ToString().Trim() == "AC_NUM1")
                                            {
                                                Bcode = drFileGen[TblFieldsSplit[i]].ToString().Trim();
                                            }
                                        }

                                        if (DetailLine == "")
                                        {
                                            if (drFileGen[TblFieldsSplit[i]].ToString().Trim().Length == Convert.ToInt32(FldLengthSplit[i].ToString().Trim()))
                                            {
                                                DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim();
                                            }
                                            else
                                            {
                                                if (TblFieldsSplit[i].ToString().Trim() == "AC_NUM1")
                                                {
                                                    DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim().PadLeft(14, PadValue);
                                                    DetailLine = DetailLine.PadRight(Convert.ToInt32(FldLength), ' ');
                                                }
                                                else
                                                {
                                                    DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim().PadLeft(Convert.ToInt32(FldLength), PadValue);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (DetailLine.Length != Convert.ToInt32(FldLengthSplit[i].ToString().Trim()))
                                            {
                                                DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim().PadLeft(Convert.ToInt32(FldLength), PadValue);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        DetailLine = "";
                                        if (MsgFldSplit[i].ToString().Trim() == "SERVICE OUTLET")
                                        {
                                            DetailLine = Bcode.ToString().Trim().Substring(0, 4);
                                            DetailLine = DetailLine.PadRight(Convert.ToInt32(FldLength), PadValue);
                                        }

                                        if (MsgFldSplit[i].ToString().Trim() == "PART TRAN TYPE")
                                        {
                                            DetailLine = "C";
                                        }

                                        //if (MsgFldSplit[i].ToString().Trim() == "TXN PARTICULARS")
                                        //{
                                        //    DetailLine = ("NFS TXN" + FileDate.ToString().Trim() + " - " + (drFileGen["REFNUM"].ToString().Trim().PadLeft(12, '0'))).ToString().Trim().PadRight(Convert.ToInt32(FldLength), PadValue);
                                        //}

                                        //Changed by Bala 15Mar12 - Narration Format
                                        //17351060115299  INR1735    C00000000000100.00NFS TXN030312 - 000000006378       17351040010002
                                        if (MsgFldSplit[i].ToString().Trim() == "TXN PARTICULARS")
                                        {
                                            DetailLine = (FileDate.ToString().Trim() + "/" + (drFileGen["REFNUM"].ToString().Trim().PadLeft(4, '0')) + "/" + (drFileGen["TERMINAL_ID"].ToString().Trim())).ToString().Trim().PadRight(Convert.ToInt32(FldLength), PadValue);
                                            DetailLine.Replace("NFS TXN", "").Trim();
                                        }


                                        if (MsgFldSplit[i].ToString().Trim() == "VALUE DATE")
                                        {
                                            DetailLine = Migration_Date;
                                        }

                                        if (DetailLine == "")
                                        {
                                            DetailLine = DetailLine.ToString().Trim().PadRight(Convert.ToInt32(FldLength), PadValue);

                                        }
                                    }

                                    ExtractedLine = ExtractedLine + DetailLine;

                                }

                                writeFile(ExtractedLine, FileName);
                                Count = Count + 1;

                                if ((Count % 7999) == 0 || (Count == TotalRecordCount))
                                {
                                    //cHANGED BY BALA 15Mar12   -   File Generation Format Change
                                    //ExtractedLine = "17351040030007  INR1735    D" + Total_Amount.Trim().PadLeft(Amount_Source_fld_Length, '0') + "NFS TXN" + FileDate.Trim() + "                                                                                                                " + Migration_Date.Trim();
                                    ExtractedLine = "17351040030007  INR1735    D" + Total_Amount.Trim().PadLeft(Amount_Source_fld_Length, '0') + "NFS TXN/" + FileDate.Trim() + "                                                                                                               " + Migration_Date.Trim();

                                    writeFile(ExtractedLine, FileName);
                                    Total_Amount = "0.00";

                                    FileID = FileID + 1;
                                    continue;
                                }
                            }
                        }
                        //
                        try
                        {
                            db.SqlTransaction();
                            db.SqlCmd.CommandText = "UPDATE RECON_TTUMFILE_INFO SET STATUS='COMPLETED' WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND FILE_SETTLE_DATE='" + FileGenDate.ToString().Trim() + "' AND FILE_GENERATE_DATE='" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "' AND FILE_NAME='" + OrgFileName.Trim() + "'";
                            activityLog.Write(db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                            db.SqlCmd.ExecuteNonQuery();
                            db.SqlCommmandDispose();
                            db.SqlTxnCommit();

                            //========ADDED FOR NFS ACQUIRER GL POSTING PROCESS==========
                            TotalTxnCount = 0;
                            TotalSumAmount = 0;
                            fetchSqlQRY = "";
                            if (rblExtractUpload.SelectedIndex == 0)
                            { fetchSqlQRY = "SELECT SUM(AMOUNT_SETTLEMENT) AS AMOUNT_CLIAM ,COUNT(AMOUNT_SETTLEMENT) AS TXNCOUNT FROM MEMBER_3WAY_TTUM_F4 WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND TXN_SETTLED_DATE='" + FileGenDate.ToString().Trim() + "' AND MEM_RESPONSE_CODE IN ('0','26') AND ACQ_ISS_FLAG='A'"; }
                            else
                            { fetchSqlQRY = "SELECT SUM(AMOUNT_SETTLEMENT) AS AMOUNT_CLIAM ,COUNT(AMOUNT_SETTLEMENT) AS TXNCOUNT FROM MEMBER_4WAY_TTUM_F4 WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND TXN_SETTLED_DATE='" + FileGenDate.ToString().Trim() + "' AND MEM_RESPONSE_CODE IN ('0','26') AND ACQ_ISS_FLAG='A'"; }
                            db.SqlCmd.CommandText = fetchSqlQRY;
                            SqlDataReader drGetglACCTdet = db.SqlCmd.ExecuteReader();
                            while (drGetglACCTdet.Read())
                            {
                                TotalTxnCount = Convert.ToDouble(drGetglACCTdet["TXNCOUNT"].ToString());
                                TotalSumAmount = Convert.ToDouble(drGetglACCTdet["AMOUNT_CLIAM"].ToString());
                            }
                            drGetglACCTdet.Dispose();
                            drGetglACCTdet.Close();
                            if (TotalTxnCount > 0)
                            {
                                try
                                {
                                    if (rblExtractUpload.SelectedIndex == 0)
                                    {
                                        GL_Flag = gl_Posting.PostCHBKGL("INTER-SOL PARKING GL", "RBI_NFS_SETTLEMENT", "GL NFS ACQUIRER [" + FileGenDate.ToString() + "] - " + OrgFileName.Trim(), "NFSSUMAMT3WAY", "", "", "", "", Convert.ToString(TotalSumAmount), "CR", FileGenDate, FileGenDate, "");
                                        GL_Flag = gl_Posting.PostCHBKGL("RBI_NFS_SETTLEMENT", "INTER-SOL PARKING GL", "GL NFS ACQUIRER [" + FileGenDate.ToString() + "] - " + OrgFileName.Trim(), "NFSSUMAMT3WAY", "", "", "", "", Convert.ToString(TotalSumAmount), "DR", FileGenDate, FileGenDate, "");
                                    }
                                    if (rblExtractUpload.SelectedIndex == 1)
                                    {
                                        GL_Flag = gl_Posting.PostCHBKGL("RECEIVABLE_MASTER_POOL", "RBI_NFS_SETTLEMENT", "GL NFS ACQUIRER [" + FileGenDate.ToString() + "] - " + OrgFileName.Trim(), "NFSSUMAMT4WAY", "", "", "", "", Convert.ToString(TotalSumAmount), "CR", FileGenDate, FileGenDate, "");
                                        GL_Flag = gl_Posting.PostCHBKGL("RBI_NFS_SETTLEMENT", "RECEIVABLE_MASTER_POOL", "GL NFS ACQUIRER [" + FileGenDate.ToString() + "] - " + OrgFileName.Trim(), "NFSSUMAMT4WAY", "", "", "", "", Convert.ToString(TotalSumAmount), "DR", FileGenDate, FileGenDate, "");
                                    }
                                }
                                catch (Exception ex)
                                {
                                    activityLog.Write("TTUM-Gen: Exception: " + ex.Message.ToString(), Session["LogFileName"].ToString());
                                }
                            }
                            //====================================

                            GridBind();
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('TTUM FILE GENERATED SUCCESSFULLY..!')", true);
                            return;
                        }
                        catch (Exception ex)
                        {
                            activityLog.Write("TTUM-Gen: Exception: " + ex.Message.ToString(), Session["LogFileName"].ToString());
                            db.SqlTxnRollback();
                        }

                    }
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('No Records Found for this Settlement Date..!')", true);
                    return;
                }
            }
            catch (Exception ex)
            {
                activityLog.Write("TTUM-Gen: Exception: " + ex.Message.ToString(), Session["LogFileName"].ToString());
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('TTUM Generation Process Failled..!')", true);
            }
            finally
            {
                db.SqlConnectionClose();
            }
        }


        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            txtTTUMGenDate.Text = "";
            //divcalTTUMDate.Visible = false;
        }

        protected void rblExtractUpload_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}