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

namespace StarRecon
{
    public class BL_ComplaintRegister : ActivityLog
    {

        #region Properties
        private string _Complaint_ID;
        public string Complaint_ID
        {
            get
            {
                return _Complaint_ID;
            }
            set
            {
                _Complaint_ID = value;
            }
        }
        private string _Chargeback_ID;
        public string Chargeback_ID
        {
            get
            {
                return _Chargeback_ID;
            }
            set
            {
                _Chargeback_ID = value;
            }
        }
        private string _Date_Of_Claim;
        public string Date_Of_Claim
        {
            get
            {
                return _Date_Of_Claim;
            }
            set
            {
                _Date_Of_Claim = value;
            }
        }
        private string _Bank;
        public string Bank
        {
            get
            {
                return _Bank;
            }
            set
            {
                _Bank = value;
            }

        }
        private string _Network;
        public string Network
        {
            get
            {
                return _Network;
            }
            set
            {
                _Network = value;
            }

        }
        private string _CHN;
        public string CHN
        {
            get
            {
                return _CHN;
            }
            set
            {
                _CHN = value;
            }
        }
        private string _Ac_No;
        public string Ac_No
        {
            get
            {
                return _Ac_No;
            }
            set
            {
                _Ac_No = value;
            }

        }
        private string _Cust_Name;
        public string Cust_Name
        {
            get
            {
                return _Cust_Name;
            }
            set
            {
                _Cust_Name = value;
            }

        }
        private string _CUST_MAILID;
        public string Cust_MailID
        {
            get
            {
                return _CUST_MAILID;
            }
            set
            {
                _CUST_MAILID = value;
            }

        }
        private string _CUST_MOBILENO;
        public string Cust_MobileNo
        {
            get
            {
                return _CUST_MOBILENO;
            }
            set
            {
                _CUST_MOBILENO = value;
            }
        }
        private string _TXN_AMOUNT;
        public string Txn_Amount
        {
            get
            {
                return _TXN_AMOUNT;
            }
            set
            {
                _TXN_AMOUNT = value;
            }

        }
        private string _DISP_AMT;
        public string Disp_Amt
        {
            get
            {
                return _DISP_AMT;
            }
            set
            {
                _DISP_AMT = value;
            }
        }
        private string _CLAIM_AMT;
        public string Claim_Amt
        {
            get
            {
                return _CLAIM_AMT;
            }
            set
            {
                _CLAIM_AMT = value;
            }
        }
        private string _TXN_DATE;
        public string Txn_Date
        {
            get
            {
                return _TXN_DATE;
            }
            set
            {
                _TXN_DATE = value;
            }
        }
        private string _REFNUM;
        public string RefNum
        {
            get
            {
                return _REFNUM;
            }
            set
            {
                _REFNUM = value;
            }
        }
        private string _TERM_ID;
        public string Term_ID
        {
            get
            {
                return _TERM_ID;
            }
            set
            {
                _TERM_ID = value;
            }
        }
        private string _NARRATION;
        public string Narration
        {
            get
            {
                return _NARRATION;
            }
            set
            {
                _NARRATION = value;
            }
        }
        private string _BRANCH_NAME;
        public string Branch_Name
        {
            get
            {
                return _BRANCH_NAME;
            }
            set
            {
                _BRANCH_NAME = value;
            }
        }
        private string _Complaint_Type;
        public string Complaint_Type
        {
            get
            {
                return _Complaint_Type;
            }
            set
            {
                _Complaint_Type = value;
            }
        }
        private string _COMPLAINT_STATUS;
        public string Complaint_status
        {
            get
            {
                return _COMPLAINT_STATUS;
            }
            set
            {
                _COMPLAINT_STATUS = value;
            }

        }
        private string _DATE_OF_UPDATE;
        public string Date_of_update
        {
            get
            {
                return _DATE_OF_UPDATE;
            }
            set
            {
                _DATE_OF_UPDATE = value;
            }
        }
        private string _TRANSACTION_STATUS;
        public string Transaction_status
        {
            get
            {
                return _TRANSACTION_STATUS;
            }
            set
            {
                _TRANSACTION_STATUS = value;
            }
        }
        private string _BRANCH_CODE;
        public string Branch_Code
        {
            get
            {
                return _BRANCH_CODE;
            }
            set
            {
                _BRANCH_CODE = value;
            }

        }
        private string _FIN_ID;
        public string FinID
        {
            get
            {
                return _FIN_ID;
            }
            set
            {
                _FIN_ID = value;
            }
        }
        private string _SEQNO;
        public string SeqNo
        {
            get
            {
                return _SEQNO;
            }
            set
            {
                _SEQNO = value;
            }
        }
        private string _FUND_TRN_FLAG;
        public string FundTrnFlag
        {
            get
            {
                return _FUND_TRN_FLAG;
            }
            set
            {
                _FUND_TRN_FLAG = value;
            }
        }
        private string _CREATE_USER;
        public string CreateUser
        {
            get
            {
                return _CREATE_USER;
            }
            set
            {
                _CREATE_USER = value;

            }
        }
        private string _EDIT_USER;
        public string EditUser
        {
            get
            {
                return _EDIT_USER;
            }
            set
            {
                _EDIT_USER = value;
            }
        }
        private string _ErrorMsg;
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
        private string _DeviceType;
        public string DeviceType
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
        private string _TYPE;
        public string TYPE
        {
            get
            {
                return _TYPE;
            }
            set
            {
                _TYPE = value;
            }
        }

        private string _REASONCODE;
        public string REASONCODE
        {
            get
            {
                return _REASONCODE;
            }
            set
            {
                _REASONCODE = value;
            }
        }

        private string _REMARKS;
        public string REMARKS
        {
            get
            {
                return _REMARKS;
            }
            set
            {
                _REMARKS = value;
            }
        }

