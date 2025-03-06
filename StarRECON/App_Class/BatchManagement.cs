using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Recon_Common;
using ReconDAL;
using System.Data;

namespace StarRECON.App_Class
{
    public class BatchManagement : ActivityLog
    {
        HttpContext _httpCtx_current;

        public BatchManagement()
        {

        }

        public BatchManagement(HttpContext httpCtx_current)
        {
            _httpCtx_current = httpCtx_current;
        }

        public class PreExtractData
        {
            public int id { get; set; }
            public int user_id { get; set; }
            public string user_name { get; set; }
            public string batch_id { get; set; }
            public DateTime dateTime { get; set; }
            public string pre_extracted_files { get; set; }
        }

        public class ExtractData
        {
            public int id { get; set; }
            public int user_id { get; set; }
            public string user_name { get; set; }
            public string batch_id { get; set; }
            public string pe_batch_id { get; set; }
            public DateTime dateTime { get; set; }
            public string extracted_files { get; set; }
        }

        public class UploadData
        {
            public int id { get; set; }
            public int user_id { get; set; }
            public string user_name { get; set; }
            public string batch_id { get; set; }
            public string e_batch_id { get; set; }
            public string pe_batch_id { get; set; }
            public DateTime dateTime { get; set; }
            public string uploaded_files { get; set; }
        }

        public class PreReconciledData
        {
            public int id { get; set; }
            public int user_id { get; set; }
            public string user_name { get; set; }
            public string batch_id { get; set; }
            public string u_batch_id { get; set; }
            public string e_batch_id { get; set; }
            public string pe_batch_id { get; set; }
            public DateTime dateTime { get; set; }
            public string pre_reconciled_files { get; set; }
        }

        public class ReconTableData
        {
            public int id { get; set; }
            public int user_id { get; set; }
            public string user_name { get; set; }
            public string batch_id { get; set; }
            public string pr_batch_id { get; set; }
            public string recon_table_name { get; set; }
            public DateTime dateTime { get; set; }
            public bool is_reconciled { get; set; }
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

        public class PreExtract
        {
            HttpContext _httpCtx_current;
            public PreExtractData _preExtractData;
            Object DAL;
            string Query = "";
            string finId = "";
            int userId = 0;
            string userName = "";
            bool isOracle = true;
            public PreExtract(HttpContext httpCtx_current)
            {
                _httpCtx_current = httpCtx_current;

                if (_httpCtx_current.Session["General_DB"].ToString() == "1")
                {
                    DAL = new OracleDAL(_httpCtx_current.Session);
                    isOracle = true;
                }
                else if (_httpCtx_current.Session["General_DB"].ToString() == "2")
                {
                    DAL = new SqlDAL(_httpCtx_current.Session);
                    isOracle = false;
                }
                finId = _httpCtx_current.Session["FinId"].ToString();
                userName = _httpCtx_current.Session["UserName"].ToString().ToUpper();
                userId = Convert.ToInt32(_httpCtx_current.Session["UserId"].ToString());
            }

            public void AddPreExtractBatch(PreExtractData preExtractData)
            {
                _preExtractData = preExtractData;
                Query = "INSERT INTO RECON_BATCH_PXTRACT (\"ID\",USER_ID, USER_NAME, BATCH_ID, ENTRY_DTIME, P_XTRACTED_FILES, FIN_ID) VALUES ((SELECT CASE WHEN COUNT(1)=0 THEN 1 ELSE MAX(\"ID\")+1 END AS NEW_ID FROM RECON_BATCH_PXTRACT),'" + userId + "','" + userName + "','" + string.Format("{0}_{1:N}", "pe", Guid.NewGuid()) + "',TO_DATE('" + preExtractData.dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "','YYYY-MM-DD HH24:MI:SS'),'" + preExtractData.pre_extracted_files + "','" + finId + "')";

                if (isOracle)
                {
                    ((OracleDAL)DAL).ExecuteDML(Query, CommandType.Text);
                }
                else
                {
                    ((SqlDAL)DAL).ExecuteDML(Query, CommandType.Text);
                }
            }

            public void GetPreExtractBatch()
            {

            }

            public void GetAllPreExtractBatch()
            {

            }

            public void DeletePreExtractBatch()
            {

            }
        }

        public class Extract
        {
            HttpContext _httpCtx_current;
            public ExtractData _extractData;
            Object DAL;
            string Query = "";
            string finId = "";
            int userId = 0;
            string userName = "";
            bool isOracle = true;
            public Extract(HttpContext httpCtx_current)
            {
                _httpCtx_current = httpCtx_current;
                if (_httpCtx_current.Session["General_DB"].ToString() == "1")
                {
                    DAL = new OracleDAL(_httpCtx_current.Session);
                    isOracle = true;
                }
                else if (_httpCtx_current.Session["General_DB"].ToString() == "2")
                {
                    DAL = new SqlDAL(_httpCtx_current.Session);
                    isOracle = false;
                }
                finId = _httpCtx_current.Session["FinId"].ToString();
                userName = _httpCtx_current.Session["UserName"].ToString().ToUpper();
                userId = Convert.ToInt32(_httpCtx_current.Session["UserId"].ToString());
            }

