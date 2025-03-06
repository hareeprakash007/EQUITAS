using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;
using System.Data;
using ReconDAL;
using Recon_Common;
using System.IO;
using System.Data.SqlClient;
using System.Data.OracleClient;
namespace StarRECON.App_Class
{
    public class BankConfiguration_New : ActivityLog
    {

        string Qry;
        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        string Msg = string.Empty;
        string Query;
        public BankConfiguration_New()
        {
            Qry = string.Empty;
        }
        public void FinIdPopulation(DropDownList ddlFinId)
        {
            try
            {
                String Qry = "";
                Qry = "SELECT FIN_ID,FIN_NAME FROM RECON_FINANCIAL WHERE (FIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "' OR PFIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "')";
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);


                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                ddlFinId.DataSource = dt;
                ddlFinId.DataTextField = "FIN_NAME";
                ddlFinId.DataValueField = "FIN_ID";
                ddlFinId.DataBind();
                ddlFinId.Items.Insert(0, new ListItem("--None--", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        public bool CheckBankCode(string finid, string bankCode, string reportname)
        {


            try
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "select count(*) from RECON_MAIL_BANK_CONFIGURATION where BANK_CODE='" + bankCode + "' and REPORT_NAME='" + reportname + "'";
                if (DAL.ReturnScalar(Query, CommandType.Text) == "0")
                    return false;
                else
                    return true;

            }
            catch (Exception Ex)
            {
                Ex.Message.ToString();
                return false;
            }

        }
        public void Report_Name(DropDownList ddlReportName)
        {
            try
            {
                String Qry = "";
                Qry = "select REPORT_NAME,REPORT_ID from RECON_REPORTS_LIST WHERE REPORT_GROUP_ID IN ('277','306','317','318') AND SEND_MAIL IS NOT NULL AND SEND_MAIL!='N' AND TXN_TYPE IS NOT NULL";
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);


                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                ddlReportName.DataSource = dt;
                ddlReportName.DataTextField = "REPORT_NAME";
                ddlReportName.DataValueField = "REPORT_ID";
                ddlReportName.DataBind();
                ddlReportName.Items.Insert(0, new ListItem("--None--", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        public bool CheckBankCodeFileName(string bankCode, string FileName)
        {


            try
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "select count(*) from RECON_MAIL_TRANSFER_CONFIG where BANK_CODE='" + bankCode + "' and FILE_NAME='" + FileName + "'";
                if (DAL.ReturnScalar(Query, CommandType.Text) == "0")
                    return false;
                else
                    return true;

            }
            catch (Exception Ex)
            {
                Ex.Message.ToString();
                return false;
            }

        }

        public string InsertBankConfig(string Fid, string bankName, string bankAlias, string bankCode, string txn_type, string toMailID, string ccMailID, string Status, string Rname, string Subject, string body)
        {
            string Query1 = string.Empty;
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string SNumber = DAL.ReturnScalar("SELECT NVL(MAX(SNO)+1,1) from RECON_MAIL_BANK_CONFIGURATION", CommandType.Text).ToString();
            Query = "INSERT INTO RECON_MAIL_BANK_CONFIGURATION(SNO,FIN_ID,BANK_NAME,BANK_ALIAS,BANK_CODE,TXN_TYPE,TO_MAIL_ADDRESS,CC_MAIL_ADDRESS,STATUS,REPORT_NAME,SUBJECT,MAILBODY) VALUES('" + SNumber + "','" + Fid + "','" + bankName + "','" + bankAlias + "','" + bankCode + "','" + txn_type + "','" + toMailID + "','" + ccMailID + "','" + Status + "','" + Rname + "','" + Subject + "','" + body + "')";
            DAL.ExecuteDML(Query, CommandType.Text);
            Query1 = "INSERT INTO RECON_CONFIG_BANKNAME(SNO,FIN_ID,BANK_NAME,BANK_ALIAS,BANK_CODE,TXN_TYPE,TO_MAIL_ADDRESS,CC_MAIL_ADDRESS,STATUS,REPORT_NAME,SUBJECT,MAILBODY) VALUES('" + SNumber + "','" + Fid + "','" + bankName + "','" + bankAlias + "','" + bankCode + "','" + txn_type + "','" + toMailID + "','" + ccMailID + "','" + Status + "','" + Rname + "','" + Subject + "','" + body + "')";
            DAL.ExecuteDML(Query1, CommandType.Text);
            Msg = "Bank Configuration Details Saved Successfully!!!!";
            return Msg;

        }
        public string UpdateBankConfig(string Fid, string bankName, string bankAlias, string bankCode, string txn_type, string toMailID, string ccMailID, string Status, string Rname, string Subject, string body)
        {
            try
            {
                string Query1 = string.Empty;
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "UPDATE RECON_MAIL_BANK_CONFIGURATION SET TO_MAIL_ADDRESS='" + toMailID + "',CC_MAIL_ADDRESS='" + ccMailID + "', STATUS='" + Status + "', TXN_TYPE='" + txn_type + "',BANK_NAME='" + bankName + "',BANK_ALIAS='" + bankAlias + "',REPORT_NAME='" + Rname + "',SUBJECT='" + Subject + "',MAILBODY='" + body + "' WHERE BANK_CODE='" + bankCode + "'";
                DAL.ExecuteDML(Query, CommandType.Text);
                Query1 = "UPDATE RECON_CONFIG_BANKNAME SET TO_MAIL_ADDRESS='" + toMailID + "',CC_MAIL_ADDRESS='" + ccMailID + "', STATUS='" + Status + "', TXN_TYPE='" + txn_type + "',BANK_NAME='" + bankName + "',BANK_ALIAS='" + bankAlias + "',REPORT_NAME='" + Rname + "',SUBJECT='" + Subject + "',MAILBODY='" + body + "' WHERE BANK_CODE='" + bankCode + "'";
                DAL.ExecuteDML(Query1, CommandType.Text);
                Msg = "Bank Configuration Details Updated Successfully!!!!";
                return Msg;
            }
            catch (Exception ex)
            {
                DAL.RollbackTransaction();
                return ex.Message.ToString();
            }
        }

        public string InsertBankMailConfig(string FID, string BankCode, string BankName, string ToMail, string CcMail, string FileType, string RptName, string MailSub, string BodyCnt, string FrmDate, string ToDate, string FileName, string txntype)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string SNumber = DAL.ReturnScalar("SELECT NVL(MAX(SNO)+1,1) from RECON_MAIL_BANK_CONFIGURATION", CommandType.Text).ToString();
            Query = "INSERT INTO RECON_MAIL_TRANSFER_CONFIG(FIN_ID,BANK_CODE,BANK_NAME,TO_MAIL_ADDRESS,CC_MAIL_ADDRESS,FILE_TYPE,REPORT_NAME,MAIL_SUBJECT,MAIL_BODY_CONTENT,FROM_DATE,TODATE,FILE_NAME,USER_NAME,REPORT_GEN_DATE,TXN_TYPE) VALUES('" + FID + "','" + BankCode + "','" + BankName + "','" + ToMail + "','" + CcMail + "','" + FileType + "','" + RptName + "','" + MailSub + "','" + BodyCnt + "','" + FrmDate + "','" + ToDate + "','" + FileName + "','" + HttpContext.Current.Session["UserName"].ToString() + "',(select sysdate from dual),'" + txntype + "')";
            DAL.ExecuteDML(Query, CommandType.Text);
            Msg = "Bank Mail Configuration Created Successfully!!!!";
            return Msg;


        }

        public string UpdateBankMailConfig(string FID, string BankCode, string BankName, string ToMail, string CcMail, string FileType, string RptName, string MailSub, string BodyCnt, string FrmDate, string ToDate, string FileName, string txntype)
        {
            //UPDATE RECON_MAIL_TRANSFER_CONFIG set FIN_ID = '',BANK_CODE = '',BANK_NAME = '',TO_MAIL_= '',CC_MAIL_ADDRESS = '',FILE_TYPE = '',
            //REPORT_NAME = '',MAIL_SUBJECT = '',MAIL_BODY_CONTENT = '',FROM_DATE = '',TODATE = '',FILE_NAME = ''

            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string SNumber = DAL.ReturnScalar("SELECT NVL(MAX(SNO)+1,1) from RECON_MAIL_BANK_CONFIGURATION", CommandType.Text).ToString();
            Query = "UPDATE RECON_MAIL_TRANSFER_CONFIG set FIN_ID = '" + FID + "',BANK_CODE = '" + BankCode + "',BANK_NAME = '" + BankName + "',TO_MAIL_ADDRESS= '" + ToMail + "',CC_MAIL_ADDRESS = '" + CcMail + "',FILE_TYPE = '" + FileType + "',REPORT_NAME = '" + RptName + "',MAIL_SUBJECT = '" + MailSub + "',MAIL_BODY_CONTENT = '" + BodyCnt + "',FROM_DATE = '" + FrmDate + "',TODATE = '" + ToDate + "',FILE_NAME = '" + FileName + "' where BANK_CODE='" + BankCode + "' and FILE_NAME = '" + FileName + "'";
            DAL.ExecuteDML(Query, CommandType.Text);
            Msg = "Bank Mail Configuration Updated Successfully!!!!";
            return Msg;


        }

        public void UpdateBankMailStatus(string FID, string BankCode, string FileName, string txntype)
        {
            //UPDATE RECON_MAIL_TRANSFER_CONFIG set FIN_ID = '',BANK_CODE = '',BANK_NAME = '',TO_MAIL_= '',CC_MAIL_ADDRESS = '',FILE_TYPE = '',
            //REPORT_NAME = '',MAIL_SUBJECT = '',MAIL_BODY_CONTENT = '',FROM_DATE = '',TODATE = '',FILE_NAME = ''

            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string SNumber = DAL.ReturnScalar("SELECT NVL(MAX(SNO)+1,1) from RECON_MAIL_BANK_CONFIGURATION", CommandType.Text).ToString();
            Query = "UPDATE RECON_MAIL_TRANSFER_CONFIG set MAIL_SEND_DATE = (select sysdate from dual)  where BANK_CODE = '" + BankCode + "' and FILE_NAME = '" + FileName + "' and TXN_TYPE='" + txntype + "'";
            DAL.ExecuteDML(Query, CommandType.Text);



        }





        public void BankMailConfigurationGrid(GridView gv, string FinId, string ddltxntype)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "select FIN_ID,BANK_NAME,BANK_ALIAS,BANK_CODE,TXN_TYPE,TO_MAIL_ADDRESS,CC_MAIL_ADDRESS,STATUS,REPORT_NAME,SUBJECT,MAILBODY from RECON_MAIL_BANK_CONFIGURATION where FIN_ID='" + FinId + "' AND TXN_TYPE='" + ddltxntype + "' ";
            DataTable dt = new DataTable();
            DAL.ReturnDataTable(Query, CommandType.Text, dt);

            if (dt.Rows.Count != 0)
            {
                gv.DataSource = dt;
                gv.DataBind();
            }
            else
            {
                gv.DataSource = dt;
                gv.DataBind();
            }
            dt.Clear();
        }

        public void BankMailConfigGrid(GridView gv, string FinId, string BankName, string txntype)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            if (BankName != "1")
            {
                Query = "select BANK_CODE,FILE_NAME from RECON_MAIL_TRANSFER_CONFIG where FIN_ID='" + FinId + "' and BANK_NAME='" + BankName + "' and USER_NAME='" + HttpContext.Current.Session["UserName"].ToString() + "' and TXN_TYPE='" + txntype + "' and MAIL_SEND_DATE is null ";
            }
            else if (BankName == "1")
            {
                Query = "select BANK_CODE,FILE_NAME from RECON_MAIL_TRANSFER_CONFIG where FIN_ID='" + FinId + "'  and USER_NAME='" + HttpContext.Current.Session["UserName"].ToString() + "' and TXN_TYPE='" + txntype + "' and MAIL_SEND_DATE is null ";
            }
            DataTable dt = new DataTable();
            DAL.ReturnDataTable(Query, CommandType.Text, dt);

            if (dt.Rows.Count != 0)
            {
                gv.DataSource = dt;
                gv.DataBind();
            }
            else
            {
                gv.DataSource = dt;
                gv.DataBind();
            }
            dt.Clear();
        }

