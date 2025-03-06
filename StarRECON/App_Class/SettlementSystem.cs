using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using ReconDAL;
using System.Data.SqlClient;
using System.Data.OracleClient;
using Recon_Common;
using System.IO;
using System.Xml;

namespace Settlement
{
    public class SettlementSystem
    {
    }

    public class BL_Config_SettlementUploadProcess : ActivityLog
    {
        string Query;
        public BL_Config_SettlementUploadProcess()
        {
            Query = string.Empty;
        }
        public void GridPopulation(GridView gv, string Finid)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Finid = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT FNAME, UPLOADDATE, TOTAL_REC_COUNT, UPLOAD_REC_COUNT, REJECT_REC_COUNT, STATUS FROM RECON_UPLOADINFO WHERE FIN_ID = '" + Finid + "'";
                DataTable dt = new DataTable();
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                gv.DataSource = dt;
                gv.DataBind();
            }
            else
            {
                Finid = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT FNAME, UPLOADDATE, TOTAL_REC_COUNT, UPLOAD_REC_COUNT, REJECT_REC_COUNT, STATUS FROM RECON_UPLOADINFO WHERE FIN_ID = '" + Finid + "'";
                DataTable dt = new DataTable();
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                gv.DataSource = dt;
                gv.DataBind();
            }
        }
        public void GridPopulation1(GridView gv)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT FNAME, UPLOADDATE, TOTAL_REC_COUNT, UPLOAD_REC_COUNT, REJECT_REC_COUNT, STATUS FROM RECON_UPLOADINFO";
                DataTable dt = new DataTable();
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                gv.DataSource = dt;
                gv.DataBind();
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT FNAME, UPLOADDATE, TOTAL_REC_COUNT, UPLOAD_REC_COUNT, REJECT_REC_COUNT, STATUS FROM RECON_UPLOADINFO";
                DataTable dt = new DataTable();
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                gv.DataSource = dt;
                gv.DataBind();
            }
        }
        public SqlDataReader SettlementUploadProcesspopulateFiles(string Finid)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT DISTINCT(ENTITY_ID),FILENAME_FLAG,UPLOAD_ID FROM RECON_UPLOAD_CONFIG WHERE FIN_ID='" + Finid + "'";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Config_SettlementUploadProcess:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_SettlementUploadProcesspopulateFiles(string Finid)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT DISTINCT(ENTITY_ID),FILENAME_FLAG,UPLOAD_ID FROM RECON_UPLOAD_CONFIG WHERE FIN_ID='" + Finid + "'";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Config_SettlementUploadProcess:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public SqlDataReader SettlementUploadProcessButtonUpload(string Finid, string EntityID, string rblUpload)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT FNAME FROM RECON_UPLOADINFO WHERE FIN_ID='" + Finid + "' AND ENTITY_ID='" + EntityID + "' AND FNAME='" + rblUpload + "'";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Config_SettlementUploadProcess:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_SettlementUploadProcessButtonUpload(string Finid, string EntityID, string rblUpload)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT FNAME FROM RECON_UPLOADINFO WHERE FIN_ID='" + Finid + "' AND ENTITY_ID='" + EntityID + "' AND FNAME='" + rblUpload + "'";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Config_SettlementUploadProcess:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public string SettlementUploadProcessUpdateCount(int uploadCnt, int successUploadCnt, int rejectUploadCnt, string FinId, string EntityID, string rblUpload)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                QUERY = "UPDATE RECON_UPLOADINFO SET STATUS='COMPLETE', TOTAL_REC_COUNT = '" + uploadCnt + "', UPLOAD_REC_COUNT='" + successUploadCnt + "', REJECT_REC_COUNT='" + rejectUploadCnt + "' WHERE FIN_ID='" + FinId + "' AND ENTITY_ID = '" + EntityID + "' AND FNAME ='" + rblUpload + "' AND UPLOADDATE = '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'";
                return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                QUERY = "UPDATE RECON_UPLOADINFO SET STATUS='COMPLETE', TOTAL_REC_COUNT = '" + uploadCnt + "', UPLOAD_REC_COUNT='" + successUploadCnt + "', REJECT_REC_COUNT='" + rejectUploadCnt + "' WHERE FIN_ID='" + FinId + "' AND ENTITY_ID = '" + EntityID + "' AND FNAME ='" + rblUpload + "' AND UPLOADDATE = '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'";
                return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
            }
        }
        public SqlDataReader SettlementUploadProcessButtonUpload_TotalRecordCount(string Finid, string EntityID, string rblUpload)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT TOTAL_REC_COUNT FROM RECON_UPLOADINFO WHERE FIN_ID='" + Finid + "' AND ENTITY_ID='" + EntityID + "' AND FNAME='" + rblUpload + "'";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Config_SettlementUploadProcess:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_SettlementUploadProcessButtonUpload_TotalRecordCount(string Finid, string EntityID, string rblUpload)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT TOTAL_REC_COUNT FROM RECON_UPLOADINFO WHERE FIN_ID='" + Finid + "' AND ENTITY_ID='" + EntityID + "' AND FNAME='" + rblUpload + "'";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Config_SettlementUploadProcess:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public string SettlementUploadProcessUpdateCount_Delete(string FinId, string EntityID, string rblUpload)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                QUERY = "DELETE FROM RECON_UPLOADINFO WHERE FIN_ID='" + FinId + "' AND  ENTITY_ID= '" + EntityID + "' AND FNAME='" + rblUpload + "' AND UPLOADDATE='" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'";
                return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                QUERY = "DELETE FROM RECON_UPLOADINFO WHERE FIN_ID='" + FinId + "' AND  ENTITY_ID= '" + EntityID + "' AND FNAME='" + rblUpload + "' AND UPLOADDATE='" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'";
                return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
            }
        }
        public string SettlementUploadProcessUpdateCount_Insert(string FinId, string EntityID, string rblUpload, int uploadRecordCnt)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                QUERY = "INSERT INTO RECON_UPLOADINFO (FIN_ID,ENTITY_ID,FNAME,UPLOADDATE,STATUS,TOTAL_REC_COUNT,UPLOAD_REC_COUNT,REJECT_REC_COUNT) VALUES ('" + FinId + "','" + EntityID + "', '" + rblUpload + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "', 'PARTIAL'," + uploadRecordCnt + ",'0','0')";
                return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                QUERY = "INSERT INTO RECON_UPLOADINFO (FIN_ID,ENTITY_ID,FNAME,UPLOADDATE,STATUS,TOTAL_REC_COUNT,UPLOAD_REC_COUNT,REJECT_REC_COUNT) VALUES ('" + FinId + "','" + EntityID + "', '" + rblUpload + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "', 'PARTIAL'," + uploadRecordCnt + ",'0','0')";
                return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
            }
        }
        public string readFile(string readFilePath)
        {
            string getFileLine = "";
            if (File.Exists(readFilePath) == false)
            {
                return "";
            }
            StreamReader readingFile = new StreamReader(readFilePath);
            getFileLine = readingFile.ReadToEnd();
            readingFile.Close();//CLOSING THE FILE
            if (getFileLine == "")
            {
                return "";
            }
            return getFileLine;
        }
        public string copyFiles(string fName, string sourcePath, string destinationPath)
        {
            //FUNCTION TO MOVE THE FILES FROM THE BROWSER TO THE SERVER     
            string errMsg = string.Empty;
            try
            {
                DirectoryInfo createFolder = new DirectoryInfo(destinationPath);
                if (createFolder.Exists == false)
                {
                    createFolder.Create();
                }
                if (File.Exists(destinationPath + "\\" + fName) == true)
                {
                    File.Delete(destinationPath + "\\" + fName);
                }
                System.IO.File.Copy((sourcePath + "\\" + fName), (destinationPath + "\\" + fName));
                File.Delete(sourcePath + "\\" + fName);
            }
            catch (Exception ex)
            {
                errMsg = ex.Message;
                return errMsg;
            }
            errMsg = "";
            if (errMsg != "")
                errMsg = "TRUE";
            return errMsg;
        }

        //Settlement File Uploaded Process Here
        public SqlDataReader settlementFileUploadFnReader(string tblName, string FinId, string EntityID, DateTime settleDT, string readLineSplit)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT DESCRIPTION FROM " + tblName + " WHERE FIN_ID = '" + FinId + "' AND ENTITY_ID = '" + EntityID + "' AND SETTLE_DATE = '" + settleDT + "' AND DESCRIPTION = '" + readLineSplit + "'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_settlementFileUploadFnReader(string tblName, string FinId, string EntityID, DateTime settleDT, string readLineSplit)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT DESCRIPTION FROM " + tblName + " WHERE FIN_ID = '" + FinId + "' AND ENTITY_ID = '" + EntityID + "' AND SETTLE_DATE = '" + settleDT + "' AND DESCRIPTION = '" + readLineSplit + "'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public string settlementFileUploadFnInsert(string tblName, string msgField, string curLine, string FinId, string EntityID, string settleDT)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                string UserName = HttpContext.Current.Session["UserName"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Msg = string.Empty;
                try
                {
                    //SELECTING FUND TRANSAFER AS NO
                    DAL.BeginTransaction();
                    Query = "INSERT INTO " + tblName + "(FIN_ID,ENTITY_ID,SETTLE_DATE," + msgField + ",TYPE,AMT_CARRYFWD,BATCH_NO)  VALUES ( '" + FinId + "','" + EntityID + "','" + settleDT + "'," + curLine + ",1,'N',0)";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "settlementFileUploadFn Insert Successfully";
                    return Msg;
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
            else
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                string UserName = HttpContext.Current.Session["UserName"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string Msg = string.Empty;
                try
                {
                    //SELECTING FUND TRANSAFER AS NO
                    DAL.BeginTransaction();
                    Query = "INSERT INTO " + tblName + "(FIN_ID,ENTITY_ID,SETTLE_DATE," + msgField + ",TYPE,AMT_CARRYFWD,BATCH_NO)  VALUES ( '" + FinId + "','" + EntityID + "','" + settleDT + "'," + curLine + ",1,'N',0)";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "settlementFileUploadFn Insert Successfully";
                    return Msg;
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
        }
        public string settlementFileUploadFnUpdate(string tblName, string updLine, string readLineSplit, string FinId, string EntityID, string settleDT)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                string UserName = HttpContext.Current.Session["UserName"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Msg = string.Empty;
                try
                {
                    //SELECTING FUND TRANSAFER AS NO
                    DAL.BeginTransaction();
                    Query = "UPDATE " + tblName + " SET " + updLine + " WHERE FIN_ID = '" + FinId + "' AND ENTITY_ID = '" + EntityID + "' AND SETTLE_DATE = '" + settleDT + "' AND DESCRIPTION = '" + readLineSplit[0].ToString() + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "settlementFileUploadFn Update Successfully";
                    return Msg;
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
            else
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                string UserName = HttpContext.Current.Session["UserName"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string Msg = string.Empty;
                try
                {
                    //SELECTING FUND TRANSAFER AS NO
                    DAL.BeginTransaction();
                    Query = "UPDATE " + tblName + " SET " + updLine + " WHERE FIN_ID = '" + FinId + "' AND ENTITY_ID = '" + EntityID + "' AND SETTLE_DATE = '" + settleDT + "' AND DESCRIPTION = '" + readLineSplit[0].ToString() + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "settlementFileUploadFn Update Successfully";
                    return Msg;
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
        }

        //ATMCashUpload
        public SqlDataReader ATMCashUpload(string FinId, string EntityID, string UploadID)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_UPLOAD_CONFIG WHERE FIN_ID='" + FinId + "' AND ENTITY_ID = '" + EntityID + "' AND UPLOAD_ID = '" + UploadID + "'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_ATMCashUpload(string FinId, string EntityID, string UploadID)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_UPLOAD_CONFIG WHERE FIN_ID='" + FinId + "' AND ENTITY_ID = '" + EntityID + "' AND UPLOAD_ID = '" + UploadID + "'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public string ATMCashUploadFnInsert(string tblName, string FileName, string FinId, string EntityID)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                string UserName = HttpContext.Current.Session["UserName"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Msg = string.Empty;
                string insrtLine = "";
                string requiedfld = "";
                try
                {
                    //SELECTING FUND TRANSAFER AS NO
                    DAL.BeginTransaction();
                    //Query = "INSERT INTO " + tblName + "(FIN_ID,ENTITY_ID,SETTLE_DATE," + msgField + ",TYPE,AMT_CARRYFWD,BATCH_NO)  VALUES ( '" + FinId + "','" + EntityID + "','" + settleDT + "'," + curLine + ",1,'N',0)";
                    insrtLine = Convert.ToString("'" + FinId + "','" + EntityID + "'," + insrtLine.Substring(1) + ",SYSDATE,'" + FileName + "'").Trim();
                    requiedfld = Convert.ToString("FIN_ID,ENTITY_ID," + requiedfld.Substring(1) + ",PROCESS_DATE,FILE_NAME").Trim();
                    insrtLine = "INSERT INTO " + tblName + " (" + requiedfld + ") VALUES (" + insrtLine + ")";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "settlementFileUploadFn Insert Successfully";
                    return Msg;
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
            else
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                string UserName = HttpContext.Current.Session["UserName"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string Msg = string.Empty;
                string insrtLine = "";
                string requiedfld = "";
                try
                {
                    //SELECTING FUND TRANSAFER AS NO
                    DAL.BeginTransaction();
                    //Query = "INSERT INTO " + tblName + "(FIN_ID,ENTITY_ID,SETTLE_DATE," + msgField + ",TYPE,AMT_CARRYFWD,BATCH_NO)  VALUES ( '" + FinId + "','" + EntityID + "','" + settleDT + "'," + curLine + ",1,'N',0)";
                    insrtLine = Convert.ToString("'" + FinId + "','" + EntityID + "'," + insrtLine.Substring(1) + ",SYSDATE,'" + FileName + "'").Trim();
                    requiedfld = Convert.ToString("FIN_ID,ENTITY_ID," + requiedfld.Substring(1) + ",PROCESS_DATE,FILE_NAME").Trim();
                    insrtLine = "INSERT INTO " + tblName + " (" + requiedfld + ") VALUES (" + insrtLine + ")";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "settlementFileUploadFn Insert Successfully";
                    return Msg;
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
        }
        public SqlDataReader ATMCashUploadReader(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT FIN_DESC FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_ATMCashUploadReader(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT FIN_DESC FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }

        //VisaSettlementUpload  INTERCHANGE VALUE-TOTAL ISSUER
        //public string VisaSettlementUpload(string Sett_Date, string Txn_Desc, string FinId, string EntityID, string txn_cnt, string debit_amt, string Txn_Type)
        //{
        //    FinId = HttpContext.Current.Session["FinID"].ToString();
        //    string UserName = HttpContext.Current.Session["UserName"].ToString();
        //    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //    string Msg = string.Empty;
        //    string sql_Query = "";
        //    string selectQuery = "";
        //    try
        //    {
        //        DAL.BeginTransaction();
        //        selectQuery = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE FIN_ID = '" + FinId + "' AND ENTITY_ID = '" + EntityID + "' AND SETTLE_DATE = '" + Sett_Date + "' AND UPPER(DESCRIPTION) = UPPER('" + Txn_Desc.Trim() + "') AND TYPE = '" + Txn_Type + "'";
        //        sql_Query = "insert into recon_manual_settlestmnt values('" + FinId + "','" + EntityID + "', '" + Sett_Date + "','" + Txn_Desc.Trim() + "','" + txn_cnt + "','" + debit_amt + "','0','" + Txn_Type + "','N','0','','','','')";
        //        Query = selectQuery + sql_Query;
        //        DAL.ExecuteDML(Query, CommandType.Text);
        //        DAL.CommitTransaction();
        //        Msg = "VisaSettlementUpload Insert Successfully";
        //        return Msg;
        //    }
        //    catch (Exception Ex)
        //    {
        //        DAL.RollbackTransaction();
        //        return Ex.Message.ToString();
        //    }
        //}


        //CashTreeSettlementUpload
        public string CTSU_Fin(string Fin_Name, string FIN_ID)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                FIN_ID = HttpContext.Current.Session["FinID"].ToString();
                string QUERY = string.Empty;
                string Msg = string.Empty;
                try
                {
                    Fin_Name = DAL.ReturnScalar("SELECT FIN_DESC FROM RECON_FINANCIAL WHERE FIN_ID='" + FIN_ID + "'", CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                FIN_ID = HttpContext.Current.Session["FinID"].ToString();
                string QUERY = string.Empty;
                string Msg = string.Empty;
                try
                {
                    Fin_Name = DAL.ReturnScalar("SELECT FIN_DESC FROM RECON_FINANCIAL WHERE FIN_ID='" + FIN_ID + "'", CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
        }
        public string CashTreeSettlementUpload_ManualSettlement(string FinID, string EntID, string settdate, int Acq_Bi_cnt, double Acq_wdl_app_fee_amt, int Acq_wdl_txn_cnt, double Acq_wdl_txn_credit_amt, int Iss_Bi_cnt, double Iss_wdl_app_fee_amt, int Iss_wdl_tran_cnt, double Iss_wdl_tran_amt, double final_settlement)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                FinID = HttpContext.Current.Session["FinID"].ToString();
                try
                {
                    string Msg = string.Empty;
                    DAL.BeginTransaction();
                    Query = "insert into RECON_MANUAL_SETTLESTMNT values('" + FinID + "','" + EntID + "', to_date('" + settdate + "','dd-mm-yy'),'Acquirer BI Declined','" + Acq_Bi_cnt + "','0','0','1','N','0','','','','')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "insert into RECON_MANUAL_SETTLESTMNT values('" + FinID + "','" + EntID + "',to_date('" + settdate + "','dd-mm-yy'),'Acquirer WDL Approved Fee','0','0','" + Acq_wdl_app_fee_amt + "','1','N','0','','','','')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "insert into RECON_MANUAL_SETTLESTMNT values('" + FinID + "','" + EntID + "',to_date('" + settdate + "','dd-mm-yy'),'Acquirer WDL Transaction Amount','" + Acq_wdl_txn_cnt + "','0','" + Acq_wdl_txn_credit_amt + "','1','N','0','','','','')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "insert into RECON_MANUAL_SETTLESTMNT values('" + FinID + "','" + EntID + "',to_date('" + settdate + "','dd-mm-yy'),'Issuer BI Declined','" + Iss_Bi_cnt + "','0','0','1','N','0','','','','')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "insert into RECON_MANUAL_SETTLESTMNT values('" + FinID + "','" + EntID + "',to_date('" + settdate + "','dd-mm-yy'),'Issuer WDL Approved Fee','0','" + Iss_wdl_app_fee_amt + "','0','1','N','0','','','','')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "insert into RECON_MANUAL_SETTLESTMNT values('" + FinID + "','" + EntID + "',to_date('" + settdate + "','dd-mm-yy'),'Issuer WDL Transaction Amount','" + Iss_wdl_tran_cnt + "','" + Iss_wdl_tran_amt + "','0','1','N','0','','','','')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "insert into RECON_SS_FINAL_AMOUNT values('" + FinID + "','" + EntID + "',to_date('" + settdate + "','dd-mm-yy'),'" + final_settlement + "','1')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "File Uploaded";
                    return Msg;
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                FinID = HttpContext.Current.Session["FinID"].ToString();
                try
                {
                    string Msg = string.Empty;
                    DAL.BeginTransaction();
                    Query = "insert into RECON_MANUAL_SETTLESTMNT values('" + FinID + "','" + EntID + "', to_date('" + settdate + "','dd-mm-yy'),'Acquirer BI Declined','" + Acq_Bi_cnt + "','0','0','1','N','0','','','','')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "insert into RECON_MANUAL_SETTLESTMNT values('" + FinID + "','" + EntID + "',to_date('" + settdate + "','dd-mm-yy'),'Acquirer WDL Approved Fee','0','0','" + Acq_wdl_app_fee_amt + "','1','N','0','','','','')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "insert into RECON_MANUAL_SETTLESTMNT values('" + FinID + "','" + EntID + "',to_date('" + settdate + "','dd-mm-yy'),'Acquirer WDL Transaction Amount','" + Acq_wdl_txn_cnt + "','0','" + Acq_wdl_txn_credit_amt + "','1','N','0','','','','')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "insert into RECON_MANUAL_SETTLESTMNT values('" + FinID + "','" + EntID + "',to_date('" + settdate + "','dd-mm-yy'),'Issuer BI Declined','" + Iss_Bi_cnt + "','0','0','1','N','0','','','','')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "insert into RECON_MANUAL_SETTLESTMNT values('" + FinID + "','" + EntID + "',to_date('" + settdate + "','dd-mm-yy'),'Issuer WDL Approved Fee','0','" + Iss_wdl_app_fee_amt + "','0','1','N','0','','','','')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "insert into RECON_MANUAL_SETTLESTMNT values('" + FinID + "','" + EntID + "',to_date('" + settdate + "','dd-mm-yy'),'Issuer WDL Transaction Amount','" + Iss_wdl_tran_cnt + "','" + Iss_wdl_tran_amt + "','0','1','N','0','','','','')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "insert into RECON_SS_FINAL_AMOUNT values('" + FinID + "','" + EntID + "',to_date('" + settdate + "','dd-mm-yy'),'" + final_settlement + "','1')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "File Uploaded";
                    return Msg;
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
        }
    }
    public class BL_Config_SettlementStatementProcess : ActivityLog
    {
        string Query;
        public BL_Config_SettlementStatementProcess()
        {
            Query = string.Empty;
        }

        public SqlDataReader SettlementStatement_PopEntity(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT FIN_ID,FIN_NAME,FIN_DESC FROM RECON_FINANCIAL WHERE FIN_ID = '" + FinId + "'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_SettlementStatement_PopEntity(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT FIN_ID,FIN_NAME,FIN_DESC FROM RECON_FINANCIAL WHERE FIN_ID = '" + FinId + "'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public SqlDataReader SettlementStatement_PopEntity1(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT ENTITY_NAME,ENTITY_ID FROM RECON_ENTITY WHERE FIN_ID='" + FinId + "' AND ENTITY_NAME NOT IN('HOST','NFS')";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_SettlementStatement_PopEntity1(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT ENTITY_NAME,ENTITY_ID FROM RECON_ENTITY WHERE FIN_ID='" + FinId + "' AND ENTITY_NAME NOT IN('HOST','NFS')";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
    }
    public class BL_Config_NetworkDailySettlementStatementProcess : ActivityLog
    {
        string Query;
        public BL_Config_NetworkDailySettlementStatementProcess()
        {
            Query = string.Empty;
        }
        public DataSet NetworkSettStmt_gridPopulate(string FinID, string NETWORK_NAMEName, string SettDate, string SettType)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                string Query = string.Empty;
                FinID = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT SETTLEMENT_DATE,SETTLEMENT_ENTRY_DATE,NETWORK_NAME,SETTLEMENT_DESC AS DESCRIPTION,SETTLEMENT_CODE AS BRANCH_CODE,SETTLEMENT_ACCOUNT AS SETTLE_ACCNO,COUNT,DEBIT,CASE WHEN DEBIT_CURRENCY LIKE '840' THEN 'USD' ELSE 'BIRR' END AS DEBIT_CURRENCY,CREDIT,CASE WHEN CREDIT_CURRENCY LIKE '840' THEN 'USD' ELSE 'BIRR' END AS CREDIT_CURRENCY,GROSS_USD_AMOUNT,GROSS_BIRR_AMOUNT,USD_COVERSION_RATE,ENTRY_USERNAME,ENTRY_USERIP,DEVICE_TYPE FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + FinID + "' AND NETWORK_NAME='" + NETWORK_NAMEName + "' AND SETTLEMENT_DATE='" + SettDate + "' AND DEVICE_TYPE='" + SettType + "'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
            else
            {
                string Query = string.Empty;
                FinID = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT SETTLEMENT_DATE,SETTLEMENT_ENTRY_DATE,NETWORK_NAME,SETTLEMENT_DESC AS DESCRIPTION,SETTLEMENT_CODE AS BRANCH_CODE,SETTLEMENT_ACCOUNT AS SETTLE_ACCNO,COUNT,DEBIT,CASE WHEN DEBIT_CURRENCY LIKE '840' THEN 'USD' ELSE 'BIRR' END AS DEBIT_CURRENCY,CREDIT,CASE WHEN CREDIT_CURRENCY LIKE '840' THEN 'USD' ELSE 'BIRR' END AS CREDIT_CURRENCY,GROSS_USD_AMOUNT,GROSS_BIRR_AMOUNT,USD_COVERSION_RATE,ENTRY_USERNAME,ENTRY_USERIP,DEVICE_TYPE FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + FinID + "' AND NETWORK_NAME='" + NETWORK_NAMEName + "' AND SETTLEMENT_DATE='" + SettDate + "' AND DEVICE_TYPE='" + SettType + "'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
        }
        public DataSet NetworkSettStmt_gridPopulate1(string FinID, string NETWORK_NAMEName, string SettDate, string SettType, string SettEntryDate, string Address)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                string Query = string.Empty;
                FinID = HttpContext.Current.Session["FinID"].ToString();
                string UserName = HttpContext.Current.Session["UserName"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT '" + SettDate + "' AS SETTLEMENT_DATE,'" + SettEntryDate + "' AS SETTLEMENT_ENTRY_DATE,'" + NETWORK_NAMEName + "' AS NETWORK_NAME,DESCRIPTION,BRANCH_CODE,SETTLE_ACCNO,'0' AS COUNT,'0.00' AS DEBIT,CASE WHEN DESCRIPTION LIKE '%USD%' THEN 'USD' ELSE 'BIRR' END  AS DEBIT_CURRENCY,'0.00' AS CREDIT,CASE WHEN DESCRIPTION LIKE '%USD%' THEN 'USD' ELSE 'BIRR' END AS CREDIT_CURRENCY,'' AS GROSS_USD_AMOUNT,'' AS GROSS_BIRR_AMOUNT,'' AS USD_COVERSION_RATE,'" + UserName + "' AS ENTRY_USERNAME,'" + Address + "' AS ENTRY_USERIP,'" + SettType + "' AS DEVICE_TYPE FROM RECON_SETTLE_STATEMENT_ACCNO WHERE FIN_ID='" + FinID + "' AND NETWORK_NAME='" + NETWORK_NAMEName + "' AND DEVICE_TYPE='" + SettType + "' ORDER BY ACCNO_ORDER";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
            else
            {
                string Query = string.Empty;
                FinID = HttpContext.Current.Session["FinID"].ToString();
                string UserName = HttpContext.Current.Session["UserName"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT '" + SettDate + "' AS SETTLEMENT_DATE,'" + SettEntryDate + "' AS SETTLEMENT_ENTRY_DATE,'" + NETWORK_NAMEName + "' AS NETWORK_NAME,DESCRIPTION,BRANCH_CODE,SETTLE_ACCNO,'0' AS COUNT,'0.00' AS DEBIT,CASE WHEN DESCRIPTION LIKE '%USD%' THEN 'USD' ELSE 'BIRR' END  AS DEBIT_CURRENCY,'0.00' AS CREDIT,CASE WHEN DESCRIPTION LIKE '%USD%' THEN 'USD' ELSE 'BIRR' END AS CREDIT_CURRENCY,'' AS GROSS_USD_AMOUNT,'' AS GROSS_BIRR_AMOUNT,'' AS USD_COVERSION_RATE,'" + UserName + "' AS ENTRY_USERNAME,'" + Address + "' AS ENTRY_USERIP,'" + SettType + "' AS DEVICE_TYPE FROM RECON_SETTLE_STATEMENT_ACCNO WHERE FIN_ID='" + FinID + "' AND NETWORK_NAME='" + NETWORK_NAMEName + "' AND DEVICE_TYPE='" + SettType + "' ORDER BY ACCNO_ORDER";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
        }
        public DataSet NetworkSettStmt_ButtonMap(string FinID, string NETWORK_NAMEName, string SettDate, string SettType, string settDesc)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                string Query = string.Empty;
                FinID = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + FinID + "' AND NETWORK_NAME='" + NETWORK_NAMEName + "' AND SETTLEMENT_DATE='" + SettDate + "' AND DEVICE_TYPE='" + SettType + "' AND SETTLEMENT_DESC='" + settDesc + "'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
            else
            {
                string Query = string.Empty;
                FinID = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + FinID + "' AND NETWORK_NAME='" + NETWORK_NAMEName + "' AND SETTLEMENT_DATE='" + SettDate + "' AND DEVICE_TYPE='" + SettType + "' AND SETTLEMENT_DESC='" + settDesc + "'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
        }
        public string NetworkSettStmt_ButtonMapInsert(string value0, string value1, string value2, string value3, string value4, string value5, string value6, string value7, string value8, string value9, string value10, string value11, string value12, string value13, string value14, string value15, string value16, string value17, string value18)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Msg = string.Empty;
                try
                {
                    //SELECTING FUND TRANSAFER AS NO
                    DAL.BeginTransaction();
                    Query = "INSERT INTO RECON_SETTLEMENT_ENTRY (FIN_ID,ENTITY_ID,SETTLEMENT_DATE,SETTLEMENT_ENTRY_DATE,NETWORK_NAME,SETTLEMENT_DESC,SETTLEMENT_CODE,SETTLEMENT_ACCOUNT,COUNT,DEBIT,DEBIT_CURRENCY,CREDIT,CREDIT_CURRENCY,GROSS_USD_AMOUNT,GROSS_BIRR_AMOUNT,USD_COVERSION_RATE,ENTRY_USERNAME,ENTRY_USERIP,DEVICE_TYPE) VALUES ('" + value0 + "','" + value1 + "','" + value2 + "','" + value3 + "','" + value4 + "','" + value5 + "','" + value6 + "','" + value7 + "','" + value8 + "','" + value9 + "','" + value10 + "','" + value11 + "','" + value12 + "','" + value13 + "','" + value14 + "','" + value15 + "','" + value16 + "','" + value17 + "','" + value18 + "')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "settlementFileUploadFn Update Successfully";
                    return Msg;
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string Msg = string.Empty;
                try
                {
                    //SELECTING FUND TRANSAFER AS NO
                    DAL.BeginTransaction();
                    Query = "INSERT INTO RECON_SETTLEMENT_ENTRY (FIN_ID,ENTITY_ID,SETTLEMENT_DATE,SETTLEMENT_ENTRY_DATE,NETWORK_NAME,SETTLEMENT_DESC,SETTLEMENT_CODE,SETTLEMENT_ACCOUNT,COUNT,DEBIT,DEBIT_CURRENCY,CREDIT,CREDIT_CURRENCY,GROSS_USD_AMOUNT,GROSS_BIRR_AMOUNT,USD_COVERSION_RATE,ENTRY_USERNAME,ENTRY_USERIP,DEVICE_TYPE) VALUES ('" + value0 + "','" + value1 + "','" + value2 + "','" + value3 + "','" + value4 + "','" + value5 + "','" + value6 + "','" + value7 + "','" + value8 + "','" + value9 + "','" + value10 + "','" + value11 + "','" + value12 + "','" + value13 + "','" + value14 + "','" + value15 + "','" + value16 + "','" + value17 + "','" + value18 + "')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "settlementFileUploadFn Update Successfully";
                    return Msg;
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
        }
        public string NetworkSettStmt_ButtonMapInsert1(string value0, string value1, string value2, string value3, string value4, string grRow4, string grRow5, string grRow6, string grRow7, string grRow8, string grRow9, string grRow10, string grRow11, string USDAmt, string BIRRAmt, string USDConv, string value16, string value17, string value18)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Msg = string.Empty;
                try
                {
                    //SELECTING FUND TRANSAFER AS NO
                    DAL.BeginTransaction();
                    Query = "INSERT INTO RECON_SETTLEMENT_ENTRY (FIN_ID,ENTITY_ID,SETTLEMENT_DATE,SETTLEMENT_ENTRY_DATE,NETWORK_NAME,SETTLEMENT_DESC,SETTLEMENT_CODE,SETTLEMENT_ACCOUNT,COUNT,DEBIT,DEBIT_CURRENCY,CREDIT,CREDIT_CURRENCY,GROSS_USD_AMOUNT,GROSS_BIRR_AMOUNT,USD_COVERSION_RATE,ENTRY_USERNAME,ENTRY_USERIP,DEVICE_TYPE) VALUES ('" + value0 + "','" + value1 + "','" + value2 + "','" + value3 + "','" + value4 + "','" + grRow4 + "','" + grRow5 + "','" + grRow6 + "','" + grRow7 + "','" + grRow8 + "',CASE WHEN '" + grRow9 + "' LIKE 'USD' THEN '840' ELSE '230' END ,'" + grRow10 + "',CASE WHEN '" + grRow11 + "' LIKE 'USD' THEN '840' ELSE '230' END,'" + USDAmt.Trim() + "','" + BIRRAmt.Trim() + "','" + USDConv.Trim() + "','" + value16 + "','" + value17 + "','" + value18 + "')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "settlementFileUploadFn Update Successfully";
                    return Msg;
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string Msg = string.Empty;
                try
                {
                    //SELECTING FUND TRANSAFER AS NO
                    DAL.BeginTransaction();
                    Query = "INSERT INTO RECON_SETTLEMENT_ENTRY (FIN_ID,ENTITY_ID,SETTLEMENT_DATE,SETTLEMENT_ENTRY_DATE,NETWORK_NAME,SETTLEMENT_DESC,SETTLEMENT_CODE,SETTLEMENT_ACCOUNT,COUNT,DEBIT,DEBIT_CURRENCY,CREDIT,CREDIT_CURRENCY,GROSS_USD_AMOUNT,GROSS_BIRR_AMOUNT,USD_COVERSION_RATE,ENTRY_USERNAME,ENTRY_USERIP,DEVICE_TYPE) VALUES ('" + value0 + "','" + value1 + "','" + value2 + "','" + value3 + "','" + value4 + "','" + grRow4 + "','" + grRow5 + "','" + grRow6 + "','" + grRow7 + "','" + grRow8 + "',CASE WHEN '" + grRow9 + "' LIKE 'USD' THEN '840' ELSE '230' END ,'" + grRow10 + "',CASE WHEN '" + grRow11 + "' LIKE 'USD' THEN '840' ELSE '230' END,'" + USDAmt.Trim() + "','" + BIRRAmt.Trim() + "','" + USDConv.Trim() + "','" + value16 + "','" + value17 + "','" + value18 + "')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "settlementFileUploadFn Update Successfully";
                    return Msg;
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
        }
        public string NetworkSettStmt_ButtonMapUpdate(string FinID, string NETWORK_NAMEName, string settDate, string settType, string SettDesc, string value8, string value9, string value11, string value13, string value14, string value15, string value16, string value17)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                FinID = HttpContext.Current.Session["FinID"].ToString();
                string Msg = string.Empty;
                try
                {
                    //SELECTING FUND TRANSAFER AS NO
                    DAL.BeginTransaction();
                    Query = "UPDATE RECON_SETTLEMENT_ENTRY SET COUNT='" + value8 + "',DEBIT='" + value9 + "',CREDIT='" + value11 + "',GROSS_USD_AMOUNT='" + value13 + "',GROSS_BIRR_AMOUNT='" + value14 + "',USD_COVERSION_RATE='" + value15 + "',ENTRY_USERNAME='" + value16 + "',ENTRY_USERIP='" + value17 + "' WHERE FIN_ID='" + FinID + "' AND NETWORK_NAME='" + NETWORK_NAMEName + "' AND SETTLEMENT_DATE='" + settDate + "' AND DEVICE_TYPE='" + settType + "' AND SETTLEMENT_DESC='" + SettDesc + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "settlementFileUploadFn Update Successfully";
                    return Msg;
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                FinID = HttpContext.Current.Session["FinID"].ToString();
                string Msg = string.Empty;
                try
                {
                    //SELECTING FUND TRANSAFER AS NO
                    DAL.BeginTransaction();
                    Query = "UPDATE RECON_SETTLEMENT_ENTRY SET COUNT='" + value8 + "',DEBIT='" + value9 + "',CREDIT='" + value11 + "',GROSS_USD_AMOUNT='" + value13 + "',GROSS_BIRR_AMOUNT='" + value14 + "',USD_COVERSION_RATE='" + value15 + "',ENTRY_USERNAME='" + value16 + "',ENTRY_USERIP='" + value17 + "' WHERE FIN_ID='" + FinID + "' AND NETWORK_NAME='" + NETWORK_NAMEName + "' AND SETTLEMENT_DATE='" + settDate + "' AND DEVICE_TYPE='" + settType + "' AND SETTLEMENT_DESC='" + SettDesc + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "settlementFileUploadFn Update Successfully";
                    return Msg;
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
        }
    }
    public class BL_Config_SettlementCheckOptionProcess : ActivityLog
    {
        string Query;
        public BL_Config_SettlementCheckOptionProcess()
        {
            Query = string.Empty;
        }
        public SqlDataReader SettlementChkOption_PopFin()
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT FIN_NAME,FIN_ID FROM RECON_FINANCIAL ORDER BY FIN_NAME ASC";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_SettlementChkOption_PopFin()
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT FIN_NAME,FIN_ID FROM RECON_FINANCIAL ORDER BY FIN_NAME ASC";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public SqlDataReader SettlementChkOption_PopEntity(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinId + "'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_SettlementChkOption_PopEntity(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinId + "'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public SqlDataReader SettlementChkOption_ButtonFind(string FinId, string Entity, string SettDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_SS_FINAL_AMOUNT WHERE FIN_ID = '" + FinId + "' AND ENTITY_ID = '" + Entity + "' AND SETTLE_DATE = convert(datetime,'" + SettDate + "',101)";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_SettlementChkOption_ButtonFind(string FinId, string Entity, string SettDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_SS_FINAL_AMOUNT WHERE FIN_ID = '" + FinId + "' AND ENTITY_ID = '" + Entity + "' AND SETTLE_DATE = '" + SettDate + "'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public SqlDataReader findEntityID(string entity_Name, string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT ENTITY_ID FROM RECON_ENTITY WHERE ENTITY_NAME='" + entity_Name + "' AND FIN_ID = '" + FinId.Trim() + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_findEntityID(string entity_Name, string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT ENTITY_ID FROM RECON_ENTITY WHERE ENTITY_NAME='" + entity_Name + "' AND FIN_ID = '" + FinId.Trim() + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
    }
    public class BL_Config_SettlementManualEntryProcess : ActivityLog
    {
        string Query;
        public BL_Config_SettlementManualEntryProcess()
        {
            Query = string.Empty;
        }

        //==========================================================================================
        //=======================Working Condition Source Start Here===============================
        //==========================================================================================
        public SqlDataReader lnkCHBKONUS_Click(string enn_name, string sett_dt, string enn_id, string FinId, string txtCTCBBatchNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            if (enn_name.Trim().ToUpper() != "CASH TREE")
            {
                //Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = '1' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "'";
                Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = 'ICHBK' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "'";
            }
            else
            {
                Query = Query + " AND DC_NO = '" + txtCTCBBatchNo + "'";
            }
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_lnkCHBKONUS_Click(string enn_name, string sett_dt, string enn_id, string FinId, string txtCTCBBatchNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            if (enn_name.Trim().ToUpper() != "CASH TREE")
            {
                //Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = '1' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "'";
                Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = 'ICHBK' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "'";
            }
            else
            {
                Query = Query + " AND DC_NO = '" + txtCTCBBatchNo + "'";
            }
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader lnkCHBKOFFUS_Click(string enn_name, string sett_dt, string enn_id, string FinId, string txtCTCBBatchNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            if (enn_name.Trim().ToUpper() != "CASH TREE")
            {
                //Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = '2' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "'";
                Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = 'CRADJ' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "'";
            }
            else
            {
                Query = Query + " AND DC_NO = '" + txtCTCBBatchNo + "'";
            }
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_lnkCHBKOFFUS_Click(string enn_name, string sett_dt, string enn_id, string FinId, string txtCTCBBatchNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            if (enn_name.Trim().ToUpper() != "CASH TREE")
            {
                //Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = '2' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "'";
                Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = 'CRADJ' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "'";
            }
            else
            {
                Query = Query + " AND DC_NO = '" + txtCTCBBatchNo + "'";
            }
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader lnkDONUS_Click(string enn_name, string sett_dt, string enn_id, string FinId, string txtCTCBBatchNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            if (enn_name.Trim().ToUpper() != "CASH TREE")
            {
                //Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = '4' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTR(CHN,1,6) IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
                Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = 'PREARB' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTRING(CHN,1,6) IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' ) AND ENTITY_ID in  (SELECT ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID = 'F1' AND ENTITY_NAME = 'SWITCH')";
            }
            else
            {
                Query = Query + " AND DC_NO = '" + txtCTCBBatchNo + "'";
            }
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_lnkDONUS_Click(string enn_name, string sett_dt, string enn_id, string FinId, string txtCTCBBatchNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            if (enn_name.Trim().ToUpper() != "CASH TREE")
            {
                //Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = '4' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTR(CHN,1,6) IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
                Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = 'PREARB' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTR(CHN,1,6) IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
            }
            else
            {
                Query = Query + " AND DC_NO = '" + txtCTCBBatchNo + "'";
            }
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader lnkDOFFUS_Click(string enn_name, string sett_dt, string enn_id, string FinId, string txtCTCBBatchNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            if (enn_name.Trim().ToUpper() != "CASH TREE")
            {
                //Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = '4' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTR(CHN,1,6) NOT IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
                Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = 'PREARB' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTRING(CHN,1,6) NOT IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' ) AND ENTITY_ID in  (SELECT ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID = 'F1' AND ENTITY_NAME = 'SWITCH')";
            }
            else
            {
                Query = Query + " AND DC_NO = '" + txtCTCBBatchNo + "'";
            }
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_lnkDOFFUS_Click(string enn_name, string sett_dt, string enn_id, string FinId, string txtCTCBBatchNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            if (enn_name.Trim().ToUpper() != "CASH TREE")
            {
                //Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = '4' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTR(CHN,1,6) NOT IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
                Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = 'PREARB' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTR(CHN,1,6) NOT IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
            }
            else
            {
                Query = Query + " AND DC_NO = '" + txtCTCBBatchNo + "'";
            }
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader lnkCONUS_Click(string enn_name, string sett_dt, string enn_id, string FinId, string txtCTCBBatchNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            if (enn_name.Trim().ToUpper() != "CASH TREE")
            {
                //Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = '3' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTRING(CHN,1,6) IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
                //Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = 'DRADJ' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTRING(CHN,1,6) IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
                Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = 'DRADJ' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTRING(CHN,1,6) IN (SELECT FINTYPE_ID FROM RECON_FINANCIALTYPE WHERE FIN_ID = '" + FinId + "') AND ENTITY_ID in  (SELECT ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID = 'F1' AND ENTITY_NAME = 'SWITCH')";
            }
            else
            {
                Query = Query + " AND DC_NO = '" + txtCTCBBatchNo + "'";
            }
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_lnkCONUS_Click(string enn_name, string sett_dt, string enn_id, string FinId, string txtCTCBBatchNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            if (enn_name.Trim().ToUpper() != "CASH TREE")
            {
                //Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = '3' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTR(CHN,1,6) IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
                Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = 'DRADJ' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTR(CHN,1,6) IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
            }
            else
            {
                Query = Query + " AND DC_NO = '" + txtCTCBBatchNo + "'";
            }
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader lnkCOFFUS_Click(string enn_name, string sett_dt, string enn_id, string FinId, string txtCTCBBatchNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            if (enn_name.Trim().ToUpper() != "CASH TREE")
            {
                //Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = '3' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTR(CHN,1,6) NOT IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
                //Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = 'DRADJ' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTR(CHN,1,6) NOT IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
                Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = 'DRADJ' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTRING(CHN,1,6) NOT IN (SELECT FINTYPE_ID FROM RECON_FINANCIALTYPE WHERE FIN_ID = '" + FinId + "') AND ENTITY_ID in  (SELECT ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID = 'F1' AND ENTITY_NAME = 'SWITCH')";
            }
            else
            {
                Query = Query + " AND DC_NO = '" + txtCTCBBatchNo + "'";
            }
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_lnkCOFFUS_Click(string enn_name, string sett_dt, string enn_id, string FinId, string txtCTCBBatchNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            if (enn_name.Trim().ToUpper() != "CASH TREE")
            {
                //Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = '3' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTR(CHN,1,6) NOT IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
                Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = 'DRADJ' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTR(CHN,1,6) NOT IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
            }
            else
            {
                Query = Query + " AND DC_NO = '" + txtCTCBBatchNo + "'";
            }
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader lnkRONUS_Click(string enn_name, string sett_dt, string enn_id, string FinId, string txtCTCBBatchNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            if (enn_name.Trim().ToUpper() != "CASH TREE")
            {
                //Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = '5' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTR(CHN,1,6) IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
                //Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = 'GF' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTR(CHN,1,6) IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
                Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = 'GF' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTRING(CHN,1,6) IN (SELECT FINTYPE_ID FROM RECON_FINANCIALTYPE WHERE FIN_ID = '" + FinId + "' ) AND ENTITY_ID in  (SELECT ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID = 'F1' AND ENTITY_NAME = 'SWITCH')";
            }
            else
            {
                Query = Query + " AND DC_NO = '" + txtCTCBBatchNo + "'";
            }
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_lnkRONUS_Click(string enn_name, string sett_dt, string enn_id, string FinId, string txtCTCBBatchNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            if (enn_name.Trim().ToUpper() != "CASH TREE")
            {
                //Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = '5' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTR(CHN,1,6) IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
                Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = 'GF' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTR(CHN,1,6) IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
            }
            else
            {
                Query = Query + " AND DC_NO = '" + txtCTCBBatchNo + "'";
            }
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader lnkROFFUS_Click(string enn_name, string sett_dt, string enn_id, string FinId, string txtCTCBBatchNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            if (enn_name.Trim().ToUpper() != "CASH TREE")
            {
                //Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = '5' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTR(CHN,1,6) NOT IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
                //Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = 'GF' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTR(CHN,1,6) NOT IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
                Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = 'GF' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTRING(CHN,1,6) NOT IN (SELECT FINTYPE_ID FROM RECON_FINANCIALTYPE WHERE FIN_ID = '" + FinId + "' ) AND ENTITY_ID in  (SELECT ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID = 'F1' AND ENTITY_NAME = 'SWITCH')";
            }
            else
            {
                Query = Query + " AND DC_NO = '" + txtCTCBBatchNo + "'";
            }
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_lnkROFFUS_Click(string enn_name, string sett_dt, string enn_id, string FinId, string txtCTCBBatchNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            if (enn_name.Trim().ToUpper() != "CASH TREE")
            {
                //Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = '5' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTR(CHN,1,6) NOT IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
                Query = "SELECT DISPUTE_ID,DATE_OF_CLAIM, CHN, ACC_NO,BANK_NAME,NETWORK_NAME,TXN_AMOUNT, DISP_AMT, CLAIM_AMT, TXN_DATE,RAISED_BY,SETTLEMENT_DATE FROM RECON_DISPUTE WHERE DISPUTE_TYPE = 'GF' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND SUBSTR(CHN,1,6) NOT IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
            }
            else
            {
                Query = Query + " AND DC_NO = '" + txtCTCBBatchNo + "'";
            }
            return DAL.ReturnReader(Query, CommandType.Text);
        }

        public SqlDataReader getFeeServiceTax(string tab_Name, string enn_id, string FinId, string transaction_type)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM " + tab_Name.Trim() + " WHERE FIN_ID = '" + FinId + "' AND ENTITY_ID = '" + enn_id.Trim() + "'  AND FEE_CONFIG_TYPE = '" + transaction_type.Trim() + "' AND Upper(trim(RANGENAME)) = 'GENERAL' AND LTRIM(RTRIM(DEVICE)='ATM'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_getFeeServiceTax(string tab_Name, string enn_id, string FinId, string transaction_type)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM " + tab_Name.Trim() + " WHERE FIN_ID = '" + FinId + "' AND ENTITY_ID = '" + enn_id.Trim() + "'  AND FEE_CONFIG_TYPE = '" + transaction_type.Trim() + "' AND Upper(trim(RANGENAME)) = 'GENERAL' AND LTRIM(RTRIM(DEVICE)='ATM'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader CheckStartdate(string Table_Name, string enn_id, string FinId, string sett_dt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT DISTINCT(FEE_DATE) FROM " + Table_Name.Trim() + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND FIN_ID ='" + FinId + "' AND FEE_DATE = convert(datetime,'" + sett_dt.Trim() + "',101)";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_CheckStartdate(string Table_Name, string enn_id, string FinId, string sett_dt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT DISTINCT(FEE_DATE) FROM " + Table_Name.Trim() + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND FIN_ID ='" + FinId + "' AND FEE_DATE = convert(datetime,'" + sett_dt.Trim() + "',101)";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader CheckStartdate_LesserDate(string Table_Name, string enn_id, string FinId, string sett_dt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT DISTINCT(FEE_DATE) FROM " + Table_Name + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID ='" + FinId + "' AND FEE_DATE < convert(date,'" + sett_dt.Trim() + "',103) AND TYPE";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_CheckStartdate_LesserDate(string Table_Name, string enn_id, string FinId, string sett_dt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT DISTINCT(FEE_DATE) FROM " + Table_Name + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID ='" + FinId + "' AND FEE_DATE < convert(date,'" + sett_dt.Trim() + "',103) AND TYPE";
            return DAL.ReturnReader(Query, CommandType.Text);
        }

        public SqlDataReader dispDebitTxt(string enn_id, string FinId, string txtCTCBBatchNo, string sett_dt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE FIN_ID ='" + FinId + "' AND ";
            Query = Query + " ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' ";
            Query = Query + " AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND DESCRIPTION='TOTAL ADJUSTMENT DEBIT AMOUNT' ";
            Query = Query + " AND BATCH_NO <> '" + txtCTCBBatchNo + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_dispDebitTxt(string enn_id, string FinId, string txtCTCBBatchNo, string sett_dt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE FIN_ID ='" + FinId + "' AND ";
            Query = Query + " ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' ";
            Query = Query + " AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND DESCRIPTION='TOTAL ADJUSTMENT DEBIT AMOUNT' ";
            Query = Query + " AND BATCH_NO <> '" + txtCTCBBatchNo + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader dispCreditTxt(string enn_id, string FinId, string txtCTCBBatchNo, string sett_dt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE FIN_ID ='" + FinId.Trim() + "' AND ";
            Query = Query + " ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId.Trim() + "' ";
            Query = Query + " AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND DESCRIPTION='TOTAL ADJUSTMENT CREDIT AMOUNT' ";
            Query = Query + " AND BATCH_NO <> '" + txtCTCBBatchNo + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_dispCreditTxt(string enn_id, string FinId, string txtCTCBBatchNo, string sett_dt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE FIN_ID ='" + FinId.Trim() + "' AND ";
            Query = Query + " ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId.Trim() + "' ";
            Query = Query + " AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND DESCRIPTION='TOTAL ADJUSTMENT CREDIT AMOUNT' ";
            Query = Query + " AND BATCH_NO <> '" + txtCTCBBatchNo + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }

        public string btnReconStatus_Click_Select_sqlQury(string sqlQury, string enn_id, string FinId, string sett_dt, string enn_name)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                sqlQury = "";
                sqlQury = "SELECT case when SUM(AMOUNT_SETTLEMENT) <> null  then SUM(AMOUNT_SETTLEMENT) else 0 end AS TOT_CLAIM_AMT,COUNT(*) AS TOT_COUNT FROM RECON_SWITCH_MATCHED WHERE SW_SETTLED_DATE = convert(datetime,'" + sett_dt.Trim() + "',101) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "'";
                sqlQury = sqlQury + " AND SUBSTR(PROCESS_CODE,1,1) <> '3' AND SW_RESPONSE_CODE IN ('0','00') AND MEM_RESPONSE_CODE IN ('0','00','26','102')";
                return DAL.ExecuteDML(sqlQury, CommandType.Text).ToString();
            }
            else
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                sqlQury = "";
                sqlQury = "SELECT case when SUM(AMOUNT_SETTLEMENT) <> null  then SUM(AMOUNT_SETTLEMENT) else 0 end AS TOT_CLAIM_AMT,COUNT(*) AS TOT_COUNT FROM RECON_SWITCH_MATCHED WHERE SW_SETTLED_DATE = convert(datetime,'" + sett_dt.Trim() + "',101) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "'";
                sqlQury = sqlQury + " AND SUBSTRING(PROCESS_CODE,1,1) <> '3' AND SW_RESPONSE_CODE IN ('0','00') AND MEM_RESPONSE_CODE IN ('0','00','26','102')";
                return DAL.ExecuteDML(sqlQury, CommandType.Text).ToString();
            }
        }
        public string btnReconStatus_Click_Select_sqlQuryIss(string sqlQuryIss, string FinId, string sett_dt, string enn_name, string enn_id)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                sqlQuryIss = "";
                sqlQuryIss = "SELECT case when SUM(AMOUNT_SETTLEMENT) <> null  then SUM(AMOUNT_SETTLEMENT) else 0 end AS TOT_CLAIM_AMT,COUNT(*) AS TOT_COUNT FROM RECON_SWITCH_MATCHED WHERE SW_SETTLED_DATE = convert(datetime,'" + sett_dt.Trim() + "',101) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "'";
                sqlQuryIss = sqlQuryIss + " AND SUBSTR(PROCESS_CODE,1,1) <> '3' AND SW_RESPONSE_CODE IN ('0','00') AND MEM_RESPONSE_CODE IN ('0','00','26','102')";
                sqlQuryIss = sqlQuryIss + " AND SUBSTR(PAN,1,6) IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
                return DAL.ExecuteDML(sqlQuryIss, CommandType.Text).ToString();
            }
            else
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                sqlQuryIss = "";
                sqlQuryIss = "SELECT case when SUM(AMOUNT_SETTLEMENT) <> null  then SUM(AMOUNT_SETTLEMENT) else 0 end AS TOT_CLAIM_AMT,COUNT(*) AS TOT_COUNT FROM RECON_SWITCH_MATCHED WHERE SW_SETTLED_DATE = convert(datetime,'" + sett_dt.Trim() + "',101) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "'";
                sqlQuryIss = sqlQuryIss + " AND SUBSTRING(PROCESS_CODE,1,1) <> '3' AND SW_RESPONSE_CODE IN ('0','00') AND MEM_RESPONSE_CODE IN ('0','00','26','102')";
                sqlQuryIss = sqlQuryIss + " AND SUBSTRING(PAN,1,6) IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' ) AND ENTITY_ID IN (SELECT ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID = 'F1' AND ENTITY_NAME = 'SWITCH')";
                return DAL.ExecuteDML(sqlQuryIss, CommandType.Text).ToString();
            }
        }
        public string btnReconStatus_Click_Select_sqlQuryAcq(string sqlQuryAcq, string FinId, string sett_dt, string enn_name, string enn_id)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                sqlQuryAcq = "";
                sqlQuryAcq = "SELECT case when SUM(AMOUNT_SETTLEMENT) <> null  then SUM(AMOUNT_SETTLEMENT) else 0 end AS TOT_CLAIM_AMT,COUNT(*) AS TOT_COUNT FROM RECON_SWITCH_MATCHED WHERE SW_SETTLED_DATE = convert(datetime,'" + sett_dt.Trim() + "',101) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "'";
                sqlQuryAcq = sqlQuryAcq + " AND SUBSTR(PROCESS_CODE,1,1) <> '3' AND SW_RESPONSE_CODE IN ('0','00') AND MEM_RESPONSE_CODE IN ('0','00','26','102')";
                sqlQuryAcq = sqlQuryAcq + " AND SUBSTR(PAN,1,6) NOT IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME = 'SWITCH')";
                return DAL.ExecuteDML(sqlQuryAcq, CommandType.Text).ToString();
            }
            else
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                sqlQuryAcq = "";
                sqlQuryAcq = "SELECT case when SUM(AMOUNT_SETTLEMENT) <> null  then SUM(AMOUNT_SETTLEMENT) else 0 end AS TOT_CLAIM_AMT,COUNT(*) AS TOT_COUNT FROM RECON_SWITCH_MATCHED WHERE SW_SETTLED_DATE = convert(datetime,'" + sett_dt.Trim() + "',101) AND NETWORK_NAME = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "'";
                sqlQuryAcq = sqlQuryAcq + " AND SUBSTRING(PROCESS_CODE,1,1) <> '3' AND SW_RESPONSE_CODE IN ('0','00') AND MEM_RESPONSE_CODE IN ('0','00','26','102')";
                sqlQuryAcq = sqlQuryAcq + " AND SUBSTRING(PAN,1,6) NOT IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + FinId + "' ) AND ENTITY_ID IN (SELECT ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID = 'F1' AND ENTITY_NAME = 'SWITCH')";
                return DAL.ExecuteDML(sqlQuryAcq, CommandType.Text).ToString();
            }
        }
        public SqlDataReader Exec_Query_fetchAutoReconDispute(string sqlQry, string QrySub, string dispute_type)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = sqlQry + QrySub + dispute_type;
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_Exec_Query_fetchAutoReconDispute(string sqlQry, string QrySub, string dispute_type)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = sqlQry + QrySub + dispute_type;
            return DAL.ReturnReader(Query, CommandType.Text);
        }

        public string txtCTCBBatchNo_TextChanged(string txtCTCBBatchNo, string FinId, string sett_dt, string enn_name, string enn_id)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                QUERY = "";
                QUERY = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + FinId + "' AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
            }
            else
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                QUERY = "";
                QUERY = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + FinId + "' AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
            }
        }
        //GetSumDisputeAmt
        public SqlDataReader GetSumDisputeAmt_DEBIT(string enn_id, string FinId, string sett_dt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + FinId + "'";
            Query = Query + " AND DESCRIPTION='TOTAL ADJUSTMENT DEBIT AMOUNT'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_GetSumDisputeAmt_DEBIT(string enn_id, string FinId, string sett_dt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + FinId + "'";
            Query = Query + " AND DESCRIPTION='TOTAL ADJUSTMENT DEBIT AMOUNT'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader GetSumDisputeAmt_CREBIT(string enn_id, string FinId, string sett_dt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + FinId + "'";
            Query = Query + " AND DESCRIPTION='TOTAL ADJUSTMENT CREDIT AMOUNT'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_GetSumDisputeAmt_CREBIT(string enn_id, string FinId, string sett_dt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + FinId + "'";
            Query = Query + " AND DESCRIPTION='TOTAL ADJUSTMENT CREDIT AMOUNT'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }

        //MisMatchAdjUpdation
        public string MisMatchAdjUpdation(string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblCHBKONUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "',status='MM' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCHBKONUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "',status='MM' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCHBKONUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        public string MisMatchAdjUpdation1(string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblCHBKONUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCHBKONUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCHBKONUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Chargeback off us
        public string MisMatchAdjUpdation_Chargeback_offus(string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblCHBKOFFUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCHBKOFFUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCHBKOFFUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        public string MisMatchAdjUpdation_Chargeback_offus1(string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblCHBKOFFUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCHBKOFFUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCHBKOFFUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Debit on us
        public string MisMatchAdjUpdation_Debit_onus(string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblDONUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblDONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblDONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblDONUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblDONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblDONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblDONUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        public string MisMatchAdjUpdation_Debit_onus1(string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblDONUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblDONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblDONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblDONUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblDONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblDONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblDONUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Debit off us
        public string MisMatchAdjUpdation_Debit_offus(string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblDOFFUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblDOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblDOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblDOFFUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblDOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblDOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblDOFFUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        public string MisMatchAdjUpdation_Debit_offus1(string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblDOFFUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblDOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblDOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblDOFFUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblDOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblDOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblDOFFUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Credit on us
        public string MisMatchAdjUpdation_Credit_onus(string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblCONUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCONUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCONUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        public string MisMatchAdjUpdation_Credit_onus1(string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblCONUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCONUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCONUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Credit off us
        public string MisMatchAdjUpdation_Credit_Offus(string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblCOFFUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCOFFUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCOFFUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        public string MisMatchAdjUpdation_Credit_Offus1(string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblCOFFUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCOFFUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCOFFUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Representment on us
        public string MisMatchAdjUpdation_Represent_onus(string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblRONUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblRONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblRONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblRONUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblRONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblRONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblRONUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        public string MisMatchAdjUpdation_Represent_onus1(string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblRONUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblRONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblRONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblRONUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblRONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblRONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblRONUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Representment off us
        public string MisMatchAdjUpdation_Represent_offus(string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblROFFUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblROFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and DESCRIPTION = '" + lblROFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblROFFUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblROFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and DESCRIPTION = '" + lblROFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblROFFUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        public string MisMatchAdjUpdation_Represent_offus1(string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblROFFUS, string rec_type, string add_type)
        {
            finn_id = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblROFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblROFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblROFFUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblROFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblROFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblROFFUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }

        //cashTreeSettleAmount
        //=========Total WDL Settlement Amount
        public string cashTreeSettleAmount_TotWDL_Settle_Amt_Debit(string Value, string enn_id, string finn_id, string sett_dt, string rec_type, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Total WDL Settlement Amount'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', DEBIT = '" + Value + "', CREDIT = '0' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Total WDL Settlement Amount'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Total WDL Settlement Amount','" + Value.ToString().Trim() + "','0','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Total WDL Settlement Amount'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', DEBIT = '" + Value + "', CREDIT = '0' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Total WDL Settlement Amount'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Total WDL Settlement Amount','" + Value.ToString().Trim() + "','0','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        public string cashTreeSettleAmount_TotWDL_Settle_Amt_Credit(string Value, string enn_id, string finn_id, string sett_dt, string rec_type, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Total WDL Settlement Amount'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', DEBIT = '0', CREDIT = '" + Value.ToString().Trim() + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Total WDL Settlement Amount'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Total WDL Settlement Amount','0','" + Value.ToString().Trim() + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Total WDL Settlement Amount'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', DEBIT = '0', CREDIT = '" + Value.ToString().Trim() + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Total WDL Settlement Amount'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO ) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Total WDL Settlement Amount','0','" + Value.ToString().Trim() + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //=========Total WDL Fee Settlement Amount
        public string cashTreeSettleAmount_TotWDL_FeeSettle_Amt_Debit(string Value, string enn_id, string finn_id, string sett_dt, string rec_type, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Total WDL Fee Settlement Amount'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', DEBIT = '" + Value.ToString().Trim() + "', CREDIT = '0' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Total WDL Fee Settlement Amount'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Total WDL Fee Settlement Amount','" + Value.ToString().Trim() + "','0','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Total WDL Fee Settlement Amount'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', DEBIT = '" + Value.ToString().Trim() + "', CREDIT = '0' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Total WDL Fee Settlement Amount'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Total WDL Fee Settlement Amount','" + Value.ToString().Trim() + "','0','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        public string cashTreeSettleAmount_TotWDL_FeeSettle_Amt_Credit(string Value, string enn_id, string finn_id, string sett_dt, string rec_type, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Total WDL Fee Settlement Amount'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', DEBIT = '0', CREDIT = '" + Value.ToString().Trim() + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Total WDL Fee Settlement Amount'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Total WDL Fee Settlement Amount','0','" + Value.ToString().Trim() + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Total WDL Fee Settlement Amount'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', DEBIT = '0', CREDIT = '" + Value.ToString().Trim() + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Total WDL Fee Settlement Amount'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Total WDL Fee Settlement Amount','0','" + Value.ToString().Trim() + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }

        //CashTreeCTCBNetAdj
        //Total Dispute Amount - Debit
        public string CashTreeCTCBNetAdj_Total_Dispute_Amt_Debit(string txtdispDebit, string enn_id, string finn_id, string sett_dt, string txtCTCBBatchNo, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'TOTAL ADJUSTMENT DEBIT AMOUNT'" + " " + add_type.Trim() + "AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET  BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + txtdispDebit + "', CREDIT = '0' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'TOTAL ADJUSTMENT DEBIT AMOUNT'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'TOTAL ADJUSTMENT DEBIT AMOUNT','0','" + txtdispDebit + "','0','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'TOTAL ADJUSTMENT DEBIT AMOUNT'" + " " + add_type.Trim() + "AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET  BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + txtdispDebit + "', CREDIT = '0' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'TOTAL ADJUSTMENT DEBIT AMOUNT'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'TOTAL ADJUSTMENT DEBIT AMOUNT','0','" + txtdispDebit + "','0','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Total Dispute Amount - Credit
        public string CashTreeCTCBNetAdj_Total_Dispute_Amt_Credit(string txtdispCredit, string enn_id, string finn_id, string sett_dt, string txtCTCBBatchNo, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'TOTAL ADJUSTMENT CREDIT AMOUNT'" + " " + add_type.Trim() + "AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '0', CREDIT = '" + txtdispCredit + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'TOTAL ADJUSTMENT CREDIT AMOUNT'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + finn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'TOTAL ADJUSTMENT CREDIT AMOUNT','0','0','" + txtdispCredit + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'TOTAL ADJUSTMENT CREDIT AMOUNT'" + " " + add_type.Trim() + "AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '0', CREDIT = '" + txtdispCredit + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'TOTAL ADJUSTMENT CREDIT AMOUNT'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + finn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'TOTAL ADJUSTMENT CREDIT AMOUNT','0','0','" + txtdispCredit + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Net Adjustment for each Batch
        public string CashTreeCTCBNetAdj_Net_Adjustmnt_each_Batch(string netAdjDebit, string netAdjCredit, string enn_id, string finn_id, string sett_dt, string txtCTCBBatchNo, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'ADJUSTMENT AMOUNT'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET  BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + netAdjDebit.ToString().Trim() + "', CREDIT = '" + netAdjCredit.ToString().Trim() + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'ADJUSTMENT AMOUNT'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'ADJUSTMENT AMOUNT','0','" + netAdjDebit.ToString().Trim() + "','" + netAdjCredit.ToString().Trim() + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'ADJUSTMENT AMOUNT'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET  BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + netAdjDebit.ToString().Trim() + "', CREDIT = '" + netAdjCredit.ToString().Trim() + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'ADJUSTMENT AMOUNT'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'ADJUSTMENT AMOUNT','0','" + netAdjDebit.ToString().Trim() + "','" + netAdjCredit.ToString().Trim() + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }

        //autoSettle
        //Acquirer WDL Transaction Amount
        public string autoSettle_Acquirer_WDL_Transaction_Amount(string txtRAcqCount, string txtRAcqDAmt, string txtRAcqCAmt, string enn_id, string finn_id, string sett_dt, string lblAcqTotalAmount, string rec_type, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblAcqTotalAmount + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TXNCOUNT = " + txtRAcqCount + ", DEBIT = '" + txtRAcqDAmt + "', CREDIT = '" + txtRAcqCAmt + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblAcqTotalAmount + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblAcqTotalAmount + "','" + txtRAcqCount + "','" + txtRAcqDAmt + "','" + txtRAcqCAmt + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblAcqTotalAmount + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TXNCOUNT = " + txtRAcqCount + ", DEBIT = '" + txtRAcqDAmt + "', CREDIT = '" + txtRAcqCAmt + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblAcqTotalAmount + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblAcqTotalAmount + "','" + txtRAcqCount + "','" + txtRAcqDAmt + "','" + txtRAcqCAmt + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Issuer WDL Transaction Amount
        public string autoSettle_Issuer_WDL_Transaction_Amount(string txtRIssCount, string txtRIssDAmt, string txtRIssCAmt, string enn_id, string finn_id, string sett_dt, string lblIssuerTotalAmount, string rec_type, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIssuerTotalAmount + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TXNCOUNT = " + txtRIssCount + ", DEBIT = '" + txtRIssDAmt + "', CREDIT = '" + txtRIssCAmt + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIssuerTotalAmount + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblIssuerTotalAmount + "','" + txtRIssCount + "','" + txtRIssDAmt + "','" + txtRIssCAmt + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIssuerTotalAmount + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TXNCOUNT = " + txtRIssCount + ", DEBIT = '" + txtRIssDAmt + "', CREDIT = '" + txtRIssCAmt + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIssuerTotalAmount + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblIssuerTotalAmount + "','" + txtRIssCount + "','" + txtRIssDAmt + "','" + txtRIssCAmt + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Final Settlement Amount Payable
        public string autoSettle_Final_Settlement_Amount_Payable(string txtRFinalDAmt, string enn_id, string finn_id, string sett_dt, string lblRTFSA, string rec_type, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblRTFSA + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', DEBIT = '" + txtRFinalDAmt + "', CREDIT = '0' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblRTFSA + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblRTFSA + "','" + txtRFinalDAmt + "','0','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblRTFSA + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', DEBIT = '" + txtRFinalDAmt + "', CREDIT = '0' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblRTFSA + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblRTFSA + "','" + txtRFinalDAmt + "','0','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Final Settlement Amount Receivable
        public string autoSettle_Final_Settlement_Amount_Receivable(string txtRFinalCAmt, string enn_id, string finn_id, string sett_dt, string lblRTFSA, string rec_type, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblRTFSA + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', DEBIT = '0', CREDIT = '" + txtRFinalCAmt + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblRTFSA + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblRTFSA + "','0','" + txtRFinalCAmt + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblRTFSA + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', DEBIT = '0', CREDIT = '" + txtRFinalCAmt + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblRTFSA + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblRTFSA + "','0','" + txtRFinalCAmt + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Final Settlement Amount Other
        public string autoSettle_Final_Settlement_Amount_Other(string enn_id, string finn_id, string sett_dt, string lblFSettleDispAmount, string rec_type, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblFSettleDispAmount + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', DEBIT = '0', CREDIT = '0' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblFSettleDispAmount + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblFSettleDispAmount + "','0','0','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblFSettleDispAmount + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', DEBIT = '0', CREDIT = '0' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblFSettleDispAmount + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblFSettleDispAmount + "','0','0','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Chargeback On-Us
        public string autoSettle_Chargeback_ONUS(string txtCTCBBatchNo, string txtChrgBckOnUs, string txtRDChrgbckOnUsAmount, string txtRCChrgbckOnUsAmount, string enn_id, string finn_id, string sett_dt, string lnkCHBKONUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkCHBKONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TXNCOUNT = " + txtChrgBckOnUs + ", DEBIT = '" + txtRDChrgbckOnUsAmount + "', CREDIT = '" + txtRCChrgbckOnUsAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkCHBKONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lnkCHBKONUS + "','" + txtChrgBckOnUs + "','" + txtRDChrgbckOnUsAmount + "','" + txtRCChrgbckOnUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkCHBKONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TXNCOUNT = " + txtChrgBckOnUs + ", DEBIT = '" + txtRDChrgbckOnUsAmount + "', CREDIT = '" + txtRCChrgbckOnUsAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkCHBKONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lnkCHBKONUS + "','" + txtChrgBckOnUs + "','" + txtRDChrgbckOnUsAmount + "','" + txtRCChrgbckOnUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Chargeback Off-Us
        public string autoSettle_Chargeback_OFFUS(string txtCTCBBatchNo, string txtChrgBckOffUs, string txtRDChrgbckOffUsAmount, string txtRCChrgbckOffUsAmount, string enn_id, string finn_id, string sett_dt, string lnkCHBKOFFUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkCHBKOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TXNCOUNT = " + txtChrgBckOffUs + ", DEBIT = '" + txtRDChrgbckOffUsAmount + "', CREDIT = '" + txtRCChrgbckOffUsAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkCHBKOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lnkCHBKOFFUS + "','" + txtChrgBckOffUs + "','" + txtRDChrgbckOffUsAmount + "','" + txtRCChrgbckOffUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkCHBKOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TXNCOUNT = " + txtChrgBckOffUs + ", DEBIT = '" + txtRDChrgbckOffUsAmount + "', CREDIT = '" + txtRCChrgbckOffUsAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkCHBKOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lnkCHBKOFFUS + "','" + txtChrgBckOffUs + "','" + txtRDChrgbckOffUsAmount + "','" + txtRCChrgbckOffUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Debit Adjusment On-Us
        public string autoSettle_DebitAdj_ONUS(string txtCTCBBatchNo, string txtDebitAdjOnUs, string txtRDDebitAdjOnUsAmount, string txtRCDebitAdjOnUsAmount, string enn_id, string finn_id, string sett_dt, string lnkDONUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkDONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TXNCOUNT = " + txtDebitAdjOnUs + ", DEBIT = '" + txtRDDebitAdjOnUsAmount + "', CREDIT = '" + txtRCDebitAdjOnUsAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkDONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lnkDONUS + "','" + txtDebitAdjOnUs + "','" + txtRDDebitAdjOnUsAmount + "','" + txtRCDebitAdjOnUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkDONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TXNCOUNT = " + txtDebitAdjOnUs + ", DEBIT = '" + txtRDDebitAdjOnUsAmount + "', CREDIT = '" + txtRCDebitAdjOnUsAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkDONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lnkDONUS + "','" + txtDebitAdjOnUs + "','" + txtRDDebitAdjOnUsAmount + "','" + txtRCDebitAdjOnUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Debit Adjusment Off-Us
        public string autoSettle_DebitAdj_OFFUS(string txtCTCBBatchNo, string txtDebitAdjOffUs, string txtRDDebitAdjOffUsAmount, string txtRCDebitAdjOffUsAmount, string enn_id, string finn_id, string sett_dt, string lnkDOFFUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkDOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TXNCOUNT = " + txtDebitAdjOffUs + ", DEBIT = '" + txtRDDebitAdjOffUsAmount + "', CREDIT = '" + txtRCDebitAdjOffUsAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkDOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lnkDOFFUS + "','" + txtDebitAdjOffUs + "','" + txtRDDebitAdjOffUsAmount + "','" + txtRCDebitAdjOffUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkDOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TXNCOUNT = " + txtDebitAdjOffUs + ", DEBIT = '" + txtRDDebitAdjOffUsAmount + "', CREDIT = '" + txtRCDebitAdjOffUsAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkDOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lnkDOFFUS + "','" + txtDebitAdjOffUs + "','" + txtRDDebitAdjOffUsAmount + "','" + txtRCDebitAdjOffUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Credit Adjusment On-Us
        public string autoSettle_CreditAdj_ONUS(string txtCTCBBatchNo, string txtCreditAdjOnUs, string txtRDCreditAdjOnUsAmount, string txtRCCreditAdjOnUsAmount, string enn_id, string finn_id, string sett_dt, string lnkCONUS, string lblCONUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkCONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TXNCOUNT = " + txtCreditAdjOnUs + ", DEBIT = '" + txtRDCreditAdjOnUsAmount + "', CREDIT = '" + txtRCCreditAdjOnUsAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lnkCONUS + "','" + txtCreditAdjOnUs + "','" + txtRDCreditAdjOnUsAmount + "','" + txtRCCreditAdjOnUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkCONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TXNCOUNT = " + txtCreditAdjOnUs + ", DEBIT = '" + txtRDCreditAdjOnUsAmount + "', CREDIT = '" + txtRCCreditAdjOnUsAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lnkCONUS + "','" + txtCreditAdjOnUs + "','" + txtRDCreditAdjOnUsAmount + "','" + txtRCCreditAdjOnUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Credit Adjusment Off-Us
        public string autoSettle_CreditAdj_OFFUS(string txtCTCBBatchNo, string txtCreditAdjOffUs, string txtRDCreditAdjOffUsAmount, string txtRCCreditAdjOffUsAmount, string enn_id, string finn_id, string sett_dt, string lnkCONUS, string lnkCOFFUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkCOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TXNCOUNT = " + txtCreditAdjOffUs + ", DEBIT = '" + txtRDCreditAdjOffUsAmount + "', CREDIT = '" + txtRCCreditAdjOffUsAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkCOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lnkCOFFUS + "','" + txtCreditAdjOffUs + "','" + txtRDCreditAdjOffUsAmount + "','" + txtRCCreditAdjOffUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkCOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TXNCOUNT = " + txtCreditAdjOffUs + ", DEBIT = '" + txtRDCreditAdjOffUsAmount + "', CREDIT = '" + txtRCCreditAdjOffUsAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkCOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lnkCOFFUS + "','" + txtCreditAdjOffUs + "','" + txtRDCreditAdjOffUsAmount + "','" + txtRCCreditAdjOffUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Representment Adjusment On-Us
        public string autoSettle_Represent_ONUS(string txtCTCBBatchNo, string txtReprstAdjOnUs, string txtRDReprstOnUsAmount, string txtRCReprstOnUsAmount, string enn_id, string finn_id, string sett_dt, string lnkRONUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkRONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TXNCOUNT = " + txtReprstAdjOnUs + ", DEBIT = '" + txtRDReprstOnUsAmount + "', CREDIT = '" + txtRCReprstOnUsAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkRONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lnkRONUS + "','" + txtReprstAdjOnUs + "','" + txtRDReprstOnUsAmount + "','" + txtRCReprstOnUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkRONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TXNCOUNT = " + txtReprstAdjOnUs + ", DEBIT = '" + txtRDReprstOnUsAmount + "', CREDIT = '" + txtRCReprstOnUsAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkRONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lnkRONUS + "','" + txtReprstAdjOnUs + "','" + txtRDReprstOnUsAmount + "','" + txtRCReprstOnUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Representment Adjusment Off-Us
        public string autoSettle_Represent_OFFUS(string txtCTCBBatchNo, string txtReprstAdjOffUs, string txtRDReprstOffUsAmount, string txtRCReprstOffUsAmount, string enn_id, string finn_id, string sett_dt, string lnkROFFUS, string rec_type, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkROFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TXNCOUNT = " + txtReprstAdjOffUs + ", DEBIT = '" + txtRDReprstOffUsAmount + "', CREDIT = '" + txtRCReprstOffUsAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkROFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lnkROFFUS + "','" + txtReprstAdjOffUs + "','" + txtRDReprstOffUsAmount + "','" + txtRCReprstOffUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkROFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_AUTO_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TXNCOUNT = " + txtReprstAdjOffUs + ", DEBIT = '" + txtRDReprstOffUsAmount + "', CREDIT = '" + txtRCReprstOffUsAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lnkROFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO ='" + txtCTCBBatchNo + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_AUTO_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lnkROFFUS + "','" + txtReprstAdjOffUs + "','" + txtRDReprstOffUsAmount + "','" + txtRCReprstOffUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }

        public SqlDataReader findEntityID_Backup(string FinId, string entity_Name)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT ENTITY_ID FROM RECON_ENTITY WHERE FIN_ID = '" + FinId + "' AND ENTITY_NAME='" + entity_Name + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader findEntityID(string entity_Name)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT ENTITY_ID FROM RECON_ENTITY WHERE ENTITY_NAME='" + entity_Name + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_findEntityID_Old(string FinId, string entity_Name)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT ENTITY_ID FROM RECON_ENTITY WHERE ENTITY_NAME='" + entity_Name + "' AND FIN_ID = '" + FinId + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_findEntityID(string entity_Name)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT ENTITY_ID FROM RECON_ENTITY WHERE ENTITY_NAME='" + entity_Name + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }

        //==========================================================================================
        //=========================Working Condition Source End Here===============================
        //==========================================================================================

        public SqlDataReader DisputeDebit(string enn_id, string FinId, string txtCTCBBatchNo, string sett_dt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE FIN_ID ='" + FinId + "' AND ";
            Query = Query + " ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' ";
            Query = Query + " AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND DESCRIPTION='TOTAL ADJUSTMENT DEBIT AMOUNT' ";
            Query = Query + " AND BATCH_NO <> '" + txtCTCBBatchNo + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_DisputeDebit(string enn_id, string FinId, string txtCTCBBatchNo, string sett_dt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE FIN_ID ='" + FinId + "' AND ";
            Query = Query + " ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' ";
            Query = Query + " AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND DESCRIPTION='TOTAL ADJUSTMENT DEBIT AMOUNT' ";
            Query = Query + " AND BATCH_NO <> '" + txtCTCBBatchNo + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader DisputeCredit(string enn_id, string FinId, string txtCTCBBatchNo, string sett_dt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE FIN_ID ='" + FinId + "' AND ";
            Query = Query + " ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' ";
            Query = Query + " AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND DESCRIPTION='TOTAL ADJUSTMENT CREDIT AMOUNT' ";
            Query = Query + " AND BATCH_NO <> '" + txtCTCBBatchNo + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_DisputeCredit(string enn_id, string FinId, string txtCTCBBatchNo, string sett_dt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE FIN_ID ='" + FinId + "' AND ";
            Query = Query + " ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' ";
            Query = Query + " AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND DESCRIPTION='TOTAL ADJUSTMENT CREDIT AMOUNT' ";
            Query = Query + " AND BATCH_NO <> '" + txtCTCBBatchNo + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader getBatchDetail(string enn_id, string FinId, string sett_dt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT distinct(BATCH_NO) FROM RECON_MANUAL_SETTLESTMNT WHERE ";
            Query = Query + " ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' ";
            Query = Query + " AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + FinId + "' and BATCH_NO <>0 ORDER BY BATCH_NO";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_getBatchDetail(string enn_id, string FinId, string sett_dt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT distinct(BATCH_NO) FROM RECON_MANUAL_SETTLESTMNT WHERE ";
            Query = Query + " ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' ";
            Query = Query + " AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + FinId + "' and BATCH_NO <>0 ORDER BY BATCH_NO";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader SetbatchNo(string enn_id, string FinId, string sett_dt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT distinct(BATCH_NO) FROM RECON_MANUAL_SETTLESTMNT WHERE ";
            Query = Query + " ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' ";
            Query = Query + " AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + FinId + "' and BATCH_NO <>0 ORDER BY BATCH_NO";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_SetbatchNo(string enn_id, string FinId, string sett_dt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT distinct(BATCH_NO) FROM RECON_MANUAL_SETTLESTMNT WHERE ";
            Query = Query + " ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + FinId + "' ";
            Query = Query + " AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + FinId + "' and BATCH_NO <>0 ORDER BY BATCH_NO";
            return DAL.ReturnReader(Query, CommandType.Text);
        }

        public string Find_VISA(string finn_id, string enn_id, string sett_dt)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    Query = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND TYPE ='1'";
                    return DAL.ReturnScalar(Query, CommandType.Text);
                }
                catch (Exception ex)
                {
                    return ex.Message.ToString();
                }
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                try
                {
                    Query = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND TYPE ='1'";
                    return DAL.ReturnScalar(Query, CommandType.Text);
                }
                catch (Exception ex)
                {
                    return ex.Message.ToString();
                }
            }
        }
        public string Find_VISA1(string finn_id, string enn_id, string sett_dt)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    Query = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND TYPE ='2'";
                    return DAL.ReturnScalar(Query, CommandType.Text);
                }
                catch (Exception ex)
                {
                    return ex.Message.ToString();
                }
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                try
                {
                    Query = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND TYPE ='2'";
                    return DAL.ReturnScalar(Query, CommandType.Text);
                }
                catch (Exception ex)
                {
                    return ex.Message.ToString();
                }
            }
        }
        public string Find_VISA2(string finn_id, string enn_id, string sett_dt)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    finn_id = HttpContext.Current.Session["FinID"].ToString();
                    string Msg = string.Empty;
                    Query = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "'";
                    Msg = "Fetching Manual Settlement Query";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception ex)
                {
                    DAL.RollbackTransaction();
                    return ex.Message.ToString();
                }
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                try
                {
                    finn_id = HttpContext.Current.Session["FinID"].ToString();
                    string Msg = string.Empty;
                    Query = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "'";
                    Msg = "Fetching Manual Settlement Query";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception ex)
                {
                    DAL.RollbackTransaction();
                    return ex.Message.ToString();
                }
            }
        }


        public SqlDataReader Find_CASHTREE(string sqlQry)
        {
            string desc = "";
            desc = " AND DESCRIPTION ='TOTAL ADJUSTMENT DEBIT AMOUNT'";
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = sqlQry + desc;
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_Find_CASHTREE(string sqlQry)
        {
            string desc = "";
            desc = " AND DESCRIPTION ='TOTAL ADJUSTMENT DEBIT AMOUNT'";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = sqlQry + desc;
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader Find_CASHTREE1(string sqlQry)
        {
            string desc = "";
            desc = " AND DESCRIPTION ='TOTAL ADJUSTMENT CREDIT AMOUNT'";
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = sqlQry + desc;
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_Find_CASHTREE1(string sqlQry)
        {
            string desc = "";
            desc = " AND DESCRIPTION ='TOTAL ADJUSTMENT CREDIT AMOUNT'";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = sqlQry + desc;
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader ExecSqlFindCTCBBatchNo(string sqlQry)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = sqlQry;
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_ExecSqlFindCTCBBatchNo(string sqlQry)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = sqlQry;
            return DAL.ReturnReader(Query, CommandType.Text);
        }

        //Button SAVE Start
        //Acquirer BI Approved Fee 
        public string ButtonSave_Acquirer_BI_Approved_Fee(string ChkRecExistance, string rec_type, string txtTAcqBIAF, string txtDAcqBIAF, string txtCAcqBIAF, string enn_id, string finn_id, string sett_dt, string lblABAF, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblABAF + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT = " + txtTAcqBIAF + ", DEBIT = '" + txtDAcqBIAF + "', CREDIT = '" + txtCAcqBIAF + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblABAF + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblABAF + "','" + txtTAcqBIAF + "','" + txtDAcqBIAF + "','" + txtCAcqBIAF + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblABAF + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET  BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT = " + txtTAcqBIAF + ", DEBIT = '" + txtDAcqBIAF + "', CREDIT = '" + txtCAcqBIAF + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblABAF + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblABAF + "','" + txtTAcqBIAF + "','" + txtDAcqBIAF + "','" + txtCAcqBIAF + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Acquirer BI Approved Fee - Service Tax
        public string ButtonSave_Acquirer_BI_Approved_Fee_Service_Tax(string ChkRecExistance, string rec_type, string txtTAcqBIAFS, string txtDAcqBIAFS, string txtCAcqBIAFS, string enn_id, string finn_id, string sett_dt, string lblABAFST, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblABAFST + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTAcqBIAFS + ", DEBIT = '" + txtDAcqBIAFS + "', CREDIT = '" + txtCAcqBIAFS + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblABAFST + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblABAFST + "','" + txtTAcqBIAFS + "','" + txtDAcqBIAFS + "','" + txtCAcqBIAFS + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblABAFST + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTAcqBIAFS + ", DEBIT = '" + txtDAcqBIAFS + "', CREDIT = '" + txtCAcqBIAFS + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblABAFST + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblABAFST + "','" + txtTAcqBIAFS + "','" + txtDAcqBIAFS + "','" + txtCAcqBIAFS + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Acquirer BI Declined
        public string ButtonSave_Acquirer_BI_Declined(string ChkRecExistance, string rec_type, string txtTAcqBIDeclined, string txtDAcqBIDeclined, string txtCAcqBIDeclined, string enn_id, string finn_id, string sett_dt, string lblABD, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblABD + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET  BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTAcqBIDeclined + ", DEBIT = '" + txtDAcqBIDeclined + "', CREDIT = '" + txtCAcqBIDeclined + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblABD + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblABD + "','" + txtTAcqBIDeclined + "','" + txtDAcqBIDeclined + "','" + txtCAcqBIDeclined + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblABD + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTAcqBIDeclined + ", DEBIT = '" + txtDAcqBIDeclined + "', CREDIT = '" + txtCAcqBIDeclined + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblABD + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblABD + "','" + txtTAcqBIDeclined + "','" + txtDAcqBIDeclined + "','" + txtCAcqBIDeclined + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Acquirer WDL Approved Fee
        public string ButtonSave_Acquirer_WDL_Approved_Fee(string ChkRecExistance, string rec_type, string txtTAcqWDLAF, string txtDAcqWDLAF, string txtCAcqWDLAF, string enn_id, string finn_id, string sett_dt, string lblAWAF, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblAWAF + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTAcqWDLAF + ", DEBIT = '" + txtDAcqWDLAF + "', CREDIT = '" + txtCAcqWDLAF + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblAWAF + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblAWAF + "','" + txtTAcqWDLAF + "','" + txtDAcqWDLAF + "','" + txtCAcqWDLAF + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblAWAF + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTAcqWDLAF + ", DEBIT = '" + txtDAcqWDLAF + "', CREDIT = '" + txtCAcqWDLAF + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblAWAF + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblAWAF + "','" + txtTAcqWDLAF + "','" + txtDAcqWDLAF + "','" + txtCAcqWDLAF + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Acquirer WDL Approved Fee - Service Tax
        public string ButtonSave_Acquirer_WDL_Approved_Fee_Service_Tax(string ChkRecExistance, string rec_type, string txtTAcqWDLAFS, string txtDAcqWDLAFS, string txtCAcqWDLAFS, string enn_id, string finn_id, string sett_dt, string lblAWAFST, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblAWAFST + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTAcqWDLAFS + ", DEBIT = '" + txtDAcqWDLAFS + "', CREDIT = '" + txtCAcqWDLAFS + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblAWAFST + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblAWAFST + "','" + txtTAcqWDLAFS + "','" + txtDAcqWDLAFS + "','" + txtCAcqWDLAFS + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblAWAFST + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTAcqWDLAFS + ", DEBIT = '" + txtDAcqWDLAFS + "', CREDIT = '" + txtCAcqWDLAFS + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblAWAFST + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblAWAFST + "','" + txtTAcqWDLAFS + "','" + txtDAcqWDLAFS + "','" + txtCAcqWDLAFS + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Acquirer WDL Declined 
        public string ButtonSave_Acquirer_WDL_Declined(string ChkRecExistance, string rec_type, string txtTAcqWDLDeclined, string txtDAcqWDLDeclined, string txtCAcqWDLDeclined, string enn_id, string finn_id, string sett_dt, string lblAWD, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblAWD + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTAcqWDLDeclined + ", DEBIT = '" + txtDAcqWDLDeclined + "', CREDIT = '" + txtCAcqWDLDeclined + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblAWD + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblAWD + "','" + txtTAcqWDLDeclined + "','" + txtDAcqWDLDeclined + "','" + txtCAcqWDLDeclined + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblAWD + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTAcqWDLDeclined + ", DEBIT = '" + txtDAcqWDLDeclined + "', CREDIT = '" + txtCAcqWDLDeclined + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblAWD + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblAWD + "','" + txtTAcqWDLDeclined + "','" + txtDAcqWDLDeclined + "','" + txtCAcqWDLDeclined + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Acquirer WDL Transaction Amount 
        public string ButtonSave_Acquirer_WDL_Transaction_Amount(string ChkRecExistance, string rec_type, string txtTAcqWDLAmt, string txtDAcqWDLAmt, string txtCAcqWDLAmt, string enn_id, string finn_id, string sett_dt, string lblAWTA, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblAWTA + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTAcqWDLAmt + ", DEBIT = '" + txtDAcqWDLAmt + "', CREDIT = '" + txtCAcqWDLAmt + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblAWTA + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblAWTA + "','" + txtTAcqWDLAmt + "','" + txtDAcqWDLAmt + "','" + txtCAcqWDLAmt + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblAWTA + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTAcqWDLAmt + ", DEBIT = '" + txtDAcqWDLAmt + "', CREDIT = '" + txtCAcqWDLAmt + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblAWTA + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblAWTA + "','" + txtTAcqWDLAmt + "','" + txtDAcqWDLAmt + "','" + txtCAcqWDLAmt + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Issuer BI Approved Fee
        public string ButtonSave_Issuer_BI_Approved_Fee(string ChkRecExistance, string rec_type, string txtTIssBIAF, string txtDIssBIAF, string txtCIssBIAF, string enn_id, string finn_id, string sett_dt, string lblIBAF, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBAF + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssBIAF + ", DEBIT = '" + txtDIssBIAF + "', CREDIT = '" + txtCIssBIAF + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBAF + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIBAF + "','" + txtTIssBIAF + "','" + txtDIssBIAF + "','" + txtCIssBIAF + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBAF + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssBIAF + ", DEBIT = '" + txtDIssBIAF + "', CREDIT = '" + txtCIssBIAF + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBAF + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIBAF + "','" + txtTIssBIAF + "','" + txtDIssBIAF + "','" + txtCIssBIAF + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Issuer BI Approved Fee - Service Tax
        public string ButtonSave_Issuer_BI_Approved_Fee_Service_Tax(string ChkRecExistance, string rec_type, string txtTIssBIAFS, string txtDIssBIAFS, string txtCIssBIAFS, string enn_id, string finn_id, string sett_dt, string lblIBAFST, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBAFST + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssBIAFS + ", DEBIT = '" + txtDIssBIAFS + "', CREDIT = '" + txtCIssBIAFS + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBAFST + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIBAFST + "','" + txtTIssBIAFS + "','" + txtDIssBIAFS + "','" + txtCIssBIAFS + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBAFST + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssBIAFS + ", DEBIT = '" + txtDIssBIAFS + "', CREDIT = '" + txtCIssBIAFS + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBAFST + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIBAFST + "','" + txtTIssBIAFS + "','" + txtDIssBIAFS + "','" + txtCIssBIAFS + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Issuer BI Approved Switching Fee 
        public string ButtonSave_Issuer_BI_Approved_Switching_Fee(string ChkRecExistance, string rec_type, string txtTIssBIASF, string txtDIssBIASF, string txtCIssBIASF, string enn_id, string finn_id, string sett_dt, string lblIBASF, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBASF + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssBIASF + ", DEBIT = '" + txtDIssBIASF + "', CREDIT = '" + txtCIssBIASF + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBASF + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIBASF + "','" + txtTIssBIASF + "','" + txtDIssBIASF + "','" + txtCIssBIASF + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBASF + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssBIASF + ", DEBIT = '" + txtDIssBIASF + "', CREDIT = '" + txtCIssBIASF + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBASF + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIBASF + "','" + txtTIssBIASF + "','" + txtDIssBIASF + "','" + txtCIssBIASF + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Issuer BI Approved Switching Fee - Service Tax
        public string ButtonSave_Issuer_BI_Approved_Switching_Fee_Service_Tax(string ChkRecExistance, string rec_type, string txtTIssBIASFS, string txtDIssBIASFS, string txtCIssBIASFS, string enn_id, string finn_id, string sett_dt, string lblIBASFST, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBASFST + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssBIASFS + ", DEBIT = '" + txtDIssBIASFS + "', CREDIT = '" + txtCIssBIASFS + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBASFST + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIBASFST + "','" + txtTIssBIASFS + "','" + txtDIssBIASFS + "','" + txtCIssBIASFS + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBASFST + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssBIASFS + ", DEBIT = '" + txtDIssBIASFS + "', CREDIT = '" + txtCIssBIASFS + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBASFST + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIBASFST + "','" + txtTIssBIASFS + "','" + txtDIssBIASFS + "','" + txtCIssBIASFS + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Issuer BI Declined 
        public string ButtonSave_Issuer_BI_Declined(string ChkRecExistance, string rec_type, string txtTIssBIDeclined, string txtDIssBIDeclined, string txtCIssBIDeclined, string enn_id, string finn_id, string sett_dt, string lblIBD, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBD + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssBIDeclined + ", DEBIT = '" + txtDIssBIDeclined + "', CREDIT = '" + txtCIssBIDeclined + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBD + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIBD + "','" + txtTIssBIDeclined + "','" + txtDIssBIDeclined + "','" + txtCIssBIDeclined + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBD + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssBIDeclined + ", DEBIT = '" + txtDIssBIDeclined + "', CREDIT = '" + txtCIssBIDeclined + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBD + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIBD + "','" + txtTIssBIDeclined + "','" + txtDIssBIDeclined + "','" + txtCIssBIDeclined + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Issuer BI Declined Switching Fee 
        public string ButtonSave_Issuer_BI_Declined_Switching_Fee_(string ChkRecExistance, string rec_type, string txtTIssBIDeclinedSF, string txtDIssBIDeclinedSF, string txtCIssBIDeclinedSF, string enn_id, string finn_id, string sett_dt, string lblIBDSF, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBDSF + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssBIDeclinedSF + ", DEBIT = '" + txtDIssBIDeclinedSF + "', CREDIT = '" + txtCIssBIDeclinedSF + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBDSF + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIBDSF + "','" + txtTIssBIDeclinedSF + "','" + txtDIssBIDeclinedSF + "','" + txtCIssBIDeclinedSF + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBDSF + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssBIDeclinedSF + ", DEBIT = '" + txtDIssBIDeclinedSF + "', CREDIT = '" + txtCIssBIDeclinedSF + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIBDSF + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIBDSF + "','" + txtTIssBIDeclinedSF + "','" + txtDIssBIDeclinedSF + "','" + txtCIssBIDeclinedSF + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Issuer WDL Approved Fee
        public string ButtonSave_Issuer_WDL_Approved_Fee(string ChkRecExistance, string rec_type, string txtTIssWDLAF, string txtDIssWDLAF, string txtCIssWDLAF, string enn_id, string finn_id, string sett_dt, string lblIWAF, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWAF + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssWDLAF + ", DEBIT = '" + txtDIssWDLAF + "', CREDIT = '" + txtCIssWDLAF + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWAF + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIWAF + "','" + txtTIssWDLAF + "','" + txtDIssWDLAF + "','" + txtCIssWDLAF + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWAF + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssWDLAF + ", DEBIT = '" + txtDIssWDLAF + "', CREDIT = '" + txtCIssWDLAF + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWAF + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIWAF + "','" + txtTIssWDLAF + "','" + txtDIssWDLAF + "','" + txtCIssWDLAF + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Issuer WDL Approved Fee - Service Tax 
        public string ButtonSave_Issuer_WDL_Approved_Fee_Service_Tax(string ChkRecExistance, string rec_type, string txtTIssWDLAFS, string txtDIssWDLAFS, string txtCIssWDLAFS, string enn_id, string finn_id, string sett_dt, string lblIWAFST, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWAFST + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssWDLAFS + ", DEBIT = '" + txtDIssWDLAFS + "', CREDIT = '" + txtCIssWDLAFS + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWAFST + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIWAFST + "','" + txtTIssWDLAFS + "','" + txtDIssWDLAFS + "','" + txtCIssWDLAFS + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWAFST + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssWDLAFS + ", DEBIT = '" + txtDIssWDLAFS + "', CREDIT = '" + txtCIssWDLAFS + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWAFST + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIWAFST + "','" + txtTIssWDLAFS + "','" + txtDIssWDLAFS + "','" + txtCIssWDLAFS + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Issuer WDL Approved Switching Fee    
        public string ButtonSave_Issuer_WDL_Approved_Switching_Fee(string ChkRecExistance, string rec_type, string txtTIssWDLAFSF, string txtDIssWDLAFSF, string txtCIssWDLAFSF, string enn_id, string finn_id, string sett_dt, string lblIWASF, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWASF + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssWDLAFSF + ", DEBIT = '" + txtDIssWDLAFSF + "', CREDIT = '" + txtCIssWDLAFSF + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWASF + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIWASF + "','" + txtTIssWDLAFSF + "','" + txtDIssWDLAFSF + "','" + txtCIssWDLAFSF + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWASF + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssWDLAFSF + ", DEBIT = '" + txtDIssWDLAFSF + "', CREDIT = '" + txtCIssWDLAFSF + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWASF + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIWASF + "','" + txtTIssWDLAFSF + "','" + txtDIssWDLAFSF + "','" + txtCIssWDLAFSF + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Issuer WDL Approved Switching Fee - Service Tax   
        public string ButtonSave_Issuer_WDL_Approved_Switching_Fee_Service_Tax(string ChkRecExistance, string rec_type, string txtTIssWDLAFSFT, string txtDIssWDLAFSFT, string txtCIssWDLAFSFT, string enn_id, string finn_id, string sett_dt, string lblIWASFST, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWASFST + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssWDLAFSFT + ", DEBIT = '" + txtDIssWDLAFSFT + "', CREDIT = '" + txtCIssWDLAFSFT + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWASFST + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIWASFST + "','" + txtTIssWDLAFSFT + "','" + txtDIssWDLAFSFT + "','" + txtCIssWDLAFSFT + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWASFST + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssWDLAFSFT + ", DEBIT = '" + txtDIssWDLAFSFT + "', CREDIT = '" + txtCIssWDLAFSFT + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWASFST + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIWASFST + "','" + txtTIssWDLAFSFT + "','" + txtDIssWDLAFSFT + "','" + txtCIssWDLAFSFT + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Issuer WDL Declined 
        public string ButtonSave_Issuer_WDL_Declined(string ChkRecExistance, string rec_type, string txtTIssWDLDeclined, string txtDIssWDLDeclined, string txtCIssWDLDeclined, string enn_id, string finn_id, string sett_dt, string lblIWD, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWD + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssWDLDeclined + ", DEBIT = '" + txtDIssWDLDeclined + "', CREDIT = '" + txtCIssWDLDeclined + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWD + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIWD + "','" + txtTIssWDLDeclined + "','" + txtDIssWDLDeclined + "','" + txtCIssWDLDeclined + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWD + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssWDLDeclined + ", DEBIT = '" + txtDIssWDLDeclined + "', CREDIT = '" + txtCIssWDLDeclined + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWD + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIWD + "','" + txtTIssWDLDeclined + "','" + txtDIssWDLDeclined + "','" + txtCIssWDLDeclined + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Newly changed this one
        //Issuer WDL Declined Switching Fee
        public string ButtonSave_Update_Issuer_WDL_Declined_Switching_Fee(string ChkRecExistance, string rec_type, string txtTIssWDLDeclinedSF, string txtDIssWDLDeclinedSF, string txtCIssWDLDeclinedSF, string enn_id, string finn_id, string sett_dt, string lblIWDSF, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWDSF + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssWDLDeclinedSF + ", DEBIT = '" + txtDIssWDLDeclinedSF + "', CREDIT = '" + txtCIssWDLDeclinedSF + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWDSF + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIWDSF + "','" + txtTIssWDLDeclinedSF + "','" + txtDIssWDLDeclinedSF + "','" + txtDIssWDLDeclinedSF + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWDSF + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssWDLDeclinedSF + ", DEBIT = '" + txtDIssWDLDeclinedSF + "', CREDIT = '" + txtCIssWDLDeclinedSF + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWDSF + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIWDSF + "','" + txtTIssWDLDeclinedSF + "','" + txtDIssWDLDeclinedSF + "','" + txtDIssWDLDeclinedSF + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Issuer WDL Transaction Amount
        public string ButtonSave_Update_Issuer_WDL_Transaction_Amount(string ChkRecExistance, string rec_type, string txtTIssWDLAmt, string txtDIssWDLAmt, string txtCIssWDLAmt, string enn_id, string finn_id, string sett_dt, string lblIWTA, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWTA + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssWDLAmt + ", DEBIT = '" + txtDIssWDLAmt + "', CREDIT = '" + txtCIssWDLAmt + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWTA + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIWTA + "','" + txtTIssWDLAmt + "','" + txtDIssWDLAmt + "','" + txtCIssWDLAmt + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWTA + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,TXNCOUNT  = " + txtTIssWDLAmt + ", DEBIT = '" + txtDIssWDLAmt + "', CREDIT = '" + txtCIssWDLAmt + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIWTA + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIWTA + "','" + txtTIssWDLAmt + "','" + txtDIssWDLAmt + "','" + txtCIssWDLAmt + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Settlement Charges 
        public string ButtonSave_Update_Issuer_Settlement_Charges(string ChkRecExistance, string rec_type, string txtDSettlechrg, string txtCSettlechrg, string enn_id, string finn_id, string sett_dt, string lblSC, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblSC + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,DEBIT = '" + txtDSettlechrg + "', CREDIT = '" + txtCSettlechrg + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = '" + lblSC + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblSC + "','" + txtDSettlechrg + "','" + txtCSettlechrg + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblSC + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,DEBIT = '" + txtDSettlechrg + "', CREDIT = '" + txtCSettlechrg + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = '" + lblSC + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblSC + "','" + txtDSettlechrg + "','" + txtCSettlechrg + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Issuer/Acquirer Sub Totals        
        public string ButtonSave_Update_ACQISS_Sub_Totals(string ChkRecExistance, string rec_type, string txtDSubTotal, string txtCSubTotal, string enn_id, string finn_id, string sett_dt, string lblIAST, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIAST + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,DEBIT = '" + txtDSubTotal + "', CREDIT = '" + txtCSubTotal + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIAST + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIAST + "','" + txtDSubTotal + "','" + txtCSubTotal + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIAST + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,DEBIT = '" + txtDSubTotal + "', CREDIT = '" + txtCSubTotal + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblIAST + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblIAST + "','" + txtDSubTotal + "','" + txtCSubTotal + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Settlement Amount
        public string ButtonSave_Update_ACQISS_Settlement_Amount(string ChkRecExistance, string rec_type, string txtDSettleAmount, string txtCSettleAmount, string enn_id, string finn_id, string sett_dt, string lblSA, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblSA + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,DEBIT = '" + txtDSettleAmount + "', CREDIT = '" + txtCSettleAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblSA + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblSA + "','" + txtDSettleAmount + "','" + txtCSettleAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblSA + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,DEBIT = '" + txtDSettleAmount + "', CREDIT = '" + txtCSettleAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblSA + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblSA + "','" + txtDSettleAmount + "','" + txtCSettleAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Net Adjusted Amount
        public string ButtonSave_Net_Adjusted_Amount(string ChkRecExistance, string rec_type, string txtDAdjAmount, string txtCAdjAmount, string enn_id, string finn_id, string sett_dt, string lblNAA, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblNAA + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,DEBIT = '" + txtDAdjAmount + "', CREDIT = '" + txtCAdjAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblNAA + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblNAA + "','" + txtDAdjAmount + "','" + txtCAdjAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblNAA + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,DEBIT = '" + txtDAdjAmount + "', CREDIT = '" + txtCAdjAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblNAA + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblNAA + "','" + txtDAdjAmount + "','" + txtCAdjAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Net Adjusted Fee with Tax
        public string ButtonSave_Net_Adjusted_Fee_with_Tax(string ChkRecExistance, string rec_type, string txtDNAFWT, string txtCNAFWT, string enn_id, string finn_id, string sett_dt, string lblNAFWT, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblNAFWT + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,DEBIT = '" + txtDNAFWT + "', CREDIT = '" + txtCNAFWT + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblNAFWT + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblNAFWT + "','" + txtDNAFWT + "','" + txtCNAFWT + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblNAFWT + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,DEBIT = '" + txtDNAFWT + "', CREDIT = '" + txtCNAFWT + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblNAFWT + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblNAFWT + "','" + txtDNAFWT + "','" + txtCNAFWT + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Net Debit Adjustment Switching Fee with Tax
        public string ButtonSave_Net_Deb_Adjusted_Switching_Fee_with_Tax(string ChkRecExistance, string rec_type, string txtDNetAdjFeeTax, string txtCNetAdjFeeTax, string enn_id, string finn_id, string sett_dt, string lblNDASFWT, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblNDASFWT + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,DEBIT = '" + txtDNetAdjFeeTax + "', CREDIT = '" + txtCNetAdjFeeTax + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblNDASFWT + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblNDASFWT + "','" + txtDNetAdjFeeTax + "','" + txtCNetAdjFeeTax + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblNDASFWT + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,DEBIT = '" + txtDNetAdjFeeTax + "', CREDIT = '" + txtCNetAdjFeeTax + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblNDASFWT + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103), '" + lblNDASFWT + "','" + txtDNetAdjFeeTax + "','" + txtCNetAdjFeeTax + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }

        //Final Settlement Amount
        public string ButtonSave_Final_Settlement_Amount(string ChkRecExistance, string rec_type, string txtDfinalSettleAmount, string txtDAdjAmount, string txtCfinalSettleAmount, string txtCAdjAmount, string enn_id, string finn_id, string sett_dt, string lblFSA, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblFSA + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,DEBIT = '" + Convert.ToDecimal(txtDfinalSettleAmount) + Convert.ToDecimal(txtDAdjAmount) + "', CREDIT = '" + Convert.ToDecimal(txtCfinalSettleAmount) + Convert.ToDecimal(txtCAdjAmount) + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblFSA + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblFSA + "','" + Convert.ToDecimal(txtDfinalSettleAmount) + Convert.ToDecimal(txtDAdjAmount) + "','" + Convert.ToDecimal(txtCfinalSettleAmount) + Convert.ToDecimal(txtCAdjAmount) + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblFSA + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,DEBIT = '" + Convert.ToDecimal(txtDfinalSettleAmount) + Convert.ToDecimal(txtDAdjAmount) + "', CREDIT = '" + Convert.ToDecimal(txtCfinalSettleAmount) + Convert.ToDecimal(txtCAdjAmount) + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblFSA + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblFSA + "','" + Convert.ToDecimal(txtDfinalSettleAmount) + Convert.ToDecimal(txtDAdjAmount) + "','" + Convert.ToDecimal(txtCfinalSettleAmount) + Convert.ToDecimal(txtCAdjAmount) + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        public string ButtonSave_Final_Settlement_Amount1(string ChkRecExistance, string rec_type, string txtDfinalSettleAmount, string txtCfinalSettleAmount, string txtCAdjAmount, string enn_id, string finn_id, string sett_dt, string lblFSA, string add_type, string txtCTCBBatchNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblFSA + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,DEBIT = '" + txtDfinalSettleAmount + "', CREDIT = '" + txtCfinalSettleAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblFSA + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblFSA + "','" + txtDfinalSettleAmount + "','" + txtCfinalSettleAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblFSA + "'" + " " + add_type.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO='" + txtCTCBBatchNo.Trim() + "', TYPE = '" + rec_type.Trim() + "' ,DEBIT = '" + txtDfinalSettleAmount + "', CREDIT = '" + txtCfinalSettleAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblFSA + "'" + " " + add_type.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblFSA + "','" + txtDfinalSettleAmount + "','" + txtCfinalSettleAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Trim() + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }

        //VISA
        //Reimbursement Fees - Total Acquirer
        public string ButtonSave_Reimbursement_Fee_Total_Acq(string rec_type, string txtCTCBBatchNo, string txtVisaDReimburAcquirer, string txtVisaCReimburAcquirer, string enn_id, string finn_id, string sett_dt, string lblRAcq, string Add_Batch, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Reimbursement Fees - " + lblRAcq + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TYPE = '" + rec_type.Trim() + "' ,DEBIT = '" + txtVisaDReimburAcquirer + "', CREDIT = '" + txtVisaCReimburAcquirer + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Reimbursement Fees - " + lblRAcq + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Reimbursement Fees - " + lblRAcq + "','0','" + txtVisaDReimburAcquirer + "','" + txtVisaCReimburAcquirer + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Reimbursement Fees - " + lblRAcq + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TYPE = '" + rec_type.Trim() + "' ,DEBIT = '" + txtVisaDReimburAcquirer + "', CREDIT = '" + txtVisaCReimburAcquirer + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Reimbursement Fees - " + lblRAcq + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Reimbursement Fees - " + lblRAcq + "','0','" + txtVisaDReimburAcquirer + "','" + txtVisaCReimburAcquirer + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Reimbursement Fees - Total Issuer
        public string ButtonSave_Reimbursement_Fee_Total_Iss(string rec_type, string txtCTCBBatchNo, string txtVisaDReimburIssuer, string txtVisaCReimburIssuer, string enn_id, string finn_id, string sett_dt, string lblRIss, string Add_Batch, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Reimbursement Fees - " + lblRIss + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TYPE = '" + rec_type.Trim() + "',DEBIT = '" + txtVisaDReimburIssuer + "', CREDIT = '" + txtVisaCReimburIssuer + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Reimbursement Fees - " + lblRIss + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Reimbursement Fees - " + lblRIss + "','0','" + txtVisaDReimburIssuer + "','" + txtVisaCReimburIssuer + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Reimbursement Fees - " + lblRIss + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TYPE = '" + rec_type.Trim() + "',DEBIT = '" + txtVisaDReimburIssuer + "', CREDIT = '" + txtVisaCReimburIssuer + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Reimbursement Fees - " + lblRIss + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Reimbursement Fees - " + lblRIss + "','0','" + txtVisaDReimburIssuer + "','" + txtVisaCReimburIssuer + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Reimbursement Fees - Total Other
        public string ButtonSave_Reimbursement_Fee_Total_Other(string rec_type, string txtCTCBBatchNo, string txtVisaDReimburOther, string txtVisaCReimburOther, string enn_id, string finn_id, string sett_dt, string lblROther, string Add_Batch, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Reimbursement Fees - " + lblROther + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + txtVisaDReimburOther + "', CREDIT = '" + txtVisaCReimburOther + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Reimbursement Fees - " + lblROther + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Reimbursement Fees - " + lblROther + "','0','" + txtVisaDReimburOther + "','" + txtVisaCReimburOther + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Reimbursement Fees - " + lblROther + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + txtVisaDReimburOther + "', CREDIT = '" + txtVisaCReimburOther + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Reimbursement Fees - " + lblROther + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Reimbursement Fees - " + lblROther + "','0','" + txtVisaDReimburOther + "','" + txtVisaCReimburOther + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Reimbursement Fees - Total Amount
        public string ButtonSave_Reimbursement_Fee_Total_Amount(string rec_type, string txtCTCBBatchNo, string txtTotDReimbAmt, string txtTotCReimbAmt, string enn_id, string finn_id, string sett_dt, string lblRTotal, string Add_Batch, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Reimbursement Fees - " + lblRTotal + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + txtTotDReimbAmt + "', CREDIT = '" + txtTotCReimbAmt + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Reimbursement Fees - " + lblRTotal + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Reimbursement Fees - " + lblRTotal + "','0','" + txtTotDReimbAmt + "','" + txtTotCReimbAmt + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Reimbursement Fees - " + lblRTotal + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + txtTotDReimbAmt + "', CREDIT = '" + txtTotCReimbAmt + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Reimbursement Fees - " + lblRTotal + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Reimbursement Fees - " + lblRTotal + "','0','" + txtTotDReimbAmt + "','" + txtTotCReimbAmt + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Visa Charges - Total Acquirer
        public string ButtonSave_Visa_Charges_Total_Acq(string rec_type, string txtCTCBBatchNo, string txtVisaDVChrgAcquirer, string txtVisaCVChrgAcquirer, string enn_id, string finn_id, string sett_dt, string lblVAcq, string Add_Batch, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Charges - " + lblVAcq + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + txtVisaDVChrgAcquirer + "', CREDIT = '" + txtVisaCVChrgAcquirer + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Charges - " + lblVAcq + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Visa Charges - " + lblVAcq + "','0','" + txtVisaDVChrgAcquirer + "','" + txtVisaCVChrgAcquirer + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Charges - " + lblVAcq + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + txtVisaDVChrgAcquirer + "', CREDIT = '" + txtVisaCVChrgAcquirer + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Charges - " + lblVAcq + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Visa Charges - " + lblVAcq + "','0','" + txtVisaDVChrgAcquirer + "','" + txtVisaCVChrgAcquirer + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Visa Charges - Total Issuer
        public string ButtonSave_Visa_Charges_Total_Iss(string rec_type, string txtCTCBBatchNo, string txtVisaDVChrgIssuer, string txtVisaCVChrgIssuer, string enn_id, string finn_id, string sett_dt, string lblVIss, string Add_Batch, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Charges - " + lblVIss + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + txtVisaDVChrgIssuer + "', CREDIT = '" + txtVisaCVChrgIssuer + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Charges - " + lblVIss + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Visa Charges - " + lblVIss + "','0','" + txtVisaDVChrgIssuer + "','" + txtVisaCVChrgIssuer + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Charges - " + lblVIss + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + txtVisaDVChrgIssuer + "', CREDIT = '" + txtVisaCVChrgIssuer + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Charges - " + lblVIss + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Visa Charges - " + lblVIss + "','0','" + txtVisaDVChrgIssuer + "','" + txtVisaCVChrgIssuer + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Visa Charges - Total Other
        public string ButtonSave_Visa_Charges_Total_Other(string rec_type, string txtCTCBBatchNo, string txtVisaDVChrgOther, string txtVisaCVChrgOther, string enn_id, string finn_id, string sett_dt, string lblVOther, string Add_Batch, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Charges - " + lblVOther + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + txtVisaDVChrgOther + "', CREDIT = '" + txtVisaCVChrgOther + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Charges - " + lblVOther + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Visa Charges - " + lblVOther + "','0','" + txtVisaDVChrgOther + "','" + txtVisaCVChrgOther + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Charges - " + lblVOther + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + txtVisaDVChrgOther + "', CREDIT = '" + txtVisaCVChrgOther + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Charges - " + lblVOther + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Visa Charges - " + lblVOther + "','0','" + txtVisaDVChrgOther + "','" + txtVisaCVChrgOther + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Visa Charges - Total Amount
        public string ButtonSave_Visa_Charges_Total_Amount(string rec_type, string txtCTCBBatchNo, string txtTotDVisaCharge, string txtTotCVisaCharge, string enn_id, string finn_id, string sett_dt, string lblVTotal, string Add_Batch, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Charges - " + lblVTotal + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + txtTotDVisaCharge + "', CREDIT = '" + txtTotCVisaCharge + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Charges - " + lblVTotal + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Visa Charges - " + lblVTotal + "','0','" + txtTotDVisaCharge + "','" + txtTotCVisaCharge + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Charges - " + lblVTotal + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + txtTotDVisaCharge + "', CREDIT = '" + txtTotCVisaCharge + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Charges - " + lblVTotal + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Visa Charges - " + lblVTotal + "','0','" + txtTotDVisaCharge + "','" + txtTotCVisaCharge + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Interchange Value - Total Acquirer
        public string ButtonSave_Interchange_Value_Total_Acq(string rec_type, string txtCTCBBatchNo, string txtVisaCntInterAcquirer, string txtVisaDInterAcquirer, string txtVisaCInterAcquirer, string enn_id, string finn_id, string sett_dt, string lblInterAcq, string Add_Batch, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Interchange Value - " + lblInterAcq + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',TXNCOUNT = '" + txtVisaCntInterAcquirer + "',DEBIT = '" + txtVisaDInterAcquirer + "', CREDIT = '" + txtVisaCInterAcquirer + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Interchange Value - " + lblInterAcq + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Interchange Value - " + lblInterAcq + "','" + txtVisaCntInterAcquirer + "','" + txtVisaDInterAcquirer + "','" + txtVisaCInterAcquirer + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Interchange Value - " + lblInterAcq + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',TXNCOUNT = '" + txtVisaCntInterAcquirer + "',DEBIT = '" + txtVisaDInterAcquirer + "', CREDIT = '" + txtVisaCInterAcquirer + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Interchange Value - " + lblInterAcq + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Interchange Value - " + lblInterAcq + "','" + txtVisaCntInterAcquirer + "','" + txtVisaDInterAcquirer + "','" + txtVisaCInterAcquirer + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Interchange Value - Total Issuer
        public string ButtonSave_Interchange_Value_Total_Iss(string rec_type, string txtCTCBBatchNo, string txtVisaCntInterIssuer, string txtVisaDInterIssuer, string txtVisaCInterIssuer, string enn_id, string finn_id, string sett_dt, string lblInterIss, string Add_Batch, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Interchange Value - " + lblInterIss + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',TXNCOUNT = '" + txtVisaCntInterIssuer + "',DEBIT = '" + txtVisaDInterIssuer + "', CREDIT = '" + txtVisaCInterIssuer + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Interchange Value - " + lblInterIss + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Interchange Value - " + lblInterIss + "','" + txtVisaCntInterIssuer + "','" + txtVisaDInterIssuer + "','" + txtVisaCInterIssuer + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Interchange Value - " + lblInterIss + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',TXNCOUNT = '" + txtVisaCntInterIssuer + "',DEBIT = '" + txtVisaDInterIssuer + "', CREDIT = '" + txtVisaCInterIssuer + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Interchange Value - " + lblInterIss + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Interchange Value - " + lblInterIss + "','" + txtVisaCntInterIssuer + "','" + txtVisaDInterIssuer + "','" + txtVisaCInterIssuer + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Interchange Value - Total Other
        public string ButtonSave_Interchange_Value_Total_Other(string rec_type, string txtCTCBBatchNo, string txtVisaCntInterOther, string txtVisaDInterOther, string txtVisaCInterOther, string enn_id, string finn_id, string sett_dt, string lblInterOther, string Add_Batch, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Interchange Value - " + lblInterOther + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',TXNCOUNT = '" + txtVisaCntInterOther + "',DEBIT = '" + txtVisaDInterOther + "', CREDIT = '" + txtVisaCInterOther + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Interchange Value - " + lblInterOther + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Interchange Value - " + lblInterOther + "','" + txtVisaCntInterOther + "','" + txtVisaDInterOther + "','" + txtVisaCInterOther + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Interchange Value - " + lblInterOther + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',TXNCOUNT = '" + txtVisaCntInterOther + "',DEBIT = '" + txtVisaDInterOther + "', CREDIT = '" + txtVisaCInterOther + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Interchange Value - " + lblInterOther + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Interchange Value - " + lblInterOther + "','" + txtVisaCntInterOther + "','" + txtVisaDInterOther + "','" + txtVisaCInterOther + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Interchange Value - Total Amount
        public string ButtonSave_Interchange_Value_Total_Amount(string rec_type, string txtCTCBBatchNo, string txtVisaCntInterTotal, string txtTotDInterAmt, string txtTotCInterAmt, string enn_id, string finn_id, string sett_dt, string lblInterTotal, string Add_Batch, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Interchange Value - " + lblInterTotal + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',TXNCOUNT = '" + txtVisaCntInterTotal + "',DEBIT = '" + txtTotDInterAmt + "', CREDIT = '" + txtTotCInterAmt + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Interchange Value - " + lblInterTotal + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Interchange Value - " + lblInterTotal + "','" + txtVisaCntInterTotal + "','" + txtTotDInterAmt + "','" + txtTotCInterAmt + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Interchange Value - " + lblInterTotal + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',TXNCOUNT = '" + txtVisaCntInterTotal + "',DEBIT = '" + txtTotDInterAmt + "', CREDIT = '" + txtTotCInterAmt + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Interchange Value - " + lblInterTotal + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Interchange Value - " + lblInterTotal + "','" + txtVisaCntInterTotal + "','" + txtTotDInterAmt + "','" + txtTotCInterAmt + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }

        //=====================================================
        public string ButtonSave_rem_iss_debit(string rec_type, string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblInterTotal, string Add_Batch, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int Value = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Net Settlement'" + " " + add_type.Trim(), CommandType.Text));
                if (Value > 0)
                {
                    if (Value > 0)
                    {
                        Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT ='0', CREDIT = '" + Value + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Net Settlement'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                        return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                    }
                    else
                    {
                        Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Visa Net Settlement','0','0','" + Value + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                        return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                    }
                }
                else
                {
                    if (Value == 0)
                    {
                        Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + Value + "', CREDIT = '0' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Net Settlement'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                        return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                    }
                    else
                    {
                        Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Visa Net Settlement','0','" + Value + "','0','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                        return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                    }
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int Value = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Net Settlement'" + " " + add_type.Trim(), CommandType.Text));
                if (Value > 0)
                {
                    if (Value > 0)
                    {
                        Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT ='0', CREDIT = '" + Value + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Net Settlement'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                        return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                    }
                    else
                    {
                        Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Visa Net Settlement','0','0','" + Value + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                        return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                    }
                }
                else
                {
                    if (Value == 0)
                    {
                        Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + Value + "', CREDIT = '0' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Net Settlement'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                        return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                    }
                    else
                    {
                        Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Visa Net Settlement','0','" + Value + "','0','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                        return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                    }
                }
            }
        }

        //Visa Charges - Total Markup Values
        public string ButtonSave_Visa_Charges_Total_Markup_Values(string rec_type, string txtCTCBBatchNo, string txtVisaDMMarkup, string txtVisaCMMarkup, string enn_id, string finn_id, string sett_dt, string lblVMarkup, string Add_Batch, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Charges - " + lblVMarkup + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + txtVisaDMMarkup + "', CREDIT = '" + txtVisaCMMarkup + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Charges - " + lblVMarkup + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Visa Charges - " + lblVMarkup + "','0','" + txtVisaDMMarkup + "','" + txtVisaCMMarkup + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Charges - " + lblVMarkup + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + txtVisaDMMarkup + "', CREDIT = '" + txtVisaCMMarkup + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Charges - " + lblVMarkup + "'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Visa Charges - " + lblVMarkup + "','0','" + txtVisaDMMarkup + "','" + txtVisaCMMarkup + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        public string ButtonSave_Visa_Charges_Total_Markup_Values1(string rec_type, string txtCTCBBatchNo, string txtDfinalSettleAmount, string txtCfinalSettleAmount, string enn_id, string finn_id, string sett_dt, string lblVMarkup, string Add_Batch, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Net Settlement'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + txtDfinalSettleAmount + "', CREDIT = '" + txtCfinalSettleAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Net Settlement'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Visa Net Settlement','0','" + txtDfinalSettleAmount + "','" + txtCfinalSettleAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Net Settlement'" + " " + add_type.Trim() + " " + Add_Batch.Trim(), CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + txtDfinalSettleAmount + "', CREDIT = '" + txtCfinalSettleAmount + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Net Settlement'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'Visa Net Settlement','0','" + txtDfinalSettleAmount + "','" + txtCfinalSettleAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //VISA_Intl_MisMatchAdj
        public string VISA_Intl_MisMatchAdj_debit_MisMatch_Amt_False(string rec_type, string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblCHBKONUS, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_SETTLE_ADJ_MISMATCH WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND  CONVERT(date,SETTLE_DATE,103) = CONVERT(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "',status='MM' where convert(date,settle_date,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCHBKONUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_SETTLE_ADJ_MISMATCH WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND  CONVERT(date,SETTLE_DATE,103) = CONVERT(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "',status='MM' where convert(date,settle_date,103) = convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCHBKONUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        public string VISA_Intl_MisMatchAdj_debit_MisMatch_Amt_True(string rec_type, string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblCHBKONUS, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where convert(date,settle_date,103) =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCHBKONUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where convert(date,settle_date,103) =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCHBKONUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Chargeback off us
        public string VISA_Intl_MisMatchAdj_Chargeback_OffUs(string rec_type, string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblCHBKOFFUS, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where convert(date,settle_date,103) =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCHBKOFFUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where convert(date,settle_date,103) =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCHBKOFFUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        public string VISA_Intl_MisMatchAdj_Chargeback_OffUs1(string rec_type, string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblCHBKOFFUS, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where convert(date,settle_date,103) =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCHBKOFFUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where convert(date,settle_date,103) =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCHBKOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCHBKOFFUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Debit on us
        public string VISA_Intl_MisMatchAdj_Debit_OnUs(string rec_type, string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblDONUS, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE ,103)= convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblDONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblDONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblDONUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE ,103)= convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblDONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblDONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblDONUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        public string VISA_Intl_MisMatchAdj_Debit_OnUs1(string rec_type, string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblDONUS, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE ,103)= convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblDONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblDONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblDONUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE ,103)= convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblDONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblDONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblDONUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Debit off us
        public string VISA_Intl_MisMatchAdj_Debit_OffUs(string rec_type, string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblDOFFUS, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblDOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblDOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblDOFFUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblDOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblDOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblDOFFUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        public string VISA_Intl_MisMatchAdj_Debit_OffUs1(string rec_type, string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblDOFFUS, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblDOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblDOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblDOFFUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblDOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblDOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblDOFFUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Credit on us
        public string VISA_Intl_MisMatchAdj_Credit_OnUs(string rec_type, string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblCONUS, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCONUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCONUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        public string VISA_Intl_MisMatchAdj_Credit_OnUs1(string rec_type, string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblCONUS, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCONUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCONUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Credit off us
        public string VISA_Intl_MisMatchAdj_Credit_OffUs(string rec_type, string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblCOFFUS, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCOFFUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCOFFUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        public string VISA_Intl_MisMatchAdj_Credit_OffUs1(string rec_type, string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblCOFFUS, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCOFFUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblCOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblCOFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblCOFFUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Representment on us
        public string VISA_Intl_MisMatchAdj_Representment_OnUs(string rec_type, string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblRONUS, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblRONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblRONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblRONUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblRONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblRONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblRONUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        public string VISA_Intl_MisMatchAdj_Representment_OnUs1(string rec_type, string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblRONUS, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblRONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblRONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblRONUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblRONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblRONUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblRONUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //Representment off us
        public string VISA_Intl_MisMatchAdj_Representment_OffUs(string rec_type, string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblROFFUS, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblROFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and DESCRIPTION = '" + lblROFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblROFFUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblROFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='MM' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and DESCRIPTION = '" + lblROFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblROFFUS + "','MM','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        public string VISA_Intl_MisMatchAdj_Representment_OffUs1(string rec_type, string txtCTCBBatchNo, string enn_id, string finn_id, string sett_dt, string lblROFFUS, string add_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblROFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblROFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblROFFUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM Recon_Settle_Adj_MisMatch WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND LTRIM(RTRIM(DESCRIPTION)) = '" + lblROFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "UPDATE Recon_Settle_Adj_MisMatch set BATCH_NO = '" + txtCTCBBatchNo + "', status='M' where settle_date =convert(date,'" + sett_dt.Trim() + "',103) and LTRIM(RTRIM(DESCRIPTION)) = '" + lblROFFUS + "'" + " " + add_type.Trim() + " AND BATCH_NO = '" + txtCTCBBatchNo + "' AND FIN_ID ='" + finn_id.Trim() + "'";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    Query = "INSERT INTO Recon_Settle_Adj_MisMatch VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103) ,'" + lblROFFUS + "','M','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
            }
        }
        //disputeUpdation --- Chargeback On-Us
        public string disputeUpdation_Chargeback_ONUS(string lblCHBKONUS, string txtCTCBBatchNo, string txtTChrgbckOnUsAmount, string txtDChrgbckOnUsAmount, string txtCChrgbckOnUsAmount, string enn_id, string finn_id, string sett_dt, string rec_type, string add_type, string add_Batch)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string Query1 = string.Empty;
                string Query2 = string.Empty;
                string Query3 = string.Empty;
                string QUERY = string.Empty;
                Query = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT ";
                Query1 = Query + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                Query2 = Query1 + "" + add_type.Trim() + " " + add_Batch.Trim();
                QUERY = Query2 + " AND DESCRIPTION = '" + lblCHBKONUS + "'";
                //sql2 = sql2 + " " + add_type.Trim() + " " + Add_Batch.Trim(); ;
                //sql3 = " AND DESCRIPTION = '" + lblCHBKONUS.Text.Trim() + "'";
                //QUERY = Query + Query1 + Query2 + Query3;
                int count = Convert.ToInt32(DAL.ReturnScalar(QUERY, CommandType.Text));
                if (count > 0)
                {
                    Query1 = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTChrgbckOnUsAmount + ", DEBIT = '" + txtDChrgbckOnUsAmount + "', CREDIT = '" + txtCChrgbckOnUsAmount + "'";
                    Query2 = Query1 + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                    QUERY = Query2 + " AND DESCRIPTION = '" + lblCHBKONUS + "'";
                    //QUERY = Query1 + Query2 + Query3;
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
                else
                {
                    QUERY = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblCHBKONUS + "','" + txtTChrgbckOnUsAmount + "','" + txtDChrgbckOnUsAmount + "','" + txtCChrgbckOnUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string Query1 = string.Empty;
                string Query2 = string.Empty;
                string Query3 = string.Empty;
                string QUERY = string.Empty;
                Query = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT ";
                Query1 = Query + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                Query2 = Query1 + "" + add_type.Trim() + " " + add_Batch.Trim();
                QUERY = Query2 + " AND DESCRIPTION = '" + lblCHBKONUS + "'";
                //sql2 = sql2 + " " + add_type.Trim() + " " + Add_Batch.Trim(); ;
                //sql3 = " AND DESCRIPTION = '" + lblCHBKONUS.Text.Trim() + "'";
                //QUERY = Query + Query1 + Query2 + Query3;
                int count = Convert.ToInt32(DAL.ReturnScalar(QUERY, CommandType.Text));
                if (count > 0)
                {
                    Query1 = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTChrgbckOnUsAmount + ", DEBIT = '" + txtDChrgbckOnUsAmount + "', CREDIT = '" + txtCChrgbckOnUsAmount + "'";
                    Query2 = Query1 + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                    QUERY = Query2 + " AND DESCRIPTION = '" + lblCHBKONUS + "'";
                    //QUERY = Query1 + Query2 + Query3;
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
                else
                {
                    QUERY = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblCHBKONUS + "','" + txtTChrgbckOnUsAmount + "','" + txtDChrgbckOnUsAmount + "','" + txtCChrgbckOnUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
            }
            //return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
        }
        //Chargeback Off-Us
        public string disputeUpdation_Chargeback_OFFUS(string lblCHBKOFFUS, string lblCHBKONUS, string txtCTCBBatchNo, string txtTChrgbckOffUsAmount, string txtDChrgbckOffUsAmount, string txtCChrgbckOffUsAmount, string enn_id, string finn_id, string sett_dt, string rec_type, string add_type, string add_Batch)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Query1 = string.Empty;
                string Query2 = string.Empty;
                string Query3 = string.Empty;
                string QUERY = string.Empty;
                Query = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT ";
                Query1 = Query + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "'";
                Query2 = Query1 + "" + add_type.Trim() + " " + add_Batch.Trim();
                QUERY = Query2 + " AND DESCRIPTION = '" + lblCHBKONUS + "'";
                //sql2 = sql2 + " " + add_type.Trim() + " " + Add_Batch.Trim(); ;
                //sql3 = " AND DESCRIPTION = '" + lblCHBKONUS.Text.Trim() + "'";
                //QUERY = Query1 + Query2 + Query3;
                int count = Convert.ToInt32(DAL.ReturnScalar(QUERY, CommandType.Text));
                if (count > 0)
                {
                    Query1 = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTChrgbckOffUsAmount + ", DEBIT = '" + txtDChrgbckOffUsAmount + "', CREDIT = '" + txtCChrgbckOffUsAmount + "'";
                    Query2 = Query1 + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                    QUERY = Query2 + " AND DESCRIPTION = '" + lblCHBKOFFUS + "'";
                    //QUERY = Query1 + Query2 + Query3;
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
                else
                {
                    QUERY = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblCHBKOFFUS + "','" + txtTChrgbckOffUsAmount + "','" + txtDChrgbckOffUsAmount + "','" + txtCChrgbckOffUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string Query1 = string.Empty;
                string Query2 = string.Empty;
                string Query3 = string.Empty;
                string QUERY = string.Empty;
                Query = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT ";
                Query1 = Query + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                Query2 = Query1 + "" + add_type.Trim() + " " + add_Batch.Trim();
                QUERY = Query2 + " AND DESCRIPTION = '" + lblCHBKONUS + "'";
                //sql2 = sql2 + " " + add_type.Trim() + " " + Add_Batch.Trim(); ;
                //sql3 = " AND DESCRIPTION = '" + lblCHBKONUS.Text.Trim() + "'";
                //QUERY = Query1 + Query2 + Query3;
                int count = Convert.ToInt32(DAL.ReturnScalar(QUERY, CommandType.Text));
                if (count > 0)
                {
                    Query1 = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTChrgbckOffUsAmount + ", DEBIT = '" + txtDChrgbckOffUsAmount + "', CREDIT = '" + txtCChrgbckOffUsAmount + "'";
                    Query2 = Query1 + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                    QUERY = Query2 + " AND DESCRIPTION = '" + lblCHBKOFFUS + "'";
                    //QUERY = Query1 + Query2 + Query3;
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
                else
                {
                    QUERY = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblCHBKOFFUS + "','" + txtTChrgbckOffUsAmount + "','" + txtDChrgbckOffUsAmount + "','" + txtCChrgbckOffUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
            }
            //return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
        }
        //Debit Adjustment On-Us
        public string disputeUpdation_Debit_Adj_ONUS(string lblDONUS, string lblCHBKONUS, string txtCTCBBatchNo, string txtTDebitAdjOnUsAmount, string txtDDebitAdjOnUsAmount, string txtCDebitAdjOnUsAmount, string enn_id, string finn_id, string sett_dt, string rec_type, string add_type, string add_Batch)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Query1 = string.Empty;
                string Query2 = string.Empty;
                string Query3 = string.Empty;
                string QUERY = string.Empty;
                Query = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT ";
                Query1 = Query + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                Query2 = Query1 + "" + add_type.Trim() + " " + add_Batch.Trim();
                QUERY = Query2 + " AND DESCRIPTION = '" + lblCHBKONUS + "'";
                //sql2 = sql2 + " " + add_type.Trim() + " " + Add_Batch.Trim(); ;
                //sql3 = " AND DESCRIPTION = '" + lblCHBKONUS.Text.Trim() + "'";
                //QUERY = Query1 + Query2 + Query3;
                int count = Convert.ToInt32(DAL.ReturnScalar(QUERY, CommandType.Text));
                if (count > 0)
                {
                    Query1 = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTDebitAdjOnUsAmount + ", DEBIT = '" + txtDDebitAdjOnUsAmount + "', CREDIT = '" + txtCDebitAdjOnUsAmount + "'";
                    Query2 = Query1 + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                    QUERY = Query2 + " AND DESCRIPTION = '" + lblDONUS + "'";
                    //QUERY = QUERY + Query2 + Query3;
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
                else
                {
                    QUERY = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblDONUS + "','" + txtTDebitAdjOnUsAmount + "','" + txtDDebitAdjOnUsAmount + "','" + txtCDebitAdjOnUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string Query1 = string.Empty;
                string Query2 = string.Empty;
                string Query3 = string.Empty;
                string QUERY = string.Empty;
                Query = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT ";
                Query1 = Query + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "'";
                Query2 = Query1 + "" + add_type.Trim() + " " + add_Batch.Trim();
                QUERY = Query2 + " AND DESCRIPTION = '" + lblCHBKONUS + "'";
                //sql2 = sql2 + " " + add_type.Trim() + " " + Add_Batch.Trim(); ;
                //sql3 = " AND DESCRIPTION = '" + lblCHBKONUS.Text.Trim() + "'";
                //QUERY = Query1 + Query2 + Query3;
                int count = Convert.ToInt32(DAL.ReturnScalar(QUERY, CommandType.Text));
                if (count > 0)
                {
                    Query1 = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTDebitAdjOnUsAmount + ", DEBIT = '" + txtDDebitAdjOnUsAmount + "', CREDIT = '" + txtCDebitAdjOnUsAmount + "'";
                    Query2 = Query1 + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                    QUERY = Query2 + " AND DESCRIPTION = '" + lblDONUS + "'";
                    //QUERY = QUERY + Query2 + Query3;
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
                else
                {
                    QUERY = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblDONUS + "','" + txtTDebitAdjOnUsAmount + "','" + txtDDebitAdjOnUsAmount + "','" + txtCDebitAdjOnUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
            }
            //return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
        }
        //Debit Adjustment Off-Us
        public string disputeUpdation_Debit_Adj_OFFUS(string lblDOFFUS, string lblCHBKONUS, string txtCTCBBatchNo, string txtTDebitAdjOffUsAmount, string txtDDebitAdjOffUsAmount, string txtCDebitAdjOffUsAmount, string enn_id, string finn_id, string sett_dt, string rec_type, string add_type, string add_Batch)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Query1 = string.Empty;
                string Query2 = string.Empty;
                string Query3 = string.Empty;
                string QUERY = string.Empty;
                Query = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT ";
                Query1 = Query + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "'";
                Query2 = Query1 + "" + add_type.Trim() + " " + add_Batch.Trim();
                QUERY = Query2 + " AND DESCRIPTION = '" + lblCHBKONUS + "'";
                //sql2 = sql2 + " " + add_type.Trim() + " " + Add_Batch.Trim(); ;
                //sql3 = " AND DESCRIPTION = '" + lblCHBKONUS.Text.Trim() + "'";
                //QUERY = Query1 + Query2 + Query3;
                int count = Convert.ToInt32(DAL.ReturnScalar(QUERY, CommandType.Text));
                if (count > 0)
                {
                    Query1 = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTDebitAdjOffUsAmount + ", DEBIT = '" + txtDDebitAdjOffUsAmount + "', CREDIT = '" + txtCDebitAdjOffUsAmount + "'";
                    Query2 = Query1 + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "'";
                    QUERY = Query2 + " AND DESCRIPTION = '" + lblDOFFUS + "'";
                    //QUERY = QUERY + Query2 + Query3;
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
                else
                {
                    QUERY = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblDOFFUS + "','" + txtTDebitAdjOffUsAmount + "','" + txtDDebitAdjOffUsAmount + "','" + txtCDebitAdjOffUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string Query1 = string.Empty;
                string Query2 = string.Empty;
                string Query3 = string.Empty;
                string QUERY = string.Empty;
                Query = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT ";
                Query1 = Query + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                Query2 = Query1 + "" + add_type.Trim() + " " + add_Batch.Trim();
                QUERY = Query2 + " AND DESCRIPTION = '" + lblCHBKONUS + "'";
                //sql2 = sql2 + " " + add_type.Trim() + " " + Add_Batch.Trim(); ;
                //sql3 = " AND DESCRIPTION = '" + lblCHBKONUS.Text.Trim() + "'";
                //QUERY = Query1 + Query2 + Query3;
                int count = Convert.ToInt32(DAL.ReturnScalar(QUERY, CommandType.Text));
                if (count > 0)
                {
                    Query1 = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTDebitAdjOffUsAmount + ", DEBIT = '" + txtDDebitAdjOffUsAmount + "', CREDIT = '" + txtCDebitAdjOffUsAmount + "'";
                    Query2 = Query1 + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                    QUERY = Query2 + " AND DESCRIPTION = '" + lblDOFFUS + "'";
                    //QUERY = QUERY + Query2 + Query3;
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
                else
                {
                    QUERY = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblDOFFUS + "','" + txtTDebitAdjOffUsAmount + "','" + txtDDebitAdjOffUsAmount + "','" + txtCDebitAdjOffUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
            }
            //return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
        }
        //Credit Adjustment On-Us
        public string disputeUpdation_Credit_Adj_ONUS(string lblCONUS, string lblCHBKONUS, string txtCTCBBatchNo, string txtTCreditAdjOnUsAmount, string txtDCreditAdjOnUsAmount, string txtCCreditAdjOnUsAmount, string enn_id, string finn_id, string sett_dt, string rec_type, string add_type, string add_Batch)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Query1 = string.Empty;
                string Query2 = string.Empty;
                string Query3 = string.Empty;
                string QUERY = string.Empty;
                Query = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT ";
                Query1 = Query + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                Query2 = Query1 + "" + add_type.Trim() + " " + add_Batch.Trim();
                QUERY = Query2 + " AND DESCRIPTION = '" + lblCHBKONUS + "'";
                //sql2 = sql2 + " " + add_type.Trim() + " " + Add_Batch.Trim(); ;
                //sql3 = " AND DESCRIPTION = '" + lblCHBKONUS.Text.Trim() + "'";
                //QUERY = Query1 + Query2 + Query3;
                int count = Convert.ToInt32(DAL.ReturnScalar(QUERY, CommandType.Text));
                if (count > 0)
                {
                    Query1 = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTCreditAdjOnUsAmount + ", DEBIT = '" + txtDCreditAdjOnUsAmount + "', CREDIT = '" + txtCCreditAdjOnUsAmount + "'";
                    Query2 = Query1 + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                    QUERY = Query2 + " AND DESCRIPTION = '" + lblCONUS + "'";
                    //QUERY = QUERY + Query2 + Query3;
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
                else
                {
                    QUERY = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblCONUS + "','" + txtTCreditAdjOnUsAmount + "','" + txtDCreditAdjOnUsAmount + "','" + txtCCreditAdjOnUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string Query1 = string.Empty;
                string Query2 = string.Empty;
                string Query3 = string.Empty;
                string QUERY = string.Empty;
                Query = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT ";
                Query1 = Query + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "'";
                Query2 = Query1 + "" + add_type.Trim() + " " + add_Batch.Trim();
                QUERY = Query2 + " AND DESCRIPTION = '" + lblCHBKONUS + "'";
                //sql2 = sql2 + " " + add_type.Trim() + " " + Add_Batch.Trim(); ;
                //sql3 = " AND DESCRIPTION = '" + lblCHBKONUS.Text.Trim() + "'";
                //QUERY = Query1 + Query2 + Query3;
                int count = Convert.ToInt32(DAL.ReturnScalar(QUERY, CommandType.Text));
                if (count > 0)
                {
                    Query1 = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTCreditAdjOnUsAmount + ", DEBIT = '" + txtDCreditAdjOnUsAmount + "', CREDIT = '" + txtCCreditAdjOnUsAmount + "'";
                    Query2 = Query1 + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                    QUERY = Query2 + " AND DESCRIPTION = '" + lblCONUS + "'";
                    //QUERY = QUERY + Query2 + Query3;
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
                else
                {
                    QUERY = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblCONUS + "','" + txtTCreditAdjOnUsAmount + "','" + txtDCreditAdjOnUsAmount + "','" + txtCCreditAdjOnUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
            }
            //return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
        }
        //Credit Adjustment Off-Us
        public string disputeUpdation_Credit_Adj_OFFUS(string lblCOFFUS, string lblCHBKONUS, string txtCTCBBatchNo, string txtTCreditAdjOffUsAmount, string txtDCreditAdjOffUsAmount, string txtCCreditAdjOffUsAmount, string enn_id, string finn_id, string sett_dt, string rec_type, string add_type, string add_Batch)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Query1 = string.Empty;
                string Query2 = string.Empty;
                string Query3 = string.Empty;
                string QUERY = string.Empty;
                Query = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT ";
                Query1 = Query + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                Query2 = Query1 + "" + add_type.Trim() + " " + add_Batch.Trim();
                QUERY = Query2 + " AND DESCRIPTION = '" + lblCHBKONUS + "'";
                //sql2 = sql2 + " " + add_type.Trim() + " " + Add_Batch.Trim(); ;
                //sql3 = " AND DESCRIPTION = '" + lblCHBKONUS.Text.Trim() + "'";
                //QUERY = Query1 + Query2 + Query3;
                int count = Convert.ToInt32(DAL.ReturnScalar(QUERY, CommandType.Text));
                if (count > 0)
                {
                    Query1 = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTCreditAdjOffUsAmount + ", DEBIT = '" + txtDCreditAdjOffUsAmount + "', CREDIT = '" + txtCCreditAdjOffUsAmount + "'";
                    Query2 = Query1 + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                    QUERY = Query2 + " AND DESCRIPTION = '" + lblCOFFUS + "'";
                    //QUERY = QUERY + Query2 + Query3;
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
                else
                {
                    QUERY = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblCOFFUS + "','" + txtTCreditAdjOffUsAmount + "','" + txtDCreditAdjOffUsAmount + "','" + txtCCreditAdjOffUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string Query1 = string.Empty;
                string Query2 = string.Empty;
                string Query3 = string.Empty;
                string QUERY = string.Empty;
                Query = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT ";
                Query1 = Query + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                Query2 = Query1 + "" + add_type.Trim() + " " + add_Batch.Trim();
                QUERY = Query2 + " AND DESCRIPTION = '" + lblCHBKONUS + "'";
                //sql2 = sql2 + " " + add_type.Trim() + " " + Add_Batch.Trim(); ;
                //sql3 = " AND DESCRIPTION = '" + lblCHBKONUS.Text.Trim() + "'";
                //QUERY = Query1 + Query2 + Query3;
                int count = Convert.ToInt32(DAL.ReturnScalar(QUERY, CommandType.Text));
                if (count > 0)
                {
                    Query1 = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTCreditAdjOffUsAmount + ", DEBIT = '" + txtDCreditAdjOffUsAmount + "', CREDIT = '" + txtCCreditAdjOffUsAmount + "'";
                    Query2 = Query1 + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                    QUERY = Query2 + " AND DESCRIPTION = '" + lblCOFFUS + "'";
                    //QUERY = QUERY + Query2 + Query3;
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
                else
                {
                    QUERY = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblCOFFUS + "','" + txtTCreditAdjOffUsAmount + "','" + txtDCreditAdjOffUsAmount + "','" + txtCCreditAdjOffUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
            }
            //return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
        }
        //Representment Adjustment On-Us
        public string disputeUpdation_Representment_Adj_ONUS(string lblRONUS, string lblCHBKONUS, string txtCTCBBatchNo, string txtTReprstOnUsAmount, string txtDReprstOnUsAmount, string txtCReprstOnUsAmount, string enn_id, string finn_id, string sett_dt, string rec_type, string add_type, string add_Batch)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Query1 = string.Empty;
                string Query2 = string.Empty;
                string Query3 = string.Empty;
                string QUERY = string.Empty;
                Query = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT ";
                Query1 = Query + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                Query2 = Query1 + "" + add_type.Trim() + " " + add_Batch.Trim();
                QUERY = Query2 + " AND DESCRIPTION = '" + lblCHBKONUS + "'";
                //sql2 = sql2 + " " + add_type.Trim() + " " + Add_Batch.Trim(); ;
                //sql3 = " AND DESCRIPTION = '" + lblCHBKONUS.Text.Trim() + "'";
                //QUERY = Query1 + Query2 + Query3;
                int count = Convert.ToInt32(DAL.ReturnScalar(QUERY, CommandType.Text));
                if (count > 0)
                {
                    Query1 = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTReprstOnUsAmount + ", DEBIT = '" + txtDReprstOnUsAmount + "', CREDIT = '" + txtCReprstOnUsAmount + "'";
                    Query2 = Query1 + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                    QUERY = Query2 + " AND DESCRIPTION = '" + lblRONUS + "'";
                    //QUERY = QUERY + Query2 + Query3;
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
                else
                {
                    QUERY = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblRONUS + "','" + txtTReprstOnUsAmount + "','" + txtDReprstOnUsAmount + "','" + txtCReprstOnUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string Query1 = string.Empty;
                string Query2 = string.Empty;
                string Query3 = string.Empty;
                string QUERY = string.Empty;
                Query = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT ";
                Query1 = Query + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                Query2 = Query1 + "" + add_type.Trim() + " " + add_Batch.Trim();
                QUERY = Query2 + " AND DESCRIPTION = '" + lblCHBKONUS + "'";
                //sql2 = sql2 + " " + add_type.Trim() + " " + Add_Batch.Trim(); ;
                //sql3 = " AND DESCRIPTION = '" + lblCHBKONUS.Text.Trim() + "'";
                //QUERY = Query1 + Query2 + Query3;
                int count = Convert.ToInt32(DAL.ReturnScalar(QUERY, CommandType.Text));
                if (count > 0)
                {
                    Query1 = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTReprstOnUsAmount + ", DEBIT = '" + txtDReprstOnUsAmount + "', CREDIT = '" + txtCReprstOnUsAmount + "'";
                    Query2 = Query1 + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                    QUERY = Query2 + " AND DESCRIPTION = '" + lblRONUS + "'";
                    //QUERY = QUERY + Query2 + Query3;
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
                else
                {
                    QUERY = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblRONUS + "','" + txtTReprstOnUsAmount + "','" + txtDReprstOnUsAmount + "','" + txtCReprstOnUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
            }
            //return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
        }
        //Representment Adjustment Off-Us
        public string disputeUpdation_Representment_Adj_OFFUS(string lblROFFUS, string lblCHBKONUS, string txtCTCBBatchNo, string txtTReprstOffUsAmount, string txtDReprstOffUsAmount, string txtCReprstOffUsAmount, string enn_id, string finn_id, string sett_dt, string rec_type, string add_type, string add_Batch)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Query1 = string.Empty;
                string Query2 = string.Empty;
                string Query3 = string.Empty;
                string QUERY = string.Empty;
                Query = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT ";
                Query1 = Query + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                Query2 = Query1 + "" + add_type.Trim() + " " + add_Batch.Trim();
                QUERY = Query2 + " AND DESCRIPTION = '" + lblCHBKONUS + "'";
                //sql2 = sql2 + " " + add_type.Trim() + " " + Add_Batch.Trim(); ;
                //sql3 = " AND DESCRIPTION = '" + lblCHBKONUS.Text.Trim() + "'";
                //QUERY = Query1 + Query2 + Query3;
                int count = Convert.ToInt32(DAL.ReturnScalar(QUERY, CommandType.Text));
                if (count > 0)
                {
                    Query1 = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTReprstOffUsAmount + ", DEBIT = '" + txtDReprstOffUsAmount + "', CREDIT = '" + txtCReprstOffUsAmount + "'";
                    Query2 = Query1 + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                    QUERY = Query2 + " AND DESCRIPTION = '" + lblROFFUS + "'";
                    //QUERY = QUERY + Query2 + Query3;
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
                else
                {
                    QUERY = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblROFFUS + "','" + txtTReprstOffUsAmount + "','" + txtDReprstOffUsAmount + "','" + txtCReprstOffUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
            }
            else
            {
                finn_id = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string Query1 = string.Empty;
                string Query2 = string.Empty;
                string Query3 = string.Empty;
                string QUERY = string.Empty;
                Query = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT ";
                Query1 = Query + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                Query2 = Query1 + "" + add_type.Trim() + " " + add_Batch.Trim();
                QUERY = Query2 + " AND DESCRIPTION = '" + lblCHBKONUS + "'";
                //sql2 = sql2 + " " + add_type.Trim() + " " + Add_Batch.Trim(); ;
                //sql3 = " AND DESCRIPTION = '" + lblCHBKONUS.Text.Trim() + "'";
                //QUERY = Query1 + Query2 + Query3;
                int count = Convert.ToInt32(DAL.ReturnScalar(QUERY, CommandType.Text));
                if (count > 0)
                {
                    Query1 = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTReprstOffUsAmount + ", DEBIT = '" + txtDReprstOffUsAmount + "', CREDIT = '" + txtCReprstOffUsAmount + "'";
                    Query2 = Query1 + " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' ";
                    QUERY = Query2 + " AND DESCRIPTION = '" + lblROFFUS + "'";
                    //QUERY = QUERY + Query2 + Query3;
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
                else
                {
                    QUERY = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + enn_id + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblROFFUS + "','" + txtTReprstOffUsAmount + "','" + txtDReprstOffUsAmount + "','" + txtCReprstOffUsAmount + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo + "')";
                    return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
                }
            }
            //return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
        }
        //Button Click OK 
        public string ButtonOK_Click(string finn_id, string enn_id, string sett_dt, string txtTotalFinalAmount, string type_txn)
        {
            finn_id = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_SS_FINAL_AMOUNT WHERE FIN_ID = '" + finn_id.Trim() + "' AND ENTITY_ID = '" + enn_id + "' AND convert(date,SETTLE_DATE,103) = convert(datetime,'" + sett_dt.Trim() + "',101) AND TYPE = '" + type_txn + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "INSERT INTO RECON_SS_FINAL_AMOUNT VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(datetime,'" + sett_dt.Trim() + "',101),'" + txtTotalFinalAmount + "','" + type_txn + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    return null;
                }
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                int count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM RECON_SS_FINAL_AMOUNT WHERE FIN_ID = '" + finn_id.Trim() + "' AND ENTITY_ID = '" + enn_id + "' AND convert(date,SETTLE_DATE,103) = convert(datetime,'" + sett_dt.Trim() + "',101) AND TYPE = '" + type_txn + "'", CommandType.Text));
                if (count > 0)
                {
                    Query = "INSERT INTO RECON_SS_FINAL_AMOUNT VALUES('" + finn_id.Trim() + "','" + enn_id + "',convert(datetime,'" + sett_dt.Trim() + "',101),'" + txtTotalFinalAmount + "','" + type_txn + "')";
                    return DAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else
                {
                    return null;
                }
            }
        }
    }

    public class BL_Config_MerchantwiseSettlementProcess : ActivityLog
    {
        string Query;
        public BL_Config_MerchantwiseSettlementProcess()
        {
            Query = string.Empty;
        }
        public SqlDataReader populateEntity(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT FIN_ID,FIN_NAME,FIN_DESC FROM RECON_FINANCIAL WHERE FIN_ID = '" + FinId + "'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_populateEntity(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT FIN_ID,FIN_NAME,FIN_DESC FROM RECON_FINANCIAL WHERE FIN_ID = '" + FinId + "'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public SqlDataReader populateEntity1(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT ENTITY_NAME,ENTITY_ID FROM RECON_ENTITY WHERE FIN_ID='" + FinId + "' AND ENTITY_NAME NOT IN('HOST','NFS')";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_populateEntity1(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT ENTITY_NAME,ENTITY_ID FROM RECON_ENTITY WHERE FIN_ID='" + FinId + "' AND ENTITY_NAME NOT IN('HOST','NFS')";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public SqlDataReader ddlSettlementProcess(string FinId, string ddlSettlementProcess)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT A.ENTITY_NAME,A.ENTITY_ID FROM RECON_ENTITY A,RECON_ENTITY_FILE_CONFIG B WHERE A.FIN_ID='" + FinId + "' AND A.FIN_ID=B.FIN_ID AND A.ENTITY_ID=B.ENTITY_ID AND B.DEVICE_TYPE='" + ddlSettlementProcess + "' AND A.ENTITY_NAME NOT IN('HOST','NFS')";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_ddlSettlementProcess(string FinId, string ddlSettlementProcess)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT A.ENTITY_NAME,A.ENTITY_ID FROM RECON_ENTITY A,RECON_ENTITY_FILE_CONFIG B WHERE A.FIN_ID='" + FinId + "' AND A.FIN_ID=B.FIN_ID AND A.ENTITY_ID=B.ENTITY_ID AND B.DEVICE_TYPE='" + ddlSettlementProcess + "' AND A.ENTITY_NAME NOT IN('HOST','NFS')";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public DataSet SettlementResetProcess(string FinId, string Table_Name, string NETWORK_NAME, string FromDate, string ToDate)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT * FROM " + Table_Name + " WHERE FIN_ID='" + FinId + "' AND NETWORK_NAME='" + NETWORK_NAME.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
            else
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT * FROM " + Table_Name + " WHERE FIN_ID='" + FinId + "' AND NETWORK_NAME='" + NETWORK_NAME.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
        }
        public string SettlementResetProcess_SummaryTable(string FinId, string Summary_Table, string NETWORK_NAME, string FromDate, string ToDate)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                QUERY = "DELETE FROM " + Summary_Table + " WHERE FIN_ID='" + FinId + "' AND NETWORK_NAME='" + NETWORK_NAME.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                QUERY = "DELETE FROM " + Summary_Table + " WHERE FIN_ID='" + FinId + "' AND NETWORK_NAME='" + NETWORK_NAME.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
            }
        }
        public string SettlementResetProcess_TableName(string FinId, string Table_Name, string NETWORK_NAME, string FromDate, string ToDate)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                QUERY = "DELETE FROM " + Table_Name + " WHERE FIN_ID='" + FinId + "' AND NETWORK_NAME='" + NETWORK_NAME.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string QUERY = string.Empty;
                QUERY = "DELETE FROM " + Table_Name + " WHERE FIN_ID='" + FinId + "' AND NETWORK_NAME='" + NETWORK_NAME.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                return DAL.ExecuteDML(QUERY, CommandType.Text).ToString();
            }
        }
        public SqlDataReader SettlementViewReport(string Selectionstring)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_MERCHANT_SUMMARY_REPORT " + Selectionstring.Trim() + "";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_SettlementViewReport(string Selectionstring)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_MERCHANT_SUMMARY_REPORT " + Selectionstring.Trim() + "";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public SqlDataReader populateFinancial(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT FIN_ID,FIN_NAME,FIN_DESC FROM RECON_FINANCIAL WHERE FIN_ID = '" + FinId + "'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_populateFinancial(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT FIN_ID,FIN_NAME,FIN_DESC FROM RECON_FINANCIAL WHERE FIN_ID = '" + FinId + "'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public SqlDataReader btnSettlementProcess(string FinId, string ddlSettlementProcess, string NETWORK_NAME, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + FinId + "' AND DEVICE_TYPE = '" + ddlSettlementProcess + "' AND NETWORK_NAME = '" + NETWORK_NAME.Trim() + "' AND SETTLEMENT_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_btnSettlementProcess(string FinId, string ddlSettlementProcess, string NETWORK_NAME, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + FinId + "' AND DEVICE_TYPE = '" + ddlSettlementProcess + "' AND NETWORK_NAME = '" + NETWORK_NAME.Trim() + "' AND SETTLEMENT_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public SqlDataReader btnSettlementProcess1(string FinId, string NETWORK_NAME, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + FinId + "' AND DEVICE_TYPE = 'POS' AND SETTLEMENT_DESC LIKE '%Settlement A/C (USD) - IBD%' AND NETWORK_NAME = '" + NETWORK_NAME + "' AND SETTLEMENT_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_btnSettlementProcess1(string FinId, string NETWORK_NAME, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + FinId + "' AND DEVICE_TYPE = 'POS' AND SETTLEMENT_DESC LIKE '%Settlement A/C (USD) - IBD%' AND NETWORK_NAME = '" + NETWORK_NAME + "' AND SETTLEMENT_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public SqlDataReader btnSettlementProcess2(string FinId, string NETWORK_NAME, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + FinId + "' AND DEVICE_TYPE = 'POS' AND SETTLEMENT_DESC LIKE '%Settlement Control A/C%' AND NETWORK_NAME = '" + NETWORK_NAME + "' AND SETTLEMENT_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_btnSettlementProcess2(string FinId, string NETWORK_NAME, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + FinId + "' AND DEVICE_TYPE = 'POS' AND SETTLEMENT_DESC LIKE '%Settlement Control A/C%' AND NETWORK_NAME = '" + NETWORK_NAME + "' AND SETTLEMENT_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public SqlDataReader btnSettlementProcess3(string FinId, string NETWORK_NAME, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + FinId + "' AND DEVICE_TYPE = 'POS' AND SETTLEMENT_DESC LIKE '%Settlement Control Account - Local POS%' AND NETWORK_NAME = '" + NETWORK_NAME + "' AND SETTLEMENT_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_btnSettlementProcess3(string FinId, string NETWORK_NAME, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + FinId + "' AND DEVICE_TYPE = 'POS' AND SETTLEMENT_DESC LIKE '%Settlement Control Account - Local POS%' AND NETWORK_NAME = '" + NETWORK_NAME + "' AND SETTLEMENT_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public SqlDataReader btnSettlementProcess4(string FinId, string NETWORK_NAME, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + FinId + "' AND DEVICE_TYPE = 'ATM' AND SETTLEMENT_DESC LIKE '%S/C Misc. ATM%' AND NETWORK_NAME = '" + NETWORK_NAME + "' AND SETTLEMENT_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_btnSettlementProcess4(string FinId, string NETWORK_NAME, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + FinId + "' AND DEVICE_TYPE = 'ATM' AND SETTLEMENT_DESC LIKE '%S/C Misc. ATM%' AND NETWORK_NAME = '" + NETWORK_NAME + "' AND SETTLEMENT_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }

        public SqlDataReader btnSettlementProcess7(string FinId, string NETWORK_NAME, string FromDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_MERCHANT_SUMMARY_REPORT WHERE FIN_ID='" + FinId + "' AND NETWORK_NAME = '" + NETWORK_NAME + "' AND TRANSACTION_DATE = CONVERT(DATE,'" + FromDate.Trim() + "',103)";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_btnSettlementProcess7(string FinId, string NETWORK_NAME, string FromDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_MERCHANT_SUMMARY_REPORT WHERE FIN_ID='" + FinId + "' AND NETWORK_NAME = '" + NETWORK_NAME + "' AND TRANSACTION_DATE = CONVERT(DATE,'" + FromDate.Trim() + "',103)";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public SqlDataReader btnSettlementProcess8(string FinId, string NETWORK_NAME, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_MERCHANT_SUMMARY_REPORT WHERE FIN_ID='" + FinId + "' AND NETWORK_NAME = '" + NETWORK_NAME + "' AND TRANSACTION_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_btnSettlementProcess8(string FinId, string NETWORK_NAME, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_MERCHANT_SUMMARY_REPORT WHERE FIN_ID='" + FinId + "' AND NETWORK_NAME = '" + NETWORK_NAME + "' AND TRANSACTION_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public SqlDataReader btnSettlementProcess9(string FinId, string NETWORK_NAME, string FromDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_ATM_SUMMARY_REPORT WHERE FIN_ID='" + FinId + "' AND NETWORK_NAME = '" + NETWORK_NAME + "' AND TRANSACTION_DATE = CONVERT(DATE,'" + FromDate.Trim() + "',103)";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_btnSettlementProcess9(string FinId, string NETWORK_NAME, string FromDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_ATM_SUMMARY_REPORT WHERE FIN_ID='" + FinId + "' AND NETWORK_NAME = '" + NETWORK_NAME + "' AND TRANSACTION_DATE = CONVERT(DATE,'" + FromDate.Trim() + "',103)";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public SqlDataReader btnSettlementProcess10(string FinId, string NETWORK_NAME, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_ATM_SUMMARY_REPORT WHERE FIN_ID='" + FinId + "' AND NETWORK_NAME = '" + NETWORK_NAME + "' AND TRANSACTION_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_btnSettlementProcess10(string FinId, string NETWORK_NAME, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_ATM_SUMMARY_REPORT WHERE FIN_ID='" + FinId + "' AND NETWORK_NAME = '" + NETWORK_NAME + "' AND TRANSACTION_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }

        //ATM & POS
        public SqlDataReader btnSettlementProcess5(string FinId, string NETWORK_NAME, string FromDate, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_SWITCH_PENDING_" + FinId + " WHERE NETWORK_NAME = '" + NETWORK_NAME + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND CONVERT(NUMERIC,SW_RESPONSE_CODE) IN (0,1) AND DEVICE_TYPE = 'POS'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_btnSettlementProcess5(string FinId, string NETWORK_NAME, string FromDate, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_SWITCH_PENDING_" + FinId + " WHERE NETWORK_NAME = '" + NETWORK_NAME + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND CONVERT(NUMERIC,SW_RESPONSE_CODE) IN (0,1) AND DEVICE_TYPE = 'POS'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public SqlDataReader btnSettlementProcess6(string FinId, string NETWORK_NAME, string FromDate, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_SWITCH_PENDING_" + FinId + " WHERE NETWORK_NAME = '" + NETWORK_NAME + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND CONVERT(NUMERIC,SW_RESPONSE_CODE) IN (0,1) AND DEVICE_TYPE = 'ATM'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_btnSettlementProcess6(string FinId, string NETWORK_NAME, string FromDate, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_SWITCH_PENDING_" + FinId + " WHERE NETWORK_NAME = '" + NETWORK_NAME + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND CONVERT(NUMERIC,SW_RESPONSE_CODE) IN (0,1) AND DEVICE_TYPE = 'ATM'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public SqlDataReader btnSettlementProcess11(string FinId, string NETWORK_NAME, string FromDate, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_MEMBER_PENDING_" + FinId + "  WHERE NETWORK_NAME = '" + NETWORK_NAME + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND CONVERT(NUMERIC,MEM_RESPONSE_CODE) IN (0,1) AND DEVICE_TYPE = 'POS'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_btnSettlementProcess11(string FinId, string NETWORK_NAME, string FromDate, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_MEMBER_PENDING_" + FinId + "  WHERE NETWORK_NAME = '" + NETWORK_NAME + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND CONVERT(NUMERIC,MEM_RESPONSE_CODE) IN (0,1) AND DEVICE_TYPE = 'POS'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public SqlDataReader btnSettlementProcess12(string FinId, string NETWORK_NAME, string FromDate, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_MEMBER_PENDING_" + FinId + "  WHERE NETWORK_NAME = '" + NETWORK_NAME + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND CONVERT(NUMERIC,MEM_RESPONSE_CODE) IN (0,1) AND DEVICE_TYPE = 'ATM'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_btnSettlementProcess12(string FinId, string NETWORK_NAME, string FromDate, string ToDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT * FROM RECON_MEMBER_PENDING_" + FinId + "  WHERE NETWORK_NAME = '" + NETWORK_NAME + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND CONVERT(NUMERIC,MEM_RESPONSE_CODE) IN (0,1) AND DEVICE_TYPE = 'ATM'";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }

    }
    //MAKER CHECKER BY BALA DATED:21-11-2014
    public class BL_Config_SettlementProcess : ActivityLog
    {
        string Query;
        public BL_Config_SettlementProcess()
        {
            Query = string.Empty;
        }
        public void BindFinancialList(DropDownList ddlReportList, string PageName)
        {
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                if (HttpContext.Current.Session["PFinId"].ToString() == null || HttpContext.Current.Session["PFinId"].ToString() == "")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable("SELECT FIN_ID,FIN_NAME FROM RECON_FINANCIAL WHERE PFIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "'", CommandType.Text, dt);
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable("SELECT FIN_ID,FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "'", CommandType.Text, dt);
                }

            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                if (HttpContext.Current.Session["PFinId"].ToString() == null || HttpContext.Current.Session["PFinId"].ToString() == "")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable("SELECT FIN_ID,FIN_NAME FROM RECON_FINANCIAL WHERE PFIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "'", CommandType.Text, dt);
                }
                else
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable("SELECT FIN_ID,FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "'", CommandType.Text, dt);
                }
            }
            Write(PageName + ":- BindReportList() in DropDownList Start...");
            ddlReportList.DataSource = dt;
            ddlReportList.DataTextField = "FIN_NAME";
            ddlReportList.DataValueField = "FIN_ID";
            ddlReportList.DataBind();
            ddlReportList.Items.Insert(0, new ListItem("Select Financial", "0"));
            Write(PageName + "Calling BindFinancialList() Ended..............");
        }
        public void BindSettlementDateByFinId(CheckBoxList chk, string FinId, string PageName)
        {
            string Qry = string.Empty;
            DataTable dt = new DataTable();
            Qry = "SELECT DISTINCT(TO_DATE(X.TXN_SETTLED_DATE,'DD-MON-RR')) FROM ( SELECT DISTINCT(TXN_SETTLED_DATE) FROM RECON_SWITCH_MATCHED_" + HttpContext.Current.Session["PFinId"].ToString() + " UNION ALL SELECT DISTINCT(TXN_SETTLED_DATE) FROM  RECON_SWITCH_PENDING_" + HttpContext.Current.Session["PFinId"].ToString() + " UNION ALL SELECT DISTINCT(TXN_SETTLED_DATE) FROM RECON_SWITCH_RVSL_MATCHED_" + HttpContext.Current.Session["PFinId"].ToString() + " UNION ALL SELECT DISTINCT(TXN_SETTLED_DATE) FROM RECON_SWITCH_RVSL_PENDING_" + HttpContext.Current.Session["PFinId"].ToString() + ")X   WHERE X.TXN_SETTLED_DATE NOT IN(SELECT TXN_SETTLED_DATE FROM RECON_SETTLEMENT WHERE BANK_NAME = ( SELECT FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "')";
            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                if (HttpContext.Current.Session["PFinId"].ToString() == "")
                    DAL.ReturnDataTable("SELECT DISTINCT(REPLACE(UPPER(CONVERT(VARCHAR(11),TXN_SETTLED_DATE,106)), ' ','-')) as TXN_SETTLED_DATE FROM ( SELECT DISTINCT(TXN_SETTLED_DATE) FROM RECON_SWITCH_MATCHED_" + HttpContext.Current.Session["FinId"].ToString() + " UNION ALL SELECT DISTINCT(TXN_SETTLED_DATE) FROM  RECON_SWITCH_PENDING_" + HttpContext.Current.Session["FinId"].ToString() + " UNION ALL SELECT DISTINCT(TXN_SETTLED_DATE) FROM RECON_SWITCH_RVSL_MATCHED_" + HttpContext.Current.Session["FinId"].ToString() + " UNION ALL SELECT DISTINCT(TXN_SETTLED_DATE) FROM RECON_SWITCH_RVSL_PENDING_" + HttpContext.Current.Session["FinId"].ToString() + ")X   WHERE X.TXN_SETTLED_DATE NOT IN(SELECT TXN_SETTLED_DATE FROM RECON_SETTLEMENT WHERE BANK_NAME = ( SELECT FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "'))", CommandType.Text, dt);
                else
                    DAL.ReturnDataTable("SELECT DISTINCT(REPLACE(UPPER(CONVERT(VARCHAR(11),TXN_SETTLED_DATE,106)), ' ','-')) as TXN_SETTLED_DATE FROM ( SELECT DISTINCT(TXN_SETTLED_DATE) FROM RECON_SWITCH_MATCHED_" + HttpContext.Current.Session["PFinId"].ToString() + " UNION ALL SELECT DISTINCT(TXN_SETTLED_DATE) FROM  RECON_SWITCH_PENDING_" + HttpContext.Current.Session["PFinId"].ToString() + " UNION ALL SELECT DISTINCT(TXN_SETTLED_DATE) FROM RECON_SWITCH_RVSL_MATCHED_" + HttpContext.Current.Session["PFinId"].ToString() + " UNION ALL SELECT DISTINCT(TXN_SETTLED_DATE) FROM RECON_SWITCH_RVSL_PENDING_" + HttpContext.Current.Session["PFinId"].ToString() + ")X   WHERE X.TXN_SETTLED_DATE NOT IN(SELECT TXN_SETTLED_DATE FROM RECON_SETTLEMENT WHERE BANK_NAME = ( SELECT FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "'))", CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                if (HttpContext.Current.Session["PFinId"].ToString() == "")
                    DAL.ReturnDataTable("SELECT DISTINCT(TO_CHAR(X.TXN_SETTLED_DATE,'dd-MON-yy')) as TXN_SETTLED_DATE  FROM ( SELECT DISTINCT(TXN_SETTLED_DATE) FROM RECON_SWITCH_MATCHED_" + HttpContext.Current.Session["FinId"].ToString() + " UNION ALL SELECT DISTINCT(TXN_SETTLED_DATE) FROM  RECON_SWITCH_PENDING_" + HttpContext.Current.Session["FinId"].ToString() + " UNION ALL SELECT DISTINCT(TXN_SETTLED_DATE) FROM RECON_SWITCH_RVSL_MATCHED_" + HttpContext.Current.Session["FinId"].ToString() + " UNION ALL SELECT DISTINCT(TXN_SETTLED_DATE) FROM RECON_SWITCH_RVSL_PENDING_" + HttpContext.Current.Session["FinId"].ToString() + ")X   WHERE X.TXN_SETTLED_DATE NOT IN(SELECT TXN_SETTLED_DATE FROM RECON_SETTLEMENT WHERE BANK_NAME = ( SELECT FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "'))", CommandType.Text, dt);
                else
                    DAL.ReturnDataTable("SELECT DISTINCT(TO_CHAR(X.TXN_SETTLED_DATE,'dd-MON-yy')) as TXN_SETTLED_DATE FROM ( SELECT DISTINCT(TXN_SETTLED_DATE) FROM RECON_SWITCH_MATCHED_" + HttpContext.Current.Session["PFinId"].ToString() + " UNION ALL SELECT DISTINCT(TXN_SETTLED_DATE) FROM  RECON_SWITCH_PENDING_" + HttpContext.Current.Session["PFinId"].ToString() + " UNION ALL SELECT DISTINCT(TXN_SETTLED_DATE) FROM RECON_SWITCH_RVSL_MATCHED_" + HttpContext.Current.Session["PFinId"].ToString() + " UNION ALL SELECT DISTINCT(TXN_SETTLED_DATE) FROM RECON_SWITCH_RVSL_PENDING_" + HttpContext.Current.Session["PFinId"].ToString() + ")X   WHERE X.TXN_SETTLED_DATE NOT IN(SELECT TXN_SETTLED_DATE FROM RECON_SETTLEMENT WHERE BANK_NAME = ( SELECT FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "'))", CommandType.Text, dt);
            }
            Write(PageName + ":- BindReportList() in DropDownList Start...");
            chk.DataSource = dt;
            chk.DataTextField = "TXN_SETTLED_DATE";
            chk.DataValueField = "TXN_SETTLED_DATE";
            chk.DataBind();
            Write(PageName + "Calling BindSettlementDate() Ended..............");
        }
        //public void ExecuteProcess(string FinId, string PFinId, string ddlFinId, string Txn_Settled_Date, string PageName, string ApproveReject, string Reason, string remarks)
        //{
        //    Write(PageName + "Calling Manipulate_SaveFileConfig()");
        //    if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
        //    {

        //        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //        OracleParameter[] Param = new OracleParameter[4];
        //        Param[0] = new OracleParameter("P_FinId", FinId);
        //        Param[1] = new OracleParameter("P_PFinId", PFinId);
        //        Param[2] = new OracleParameter("P_ddlFinId", ddlFinId);
        //        Param[3] = new OracleParameter("P_TxnSettlDate", Txn_Settled_Date);
        //        DAL.ExecuteDML("PROC_SETTLEMENT_PROCESS", CommandType.StoredProcedure, Param);
        //    }
        //    if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
        //    {
        //        SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //        SqlParameter[] Param = new SqlParameter[4];
        //        Param[0] = new SqlParameter("FinID", FinId);
        //        Param[1] = new SqlParameter("PFinID", PFinId);
        //        Param[2] = new SqlParameter("DdlFinID", ddlFinId);
        //        Param[3] = new SqlParameter("Txn_Settled_Date", Txn_Settled_Date);
        //        DAL.ExecuteDML("PROC_SETTLEMENT_PROCESS", CommandType.StoredProcedure, Param);
        //    }
        //}
        public void ExecuteProcess(string FinId, string PFinId, string ddlFinId, string Txn_Settled_Date, string PageName, string ApproveReject, string Createby, string CreateDate, string ModifyBy, string ModifyDate, string Reason, string remarks)
        {
            Write(PageName + "Calling Manipulate_SaveFileConfig()");
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {

                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                OracleParameter[] Param = new OracleParameter[4];
                Param[0] = new OracleParameter("P_FinId", FinId);
                Param[1] = new OracleParameter("P_PFinId", PFinId);
                Param[2] = new OracleParameter("P_ddlFinId", ddlFinId);
                Param[3] = new OracleParameter("P_TxnSettlDate", Txn_Settled_Date);
                Param[4] = new OracleParameter("P_AppRejStatus", ApproveReject);
                Param[5] = new OracleParameter("P_CreatedBy", Createby);
                Param[6] = new OracleParameter("P_CreatedDate", CreateDate);
                //Param[6] = new OracleParameter("P_CreatedDate", Convert.todat TO_DATE(CreateDate,'dd-MMM-yy'));
                Param[7] = new OracleParameter("P_ModifiedBy", ModifyBy);
                Param[8] = new OracleParameter("P_ModifiedDate", ModifyDate);
                Param[9] = new OracleParameter("P_Reason", Reason);
                Param[10] = new OracleParameter("P_Remarks", remarks);
                DAL.ExecuteDML("PROC_SETTLEMENT_PROCESS", CommandType.StoredProcedure, Param);
            }
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                SqlParameter[] Param = new SqlParameter[4];
                Param[0] = new SqlParameter("FinID", FinId);
                Param[1] = new SqlParameter("PFinID", PFinId);
                Param[2] = new SqlParameter("DdlFinID", ddlFinId);
                Param[3] = new SqlParameter("Txn_Settled_Date", Txn_Settled_Date);
                DAL.ExecuteDML("PROC_SETTLEMENT_PROCESS", CommandType.StoredProcedure, Param);
            }
        }
        public string FindBin(string FinId)
        {
            string Query = string.Empty;
            string Bin = string.Empty;
            Query = "SELECT BIN FROM RECON_CONFIG_BIN WHERE FIN_ID = '" + FinId + "'";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                OracleDataReader drBin = DAL.ReturnReader(Query, CommandType.Text);
                if (drBin.HasRows)
                {
                    while (drBin.Read())
                    {
                        Bin = Bin + ",'" + drBin["BIN"].ToString() + "'";
                    }
                    Bin = Bin.Substring(1);
                }
                drBin.Close();
                drBin.Dispose();

            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                SqlDataReader drBin = DAL.ReturnReader(Query, CommandType.Text);
                if (drBin.HasRows)
                {
                    while (drBin.Read())
                    {
                        Bin = Bin + ",'" + drBin["BIN"].ToString() + "'";
                    }
                    Bin = Bin.Substring(1);
                }
                drBin.Close();
                drBin.Dispose();

            }
            return Bin;
        }

        public void BindSettlementDateChecker(CheckBoxList chk, string FinId, string PageName)
        {
            string Qry = string.Empty;
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable("SELECT DISTINCT(TO_CHAR(TXN_SETTLED_DATE,'dd-MON-yy')) FROM RECON_SETTLEMENT_TEMP WHERE FIN_ID='" + FinId + "'))", CommandType.Text, dt);
            }
            Write(PageName + ":- BindReportList() in DropDownList Start...");
            chk.DataSource = dt;
            chk.DataTextField = "TXN_SETTLED_DATE";
            chk.DataValueField = "TXN_SETTLED_DATE";
            chk.DataBind();
            Write(PageName + "Calling BindSettlementDate() Ended..............");
        }
        public string ManipulateSettlementInsert(CheckBoxList chk, string FinId, string ApproveReject)
        {
            string Msg = string.Empty;
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DataTable dtUser = new DataTable();
                    DAL.ReturnDataTable("SELECT DISTINCT(TXN_SETTLED_DATE) FROM RECON_SETTLEMENT_TEMP WHERE FIN_ID='" + FinId + "'", CommandType.Text, dtUser);
                    foreach (DataRow dr in dtUser.Rows)
                    {
                        DAL.ExecuteDML("INSERT INTO RECON_SETTLEMENT (SELECT * FROM RECON_SETTLEMENT_TEMP WHERE TXN_SETTLED_DATE ='" + chk + "'))", CommandType.Text);
                    }
                    //Msg = "Settlement System Approved Successfully";
                }
                return Msg;
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }


    }
}