            public void AddExtractBatch(ExtractData extractData)
            {
                _extractData = extractData;
                Query = "INSERT INTO RECON_BATCH_XTRACT (\"ID\",USER_ID, USER_NAME, BATCH_ID, PE_BATCH_ID, ENTRY_DTIME, XTRACTED_FILES, FIN_ID) VALUES ((SELECT CASE WHEN COUNT(1)=0 THEN 1 ELSE MAX(\"ID\")+1 END AS NEW_ID FROM RECON_BATCH_XTRACT),'" + userId + "','" + userName + "','" + string.Format("{0}_{1:N}", "e", Guid.NewGuid()) + "','TBD',TO_DATE('" + _extractData.dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "','YYYY-MM-DD HH24:MI:SS'),'" + _extractData.extracted_files + "','" + finId + "')";

                if (isOracle)
                {
                    ((OracleDAL)DAL).ExecuteDML(Query, CommandType.Text);
                }
                else
                {
                    ((SqlDAL)DAL).ExecuteDML(Query, CommandType.Text);
                }
            }

            public void GetExtractBatch()
            {

            }

            public void GetAllExtractBatch()
            {

            }

            public void DeleteExtractBatch()
            {

            }
        }

        public class Upload
        {
            HttpContext _httpCtx_current;
            public UploadData _uploadData;
            Object DAL;
            string Query = "";
            string finId = "";
            int userId = 0;
            string userName = "";
            bool isOracle = true;
            public Upload(HttpContext httpCtx_current)
            {
                _httpCtx_current = httpCtx_current;
                if (_httpCtx_current.Session["General_DB"].ToString() == "1")
                {
                    DAL = new OracleDAL(_httpCtx_current.Session);
                    isOracle = true;
                }
                else if (_httpCtx_current.Session["General_DB"].ToString() == "2")
                {
                    DAL = new SqlDAL(_httpCtx_current.Session);
                    isOracle = false;
                }
                finId = _httpCtx_current.Session["FinId"].ToString();
                userName = _httpCtx_current.Session["UserName"].ToString().ToUpper();
                userId = Convert.ToInt32(_httpCtx_current.Session["UserId"].ToString());
            }