        public DataTable BankMailConfigdetails(string Filename, string Bankcode, string FinId, string txntype)
        {
            DataTable filedet = new DataTable();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "select * from RECON_MAIL_TRANSFER_CONFIG where FIN_ID='" + FinId + "' and BANK_CODE='" + Bankcode + "' and FILE_NAME='" + Filename + "'  and USER_NAME='" + HttpContext.Current.Session["UserName"].ToString() + "' and TXN_TYPE='" + txntype + "' and MAIL_SEND_DATE is null";
            DataTable dt = new DataTable();
            DAL.ReturnDataTable(Query, CommandType.Text, filedet);


            return filedet;
        }

        public void Write(string messgeText, string filePath)
        {

            using (StreamWriter w = File.AppendText(filePath))
            {
                //Log(ENCRYPT.EncryptText(messgeText), w);

                //LogEncwithDateTime(messgeText, w); // ENCRYPTING LOG MESSAGE INCLUDING WITH DATE AND TIME

                try
                {
                    w.WriteLine("{0} {1} : {2} ", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), messgeText);
                    w.Flush();
                    w.Close();
                }
                catch (Exception ex)
                {
                    ex.ToString();
                    //Write(PageName + "ChkLoginDetails Exception -->" + ex.Message, LogFilepath);

                }

            }
        }

        ////////////////////////////////////////////

        public void BindBankName(DropDownList ddlBankName)
        {
            try
            {
                String Qry = "";
                Qry = "select BANK_NAME,BANK_CODE from RECON_MAIL_BANK_CONFIGURATION where FIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "' and STATUS ='ACTIVE'";
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);


                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                ddlBankName.DataSource = dt;
                ddlBankName.DataTextField = "BANK_NAME";
                ddlBankName.DataValueField = "BANK_CODE";
                ddlBankName.DataBind();
                ddlBankName.Items.Insert(0, new ListItem("---Select---", "0"));
                ddlBankName.Items.Insert(1, new ListItem("ALL", "1"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        DataTable dt = new DataTable();
        public DataTable BindToMailID(string ddlBankName, string txntype)
        {
            try
            {
                String Qry = "";
                Qry = "select TO_MAIL_ADDRESS,BANK_CODE from RECON_MAIL_BANK_CONFIGURATION where FIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "' and BANK_CODE ='" + ddlBankName + "' and TXN_TYPE='" + txntype + "'";

                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);


                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return dt;
        }

        public DataTable BindCCMailID(string ddlBankName, string txntype)
        {
            DataTable dt1 = new DataTable();
            try
            {
                String Qry = "";
                Qry = "select CC_MAIL_ADDRESS,BANK_CODE from RECON_MAIL_BANK_CONFIGURATION where FIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "' and BANK_CODE ='" + ddlBankName + "' and TXN_TYPE='" + txntype + "'";

                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt1);


                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt1);
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return dt1;
        }

        public DataTable BindReportName(string txntype)
        {
            try
            {
                String Qry = "";
                Qry = "SELECT REPORT_ID,REPORT_NAME FROM RECON_REPORTS_LIST where TXN_TYPE='" + txntype + "' and SEND_MAIL='Y'";

                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);


                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return dt;
        }

        public DataTable BindBankNamedetails(string txntype)
        {
            DataTable dt11 = new DataTable();
            try
            {
                String Qry = "";
                Qry = "select * from RECON_MAIL_BANK_CONFIGURATION where FIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "' and STATUS ='ACTIVE' and TXN_TYPE='" + txntype + "' and TO_MAIL_ADDRESS is not null";
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt11);
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return dt11;
        }

        public void BankFileGenerationGrid(GridView gv, string FinId, string bankName, string fileName)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "select FIN_ID,BANK_NAME,BANK_CODE,TO_MAIL_ADDRESS,CC_MAIL_ADDRESS,STATUS from RECON_MAIL_BANK_CONFIGURATION where FIN_ID='" + FinId + "' ";
            DataTable dt = new DataTable();
            DAL.ReturnDataTable(Query, CommandType.Text, dt);

            if (dt.Rows.Count != 0)
            {
                gv.DataSource = dt;
                gv.DataBind();
            }
            else
            {
                gv.DataSource = dt;
                gv.DataBind();
            }
            dt.Clear();
        }

        public DataSet GetQueryResult(string FromDate, string ToDate, string FinID)
        {
            DataSet dt = new DataSet();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string query = "SELECT * FROM RECON_UPLOADINFO WHERE fin_id='" + FinID + "' AND FDATE BETWEEN '" + FromDate + "' AND '" + ToDate + "'";
                DAL.ReturnDataSet(query, CommandType.Text, dt);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string query = "SELECT * FROM RECON_UPLOADINFO WHERE fin_id='" + FinID + "' AND FDATE BETWEEN '" + FromDate + "' AND '" + ToDate + "'";
                DAL.ReturnDataSet(query, CommandType.Text, dt);
            }
            return dt;
        }
        public DataTable GetQueryResult1(string FromDate, string ToDate, string FinID, string txntype, string Bankcode, string reportid)
        {
            DataTable dt = new DataTable();
            DataTable dtproc = new DataTable();
            dtproc = GetProcName(reportid);
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            try
            {
                if (txntype == "DISPUTE")
                {
                    OracleParameter[] param = new OracleParameter[6];
                    param[0] = new OracleParameter("P_SettlementFromDate", FromDate.ToUpper());
                    param[1] = new OracleParameter("P_SettlementToDate", ToDate.ToUpper());
                    param[2] = new OracleParameter("P_IssBank", Bankcode);
                    param[3] = new OracleParameter("P_AcqBank", "0");
                    param[4] = new OracleParameter("P_TextField", "");
                    param[5] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
                    param[5].Size = 255;
                    param[5].Direction = ParameterDirection.Output;
                    DAL.ReturnDataTable(dtproc.Rows[0]["REPORT_DB_OBJECT_NAME"].ToString(), CommandType.StoredProcedure, dt, param);
                }
                else if (txntype == "ATM-POS")
                {
                    OracleParameter[] param = new OracleParameter[5];
                    param[0] = new OracleParameter("P_TransactionFromDate", FromDate.ToUpper());
                    param[1] = new OracleParameter("P_TransactionToDate", ToDate.ToUpper());
                    param[2] = new OracleParameter("P_IssBank", Bankcode);
                    param[3] = new OracleParameter("P_AcqBank", "0");
                    param[4] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
                    param[4].Size = 255;
                    param[4].Direction = ParameterDirection.Output;
                    DAL.ReturnDataTable(dtproc.Rows[0]["REPORT_DB_OBJECT_NAME"].ToString(), CommandType.StoredProcedure, dt, param);
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return dt;
        }

        public DataTable GetProcName(string reportid)
        {
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Qry = "select REPORT_DB_OBJECT_NAME FROM RECON_REPORTS_LIST where REPORT_ID='" + reportid + "'";
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Qry = "select REPORT_DB_OBJECT_NAME FROM RECON_REPORTS_LIST where REPORT_ID='" + reportid + "'";
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);

            }
            return dt;

        }
        public void GetProcNameNew(string reportName)
        {
            DataSet DS = new DataSet();
            DataTable dt = new DataTable();
            DataTable dtReport = new DataTable();
            Query = "SELECT REPORT_NAME,REPORT_TYPE,REPORT_FILENAME,REPORT_SELECT_FIELDS,REPORT_DATASET,REPORT_DB_OBJECT_NAME,REPORT_DB_OBJECT_TYPE,REPORT_DB_OBJECT_PARAM FROM RECON_REPORTS_LIST WHERE REPORT_ID='" + reportName + "' AND REPORT_STATUS='E'";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dtReport);
                //Write(PageName + ":- RenderReport() Query=" + Query);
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
                    //Check Report File Exists or not
                    if (!File.Exists(HttpContext.Current.Server.MapPath(@"Report\") + ReportFileName))
                    {
                        string ErrorMsg = "Report file not found ";
                        return;
                    }

                    //Write(PageName + ":- RenderReport() Query=" + Query);
                    HttpContext.Current.Session["ReportName"] = ReportName;
                    HttpContext.Current.Session["ReportFileName"] = ReportFileName;
                    HttpContext.Current.Session["DataSetName"] = DataSetName;
                    HttpContext.Current.Session["ReportDBObjectType"] = ReportDBObjectType;
                    HttpContext.Current.Session["ReportType"] = ReportType;
                    if (ReportDBObjectType == "P")
                    {
                        HttpContext.Current.Session["ProcQry"] = ReportDBObjectName;
                        // HttpContext.Current.Session["ProcParam"] = OracleRptParamFormation(ReportDBObjectParam);
                    }

                    else
                    {
                        DAL.ReturnDataSet(HttpContext.Current.Session["InlineReport"].ToString(), CommandType.Text, DS);
                    }
                }
            }
            // return dt;

        }



