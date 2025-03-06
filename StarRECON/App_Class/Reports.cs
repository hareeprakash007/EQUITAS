using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Data;
using Recon_Common;
using ReconDAL;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Web;
using System.IO;
using Microsoft.Reporting.WebForms;
using System.Data.SqlClient;
using System.Data.OracleClient;
using InfoSoftGlobal;
using System.Text;

namespace Recon_Reports
{
    sealed public class Reports : ActivityLog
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
        #region Constructor
        public Reports()
        {
            ErrorMsg = string.Empty;
            TransactionPresentAbsent = string.Empty;
            TerminalId = string.Empty;
            MerchantId = string.Empty;
            Branch = string.Empty;
            TransactionResponse = string.Empty;
        }
        #endregion
        string Query = string.Empty;
        public void BindReportList(string ReportGroupId, DropDownList ddlReportList, string PageName)
        {
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable("SELECT REPORT_ID,REPORT_NAME FROM RECON_REPORTS_LIST WHERE REPORT_STATUS='E' AND REPORT_GROUP_ID='" + ReportGroupId + "'", CommandType.Text, dt);

            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable("SELECT REPORT_ID,REPORT_NAME FROM RECON_REPORTS_LIST WHERE REPORT_STATUS='E' AND REPORT_GROUP_ID='" + ReportGroupId + "'", CommandType.Text, dt);
            }
            // Write(PageName + ":- BindReportList() in DropDownList Start...");
            ddlReportList.DataSource = dt;
            ddlReportList.DataTextField = "REPORT_NAME";
            ddlReportList.DataValueField = "REPORT_ID";
            ddlReportList.DataBind();
            ddlReportList.Items.Insert(0, new ListItem("Select Report", "0"));
            // Write(PageName + "Calling BindReportList() Ended..............");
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
        public List<string> TerDetails(string UserGroup, string UserID)
        {
            string query = string.Empty;
            List<string> Lst = new List<string>();
            string BranchID = "";
            //  Write(PageName + ":- BindTerminalId() in CheckBoxList Start...");
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Qry = "SELECT BIC FROM RECON_USER_BRANCH_DETAILS  A INNER JOIN RECON_USER_INFORMATION B  ON A.USER_ID=B.USER_ID WHERE B.USER_ID='" + UserID + "'";
            BranchID = DAL.ReturnScalar(Qry, CommandType.Text);
            DataTable dt = new DataTable();
            if (BranchID != "")
            {
                if (HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == string.Empty)
                    query = "SELECT  TERMINAL_ID ,  TERMINAL_NAME FROM RECON_CONFIG_TERMINAL WHERE BRANCH_ID IN ('" + BranchID.Trim().Replace(",", "','") + "') AND DELETE_STATUS IS NULL";
                else
                    query = "SELECT  TERMINAL_ID ,  TERMINAL_NAME FROM RECON_CONFIG_TERMINAL WHERE BRANCH_ID IN ('" + BranchID.Trim().Replace(",", "','") + "') AND DELETE_STATUS IS NULL";
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    //OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(query, CommandType.Text, dt);
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DALs = new SqlDAL(HttpContext.Current.Session);
                    DALs.ReturnDataTable(query, CommandType.Text, dt);
                }
            }