            public void AddUploadBatch(UploadData uploadData)
            {
                _uploadData = uploadData;
                Query = "INSERT INTO RECON_BATCH_UPLD (\"ID\",USER_ID, USER_NAME, BATCH_ID, E_BATCH_ID, PE_BATCH_ID, ENTRY_DTIME, UPLOADED_FILES, FIN_ID) VALUES ((SELECT CASE WHEN COUNT(1)=0 THEN 1 ELSE MAX(\"ID\")+1 END AS NEW_ID FROM RECON_BATCH_UPLD),'" + userId + "','" + userName + "','" + string.Format("{0}_{1:N}", "u", Guid.NewGuid()) + "','TBD','TBD',TO_DATE('" + _uploadData.dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "','YYYY-MM-DD HH24:MI:SS'),'" + _uploadData.uploaded_files + "','" + finId + "')";

                if (isOracle)
                {
                    ((OracleDAL)DAL).ExecuteDML(Query, CommandType.Text);
                }
                else
                {
                    ((SqlDAL)DAL).ExecuteDML(Query, CommandType.Text);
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
            public UploadProcess(HttpContext httpCtx_current)
            {
                _httpCtx_current = httpCtx_current;
                if (_httpCtx_current.Session["General_DB"].ToString() == "1")
                {
                    DAL = new OracleDAL(_httpCtx_current.Session);
                    isOracle = true;
                }
                else if (_httpCtx_current.Session["General_DB"].ToString() == "2")
                {
                    DAL = new SqlDAL(_httpCtx_current.Session);
                    isOracle = false;
                }
                finId = _httpCtx_current.Session["FinId"].ToString();
                userName = _httpCtx_current.Session["UserName"].ToString().ToUpper();
                userId = Convert.ToInt32(_httpCtx_current.Session["UserId"].ToString());
            }

            public void AddUploadProcBatch(UploadProcessData uploadProcessData)
            {
                //  " + string.Format("{0}_{1:N}", "u", Guid.NewGuid()) + "
                _uploadProcessData = uploadProcessData;
                Query = "INSERT INTO RECON_BATCH_UPLD_PROC (\"ID\",USER_ID, USER_NAME, TBL_NAME, UPLOAD_FILE_NAME, BATCH_FILE_NAME, DATA_FILE_NAME, CTRL_FILE_NAME, ERRORLOG_FILE_NAME, ENTRY_DTIME, IS_BATCH, FIN_ID) VALUES ((SELECT CASE WHEN COUNT(1)=0 THEN 1 ELSE MAX(\"ID\")+1 END AS NEW_ID FROM RECON_BATCH_UPLD_PROC),'" + userId + "','" + userName + "','" + _uploadProcessData.tbl_name + "','" + _uploadProcessData.upload_file_name + "','" + _uploadProcessData.batch_file_name + "','" + _uploadProcessData.data_file_name + "','" + _uploadProcessData.ctrl_file_name + "','" + _uploadProcessData.errorlog_file_name + "',TO_DATE('" + _uploadProcessData.dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "','YYYY-MM-DD HH24:MI:SS'),'N','" + finId + "')";

                if (isOracle)
                {
                    ((OracleDAL)DAL).ExecuteDML(Query, CommandType.Text);
                }
                else
                {
                    ((SqlDAL)DAL).ExecuteDML(Query, CommandType.Text);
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

        public class PreReconciled
        {
            HttpContext _httpCtx_current;
            public PreReconciledData _preReconciledData;
            Object DAL;
            string Query = "";
            string finId = "";
            int userId = 0;
            string userName = "";
            bool isOracle = true;
            public PreReconciled(HttpContext httpCtx_current)
            {
                _httpCtx_current = httpCtx_current;

                if (_httpCtx_current.Session["General_DB"].ToString() == "1")
                {
                    DAL = new OracleDAL(_httpCtx_current.Session);
                    isOracle = true;
                }
                else if (_httpCtx_current.Session["General_DB"].ToString() == "2")
                {
                    DAL = new SqlDAL(_httpCtx_current.Session);
                    isOracle = false;
                }
                finId = _httpCtx_current.Session["FinId"].ToString();
                userName = _httpCtx_current.Session["UserName"].ToString().ToUpper();
                userId = Convert.ToInt32(_httpCtx_current.Session["UserId"].ToString());
            }

            public void AddPreReconciledBatch(PreReconciledData preReconciledData)
            {
                _preReconciledData = preReconciledData;
                Query = "INSERT INTO RECON_BATCH_PRECONCILED (\"ID\",USER_ID, USER_NAME, BATCH_ID, U_BATCH_ID, E_BATCH_ID, PE_BATCH_ID, ENTRY_DTIME, PRECONCILED_FILES, FIN_ID) VALUES ((SELECT CASE WHEN COUNT(1)=0 THEN 1 ELSE MAX(\"ID\")+1 END AS NEW_ID FROM RECON_BATCH_PRECONCILED),'" + userId + "','" + userName + "','" + _preReconciledData.batch_id + "','TBD','TBD','TBD',TO_DATE('" + _preReconciledData.dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "','YYYY-MM-DD HH24:MI:SS'),'" + _preReconciledData.pre_reconciled_files + "','" + finId + "')";

                if (isOracle)
                {
                    ((OracleDAL)DAL).ExecuteDML(Query, CommandType.Text);
                }
                else
                {
                    ((SqlDAL)DAL).ExecuteDML(Query, CommandType.Text);
                }
            }

            public void GetPreReconciledBatch()
            {

            }

            public void GetAllPreReconciledBatch()
            {

            }

            public void DeletePreReconciledBatch()
            {

            }
        }

        public class ReconTable
        {
            HttpContext _httpCtx_current;
            public ReconTableData _reconTableData;
            Object DAL;
            string Query = "";
            string finId = "";
            int userId = 0;
            string userName = "";
            bool isOracle = true;
            public ReconTable(HttpContext httpCtx_current)
            {
                _httpCtx_current = httpCtx_current;

                if (_httpCtx_current.Session["General_DB"].ToString() == "1")
                {
                    DAL = new OracleDAL(_httpCtx_current.Session);
                    isOracle = true;
                }
                else if (_httpCtx_current.Session["General_DB"].ToString() == "2")
                {
                    DAL = new SqlDAL(_httpCtx_current.Session);
                    isOracle = false;
                }
                finId = _httpCtx_current.Session["FinId"].ToString();
                userName = _httpCtx_current.Session["UserName"].ToString().ToUpper();
                userId = Convert.ToInt32(_httpCtx_current.Session["UserId"].ToString());
            }

            public void AddReconTableBatch(ReconTableData reconTableData)
            {
                _reconTableData = reconTableData;
                Query = "INSERT INTO RECON_BATCH_RECONTBL (\"ID\",USER_ID, USER_NAME, BATCH_ID, PR_BATCH_ID, RECON_TBL_NAME, ENTRY_DTIME, IS_RECONCILED, FIN_ID) VALUES ((SELECT CASE WHEN COUNT(1)=0 THEN 1 ELSE MAX(\"ID\")+1 END AS NEW_ID FROM RECON_BATCH_UPLD),'" + userId + "','" + userName + "','" + _reconTableData.batch_id + "','" + _reconTableData.pr_batch_id + "','" + _reconTableData.recon_table_name + "',TO_DATE('" + _reconTableData.dateTime.ToString("yyyy-MM-dd HH:mm:ss") + "','YYYY-MM-DD HH24:MI:SS'),'" + (_reconTableData.is_reconciled ? "Y" : "N") + "','" + finId + "')";

                if (isOracle)
                {
                    ((OracleDAL)DAL).ExecuteDML(Query, CommandType.Text);
                }
                else
                {
                    ((SqlDAL)DAL).ExecuteDML(Query, CommandType.Text);
                }
            }

            public void GetReconTableBatch()
            {

            }

            public void GetAllReconTableBatch()
            {

            }

            public void DeleteReconTableBatch()
            {

            }
        }
    }
}