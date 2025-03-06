using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using Recon_Common;
using System.Data.OracleClient;
using System.IO;
using Recon_TaskOperations;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using System.Configuration;
using System.Web.Configuration;
using System.Text;
using Newtonsoft.Json;
using ReconDAL;
using ClosedXML.Excel;
using Recon_Reports;
using System.Net.Mail;
using System.Net;


namespace StarRECON.App_Class
{
    public class API_Upload : ActivityLog
    {
        public DataTable GetGeneralConfig()
        {
            string FinId = "F2";
            License lic = new License();
            string keyDataValue = lic.readLicenseFile(HttpContext.Current.Request.PhysicalApplicationPath + "\\License.lic");

            string General_DB = lic.getKeyValue(keyDataValue, "[INST_" + FinId + "]", "INST_DB");
            string General_DBKey = lic.getKeyValue(keyDataValue, "[INST_" + FinId + "]", "INST_DB_KEY").Replace("^", " ").Replace("*", "=");
            string Qry = string.Empty;
            HttpContext.Current.Session["General_DB"] = General_DB;
            DataTable dt = new DataTable();
            if (General_DB == "1")
            {
                Qry = "SELECT * FROM RECON_CONFIG_GENERAL";
                OracleDALAPI DAL = new OracleDALAPI();
                DAL.ReturnDataTable(Qry, CommandType.Text, dt, null);
            }
            else if (General_DB == "2")
            {
                //SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                //Qry = "SELECT * FROM RECON_CONFIG_GENERAL";
                //DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            return dt;

        }
        private int ChkCountAPI(string Qry1, string General_DB)
        {
            int dbFlag = 0;
            if (General_DB == "1")
                dbFlag = 1;
            else if (General_DB == "2")
                dbFlag = 2;
            int ccount = 0;
            if (dbFlag == 1)
            {
                OracleDALAPI DAL = new OracleDALAPI();
                ccount = Convert.ToInt32(DAL.ReturnScalar(Qry1, CommandType.Text));
            }
            else if (dbFlag == 2)
            {
                //SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                //ccount = Convert.ToInt32(DAL.ReturnScalar(Qry1, CommandType.Text));
            }
            return ccount;
        }

        public static void ControlFileCreation_API_New_2(DataTable dt,
                                                     string _tableName,
                                                     string _fieldNames,
                                                     string controlPathAndFName,
                                                     string errorLogPathAndFName,
                                                     int fNo,
                                                     string DBFlag,
                                                     ConcurrentQueue<string> _cq_log,
                                                     Action<ConcurrentQueue<string>, string> write_Log,
                                                     HttpContext hcCurrent = null)
        {
            StreamWriter swCtlFile = File.CreateText(controlPathAndFName);
            try
            {
                write_Log(_cq_log, "File No [" + fNo + "]: Control File Creation Start");
                int RowCnt = dt.Rows.Count;
                if (dt.Rows.Count > 0)
                {
                    swCtlFile.WriteLine("OPTIONS (ERRORS=100000000, ROWS=100000000)");
                    swCtlFile.WriteLine("LOAD DATA ");
                    swCtlFile.WriteLine("BADFILE " + "'" + errorLogPathAndFName + "'");
                    swCtlFile.WriteLine("APPEND");
                    swCtlFile.WriteLine("INTO TABLE " + _tableName);
                    swCtlFile.WriteLine("(");
                    int rowNo = 1;
                    string DBFields = string.Empty;

                    foreach (DataRow dr in dt.Rows)
                    {
                        DBFields = DBFields + "," + dr["column_name"].ToString();
                    }
                    DBFields = DBFields.ToString().Substring(1);

                    string[] RawFields = _fieldNames.Split(',');
                    //string[] RawFields = DBFields.Split(',');
                    foreach (string Fields in RawFields)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            if (Fields == dr["column_name"].ToString())
                            //if (RawFields[rowNo-1].ToString() == dr["column_name"].ToString())
                            {
                                string ctlFieldType = string.Empty;
                                switch (dr["DATA_TYPE"].ToString())
                                {
                                    case "NUMBER":
                                        ctlFieldType = "Integer External";
                                        break;
                                    case "VARCHAR2":
                                        ctlFieldType = "Char(" + dr["data_length"].ToString() + ")";
                                        break;
                                    case "DATE":
                                        ctlFieldType = "DATE";
                                        break;
                                    default:
                                        ctlFieldType = "Char(5000)";
                                        break;
                                }
                                if (RowCnt == rowNo)
                                {
                                    if (dr["DATA_TYPE"].ToString() == "DATE")
                                        ctlFieldType = ctlFieldType + " TERMINATED BY '^'" + " " + '"' + "to_date(:" + dr["column_name"].ToString() + ",'dd-MM-yy')" + '"';
                                    else
                                        ctlFieldType = ctlFieldType + " TERMINATED BY '^'" + " " + '"' + "TRIM(:" + dr["column_name"].ToString() + ")" + '"';
                                }
                                else
                                {
                                    if (dr["DATA_TYPE"].ToString() == "DATE")
                                        ctlFieldType = ctlFieldType + " TERMINATED BY '^'" + " " + '"' + "to_date(:" + dr["column_name"].ToString() + ",'dd-MM-yy')" + '"' + ",";
                                    else
                                        ctlFieldType = ctlFieldType + " TERMINATED BY '^'" + " " + '"' + "TRIM(:" + dr["column_name"].ToString() + ")" + '"' + ",";
                                }
                                swCtlFile.WriteLine(dr["column_name"].ToString() + " " + ctlFieldType.ToString());
                                swCtlFile.Flush();

                                rowNo++;
                            }
                        }
                    }
                    swCtlFile.Flush();
                    write_Log(_cq_log, "File No [" + fNo + "]: Writing Control File Completes...");
                    swCtlFile.WriteLine(")");
                    swCtlFile.Close();
                    //ErrorMsg = "";
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
                swCtlFile.Close();
                write_Log(_cq_log, "File No [" + fNo + "]: Exception from Control File");
            }

        }