            for (int i = 0; i < dt.Rows.Count; i++)
            {

                Lst.Add(dt.Rows[i]["TERMINAL_ID"].ToString());
            }
            return Lst;

        }
        public DataSet UserSessionReport()
        {
            DataSet dt = new DataSet();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string query = "select A.User_name,B.Group_Name,C.User_Login_Time,C.User_Logout_Time from recon_user_information A,recon_group_information B,recon_user_log_information c where a.user_id=c.user_id";
                DAL.ReturnDataSet(query, CommandType.Text, dt);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string query = "select A.User_name,B.Group_Name,C.User_Login_Time,C.User_Logout_Time from recon_user_information A,recon_group_information B,recon_user_log_information c where a.user_id=c.user_id";
                DAL.ReturnDataSet(query, CommandType.Text, dt);
            }
            return dt;
        }
        public DataTable GetControlsId(string ReportId)
        {
            string Qry = string.Empty;
            DataTable dt = new DataTable();
            Qry = "Select C.PARAM_ID,C.PARAM_CONTROL_ID,B.CONTROL_CAPTION,B.CONTROL_AVAILABILITY FROM RECON_REPORTS_LIST A INNER JOIN RECON_REPORTS_CONTROLS B ON A.REPORT_ID=B.REPORT_ID INNER JOIN RECON_REPORTS_PARAMETER C ON C.PARAM_ID=B.CONTROL_ID AND A.REPORT_ID='" + ReportId + "'";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }

            return dt;
        }
        public DataSet UserActivity()
        {
            DataSet dt = new DataSet();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string query = "select A.User_name,B.Group_Name,C.User_Activity_Date,C.User_Activity_Time,c.Screen_Name,c.User_Activity from recon_user_information A,recon_group_information B,RECON_AUDIT_TRAIL c where a.user_id=c.user_id and a.user_group=c.user_group";
                DAL.ReturnDataSet(query, CommandType.Text, dt);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string query = "select A.User_name,B.Group_Name,C.User_Activity_Date,C.User_Activity_Time,c.Screen_Name,c.User_Activity from recon_user_information A,recon_group_information B,RECON_AUDIT_TRAIL c where a.user_id=c.user_id and a.user_group=c.user_group";
                DAL.ReturnDataSet(query, CommandType.Text, dt);
            }
            return dt;
        }
        //bind report for text filter
        public DataTable BindTextFilter(string FinId, string PageName)
        {
            DataTable dt = new DataTable();
            String Qry = String.Empty;
            //  Write(PageName + ":- BindTextFilter() in Datatable Started...");
            Qry = "SELECT FIELD_NAME,TBL_FIELD FROM RECON_LOOKUP_REPORT_TXT_FILTER WHERE IS_ACTIVE='E'";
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
            // Write(PageName + ":- BindTextFilter() Query=" + Qry);
            //  Write(PageName + ":- BindTextFilter() in Datatable Completed...");
            return dt;
        }

        public void BindExtractionReport(string ddlFinId, string FinId, string SettlementFromDate, string SettlementToDate, string TransactionFromDate, string TransactionToDate, string EntityName)
        {
            String Qry = String.Empty;
            String VQry = String.Empty;

            if (HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == null)
                //VQry = " WHERE a.FIN_ID in (select fin_id from recon_financial where PFin_id='" + FinId + "' or Fin_id='" + FinId + "')";
                //VQry = " WHERE a.FIN_ID in (select fin_id from recon_financial where Fin_id='F1' or Fin_id='" + ddlFinId + "')";
                VQry = " WHERE B.FIN_ID in (select fin_id from recon_financial where Fin_id in ('" + FinId + "','" + ddlFinId + "'))";
            else
                VQry = " WHERE b.FIN_ID='" + ddlFinId + "'";

            if (TransactionFromDate != "")
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                    VQry = VQry + " AND trim(A.EXTRACTDATE) between '" + TransactionFromDate.ToUpper() + "' and '" + TransactionToDate.ToUpper() + "'";
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")

                    VQry = VQry + " AND  EXTRACTDATE BETWEEN '" + Convert.ToDateTime(TransactionFromDate.Trim()).ToString("dd-MMM-yyyy") + "' and '" + Convert.ToDateTime(TransactionToDate.Trim()).ToString("dd-MMM-yyyy") + "'";

            if (SettlementFromDate != "")
                VQry = VQry + " AND a.FDATE between '" + SettlementFromDate.ToUpper() + "' AND '" + SettlementToDate.ToUpper() + "'";

            if (EntityName == "1")
            {
                VQry = VQry + "and (a.ENTITY_ID IN ('E1','E2','E8')";
            }
            else if (EntityName != "0" && EntityName != "1")
            {
                VQry = VQry + "and (a.ENTITY_ID='" + EntityName + "')";
            }

            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                if (HttpContext.Current.Session["PFinId"].ToString() == null || HttpContext.Current.Session["PFinId"].ToString() == string.Empty)
                {
                    Qry = "SELECT A.FIN_ID,b.ENTITY_ID,FNAME,TO_CHAR(Fdate,'DD/MM/YYYY') AS Fdate,TO_CHAR(Extractdate,'DD/MM/YYYY') AS Extractdate,TOTAL_REC_COUNT, EXTRACT_REC_COUNT,REJECT_REC_COUNT, A.STATUS,B.ENTITY_NAME,A.USER_NAME FROM RECON_EXTRACTINFO A INNER JOIN RECON_ENTITY B ON A.ENTITY_ID=B.ENTITY_ID ";
                    Qry = Qry + VQry;
                }
                else
                {
                    Qry = "SELECT A.FIN_ID,b.ENTITY_ID,FNAME,TO_CHAR(Fdate,'DD/MM/YYYY') AS Fdate,TO_CHAR(Extractdate,'DD/MM/YYYY') AS Extractdate,TOTAL_REC_COUNT, EXTRACT_REC_COUNT,REJECT_REC_COUNT, A.STATUS,B.ENTITY_NAME,A.USER_NAME FROM RECON_EXTRACTINFO A INNER JOIN RECON_ENTITY B ON A.ENTITY_ID=B.ENTITY_ID ";
                    Qry = Qry + VQry;
                }
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                if (HttpContext.Current.Session["PFinId"].ToString() == null || HttpContext.Current.Session["PFinId"].ToString() == string.Empty)
                {
                    Qry = "SELECT A.FIN_ID,b.ENTITY_ID,FNAME, CONVERT(DATE,FDATE,103) FDATE, CONVERT(DATE,EXTRACTDATE,103) EXTRACTDATE,TOTAL_REC_COUNT, EXTRACT_REC_COUNT,REJECT_REC_COUNT, A.STATUS,B.ENTITY_NAME,A.USER_NAME FROM RECON_EXTRACTINFO A INNER JOIN RECON_ENTITY B ON A.ENTITY_ID=B.ENTITY_ID ";
                    Qry = Qry + VQry;
                }
                else
                {
                    Qry = "SELECT A.FIN_ID,b.ENTITY_ID,FNAME, CONVERT(DATE,FDATE,103) FDATE, CONVERT(DATE,EXTRACTDATE,103) EXTRACTDATE,TOTAL_REC_COUNT, EXTRACT_REC_COUNT,REJECT_REC_COUNT, A.STATUS,B.ENTITY_NAME,A.USER_NAME FROM RECON_EXTRACTINFO A INNER JOIN RECON_ENTITY B ON A.ENTITY_ID=B.ENTITY_ID AND A.FIN_ID=B.FIN_ID ";
                    Qry = Qry + VQry;
                }
            }
            HttpContext.Current.Session["InlineReport"] = Qry;
        }
        public void BindAuditTrialReport(string ddlFinId, string FinId, string SettlementFromDate, string SettlementToDate)
        {
            String Qry = String.Empty;
            String VQry = String.Empty;
            if (HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == null)
            {
                if (SettlementFromDate != "" && SettlementToDate != "")
                {
                    VQry = " WHERE (A.USER_ACTIVITY_DATE BETWEEN '" + SettlementFromDate.ToUpper() + "' AND '" + SettlementToDate.ToUpper() + "' and A.FIN_ID='" + FinId + "')";
                }
                else
                {
                    VQry = " WHERE (A.FIN_ID='" + FinId + "')";
                }
            }
            else
            {
                if (SettlementFromDate != "" && SettlementToDate != "")
                {
                    VQry = " WHERE (A.USER_ACTIVITY_DATE BETWEEN '" + SettlementFromDate.ToUpper() + "' AND '" + SettlementToDate.ToUpper() + "' and A.FIN_ID='" + ddlFinId + "')";
                }
                else
                {
                    VQry = " WHERE (A.FIN_ID='" + ddlFinId + "')";
                }
            }
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                if (HttpContext.Current.Session["PFinId"].ToString() == null || HttpContext.Current.Session["PFinId"].ToString() == "")
                {
                    Qry = "SELECT A.FIN_ID,A.USER_ID AS USER_NAME,A.USER_ACTIVITY_DATE,A.USER_ACTIVITY_TIME,C.GROUP_NAME,A.SCREEN_NAME,A.USER_ACTIVITY FROM ";
                    Qry = Qry + " RECON_AUDIT_TRAIL A INNER JOIN RECON_GROUP_INFORMATION C ON A.FIN_ID=C.FIN_ID AND A.USER_GROUP=C.GROUP_ID ";
                    Qry = Qry + VQry;
                }
                else
                {
                    Qry = "SELECT A.FIN_ID,A.USER_ID AS USER_NAME,A.USER_ACTIVITY_DATE,A.USER_ACTIVITY_TIME,C.GROUP_NAME,A.SCREEN_NAME,A.USER_ACTIVITY FROM ";
                    Qry = Qry + " RECON_AUDIT_TRAIL A INNER JOIN RECON_GROUP_INFORMATION C ON A.FIN_ID=C.FIN_ID AND A.USER_GROUP=C.GROUP_ID ";
                    Qry = Qry + VQry;
                }
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                if (HttpContext.Current.Session["PFinId"].ToString() == null || HttpContext.Current.Session["PFinId"].ToString() == "")
                {
                    Qry = "SELECT A.FIN_ID,B.USER_NAME,A.USER_ACTIVITY_DATE,A.USER_ACTIVITY_TIME,C.GROUP_NAME,A.SCREEN_NAME,A.USER_ACTIVITY FROM ";
                    Qry = Qry + " RECON_AUDIT_TRAIL(NOLOCK) A INNER JOIN RECON_USER_INFORMATION(NOLOCK) B ON A.USER_ID=B.USER_ID AND A.USER_GROUP=B.USER_GROUP ";
                    Qry = Qry + "INNER JOIN RECON_GROUP_INFORMATION(NOLOCK) C ON B.USER_GROUP=C.GROUP_ID AND A.FIN_ID=C.FIN_ID AND A.USER_GROUP=C.GROUP_ID ";
                    Qry = Qry + VQry;
                }
                else
                {
                    Qry = "SELECT A.FIN_ID,B.USER_NAME,A.USER_ACTIVITY_DATE,A.USER_ACTIVITY_TIME,C.GROUP_NAME,A.SCREEN_NAME,A.USER_ACTIVITY FROM ";
                    Qry = Qry + " RECON_AUDIT_TRAIL(NOLOCK) A INNER JOIN RECON_USER_INFORMATION(NOLOCK) B ON A.USER_ID=B.USER_ID AND A.USER_GROUP=B.USER_GROUP ";
                    Qry = Qry + "INNER JOIN RECON_GROUP_INFORMATION(NOLOCK) C ON B.USER_GROUP=C.GROUP_ID AND A.FIN_ID=C.FIN_ID AND A.USER_GROUP=C.GROUP_ID ";
                    Qry = Qry + VQry;
                }
            }
            HttpContext.Current.Session["InlineReport"] = Qry;
        }
        public void BindUploadReport(string ddlFinId, string FinId, string SettlementFromDate, string SettlementToDate, string TransactionFromDate, string TransactionToDate, string EntityName)
        {
            String Qry = String.Empty;
            String VQry = String.Empty;
            if (HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == null)
                //VQry = " WHERE a.FIN_ID in (select fin_id from recon_financial where PFin_id='" + FinId + "' or Fin_id='" + FinId + "')";
                VQry = " WHERE B.FIN_ID in (select fin_id from recon_financial where Fin_id in ('" + FinId + "', '" + ddlFinId + "'))";
            else
                VQry = " WHERE B.FIN_ID= (SELECT DISTINCT(FIN_ID) FROM RECON_ENTITY WHERE FIN_ID ='" + ddlFinId + "')";

            if (TransactionFromDate != "")
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                    VQry = VQry + " AND trim(A.UPLOADDATE) between '" + TransactionFromDate.ToUpper() + "' and '" + TransactionToDate.ToUpper() + "'";
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                    VQry = VQry + " AND  UPLOADDATE BETWEEN '" + Convert.ToDateTime(TransactionFromDate.Trim()).ToString("dd-MMM-yyyy") + "' and '" + Convert.ToDateTime(TransactionToDate.Trim()).ToString("dd-MMM-yyyy") + "'";

            if (SettlementFromDate != "")
                VQry = VQry + " AND a.FDATE between '" + SettlementFromDate.ToUpper() + "' AND '" + SettlementToDate.ToUpper() + "'";

            if (EntityName != "0")
                VQry = VQry + "and (a.ENTITY_ID='" + EntityName + "')";

            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                if (HttpContext.Current.Session["PFinId"].ToString() == null || HttpContext.Current.Session["PFinId"].ToString() == "")
                {
                    Qry = "SELECT A.FIN_ID,b.ENTITY_ID, FNAME,TO_CHAR(Fdate,'DD/MM/YYYY') AS Fdate,TO_CHAR(UPLOADDATE,'DD/MM/YYYY') AS UPLOADDATE,TOTAL_REC_COUNT, UPLOAD_REC_COUNT,REJECT_REC_COUNT, A.STATUS,B.ENTITY_NAME,A.USER_NAME FROM RECON_UPLOADINFO A INNER JOIN RECON_ENTITY B ON A.ENTITY_ID=B.ENTITY_ID";
                    Qry = Qry + VQry;
                }
                else
                {
                    Qry = "SELECT A.FIN_ID,b.ENTITY_ID, FNAME,TO_CHAR(Fdate,'DD/MM/YYYY') AS Fdate,TO_CHAR(UPLOADDATE,'DD/MM/YYYY') AS UPLOADDATE,TOTAL_REC_COUNT, UPLOAD_REC_COUNT,REJECT_REC_COUNT, A.STATUS,B.ENTITY_NAME,A.USER_NAME FROM RECON_UPLOADINFO A INNER JOIN RECON_ENTITY B ON A.ENTITY_ID=B.ENTITY_ID";
                    Qry = Qry + VQry;
                }
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                if (HttpContext.Current.Session["PFinId"].ToString() == null || HttpContext.Current.Session["PFinId"].ToString() == "")
                {
                    Qry = "SELECT A.FIN_ID,b.ENTITY_ID, FNAME,CONVERT(DATE,FDATE,103) FDATE,CONVERT(DATE,UPLOADDATE,103) UPLOADDATE,TOTAL_REC_COUNT, UPLOAD_REC_COUNT,UPLOAD_SUM_AMOUNT,PUPLOAD_REC_COUNT,DUP_REC_COUNT,EXCEP_REC_COUNT,RVSL_REC_COUNT,REJECT_REC_COUNT, A.STATUS,B.ENTITY_NAME,A.USER_NAME FROM RECON_UPLOADINFO A INNER JOIN RECON_ENTITY B ON A.ENTITY_ID=B.ENTITY_ID AND A.FIN_ID=B.FIN_ID ";
                    Qry = Qry + VQry;
                }
                else
                {
                    Qry = "SELECT A.FIN_ID,b.ENTITY_ID, FNAME, CONVERT(DATE,FDATE,103) FDATE,CONVERT(DATE,UPLOADDATE,103) UPLOADDATE,TOTAL_REC_COUNT, UPLOAD_REC_COUNT,UPLOAD_SUM_AMOUNT,PUPLOAD_REC_COUNT,DUP_REC_COUNT,EXCEP_REC_COUNT,RVSL_REC_COUNT,REJECT_REC_COUNT, A.STATUS,B.ENTITY_NAME,A.USER_NAME FROM RECON_UPLOADINFO A INNER JOIN RECON_ENTITY B ON A.ENTITY_ID=B.ENTITY_ID AND A.FIN_ID=B.FIN_ID ";
                    Qry = Qry + VQry;
                }
            }
            HttpContext.Current.Session["InlineReport"] = Qry;
        }

        public void BindSettlementProcessReport(string SFinId, string FinId, string SettlementFromDate, string SettlementToDate)
        {
            String Qry = String.Empty;
            String VQry = String.Empty;
            if (HttpContext.Current.Session["PFinId"].ToString() == null)
                VQry = " WHERE FIN_ID='" + FinId + "'";
            else
                VQry = " WHERE BANK_NAME=(SELECT FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + SFinId + "')";
            if (SettlementFromDate != null)
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                    VQry = VQry + " AND TRIM(TXN_SETTLED_DATE) between '" + SettlementFromDate.ToUpper() + "' and '" + SettlementToDate.ToUpper() + "'";
            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                VQry = VQry + " AND TXN_SETTLED_DATE between '" + SettlementFromDate.ToUpper() + "' and '" + SettlementToDate.ToUpper() + "'";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                Qry = "SELECT TXN_SETTLED_DATE,BANK_NAME,TXN_TYPE,MBANK_NAME,PROCESS_CODE,TXN_COUNT,TXN_AMOUNT,DEVICE_TYPE FROM RECON_SETTLEMENT " + VQry;
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                Qry = "SELECT TXN_SETTLED_DATE,BANK_NAME,TXN_TYPE,MBANK_NAME,PROCESS_CODE,TXN_COUNT,TXN_AMOUNT,DEVICE_TYPE FROM RECON_SETTLEMENT " + VQry;
            HttpContext.Current.Session["InlineReport"] = Qry;
        }

        public void RenderReport(string ReportId, string PageName)
        {
            try
            {
                //Get Logo Name
                Write(PageName + ":- RenderReport() in Datatable Started...");
                string LogoName = GetXMLNodeValue("XMLRecon.xml", "BANKLOGO/" + HttpContext.Current.Session["FinName"].ToString());
                Write(PageName + ":- RenderReport() LogoName=" + LogoName);
                DataSet DS = new DataSet();
                if (LogoName == "-1")
                {
                    ErrorMsg = "Logo file name not found";
                    return;
                }
                ReportLogoPath = HttpContext.Current.Server.MapPath(@"Images\") + LogoName;
                HttpContext.Current.Session["ReportLogoPath"] = ReportLogoPath;
                //Check File Exists
                if (!File.Exists(ReportLogoPath))
                {
                    ErrorMsg = "Logo file not found in images folder";
                    return;
                }

                DataTable dtReport = new DataTable();
                Query = "SELECT REPORT_NAME,REPORT_TYPE,REPORT_FILENAME,REPORT_SELECT_FIELDS,REPORT_DATASET,REPORT_DB_OBJECT_NAME,REPORT_DB_OBJECT_TYPE,REPORT_DB_OBJECT_PARAM FROM RECON_REPORTS_LIST WHERE REPORT_ID='" + ReportId + "' AND REPORT_STATUS='E'";
                if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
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
                        //Check Report File Exists or not
                        if (!File.Exists(HttpContext.Current.Server.MapPath(@"Report\") + ReportFileName))
                        {
                            ErrorMsg = "Report file not found ";
                            return;
                        }
                        Write(PageName + ":- RenderReport() Query=" + Query);
                        HttpContext.Current.Session["ReportName"] = ReportName;
                        HttpContext.Current.Session["ReportFileName"] = ReportFileName;
                        HttpContext.Current.Session["DataSetName"] = DataSetName;
                        HttpContext.Current.Session["ReportDBObjectType"] = ReportDBObjectType;
                        HttpContext.Current.Session["ReportType"] = ReportType;
                        if (ReportDBObjectType == "P" || ReportDBObjectType == "D")
                        {
                            HttpContext.Current.Session["ProcQry"] = ReportDBObjectName;
                            HttpContext.Current.Session["ProcParam"] = RptParamFormation(ReportDBObjectParam);
                        }
                        else if (ReportDBObjectType == "V")
                        {
                            string[] FieldSplit = ReportDBObjectParam.Split('|');
                            string WhereQry = string.Empty;
                            foreach (string SepFields in FieldSplit)
                            {
                                string Fields = SepFields;
                                if (Fields.Contains("@FinId") && HttpContext.Current.Session["FinId"].ToString() != "") Fields = Fields.Replace("@FinId", "'" + HttpContext.Current.Session["FinId"].ToString() + "'");
                                if (Fields.Contains("@SettlementFromDate") && @SettlementFromDate != "") Fields = Fields.Replace("@SettlementFromDate", "'" + @SettlementFromDate + "'");
                                if (Fields.Contains("@SettlementToDate") && @SettlementToDate != "") Fields = Fields.Replace("@SettlementToDate", "'" + @SettlementToDate + "'");
                                if (Fields.Contains("@TransactionFromDate") && @TransactionFromDate != "") Fields = Fields.Replace("@TransactionFromDate", "'" + @TransactionFromDate + "'");
                                if (Fields.Contains("@TransactionToDate") && @TransactionToDate != "") Fields = Fields.Replace("@TransactionToDate", "'" + @TransactionToDate + "'");
                                if (Fields.Contains("@Pan") && @Pan != "") Fields = Fields.Replace("@Pan", "'" + @Pan + "'");
                                if (Fields.Contains("@RefNum") && @RefNum != "") Fields = Fields.Replace("@RefNum", "'" + @RefNum + "'");
                                if (Fields.Contains("@Amount") && @Amount != "") Fields = Fields.Replace("@Amount", "'" + @Amount + "'");
                                if (Fields.Contains("@NetworkName") && @NetworkName != null && @NetworkName != "") Fields = Fields.Replace("@NetworkName", "'" + @NetworkName + "'");
                                if (Fields.Contains("@TransactionType") && @TransactionType != "") Fields = Fields.Replace("@TransactionType", "'" + @TransactionType + "'");
                                if (Fields.Contains("@TransactionNature") && @TransactionNature != "") Fields = Fields.Replace("@TransactionNature", "'" + @TransactionNature + "'");
                                if (Fields.Contains("@ReconType") && @ReconType != "") Fields = Fields.Replace("@ReconType", "'" + @ReconType + "'");
                                if (Fields.Contains("@DeviceType") && @DeviceType != "") Fields = Fields.Replace("@DeviceType", "'" + @DeviceType + "'");
                                if (Fields.Contains("@FileType") && @FileType != "") Fields = Fields.Replace("@FileType", "'" + @FileType + "'");
                                if (Fields.Contains("@TerminalId") && @TerminalId != "") Fields = Fields.Replace("@TerminalId", "'" + @TerminalId + "'");
                                if (Fields.Contains("@MerchantCategory") && @MerchantCategory != "") Fields = Fields.Replace("@MerchantCategory", "'" + @MerchantCategory + "'");
                                if (Fields.Contains("@MerchantName") && @MerchantName != "") Fields = Fields.Replace("@MerchantName", "'" + @MerchantName + "'");
                                if (Fields.Contains("@PosId") && @PosId != "") Fields = Fields.Replace("@PosId", "'" + @PosId + "'");
                                if (Fields.Contains("@CurrencyCode") && @CurrencyCode != "") Fields = Fields.Replace("@CurrencyCode", "'" + @CurrencyCode + "'");
                                if (Fields.Contains("@DisputeStatus") && @DisputeStatus != "") Fields = Fields.Replace("@DisputeStatus", "'" + @DisputeStatus + "'");
                                if (Fields.Contains("@ReasonCode") && @ReasonCode != "") Fields = Fields.Replace("@ReasonCode", "'" + @ReasonCode + "'");
                                if (Fields.Contains("@ResponseCode") && @ResponseCode != "") Fields = Fields.Replace("@ResponseCode", "'" + @ResponseCode + "'");
                                if (Fields.Contains("@CardType") && @CardType != "") Fields = Fields.Replace("@CardType", "'" + @CardType + "'");
                                if (Fields.Contains("@ReportGroup") && @ReportGroup != "") Fields = Fields.Replace("@ReportGroup", "'" + @ReportGroup + "'");
                                if (Fields.Contains("@DomInt") && @DomInt != "") Fields = Fields.Replace("@DomInt", "'" + @DomInt + "'");
                                if (Fields.Contains("@Bin") && @Bin != "") Fields = Fields.Replace("@Bin", "'" + @Bin + "'");
                                if (Fields.Contains("@Agent") && @Agent != "0") Fields = Fields.Replace("@Agent", "'" + @Agent + "'");
                                if (Fields.Contains("@ATMType") && @ATMType != "0") Fields = Fields.Replace("@AtmType", "'" + @ATMType + "'");
                                if (WhereQry != "")
                                    WhereQry = WhereQry + (Fields.Contains("@") ? " " : " AND " + Fields);
                                else
                                    WhereQry = (Fields.Contains("@") ? "" : Fields);
                            }
                            string Qry = "SELECT " + ReportSelectFields + " FROM " + ReportDBObjectName + (WhereQry == "" ? "" : " WHERE " + WhereQry);
                            HttpContext.Current.Session["ViewQry"] = Qry;
                        }
                        else
                        {
                            DAL.ReturnDataSet(HttpContext.Current.Session["InlineReport"].ToString(), CommandType.Text, DS);
                        }
                    }
                }
                #region oracle
                else if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Query, CommandType.Text, dtReport);
                    Write(PageName + ":- RenderReport() Query=" + Query);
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
                            ErrorMsg = "Report file not found ";
                            return;
                        }

                        Write(PageName + ":- RenderReport() Query=" + Query);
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
                        else if (ReportDBObjectType == "V")
                        {
                            string[] FieldSplit = ReportDBObjectParam.Split('|');
                            string WhereQry = string.Empty;

                            foreach (string SepFields in FieldSplit)
                            {
                                string Fields = SepFields;
                                if (Fields.Contains("P_FinId") && HttpContext.Current.Session["FinId"].ToString() != "") Fields = Fields.Replace("P_FinId", "'" + HttpContext.Current.Session["FinId"].ToString() + "'");
                                if (Fields.Contains("P_SettlementFromDate") && P_SettlementFromDate != "") Fields = Fields.Replace("P_SettlementFromDate", "'" + P_SettlementFromDate + "'");
                                if (Fields.Contains("P_SettlementToDate") && P_SettlementToDate != "") Fields = Fields.Replace("P_SettlementToDate", "'" + P_SettlementToDate + "'");
                                if (Fields.Contains("P_TransactionFromDate") && P_TransactionFromDate != "") Fields = Fields.Replace("P_TransactionFromDate", "'" + P_TransactionFromDate + "'");
                                if (Fields.Contains("P_TransactionToDate") && P_TransactionToDate != "") Fields = Fields.Replace("P_TransactionToDate", "'" + P_TransactionToDate + "'");
                                if (Fields.Contains("P_Pan") && P_Pan != "") Fields = Fields.Replace("P_Pan", "'" + P_Pan + "'");
                                if (Fields.Contains("P_RefNum") && P_RefNum != "") Fields = Fields.Replace("P_RefNum", "'" + P_RefNum + "'");
                                if (Fields.Contains("P_Amount") && P_Amount != "") Fields = Fields.Replace("P_Amount", "'" + P_Amount + "'");
                                if (Fields.Contains("P_NetworkName") && P_NetworkName != null && P_NetworkName != "") Fields = Fields.Replace("P_NetworkName", "'" + P_NetworkName + "'");
                                if (Fields.Contains("P_TransactionType") && P_TransactionType != "") Fields = Fields.Replace("P_TransactionType", "'" + P_TransactionType + "'");
                                if (Fields.Contains("P_TransactionNature") && P_TransactionNature != "") Fields = Fields.Replace("P_TransactionNature", "'" + P_TransactionNature + "'");
                                if (Fields.Contains("P_ReconType") && P_ReconType != "") Fields = Fields.Replace("P_ReconType", "'" + P_ReconType + "'");
                                if (Fields.Contains("P_DeviceType") && P_DeviceType != "") Fields = Fields.Replace("P_DeviceType", "'" + P_DeviceType + "'");
                                if (Fields.Contains("P_FileType") && P_FileType != "") Fields = Fields.Replace("P_FileType", "'" + P_FileType + "'");
                                if (Fields.Contains("P_TerminalId") && P_TerminalId != "") Fields = Fields.Replace("P_TerminalId", "'" + P_TerminalId + "'");
                                if (Fields.Contains("P_MerchantCategory") && P_MerchantCategory != "") Fields = Fields.Replace("P_MerchantCategory", "'" + P_MerchantCategory + "'");
                                if (Fields.Contains("P_MerchantName") && P_MerchantName != "") Fields = Fields.Replace("P_MerchantName", "'" + P_MerchantName + "'");
                                if (Fields.Contains("P_PosId") && P_PosId != "") Fields = Fields.Replace("P_PosId", "'" + P_PosId + "'");
                                if (Fields.Contains("P_CurrencyCode") && P_CurrencyCode != "") Fields = Fields.Replace("P_CurrencyCode", "'" + P_CurrencyCode + "'");
                                if (Fields.Contains("P_DisputeStatus") && P_DisputeStatus != "") Fields = Fields.Replace("P_DisputeStatus", "'" + P_DisputeStatus + "'");
                                if (Fields.Contains("P_ReasonCode") && P_ReasonCode != "") Fields = Fields.Replace("P_ReasonCode", "'" + P_ReasonCode + "'");
                                if (Fields.Contains("P_ResponseCode") && P_ResponseCode != "") Fields = Fields.Replace("P_ResponseCode", "'" + P_ResponseCode + "'");

                                if (Fields.Contains("P_CardType") && P_CardType != "") Fields = Fields.Replace("P_CardType", "'" + P_CardType + "'");
                                if (Fields.Contains("P_ReportGroup") && P_ReportGroup != "") Fields = Fields.Replace("P_ReportGroup", "'" + P_ReportGroup + "'");
                                if (Fields.Contains("P_DomInt") && P_DomInt != "") Fields = Fields.Replace("P_DomInt", "'" + P_DomInt + "'");
                                if (Fields.Contains("P_Bin") && P_Bin != "") Fields = Fields.Replace("P_Bin", "'" + P_Bin + "'");
                                if (Fields.Contains("P_Agent") && P_Agent != "0") Fields = Fields.Replace("P_Agent", "'" + P_Agent + "'");
                                if (Fields.Contains("P_ATMType") && P_Agent != "0") Fields = Fields.Replace("P_ATMType", "'" + P_ATMType + "'");

                                //---------------------------------------




                                if (WhereQry != "")
                                {
                                    WhereQry = WhereQry + (Fields.Contains("P_") ? " " : " AND " + Fields);
                                    HttpContext.Current.Session["WhereQry"] = WhereQry;
                                }
                                else
                                {
                                    WhereQry = (Fields.Contains("P_") ? "" : Fields);
                                    HttpContext.Current.Session["WhereQry"] = WhereQry;
                                }
                            }
                            //string Qry ="SELECT " + ReportSelectFields + " FROM " + ReportDBObjectName + (WhereQry == "" ? "" : " WHERE " + WhereQry);
                            DAL.ReturnDataSet("SELECT " + ReportSelectFields + " FROM " + ReportDBObjectName + (WhereQry == "" ? "" : " WHERE " + WhereQry), CommandType.Text, DS);
                            //HttpContext.Current.Session["DataSetQry"] = Qry;
                            //HttpContext.Current.Session["ViewQry"] = Qry;

                            string Qry = "SELECT " + ReportSelectFields + " FROM " + ReportDBObjectName + (WhereQry == "" ? "" : " WHERE " + WhereQry);
                            HttpContext.Current.Session["ViewQry"] = Qry;
                        }
                        else
                        {
                            DAL.ReturnDataSet(HttpContext.Current.Session["InlineReport"].ToString(), CommandType.Text, DS);
                        }
                    }

                }
                #endregion
            }
            catch (Exception Ex)
            {
                ErrorMsg = Ex.Message;
                return;
            }
        }

        public void RenderReport(CrystalReportViewer CryViewer, ReportViewer RptViewer, HtmlGenericControl HGC)
        {
            try
            {
                //Get Logo Name

                DataSet DS = new DataSet();
                string WhereQry = string.Empty;
                String Qry = string.Empty;
                DataTable dtLogo = new DataTable();


                if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    ReportName = HttpContext.Current.Session["ReportName"].ToString();
                    ReportFileName = HttpContext.Current.Session["ReportFileName"].ToString();
                    DataSetName = HttpContext.Current.Session["DataSetName"].ToString();
                    ReportDBObjectType = HttpContext.Current.Session["ReportDBObjectType"].ToString();
                    ReportType = HttpContext.Current.Session["ReportType"].ToString();
                    //Logo Datatable Creation

                    dtLogo.TableName = "DT_Logo";
                    dtLogo.Columns.Add("LOGO", System.Type.GetType("System.Byte[]"));
                    ReportLogoPath = HttpContext.Current.Session["ReportLogoPath"].ToString();
                    FileStream fs = new FileStream(ReportLogoPath, FileMode.Open);
                    BinaryReader br = new BinaryReader(fs);
                    byte[] imgbyte = new byte[fs.Length + 1];
                    imgbyte = br.ReadBytes(Convert.ToInt32((fs.Length)));
                    DataRow dr = dtLogo.NewRow();
                    dr[0] = imgbyte;
                    dtLogo.Rows.Add(dr);
                    br.Close();
                    fs.Close();
                    SqlParameter[] sqlparam = (SqlParameter[])HttpContext.Current.Session["ProcParam"];
                    if (ReportDBObjectType == "P")
                    {
                        DAL.ReturnDataSet(HttpContext.Current.Session["ProcQry"].ToString(), CommandType.StoredProcedure, DS, sqlparam);
                        //if (DS.Tables[0].Rows.Count == 0)
                        //{
                        //    ErrorMsg = "No Records Found";
                        //    return;
                        //}
                    }
                    else if (ReportDBObjectType == "V")
                    {
                        DAL.ReturnDataSet(HttpContext.Current.Session["ViewQry"].ToString(), CommandType.Text, DS);
                        //if (DS.Tables[0].Rows.Count == 0)
                        //{
                        //    ErrorMsg = "No Records Found";
                        //    return;
                        //}
                    }
                    else if (ReportDBObjectType == "D")
                    {
                        Query = "SELECT * FROM RECON_REPORT_SQLQUERY";
                        DataTable dt1 = new DataTable();
                        DAL.ReturnDataTable(Query, CommandType.Text, dt1);
                        if (dt1.Rows.Count > 0)
                        {
                            string reportquery = dt1.Rows[0]["SQL_QUERY"].ToString();
                            if (reportquery.ToUpper().Contains("WHERE"))
                            {
                                string[] stringSeparators = new string[] { "WHERE" };
                                var result = reportquery.ToUpper().Split(stringSeparators, StringSplitOptions.None);
                                string query = result[0].ToString();
                                string query1 = result[1].ToString();
                                reportquery = query + " Where TXN_SETTLED_DATE between '" + sqlparam[0].Value + "' and '" + sqlparam[1].Value + "' AND" + query1;
                            }
                            else
                            {
                                reportquery += "WHERE TXN_SETTLED_DATE between '" + sqlparam[0].Value + "' and '" + sqlparam[1].Value + "'";
                            }
                            DAL.ReturnDataSet(reportquery, CommandType.Text, DS);
                            // ReportDocument crystalReport = new ReportDocument();
                            // CryViewer.DisplayGroupTree = false;
                            //// crystalReport.Load(Server.MapPath("~/CustomerReport.rpt"));
                            // Customers dsCustomers = GetData(query, crystalReport);
                            // crystalReport.SetDataSource(dsCustomers);
                            // CrystalReportViewer1.ReportSource = crystalReport;
                        }
                    }
                    else
                    {
                        DAL.ReturnDataSet(HttpContext.Current.Session["InlineReport"].ToString(), CommandType.Text, DS);
                        //if (DS.Tables[0].Rows.Count == 0)
                        //{
                        //    ErrorMsg = "No Records Found";
                        //    return;
                        //}
                    }
                    //SSRS Report Begining
                    if (ReportType == "R")
                    {
                        string[] DataSet = DataSetName.Split(',');
                        RptViewer.LocalReport.ReportPath = HttpContext.Current.Server.MapPath(@"Report\") + ReportFileName;
                        RptViewer.LocalReport.DataSources.Clear();
                        if (DS.Tables.Count == DataSet.Length)
                        {
                            for (int i = 0; i < DataSet.Length; i++)
                            {
                                ReportDataSource rds = new ReportDataSource(DataSet[i].Trim(), DS.Tables[i]);
                                RptViewer.LocalReport.DataSources.Add(rds);
                            }
                        }
                        ReportDataSource rdsLogo = new ReportDataSource("ReportDataSet_DT_Logo", dtLogo);
                        RptViewer.LocalReport.DataSources.Add(rdsLogo);
                        ReportParameter[] param = new ReportParameter[3];
                        param[0] = new ReportParameter("rpReportName", ReportName);
                        param[1] = new ReportParameter("rpUserName", HttpContext.Current.Session["UserName"].ToString());
                        // param[2] = new ReportParameter("rpLogoExtension", "image/" + Path.GetExtension(ReportLogoPath).Replace(".", "").Trim());
                        param[2] = new ReportParameter("rpLogoExtension", ReportLogoPath.Trim());
                        RptViewer.LocalReport.SetParameters(param);
                        RptViewer.LocalReport.Refresh();

                    }
                    //Crystal Report Begining
                    else if (ReportType == "C")
                    {
                        CryViewer.HasToggleGroupTreeButton = false;
                        //CryViewer.DisplayGroupTree = false;
                        CryViewer.HasZoomFactorList = false;
                        CryViewer.HasCrystalLogo = false;
                        CryViewer.EnableDatabaseLogonPrompt = false;
                        string[] DataSet = DataSetName.Split(',');


                        ReportDocument crpt = new ReportDocument();
                        crpt.Load(HttpContext.Current.Server.MapPath(@"Report\") + ReportFileName);
                        dtLogo.TableName = "DT_Logo";

                        //crpt.SetDataSource(dtLogo);
                        if (DS.Tables.Count == DataSet.Length)
                        {
                            for (int i = 0; i < DataSet.Length; i++)
                            {
                                DS.Tables[i].TableName = DataSet[i];
                                if (DS.Tables[i].Rows.Count <= 0)
                                {
                                    ErrorMsg = "Report file not found ";
                                }
                            }
                        }

                        DS.Tables.Add(dtLogo);
                        crpt.SetDataSource(DS);
                        // Session.Add("CR_Session", crpt); 
                        HttpContext.Current.Session["ReportOutput"] = crpt;
                        crpt.DataDefinition.FormulaFields["rpreportname"].Text = "'" + ReportName + "'";
                        crpt.DataDefinition.FormulaFields["rpusername"].Text = "'" + HttpContext.Current.Session["UserName"].ToString() + "'";
                        // crpt.DataDefinition.FormulaFields["rpReportDate"].Text = Convert.ToString(System.DateTime.Now);
                        if (HttpContext.Current.Session["EntityWay"].ToString() != string.Empty || HttpContext.Current.Session["EntityWay"].ToString() != "")
                        {
                            string[] splitArr = HttpContext.Current.Session["EntityWay"].ToString().Split('$');
                            int j = 1;

                            if (HttpContext.Current.Session["AbsCaseEntityWay"].ToString() == "")
                            {
                                foreach (string Entity in splitArr)
                                {
                                    crpt.DataDefinition.FormulaFields["rpEntityWay" + j.ToString()].Text = "'" + Entity + "'";
                                    j++;
                                }
                            }
                            else
                            {
                                foreach (string Entity in splitArr)
                                {
                                    crpt.DataDefinition.FormulaFields["rpEntityWay" + j.ToString()].Text = "'" + Entity + "'";
                                    j++;
                                }

                            }
                        }
                        else
                        {
                            crpt.DataDefinition.FormulaFields["rpEntityWay"].Text = string.Empty;
                        }
                        CryViewer.ReportSource = crpt;
                        crpt.Refresh();
                    }
                    else if (ReportType == "D")
                    {
                        foreach (DataTable dt in DS.Tables)
                        {
                            foreach (DataRow drChart in dt.Rows)
                            {
                                Literal objLit = new Literal();
                                objLit.Text = FusionCharts.RenderChart(drChart["SwfFileName"].ToString(), "", drChart["XmlContent"].ToString().Replace("\r", "").Replace("\n", ""), drChart["ChartName"].ToString(), drChart["ChartWidth"].ToString(), drChart["ChartHeight"].ToString(), false, false);
                                HGC.Controls.Add(objLit);
                            }

                        }
                    }

                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Write("RenderReport Method is called");
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    ReportName = HttpContext.Current.Session["ReportName"].ToString();
                    Write("ReportName : " + ReportName);
                    ReportFileName = HttpContext.Current.Session["ReportFileName"].ToString();
                    Write("ReportFileName" + ReportFileName);
                    DataSetName = HttpContext.Current.Session["DataSetName"].ToString();
                    Write("DataSetName : " + DataSetName);
                    ReportDBObjectType = HttpContext.Current.Session["ReportDBObjectType"].ToString();
                    Write("ReportDBObjectType : " + ReportDBObjectType);
                    ReportType = HttpContext.Current.Session["ReportType"].ToString();
                    Write("ReportType : " + ReportType);
                    //ReportName = HttpContext.Current.Session["ReportName"].ToString();
                    //ReportFileName = HttpContext.Current.Session["ReportFileName"].ToString();
                    //ReportDBObjectName = HttpContext.Current.Session["ReportDBObjectName"].ToString();
                    //ReportDBObjectType = HttpContext.Current.Session["ReportDBObjectType"].ToString();
                    //ReportDBObjectParam = HttpContext.Current.Session["ReportDBObjectParam"].ToString();
                    //ReportType = HttpContext.Current.Session["ReportType"].ToString();
                    //ReportSelectFields = HttpContext.Current.Session["ReportSelectFields"].ToString();

                    //Logo Datatable Creation

                    dtLogo.TableName = "DT_Logo";
                    dtLogo.Columns.Add("LOGO", System.Type.GetType("System.Byte[]"));
                    ReportLogoPath = HttpContext.Current.Session["ReportLogoPath"].ToString();
                    FileStream fs = new FileStream(ReportLogoPath, FileMode.Open);
                    BinaryReader br = new BinaryReader(fs);
                    byte[] imgbyte = new byte[fs.Length + 1];
                    imgbyte = br.ReadBytes(Convert.ToInt32((fs.Length)));
                    DataRow dr = dtLogo.NewRow();
                    dr[0] = imgbyte;
                    dtLogo.Rows.Add(dr);
                    br.Close();
                    fs.Close();
                    OracleParameter[] Oracleparam = (OracleParameter[])HttpContext.Current.Session["ProcParam"];
                    if (ReportDBObjectType == "P")
                    {
                        DAL.ReturnDataSet(HttpContext.Current.Session["ProcQry"].ToString(), CommandType.StoredProcedure, DS, Oracleparam);
                        //if (DS.Tables[0].Rows.Count == 0)
                        //{
                        //    ErrorMsg = "No Records Found";
                        //    return;
                        //}
                    }
                    else if (ReportDBObjectType == "V")
                    {
                        DAL.ReturnDataSet(HttpContext.Current.Session["ViewQry"].ToString(), CommandType.Text, DS);
                        //if (DS.Tables[0].Rows.Count == 0)
                        //{
                        //    ErrorMsg = "No Records Found";
                        //    return;
                        //}
                    }
                    else if (ReportDBObjectType == "D")
                    {
                        Query = "SELECT * FROM RECON_REPORT_SQLQUERY";
                        DataTable dt1 = new DataTable();
                        DAL.ReturnDataTable(Query, CommandType.Text, dt1);
                        if (dt1.Rows.Count > 0)
                        {
                            string reportquery = dt1.Rows[0]["SQL_QUERY"].ToString();
                            if (reportquery.ToUpper().Contains("WHERE"))
                            {
                                string[] stringSeparators = new string[] { "WHERE" };
                                var result = reportquery.ToUpper().Split(stringSeparators, StringSplitOptions.None);
                                string query = result[0].ToString();
                                string query1 = result[1].ToString();
                                reportquery = query + " Where TXN_SETTLED_DATE between '" + Oracleparam[0].Value + "' and '" + Oracleparam[1].Value + "' AND" + query1;
                            }
                            else
                            {
                                reportquery += "WHERE TXN_SETTLED_DATE between '" + Oracleparam[0].Value + "' and '" + Oracleparam[1].Value + "'";
                            }
                            DAL.ReturnDataSet(reportquery, CommandType.Text, DS);
                            // ReportDocument crystalReport = new ReportDocument();
                            // CryViewer.DisplayGroupTree = false;
                            //// crystalReport.Load(Server.MapPath("~/CustomerReport.rpt"));
                            // Customers dsCustomers = GetData(query, crystalReport);
                            // crystalReport.SetDataSource(dsCustomers);
                            // CrystalReportViewer1.ReportSource = crystalReport;
                        }
                    }
                    else
                    {
                        DAL.ReturnDataSet(HttpContext.Current.Session["InlineReport"].ToString(), CommandType.Text, DS);
                        //if (DS.Tables[0].Rows.Count == 0)
                        //{
                        //    ErrorMsg = "No Records Found";
                        //    return;
                        //}
                    }
                    //DAL.ReturnDataSet("SELECT " + ReportSelectFields + " FROM " + ReportDBObjectName + (WhereQry == "" ? "" : " WHERE " + WhereQry), CommandType.Text, DS);
                    //SSRS Report Begining
                    if (ReportType == "R")
                    {
                        string[] DataSet = DataSetName.Split(',');
                        RptViewer.LocalReport.ReportPath = HttpContext.Current.Server.MapPath(@"Report\") + ReportFileName;
                        RptViewer.LocalReport.DataSources.Clear();
                        RptViewer.LocalReport.EnableExternalImages = true;
                        if (DS.Tables.Count == DataSet.Length)
                        {
                            for (int i = 0; i < DataSet.Length; i++)
                            {
                                ReportDataSource rds = new ReportDataSource(DataSet[i].Trim(), DS.Tables[i]);
                                RptViewer.LocalReport.DataSources.Add(rds);
                            }
                        }
                        ReportDataSource rdsLogo = new ReportDataSource("ReportDataSet_DT_Logo", dtLogo);
                        RptViewer.LocalReport.DataSources.Add(rdsLogo);
                        ReportParameter[] param = new ReportParameter[3];
                        param[0] = new ReportParameter("rpReportName", ReportName);
                        Write("rpReportName : " + ReportName);
                        param[1] = new ReportParameter("rpUserName", HttpContext.Current.Session["UserName"].ToString());
                        Write("rpUserName : " + HttpContext.Current.Session["UserName"].ToString());
                        string imagePath = new Uri(ReportLogoPath).AbsoluteUri;
                        Write("rpLogoExtension : " + imagePath);
                        param[2] = new ReportParameter("rpLogoExtension", imagePath.Trim());
                        // Write("rpLogoExtension : " + param[2] + "Logo Path" + "image/" + Path.GetExtension(ReportLogoPath).Replace(".", "").Trim());
                        RptViewer.LocalReport.SetParameters(param);
                        RptViewer.LocalReport.Refresh();

                    }

                    else if (ReportType == "C")
                    {
                        CryViewer.HasToggleGroupTreeButton = false;
                        //CryViewer.DisplayGroupTree = false;
                        CryViewer.HasZoomFactorList = false;
                        CryViewer.HasCrystalLogo = false;
                        CryViewer.EnableDatabaseLogonPrompt = false;
                        string[] DataSet = DataSetName.Split(',');
                        ReportDocument crpt = new ReportDocument();
                        crpt.Load(HttpContext.Current.Server.MapPath(@"Report\") + ReportFileName);
                        dtLogo.TableName = "DT_Logo";


                        if (DS.Tables.Count == DataSet.Length)
                        {
                            for (int i = 0; i < DataSet.Length; i++)
                            {
                                DS.Tables[i].TableName = DataSet[i];
                                if (DS.Tables[i].Rows.Count <= 0)
                                {
                                    ErrorMsg = "Report file not found ";
                                }
                            }
                        }

                        DS.Tables.Add(dtLogo);
                        crpt.SetDataSource(DS);
                        HttpContext.Current.Session["ReportOutput"] = crpt;
                        //  HttpContext.Current.Session.Add("ReportOutput", crpt);
                        crpt.DataDefinition.FormulaFields["rpreportname"].Text = "'" + ReportName + "'";
                        crpt.DataDefinition.FormulaFields["rpusername"].Text = "'" + HttpContext.Current.Session["UserName"].ToString() + "'";
                        // crpt.DataDefinition.FormulaFields["rpReportDate"].Text = Convert.ToString(System.DateTime.Now);
                        if (HttpContext.Current.Session["EntityWay"].ToString() != string.Empty || HttpContext.Current.Session["EntityWay"].ToString() != "")
                        {
                            string[] splitArr = HttpContext.Current.Session["EntityWay"].ToString().Split('$');
                            int j = 1;

                            if (HttpContext.Current.Session["AbsCaseEntityWay"].ToString() == null)
                            {
                                foreach (string Entity in splitArr)
                                {
                                    crpt.DataDefinition.FormulaFields["rpEntityWay" + j.ToString()].Text = "'" + Entity + "'";
                                    j++;
                                }
                            }
                            else
                            {
                                foreach (string Entity in splitArr)
                                {
                                    crpt.DataDefinition.FormulaFields["rpEntityWay" + j.ToString()].Text = "'" + Entity + "'";
                                    j++;
                                }

                            }
                        }
                        else
                        {
                            crpt.DataDefinition.FormulaFields["rpEntityWay"].Text = string.Empty;
                        }
                        CryViewer.ReportSource = crpt;
                        crpt.Refresh();
                    }

                    else if (ReportType == "D")
                    {
                        foreach (DataTable dt in DS.Tables)
                        {
                            foreach (DataRow drChart in dt.Rows)
                            {
                                Literal objLit = new Literal();
                                objLit.Text = FusionCharts.RenderChart(drChart["SwfFileName"].ToString(), "", drChart["XmlContent"].ToString().Replace("\r", "").Replace("\n", ""), drChart["ChartName"].ToString(), drChart["ChartWidth"].ToString(), drChart["ChartHeight"].ToString(), false, false);
                                HGC.Controls.Add(objLit);
                            }

                        }
                    }
                }
            }
            catch (Exception Ex)
            {
                Write("Exception in RenderReport Method on reports page : " + Ex.Message.ToString());
                ErrorMsg = Ex.Message;
                return;
            }
        }

        private SqlParameter[] RptParamFormation(string paramString)
        {
            string[] param = paramString.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);
            SqlParameter[] SqlParam = new SqlParameter[param.Length];
            for (int j = 0; j < param.Length; j++)
            {
                switch (param[j])
                {
                    case "@SettlementFromDate":
                        SqlParam[j] = new SqlParameter(param[j], @SettlementFromDate);
                        break;
                    case "@SettlementToDate":
                        SqlParam[j] = new SqlParameter(param[j], @SettlementToDate);
                        break;
                    case "@TransactionFromDate":
                        SqlParam[j] = new SqlParameter(param[j], @TransactionFromDate);
                        break;
                    case "@TransactionToDate":
                        SqlParam[j] = new SqlParameter(param[j], @TransactionToDate);
                        break;
                    case "@TransactionFromTime":
                        SqlParam[j] = new SqlParameter(param[j], @TransactionFromTime);
                        break;
                    case "@TransactionToTime":
                        SqlParam[j] = new SqlParameter(param[j], @TransactionToTime);
                        break;
                    case "@TextField":
                        SqlParam[j] = new SqlParameter(param[j], @TextField);
                        break;
                    case "@NetworkName":
                        SqlParam[j] = new SqlParameter(param[j], @NetworkName);
                        break;
                    case "@TransactionType":
                        SqlParam[j] = new SqlParameter(param[j], @TransactionType);
                        break;
                    case "@TransactionNature":
                        SqlParam[j] = new SqlParameter(param[j], @TransactionNature);
                        break;
                    case "@ReasonCode":
                        SqlParam[j] = new SqlParameter(param[j], @ReasonCode);
                        break;
                    case "@ReconType":
                        SqlParam[j] = new SqlParameter(param[j], @ReconType);
                        break;
                    case "@DeviceType":
                        SqlParam[j] = new SqlParameter(param[j], @DeviceType);
                        break;
                    case "@FileType":
                        SqlParam[j] = new SqlParameter(param[j], @FileType);
                        break;
                    case "@CurrencyCode":
                        SqlParam[j] = new SqlParameter(param[j], @CurrencyCode);
                        break;
                    case "@DisputeStatus":
                        SqlParam[j] = new SqlParameter(param[j], @DisputeStatus);
                        break;
                    case "@ResponseCode":
                        SqlParam[j] = new SqlParameter(param[j], @ResponseCode);
                        break;
                    case "@TransactionPresentAbsent":
                        SqlParam[j] = new SqlParameter(param[j], @TransactionPresentAbsent);
                        break;
                    case "@TransactionResponse":
                        SqlParam[j] = new SqlParameter(param[j], @TransactionResponse);
                        break;
                    case "@PosId":
                        SqlParam[j] = new SqlParameter(param[j], @PosId);
                        break;
                    case "@TerminalId":
                        SqlParam[j] = new SqlParameter(param[j], @TerminalId);
                        break;
                    case "@MerchantName":
                        SqlParam[j] = new SqlParameter(param[j], @MerchantName);
                        break;
                    case "@Branch":
                        SqlParam[j] = new SqlParameter(param[j], @Branch);
                        break;
                    case "@FinId":
                        SqlParam[j] = new SqlParameter(param[j], @FinId);
                        break;
                    case "@PFinId":
                        SqlParam[j] = new SqlParameter(param[j], @PFinId);
                        break;
                    case "@ReportFilter":
                        SqlParam[j] = new SqlParameter(param[j], @ReportFilter);
                        break;
                    case "@CardType":
                        SqlParam[j] = new SqlParameter(param[j], @CardType);
                        break;
                    case "@ReportGroup":
                        SqlParam[j] = new SqlParameter(param[j], @ReportGroup);
                        break;
                    case "@DomInt":
                        SqlParam[j] = new SqlParameter(param[j], @DomInt);
                        break;
                    case "@Bin":
                        SqlParam[j] = new SqlParameter(param[j], @Bin);
                        break;
                    case "@Agent":
                        SqlParam[j] = new SqlParameter(param[j], @Agent);
                        break;
                    case "@ATMType":
                        SqlParam[j] = new SqlParameter(param[j], @ATMType);
                        break;
                    case "@Userid":
                        SqlParam[j] = new SqlParameter(param[j], HttpContext.Current.Session["UserId"].ToString());
                        break;
                    case "@Profileid":
                        SqlParam[j] = new SqlParameter(param[j], HttpContext.Current.Session["UserGroup"].ToString());
                        break;
                        
                }
            }
            return SqlParam;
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

        public void SetRptParamFormation(string paramStringVar, string paramStringVal)
        {
            if (paramStringVar != null && paramStringVal != null && paramStringVar != "" && paramStringVal != "")
            {
                string[] paramVar = paramStringVar.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);
                string[] paramVal = paramStringVal.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries);
                for (int j = 0; j < paramVar.Length; j++)
                {
                    switch (paramVar[j])
                    {
                        case "P_SettlementFromDate":
                            P_SettlementFromDate = paramVal[j];
                            break;
                        case "P_SettlementToDate":
                            P_SettlementToDate = paramVal[j];
                            break;
                        case "P_TransactionFromDate":
                            P_TransactionFromDate = paramVal[j];
                            break;
                        case "P_TransactionToDate":
                            P_TransactionToDate = paramVal[j];
                            break;
                        case "P_TransactionFromTime":
                            P_TransactionFromTime = paramVal[j];
                            break;
                        case "P_TransactionToTime":
                            P_TransactionToTime = paramVal[j];
                            break;
                        case "P_TextField":
                            P_TextField = paramVal[j];
                            break;
                        case "P_NetworkName":
                            P_NetworkName = paramVal[j];
                            break;
                        case "P_TransactionType":
                            P_TransactionType = paramVal[j];
                            break;
                        case "P_TransactionNature":
                            P_TransactionNature = paramVal[j];
                            break;
                        case "P_ReasonCode":
                            P_ReasonCode = paramVal[j];
                            break;
                        case "P_Cycle":
                            P_Cycle = paramVal[j];
                            break;
                        case "P_ReconType":
                            P_ReconType = paramVal[j];
                            break;
                        case "P_DeviceType":
                            P_DeviceType = paramVal[j];
                            break;
                        case "P_FileType":
                            P_FileType = paramVal[j];
                            break;
                        case "P_CurrencyCode":
                            P_CurrencyCode = paramVal[j];
                            break;
                        case "P_DisputeStatus":
                            P_DisputeStatus = paramVal[j];
                            break;
                        case "P_ResponseCode":
                            P_ResponseCode = paramVal[j];
                            break;
                        case "P_TransactionPresentAbsent":
                            P_TransactionPresentAbsent = paramVal[j];
                            break;
                        case "P_TransactionResponse":
                            P_TransactionResponse = paramVal[j];
                            break;
                        case "P_PosId":
                            P_PosId = paramVal[j];
                            break;
                        case "P_TerminalId":
                            P_TerminalId = paramVal[j];
                            break;
                        case "P_MerchantName":
                            P_MerchantName = paramVal[j];
                            break;
                        case "P_Branch":
                            P_Branch = paramVal[j];
                            break;
                        case "P_FinId":
                            P_FinId = paramVal[j];
                            break;
                        case "P_PFinId":
                            P_PFinId = paramVal[j];
                            break;
                        case "P_ReportFilter":
                            P_ReportFilter = paramVal[j];
                            break;
                        case "P_FilterType":
                            P_FilterType = paramVal[j];
                            break;
                        case "P_CardType":
                            P_CardType = paramVal[j];
                            break;
                        case "P_ReportGroup":
                            P_ReportGroup = paramVal[j];
                            break;
                        case "P_DomInt":
                            P_DomInt = paramVal[j];
                            break;
                        case "P_Bin":
                            P_Bin = paramVal[j];
                            break;
                        case "P_Agent":
                            P_Agent = paramVal[j];
                            break;
                        case "P_ATMType":
                            P_ATMType = paramVal[j];
                            break;
                        case "P_Userid":
                            P_Userid = HttpContext.Current.Session["UserId"].ToString();
                            break;
                        case "P_Profileid":
                            //P_Profileid = HttpContext.Current.Session["UserGroup"].ToString();
                            break;
                    }
                }
            }
        }

        //Fetch Report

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

                ReportDBObjectType = HttpContext.Current.Session["ReportDBObjectType"].ToString();
                OracleParameter[] sqlparam = (OracleParameter[])HttpContext.Current.Session["ProcParam"];
                StringBuilder sb = new StringBuilder();

                sqlparam.ToList()
                  .ForEach(p => sb.Append(
                                   string.Format("{0} = {1}{2}",
                                      p.ParameterName,
                                      p.Value,
                                      Environment.NewLine)));
                Write("Params : " + sb.ToString());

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
            return DS;
        }


        public DataTable GetMultiSheetData(string reportId)
        {
            DataTable dt = new DataTable();
            string Qry = "SELECT ID, REPORT_DB_OBJECT_NAME, REPORT_DB_OBJECT_TYPE, REPORT_DB_OBJECT_PARAM, SHEET_NAME, REPORT_EXTRA_VAR, REPORT_EXTRA_VAL FROM RECON_REPORT_MULTI_SHEET WHERE REPORT_ID='" + reportId + "' AND SHEET_STATUS='A' ORDER BY SHEET_ORDER ASC";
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
            return dt;
        }

        public DataSet Exportdata_Multi(string _ReportDBObjectType, string _ProcQry, string _ViewQry, string _InlineReport, OracleParameter[] _oParam)
        {
            DataSet DS = new DataSet();
            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);

                ReportDBObjectType = _ReportDBObjectType;

                SqlParameter[] sqlparam = (SqlParameter[])HttpContext.Current.Session["ProcParam"];
                if (ReportDBObjectType == "P")
                    DAL.ReturnDataSet(_ProcQry, CommandType.StoredProcedure, DS, sqlparam);
                else if (ReportDBObjectType == "V")
                {
                    DAL.ReturnDataSet(_ViewQry, CommandType.Text, DS);
                }
                else
                {
                    DAL.ReturnDataSet(_InlineReport, CommandType.Text, DS);
                }
            }
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);

                ReportDBObjectType = _ReportDBObjectType;
                OracleParameter[] sqlparam = _oParam;

                StringBuilder sb = new StringBuilder();

                sqlparam.ToList()
                  .ForEach(p => sb.Append(
                                   string.Format("{0} = {1}{2}",
                                      p.ParameterName,
                                      p.Value,
                                      Environment.NewLine)));
                Write("Params : " + sb.ToString());

                if (ReportDBObjectType == "P")
                    DAL.ReturnDataSet(_ProcQry, CommandType.StoredProcedure, DS, sqlparam);
                else if (ReportDBObjectType == "V")
                {
                    DAL.ReturnDataSet(_ViewQry, CommandType.Text, DS);
                }
                else
                {
                    DAL.ReturnDataSet(_InlineReport, CommandType.Text, DS);
                }
            }
            return DS;
        }

        public DataTable GetTXNDate(string TxnDate)
        {
            DataTable dt = new DataTable();

            string Qry = string.Empty;
            Qry = "WITH member_max_time AS ( " +
                       "SELECT MAX(TERMINAL_ID) AS MAX_TIME " +
                       "FROM recon_MEMBER_PENDING_f2 " +
                       "WHERE TXN_SETTLED_DATE = '" + TxnDate + "'), " +
                       "host_max_time AS ( " +
                       "SELECT MAX(TXN_TIME) AS MAX_TIME " +
                       "FROM recon_HOST_PENDING_f2 " +
                       "WHERE TXN_SETTLED_DATE = '" + TxnDate + "'), " +
                       "combined_max_times AS ( " +
                       "SELECT MAX_TIME " +
                       "FROM member_max_time " +
                       "UNION ALL " +
                       "SELECT MAX_TIME " +
                       "FROM host_max_time) " +
                       "SELECT MAX(MAX_TIME) AS MAX_TIME " +
                       "FROM combined_max_times";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            return dt;
        }


        public DataTable GetColourCoding(string ProcName)
        {
            DataTable dt = new DataTable();

            string Qry = string.Empty;
            Qry = "SELECT COLOUR_CODING FROM RECON_REPORTS_LIST where REPORT_DB_OBJECT_NAME ='" + ProcName + "' and COLOUR_CODING is not null";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            return dt;
        }
    }
}