        public DataSet Exportdata()
        {
            DataSet DS = new DataSet();
            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);

                ReportDBObjectType = HttpContext.Current.Session["ReportDBObjectType"].ToString();



                SqlParameter[] sqlparam = (SqlParameter[])HttpContext.Current.Session["ProcParam"];
                if (ReportDBObjectType == "P")
                    DAL.ReturnDataSet(HttpContext.Current.Session["ProcQry"].ToString(), CommandType.StoredProcedure, DS, sqlparam);

                else if (ReportDBObjectType == "V")
                {
                    DAL.ReturnDataSet(HttpContext.Current.Session["ViewQry"].ToString(), CommandType.Text, DS);
                }
                else
                {
                    DAL.ReturnDataSet(HttpContext.Current.Session["InlineReport"].ToString(), CommandType.Text, DS);
                }
            }
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);

                string ReportDBObjectType = HttpContext.Current.Session["ReportDBObjectType"].ToString();
                OracleParameter[] sqlparam = (OracleParameter[])HttpContext.Current.Session["ProcParam"];
                if (ReportDBObjectType == "P")
                    //DAL.ReturnDataSet(HttpContext.Current.Session["ProcQry"].ToString(), CommandType.StoredProcedure, DS, sqlparam);
                    DAL.ReturnDataSet(HttpContext.Current.Session["ProcQry"].ToString(), CommandType.StoredProcedure, DS, sqlparam);
                else if (ReportDBObjectType == "V")
                {
                    DAL.ReturnDataSet(HttpContext.Current.Session["ViewQry"].ToString(), CommandType.Text, DS);
                }
                else
                {
                    DAL.ReturnDataSet(HttpContext.Current.Session["InlineReport"].ToString(), CommandType.Text, DS);
                }

            }
            return DS;
        }
        private string ReportFileName = string.Empty;
        private string ReportName = string.Empty;
        private string ReportLogoPath = string.Empty;
        private string DataSetName = string.Empty;
        private string ReportDBObjectName = string.Empty;
        private string ReportDBObjectType = string.Empty;
        private string ReportType = string.Empty;
        private string ReportDBObjectParam = string.Empty;
        private string ReportSelectFields = string.Empty;

        public void ExporttoExcel(DataTable table)
        {
            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.ClearContent();
            HttpContext.Current.Response.ClearHeaders();
            HttpContext.Current.Response.Buffer = true;
            HttpContext.Current.Response.ContentType = "application/ms-excel";
            //HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
            HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment;filename=Reports.xls");

            HttpContext.Current.Response.Charset = "utf-8";
            HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");
            //sets font
            HttpContext.Current.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
            HttpContext.Current.Response.Write("<BR><BR><BR>");
            //sets the table border, cell spacing, border color, font of the text, background, foreground, font height
            HttpContext.Current.Response.Write("<Table border='1' bgColor='#ffffff' " +
              "borderColor='#000000' cellSpacing='0' cellPadding='0' " +
              "style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR>");
            //am getting my grid's column headers
            int columnscount = table.Columns.Count;

            for (int j = 0; j < columnscount; j++)
            {      //write in new column
                HttpContext.Current.Response.Write("<Td>");
                //Get column headers  and make it as bold in excel columns
                HttpContext.Current.Response.Write("<B>");
                //HttpContext.Current.Response.Write(GridView_Result.Columns[j].HeaderText.ToString());
                HttpContext.Current.Response.Write(table.Columns[j].ColumnName.ToString());
                HttpContext.Current.Response.Write("</B>");
                HttpContext.Current.Response.Write("</Td>");
            }
            HttpContext.Current.Response.Write("</TR>");
            foreach (DataRow row in table.Rows)
            {//write in new row
                HttpContext.Current.Response.Write("<TR>");
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    HttpContext.Current.Response.Write("<Td>");
                    HttpContext.Current.Response.Write(row[i].ToString());
                    HttpContext.Current.Response.Write("</Td>");
                }

                HttpContext.Current.Response.Write("</TR>");
            }
            HttpContext.Current.Response.Write("</Table>");
            HttpContext.Current.Response.Write("</font>");
            HttpContext.Current.Response.Flush();
            //HttpContext.Current.Server.MapPath(@"Files\Excel_File");
            HttpContext.Current.Response.End();


        }
    }
    public class BankStatus_New : ActivityLog
    {
        string Qry;
        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        string Msg = string.Empty;
        string Query;
        public BankStatus_New()
        {
            Qry = string.Empty;
        }
        public void REPORT_NAME(DropDownList ddlReportName)
        {
            try
            {
                String Qry = "";
                Qry = "select REPORT_NAME,REPORT_ID from RECON_REPORTS_LIST";
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);


                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                ddlReportName.DataSource = dt;
                ddlReportName.DataTextField = "REPORT_NAME";
                ddlReportName.DataValueField = "REPORT_ID";
                ddlReportName.DataBind();
                ddlReportName.Items.Insert(0, new ListItem("--None--", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        public void REPORT_NAMES(DropDownList ddlReportName, string searchQuery)
        {
            try
            {
                String Qry = "";
                Qry = "select REPORT_NAME,REPORT_ID from RECON_REPORTS_LIST";
                if (!string.IsNullOrEmpty(searchQuery))
                {
                    Qry += " where REPORT_NAME like '%' || :searchQuery || '%'";
                }
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTables(Qry, CommandType.Text, dt, searchQuery);


                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                ddlReportName.DataSource = dt;
                ddlReportName.DataTextField = "REPORT_NAME";
                ddlReportName.DataValueField = "REPORT_ID";
                ddlReportName.DataBind();
                ddlReportName.Items.Insert(0, new ListItem("--None--", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }


        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        public string ExtractpathGrid(GridView gv)
        {
            try
            {
                string PathDetails = string.Empty;
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    //PathDetails = DAL.ReturnScalar("SELECT MAIL_PATH,BANK_NAME FROM RECON_MAIL_BANK_CONFIGURATION WHERE TXN_TYPE='" + txn_type + "' AND REPORT_NAME='" + rptname + "'", CommandType.Text);
                    PathDetails = DAL.ReturnScalar("select EXTRACT_PATH from RECON_API_PATHINFO", CommandType.Text);
                }
                else
                {

                }
                return PathDetails;
            }
            catch (Exception Ex)
            {
                Write("" + Ex.Message);
                return "";
            }
        }
        public void BankReportStatusGrid(GridView gv, string FinId, string ddltxntype, string IssuerAcquirer)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            //Query = "SELECT REPORT_NAME,SEND_MAIL,MAIL_PATH,TXN_TYPE from RECON_REPORTS_LIST WHERE REPORT_GROUP_ID IN ('277','306','317','318','1') AND SEND_MAIL IS NOT NULL AND SEND_MAIL!='N' AND TXN_TYPE IS NOT NULL";
            Query = "SELECT REPORT_NAME,SEND_MAIL,MAIL_PATH,TXN_TYPE,ISSUER_ACQUIRER from RECON_REPORTS_LIST WHERE SEND_MAIL IS NOT NULL AND SEND_MAIL!='N' AND TXN_TYPE IS NOT NULL";
            DataTable dt = new DataTable();
            DAL.ReturnDataTable(Query, CommandType.Text, dt);

            if (dt.Rows.Count != 0)
            {
                gv.DataSource = dt;
                gv.DataBind();
            }
            else
            {
                gv.DataSource = dt;
                gv.DataBind();
            }
            dt.Clear();
        }
        public void BindTxnType(DropDownList ddl)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT DEVICE_NAME,DEVICE_ID from RECON_LOOKUP_DEVICE_TYPE WHERE STATUS='A'";
            DataTable dt = new DataTable();
            DAL.ReturnDataTable(Query, CommandType.Text, dt);

            ddl.DataSource = dt;
            ddl.DataTextField = "DEVICE_NAME";
            ddl.DataValueField = "DEVICE_ID";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        //public string InsertBankStatus(string Fid,string txn_type,string Status)
        //{
        //    string Query1 = string.Empty;
        //    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //    string SNumber = DAL.ReturnScalar("SELECT NVL(MAX(SNO)+1,1) from RECON_MAIL_BANK_CONFIGURATION", CommandType.Text).ToString();
        //    Query = "INSERT INTO RECON_REPORTS_LIST(SNO,FIN_ID,TXN_TYPE,STATUS) VALUES('" + SNumber + "','" + Fid + "','" + txn_type + "','" + Status + "')";
        //    DAL.ExecuteDML(Query, CommandType.Text);
        //    Msg = "Bank Report Status Details Saved Successfully!!!!";
        //    return Msg;

        //}
        //public string UpdateBankStatus(string RNAME, string txn_type, string Status)
        //{
        //    try
        //    {
        //        string Query1 = string.Empty;
        //        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //        Query = "UPDATE RECON_REPORTS_LIST SET SEND_MAIL='" + Status + "', TXN_TYPE='" + txn_type + "' WHERE REPORT_NAME='" + RNAME + "'";
        //        DAL.ExecuteDML(Query, CommandType.Text);
        //        Msg = "Bank Report Status Details Updated Successfully!!!!";
        //        return Msg;
        //    }
        //    catch (Exception ex)
        //    {
        //        DAL.RollbackTransaction();
        //        return ex.Message.ToString();
        //    }
        //}
        public string UpdateBankStatus(string RNAME, string txn_type, string Mailpath, string Status, string IssuerAcquirer)
        {
            try
            {
                string Msg = string.Empty;
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);

                string IssuerAcquirerValue;

                if (IssuerAcquirer == "Y")
                {
                    IssuerAcquirerValue = "A,I";
                }
                else if (IssuerAcquirer == "N")
                {
                    IssuerAcquirerValue = "N";
                }
                else
                {
                    IssuerAcquirerValue = IssuerAcquirer; // This handles any other cases if needed
                }

                // Define the query with parameters
                string Query = "UPDATE RECON_REPORTS_LIST SET SEND_MAIL=:Status, TXN_TYPE=:txn_type, MAIL_PATH=:Mailpath, Issuer_Acquirer=:IssuerAcquirer WHERE REPORT_NAME=:RNAME";

                // Create parameters
                var parameters = new List<OracleParameter>
        {
            new OracleParameter(":Status", Status),
            new OracleParameter(":txn_type", txn_type),
            new OracleParameter(":Mailpath", Mailpath),
            new OracleParameter(":IssuerAcquirer", IssuerAcquirerValue),
            new OracleParameter(":RNAME", RNAME)
        };

                // Execute the query
                DAL.ExecuteDML(Query, CommandType.Text, parameters.ToArray());

                Msg = "Bank Report Status Details Updated Successfully!!!!";
                return Msg;
            }
            catch (Exception ex)
            {
                DAL.RollbackTransaction();
                return ex.Message.ToString();
            }
        }
        //public string UpdateBankStatus(string RNAME, string txn_type, string Mailpath, string Status, string IssuerAcquirer)
        //{
        //    try
        //    {
        //        string Query1 = string.Empty;
        //        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //        if (IssuerAcquirer == "Y")
        //        {
        //            Query = "UPDATE RECON_REPORTS_LIST SET SEND_MAIL='" + Status + "', TXN_TYPE='" + txn_type + "',MAIL_PATH='" + Mailpath + "',IssuerAcquirer='" + IssuerAcquirer + "' WHERE REPORT_NAME='" + RNAME + "'";
        //        }
        //        else if (IssuerAcquirer == "N")
        //        {
        //          Query = "UPDATE RECON_REPORTS_LIST SET SEND_MAIL='" + Status + "', TXN_TYPE='" + txn_type + "',MAIL_PATH='" + Mailpath + "',IssuerAcquirer='" + IssuerAcquirer + "' WHERE REPORT_NAME='" + RNAME + "'";
        //        }
        //        DAL.ExecuteDML(Query, CommandType.Text);
        //        Msg = "Bank Report Status Details Updated Successfully!!!!";
        //        return Msg;
        //    }
        //    catch (Exception ex)
        //    {
        //        DAL.RollbackTransaction();
        //        return ex.Message.ToString();
        //    }
        //}
    }
    public class BankName_New : ActivityLog
    {
        string Qry;
        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        string Msg = string.Empty;
        string Query;
        public BankName_New()
        {
            Qry = string.Empty;
        }
        public void REPORT_NAME(DropDownList ddlReportName)
        {
            try
            {
                String Qry = "";
                Qry = "select REPORT_NAME,REPORT_ID from RECON_REPORTS_LIST WHERE REPORT_GROUP_ID IN ('277','306','317','318')";
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);


                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                ddlReportName.DataSource = dt;
                ddlReportName.DataTextField = "REPORT_NAME";
                ddlReportName.DataValueField = "REPORT_ID";
                ddlReportName.DataBind();
                ddlReportName.Items.Insert(0, new ListItem("--None--", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        public DataTable GetSmtpConfig()
        {
            DataTable dt = new DataTable();
            try
            {
                String Qry = "";
                Qry = "SELECT * from RECON_MAIL_SMTP";

                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);


                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return dt;
        }
        public void FinIdBankName(DropDownList ddlFinId)
        {
            try
            {
                String Qry = "";
                Qry = "SELECT FIN_ID,FIN_NAME FROM RECON_FINANCIAL WHERE (FIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "' OR PFIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "')";
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);


                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                ddlFinId.DataSource = dt;
                ddlFinId.DataTextField = "FIN_NAME";
                ddlFinId.DataValueField = "FIN_ID";
                ddlFinId.DataBind();
                ddlFinId.Items.Insert(0, new ListItem("--None--", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        public void BankNameGrid(GridView gv, string FinId)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT FIN_ID,BANK_CODE,BANK_NAME,BANK_ALIAS,STATUS from RECON_CONFIG_BANKNAME WHERE FIN_ID='" + FinId + "'";
            DataTable dt = new DataTable();
            DAL.ReturnDataTable(Query, CommandType.Text, dt);

            if (dt.Rows.Count != 0)
            {
                gv.DataSource = dt;
                gv.DataBind();
            }
            else
            {
                gv.DataSource = dt;
                gv.DataBind();
            }
            dt.Clear();
        }
        public string InsertBankName_config(string Fid, string bankName, string bankAlias, string bankCode, string Status)
        {
            string Query1 = string.Empty;
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string SNumber = DAL.ReturnScalar("SELECT NVL(MAX(SNO)+1,1) from RECON_MAIL_BANK_CONFIGURATION", CommandType.Text).ToString();
            Query1 = "INSERT INTO RECON_CONFIG_BANKNAME(SNO,FIN_ID,BANK_NAME,BANK_CODE,BANK_ALIAS,STATUS) VALUES('" + SNumber + "','" + Fid + "','" + bankName + "','" + bankCode + "','" + bankAlias + "','" + Status + "')";
            DAL.ExecuteDML(Query1, CommandType.Text);
            Msg = "Bank Name Configuration Details Saved Successfully!!!!";
            return Msg;

        }


        public string UpdateBankName_config(string Fid, string bankName, string bankAlias, string bankCode, string Status)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "UPDATE RECON_CONFIG_BANKNAME set FIN_ID = '" + Fid + "',BANK_CODE = '" + bankCode + "',BANK_NAME = '" + bankName + "',BANK_ALIAS='" + bankAlias + "' where BANK_CODE='" + bankCode + "'";
            DAL.ExecuteDML(Query, CommandType.Text);
            Msg = "Bank Name Configuration Updated Successfully!!!!";
            return Msg;


        }
        public bool CheckBankconfigCode(string fin_id, string bankCode)
        {


            try
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "select count(*) from RECON_MAIL_TRANSFER_CONFIG where BANK_CODE='" + bankCode + "' and fin_id='" + fin_id + "'";
                if (DAL.ReturnScalar(Query, CommandType.Text) == "0")
                    return false;
                else
                    return true;

            }
            catch (Exception Ex)
            {
                Ex.Message.ToString();
                return false;
            }

        }
    }
    public class BankReportAdd_New : ActivityLog
    {
        string Qry;
        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        string Msg = string.Empty;
        string Query;
        public BankReportAdd_New()
        {
            Qry = string.Empty;
        }
        public void FinIdReportPopulation(DropDownList ddlFinId)
        {
            try
            {
                String Qry = "";
                Qry = "SELECT FIN_ID,FIN_NAME FROM RECON_FINANCIAL WHERE (FIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "' OR PFIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "')";
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);


                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                ddlFinId.DataSource = dt;
                ddlFinId.DataTextField = "FIN_NAME";
                ddlFinId.DataValueField = "FIN_ID";
                ddlFinId.DataBind();
                ddlFinId.Items.Insert(0, new ListItem("--None--", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        public void Report_Name1(DropDownList ddlReportName)
        {
            try
            {
                String Qry = "";
                Qry = "select REPORT_NAME,REPORT_ID from RECON_REPORTS_LIST";
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);


                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                ddlReportName.DataSource = dt;
                ddlReportName.DataTextField = "REPORT_NAME";
                ddlReportName.DataValueField = "REPORT_ID";
                ddlReportName.DataBind();
                ddlReportName.Items.Insert(0, new ListItem("--None--", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        public void BindTxnType(DropDownList ddl)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT DEVICE_NAME,DEVICE_ID from RECON_LOOKUP_DEVICE_TYPE WHERE STATUS='A'";
            DataTable dt = new DataTable();
            DAL.ReturnDataTable(Query, CommandType.Text, dt);

            ddl.DataSource = dt;
            ddl.DataTextField = "DEVICE_NAME";
            ddl.DataValueField = "DEVICE_ID";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        public void BankReportMailGrid(GridView gv, string FinId, string ddltxntype)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "select FIN_ID,TXN_TYPE,TO_MAIL_ADDRESS,CC_MAIL_ADDRESS,SUBJECT,MAILBODY,REPORT_NAME,STATUS from RECON_MAIL_BANK_CONFIGURATION where FIN_ID='" + FinId + "' AND TXN_TYPE='" + ddltxntype + "' AND TO_MAIL_ADDRESS IS NOT NULL ";
            DataTable dt = new DataTable();
            DAL.ReturnDataTable(Query, CommandType.Text, dt);

            if (dt.Rows.Count != 0)
            {
                gv.DataSource = dt;
                gv.DataBind();
            }
            else
            {
                gv.DataSource = dt;
                gv.DataBind();
            }
            dt.Clear();
        }
        public bool CheckBankCodeReport(string finid, string ddlRptName, string ddlTxnType)
        {


            try
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "select count(*) from RECON_MAIL_BANK_CONFIGURATION where  REPORT_NAME ='" + ddlRptName + "' AND TXN_TYPE='" + ddlTxnType + "'";
                if (DAL.ReturnScalar(Query, CommandType.Text) == "0")
                    return false;
                else
                    return true;

            }
            catch (Exception Ex)
            {
                Ex.Message.ToString();
                return false;
            }

        }
        public void Report_Name(DropDownList ddlReportName, string txn_type)
        {
            try
            {
                String Qry = "";
                Qry = "select REPORT_NAME,REPORT_ID from RECON_REPORTS_LIST WHERE  TXN_TYPE IS NOT NULL AND TXN_TYPE='" + txn_type + "'";
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);


                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                ddlReportName.DataSource = dt;
                ddlReportName.DataTextField = "REPORT_NAME";
                ddlReportName.DataValueField = "REPORT_ID";
                ddlReportName.DataBind();
                ddlReportName.Items.Insert(0, new ListItem("--Select--", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        public void Bank_Name(DropDownList ddlReportName)
        {
            try
            {
                String Qry = "";
                Qry = "SELECT BANK_NAME,BANK_CODE FROM RECON_CONFIG_BANKNAME WHERE FIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "'";
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);


                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                ddlReportName.DataSource = dt;
                ddlReportName.DataTextField = "BANK_NAME";
                ddlReportName.DataValueField = "BANK_CODE";
                ddlReportName.DataBind();
                ddlReportName.Items.Insert(0, new ListItem("--Select--", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        public DataTable GetSmtpConfig()
        {
            DataTable dt = new DataTable();
            try
            {
                String Qry = "";
                Qry = "SELECT * from RECON_MAIL_SMTP";

                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);


                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return dt;
        }


        public string InsertReportMail(string Fid, string txn_type, string toMailID, string ccMailID, string Status, string Rname, string Subject, string body, string frmAdd, string FrmAddPswd, string smtpHost, string smtpPort)
        {
            string Query1 = string.Empty;
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string SNumber = DAL.ReturnScalar("SELECT NVL(MAX(SNO)+1,1) from RECON_MAIL_BANK_CONFIGURATION", CommandType.Text).ToString();
            Query = "INSERT INTO RECON_MAIL_BANK_CONFIGURATION(SNO,FIN_ID,TXN_TYPE,TO_MAIL_ADDRESS,CC_MAIL_ADDRESS,STATUS,REPORT_NAME,SUBJECT,MAILBODY,SMTP_HOST,SMTP_PORT,FROM_ADDRESS,SENDER_PASSWORD) VALUES('" + SNumber + "','" + Fid + "','" + txn_type + "','" + toMailID + "','" + ccMailID + "','" + Status + "','" + Rname + "','" + Subject + "','" + body + "','" + smtpHost + "','" + smtpPort + "','" + frmAdd + "','" + FrmAddPswd + "')";
            DAL.ExecuteDML(Query, CommandType.Text);
            Msg = "Bank Mail Report Details Saved Successfully!!!!";
            return Msg;

        }
        public string UpdateReportMail(string Fid, string txn_type, string toMailID, string ccMailID, string Status, string Rname, string Subject, string body, string frmAdd, string FrmAddPswd, string smtpHost, string smtpPort)
        {
            try
            {
                string Query1 = string.Empty;
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "UPDATE RECON_MAIL_BANK_CONFIGURATION SET TO_MAIL_ADDRESS='" + toMailID + "',CC_MAIL_ADDRESS='" + ccMailID + "', STATUS='" + Status + "', TXN_TYPE='" + txn_type + "',REPORT_NAME='" + Rname + "',MAILBODY='" + body + "',FROM_ADDRESS='" + frmAdd + "',SENDER_PASSWORD='" + FrmAddPswd + "',SMTP_HOST='" + smtpHost + "',SMTP_PORT='" + smtpPort + "' WHERE  FIN_ID='" + Fid + "' AND TXN_TYPE='" + txn_type + "' and REPORT_NAME='" + Rname + "'";
                DAL.ExecuteDML(Query, CommandType.Text);
                Msg = "Bank Mail Report Details Updated Successfully!!!!";
                return Msg;
            }
            catch (Exception ex)
            {
                DAL.RollbackTransaction();
                return ex.Message.ToString();
            }
        }
    }
    public class BL_Send_Mail : ActivityLog
    {
        string Qry;
        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        string Msg = string.Empty;
        string Query;
        public BL_Send_Mail()
        {
            Qry = string.Empty;
        }
        public void BindTxnType(DropDownList ddl)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT DEVICE_NAME,DEVICE_ID from RECON_LOOKUP_DEVICE_TYPE WHERE STATUS='A'";
            DataTable dt = new DataTable();
            DAL.ReturnDataTable(Query, CommandType.Text, dt);

            ddl.DataSource = dt;
            ddl.DataTextField = "DEVICE_NAME";
            ddl.DataValueField = "DEVICE_ID";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        public void FinIdReportPopulation(DropDownList ddlFinId)
        {
            try
            {
                String Qry = "";
                Qry = "SELECT FIN_ID,FIN_NAME FROM RECON_FINANCIAL WHERE (FIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "' OR PFIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "')";
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);


                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                ddlFinId.DataSource = dt;
                ddlFinId.DataTextField = "FIN_NAME";
                ddlFinId.DataValueField = "FIN_ID";
                ddlFinId.DataBind();
                ddlFinId.Items.Insert(0, new ListItem("--None--", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        public void gvdatamail(GridView gv, string FinId, string ddltxntype)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "select FIN_ID,TXN_TYPE,BANK_NAME,TO_MAIL_ADDRESS,CC_MAIL_ADDRESS,SUBJECT,MAILBODY,REPORT_NAME,STATUS from RECON_MAIL_BANK_CONFIGURATION where FIN_ID='" + FinId + "' AND TXN_TYPE='" + ddltxntype + "' AND TO_MAIL_ADDRESS IS NOT NULL ";
            DataTable dt = new DataTable();
            DAL.ReturnDataTable(Query, CommandType.Text, dt);

            if (dt.Rows.Count != 0)
            {
                gv.DataSource = dt;
                gv.DataBind();
            }
            else
            {
                gv.DataSource = dt;
                gv.DataBind();
            }
            dt.Clear();
        }
        public DataTable BindBankNamedetails(string txntype)
        {
            DataTable dt11 = new DataTable();
            try
            {
                String Qry = "";
                Qry = "select * from RECON_MAIL_BANK_CONFIGURATION where FIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "' and STATUS ='ACTIVE' and TXN_TYPE='" + txntype + "' and TO_MAIL_ADDRESS is not null";
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt11);
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return dt11;
        }
        public void Report_Name(DropDownList ddlReportName, string ddltxn_type)
        {
            try
            {
                String Qry = "";
                Qry = "SELECT DISTINCT REPORT_NAME FROM RECON_MAIL_BANK_CONFIGURATION WHERE TXN_TYPE='" + ddltxn_type + "' AND REPORT_NAME IS NOT NULL";
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);


                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                ddlReportName.DataSource = dt;
                ddlReportName.DataTextField = "REPORT_NAME";
                //ddlReportName.DataValueField = "";
                ddlReportName.DataBind();
                ddlReportName.Items.Insert(0, new ListItem("--Select--", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        public void BindReportNameDetails(DropDownList ddlReport_Name)
        {
            try
            {
                String Qry = "";
                Qry = "SELECT REPORT_NAME FROM RECON_MAIL_BANK_CONFIGURATION WHERE REPORT_NAME='" + ddlReport_Name + "' AND TO_MAIL_ADDRESS IS NOT NULL";
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);


                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                ddlReport_Name.DataSource = dt;
                ddlReport_Name.DataTextField = "REPORT_NAME";
                ddlReport_Name.DataValueField = "REPORT_NAME";
                ddlReport_Name.DataBind();
                ddlReport_Name.Items.Insert(0, new ListItem("---All---", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        public DataTable BindBankDetails(string txntype, string reportname)
        {
            DataTable dt = new DataTable();
            try
            {
                String Qry = "";
                // Qry = "SELECT TO_MAIL_ADDRESS,CC_MAIL_ADDRESS,SUBJECT,MAILBODY,MAIL_PATH FROM RECON_MAIL_BANK_CONFIGURATION WHERE BANK_NAME='" + ddlbank + "'";
                Qry = "SELECT DISTINCT A.TO_MAIL_ADDRESS,A.CC_MAIL_ADDRESS,A.SUBJECT,A.MAILBODY,B.MAIL_PATH FROM RECON_MAIL_BANK_CONFIGURATION A INNER JOIN RECON_REPORTS_LIST B ON A.REPORT_NAME=B.REPORT_NAME WHERE  A.TXN_TYPE ='" + txntype + "' and A.REPORT_NAME='" + reportname + "'";
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }

            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

            return dt;
        }

        public DataTable GetMailInfoDetails( string reportname, string txntype)
        {
            DataTable dt = new DataTable();
            try
            {
                String Qry = "";
                //Qry = "SELECT TO_MAIL_ADDRESS,CC_MAIL_ADDRESS,SUBJECT,MAILBODY,REPORT_NAME,BANK_NAME,MAIL_PATH,BANK_CODE FROM RECON_MAIL_BANK_CONFIGURATION WHERE BANK_CODE IN (" + bankCode + ")";
                Qry = "SELECT distinct A.TO_MAIL_ADDRESS,A.CC_MAIL_ADDRESS,A.SUBJECT,A.MAILBODY,A.REPORT_NAME,B.MAIL_PATH,A.FROM_ADDRESS,A.SENDER_PASSWORD FROM RECON_MAIL_BANK_CONFIGURATION  A INNER JOIN RECON_REPORTS_LIST B ON A.REPORT_NAME=B.REPORT_NAME WHERE  A.TXN_TYPE='" + txntype + "' and A.REPORT_NAME='" + reportname + "' ";
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }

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


        public string BindPathDetails(string txn_type, string rptname)//Fetching Path
        {
            try
            {
                string PathDetails = string.Empty;
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    //PathDetails = DAL.ReturnScalar("SELECT MAIL_PATH,BANK_NAME FROM RECON_MAIL_BANK_CONFIGURATION WHERE TXN_TYPE='" + txn_type + "' AND REPORT_NAME='" + rptname + "'", CommandType.Text);
                    PathDetails = DAL.ReturnScalar("SELECT DISTINCT B.MAIL_PATH FROM RECON_MAIL_BANK_CONFIGURATION A INNER JOIN RECON_REPORTS_LIST B ON A.REPORT_NAME=B.REPORT_NAME WHERE A.TXN_TYPE='" + txn_type + "' AND A.REPORT_NAME='" + rptname + "'", CommandType.Text);
                }
                else
                {

                }
                return PathDetails;
            }
            catch (Exception Ex)
            {
                Write("" + Ex.Message);
                return "";
            }
        }

        public DataTable BindBankCodeDetails(string txn_type, string rptname)//Fetching Path
        {
            DataTable dt = new DataTable();
            try
            {

                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable("SELECT BANK_CODE FROM RECON_MAIL_BANK_CONFIGURATION WHERE TXN_TYPE='" + txn_type + "' AND REPORT_NAME='" + rptname + "'", CommandType.Text, dt);
                    //"SELECT B.MAIL_PATH,A.BANK_NAME FROM RECON_MAIL_BANK_CONFIGURATION A INNER JOIN RECON_REPORTS_LIST B ON A.REPORT_NAME=B.REPORT_NAME 


                }
                else
                {

                }
                return dt;
            }
            catch (Exception Ex)
            {
                Write("" + Ex.Message);
                return dt;
            }
        }

        public string BindBankCodeDetails(string ddlbank)//Fetching Bank Code
        {
            try
            {
                string PathDetails = string.Empty;
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    PathDetails = DAL.ReturnScalar("SELECT BANK_CODE FROM RECON_MAIL_BANK_CONFIGURATION WHERE BANK_NAME='" + ddlbank + "'", CommandType.Text);
                }
                else
                {

                }
                return PathDetails;
            }
            catch (Exception Ex)
            {
                Write("" + Ex.Message);
                return "";
            }
        }

        public void Bank_Name(DropDownList ddlReportName)
        {
            try
            {
                String Qry = "";
                Qry = "SELECT BANK_NAME,BANK_CODE FROM RECON_CONFIG_BANKNAME WHERE FIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "'";
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);


                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                ddlReportName.DataSource = dt;
                ddlReportName.DataTextField = "BANK_NAME";
                ddlReportName.DataValueField = "BANK_CODE";
                ddlReportName.DataBind();
                ddlReportName.Items.Insert(0, new ListItem("--Select--", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }

        public string InsertReportMail(string Fid, string bankName, string bankcode, string txn_type, string toMailID, string ccMailID, string Status, string Rname, string Subject, string body)
        {
            string Query1 = string.Empty;
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string SNumber = DAL.ReturnScalar("SELECT NVL(MAX(SNO)+1,1) from RECON_MAIL_BANK_CONFIGURATION", CommandType.Text).ToString();
            Query = "INSERT INTO RECON_MAIL_BANK_CONFIGURATION(SNO,FIN_ID,BANK_NAME,BANK_CODE,TXN_TYPE,TO_MAIL_ADDRESS,CC_MAIL_ADDRESS,STATUS,REPORT_NAME,SUBJECT,MAILBODY) VALUES('" + SNumber + "','" + Fid + "','" + bankName + "','" + bankcode + "','" + txn_type + "','" + toMailID + "','" + ccMailID + "','" + Status + "','" + Rname + "','" + Subject + "','" + body + "')";
            DAL.ExecuteDML(Query, CommandType.Text);
            Msg = "Bank Mail Report Details Saved Successfully!!!!";
            return Msg;

        }
        public string UpdateReportMail(string Fid, string bankName, string bankcode, string txn_type, string toMailID, string ccMailID, string Status, string Rname, string Subject, string body)
        {
            try
            {
                string Query1 = string.Empty;
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "UPDATE RECON_MAIL_BANK_CONFIGURATION SET TO_MAIL_ADDRESS='" + toMailID + "',CC_MAIL_ADDRESS='" + ccMailID + "', STATUS='" + Status + "', TXN_TYPE='" + txn_type + "',BANK_NAME='" + bankName + "',BANK_CODE='" + bankcode + "',REPORT_NAME='" + Rname + "',SUBJECT='" + Subject + "',MAILBODY='" + body + "' WHERE BANK_NAME='" + bankName + "' AND FIN_ID='" + Fid + "'";
                DAL.ExecuteDML(Query, CommandType.Text);
                Msg = "Bank Mail Report Details Updated Successfully!!!!";
                return Msg;
            }
            catch (Exception ex)
            {
                DAL.RollbackTransaction();
                return ex.Message.ToString();
            }
        }
    }

    public class BL_Dispute_Status : ActivityLog
    {
        string Qry;
        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        string Msg = string.Empty;
        string Query;
        public BL_Dispute_Status()
        {
            Qry = string.Empty;
        }

        public void DisputePaid(GridView gv, string Fromdate, string To_date, string Refnum, string terminalID, string Amount, string ddlstatus)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string whereQry = "";
            if (Fromdate != "" && To_date != "")
            {
                whereQry = whereQry + "TXN_DATE BETWEEN '" + Fromdate + "' AND '" + To_date + "'";
            }
            if (Refnum != "")
            {
                if (whereQry != "")
                {
                    whereQry = whereQry + " AND REFNUM='" + Refnum + "'";
                }
                else
                {
                    whereQry = whereQry + "REFNUM='" + Refnum + "'";
                }

            }

            if (terminalID != "")
            {
                if (whereQry != "")
                {
                    whereQry = whereQry + " AND TERMINAL_ID='" + Refnum + "'";
                }
                else
                {
                    whereQry = whereQry + "TERMINAL_ID='" + Refnum + "'";

                }
            }

            if (Amount != "")
            {
                if (whereQry != "")
                {
                    whereQry = whereQry + " AND AMOUNT_SOURCE='" + Amount + "'";
                }
                else
                {
                    whereQry = whereQry + "AMOUNT_SOURCE='" + Amount + "'";


                }
            }

            if (whereQry != "")
            {
                whereQry = " WHERE " + whereQry;
            }
            if (ddlstatus == "P")
            {
                Query = "SELECT REFNUM_5 AS CASE_CODE,RESERVE_6 AS ISSUER_BANK,RESERVE_7 AS ACQ_BANK,TO_CHAR(TO_DATE(TXN_DATE,'DD-MM-YYYY'),'DD-MON-YY') AS TXN_DATE,REFNUM,TERMINAL_ID,AMOUNT_SOURCE,DEVICE_TYPE,PAN,ACQ_ISS_FLAG,CASE WHEN CARD_TYPE='P' THEN 'PAID' WHEN CARD_TYPE='L' THEN 'LATESETTLE' WHEN CARD_TYPE IS NULL THEN 'UNPAID' END AS DISPUTE_STATUS,A.TXN_UNIQUE_ID,B.RESERVE_19 AS POSTED_DATE,B.RESERVE_20 AS USER_NAME from RECON_DISPUTE_STATUS_AWB A INNER JOIN RECON_HOST_DISPUTE_DATA_F3 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID AND CARD_TYPE='P'" + whereQry;
            }
            else if (ddlstatus == "L")
            {
                Query = "SELECT REFNUM_5 AS CASE_CODE,RESERVE_6 AS ISSUER_BANK,RESERVE_7 AS ACQ_BANK,TO_CHAR(TO_DATE(TXN_DATE,'DD-MM-YYYY'),'DD-MON-YY') AS TXN_DATE,REFNUM,TERMINAL_ID,AMOUNT_SOURCE,DEVICE_TYPE,PAN,ACQ_ISS_FLAG,CASE WHEN CARD_TYPE='P' THEN 'PAID'  WHEN CARD_TYPE='L' THEN 'LATESETTLE' WHEN CARD_TYPE IS NULL THEN 'UNPAID' END AS DISPUTE_STATUS,A.TXN_UNIQUE_ID,B.RESERVE_19 AS POSTED_DATE,B.RESERVE_20 AS USER_NAME from RECON_DISPUTE_STATUS_AWB A INNER JOIN RECON_HOST_DISPUTE_DATA_F3 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID AND CARD_TYPE='L'" + whereQry;
            }
            else if (ddlstatus == "U")
            {
                Query = "SELECT REFNUM_5 AS CASE_CODE,RESERVE_6 AS ISSUER_BANK,RESERVE_7 AS ACQ_BANK,TO_CHAR(TO_DATE(TXN_DATE,'DD-MM-YYYY'),'DD-MON-YY') AS TXN_DATE,REFNUM,TERMINAL_ID,AMOUNT_SOURCE,DEVICE_TYPE,PAN,ACQ_ISS_FLAG,CASE WHEN CARD_TYPE='P' THEN 'PAID'  WHEN CARD_TYPE='L' THEN 'LATESETTLE' WHEN CARD_TYPE IS NULL THEN 'UNPAID' END AS DISPUTE_STATUS,A.TXN_UNIQUE_ID,B.RESERVE_19 AS POSTED_DATE,B.RESERVE_20 AS USER_NAME from RECON_DISPUTE_STATUS_AWB A INNER JOIN RECON_HOST_DISPUTE_DATA_F3 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID AND CARD_TYPE='L'" + whereQry;
            }


            DataTable dt = new DataTable();
            DAL.ReturnDataTable(Query, CommandType.Text, dt);

            if (dt.Rows.Count != 0)
            {
                CreateGridView(dt, gv);
            }
            else
            {
                CreateGridView(dt, gv);
            }
            dt.Clear();
        }


        public void DisputeUnPaid(GridView gv, string Fromdate, string To_date, string Refnum, string terminalID, string Amount, string ddlstatus)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string whereQry = "";
            if (Fromdate != "" && To_date != "")
            {
                whereQry = whereQry + "TXN_DATE BETWEEN '" + Fromdate + "' AND '" + To_date + "'";
            }
            if (Refnum != "")
            {
                if (whereQry != "")
                {
                    whereQry = whereQry + " AND REFNUM='" + Refnum + "'";
                }
                else
                {
                    whereQry = whereQry + "REFNUM='" + Refnum + "'";
                }

            }

            if (terminalID != "")
            {
                if (whereQry != "")
                {
                    whereQry = whereQry + " AND TERMINAL_ID='" + terminalID + "'";
                }
                else
                {
                    whereQry = whereQry + "TERMINAL_ID='" + terminalID + "'";

                }
            }

            if (Amount != "")
            {
                if (whereQry != "")
                {
                    whereQry = whereQry + " AND AMOUNT_SOURCE='" + Amount + "'";
                }
                else
                {
                    whereQry = whereQry + "AMOUNT_SOURCE='" + Amount + "'";


                }
            }

            if (whereQry != "")
            {
                whereQry = " WHERE " + whereQry;
            }
            //Query = "SELECT REFNUM_5 AS CASE_CODE,RESERVE_6 AS ISSUER_BANK,RESERVE_7 AS ACQ_BANK,TO_CHAR(TO_DATE(TXN_DATE,'DD-MM-YYYY'),'DD-MON-YY') AS TXN_DATE,REFNUM,TERMINAL_ID,AMOUNT_SOURCE,DEVICE_TYPE,PAN,ACQ_ISS_FLAG,CASE WHEN CARD_TYPE='P' THEN 'PAID'  WHEN CARD_TYPE='L' THEN 'LATESETTLE' WHEN CARD_TYPE IS NULL THEN 'UNPAID' END AS CARD_TYPE,A.TXN_UNIQUE_ID from RECON_HOST_PENDING_F3 A INNER JOIN RECON_HOST_DATA_F3 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID AND HOST_FLAG='M' AND NETWORK_NAME='PSS' AND ACQ_ISS_FLAG='I' and RESERVE_2 NOT LIKE '%Commisions%' AND HOST_REVERSAL_CODE IS NULL and  RESERVE_2 NOT LIKE '%Commission%'    AND MEMBER_FLAG IS NULL AND A.TXN_UNIQUE_ID NOT IN (SELECT TXN_UNIQUE_ID FROM RECON_DISPUTE_STATUS_AWB)" + whereQry + " UNION SELECT REFNUM_5 AS CASE_CODE,RESERVE_6 AS ISSUER_BANK,RESERVE_7 AS ACQ_BANK,TO_CHAR(TO_DATE(TXN_DATE,'DD-MM-YYYY'),'DD-MON-YY') AS TXN_DATE,REFNUM,TERMINAL_ID,AMOUNT_SOURCE,DEVICE_TYPE,PAN,ACQ_ISS_FLAG,CASE WHEN CARD_TYPE='P' THEN 'PAID'  WHEN CARD_TYPE='L' THEN 'LATESETTLE' WHEN CARD_TYPE IS NULL THEN 'UNPAID' END AS CARD_TYPE,A.TXN_UNIQUE_ID from RECON_HOST_PENDING_F3 A INNER JOIN RECON_HOST_DATA_F3 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID AND HOST_FLAG='M' AND DEVICE_TYPE='MWALLET' AND MEMBER_FLAG IS NULL AND A.TXN_UNIQUE_ID NOT IN (SELECT TXN_UNIQUE_ID FROM RECON_DISPUTE_STATUS_AWB)" + whereQry;
            //Query = Query + "  UNION  SELECT REFNUM_5 AS CASE_CODE,RESERVE_6 AS ISSUER_BANK,RESERVE_7 AS ACQ_BANK,TO_CHAR(TO_DATE(TXN_DATE,'DD-MM-YYYY'),'DD-MON-YY') AS TXN_DATE,REFNUM,TERMINAL_ID,AMOUNT_SOURCE,DEVICE_TYPE,PAN,ACQ_ISS_FLAG,CASE WHEN CARD_TYPE='P' THEN 'PAID'  WHEN CARD_TYPE='L' THEN 'LATESETTLE' WHEN CARD_TYPE IS NULL THEN 'UNPAID' END AS CARD_TYPE,A.TXN_UNIQUE_ID from RECON_HOST_PENDING_F3 A INNER JOIN RECON_HOST_DATA_F3 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID AND HOST_FLAG='M' AND ACQ_ISS_FLAG='I' and RESERVE_2 NOT LIKE '%Commisions%' AND HOST_REVERSAL_CODE IS NULL and RESERVE_2 NOT LIKE '%Commission%'  AND NETWORK_NAME='ENS' AND (REFNUM||PAN||TERMINAL_ID) NOT IN (SELECT (REFNUM||PAN||TERMINAL_ID)  FROM RECON_HOST_RVSL_PENDING_F3 ) AND (REFNUM||PAN||TERMINAL_ID) NOT IN (SELECT (REFNUM||PAN||TERMINAL_ID)  FROM RECON_HOST_RVSL_MATCHED_F3 ) and RESERVE_2 NOT IN (select RESERVE_2 from RECON_HOST_pending_F3 A INNER JOIN RECON_HOST_DATA_F3 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID where REFNUM LIKE 'REV%' and A.DEVICE_TYPE='A2A' ) AND A.TXN_UNIQUE_ID NOT IN (SELECT TXN_UNIQUE_ID FROM RECON_DISPUTE_STATUS_AWB)" + whereQry;

            Query = "SELECT REFNUM_5 AS CASE_CODE,RESERVE_6 AS ISSUER_BANK,RESERVE_7 AS ACQ_BANK,TO_CHAR(TO_DATE(TXN_DATE,'DD-MM-YYYY'),'DD-MON-YY') AS TXN_DATE,REFNUM,TERMINAL_ID,AMOUNT_SOURCE,DEVICE_TYPE,PAN,ACQ_ISS_FLAG,CASE WHEN CARD_TYPE='P' THEN 'PAID'  WHEN CARD_TYPE='L' THEN 'LATESETTLE' WHEN CARD_TYPE IS NULL THEN 'UNPAID' END AS CARD_TYPE,A.TXN_UNIQUE_ID from RECON_HOST_PENDING_F3 A INNER JOIN RECON_HOST_DATA_F3 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID AND HOST_FLAG='M' AND NETWORK_NAME='PSS' AND ACQ_ISS_FLAG='I' and RESERVE_2 NOT LIKE '%Commisions%' AND HOST_REVERSAL_CODE IS NULL and  RESERVE_2 NOT LIKE '%Commission%'    AND MEMBER_FLAG IS NULL AND (A.REFNUM||A.AMOUNT_SOURCE||A.TXN_DATE||TERMINAL_ID) NOT IN (SELECT (REFNUM||AMOUNT_SOURCE||TXN_DATE||TERMINAL_ID) FROM RECON_DISPUTE_STATUS_AWB)" + whereQry + " UNION SELECT REFNUM_5 AS CASE_CODE,RESERVE_6 AS ISSUER_BANK,RESERVE_7 AS ACQ_BANK,TO_CHAR(TO_DATE(TXN_DATE,'DD-MM-YYYY'),'DD-MON-YY') AS TXN_DATE,REFNUM,TERMINAL_ID,AMOUNT_SOURCE,DEVICE_TYPE,PAN,ACQ_ISS_FLAG,CASE WHEN CARD_TYPE='P' THEN 'PAID'  WHEN CARD_TYPE='L' THEN 'LATESETTLE' WHEN CARD_TYPE IS NULL THEN 'UNPAID' END AS CARD_TYPE,A.TXN_UNIQUE_ID from RECON_HOST_PENDING_F3 A INNER JOIN RECON_HOST_DATA_F3 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID AND HOST_FLAG='M' AND DEVICE_TYPE='MWALLET' AND MEMBER_FLAG IS NULL AND (A.REFNUM||A.AMOUNT_SOURCE||A.TXN_DATE||TERMINAL_ID) NOT IN (SELECT (REFNUM||AMOUNT_SOURCE||TXN_DATE||TERMINAL_ID) FROM RECON_DISPUTE_STATUS_AWB)" + whereQry;
            Query = Query + "  UNION  SELECT REFNUM_5 AS CASE_CODE,RESERVE_6 AS ISSUER_BANK,RESERVE_7 AS ACQ_BANK,TO_CHAR(TO_DATE(TXN_DATE,'DD-MM-YYYY'),'DD-MON-YY') AS TXN_DATE,REFNUM,TERMINAL_ID,AMOUNT_SOURCE,DEVICE_TYPE,PAN,ACQ_ISS_FLAG,CASE WHEN CARD_TYPE='P' THEN 'PAID'  WHEN CARD_TYPE='L' THEN 'LATESETTLE' WHEN CARD_TYPE IS NULL THEN 'UNPAID' END AS CARD_TYPE,A.TXN_UNIQUE_ID from RECON_HOST_PENDING_F3 A INNER JOIN RECON_HOST_DATA_F3 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID AND HOST_FLAG='M' AND ACQ_ISS_FLAG='I' and RESERVE_2 NOT LIKE '%Commisions%' AND HOST_REVERSAL_CODE IS NULL and RESERVE_2 NOT LIKE '%Commission%'  AND NETWORK_NAME='ENS' AND (REFNUM||PAN||TERMINAL_ID) NOT IN (SELECT (REFNUM||PAN||TERMINAL_ID)  FROM RECON_HOST_RVSL_PENDING_F3 ) AND (REFNUM||PAN||TERMINAL_ID) NOT IN (SELECT (REFNUM||PAN||TERMINAL_ID)  FROM RECON_HOST_RVSL_MATCHED_F3 ) and RESERVE_2 NOT IN (select RESERVE_2 from RECON_HOST_pending_F3 A INNER JOIN RECON_HOST_DATA_F3 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID where REFNUM LIKE 'REV%' and A.DEVICE_TYPE='A2A' ) AND (A.REFNUM||A.AMOUNT_SOURCE||A.TXN_DATE||TERMINAL_ID) NOT IN (SELECT (REFNUM||AMOUNT_SOURCE||TXN_DATE||TERMINAL_ID) FROM RECON_DISPUTE_STATUS_AWB)" + whereQry;
            DataTable dt = new DataTable();
            DAL.ReturnDataTable(Query, CommandType.Text, dt);

            if (dt.Rows.Count != 0)
            {
                CreateGridView(dt, gv);
            }
            else
            {
                CreateGridView(dt, gv);
            }
            dt.Clear();
        }

        public void DisputeMwalletPaid(GridView gv, string Fromdate, string To_date, string Refnum, string terminalID, string Amount, string ddlstatus)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string whereQry = "";
            if (Fromdate != "" && To_date != "")
            {
                whereQry = whereQry + "TXN_DATE BETWEEN '" + Fromdate + "' AND '" + To_date + "'";
            }
            if (Refnum != "")
            {
                if (whereQry != "")
                {
                    whereQry = whereQry + " AND REFNUM='" + Refnum + "'";
                }
                else
                {
                    whereQry = whereQry + "REFNUM='" + Refnum + "'";
                }

            }

            if (Amount != "")
            {
                if (whereQry != "")
                {
                    whereQry = whereQry + " AND AMOUNT_SOURCE='" + Amount + "'";
                }
                else
                {
                    whereQry = whereQry + "AMOUNT_SOURCE='" + Amount + "'";


                }
            }

            if (whereQry != "")
            {
                whereQry = " WHERE " + whereQry;
            }
            if (ddlstatus == "P")
            {
                Query = "SELECT REFNUM_5 AS CASE_CODE,TO_CHAR(TO_DATE(TXN_DATE,'DD-MM-YYYY'),'DD-MON-YY') AS TXN_DATE,REFNUM,AMOUNT_SOURCE,DEVICE_TYPE,CASE WHEN CARD_TYPE='P' THEN 'PAID' WHEN CARD_TYPE='L' THEN 'LATESETTLE' WHEN CARD_TYPE IS NULL THEN 'UNPAID' END AS DISPUTE_STATUS,A.TXN_UNIQUE_ID,B.RESERVE_19 AS POSTED_DATE,B.RESERVE_20 AS USER_NAME from RECON_SWITCH_DISPUTE_AWB_F3 A INNER JOIN RECON_SWITCH_DISPUTE_DATA_F3 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID AND CARD_TYPE='P'" + whereQry;
            }
            else if (ddlstatus == "L")
            {
                Query = "SELECT REFNUM_5 AS CASE_CODE,TO_CHAR(TO_DATE(TXN_DATE,'DD-MM-YYYY'),'DD-MON-YY') AS TXN_DATE,REFNUM,AMOUNT_SOURCE,DEVICE_TYPE,CASE WHEN CARD_TYPE='P' THEN 'PAID' WHEN CARD_TYPE='L' THEN 'LATESETTLE' WHEN CARD_TYPE IS NULL THEN 'UNPAID' END AS DISPUTE_STATUS,A.TXN_UNIQUE_ID,B.RESERVE_19 AS POSTED_DATE,B.RESERVE_20 AS USER_NAME from RECON_SWITCH_DISPUTE_AWB_F3 A INNER JOIN RECON_SWITCH_DISPUTE_DATA_F3 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID  AND CARD_TYPE='L'" + whereQry;
            }
            else if (ddlstatus == "U")
            {
                Query = "SELECT REFNUM_5 AS CASE_CODE,TO_CHAR(TO_DATE(TXN_DATE,'DD-MM-YYYY'),'DD-MON-YY') AS TXN_DATE,REFNUM,AMOUNT_SOURCE,DEVICE_TYPE,CASE WHEN CARD_TYPE='P' THEN 'PAID'  WHEN CARD_TYPE='L' THEN 'LATESETTLE' WHEN CARD_TYPE IS NULL THEN 'UNPAID' END AS DISPUTE_STATUS,A.TXN_UNIQUE_ID from RECON_HOST_PENDING_F3 A INNER JOIN RECON_HOST_DATA_F3 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID AND HOST_FLAG='M' AND MEMBER_FLAG IS NULL AND A.TXN_UNIQUE_ID NOT IN (SELECT TXN_UNIQUE_ID FROM RECON_DISPUTE_STATUS_AWB)" + whereQry;
            }

            DataTable dt = new DataTable();
            DAL.ReturnDataTable(Query, CommandType.Text, dt);

            if (dt.Rows.Count != 0)
            {
                CreateGridView1(dt, gv);
            }
            else
            {
                CreateGridView1(dt, gv);
            }
            dt.Clear();
        }


        public void DisputeMwalletUnPaid(GridView gv, string Fromdate, string To_date, string Refnum, string terminalID, string Amount, string ddlstatus)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string whereQry = "";
            if (Fromdate != "" && To_date != "")
            {
                whereQry = whereQry + "TXN_DATE BETWEEN '" + Fromdate + "' AND '" + To_date + "'";
            }
            if (Refnum != "")
            {
                if (whereQry != "")
                {
                    whereQry = whereQry + " AND REFNUM='" + Refnum + "'";
                }
                else
                {
                    whereQry = whereQry + "REFNUM='" + Refnum + "'";
                }

            }


            if (Amount != "")
            {
                if (whereQry != "")
                {
                    whereQry = whereQry + " AND AMOUNT_SOURCE='" + Amount + "'";
                }
                else
                {
                    whereQry = whereQry + "AMOUNT_SOURCE='" + Amount + "'";


                }
            }

            if (whereQry != "")
            {
                whereQry = " WHERE " + whereQry;
            }
            //Query = "SELECT REFNUM_5 AS CASE_CODE,TO_CHAR(TO_DATE(TXN_DATE,'DD-MM-YYYY'),'DD-MON-YY') AS TXN_DATE,REFNUM,AMOUNT_SOURCE,DEVICE_TYPE,CASE WHEN CARD_TYPE='P' THEN 'PAID' WHEN CARD_TYPE='L' THEN 'LATESETTLE' WHEN CARD_TYPE IS NULL THEN 'UNPAID' END AS CARD_TYPE,A.TXN_UNIQUE_ID from RECON_SWITCH_PENDING_F3 A INNER JOIN RECON_SWITCH_DATA_F3 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID AND SWITCH_FLAG='M' AND HOST_FLAG IS NULL and (REFNUM||AMOUNT_SOURCE) NOT IN (SELECT (REFNUM||AMOUNT_SOURCE) FROM RECON_SWITCH_PENDING_F3 WHERE  SWITCH_REVERSAL_CODE is not null)   AND A.TXN_UNIQUE_ID NOT IN (SELECT TXN_UNIQUE_ID FROM RECON_SWITCH_DISPUTE_AWB_F3)" + whereQry;

            Query = "SELECT REFNUM_5 AS CASE_CODE,TO_CHAR(TO_DATE(TXN_DATE,'DD-MM-YYYY'),'DD-MON-YY') AS TXN_DATE,REFNUM,AMOUNT_SOURCE,DEVICE_TYPE,CASE WHEN CARD_TYPE='P' THEN 'PAID' WHEN CARD_TYPE='L' THEN 'LATESETTLE' WHEN CARD_TYPE IS NULL THEN 'UNPAID' END AS CARD_TYPE,A.TXN_UNIQUE_ID from RECON_SWITCH_PENDING_F3 A INNER JOIN RECON_SWITCH_DATA_F3 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID AND SWITCH_FLAG='M' AND HOST_FLAG IS NULL and (REFNUM||AMOUNT_SOURCE) NOT IN (SELECT (REFNUM||AMOUNT_SOURCE) FROM RECON_SWITCH_PENDING_F3 WHERE  SWITCH_REVERSAL_CODE is not null)   AND (A.REFNUM||A.AMOUNT_SOURCE||A.TXN_DATE) NOT IN (SELECT (A.REFNUM||A.AMOUNT_SOURCE||A.TXN_DATE) FROM RECON_SWITCH_DISPUTE_AWB_F3)" + whereQry;
            DataTable dt = new DataTable();
            DAL.ReturnDataTable(Query, CommandType.Text, dt);

            if (dt.Rows.Count != 0)
            {
                CreateGridView1(dt, gv);
            }
            else
            {
                CreateGridView1(dt, gv);
            }
            dt.Clear();
        }


        private void CreateGridView(DataTable dt, GridView gv)
        {


            if (dt.Rows.Count > 0)
            {



                if (gv.Columns.Count == 2)
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        BoundField boundField = new BoundField();
                        boundField.DataField = dt.Columns[i].ColumnName.ToString();
                        boundField.HeaderText = dt.Columns[i].ColumnName.ToString();
                        gv.Columns.Add(boundField);
                    }
                }

            }

            BindGridView(gv, dt);


        }


        private void CreateGridView1(DataTable dt, GridView gv)
        {


            if (dt.Rows.Count > 0)
            {



                if (gv.Columns.Count == 2)
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        BoundField boundField = new BoundField();
                        boundField.DataField = dt.Columns[i].ColumnName.ToString();
                        boundField.HeaderText = dt.Columns[i].ColumnName.ToString();
                        gv.Columns.Add(boundField);
                    }
                }

            }

            BindGridView1(gv, dt);


        }




        private void BindGridView(GridView gv, DataTable dt)
        {

            //gv.DataSource = "";
            gv.DataSource = dt;
            gv.DataBind();
        }


        private void BindGridView1(GridView gv, DataTable dt)
        {

            //gv.DataSource = "";
            gv.DataSource = dt;
            gv.DataBind();
        }



    }
}