        public string Upload_NewAPI(String UploadFilePath, int u_threadCount, List<string> filteredFiles, string UserName)
        {
            string RetMsg = string.Empty;
            try
            {
                string ProcessedFilePath = HttpContext.Current.Server.MapPath(@"Files\Upload\ProcessedFiles\");
                string UploadProcessedFilePath = Path.Combine(ProcessedFilePath, UserName);
                string Result = string.Empty;
                string Qry = string.Empty;

                //string UserName = "ApiT";
                string UserID = "777";
                string FinId = "F2";
                License lic = new License();
                clsMsgBoxConfigcs msgConfig = new clsMsgBoxConfigcs();
                string keyDataValue = lic.readLicenseFile(HttpContext.Current.Request.PhysicalApplicationPath + "\\License.lic");
                if (lic.getKeyValue(keyDataValue, "[INST_" + FinId + "]", "INST_DB") == "")
                {
                    return msgConfig.GetXMLValues("LIC_MSG_3");
                }
                string General_DB = lic.getKeyValue(keyDataValue, "[INST_" + FinId + "]", "INST_DB");
                string General_DBKey = lic.getKeyValue(keyDataValue, "[INST_" + FinId + "]", "INST_DB_KEY").Replace("^", " ").Replace("*", "=");
                string LogFilepath = HttpContext.Current.Request.PhysicalApplicationPath + "Log\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy~") + UserName + ".txt";

                int dbFlag = 0;
                if (General_DB == "1")
                    dbFlag = 1;
                else if (General_DB == "2")
                    dbFlag = 2;

                //  string pathOfLog = LogFilepath.Trim().Replace(".txt", "_Upload.txt");
                RandomGenerator rg = new RandomGenerator();
                string pathOfLog = LogFilepath.Trim().Replace(".txt", "_Upload" + "_" + rg.Next(10000, 99999) + "_" + DateTime.Now.ToString("ddMMyyHHmmss") + ".txt");

                string pathOfUploadLog = Path.GetFileNameWithoutExtension(pathOfLog) + "_Upload_" + rg.Next(10000, 99999) + "_" + DateTime.Now.ToString("ddMMyyHHmmss") + ".log";


                DataTable dt = new DataTable();
                string UploadSeperator = string.Empty;
                string UploadTblName = string.Empty;
                string TableFields = string.Empty;
                string DBServerIP = string.Empty;
                string DBServerUploadFilePath = string.Empty;
                string DBServerControlFilePath = string.Empty;
                string DBServerErrorFilePath = string.Empty;

                HashSet<string> file = new HashSet<string>(Directory.GetFiles(UploadFilePath, "*.*").Select(Path.GetFileName));
                if (Directory.Exists(UploadFilePath))
                {
                    List<List_Files_Details> lstFiles = new List<List_Files_Details>();
                    foreach (string fileName in filteredFiles)
                    {
                        List_Files_Details objFiles = new List_Files_Details();
                        objFiles.FileName = fileName;
                        lstFiles.Add(objFiles);
                    }

                    if (lstFiles.Count > 0)
                    {
                        var FileList = String.Join("','", (from a in lstFiles orderby a.FileName ascending select a.FileName).ToArray());
                        Qry = "Select DISTINCT FNAME,ENTITY_ID,STATUS from RECON_UPLOADINFO WHERE FNAME IN('" + FileList.ToString() + "')";
                        if (dbFlag == 1)
                        {
                            OracleDALAPI DAL = new OracleDALAPI();
                            DAL.ReturnDataTable(Qry, CommandType.Text, dt, null);
                        }
                        else if (dbFlag == 2)
                        {
                            //SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                            //DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                        }


                        if (dt.Rows.Count != 0)
                        {
                            if (!GetXMLNodeValue("XMLRecon.xml", "PREVIOUS_FILE_DEL_ENTITY_ID").Contains(dt.Rows[0]["ENTITY_ID"].ToString()))
                            {
                                (from t in dt.AsEnumerable()
                                 join x in lstFiles on t.Field<string>("FNAME") equals x.FileName
                                 select x).ToList().ForEach(x => { x.ErrorMsg = "File is already uploaded"; x.IsValid = false; });
                            }
                            DataRow[] drstatus = dt.Select("STATUS='PROGRESS'");
                            if (drstatus.Length > 0)
                            {
                                DataTable dtstatus = drstatus.CopyToDataTable();
                                dtstatus.AcceptChanges();
                                if (dtstatus.Rows.Count != 0)
                                {
                                    (from t in dtstatus.AsEnumerable()
                                     join x in lstFiles on t.Field<string>("FNAME") equals x.FileName
                                     select x).ToList().ForEach(x => { x.ErrorMsg = "File is Under Upload Process."; x.IsValid = false; });
                                }
                                else
                                    dt.Rows.Clear();
                            }
                        }

                        string Qry1 = "";
                        for (int jl = 0; jl < lstFiles.Count; jl++)
                        {
                            List_Files_Details li = lstFiles.ElementAt(jl);
                            if (li.FileName.Contains("BANKSTMT"))
                            {
                                Qry1 = "SELECT COUNT(1) FROM RECON_BKSTMT_UPLOAD_F2";
                            }
                            else if (li.FileName.Contains("BRNEFT"))
                            {
                                Qry1 = "SELECT COUNT(1) FROM RECON_ENCOLECT_UPLOAD_F2 WHERE DEVICE_TYPE='BRNEFT'";
                            }
                            else if (li.FileName.Contains("ENCOLLECT_RT"))
                            {
                                Qry1 = "SELECT COUNT(1) FROM RECON_ENCOLECT_UPLOAD_F2 WHERE DEVICE_TYPE<>'BRNEFT' AND TXN_IDENTIFIER='RETAIL'";
                            }
                            else if (li.FileName.Contains("ENCOLLECT_VF"))
                            {
                                Qry1 = "SELECT COUNT(1) FROM RECON_ENCOLECT_UPLOAD_F2 WHERE DEVICE_TYPE<>'BRNEFT' AND TXN_IDENTIFIER='VF'";
                            }
                            else if (li.FileName.Contains("EQTSGL"))
                            {
                                Qry1 = "SELECT COUNT(1) FROM RECON_HOST_UPLOAD_F2 WHERE NETWORK_NAME='BRS'";
                            }
                            if (Qry1 != "" && ChkCountAPI(Qry1, General_DB) > 0)
                            {
                                li.ErrorMsg = "Please reconcile previous days file";
                                li.IsValid = false;
                            }
                        }

                        foreach (List_Files_Details li in lstFiles)
                        {
                            if (li.FileName.Contains("BANKSTMT"))
                            {
                                // get count of bksmt upload table
                            }
                            else if (li.FileName.Contains("BRNEFT"))
                            {
                                // get count of bksmt upload table
                            }
                            else if (li.FileName.Contains("ENCOLLECT"))
                            {
                                // get count of bksmt upload table
                            }
                            else if (li.FileName.Contains("EQTSGL"))
                            {
                                // get count of bksmt upload table
                            }

                        }
                    }
                    else
                        return "No files are selected";
                    /////////////////////////////////////////////////////


                    if (dbFlag == 2)
                    {
                        DBServerIP = GetXMLNodeValue("XMLRecon.xml", "DB_SERVER_IP");
                        DBServerUploadFilePath = GetXMLNodeValue("XMLRecon.xml", "DB_SERVER_UPLOADFILE_PATH");
                        DBServerControlFilePath = GetXMLNodeValue("XMLRecon.xml", "DB_SERVER_CONTROLFILE_PATH");
                        DBServerErrorFilePath = GetXMLNodeValue("XMLRecon.xml", "DB_SERVER_ERRORFILE_PATH");
                        if (DBServerIP != "-1")
                        {
                            Write("DB Server Upload File Path :" + DBServerIP + DBServerUploadFilePath);
                            if (!Directory.Exists(DBServerIP + DBServerUploadFilePath))
                                return "DB Server Upload File Path Not Found or Not Configured";
                            else
                                Array.ForEach(Directory.GetFiles(DBServerIP + DBServerUploadFilePath), File.Delete);
                            Write("DB Server Control File Path :" + DBServerIP + DBServerControlFilePath);
                            if (!Directory.Exists(DBServerIP + DBServerControlFilePath))
                                return "DB Server Control File Path Not Found or Not Configured";
                            else
                                Array.ForEach(Directory.GetFiles(DBServerIP + DBServerControlFilePath), File.Delete);
                            Write("DB Server Error File Path :" + DBServerIP + DBServerErrorFilePath);
                            if (!Directory.Exists(DBServerIP + DBServerErrorFilePath))
                                return "DB Server Error File Path Not Found or Not Configured";
                            else
                                Array.ForEach(Directory.GetFiles(DBServerIP + DBServerErrorFilePath), File.Delete);
                        }
                    }

                    foreach (var sublst in lstFiles)
                    {
                        if (sublst.ErrorMsg.Equals(""))
                        {
                            if (General_DB == "1")
                            {
                                OracleDALAPI DAL = new OracleDALAPI();
                                Qry = "INSERT INTO RECON_UPLOADINFO(FIN_ID,FNAME,UPLOADDATE,STATUS,USER_NAME)";
                                Qry = Qry + "VALUES('" + sublst.FinId + "','" + sublst.FileName + "',(Select sysdate from dual),'PROGRESS','" + UserName + "')";
                                DAL.ExecuteDML(Qry, CommandType.Text, null);
                            }
                            else if (General_DB == "2")
                            {
                                //SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                //Qry = "INSERT INTO RECON_UPLOADINFO(FIN_ID,FNAME,UPLOADDATE,STATUS,USER_NAME)";
                                //Qry = Qry + "VALUES('" + sublst.FinId + "','" + sublst.FileName + "',GETDATE(),'PROGRESS','" + HttpContext.Current.Session["UserName"].ToString() + "')";
                                //DAL.ExecuteDML(Qry, CommandType.Text);
                            }

                        }
                    }

                    if (lstFiles.Count > 0)
                    {
                        foreach (var sublst in lstFiles)
                        {
                            if (sublst.ErrorMsg.Equals(""))
                            {
                                Qry = "SELECT ENTITY_ID,FDATE,FILE_ID,SUM(EXTRACT_REC_COUNT) AS EXTRACT_REC_COUNT,(SELECT TXN_VIEWER_FLAG FROM RECON_ENTITY WHERE ENTITY_ID=A.ENTITY_ID) AS TXN_VIEWER_FLAG FROM RECON_EXTRACTINFO A WHERE UPLOAD_FNAME='" + sublst.FileName + "' GROUP BY A.ENTITY_ID,A.FDATE,A.FILE_ID";
                                if (dbFlag == 1)
                                {
                                    OracleDALAPI DAL = new OracleDALAPI();
                                    DAL.ReturnDataTable(Qry, CommandType.Text, dt, null);
                                }
                                else if (dbFlag == 2)
                                {
                                    //SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                    //DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                                }

                                if (dt.Rows.Count == 0)
                                {
                                    sublst.ErrorMsg = "Selected file are not extracted";
                                    sublst.IsValid = false;
                                    continue;
                                }
                                Qry = "";
                                Qry = "SELECT ENTITY_NAME FROM RECON_ENTITY WHERE ENTITY_ID='" + dt.Rows[0]["ENTITY_ID"].ToString() + "'";
                                if (dbFlag == 1)
                                {
                                    OracleDALAPI DAL = new OracleDALAPI();
                                    DAL.ReturnDataTable(Qry, CommandType.Text, dt, null);
                                }
                                else if (dbFlag == 2)
                                {
                                    //SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                    //DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                                }
                                if (dt.Rows.Count > 0)
                                {
                                    //Fetching Upload Seperator
                                    Qry = "Select DISTINCT UPLOAD_SEPERATOR_CHAR FROM RECON_CONFIG_FILE_STRUCTURE WHERE FILE_ID='" + dt.Rows[0]["FILE_ID"].ToString() + "' AND RECORD_TYPE='D'";
                                    if (dbFlag == 1)
                                    {
                                        OracleDALAPI DAL = new OracleDALAPI();
                                        UploadSeperator = DAL.ReturnScalar(Qry, CommandType.Text);
                                    }
                                    else if (dbFlag == 2)
                                    {
                                        //SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                        //UploadSeperator = DAL.ReturnScalar(Qry, CommandType.Text);
                                    }
                                    if (UploadSeperator.Equals(""))
                                    {
                                        sublst.ErrorMsg = "Upload Seperator is empty";
                                        sublst.IsValid = false;
                                        continue;
                                    }


                                    //==============================
                                    UploadTblName = "";
                                    if (dbFlag == 1)
                                    {
                                        OracleDALAPI DAL = new OracleDALAPI();
                                        Qry = " SELECT listagg(TBL_FIELD,',') within group (order by A.FIELD_ID,A.MAP_ID DESC ) as elements FROM RECON_CONFIG_FILE_FIELD_MAP A INNER JOIN RECON_CONFIG_FILE_FIELD B ON  A.FILE_ID=B.FILE_ID AND A.FIELD_ID=B.UNIQUE_ID WHERE A.FIN_ID='" + sublst.FinId + "' AND ENTITY_ID='" + dt.Rows[0]["ENTITY_ID"].ToString() + "' AND A.FILE_ID='" + dt.Rows[0]["FILE_ID"].ToString() + "' AND A.RECORD_TYPE='D'";
                                        TableFields = DAL.ReturnScalar(Qry, CommandType.Text);
                                    }
                                    else if (dbFlag == 2)
                                    {
                                        //SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                        //Qry = "DECLARE @Rows varchar(max)";
                                        //Qry = Qry + " SELECT @Rows=COALESCE(@Rows + ',', '') + TBL_FIELD FROM RECON_CONFIG_FILE_FIELD_MAP A INNER JOIN RECON_CONFIG_FILE_FIELD B ON  A.FILE_ID=B.FILE_ID AND A.FIELD_ID=B.UNIQUE_ID INNER JOIN RECON_FINANCIAL C ON A.FIN_ID=C.FIN_ID WHERE (A.FIN_ID='" + sublst.FinId + "' OR C.PFIN_ID='" + sublst.FinId + "') AND ENTITY_ID='" + dt.Rows[0]["ENTITY_ID"].ToString() + "' AND A.FILE_ID='" + dt.Rows[0]["FILE_ID"].ToString() + "' AND A.RECORD_TYPE='D' ORDER BY A.FIELD_ID,A.MAP_ID DESC";
                                        //Qry = Qry + " SELECT @Rows";
                                        //TableFields = DAL.ReturnScalar(Qry, CommandType.Text);
                                    }
                                    if (TableFields.Equals(""))
                                    {
                                        sublst.ErrorMsg = "Table field map is not available";
                                        sublst.IsValid = false;
                                        continue;
                                    }
                                    try
                                    {
                                        if (dbFlag == 2)
                                            CopyPasteFile(sublst.FileName, UploadFilePath, DBServerIP + DBServerUploadFilePath, sublst.FileName);
                                    }
                                    catch (Exception Ex)
                                    {
                                        sublst.ErrorMsg = Ex.Message;
                                        sublst.IsValid = false;
                                        continue;
                                    }


                                }
                                else
                                {
                                    sublst.ErrorMsg = "File is not Extracted";
                                    sublst.IsValid = false;
                                }

                                if (sublst.ErrorMsg == "")
                                {
                                    sublst.IsValid = true;
                                }
                            }
                        }
                        ///////

                        //Write("Please find below numbers w.r.to file name, which are used in log during multithreaded upload process");
                        // Write("===PAUSED===");
                        // Write("[Note: Please check further upload process log in \"" + pathOfLog + "\".]");

                        List<Recon_TaskOperations.BL_Task_Extract_Upload.TaskQueueStackForSQLLoader> list = new List<Recon_TaskOperations.BL_Task_Extract_Upload.TaskQueueStackForSQLLoader>();
                        ConcurrentQueue<string> _log = new ConcurrentQueue<string>();
                        CancellationTokenSource source = new CancellationTokenSource();
                        CancellationToken token = source.Token;
                        Task.Factory.StartNew(() =>
                        {
                            using (StreamWriter w = File.AppendText(pathOfLog))
                            {
                                while (true)
                                {
                                    if (token.IsCancellationRequested)
                                    {
                                        w.Flush();
                                        w.Close();
                                        return;
                                    }

                                    string logLine = null;

                                    while (_log.TryDequeue(out logLine))
                                    {
                                        w.WriteLine("{0} {1} : {2} ", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), logLine);
                                    }
                                    Thread.Sleep(500);
                                }
                            }
                        }, token);
                        int fileNo = 1;
                        RandomGenerator randNum = new RandomGenerator();

                        OracleConnectionStringBuilder oracsb = new OracleConnectionStringBuilder(ConfigurationManager.ConnectionStrings["ReconConnection_" + FinId].ConnectionString);
                        OracleDALAPI _DAL = new OracleDALAPI();
                        string createTblQry = _DAL.ReturnScalar("select dbms_metadata.get_ddl('TABLE', 'RECON_UPLOAD', '" + oracsb.UserID + "') from dual", CommandType.Text);

                        ////////
                        string UploadFilePth = string.Empty;

                        foreach (var sublst in lstFiles)
                        {
                            if (sublst.IsValid)
                            {
                                _log.Enqueue("File No. [" + fileNo + "]:=> File Name: " + sublst.FileName);
                                _log.Enqueue("File No. [" + fileNo + "]:=> File Detail: File ID: " + sublst.FileId + "; Entity ID: " + sublst.EntityId + "; Output file name: " + sublst.OutFileName + "; File Date: " + sublst.FileDate + "; Fin ID: " + sublst.FinId);
                                fileNo++;

                                string _Qry2 = "";
                                string _TableFields2 = "";
                                string _FieldNames2 = "";
                                string _ControlFileName = "Control_" + Path.GetFileNameWithoutExtension(sublst.FileName) + "_" + UserID.Substring(0, 3).ToLower() + DateTime.Now.ToString("ddMMyyHHmmss") + "" + randNum.Next(12, 97) + "" + randNum.Next(1002, 9997) + ".ctl";
                                string _BatchFileName = "Batch_" + Path.GetFileNameWithoutExtension(sublst.FileName) + "_" + UserID.Substring(0, 3).ToLower() + DateTime.Now.ToString("ddMMyyHHmmss") + "" + randNum.Next(12, 97) + "" + randNum.Next(1002, 9997) + ".bat";
                                //string _errLogFileName = "Error_" + Path.GetFileNameWithoutExtension(sublst.FileName) + "_" + HttpContext.Current.Session["UserId"].ToString().Substring(0, 3).ToLower() + DateTime.Now.ToString("ddMMyyHHmmss") + "" + randNum.Next(12, 97) + "" + randNum.Next(1002, 9997) + ".log";
                                // string _badFileName = "Bad_" + Path.GetFileNameWithoutExtension(sublst.FileName) + "_" + HttpContext.Current.Session["UserId"].ToString().Substring(0, 3).ToLower() + DateTime.Now.ToString("ddMMyyHHmmss") + "" + randNum.Next(12, 97) + "" + randNum.Next(1002, 9997) + ".log";
                                string _errLogFileName = "Error_" + Path.GetFileNameWithoutExtension(sublst.FileName) + Path.GetExtension(sublst.FileName);
                                string _badFileName = "Bad_" + Path.GetFileNameWithoutExtension(sublst.FileName) + Path.GetExtension(sublst.FileName);
                                string _uploadFileName = sublst.FileName;
                                UploadFilePth = HttpContext.Current.Server.MapPath(@"Files\Upload\Files\");
                                string _UploadFilePath = UploadFilePth + UserName + "\\";
                                string _CtrlFilePath = HttpContext.Current.Server.MapPath(@"Files\Upload\ControlFiles\");
                                string _BatchFilePath = HttpContext.Current.Server.MapPath(@"Files\Upload\ControlFiles\");
                                string _ErrLogFilePath = HttpContext.Current.Server.MapPath(@"Files\Upload\ErrorLogs\") + UserName + "\\";
                                DataTable _dt2 = new DataTable();
                                _Qry2 = "SELECT ENTITY_ID,FDATE,FILE_ID,SUM(EXTRACT_REC_COUNT) AS EXTRACT_REC_COUNT,(SELECT TXN_VIEWER_FLAG FROM RECON_ENTITY WHERE ENTITY_ID=A.ENTITY_ID) AS TXN_VIEWER_FLAG FROM RECON_EXTRACTINFO A WHERE UPLOAD_FNAME='" + sublst.FileName + "' GROUP BY A.ENTITY_ID,A.FDATE,A.FILE_ID";
                                if (General_DB == "1")
                                {
                                    OracleDALAPI DAL = new OracleDALAPI();
                                    DAL.ReturnDataTable(_Qry2, CommandType.Text, _dt2, null);
                                    _Qry2 = " SELECT listagg(TBL_FIELD,',') within group (order by A.FIELD_ID,A.MAP_ID DESC ) as elements FROM RECON_CONFIG_FILE_FIELD_MAP A INNER JOIN RECON_CONFIG_FILE_FIELD B ON  A.FILE_ID=B.FILE_ID AND A.FIELD_ID=B.UNIQUE_ID WHERE A.FIN_ID='" + sublst.FinId + "' AND ENTITY_ID='" + _dt2.Rows[0]["ENTITY_ID"].ToString() + "' AND A.FILE_ID='" + _dt2.Rows[0]["FILE_ID"].ToString() + "' AND A.RECORD_TYPE='D'";
                                    _TableFields2 = DAL.ReturnScalar(_Qry2, CommandType.Text);
                                }
                                else if (General_DB == "2")
                                {
                                    //SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                    //DAL.ReturnDataTable(_Qry2, CommandType.Text, _dt2);
                                    //_Qry2 = "DECLARE @Rows varchar(max)";
                                    //_Qry2 = _Qry2 + " SELECT @Rows=COALESCE(@Rows + ',', '') + TBL_FIELD FROM RECON_CONFIG_FILE_FIELD_MAP A INNER JOIN RECON_CONFIG_FILE_FIELD B ON  A.FILE_ID=B.FILE_ID AND A.FIELD_ID=B.UNIQUE_ID INNER JOIN RECON_FINANCIAL C ON A.FIN_ID=C.FIN_ID WHERE (A.FIN_ID='" + sublst.FinId + "' OR C.PFIN_ID='" + sublst.FinId + "') AND ENTITY_ID='" + _dt2.Rows[0]["ENTITY_ID"].ToString() + "' AND A.FILE_ID='" + _dt2.Rows[0]["FILE_ID"].ToString() + "' AND A.RECORD_TYPE='D' ORDER BY A.FIELD_ID,A.MAP_ID DESC";
                                    //_Qry2 = _Qry2 + " SELECT @Rows";
                                    //_TableFields2 = DAL.ReturnScalar(_Qry2, CommandType.Text);
                                }

                                _FieldNames2 = _TableFields2 + ",FILENAME";

                                string _tblName = "U_" + UserName.Substring(0, 3).ToUpper() + UserID.Substring(0, 3).ToUpper() + DateTime.Now.ToString("ddMMyyHHmmss") + "" + randNum.Next(102, 997) + "" + randNum.Next(10002, 99997);

                                string temp_createTblQry = createTblQry.Replace("RECON_UPLOAD", _tblName);
                                _DAL.ExecuteDML(temp_createTblQry, CommandType.Text, null);

                                string alterTblQry = "ALTER TABLE " + _tblName + " PARALLEL 4";
                                _DAL.ExecuteDML(alterTblQry, CommandType.Text, null);

                                alterTblQry = "ALTER TABLE " + _tblName + " NOLOGGING";
                                _DAL.ExecuteDML(alterTblQry, CommandType.Text, null);

                                //  Control creation

                                DataTable _dt_Ctrl = new DataTable();

                                _DAL.ReturnDataTable("SELECT column_name, data_type, data_length FROM USER_TAB_COLUMNS WHERE table_name = '" + _tblName + "' AND COLUMN_NAME IN(" + "'" + _FieldNames2.ToUpper().Replace(",", "','") + "'" + ")", CommandType.Text, _dt_Ctrl, null);

                                ControlFileCreation_API_New_2(_dt_Ctrl,
                                                                         _tblName,
                                                                         _FieldNames2,
                                                                         _CtrlFilePath + _ControlFileName,
                                                                         _ErrLogFilePath + _badFileName,
                                                                         fileNo - 1,
                                                                         General_DB,
                                                                         _log,
                                                                         delegate(ConcurrentQueue<string> _wLog, string logInput)
                                                                         {
                                                                             _wLog.Enqueue(logInput);
                                                                         }, HttpContext.Current);

                                //  batch creation

                                string loaderCmd = "sqlldr " + oracsb.UserID + "/" + oracsb.Password + "@" + '"' + oracsb.DataSource.Replace("=", "\\=".Trim()).ToString().Replace(" ", "") + '"' + " control=\"" + _CtrlFilePath + _ControlFileName + "\" data=\"" + _UploadFilePath + _uploadFileName + "\" log=\"" + _ErrLogFilePath + _errLogFileName + "\" direct=true parallel=true";
                                StreamWriter sw = File.CreateText(_BatchFilePath + _BatchFileName);
                                sw.WriteLine(loaderCmd);
                                sw.Close();

                                list.Add(new Recon_TaskOperations.BL_Task_Extract_Upload.TaskQueueStackForSQLLoader()
                                {
                                    objUpload = new BL_Task_Upload(),
                                    FileNo = fileNo - 1,
                                    FileName = sublst.FileName,
                                    listFile = sublst,
                                    _log = _log,
                                    additonalFields = new Recon_TaskOperations.BL_Task_Extract_Upload.AdditionalFields()
                                    {
                                        ConnStr = ConfigurationManager.ConnectionStrings["ReconConnection_" + FinId].ConnectionString,
                                        msSQLConfig = new Recon_TaskOperations.BL_Task_Extract_Upload.MSSQLPath()
                                        {

                                            batchPath = "",
                                            dataPath = "",
                                            ctrlPath = DBServerIP + DBServerControlFilePath,
                                            errLogPath = DBServerIP + DBServerErrorFilePath,
                                            uploadFilePath = DBServerIP + DBServerUploadFilePath,
                                            tblName = UploadTblName,
                                            procName = ""
                                        },
                                        oracleSQLConfig = new Recon_TaskOperations.BL_Task_Extract_Upload.OracleSQLPath()
                                        {
                                            batchPath = _BatchFilePath,
                                            dataPath = UploadFilePth + UserName + "\\",
                                            ctrlPath = _CtrlFilePath,
                                            errLogPath = _ErrLogFilePath,
                                            uploadFilePath = UploadFilePth + UserName + "\\",
                                            tblName = _tblName,
                                            procName = "PROC_UPLOAD_BATCH_NEW",
                                            batchFileName = _BatchFileName,
                                            ctrlFileName = _ControlFileName,
                                            uploadFileName = sublst.FileName,
                                            dataFileName = sublst.FileName,
                                            errorLogFileName = _errLogFileName
                                        },
                                        UploadSep = UploadSeperator,
                                        dt_extractInfo = _dt2,
                                        FieldNames = _FieldNames2

                                    },
                                    hc_current = HttpContext.Current,
                                    taskQueueAction = delegate(int fNo, List_Files_Details lFile, BL_Task_Upload objUpload, ConcurrentQueue<string> _cq_log, HttpContext hccurrent, Recon_TaskOperations.BL_Task_Extract_Upload.AdditionalFields _additionalFields)
                                    {
                                        UploadProcess _uploadProc = new UploadProcess(General_DB, FinId, UserName, UserID);
                                        UploadProcessData _upldProcData = new UploadProcessData()
                                        {
                                            id = 0,
                                            user_id = 0,
                                            user_name = "",
                                            tbl_name = _additionalFields.oracleSQLConfig.tblName,
                                            upload_file_name = _additionalFields.oracleSQLConfig.uploadFileName,
                                            batch_file_name = _additionalFields.oracleSQLConfig.batchFileName,
                                            data_file_name = _additionalFields.oracleSQLConfig.dataFileName,
                                            ctrl_file_name = _additionalFields.oracleSQLConfig.ctrlFileName,
                                            errorlog_file_name = _additionalFields.oracleSQLConfig.errorLogFileName,
                                            dateTime = DateTime.Now,
                                            is_batch = false
                                        };
                                        _uploadProc.AddUploadProcBatch(_upldProcData);
                                        var temp = "";
                                        var _Qry = "";
                                        var _TableFields = "";
                                        if (General_DB == "1")
                                        {

                                            objUpload.ServerType = "ORACLE";
                                            objUpload.UploadFilePath = _additionalFields.oracleSQLConfig.uploadFilePath;
                                            objUpload.BatchFilePath = _additionalFields.oracleSQLConfig.batchPath;
                                            objUpload.ControlFilePath = _additionalFields.oracleSQLConfig.ctrlPath;
                                            objUpload.ErrorLogFilePath = _additionalFields.oracleSQLConfig.errLogPath;
                                            objUpload.TableName = _additionalFields.oracleSQLConfig.tblName;
                                            objUpload.UploadFileName = _additionalFields.oracleSQLConfig.uploadFileName;
                                            objUpload.ErrorLogFileName = _additionalFields.oracleSQLConfig.errorLogFileName;
                                            objUpload.ControlFileName = _additionalFields.oracleSQLConfig.ctrlFileName;
                                            objUpload.BatchFileName = _additionalFields.oracleSQLConfig.batchFileName;
                                        }
                                        else if (General_DB == "2")
                                        {

                                            objUpload.ServerType = "SQL";
                                            objUpload.ControlFilePath = _additionalFields.msSQLConfig.ctrlPath;
                                            objUpload.ErrorLogFilePath = _additionalFields.msSQLConfig.errLogPath;
                                            objUpload.UploadFilePath = _additionalFields.msSQLConfig.uploadFilePath;
                                            objUpload.TableName = _additionalFields.msSQLConfig.tblName;
                                        }
                                        objUpload.ConnectionString = _additionalFields.ConnStr;
                                        objUpload.UploadSeperator = char.Parse(_additionalFields.UploadSep);
                                        //objUpload.FieldNames = TableFields + ",FILENAME" + (dt.Rows[0]["TXN_VIEWER_FLAG"].ToString() == "Y" ? ",RESERVE_15" : "");
                                        objUpload.FieldNames = _additionalFields.FieldNames;
                                        objUpload.StartUploadEngine_New(fNo, General_DB, _cq_log, hccurrent.Session, delegate(string fileInput_success, string filePath_success, int noOfLineRead_success, int totalLines_success, Recon_TaskOperations.BL_Task_Extract_Upload.ListIntForSQLLoader lint_success, bool isFinalPush)
                                        {
                                            if (isFinalPush)
                                            {
                                                if (lint_success.lst.Count > 0)
                                                {
                                                    File.AppendAllLines(filePath_success, lint_success.lst.ToArray());
                                                    lint_success.lst.Clear();
                                                    lint_success.lop = 0;
                                                }
                                            }
                                            else
                                            {
                                                lint_success.lst.Add(fileInput_success);
                                                lint_success.lop += 1;
                                                if (lint_success.lop == 1000 || noOfLineRead_success == totalLines_success)
                                                {
                                                    File.AppendAllLines(filePath_success, lint_success.lst.ToArray());
                                                    lint_success.lst.Clear();
                                                    lint_success.lop = 0;
                                                }
                                            }
                                        },
                                    delegate(string fileInput_failure, string filePath_failure, int noOfLineRead_failure, int totalLines_failure, Recon_TaskOperations.BL_Task_Extract_Upload.ListIntForSQLLoader lint_failure, bool isFinalPush)
                                    {
                                        if (isFinalPush)
                                        {
                                            if (lint_failure.lst.Count > 0)
                                            {
                                                File.AppendAllLines(filePath_failure, lint_failure.lst.ToArray());
                                                lint_failure.lst.Clear();
                                                lint_failure.lop = 0;
                                            }
                                        }
                                        else
                                        {
                                            lint_failure.lst.Add(fileInput_failure);
                                            lint_failure.lop += 1;
                                            if (lint_failure.lop == 1000 || noOfLineRead_failure == totalLines_failure)
                                            {
                                                File.AppendAllLines(filePath_failure, lint_failure.lst.ToArray());
                                                lint_failure.lst.Clear();
                                                lint_failure.lop = 0;
                                            }
                                        }
                                    },
                                    delegate(ConcurrentQueue<string> _wLog, string logInput)
                                    {
                                        _wLog.Enqueue(logInput);
                                    }
                                    , hccurrent);
                                        if (objUpload.ErrorMsg != string.Empty)
                                        {
                                            _Qry = "TRUNCATE TABLE " + objUpload.TableName;
                                            if (General_DB == "1")
                                            {
                                                OracleDALAPI DAL = new OracleDALAPI();
                                                DAL.ExecuteDML(_Qry, CommandType.Text, null);
                                            }
                                            else if (General_DB == "2")
                                            {
                                                //SqlDAL DAL = new SqlDAL(hccurrent.Session);
                                                //DAL.ExecuteDML(_Qry, CommandType.Text);
                                            }

                                            _Qry = "DROP TABLE " + objUpload.TableName + " PURGE";
                                            if (General_DB == "1")
                                            {
                                                OracleDALAPI DAL = new OracleDALAPI();
                                                DAL.ExecuteDML(_Qry, CommandType.Text, null);
                                            }
                                            else if (General_DB == "2")
                                            {
                                                //SqlDAL DAL = new SqlDAL(hccurrent.Session);
                                                //DAL.ExecuteDML(_Qry, CommandType.Text);
                                            }
                                            lFile.ErrorMsg = objUpload.ErrorMsg;
                                            lFile.IsValid = false;
                                        }
                                        else
                                        {
                                            try
                                            {
                                                if (General_DB == "1")
                                                {
                                                    OracleDALAPI DAL = new OracleDALAPI();
                                                    Qry = "UPDATE RECON_UPLOADINFO SET TOTAL_REC_COUNT='" + _additionalFields.dt_extractInfo.Rows[0]["EXTRACT_REC_COUNT"].ToString() + "',UPLOAD_REC_COUNT='" + objUpload.UploadedRecordCount + "',REJECT_REC_COUNT='" + (Convert.ToInt64(_additionalFields.dt_extractInfo.Rows[0]["EXTRACT_REC_COUNT"].ToString()) - objUpload.UploadedRecordCount) + "',STATUS='Uploaded',IS_BATCH='N',FDATE='" + Convert.ToDateTime(_additionalFields.dt_extractInfo.Rows[0]["FDATE"]).ToString("dd-MMM-yyyy") + "',ENTITY_ID='" + _additionalFields.dt_extractInfo.Rows[0]["ENTITY_ID"].ToString() + "' WHERE FNAME='" + lFile.FileName + "' AND FIN_ID='" + lFile.FinId + "'";
                                                    DAL.ExecuteDML(Qry, CommandType.Text, null);
                                                }
                                                else if (General_DB == "2")
                                                {
                                                    //SqlDAL DAL = new SqlDAL(hccurrent.Session);
                                                    //Qry = "UPDATE RECON_UPLOADINFO SET TOTAL_REC_COUNT='" + _additionalFields.dt_extractInfo.Rows[0]["EXTRACT_REC_COUNT"].ToString() + "',UPLOAD_REC_COUNT='" + objUpload.UploadedRecordCount + "',REJECT_REC_COUNT='" + (Convert.ToInt64(_additionalFields.dt_extractInfo.Rows[0]["EXTRACT_REC_COUNT"].ToString()) - objUpload.UploadedRecordCount) + "',STATUS='Uploaded',IS_BATCH='N',,FDATE='" + Convert.ToDateTime(_additionalFields.dt_extractInfo.Rows[0]["FDATE"]).ToString("dd-MMM-yyyy") + "',ENTITY_ID='" + _additionalFields.dt_extractInfo.Rows[0]["ENTITY_ID"].ToString() + "' WHERE FNAME='" + lFile.FileName + "' AND FIN_ID='" + lFile.FinId + "'";
                                                    //DAL.ExecuteDML(Qry, CommandType.Text);
                                                }
                                                createDirectory_New(new string[] { UserName }, @"Files\Upload\ProcessedFiles\", hccurrent);
                                                createDirectory_New(new string[] { Convert.ToDateTime(_additionalFields.dt_extractInfo.Rows[0]["FDATE"]).ToString("dd-MMM-yyyy") }, @"Files\Upload\ProcessedFiles\" + UserName + "\\", hccurrent);
                                                CutPasteFile(lFile.FileName, UploadFilePth + UserName + "\\", UploadProcessedFilePath + UserName + "\\" + Convert.ToDateTime(_additionalFields.dt_extractInfo.Rows[0]["FDATE"]).ToString("dd-MMM-yyyy") + @"\");



                                            }
                                            catch (Exception Ex)
                                            {
                                                _Qry = "TRUNCATE TABLE " + objUpload.TableName;
                                                if (General_DB == "1")
                                                {
                                                    OracleDALAPI DAL = new OracleDALAPI();
                                                    DAL.ExecuteDML(_Qry, CommandType.Text, null);
                                                }
                                                else if (General_DB == "2")
                                                {
                                                    //SqlDAL DAL = new SqlDAL(hccurrent.Session);
                                                    //DAL.ExecuteDML(_Qry, CommandType.Text);
                                                }

                                                _Qry = "DROP TABLE " + objUpload.TableName + " PURGE";
                                                if (General_DB == "1")
                                                {
                                                    OracleDALAPI DAL = new OracleDALAPI();
                                                    DAL.ExecuteDML(_Qry, CommandType.Text, null);
                                                }
                                                else if (General_DB == "2")
                                                {
                                                    //SqlDAL DAL = new SqlDAL(hccurrent.Session);
                                                    //DAL.ExecuteDML(_Qry, CommandType.Text);
                                                }
                                                sublst.ErrorMsg = "||||" + Ex.Message;
                                                sublst.IsValid = false;
                                            }
                                        }
                                        try
                                        {
                                            if (General_DB == "1")
                                            {
                                                OracleParameter[] param;
                                                OracleDALAPI DAL = new OracleDALAPI();
                                                param = new OracleParameter[3];
                                                param[0] = new OracleParameter("p_uploadidentifier", objUpload.UploadFileName);
                                                param[1] = new OracleParameter("p_uploadtblname", objUpload.TableName);
                                                param[2] = new OracleParameter("p_userid", Convert.ToInt32(UserID.ToUpper()));
                                                _cq_log.Enqueue("File No [" + fNo + "]: p_uploadidentifier : " + objUpload.UploadFileName);
                                                _cq_log.Enqueue("File No [" + fNo + "]: p_uploadtblname : " + objUpload.TableName);
                                                _cq_log.Enqueue("File No [" + fNo + "]: p_userid : " + UserID.ToUpper());
                                                _cq_log.Enqueue("File No [" + fNo + "]: PROC_UPLOAD_BATCH_NEW:-Starts to Execute...!");
                                                DAL.ExecuteDML("PROC_UPLOAD_BATCH_NEW", CommandType.StoredProcedure, null, param);
                                                string OutMsg = string.Empty;
                                                OutMsg = "PROC_UPLOAD_BATCH_NEW:-Starts to Executed Successfully...!";
                                                _cq_log.Enqueue("File No [" + fNo + "]: PROC_UPLOAD_BATCH_NEW:-Starts to Executed Successfully...!");
                                                return OutMsg;
                                            }
                                            else if (General_DB == "2")
                                            {
                                                //SqlDAL DAL = new SqlDAL(hccurrent.Session);
                                                //_cq_log.Enqueue("File No [" + fNo + "]: Proc_Upload_Batch:-Starts to Execute...!");
                                                //DAL.ExecuteDML("Proc_Upload_Batch", CommandType.StoredProcedure);
                                                //_cq_log.Enqueue("File No [" + fNo + "]: Proc_Upload_Batch:-Starts to Executed Successfully...!");
                                            }
                                        }
                                        catch (Exception EX)
                                        {
                                            _cq_log.Enqueue("File No [" + fNo + "]: Exception in Upload Page Proc_Upload_Batch Procedure:-" + EX.Message + "...!");
                                            return "";
                                        }

                                        return temp;
                                    }
                                });
                            }

                            dt.Dispose();
                            dt.Reset();
                        }
                        ///////

                        Dictionary<int, List<Recon_TaskOperations.BL_Task_Extract_Upload.TaskQueueStackForSQLLoader>> tQueue = GetTaskQueueSQLLoader(list, u_threadCount);

                        int ij = 0;
                        List<Task> taskResList = new List<Task>();
                        foreach (KeyValuePair<int, List<Recon_TaskOperations.BL_Task_Extract_Upload.TaskQueueStackForSQLLoader>> tQ in tQueue)
                        {
                            foreach (Recon_TaskOperations.BL_Task_Extract_Upload.TaskQueueStackForSQLLoader tQStack in tQ.Value)
                            {
                                Recon_TaskOperations.BL_Task_Extract_Upload.TaskQueueStackForSQLLoader tempStack = tQStack;
                                Task tk = new Task(() => tempStack.taskQueueAction(tempStack.FileNo, tempStack.listFile, tempStack.objUpload, tempStack._log, tempStack.hc_current, tempStack.additonalFields));
                                taskResList.Add(tk);
                                ij++;
                            }
                        }

                        ij = 0;

                        foreach (KeyValuePair<int, List<Recon_TaskOperations.BL_Task_Extract_Upload.TaskQueueStackForSQLLoader>> tQ in tQueue)
                        {
                            List<Task> taskList = new List<Task>();
                            foreach (Recon_TaskOperations.BL_Task_Extract_Upload.TaskQueueStackForSQLLoader tQStack in tQ.Value)
                            {
                                Task tempTk = taskResList[ij];
                                taskList.Add(tempTk);
                                ij++;
                            }
                            taskList.ForEach(x => x.Start());
                            Task.WaitAll(taskList.ToArray());
                            taskList = new List<Task>();
                        }

                        source.Cancel();
                        /////////////GetExtractUploadDetails("Upload", gv);
                        for (int jl = 0; jl < lstFiles.Count; jl++)
                        {
                            string Qry1 = "";
                            List_Files_Details li = lstFiles.ElementAt(jl);


                            Qry1 = "SELECT COUNT(1) FROM RECON_UPLOADINFO WHERE IS_BATCH='N' AND FNAME='" + li.FileName + "'";


                            if (Qry1 != "" && ChkCountAPI(Qry1, General_DB) > 0)
                            {
                                li.ErrorMsg = "Not Uploaded Properly";
                                li.IsValid = false;
                            }
                        }


                        //foreach (var SubItem in lstFiles)
                        //{
                        //    foreach (GridViewRow gr in gv.Rows)
                        //    {
                        //        LinkButton lbtn = ((LinkButton)gr.FindControl("lbtnFileName"));
                        //        if (lbtn.Text.Trim() == SubItem.FileName)
                        //        {
                        //            HtmlTableCell tc = (HtmlTableCell)gr.FindControl("tdStatus");
                        //            if ((tc.InnerText.Trim().Replace("\r\n", "").Contains("Rejected")))
                        //            {

                        //                tc.InnerHtml = tc.InnerText.Trim().Replace("\r\n", "");
                        //            }
                        //            else if ((tc.InnerText.Trim().Replace("\r\n", "") != "Rejected" && tc.InnerText.Trim().Replace("\r\n", "") != "Uploaded") || SubItem.ErrorMsg != "")
                        //            {
                        //                if (SubItem.IsValid)
                        //                    tc.InnerHtml = "<span style='color:green;font-weight: bold;'>" + SubItem.ErrorMsg + "</span>";
                        //                else
                        //                    tc.InnerHtml = "<span style='color:red;font-weight: bold;'>" + SubItem.ErrorMsg + "</span>";
                        //            }
                        //        }

                        //    }
                        //}
                    }


                }
                else
                {
                    return "No Files Available";
                }
                while (IsFileLocked(new FileInfo(pathOfLog)))
                {
                    Thread.Sleep(500);
                }
            }
            catch (Exception ex)
            {
                RetMsg = "Exception Happened in Extraction" + ex.Message;

                //return_files.Add(new Api_return()
                //{
                //    Filenames = null,
                //    returnmsg = RetMsg
                //});

            }


            try
            {


                string filepath = HttpContext.Current.Server.MapPath(@"Files\Upload\ProcessedFiles\" + UserName + "\\");
                string[] files = System.IO.Directory.GetFiles(filepath);
                foreach (string directory in Directory.GetDirectories(filepath))
                {
                    if (Directory.Exists(directory))
                    {
                        DirectoryInfo di = new DirectoryInfo(directory);
                        if (di.LastWriteTime < DateTime.Now.AddDays(-30))
                            Directory.Delete(directory, true);

                    }
                }

                RetMsg = "SuccessFully Completed";
            }
            catch (Exception Ex)
            {
                RetMsg = "Exception Happened in Extraction" + Ex.Message;
            }

            return RetMsg;
        }

        public bool IsFileLocked(FileInfo file)
        {
            try
            {
                using (FileStream stream = file.Open(FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    stream.Close();
                }
            }
            catch (IOException)
            {
                return true;
            }
            return false;
        }


        public Dictionary<int, List<Recon_TaskOperations.BL_Task_Extract_Upload.TaskQueueStackForSQLLoader>> GetTaskQueueSQLLoader(List<Recon_TaskOperations.BL_Task_Extract_Upload.TaskQueueStackForSQLLoader> stackTaskQueue, int noOfTasks)
        {
            Dictionary<int, List<Recon_TaskOperations.BL_Task_Extract_Upload.TaskQueueStackForSQLLoader>> taskQueue = new Dictionary<int, List<Recon_TaskOperations.BL_Task_Extract_Upload.TaskQueueStackForSQLLoader>>();
            int totalFileLength = stackTaskQueue.Count;
            int noOfCycle_1 = totalFileLength / noOfTasks;
            int noOfCycle_2 = totalFileLength - noOfCycle_1 * noOfTasks;
            List<Recon_TaskOperations.BL_Task_Extract_Upload.TaskQueueStackForSQLLoader> tList = new List<Recon_TaskOperations.BL_Task_Extract_Upload.TaskQueueStackForSQLLoader>();
            int z = 0;
            for (int b = 0; b < totalFileLength; b++)
            {
                tList.Add(stackTaskQueue[b]);
                if ((b + 1) % noOfTasks == 0 || (b + 1) == totalFileLength)
                {
                    taskQueue.Add((z + 1), tList);
                    tList = new List<Recon_TaskOperations.BL_Task_Extract_Upload.TaskQueueStackForSQLLoader>();
                    z += 1;
                }
            }
            return taskQueue;
        }
    }



    public class UploadProcess
    {
        HttpContext _httpCtx_current;
        public UploadProcessData _uploadProcessData;
        Object DAL;
        string Query = "";
        string finId = "";
        int userId = 0;
        string userName = "";
        bool isOracle = true;
        string UserId = string.Empty;
        public UploadProcess(String General_DB, string FinId, string UserName, string UserID)
        {
            //_httpCtx_current = httpCtx_current;
            if (General_DB == "1")
            {
                DAL = new OracleDALAPI();
                isOracle = true;
            }
            else if (General_DB == "2")
            {
                //DAL = new SqlDAL(_httpCtx_current.Session);
                //isOracle = false;
            }
            //finId = _httpCtx_current.Session["FinId"].ToString();
            //userName = _httpCtx_current.Session["UserName"].ToString().ToUpper();
            //userId = Convert.ToInt32(_httpCtx_current.Session["UserId"].ToString());
            finId = FinId;
            userName = UserName;
            UserId = UserID;
        }

        public void AddUploadProcBatch(UploadProcessData uploadProcessData)
        {
            //  " + string.Format("{0}_{1:N}", "u", Guid.NewGuid()) + "
            _uploadProcessData = uploadProcessData;
            Query = "INSERT INTO RECON_BATCH_UPLD_PROC (\"ID\",USER_ID, USER_NAME, TBL_NAME, UPLOAD_FILE_NAME, BATCH_FILE_NAME, DATA_FILE_NAME, CTRL_FILE_NAME, ERRORLOG_FILE_NAME, ENTRY_DTIME, IS_BATCH, FIN_ID) VALUES ((SELECT CASE WHEN COUNT(1)=0 THEN 1 ELSE MAX(\"ID\")+1 END AS NEW_ID FROM RECON_BATCH_UPLD_PROC),'" + userId + "','" + userName + "','" + _uploadProcessData.tbl_name + "','" + _uploadProcessData.upload_file_name + "','" + _uploadProcessData.batch_file_name + "','" + _uploadProcessData.data_file_name + "','" + _uploadProcessData.ctrl_file_name + "','" + _uploadProcessData.errorlog_file_name + "',TO_DATE('" + _uploadProcessData.dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "','YYYY-MM-DD HH24:MI:SS'),'N','" + finId + "')";

            if (isOracle)
            {
                ((OracleDALAPI)DAL).ExecuteDML(Query, CommandType.Text, null);
            }
            else
            {
                //((SqlDAL)DAL).ExecuteDML(Query, CommandType.Text);
            }
        }

        public void GetUploadBatch()
        {

        }

        public void GetAllUploadBatch()
        {

        }

        public void DeleteUploadBatch()
        {

        }
    }

    public class UploadProcessData
    {
        public int id { get; set; }
        public int user_id { get; set; }
        public string user_name { get; set; }
        public string tbl_name { get; set; }
        public string upload_file_name { get; set; }
        public string batch_file_name { get; set; }
        public string data_file_name { get; set; }
        public string ctrl_file_name { get; set; }
        public string errorlog_file_name { get; set; }
        public DateTime dateTime { get; set; }
        public bool is_batch { get; set; }
    }


    public class OracleDALAPI
    {
        private int connectiontimeout;
        string poolingstr = string.Empty;
        string minpoolsize = string.Empty;
        string maxpoolsize = string.Empty;
        OracleConnection con = new OracleConnection();
        OracleCommand com;
        OracleDataAdapter ada;
        OracleTransaction transaction;

        public OracleDALAPI()
        {
            //OracleDALAPI oracleDAL = new OracleDALAPI();
        }

        private OracleConnection GetConnection()
        {
            string finId = "F2";
            OracleConnection con = new OracleConnection();
            string connectionstring = ConfigurationManager.ConnectionStrings["ReconConnection_" + finId].ConnectionString;
            if (WebConfigurationManager.AppSettings.Get("mode") == "Disconnected")
            {
                string minpoolsize = WebConfigurationManager.AppSettings.Get("Minconnections");
                string maxpoolsize = WebConfigurationManager.AppSettings.Get("Maxconnections");
                string poolingstr = "Pooling=true;Min Pool Size=" + minpoolsize + ";Max Pool Size=" + maxpoolsize;
                con.ConnectionString = poolingstr;
                if (con.State == ConnectionState.Closed)
                    con.Open();
            }
            else // "Connected" or null
            {
                con.ConnectionString = connectionstring;
                if (con.State == ConnectionState.Closed)
                    con.Open();
            }
            return con;
        }

        private OracleConnection FrgtGetConnection()
        {
            string FinID = "F2";
            OracleConnection con = new OracleConnection();
            string connectionstring = ConfigurationManager.ConnectionStrings["ReconConnection_" + FinID].ConnectionString;

            // Check the mode to determine connection handling
            if (WebConfigurationManager.AppSettings.Get("mode") == "Disconnected")
            {
                string minpoolsize = WebConfigurationManager.AppSettings.Get("Minconnections");
                string maxpoolsize = WebConfigurationManager.AppSettings.Get("Maxconnections");
                string poolingstr = "Pooling=true;Min Pool Size=" + minpoolsize + ";Max Pool Size=" + maxpoolsize;
                con.ConnectionString = poolingstr;
                if (con.State == ConnectionState.Closed)
                    con.Open();
            }
            else // "Connected" or null
            {
                con.ConnectionString = connectionstring;
                if (con.State == ConnectionState.Closed)
                    con.Open();
            }

            return con;
        }

        public OracleTransaction BeginTransaction()
        {

            OracleConnection con = FrgtGetConnection();
            OracleTransaction transaction = con.BeginTransaction();
            return transaction;
        }

        public void CommitTransaction(OracleTransaction transaction)
        {
            if (transaction != null)
            {
                transaction.Commit();
                transaction.Dispose();
            }
        }


        public void RollbackTransaction(OracleTransaction transaction)
        {
            if (transaction != null)
            {
                transaction.Rollback();
                transaction.Dispose();
            }
        }

        public int ExecuteDML(string commandText, CommandType commandType, OracleTransaction transaction, params OracleParameter[] parameters)
        {
            using (OracleConnection connection = FrgtGetConnection())
            {
                using (OracleCommand command = connection.CreateCommand())
                {
                    command.CommandText = commandText;
                    command.CommandType = commandType;
                    command.CommandTimeout = connectiontimeout;
                    if (transaction != null)
                    {
                        command.Transaction = transaction;
                    }

                    if (parameters != null)
                    {
                        foreach (OracleParameter parameter in parameters)
                        {
                            command.Parameters.Add(parameter);
                        }
                    }

                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected;
                }
            }
        }

        public void ReturnDataSet(string commandText, CommandType commandType, DataSet ds, OracleTransaction transaction, params OracleParameter[] parameters)
        {
            using (OracleConnection connection = FrgtGetConnection())
            {
                using (OracleCommand command = connection.CreateCommand())
                {
                    command.CommandText = commandText;
                    command.CommandType = commandType;
                    command.CommandTimeout = connectiontimeout;
                    if (transaction != null)
                    {
                        command.Transaction = transaction;
                    }

                    if (parameters != null)
                    {
                        foreach (OracleParameter parameter in parameters)
                        {
                            command.Parameters.Add(parameter);
                        }
                    }

                    using (OracleDataAdapter adapter = new OracleDataAdapter(command))
                    {
                        adapter.Fill(ds);
                    }
                }
            }
        }

        public void ReturnDataTable(string commandText, CommandType commandType, DataTable dt, OracleTransaction transaction, params OracleParameter[] parameters)
        {
            using (OracleConnection connection = FrgtGetConnection())
            {
                using (OracleCommand command = connection.CreateCommand())
                {
                    command.CommandText = commandText;
                    command.CommandType = commandType;
                    command.CommandTimeout = connectiontimeout;
                    if (transaction != null)
                    {
                        command.Transaction = transaction;
                    }

                    if (parameters != null)
                    {
                        foreach (OracleParameter parameter in parameters)
                        {
                            command.Parameters.Add(parameter);
                        }
                    }

                    using (OracleDataAdapter adapter = new OracleDataAdapter(command))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
        }

        public string ReturnScalar(string CommandText, CommandType CommandType, params OracleParameter[] parameters_values)
        {

            OracleCommand com = new OracleCommand();


            if (transaction != null)
            {
                com.Transaction = transaction;
            }

            com.Connection = GetConnection();


            com.CommandText = CommandText;
            com.CommandType = CommandType;
            com.CommandTimeout = connectiontimeout;


            foreach (OracleParameter param in parameters_values)
            {
                com.Parameters.Add(param);
            }


            object obj = com.ExecuteScalar();


            com.Dispose();


            if (obj == null)
                return "";
            else
                return obj.ToString();
        }


        //public void ReturnDataSet(string CommandText, CommandType Commandtype, DataSet ds, OracleTransaction transaction, params OracleParameter[] parameters_values)
        //{
        //    using (OracleCommand com = new OracleCommand())
        //    {
        //        com.Connection = transaction.Connection;
        //        com.CommandText = CommandText;
        //        com.CommandType = Commandtype;
        //        com.CommandTimeout = connectiontimeout;

        //        foreach (OracleParameter param in parameters_values)
        //        {
        //            com.Parameters.Add(param);
        //        }

        //        using (OracleDataAdapter ada = new OracleDataAdapter(com))
        //        {
        //            ada.Fill(ds);
        //        }
        //    }
        //}



    }


    public class ReconProcess
    {
        public DataTable CHKRECPROCESS(string Txntype)
        {
            string Query = string.Empty;
            string General_DB = "1";
            DataTable dt = new DataTable();
            if (General_DB == "1")
            {
                if (Txntype != "BRS" && Txntype != "MF-DISBURSEMENT")
                {
                    Query = "select * from  RECON_CHK_AUTORECON WHERE PROC_NAME='PROC_RECONCILE_ENGINE' AND TYPE='" + Txntype + "'";
                }

                else if (Txntype == "NOSTRO")
                {
                    Query = "select * from  RECON_CHK_NOSTROAUTORECON WHERE PROC_NAME='PROC_RECONCILE_NOSTRO_ENGINE'";
                }
                else if (Txntype == "BRS")
                {
                    Query = "select * from  RECON_CHK_BRSAUTORECON WHERE PROC_NAME='PROC_RPT_BR_Reconciliation'";
                }
                else if (Txntype == "MF-DISBURSEMENT")
                {
                    Query = "select * from  RECON_CHK_MFAUTORECON WHERE PROC_NAME='PROC_MF_Reconciliation'";
                }
                OracleDALAPI DAL = new OracleDALAPI();
                DAL.ReturnDataTable(Query, CommandType.Text, dt, null);
            }
            else if (General_DB == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                //Query = "SELECT UPLOAD_FNAME,REPLACE(CONVERT(VARCHAR(50), FDATE, 6),' ','-') FROM RECON_EXTRACTINFO WHERE FNAME='" + FileName + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            return dt;
        }

        public string BRReconciliation(string General_DB, string FinId, string txntype)
        {
            string str = "";
            if (General_DB == "1")
            {
                OracleDALAPI DAL = new OracleDALAPI();
                OracleParameter[] Param = new OracleParameter[2];
                Param[0] = new OracleParameter("P_FIN_ID", FinId);
                Param[1] = new OracleParameter("P_RECON_TYPE", txntype);
                DAL.ExecuteDML("PROC_RPT_BR_Reconciliation", CommandType.StoredProcedure, null, Param);

                str = "PROC_RPT_BR_Reconciliation Running Successfully! " + txntype + "";
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                //SqlParameter[] Param = new SqlParameter[1];
                //Param[0] = new SqlParameter("@FIN_ID", FinId);
                //DAL.ExecuteDML("PROC_RPT_BR_Reconciliation", CommandType.StoredProcedure, Param);
            }
            return str;
        }

        public string BRdisbReconciliation(string General_DB, string FinId, string txntype)
        {
            string str = "";
            if (General_DB == "1")
            {
                OracleDALAPI DAL = new OracleDALAPI();
                OracleParameter[] Param = new OracleParameter[2];
                Param[0] = new OracleParameter("P_FIN_ID", FinId);
                Param[1] = new OracleParameter("P_RECON_TYPE", txntype);
                DAL.ExecuteDML("PROC_BR_Reconciliation_test", CommandType.StoredProcedure, null, Param);
                str = "PROC_BR_Reconciliation_test Running Successfully! " + txntype + "";
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                //SqlParameter[] Param = new SqlParameter[1];
                //Param[0] = new SqlParameter("@FIN_ID", FinId);
                //DAL.ExecuteDML("PROC_BR_Reconciliation_test", CommandType.StoredProcedure, Param);
            }
            return str;
        }

        public string MFdisbReconciliation(string General_DB, string FinId, string txntype)
        {
            string str = "";
            if (General_DB == "1")
            {
                OracleDALAPI DAL = new OracleDALAPI();
                OracleParameter[] Param = new OracleParameter[2];
                Param[0] = new OracleParameter("P_FIN_ID", FinId);
                Param[1] = new OracleParameter("P_RECON_TYPE", txntype);
                DAL.ExecuteDML("PROC_MF_Reconciliation", CommandType.StoredProcedure, null, Param);
                str = "MFdisbReconciliation Running Successfully! " + txntype + "";
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                //SqlParameter[] Param = new SqlParameter[1];
                //Param[0] = new SqlParameter("@FIN_ID", FinId);
                //DAL.ExecuteDML("PROC_MF_Reconciliation", CommandType.StoredProcedure, Param);
            }
            return str;
        }

        public string ReconcileClick(string General_DB, string FinId, string txntype)
        {
            string str = "";
            if (General_DB == "1")
            {
                OracleDALAPI DAL = new OracleDALAPI();
                OracleParameter[] Param = new OracleParameter[2];
                Param[0] = new OracleParameter("P_FIN_ID", FinId);
                Param[1] = new OracleParameter("P_RECON_TYPE", txntype);
                DAL.ExecuteDML("Proc_reconcile_engine", CommandType.StoredProcedure, null, Param);
                str = "Proc_reconcile_engine Running Successfully! " + txntype + "";
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                //SqlParameter[] Param = new SqlParameter[1];
                //Param[0] = new SqlParameter("@FIN_ID", FinId);
                //DAL.ExecuteDML("Proc_reconcile_engine", CommandType.StoredProcedure, Param);
            }
            return str;
        }

        public void TxtWrite(string messageText)
        {
            string logDate = DateTime.Now.ToString("dd-MMM-yy");
            RandomGenerator rg = new RandomGenerator();
            string fileName = logDate + "~SRAPIBOT_Recon" + "_" + rg.Next(10000, 99999) + "_" + DateTime.Now.ToString("ddMMyyHHmmss") + ".txt";
            string logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log");
            string logPath = Path.Combine(logDirectory, fileName);

            // Ensure the log directory exists
            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }

            const int maxRetries = 5;
            int retryCount = 0;
            bool writeSuccessful = false;

            while (!writeSuccessful && retryCount < maxRetries)
            {
                try
                {
                    // Write to the log file
                    using (StreamWriter w = File.AppendText(logPath))
                    {
                        w.WriteLine("{0} {1} : {2} ", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), messageText);
                    }
                    writeSuccessful = true; // Set writeSuccessful to true if the write succeeds
                }
                catch (IOException)
                {
                    // Failed to write to the file, wait for a short duration and retry
                    System.Threading.Thread.Sleep(1000); // Wait for 1 second before retrying
                    retryCount++;
                }
            }

            if (!writeSuccessful)
            {
                // Log an error if writing was unsuccessful after maximum retries
                Console.WriteLine("Failed to write to the log file after maximum retries.");
            }
        }
    }


    public class ReportProcess : ActivityLog
    {
        #region Properties

        public string _SettlementFromDate;
        public string @SettlementFromDate
        {
            get
            {
                return _SettlementFromDate;
            }
            set
            {
                _SettlementFromDate = value;
            }
        }

        public string _SettlementToDate;
        public string @SettlementToDate
        {
            get
            {
                return _SettlementToDate;
            }
            set
            {
                _SettlementToDate = value;
            }
        }

        public string _TransactionFromDate;
        public string @TransactionFromDate
        {
            get
            {
                return _TransactionFromDate;
            }
            set
            {
                _TransactionFromDate = value;
            }
        }

        public string _TransactionToDate;
        public string @TransactionToDate
        {
            get
            {
                return _TransactionToDate;
            }
            set
            {
                _TransactionToDate = value;
            }
        }

        //added by sumi
        public string _TransactionFromTime;
        public string @TransactionFromTime
        {
            get
            {
                return _TransactionFromTime;
            }
            set
            {
                _TransactionFromTime = value;
            }
        }
        //added by sumi
        public string _TransactionToTime;
        public string @TransactionToTime
        {
            get
            {
                return _TransactionToTime;
            }
            set
            {
                _TransactionToTime = value;
            }
        }
        //added by sumi
        public string _FilterType;
        public string @FilterType
        {
            get
            {
                return _FilterType;
            }
            set
            {
                _FilterType = value;
            }
        }

        public string _Pan;
        public string @Pan
        {
            get
            {
                return _Pan;
            }
            set
            {
                _Pan = value;
            }
        }

        public string _RefNum;
        public string @RefNum
        {
            get
            {
                return _RefNum;
            }
            set
            {
                _RefNum = value;
            }
        }

        public string _Amount;
        public string @Amount
        {
            get
            {
                return _Amount;
            }
            set
            {
                _Amount = value;
            }
        }

        public string _NetworkName;
        public string @NetworkName
        {
            get
            {
                return _NetworkName;
            }
            set
            {
                _NetworkName = value;
            }
        }

        public string _TransactionType;
        public string @TransactionType
        {
            get
            {
                return _TransactionType;
            }
            set
            {
                _TransactionType = value;
            }
        }

        public string _TransactionNature;
        public string @TransactionNature
        {
            get
            {
                return _TransactionNature;
            }
            set
            {
                _TransactionNature = value;
            }
        }

        public string _ReconType;
        public string @ReconType
        {
            get
            {
                return _ReconType;
            }
            set
            {
                _ReconType = value;
            }
        }

        private string _DeviceType;
        public string @DeviceType
        {
            get
            {
                return _DeviceType;
            }
            set
            {
                _DeviceType = value;
            }
        }

        public string _FileType;
        public string @FileType
        {
            get
            {
                return _FileType;
            }
            set
            {
                _FileType = value;
            }
        }

        public string _TerminalId;
        public string @TerminalId
        {
            get
            {
                return _TerminalId;
            }
            set
            {
                _TerminalId = value;
            }
        }

        public string _FrmDT;
        public string @FrmDT
        {
            get
            {
                return _FrmDT;
            }
            set
            {
                _FrmDT = value;
            }
        }

        public string _ToDT;
        public string @ToDT
        {
            get
            {
                return _ToDT;
            }
            set
            {
                _ToDT = value;
            }
        }

        public string _MerchantCategory;
        public string @MerchantCategory
        {
            get
            {
                return _MerchantCategory;
            }
            set
            {
                _MerchantCategory = value;
            }
        }

        public string _MerchantName;
        public string @MerchantName
        {
            get
            {
                return _MerchantName;
            }
            set
            {
                _MerchantName = value;
            }
        }

        public string _PosId;
        public string @PosId
        {
            get
            {
                return _PosId;
            }
            set
            {
                _PosId = value;
            }
        }

        public string _CurrencyCode;
        public string @CurrencyCode
        {
            get
            {
                return _CurrencyCode;
            }
            set
            {
                _CurrencyCode = value;
            }
        }

        public string _DisputeStatus;
        public string @DisputeStatus
        {
            get
            {
                return _DisputeStatus;
            }
            set
            {
                _DisputeStatus = value;
            }
        }

        public string _ReasonCode;
        public string @ReasonCode
        {
            get
            {
                return _ReasonCode;
            }
            set
            {
                _ReasonCode = value;
            }
        }

        public string _ResponseCode;


        public string P_Cycle;
        public string @Cycle
        {
            get
            {
                return P_Cycle;
            }
            set
            {
                P_Cycle = value;
            }
        }

        public string P_Partner;
        public string @Partner
        {
            get
            {
                return P_Partner;
            }
            set
            {
                P_Partner = value;
            }
        }

        public string @ResponseCode
        {
            get
            {
                return _ResponseCode;
            }
            set
            {
                _ResponseCode = value;
            }
        }

        public string _TransactionPresentIn;
        public string @TransactionPresentIn
        {
            get
            {
                return _TransactionPresentIn;
            }
            set
            {
                _TransactionPresentIn = value;
            }
        }

        public string _TransactionAbsentIn;
        public string @TransactionAbsentIn
        {
            get
            {
                return _TransactionAbsentIn;
            }
            set
            {
                _TransactionAbsentIn = value;
            }
        }

        //added by sumi
        public string _TransactionPresentAbsent;
        public string @TransactionPresentAbsent
        {
            get
            {
                return _TransactionPresentAbsent;
            }
            set
            {
                _TransactionPresentAbsent = value;
            }
        }

        //added by sumi
        public string _TransactionResponse;
        public string @TransactionResponse
        {
            get
            {
                return _TransactionResponse;
            }
            set
            {
                _TransactionResponse = value;
            }
        }
        //added by sumi
        public string _Branch;
        public string @Branch
        {
            get
            {
                return _Branch;
            }
            set
            {
                _Branch = value;
            }
        }
        //added by sumi
        public string _TextField;
        public string @TextField
        {
            get
            {
                return _TextField;
            }
            set
            {
                _TextField = value;
            }
        }
        //added by sumi
        public string _MerchantId;
        public string @MerchantId
        {
            get
            {
                return _MerchantId;
            }
            set
            {
                _MerchantId = value;
            }
        }

        //added by sumi
        public string _FinId;
        public string @FinId
        {
            get
            {
                return _FinId;
            }
            set
            {
                _FinId = value;
            }
        }



        //added on 08-08-2014
        public string _PFinId;
        public string @PFinId
        {
            get
            {
                return _PFinId;
            }
            set
            {
                _PFinId = value;
            }
        }

        //added by sumi
        public string _ReportFilter;
        public string @ReportFilter
        {
            get
            {
                return _ReportFilter;
            }
            set
            {
                _ReportFilter = value;
            }
        }


        public string _TransactionGoodResponseIn;
        public string @TransactionGoodResponseIn
        {
            get
            {
                return _TransactionGoodResponseIn;
            }
            set
            {
                _TransactionGoodResponseIn = value;
            }
        }

        public string _TransactionBadResponseIn;
        public string @TransactionBadResponseIn
        {
            get
            {
                return _TransactionBadResponseIn;
            }
            set
            {
                _TransactionBadResponseIn = value;
            }
        }

        public string _ErrorMsg;
        public string ErrorMsg
        {
            get
            {
                return _ErrorMsg;
            }
            set
            {
                _ErrorMsg = value;
            }
        }

        public string _CardType;
        public string CardType
        {
            get
            {
                return _CardType;
            }
            set
            {
                _CardType = value;
            }
        }

        public string _DomInt;
        public string DomInt
        {
            get
            {
                return _DomInt;
            }
            set
            {
                _DomInt = value;
            }
        }

        public string _ReportGroup;
        public string ReportGroup
        {
            get
            {
                return _ReportGroup;
            }
            set
            {
                _ReportGroup = value;
            }
        }

        public string _Bin;
        public string Bin
        {
            get
            {
                return _Bin;
            }
            set
            {
                _Bin = value;
            }
        }

        public string _Agent;
        public string Agent
        {
            get
            {
                return _Agent;
            }
            set
            {
                _Agent = value;
            }
        }
        public string _ATMType;
        public string ATMType
        {
            get
            {
                return _ATMType;
            }
            set
            {
                _ATMType = value;
            }
        }
        public string _Userid;
        public string @Userid
        {
            get
            {
                return _Userid;
            }
            set
            {
                _Userid = value;
            }
        }


        #region ORACLE-PROPERTIES

        public string P_SettlementFromDate
        {
            get
            {
                return _SettlementFromDate;
            }
            set
            {
                _SettlementFromDate = value;
            }
        }


        public string P_SettlementToDate
        {
            get
            {
                return _SettlementToDate;
            }
            set
            {
                _SettlementToDate = value;
            }
        }


        public string P_TransactionFromDate
        {
            get
            {
                return _TransactionFromDate;
            }
            set
            {
                _TransactionFromDate = value;
            }
        }


        public string P_TransactionToDate
        {
            get
            {
                return _TransactionToDate;
            }
            set
            {
                _TransactionToDate = value;
            }
        }



        public string P_TransactionFromTime
        {
            get
            {
                return _TransactionFromTime;
            }
            set
            {
                _TransactionFromTime = value;
            }
        }


        public string P_TransactionToTime
        {
            get
            {
                return _TransactionToTime;
            }
            set
            {
                _TransactionToTime = value;
            }
        }


        public string P_TextField
        {
            get
            {
                return _TextField;
            }
            set
            {
                _TextField = value;
            }
        }

        public string P_Pan
        {
            get
            {
                return _Pan;
            }
            set
            {
                _Pan = value;
            }
        }

        public string P_RefNum
        {
            get
            {
                return _RefNum;
            }
            set
            {
                _RefNum = value;
            }
        }

        public string P_Amount
        {
            get
            {
                return _Amount;
            }
            set
            {
                _Amount = value;
            }
        }

        public string P_NetworkName
        {
            get
            {
                if (_NetworkName == null)
                {
                    _NetworkName = string.Empty;
                }

                return _NetworkName;
            }
            set
            {
                _NetworkName = value;
            }
        }

        public string P_TransactionType
        {
            get
            {
                return _TransactionType;
            }
            set
            {
                _TransactionType = value;
            }
        }

        public string P_TransactionNature
        {
            get
            {
                return _TransactionNature;
            }
            set
            {
                _TransactionNature = value;
            }
        }

        public string P_ReasonCode
        {
            get
            {
                return _ReasonCode;
            }
            set
            {
                _ReasonCode = value;
            }
        }

        public string P_ReconType
        {
            get
            {
                return _ReconType;
            }
            set
            {
                _ReconType = value;
            }
        }

        public string P_DeviceType
        {
            get
            {
                return _DeviceType;
            }
            set
            {
                _DeviceType = value;
            }
        }

        public string P_FileType
        {
            get
            {
                return _FileType;
            }
            set
            {
                _FileType = value;
            }
        }

        public string P_MerchantCategory
        {
            get
            {
                return _MerchantCategory;
            }
            set
            {
                _MerchantCategory = value;
            }
        }

        public string P_CurrencyCode
        {
            get
            {
                return _CurrencyCode;
            }
            set
            {
                _CurrencyCode = value;
            }
        }

        public string P_DisputeStatus
        {
            get
            {
                return _DisputeStatus;
            }
            set
            {
                _DisputeStatus = value;
            }
        }

        public string P_TransactionPresentIn
        {
            get
            {
                return _TransactionPresentIn;
            }
            set
            {
                _TransactionPresentIn = value;
            }
        }

        public string P_ResponseCode
        {
            get
            {
                if (_ResponseCode == null)
                {
                    _ResponseCode = string.Empty;
                }
                return _ResponseCode;
            }
            set
            {
                _ResponseCode = value;
            }
        }

        public string P_TransactionAbsentIn
        {
            get
            {
                return _TransactionAbsentIn;
            }
            set
            {
                _TransactionAbsentIn = value;
            }
        }


        public string P_TransactionPresentAbsent
        {
            get
            {
                return _TransactionPresentAbsent;
            }
            set
            {
                _TransactionPresentAbsent = value;
            }
        }


        public string P_TransactionResponse
        {
            get
            {
                return _TransactionResponse;
            }
            set
            {
                _TransactionResponse = value;
            }
        }

        public string P_PosId
        {
            get
            {
                return _PosId;
            }
            set
            {
                _PosId = value;
            }
        }


        public string P_TerminalId
        {
            get
            {
                return _TerminalId;
            }
            set
            {
                _TerminalId = value;
            }
        }

        public string P_MerchantName
        {
            get
            {
                return _MerchantName;
            }
            set
            {
                _MerchantName = value;
            }
        }


        public string P_Branch
        {
            get
            {
                return _Branch;
            }
            set
            {
                _Branch = value;
            }
        }


        public string P_MerchantId
        {
            get
            {
                return _MerchantId;
            }
            set
            {
                _MerchantId = value;
            }
        }


        public string P_FinId
        {
            get
            {
                return _FinId;
            }
            set
            {
                _FinId = value;
            }
        }

        public string P_CardType
        {
            get
            {
                return _CardType;
            }
            set
            {
                _CardType = value;
            }
        }


        public string P_ReportGroup
        {
            get
            {
                return _ReportGroup;
            }
            set
            {
                _ReportGroup = value;
            }
        }

        public string P_DomInt
        {
            get
            {
                return _DomInt;
            }
            set
            {
                _DomInt = value;
            }
        }

        public string P_Bin
        {
            get
            {
                return _Bin;
            }
            set
            {
                _Bin = value;
            }
        }

        public string P_Agent
        {
            get
            {
                return _Agent;
            }
            set
            {
                _Agent = value;
            }
        }
        public string P_ATMType
        {
            get
            {
                return _ATMType;
            }
            set
            {
                _ATMType = value;
            }
        }




        public string P_PFinId
        {
            get
            {
                return _PFinId;
            }
            set
            {
                _PFinId = value;
            }
        }


        public string P_ReportFilter
        {
            get
            {
                return _ReportFilter;
            }
            set
            {
                _ReportFilter = value;
            }
        }

        public string P_TransactionGoodResponseIn
        {
            get
            {
                return _TransactionGoodResponseIn;
            }
            set
            {
                _TransactionGoodResponseIn = value;
            }
        }

        public string P_TransactionBadResponseIn
        {
            get
            {
                return _TransactionBadResponseIn;
            }
            set
            {
                _TransactionBadResponseIn = value;
            }
        }

        public string P_FilterType
        {
            get
            {
                return _FilterType;
            }
            set
            {
                _FilterType = value;
            }
        }
        public string P_Userid
        {
            get
            {
                return _Userid;
            }
            set
            {
                _Userid = value;
            }
        }
        private string _DETAILSOUT;
        public string P_DETAILSOUT
        {
            get
            {
                return _DETAILSOUT;
            }
            set
            {
                _DETAILSOUT = value;
            }
        }

        private string _OUT;
        public string P_OUT
        {
            get
            {
                return _OUT;
            }
            set
            {
                _OUT = value;
            }
        }
        #endregion
        private string ReportFileName = string.Empty;
        private string ReportName = string.Empty;
        private string ReportLogoPath = string.Empty;
        private string DataSetName = string.Empty;
        private string ReportDBObjectName = string.Empty;
        private string ReportDBObjectType = string.Empty;
        private string ReportType = string.Empty;
        private string ReportDBObjectParam = string.Empty;
        private string ReportSelectFields = string.Empty;

        #endregion Properties

        //string filePath = Path.Combine(DescPath, ReportFileName);

        public DataSet ReportListProcess(string reportID, string General_DB, string reportName, string param, string txnType, string filePath, string procName, string objType)
        {
            string Query = "";
            string ReportName = "";
            string ReportFileName = "";
            string DataSetName = "";
            string ReportDBObjectName = "";
            string ReportDBObjectType = "";
            string ReportDBObjectParam = "";
            string ReportType = "";
            string ReportSelectFields = "";
            DataTable dtReport = new DataTable();
            Query = "SELECT REPORT_NAME,REPORT_TYPE,REPORT_FILENAME,REPORT_SELECT_FIELDS,REPORT_DATASET,REPORT_DB_OBJECT_NAME,REPORT_DB_OBJECT_TYPE,REPORT_DB_OBJECT_PARAM FROM RECON_REPORTS_LIST WHERE REPORT_ID='" + reportID + "' AND REPORT_STATUS='E'";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DAL.ReturnDataTable(Query, CommandType.Text, dtReport);
            if (dtReport.Rows.Count > 0)
            {
                ReportName = dtReport.Rows[0]["REPORT_NAME"].ToString();
                ReportFileName = dtReport.Rows[0]["REPORT_FILENAME"].ToString();
                DataSetName = dtReport.Rows[0]["REPORT_DATASET"].ToString();
                ReportDBObjectName = dtReport.Rows[0]["REPORT_DB_OBJECT_NAME"].ToString();
                ReportDBObjectType = dtReport.Rows[0]["REPORT_DB_OBJECT_TYPE"].ToString();
                ReportDBObjectParam = dtReport.Rows[0]["REPORT_DB_OBJECT_PARAM"].ToString();
                ReportType = dtReport.Rows[0]["REPORT_TYPE"].ToString();
                ReportSelectFields = dtReport.Rows[0]["REPORT_SELECT_FIELDS"].ToString();
                if (!File.Exists(HttpContext.Current.Server.MapPath(@"Report\") + ReportFileName))
                {
                    //ErrorMsg = "Report file not found ";
                    //return;
                }
                HttpContext.Current.Session["ReportName"] = ReportName;
                HttpContext.Current.Session["ReportFileName"] = ReportFileName;
                HttpContext.Current.Session["DataSetName"] = DataSetName;
                HttpContext.Current.Session["ReportDBObjectType"] = ReportDBObjectType;
                HttpContext.Current.Session["ReportType"] = ReportType;
                OracleParameter[] sqlparam = (OracleParameter[])HttpContext.Current.Session["ProcParam"];
                if (ReportDBObjectType == "P" || ReportDBObjectType == "D")
                {
                    HttpContext.Current.Session["ProcQry"] = ReportDBObjectName;
                    HttpContext.Current.Session["ProcParam"] = OracleRptParamFormation(ReportDBObjectParam);
                }
            }






            DataSet DS = new DataSet();






            return DS;

        }


        public OracleParameter[] OracleRptParamFormation(string paramString)
        {
            string[] param = paramString.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);
            OracleParameter[] OracleParam = new OracleParameter[param.Length];
            for (int j = 0; j < param.Length; j++)
            {
                switch (param[j])
                {
                    case "P_SettlementFromDate":
                        OracleParam[j] = new OracleParameter(param[j], P_SettlementFromDate);
                        break;
                    case "P_SettlementToDate":
                        OracleParam[j] = new OracleParameter(param[j], P_SettlementToDate);
                        break;
                    case "P_TransactionFromDate":
                        OracleParam[j] = new OracleParameter(param[j], P_TransactionFromDate);
                        break;
                    case "P_TransactionToDate":
                        OracleParam[j] = new OracleParameter(param[j], P_TransactionToDate);
                        break;
                    case "P_TransactionFromTime":
                        OracleParam[j] = new OracleParameter(param[j], P_TransactionFromTime);
                        break;
                    case "P_TransactionToTime":
                        OracleParam[j] = new OracleParameter(param[j], P_TransactionToTime);
                        break;
                    case "P_TextField":
                        OracleParam[j] = new OracleParameter(param[j], P_TextField);
                        break;
                    case "P_NetworkName":
                        OracleParam[j] = new OracleParameter(param[j], P_NetworkName);
                        break;
                    case "P_TransactionType":
                        OracleParam[j] = new OracleParameter(param[j], P_TransactionType);
                        break;
                    case "P_TransactionNature":
                        OracleParam[j] = new OracleParameter(param[j], P_TransactionNature);
                        break;
                    case "P_ReasonCode":
                        OracleParam[j] = new OracleParameter(param[j], P_ReasonCode);
                        break;
                    case "P_Cycle":
                        OracleParam[j] = new OracleParameter(param[j], P_Cycle);
                        break;
                    case "P_Partner":
                        OracleParam[j] = new OracleParameter(param[j], P_Partner);
                        break;
                    case "P_ReconType":
                        OracleParam[j] = new OracleParameter(param[j], P_ReconType);
                        break;
                    case "P_DeviceType":
                        OracleParam[j] = new OracleParameter(param[j], P_DeviceType);
                        break;
                    case "P_FileType":
                        OracleParam[j] = new OracleParameter(param[j], P_FileType);
                        break;
                    case "P_CurrencyCode":
                        OracleParam[j] = new OracleParameter(param[j], P_CurrencyCode);
                        break;
                    case "P_DisputeStatus":
                        OracleParam[j] = new OracleParameter(param[j], P_DisputeStatus);
                        break;
                    case "P_ResponseCode":
                        OracleParam[j] = new OracleParameter(param[j], P_ResponseCode);
                        break;
                    case "P_TransactionPresentAbsent":
                        OracleParam[j] = new OracleParameter(param[j], P_TransactionPresentAbsent);
                        break;
                    case "P_TransactionResponse":
                        OracleParam[j] = new OracleParameter(param[j], P_TransactionResponse);
                        break;
                    case "P_PosId":
                        OracleParam[j] = new OracleParameter(param[j], P_PosId);
                        break;
                    case "P_TerminalId":
                        OracleParam[j] = new OracleParameter(param[j], P_TerminalId);
                        break;
                    case "P_MerchantName":
                        OracleParam[j] = new OracleParameter(param[j], P_MerchantName);
                        break;
                    case "P_Branch":
                        OracleParam[j] = new OracleParameter(param[j], P_Branch);
                        break;
                    case "P_FinId":
                        OracleParam[j] = new OracleParameter(param[j], P_FinId);
                        break;
                    case "P_PFinId":
                        OracleParam[j] = new OracleParameter(param[j], P_PFinId);
                        break;
                    case "P_ReportFilter":
                        OracleParam[j] = new OracleParameter(param[j], P_ReportFilter);
                        break;
                    case "P_FilterType":
                        if (P_FilterType == "" || P_FilterType == null)
                        {
                            P_FilterType = "0";
                        }
                        OracleParam[j] = new OracleParameter(param[j], P_FilterType);
                        break;
                    case "P_CardType":
                        OracleParam[j] = new OracleParameter(param[j], P_CardType);
                        break;
                    case "P_ReportGroup":
                        OracleParam[j] = new OracleParameter(param[j], P_ReportGroup);
                        break;
                    case "P_DomInt":
                        OracleParam[j] = new OracleParameter(param[j], P_DomInt);
                        break;
                    case "P_Bin":
                        OracleParam[j] = new OracleParameter(param[j], P_Bin);
                        break;
                    case "P_Agent":
                        OracleParam[j] = new OracleParameter(param[j], P_Agent);
                        break;
                    case "P_ATMType":
                        OracleParam[j] = new OracleParameter(param[j], P_ATMType);
                        break;
                    case "P_Userid":
                        OracleParam[j] = new OracleParameter(param[j], HttpContext.Current.Session["UserId"].ToString());
                        break;
                    case "P_Profileid":
                        OracleParam[j] = new OracleParameter(param[j], HttpContext.Current.Session["UserGroup"].ToString());
                        break;

                    case "P_DETAILSOUT":
                        OracleParam[j] = new OracleParameter(param[j], OracleType.Cursor);
                        OracleParam[j].Direction = ParameterDirection.Output;
                        break;
                    case "P_OUT":
                        OracleParam[j] = new OracleParameter(param[j], OracleType.VarChar, 1000);
                        OracleParam[j].Direction = ParameterDirection.Output;
                        break;
                }
            }
            return OracleParam;
        }

        public DataTable GetMultiSheetData(string reportId)
        {
            DataTable dt = new DataTable();
            string Qry = "SELECT ID, REPORT_DB_OBJECT_NAME, REPORT_DB_OBJECT_TYPE, REPORT_DB_OBJECT_PARAM, SHEET_NAME, REPORT_EXTRA_VAR, REPORT_EXTRA_VAL FROM RECON_REPORT_MULTI_SHEET WHERE REPORT_ID='" + reportId + "' AND SHEET_STATUS='A' ORDER BY SHEET_ORDER ASC";

            OracleDALAPI DAL = new OracleDALAPI();
            DAL.ReturnDataTable(Qry, CommandType.Text, dt, null);
            return dt;
        }

        public string GetTxnFileDate(string ReconType, string FileNamedate)
        {
            String FDate = string.Empty;
            try
            {
                DataTable dt = new DataTable();
                string Qry = string.Empty;
                OracleDALAPI DAL = new OracleDALAPI();
                Qry = "SELECT distinct DATE_FORMAT FROM RECON_API_FILEINFO WHERE RECON_TYPE = '" + ReconType + "' and FILENAME like '%" + FileNamedate + "%'";
                DAL.ReturnDataTable(Qry, CommandType.Text, dt, null);
                foreach (DataRow dr in dt.Rows)
                {
                    FDate = dr["DATE_FORMAT"].ToString();
                }
            }
            catch (Exception ex)
            {
                TxtWrite(ex.Message.ToString());
            }
            return FDate;
        }
        public string ReportGenerationn(string FDate, string FPath, string txnTypes, HttpResponse Response, string RptPath, string SrcPat, string SharedPath, string AftersentMailPath, string CycleList, string batchTime, string subjectBatch)
        {
            DataTable dtForThisProcedure = new DataTable();
            DataTable dtForThisProcedure1 = new DataTable();
            DataTable dtForThisProcedure2 = new DataTable();
            DataTable dtForThisProcedureMul = new DataTable();
            DataTable dtForThisProcedureMul1 = new DataTable();
            DataTable dtForThisProcedureMul2 = new DataTable();
            List<string> parameterNames = new List<string>();
            List<string> multiShtparameterNames = new List<string>();
            string multiShtParam = "";
            string multiShtProcName = "";
            string multiShtObjName = "";
            string multiShtName = "";
            string mulSheetName = "";
            string multiShtOrder = "";
            string Msgs = "";
            List<string> RetMsgs = new List<string>();
            string combinedResult = "";
            string prefix = "";
            string extractedPart = "";
            string ReportFilesName = "";

            DataTable dt1 = new DataTable();

            string Param = "";
            string IssAcq = "";
            int RptId = 0;
            string RptName = "";
            //string FRPATH = HttpContext.Current.Server.MapPath(@"Files\API_REPORT_FILES");
            //List<string> txnTypes
            List<string> ResMsg = new List<string>();
            List<string> Msg = new List<string>();
            string S = "L";
            string RetrunRes = "";
            string TxnPath = "";
            string reportName = "";
            string ColourCoding = "";
            string filePath = "";
            try
            {
                string TxnType = "";
                Reports rptObj = new Reports();
                string FromDate = FDate;
                string ToDate = FDate;
                string General_DB = "1";
                DataTable dtRptLst = GetReportList(txnTypes);
                List<string> procedureNames = new List<string>();
                string ObjType = "";


                foreach (DataRow dr in dtRptLst.Rows)
                {
                    string DescPath = FPath;
                    string reportId = dr["REPORT_ID"].ToString();
                    reportName = dr["REPORT_NAME"].ToString();
                    string ProcName = dr["REPORT_DB_OBJECT_NAME"].ToString();
                    ObjType = dr["REPORT_DB_OBJECT_TYPE"].ToString();
                    string Params = dr["REPORT_DB_OBJECT_PARAM"].ToString();
                    TxnType = dr["TXN_TYPE"].ToString();
                    //IssAcq = dr["ISSUERACQUIRER"].ToString();
                    string FilePath = dr["FILE_PATH"].ToString();
                    string FolderDate = DateTime.Now.ToString("dd-MMM-yy");
                    string subfolderPath = Path.Combine(DescPath, FolderDate);
                    TxnPath = Path.Combine(subfolderPath, TxnType);
                    procedureNames.Add(ProcName);
                }
                TxtWrite(procedureNames + txnTypes);

                ConcurrentDictionary<string, DataTable> dataTableDictionary = new ConcurrentDictionary<string, DataTable>();
                OracleDALAPI DAL = new OracleDALAPI();
                if (ObjType == "P")
                {

                    foreach (var procName in procedureNames)
                    {
                        try
                        {
                            DataTable dt = new DataTable();
                            String Qry = "";
                            Qry = "SELECT REPORT_DB_OBJECT_PARAM,ISSUER_ACQUIRER,REPORT_ID,REPORT_NAME,COLOUR_CODING FROM RECON_REPORTS_LIST where REPORT_DB_OBJECT_NAME ='" + procName + "' and txn_type is not null";
                            DAL.ReturnDataTable(Qry, CommandType.Text, dt, null);
                            foreach (DataRow dr in dt.Rows)
                            {
                                Param = dr["REPORT_DB_OBJECT_PARAM"].ToString();
                                IssAcq = dr["ISSUER_ACQUIRER"].ToString();
                                RptId = Convert.ToInt32(dr["REPORT_ID"]);
                                RptName = dr["REPORT_NAME"].ToString();
                                ColourCoding = dr["COLOUR_CODING"].ToString();
                            }
                            DataTable dt_multidata = GetMultiSheetData(RptId.ToString());
                            parameterNames = new List<string>(Param.Split(','));
                            OracleParameter[] parameters = new OracleParameter[parameterNames.Count];
                            if (dt_multidata.Rows.Count > 0)
                            {
                                using (XLWorkbook workbook = new XLWorkbook())
                                {

                                    foreach (DataRow row in dt_multidata.Rows)
                                    {
                                        multiShtParam = row["REPORT_DB_OBJECT_PARAM"].ToString();
                                        multiShtProcName = row["REPORT_DB_OBJECT_NAME"].ToString();
                                        multiShtObjName = row["REPORT_DB_OBJECT_TYPE"].ToString();
                                        multiShtName = row["SHEET_NAME"].ToString();
                                        prefix = "PROC_RPT_";
                                        extractedPart = procName.Substring(prefix.Length);
                                        ReportFilesName = RptName + " " + FDate + ".xlsx";

                                        multiShtparameterNames = new List<string>(multiShtParam.Split(','));


                                        OracleParameter[] mulShtparameters = new OracleParameter[multiShtparameterNames.Count];

                                        if (IssAcq == null || IssAcq == "")
                                        {
                                            for (int i = 0; i < multiShtparameterNames.Count; i++)
                                            {
                                                if (multiShtparameterNames[i] == "P_TransactionFromDate")
                                                {
                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.VarChar);
                                                    mulShtparameters[i].Value = FDate;
                                                }
                                                else if (multiShtparameterNames[i] == "P_TransactionToDate")
                                                {
                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.VarChar);
                                                    mulShtparameters[i].Value = FDate;
                                                }
                                                else if (multiShtparameterNames[i] == "P_ReportFilter")
                                                {
                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.VarChar);
                                                    mulShtparameters[i].Value = RptId;
                                                }
                                                else if (multiShtparameterNames[i] == "P_SettlementFromDate")
                                                {
                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.VarChar);
                                                    mulShtparameters[i].Value = FDate;
                                                }
                                                else if (multiShtparameterNames[i] == "P_SettlementToDate")
                                                {
                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.VarChar);
                                                    mulShtparameters[i].Value = FDate;
                                                }
                                                else if (multiShtparameterNames[i] == "P_FileType")
                                                {
                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.VarChar);
                                                    mulShtparameters[i].Value = IssAcq;
                                                }
                                                else if (multiShtparameterNames[i] == "P_DETAILSOUT")
                                                {
                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.Cursor);
                                                    mulShtparameters[i].Direction = ParameterDirection.Output;
                                                }
                                            }
                                            DAL.ReturnDataTable(multiShtProcName, CommandType.StoredProcedure, dtForThisProcedureMul, null, mulShtparameters);
                                            workbook.Worksheets.Add(dtForThisProcedureMul, multiShtName);
                                            dtForThisProcedureMul.Reset();
                                        }
                                        else
                                        {
                                            for (int i = 0; i < multiShtparameterNames.Count; i++)
                                            {
                                                if (multiShtparameterNames[i] == "P_SettlementFromDate")
                                                {
                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.VarChar);
                                                    mulShtparameters[i].Value = FDate;
                                                }
                                                else if (multiShtparameterNames[i] == "P_SettlementToDate")
                                                {

                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.VarChar);
                                                    mulShtparameters[i].Value = FDate;
                                                }
                                                else if (multiShtparameterNames[i] == "P_ReportFilter")
                                                {
                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.VarChar);
                                                    mulShtparameters[i].Value = RptId;
                                                }
                                                else if (multiShtparameterNames[i] == "P_Partner")
                                                {

                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.VarChar);
                                                    mulShtparameters[i].Value = FDate;
                                                }
                                                else if (multiShtparameterNames[i] == "P_Cycle")
                                                {

                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.VarChar);
                                                    mulShtparameters[i].Value = CycleList;
                                                }
                                                else if (multiShtparameterNames[i] == "P_NetworkName")
                                                {
                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.VarChar);
                                                    mulShtparameters[i].Value = FDate;
                                                }
                                                else if (multiShtparameterNames[i] == "P_FileType")
                                                {
                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.VarChar);
                                                    mulShtparameters[i].Value = "I";
                                                }

                                                else if (multiShtparameterNames[i] == "P_DETAILSOUT")
                                                {
                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.Cursor);
                                                    mulShtparameters[i].Direction = ParameterDirection.Output;
                                                }
                                            }
                                            //DAL.ReturnDataTable(procName, CommandType.StoredProcedure, dtForThisProcedure1, null, parameters);
                                            mulSheetName = multiShtName + "_ISSUER";
                                            DAL.ReturnDataTable(multiShtProcName, CommandType.StoredProcedure, dtForThisProcedureMul1, null, mulShtparameters);
                                            workbook.Worksheets.Add(dtForThisProcedureMul1, mulSheetName);
                                            dtForThisProcedureMul1.Reset();

                                            for (int i = 0; i < multiShtparameterNames.Count; i++)
                                            {
                                                if (multiShtparameterNames[i] == "P_SettlementFromDate")
                                                {
                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.VarChar);
                                                    mulShtparameters[i].Value = FDate;
                                                }
                                                else if (multiShtparameterNames[i] == "P_SettlementToDate")
                                                {

                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.VarChar);
                                                    mulShtparameters[i].Value = FDate;
                                                }
                                                else if (multiShtparameterNames[i] == "P_Partner")
                                                {

                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.VarChar);
                                                    mulShtparameters[i].Value = FDate;
                                                }
                                                else if (multiShtparameterNames[i] == "P_Cycle")
                                                {

                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.VarChar);
                                                    mulShtparameters[i].Value = CycleList;
                                                }
                                                else if (multiShtparameterNames[i] == "P_NetworkName")
                                                {
                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.VarChar);
                                                    mulShtparameters[i].Value = FDate;
                                                }
                                                else if (multiShtparameterNames[i] == "P_FileType")
                                                {
                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.VarChar);
                                                    mulShtparameters[i].Value = "A";
                                                }
                                                else if (multiShtparameterNames[i] == "P_ReportFilter")
                                                {
                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.VarChar);
                                                    mulShtparameters[i].Value = RptId;
                                                }
                                                else if (multiShtparameterNames[i] == "P_DETAILSOUT")
                                                {
                                                    mulShtparameters[i] = new OracleParameter(multiShtparameterNames[i], OracleType.Cursor);
                                                    mulShtparameters[i].Direction = ParameterDirection.Output;
                                                }
                                            }
                                            //DAL.ReturnDataTable(procName, CommandType.StoredProcedure, dtForThisProcedure2, null, parameters);
                                            mulSheetName = multiShtName + "_ACQUIRER";
                                            DAL.ReturnDataTable(multiShtProcName, CommandType.StoredProcedure, dtForThisProcedureMul2, null, mulShtparameters);
                                            workbook.Worksheets.Add(dtForThisProcedureMul2, mulSheetName);
                                            dtForThisProcedureMul2.Reset();
                                        }
                                    }
                                    if (!Directory.Exists(TxnPath))
                                    {
                                        Directory.CreateDirectory(TxnPath);
                                    }
                                    filePath = Path.Combine(TxnPath, ReportFilesName);
                                    if (!Directory.Exists(TxnPath))
                                    {
                                        Directory.CreateDirectory(TxnPath);
                                    }
                                    using (MemoryStream myMemoryStream = new MemoryStream())
                                    {
                                        workbook.SaveAs(myMemoryStream);
                                        if (File.Exists(filePath))
                                        {
                                            File.Delete(filePath);
                                        }
                                        else
                                        {
                                            using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
                                            {
                                                myMemoryStream.Seek(0, SeekOrigin.Begin);
                                                myMemoryStream.CopyTo(fileStream);
                                            }
                                        }

                                    }
                                    Msgs = "Excel file" + extractedPart + " exported successfully";
                                    TxtWrite(Msgs);
                                    if (File.Exists(filePath))
                                    {
                                        Msgs = MailsentConfig(TxnType, RptPath, SrcPat, SharedPath, AftersentMailPath, batchTime, RptName, CycleList, subjectBatch);

                                        TxtWrite(Msgs);
                                    }
                                }
                            }
                            else
                            {

                                /////////////////////////////////////////////////////////////////////////
                                if (IssAcq == null || IssAcq == "")
                                {
                                    //p_filetype
                                    for (int i = 0; i < parameterNames.Count; i++)
                                    {
                                        //parameters[i] = new OracleParameter(parameterNames[i], GetOracleTypeForParameter(parameterNames[i])); // You may need to implement GetOracleTypeForParameter method                       
                                        if (parameterNames[i] == "P_SettlementFromDate")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_SettlementToDate")
                                        {

                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_Partner")
                                        {

                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_Cycle")
                                        {

                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = CycleList;
                                        }
                                        else if (parameterNames[i] == "P_NetworkName")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = IssAcq;
                                        }
                                        //P_ReportFilter
                                        else if (parameterNames[i] == "P_ReportFilter")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = RptId;
                                        }
                                        else if (parameterNames[i] == "P_FileType")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = IssAcq;
                                        }
                                        else if (parameterNames[i] == "P_DETAILSOUT")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.Cursor);
                                            parameters[i].Direction = ParameterDirection.Output;
                                        }
                                    }
                                    DAL.ReturnDataTable(procName, CommandType.StoredProcedure, dtForThisProcedure, null, parameters);

                                }
                                else
                                {
                                    for (int i = 0; i < parameterNames.Count; i++)
                                    {
                                        if (parameterNames[i] == "P_SettlementFromDate")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_SettlementToDate")
                                        {

                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_ReportFilter")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = RptId;
                                        }
                                        else if (parameterNames[i] == "P_Partner")
                                        {

                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_Cycle")
                                        {

                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = CycleList;
                                        }
                                        else if (parameterNames[i] == "P_NetworkName")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_FileType")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = "I";
                                        }

                                        else if (parameterNames[i] == "P_DETAILSOUT")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.Cursor);
                                            parameters[i].Direction = ParameterDirection.Output;
                                        }
                                    }
                                    DAL.ReturnDataTable(procName, CommandType.StoredProcedure, dtForThisProcedure1, null, parameters);

                                    for (int i = 0; i < parameterNames.Count; i++)
                                    {
                                        if (parameterNames[i] == "P_SettlementFromDate")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_SettlementToDate")
                                        {

                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_Partner")
                                        {

                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_Cycle")
                                        {

                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = CycleList;
                                        }
                                        else if (parameterNames[i] == "P_NetworkName")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_FileType")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = "A";
                                        }
                                        else if (parameterNames[i] == "P_ReportFilter")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = RptId;
                                        }
                                        else if (parameterNames[i] == "P_DETAILSOUT")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.Cursor);
                                            parameters[i].Direction = ParameterDirection.Output;
                                        }
                                    }
                                    DAL.ReturnDataTable(procName, CommandType.StoredProcedure, dtForThisProcedure2, null, parameters);
                                }

                                ////////////////////////////////////////////////////////

                                if (IssAcq != "")
                                {
                                    lock (dataTableDictionary)
                                    {
                                        dataTableDictionary[procName + "_ISS"] = dtForThisProcedure1; // Append "_1" to differentiate between the two DataTables
                                        dataTableDictionary[procName + "_ACQ"] = dtForThisProcedure2; // Append "_2" to differentiate between the two DataTables
                                    }
                                }
                                if (IssAcq == "")
                                {
                                    lock (dataTableDictionary)
                                    {
                                        dataTableDictionary[procName] = dtForThisProcedure;
                                    }
                                }


                                ResMsg = ExportDataTablesToExcel(dataTableDictionary, RptName, TxnPath, FDate, TxnType, RptPath, SrcPat, SharedPath, AftersentMailPath, batchTime, RptName, CycleList, ColourCoding, subjectBatch);
                                dtForThisProcedure.Reset();
                                dtForThisProcedure1.Reset();
                                dtForThisProcedure2.Reset();
                                RetrunRes = string.Join("\n", ResMsg);
                            }

                        }
                        catch (Exception ex)
                        {
                            TxtWrite(ex.Message.ToString());
                        }


                        //}, procName);

                        //tasks.Add(task);
                    }
                    //Task.WaitAll(tasks.ToArray());

                }
                TxtWrite(RetrunRes);
            }
            catch (Exception ex)
            {
                TxtWrite(ex.Message.ToString());
            }
            return RetrunRes;
        }

        public string ReportGeneration(string FDate, string FPath, string txnTypes, HttpResponse Response, string RptPath, string SrcPat, string SharedPath, string AftersentMailPath, string CycleList, string batchTime)
        {
            DataTable dtForThisProcedure = new DataTable();
            DataTable dtForThisProcedure1 = new DataTable();
            DataTable dtForThisProcedure2 = new DataTable();
            List<string> parameterNames = new List<string>();
            DataTable dt = new DataTable();
            string Param = "";
            string IssAcq = "";
            //string FRPATH = HttpContext.Current.Server.MapPath(@"Files\API_REPORT_FILES");
            //List<string> txnTypes
            List<string> ResMsg = new List<string>();
            List<string> Msg = new List<string>();
            string S = "L";
            string RetrunRes = "";
            string TxnPath = "";
            string reportName = "";
            try
            {
                string TxnType = "";
                Reports rptObj = new Reports();
                string FromDate = FDate;
                string ToDate = FDate;
                string General_DB = "1";
                DataTable dtRptLst = GetReportList(txnTypes);
                List<string> procedureNames = new List<string>();
                string ObjType = "";


                foreach (DataRow dr in dtRptLst.Rows)
                {
                    string DescPath = FPath;
                    string reportId = dr["REPORT_ID"].ToString();
                    reportName = dr["REPORT_NAME"].ToString();
                    string ProcName = dr["REPORT_DB_OBJECT_NAME"].ToString();
                    ObjType = dr["REPORT_DB_OBJECT_TYPE"].ToString();
                    string Params = dr["REPORT_DB_OBJECT_PARAM"].ToString();
                    TxnType = dr["TXN_TYPE"].ToString();
                    //IssAcq = dr["ISSUERACQUIRER"].ToString();
                    string FilePath = dr["FILE_PATH"].ToString();
                    string FolderDate = DateTime.Now.ToString("dd-MMM-yy");
                    string subfolderPath = Path.Combine(DescPath, FolderDate);
                    TxnPath = Path.Combine(subfolderPath, TxnType); // Move this line inside the loop
                    procedureNames.Add(ProcName);
                }
                TxtWrite(procedureNames + txnTypes);

                ConcurrentDictionary<string, DataTable> dataTableDictionary = new ConcurrentDictionary<string, DataTable>();
                OracleDALAPI DAL = new OracleDALAPI();
                if (ObjType == "P")
                {
                    List<Task> tasks = new List<Task>();
                    foreach (var procName in procedureNames)
                    {
                        Task task = Task.Factory.StartNew((object obj) =>
                        {
                            string procedureName = (string)obj;
                            try
                            {
                                // OracleDALAPI DAL = new OracleDALAPI();
                                String Qry = "";
                                Qry = "SELECT REPORT_DB_OBJECT_PARAM,ISSUERACQUIRER FROM RECON_REPORTS_LIST where REPORT_DB_OBJECT_NAME ='" + procedureName + "' and txn_type is not null";
                                DAL.ReturnDataTable(Qry, CommandType.Text, dt, null);
                                foreach (DataRow dr in dt.Rows)
                                {
                                    Param = dr["REPORT_DB_OBJECT_PARAM"].ToString();
                                    IssAcq = dr["ISSUERACQUIRER"].ToString();
                                }
                                parameterNames = new List<string>(Param.Split(','));
                                OracleParameter[] parameters = new OracleParameter[parameterNames.Count];

                                if (IssAcq == null || IssAcq == "")
                                {
                                    //p_filetype
                                    for (int i = 0; i < parameterNames.Count; i++)
                                    {
                                        //parameters[i] = new OracleParameter(parameterNames[i], GetOracleTypeForParameter(parameterNames[i])); // You may need to implement GetOracleTypeForParameter method                       
                                        if (parameterNames[i] == "P_SettlementFromDate")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_SettlementToDate")
                                        {

                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_Partner")
                                        {

                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_Cycle")
                                        {

                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_NetworkName")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = IssAcq;
                                        }
                                        else if (parameterNames[i] == "P_FileType")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = IssAcq;
                                        }
                                        else if (parameterNames[i] == "P_DETAILSOUT")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.Cursor);
                                            parameters[i].Direction = ParameterDirection.Output;
                                        }
                                    }
                                    DAL.ReturnDataTable(procedureName, CommandType.StoredProcedure, dtForThisProcedure, null, parameters);

                                }
                                else
                                {
                                    for (int i = 0; i < parameterNames.Count; i++)
                                    {
                                        if (parameterNames[i] == "P_SettlementFromDate")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_SettlementToDate")
                                        {

                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_Partner")
                                        {

                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_Cycle")
                                        {

                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_NetworkName")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_FileType")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = "I";
                                        }
                                        else if (parameterNames[i] == "P_DETAILSOUT")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.Cursor);
                                            parameters[i].Direction = ParameterDirection.Output;
                                        }
                                    }
                                    DAL.ReturnDataTable(procedureName, CommandType.StoredProcedure, dtForThisProcedure1, null, parameters);

                                    for (int i = 0; i < parameterNames.Count; i++)
                                    {
                                        if (parameterNames[i] == "P_SettlementFromDate")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_SettlementToDate")
                                        {

                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_Partner")
                                        {

                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_Cycle")
                                        {

                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_NetworkName")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = FDate;
                                        }
                                        else if (parameterNames[i] == "P_FileType")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.VarChar);
                                            parameters[i].Value = "A";
                                        }
                                        else if (parameterNames[i] == "P_DETAILSOUT")
                                        {
                                            parameters[i] = new OracleParameter(parameterNames[i], OracleType.Cursor);
                                            parameters[i].Direction = ParameterDirection.Output;
                                        }
                                    }
                                    DAL.ReturnDataTable(procedureName, CommandType.StoredProcedure, dtForThisProcedure2, null, parameters);
                                }

                            }
                            catch (Exception ex)
                            {
                                TxtWrite(ex.Message.ToString());
                            }
                            if (IssAcq != "")
                            {
                                lock (dataTableDictionary)
                                {
                                    dataTableDictionary[procedureName + "_ISS"] = dtForThisProcedure1; // Append "_1" to differentiate between the two DataTables
                                    dataTableDictionary[procedureName + "_ACQ"] = dtForThisProcedure2; // Append "_2" to differentiate between the two DataTables
                                }
                            }
                            if (IssAcq == "")
                            {
                                lock (dataTableDictionary)
                                {
                                    dataTableDictionary[procedureName] = dtForThisProcedure;
                                }
                            }
                        }, procName);

                        tasks.Add(task);
                    }
                    Task.WaitAll(tasks.ToArray());
                    //ResMsg = ExportDataTablesToExcel(dataTableDictionary, reportName, TxnPath, FDate, TxnType, RptPath, SrcPat, SharedPath, AftersentMailPath, batchTime);
                    RetrunRes = string.Join("\n", ResMsg);
                }
                TxtWrite(RetrunRes);
            }
            catch (Exception ex)
            {
                TxtWrite(ex.Message.ToString());
            }
            return RetrunRes;

        }

        private bool TryParseBatchTime(string batchTimeStr, out TimeSpan batchTime)
        {
            batchTime = TimeSpan.Zero;


            string[] parts = batchTimeStr.Split('_');
            if (parts.Length == 2)
            {
                int hours, minutes;
                if (int.TryParse(parts[0], out hours) && int.TryParse(parts[1], out minutes))
                {
                    batchTime = new TimeSpan(hours, minutes, 0);
                    return true;
                }
            }
            return false;
        }
        private TimeSpan RoundToNearestFiveMinutes(TimeSpan time)
        {
            int totalMinutes = (int)time.TotalMinutes;
            int roundedMinutes = (totalMinutes + 2) / 5 * 5;
            return new TimeSpan(time.Hours, roundedMinutes % 60, 0);
        }

        public List<string> ExportDataTablesToExcel(ConcurrentDictionary<string, DataTable> dataTableDictionary, string RptName, string TxnPath, string FDate, string TxnType, string RptPath, string SrcPat, string SharedPath, string AftersentMailPath, string batchTime, string Rpt_Name, string CycleList, string ColourCoding, string subjectBatch)
        {
            string Msg = "";
            List<string> RetMsg = new List<string>();
            string combinedResult = "";

            try
            {
                //if (TxnType == "N_NEFT")
                //{
                foreach (var kvp in dataTableDictionary)
                {
                    string procName = kvp.Key;
                    string prefix = "PROC_RPT_";
                    string extractedPart = procName.Substring(prefix.Length);
                    DataTable dtForThisProcedure = kvp.Value;
                    string shtName = "REPORTS";
                    using (XLWorkbook workbook = new XLWorkbook())
                    {
                        IXLWorksheet worksheet = workbook.Worksheets.Add(shtName);
                        if (ColourCoding == "Y")
                        {
                            if (dtForThisProcedure.Columns.Contains("TXN_TIME"))
                            {
                                TimeSpan batch_Time;
                                if (!TryParseBatchTime(batchTime, out batch_Time))
                                {
                                    Console.WriteLine("Invalid batch time format.");
                                    //return;
                                }
                                for (int row = 0; row < dtForThisProcedure.Rows.Count; row++)
                                {
                                    TimeSpan txnTime;
                                    if (TimeSpan.TryParse(dtForThisProcedure.Rows[row]["TXN_TIME"].ToString(), out txnTime))
                                    {
                                        batch_Time = RoundToNearestFiveMinutes(batch_Time);
                                        TimeSpan timeDifference = batch_Time - txnTime;
                                        if (timeDifference.TotalHours > 1)
                                        {
                                            for (int col = 1; col <= dtForThisProcedure.Columns.Count; col++)
                                            {
                                                worksheet.Cell(row + 2, col).Style.Fill.BackgroundColor = XLColor.Red;
                                            }
                                        }
                                        else
                                        {
                                            //Invalid time format in row;
                                        }
                                    }
                                    else
                                    {
                                        //The 'TXN_TIME' column is not present in the DataTable;
                                    }
                                }
                            }
                        }

                        worksheet.Cell(1, 1).InsertTable(dtForThisProcedure);

                        string ReportFileName = extractedPart + " " + FDate + ".xlsx";
                        //string ReportFileName = RptName + " " + FDate + ".xlsx";
                        string filePath = Path.Combine(TxnPath, ReportFileName);
                        if (!Directory.Exists(TxnPath))
                        {
                            Directory.CreateDirectory(TxnPath);
                        }

                        using (MemoryStream myMemoryStream = new MemoryStream())
                        {
                            workbook.SaveAs(myMemoryStream);
                            if (File.Exists(filePath))
                            {
                                File.Delete(filePath);
                            }
                            else
                            {
                                using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
                                {
                                    myMemoryStream.Seek(0, SeekOrigin.Begin);
                                    myMemoryStream.CopyTo(fileStream);
                                }
                            }
                            Msg = "Excel file" + extractedPart + " exported successfully";
                        }
                        RetMsg.Add(Msg);
                        combinedResult = string.Join(Environment.NewLine, RetMsg);
                        TxtWrite(combinedResult);
                        List<Task> tasks = new List<Task>();
                        if (File.Exists(filePath))
                        {

                            Msg = MailsentConfig(TxnType, RptPath, SrcPat, SharedPath, AftersentMailPath, batchTime, Rpt_Name, CycleList, subjectBatch);
                            RetMsg.Add(Msg);
                            combinedResult = string.Join(Environment.NewLine, RetMsg);
                            TxtWrite(combinedResult);
                        }
                    }
                }
                dataTableDictionary.Clear();
            }
            catch (Exception ex)
            {
                Write(ex.Message.ToString());
            }
            return RetMsg;
        }


        public string MailsentConfig(string txnType, string RptPath, string SrcPat, string SharedPath, string AftersentMailPath, string batchTime, string RptName, string CycleList, string subjectBatch)
        {
            List<Task> tasks = new List<Task>();
            string responseFromServer = string.Empty;
            string RetrunRes = "";

            string s = "";
            string ToEmail = "";
            string ccEmail = "";
            string Subject = "";
            string MailBody = "";
            string FromAdd = "";
            string SmtpHost = "";
            string FrmMailPswd = "";
            int SmtpPort = 0;
            string Rpt_Name = "";

            List<string> messages = new List<string>();
            try
            {

                DataTable dtMailLst = GetMailDetails(txnType, RptName);
                if (dtMailLst.Rows.Count > 0)
                {
                    foreach (DataRow dr in dtMailLst.Rows)
                    {
                        ToEmail = dr["TO_MAIL_ADDRESS"].ToString();
                        ccEmail = dr["CC_MAIL_ADDRESS"].ToString();
                        Subject = dr["SUBJECT"].ToString();
                        MailBody = dr["MAILBODY"].ToString();
                        FromAdd = dr["FROM_ADDRESS"].ToString();
                        SmtpHost = dr["SMTP_HOST"].ToString();
                        SmtpPort = Convert.ToInt32(dr["SMTP_PORT"]);
                        FrmMailPswd = dr["SENDER_PASSWORD"].ToString();
                        Rpt_Name = dr["REPORT_NAME"].ToString();

                    }
                }
                //Jeswanth@61523
                //sathish.n@cashlinkglobal.com
                //Sathish@99
                string FolderDate = DateTime.Now.ToString("dd-MMM-yy");
                string SrcPath = Path.Combine(RptPath, FolderDate, txnType);
                //string recipientEmail = "jeswanth@cashlinkglobal.com";
                //string senderEmail = "jeswanth@cashlinkglobal.com";
                //string senderPassword = "Jeswanth@61523";
                //string smtpHost = "mail.cashlinkglobal.com";
                //int smtpPort = 587;
                bool b = false;
                try
                {
                    if (Directory.Exists(SrcPath))
                    {


                        string[] files = Directory.GetFiles(SrcPath);
                        foreach (string file in files)
                        {
                            string subfolderPath = Path.Combine(AftersentMailPath, FolderDate);
                            string TxnPathAftrMailSent = Path.Combine(subfolderPath, txnType);
                            Directory.CreateDirectory(TxnPathAftrMailSent);
                            string fileName = Path.GetFileName(file);
                            string destinationFilePath = Path.Combine(TxnPathAftrMailSent, fileName);

                            if (File.Exists(destinationFilePath))
                            {
                                File.Delete(destinationFilePath);
                                TxtWrite("Existing file deleted successfully.");
                            }

                            FileInfo fileInfo = new FileInfo(file);
                            if (fileInfo.Length > 12 * 1024 * 1024)
                            {

                                string destinationPath = Path.Combine(SharedPath, Path.GetFileName(file));
                                File.Move(file, destinationPath);
                            }
                            else
                            {
                                //batchTime
                                
                                    int retryCount = 3;
                                    int delayMilliseconds = 2000;
                                    bool emailSent = false;
                                    Subject += "Batch Time: " + batchTime + " Cycle: " + CycleList;
                                    for (int attempt = 1; attempt <= retryCount; attempt++)
                                    {
                                        try
                                        {
                                            emailSent = SendEmailWithAttachment(file, ToEmail, FromAdd, FrmMailPswd, SmtpHost, SmtpPort, ccEmail, Subject, MailBody, subjectBatch);

                                            if (emailSent)
                                            {
                                                messages.Add("Mail Sent Successfully" + file);
                                                TxtWrite("Mail Sent Successfully" + file);
                                                File.Move(file, destinationFilePath);
                                                File.Delete(file);
                                                break;
                                            }
                                            else
                                            {
                                                messages.Add("Mail Failed to Send: " + file);
                                                TxtWrite("Mail Failed to Send: " + file);
                                                Thread.Sleep(delayMilliseconds); 
                                            }
                                        }
                                        catch (Exception ex)
                                        {

                                            messages.Add("Error occurred while sending email: " + ex.Message);
                                            TxtWrite("Error occurred while sending email: " + ex.Message);
                                            if (ex.InnerException != null)
                                            {
                                                messages.Add("Inner Exception: " + ex.InnerException.Message);
                                                TxtWrite("Inner Exception: " + ex.InnerException.Message);
                                                Thread.Sleep(delayMilliseconds); 
                                            }                                             
                                        }

                                        //if (!emailSent)
                                        //{
                                        //    if (attempt < retryCount)
                                        //    {
                                        //        messages.Add("Retrying in " + delayMilliseconds / 1000 + " seconds...");
                                        //        TxtWrite("Retrying in " + delayMilliseconds / 1000 + " seconds...");
                                        //        Thread.Sleep(delayMilliseconds); 
                                        //    }
                                        //}
                                    }
                                    if (!emailSent)
                                    {
                                        messages.Add("Mail Failed to Send after " + retryCount + " attempts: " + file);
                                        TxtWrite("Mail Failed to Send after " + retryCount + " attempts: " + file);
                                    }
                               
                                //b = SendEmailWithAttachment(file, recipientEmail, senderEmail, senderPassword, smtpHost, smtpPort);

                            }
                        }
                    }
                    else
                    {
                        messages.Add("Source folder does not exist.");
                        TxtWrite("Source folder does not exist.");
                    }
                }
                catch (Exception ex)
                {
                    messages.Add("An error occurred: " + ex.Message);
                }
                RetrunRes = string.Join("\n", messages);
            }
            catch (Exception ex)
            {
                TxtWrite(ex.Message.ToString());
                TxtWrite(ex.StackTrace.ToString());
            }
            TxtWrite(RetrunRes);
            return RetrunRes;
        }



        public bool SendEmailWithAttachment(string filePath, string ToEmail, string senderEmail, string senderPassword, string smtpHost, int smtpPort, string ccEmail, string Subject, string MailBody, string bodyBatch)
        {
            try
            {
                //string subject = "UPI SUMMARY REPORT";
                //MailMessage mail = new MailMessage(senderEmail, ToEmail);
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(senderEmail);
                mail.Subject = Subject;
                mail.Body = bodyBatch + "<br/><br/>" + MailBody;
                //mail.Body = MailBody;
                mail.IsBodyHtml = true;
                if (!string.IsNullOrEmpty(ToEmail))
                {
                    string[] toEmails = ToEmail.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string to in toEmails)
                    {
                        mail.To.Add(to.Trim());
                    }
                }
                if (!string.IsNullOrEmpty(ccEmail))
                {
                    string[] ccEmails = ccEmail.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string cc in ccEmails)
                    {
                        mail.CC.Add(cc.Trim());
                    }
                }
                if (!string.IsNullOrEmpty(filePath))
                {
                    string[] attachmentPaths = filePath.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string path in attachmentPaths)
                    {
                        if (File.Exists(path))
                        {
                            mail.Attachments.Add(new Attachment(path));
                        }
                        else
                        {
                            TxtWrite("Attachment file not found: " + path);
                        }
                    }
                }
               // SmtpClient client = new SmtpClient();
                using (var client = new SmtpClient(smtpHost))
                {
                    //mail.Attachments.Add(new Attachment(filePath));
                    //client.Host = smtpHost;
                    client.Port = smtpPort;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(senderEmail, senderPassword);
                    client.EnableSsl = true;
                    TxtWrite(senderEmail + "To mail: " + ToEmail + " host:" + smtpHost + " port:" + smtpPort + " password:" + senderPassword + " filepath:" + filePath);

                    try
                    {
                        TxtWrite("Mail trigger Statered");
                        client.Send(mail);
                        TxtWrite("Mail Sent Successfully");
                        return true;
                    }
                    catch (SmtpException smtpEx)
                    {
                        TxtWrite("An SMTP error occurred while sending the email: " + smtpEx.Message);

                        switch (smtpEx.StatusCode)
                        {
                            case SmtpStatusCode.Ok:
                                TxtWrite("SMTP connection successful.");
                                break;

                            case SmtpStatusCode.BadCommandSequence:
                                TxtWrite("Bad command sequence. Check the command syntax.");
                                break;

                            case SmtpStatusCode.ServiceNotAvailable:
                                TxtWrite("The SMTP service is not available. Try again later.");
                                break;

                            case SmtpStatusCode.MailboxBusy:
                                TxtWrite("Mailbox is busy. Try again later.");
                                break;

                            case SmtpStatusCode.MailboxUnavailable:
                                TxtWrite("Mailbox unavailable  mailbox full");
                                break;

                            case SmtpStatusCode.TransactionFailed:
                                TxtWrite("SMTP transaction failed.");
                                break;

                            case SmtpStatusCode.ClientNotPermitted:
                                TxtWrite("Client not permitted: Check authentication details or IP blocking.");
                                break;

                            default:
                                TxtWrite("SMTP Error Status Code: " + smtpEx.StatusCode.ToString());
                                break;
                        }
                        if (smtpEx.InnerException != null)
                        {
                            TxtWrite("Inner Exception: " + smtpEx.InnerException.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        TxtWrite("An error occurred while sending the email: " + ex.Message);
                    }
                    finally
                    {
                        foreach (Attachment attachment in mail.Attachments)
                        {
                            attachment.Dispose();
                        }
                    }
                    return false;
                    //try
                    //{
                    //    client.Send(mail);
                    //    foreach (Attachment attachment in mail.Attachments)
                    //    {
                    //        attachment.Dispose();

                    //    }
                    //    TxtWrite("Mail Sent Successfully");
                    //    return true;
                    //}
                    //catch (Exception ex)
                    //{
                    //    foreach (Attachment attachment in mail.Attachments)
                    //    {
                    //        attachment.Dispose();

                    //    }
                    //    TxtWrite("An error occurred while sending the email: " + ex.Message);
                    //    return false;
                    //}


                }
            }
            catch (Exception ex)
            {
                TxtWrite(ex.Message.ToString());
                TxtWrite(ex.StackTrace.ToString());
                return false;
            }
        }


        public bool SendEmailWithAttachmentt(string filePath, string ToEmail, string senderEmail, string senderPassword, string smtpHost, int smtpPort, string ccEmail, string Subject, string MailBody)
        {
            try
            {
                //string subject = "UPI SUMMARY REPORT";
                //MailMessage mail = new MailMessage(senderEmail, ToEmail);
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(senderEmail);
                mail.Subject = Subject;
                mail.Body = MailBody;
                mail.IsBodyHtml = true;
                if (!string.IsNullOrEmpty(ToEmail))
                {
                    string[] toEmails = ToEmail.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string to in toEmails)
                    {
                        mail.To.Add(to.Trim());
                    }
                }
                if (!string.IsNullOrEmpty(ccEmail))
                {
                    string[] ccEmails = ccEmail.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string cc in ccEmails)
                    {
                        mail.CC.Add(cc.Trim());
                    }
                }
                if (!string.IsNullOrEmpty(filePath))
                {
                    string[] attachmentPaths = filePath.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string path in attachmentPaths)
                    {
                        if (File.Exists(path))
                        {
                            mail.Attachments.Add(new Attachment(path));
                        }
                        else
                        {
                            TxtWrite("Attachment file not found: " + path);
                        }
                    }
                }
                SmtpClient client = new SmtpClient();
                //mail.Attachments.Add(new Attachment(filePath));
                client.Host = smtpHost;
                client.Port = smtpPort;
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(senderEmail, senderPassword);
                client.EnableSsl = true;
                TxtWrite(senderEmail + "To mail: " + ToEmail + " host:" + smtpHost + " port:" + smtpPort + " password:" + senderPassword + " filepath:" + filePath);

                try
                {
                    client.Send(mail);
                    TxtWrite("Mail Sent Successfully");
                    return true;
                }
                catch (SmtpException smtpEx)
                {
                    TxtWrite("An SMTP error occurred while sending the email: " + smtpEx.Message);
                }
                catch (Exception ex)
                {
                    TxtWrite("An error occurred while sending the email: " + ex.Message);
                }
                finally
                {
                    foreach (Attachment attachment in mail.Attachments)
                    {
                        attachment.Dispose();
                    }
                }
                return false;
                //try
                //{
                //    client.Send(mail);
                //    foreach (Attachment attachment in mail.Attachments)
                //    {
                //        attachment.Dispose();

                //    }
                //    TxtWrite("Mail Sent Successfully");
                //    return true;
                //}
                //catch (Exception ex)
                //{
                //    foreach (Attachment attachment in mail.Attachments)
                //    {
                //        attachment.Dispose();

                //    }
                //    TxtWrite("An error occurred while sending the email: " + ex.Message);
                //    return false;
                //}



            }
            catch (Exception ex)
            {
                TxtWrite(ex.Message.ToString());
                TxtWrite(ex.StackTrace.ToString());
                return false;
            }
        }

        //private bool SendEmailWithAttachment(string filePath, string ToEmail, string senderEmail, string senderPassword, string smtpHost, int smtpPort, string ccEmail, string Subject, string MailBody)
        //{
        //    try
        //    {
        //        //string subject = "UPI SUMMARY REPORT";
        //        MailMessage mail = new MailMessage(senderEmail, ToEmail);
        //        mail.Subject = Subject;
        //        mail.Body = MailBody;
        //        mail.IsBodyHtml = true;
        //        SmtpClient client = new SmtpClient();
        //        mail.Attachments.Add(new Attachment(filePath));
        //        client.Host = smtpHost;
        //        client.Port = smtpPort;
        //        client.UseDefaultCredentials = false;
        //        client.Credentials = new NetworkCredential(senderEmail, senderPassword);
        //        client.EnableSsl = true;
        //        TxtWrite(senderEmail + "To mail: " + ToEmail + " host:" + smtpHost + " port:" + smtpPort + " password:" + senderPassword + " filepath:" + filePath);
        //        try
        //        {
        //            client.Send(mail);
        //            foreach (Attachment attachment in mail.Attachments)
        //            {
        //                attachment.Dispose();

        //            }
        //            TxtWrite("Mail Sent Successfully");
        //            return true;
        //        }
        //        catch (Exception ex)
        //        {

        //            TxtWrite("An error occurred while sending the email: " + ex.Message);
        //            return false;
        //        }



        //    }
        //    catch (Exception ex)
        //    {
        //        TxtWrite(ex.Message.ToString());
        //        TxtWrite(ex.StackTrace.ToString());
        //        return false;
        //    }
        //}



        public DataTable GetReportList(string txnTypes)
        {
            //List<string>
            DataTable dt = new DataTable();
            try
            {
                OracleDALAPI DAL = new OracleDALAPI();
                string inClause = string.Join(",", txnTypes.Select(t => "'" + t + "'"));
                String Qry = "";
                Qry = "SELECT * FROM RECON_REPORTS_LIST where TXN_TYPE ='" + txnTypes + "'  AND (ISSUER_ACQUIRER = 'A,I' OR ISSUER_ACQUIRER IS NULL)";
                //IN (" + txnTypes + ")";
                DAL.ReturnDataTable(Qry, CommandType.Text, dt, null);
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return dt;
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


        public void TxtWrite(string messgeText)
        {
            //string filedatee = DateTime.Now.ToString("dd-MMM-yy");
            //string logDate = DateTime.Now.ToString("yyyyMMdd");
            string logDate = DateTime.Now.ToString("dd-MMM-yy");
            RandomGenerator rg = new RandomGenerator();
            string fileName = logDate + "~SRAPIBOT_Reports" + "_" + DateTime.Now.ToString("ddMMyyHHmmss") + ".txt";
            string logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log");
            string logPath = Path.Combine(logDirectory, fileName);
            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }
            using (StreamWriter w = File.AppendText(logPath))
            {
                w.WriteLine("{0} {1} : {2} ", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), messgeText);
                w.Flush();
                w.Close();
            }
        }

        public void Write(string messgeText)
        {
            string Logdate = DateTime.Now.ToString("dd-MM-yyyy");
            //Form1 saveform = new Form1();
            string LogPath = AppDomain.CurrentDomain.BaseDirectory + Logdate + ".txt";
            using (StreamWriter w = File.AppendText(LogPath))
            {
                w.WriteLine("{0} {1} : {2} ", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), messgeText);
                w.Flush();
                w.Close();
            }
        }


    }

    public class ReportProcessList
    {
        public string ReconName { get; set; }

        public string Cyclelist { get; set; }

        public string FileName { get; set; }
    }
}