        #endregion
        #region Constructor
        public BL_ComplaintRegister()
        {

        }
        #endregion
        #region Methods
        public void ManipulateComplaint()
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                SqlParameter[] parm = new SqlParameter[27];
                parm[0] = new SqlParameter("@FIN_ID", HttpContext.Current.Session["FinID"].ToString());
                parm[1] = new SqlParameter("@COMPLAINT_ID", Complaint_ID);
                parm[2] = new SqlParameter("@CHARGEBACK_ID", Chargeback_ID);
                parm[3] = new SqlParameter("@DATE_OF_CLAIM", Date_Of_Claim);
                parm[4] = new SqlParameter("@Bank", Bank);
                parm[5] = new SqlParameter("@Network", Network);
                parm[6] = new SqlParameter("@Chn", CHN);
                parm[7] = new SqlParameter("@Ac_No", Ac_No);
                parm[8] = new SqlParameter("@CUST_NAME", Cust_Name);
                parm[9] = new SqlParameter("@Cust_MailID", Cust_MailID);
                parm[10] = new SqlParameter("@Cust_MobileNO", Cust_MobileNo);
                parm[11] = new SqlParameter("@Txn_Amount", Txn_Amount);
                parm[12] = new SqlParameter("@Disp_Amt", Disp_Amt);
                parm[13] = new SqlParameter("@Claim_Amt", Claim_Amt);
                parm[14] = new SqlParameter("@Txn_Date", Txn_Date);
                parm[15] = new SqlParameter("@Refnum", RefNum);
                parm[16] = new SqlParameter("@Term_ID", Term_ID);
                parm[17] = new SqlParameter("@Narration", Narration);
                parm[18] = new SqlParameter("@Branch_Name", Branch_Name);
                parm[19] = new SqlParameter("@SEQNO", SeqNo);
                parm[20] = new SqlParameter("@UserName", HttpContext.Current.Session["UserName"].ToString());
                parm[21] = new SqlParameter("@DeviceType", DeviceType);
                parm[22] = new SqlParameter("@UserMode", HttpContext.Current.Session["MODE"].ToString());
                parm[23] = new SqlParameter("@OutMsg", SqlDbType.VarChar, 1000);
                parm[23].Direction = ParameterDirection.Output;
                parm[24] = new SqlParameter("@Reason", REASONCODE);
                parm[25] = new SqlParameter("@Remarks", REMARKS);
                parm[26] = new SqlParameter("@TypeFlag", TYPE);
                DAL.ExecuteDML("Proc_Manipulate_Complaint", CommandType.StoredProcedure, parm);
                ErrorMsg = Convert.ToString(parm[23].Value);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                OracleParameter[] parm = new OracleParameter[24];
                parm[0] = new OracleParameter("COMPLAINT_ID", Complaint_ID);
                parm[1] = new OracleParameter("DATE_OF_CLAIM", Date_Of_Claim);
                parm[2] = new OracleParameter("BANK", Bank);
                parm[3] = new OracleParameter("NETWORK_NAME", Network);
                parm[4] = new OracleParameter("CHN", CHN);
                parm[5] = new OracleParameter("AC_NO", Ac_No);
                parm[6] = new OracleParameter("CUST_NAME", Cust_Name);
                parm[7] = new OracleParameter("CUST_MAILID", Cust_MailID);
                parm[8] = new OracleParameter("CUST_MOBILENO", Cust_MobileNo);
                parm[9] = new OracleParameter("TXN_AMOUNT", Txn_Amount);
                parm[10] = new OracleParameter("DISP_AMT", Disp_Amt);
                parm[11] = new OracleParameter("CLAIM_AMT", Claim_Amt);
                parm[12] = new OracleParameter("TXN_DATE", Txn_Date);
                parm[13] = new OracleParameter("REFNUM", RefNum);
                parm[14] = new OracleParameter("TERM_ID", Term_ID);
                parm[15] = new OracleParameter("NARRATION", Narration);
                parm[16] = new OracleParameter("BRANCH_NAME", Branch_Name);
                parm[17] = new OracleParameter("FIN_ID", HttpContext.Current.Session["FinId"].ToString());
                parm[18] = new OracleParameter("SEQNO", SeqNo);
                parm[19] = new OracleParameter("UserName", HttpContext.Current.Session["UserName"].ToString());
                parm[20] = new OracleParameter("USERMODE", HttpContext.Current.Session["MODE"].ToString());
                parm[21] = new OracleParameter("DEVICE_TYPE", DeviceType);
                parm[22] = new OracleParameter("OPTYPE", TYPE);
                parm[23] = new OracleParameter("Outmsg", OracleType.VarChar, 1000);
                parm[23].Direction = ParameterDirection.Output;
                DAL.ExecuteDML("PROC_MANIPULATE_COMPLAINT", CommandType.StoredProcedure, parm);
                ErrorMsg = Convert.ToString(parm[23].Value);
            }
        }
        public void BindComplaintStatus(GridView gv, string TxnStartDate, string TxnEndDate, string CompiantRegStartDate, string ComplaintRegEndDate)
        {
            string WhereQry = string.Empty;
            string Qry = string.Empty;
            DataTable dt = new DataTable();
            WhereQry = "AUTHORIZE_STATUS='A'";
            if (Complaint_ID != "" && Complaint_ID != "0" && Complaint_ID != null)
                WhereQry = "COMPLAINT_ID='" + Complaint_ID + "'";
            if (Complaint_status != "All" && Complaint_status != null)
            {
                if (WhereQry != "")
                    WhereQry = WhereQry + " AND COMPLAINT_STATUS='" + Complaint_status + "'";
                else
                    WhereQry = " COMPLAINT_STATUS='" + Complaint_status + "'";
            }
            if (CHN != "" && CHN != null)
            {
                if (WhereQry != "")
                    WhereQry = WhereQry + " AND CHN='" + CHN + "'";
                else
                    WhereQry = " CHN='" + CHN + "'";
            }
            if (RefNum != "" && RefNum != null)
            {
                if (WhereQry != "")
                    WhereQry = WhereQry + " AND REFNUM='" + RefNum + "'";
                else
                    WhereQry = " REFNUM='" + RefNum + "'";
            }
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                if (TxnStartDate != "")
                {
                    if (WhereQry != "")
                        WhereQry = WhereQry + " AND TXN_DATE = '" + TxnStartDate + "'";
                    else
                        WhereQry = "TXN_DATE BETWEEN ='" + TxnStartDate + "'";
                }

                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);

                Qry = "SELECT CASE WHEN STATUS='P' THEN 'Pending' WHEN STATUS='A' THEN 'Accepted' WHEN STATUS='R' THEN 'Rejected' END AS Status,COMPLAINT_ID AS \"Complaint Id\",to_char(DATE_OF_CLAIM) AS \"Date of Claim\",";
                Qry = Qry + "CHN AS \"CHN\",to_char(TXN_DATE) AS \"Txn Date\",REFNUM AS \"Ref No\",";
                Qry = Qry + "TERM_ID AS \"Terminal Id\",BANK AS \"Bank Name\",NETWORK_NAME AS \"Network Name\",";
                Qry = Qry + "AC_NO AS \"Acc No\",CUST_NAME AS \"Customer Name\",CUST_MAILID AS \"Customer MailId\",";
                Qry = Qry + "CUST_MOBILENO AS \"Customer MobileNo\",TXN_AMOUNT AS \"Transaction Amount\",DISP_AMT AS \"Dispensed Amount\",CLAIM_AMT AS \"Claim Amount\",NARRATION AS \"Narration\",BRANCH_NAME AS \"Branch Name\" FROM RECON_COMPLAINT_REGISTER";
                Qry = Qry + (WhereQry == "" ? " WHERE 1=2" : " WHERE " + WhereQry);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                if (TxnStartDate != "" && TxnEndDate != "")
                {
                    if (WhereQry != "")
                        WhereQry = WhereQry + " AND TXN_DATE BETWEEN CONVERT(DATE,'" + TxnStartDate + "',103) AND CONVERT(DATE,'" + TxnEndDate + "',103)";
                    else
                        WhereQry = "TXN_DATE BETWEEN CONVERT(DATE,'" + TxnStartDate + "',103) AND CONVERT(DATE,'" + TxnEndDate + "',103)";
                }
                if (CompiantRegStartDate != "" && ComplaintRegEndDate != "")
                {
                    if (WhereQry != "")
                        WhereQry = WhereQry + " AND DATE_OF_CLAIM BETWEEN CONVERT(DATE,'" + CompiantRegStartDate + "',103) AND CONVERT(DATE,'" + ComplaintRegEndDate + "',103)";
                    else
                        WhereQry = "DATE_OF_CLAIM BETWEEN CONVERT(DATE,'" + CompiantRegStartDate + "',103) AND CONVERT(DATE,'" + ComplaintRegEndDate + "',103)";
                }
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);

                Qry = "SELECT CASE WHEN ISNULL(COMPLAINT_STATUS,'0')='0' THEN 'Pending' WHEN ISNULL(COMPLAINT_STATUS,'0')='1' THEN 'Accepted' WHEN ISNULL(COMPLAINT_STATUS,'0')='2' THEN 'Rejected' END AS [Compliant Status],COMPLAINT_ID AS [Complaint Id],CONVERT(VARCHAR,DATE_OF_CLAIM,103) AS [Date of Claim],CHN AS [CHN],convert(varchar,TXN_DATE,103) AS [Txn Date],REFNUM AS [Ref No],TERM_ID AS [Terminal Id],BANK AS [Bank Name],NETWORK AS [Network Name],AC_NO AS [Acc No],CUST_NAME AS [Customer Name],CUST_MAILID AS [Customer MailId],CUST_MOBILENO AS [Customer MobileNo],TXN_AMOUNT AS [Txn Amount],DISP_AMT AS [Dispensed Amount],CLAIM_AMT AS [Claim Amount],NARRATION AS [Narration],BRANCH_NAME AS [Branch Name],MAKER_USER AS [Maker User],CONVERT(VARCHAR,MAKER_DATE,103)  AS [Created Date],AUTHORIZE_USER AS [Authorize User],CONVERT(VARCHAR,AUTHORIZE_DATE,103)   AS [Authorize Date] FROM RECON_COMPLAINT_REGISTER_TEMP ";
                Qry = Qry + (WhereQry == "" ? " WHERE 1=1" : " WHERE " + WhereQry);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            gv.DataSource = dt;
            gv.DataBind();

        }
        public string ManipulateDisputestatus(string CompliantStatus, string Remarks, out string outMsg)
        {
            outMsg = string.Empty;
            string Query = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "UPDATE RECON_COMPLAINT_REGISTER_TEMP SET COMPLAINT_STATUS='" + CompliantStatus + "',REMARKS='" + Remarks + "' WHERE COMPLAINT_ID ='" + Complaint_ID + "' AND CHN='" + CHN + "' AND REFNUM='" + RefNum + "'";
                DAL.ExecuteDML(Query, CommandType.Text);
                Query = "UPDATE RECON_COMPLAINT_REGISTER SET COMPLAINT_STATUS='" + CompliantStatus + "',REMARKS='" + Remarks + "' WHERE COMPLAINT_ID ='" + Complaint_ID + "' AND CHN='" + CHN + "' AND REFNUM='" + RefNum + "'";
                DAL.ExecuteDML(Query, CommandType.Text);
                outMsg = "Compilant Id : " + Complaint_ID + " Status Updated Successfully\n";
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                if (CompliantStatus == "1")
                {
                    Query = "UPDATE RECON_COMPLAINT_REGISTER_TEMP SET COMPLAINT_STATUS='" + CompliantStatus + "',REMARKS='" + Remarks + "' WHERE COMPLAINT_ID ='" + Complaint_ID + "' AND CHN='" + CHN + "' AND REFNUM='" + RefNum + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "UPDATE RECON_COMPLAINT_REGISTER SET COMPLAINT_STATUS='" + CompliantStatus + "',REMARKS='" + Remarks + "' WHERE COMPLAINT_ID ='" + Complaint_ID + "' AND CHN='" + CHN + "' AND REFNUM='" + RefNum + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                }
                else if (CompliantStatus == "2")
                {
                    Query = "UPDATE RECON_COMPLAINT_REGISTER_TEMP SET COMPLAINT_STATUS='" + CompliantStatus + "',REMARKS='" + Remarks + "' WHERE COMPLAINT_ID ='" + Complaint_ID + "' AND CHN='" + CHN + "' AND REFNUM='" + RefNum + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "UPDATE RECON_COMPLAINT_REGISTER SET COMPLAINT_STATUS='" + CompliantStatus + "',REMARKS='" + Remarks + "' WHERE COMPLAINT_ID ='" + Complaint_ID + "' AND CHN='" + CHN + "' AND REFNUM='" + RefNum + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                }

                outMsg = "Compilant Id : " + Complaint_ID + " Status Updated Successfully\\n\\n";

            }
            return outMsg;


        }
        #endregion
        public void BindComaplaintID(DropDownList ddl, string FINID)
        {
            string QUERY = string.Empty;
            DataTable dt = new DataTable();
            if ((HttpContext.Current.Session["Mode"].ToString() == "M") || (HttpContext.Current.Session["Mode"].ToString() == "D"))
                QUERY = "SELECT COMPLAINT_ID FROM RECON_COMPLAINT_REGISTER_TEMP WHERE FIN_ID='" + FINID + "'";
            else
                QUERY = "SELECT COMPLAINT_ID FROM RECON_COMPLAINT_REGISTER_TEMP WHERE FIN_ID='" + FINID + "' AND AUTHORIZE_STATUS='P'";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(QUERY, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(QUERY, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "COMPLAINT_ID";
            ddl.DataValueField = "COMPLAINT_ID";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        public DataSet BindDetails(string COMPLAINTID)
        {
            string Query = string.Empty;
            DataSet DT = new DataSet();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT CHN,TERM_ID,REFNUM,BRANCH_NAME,NETWORK,BANK,AC_NO,DEVICE_TYPE,TXN_AMOUNT,DISP_AMT,TXN_DATE,DATE_OF_CLAIM,CUST_NAME,CUST_MAILID,CUST_MOBILENO,CLAIM_AMT,SEQNO,NARRATION FROM RECON_COMPLAINT_REGISTER_TEMP WHERE COMPLAINT_ID='" + COMPLAINTID + "'";
                DAL.ReturnDataSet(Query, CommandType.Text, DT);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT CHN,TERM_ID,REFNUM,BRANCH_NAME,NETWORK,BANK,AC_NO,DEVICE_TYPE,TXN_AMOUNT,DISP_AMT,TXN_DATE,DATE_OF_CLAIM,CUST_NAME,CUST_MAILID,CUST_MOBILENO,CLAIM_AMT,SEQNO,NARRATION FROM RECON_COMPLAINT_REGISTER_TEMP WHERE COMPLAINT_ID='" + COMPLAINTID + "'";
                DAL.ReturnDataSet(Query, CommandType.Text, DT);
            }
            return DT;
        }

    }


    public class BL_DisputeManagement : ActivityLog
    {
        string Query;
        public BL_DisputeManagement()
        {
            Query = string.Empty;
        }
        #region Properties
        private string _ChargebackID;
        public string ChargebackID
        {
            get
            {
                return _ChargebackID;
            }
            set
            {
                _ChargebackID = value;
            }
        }
        private string _Date_Of_Claim;
        public string Date_Of_Claim
        {
            get
            {
                return _Date_Of_Claim;
            }
            set
            {
                _Date_Of_Claim = value;
            }
        }

        private string _Pan;
        public string Pan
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
        private string _BranchName;
        public string BranchName
        {
            get
            {
                return _BranchName;
            }
            set
            {
                _BranchName = value;
            }
        }
        private string _TxnDate;
        public string TxnDate
        {
            get
            {
                return _TxnDate;
            }
            set
            {
                _TxnDate = value;
            }
        }
        private string _ChargebackType;
        public string ChargebackType
        {
            get
            {
                return _ChargebackType;
            }
            set
            {
                _ChargebackType = value;
            }
        }
        private string _CardHolderNumber;
        public string CardHolderNumber
        {
            get
            {
                return _CardHolderNumber;
            }
            set
            {
                _CardHolderNumber = value;
            }
        }
        private string _AccountNumber;
        public string AccountNumber
        {
            get
            {
                return _AccountNumber;
            }
            set
            {
                _AccountNumber = value;
            }
        }
        private string _AmountofTxn;
        public string AmountofTxn
        {
            get
            {
                return _AmountofTxn;
            }
            set
            {
                _AmountofTxn = value;
            }
        }
        private string _TransactionDate;
        public string TransactionDate
        {
            get
            {
                return _TransactionDate;
            }
            set
            {
                _TransactionDate = value;
            }
        }
        private string _RefNumber;
        public string RefNumber
        {
            get
            {
                return _RefNumber;
            }
            set
            {
                _RefNumber = value;
            }
        }
        private string _TerminalID;
        public string TerminalID
        {
            get
            {
                return _TerminalID;
            }
            set
            {
                _TerminalID = value;
            }
        }
        private string _SwitchRspCode;
        public string SwitchRspCode
        {
            get
            {
                return _SwitchRspCode;
            }
            set
            {
                _SwitchRspCode = value;
            }
        }
        private string _MemberRspCode;
        public string MemberRspCode
        {
            get
            {
                return _MemberRspCode;
            }
            set
            {
                _MemberRspCode = value;
            }
        }
        private string _AmountClaimed;
        public string AmountClaimed
        {
            get
            {
                return _AmountClaimed;
            }
            set
            {
                _AmountClaimed = value;
            }
        }
        private string _AmountDispensed;
        public string AmountDispensed
        {
            get
            {
                return _AmountDispensed;
            }
            set
            {
                _AmountDispensed = value;
            }
        }
        private string _BankName;
        public string BankName
        {
            get
            {
                return _BankName;
            }
            set
            {
                _BankName = value;
            }
        }
        private string _NameofCustomer;
        public string NameofCustomer
        {
            get
            {
                return _NameofCustomer;
            }
            set
            {
                _NameofCustomer = value;
            }
        }
        private string _Network;
        public string Network
        {
            get
            {
                return _Network;
            }
            set
            {
                _Network = value;
            }
        }
        private string _BranchCode;
        public string BranchCode
        {
            get
            {
                return _BranchCode;
            }
            set
            {
                _BranchCode = value;
            }
        }
        private string _Description;
        public string Description
        {
            get
            {
                return _Description;
            }
            set
            {
                _Description = value;
            }
        }
        private string _DueDate;
        public string DueDate
        {
            get
            {
                return _DueDate;
            }
            set
            {
                _DueDate = value;
            }
        }
        private string _ErrorMsg;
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
        private string _Seq_No;
        public string Seq_No
        {
            get
            {
                return _Seq_No;
            }
            set
            {
                _Seq_No = value;
            }
        }
        private string _UpdateStatus;
        public string UpdateStatus
        {
            get
            {
                return _UpdateStatus;
            }
            set
            {
                _UpdateStatus = value;
            }
        }
        private string _Disp_TYPE;
        public string DispTYPE
        {
            get
            {
                return _Disp_TYPE;
            }
            set
            {
                _Disp_TYPE = value;
            }
        }
        private string _Complaint_Type;
        public string Complaint_Type
        {
            get
            {
                return _Complaint_Type;
            }
            set
            {
                _Complaint_Type = value;
            }
        }
        private string _PageMode;
        public string PageMode
        {
            get
            {
                return _PageMode;
            }
            set
            {
                _PageMode = value;
            }
        }
        private string _REASON_CODE;
        public string REASON_CODE
        {
            get
            {
                return _REASON_CODE;
            }
            set
            {
                _REASON_CODE = value;
            }
        }
        private string _REMARK;
        public string REMARK
        {
            get
            {
                return _REMARK;
            }
            set
            {
                _REMARK = value;
            }
        }
        #endregion
        #region methods
        public bool Validate(string TransactionDate,string Pan,string TerminalID,string AmountofTxn,string MemberRspCode)
        {
            string Query = string.Empty;
            DataTable DT = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT * FROM RECON_CHARGEBACK WHERE TXN_DATE='" + TransactionDate + "' AND CHN='" + Pan + "' AND TERM_ID='" + TerminalID + "' AND TXN_AMOUNT='" + AmountofTxn + "' AND REFNUM='" + MemberRspCode + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, DT);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT * FROM RECON_CHARGEBACK WHERE TXN_DATE='" + TransactionDate + "' AND CHN='" + Pan + "' AND TERM_ID='" + TerminalID + "' AND TXN_AMOUNT='" + AmountofTxn + "' AND REFNUM='" + MemberRspCode + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, DT);
            }
            if (DT.Rows.Count > 0)
                return false;
            else
                return true;
        }
        public void ManipulateDispute()
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                SqlParameter[] param = new SqlParameter[31];
                param[0] = new SqlParameter("@FIN_ID", HttpContext.Current.Session["FinId"].ToString());
                param[1] = new SqlParameter("@ENTITY_ID", string.Empty);
                param[2] = new SqlParameter("@DISPUTE_ID", ChargebackID);
                param[3] = new SqlParameter("@DISPUTE_TYPE", ChargebackType);
                param[4] = new SqlParameter("@SEQ_NO", Seq_No);
                param[5] = new SqlParameter("@DATE_OF_CLAIM", Date_Of_Claim);
                param[6] = new SqlParameter("@BANK_NAME", BankName);
                param[7] = new SqlParameter("@NETWORK_NAME", Network);
                param[8] = new SqlParameter("@CHN", Pan);
                param[9] = new SqlParameter("@REFNUM", RefNumber);
                param[10] = new SqlParameter("@TERM_ID", TerminalID);
                param[11] = new SqlParameter("@ACC_NO", AccountNumber);
                param[12] = new SqlParameter("@CUST_NAME", NameofCustomer);
                param[13] = new SqlParameter("@TXN_AMOUNT", AmountofTxn);
                param[14] = new SqlParameter("@DISP_AMT", AmountDispensed);
                param[15] = new SqlParameter("@CLAIM_AMT", AmountClaimed);
                param[16] = new SqlParameter("@TXN_DATE", TransactionDate);
                param[17] = new SqlParameter("@DUE_DATE", DueDate);
                param[18] = new SqlParameter("@SWITCH_RSP", SwitchRspCode);
                param[19] = new SqlParameter("@MEMBER_RSP", MemberRspCode);
                param[20] = new SqlParameter("@DESCRIPTION", Description);
                param[21] = new SqlParameter("@BRANCH_CODE", BranchCode);
                param[22] = new SqlParameter("@BRANCH_NAME", BranchName);
                param[23] = new SqlParameter("@USER_MODE", HttpContext.Current.Session["Mode"].ToString());
                param[24] = new SqlParameter("@USER_NAME", HttpContext.Current.Session["UserName"].ToString());
                param[25] = new SqlParameter("@REASON_CODE", REASON_CODE);
                param[26] = new SqlParameter("@REMARKS", REMARK);
                param[27] = new SqlParameter("@TYPE", DispTYPE);
                param[28] = new SqlParameter("@STATUS", UpdateStatus);
                param[29] = new SqlParameter("@PAGEMODE", PageMode);
                param[30] = new SqlParameter("@OutMsg", SqlDbType.VarChar, 5000);
                param[30].Direction = ParameterDirection.Output;
                DAL.ExecuteDML("Proc_Manipulate_Dispute", CommandType.StoredProcedure, param);
                ErrorMsg = param[30].Value.ToString();

            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                

                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                OracleParameter[] param = new OracleParameter[28];
                param[0] = new OracleParameter("P_FINID", HttpContext.Current.Session["FinId"].ToString());
                param[1] = new OracleParameter("P_ENITYID", string.Empty);
                param[2] = new OracleParameter("P_DISPUTE_ID", ChargebackID);
                param[3] = new OracleParameter("P_DISPUTETYPE", ChargebackType);
                param[4] = new OracleParameter("P_DATE_OFCLAIM", Date_Of_Claim);
                param[5] = new OracleParameter("P_BANKNAME", BankName);
                param[6] = new OracleParameter("P_NETWORKNAME", Network);
                param[7] = new OracleParameter("P_CHN", Pan);
                param[8] = new OracleParameter("P_ACCNO", AccountNumber);
                param[9] = new OracleParameter("P_CUSTNAME", NameofCustomer);
                param[10] = new OracleParameter("P_TXNAMOUNT", AmountofTxn);
                param[11] = new OracleParameter("P_DISPAMT", AmountDispensed);
                param[12] = new OracleParameter("P_CLAIMAMT", AmountClaimed);
                param[13] = new OracleParameter("P_TXNDATE", TransactionDate);
                param[14] = new OracleParameter("P_TERMID", TerminalID);
                param[15] = new OracleParameter("P_SWITCHRSP", SwitchRspCode);
                param[16] = new OracleParameter("P_MEMBERRSP", MemberRspCode);
                param[17] = new OracleParameter("P_DESCRIPTION", Description);
                param[18] = new OracleParameter("P_BRANCHCODE", BranchCode);
                param[19] = new OracleParameter("P_BRANCHNAME", BranchName);
                param[20] = new OracleParameter("P_DUEDATE", DueDate);
                param[21] = new OracleParameter("P_USER_NAME", HttpContext.Current.Session["UserName"].ToString());
                param[22] = new OracleParameter("P_REFNUM", RefNumber);
                param[23] = new OracleParameter("P_REASONCODE", REASON_CODE);
                param[24] = new OracleParameter("P_REMARK", REMARK);
                param[25] = new OracleParameter("P_USER_TYPE", DispTYPE);
                param[26] = new OracleParameter("P_USER_MODE", HttpContext.Current.Session["Mode"].ToString());
                param[27] = new OracleParameter("OutMsg", OracleType.VarChar, 5000);
                param[27].Direction = ParameterDirection.Output;
                DAL.ExecuteDML("Proc_Manipulate_Dispute", CommandType.StoredProcedure, param);
                ErrorMsg = param[27].Value.ToString();
            }
        }
        public string GetDisputeid()
        {
            DataTable dt = new DataTable();
            string Dispute_id=string.Empty;
            string QUERY = string.Empty;
            QUERY = "select max(to_number(SEQUENCE_NO)) as ID,DISPUTE_ID from RECON_CHARGEBACK group by DISPUTE_ID order by max(to_number(SEQUENCE_NO)) desc";          
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(QUERY, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(QUERY, CommandType.Text, dt);
            }
            if (dt.Rows.Count > 0)
                return dt.Rows[0]["DISPUTE_ID"].ToString();
            else
               return Dispute_id;
        }
        #endregion
        public void BindChargeBackID(string FinID, DropDownList ddl, string DispTyp, string Mode)
        {
            DataTable dt = new DataTable();
            string QUERY = string.Empty;

            if (Mode == "M" || Mode == "D")
            { QUERY = "SELECT DISPUTE_ID FROM RECON_CHARGEBACK_TEMP WHERE STATUS IN ('P','A') AND FIN_ID='" + FinID + "' AND DISPUTE_TYPE = '" + DispTyp.ToUpper() + "'"; }
            else
            { QUERY = "SELECT DISPUTE_ID FROM RECON_CHARGEBACK_TEMP WHERE STATUS = 'P' AND FIN_ID='" + FinID + "' AND DISPUTE_TYPE = '" + DispTyp.ToUpper() + "'"; }
            //QUERY = "SELECT DISPUTE_ID FROM RECON_CHARGEBACK_TEMP WHERE FIN_ID='" + FinID + "' AND DISPUTE_TYPE = '" + DispTyp.ToUpper() + "'";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(QUERY, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(QUERY, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "DISPUTE_ID";
            ddl.DataValueField = "DISPUTE_ID";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--"));

        }
        public void BindDeleteChargeBackID(string FinID, DropDownList ddl, string DispTyp, string Mode)
        {
            DataTable dt = new DataTable();
            string QUERY = string.Empty;
            QUERY = "SELECT DISPUTE_ID FROM RECON_CHARGEBACK_TEMP WHERE DELETE_STATUS = 'P' AND FIN_ID='" + FinID + "' AND DISPUTE_TYPE = '" + DispTyp.ToUpper() + "'";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(QUERY, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(QUERY, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "DISPUTE_ID";
            ddl.DataValueField = "DISPUTE_ID";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--"));

        }
        public DataTable BindDetails(string DisputeID)
        {
            string Query = string.Empty;
            DataTable DT = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT CHN,TERM_ID,REFNUM,BRANCH_NAME,BANK_NAME,ACC_NO,SWITCH_RSP,MEMBER_RSP,TXN_AMOUNT,DISP_AMT,CLAIM_AMT,TXN_DATE,DATE_OF_CLAIM,CUST_NAME,DUE_DATE,DESCRIPTION,BRANCH_CODE,NETWORK_NAME FROM RECON_CHARGEBACK_TEMP WHERE DISPUTE_ID='" + DisputeID + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, DT);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT CHN,TERM_ID,REFNUM,BRANCH_NAME,bank_name, ACC_NO,SWITCH_RSP,MEMBER_RSP,TXN_AMOUNT,DISP_AMT,claim_amt,CONVERT(DATE,TXN_DATE,106) as TXN_DATE,CONVERT(DATE,DATE_OF_CLAIM,106) as DATE_OF_CLAIM,CUST_NAME,CONVERT(DATE,DUE_DATE,106) as DUE_DATE,description,BRANCH_CODE,NETWORK_NAME FROM RECON_CHARGEBACK_TEMP WHERE DISPUTE_ID='" + DisputeID + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, DT);
            }
            return DT;
        }
        //  public string UpdateStatus(string DISPUTE_TYPE, string FinId, string DispId)
        //    public string ManipulateDisputestatus(string DISPUTE_TYPE,string FinId, string Remarks,string DispId, out string outMsg)
        public string ManipulateDisputestatus(string FinId, string Remarks, string DisputeStatus, out string outMsg)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);

                    Query = "UPDATE RECON_CHARGEBACK_TEMP SET  DISPUTE_STATUS='" + DisputeStatus + "',REMARKS='" + Remarks + "' WHERE FIN_ID='" + FinId + "' AND DISPUTE_ID='" + ChargebackID + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "UPDATE RECON_CHARGEBACK SET   DISPUTE_STATUS='" + DisputeStatus + "',REMARKS='" + Remarks + "' WHERE FIN_ID='" + FinId + "' AND DISPUTE_ID='" + ChargebackID + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);                    
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    Query = "UPDATE RECON_CHARGEBACK_TEMP SET  DISPUTE_STATUS='" + DisputeStatus + "',REMARKS='" + Remarks + "' WHERE FIN_ID='" + FinId + "' AND DISPUTE_ID='" + ChargebackID + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "UPDATE RECON_CHARGEBACK SET   DISPUTE_STATUS='" + DisputeStatus + "',REMARKS='" + Remarks + "' WHERE FIN_ID='" + FinId + "' AND DISPUTE_ID='" + ChargebackID + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                }
                outMsg = "Dispute Id : " + ChargebackID + " Status Updated Successfully\\n\\n";
                return outMsg;
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                outMsg = Ex.Message;
                return outMsg;
            }
        }
        public string RejectDispute(string DISPUTE_TYPE, string DispId, string REASONCODE, string REMARK)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    if (DISPUTE_TYPE == "ICHBK")
                        Query = "UPDATE RECON_CHARGEBACK_STATUS SET AUTH_USR_DATE =SYSDATE, DISPUTE_STATUS=2,REASON_CODE='" + REASONCODE + "',REMARK='" + REMARK + "' WHERE DISPUTE_ID='" + DispId + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    if (DISPUTE_TYPE == "Incoming Chargeback")
                        //Query = "UPDATE " + DISPUTE_TABLE + " SET AUTH_USR_DATE = CONVERT(DATE,GETDATE(),103), AUTH_USR_STATUS = '" + AUTH_USR_STATUS + "', DISPUTE_STATUS='" + DISPUTE_STATUS + "',AUTHORIZE_USER='" + UserName + "' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FINID + "' ";
                        DAL.ExecuteDML(Query, CommandType.Text);
                }
                string Msg = "Dispute status Updated Successfully...";
                return Msg;
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string UpdateRuling(string ruling,string disputeid)
        {
             string Query1 = string.Empty;
             string Msg = string.Empty;
             OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
             if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                  if (HttpContext.Current.Session["MODE"].ToString() == "D")
                        {
                            Query1 = "UPDATE RECON_CHARGEBACK SET  RULING_COMMENTS ='" + ruling + "' WHERE DISPUTE_ID='" + disputeid + "'";
                            DAL.ExecuteDML(Query1, CommandType.Text);
                            Query1 = "UPDATE RECON_CHARGEBACK_TEMP SET  RULING_COMMENTS ='" + ruling + "' WHERE DISPUTE_ID='" + disputeid + "'";
                            DAL.ExecuteDML(Query1, CommandType.Text);
                            Msg = "Ruling Updated Successfully...!";
                        }
             }
            return Msg;
        }
        public DataTable GetData(string refnum,string txndate,string amt,string network,string Disputetype,string accno,string authcode)
        {
          DataTable dt=new DataTable();
          string where = string.Empty;
          string Query1 = string.Empty;
          string Msg = string.Empty;
          OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
          //if (network == "PSS")
          //    network = "('ADIB','AIB','BIB','NIB','CBO')";
          //else
          //    network = "('"+network+"')";
          if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                if (Disputetype == "ICHBK")
                {
                    if (HttpContext.Current.Session["MODE"].ToString() == "D")
                    {
                        if (network.Contains("ENS"))
                        {
                            Query1 = "SELECT * FROM  RECON_MEMBER_MATCHED_F2 A INNER JOIN RECON_MEMBER_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID WHERE B.RESERVE_5='" + accno + "' AND A.NETWORK_NAME IN " + network + " UNION ALL SELECT * FROM  RECON_MEMBER_PENDING_F2 A INNER JOIN RECON_MEMBER_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID WHERE B.RESERVE_5='" + accno + "' AND A.NETWORK_NAME IN " + network + "";
                            DAL.ReturnDataTable(Query1, CommandType.Text, dt);
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(refnum))
                            {
                                where = " and REFNUM='" + refnum + "' AND TXN_DATE='" + txndate + "' AND AMOUNT_SOURCE='" + amt + "' AND NETWORK_NAME IN " + network + "";
                            }
                            else
                            {
                                where = " and AUTH_CODE='" + authcode + "' AND TXN_DATE='" + txndate + "' AND AMOUNT_SOURCE='" + amt + "' AND NETWORK_NAME IN " + network + "";
                            }
                            Query1 = "SELECT * FROM  RECON_SWITCH_MATCHED_F2 WHERE 1=1 "+where+" UNION ALL SELECT * FROM  RECON_SWITCH_PENDING_F2 WHERE 1=1  "+where+"";
                            Write("Query" + Query1, HttpContext.Current.Session["LogFileName"].ToString());
                            DAL.ReturnDataTable(Query1, CommandType.Text, dt);
                        }
                    }
                }
                else
                {
                    Query1 = "SELECT * FROM RECON_HOST_MATCHED_F2 WHERE Rtrim(AC_NUM1)='" + accno + "' AND REFNUM='" + refnum + "'  UNION ALL  SELECT * FROM RECON_HOST_PENDING_F2 WHERE AC_NUM1='" + accno + "' AND REFNUM='" + refnum + "'";
                    DAL.ReturnDataTable(Query1, CommandType.Text, dt);
                }
             }
             return dt;
        }
        /*
        public void ManipulateFilterButton(string Pan, string TxnDate, string Refnum, GridView gv)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string SelectColumns = "NETWORK_NAME,TRANSACTION_DATE,PAN,AC_NUM1,REFNUM,AMOUNT_SOURCE,AMOUNT_DESTINATION,RESPONSE_CODE,MEMBER_RESPONSE_CODE,TERMINAL_ID,TXN_SEQUENCE_NUMBER,SEQNO,MESSAGE_TYPE_INDICATOR,SWITCH_TXN_ID_PRE,TBL_NAME,TXN_SETTLED_DATE";
                string WhereColumns = string.Empty;
                string WhereQuery = string.Empty;
                if (Pan != "")
                {
                    WhereColumns = "PAN";
                    WhereQuery = "PAN='" + Pan + "'";
                }
                if (TxnDate != "")
                {
                    if (WhereColumns != "")
                    {
                        WhereColumns = WhereColumns + ",TRANSACTION_DATE";
                        WhereQuery = WhereQuery + " AND TRANSACTION_DATE=CONVERT(DATE,'" + TxnDate + "',103)";
                    }
                    else
                    {
                        WhereColumns = "TRANSACTION_DATE";
                        WhereQuery = "TRANSACTION_DATE=CONVERT(DATE,'" + TxnDate + "',103)";
                    }
                }
                if (Refnum != "")
                {
                    if (WhereColumns != "")
                    {
                        WhereColumns = WhereColumns + ",REFNUM";
                        WhereQuery = WhereQuery + " AND REFNUM='" + Refnum + "'";
                    }
                    else
                    {
                        WhereColumns = "REFNUM";
                        WhereQuery = "REFNUM='" + Refnum + "'";
                    }
                }

                if (WhereColumns != "")
                    WhereColumns = WhereColumns + ",ACQ_ISS_FLAG";
                else
                    WhereColumns = ",ACQ_ISS_FLAG";

                if (WhereQuery != "")
                    WhereQuery = WhereQuery + " AND ACQ_ISS_FLAG='A'";
                else
                    WhereQuery = "  ACQ_ISS_FLAG='A'";

                Query = "SELECT dbo.Udf_GetTableQuery('" + SelectColumns + WhereColumns + "','" + HttpContext.Current.Session["FinId"].ToString() + "','P','M,P')";
                Query = DAL.ReturnScalar(Query, CommandType.Text);
                DAL.ReturnDataTable("SELECT " + SelectColumns + Query + " WHERE " + WhereQuery, CommandType.Text, dt);
                gv.DataSource = dt;
                gv.DataBind();
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string SelectColumns = "NETWORK_NAME,TRANSACTION_DATE,PAN,AC_NUM1,REFNUM,AMOUNT_SOURCE,AMOUNT_DESTINATION,RESPONSE_CODE,MEMBER_RESPONSE_CODE,TERMINAL_ID,TXN_SEQUENCE_NUMBER,SEQNO,MESSAGE_TYPE_INDICATOR,SWITCH_TXN_ID_PRE,TBL_NAME,TXN_SETTLED_DATE";
                string WhereColumns = string.Empty;
                string WhereQuery = string.Empty;
                if (Pan != "")
                {
                    WhereColumns = "PAN";
                    WhereQuery = "PAN='" + Pan + "'";
                }
                if (TxnDate != "")
                {
                    if (WhereColumns != "")
                    {
                        WhereColumns = WhereColumns + ",TRANSACTION_DATE";
                        WhereQuery = WhereQuery + " AND TRANSACTION_DATE=CONVERT(DATE,'" + TxnDate + "',103)";
                    }
                    else
                    {
                        WhereColumns = "TRANSACTION_DATE";
                        WhereQuery = "TRANSACTION_DATE=CONVERT(DATE,'" + TxnDate + "',103)";
                    }
                }
                if (Refnum != "")
                {
                    if (WhereColumns != "")
                    {
                        WhereColumns = WhereColumns + ",REFNUM";
                        WhereQuery = WhereQuery + " AND REFNUM='" + Refnum + "'";
                    }
                    else
                    {
                        WhereColumns = "REFNUM";
                        WhereQuery = "REFNUM='" + Refnum + "'";
                    }
                }

                if (WhereColumns != "")
                    WhereColumns = WhereColumns + ",ACQ_ISS_FLAG";
                else
                    WhereColumns = ",ACQ_ISS_FLAG";

                if (WhereQuery != "")
                    WhereQuery = WhereQuery + " AND ACQ_ISS_FLAG='A'";
                else
                    WhereQuery = "  ACQ_ISS_FLAG='A'";

                Query = "SELECT dbo.Udf_GetTableQuery('" + SelectColumns + WhereColumns + "','" + HttpContext.Current.Session["FinId"].ToString() + "','P','M,P')";
                Query = DAL.ReturnScalar(Query, CommandType.Text);
                DAL.ReturnDataTable("SELECT " + SelectColumns + Query + " WHERE " + WhereQuery, CommandType.Text, dt);
                gv.DataSource = dt;
                gv.DataBind();
            }
        }
        public string ManipulateDisputeTable(string FinId, string EntityId, string DisputeId, string DisputeType, string ClaimDate, string BankName, string Network, string CHN, string AccNo, string CustName, string TxnAmt, string DispAmt, string ClaimAmt, string TxnDate, string TraceNo, string TermId, string SwResponse, string MemResponse, string Description, string BranchCode, string BranchName, string ChbkType, string DueDate, string RaisedBy, string UpdateDate, string Refnum, string SeqNo, string ProcessType, string RegisterUser, string TxnNoDate, string DateOfUpdate, string SettDate)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    string DisputeTable = HttpContext.Current.Session["DisputeTable"].ToString();
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    string Msg = string.Empty;
                    Query = "INSERT INTO RECON_CHARGEBACK(FIN_ID,ENTITY_ID,DISPUTE_ID,DISPUTE_TYPE,DATE_OF_CLAIM,BANK_NAME,NETWORK_NAME,CHN,ACC_NO,CUST_NAME,TXN_AMOUNT,DISP_AMT,CLAIM_AMT,TXN_DATE,TRACE_NO,TERM_ID,SWITCH_RSP,MEMBER_RSP,DESCRIPTION,BRANCH_CODE,BRANCH_NAME,CHARGEBACK_TYPE,DUE_DATE,RAISED_BY,DATE_OF_UPDATE,REFNUM,SEQUENCE_NO,PROCESSOR_TYPE,REGISTER_USER,AUTHORIZE_USER,UPDATE_USER) VALUES('" + FinId + "','" + EntityId + "','" + DisputeId + "','" + DisputeType + "','" + ClaimDate + "','" + BankName + "','" + Network + "','" + CHN + "','" + AccNo + "','" + CustName + "','" + TxnAmt + "','" + DispAmt + "','" + ClaimAmt + "','" + TxnDate + "','" + TraceNo + "','" + TermId + "','" + SwResponse + "','" + MemResponse + "','" + Description + "','" + BranchCode + "','" + BranchName + "','" + ChbkType + "','" + DueDate + "','" + RaisedBy + "','" + UpdateDate + "','" + Refnum + "','" + SeqNo + "','" + ProcessType + "','" + RegisterUser + "',NULL,NULL)";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "INSERT INTO RECON_CHARGEBACK_STATUS(FIN_ID,ENTITY_ID,DISPUTE_ID,DISPUTE_TYPE,CLAIM_DATE,TXN_NO_DATE,DATE_OF_UPDATE,REGISTER_USER,AUTHORIZE_USER,UPDATE_USER,SETTLEMENT_DATE) VALUES('" + FinId + "','" + EntityId + "','" + DisputeId + "','" + DisputeType + "','" + ClaimDate + "','" + TxnNoDate + "','" + DateOfUpdate + "','" + RegisterUser + "',NULL,NULL,'" + SettDate + "')";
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
                    string DisputeTable = HttpContext.Current.Session["DisputeTable"].ToString();
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    string Msg = string.Empty;
                    Query = "INSERT INTO RECON_CHARGEBACK(FIN_ID,ENTITY_ID,DISPUTE_ID,DISPUTE_TYPE,DATE_OF_CLAIM,BANK_NAME,NETWORK_NAME,CHN,ACC_NO,CUST_NAME,TXN_AMOUNT,DISP_AMT,CLAIM_AMT,TXN_DATE,TRACE_NO,TERM_ID,SWITCH_RSP,MEMBER_RSP,DESCRIPTION,BRANCH_CODE,BRANCH_NAME,CHARGEBACK_TYPE,DUE_DATE,RAISED_BY,DATE_OF_UPDATE,REFNUM,SEQUENCE_NO,PROCESSOR_TYPE,REGISTER_USER,AUTHORIZE_USER,UPDATE_USER) VALUES('" + FinId + "','" + EntityId + "','" + DisputeId + "','" + DisputeType + "','" + ClaimDate + "','" + BankName + "','" + Network + "','" + CHN + "','" + AccNo + "','" + CustName + "','" + TxnAmt + "','" + DispAmt + "','" + ClaimAmt + "','" + TxnDate + "','" + TraceNo + "','" + TermId + "','" + SwResponse + "','" + MemResponse + "','" + Description + "','" + BranchCode + "','" + BranchName + "','" + ChbkType + "','" + DueDate + "','" + RaisedBy + "','" + UpdateDate + "','" + Refnum + "','" + SeqNo + "','" + ProcessType + "','" + RegisterUser + "',NULL,NULL)";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "INSERT INTO RECON_CHARGEBACK_STATUS(FIN_ID,ENTITY_ID,DISPUTE_ID,DISPUTE_TYPE,CLAIM_DATE,TXN_NO_DATE,DATE_OF_UPDATE,REGISTER_USER,AUTHORIZE_USER,UPDATE_USER,SETTLEMENT_DATE) VALUES('" + FinId + "','" + EntityId + "','" + DisputeId + "','" + DisputeType + "','" + ClaimDate + "','" + TxnNoDate + "','" + DateOfUpdate + "','" + RegisterUser + "',NULL,NULL,'" + SettDate + "')";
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
        public bool checkDisputeManagement(string Finid, string chn, string TxnDate)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    Query = "SELECT isnull(count(1),0) FROM RECON_CHARGEBACK WHERE FIN_ID='" + Finid + "' AND CHN='" + chn + "' AND TXN_DATE='" + TxnDate + "'";
                    if (DAL.ReturnScalar(Query, CommandType.Text) == "0")
                        return false;
                    else
                        return true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                try
                {
                    Query = "SELECT isnull(count(1),0) FROM RECON_CHARGEBACK WHERE FIN_ID='" + Finid + "' AND CHN='" + chn + "' AND TXN_DATE='" + TxnDate + "'";
                    if (DAL.ReturnScalar(Query, CommandType.Text) == "0")
                        return false;
                    else
                        return true;
                }
                catch (Exception ex)
                {
                    return false;
                }
            }
        }
        public SqlDataReader PAN_TextChanged(string FinId)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "select FINTYPE_ID from RECON_FINANCIALTYPE where FIN_ID='" + FinId + "'";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("PAN_TextChanged-:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_PAN_TextChanged(string FinId)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "select FINTYPE_ID from RECON_FINANCIALTYPE where FIN_ID='" + FinId + "'";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("PAN_TextChanged-:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public string ShowChargebackID(string DispType, string DispTable)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "select count(*) from " + DispTable;
                return DAL.ReturnScalar(Query, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "select count(*) from " + DispTable;
                return DAL.ReturnScalar(Query, CommandType.Text);
            }
        }
        public string ShowChargebackID1(string DispType, string DispTable)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "select max(substring((DISPUTE_ID),10,6))  from " + DispTable;
                return DAL.ReturnScalar(Query, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "select max(substring((DISPUTE_ID),10,6))  from " + DispTable;
                return DAL.ReturnScalar(Query, CommandType.Text);
            }
        }
        public SqlDataReader gvTxns_old(string FinId, string PAN, string Refnum, string TxnDate)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT DISPUTE_ID,CHN,ACCNO,DATE_OF_CLAIM,Network_Name,TXN_AMOUNT,DISP_AMT,CLAIM_AMT,TRACE_NO,DISPUTE_STATUS,TYPE FROM DISPUTE_ADJ_VIEW WHERE FIN_ID='" + FinId + "' AND CHN='" + PAN + "' AND convert(date,TXN_DATE,103)= convert(date,'" + TxnDate + "',103) AND REFNUM='" + Refnum + "' ORDER BY DATE_OF_CLAIM DESC,DISPUTE_STATUS";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_gvTxns_old(string FinId, string PAN, string Refnum, string TxnDate)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT DISPUTE_ID,CHN,ACCNO,DATE_OF_CLAIM,Network_Name,TXN_AMOUNT,DISP_AMT,CLAIM_AMT,TRACE_NO,DISPUTE_STATUS,TYPE FROM DISPUTE_ADJ_VIEW WHERE FIN_ID='" + FinId + "' AND CHN='" + PAN + "' AND convert(date,TXN_DATE,103)= convert(date,'" + TxnDate + "',103) AND REFNUM='" + Refnum + "' ORDER BY DATE_OF_CLAIM DESC,DISPUTE_STATUS";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public DataTable gvTxns(string FinId, string PAN, string Refnum, string TxnDate)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                //Query = "SELECT DISPUTE_ID,CHN,ACCNO,DATE_OF_CLAIM,Network_Name,TXN_AMOUNT,DISP_AMT,CLAIM_AMT,TRACE_NO,DISPUTE_STATUS,TYPE FROM DISPUTE_ADJ_VIEW WHERE FIN_ID='" + FinId + "' AND CHN='" + PAN + "' AND convert(date,TXN_DATE,103)= convert(date,'" + TxnDate + "',103) AND REFNUM='" + Refnum + "' ORDER BY DATE_OF_CLAIM DESC,DISPUTE_STATUS";
                Query = "SELECT DISPUTE_ID,CHN,ACC_NO,DATE_OF_CLAIM,NETWORK_NAME,TXN_AMOUNT,DISP_AMT,CLAIM_AMT,TRACE_NO,CHARGEBACK_TYPE,DISPUTE_TYPE FROM RECON_CHARGEBACK WHERE FIN_ID='" + FinId + "' AND CHN='" + PAN + "' AND convert(date,TXN_DATE,103)= convert(date,'" + TxnDate + "',103) AND REFNUM='" + Refnum + "' ORDER BY DATE_OF_CLAIM DESC,CHARGEBACK_TYPE";
                DataTable dt = new DataTable();
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                return dt;
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                //Query = "SELECT DISPUTE_ID,CHN,ACCNO,DATE_OF_CLAIM,Network_Name,TXN_AMOUNT,DISP_AMT,CLAIM_AMT,TRACE_NO,DISPUTE_STATUS,TYPE FROM DISPUTE_ADJ_VIEW WHERE FIN_ID='" + FinId + "' AND CHN='" + PAN + "' AND convert(date,TXN_DATE,103)= convert(date,'" + TxnDate + "',103) AND REFNUM='" + Refnum + "' ORDER BY DATE_OF_CLAIM DESC,DISPUTE_STATUS";
                Query = "SELECT DISPUTE_ID,CHN,ACC_NO,DATE_OF_CLAIM,NETWORK_NAME,TXN_AMOUNT,DISP_AMT,CLAIM_AMT,TRACE_NO,CHARGEBACK_TYPE,DISPUTE_TYPE FROM RECON_CHARGEBACK WHERE FIN_ID='" + FinId + "' AND CHN='" + PAN + "' AND convert(date,TXN_DATE,103)= convert(date,'" + TxnDate + "',103) AND REFNUM='" + Refnum + "' ORDER BY DATE_OF_CLAIM DESC,CHARGEBACK_TYPE";
                DataTable dt = new DataTable();
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                return dt;
            }
        }
        public SqlDataReader gvTxns1(string FinId, string PAN, string Refnum, string TxnDate)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                //nEED TO INCLUDE FUND TRANSFER FLAG IN THIS BELOW TABLE
                Query = "SELECT CHARGEBACK_TYPE,DISPUTE_TYPE,CHN,ACC_NO as ACCNO,TXN_AMOUNT,REFNUM,DISPUTE_ID FROM RECON_CHARGEBACK WHERE FIN_ID='" + FinId + "' AND CHN='" + PAN + "' AND TXN_DATE= CONVERT(DATE,'" + TxnDate + "',103) AND REFNUM='" + Refnum + "'  ORDER BY DATE_OF_CLAIM DESC,CHARGEBACK_TYPE";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_gvTxns1(string FinId, string PAN, string Refnum, string TxnDate)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                //nEED TO INCLUDE FUND TRANSFER FLAG IN THIS BELOW TABLE
                Query = "SELECT CHARGEBACK_TYPE,DISPUTE_TYPE,CHN,ACC_NO as ACCNO,TXN_AMOUNT,REFNUM,DISPUTE_ID FROM RECON_CHARGEBACK WHERE FIN_ID='" + FinId + "' AND CHN='" + PAN + "' AND TXN_DATE= CONVERT(DATE,'" + TxnDate + "',103) AND REFNUM='" + Refnum + "'  ORDER BY DATE_OF_CLAIM DESC,CHARGEBACK_TYPE";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public SqlDataReader gvTxns2(string FinId, string PAN, string Refnum, string TxnDate)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                //nEED TO INCLUDE FUND TRANSFER FLAG IN THIS BELOW TABLE             
                //Query = "SELECT TYPE,DISPUTE_TYPE,CHN,ACCNO as ACCNO,TXN_AMOUNT,REFNUM,FUND_FLAG,DISPUTE_ID,EJ_RETRACT_FLAG FROM DISPUTE_ADJ_VIEW WHERE FUND_FLAG <> 'Y' AND FIN_ID='" + FinId + "' AND CHN='" + PAN + "' AND TXN_DATE= CONVERT(DATE,'" + TxnDate + "',103) AND REFNUM='" + Refnum + "'";
                Query = "SELECT CHARGEBACK_TYPE,DISPUTE_TYPE,CHN,ACC_NO as ACCNO,TXN_AMOUNT,REFNUM,DISPUTE_ID FROM RECON_CHARGEBACK WHERE FIN_ID='" + FinId + "' AND CHN='" + PAN + "' AND TXN_DATE= CONVERT(DATE,'" + TxnDate + "',103) AND REFNUM='" + Refnum + "'";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_gvTxns2(string FinId, string PAN, string Refnum, string TxnDate)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                //nEED TO INCLUDE FUND TRANSFER FLAG IN THIS BELOW TABLE             
                //Query = "SELECT TYPE,DISPUTE_TYPE,CHN,ACCNO as ACCNO,TXN_AMOUNT,REFNUM,FUND_FLAG,DISPUTE_ID,EJ_RETRACT_FLAG FROM DISPUTE_ADJ_VIEW WHERE FUND_FLAG <> 'Y' AND FIN_ID='" + FinId + "' AND CHN='" + PAN + "' AND TXN_DATE= CONVERT(DATE,'" + TxnDate + "',103) AND REFNUM='" + Refnum + "'";
                Query = "SELECT CHARGEBACK_TYPE,DISPUTE_TYPE,CHN,ACC_NO as ACCNO,TXN_AMOUNT,REFNUM,DISPUTE_ID FROM RECON_CHARGEBACK WHERE FIN_ID='" + FinId + "' AND CHN='" + PAN + "' AND TXN_DATE= CONVERT(DATE,'" + TxnDate + "',103) AND REFNUM='" + Refnum + "'";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public SqlDataReader gvTxns3(string cgTBL_NAME, string FinId, string PAN, string Refnum, string TxnDate, string SeqNo)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                string SQLQuery = "";
                if (SeqNo != "")
                { SQLQuery = "SELECT * FROM " + cgTBL_NAME + " WHERE FIN_ID='" + FinId + "' AND SEQNO = '" + SeqNo + "'"; }
                else
                { SQLQuery = "SELECT * FROM " + cgTBL_NAME + " WHERE FIN_ID='" + FinId + "' AND TRANSACTION_DATE=CONVERT(DATE,'" + TxnDate + "',103) AND PAN='" + PAN + "' AND REFNUM='" + Refnum + "'"; }

                return DAL.ReturnReader(SQLQuery, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details2-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_gvTxns3(string cgTBL_NAME, string FinId, string PAN, string Refnum, string TxnDate, string SeqNo)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                string SQLQuery = "";
                if (SeqNo != "")
                { SQLQuery = "SELECT * FROM " + cgTBL_NAME + " WHERE FIN_ID='" + FinId + "' AND SEQNO = '" + SeqNo + "'"; }
                else
                { SQLQuery = "SELECT * FROM " + cgTBL_NAME + " WHERE FIN_ID='" + FinId + "' AND TRANSACTION_DATE=CONVERT(DATE,'" + TxnDate + "',103) AND PAN='" + PAN + "' AND REFNUM='" + Refnum + "'"; }

                return DAL.ReturnReader(SQLQuery, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details2-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public SqlDataReader gvTxns4(string PAN)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "select b.MEM_BANK_NAME from RECON_CONFIG_MEM_BIN a, RECON_CONFIG_MEM_BANK b where a.BIN =substring('" + PAN + "',1,6) AND a.MEM_BANK_ID=b.MEM_BANK_ID";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details3-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_gvTxns4(string PAN)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "select b.MEM_BANK_NAME from RECON_CONFIG_MEM_BIN a, RECON_CONFIG_MEM_BANK b where a.BIN =substring('" + PAN + "',1,6) AND a.MEM_BANK_ID=b.MEM_BANK_ID";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details3-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public SqlDataReader Button_Register(string FinId)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "select FINTYPE_ID from RECON_FINANCIALTYPE where FIN_ID='" + FinId + "'";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("PAN_TextChanged-:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_Button_Register(string FinId)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "select FINTYPE_ID from RECON_FINANCIALTYPE where FIN_ID='" + FinId + "'";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("PAN_TextChanged-:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public SqlDataReader Button_Register1(string FinId, string PAN, string Refnum, string TxnDate)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                //Query = "SELECT TYPE,DISPUTE_TYPE,CHN,ACCNO as ACCNO,TXN_AMOUNT,REFNUM,FUND_FLAG,DISPUTE_ID,EJ_RETRACT_FLAG FROM DISPUTE_ADJ_VIEW WHERE TYPE = 2 AND FUND_FLAG <> 'Y' AND FIN_ID='" + FinId + "' AND CHN='" + PAN + "' AND TXN_DATE= CONVERT(DATE,'" + TxnDate + "',103) AND REFNUM='" + Refnum + "'";
                Query = "SELECT TYPE,DISPUTE_TYPE,CHN,ACCNO as ACCNO,TXN_AMOUNT,REFNUM,FUND_FLAG,DISPUTE_ID,EJ_RETRACT_FLAG FROM RECON_CHARGEBACK WHERE TYPE = 2 AND FUND_FLAG <> 'Y' AND FIN_ID='" + FinId + "' AND CHN='" + PAN + "' AND TXN_DATE= CONVERT(DATE,'" + TxnDate + "',103) AND REFNUM='" + Refnum + "'";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_Button_Register1(string FinId, string PAN, string Refnum, string TxnDate)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                //Query = "SELECT TYPE,DISPUTE_TYPE,CHN,ACCNO as ACCNO,TXN_AMOUNT,REFNUM,FUND_FLAG,DISPUTE_ID,EJ_RETRACT_FLAG FROM DISPUTE_ADJ_VIEW WHERE TYPE = 2 AND FUND_FLAG <> 'Y' AND FIN_ID='" + FinId + "' AND CHN='" + PAN + "' AND TXN_DATE= CONVERT(DATE,'" + TxnDate + "',103) AND REFNUM='" + Refnum + "'";
                Query = "SELECT TYPE,DISPUTE_TYPE,CHN,ACCNO as ACCNO,TXN_AMOUNT,REFNUM,FUND_FLAG,DISPUTE_ID,EJ_RETRACT_FLAG FROM RECON_CHARGEBACK WHERE TYPE = 2 AND FUND_FLAG <> 'Y' AND FIN_ID='" + FinId + "' AND CHN='" + PAN + "' AND TXN_DATE= CONVERT(DATE,'" + TxnDate + "',103) AND REFNUM='" + Refnum + "'";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public SqlDataReader Button_Register_PREAR(string FinId, string PAN, string Refnum, string TxnDate)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                //Query = "SELECT TYPE,DISPUTE_TYPE,CHN,ACCNO as ACCNO,TXN_AMOUNT,REFNUM,FUND_FLAG,DISPUTE_ID,EJ_RETRACT_FLAG FROM DISPUTE_ADJ_VIEW WHERE TYPE = 8 AND FUND_FLAG <> 'Y' AND FIN_ID='" + FinId + "' AND CHN='" + PAN + "' AND TXN_DATE= CONVERT(DATE,'" + TxnDate + "',103) AND REFNUM='" + Refnum + "'";
                Query = "SELECT TYPE,DISPUTE_TYPE,CHN,ACCNO as ACCNO,TXN_AMOUNT,REFNUM,FUND_FLAG,DISPUTE_ID,EJ_RETRACT_FLAG FROM RECON_CHARGEBACK WHERE TYPE = 8 AND FUND_FLAG <> 'Y' AND FIN_ID='" + FinId + "' AND CHN='" + PAN + "' AND TXN_DATE= CONVERT(DATE,'" + TxnDate + "',103) AND REFNUM='" + Refnum + "'";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_Button_Register_PREAR(string FinId, string PAN, string Refnum, string TxnDate)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                //Query = "SELECT TYPE,DISPUTE_TYPE,CHN,ACCNO as ACCNO,TXN_AMOUNT,REFNUM,FUND_FLAG,DISPUTE_ID,EJ_RETRACT_FLAG FROM DISPUTE_ADJ_VIEW WHERE TYPE = 8 AND FUND_FLAG <> 'Y' AND FIN_ID='" + FinId + "' AND CHN='" + PAN + "' AND TXN_DATE= CONVERT(DATE,'" + TxnDate + "',103) AND REFNUM='" + Refnum + "'";
                Query = "SELECT TYPE,DISPUTE_TYPE,CHN,ACCNO as ACCNO,TXN_AMOUNT,REFNUM,FUND_FLAG,DISPUTE_ID,EJ_RETRACT_FLAG FROM RECON_CHARGEBACK WHERE TYPE = 8 AND FUND_FLAG <> 'Y' AND FIN_ID='" + FinId + "' AND CHN='" + PAN + "' AND TXN_DATE= CONVERT(DATE,'" + TxnDate + "',103) AND REFNUM='" + Refnum + "'";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public string Button_Register_CRADJ_PREAR_Status(string ChargebackID, string DisputeID)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Msg = string.Empty;
                try
                {
                    Query = "UPDATE RECON_CHARGEBACK_STATUS SET REPRESENTMENT_ID = '" + ChargebackID + "'  WHERE DISPUTE_ID ='" + DisputeID + "'";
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
                string Msg = string.Empty;
                try
                {
                    Query = "UPDATE RECON_CHARGEBACK_STATUS SET REPRESENTMENT_ID = '" + ChargebackID + "'  WHERE DISPUTE_ID ='" + DisputeID + "'";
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
        public string Button_Register_Complaint_Status(string ChargebackID, string ComplaintID)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Msg = string.Empty;
                try
                {
                    Query = "update RECON_COMPLAINT_REGISTER set CHARGEBACK_ID='" + ChargebackID + "' where COMPLAINT_ID='" + ComplaintID + "'";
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
                string Msg = string.Empty;
                try
                {
                    Query = "update RECON_COMPLAINT_REGISTER set CHARGEBACK_ID='" + ChargebackID + "' where COMPLAINT_ID='" + ComplaintID + "'";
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
        public string Button_Register3(string Tbl_Name, string DISPUTE_TYPE, string FinId, string SwSeqNo, string PAN, string Refnum, string TxnDate)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Msg = string.Empty;
                try
                {
                    if (SwSeqNo != "")
                    {
                        Query = "UPDATE " + Tbl_Name + " SET DISPUTE_FLAG = '" + DISPUTE_TYPE + "' WHERE FIN_ID='" + FinId + "' AND SEQNO = '" + SwSeqNo + "' ";
                        DAL.ExecuteDML(Query, CommandType.Text);
                        return Msg;
                    }
                    else
                    {
                        Query = "UPDATE " + Tbl_Name + " SET DISPUTE_FLAG = '" + DISPUTE_TYPE + "' WHERE FIN_ID='" + FinId + "' AND PAN='" + PAN + "' AND REFNUM='" + Refnum + "' AND TRANSACTION_DATE = '" + TxnDate + "' ";
                        DAL.ExecuteDML(Query, CommandType.Text);
                        return Msg;
                    }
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
                string Msg = string.Empty;
                try
                {
                    if (SwSeqNo != "")
                    {
                        Query = "UPDATE " + Tbl_Name + " SET DISPUTE_FLAG = '" + DISPUTE_TYPE + "' WHERE FIN_ID='" + FinId + "' AND SEQNO = '" + SwSeqNo + "' ";
                        DAL.ExecuteDML(Query, CommandType.Text);
                        return Msg;
                    }
                    else
                    {
                        Query = "UPDATE " + Tbl_Name + " SET DISPUTE_FLAG = '" + DISPUTE_TYPE + "' WHERE FIN_ID='" + FinId + "' AND PAN='" + PAN + "' AND REFNUM='" + Refnum + "' AND TRANSACTION_DATE = '" + TxnDate + "' ";
                        DAL.ExecuteDML(Query, CommandType.Text);
                        return Msg;
                    }
                }
                catch (Exception ex)
                {
                    DAL.RollbackTransaction();
                    return ex.Message.ToString();
                }
            }
        }
        public SqlDataReader Button_Register10(string FinId, string SwSeqNo, string PAN, string Refnum, string TxnDate)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                if (SwSeqNo != "")
                {
                    Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','SEQNO','F1','P','A') +'WHERE SEQNO= " + SwSeqNo + "'";
                }
                else
                {
                    Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','PAN,REFNUM,TRANSACTION_DATE','F1','P','A') +'WHERE PAN=' " + PAN + "' AND REFNUM='" + Refnum + "',TRANSACTION_DATE='" + TxnDate + "''";
                }
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_Button_Register10(string FinId, string SwSeqNo, string PAN, string Refnum, string TxnDate)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                if (SwSeqNo != "")
                {
                    Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','SEQNO','F1','P','A') +'WHERE SEQNO= " + SwSeqNo + "'";
                }
                else
                {
                    Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','PAN,REFNUM,TRANSACTION_DATE','F1','P','A') +'WHERE PAN=' " + PAN + "' AND REFNUM='" + Refnum + "',TRANSACTION_DATE='" + TxnDate + "''";
                }
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public string Button_Register_DisputeStatusTable(string ChargebackID)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Msg = string.Empty;
                try
                {
                    string table = HttpContext.Current.Session["DisputeStatusTable"].ToString();
                    //Query = "UPDATE " + table + " SET DISPUTE_SEQNO = 0  WHERE DISPUTE_ID = '" + ChargebackID + "'";
                    Query = "UPDATE RECON_CHARGEBACK_STATUS SET DISPUTE_SEQNO = 0  WHERE DISPUTE_ID = '" + ChargebackID + "'";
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
                string Msg = string.Empty;
                try
                {
                    string table = HttpContext.Current.Session["DisputeStatusTable"].ToString();
                    //Query = "UPDATE " + table + " SET DISPUTE_SEQNO = 0  WHERE DISPUTE_ID = '" + ChargebackID + "'";
                    Query = "UPDATE RECON_CHARGEBACK_STATUS SET DISPUTE_SEQNO = 0  WHERE DISPUTE_ID = '" + ChargebackID + "'";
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
        */
    }

    public class BL_DisputeStatusManagement : ActivityLog
    {
        string Query;
        private string _DisputeType;
        public string DisputeType
        {
            get
            {
                return _DisputeType;
            }
            set
            {
                _DisputeType = value;
            }
        }
        private string _DisputeStatus;
        public string DisputeStatus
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
        private string _TxnStartDate;
        public string TxnStartDate
        {
            get
            {
                return _TxnStartDate;
            }
            set
            {
                _TxnStartDate = value;
            }
        }
        private string _TxnEndDate;
        public string TxnEndDate
        {
            get
            {
                return _TxnEndDate;
            }
            set
            {
                _TxnEndDate = value;
            }
        }
        public BL_DisputeStatusManagement()
        {
            Query = string.Empty;
        }
        public void BindDisputeGrid()
        {

        }

        public void BindDisputeStatusMgmtEntity(string FinId, DropDownList ddl)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "Select ENTITY_ID,ENTITY_NAME From RECON_ENTITY WHERE FIN_ID='" + FinId + "' AND ENTITY_TYPE = 'N'";
                DataTable dt = new DataTable();
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.Items.Clear();
                ddl.DataSource = dt;
                ddl.DataTextField = "ENTITY_NAME";
                ddl.DataValueField = "ENTITY_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "Select ENTITY_ID,ENTITY_NAME From RECON_ENTITY WHERE FIN_ID='" + FinId + "' AND ENTITY_TYPE = 'N'";
                DataTable dt = new DataTable();
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.Items.Clear();
                ddl.DataSource = dt;
                ddl.DataTextField = "ENTITY_NAME";
                ddl.DataValueField = "ENTITY_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
            }
        }
        public SqlDataReader BindDisputeStatusMgmtRemarksPopulate_Sql()
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT DISTINCT(REASON), REASON_CODE FROM RECON_REASONCODECONFIG ORDER BY REASON_CODE";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public void BindRemark(DropDownList ddl)
        {
            string Query = string.Empty;
            DataTable dt = new DataTable();
            Query = "SELECT DISTINCT(REASON), REASON_CODE FROM RECON_CONFIG_REASONCODE ORDER BY REASON_CODE";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "REASON";
            ddl.DataValueField = "REASON_CODE";
            ddl.DataBind();

        }
        public OracleDataReader BindDisputeStatusMgmtRemarksPopulate_Oracle()
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT DISTINCT(REASON), REASON_CODE FROM RECON_REASONCODECONFIG ORDER BY REASON_CODE";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public string Button_Remarks(string FinId, string DisputeTable, string Remarks, string DisputeId)
        {
            try
            {
                string Msg = "Remarks Updated Successfully...";
                int count = 0;
                string Query = "UPDATE " + DisputeTable + " SET NARRATION = '" + Remarks.ToString().Trim() + "' WHERE FIN_ID = '" + FinId + "' AND DISPUTE_ID = '" + DisputeId + "'";
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    count = DAL.ExecuteDML(Query, CommandType.Text);
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    count = DAL.ExecuteDML(Query, CommandType.Text);
                }
                return Msg;
            }
            catch (Exception ex)
            {

                return ex.Message.ToString();
            }

        }
        public DataSet ButtonViewDetail(string Finid, string DisputeId, GridView gv)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                string Query = string.Empty;
                Finid = HttpContext.Current.Session["FinID"].ToString();
                string UserName = HttpContext.Current.Session["UserName"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT DISPUTE_ID,CHN,ACC_NO,DATE_OF_CLAIM,BANK_NAME,UPPER(NETWORK_NAME) as NETWORK_NAME,TXN_AMOUNT,DISP_AMT,CLAIM_AMT,TXN_DATE,REFNUM,DISPUTE_TYPE,case when dispute_status = 0 then 'Pending' else (case when dispute_status = 1 then 'Approved' else 'Represent' end) end as DISPUTE_STATUS,REFNUM,SEQUENCE_NO FROM VW_DISPUTE_ADJ WHERE DISPUTE_ID  in (" + DisputeId + ") AND FIN_ID='" + Finid + "'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
            else
            {
                string Query = string.Empty;
                Finid = HttpContext.Current.Session["FinID"].ToString();
                string UserName = HttpContext.Current.Session["UserName"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT DISPUTE_ID,CHN,ACC_NO,DATE_OF_CLAIM,BANK_NAME,UPPER(NETWORK_NAME) as NETWORK_NAME,TXN_AMOUNT,DISP_AMT,CLAIM_AMT,TXN_DATE,REFNUM,DISPUTE_TYPE,case when dispute_status = 0 then 'Pending' else (case when dispute_status = 1 then 'Approved' else 'Represent' end) end as DISPUTE_STATUS,REFNUM,SEQUENCE_NO FROM VW_DISPUTE_ADJ WHERE DISPUTE_ID  in (" + DisputeId + ") AND FIN_ID='" + Finid + "'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
        }
        public void ButtonViewDetail_Old(string Finid, string DisputeId, GridView gv)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Finid = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT DISPUTE_ID,CHN,ACC_NO,DATE_OF_CLAIM,BANK_NAME,UPPER(NETWORK_NAME) as NETWORK_NAME,TXN_AMOUNT,DISP_AMT,CLAIM_AMT,TXN_DATE,REFNUM,DISPUTE_TYPE,case when dispute_status = 0 then 'Pending' else (case when dispute_status = 1 then 'Approved' else 'Represent' end) end as DISPUTE_STATUS,REFNUM,SEQUENCE_NO FROM VW_DISPUTE_ADJ WHERE DISPUTE_ID  in (" + DisputeId + ") AND FIN_ID='" + Finid + "'";
                DataTable dt = new DataTable();
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                gv.DataSource = dt;
                gv.DataBind();
            }
            else
            {
                Finid = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT DISPUTE_ID,CHN,ACC_NO,DATE_OF_CLAIM,BANK_NAME,UPPER(NETWORK_NAME) as NETWORK_NAME,TXN_AMOUNT,DISP_AMT,CLAIM_AMT,TXN_DATE,REFNUM,DISPUTE_TYPE,case when dispute_status = 0 then 'Pending' else (case when dispute_status = 1 then 'Approved' else 'Represent' end) end as DISPUTE_STATUS,REFNUM,SEQUENCE_NO FROM VW_DISPUTE_ADJ WHERE DISPUTE_ID  in (" + DisputeId + ") AND FIN_ID='" + Finid + "'";
                DataTable dt = new DataTable();
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                gv.DataSource = dt;
                gv.DataBind();
            }
        }
        public SqlDataReader ButtonFilterDispPendingDays(string Finid, DropDownList ddlEntname)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                //Query = "SELECT OUR_CUST_DAYS,OTHER_CUST_DAYS,CREDIT_ADJ_DAYS,DEBIT_ADJ_DAYS FROM RECON_CONFIGURATIONS WHERE FIN_ID='" + Finid + "' AND ENTITY_ID='" + ddlEntname.SelectedValue + "'";
                //Query = "SELECT CHA_OUR_DAYS,REP_OUR_DAYS,CHA_OTHER_DAYS,REP_OTHER_DAYS,CR_ADJ_DAYS,DB_ADJ_DAYS FROM RECON_CONFIG_DISPUTE WHERE FIN_ID='" + Finid + "' AND ENTITY_ID='" + ddlEntname.SelectedValue + "'";
                Query = "SELECT CHA_OUR_DAYS,REP_OUR_DAYS,CHA_OTHER_DAYS,REP_OTHER_DAYS,CR_ADJ_DAYS,DB_ADJ_DAYS FROM RECON_CONFIG_DISPUTE WHERE FIN_ID='" + Finid + "'";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public DataTable PendingDays(string Finid)
        {
            DataTable dt = new DataTable();
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    //Query = "SELECT OUR_CUST_DAYS,OTHER_CUST_DAYS,CREDIT_ADJ_DAYS,DEBIT_ADJ_DAYS FROM RECON_CONFIGURATIONS WHERE FIN_ID='" + Finid + "' AND ENTITY_ID='" + ddlEntname.SelectedValue + "'";
                    Query = "SELECT CHA_OUR_DAYS,REP_OUR_DAYS,CHA_OTHER_DAYS,REP_OTHER_DAYS,CR_ADJ_DAYS,DB_ADJ_DAYS FROM RECON_CONFIG_DISPUTE WHERE FIN_ID='" + Finid + "'";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    //Query = "SELECT OUR_CUST_DAYS,OTHER_CUST_DAYS,CREDIT_ADJ_DAYS,DEBIT_ADJ_DAYS FROM RECON_CONFIGURATIONS WHERE FIN_ID='" + Finid + "' AND ENTITY_ID='" + ddlEntname.SelectedValue + "'";
                    Query = "SELECT CHA_OUR_DAYS,REP_OUR_DAYS,CHA_OTHER_DAYS,REP_OTHER_DAYS,CR_ADJ_DAYS,DB_ADJ_DAYS FROM RECON_CONFIG_DISPUTE WHERE FIN_ID='" + Finid + "'";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);

                }
                return dt;
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        //public void ButtonFilterDisputeMaxDays(string Max_Days, GridView gv)
        //{
        //    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //    Query = "SELECT DATEADD (" + "DD" + "," + Max_Days + ",CONVERT(DATE,GETDATE() ,103))";
        //    DataTable dt = new DataTable();
        //    DAL.ReturnDataTable(Query, CommandType.Text, dt);
        //    gv.DataSource = dt;
        //    gv.DataBind();
        //}
        public string MaxDays(int Max_Days, GridView gv)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    Query = "select sysdate+" + Max_Days + " from dual";
                    return DAL.ReturnScalar(Query, CommandType.Text);
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    //Query = "SELECT DATEADD (" + "DD" + "," + Max_Days + ",CONVERT(DATE,GETDATE() ,103))";
                    Query = "SELECT DATEADD(DAY," + Max_Days + ",GETDATE())  FROM SYS.OBJECTS";
                    return DAL.ReturnScalar(Query, CommandType.Text);
                }
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }

        public string ButtonUpdateStatusFundTranASNO(string DisputeTable, DropDownList ddlUpdFund, string DispId, string FinId)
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
                    Query = "UPDATE " + DisputeTable + " SET FUND_TRN_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund.SelectedValue + "', FUND_TRN_USR = '" + UserName + "' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "FUND TRANSAFER AS NO Updated Successfully";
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
                    Query = "UPDATE " + DisputeTable + " SET FUND_TRN_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund.SelectedValue + "', FUND_TRN_USR = '" + UserName + "' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "FUND TRANSAFER AS NO Updated Successfully";
                    return Msg;
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
        }
        public SqlDataReader ButtonUpdateStatusFundTranASNO1(string SwSeqNo)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','SAF_INDICATOR','F1','A','A') +'WHERE SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_ButtonUpdateStatusFundTranASNO1(string SwSeqNo)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','SAF_INDICATOR','F1','A','A') +'WHERE SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public SqlDataReader ButtonUpdateStatusFundTranASNO2(string FinId, string gvRowUp, string txt_Date)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT COALESCE(SUM(OVERAGE),0) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + FinId + "' AND ATM_ID = '" + gvRowUp + "' AND LOAD_DATE IN (SELECT MIN(LOAD_DATE) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + FinId + "' AND LOAD_DATE >='" + txt_Date + "' AND ATM_ID = '" + gvRowUp + "')";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_ButtonUpdateStatusFundTranASNO2(string FinId, string gvRowUp, string txt_Date)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            DataTable DT = new DataTable();
            QUERY = "SELECT COALESCE(SUM(OVERAGE),0) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + FinId + "' AND ATM_ID = '" + gvRowUp + "' AND LOAD_DATE IN (SELECT MIN(LOAD_DATE) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + FinId + "' AND LOAD_DATE >='" + txt_Date + "' AND ATM_ID = '" + gvRowUp + "')";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public string UpdateDisputetableforOverageFound(string FinId, string DisputeTable, string DispId)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Dispute table for Overage Found";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_UpdateDisputetableforOverageFound:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
            else
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Dispute table for Overage Found";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_UpdateDisputetableforOverageFound:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
        }
        public string UpdateDisputetableforDC_NO_A(string FinId, string DisputeTable, string DispId)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Dispute table for DC_NO A";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_UpdateDisputetableforDC_NO_A:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
            else
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Dispute table for DC_NO A";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_UpdateDisputetableforDC_NO_A:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
        }
        public string UpdateDisputetableforDC_NO_C(string FinId, string DisputeTable, string DispId)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'C' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Dispute table for DC_NO C";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_UpdateDisputetableforDC_NO_C:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
            else
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'C' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Dispute table for DC_NO C";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_UpdateDisputetableforDC_NO_C:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
        }
        public SqlDataReader UpdateDisputetableforDC_NO_C_SWITCH(string FinId, string SwSeqNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','TBL_NAME','F1','A','A') +'WHERE AND FIN_ID = '" + FinId + "' AND SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_UpdateDisputetableforDC_NO_C_SWITCH(string FinId, string SwSeqNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','TBL_NAME','F1','A','A') +'WHERE AND FIN_ID = '" + FinId + "' AND SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public SqlDataReader UpdateDisputetableforDC_NO_C_MEMBER(string FinId, string SwSeqNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','TBL_NAME','F1','A','A') +'WHERE AND FIN_ID = '" + FinId + "' AND SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_UpdateDisputetableforDC_NO_C_MEMBER(string FinId, string SwSeqNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','TBL_NAME','F1','A','A') +'WHERE AND FIN_ID = '" + FinId + "' AND SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public SqlDataReader UpdateDisputetableforDC_NO_C_ATM(string FinId, string SwSeqNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','TBL_NAME','F1','A','A') +'WHERE AND FIN_ID = '" + FinId + "' AND SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_UpdateDisputetableforDC_NO_C_ATM(string FinId, string SwSeqNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','TBL_NAME','F1','A','A') +'WHERE AND FIN_ID = '" + FinId + "' AND SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }

        //===RESETING THE DISPUTE TYPE IN TRANSACTION TABLE FOR REJECTED PRO-ACTIVE TRANSACTIONS==========
        public string UpdateDisputetableforRejProActive_SWITCH(string FinId, string Tbl_Name, string SwSeqNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + Tbl_Name + " SET DISPUTE_FLAG = NULL WHERE FIN_ID='" + FinId + "' AND SEQNO='" + SwSeqNo + "'";
                    Msg = "Update Dispute table for RejProActive_SWITCH";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_UpdateDisputetableforRejProActive_SWITCH:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
            else
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + Tbl_Name + " SET DISPUTE_FLAG = NULL WHERE FIN_ID='" + FinId + "' AND SEQNO='" + SwSeqNo + "'";
                    Msg = "Update Dispute table for RejProActive_SWITCH";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_UpdateDisputetableforRejProActive_SWITCH:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
        }
        public string UpdateDisputetableforRejProActive_HOST(string FinId, string Tbl_Name, string SwSeqNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + Tbl_Name + " SET DISPUTE_FLAG = NULL WHERE FIN_ID='" + FinId + "' AND SEQNO='" + SwSeqNo + "'";
                    Msg = "Update Dispute table for RejProActive_HOST";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_UpdateDisputetableforRejProActive_HOST:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
            else
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + Tbl_Name + " SET DISPUTE_FLAG = NULL WHERE FIN_ID='" + FinId + "' AND SEQNO='" + SwSeqNo + "'";
                    Msg = "Update Dispute table for RejProActive_HOST";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_UpdateDisputetableforRejProActive_HOST:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
        }
        public string UpdateDisputetableforRejProActive_MEMBER(string FinId, string Tbl_Name, string SwSeqNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + Tbl_Name + " SET DISPUTE_FLAG = NULL WHERE FIN_ID='" + FinId + "' AND SEQNO='" + SwSeqNo + "'";
                    Msg = "Update Dispute table for RejProActive_MEMBER";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_UpdateDisputetableforRejProActive_MEMBER:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
            else
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + Tbl_Name + " SET DISPUTE_FLAG = NULL WHERE FIN_ID='" + FinId + "' AND SEQNO='" + SwSeqNo + "'";
                    Msg = "Update Dispute table for RejProActive_MEMBER";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_UpdateDisputetableforRejProActive_MEMBER:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
        }
        public string UpdateDisputetableforRejProActive_ATM(string FinId, string Tbl_Name, string SwSeqNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + Tbl_Name + " SET DISPUTE_FLAG = NULL WHERE FIN_ID='" + FinId + "' AND SEQNO='" + SwSeqNo + "'";
                    Msg = "Update Dispute table for RejProActive_ATM";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_UpdateDisputetableforRejProActive_ATM:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
            else
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + Tbl_Name + " SET DISPUTE_FLAG = NULL WHERE FIN_ID='" + FinId + "' AND SEQNO='" + SwSeqNo + "'";
                    Msg = "Update Dispute table for RejProActive_ATM";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_UpdateDisputetableforRejProActive_ATM:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
        }

        //======== STATUS UPDATE FOR FOLLOWING DISPUTE TYPES ===============
        public string StatusUpdate_DisputeType(string FinId, string DisputeTbl, string DispId)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                try
                {
                    string UserName = HttpContext.Current.Session["UserName"].ToString();
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTbl + " SET AUTHORIZE_USER='" + UserName + "' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for Dispute Type";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_DisputeType:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
            else
            {
                try
                {
                    string UserName = HttpContext.Current.Session["UserName"].ToString();
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTbl + " SET AUTHORIZE_USER='" + UserName + "' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for Dispute Type";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_DisputeType:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
        }

        //======== ICHBK REPRESENT CASE - GL POSTIN ===============
        public string StatusUpdate_ICHBK_DC_NO_R(string FinId, string DisputeTable, string DispId)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'R' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for ICHBK DC_NO R";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_ICHBK_DC_NO_R:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
            else
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'R' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for ICHBK DC_NO R";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_ICHBK_DC_NO_R:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
        }
        public string StatusUpdate_PROCRC_PRODRC_DC_NO_R(string FinId, string DisputeTable, string DispId)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'R' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for PROCRC_PRODRC DC_NO R";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_DC_NO_R:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
            else
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'R' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for PROCRC_PRODRC DC_NO R";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_DC_NO_R:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
        }
        public string StatusUpdate_ONUSC_DC_NO_R(string FinId, string DisputeTable, string DispId)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'R' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for ONUSC DC_NO R";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_ONUSC_DC_NO_R:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
            else
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'R' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for ONUSC DC_NO R";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_ONUSC_DC_NO_R:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
        }
        public string StatusUpdate_CR_DR_PRE_GF_DC_NO_R(string FinId, string DisputeTable, string DispId)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'R' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for CR_DR_PRE_GF DC_NO R";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_CR_DR_PRE_GF_DC_NO_R:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
            else
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'R' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for CR_DR_PRE_GF DC_NO R";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_CR_DR_PRE_GF_DC_NO_R:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
        }
        public SqlDataReader StatusUpdate_CR_DR_PRE_GF_DC_NO_R_HOST(string FinId, string SwSeqNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','SEQNO','F1','A','A') +'WHERE AND FIN_ID = '" + FinId + "' AND SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_StatusUpdate_CR_DR_PRE_GF_DC_NO_R_HOST(string FinId, string SwSeqNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','SEQNO','F1','A','A') +'WHERE AND FIN_ID = '" + FinId + "' AND SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public string StatusUpdate_CASHFND_ATM_DC_NO_F(string FinId, string DisputeTable, string DispId)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for CASHFND_ATM DC_NO F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_CASHFND_ATM_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
            else
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for CASHFND_ATM DC_NO F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_CASHFND_ATM_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
        }

        //OTHER THAN CASH RETRACT CASE-- like HARDWARE FAILURE
        public string StatusUpdate_RETCASE_HF_DC_NO_F(string FinId, string DisputeTable, string DispId)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for RETCASE_HF DC_NO F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_RETCASE_HF_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
            else
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for RETCASE_HF DC_NO F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_RETCASE_HF_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
        }
        public SqlDataReader StatusUpdate_RETCASE_HF_DC_NO_F_HOST(string FinId, string SwSeqNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','SEQNO','F1','A','A') +'WHERE AND FIN_ID = '" + FinId + "' AND SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_StatusUpdate_RETCASE_HF_DC_NO_F_HOST(string FinId, string SwSeqNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','SEQNO','F1','A','A') +'WHERE AND FIN_ID = '" + FinId + "' AND SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }

        //CASH FOUND IN ATM for HOST_HIST_VIEW
        public string StatusUpdate_CFA_DC_NO_A(string FinId, string DisputeTable, string DispId)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for CFA DC_NO A";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_CFA_DC_NO_A:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
            else
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for CFA DC_NO A";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_CFA_DC_NO_A:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
        }
        //CASH PRESENT IN RECEIVABLE
        public string StatusUpdate_CPREC_DC_NO_A(string FinId, string DisputeTable, string DispId)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for CPREC DC_NO A";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_CPREC_DC_NO_A:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
            else
            {
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for CPREC DC_NO A";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception Ex)
                {
                    Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_CPREC_DC_NO_A:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                    return Ex.Message;
                }
            }
        }

        public string StatusUpdate_DRADJ_DC_NO_A(string FinId, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for DRADJ DC_NO A";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for DRADJ DC_NO A";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_DRADJ_DC_NO_A:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string StatusUpdate_DRADJ1_DC_NO_A(string FinId, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DISPUTE_SEQNO = 0,DC_NO = 'A'  WHERE DISPUTE_ID = '" + DispId + "'";
                    Msg = "Update Status Update for DRADJ1 DC_NO A";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DISPUTE_SEQNO = 0,DC_NO = 'A'  WHERE DISPUTE_ID = '" + DispId + "'";
                    Msg = "Update Status Update for DRADJ1 DC_NO A";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_DRADJ1_DC_NO_A:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string StatusUpdate_DRADJ2_DC_NO_C(string FinId, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'C'  WHERE DISPUTE_ID = '" + DispId + "'";
                    Msg = "Update Status Update for DRADJ2 DC_NO C";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'C'  WHERE DISPUTE_ID = '" + DispId + "'";
                    Msg = "Update Status Update for DRADJ2 DC_NO C";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_DRADJ2_DC_NO_C:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string StatusUpdate_CRADJ_DC_NO_F(string FinId, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for CRADJ DC_NO F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for CRADJ DC_NO F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_CRADJ_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public SqlDataReader StatusUpdate_CRADJ_DC_NO_F_HOST(string FinId, string SwSeqNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','SEQNO','F1','A','A') +'WHERE AND FIN_ID = '" + FinId + "' AND SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_StatusUpdate_CRADJ_DC_NO_F_HOST(string FinId, string SwSeqNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','SEQNO','F1','A','A') +'WHERE AND FIN_ID = '" + FinId + "' AND SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public string StatusUpdate_CRADJ1_DC_NO_A(string FinId, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for CRADJ1 DC_NO A";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for CRADJ1 DC_NO A";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_CRADJ1_DC_NO_A:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string StatusUpdate_CRADJ2_DC_NO_A(string FinId, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for CRADJ2 DC_NO A";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for CRADJ2 DC_NO A";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_CRADJ2_DC_NO_A:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string StatusUpdate_CRADJ3_DC_NO_A(string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DISPUTE_SEQNO = 0  WHERE DISPUTE_ID = '" + DispId + "'";
                    Msg = "Update Status Update for CRADJ3";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DISPUTE_SEQNO = 0  WHERE DISPUTE_ID = '" + DispId + "'";
                    Msg = "Update Status Update for CRADJ3";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_CRADJ3" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public SqlDataReader StatusUpdate_CRADJ3_DC_NO_A_ATM(string FinId, string SwSeqNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','SAF_INDICATOR','F1','A','A') +'WHERE AND FIN_ID = '" + FinId + "' AND SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_StatusUpdate_CRADJ3_DC_NO_A_ATM(string FinId, string SwSeqNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','SAF_INDICATOR','F1','A','A') +'WHERE AND FIN_ID = '" + FinId + "' AND SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public string StatusUpdate_ATM_DC_NO_A(string FinId, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for ATM DC_NO A";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for ATM DC_NO A";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_ATM_DC_NO_A:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }

        //OTHER THAN CASH RETRACT CASE-- like HARDWARE FAILURE
        public string StatusUpdate_ATM_CR_HF(string FinId, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for ATM_CR_HF";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for ATM_CR_HF";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_ATM_CR_HF:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string StatusUpdate_ATM_CR_HF_DC_NO_C(string FinId, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'C' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for ATM_CR_HF_DC_NO_C";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'C' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for ATM_CR_HF_DC_NO_C";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_ATM_CR_HF_DC_NO_C:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }

        public string StatusUpdate_ATM_PRODRC_DC_NO_A(string FinId, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for ATM_PRODRC_DC_NO_A";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for ATM_PRODRC_DC_NO_A";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_ATM_PRODRC_DC_NO_A:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string StatusUpdate_ATM_PRODRC_DC_NO_C(string FinId, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'C' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for ATM_PRODRC_DC_NO_C";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'C' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for ATM_PRODRC_DC_NO_C";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_ATM_PRODRC_DC_NO_C:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }

        //==================================== FOR UPDATING STATUS AS A CHECKER COMPLETED ====================================================
        //==================================== FOR UPDATING STATUS AS A FIND TRANSFER CASE ====================================================
        public string StatusUpdate_ONUSC_CHK_FT(string FinId, string DisputeTable, DropDownList ddlUpdFund, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    string UserName = HttpContext.Current.Session["UserName"].ToString();
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET FUND_TRN_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund + "', FUND_TRN_USR = '" + UserName + "' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for ATM_PRODRC_DC_NO_C";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    string UserName = HttpContext.Current.Session["UserName"].ToString();
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET FUND_TRN_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund + "', FUND_TRN_USR = '" + UserName + "' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for ATM_PRODRC_DC_NO_C";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_ATM_PRODRC_DC_NO_C:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string StatusUpdate_PROCRC_PRODRC_CHK_FT(string FinId, string DisputeTable, DropDownList ddlUpdFund, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    string UserName = HttpContext.Current.Session["UserName"].ToString();
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET FUND_TRN_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund.SelectedValue + "', FUND_TRN_USR = '" + UserName + "' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_CHK_FT";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    string UserName = HttpContext.Current.Session["UserName"].ToString();
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET FUND_TRN_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund.SelectedValue + "', FUND_TRN_USR = '" + UserName + "' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_CHK_FT";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_CHK_FT:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string StatusUpdate_PROCRC_PRODRC_1_CHK_FT(string FinId, string DisputeTable, DropDownList ddlUpdFund, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    string UserName = HttpContext.Current.Session["UserName"].ToString();
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET FUND_TRN_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund.SelectedValue + "', FUND_TRN_USR = '" + UserName + "' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_1_CHK_FT";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    string UserName = HttpContext.Current.Session["UserName"].ToString();
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET FUND_TRN_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund.SelectedValue + "', FUND_TRN_USR = '" + UserName + "' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_1_CHK_FT";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_1_CHK_FT:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public SqlDataReader StatusUpdate_PROCRC_PRODRC_1_CHK_FT_ATM(string FinId, string SwSeqNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','SAF_INDICATOR','F1','A','A') +'WHERE AND FIN_ID = '" + FinId + "' AND SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_StatusUpdate_PROCRC_PRODRC_1_CHK_FT_ATM(string FinId, string SwSeqNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','SAF_INDICATOR','F1','A','A') +'WHERE AND FIN_ID = '" + FinId + "' AND SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }

        //OVERAGE IS FOUND
        public string StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F(string FinId, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string StatusUpdate_PROCRC_PRODRC_OVGFND_ATM_CHK_FT_DC_NO_F(string FinId, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public SqlDataReader StatusUpdate_PROCRC_PRODRC_OVGFND_ATM_CHK_FT_DC_NO_F_ATM(string SwSeqNo)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','SAF_INDICATOR','F1','A','A') +'WHERE SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_StatusUpdate_PROCRC_PRODRC_OVGFND_ATM_CHK_FT_DC_NO_F_ATM(string SwSeqNo)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','SAF_INDICATOR','F1','A','A') +'WHERE SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }

        //CASH FOUND IN ATM
        public SqlDataReader StatusUpdate_CFAATM_HOST_DC_NO_F_HOST(string FinId, string SwSeqNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','SEQNO','F1','A','A') +'WHERE AND FIN_ID = '" + FinId + "' AND SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_StatusUpdate_CFAATM_HOST_DC_NO_F_HOST(string FinId, string SwSeqNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','SEQNO','F1','A','A') +'WHERE AND FIN_ID = '" + FinId + "' AND SEQNO= " + SwSeqNo + "'";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public string StatusUpdate_CFAATM_HOST_DC_NO_F(string FinId, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }

        //OTHER THAN CASH RETRACT CASE-- like HARDWARE FAILURE
        public string StatusUpdate_CFAATM_HOST_RT_HF(string FinId, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }

        public string StatusUpdate_CRADJ_HOST(string FinId, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string StatusUpdate_CRADJ_HOST1(string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DISPUTE_SEQNO = 0  WHERE DISPUTE_ID = '" + DispId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DISPUTE_SEQNO = 0  WHERE DISPUTE_ID = '" + DispId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }

        //SHOW DISPUTE STATUS GRID
        public DataSet PopulateShowDispStatusGrid(string SelectQuery, string txtFromdate, string txtToDate)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = SelectQuery + " AND CONVERT(DATE,DATE_OF_CLAIM,103)>=CONVERT(DATE,'" + txtFromdate + "',103) AND CONVERT(DATE,DATE_OF_CLAIM,103)<=CONVERT(DATE,'" + txtToDate + "',103)";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = SelectQuery + " AND CONVERT(DATE,DATE_OF_CLAIM,103)>=CONVERT(DATE,'" + txtFromdate + "',103) AND CONVERT(DATE,DATE_OF_CLAIM,103)<=CONVERT(DATE,'" + txtToDate + "',103)";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
        }

        //===RESETING THE DISPUTE TYPE IN TRANSACTION TABLE FOR REJECTED PRO-ACTIVE TRANSACTIONS==========
        public DataSet SWITCH_REJ_PROACTTXN(string FinId, string SwSeqNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT TBL_NAME FROM SWITCH_HIST_VIEW WHERE FIN_ID='" + FinId + "'  AND SEQNO='" + SwSeqNo + "'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT TBL_NAME FROM SWITCH_HIST_VIEW WHERE FIN_ID='" + FinId + "'  AND SEQNO='" + SwSeqNo + "'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
        }
        public DataSet HOST_REJ_PROACTTXN(string FinId, string SwSeqNo)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT TBL_NAME FROM HOST_HIST_VIEW WHERE FIN_ID='" + FinId + "'  AND SEQNO='" + SwSeqNo + "'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT TBL_NAME FROM HOST_HIST_VIEW WHERE FIN_ID='" + FinId + "'  AND SEQNO='" + SwSeqNo + "'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
        }

        //======== STATUS UPDATE FOR FOLLOWING DISPUTE TYPES ===============
        public string StatusUpdate_DisputeTypes(string DisputeTable, string DispId, string DISPUTE_TYPE, DropDownList ddlUpdFund, string FinId, DropDownList ddlUpdate)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    string UserName = HttpContext.Current.Session["UserName"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    if (ddlUpdFund.SelectedValue == "Y" && ((DISPUTE_TYPE == "ICHBK") || (DISPUTE_TYPE == "PREAR") || (DISPUTE_TYPE == "GF")))
                    {
                        Query = "UPDATE " + DisputeTable + " SET FUND_TRN_FLAG = '" + ddlUpdFund.SelectedValue + "',FUND_TRN_USR='" + UserName + "' ,FUND_TRN_DATE=CONVERT(DATE,GETDATE(),103) WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    }
                    else
                    {
                        Query = "UPDATE " + DisputeTable + " SET AUTH_USR_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund.SelectedValue + "', AUTH_USR_STATUS = '" + ddlUpdate.SelectedValue + "', DISPUTE_STATUS='" + ddlUpdate.SelectedValue + "',AUTHORIZE_USER='" + UserName + "' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    }
                    Msg = "Update Status Update for StatusUpdate_DisputeTypes";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    string UserName = HttpContext.Current.Session["UserName"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    if (ddlUpdFund.SelectedValue == "Y" && ((DISPUTE_TYPE == "ICHBK") || (DISPUTE_TYPE == "PREAR") || (DISPUTE_TYPE == "GF")))
                    {
                        Query = "UPDATE " + DisputeTable + " SET FUND_TRN_FLAG = '" + ddlUpdFund.SelectedValue + "',FUND_TRN_USR='" + UserName + "' ,FUND_TRN_DATE=CONVERT(DATE,GETDATE(),103) WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    }
                    else
                    {
                        Query = "UPDATE " + DisputeTable + " SET AUTH_USR_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund.SelectedValue + "', AUTH_USR_STATUS = '" + ddlUpdate.SelectedValue + "', DISPUTE_STATUS='" + ddlUpdate.SelectedValue + "',AUTHORIZE_USER='" + UserName + "' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    }
                    Msg = "Update Status Update for StatusUpdate_DisputeTypes";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_DisputeTypes:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string StatusUpdate_DisputeTypes1(string DisputeTable, string DispId, string DISPUTE_TYPE, DropDownList ddlUpdFund, string FinId, DropDownList ddlUpdate)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    string UserName = HttpContext.Current.Session["UserName"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    if (ddlUpdFund.SelectedValue == "Y")
                    {
                        Query = "UPDATE " + DisputeTable + " SET FUND_TRN_FLAG = '" + ddlUpdFund.SelectedValue + "',FUND_TRN_USR='" + UserName + "' ,FUND_TRN_DATE=CONVERT(DATE,GETDATE(),103) WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    }
                    else
                    {
                        Query = "UPDATE " + DisputeTable + " SET AUTH_USR_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund.SelectedValue + "', AUTH_USR_STATUS = '" + ddlUpdate.SelectedValue + "', COMPLAINT_STATUS='" + ddlUpdate.SelectedValue + "',AUTHORIZE_USER='" + UserName + "' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    }
                    Msg = "Update Status Update for StatusUpdate_DisputeTypes1";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    string UserName = HttpContext.Current.Session["UserName"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    if (ddlUpdFund.SelectedValue == "Y")
                    {
                        Query = "UPDATE " + DisputeTable + " SET FUND_TRN_FLAG = '" + ddlUpdFund.SelectedValue + "',FUND_TRN_USR='" + UserName + "' ,FUND_TRN_DATE=CONVERT(DATE,GETDATE(),103) WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    }
                    else
                    {
                        Query = "UPDATE " + DisputeTable + " SET AUTH_USR_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund.SelectedValue + "', AUTH_USR_STATUS = '" + ddlUpdate.SelectedValue + "', COMPLAINT_STATUS='" + ddlUpdate.SelectedValue + "',AUTHORIZE_USER='" + UserName + "' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    }
                    Msg = "Update Status Update for StatusUpdate_DisputeTypes1";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_DisputeTypes1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string StatusUpdate_DisputeTypes2(string DisputeTable, string DispId, string DISPUTE_TYPE, DropDownList ddlUpdFund, string FinId, DropDownList ddlUpdate)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    string UserName = HttpContext.Current.Session["UserName"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    if (ddlUpdFund.SelectedValue == "Y")
                    {
                        Query = "UPDATE " + DisputeTable + " SET  FUND_TRN_FLAG = '" + ddlUpdFund.SelectedValue + "',FUND_TRN_USR='" + UserName + "' ,FUND_TRN_DATE=CONVERT(DATE,GETDATE(),103) WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    }
                    else
                    {
                        Query = "UPDATE " + DisputeTable + " SET AUTH_USR_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund.SelectedValue + "', AUTH_USR_STATUS = '" + ddlUpdate.SelectedValue + "', COMPLAINT_STATUS='" + ddlUpdate.SelectedValue + "',AUTHORIZE_USER='" + UserName + "' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    }
                    Msg = "Update Status Update for StatusUpdate_DisputeTypes2";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    string UserName = HttpContext.Current.Session["UserName"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    if (ddlUpdFund.SelectedValue == "Y")
                    {
                        Query = "UPDATE " + DisputeTable + " SET  FUND_TRN_FLAG = '" + ddlUpdFund.SelectedValue + "',FUND_TRN_USR='" + UserName + "' ,FUND_TRN_DATE=CONVERT(DATE,GETDATE(),103) WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    }
                    else
                    {
                        Query = "UPDATE " + DisputeTable + " SET AUTH_USR_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund.SelectedValue + "', AUTH_USR_STATUS = '" + ddlUpdate.SelectedValue + "', COMPLAINT_STATUS='" + ddlUpdate.SelectedValue + "',AUTHORIZE_USER='" + UserName + "' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    }
                    Msg = "Update Status Update for StatusUpdate_DisputeTypes2";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_DisputeTypes2:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }

        //BUTTON TXNDETAILS ATMEJ_HIST_VIEW
        public SqlDataReader ButtonTxnDetails_ATMEJHISTVIEW(string EJTXNSEQNO)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','RESERVE_8','F1','A','A') +'WHERE TXN_SEQUENCE_NUMBER BETWEEN " + EJTXNSEQNO + " -1 AND " + EJTXNSEQNO + " +1";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_ButtonTxnDetails_ATMEJHISTVIEW(string EJTXNSEQNO)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT dbo.udf_GetEntityScript('TBL_NAME','RESERVE_8','F1','A','A') +'WHERE TXN_SEQUENCE_NUMBER BETWEEN " + EJTXNSEQNO + " -1 AND " + EJTXNSEQNO + " +1";
                Query = DAL.ReturnScalar(Query, CommandType.Text);

                Query = "SELECT DISTINCT TBL_NAME " + Query + "";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("Fetch Details1-Populate FetchDetails1:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public DataSet ShowDispStatusGrid(string SelectQuery, string txtFromdate, string txtToDate)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                //Query = SelectQuery + " AND CONVERT(DATE,DATE_OF_CLAIM,103)>=CONVERT(DATE,'" + txtFromDate.Text.Trim() + "',103) AND CONVERT(DATE,DATE_OF_CLAIM,103)<=CONVERT(DATE,'" + txtToDate.Text.Trim() + "',103)";
                Query = SelectQuery + " AND " + txtFromdate + " AND " + txtToDate + "";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                //Query = SelectQuery + " AND CONVERT(DATE,DATE_OF_CLAIM,103)>=CONVERT(DATE,'" + txtFromDate.Text.Trim() + "',103) AND CONVERT(DATE,DATE_OF_CLAIM,103)<=CONVERT(DATE,'" + txtToDate.Text.Trim() + "',103)";
                Query = SelectQuery + " AND " + txtFromdate + " AND " + txtToDate + "";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
        }
        public DataTable EmptyGridTxnDetailBind(string FinId)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                DataSet ds = new DataSet();
                DataTable dt = new DataTable();
                FinId = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Query1 = "SELECT dbo.Udf_GetTableQuery('NETWORK_NAME,PAN,TERMINAL_ID,TRACE_NO,TXN_DATE,AMOUNT_SOURCE,switch_RESPONSE_CODE,PROCESS_CODE,REFNUM,TXN_SEQ_NO,TXN_SETTLED_DATE,AC_NUM1,MTI','" + FinId + "','P','M')";
                Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

                Query = "SELECT '' as TXN,NETWORK_NAME,PAN,TERMINAL_ID,TRACE_NO,TXN_DATE,AMOUNT_SOURCE,switch_RESPONSE_CODE as RESPONSE_CODE ,PROCESS_CODE,REFNUM,TXN_SEQ_NO,TXN_SETTLED_DATE,AC_NUM1,MTI,'' as AMOUNT_SETTLEMENT " + Query1 + "  WHERE 1=2";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                return dt;
            }
            else
            {
                DataSet ds = new DataSet();
                DataTable dt = new DataTable();
                FinId = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string Query1 = "SELECT dbo.Udf_GetTableQuery('NETWORK_NAME,PAN,TERMINAL_ID,TRACE_NO,TXN_DATE,AMOUNT_SOURCE,switch_RESPONSE_CODE,PROCESS_CODE,REFNUM,TXN_SEQ_NO,TXN_SETTLED_DATE,AC_NUM1,MTI','" + FinId + "','P','M')";
                Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

                Query = "SELECT '' as TXN,NETWORK_NAME,PAN,TERMINAL_ID,TRACE_NO,TXN_DATE,AMOUNT_SOURCE,switch_RESPONSE_CODE as RESPONSE_CODE ,PROCESS_CODE,REFNUM,TXN_SEQ_NO,TXN_SETTLED_DATE,AC_NUM1,MTI,'' as AMOUNT_SETTLEMENT " + Query1 + "  WHERE 1=2";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                return dt;
            }
        }
        public void gridBind(string DISPUTE_TYPE, string DISPUTE_STATUS, string FROMDATE, string TODATE, string BANKNAME, string FINID, string CHN, string DisputeId, string Refno, string StartTxnDate, string EndTxndate, string TxnAmount, string TraceNo, string NetworkName, GridView gv)
        {
            string Query = string.Empty;
            DataSet ds = new DataSet();
            Query = "PROC_DISPUTE_STATUS";
            Write("PROCEDURE Called : PROC_DISPUTE_STATUS");          
            if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
            {
                Query = "PROC_DISPUTE_STATUS";
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                OracleParameter[] param = new OracleParameter[14];
                param[0] = new OracleParameter("P_FinId", FINID);
                param[1] = new OracleParameter("P_Pan", CHN);
                param[2] = new OracleParameter("P_RefNum", Refno);
                param[3] = new OracleParameter("P_TraceNo", TraceNo);
                param[4] = new OracleParameter("P_TxnAmount", TxnAmount);
                param[5] = new OracleParameter("P_NetworkName", NetworkName);
                param[6] = new OracleParameter("P_DisputeType", DISPUTE_TYPE);
                param[7] = new OracleParameter("P_DisputeStatus", DISPUTE_STATUS);
                param[8] = new OracleParameter("P_DisputeId", DisputeId);
                param[9] = new OracleParameter("P_TransactionFromDate", StartTxnDate);
                param[10] = new OracleParameter("p_transactiontodate", EndTxndate);
                param[11] = new OracleParameter("P_RegFromDate", FROMDATE);
                param[12] = new OracleParameter("P_RegToDate", TODATE);
                param[13] = new OracleParameter("GridOut", OracleType.Cursor, 7000);
                param[13].Direction = ParameterDirection.Output;
                DAL.ReturnDataSet(Query, CommandType.StoredProcedure, ds, param);
                gv.DataSource = ds;
                gv.DataBind();
            
            }
            else if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                SqlParameter[] param = new SqlParameter[14];
                param[0] = new SqlParameter("@DisputeType", DISPUTE_TYPE);
                param[1] = new SqlParameter("@DisputeStatus", DISPUTE_STATUS);
                param[2] = new SqlParameter("@DisputeId", DisputeId);
                param[3] = new SqlParameter("@BankName", BANKNAME);
                param[4] = new SqlParameter("@TransactionFromDate", TxnStartDate);
                param[5] = new SqlParameter("@TransactionToDate", TxnEndDate);
                param[6] = new SqlParameter("@RegFromDate", FROMDATE);
                param[7] = new SqlParameter("@RegToDate", TODATE);
                param[8] = new SqlParameter("@Pan", CHN);
                param[9] = new SqlParameter("@RefNum", Refno);
                param[10] = new SqlParameter("@TraceNo", TraceNo);
                param[11] = new SqlParameter("@TxnAmount", TxnAmount);
                param[12] = new SqlParameter("@NetworkName", NetworkName);
                param[13] = new SqlParameter("@FinId", FINID);
                DAL.ReturnDataSet(Query, CommandType.StoredProcedure, ds, param);
                gv.DataSource = ds;
                gv.DataBind();

            }
            Write("PROCEDURE Execution is completed : PROC_DISPUTE_STATUS");
        }
        public DataTable gridBindForExport(string DISPUTE_TYPE, string DISPUTE_STATUS, string FROMDATE, string TODATE, string BANKNAME, string FINID, string CHN, string DisputeId, string Refno, string StartTxnDate, string EndTxndate, string TxnAmount, string TraceNo, string NetworkName, GridView gv)
        {
            string Query = string.Empty;
            DataSet ds = new DataSet();
            Query = "PROC_DISPUTE_STATUS";
            Write("PROCEDURE Called : PROC_DISPUTE_STATUS");
            if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
            {
                Query = "PROC_DISPUTE_STATUS";
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                OracleParameter[] param = new OracleParameter[14];
                param[0] = new OracleParameter("P_FinId", FINID);
                param[1] = new OracleParameter("P_Pan", CHN);
                param[2] = new OracleParameter("P_RefNum", Refno);
                param[3] = new OracleParameter("P_TraceNo", TraceNo);
                param[4] = new OracleParameter("P_TxnAmount", TxnAmount);
                param[5] = new OracleParameter("P_NetworkName", NetworkName);
                param[6] = new OracleParameter("P_DisputeType", DISPUTE_TYPE);
                param[7] = new OracleParameter("P_DisputeStatus", DISPUTE_STATUS);
                param[8] = new OracleParameter("P_DisputeId", DisputeId);
                param[9] = new OracleParameter("P_TransactionFromDate", StartTxnDate);
                param[10] = new OracleParameter("p_transactiontodate", EndTxndate);
                param[11] = new OracleParameter("P_RegFromDate", FROMDATE);
                param[12] = new OracleParameter("P_RegToDate", TODATE);
                param[13] = new OracleParameter("GridOut", OracleType.Cursor, 7000);
                param[13].Direction = ParameterDirection.Output;
                DAL.ReturnDataSet(Query, CommandType.StoredProcedure, ds, param);
                return ds.Tables[0];

            }
            else if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                SqlParameter[] param = new SqlParameter[14];
                param[0] = new SqlParameter("@DisputeType", DISPUTE_TYPE);
                param[1] = new SqlParameter("@DisputeStatus", DISPUTE_STATUS);
                param[2] = new SqlParameter("@DisputeId", DisputeId);
                param[3] = new SqlParameter("@BankName", BANKNAME);
                param[4] = new SqlParameter("@TransactionFromDate", TxnStartDate);
                param[5] = new SqlParameter("@TransactionToDate", TxnEndDate);
                param[6] = new SqlParameter("@RegFromDate", FROMDATE);
                param[7] = new SqlParameter("@RegToDate", TODATE);
                param[8] = new SqlParameter("@Pan", CHN);
                param[9] = new SqlParameter("@RefNum", Refno);
                param[10] = new SqlParameter("@TraceNo", TraceNo);
                param[11] = new SqlParameter("@TxnAmount", TxnAmount);
                param[12] = new SqlParameter("@NetworkName", NetworkName);
                param[13] = new SqlParameter("@FinId", FINID);
                DAL.ReturnDataSet(Query, CommandType.StoredProcedure, ds, param);
                return ds.Tables[0];

            }
            Write("PROCEDURE Execution is completed : PROC_DISPUTE_STATUS");
            return ds.Tables[0];
        }

        //btnUpdateStatus_Click
        public string btnUpdateStatus(string FinId, string DisputeTable, string ddlUpdFund, string UserName, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET FUND_TRN_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund + "', FUND_TRN_USR = '" + UserName + "' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET FUND_TRN_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund + "', FUND_TRN_USR = '" + UserName + "' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public SqlDataReader btnUpdateStatus2(string Finid, string gvRowUp1, string txt_Date)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT COALESCE(SUM(OVERAGE),0) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND ATM_ID = '" + gvRowUp1 + "' AND LOAD_DATE IN (SELECT MIN(LOAD_DATE) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND LOAD_DATE >='" + txt_Date + "' AND ATM_ID = '" + gvRowUp1 + "')";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_btnUpdateStatus2(string Finid, string gvRowUp1, string txt_Date)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT COALESCE(SUM(OVERAGE),0) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND ATM_ID = '" + gvRowUp1 + "' AND LOAD_DATE IN (SELECT MIN(LOAD_DATE) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND LOAD_DATE >='" + txt_Date + "' AND ATM_ID = '" + gvRowUp1 + "')";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public string btnUpdateStatus3(string FinId, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus4(string FinId, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus5(string FinId, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'C' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'C' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus6(string FinId, string Tbl_Name, string SwSeqNo)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + Tbl_Name + " SET DISPUTE_FLAG = NULL WHERE FIN_ID='" + FinId + "' AND SEQNO='" + SwSeqNo + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + Tbl_Name + " SET DISPUTE_FLAG = NULL WHERE FIN_ID='" + FinId + "' AND SEQNO='" + SwSeqNo + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public SqlDataReader btnUpdateStatus7(string Finid, string SwSeqNo)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT TBL_NAME FROM ATM_HIST_VIEW WHERE FIN_ID='" + Finid + "'  AND SEQNO='" + SwSeqNo + "' ";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_btnUpdateStatus7(string Finid, string SwSeqNo)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT TBL_NAME FROM ATM_HIST_VIEW WHERE FIN_ID='" + Finid + "'  AND SEQNO='" + SwSeqNo + "' ";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public string btnUpdateStatus8(string FinId, string Tbl_Name, string SwSeqNo)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + Tbl_Name + " SET DISPUTE_FLAG = NULL WHERE FIN_ID='" + FinId + "' AND SEQNO='" + SwSeqNo + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + Tbl_Name + " SET DISPUTE_FLAG = NULL WHERE FIN_ID='" + FinId + "' AND SEQNO='" + SwSeqNo + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus9(string FinId, string DisputeTable, string ddlUpdFund, string UserName, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET FUND_TRN_FLAG = '" + ddlUpdFund + "',FUND_TRN_USR='" + UserName + "' ,FUND_TRN_DATE=CONVERT(DATE,GETDATE(),103) WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET FUND_TRN_FLAG = '" + ddlUpdFund + "',FUND_TRN_USR='" + UserName + "' ,FUND_TRN_DATE=CONVERT(DATE,GETDATE(),103) WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus10(string FinId, string DisputeTable, string ddlUpdFund, string ddlUpdate, string UserName, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET AUTH_USR_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund + "', AUTH_USR_STATUS = '" + ddlUpdate + "', DISPUTE_STATUS='" + ddlUpdate + "',AUTHORIZE_USER='" + UserName + "' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET AUTH_USR_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund + "', AUTH_USR_STATUS = '" + ddlUpdate + "', DISPUTE_STATUS='" + ddlUpdate + "',AUTHORIZE_USER='" + UserName + "' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + FinId + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus11(string Finid, string DisputeTbl, string UserName, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTbl + " SET AUTHORIZE_USER='" + UserName + "' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTbl + " SET AUTHORIZE_USER='" + UserName + "' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }

        public string btnUpdateStatus12(string Finid, string DisputeTable, string ddlUpdFund, string UserName, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET FUND_TRN_FLAG = '" + ddlUpdFund + "',FUND_TRN_USR='" + UserName + "' ,FUND_TRN_DATE=CONVERT(DATE,GETDATE(),103) WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET FUND_TRN_FLAG = '" + ddlUpdFund + "',FUND_TRN_USR='" + UserName + "' ,FUND_TRN_DATE=CONVERT(DATE,GETDATE(),103) WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus13(string Finid, string DisputeTable, string ddlUpdFund, string ddlUpdate, string UserName, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET AUTH_USR_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund + "', AUTH_USR_STATUS = '" + ddlUpdate + "', COMPLAINT_STATUS='" + ddlUpdate + "',AUTHORIZE_USER='" + UserName + "' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET AUTH_USR_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund + "', AUTH_USR_STATUS = '" + ddlUpdate + "', COMPLAINT_STATUS='" + ddlUpdate + "',AUTHORIZE_USER='" + UserName + "' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus14(string Finid, string DisputeTable, string ddlUpdFund, string UserName, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET  FUND_TRN_FLAG = '" + ddlUpdFund + "',FUND_TRN_USR='" + UserName + "' ,FUND_TRN_DATE=CONVERT(DATE,GETDATE(),103) WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET  FUND_TRN_FLAG = '" + ddlUpdFund + "',FUND_TRN_USR='" + UserName + "' ,FUND_TRN_DATE=CONVERT(DATE,GETDATE(),103) WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus15(string Finid, string DisputeTable, string ddlUpdFund, string ddlUpdate, string UserName, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET AUTH_USR_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund + "', AUTH_USR_STATUS = '" + ddlUpdate + "', COMPLAINT_STATUS='" + ddlUpdate + "',AUTHORIZE_USER='" + UserName + "' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET AUTH_USR_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund + "', AUTH_USR_STATUS = '" + ddlUpdate + "', COMPLAINT_STATUS='" + ddlUpdate + "',AUTHORIZE_USER='" + UserName + "' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus16(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'R' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'R' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus17(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'R' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'R' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus18(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'R' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'R' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus19(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'R' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'R' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public SqlDataReader btnUpdateStatus20(string Finid, string gvRowUp11, string txt_Date)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT COALESCE(SUM(OVERAGE),0) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND ATM_ID = '" + gvRowUp11 + "' AND LOAD_DATE IN (SELECT MIN(LOAD_DATE) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND LOAD_DATE >='" + txt_Date + "' AND ATM_ID = '" + gvRowUp11 + "') ";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_btnUpdateStatus20(string Finid, string gvRowUp11, string txt_Date)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT COALESCE(SUM(OVERAGE),0) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND ATM_ID = '" + gvRowUp11 + "' AND LOAD_DATE IN (SELECT MIN(LOAD_DATE) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND LOAD_DATE >='" + txt_Date + "' AND ATM_ID = '" + gvRowUp11 + "') ";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public string btnUpdateStatus21(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus22(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public SqlDataReader btnUpdateStatus23(string Finid, string gvRowUp11, string txt_Date)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT COALESCE(SUM(OVERAGE),0) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND ATM_ID = '" + gvRowUp11 + "' AND LOAD_DATE IN (SELECT MIN(LOAD_DATE) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND LOAD_DATE >='" + txt_Date + "' AND ATM_ID = '" + gvRowUp11 + "') ";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_btnUpdateStatus23(string Finid, string gvRowUp11, string txt_Date)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT COALESCE(SUM(OVERAGE),0) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND ATM_ID = '" + gvRowUp11 + "' AND LOAD_DATE IN (SELECT MIN(LOAD_DATE) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND LOAD_DATE >='" + txt_Date + "' AND ATM_ID = '" + gvRowUp11 + "') ";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public string btnUpdateStatus24(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus25(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus26(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus27(string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DISPUTE_SEQNO = 0,DC_NO = 'A'  WHERE DISPUTE_ID = '" + DispId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DISPUTE_SEQNO = 0,DC_NO = 'A'  WHERE DISPUTE_ID = '" + DispId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus28(string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'C'  WHERE DISPUTE_ID = '" + DispId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'C'  WHERE DISPUTE_ID = '" + DispId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus29(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus30(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus31(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus32(string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DISPUTE_SEQNO = 0  WHERE DISPUTE_ID = '" + DispId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DISPUTE_SEQNO = 0  WHERE DISPUTE_ID = '" + DispId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public SqlDataReader btnUpdateStatus33(string Finid, string gvRowUp11, string txt_Date)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT COALESCE(SUM(OVERAGE),0) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND ATM_ID = '" + gvRowUp11 + "' AND LOAD_DATE IN (SELECT MIN(LOAD_DATE) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND LOAD_DATE >='" + txt_Date + "' AND ATM_ID = '" + gvRowUp11 + "') ";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_btnUpdateStatus33(string Finid, string gvRowUp11, string txt_Date)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT COALESCE(SUM(OVERAGE),0) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND ATM_ID = '" + gvRowUp11 + "' AND LOAD_DATE IN (SELECT MIN(LOAD_DATE) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND LOAD_DATE >='" + txt_Date + "' AND ATM_ID = '" + gvRowUp11 + "') ";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public string btnUpdateStatus34(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus35(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus36(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'C' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'C' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus37(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'A' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus38(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'C' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'C' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus39(string Finid, string DisputeTable, string DispId, string ddlUpdFund, string UserName)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET FUND_TRN_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund + "', FUND_TRN_USR = '" + UserName + "' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET FUND_TRN_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund + "', FUND_TRN_USR = '" + UserName + "' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus40(string Finid, string DisputeTable, string DispId, string ddlUpdFund, string UserName)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET FUND_TRN_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund + "', FUND_TRN_USR = '" + UserName + "' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET FUND_TRN_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund + "', FUND_TRN_USR = '" + UserName + "' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus41(string Finid, string DisputeTable, string DispId, string ddlUpdFund, string UserName)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET FUND_TRN_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund + "', FUND_TRN_USR = '" + UserName + "' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET FUND_TRN_DATE = CONVERT(DATE,GETDATE(),103), FUND_TRN_FLAG = '" + ddlUpdFund + "', FUND_TRN_USR = '" + UserName + "' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public SqlDataReader btnUpdateStatus42(string Finid, string gvRowUp11, string txt_Date)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT COALESCE(SUM(OVERAGE),0) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND ATM_ID = '" + gvRowUp11 + "' AND LOAD_DATE IN (SELECT MIN(LOAD_DATE) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND LOAD_DATE >='" + txt_Date + "' AND ATM_ID = '" + gvRowUp11 + "') ";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_btnUpdateStatus42(string Finid, string gvRowUp11, string txt_Date)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT COALESCE(SUM(OVERAGE),0) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND ATM_ID = '" + gvRowUp11 + "' AND LOAD_DATE IN (SELECT MIN(LOAD_DATE) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND LOAD_DATE >='" + txt_Date + "' AND ATM_ID = '" + gvRowUp11 + "') ";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public string btnUpdateStatus43(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE TRANSACTION_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public SqlDataReader btnUpdateStatus44(string Finid, string gvRowUp11, string txt_Date)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT COALESCE(SUM(OVERAGE),0) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND ATM_ID = '" + gvRowUp11 + "' AND LOAD_DATE IN (SELECT MIN(LOAD_DATE) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND LOAD_DATE >='" + txt_Date + "' AND ATM_ID = '" + gvRowUp11 + "') ";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_btnUpdateStatus44(string Finid, string gvRowUp11, string txt_Date)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT COALESCE(SUM(OVERAGE),0) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND ATM_ID = '" + gvRowUp11 + "' AND LOAD_DATE IN (SELECT MIN(LOAD_DATE) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND LOAD_DATE >='" + txt_Date + "' AND ATM_ID = '" + gvRowUp11 + "') ";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public string btnUpdateStatus45(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE COMPLAINT_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public SqlDataReader btnUpdateStatus46(string Finid, string gvRowUp11, string txt_Date)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT COALESCE(SUM(OVERAGE),0) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND ATM_ID = '" + gvRowUp11 + "' AND LOAD_DATE IN (SELECT MIN(LOAD_DATE) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND LOAD_DATE >='" + txt_Date + "' AND ATM_ID = '" + gvRowUp11 + "') ";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public OracleDataReader Oracle_btnUpdateStatus46(string Finid, string gvRowUp11, string txt_Date)
        {
            Finid = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            try
            {
                Query = "SELECT COALESCE(SUM(OVERAGE),0) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND ATM_ID = '" + gvRowUp11 + "' AND LOAD_DATE IN (SELECT MIN(LOAD_DATE) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Finid + "' AND LOAD_DATE >='" + txt_Date + "' AND ATM_ID = '" + gvRowUp11 + "') ";
                return DAL.ReturnReader(Query, CommandType.Text);
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public string btnUpdateStatus47(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus48(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus49(string Finid, string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    Finid = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DC_NO = 'F' WHERE DISPUTE_ID='" + DispId + "' AND FIN_ID='" + Finid + "' ";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public string btnUpdateStatus50(string DisputeTable, string DispId)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DISPUTE_SEQNO = 0  WHERE DISPUTE_ID = '" + DispId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + DisputeTable + " SET DISPUTE_SEQNO = 0  WHERE DISPUTE_ID = '" + DispId + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public SqlDataReader btnUpdateStatus51(string FinId, string SwSeqNo)
        {
            //db.SqlCmd.CommandText = "SELECT SAF_INDICATOR  FROM ATMEJ_HIST_VIEW WHERE SEQNO='" + SwSeqNo + "'";
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('SAF_INDICATOR,SEQNO','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT SAF_INDICATOR " + Query1 + " WHERE SEQNO='" + SwSeqNo + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_btnUpdateStatus51(string FinId, string SwSeqNo)
        {
            //db.SqlCmd.CommandText = "SELECT SAF_INDICATOR  FROM ATMEJ_HIST_VIEW WHERE SEQNO='" + SwSeqNo + "'";
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('SAF_INDICATOR,TXN_SEQ_NO','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT SAF_INDICATOR " + Query1 + " WHERE TXN_SEQ_NO='" + SwSeqNo + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader btnUpdateStatus52(string FinId, string SwSeqNo)
        {
            //db.SqlCmd.CommandText = "SELECT TBL_NAME FROM MEMBER_HIST_VIEW WHERE FIN_ID='" + Session["FinID"].ToString() + "'  AND SEQNO='" + SwSeqNo + "' ";
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('TBL_NAME,TXN_SEQ_NO','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT TBL_NAME " + Query1 + " WHERE TXN_SEQ_NO='" + SwSeqNo + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_btnUpdateStatus52(string FinId, string SwSeqNo)
        {
            //db.SqlCmd.CommandText = "SELECT TBL_NAME FROM MEMBER_HIST_VIEW WHERE FIN_ID='" + Session["FinID"].ToString() + "'  AND SEQNO='" + SwSeqNo + "' ";
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('TBL_NAME,TXN_SEQ_NO','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT TBL_NAME " + Query1 + " WHERE TXN_SEQ_NO='" + SwSeqNo + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader btnUpdateStatus53(string FinId, string SwSeqNo)
        {
            //db.SqlCmd.CommandText = "SELECT SEQNO FROM HOST_HIST_VIEW WHERE FIN_ID='" + Session["FinID"].ToString() + "' AND SEQNO='" + SwSeqNo + "'";
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('TXN_SEQ_NO','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT TXN_SEQ_NO " + Query1 + " WHERE TXN_SEQ_NO='" + SwSeqNo + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_btnUpdateStatus53(string FinId, string SwSeqNo)
        {
            //db.SqlCmd.CommandText = "SELECT SEQNO FROM HOST_HIST_VIEW WHERE FIN_ID='" + Session["FinID"].ToString() + "' AND SEQNO='" + SwSeqNo + "'";
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('TXN_SEQ_NO','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT TXN_SEQ_NO " + Query1 + " WHERE TXN_SEQ_NO='" + SwSeqNo + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader btnUpdateStatus54(string FinId, string SwSeqNo)
        {
            //db.SqlCmd.CommandText = "SELECT SEQNO FROM HOST_HIST_VIEW WHERE FIN_ID='" + Session["FinID"].ToString() + "' AND SEQNO='" + SwSeqNo + "'";
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('TXN_SEQ_NO','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT TXN_SEQ_NO " + Query1 + " WHERE TXN_SEQ_NO='" + SwSeqNo + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_btnUpdateStatus54(string FinId, string SwSeqNo)
        {
            //db.SqlCmd.CommandText = "SELECT SEQNO FROM HOST_HIST_VIEW WHERE FIN_ID='" + Session["FinID"].ToString() + "' AND SEQNO='" + SwSeqNo + "'";
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('TXN_SEQ_NO','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT TXN_SEQ_NO " + Query1 + " WHERE TXN_SEQ_NO='" + SwSeqNo + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public string ShowDispStatusGrid56(string FinId, string Tbl_Name, string SwSeqNo)
        {
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + Tbl_Name + " SET DISPUTE_FLAG = NULL WHERE FIN_ID='" + FinId + "' AND SEQNO='" + SwSeqNo + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Msg = string.Empty;
                    Query = "UPDATE " + Tbl_Name + " SET DISPUTE_FLAG = NULL WHERE FIN_ID='" + FinId + "' AND SEQNO='" + SwSeqNo + "'";
                    Msg = "Update Status Update for StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
            }
            catch (Exception Ex)
            {
                Write("BL_Cinfig_DisputeStatusManagement_StatusUpdate_PROCRC_PRODRC_OVGFND_C3R_CHK_FT_DC_NO_F:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return Ex.Message;
            }
        }
        public DataSet btnRemarks_Click(string SelectQuery)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = SelectQuery;
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = SelectQuery;
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
        }

        //btnTxnDetails_Click
        public DataSet btnTxnDetails_Click(string SeqNo, string Pan, string TxnDate, string RefNum)
        {
            DataSet ds = new DataSet();
            string Query = "Proc_ManualRecon_FilterBySeq";
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataSet(Query, CommandType.Text, ds);
                }
                else if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    SqlParameter[] param = new SqlParameter[5];
                    param[0] = new SqlParameter("@FinId", HttpContext.Current.Session["FinId"].ToString());
                    param[1] = new SqlParameter("@SeqNo", SeqNo);
                    param[2] = new SqlParameter("@Pan", Pan);
                    param[3] = new SqlParameter("@TxnDate", TxnDate);
                    param[4] = new SqlParameter("@RefNum", RefNum);
                    DAL.ReturnDataSet(Query, CommandType.StoredProcedure, ds, param);
                }
                return ds;
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
                return null;
            }

        }

        private void ShowMsg(string Msg)
        {
            //ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        public SqlDataReader btnTxnDetails_Click1(string FinId, string EJTXNSEQNO)
        {
            //db.SqlCmd.CommandText = "SELECT SAF_INDICATOR  FROM ATMEJ_HIST_VIEW WHERE SEQNO='" + SwSeqNo + "'";
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('RESERVE_8,TXN_SEQUENCE_NUMBER','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT RESERVE_8 " + Query1 + " WHERE TXN_SEQUENCE_NUMBER BETWEEN " + EJTXNSEQNO + " -1 AND " + EJTXNSEQNO + " +1";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_btnTxnDetails_Click1(string FinId, string EJTXNSEQNO)
        {
            //db.SqlCmd.CommandText = "SELECT SAF_INDICATOR  FROM ATMEJ_HIST_VIEW WHERE SEQNO='" + SwSeqNo + "'";
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('RESERVE_8,TXN_SEQUENCE_NUMBER','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT RESERVE_8 " + Query1 + " WHERE TXN_SEQUENCE_NUMBER BETWEEN " + EJTXNSEQNO + " -1 AND " + EJTXNSEQNO + " +1";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader GetOurBin(string FinID)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            FinID = HttpContext.Current.Session["FinID"].ToString();
            string QUERY = string.Empty;
            QUERY = "SELECT DISTINCT(FINTYPE_ID) FROM RECON_FINANCIALTYPE WHERE FIN_ID='" + FinID + "' AND ENTITY_ID IN (SELECT ENTITY_ID FROM RECON_ENTITY WHERE FIN_ID = '" + FinID + "' AND ENTITY_NAME LIKE 'SWITCH')";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }
        public OracleDataReader Oracle_GetOurBin(string FinID)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            FinID = HttpContext.Current.Session["FinID"].ToString();
            string QUERY = string.Empty;
            QUERY = "SELECT DISTINCT(FINTYPE_ID) FROM RECON_FINANCIALTYPE WHERE FIN_ID='" + FinID + "' AND ENTITY_ID IN (SELECT ENTITY_ID FROM RECON_ENTITY WHERE FIN_ID = '" + FinID + "' AND ENTITY_NAME LIKE 'SWITCH')";
            return DAL.ReturnReader(QUERY, CommandType.Text);
        }



    }

    //MAKER CHECKER BY BALA DATED:21-11-2014
    public class BL_OutfileGeneration : ActivityLog
    {
        string Query;
        DataSet ds = new DataSet();
        public BL_OutfileGeneration()
        {
            Query = string.Empty;
        }
        public DataSet BindFileType(string FinId)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "Select FILEGEN_ID,FILEGEN_NAME From RECON_FILEGEN_MASTER WHERE FIN_ID='" + FinId + "'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
            else
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "Select FILEGEN_ID,FILEGEN_NAME From RECON_FILEGEN_MASTER(NOLOCK) WHERE FIN_ID='" + FinId + "'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
        }

        public DataTable BindFileTypeFILE_NAME(string FinId, string FILEGEN_NAME)
        {
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {

                FinId = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "Select FILEGEN_ID,FILEGEN_NAME,FILEGEN_FORMAT,FILEGEN_EXT,FILEGEN_START From RECON_FILEGEN_MASTER WHERE FIN_ID='" + FinId + "' and FILEGEN_NAME='" + FILEGEN_NAME + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                return dt;
            }
            else
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "Select FILEGEN_ID,FILEGEN_NAME From RECON_FILEGEN_MASTER(NOLOCK) WHERE FIN_ID='" + FinId + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                return dt;
            }
        }
        public DataSet GridBind(string FinId)
        {
            DataSet ds = new DataSet();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {

                if (HttpContext.Current.Session["MODE"].ToString() == "D")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    Query = "SELECT FIN_ID,FILE_TYPE,FILE_NAME,to_char(FILE_SETTLE_DATE) AS FROM_DATE,to_char(TO_DATE1) AS TO_DATE ,to_char(FILE_GENERATE_DATE) AS FILE_GENERATE_DATE FROM RECON_OUTFILE_GENINFO WHERE TO_CHAR(TO_DATE(FILE_GENERATE_DATE,'dd-MON-YY'))=TO_CHAR(TO_DATE(sysdate,'dd-MON-YY'))";
                    DAL.ReturnDataSet(Query, CommandType.Text, ds);
                }
            }
            else
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT FILE_NAME [File Name],CONVERT(VARCHAR,FILE_SETTLE_DATE,103)[File Settle Date],CONVERT(VARCHAR,FILE_GENERATE_DATE,103)[Generated On],TOTAL_COUNT[Record Count],STATUS[Status],'' [View] FROM RECON_OUTFILE_GENINFO WHERE FIN_ID='" + FinId + "'";
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
            }
            return ds;
        }
        public DataSet FooterGeneration(string FinId, string FileType)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = Query + "SELECT FLD_TYPE,FLD_LEN,FLD_ALLOWED_LEN,DEFAULT_VALUES,TBL_FLD_MAP,FLD_POSITION,FILE_FLD_MAP,FLD_FORMAT,FLD_NULL,FLD_NEEDED,FLD_EXTRACT_FORMAT,FLD_DECIMAL,SPACEPAD,FLD_MANIP FROM RECON_OP_FILE_FIELD_CONFIG WHERE FIN_ID='" + FinId + "' AND OUTFILETYPE_ID=" + FileType + " AND RECORD_TYPE='F' AND  DEVICE_TYPE='ATM' ORDER BY FLD_PLACE";
                Query = Query + " SELECT RECORD_LEN_TYPE,RECORD_SEPCHAR_EXTRACT,RECORD_LEN,TBL_MAP,FIELD_SEPCHAR_EXTRACT,FILENAME_START,FILENAME_DATE,FILENAME_EXT FROM  RECON_OP_FILE_STRUCT_CONFIG WHERE FIN_ID='" + FinId + "' AND OUTFILETYPE_ID=" + FileType + " AND  RECORD_TYPE='F' AND  DEVICE_TYPE='ATM'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
            else
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = Query + "SELECT FLD_TYPE,FLD_LEN,FLD_ALLOWED_LEN,DEFAULT_VALUES,TBL_FLD_MAP,FLD_POSITION,FILE_FLD_MAP,FLD_FORMAT,FLD_NULL,FLD_NEEDED,FLD_EXTRACT_FORMAT,FLD_DECIMAL,SPACEPAD,FLD_MANIP FROM RECON_OP_FILE_FIELD_CONFIG WHERE FIN_ID='" + FinId + "' AND OUTFILETYPE_ID=" + FileType + " AND RECORD_TYPE='F' AND  DEVICE_TYPE='ATM' ORDER BY FLD_PLACE";
                Query = Query + " SELECT RECORD_LEN_TYPE,RECORD_SEPCHAR_EXTRACT,RECORD_LEN,TBL_MAP,FIELD_SEPCHAR_EXTRACT,FILENAME_START,FILENAME_DATE,FILENAME_EXT FROM  RECON_OP_FILE_STRUCT_CONFIG WHERE FIN_ID='" + FinId + "' AND OUTFILETYPE_ID=" + FileType + " AND  RECORD_TYPE='F' AND  DEVICE_TYPE='ATM'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
        }
        public DataTable FooterGenerate(string Fields, string TableName, string WhereCond)
        {
            DataTable dt = new DataTable();
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT " + Fields + " FROM " + TableName + "  " + WhereCond;
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT " + Fields + " FROM " + TableName + "  " + WhereCond;
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            return dt;
        }
        public DataSet FileGeneration(string FinId, string FILEGEN_ID)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                DataSet ds = new DataSet();
                DataTable dt = new DataTable();
                DataTable dt1 = new DataTable();
                DataTable dt2 = new DataTable();
                string Qry = string.Empty;
                string QUERY = string.Empty;
                FinId = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                //Query = "SELECT FLD_TYPE,FLD_LEN,FLD_NAME,TBL_FLD_MAP,FLD_POSITION,FILE_FLD_MAP,FLD_FORMAT,FLD_EXTRACT_FORMAT,SPACEPAD,FLD_MANIP FROM RECON_CONFIG_OUTFILE_FIELD WHERE FIN_ID='" + FinId + "' AND FILEGEN_ID='" + FILEGEN_ID + "' AND RECORD_TYPE='D'ORDER BY FLD_PLACE";
                //Qry = "SELECT RECORD_LEN_TYPE,RECORD_LEN,TBL_MAP,FIELD_SEPCHAR_EXTRACT FROM  RECON_CONFIG_OUTFILE_STRUCT WHERE FIN_ID='" + FinId + "' AND FILEGEN_ID='" + FILEGEN_ID + "' AND  RECORD_DESC like 'D%'";
                //QUERY = "SELECT FILEGEN_START,FILEGEN_EXT FROM RECON_FILEGEN_MASTER  WHERE FILEGEN_ID='" + FILEGEN_ID + "'";
                Query = "SELECT FLD_TYPE,FLD_LEN,FLD_NAME,TBL_FLD_MAP,FLD_POSITION,FILE_FLD_MAP,FLD_FORMAT,FLD_EXTRACT_FORMAT,SPACEPAD,FLD_MANIP FROM RECON_CONFIG_OP_FIELD WHERE FIN_ID='" + FinId + "' AND FILEGEN_ID='" + FILEGEN_ID + "' AND RECORD_TYPE='D'ORDER BY FLD_PLACE";
                Qry = "SELECT RECORD_LEN_TYPE,RECORD_LEN,TBL_MAP,FIELD_SEPCHAR_EXTRACT FROM  RECON_CONFIG_OF_STRUCT WHERE FIN_ID='" + FinId + "' AND FILEGEN_ID='" + FILEGEN_ID + "' AND  RECORD_DESC like 'D%'";
                QUERY = "SELECT FILEGEN_START,FILEGEN_EXT FROM RECON_FILEGEN_MASTER  WHERE FILEGEN_ID='" + FILEGEN_ID + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt1);
                DAL.ReturnDataTable(QUERY, CommandType.Text, dt2);
                ds.Tables.Add(dt);
                ds.Tables.Add(dt1);
                ds.Tables.Add(dt2);
                return ds;
            }
            else
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                //Query = "SELECT FLD_TYPE,FLD_LEN,FLD_NAME,DEFAULT_VALUES,TBL_FLD_MAP,FLD_POSITION,FILE_FLD_MAP,FLD_FORMAT,FLD_EXTRACT_FORMAT,FLD_DECIMAL,SPACEPAD,FLD_MANIP FROM RECON_CONFIG_OUTFILE_FIELD WHERE FIN_ID='" + FinId + "' AND FILEGEN_ID='" + FILEGEN_ID + "' AND RECORD_TYPE='D'ORDER BY FLD_PLACE SELECT RECORD_LEN_TYPE,RECORD_LEN,TBL_MAP,FIELD_SEPCHAR_EXTRACT FROM  RECON_CONFIG_OUTFILE_STRUCT WHERE FIN_ID='" + FinId + "' AND FILEGEN_ID='" + FILEGEN_ID + "' AND  RECORD_DESC like 'D%' SELECT FILEGEN_START,FILEGEN_EXT FROM RECON_FILEGEN_MASTER  WHERE FILEGEN_ID='" + FILEGEN_ID + "'";
                Query = "SELECT FLD_TYPE,FLD_LEN,FLD_NAME,DEFAULT_VALUES,TBL_FLD_MAP,FLD_POSITION,FILE_FLD_MAP,FLD_FORMAT,FLD_EXTRACT_FORMAT,FLD_DECIMAL,SPACEPAD,FLD_MANIP FROM RECON_CONFIG_OP_FIELD WHERE FIN_ID='" + FinId + "' AND FILEGEN_ID='" + FILEGEN_ID + "' AND RECORD_TYPE='D'ORDER BY FLD_PLACE SELECT RECORD_LEN_TYPE,RECORD_LEN,TBL_MAP,FIELD_SEPCHAR_EXTRACT FROM  RECON_CONFIG_OUTFILE_STRUCT WHERE FIN_ID='" + FinId + "' AND FILEGEN_ID='" + FILEGEN_ID + "' AND  RECORD_DESC like 'D%' SELECT FILEGEN_START,FILEGEN_EXT FROM RECON_FILEGEN_MASTER  WHERE FILEGEN_ID='" + FILEGEN_ID + "'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
        }
        public DataTable FileGenerate(string Fields, string TableName, string WhereCond)
        {
            DataTable dt = new DataTable();
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                OracleParameter[] param = new OracleParameter[22];
                param[0] = new OracleParameter("P_FINID", "F2");
                Write("P_FINID : " + "F2");
                param[1] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 5000);
                param[1].Direction = ParameterDirection.Output;

                DAL.ReturnDataTable("PROC_DEBIT_ADJUSTMENT", CommandType.StoredProcedure, dt, param);
            }
            else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT " + Fields + " FROM " + TableName + "  " + WhereCond;
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            return dt;
        }
        public DataTable FileGeneratetext(string Fromdate,string todate,string Devicetype,string Txntype,string Networkname ,string Filetype,string Branchid)
        {
            DataTable dt = new DataTable();
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                OracleParameter[] param = new OracleParameter[9];
                param[0] = new OracleParameter("P_FINID", "F2");
                param[1] = new OracleParameter("P_TransactionFromDate", Fromdate);
                param[2] = new OracleParameter("P_TransactionToDate", todate);
                param[3] = new OracleParameter("p_transactiontype", Txntype);
                param[4] = new OracleParameter("p_devicetype", Devicetype);
                param[5] = new OracleParameter("p_networkname", Networkname);
                param[6] = new OracleParameter("p_filetype", Filetype);
                param[7] = new OracleParameter("p_branch", Branchid);
                param[8] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 5000);
                param[8].Direction = ParameterDirection.Output;

                DAL.ReturnDataTable("PROC_DEBIT_ADJUSTMENT", CommandType.StoredProcedure, dt, param);
            }
            else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
            {

            }
            return dt;
        }

        public DataTable CREDITADJ(string Fromdate, string todate, string Devicetype, string Txntype, string Networkname, string Filetype, string Branchid)
        {
            DataTable dt = new DataTable();
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                OracleParameter[] param = new OracleParameter[9];
                param[0] = new OracleParameter("P_FINID", "F2");
                param[1] = new OracleParameter("P_TransactionFromDate", Fromdate);
                param[2] = new OracleParameter("P_TransactionToDate", todate);
                param[3] = new OracleParameter("p_transactiontype", Txntype);
                param[4] = new OracleParameter("p_devicetype", Devicetype);
                param[5] = new OracleParameter("p_networkname", Networkname);
                param[6] = new OracleParameter("p_filetype", Filetype);
                param[7] = new OracleParameter("p_branch", Branchid);
                param[8] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 5000);
                param[8].Direction = ParameterDirection.Output;
                DAL.ReturnDataTable("PROC_CREDIT_ADJUSTMENT", CommandType.StoredProcedure, dt, param);
            }
            else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
            {

            }
            return dt;
        }
        public DataTable FileGenerateCBEBIRR(string FINID, string fromdate, string todate)
        {
            DataTable dt = new DataTable();
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                OracleParameter[] param = new OracleParameter[4];
                param[0] = new OracleParameter("P_FINID", FINID);
                param[1] = new OracleParameter("P_TransactionFromDate", fromdate);
                param[2] = new OracleParameter("P_TransactionToDate", todate);
                param[3] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 5000);
                param[3].Direction = ParameterDirection.Output;
                DAL.ReturnDataTable("PROC_CBEBIRR_ADJUSTMENT", CommandType.StoredProcedure, dt, param);
            }
            return dt;
        }
        public DataTable Header()
        {
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                string Query = "SELECT RPAD('HEAD'||to_char(sysdate,'YYYY-MM-DD')||to_char(sysdate,'HH24:MI:SS'),901,' ') from dual";
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            return dt;
        }
        public DataTable ACCNO(string PAN,string Networkname,string ACQISSFLAG,string Devicetype,string Txntype,string filetype)
        {
            DataTable dt = new DataTable();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                if (Devicetype == "POS" && filetype == "2" && ACQISSFLAG=="A")
                {
                    string Query1 = "select GL_CODE from RECON_GL_MASTER WHERE GL_DESC='" + ACQISSFLAG + "' AND NETWORK_NAME='" + Networkname + "' AND BIN IS NULL";
                    DAL.ReturnDataTable(Query1, CommandType.Text, dt);
                }
                if (Devicetype == "POS" && filetype == "3" && ACQISSFLAG == "A")
                {
                    string Query1 = "select GL_CODE from RECON_GL_MASTER WHERE GL_DESC='" + ACQISSFLAG + "' AND NETWORK_NAME='" + Networkname + "' AND BIN IS NULL";
                    DAL.ReturnDataTable(Query1, CommandType.Text, dt);
                }
                else if (Devicetype == "ATM")
                {
                    string Query = "select GL_CODE from RECON_GL_MASTER WHERE BIN='" + PAN + "'";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    if (dt.Rows.Count > 0)
                    {

                    }
                    else
                    {
                        if (Devicetype == "ATM")
                        {
                            string Query1 = "select GL_CODE from RECON_GL_MASTER WHERE GL_DESC='" + ACQISSFLAG + "' AND NETWORK_NAME='" + Networkname + "' AND BIN IS NULL";
                            DAL.ReturnDataTable(Query1, CommandType.Text, dt);
                        }
                        if (Devicetype == "POS")
                        {
                            string Query1 = "select GL_CODE from RECON_GL_MASTER WHERE GL_DESC='" + ACQISSFLAG + "' AND NETWORK_NAME='" + Networkname + "' AND BIN IS NULL";
                            DAL.ReturnDataTable(Query1, CommandType.Text, dt);
                        }

                    }
                }
                else
                {
                    if (Devicetype == "POS" && Txntype == "10")
                    {
                        string Query1 = "select GL_CODE from RECON_GL_MASTER WHERE GL_DESC='" + ACQISSFLAG + "' AND NETWORK_NAME='" + Networkname + "' AND BIN='10'";
                        DAL.ReturnDataTable(Query1, CommandType.Text, dt);
                    }
                    else if (Devicetype == "POS" && Txntype != "10")
                    {
                        string Query1 = "select GL_CODE from RECON_GL_MASTER WHERE GL_DESC='" + ACQISSFLAG + "' AND NETWORK_NAME='" + Networkname + "' AND BIN IS NULL";
                        DAL.ReturnDataTable(Query1, CommandType.Text, dt);
                    }
                }
            }
            return dt;
        }
        public DataTable CBEEBIRRFILE()
        {
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                string Query = "SELECT 'Transaction Receipt No' AS Feild1,'Action' AS Feild2,'Remark' AS Feild3, to_char(sysdate,'YYYYMMDD')||to_char(sysdate,'HHMISS') AS FILE_DATE from dual";
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            return dt;
        }
        public DataTable Footer()
        {
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                string Query = "SELECT 'TRAI     00000000000000000     00000000000000000' AS Footer from dual";
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            return dt;
        }
        public string GenerateFile(string FinId, string FromDate, string Todate, string OutFileName, string ApproveReject, string Reason, string remarks, string filetype,string Devicetype,string txntype,string Networkname,string ACQ_ISS)
        {
            string Msg = string.Empty;
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    if (HttpContext.Current.Session["MODE"].ToString() == "D")
                    {
                        DAL.BeginTransaction();
                        //Query = "INSERT INTO RECON_OUTFILE_GENINFO(FILE_ID,FIN_ID,FILE_SETTLE_DATE,FILE_GENERATE_DATE,FILE_NAME,TOTAL_COUNT,STATUS) SELECT NVL(MAX(FILE_ID),0)+1,'" + FinId + "','" + FromDate + "',SYSDATE,'" + OutFileName + "'," + Cnt + ",'SUCCESS'" + " FROM RECON_OUTFILE_GENINFO";
                        Query = "INSERT INTO RECON_OUTFILE_GENINFO(FILE_ID,FIN_ID,FILE_SETTLE_DATE,FILE_GENERATE_DATE,FILE_NAME,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,TO_DATE1,FILE_TYPE,NETWORK_NAME, DEVICE_TYPE,TXN_TYPE,ACQ_ISS_FLAG) SELECT NVL(MAX(FILE_ID),0)+1,'" + FinId + "','" + FromDate + "',SYSDATE,'" + OutFileName + "','SUCCESS','" + HttpContext.Current.Session["UserName"].ToString() + "','" + HttpContext.Current.Session["UserName"].ToString() + "','" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','" + Reason + "','" + remarks + "','" + Todate + "','" + filetype + "','" + Networkname + "','" + Devicetype + "','" + txntype + "','" + ACQ_ISS + "'" + " FROM RECON_OUTFILE_GENINFO";
                        DAL.ExecuteDML(Query, CommandType.Text);
                        DAL.CommitTransaction();
                    }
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
                try
                {
                    DAL.BeginTransaction();
                    Query = "INSERT INTO RECON_OUTFILE_GENINFO(FILE_ID,FIN_ID,FILE_SETTLE_DATE,FILE_GENERATE_DATE,FILE_NAME,TOTAL_COUNT,STATUS) SELECT ISNULL(MAX(FILE_ID),0)+1,'" + FinId + "','" + FromDate + "',GETDATE(),'" + OutFileName + "','','SUCCESS'" + " FROM RECON_OUTFILE_GENINFO";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "OutFile Info Saved Successfully";
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
            return Msg;
        }
        public string UpdateFileChecker(string FinId, string FromDate, string ApproveReject, string Reason, string remarks)
        {
            string Query1 = string.Empty;
            string Msg = string.Empty;
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    //DAL.BeginTransaction();
                    //Query = "INSERT INTO RECON_OUTFILE_GENINFO(FILE_ID,FIN_ID,FILE_SETTLE_DATE,FILE_GENERATE_DATE,FILE_NAME,TOTAL_COUNT,STATUS) SELECT NVL(MAX(FILE_ID),0)+1,'" + FinId + "','" + FromDate + "',SYSDATE,'" + OutFileName + "'," + Cnt + ",'SUCCESS'" + " FROM RECON_OUTFILE_GENINFO";
                    //DAL.ExecuteDML(Query, CommandType.Text);
                    //DAL.CommitTransaction();
                    //Msg = "OutFile Info Saved Successfully";
                    //return Msg;

                    if (HttpContext.Current.Session["MODE"].ToString() == "D")
                    {
                        Query = "UPDATE RECON_OUTFILE_GENINFO SET STATUS= '" + ApproveReject + "' WHERE MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND STATUS IN('D')";
                        DAL.ExecuteDML(Query, CommandType.Text);
                    }
                    else if (HttpContext.Current.Session["MODE"].ToString() == "C")
                    {
                        Query = "UPDATE RECON_OUTFILE_GENINFO_TEMP SET STATUS ='" + ApproveReject + "',CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + Reason + "',REMARKS='" + remarks + "' WHERE FILE_SETTLE_DATE = '" + FromDate + "'";
                        // AND STATUS in('P')
                        DAL.ExecuteDML(Query, CommandType.Text);

                        Query = "DELETE RECON_OUTFILE_GENINFO WHERE FILE_SETTLE_DATE='" + FromDate + "'";
                        DAL.ExecuteDML(Query, CommandType.Text);

                        if (ApproveReject == "A")
                        {
                            Query1 = "INSERT INTO RECON_OUTFILE_GENINFO";
                            Query1 = Query1 + "(SELECT * FROM RECON_OUTFILE_GENINFO_TEMP WHERE STATUS ='" + ApproveReject + "' AND CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "' AND REASON_CODE='" + Reason + "' AND (REMARKS IS NULL OR REMARKS='" + remarks + "'))";
                            //Msg = "Group Details Approved Successfully";
                            DAL.ExecuteDML(Query1, CommandType.Text);
                        }
                    }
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
                try
                {
                    if (HttpContext.Current.Session["MODE"].ToString() == "D")
                    {
                        Query = "UPDATE RECON_OUTFILE_GENINFO SET STATUS= '" + ApproveReject + "' WHERE MAKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND STATUS IN('D')";
                        DAL.ExecuteDML(Query, CommandType.Text);
                    }
                    else if (HttpContext.Current.Session["MODE"].ToString() == "C")
                    {
                        Query = "UPDATE RECON_OUTFILE_GENINFO_TEMP SET STATUS ='" + ApproveReject + "',CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + Reason + "',REMARKS='" + remarks + "' WHERE FILE_SETTLE_DATE = '" + FromDate + "'";
                        // AND STATUS in('P')
                        DAL.ExecuteDML(Query, CommandType.Text);

                        Query = "DELETE RECON_OUTFILE_GENINFO WHERE FILE_SETTLE_DATE='" + FromDate + "'";
                        DAL.ExecuteDML(Query, CommandType.Text);

                        if (ApproveReject == "A")
                        {
                            Query1 = "INSERT INTO RECON_OUTFILE_GENINFO";
                            Query1 = Query1 + "(SELECT * FROM RECON_OUTFILE_GENINFO_TEMP WHERE STATUS ='" + ApproveReject + "' AND CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "' AND REASON_CODE='" + Reason + "' AND (REMARKS IS NULL OR REMARKS='" + remarks + "'))";
                            //Msg = "Group Details Approved Successfully";
                            DAL.ExecuteDML(Query1, CommandType.Text);
                        }
                    }
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
            return Msg;
        }
        public string DeleteOutfileGeneration(string FinId, string FromDate, string ApproveReject, string Reason, string remarks)
        {
            string Query1 = string.Empty;
            string Msg = string.Empty;
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    //DAL.BeginTransaction();
                    //Query = "INSERT INTO RECON_OUTFILE_GENINFO(FILE_ID,FIN_ID,FILE_SETTLE_DATE,FILE_GENERATE_DATE,FILE_NAME,TOTAL_COUNT,STATUS) SELECT NVL(MAX(FILE_ID),0)+1,'" + FinId + "','" + FromDate + "',SYSDATE,'" + OutFileName + "'," + Cnt + ",'SUCCESS'" + " FROM RECON_OUTFILE_GENINFO";
                    //DAL.ExecuteDML(Query, CommandType.Text);
                    //DAL.CommitTransaction();
                    //Msg = "OutFile Info Saved Successfully";
                    //return Msg;

                    if (HttpContext.Current.Session["MODE"].ToString() == "D")
                    {
                        //Delete Direct Table for Direct User
                        Query = "DELETE FROM RECON_OUTFILE_GENINFO WHERE FILE_SETTLE_DATE = '" + FromDate + "' AND STATUS='D'";
                        DAL.ExecuteDML(Query, CommandType.Text);
                    }
                    else if (HttpContext.Current.Session["MODE"].ToString() == "C")
                    {
                        if (ApproveReject == "R")
                        {
                            Query = "UPDATE RECON_OUTFILE_GENINFO_TEMP SET STATUS ='" + ApproveReject + "',CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + Reason + "',REMARKS='" + remarks + "' WHERE FILE_SETTLE_DATE = '" + FromDate + "'";
                            DAL.ExecuteDML(Query, CommandType.Text);
                        }
                    }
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
                try
                {
                    if (HttpContext.Current.Session["MODE"].ToString() == "D")
                    {
                        //Delete Direct Table for Direct User
                        Query = "DELETE FROM RECON_OUTFILE_GENINFO WHERE FILE_SETTLE_DATE = '" + FromDate + "' AND STATUS='D'";
                        DAL.ExecuteDML(Query, CommandType.Text);
                    }
                    else if (HttpContext.Current.Session["MODE"].ToString() == "C")
                    {
                        if (ApproveReject == "R")
                        {
                            Query = "UPDATE RECON_OUTFILE_GENINFO_TEMP SET STATUS ='" + ApproveReject + "',CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + Reason + "',REMARKS='" + remarks + "' WHERE FILE_SETTLE_DATE = '" + FromDate + "'";
                            DAL.ExecuteDML(Query, CommandType.Text);
                        }
                    }
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
            return Msg;
        }

        public string InsertFileID(string FinId, string FromDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT NVL(MAX(FILE_ID),0)+1 FROM RECON_OUTFILE_GENINFO WHERE FIN_ID='" + FinId + "' AND FILE_SETTLE_DATE='" + FromDate + "'";
                return DAL.ReturnScalar(Query, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT ISNULL(MAX(FILE_ID),0)+1 FROM RECON_OUTFILE_GENINFO WHERE FIN_ID='" + FinId + "' AND FILE_SETTLE_DATE='" + FromDate + "'";
                return DAL.ReturnScalar(Query, CommandType.Text);
            }
        }
        public string DeleteFileDetails(string Filename)
        {
            string Msg = string.Empty;
            string Query = string.Empty;
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    DAL.BeginTransaction();
                    Query = "DELETE FROM RECON_OUTFILE_GENINFO WHERE FILE_NAME='" + Filename + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "File Deleted Successfully";
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
            return Msg;
        }
        public int checkOutfileGenerationConfig(string Finid, string Filetype, string Fromdate, string Todate,string Devicetype,string Txntype,string Networkname ,string filetype)
        {
            string Query = string.Empty;
            int result;
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT NVL(COUNT(1),0) FROM RECON_OUTFILE_GENINFO WHERE FIN_ID='" + Finid + "' AND FILE_TYPE='" + Filetype + "' AND FILE_SETTLE_DATE='" + Fromdate + "' AND TO_DATE1 = '" + Todate + "' AND DEVICE_TYPE='" + Devicetype + "' AND TXN_TYPE='" + Txntype + "' AND NETWORK_NAME ='" + Networkname + "' AND ACQ_ISS_FLAG ='" + filetype + "'";
            if (Convert.ToInt32(DAL.ReturnScalar(Query, CommandType.Text)) == 0)
            {
                result = 0;
            }
            else
            {
                result = 1;
            }

            return result;
        }
        public string ManipulateOutfileGenerationInsert(string FinId, string Filename, string Fromdate, string Todate, string ApproveReject, string Reason, string remarks)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                string Query1 = string.Empty;
                FinId = HttpContext.Current.Session["FinID"].ToString();
                string Msg = string.Empty;
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    if (HttpContext.Current.Session["MODE"].ToString() == "D")
                    {
                        Query = "INSERT INTO RECON_OUTFILECONFIGURATION(FIN_ID,FILE_NAME,FROM_DATE,TO_DATE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + FinId + "','" + Filename + "','" + Fromdate + "','" + Todate + "','" + ApproveReject + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','','" + Reason + "','" + remarks + "')";
                        DAL.ExecuteDML(Query, CommandType.Text);
                    }
                    if (HttpContext.Current.Session["MODE"].ToString() == "M")
                    {
                        Query = "INSERT INTO RECON_OUTFILECONFIGURATION(FIN_ID,FILE_NAME,FROM_DATE,TO_DATE,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + FinId + "','" + Filename + "','" + Fromdate + "','" + Todate + "','" + ApproveReject + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','','" + Reason + "','" + remarks + "')";
                        DAL.ExecuteDML(Query, CommandType.Text);
                    }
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
                string Msg = string.Empty;
                FinId = HttpContext.Current.Session["FinID"].ToString();
                try
                {
                    if (HttpContext.Current.Session["MODE"].ToString() == "M")
                    {
                        //Query = "INSERT INTO RECON_CONFIG_GROUP_TEMP(FIN_ID,GROUP_ID,GROUP_NAME,GROUP_DESC,SNo,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + FinId + "',(SELECT ISNULL(MAX(GROUP_ID)+1,1) FROM RECON_CONFIG_GROUP),'" + GroupName + "','" + GroupDesc + "',(SELECT ISNULL(MAX(SNo)+1,1) FROM RECON_CONFIG_GROUP),'" + ApproveReject + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','','" + Reason + "','" + remarks + "')";
                        //Msg = "Group Details yet to Authorize";
                    }
                    if (HttpContext.Current.Session["MODE"].ToString() == "D")
                    {
                        //Query = "INSERT INTO RECON_CONFIG_GROUP(FIN_ID,GROUP_ID,GROUP_NAME,GROUP_DESC,SNo,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + FinId + "',(SELECT ISNULL(MAX(GROUP_ID)+1,1) FROM RECON_CONFIG_GROUP),'" + GroupName + "','" + GroupDesc + "',(SELECT ISNULL(MAX(SNo)+1,1) FROM RECON_CONFIG_GROUP),'" + ApproveReject + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','','" + Reason + "','" + remarks + "')";
                        //Msg = "Group Details yet to Authorize";
                    }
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
        public DataTable ExceptionCREDITADJ(string Fromdate, string todate, string Devicetype, string Txntype, string Networkname, string Filetype, string Branchid)
        {
            DataTable dt = new DataTable();
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                OracleParameter[] param = new OracleParameter[9];
                param[0] = new OracleParameter("P_FINID", "F2");
                param[1] = new OracleParameter("P_TransactionFromDate", Fromdate);
                param[2] = new OracleParameter("P_TransactionToDate", todate);
                param[3] = new OracleParameter("p_transactiontype", Txntype);
                param[4] = new OracleParameter("p_devicetype", Devicetype);
                param[5] = new OracleParameter("p_networkname", Networkname);
                param[6] = new OracleParameter("p_filetype", Filetype);
                param[7] = new OracleParameter("p_branch", Branchid);
                param[8] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 5000);
                param[8].Direction = ParameterDirection.Output;
                DAL.ReturnDataTable("PROC_CREDIT_ADJUSTMENT_EXCEP", CommandType.StoredProcedure, dt, param);
            }
            else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
            {

            }
            return dt;
        }
    }

    public class BL_OutfileStructConfig : ActivityLog
    {
        string Query;
        public BL_OutfileStructConfig()
        {
            Query = string.Empty;
        }
        public string checkDetail(string Finid, string Entity, string Device, string ddlRecordDesc)
        {
            try
            {
                string Query = string.Empty;
                Query = "SELECT TBL_FLD_MAP FROM RECON_OP_FILE_FIELD_CONFIG WHERE RECORD_TYPE='" + ddlRecordDesc + "' AND FIN_ID ='" + Finid + "' AND ENTITY_ID='" + Entity + "' AND DEVICE_TYPE='" + Device + "'";
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnScalar(Query, CommandType.Text);
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnScalar(Query, CommandType.Text);
                }
                return Query;
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public DataTable PopulateRecordDes(string Finid, string Entity, string Device, string Outfile)
        {
            try
            {
                DataTable dt = new DataTable();
                string Query = "SELECT A.FIN_ID,A.ENTITY_ID,A.FILEGEN_ID,A.DEVICE_TYPE,A.RECORD_TYPE,A.RECORD_DESC,A.RECORD_LEN_TYPE,A.RECORD_SEPCHAR_EXTRACT,A.RECORD_LEN, TBL_MAP,A.FIELD_SEPCHAR_EXTRACT,A.FILE_TYPE,A.OUTFILETYPE_ID,A.FILEGEN_TYPE,A.FILENAME_START,A.FILENAME_DATE,A.FILENAME_EXT FROM RECON_OP_FILE_STRUCT_CONFIG A,RECON_FILEGEN_MASTER B WHERE A.FIN_ID='" + Finid + "' AND A.FIN_ID=B.FIN_ID AND A.ENTITY_ID='" + Entity + "' AND A.DEVICE_TYPE = '" + Device + "' AND A.FILEGEN_ID='" + Outfile + "' AND A.FILEGEN_ID=b.FILEGEN_ID ORDER BY A.RECORD_DESC ";
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                return dt;
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                return null;
            }
        }
        public string Save(string FinId, string ddlFileType, string ddlRecordLenType, string txtRecordSepCharExtract, string txtRecordLen, string txtFieldCharExtract, string tblName, string ddlOutFileType, string FileGen, string txtFileStartwith, string ddlDateFormat, string txtExtension, string ddlRecordDesc, string ddlEntityName, string ddlDeviceType)
        {
            string Msg = string.Empty;
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    DAL.BeginTransaction();
                    Query = "UPDATE RECON_OP_FILE_STRUCT_CONFIG SET FILE_TYPE ='" + (ddlFileType) + "', RECORD_LEN_TYPE='" + ddlRecordLenType + "', RECORD_SEPCHAR_EXTRACT ='" + txtRecordSepCharExtract + "', RECORD_LEN='" + txtRecordLen + "' , FIELD_SEPCHAR_EXTRACT = '" + txtFieldCharExtract + "' , TBL_MAP='" + tblName.ToString().Trim() + "', OUTFILETYPE_ID='" + ddlOutFileType + "', FILEGEN_TYPE='" + FileGen + "', FILENAME_START='" + txtFileStartwith + "', FILENAME_DATE='" + ddlDateFormat + "', FILENAME_EXT='" + txtExtension + "' WHERE RECORD_DESC='" + ddlRecordDesc + "' AND FIN_ID ='" + FinId + "' AND ENTITY_ID='" + ddlEntityName + "' AND DEVICE_TYPE='" + ddlDeviceType + "' AND FILE_TYPE = '" + ddlFileType + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "OutFile Struct Info Updated Successfully";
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
                try
                {
                    DAL.BeginTransaction();
                    Query = "UPDATE RECON_OP_FILE_STRUCT_CONFIG SET FILE_TYPE ='" + (ddlFileType) + "', RECORD_LEN_TYPE='" + ddlRecordLenType + "', RECORD_SEPCHAR_EXTRACT ='" + txtRecordSepCharExtract + "', RECORD_LEN='" + txtRecordLen + "' , FIELD_SEPCHAR_EXTRACT = '" + txtFieldCharExtract + "' , TBL_MAP='" + tblName.ToString().Trim() + "', OUTFILETYPE_ID='" + ddlOutFileType + "', FILEGEN_TYPE='" + FileGen + "', FILENAME_START='" + txtFileStartwith + "', FILENAME_DATE='" + ddlDateFormat + "', FILENAME_EXT='" + txtExtension + "' WHERE RECORD_DESC='" + ddlRecordDesc + "' AND FIN_ID ='" + FinId + "' AND ENTITY_ID='" + ddlEntityName + "' AND DEVICE_TYPE='" + ddlDeviceType + "' AND FILE_TYPE = '" + ddlFileType + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "OutFile Struct Info Updated Successfully";
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
            return Msg;
        }
        public DataSet BindOutFileType(string FinId)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT FILEGEN_ID,FILEGEN_NAME FROM RECON_FILEGEN_MASTER WHERE FIN_ID='" + FinId + "'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
            else
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT FILEGEN_ID,FILEGEN_NAME FROM RECON_FILEGEN_MASTER(NOLOCK) WHERE FIN_ID='" + FinId + "'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
        }
        public DataSet populateGrid(string FinId, string EntityName, string DeviceType, string OutFileType)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT FIN_ID,ENTITY_ID,DEVICE_TYPE,RECORD_TYPE,RECORD_DESC,RECORD_LEN_TYPE,RECORD_SEPCHAR_EXTRACT,RECORD_LEN, TBL_MAP,FIELD_SEPCHAR_EXTRACT,FILE_TYPE,OUTFILETYPE_ID,FILEGEN_TYPE,FILENAME_START,FILENAME_DATE,FILENAME_EXT FROM RECON_OP_FILE_STRUCT_CONFIG WHERE FIN_ID='" + FinId + "' AND ENTITY_ID='" + EntityName + "' AND DEVICE_TYPE = '" + DeviceType + "' AND FILE_TYPE='" + OutFileType + "'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
            else
            {
                FinId = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT FIN_ID,ENTITY_ID,DEVICE_TYPE,RECORD_TYPE,RECORD_DESC,RECORD_LEN_TYPE,RECORD_SEPCHAR_EXTRACT,RECORD_LEN, TBL_MAP,FIELD_SEPCHAR_EXTRACT,FILE_TYPE,OUTFILETYPE_ID,FILEGEN_TYPE,FILENAME_START,FILENAME_DATE,FILENAME_EXT FROM RECON_OP_FILE_STRUCT_CONFIG WHERE FIN_ID='" + FinId + "' AND ENTITY_ID='" + EntityName + "' AND DEVICE_TYPE = '" + DeviceType + "' AND FILE_TYPE='" + OutFileType + "'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
        }
        public string Delete(string FinId, string ddlRecordDesc, string ddlEntityName, string ddlDeviceType, string ddlFileType)
        {
            string Msg = string.Empty;
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    DAL.BeginTransaction();
                    Query = "DELETE FROM RECON_OP_FILE_STRUCT_CONFIG WHERE RECORD_DESC='" + ddlRecordDesc + "' AND FIN_ID ='" + FinId + "' AND ENTITY_ID='" + ddlEntityName + "' AND DEVICE_TYPE='" + ddlDeviceType + "' AND FILE_TYPE='" + ddlFileType + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "OutFile Struct Info Deleted Successfully";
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
                try
                {
                    DAL.BeginTransaction();
                    Query = "DELETE FROM RECON_OP_FILE_STRUCT_CONFIG WHERE RECORD_DESC='" + ddlRecordDesc + "' AND FIN_ID ='" + FinId + "' AND ENTITY_ID='" + ddlEntityName + "' AND DEVICE_TYPE='" + ddlDeviceType + "' AND FILE_TYPE='" + ddlFileType + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "OutFile Struct Info Updated Successfully";
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
            return Msg;
        }
        public string Insert(string FinId, string ddlEntityName, int ddlOutFileType, string ddlRecordDesc, string ddlDeviceType, string ddlFileType, string recordTypeOrder, string ddlRecordLenType, string txtRecordSepCharExtract, string txtRecordLen, string txtFieldCharExtract, string tblName, string FileGen, string txtFileStartwith, string ddlDateFormat, string txtExtension)
        {
            string Msg = string.Empty;
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    DAL.BeginTransaction();
                    Query = "INSERT INTO RECON_OP_FILE_STRUCT_CONFIG (FIN_ID, ENTITY_ID, FILEGEN_ID, RECORD_TYPE, RECORD_DESC, RECORDTYPE_ORDER, RECORD_LEN_TYPE, RECORD_SEPCHAR_EXTRACT, RECORD_LEN, FIELD_SEPCHAR_EXTRACT,  TBL_MAP,FILE_TYPE,DEVICE_TYPE,OUTFILETYPE_ID,FILEGEN_TYPE,FILENAME_START,FILENAME_DATE,FILENAME_EXT,RECORD_ID) VALUES('" + FinId + "', '" + ddlEntityName + "', '" + ddlOutFileType + "', '" + ddlRecordDesc + "', '" + ddlRecordDesc + "', '" + recordTypeOrder + "', '" + ddlRecordLenType + "','" + txtRecordSepCharExtract + "','" + txtRecordLen + "','" + txtFieldCharExtract + "', '" + tblName.ToString().Trim() + "','" + (ddlFileType) + "','" + ddlDeviceType + "','" + ddlOutFileType + "','" + FileGen + "','" + txtFileStartwith + "','" + ddlDateFormat + "','" + txtExtension + "',(SELECT NVL(MAX(RECORD_ID)+1,1) FROM RECON_OP_FILE_STRUCT_CONFIG))";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "OutFile Struct Info Insert Successfully";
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
                try
                {
                    DAL.BeginTransaction();
                    Query = "INSERT INTO RECON_OP_FILE_STRUCT_CONFIG (FIN_ID, ENTITY_ID, FILEGEN_ID, RECORD_TYPE, RECORD_DESC, RECORDTYPE_ORDER, RECORD_LEN_TYPE, RECORD_SEPCHAR_EXTRACT, RECORD_LEN, FIELD_SEPCHAR_EXTRACT,  TBL_MAP,FILE_TYPE,DEVICE_TYPE,OUTFILETYPE_ID,FILEGEN_TYPE,FILENAME_START,FILENAME_DATE,FILENAME_EXT,RECORD_ID) VALUES('" + FinId + "', '" + ddlEntityName + "', '" + ddlOutFileType + "', '" + ddlRecordDesc + "', '" + ddlRecordDesc + "', '" + recordTypeOrder + "', '" + ddlRecordLenType + "','" + txtRecordSepCharExtract + "','" + txtRecordLen + "','" + txtFieldCharExtract + "', '" + tblName.ToString().Trim() + "','" + (ddlFileType) + "','" + ddlDeviceType + "','" + ddlOutFileType + "','" + FileGen + "','" + txtFileStartwith + "','" + ddlDateFormat + "','" + txtExtension + "',(SELECT ISNULL(MAX(RECORD_ID)+1,1) FROM RECON_OP_FILE_STRUCT_CONFIG))";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                    Msg = "OutFile Struct Info Insert Successfully";
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
            return Msg;
        }
        public string DDLFileType_SelectedIndexChanged(string ddlEntityName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT ENTITY_TYPE FROM RECON_ENTITY WHERE ENTITY_ID='" + ddlEntityName + "'";
                return DAL.ReturnScalar(Query, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT ENTITY_TYPE FROM RECON_ENTITY WHERE ENTITY_ID='" + ddlEntityName + "'";
                return DAL.ReturnScalar(Query, CommandType.Text);
            }
        }
        public void DDLFileType()
        {
            try
            {
                string Query = string.Empty;
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    Query = "SELECT TNAME FROM TAB ORDER BY TABTYPE";
                    DAL.ReturnScalar(Query, CommandType.Text);
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    Query = "SELECT NAME[TNAMES] FROM SYSOBJECTS WHERE (TYPE='V' OR TYPE='U')";
                    DAL.ReturnScalar(Query, CommandType.Text);

                }
            }
            catch (Exception Ex)
            {
                Write("BL_Bind MAP BindBankInformation-Populate Bank Names:" + Ex.Message.ToString(), HttpContext.Current.Session["LogFileName"].ToString());

            }
        }

    }

    //Dispute Management for BOA Bank  =================================================================
    public class BL_DisputeManage : ActivityLog
    {
        string Query;
        public BL_DisputeManage()
        {
            Query = string.Empty;
        }
        public DataSet GridBind(string FinId, string AccNo, string txndate, string txnamount, string PAN,string bankname,string bankcode)
        {
            string Bankterminal;
            DataSet ds = new DataSet();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                if (HttpContext.Current.Session["MODE"].ToString() == "D")
                {

                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);

                    if (bankname == "Bank of Abyssinia")
                    {
                        Bankterminal = "AND   TERMINAL_ID In (SELECT TERMINAL_ID FROM RECON_CONFIG_TERMINAL)";
                    }
                    else
                    {
                        Bankterminal = "AND TERMINAL_ID NOT In  (SELECT TERMINAL_ID FROM RECON_CONFIG_TERMINAL)";
                    }

                    if (AccNo.ToString() != "" && PAN.ToString() == "")
                    {
                        Query = "select PAN ,AMOUNT_SOURCE ,TXN_DATE as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,RESERVE_4 AS TERMINAL_NAME,AC_NUM1 AS ACC,'SWITCH' AS ENTITY  from RECON_SWITCH_MATCHED_F2 A INNER JOIN RECON_SWITCH_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID  where AC_NUM1='" + AccNo + "' and TXN_DATE=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + "   union all select PAN ,AMOUNT_SOURCE ,TXN_DATE as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,RESERVE_4 AS TERMINAL_NAME,AC_NUM1 AS ACC ,'SWITCH' AS ENTITY from RECON_SWITCH_pending_F2 A INNER JOIN RECON_SWITCH_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID  where AC_NUM1='" + AccNo + "' and TXN_DATE=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + "  and ATM_FLAG='M' order by  AMOUNT_SOURCE desc";
                        //Query = "select PAN ,AMOUNT_SOURCE ,upper(TO_DATE(TXN_DATE, 'dd-Mon-yy')) as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,RESERVE_4 AS TERMINAL_NAME,AC_NUM1 AS ACC,'SWITCH' AS ENTITY  from RECON_SWITCH_MATCHED_F2 A INNER JOIN RECON_SWITCH_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID  where AC_NUM1='" + AccNo + "' and upper(TO_DATE(TXN_DATE, 'dd-Mon-yy'))=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + "   union all select PAN ,AMOUNT_SOURCE ,upper(TO_DATE(TXN_DATE, 'dd-Mon-yy')) as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,RESERVE_4 AS TERMINAL_NAME,AC_NUM1 AS ACC ,'SWITCH' AS ENTITY from RECON_SWITCH_pending_F2 A INNER JOIN RECON_SWITCH_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID  where AC_NUM1='" + AccNo + "' and upper(TO_DATE(TXN_DATE, 'dd-Mon-yy'))=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + "  and ATM_FLAG='M' order by  AMOUNT_SOURCE desc";
                        DAL.ReturnDataSet(Query, CommandType.Text, ds);
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            Query = "select PAN ,AMOUNT_SOURCE ,TXN_DATE as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,'' AS TERMINAL_NAME,AC_NUM1 AS ACC,'HOST' AS ENTITY from RECON_HOST_MATCHED_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID  where AC_NUM1='" + AccNo + "' and TXN_DATE=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + "  union all select PAN ,AMOUNT_SOURCE ,TXN_DATE as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,'0' AS TERMINAL_NAME,AC_NUM1 AS ACC,'HOST' AS ENTITY  from RECON_HOST_pending_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID  where AC_NUM1='" + AccNo + "' and TXN_DATE=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + " and ATM_FLAG='M' order by  AMOUNT_SOURCE desc";
                           // Query = "select PAN ,AMOUNT_SOURCE ,upper(TO_DATE(TXN_DATE, 'dd-Mon-yy')) as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,'' AS TERMINAL_NAME,AC_NUM1 AS ACC,'HOST' AS ENTITY from RECON_HOST_MATCHED_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID  where AC_NUM1='" + AccNo + "' and upper(TO_DATE(TXN_DATE, 'dd-Mon-yy'))=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + "  union all select PAN ,AMOUNT_SOURCE ,upper(TO_DATE(TXN_DATE, 'dd-Mon-yy')) as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,'0' AS TERMINAL_NAME,AC_NUM1 AS ACC,'HOST' AS ENTITY  from RECON_HOST_pending_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID  where AC_NUM1='" + AccNo + "' and upper(TO_DATE(TXN_DATE, 'dd-Mon-yy'))=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + " and ATM_FLAG='M' order by  AMOUNT_SOURCE desc";
                            DAL.ReturnDataSet(Query, CommandType.Text, ds);
                        }
                    }
                    else if (PAN.ToString() != "" && AccNo.ToString() == "")
                    {
                        Query = "select PAN ,AMOUNT_SOURCE ,TXN_DATE as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,RESERVE_4 AS TERMINAL_NAME,AC_NUM1 AS ACC,'SWITCH' AS ENTITY  from RECON_SWITCH_MATCHED_F2 A INNER JOIN RECON_SWITCH_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID where PAN='" + PAN + "' and TXN_DATE=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + "   union all select PAN ,AMOUNT_SOURCE ,TXN_DATE as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,RESERVE_4 AS TERMINAL_NAME,AC_NUM1 AS ACC,'SWITCH' AS ENTITY  from RECON_SWITCH_pending_F2 A INNER JOIN RECON_SWITCH_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID  where PAN='" + PAN + "' and TXN_DATE=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + "  order by  AMOUNT_SOURCE desc";
                        //Query = "select PAN ,AMOUNT_SOURCE ,upper(TO_DATE(TXN_DATE, 'dd-Mon-yy')) as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,RESERVE_4 AS TERMINAL_NAME,AC_NUM1 AS ACC,'SWITCH' AS ENTITY  from RECON_SWITCH_MATCHED_F2 A INNER JOIN RECON_SWITCH_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID where PAN='" + PAN + "' and upper(TO_DATE(TXN_DATE, 'dd-Mon-yy'))=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + "   union all select PAN ,AMOUNT_SOURCE ,upper(TO_DATE(TXN_DATE, 'dd-Mon-yy')) as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,RESERVE_4 AS TERMINAL_NAME,AC_NUM1 AS ACC,'SWITCH' AS ENTITY  from RECON_SWITCH_pending_F2 A INNER JOIN RECON_SWITCH_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID  where PAN='" + PAN + "' and upper(TO_DATE(TXN_DATE, 'dd-Mon-yy'))=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + "  order by  AMOUNT_SOURCE desc";
                        DAL.ReturnDataSet(Query, CommandType.Text, ds);
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            Query = "select PAN ,AMOUNT_SOURCE ,TXN_DATE as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,RESERVE_4 AS TERMINAL_NAME,AC_NUM1 AS ACC,'HOST' AS ENTITY  from RECON_HOST_MATCHED_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID where PAN='" + PAN + "' and TXN_DATE=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + " union all select PAN ,AMOUNT_SOURCE ,TXN_DATE as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,'' AS TERMINAL_NAME,AC_NUM1 AS ACC,'HOST' AS ENTITY  from RECON_HOST_pending_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID  where PAN='" + PAN + "' and TXN_DATE=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + " order by  AMOUNT_SOURCE desc";
                            //Query = "select PAN ,AMOUNT_SOURCE ,upper(TO_DATE(TXN_DATE, 'dd-Mon-yy')) as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,RESERVE_4 AS TERMINAL_NAME,AC_NUM1 AS ACC,'HOST' AS ENTITY  from RECON_HOST_MATCHED_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID where PAN='" + PAN + "' and upper(TO_DATE(TXN_DATE, 'dd-Mon-yy'))=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + " union all select PAN ,AMOUNT_SOURCE ,upper(TO_DATE(TXN_DATE, 'dd-Mon-yy')) as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,'' AS TERMINAL_NAME,AC_NUM1 AS ACC,'HOST' AS ENTITY  from RECON_HOST_pending_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID  where PAN='" + PAN + "' and upper(TO_DATE(TXN_DATE, 'dd-Mon-yy'))=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + " order by  AMOUNT_SOURCE desc";
                            DAL.ReturnDataSet(Query, CommandType.Text, ds);
                        }
                    }
                    else if (AccNo.ToString() != "" && PAN.ToString() != "")
                    {
                        Query = "select PAN ,AMOUNT_SOURCE ,TXN_DATE as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,RESERVE_4  AS TERMINAL_NAME,AC_NUM1 AS ACC,'SWITCH' AS ENTITY  from RECON_SWITCH_MATCHED_F2 A INNER JOIN RECON_SWITCH_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID where AC_NUM1='" + AccNo + "' and PAN='" + PAN + "' and TXN_DATE=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + "  union all select PAN ,AMOUNT_SOURCE ,TXN_DATE as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,RESERVE_4 AS TERMINAL_NAME,AC_NUM1 AS ACC ,'SWITCH' AS ENTITY from RECON_SWITCH_pending_F2  A INNER JOIN RECON_SWITCH_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID where AC_NUM1='" + AccNo + "' and PAN='" + PAN + "' and TXN_DATE=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + "  order by  AMOUNT_SOURCE desc";
                       // Query = "select PAN ,AMOUNT_SOURCE ,upper(TO_DATE(TXN_DATE, 'dd-Mon-yy')) as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,RESERVE_4  AS TERMINAL_NAME,AC_NUM1 AS ACC,'SWITCH' AS ENTITY  from RECON_SWITCH_MATCHED_F2 A INNER JOIN RECON_SWITCH_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID where AC_NUM1='" + AccNo + "' and PAN='" + PAN + "' and upper(TO_DATE(TXN_DATE, 'dd-Mon-yy'))=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + "  union all select PAN ,AMOUNT_SOURCE ,upper(TO_DATE(TXN_DATE, 'dd-Mon-yy')) as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,RESERVE_4 AS TERMINAL_NAME,AC_NUM1 AS ACC ,'SWITCH' AS ENTITY from RECON_SWITCH_pending_F2  A INNER JOIN RECON_SWITCH_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID where AC_NUM1='" + AccNo + "' and PAN='" + PAN + "' and upper(TO_DATE(TXN_DATE, 'dd-Mon-yy'))=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + "  order by  AMOUNT_SOURCE desc";
                        DAL.ReturnDataSet(Query, CommandType.Text, ds);
                        if (ds.Tables[0].Rows.Count == 0)
                        {
                            Query = "select PAN ,AMOUNT_SOURCE ,TXN_DATE as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,''  AS TERMINAL_NAME,AC_NUM1 AS ACC ,'HOST' AS ENTITY from RECON_HOST_MATCHED_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID where AC_NUM1='" + AccNo + "' and PAN='" + PAN + "' and TXN_DATE=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + " union all select PAN ,AMOUNT_SOURCE ,TXN_DATE as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,RESERVE_4 AS TERMINAL_NAME,AC_NUM1 AS ACC ,'HOST' AS ENTITY from RECON_HOST_pending_F2  A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID where AC_NUM1='" + AccNo + "' and PAN='" + PAN + "' and TXN_DATE=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + " order by  AMOUNT_SOURCE desc";
                            //Query = "select PAN ,AMOUNT_SOURCE ,upper(TO_DATE(TXN_DATE, 'dd-Mon-yy')) as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,''  AS TERMINAL_NAME,AC_NUM1 AS ACC ,'HOST' AS ENTITY from RECON_HOST_MATCHED_F2 A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID where AC_NUM1='" + AccNo + "' and PAN='" + PAN + "' and upper(TO_DATE(TXN_DATE, 'dd-Mon-yy'))=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + " union all select PAN ,AMOUNT_SOURCE ,upper(TO_DATE(TXN_DATE, 'dd-Mon-yy')) as TXN_DATE,TXN_TIME,REFNUM,TERMINAL_ID,TRACE_NO,AUTH_CODE,NETWORK_NAME,A.TXN_UNIQUE_ID,RESERVE_4 AS TERMINAL_NAME,AC_NUM1 AS ACC ,'HOST' AS ENTITY from RECON_HOST_pending_F2  A INNER JOIN RECON_HOST_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID where AC_NUM1='" + AccNo + "' and PAN='" + PAN + "' and upper(TO_DATE(TXN_DATE, 'dd-Mon-yy'))=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and AMOUNT_SOURCE='" + txnamount + "' " + Bankterminal + " order by  AMOUNT_SOURCE desc";
                            DAL.ReturnDataSet(Query, CommandType.Text, ds);
                        }
                    }
                    AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), "Dispute Registration Search dispute", "Find Txn :" + AccNo);
                }
            }
            return ds;
        }
        public DataSet ChargeBackGridBind(string FinId, string txndate, string txnamount, string PAN)
        {

            DataSet ds = new DataSet();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                if (HttpContext.Current.Session["MODE"].ToString() == "D")
                {

                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    Query = "select A.PAN ,A.AMOUNT_SOURCE ,upper(TO_DATE(A.TXN_DATE, 'dd-Mon-yy')) as TXN_DATE,A.TXN_TIME,A.REFNUM,A.TERMINAL_ID,A.TRACE_NO,A.AUTH_CODE,A.NETWORK_NAME,A.TXN_UNIQUE_ID,D.RESERVE_1 AS TXN_STATUS,A.SWITCH_RESPONSE_CODE,A.SWITCH_REVERSAL_CODE from RECON_SWITCH_MATCHED_F2 A INNER JOIN RECON_ATM_MATCHED_F2 C ON A.TXN_SEQ_NO=C.TXN_SEQ_NO INNER JOIN RECON_ATM_DATA_F2 D ON C.TXN_UNIQUE_ID=D.TXN_UNIQUE_ID where A.PAN='" + PAN + "' and upper(TO_DATE(A.TXN_DATE, 'dd-Mon-yy'))=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and A.AMOUNT_SOURCE='" + txnamount + "' and A.ATM_FLAG='M' union all select B.PAN ,B.AMOUNT_SOURCE ,upper(TO_DATE(B.TXN_DATE, 'dd-Mon-yy')) as TXN_DATE,B.TXN_TIME,B.REFNUM,B.TERMINAL_ID,B.TRACE_NO,B.AUTH_CODE,B.NETWORK_NAME,B.TXN_UNIQUE_ID,F.RESERVE_1 AS TXN_STATUS,B.SWITCH_RESPONSE_CODE,B.SWITCH_REVERSAL_CODE from RECON_SWITCH_pending_F2 B INNER JOIN RECON_ATM_PENDING_F2 E ON B.TXN_SEQ_NO=E.TXN_SEQ_NO INNER JOIN RECON_ATM_DATA_F2 F ON E.TXN_UNIQUE_ID=F.TXN_UNIQUE_ID where B.PAN='" + PAN + "' and upper(TO_DATE(B.TXN_DATE, 'dd-Mon-yy'))=upper(TO_DATE('" + txndate + "', 'dd-Mon-yy')) and B.AMOUNT_SOURCE='" + txnamount + "' and B.ATM_FLAG='M' order by  AMOUNT_SOURCE desc";
                    DAL.ReturnDataSet(Query, CommandType.Text, ds);
                    AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), "Dispute Registration Search dispute", "Find Txn :" + PAN);
                }
            }
            return ds;
        }
        public string ManipulateDisputeregister(string P_TXN_UNIQUE_ID, string branchname, string custname, string custmoble, string Reason, string DispensedAmount, string terminalname, string bankname,string Entity)
        {
            string msg = "";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                OracleParameter[] param = new OracleParameter[16];
                param[0] = new OracleParameter("P_TXN_UNIQUE_ID", P_TXN_UNIQUE_ID);
                param[1] = new OracleParameter("P_branchname", branchname);
                param[2] = new OracleParameter("P_custname", custname);
                param[3] = new OracleParameter("P_custmoble", custmoble);
                param[4] = new OracleParameter("P_USER_NAME", HttpContext.Current.Session["UserName"].ToString());
                param[5] = new OracleParameter("P_USER_TYPE", "INSERT");
                param[6] = new OracleParameter("P_USER_MODE", HttpContext.Current.Session["Mode"].ToString());
                param[7] = new OracleParameter("P_REASON", "");
                param[8] = new OracleParameter("P_FILENAME", "");
                param[9] = new OracleParameter("P_FILEPATH", "");
                param[10] = new OracleParameter("P_DISPENSED_AMOUNT", DispensedAmount);
                param[11] = new OracleParameter("P_terminalname", terminalname);
                param[12] = new OracleParameter("P_bankname", bankname);
                param[13] = new OracleParameter("P_ENTITY", Entity);
                param[14] = new OracleParameter("P_EJFILENAME", ""); 
                param[15] = new OracleParameter("OutMsg", OracleType.VarChar, 5000);
                param[15].Direction = ParameterDirection.Output;
                DAL.ExecuteDML("Proc_Dispute_Management", CommandType.StoredProcedure, param);
                msg = param[15].Value.ToString();
                AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), "Dispute Registered", "Customer Mobile No :" + custmoble);

            }
            return msg;
        }

        public string ChargeBackManipulateDisputeregister(string P_TXN_UNIQUE_ID, string TxnStatus, string txntype)
        {
            string msg = "";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                OracleParameter[] param = new OracleParameter[7];
                param[0] = new OracleParameter("P_TXN_UNIQUE_ID", P_TXN_UNIQUE_ID);
                param[1] = new OracleParameter("P_TXN_STATUS", TxnStatus);
                param[2] = new OracleParameter("P_USER_NAME", HttpContext.Current.Session["UserName"].ToString());
                param[3] = new OracleParameter("P_USER_TYPE", txntype);
                param[4] = new OracleParameter("P_USER_MODE", HttpContext.Current.Session["Mode"].ToString());
                param[5] = new OracleParameter("P_REASON", "");
                param[6] = new OracleParameter("OutMsg", OracleType.VarChar, 5000);
                param[6].Direction = ParameterDirection.Output;
                DAL.ExecuteDML("Proc_Chargeback_Management", CommandType.StoredProcedure, param);
                msg = param[6].Value.ToString();
                AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), "Dispute Registered", "Customer Mobile No :" + TxnStatus + P_TXN_UNIQUE_ID);
            }
            return msg;
        }


        public string terminaldetails(string Finid, string Userid)
        {
            string msg = "";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                DataTable dt = new DataTable();
                Write("Userid" + Userid);
                Write("P_Finid" + Finid);
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                OracleParameter[] param = new OracleParameter[3];
                param[0] = new OracleParameter("P_Finid", Finid);
                param[1] = new OracleParameter("P_Userid", Userid);
                param[2] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
                param[2].Size = 255;
                param[2].Direction = ParameterDirection.Output;
                DAL.ReturnDataTable("Proc_Terminaldetails_N", CommandType.StoredProcedure, dt, param);
                msg = dt.Rows[0]["TERMINAL"].ToString();
                msg = msg.Replace(",","','") ;
                Write("TERMINAL" + msg);
            }
            return msg;
        }

        public string branchdetails(string Finid, string Userid)
        {
            string msg = "";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                try
                {
                    DataTable dt = new DataTable();
                    Write("Userid" + Userid);
                    Write("P_Finid" + Finid);
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    OracleParameter[] param = new OracleParameter[3];
                    param[0] = new OracleParameter("P_Finid", Finid);
                    param[1] = new OracleParameter("P_Userid", Userid);
                    param[2] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
                    param[2].Size = 255;
                    param[2].Direction = ParameterDirection.Output;
                    //param[2] = new OracleParameter("OutMsg", OracleType.VarChar, 5000);
                    //param[2].Direction = ParameterDirection.Output;
                   // DAL.ExecuteDML("Proc_Branchdetails", CommandType.StoredProcedure, param); 
                    DAL.ReturnDataTable("Proc_Branchdetails_N", CommandType.StoredProcedure, dt, param);
                   // DAL.ExecuteDML("Proc_Branchdetails_N", CommandType.StoredProcedure, dt, param); 
                    msg = dt.Rows[0]["BRANCH"].ToString();

                    Write("msg" + msg);
                }
                catch(Exception ex)
                {
                    Write("Exception" + ex.ToString());
                }
                //AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), "Dispute Registered", "Customer Mobile No :" + TxnStatus + P_TXN_UNIQUE_ID);
            }
            return msg;
        }
    }
    public class BL_DisputeManageStatus : ActivityLog
    {
        #region Properties
        private string _BranchName;
        public string BranchName
        {
            get
            {
                return _BranchName;
            }
            set
            {
                _BranchName = value;
            }
        }
        private string _BankName;
        public string BankName
        {
            get
            {
                return _BankName;
            }
            set
            {
                _BankName = value;
            }
        }

       


        private string _DisputeStatus;
        public string DisputeStatus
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
        private string _Txntype;
        public string Txntype
        {
            get
            {
                return _Txntype;
            }
            set
            {
                _Txntype = value;
            }
        }

        private string _disputeregtype;
        public string disputeregtype
        {
            get
            {
                return _disputeregtype;
            }
            set
            {
                _disputeregtype = value;
            }
        }

        private string _Branchtype;
        public string Branchtype
        {
            get
            {
                return _Branchtype;
            }
            set
            {
                _Branchtype = value;
            }
        }

        private string _TxnFromDate;
        public string TxnFromDate
        {
            get
            {
                return _TxnFromDate;
            }
            set
            {
                _TxnFromDate = value;
            }
        }
        private string _TxnToDate;
        public string TxnToDate
        {
            get
            {
                return _TxnToDate;
            }
            set
            {
                _TxnToDate = value;
            }
        }

        private string _RegisterFromDate;
        public string RegisterFromDate
        {
            get
            {
                return _RegisterFromDate;
            }
            set
            {
                _RegisterFromDate = value;
            }
        }
        private string _RegisterToDate;
        public string RegisterToDate
        {
            get
            {
                return _RegisterToDate;
            }
            set
            {
                _RegisterToDate = value;
            }
        }
        private string _CHN;
        public string CHN
        {
            get
            {
                return _CHN;
            }
            set
            {
                _CHN = value;
            }
        }
        private string _AmountSource;
        public string AmountSource
        {
            get
            {
                return _AmountSource;
            }
            set
            {
                _AmountSource = value;
            }
        }
        private string _TerminalID;
        public string TerminalID
        {
            get
            {
                return _TerminalID;
            }
            set
            {
                _TerminalID = value;
            }
        }
        #endregion
        #region Constructor
        public BL_DisputeManageStatus()
        {
            TxnFromDate = string.Empty;
            TxnToDate = string.Empty;
            RegisterFromDate = string.Empty;
            RegisterToDate = string.Empty;
            CHN = string.Empty;
            BranchName = string.Empty;
            AmountSource = string.Empty;
            TerminalID = string.Empty;
        }
        #endregion
        //public void BindDisputetxnGridEnquiry(GridView gv, string Finid)
        //{
        //    string Query;
        //    if (HttpContext.Current.Session["General_DB"].ToString() == "1")
        //    {
        //        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);

        //        Query = "select (CASE WHEN STATUS='A' THEN 'Approved' when STATUS='P' THEN 'Pending' WHEN STATUS='R' THEN 'Rejected' WHEN STATUS='W' THEN 'Wait For Authorized' END) AS STATUS,DISPUTE_ID,TXN_DATE,CHN,TXN_AMOUNT,REFNUM,TRACE_NO,AUTH_CODE,TERM_ID,NETWORK_NAME,REGISTER_DATE,REGISTER_USER,CUST_NAME,CUST_MOBILENO,TXN_UNIQUE_ID from RECON_CHARGEBACK WHERE STATUS='P'";
        //        DataTable dt = new DataTable();
        //        DAL.ReturnDataTable(Query, CommandType.Text, dt);

        //        if (dt.Rows.Count > 0)
        //        {
        //            gv.DataSource = dt;
        //            gv.DataBind();
        //        }
        //        else
        //        {
        //            gv.DataSource = dt;
        //            gv.DataBind();
        //        }
        //        dt.Clear();
        //    }

        //}
        public void BindDisputetxnGrid(GridView gv, string Finid,string terminalid)
        {
            string Query;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                if (terminalid != "0")
                {
                    Query = "select DISPUTE_ID,TXN_DATE,CHN,TXN_AMOUNT,REFNUM,TRACE_NO,AUTH_CODE,TERM_ID,NETWORK_NAME,REGISTER_DATE,REGISTER_USER,CUST_NAME,CUST_MOBILENO,TXN_UNIQUE_ID,DISP_AMT,BANK_NAME,TERMINAL_NAME from RECON_CHARGEBACK WHERE STATUS='P' " + terminalid;
                }
                else
                {
                    Query = "select DISPUTE_ID,TXN_DATE,CHN,TXN_AMOUNT,REFNUM,TRACE_NO,AUTH_CODE,TERM_ID,NETWORK_NAME,REGISTER_DATE,REGISTER_USER,CUST_NAME,CUST_MOBILENO,TXN_UNIQUE_ID,DISP_AMT,BANK_NAME,TERMINAL_NAME from RECON_CHARGEBACK WHERE STATUS='P' ";
                }
                DataTable dt = new DataTable();
                DAL.ReturnDataTable(Query, CommandType.Text, dt);

                if (dt.Rows.Count > 0)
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

        }
        public void BindDisputetxnAuthorizeGrid(GridView gv, string Finid)
        {
            string Query;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                
                Query = "select DISPUTE_ID,TXN_DATE,CHN,TXN_AMOUNT,REFNUM,TRACE_NO,AUTH_CODE,TERM_ID,NETWORK_NAME,REGISTER_DATE,REGISTER_USER,CUST_NAME,CUST_MOBILENO,TXN_UNIQUE_ID,DISP_AMT,REMARKS,BANK_NAME,TERMINAL_NAME from RECON_CHARGEBACK WHERE STATUS='W'";
                
                DataTable dt = new DataTable();
                DAL.ReturnDataTable(Query, CommandType.Text, dt);

                if (dt.Rows.Count > 0)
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

        }

        public void BindTxnRootGrid(GridView gv, string PFinID, string FinID, int PageIndex, int PageSize, out int RecordCnt, string ManrecFlag, string DisputeSatus)
        {

            DataTable dt = new DataTable();
            gv.DataSource = null;
            gv.DataBind();
            RecordCnt = 0;
            string Query = "PROC_DISPUTE_FILTER_N";
            Write("PROCEDURE Called : PROC_DISPUTE_FILTER_N");
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    //=====================================================================

                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    OracleParameter[] param = new OracleParameter[13];
                    param[0] = new OracleParameter("P_CHN", CHN);
                    param[1] = new OracleParameter("P_TXN_AMOUNT", AmountSource);
                    param[2] = new OracleParameter("P_TERM_ID", TerminalID);
                    param[3] = new OracleParameter("P_BranchName", BranchName);
                    param[4] = new OracleParameter("P_TXNFROMDATE", TxnFromDate);
                    param[5] = new OracleParameter("P_TXNTODATE", TxnToDate);
                    param[6] = new OracleParameter("P_REGISTERFROMDATE", RegisterFromDate);
                    param[7] = new OracleParameter("P_REGISTERTODATE", RegisterToDate);
                    param[8] = new OracleParameter("P_DISPUTESTATUS", DisputeSatus);
                    param[9] = new OracleParameter("P_Txntype", Txntype);
                    param[10] = new OracleParameter("P_DisputeTxntype", disputeregtype);
                    param[11] = new OracleParameter("P_Userid", HttpContext.Current.Session["UserId"].ToString());
                    param[12] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
                    param[12].Size = 255;
                    param[12].Direction = ParameterDirection.Output;
                    DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
                    RecordCnt = dt.Rows.Count;
                    gv.DataSource = dt;
                    gv.DataBind();
                }
                Write("PROCEDURE Executed Successfully  : PROC_DISPUTE_FILTER");
            }
            catch (Exception ex)
            {
                Write("Excetion in Proc_ManualRecon_Filter : " + ex.Message.ToString());
            }


        }

        public DataTable BindexportTxnRootGrid(GridView gv, string PFinID, string FinID, int PageIndex, int PageSize, out int RecordCnt, string ManrecFlag, string DisputeSatus)
        {

            DataTable dt = new DataTable();
            gv.DataSource = null;
            gv.DataBind();
            RecordCnt = 0;
            string Query = "PROC_DISPUTE_FILTER_N";
            Write("PROCEDURE Called : PROC_DISPUTE_FILTER_N");
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    //=====================================================================

                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    OracleParameter[] param = new OracleParameter[13];
                    param[0] = new OracleParameter("P_CHN", CHN);
                    param[1] = new OracleParameter("P_TXN_AMOUNT", AmountSource);
                    param[2] = new OracleParameter("P_TERM_ID", TerminalID);
                    param[3] = new OracleParameter("P_BranchName", BranchName);
                    param[4] = new OracleParameter("P_TXNFROMDATE", TxnFromDate);
                    param[5] = new OracleParameter("P_TXNTODATE", TxnToDate);
                    param[6] = new OracleParameter("P_REGISTERFROMDATE", RegisterFromDate);
                    param[7] = new OracleParameter("P_REGISTERTODATE", RegisterToDate);
                    param[8] = new OracleParameter("P_DISPUTESTATUS", DisputeSatus);
                    param[9] = new OracleParameter("P_Txntype", Txntype);
                    param[10] = new OracleParameter("P_DisputeTxntype", disputeregtype);
                    param[11] = new OracleParameter("P_Userid", HttpContext.Current.Session["UserId"].ToString());
                    param[12] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
                    param[12].Size = 255;
                    param[12].Direction = ParameterDirection.Output;
                    DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
                    RecordCnt = dt.Rows.Count;
                    gv.DataSource = dt;
                    gv.DataBind();
                }
                Write("PROCEDURE Executed Successfully  : PROC_DISPUTE_FILTER");
            }
            catch (Exception ex)
            {
                Write("Excetion in Proc_ManualRecon_Filter : " + ex.Message.ToString());
            }

            return dt;
        }
        public void BindTxnRootGridEnquiry(GridView gv, string PFinID, string FinID, int PageIndex, int PageSize, out int RecordCnt, string ManrecFlag, string DisputeSatus)
        {

            DataTable dt = new DataTable();
            gv.DataSource = null;
            gv.DataBind();
            RecordCnt = 0;
            string Query = "PROC_DISPUTE_ENQUIRY";
            Write("PROCEDURE Called : PROC_DISPUTE_ENQUIRY");
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    //=====================================================================

                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    OracleParameter[] param = new OracleParameter[12];
                    param[0] = new OracleParameter("P_CHN", CHN);
                    param[1] = new OracleParameter("P_TXN_AMOUNT", AmountSource);
                    param[2] = new OracleParameter("P_TERM_ID", TerminalID);
                    param[3] = new OracleParameter("P_BranchName", BranchName);
                    param[4] = new OracleParameter("P_TXNFROMDATE", TxnFromDate);
                    param[5] = new OracleParameter("P_TXNTODATE", TxnToDate);
                    param[6] = new OracleParameter("P_REGISTERFROMDATE", RegisterFromDate);
                    param[7] = new OracleParameter("P_REGISTERTODATE", RegisterToDate);
                    param[8] = new OracleParameter("P_DISPUTESTATUS", DisputeSatus);
                    param[9] = new OracleParameter("P_Txntype", Txntype);
                    param[10] = new OracleParameter("P_Userid", HttpContext.Current.Session["UserId"].ToString());
                    param[11] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
                    param[11].Size = 255;
                    param[11].Direction = ParameterDirection.Output;
                    DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
                    RecordCnt = dt.Rows.Count;
                    gv.DataSource = dt;
                    gv.DataBind();
                }
                Write("PROCEDURE Executed Successfully  : PROC_DISPUTE_ENQUIRY");
            }
            catch (Exception ex)
            {
                Write("Excetion in Proc_ManualRecon_Filter : " + ex.Message.ToString());
            }


        }

        public DataTable exportBindTxnRootGridEnquiry( string PFinID, string FinID, int PageIndex, int PageSize, out int RecordCnt, string ManrecFlag, string DisputeSatus)
        {

            DataTable dt = new DataTable();          
            RecordCnt = 0;
            string Query = "PROC_DISPUTE_ENQUIRY";
            Write("PROCEDURE Called : PROC_DISPUTE_ENQUIRY");
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    //=====================================================================

                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    OracleParameter[] param = new OracleParameter[12];
                    param[0] = new OracleParameter("P_CHN", CHN);
                    param[1] = new OracleParameter("P_TXN_AMOUNT", AmountSource);
                    param[2] = new OracleParameter("P_TERM_ID", TerminalID);
                    param[3] = new OracleParameter("P_BranchName", BranchName);
                    param[4] = new OracleParameter("P_TXNFROMDATE", TxnFromDate);
                    param[5] = new OracleParameter("P_TXNTODATE", TxnToDate);
                    param[6] = new OracleParameter("P_REGISTERFROMDATE", RegisterFromDate);
                    param[7] = new OracleParameter("P_REGISTERTODATE", RegisterToDate);
                    param[8] = new OracleParameter("P_DISPUTESTATUS", DisputeSatus);
                    param[9] = new OracleParameter("P_Txntype", Txntype);
                    param[10] = new OracleParameter("P_Userid", HttpContext.Current.Session["UserId"].ToString());
                    param[11] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
                    param[11].Size = 255;
                    param[11].Direction = ParameterDirection.Output;
                    DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
                    
                }
                Write("PROCEDURE Executed Successfully  : PROC_DISPUTE_ENQUIRY");
            }
            catch (Exception ex)
            {
                Write("Excetion in Proc_ManualRecon_Filter : " + ex.Message.ToString());
            }
            return dt;


        }
        public void BindTxnRootGridAuth(GridView gv, string PFinID, string FinID, int PageIndex, int PageSize, out int RecordCnt, string ManrecFlag, string DisputeSatus)
        {

            DataTable dt = new DataTable();
            gv.DataSource = null;
            gv.DataBind();
            RecordCnt = 0;
            string Query = "PROC_DISPUTE_FILTER_A";
            Write("PROCEDURE Called : PROC_DISPUTE_FILTER_A");
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    //=====================================================================

                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    OracleParameter[] param = new OracleParameter[13];
                    param[0] = new OracleParameter("P_CHN", CHN);
                    param[1] = new OracleParameter("P_TXN_AMOUNT", AmountSource);
                    param[2] = new OracleParameter("P_TERM_ID", TerminalID);
                    param[3] = new OracleParameter("P_BranchName", BranchName);
                    param[4] = new OracleParameter("P_TXNFROMDATE", TxnFromDate);
                    param[5] = new OracleParameter("P_TXNTODATE", TxnToDate);
                    param[6] = new OracleParameter("P_REGISTERFROMDATE", RegisterFromDate);
                    param[7] = new OracleParameter("P_REGISTERTODATE", RegisterToDate);
                    param[8] = new OracleParameter("P_DISPUTESTATUS", DisputeSatus);
                    param[9] = new OracleParameter("P_Txntype", Txntype);
                    param[10] = new OracleParameter("P_DisputeTxntype", disputeregtype);
                    param[11] = new OracleParameter("P_Userid", HttpContext.Current.Session["UserId"].ToString());
                    param[12] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
                    param[12].Size = 255;
                    param[12].Direction = ParameterDirection.Output;
                    DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
                    gv.DataSource = dt;
                    gv.DataBind();
                }
                Write("PROCEDURE Executed Successfully  : PROC_DISPUTE_FILTER");
            }
            catch (Exception ex)
            {
                Write("Excetion in Proc_ManualRecon_Filter : " + ex.Message.ToString());
            }


        }

        public void BindTxnRootGridInquery(GridView gv, string PFinID, string FinID, int PageIndex, int PageSize, out int RecordCnt, string ManrecFlag, string DisputeSatus)
        {
            DataTable dt = new DataTable();
            gv.DataSource = null;
            gv.DataBind();
            RecordCnt = 0;
            string Query = "PROC_DISPUTE_FILTER_I";
            Write("PROCEDURE Called : PROC_DISPUTE_FILTER_I");
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    //=====================================================================

                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    OracleParameter[] param = new OracleParameter[15];
                    param[0] = new OracleParameter("P_CHN", CHN);
                    param[1] = new OracleParameter("P_TXN_AMOUNT", AmountSource);
                    param[2] = new OracleParameter("P_TERM_ID", TerminalID);
                    param[3] = new OracleParameter("P_BranchName", BranchName);
                    param[4] = new OracleParameter("P_TXNFROMDATE", TxnFromDate);
                    param[5] = new OracleParameter("P_TXNTODATE", TxnToDate);
                    param[6] = new OracleParameter("P_REGISTERFROMDATE", RegisterFromDate);
                    param[7] = new OracleParameter("P_REGISTERTODATE", RegisterToDate);
                    param[8] = new OracleParameter("P_DISPUTESTATUS", DisputeSatus);
                    param[9] = new OracleParameter("P_Txntype", Txntype);
                    param[10] = new OracleParameter("P_DisputeTxntype", disputeregtype);
                    param[11] = new OracleParameter("P_Branchtype", Branchtype);
                    param[12] = new OracleParameter("P_Bankname", BankName);
                    param[13] = new OracleParameter("P_Userid", HttpContext.Current.Session["UserId"].ToString());
                    param[14] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
                    param[14].Size = 255;
                    param[14].Direction = ParameterDirection.Output;
                    DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
                    RecordCnt = dt.Rows.Count;
                    gv.DataSource = dt;
                    gv.DataBind();
                }
                Write("PROCEDURE Executed Successfully  : PROC_DISPUTE_FILTER");
            }
            catch (Exception ex)
            {
                Write("Excetion in Proc_ManualRecon_Filter : " + ex.Message.ToString());
            }


        }

        public DataTable BindexportTxnRootGridInquery(GridView gv, string PFinID, string FinID, int PageIndex, int PageSize, out int RecordCnt, string ManrecFlag, string DisputeSatus)
        {
            DataTable dt = new DataTable();
            gv.DataSource = null;
            gv.DataBind();
            RecordCnt = 0;
            string Query = "PROC_DISPUTE_FILTER_I";
            Write("PROCEDURE Called : PROC_DISPUTE_FILTER_I");
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    //=====================================================================

                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    OracleParameter[] param = new OracleParameter[15];
                    param[0] = new OracleParameter("P_CHN", CHN);
                    param[1] = new OracleParameter("P_TXN_AMOUNT", AmountSource);
                    param[2] = new OracleParameter("P_TERM_ID", TerminalID);
                    param[3] = new OracleParameter("P_BranchName", BranchName);
                    param[4] = new OracleParameter("P_TXNFROMDATE", TxnFromDate);
                    param[5] = new OracleParameter("P_TXNTODATE", TxnToDate);
                    param[6] = new OracleParameter("P_REGISTERFROMDATE", RegisterFromDate);
                    param[7] = new OracleParameter("P_REGISTERTODATE", RegisterToDate);
                    param[8] = new OracleParameter("P_DISPUTESTATUS", DisputeSatus);
                    param[9] = new OracleParameter("P_Txntype", Txntype);
                    param[10] = new OracleParameter("P_DisputeTxntype", disputeregtype);
                    param[11] = new OracleParameter("P_Branchtype", Branchtype);
                    param[12] = new OracleParameter("P_Bankname", BankName);
                    param[13] = new OracleParameter("P_Userid", HttpContext.Current.Session["UserId"].ToString());
                    param[14] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
                    param[14].Size = 255;
                    param[14].Direction = ParameterDirection.Output;
                    DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
                    RecordCnt = dt.Rows.Count;
                    gv.DataSource = dt;
                    gv.DataBind();
                }
                Write("PROCEDURE Executed Successfully  : PROC_DISPUTE_FILTER");
            }
            catch (Exception ex)
            {
                Write("Excetion in Proc_ManualRecon_Filter : " + ex.Message.ToString());
            }

            return dt;
        }
        public DataSet GetDisputeTrans_status(string PFinID, string CFinID, string Pan, string TxnDate, string RefNum)
        {
            DataSet ds = new DataSet();
            string Query = "PROC_MANUALRECON_DISPUTE";
            Write("PROCEDURE CALLED : PROC_MANUALRECON_DISPUTE");

            if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
            {

                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    OracleParameter[] param = new OracleParameter[6];
                    param[0] = new OracleParameter("P_PFINID", PFinID);
                    Write("P_PFINID : " + PFinID);
                    param[1] = new OracleParameter("P_FINID", CFinID);
                    Write("P_FINID : " + CFinID);
                    param[2] = new OracleParameter("P_PAN", Pan);
                    Write("P_PAN : " + Pan);
                    param[3] = new OracleParameter("P_TXNDATE", TxnDate);
                    Write("P_TXNDATE : " + TxnDate);
                    param[4] = new OracleParameter("P_REFNUM", RefNum);
                    Write("P_REFNUM : " + RefNum);
                    param[5] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
                    param[5].Size = 255;
                    param[5].Direction = ParameterDirection.Output;

                    Write("PROCEDURE Staretd to Execute PROC_MANUALRECON_DISPUTE");
                    DAL.ReturnDataSet(Query, CommandType.StoredProcedure, ds, param);
                    Write("PROCEDURE Executed Successfuly : PROC_MANUALRECON_DISPUTE");
                }

                catch (Exception ex)
                {
                    DAL.RollbackTransaction();
                    Write("Excetion in PROC_MANUALRECON_DISPUTE : " + ex.Message.ToString());
                    return null;
                }
            }
            return ds;
            Write("PROCEDURE Executed Successfully : PROC_MANUALRECONSTATUS");
        }
        //public DataSet GetTxnChildGrid(string PFinID, string CFinID, string amount, string Pan, string TxnDate, string RefNum, string TerminalId, string NetworkName)
        //{
        //    DataSet ds = new DataSet();
        //    string Query = "PROC_DISPUTE_FILTERCHILD";
        //    Write("PROCEDURE CALLED : PROC_DISPUTE_FILTERCHILD");

        //    if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
        //    {

        //        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //        try
        //        {
        //            OracleParameter[] param = new OracleParameter[11];
        //            param[0] = new OracleParameter("P_PFINID", PFinID);
        //            Write("P_PFINID : " + PFinID);
        //            param[1] = new OracleParameter("P_FINID", CFinID);
        //            Write("P_FINID : " + CFinID);
        //            param[2] = new OracleParameter("P_PAN", Pan);
        //            Write("P_PAN : " + Pan);
        //            param[3] = new OracleParameter("P_TXNDATE", TxnDate);
        //            Write("P_TXNDATE : " + TxnDate);
        //            param[4] = new OracleParameter("P_REFNUM", RefNum);
        //            Write("P_REFNUM : " + RefNum);
        //            param[5] = new OracleParameter("P_AMOUNT", amount);
        //            Write("P_AMOUNT : " + amount);
        //            param[6] = new OracleParameter("P_TERMINAL", TerminalId);
        //            Write("P_TERMINAL : " + TerminalId);
        //            param[7] = new OracleParameter("P_NETWORKNAME", NetworkName);
        //            Write("P_NETWORKNAME : " + NetworkName);
        //            param[8] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
        //            param[8].Size = 255;
        //            param[8].Direction = ParameterDirection.Output;
        //            param[9] = new OracleParameter("P_DETAILSOUT1", OracleType.Cursor, 6000);
        //            param[9].Size = 255;
        //            param[9].Direction = ParameterDirection.Output;
        //            param[10] = new OracleParameter("P_DETAILSOUT2", OracleType.Cursor, 5000);
        //            param[10].Size = 255;
        //            param[10].Direction = ParameterDirection.Output;
        //            Write("PROCEDURE Staretd to Execute PROC_DISPUTE_FILTERCHILD");
        //            DAL.ReturnDataSet(Query, CommandType.StoredProcedure, ds, param);
        //            Write("PROCEDURE Executed Successfuly : PROC_DISPUTE_FILTERCHILD");
        //        }

        //        catch (Exception ex)
        //        {
        //            DAL.RollbackTransaction();
        //            Write("Excetion in PROC_DISPUTE_FILTERCHILD : " + ex.Message.ToString());
        //            return null;
        //        }
        //    }
        //    return ds;
        //    Write("PROCEDURE Executed Successfully : PROC_DISPUTE_FILTERCHILD");

        //}

        public DataSet GetTxnChildGrid(string PFinID, string CFinID, string amount, string Pan, string TxnDate, string RefNum, string TerminalId, string NetworkName)
        {
            DataSet ds = new DataSet();
            string Query = "PROC_DISPUTE_FILTERCHILD";
            Write("PROCEDURE CALLED : PROC_DISPUTE_FILTERCHILD");

            if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
            {

                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    OracleParameter[] param = new OracleParameter[11];
                    param[0] = new OracleParameter("P_PFINID", PFinID);
                    Write("P_PFINID : " + PFinID);
                    param[1] = new OracleParameter("P_FINID", CFinID);
                    Write("P_FINID : " + CFinID);
                    param[2] = new OracleParameter("P_PAN", Pan);
                    Write("P_PAN : " + Pan);
                    param[3] = new OracleParameter("P_TXNDATE", TxnDate);
                    Write("P_TXNDATE : " + TxnDate);
                    param[4] = new OracleParameter("P_REFNUM", RefNum);
                    Write("P_REFNUM : " + RefNum);
                    param[5] = new OracleParameter("P_AMOUNT", amount);
                    Write("P_AMOUNT : " + amount);
                    param[6] = new OracleParameter("P_TERMINAL", TerminalId);
                    Write("P_TERMINAL : " + TerminalId);
                    param[7] = new OracleParameter("P_NETWORKNAME", NetworkName);
                    Write("P_NETWORKNAME : " + NetworkName);
                    param[8] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
                    param[8].Size = 255;
                    param[8].Direction = ParameterDirection.Output;
                    param[9] = new OracleParameter("P_DETAILSOUT1", OracleType.Cursor, 6000);
                    param[9].Size = 255;
                    param[9].Direction = ParameterDirection.Output;
                    param[10] = new OracleParameter("P_DETAILSOUT2", OracleType.Cursor, 5000);
                    param[10].Size = 255;
                    param[10].Direction = ParameterDirection.Output;
                    Write("PROCEDURE Staretd to Execute PROC_DISPUTE_FILTERCHILD");
                    DAL.ReturnDataSet(Query, CommandType.StoredProcedure, ds, param);
                    Write("PROCEDURE Executed Successfuly : PROC_DISPUTE_FILTERCHILD");
                }

                catch (Exception ex)
                {
                    DAL.RollbackTransaction();
                    Write("Excetion in PROC_DISPUTE_FILTERCHILD : " + ex.Message.ToString());
                    return null;
                }
            }
            return ds;
            Write("PROCEDURE Executed Successfully : PROC_DISPUTE_FILTERCHILD");

        }

        public void BindDisputeDownloadDetails(GridView gv, string TxnsUniqueID)
        {
            string Query;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "select TXN_UNIQUE_ID,FILENAME from RECON_CHARGEBACK WHERE  TXN_UNIQUE_ID='" + TxnsUniqueID + "' UNION select TXN_UNIQUE_ID,EJFILENAME from RECON_CHARGEBACK WHERE  TXN_UNIQUE_ID='" + TxnsUniqueID + "'";
                //Query = "select TXN_UNIQUE_ID,FILENAME from RECON_CHARGEBACK WHERE STATUS='W' and TXN_UNIQUE_ID='" + TxnsUniqueID + "' UNION select TXN_UNIQUE_ID,EJFILENAME from RECON_CHARGEBACK WHERE STATUS='W' and TXN_UNIQUE_ID='" + TxnsUniqueID + "'";
                DataTable dt = new DataTable();
                DAL.ReturnDataTable(Query, CommandType.Text, dt);

                if (dt.Rows.Count > 0)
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
        }

        public string ManipulateTransaction(string ProcessType, string SeqNo, string CHN, string RefNum, string TxnDate, string TraceNo, string TerminalID, string Remarks, out string outMsg)
        {
            outMsg = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {

                    OracleParameter[] param = new OracleParameter[12];
                    param[0] = new OracleParameter("P_PROCESSTYPE", ProcessType);
                    Write("ProcessType : " + ProcessType);
                    param[1] = new OracleParameter("P_SEQNO", SeqNo);
                    Write("SeqNo : " + SeqNo);
                    param[2] = new OracleParameter("P_CHN", CHN);
                    Write("CHN : " + CHN);
                    param[3] = new OracleParameter("P_REFNUM", RefNum);
                    Write("RefNum : " + RefNum);
                    param[4] = new OracleParameter("P_TXNDATE", TxnDate);
                    Write("TxnDate : " + TxnDate);
                    param[5] = new OracleParameter("P_TRACENO", TraceNo);
                    Write("TraceNo : " + TraceNo);
                    param[6] = new OracleParameter("P_TERMINALID", TerminalID);
                    Write("TerminalID : " + TerminalID);
                    param[7] = new OracleParameter("P_REMARKS", Remarks);
                    Write("Remarks : " + Remarks);
                    param[8] = new OracleParameter("P_USERNAME", HttpContext.Current.Session["UserName"].ToString());
                    Write("UserName : " + HttpContext.Current.Session["UserName"].ToString());
                    param[9] = new OracleParameter("P_USERMODE", HttpContext.Current.Session["MODE"].ToString());
                    Write("usermode : " + HttpContext.Current.Session["UserName"].ToString());
                    param[10] = new OracleParameter("P_FINID", HttpContext.Current.Session["FinId"].ToString());
                    Write("FinId : " + HttpContext.Current.Session["FinId"].ToString());
                    param[11] = new OracleParameter("OUTMSG", OracleType.VarChar, 500);
                    param[11].Direction = ParameterDirection.Output;
                    Write("Proc_ManualRecon_Engine is execution started ");
                    DAL.ExecuteDML("Proc_ManualRecon_Engine", CommandType.StoredProcedure, param);
                    Write("Proc_ManualRecon_Engine is execution Completed ");
                    outMsg = param[11].Value.ToString();
                    //Write("outMsg : " + outMsg);

                }
                catch (Exception ex)
                {
                    Write("Excetion in Proc_ManualRecon_Engine : " + ex.Message.ToString());
                    return null;
                }
            }
            return outMsg;

        }

        public string SendToAutorize(string FileName, string FilePath, string P_TXN_UNIQUE_ID, string USER_TYPE, string Reason,string EJFILEname)
        {
            string msg = "";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                OracleParameter[] param = new OracleParameter[16];
                param[0] = new OracleParameter("P_TXN_UNIQUE_ID", P_TXN_UNIQUE_ID);
                param[1] = new OracleParameter("P_branchname", "");
                param[2] = new OracleParameter("P_custname", "");
                param[3] = new OracleParameter("P_custmoble", "");
                param[4] = new OracleParameter("P_USER_NAME", HttpContext.Current.Session["UserName"].ToString());
                param[5] = new OracleParameter("P_USER_TYPE", USER_TYPE);
                param[6] = new OracleParameter("P_USER_MODE", HttpContext.Current.Session["Mode"].ToString());
                param[7] = new OracleParameter("P_REASON", Reason);
                param[8] = new OracleParameter("P_FILENAME", FileName);
                param[9] = new OracleParameter("P_FILEPATH", FilePath);
                param[10] = new OracleParameter("P_DISPENSED_AMOUNT", "");
                param[11] = new OracleParameter("P_terminalname", "");
                param[12] = new OracleParameter("P_bankname", "");
                param[13] = new OracleParameter("P_ENTITY", "");
                param[14] = new OracleParameter("P_EJFILENAME", EJFILEname); 
                param[15] = new OracleParameter("OutMsg", OracleType.VarChar, 5000);
                param[15].Direction = ParameterDirection.Output;
                DAL.ExecuteDML("Proc_Dispute_Management", CommandType.StoredProcedure, param);
                msg = param[15].Value.ToString();
                AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), "Dispute Process", "Dispute Process :" + USER_TYPE);
            }
            return msg;
        }

        public bool checkFileNameExists(string FileName, string TxnUniqueID)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            try
            {
                string Query = "SELECT NVL(count(1),0) FROM RECON_CHARGEBACK WHERE FIN_ID='F2' AND FILENAME='" + FileName + "' AND TXN_UNIQUE_ID='" + TxnUniqueID + "'";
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
        
        public void BindDisputeStatus2(DropDownList ddl, string FinId, string PageName)
        {
            Write(PageName + ":- BindDisputeStatus() in Dropdownlist Start...");
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem("All", "All"));
            ddl.Items.Add(new ListItem("Autorize", "A"));
            ddl.Items.Add(new ListItem("Pending", "P"));
            ddl.Items.Add(new ListItem("Rejected", "R"));
            ddl.Items.Add(new ListItem("Requested", "RE"));
            ddl.Items.Add(new ListItem("Acknowdgement", "AK"));
            ddl.Items.Add(new ListItem("Request Acknowledged", "RK"));
            ddl.Items.Add(new ListItem("Request Declined", "RD"));
            ddl.Items.Add(new ListItem("Request Charge-backed", "RC"));
            ddl.Items.Add(new ListItem("Settled", "SE"));
            ddl.Items.Add(new ListItem("Wait For Autorization", "W"));
            ddl.SelectedIndex = 0;
            Write(PageName + ":- BindDisputeStatus() in Dropdownlist Ended...");
        }


         public void BindDisputeStatus1(DropDownList ddl, string FinId, string PageName,string txntype)
        {

            // Write(PageName + ":- BindNetwork() in Dropdownlist Start...");
            ddl.Items.Clear();
            DataTable dt = new DataTable();
            string query = string.Empty;
            query = "select  * from RECON_DISPUTE_TXNTYPE WHERE TXN_TYPE='"+txntype+"'";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "DESCRIPTION";
            ddl.DataValueField = "STATUS";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("All", "All"));

        }


        //public string UpdateRefnum(string txnuniqueid, string Status, string refnum)
        //{
        //    string Msg = string.Empty;
        //    string Query = string.Empty;   
        //    if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
        //    {
        //        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //        try
        //        {
        //            DAL.BeginTransaction();
        //            Query = "UPDATE RECON_CHARGEBACK SET FTRENUM='" + refnum + "'  WHERE TXN_UNIQUE_ID='" + txnuniqueid + "'";
        //            DAL.ExecuteDML(Query, CommandType.Text);
        //            DAL.CommitTransaction();
        //            Query = "";
        //            Query = "UPDATE RECON_CHARGEBACK_TEMP SET FTRENUM='" + refnum + "'  WHERE TXN_UNIQUE_ID='" + txnuniqueid + "'";
        //            DAL.ExecuteDML(Query, CommandType.Text);
        //            DAL.CommitTransaction();
        //            Msg = "Refnum Updated Successfully";
        //        }
        //        catch (Exception Ex)
        //        {
        //            DAL.RollbackTransaction();
        //            return Ex.Message.ToString();
        //        }
        //    }            
        //    return Msg;
        //}

        public string UpdateRefnum(string txnuniqueid, string Status, string refnum)
        {
            string msg = "";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                OracleParameter[] param = new OracleParameter[3];
                param[0] = new OracleParameter("P_txnuniqueid", txnuniqueid);
                param[1] = new OracleParameter("P_FTRENUM", refnum);
                param[2] = new OracleParameter("OutMsg", OracleType.VarChar, 5000);
                param[2].Direction = ParameterDirection.Output;
                DAL.ExecuteDML("Proc_UPDATEFTREFNUM", CommandType.StoredProcedure, param);
                msg = "FTRENUM Updated Successfully";
                //AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), "Dispute Registered", "Customer Mobile No :" + TxnStatus + P_TXN_UNIQUE_ID);
            }
            return msg;
        }

        //public string Updatedisputeid(string txnuniqueid, string Status, string disputeid)
        //{
        //    string Msg = string.Empty;
        //    string Query = string.Empty;
        //    string Query1 = string.Empty;
        //    if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
        //    {
        //        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //        try
        //        {                   
        //            Query = "UPDATE RECON_CHARGEBACK SET ENS_DISPUTEID='" + disputeid + "'  WHERE TXN_UNIQUE_ID='" + txnuniqueid + "'";
        //            DAL.ExecuteDML(Query, CommandType.Text);

        //            Query1 = "UPDATE RECON_CHARGEBACK_TEMP SET ENS_DISPUTEID='" + disputeid + "'  WHERE TXN_UNIQUE_ID='" + txnuniqueid + "'";
        //            DAL.ExecuteDML(Query1, CommandType.Text); 
        //            Msg = "Refnum Updated Successfully";
        //        }
        //        catch (Exception Ex)
        //        {
        //            DAL.RollbackTransaction();
        //            return Ex.Message.ToString();
        //        }
        //    }
        //    return Msg;
        //}

        public string Updatedisputeid(string txnuniqueid, string Status, string disputeid)
        {
            string msg = "";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                OracleParameter[] param = new OracleParameter[3];
                param[0] = new OracleParameter("P_txnuniqueid", txnuniqueid);
                param[1] = new OracleParameter("P_disputeid", disputeid);
                param[2] = new OracleParameter("OutMsg", OracleType.VarChar, 5000);
                param[2].Direction = ParameterDirection.Output;
                DAL.ExecuteDML("Proc_UPDATEDISPUTEID", CommandType.StoredProcedure, param);
                msg = "Dispute Id Updated Successfully";
                //AuditTrail(HttpContext.Current.Session["FinID"].ToString(), HttpContext.Current.Session["UserId"].ToString(), HttpContext.Current.Session["UserGroup"].ToString(), "Dispute Registered", "Customer Mobile No :" + TxnStatus + P_TXN_UNIQUE_ID);
            }
            return msg;
        }
    }
}








