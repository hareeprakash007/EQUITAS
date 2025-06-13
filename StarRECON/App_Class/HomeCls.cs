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
using System.Security.Cryptography;
using System.Data.SqlClient;
using System.Text;
using System.IO;
using ReconDAL;
using System.Data.OracleClient;

using System.Net.NetworkInformation;
using System.Xml;
using System.Text.RegularExpressions;
using System.Web.SessionState;
using System.Globalization;
using EncryptDecrypt;
using System.Drawing;
using System.DirectoryServices;
using StarRECON.App_Class;

namespace Recon_Common
{
    public class Login : ActivityLog
    {
        HttpSessionState Session;
        EncryptDecrypt.EncryptDecrypt ed = new EncryptDecrypt.EncryptDecrypt();
        clsMsgBoxConfigcs msgConfig = new clsMsgBoxConfigcs();
        TripleDESalgorithm DesAlg = new TripleDESalgorithm();
        License LIC = new License();
        SqlDAL SqlDAL;
        OracleDAL OraDAL;
        SqlDataReader SqlDr;
        OracleDataReader OraDr;
        string Query = string.Empty;
        string Salt;

        public Login(HttpSessionState CurrentSession)
        {
            Session = CurrentSession;
        }
        public string PopulateLength(string PageName, string LogFilepath)
        {
            try
            {
                Write(PageName + ":- PopulateLength() Start...", LogFilepath);
                if (ConfigurationManager.ConnectionStrings["ReconConnection_" + Session["FinId"].ToString()] == null)
                    return "Connection string key is not found for this financial";
                Session["ConnectionObj"] = null;
                Session["Usr_Char"] = "";
                Session["Usr_Num"] = "";
                Session["Usr_Spl"] = "";
                Session["Pwd_Char"] = "";
                Session["Pwd_Num"] = "";
                Session["Pwd_Spl"] = "";
                Session["Pwd_Max_Len"] = "";
                Session["Pwd_Min_Len"] = "";
                Session["Usr_Max_Len"] = "";
                Session["Usr_Min_Len"] = "";

                //string HostString = ConfigurationManager.ConnectionStrings["ReconConnection_" + Session["FinId"].ToString()].ConnectionString;
                ////string HostString = Session["General_DBKey"].ToString();
                //HostString = HostString.ToString().Substring(HostString.ToString().IndexOf("SERVICE_NAME="));
                //Session["HostString"] = HostString.ToString().Substring(0,HostString.ToString().IndexOf(")")).Replace("SERVICE_NAME=","").Trim();

                string Query = "SELECT USR_CHAR,USR_NUMBER,USR_SPECIAL,USR_MIN_LEN,USER_MAX_LEN,PWD_MIN_LEN,PWD_MAX_LEN,PWD_CHAR,PWD_NUMBER,PWD_SPECIAL,PWD_RENEWAL FROM RECON_GENERAL_CONFIG";
              //  Write(PageName + "General Config Retrieve Query --> " + Query, LogFilepath);

                if (Session["General_DB"].ToString().Trim() == "1")
                {
                    OraDAL = new OracleDAL(Session);
                    OraDr = OraDAL.ReturnReader(Query, CommandType.Text);
                    Write(PageName + " Oracle Database connected Successfully !!!!", LogFilepath);
                    if (OraDr.Read())
                    {
                        Session["Usr_Char"] = OraDr["USR_CHAR"].ToString().Trim();
                        Session["Usr_Num"] = OraDr["USR_NUMBER"].ToString().Trim();
                        Session["Usr_Spl"] = OraDr["USR_SPECIAL"].ToString().Trim();
                        Session["Pwd_Char"] = OraDr["PWD_CHAR"].ToString().Trim();
                        Session["Pwd_Num"] = OraDr["PWD_NUMBER"].ToString().Trim();
                        Session["Pwd_Spl"] = OraDr["PWD_SPECIAL"].ToString().Trim();
                        Session["Pwd_Max_Len"] = OraDr["PWD_MAX_LEN"].ToString().Trim();
                        Session["Pwd_Min_Len"] = OraDr["PWD_MIN_LEN"].ToString().Trim();
                        Session["Usr_Max_Len"] = OraDr["USER_MAX_LEN"].ToString().Trim();
                        Session["Usr_Min_Len"] = OraDr["USR_MIN_LEN"].ToString().Trim();
                        Session["Pwd_Renew"] = OraDr["PWD_RENEWAL"].ToString().Trim();
                    }
                    OraDr.Close();
                    OraDr.Dispose();
                }
                else if (Session["General_DB"].ToString().Trim() == "2")
                {
                    SqlDAL = new SqlDAL(Session);
                    SqlDr = SqlDAL.ReturnReader(Query, CommandType.Text);
                    if (SqlDr.Read())
                    {
                        Session["Usr_Char"] = SqlDr["USR_CHAR"].ToString().Trim();
                        Session["Usr_Num"] = SqlDr["USR_NUMBER"].ToString().Trim();
                        Session["Usr_Spl"] = SqlDr["USR_SPECIAL"].ToString().Trim();
                        Session["Pwd_Char"] = SqlDr["PWD_CHAR"].ToString().Trim();
                        Session["Pwd_Num"] = SqlDr["PWD_NUMBER"].ToString().Trim();
                        Session["Pwd_Spl"] = SqlDr["PWD_SPECIAL"].ToString().Trim();
                        Session["Pwd_Max_Len"] = SqlDr["PWD_MAX_LEN"].ToString().Trim();
                        Session["Pwd_Min_Len"] = SqlDr["PWD_MIN_LEN"].ToString().Trim();
                        Session["Usr_Max_Len"] = SqlDr["USER_MAX_LEN"].ToString().Trim();
                        Session["Usr_Min_Len"] = SqlDr["USR_MIN_LEN"].ToString().Trim();
                        Session["Pwd_Renew"] = SqlDr["PWD_RENEWAL"].ToString().Trim();
                    }
                    SqlDr.Close();
                    SqlDr.Dispose();
                }

                if ((Session["Usr_Min_Len"].ToString().Equals("")) || (Session["Usr_Min_Len"].ToString().Equals("0")) || (Session["Usr_Max_Len"].ToString().Equals("")) || (Session["Usr_Max_Len"].ToString().Equals("0")) || (Session["Pwd_Min_Len"].ToString().Equals("")) || (Session["Pwd_Min_Len"].ToString().Equals("0")) || (Session["Pwd_Max_Len"].ToString().Equals("")) || (Session["Pwd_Max_Len"].ToString().Equals("0")))
                {
                    Write(PageName + ":-" + msgConfig.GetXMLValues("POPLEN_MSG_1"), LogFilepath);
                    return msgConfig.GetXMLValues("POPLEN_MSG_1");
                }

                if ((Session["Usr_Min_Len"].ToString().Equals("")) || (Session["Usr_Min_Len"].ToString().Equals("0")))
                {
                    Write(PageName + ":-" + msgConfig.GetXMLValues("POPLEN_MSG_2"), LogFilepath);
                    return msgConfig.GetXMLValues("POPLEN_MSG_2");
                }

                if ((Session["Usr_Max_Len"].ToString().Equals("")) || (Session["Usr_Max_Len"].ToString().Equals("0")))
                {
                    Write(PageName + ":-" + msgConfig.GetXMLValues("POPLEN_MSG_3"), LogFilepath);
                    return msgConfig.GetXMLValues("POPLEN_MSG_3");
                }

                if ((Session["Pwd_Min_Len"].ToString().Equals("")) || (Session["Pwd_Min_Len"].ToString().Equals("0")))
                {
                    Write(PageName + ":-" + msgConfig.GetXMLValues("POPLEN_MSG_4"), LogFilepath);
                    return msgConfig.GetXMLValues("POPLEN_MSG_4");
                }

                if ((Session["Pwd_Max_Len"].ToString().Equals("")) || (Session["Pwd_Max_Len"].ToString().Equals("0")))
                {
                    Write(PageName + ":-" + msgConfig.GetXMLValues("POPLEN_MSG_5"), LogFilepath);
                    return msgConfig.GetXMLValues("POPLEN_MSG_5");
                }

                return "SUCCESS";
            }
            catch (Exception ex)
            {
                Write(PageName + ": -- > Unable to connect the database, Error " + ex.Message.ToString(), LogFilepath);
                return msgConfig.GetXMLValues("ERR_MSG_1");

            }
        }
        public bool DefaultUserList(string UserName)
        {
            XmlDocument DefaultUsers = new XmlDocument();
            DefaultUsers.Load(HttpContext.Current.Request.PhysicalApplicationPath + "XmlFiles/XMLRecon.xml");
            string DefUsers = DefaultUsers.SelectSingleNode("Configuration/DEFAULTUSER").InnerText.ToString();
            string BankUsers = DefaultUsers.SelectSingleNode("Configuration/BANKUSER").InnerText.ToString();
            string[] DefUserList = DefUsers.Split(',');
            string[] BankUserList = BankUsers.Split(',');

            if (Convert.ToInt16(DefUserList.Where(item => ed.DecryptText(item) == UserName).Count()) > 0)
                return true;
            else if (Convert.ToInt16(BankUserList.Where(item => ed.DecryptText(item) == UserName).Count()) > 0)
                return true;
            else
                return false;
        }

        public string ChkLoginFinancial(string PageName, string LogFilepath, string FinName)
        {
            try
            {
                Session["General_DB"] = "1";
                if (Session["General_DB"] == null)
                {
                    return msgConfig.GetXMLValues("L_MSG_9");
                }

                Query = "SELECT * FROM RECON_FINANCIAL WHERE UPPER(FIN_NAME) = '" + FinName.ToUpper() + "'";
                if (Session["General_DB"].ToString().Trim() == "1")
                {
                    OraDAL = new OracleDAL(Session);
                    OraDr = OraDAL.ReturnReader(Query, CommandType.Text);
                    if (OraDr.Read())
                    {
                      //  Write(PageName + ":- Session Assignment...", LogFilepath);

                        Session["FinId"] = OraDr["FinId"].ToString().Trim();
                        Session["PFinId"] = OraDr["PFIN_ID"].ToString().Trim();
                    }
                    else
                    {
                        Write(PageName + ":-" + msgConfig.GetXMLValues("L_MSG_19"), LogFilepath);
                        OraDr.Close();
                        OraDr.Dispose();
                        return "";
                    }
                    OraDr.Close();
                    OraDr.Dispose();
                }

                return Session["FinId"].ToString();

            }
            catch (Exception ex)
            {
                Write(PageName + "ChkLoginFinancial Exception -->" + ex.Message, LogFilepath);
                return ex.Message;
            }

        }
        public DataTable GetLDAPInfo(string FinId)
        {
            Query = "SELECT AD_PATH,DOMAIN_NAME FROM RECON_LOOKUP_LDAP WHERE FIN_ID='" + FinId + "' ";
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL = new SqlDAL(Session);
                SqlDAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OraDAL = new OracleDAL(Session);
                OraDAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            return dt;
        }
        public string ChkLoginDetails(string PageName, string LogFilepath, string UserName, string Password, string FinId)
        {
            try
            {
                if (Session["General_DB"] == null)
                {
                    return msgConfig.GetXMLValues("L_MSG_9");
                }
                if (Session["SETUPCHKEXPIRY"].ToString().Trim() == "Y")
                {
                    string GetDBdate = string.Empty;
                    if (Session["General_DB"].ToString().Trim() == "1")
                    {
                        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                        Query = " SELECT TO_CHAR(SYSDATE) FROM DUAL";
                        GetDBdate = DAL.ReturnScalar(Query, CommandType.Text);
                    }
                    else if (Session["General_DB"].ToString().Trim() == "2")
                    {
                        SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                        Query = "SELECT DISTINCT CONVERT(DATE,GETDATE(),103) FROM SYS.OBJECTS";
                        GetDBdate = DAL.ReturnScalar(Query, CommandType.Text);
                    }
                    DateTime ExpDate = Convert.ToDateTime(HttpContext.Current.Session["SETUPEXPIRYDATE"]);
                    DateTime DBDate = Convert.ToDateTime(GetDBdate);
                    DateTime AppDate = Convert.ToDateTime(DateTime.Today);
                    Session["SETUPEXPIRYALERT"] = "N";
                    if (DBDate == AppDate)
                    {
                        int NoOfDays = Convert.ToInt32((ExpDate - DBDate).TotalDays);
                        int AlertDays = Convert.ToInt32(Session["SETUPALERTDAYS"].ToString());
                        if (Session["SETUPCHKEXPIRY"].ToString() == "Y" && NoOfDays <= AlertDays)
                        {
                            Session["SETUPEXPIRYALERT"] = "Y";
                        }
                    }
                    else
                    {
                        Write(PageName + "DP:- DATE TIME Checking ..! : Application Date : " + AppDate + ", Database Date : " + DBDate, LogFilepath);
                        return msgConfig.GetXMLValues("L_MSG_25");
                    }
                    Write("DP:- DATE TIME Checking ..! : SR : " + AppDate + ", DB : " + DBDate + ", AMC : " + ExpDate, LogFilepath);
                    if (ExpDate <= AppDate)
                    {
                        Write("DP:- Setup Verification Checking with ExpDate <= AppDate..!", LogFilepath);
                        return msgConfig.GetXMLValues("L_MSG_24");
                    }
                    else if (ExpDate <= DBDate)
                    {
                        Write("DP:- Setup Verification Checking with ExpDate <= DBDate..!", LogFilepath);
                        return msgConfig.GetXMLValues("L_MSG_24");

                    }
                    else
                    {
                        Write("DP:- Setup Verification Checking is Success..!", LogFilepath);
                    }
                }


                Write(PageName + ":- ChkLoginDetails() Start...", LogFilepath);
                bool UsrPreent = false;
                int RowCount = 0, UsrLoginRetry = 0; ;
                string UsrLoginStatus = string.Empty, NoOfRetrys = string.Empty, TblPassword = string.Empty, UsrData = string.Empty, DateQuery = string.Empty, PwdRemainder = string.Empty, PwdExpiry = string.Empty, FirstLoginFlag = string.Empty;
                string UsrDetails = string.Empty;
                string UsrFirstLast_Name = string.Empty;
                string UsrResetPassKey = string.Empty;
                string[] dataSplit;
                //Query = "SELECT A.*,B.NO_RETRYS, B.PWD_REMAINDER, B.PWD_RENEWAL FROM RECON_USER_INFORMATION A, RECON_GENERAL_CONFIG B, RECON_USER_FIN C  WHERE  A.USER_DELETEFLAG = '1' AND UPPER(A.USER_NAME)='" + UserName + "' AND A.USER_ID=C.USER_ID AND C.FIN_ID= '" + FinId + "'";
                //EDITED ON :01-07-14

                Query = "SELECT * FROM RECON_FINANCIAL WHERE UPPER(FIN_ID) = '" + FinId.ToUpper() + "'";
                if (Session["General_DB"].ToString().Trim() == "1")
                {
                    OraDAL = new OracleDAL(Session);
                    OraDr = OraDAL.ReturnReader(Query, CommandType.Text);
                    if (OraDr.Read())
                    {
                       // Write(PageName + ":- Session Assignment...", LogFilepath);
                        Session["FinID"] = OraDr["FIN_ID"].ToString().Trim();
                        Session["FinName"] = OraDr["Fin_Name"].ToString().Trim();
                        Session["PFinId"] = OraDr["PFIN_ID"].ToString().Trim();
                    }
                    else
                    {
                        Write(PageName + ":-" + msgConfig.GetXMLValues("L_MSG_19"), LogFilepath);
                        OraDr.Close();
                        OraDr.Dispose();
                        return msgConfig.GetXMLValues("L_MSG_19");
                    }
                    OraDr.Close();
                    OraDr.Dispose();
                }
                else if (Session["General_DB"].ToString().Trim() == "2")
                {
                    SqlDAL = new SqlDAL(Session);
                    SqlDr = SqlDAL.ReturnReader(Query, CommandType.Text);
                    if (SqlDr.Read())
                    {
                        Write(PageName + ":- Session Assignment...", LogFilepath);

                        Session["FinID"] = SqlDr["FIN_ID"].ToString().Trim();
                        Session["FinName"] = SqlDr["Fin_Name"].ToString().Trim();
                        Session["PFinId"] = SqlDr["PFIN_ID"].ToString().Trim();
                    }

                    else
                    {
                        Write(PageName + ":-" + msgConfig.GetXMLValues("L_MSG_19"), LogFilepath);
                        SqlDr.Close();
                        SqlDr.Dispose();
                        return msgConfig.GetXMLValues("L_MSG_19");
                    }
                    SqlDr.Close();
                    SqlDr.Dispose();

                }

                Query = "SELECT CASE WHEN ENTITY_TYPE='N' THEN 'MEMBER' ELSE ENTITY_NAME END AS TXN_VIEWER_FLAG  FROM RECON_ENTITY where TXN_VIEWER_FLAG='Y' and fin_id='" + Session["FinID"] + "'";
                if (Session["General_DB"].ToString().Trim() == "1")
                {
                    OraDAL = new OracleDAL(Session);
                    OraDr = OraDAL.ReturnReader(Query, CommandType.Text);
                    if (OraDr.Read())
                    {
                        Write(PageName + ":- TXN_VIEWER_FLAG Assignment...", LogFilepath);
                        Session["EJ_VIEWER_KEY"] = OraDr["TXN_VIEWER_FLAG"].ToString().Trim();
                    }

                    OraDr.Close();
                    OraDr.Dispose();
                }
                else if (Session["General_DB"].ToString().Trim() == "2")
                {
                    SqlDAL = new SqlDAL(Session);
                    SqlDr = SqlDAL.ReturnReader(Query, CommandType.Text);
                    if (SqlDr.Read())
                    {
                        Write(PageName + ":- TXN_VIEWER_FLAG Assignment...", LogFilepath);
                        Session["EJ_VIEWER_KEY"] = SqlDr["TXN_VIEWER_FLAG"].ToString().Trim();

                    }

                    SqlDr.Close();
                    SqlDr.Dispose();

                }
                Query = "SELECT * FROM RECON_PWD_RESET WHERE STATUS = 'A' AND PWD_RESET_FLAG='Y' AND UPPER(USER_NAME) = '" + UserName.ToUpper() + "'";
                //Query = "SELECT * FROM RECON_PWD_RESET WHERE UPPER(USER_NAME) = '" + UserName.ToUpper() + "'";
                if (Session["General_DB"].ToString().Trim() == "1")
                {
                    OraDAL = new OracleDAL(Session);
                    OraDr = OraDAL.ReturnReader(Query, CommandType.Text);
                    if (OraDr.Read())
                    {
                      //  Write(PageName + ":- Session Assignment...", LogFilepath);
                        UsrResetPassKey = OraDr["PWD_KEY"].ToString().Trim();
                    }

                    OraDr.Close();
                    OraDr.Dispose();
                }
                else if (Session["General_DB"].ToString().Trim() == "2")
                {
                    SqlDAL = new SqlDAL(Session);
                    SqlDr = SqlDAL.ReturnReader(Query, CommandType.Text);
                    if (SqlDr.Read())
                    {
                        Write(PageName + ":- Session Assignment...", LogFilepath);
                        UsrResetPassKey = SqlDr["PWD_KEY"].ToString().Trim();

                    }


                    SqlDr.Close();
                    SqlDr.Dispose();

                }



                Query = "SELECT A.*,B.NO_RETRYS, B.PWD_REMAINDER, B.PWD_RENEWAL,D.PFIN_ID,E.IS_SUPER_ADMIN FROM RECON_USER_INFORMATION A, RECON_GENERAL_CONFIG B, RECON_USER_FIN C,RECON_FINANCIAL D,RECON_GROUP_INFORMATION E   WHERE  A.USER_DELETEFLAG = '1' AND UPPER(A.USER_NAME)='" + UserName + "' AND A.USER_ID=C.USER_ID AND C.FIN_ID= '" + FinId + "' AND D.FIN_ID=C.FIN_ID AND E.FIN_ID= C.FIN_ID AND A.USER_GROUP=E.GROUP_ID";
                if (Session["General_DB"].ToString().Trim() == "1")
                {
                    OraDAL = new OracleDAL(Session);
                    OraDr = OraDAL.ReturnReader(Query, CommandType.Text);
                    if (OraDr.Read())
                    {
                        Write(PageName + ":- Session Assignment...", LogFilepath);
                        Session["LDAP"] = OraDr["LDAP_FLAG"].ToString().Trim();
                        Session["BranchCode"] = OraDr["BRANCH_CODE"].ToString().Trim();
                        Session["UserId"] = OraDr["USER_ID"].ToString().Trim();
                        Session["UserGroup"] = OraDr["USER_GROUP"].ToString().Trim();
                        Session["ISSUPERADMIN"] = OraDr["IS_SUPER_ADMIN"].ToString().Trim();
                        Session["UserName"] = UserName.Trim().ToUpper();
                        UsrDetails = OraDr["USER_DESC"].ToString().Trim();
                        dataSplit = UsrDetails.Split(new char[] { '^' }, StringSplitOptions.RemoveEmptyEntries);
                        if ((dataSplit.Length == 3) || (dataSplit.Length == 2))
                        {
                            UsrFirstLast_Name = dataSplit[0].ToString();
                            UsrFirstLast_Name = UsrFirstLast_Name + " " + dataSplit[1].ToString();
                        }

                        else if (dataSplit.Length == 1)
                        {
                            UsrFirstLast_Name = dataSplit[0].ToString();
                        }
                        else
                        {
                            UsrFirstLast_Name = UserName.Trim().ToUpper();
                        }

                        Session["WelcomeUserName"] = UsrFirstLast_Name.ToString();
                        if (Session["LDAP"].ToString() == "N")
                        {
                            Session["UserDateTime"] = OraDr["USER_DATETIME"].ToString();
                            NoOfRetrys = OraDr["NO_RETRYS"].ToString().Trim();
                            UsrLoginStatus = OraDr["USER_LOGINSTATUS"].ToString().Trim();
                            TblPassword = OraDr["USER_PWD"].ToString();
                            UsrLoginRetry = Convert.ToInt16(OraDr["USER_LOGIN_RETRY"].ToString().Trim());
                            UsrData = OraDr["USER_DATA"].ToString();
                            DateQuery = "SELECT SYSDATE FROM DUAL";
                            Session["PwdRenewal"] = OraDr["PWD_RENEWAL"].ToString();
                            PwdRemainder = OraDr["PWD_REMAINDER"].ToString().Trim();
                            PwdExpiry = OraDr["USER_PWD_EXPIRY"].ToString().Trim();
                            FirstLoginFlag = OraDr["FIRST_LOGIN_FLAG"].ToString().Trim();
                            Session["PFinId"] = OraDr["PFIN_ID"].ToString().Trim();
                        }
                        else if (Session["LDAP"].ToString() == "Y")
                        {
                            Write(PageName + ":- login into LDAP User ...", LogFilepath);
                            LogFilepath = HttpContext.Current.Request.PhysicalApplicationPath + "Log\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy~") + UserName + ".txt";
                            Session["LogFileName"] = LogFilepath;
                            Session["PwdReminder"] = "";
                        }
                    }
                    else
                    {
                        Write(PageName + ":-" + msgConfig.GetXMLValues("L_MSG_1"), LogFilepath);
                        OraDr.Close();
                        OraDr.Dispose();
                        return msgConfig.GetXMLValues("L_MSG_1");
                    }
                    OraDr.Close();
                    OraDr.Dispose();
                }
                else if (Session["General_DB"].ToString().Trim() == "2")
                {
                    SqlDAL = new SqlDAL(Session);
                    SqlDr = SqlDAL.ReturnReader(Query, CommandType.Text);
                    if (SqlDr.Read())
                    {
                        Write(PageName + ":- Session Assignment...", LogFilepath);


                        UsrDetails = SqlDr["USER_DESC"].ToString().Trim();
                        dataSplit = UsrDetails.Split(new char[] { '^' }, StringSplitOptions.RemoveEmptyEntries);
                        if ((dataSplit.Length == 3) || (dataSplit.Length == 2))
                        {
                            UsrFirstLast_Name = dataSplit[0].ToString();
                            UsrFirstLast_Name = UsrFirstLast_Name + " " + dataSplit[1].ToString();
                        }

                        else if (dataSplit.Length == 1)
                        {
                            UsrFirstLast_Name = dataSplit[0].ToString();
                        }
                        else
                        {
                            UsrFirstLast_Name = UserName.Trim().ToUpper();
                        }
                        Session["BranchCode"] = SqlDr["BRANCH_CODE"].ToString().Trim();
                        Session["UserId"] = SqlDr["USER_ID"].ToString().Trim();
                        Session["UserGroup"] = SqlDr["USER_GROUP"].ToString().Trim();
                        Session["ISSUPERADMIN"] = SqlDr["IS_SUPER_ADMIN"].ToString().Trim();
                        Session["UserName"] = UserName.Trim().ToUpper();
                        Session["UserDateTime"] = SqlDr["USER_DATETIME"].ToString();
                        NoOfRetrys = SqlDr["NO_RETRYS"].ToString().Trim();
                        UsrLoginStatus = SqlDr["USER_LOGINSTATUS"].ToString().Trim();
                        TblPassword = SqlDr["USER_PWD"].ToString();
                        UsrLoginRetry = Convert.ToInt16(SqlDr["USER_LOGIN_RETRY"].ToString().Trim());
                        UsrData = SqlDr["USER_DATA"].ToString();
                        DateQuery = "CURRENT_TIMESTAMP";
                        Session["PwdRenewal"] = SqlDr["PWD_RENEWAL"].ToString();
                        PwdRemainder = SqlDr["PWD_REMAINDER"].ToString().Trim();
                        PwdExpiry = SqlDr["USER_PWD_EXPIRY"].ToString().Trim();
                        FirstLoginFlag = SqlDr["FIRST_LOGIN_FLAG"].ToString().Trim();
                        Session["PFinId"] = SqlDr["PFIN_ID"].ToString().Trim();
                    }

                    else
                    {
                        Write(PageName + ":-" + msgConfig.GetXMLValues("L_MSG_1"), LogFilepath);
                        SqlDr.Close();
                        SqlDr.Dispose();
                        return msgConfig.GetXMLValues("L_MSG_1");
                    }
                    SqlDr.Close();
                    SqlDr.Dispose();

                }

                if (Session["LDAP"].ToString() == "N")
                {
                    if (NoOfRetrys == "")
                        NoOfRetrys = "3";

                    //  Write(PageName + ":- DefaultUserList() Process", LogFilepath);
                    UsrPreent = DefaultUserList(UserName);

                    if (HttpContext.Current.Session["SUPERUSER_NAME"].ToString().Contains(Session["UserName"].ToString()) == false)
                    {
                        if (!UsrPreent)
                        {
                            if ((UsrLoginStatus == "1"))
                            {
                                Write(PageName + ":-" + msgConfig.GetXMLValues("L_MSG_3"), LogFilepath);
                                return msgConfig.GetXMLValues("L_MSG_3");
                            }

                            if ((UsrLoginStatus == "2"))
                            {
                                Write(PageName + ":-" + msgConfig.GetXMLValues("L_MSG_4"), LogFilepath);
                                return msgConfig.GetXMLValues("L_MSG_4");
                            }

                        }

                        if ((UsrLoginStatus == "5"))
                        {
                            Write(PageName + ":-" + msgConfig.GetXMLValues("L_MSG_21"), LogFilepath);
                            return msgConfig.GetXMLValues("L_MSG_21");
                        }

                        if ((UsrLoginStatus == "4"))
                        {
                            if (UsrResetPassKey == Password)
                            {
                                LogFilepath = HttpContext.Current.Request.PhysicalApplicationPath + "Log\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy~") + UserName + ".txt";
                                Session["LogFileName"] = LogFilepath;
                                Session["PwdReminder"] = "";
                                Session["Pwd"] = UsrResetPassKey;
                                return "FIRST LOGIN";
                            }
                            else
                            {
                                Write(PageName + ":-" + msgConfig.GetXMLValues("L_MSG_22"), LogFilepath);
                                return msgConfig.GetXMLValues("L_MSG_22");
                            }
                        }
                    }

                    if (Session["General_DB"].ToString().Trim() == "1")
                    {
                        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                        Query = "SELECT SALT_VALUE FROM RECON_PWD_SALT WHERE USER_NAME ='" + UserName + "'";
                        Salt = DAL.ReturnScalar(Query, CommandType.Text);
                        Session["Sal"] = Salt;
                    }
                    if (Session["General_DB"].ToString().Trim() == "2")
                    {
                        SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                        Query = "SELECT SALT_VALUE FROM RECON_PWD_SALT WHERE USER_NAME ='" + UserName + "'";
                        Salt = DAL.ReturnScalar(Query, CommandType.Text);
                    }

                    if (ed.SHA512(Password + Salt) != TblPassword)
                    {
                        if (!UsrPreent)
                        {
                            if ((Session["General_DB"].ToString().Trim() == "1") && (HttpContext.Current.Session["SUPERUSER_NAME"].ToString().Contains(Session["UserName"].ToString()) == false))
                            {
                                UsrLoginRetry = UsrLoginRetry + 1;
                                Query = "UPDATE RECON_USER_INFORMATION SET USER_LOGIN_RETRY=" + UsrLoginRetry + " WHERE USER_DELETEFLAG = '1' AND USER_ID='" + Session["UserId"].ToString() + "'";
                                //Write(PageName + "ChkLoginDetails -->" + Query, LogFilepath);
                                OraDAL = new OracleDAL(Session);
                                RowCount = OraDAL.ExecuteDML(Query, CommandType.Text);
                                //Write(PageName + "ChkLoginDetails -->" + RowCount + " Rows Affected", LogFilepath);

                                if ((UsrLoginRetry >= Convert.ToInt16(NoOfRetrys)) && (HttpContext.Current.Session["SUPERUSER_NAME"].ToString().Contains(Session["UserName"].ToString()) == false))
                                {
                                    RowCount = 0;
                                    Query = "UPDATE RECON_USER_INFORMATION SET USER_LOGINSTATUS=2 WHERE USER_DELETEFLAG = '1' AND USER_ID='" + Session["UserId"].ToString() + "'";
                                    // Write(PageName + "ChkLoginDetails -->" + Query, LogFilepath);
                                    OraDAL = new OracleDAL(Session);
                                    RowCount = OraDAL.ExecuteDML(Query, CommandType.Text);
                                    // Write(PageName + "ChkLoginDetails -->" + RowCount + " Rows Affected", LogFilepath);

                                    RowCount = 0;
                                    Query = "INSERT INTO RECON_USER_LOG_INFORMATION  VALUES ('" + Session["UserId"].ToString() + "','" + Session["UserGroup"].ToString() + "','','','2'," + DateQuery + ",'','LOGIN RETRY EXCEEDS LIMIT','')";
                                    // Write(PageName + "ChkLoginDetails -->" + Query, LogFilepath);
                                    OraDAL = new OracleDAL(Session);
                                    RowCount = OraDAL.ExecuteDML(Query, CommandType.Text);
                                    //  Write(PageName + "ChkLoginDetails -->" + RowCount + " Rows Affected", LogFilepath);

                                    Write(PageName + ":-" + msgConfig.GetXMLValues("L_MSG_5"), LogFilepath);
                                    return msgConfig.GetXMLValues("L_MSG_5");
                                }
                            }

                            else if (Session["General_DB"].ToString().Trim() == "2")
                            {
                                UsrLoginRetry = UsrLoginRetry + 1;
                                Query = "UPDATE RECON_USER_INFORMATION SET USER_LOGIN_RETRY=" + UsrLoginRetry + " WHERE USER_DELETEFLAG = '1' AND USER_ID='" + Session["UserId"].ToString() + "'";
                                // Write(PageName + "ChkLoginDetails -->" + Query, LogFilepath);
                                SqlDAL = new SqlDAL(Session);
                                RowCount = SqlDAL.ExecuteDML(Query, CommandType.Text);
                                // Write(PageName + "ChkLoginDetails -->" + RowCount + " Rows Affected", LogFilepath);

                                if (UsrLoginRetry >= Convert.ToInt16(NoOfRetrys))
                                {
                                    RowCount = 0;
                                    Query = "UPDATE RECON_USER_INFORMATION SET USER_LOGINSTATUS=2 WHERE USER_DELETEFLAG = '1' AND USER_ID='" + Session["UserId"].ToString() + "'";
                                    //  Write(PageName + "ChkLoginDetails -->" + Query, LogFilepath);
                                    SqlDAL = new SqlDAL(Session);
                                    RowCount = SqlDAL.ExecuteDML(Query, CommandType.Text);
                                    // Write(PageName + "ChkLoginDetails -->" + RowCount + " Rows Affected", LogFilepath);

                                    RowCount = 0;
                                    Query = "INSERT INTO RECON_USER_LOG_INFORMATION  VALUES ('" + Session["UserId"].ToString() + "','" + Session["UserGroup"].ToString() + "','','','2'," + DateQuery + ",'','LOGIN RETRY EXCEEDS LIMIT','')";
                                    //  Write(PageName + "ChkLoginDetails -->" + Query, LogFilepath);
                                    SqlDAL = new SqlDAL(Session);
                                    RowCount = SqlDAL.ExecuteDML(Query, CommandType.Text);
                                    // Write(PageName + "ChkLoginDetails -->" + RowCount + " Rows Affected", LogFilepath);

                                    Write(PageName + ":-" + msgConfig.GetXMLValues("L_MSG_5"), LogFilepath);
                                    return msgConfig.GetXMLValues("L_MSG_5");
                                }
                            }
                        }
                        Write(PageName + ":-" + msgConfig.GetXMLValues("L_MSG_2"), LogFilepath);
                        return msgConfig.GetXMLValues("L_MSG_2");
                    }

                    //if (UsrData != LIC.EncryptServerKey( Session["UserId"].ToString().Trim() + "sTaRrEcOn" + Microsoft.VisualBasic.Strings.Format( Session["UserDateTime"].ToString().Trim(), "dd-MMM-yyyy")))//Check valid user or not
                    //{
                    //    log.Write(PageName + ":-" + msgConfig.GetXMLValues("L_MSG_6"), LogFilepath);
                    //    return msgConfig.GetXMLValues("L_MSG_6");
                    //}

                    // Write(PageName + "ChkLoginDetails --> Creating Seperate log file For the USER", LogFilepath);
                    LogFilepath = HttpContext.Current.Request.PhysicalApplicationPath + "Log\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy~") + UserName + ".txt";
                    Session["LogFileName"] = LogFilepath;

                    Session["Pwd"] = ed.EncryptText(Password.Trim());
                    Session["PwdReminder"] = "";
                    if ((FirstLoginFlag == "Y") && (HttpContext.Current.Session["SUPERUSER_NAME"].ToString().Contains(Session["UserName"].ToString()) == false))
                        return "FIRST LOGIN";

                    Write(PageName + ":- Check Password Expiry...", LogFilepath);
                    if ((PwdRemainder != "") && (HttpContext.Current.Session["SUPERUSER_NAME"].ToString().Contains(Session["UserName"].ToString()) == false))
                    {
                        DateTime ExpiryDate = Convert.ToDateTime(PwdExpiry);
                        Session["Pwd_Expiry"] = "N";
                        if (ExpiryDate < System.DateTime.Now)
                        {
                            Session["Pwd_Expiry"] = "Y";
                            Write(PageName + ":-Pwd Expired...", LogFilepath);
                            return "PASSWORD EXPIRED";
                        }
                        DateTime pedate = new DateTime();
                        pedate = Convert.ToDateTime(PwdExpiry.ToString());

                        TimeSpan ts = new TimeSpan();
                        ts = pedate.Subtract(DateTime.Now);

                        if (ts.Days <= Convert.ToInt32(PwdRemainder))
                        {
                            Session["PwdReminder"] = DateTime.Now.AddDays(ts.Days).ToString("dd/MM/yyyy");
                        }
                    }
                    //----------------------------------Checking con current user login status----------------------------------------------------------
                    if (File.Exists(HttpContext.Current.Request.PhysicalApplicationPath + "\\License.lic") == false)
                    {

                        Write(PageName + ":-License File Not Found...", LogFilepath);
                        return msgConfig.GetXMLValues("LIC_MSG_1");
                    }

                    string keyDataValue = LIC.readLicenseFile(HttpContext.Current.Request.PhysicalApplicationPath + "\\License.lic");
                    if (keyDataValue == "")
                    {
                        Write(PageName + ":- License File Key Datas Not Found...", LogFilepath);
                        return msgConfig.GetXMLValues("LIC_MSG_2");
                    }
                    string licenseKey = LIC.getKeyValue(keyDataValue, "[LICENSE_KEY]", "LicenseKey");
                    if (LIC.getKeyValue(keyDataValue, "[INST_" + FinId + "]", "CON_USER_ACCESS") == "")
                    {
                        Write(PageName + ":- License file Continous Login user access details is missing...", LogFilepath);
                        return msgConfig.GetXMLValues("LIC_MSG_6");
                    }

                    else
                    {
                        string Con_User_access = LIC.getKeyValue(keyDataValue, "[INST_" + FinId + "]", "CON_USER_ACCESS");
                        if (Session["General_DB"].ToString().Trim() == "1")
                        {
                            OraDAL = new OracleDAL(Session);
                            Query = "SELECT COUNT(1) FROM RECON_USER_INFORMATION WHERE USER_LOGINSTATUS='1' AND USER_DELETEFLAG='1'";
                            if (int.Parse(Con_User_access) <= int.Parse(OraDAL.ReturnScalar(Query, CommandType.Text)))
                            {
                                Write(PageName + ":- Exceeds the concurrent user access limit.. please wait for some time and try....!", LogFilepath);
                                return msgConfig.GetXMLValues("LIC_MSG_7");
                            }
                        }
                        else if (Session["General_DB"].ToString().Trim() == "2")
                        {
                            SqlDAL = new SqlDAL(Session);
                            Query = "SELECT COUNT(1) FROM RECON_USER_INFORMATION WHERE USER_LOGINSTATUS='1' AND USER_DELETEFLAG='1'";
                            if (int.Parse(Con_User_access) <= int.Parse(SqlDAL.ReturnScalar(Query, CommandType.Text)))
                            {
                                Write(PageName + ":- Exceeds the concurrent user access limit.. please wait for some time and try....!", LogFilepath);
                                return msgConfig.GetXMLValues("LIC_MSG_7");
                            }
                        }
                    }
                    ///--------------------------------------------------------------------------------------------
                }
                return "SUCCESS";
            }
            catch (Exception ex)
            {
                Write(PageName + "ChkLoginDetails Exception -->" + ex.Message, LogFilepath);
                return ex.Message;
            }
        }
        public void UpdateLoginDetails(string PageName, string UserName)
        {
            string[] UpdateQuery = new string[3];
            Write(PageName + ":- UpdateLoginDetails() Start...");
            bool UsrPreent = DefaultUserList(UserName);
            int RowCount = 0;
            string DateQuery = string.Empty;
            if (Session["General_DB"].ToString().Trim() == "1")
                DateQuery = "(SELECT SYSDATE FROM DUAL)";
            else if (Session["General_DB"].ToString().Trim() == "2")
                DateQuery = "CURRENT_TIMESTAMP";

            UpdateQuery[0] = "INSERT INTO RECON_USER_LOG_INFORMATION (USER_ID,USER_GROUP,USER_LOGIN_TIME,USER_LOGINSTATUS) VALUES ('" + Session["UserId"].ToString() + "','" + Session["UserGroup"].ToString() + "'," + DateQuery + ",1)";

            if (!UsrPreent)
                UpdateQuery[1] = "UPDATE RECON_USER_INFORMATION SET SESSION_ID='" + Session.SessionID.ToString() + "',USER_LOGINSTATUS=0,USER_LOGIN_RETRY=0,FIRST_LOGIN_FLAG='N' WHERE UPPER(USER_NAME) = '" + UserName.Trim().ToUpper() + "' AND USER_LOGINSTATUS=0";
            else
                UpdateQuery[1] = "UPDATE RECON_USER_INFORMATION SET SESSION_ID='" + Session.SessionID.ToString() + "',USER_LOGINSTATUS=0,USER_LOGIN_RETRY=0,FIRST_LOGIN_FLAG='N' WHERE UPPER(USER_NAME) = '" + UserName.Trim().ToUpper() + "'";

            UpdateQuery[2] = "SELECT MAX(USER_LOGIN_TIME) FROM RECON_USER_LOG_INFORMATION WHERE USER_ID = '" + Session["UserId"].ToString().Trim() + "'";

          //  Write(PageName + "ChkLoginDetails -->" + UpdateQuery[0].ToString());
            if (Session["General_DB"].ToString().Trim() == "1")
            {
                OraDAL = new OracleDAL(Session);
                RowCount = OraDAL.ExecuteDML(UpdateQuery[0].ToString(), CommandType.Text);
               // Write(PageName + "ChkLoginDetails -->" + RowCount + " Rows Affected");

              //  Write(PageName + "ChkLoginDetails -->" + UpdateQuery[1].ToString());
                RowCount = 0;
                RowCount = OraDAL.ExecuteDML(UpdateQuery[1].ToString(), CommandType.Text);
               // Write(PageName + "ChkLoginDetails -->" + RowCount + " Rows Affected");

              //  Write(PageName + "ChkLoginDetails -->" + UpdateQuery[2].ToString());
                Session["LastViewed"] = Convert.ToString(OraDAL.ReturnScalar(UpdateQuery[2], CommandType.Text));
            }
            else if (Session["General_DB"].ToString().Trim() == "2")
            {
                SqlDAL = new SqlDAL(Session);
                RowCount = SqlDAL.ExecuteDML(UpdateQuery[0].ToString(), CommandType.Text);
               // Write(PageName + "ChkLoginDetails -->" + RowCount + " Rows Affected");

                RowCount = 0;
               // Write(PageName + "ChkLoginDetails -->" + UpdateQuery[1].ToString());
                RowCount = SqlDAL.ExecuteDML(UpdateQuery[1].ToString(), CommandType.Text);
              //  Write(PageName + "ChkLoginDetails -->" + RowCount + " Rows Affected");

               // Write(PageName + "ChkLoginDetails -->" + UpdateQuery[2].ToString());
                Session["LastViewed"] = Convert.ToString(SqlDAL.ReturnScalar(UpdateQuery[2], CommandType.Text));


            }

            Write(PageName + ":- UpdateLoginDetails() Completed...");
        }
        public void UpdateBrowserTab(string PageName, string UserName, string tabId)
        {
            string[] UpdateQuery = new string[3];
            Write(PageName + ":- UpdateBrowserTab() Start...");
            bool UsrPreent = DefaultUserList(UserName);
            int RowCount = 0;
            string DateQuery = string.Empty;

            if (!UsrPreent)
                UpdateQuery[1] = "UPDATE RECON_USER_INFORMATION SET CURR_TAB_ID='" + tabId + "' WHERE UPPER(USER_NAME) = '" + UserName.Trim().ToUpper() + "' AND USER_LOGINSTATUS=0";
            else
                UpdateQuery[1] = "UPDATE RECON_USER_INFORMATION SET CURR_TAB_ID='" + tabId + "' WHERE UPPER(USER_NAME) = '" + UserName.Trim().ToUpper() + "'";

            //  Write(PageName + "ChkLoginDetails -->" + UpdateQuery[0].ToString());
            if (Session["General_DB"].ToString().Trim() == "1")
            {
                OraDAL = new OracleDAL(Session);
                RowCount = 0;
                RowCount = OraDAL.ExecuteDML(UpdateQuery[1].ToString(), CommandType.Text);
            }
            else if (Session["General_DB"].ToString().Trim() == "2")
            {
                SqlDAL = new SqlDAL(Session);
                RowCount = 0;
                RowCount = SqlDAL.ExecuteDML(UpdateQuery[1].ToString(), CommandType.Text);
            }

            Write(PageName + ":- UpdateBrowserTab() Completed...");
        }
        public string CheckingSetupExpiry(string LogFilepath)
        {
            string Query = string.Empty;
            string GetDBdate = string.Empty;
            if (Session["General_DB"].ToString().Trim() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = " SELECT TO_CHAR(SYSDATE) FROM DUAL";
                GetDBdate = DAL.ReturnScalar(Query, CommandType.Text);
            }
            else if (Session["General_DB"].ToString().Trim() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT DISTINCT CONVERT(DATE,GETDATE(),103) FROM SYS.OBJECTS";
                GetDBdate = DAL.ReturnScalar(Query, CommandType.Text);
            }
            DateTime ExpDate = Convert.ToDateTime(HttpContext.Current.Session["SETUPEXPIRYDATE"]);
            DateTime DBDate = Convert.ToDateTime(GetDBdate);
            DateTime AppDate = Convert.ToDateTime(DateTime.Today);

            Write("DP:- DATE TIME Checking ..! : SR : " + AppDate + ", DB : " + DBDate + ", AMC : " + ExpDate, LogFilepath);
            if (ExpDate <= AppDate)
            {
                Write("DP:- Setup Verification Checking with ExpDate <= AppDate..!", LogFilepath);
                return msgConfig.GetXMLValues("L_MSG_9");
            }
            else if (ExpDate <= DBDate)
            {
                Write("DP:- Setup Verification Checking with ExpDate <= DBDate..!", LogFilepath);
                return msgConfig.GetXMLValues("L_MSG_9");

            }
            else
            {
                Write("DP:- Setup Verification Checking is Success..!", LogFilepath);
                return "SUCCESS";
            }
        }
        //public void PCIComplianceDetails(string PageName)
        //{
        //    Write(PageName + ":- PCIComplianceDetails() Start...");
        //    Query = "SELECT * FROM RECON_CONFIG_PCI WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "'";
        //    Write(PageName + "PCIComplianceDetails -->" + Query);

        //    Session["PCI_FLAG"] = "";
        //    Session["PCI_MASK_CHAR"] = "";
        //    Session["PCI_ALGORITHM"] = "";
        //    Session["PCI_ENCRYPT_KEY"] = "";

        //    if (Session["General_DB"].ToString().Trim() == "1")
        //    {
        //        OraDAL = new OracleDAL(Session);
        //        OraDr = OraDAL.ReturnReader(Query, CommandType.Text);
        //        if (OraDr.Read())
        //        {
        //            Session["PCI_ENCRYPT"] = OraDr["PCI_FLAG"].ToString().Trim();
        //            Session["PCI_MASK_CHAR"] = OraDr["PCI_MASK_CHAR"].ToString().Trim();
        //            Session["PCI_ALGORITHM"] = OraDr["PCI_ALGORITHM"].ToString().Trim();
        //            Session["PCI_ENCRYPT_KEY"] = OraDr["PCI_ENCRYPT_KEY"].ToString().Trim();
        //        }

        //        OraDr.Close();
        //        OraDr.Dispose();
        //    }
        //    else if (Session["General_DB"].ToString().Trim() == "2")
        //    {
        //        SqlDAL = new SqlDAL(Session);
        //        SqlDr = SqlDAL.ReturnReader(Query, CommandType.Text);
        //        if (SqlDr.Read())
        //        {
        //            Session["PCI_ENCRYPT"] = SqlDr["PCI_FLAG"].ToString().Trim();
        //            Session["PCI_MASK_CHAR"] = SqlDr["PCI_MASK_CHAR"].ToString().Trim();
        //            Session["PCI_ALGORITHM"] = SqlDr["PCI_ALGORITHM"].ToString().Trim();
        //            Session["PCI_ENCRYPT_KEY"] = SqlDr["PCI_ENCRYPT_KEY"].ToString().Trim();
        //        }
        //        SqlDr.Close();
        //        SqlDr.Dispose();

        //    }

        //}

        public string ChangePwd(string NewPwd, string UserID, string PageName)
        {
            string Password = string.Empty;
            string Result = string.Empty;

            EncryptDecrypt.EncryptDecrypt ende = new EncryptDecrypt.EncryptDecrypt();
            Random random = new Random();
            string val = random.Next(1000, 9999).ToString();

            Query = "SELECT COUNT(USER_PWD) FROM RECON_USER_PWD WHERE USER_PWD = '" + ende.SHA512(NewPwd.Trim() + val) + "' AND USER_ID='" + UserID + "'";
            if (Session["General_DB"].ToString().Trim() == "1")
            {
                OraDAL = new OracleDAL(Session);
                Password = OraDAL.ReturnScalar(Query, CommandType.Text);
            }
            else if (Session["General_DB"].ToString().Trim() == "2")
            {
                SqlDAL = new SqlDAL(Session);
                Password = SqlDAL.ReturnScalar(Query, CommandType.Text);
            }

            if (Password == "0")
            {
                Write(PageName + ":- ChangePwd() Start...");
                int RowCount = 0;
                if (Session["General_DB"].ToString().Trim() == "1")
                {
                    OraDAL = new OracleDAL(Session);
                   // Write(PageName + "Inserting into Password History -->" + Query);
                    Query = "INSERT INTO RECON_USER_PWD VALUES ('" + UserID + "','" + ende.SHA512(NewPwd.Trim() + val) + "',SYSDATE)";
                    OraDAL.ExecuteDML(Query, CommandType.Text);
                   // Write(PageName + "Deleting last 4 Password -->" + Query);
                    Query = "DELETE FROM RECON_USER_PWD WHERE USER_ID='" + Session["UserId"].ToString() + "' AND USER_DATETIME NOT IN (SELECT USER_DATETIME FROM ( SELECT USER_DATETIME FROM RECON_USER_PWD ORDER BY USER_DATETIME  DESC )WHERE ROWNUM <=4)";
                    OraDAL.ExecuteDML(Query, CommandType.Text);
                    //Query = "UPDATE RECON_USER_INFORMATION SET USER_PWD='" + ed.EncryptText(NewPwd) + "',FIRST_LOGIN_FLAG = 'N',USER_LOGINSTATUS = 0,USER_PWD_EXPIRY=SYSDATE+" + Convert.ToInt32(Session["PwdRenewal"].ToString().Trim()) + " WHERE UPPER(USER_NAME) = '" + Session["UserName"].ToString() + "' AND USER_PWD='" + Session["Pwd"].ToString() + "'";
                    Query = "UPDATE RECON_USER_INFORMATION SET USER_PWD='" + ende.SHA512(NewPwd.Trim() + val) + "',FIRST_LOGIN_FLAG = 'N',USER_LOGINSTATUS = 0,USER_PWD_EXPIRY=SYSDATE+" + Convert.ToInt32(Session["PwdRenewal"].ToString().Trim()) + " WHERE UPPER(USER_NAME) = '" + Session["UserName"].ToString() + "'";
                   // Write(PageName + "ChangePwd -->" + Query);
                    RowCount = OraDAL.ExecuteDML(Query, CommandType.Text);
                   // Write(PageName + "ChkLoginDetails -->" + RowCount + " Rows Affected");

                    // ------ Added on Apr 13, 22
                    Query = "SELECT * FROM RECON_USER_INFORMATION WHERE UPPER(USER_NAME) = '" + Session["UserName"].ToString() + "'";
                    OracleDataReader oDReader = OraDAL.ReturnReader(Query, CommandType.Text);

                    if (oDReader.Read())
                    {



                        Query = "SELECT USER_PWD FROM RECON_PWD_HASHED WHERE UPPER(USER_NAME) = '" + Session["UserName"].ToString() + "'";
                        var tempPwdHashed = OraDAL.ReturnScalar(Query, CommandType.Text);

                        if (tempPwdHashed != null)
                        {
                            Query = "UPDATE RECON_PWD_HASHED SET USER_PWD='" + ende.SHA512(NewPwd.Trim() + val) + "' WHERE USER_ID='" + UserID + "' AND  UPPER(USER_NAME) = '" + Session["UserName"].ToString() + "'";
                            OraDAL.ExecuteDML(Query, CommandType.Text);
                        }
                        else
                        {

                            Query = "INSERT INTO RECON_PWD_HASHED (FIN_ID,USER_ID,USER_NAME,USER_PWD,USER_DELETEFLAG,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,LDAP_FLAG,ACTIVE_STATUS) values ('" + Session["FinID"].ToString() + "','" + UserID + "','" + Session["UserName"].ToString() + "','" + ende.SHA512(NewPwd.Trim() + val) + "','1','" + oDReader["STATUS"].ToString().Trim() + "','" + oDReader["MAKER_ID"].ToString().Trim() + "','" + string.Empty + "',SYSDATE,'" + string.Empty + "','" + oDReader["REASON_CODE"].ToString().Trim() + "','" + oDReader["REMARKS"].ToString().Trim() + "','" + oDReader["LDAP_FLAG"].ToString().Trim() + "','" + oDReader["ACTIVE_STATUS"].ToString().Trim() + "')";
                            OraDAL.ExecuteDML(Query, CommandType.Text);
                        }

                        Query = "SELECT USER_PWD FROM RECON_USER_INFORMATION_TEMP WHERE UPPER(USER_NAME) = '" + Session["UserName"].ToString() + "'";
                        var tempUserInfoTmp = OraDAL.ReturnScalar(Query, CommandType.Text);

                        if (tempUserInfoTmp != null)
                        {
                            Query = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_PWD='" + ende.SHA512(NewPwd.Trim() + val) + "',FIRST_LOGIN_FLAG = 'N',USER_LOGINSTATUS = 0,USER_PWD_EXPIRY=SYSDATE+" + Convert.ToInt32(Session["PwdRenewal"].ToString().Trim()) + " WHERE UPPER(USER_NAME) = '" + Session["UserName"].ToString() + "'";
                            // Write(PageName + "ChangePwd -->" + Query);
                            OraDAL.ExecuteDML(Query, CommandType.Text);
                            // Write(PageName + "ChkLoginDetails -->" + RowCount + " Rows Affected"); 
                        }
                        else
                        {
                            // TODO: add Inser
                            Query = "INSERT INTO RECON_USER_INFORMATION_TEMP (USER_ID,USER_NAME,USER_PWD,USER_DESC,USER_DATETIME,USER_DELETEFLAG,USER_MAILID,USER_LOGINSTATUS,USER_PWD_EXPIRY,USER_GROUP,BRANCH_CODE,SESSION_ID,FIRST_LOGIN_FLAG,USER_DATA,USER_LOGIN_RETRY,USER_SEC_QN,USER_SEC_ANS,MER_ID,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS,LDAP_FLAG,ACTIVE_STATUS)VALUES ('" + UserID + "','" + Session["UserName"].ToString() + "','" + ende.SHA512(NewPwd.Trim() + val) + "','" + oDReader["USER_DESC"].ToString().Trim() + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "','1','" + oDReader["USER_MAILID"].ToString().Trim() + "',0, sysdate+(select nvl(pwd_renewal,0) from RECON_GENERAL_CONFIG),'" + oDReader["USER_GROUP"].ToString().Trim() + "','" + oDReader["BRANCH_CODE"].ToString().Trim() + "','','Y','" + UserID + "sTaRrEcOn" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") + "','0','" + oDReader["USER_SEC_QN"].ToString().Trim() + "','" + oDReader["USER_SEC_ANS"].ToString().Trim() + "','" + oDReader["MER_ID"].ToString().Trim() + "','" + oDReader["STATUS"].ToString().Trim() + "','" + oDReader["MAKER_ID"].ToString().Trim() + "','" + string.Empty + "',SYSDATE,'" + string.Empty + "','" + oDReader["REASON_CODE"].ToString().Trim() + "','" + oDReader["REMARKS"].ToString().Trim() + "','" + oDReader["LDAP_FLAG"].ToString().Trim() + "','" + oDReader["ACTIVE_STATUS"].ToString().Trim() + "')";
                            OraDAL.ExecuteDML(Query, CommandType.Text);
                            // Write(PageName + "ChkLoginDetails -->" + RowCount + " Rows Affected"); 
                        }
                    }
                    oDReader.Close();
                    oDReader.Dispose();


                    Query = "SELECT SALT_VALUE FROM RECON_PWD_SALT WHERE USER_NAME ='" + Session["UserName"].ToString() + "'";
                    var tempSalt = OraDAL.ReturnScalar(Query, CommandType.Text);
                    if (tempSalt != "")
                    {
                        Query = "UPDATE RECON_PWD_SALT SET SALT_VALUE='" + val + "' WHERE USER_ID='" + UserID + "' AND  UPPER(USER_NAME) = '" + Session["UserName"].ToString() + "'";
                        OraDAL.ExecuteDML(Query, CommandType.Text);
                    }
                    else
                    {
                        Query = "INSERT INTO RECON_PWD_SALT (USER_ID,USER_NAME,SALT_VALUE) VALUES ('" + UserID + "','" + Session["UserName"].ToString() + "','" + val + "')";
                        OraDAL.ExecuteDML(Query, CommandType.Text);
                    }
                }
                else if (Session["General_DB"].ToString().Trim() == "2")
                {
                    SqlDAL = new SqlDAL(Session);
                    Query = "INSERT INTO RECON_USER_PWD VALUES ('" + UserID + "','" + ende.SHA512(NewPwd.Trim() + val) + "',GETDATE())";
                    SqlDAL.ExecuteDML(Query, CommandType.Text);
                    Query = "DELETE FROM RECON_USER_PWD WHERE USER_ID='" + Session["UserId"].ToString() + "' AND USER_DATETIME NOT IN (SELECT top 4 USER_DATETIME FROM RECON_USER_PWD ORDER BY USER_DATETIME  DESC )";
                    SqlDAL.ExecuteDML(Query, CommandType.Text);
                    // Query = "UPDATE RECON_USER_INFORMATION SET USER_PWD='" + ed.EncryptText(NewPwd) + "',FIRST_LOGIN_FLAG = 'N',USER_LOGINSTATUS = 0,USER_PWD_EXPIRY=DATEADD(dd," + Convert.ToInt32(Session["PwdRenewal"].ToString().Trim()) + ", GETDATE()) WHERE UPPER(USER_NAME) = '" + Session["UserName"].ToString() + "' AND USER_PWD='" + Session["Pwd"].ToString() + "'";
                    Query = "UPDATE RECON_USER_INFORMATION SET USER_PWD='" + ende.SHA512(NewPwd.Trim() + val) + "',FIRST_LOGIN_FLAG = 'N',USER_LOGINSTATUS = 0,USER_PWD_EXPIRY=DATEADD(dd," + Convert.ToInt32(Session["PwdRenewal"].ToString().Trim()) + ", GETDATE()) WHERE UPPER(USER_NAME) = '" + Session["UserName"].ToString() + "' AND USER_ID='" + UserID + "'";
                    Write(PageName + "ChangePwd -->" + Query);
                    //SqlDAL = new SqlDAL(Session);
                    RowCount = SqlDAL.ExecuteDML(Query, CommandType.Text);
                  //  Write(PageName + "ChkLoginDetails -->" + RowCount + " Rows Affected");


                    Query = "UPDATE RECON_PWD_HASHED SET USER_PWD='" + ende.SHA512(NewPwd.Trim() + val) + "' WHERE USER_ID='" + UserID + "' AND  UPPER(USER_NAME) = '" + Session["UserName"].ToString() + "'";
                    SqlDAL.ExecuteDML(Query, CommandType.Text);

                    Query = "UPDATE RECON_USER_INFORMATION_TEMP SET USER_PWD='" + ende.SHA512(NewPwd.Trim() + val) + "',FIRST_LOGIN_FLAG = 'N',USER_LOGINSTATUS = 0,USER_PWD_EXPIRY=GETDATE()+" + Convert.ToInt32(Session["PwdRenewal"].ToString().Trim()) + " WHERE UPPER(USER_NAME) = '" + Session["UserName"].ToString() + "'";
                    // Write(PageName + "ChangePwd -->" + Query);
                    SqlDAL.ExecuteDML(Query, CommandType.Text);
                    // Write(PageName + "ChkLoginDetails -->" + RowCount + " Rows Affected");
                    Query = "UPDATE RECON_PWD_SALT SET SALT_VALUE='" + val + "' WHERE USER_ID='" + UserID + "' AND  UPPER(USER_NAME) = '" + Session["UserName"].ToString() + "'";
                    SqlDAL.ExecuteDML(Query, CommandType.Text);
                }
                Write(PageName + ":- ChangePwd() Completed...");
            }
            else
            {
                //Write(PageName + ":- ChangePwd() Last Four Password should not be entered...");
                Result = "Last Four Password should not be entered...";
            }
            return Result;
        }

    

        public string ForgetePwd(string UserName, string UserQn, string UserAns, string PageName, string UserAction, string LogFilePath)
        {
            Write(PageName + ":- ForgetePwd() Start...", LogFilePath);
            // Session["General_DB"] = "1";
            if (UserAction == "FgtPwd")
            { Query = "SELECT USER_ID FROM RECON_USER_INFORMATION WHERE USER_DELETEFLAG=1 AND UPPER(USER_NAME)  = '" + UserName + "'"; }
            else if (UserAction == "UsrChk")
            { Query = "SELECT COUNT(1) FROM RECON_USER_INFORMATION WHERE USER_DELETEFLAG=1 AND UPPER(USER_NAME)  = '" + UserName + "'"; }
            else if (UserAction == "UsrStatusChk")
            { Query = "SELECT USER_LOGINSTATUS FROM RECON_USER_INFORMATION WHERE USER_DELETEFLAG=1 AND UPPER(USER_NAME)  = '" + UserName + "'"; }
            else if (UserAction == "FinChk")
            { Query = "SELECT COUNT(1) FROM RECON_FINANCIAL WHERE UPPER(FIN_NAME)  = '" + UserAns + "'"; }
            else if (UserAction == "PwdUsrChk")
            { Query = "SELECT COUNT(1) FROM RECON_PWD_RESET WHERE STATUS = 'N' AND UPPER(USER_NAME)  = '" + UserName + "'"; }
            else if (UserAction == "PwdChk")
            { //Query = "SELECT USER_PWD FROM RECON_USER_INFORMATION WHERE USER_DELETEFLAG=1 AND UPPER(USER_NAME)  = '" + UserName + "' AND USER_PWD = '" + ed.EncryptText(UserAns) + "'"; }
                Query = "SELECT USER_PWD FROM RECON_USER_INFORMATION WHERE USER_DELETEFLAG=1 AND UPPER(USER_NAME)  = '" + UserName + "'";
            }

            else if (UserAction == "FinUsrChk")
            { Query = "SELECT COUNT(1) FROM RECON_USER_FIN WHERE FIN_ID = '" + UserAns + "' AND USER_ID IN (SELECT USER_ID FROM RECON_USER_INFORMATION WHERE UPPER(USER_NAME) = '" + UserName + "')"; }
            else if (UserAction == "UnlockPwd")
            { //Query = "UPDATE RECON_USER_INFORMATION SET SESSION_ID='" + Session.SessionID.ToString() + "',USER_LOGINSTATUS=0,USER_LOGIN_RETRY=0 WHERE UPPER(USER_NAME) = '" + UserName + "' AND USER_SEC_QN='" + ed.EncryptText(UserQn.Trim()) + "' AND USER_SEC_ANS='" + ed.EncryptText(UserAns.Trim()) + "'"; }
                Query = "UPDATE RECON_USER_INFORMATION SET SESSION_ID='" + Session.SessionID.ToString() + "',USER_LOGINSTATUS=0,USER_LOGIN_RETRY=0 WHERE UPPER(USER_NAME) = '" + UserName + "'";
            }
              

            string Password = string.Empty;
            string Result = string.Empty;
            string LoginStatus = string.Empty;
            string PwdResetStatus = string.Empty;

            Write(PageName + "ForgetePwd -->" + Query, LogFilePath);
            if (UserAction == "FgtPwd")
            {
                if (Session["General_DB"].ToString().Trim() == "1")
                {
                    OraDAL = new OracleDAL(Session);
                    Password = OraDAL.ReturnScalar(Query, CommandType.Text);
                    if (Password!=null && Password!="")
                    {
                        LoginStatus = OraDAL.ReturnScalar("SELECT USER_LOGINSTATUS FROM RECON_USER_INFORMATION WHERE USER_ID='" + Password + "'", CommandType.Text);
                        PwdResetStatus = OraDAL.ReturnScalar("SELECT COUNT(1) FROM RECON_PWD_RESET WHERE PWD_RESET_FLAG = 'N' AND USER_ID  = '" + Password + "'", CommandType.Text); 
                        if (LoginStatus=="5")
                        {
                            if (Convert.ToInt32(PwdResetStatus) > 0)
                            {
                                // do nothing
                            }
                            else
                            {
                                Query = "INSERT INTO RECON_PWD_RESET (USER_ID,USER_NAME,REQ_DATE,PWD_RESET_FLAG,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE) VALUES ('" + Password + "','" + UserName.ToUpper() + "', SYSDATE,'N','P','USER_REQ','USER_REQ',to_char(sysdate,'dd-MON-yyyy'),to_char(sysdate,'dd-MON-yyyy'))";
                                Result = OraDAL.ExecuteDML(Query, CommandType.Text).ToString();
                            }
                            Password = "SUCCESS";
                        }
                        else{
                            Query = "INSERT INTO RECON_PWD_RESET (USER_ID,USER_NAME,REQ_DATE,PWD_RESET_FLAG,STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE) VALUES ('" + Password + "','" + UserName.ToUpper() + "', SYSDATE,'N','P','USER_REQ','USER_REQ',to_char(sysdate,'dd-MON-yyyy'),to_char(sysdate,'dd-MON-yyyy'))";
                            Result = OraDAL.ExecuteDML(Query, CommandType.Text).ToString();
                            Query = "UPDATE RECON_USER_INFORMATION SET USER_LOGINSTATUS = 5 WHERE USER_ID = '" + Password + "'";
                            Result = OraDAL.ExecuteDML(Query, CommandType.Text).ToString();
                            Password = "SUCCESS";
                        }
                    }
                    else{
                        Password = "";
                    }
                    
                }
                else if (Session["General_DB"].ToString().Trim() == "2")
                {
                    SqlDAL = new SqlDAL(Session);
                    Password = SqlDAL.ReturnScalar(Query, CommandType.Text);
                    Query = "INSERT INTO RECON_PWD_RESET (USER_ID,USER_NAME,REQ_DATE,PWD_RESET_FLAG,STATUS) VALUES ('" + Password + "','" + UserName.ToUpper() + "', GETDATE(),'N','N')";
                    Result = SqlDAL.ExecuteDML(Query, CommandType.Text).ToString();
                    Query = "UPDATE RECON_USER_INFORMATION SET USER_LOGINSTATUS = 5 WHERE USER_ID = '" + Password + "'";
                    Result = SqlDAL.ExecuteDML(Query, CommandType.Text).ToString();
                    Password = "SUCCESS";
                }

            }
            else if (UserAction == "UnlockPwd")
            {
                if (Session["General_DB"].ToString().Trim() == "1")
                {
                    OraDAL = new OracleDAL(Session);
                    Password = OraDAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                else if (Session["General_DB"].ToString().Trim() == "2")
                {
                    SqlDAL = new SqlDAL(Session);
                    Password = SqlDAL.ExecuteDML(Query, CommandType.Text).ToString();
                }
                if (Convert.ToInt32(Password) <= 0)
                    Password = "";
            }
            else
            {
                if (Session["General_DB"].ToString().Trim() == "1")
                {
                    OraDAL = new OracleDAL(Session);
                    Password = OraDAL.ReturnScalar(Query, CommandType.Text);
                }
                else if (Session["General_DB"].ToString().Trim() == "2")
                {
                    SqlDAL = new SqlDAL(Session);
                    Password = SqlDAL.ReturnScalar(Query, CommandType.Text);
                }
            }
            Write(PageName + ":- ForgetePwd() Completed...", LogFilePath);

            if (UserAction == "PwdChk") Password = ed.DecryptText(Password);

            return Password;
        }

        public string checkuser(string username, string password, string FinID, string logintype)
        {
            DataSet ds = new DataSet();
            string id;
            string outMsg = string.Empty;
            // string Query = "Proc_Rollback_Engine";
            // Write("PROCEDURE CALLED : PROC_USER_LOGIN");

            if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    OracleParameter[] param = new OracleParameter[5];
                    param[0] = new OracleParameter("P_Username", username.ToUpper());
                    param[1] = new OracleParameter("P_Password", password);
                    param[2] = new OracleParameter("P_Fin_id", FinID);
                    param[3] = new OracleParameter("P_logintype", logintype);
                    param[4] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
                    param[4].Size = 255;
                    param[4].Direction = ParameterDirection.Output;
                    DAL.ReturnDataSet("PROC_USER_LOGIN", CommandType.StoredProcedure, ds, param);


                    id = ds.Tables[0].Rows[0]["USER_COUNT"].ToString();
                    if (id == "0")
                    {
                        outMsg = "0";
                    }
                    else
                    {
                        outMsg = "1";
                    }
                }

                catch (Exception ex)
                {
                    DAL.RollbackTransaction();
                    //Write("Excetion in PROC_USER_LOGIN : " + ex.Message.ToString());
                    return null;
                }
            }
            return outMsg;
        }
        public string ChkActiveStatus(string Name)
        {
       
                Query = "SELECT ACTIVE_STATUS FROM RECON_USER_INFORMATION  WHERE UPPER(USER_NAME)  = '" + Name + "'";
                string rtnstring = "";
                if (Session["General_DB"].ToString().Trim() == "1")
                {
                    OraDAL = new OracleDAL(Session);
                    rtnstring = OraDAL.ReturnScalar(Query, CommandType.Text);
                }
                else if (Session["General_DB"].ToString().Trim() == "2")
                {
                    SqlDAL = new SqlDAL(Session);
                    rtnstring = SqlDAL.ReturnScalar(Query, CommandType.Text);
                }
                return rtnstring;
        }

        public string SearchUserName(string UserName, string PageName, string UserAction, string LogfilePath)
        {
            Write(PageName + ":- SearchUserName() in Dropdownlist Start...", LogfilePath);

            string Query = string.Empty;
            string Alert = string.Empty;
            Query = "SELECT COUNT(1) FROM RECON_USER_INFORMATION WHERE UPPER(USER_NAME)='" + UserName.ToUpper() + "' AND USER_DELETEFLAG=1";
            Write(PageName + ":-Calling SearchUserName():Query[" + Query + "]", LogfilePath);
            int Count = 0;
            if (Session["General_DB"].ToString().Trim() == "1")
            {
                OraDAL = new OracleDAL(HttpContext.Current.Session);
                Count = Convert.ToInt16(OraDAL.ReturnScalar(Query, CommandType.Text));
            }
            else if (Session["General_DB"].ToString().Trim() == "2")
            {
                SqlDAL = new SqlDAL(HttpContext.Current.Session);
                Count = Convert.ToInt16(SqlDAL.ReturnScalar(Query, CommandType.Text));
            }

            Write(PageName + ":- SearchUserName() completed with RowCount-->" + Count, LogfilePath);

            if (UserAction == "FgtPwd")
            {
                Alert = Count.ToString();
            }
            else if (UserAction == "UnlockPwd")
            {
                if (Count > 0)
                {
                    string UserLogin = "";
                    Query = "SELECT USER_LOGINSTATUS FROM RECON_USER_INFORMATION WHERE UPPER(USER_NAME)='" + UserName.ToUpper() + "'";
                    Write(PageName + ":-Calling SearchUserName():Query[" + Query + "]", LogfilePath);

                    if (Session["General_DB"].ToString().Trim() == "1")
                    {
                        OraDAL = new OracleDAL(HttpContext.Current.Session);
                        UserLogin = OraDAL.ReturnScalar(Query, CommandType.Text);
                    }
                    else if (Session["General_DB"].ToString().Trim() == "2")
                    {
                        SqlDAL = new SqlDAL(HttpContext.Current.Session);
                        UserLogin = SqlDAL.ReturnScalar(Query, CommandType.Text);
                    }
                    Write(PageName + ":- SearchUserName() completed with Loginstatus-->" + UserLogin, LogfilePath);

                    if (UserLogin != "")
                        if (UserLogin == "0")
                        {
                            Alert = msgConfig.GetXMLValues("L_MSG_14");
                        }
                        else
                        {
                            Alert = "SUCCESS";
                        }
                    else
                        Alert = msgConfig.GetXMLValues("L_MSG_13");
                }
                else
                    Alert = msgConfig.GetXMLValues("L_MSG_11");
            }
            return Alert;
        }
    }
    //------------------------LDAP authentication using Active Directory --------------------
    public class LdapAuthentication : ActivityLog
    {
        private String _path;
        private String _filterAttribute;
        public LdapAuthentication(String path)
        {
            _path = path;
        }
        public bool IsAuthenticated(String domain, String username, String pwd)
        {
            Write("domain " + domain);
            Write("username " + username);
           // Write("pwd " + pwd);
            String domainAndUsername = domain + @"\" + username;
            Write("domainAndUsername " + domainAndUsername);
            Write("_path " + _path);           
            try
            {//Bind to the native AdsObject to force authentication.               
                DirectoryEntry searchRoot = new DirectoryEntry(_path, username, pwd, AuthenticationTypes.Secure);
                DirectorySearcher search = new DirectorySearcher(searchRoot);
                SearchResult result = search.FindOne();
                if (result == null)
                {
                    return false;
                }
                else
                {

                }
            }
            catch (Exception ex)
            {
                //throw new Exception("Error authenticating user. " + ex.Message);
                Write("Error authenticating user. " + ex.Message);
                return false;
            }

            return true;
        }
        //public bool CheckUser(string UserName, string FIN_id, string ScreenName)
        //{
        //    Write(ScreenName + "-- Initial Check User");
        //    Write(ScreenName + "_path" + _path);
        //    if (_path != "")
        //    {
        //        DirectoryEntry entry1 = new DirectoryEntry();
        //        try
        //        {
        //            Write(ScreenName + "entry" + "EntrySucess");
        //            //Bind to the native AdsObject to force authentication.
        //            Object obj = entry1.NativeObject;
        //            Write(ScreenName + "ConnectLDAP" + "ConnectLDAP Sucess");
        //            DirectorySearcher search = new DirectorySearcher(entry1);
        //            search.Filter = "(SAMAccountName=" + UserName + ")";
        //            search.PropertiesToLoad.Add("cn");
        //            SearchResult result = search.FindOne();
        //            Write(ScreenName + "result" + result);
        //            if (null != result)
        //            {
        //                //Update the new path to the user in the directory.
        //                _path = result.Path;
        //                _filterAttribute = (String)result.Properties["cn"][0];
        //                Write(ScreenName + " -- Finish Check Registred");
        //                return true;
        //            }
        //            else
        //            {
        //                Write(ScreenName + " --  Check user NOT Registred");
        //                return false;
        //            }

        //        }
        //        catch (Exception ex)
        //        {
        //            Write(ScreenName + "Exception" + ex.Message);
        //            throw new Exception("Error authenticating user. " + ex.Message);
        //        }
        //    }
        //    return false;
        //}      
        public bool CheckUser(string usename)
        {
            DirectoryEntry entry = new DirectoryEntry(_path);
            try
            {
                Write("checkuser entry");
                Write("_path" + _path);
                Object obj = entry.NativeObject;
                Write("LDAP Sucess Authendication");
                DirectorySearcher search = new DirectorySearcher(entry);
                search.Filter = "(SAMAccountName=" + usename + ")";
                search.PropertiesToLoad.Add("cn");
                SearchResult result = search.FindOne();
                Write("result" + result);
                if (null == result)
                {
                    return false;
                }
                _path = result.Path;
                _filterAttribute = (String)result.Properties["cn"][0];
            }
            catch (Exception ex)
            {
                Write("Exception" + ex.Message);
                throw new Exception("Error authenticating user. " + ex.Message);
            }

            return true;
        }
        public String GetGroups()
        {
            Write("Get Group Initial");
            DirectorySearcher search = new DirectorySearcher(_path);
            Write("Get Group Path" + _path);
            search.Filter = "(cn=" + _filterAttribute + ")";
            Write("search.Filter" + search.Filter);
            search.PropertiesToLoad.Add("memberOf");
            StringBuilder groupNames = new StringBuilder();

            try
            {
                Write("Get Group try");
                Write("FindOne" + search.FindOne());
                SearchResult result = search.FindOne();
                Write("Get SearchResult result" + result);
                int propertyCount = result.Properties["memberOf"].Count;
                Write("Get propertyCount : " + propertyCount);
                String dn;
                int equalsIndex, commaIndex;

                for (int propertyCounter = 0; propertyCounter < propertyCount; propertyCounter++)
                {
                    Write("For Loop : " + propertyCounter);
                    Write("Get propertyCounter : " + propertyCounter);
                    dn = (String)result.Properties["memberOf"][propertyCounter];
                    Write("For Loop dn: " + dn);
                    equalsIndex = dn.IndexOf("=", 1);
                    commaIndex = dn.IndexOf(",", 1);
                    if (-1 == equalsIndex)
                    {
                        return null;
                    }

                    groupNames.Append(dn.Substring((equalsIndex + 1), (commaIndex - equalsIndex) - 1));
                    groupNames.Append("|");
                    Write("For Loop groupNames Append: " + groupNames.ToString());
                }
            }
            catch (Exception ex)
            {
                //throw new Exception("Error obtaining group names. " + ex.Message);
                Write("Error obtaining group names. " + ex.Message);
            }
            Write("Get Group Name from LDAP " + groupNames.ToString());
            return groupNames.ToString();
        }
    }
    public class ActivityLog
    {

        TripleDESalgorithm ENCRYPT = new TripleDESalgorithm();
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
        public void Write(string messgeText)
        {
            if (HttpContext.Current.Session["LogFileName"] != null)
                using (StreamWriter w = File.AppendText(HttpContext.Current.Session["LogFileName"].ToString().Trim()))
                {
                    w.WriteLine("{0} {1} : {2} ", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), messgeText);
                    w.Flush();
                    w.Close();
                }
            else
                HttpContext.Current.Response.Redirect("Default.aspx");
        }
        public void Write(string messgeText,string userName,string filePath=null)
        {
            Recon_TaskOperations.BL_Task_Extract_Upload objTaskEU = new Recon_TaskOperations.BL_Task_Extract_Upload();
            objTaskEU.createDirectory(new string[] { "UserLog" }, "Log");
            objTaskEU.createDirectory(new string[] { Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") }, @"Log\UserLog");
            string LogFilepath = HttpContext.Current.Request.PhysicalApplicationPath + "Log\\UserLog\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") + "\\" + userName.ToString() + ".log";
            if (LogFilepath != null)
                using (StreamWriter w = File.AppendText(LogFilepath.Trim()))
                {
                    w.WriteLine("{0} {1} : {2} ", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), messgeText);
                    w.Flush();
                    w.Close();
                }
            else
                HttpContext.Current.Response.Redirect("Default.aspx");
        }

        public void createDirectory(string[] folderName, string parentFolderName)
        {
            //FUNCTION TO CREATE THE DIRECTORY FOR UPLODING FILES        
            for (int cntFolderName = 0; cntFolderName < folderName.Length; cntFolderName++)
            {
                if (parentFolderName == "")
                {
                    DirectoryInfo createFolder = new DirectoryInfo(HttpContext.Current.Request.PhysicalApplicationPath + folderName[cntFolderName].ToString());
                    if (createFolder.Exists == false)
                    {
                        createFolder.Create();
                    }
                }
                else if (parentFolderName != "")
                {
                    DirectoryInfo createFolder = new DirectoryInfo(HttpContext.Current.Request.PhysicalApplicationPath + parentFolderName + "\\" + folderName[cntFolderName].ToString());
                    if (createFolder.Exists == false)
                    {
                        createFolder.Create();
                    }
                }
            }
        }

        //--  START - NEW EXTRACTION PROCESS --

        public void createDirectory_New(string[] folderName, string parentFolderName, HttpContext hc_current)
        {
            if (hc_current == null) hc_current = HttpContext.Current;
            //FUNCTION TO CREATE THE DIRECTORY FOR UPLODING FILES        
            for (int cntFolderName = 0; cntFolderName < folderName.Length; cntFolderName++)
            {
                if (parentFolderName == "")
                {
                    DirectoryInfo createFolder = new DirectoryInfo(hc_current.Request.PhysicalApplicationPath + folderName[cntFolderName].ToString());
                    if (createFolder.Exists == false)
                    {
                        createFolder.Create();
                    }
                }
                else if (parentFolderName != "")
                {
                    DirectoryInfo createFolder = new DirectoryInfo(hc_current.Request.PhysicalApplicationPath + parentFolderName + "\\" + folderName[cntFolderName].ToString());
                    if (createFolder.Exists == false)
                    {
                        createFolder.Create();
                    }
                }
            }
        }

        //--  END - NEW EXTRACTION PROCESS --
        
        //public string FormatDate(string orgDateFormat, string sourceDate, string ConvertFormat)
        //{
        //    string FormatDate = string.Empty;
        //    try
        //    {
        //        DateTime temp;
        //        char Delimeter = ',';
        //        Boolean ChkDelimeter = false;
        //        if (sourceDate.Contains("-"))
        //        {
        //            Delimeter = '-';
        //            ChkDelimeter = true;
        //        }
        //        else if (sourceDate.Contains("/"))
        //        {
        //            Delimeter = '/';
        //            ChkDelimeter = true;
        //        }

        //        if (ChkDelimeter)
        //        {
        //            string Month = string.Empty;
        //            int MonthPos = 0;
        //            int DatePos = 0;
        //            int i = 0;
        //            string[] SplitsourceDate = sourceDate.Split(new char[] { Delimeter });
        //            string[] SplitOrgDate = orgDateFormat.Split(new char[] { Delimeter });
        //            for (i = 0; i < SplitOrgDate.Length; i++)
        //            {
        //                if (SplitOrgDate[i].ToUpper().Contains("DD"))
        //                {
        //                    DatePos = i;
        //                }
        //                if (SplitOrgDate[i].ToUpper().Contains("MM"))
        //                {
        //                    MonthPos = i;
        //                }
        //            }

        //            if (SplitsourceDate[DatePos].Length != 2)
        //            {
        //                SplitsourceDate[DatePos] = "0" + SplitsourceDate[DatePos].Trim();
        //            }
        //            if (Regex.IsMatch((SplitsourceDate[MonthPos].ToString()), "[^0-9]"))
        //            {
        //                if (SplitsourceDate[MonthPos].Length != 2)
        //                {
        //                    SplitsourceDate[MonthPos] = "0" + SplitsourceDate[MonthPos].Trim();
        //                }
        //            }

        //            sourceDate = "";
        //            for (int k = 0; k < SplitsourceDate.Length; k++)
        //            {
        //                if (k == 0)
        //                    sourceDate = SplitsourceDate[k].ToString().Trim();
        //                else
        //                    sourceDate = sourceDate + Delimeter + SplitsourceDate[k].ToString().Trim();
        //            }

        //            temp = DateTime.ParseExact(sourceDate, orgDateFormat, CultureInfo.InvariantCulture);
        //            FormatDate = temp.ToString(ConvertFormat);
        //            return FormatDate;
        //        }
        //        else
        //        {
        //            string year = string.Empty;
        //            string date = string.Empty;
        //            string month = string.Empty;

        //            if (orgDateFormat.ToUpper().Contains("YYYY"))
        //            {
        //                year = sourceDate.Substring(orgDateFormat.ToUpper().IndexOf("Y"), 4);
        //            }
        //            else if (orgDateFormat.ToUpper().Contains("YY"))
        //            {
        //                year = sourceDate.Substring(orgDateFormat.ToUpper().IndexOf("Y"), 2);
        //            }


        //            if (orgDateFormat.ToUpper().Contains("MMM"))
        //            {
        //                month = sourceDate.Substring(orgDateFormat.ToUpper().IndexOf("M"), 3);
        //                switch (month)
        //                {
        //                    case "JAN": month = "1"; break;
        //                    case "FEB": month = "2"; break;
        //                    case "MAR": month = "3"; break;
        //                    case "APR": month = "4"; break;
        //                    case "MAY": month = "5"; break;
        //                    case "JUN": month = "6"; break;
        //                    case "JUL": month = "7"; break;
        //                    case "AUG": month = "8"; break;
        //                    case "SEP": month = "9"; break;
        //                    case "OCT": month = "10"; break;
        //                    case "NOV": month = "11"; break;
        //                    case "DEC": month = "12"; break;

        //                }
        //            }
        //            else if (orgDateFormat.ToUpper().Contains("MM"))
        //            {
        //                month = sourceDate.Substring(orgDateFormat.ToUpper().IndexOf("M"), 2);
        //            }
        //            if (orgDateFormat.ToUpper().Contains("DD"))
        //            {
        //                date = sourceDate.Substring(orgDateFormat.ToUpper().IndexOf("D"), 2);
        //            }

        //            if (year.Length == 2) year = "20" + year;
        //            temp = new DateTime(Convert.ToInt32(year), Convert.ToInt32(month), Convert.ToInt32(date));
        //            temp = temp.Date;
        //            return FormatDate = temp.ToString(ConvertFormat);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //        return FormatDate = "";
        //    }
        //}

        public string FormatDate(string dateInputFormat, string dateInput, string dateOutputFormat)
        {
            string dateOutput = dateInput;
            if (dateInputFormat == "MM-dd-yyyy")
            {
                if (dateInputFormat.Length != dateInput.Length)
                {
                    string[] inputdt = dateInput.Split('-');
                    string[] inputdtfor = dateInputFormat.Split('-');
                    if (inputdt[0].Length != inputdtfor[0].Length)
                    {
                        inputdt[0] = "0" + inputdt[0];
                    }
                    if (inputdt[1].Length != inputdtfor[1].Length)
                    {
                        inputdt[1] = "0" + inputdt[1];
                    }
                    dateInput = inputdt[0] + "-" + inputdt[1] + "-" + inputdt[2];
                    dateOutput = dateInput;
                }
            }
            if (dateInputFormat == "JD")//TO CONVERT FROM JULIAN DATE FORMAT
            {
                int IPDate = Convert.ToInt32(dateInput);
                int CalYear;
                if (IPDate <= System.DateTime.Now.DayOfYear)
                    CalYear = System.DateTime.Now.Year;
                else
                    CalYear = System.DateTime.Now.Year - 1;

                int MaxDayinYear = 365;
                if (DateTime.IsLeapYear(CalYear))
                    MaxDayinYear = 366;
                if ((Convert.ToInt32(dateInput) >= 1) && (Convert.ToInt32(dateInput) <= MaxDayinYear))
                {
                    DateTime OutDate = new DateTime(CalYear, 1, 1);
                    OutDate = OutDate.AddDays(IPDate - 1);
                    dateOutput = OutDate.ToString(dateOutputFormat);
                    return dateOutput;
                }
                else
                    return dateOutput;
            }


            string specialchars = ",./':\\-*$#@!~?|+=<>";
            char[] spl = specialchars.ToCharArray();
            int i = -1;

            //TO REMOVE SPECIAL CHARACTORS FROM DATE FORMAT

            do
            {
                i = dateInputFormat.IndexOfAny(spl);
                if (i >= 0)
                    dateInputFormat = dateInputFormat.Remove(i, 1);
            } while (i >= 0);

            //TO REMOVE SPECIAL CHARACTERS FROM INPUT DATE

            i = -1;
            do
            {
                i = dateInput.IndexOfAny(spl);
                if (i >= 0)
                    dateInput = dateInput.Remove(i, 1);
            } while (i >= 0);

            //DATE CONVERSION TO UPLOAD FORMAT
            if (dateInput.Length == dateInputFormat.Length)
            {
                //DATE EXTRACTION FROM INPUT DATE STRING
                string day, month, year;
                day = ""; month = ""; year = "";
                int FirstIndex, LastIndex;
                FirstIndex = dateInputFormat.ToUpper().IndexOf('D');
                LastIndex = dateInputFormat.ToUpper().LastIndexOf('D');
                day = dateInput.Substring(FirstIndex, (LastIndex - FirstIndex) + 1);

                FirstIndex = dateInputFormat.ToUpper().IndexOf('M');
                LastIndex = dateInputFormat.ToUpper().LastIndexOf('M');
                month = dateInput.Substring(FirstIndex, (LastIndex - FirstIndex) + 1);

                FirstIndex = dateInputFormat.ToUpper().IndexOf('Y');
                LastIndex = dateInputFormat.ToUpper().LastIndexOf('Y');
                year = dateInput.Substring(FirstIndex, (LastIndex - FirstIndex) + 1);

                if (month.Length > 2)
                {
                    switch (month.Substring(0, 3).ToUpper())
                    {
                        case "JAN":
                            month = "01";
                            break;
                        case "FEB":
                            month = "02";
                            break;
                        case "MAR":
                            month = "03";
                            break;
                        case "APR":
                            month = "04";
                            break;
                        case "MAY":
                            month = "05";
                            break;
                        case "JUN":
                            month = "06";
                            break;
                        case "JUL":
                            month = "07";
                            break;
                        case "AUG":
                            month = "08";
                            break;
                        case "SEP":
                            month = "09";
                            break;
                        case "OCT":
                            month = "10";
                            break;
                        case "NOV":
                            month = "11";
                            break;
                        case "DEC":
                            month = "12";
                            break;
                    }
                }

                //DATE CONVERSION OF EXPECTED FORMAT:
                if (dateOutputFormat.ToLower() == "ddmmyy")
                { dateOutput = day + month + year; }
                else
                {
                    if (year.Length == 2)
                    {
                        year = (2000 + Convert.ToInt32(year)).ToString();
                    }
                    //DateTime DT = Convert.ToDateTime("" + Convert.ToInt32(day) + "/" + Convert.ToInt32(month) + "/" + Convert.ToInt32(year) + "");
                    DateTime DT = new DateTime(Convert.ToInt32(year), Convert.ToInt32(month), Convert.ToInt32(day));
                    dateOutput = DT.ToString(dateOutputFormat);
                }
            }
            return dateOutput;
        }

        public string ChangeDateFormat(string inputFormat, string outputFormat, string inputDate)
        {
            DateTime dateTime;
            if (DateTime.TryParseExact(inputDate, inputFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out dateTime))
            {
                return dateTime.ToString(outputFormat);
            }
            return inputDate;
        }
        //ASBA DATE CHECKING
        public bool CheckDateFormat(string inputFormat, string outputFormat, string inputDate)
        {
            DateTime dateTime;
            if (DateTime.TryParseExact(inputDate, inputFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out dateTime))
            {
                return true;
            }
            return false;
        }

        public string DeletesourceFile(string FileName, string sourcePath, string destinationPath)
        {
            File.Delete(sourcePath + FileName);
            return string.Empty;
        }
        public string CutPasteFile(string FileName, string sourcePath, string destinationPath)
        {
            DirectoryInfo createFolder = new DirectoryInfo(destinationPath);
            if (!createFolder.Exists)
                createFolder.Create();
            if (File.Exists(destinationPath + FileName))
                File.Delete(destinationPath + FileName);
            System.IO.File.Copy((sourcePath + FileName), (destinationPath + FileName));
            File.Delete(sourcePath + FileName);
            return string.Empty;
        }
        public string CopyPasteFile(string sourceFileName, string sourcePath, string destinationPath, string destFileName)
        {
            DirectoryInfo createFolder = new DirectoryInfo(destinationPath);
            if (!createFolder.Exists)
                createFolder.Create();
            if (File.Exists(destinationPath + destFileName))
                File.Delete(destinationPath + destFileName);
            System.IO.File.Copy((sourcePath + sourceFileName), (destinationPath + destFileName));
            return string.Empty;
        }
        public string DeleteFile(string FileNameWithPath)
        {
            if (File.Exists(FileNameWithPath))
                File.Delete(FileNameWithPath);
            return string.Empty;
        }
        public void AuditTrail(string PageName, string ActivityMsg)
        {
            try
            {
                string InsertQuery = "Insert into recon_audit_trail values ('" + HttpContext.Current.Session["UserID"] + "','" + HttpContext.Current.Session["UserGroup"] + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "HH:MM:ss") + "','" + ActivityMsg + "','" + GetScreenDesc(PageName) + "','" + HttpContext.Current.Session["FinID"] + "')";
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ExecuteDML(InsertQuery, CommandType.Text);
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ExecuteDML(InsertQuery, CommandType.Text);
                }
            }
            catch (Exception ex)
            {
                Write(PageName + "-AuditTrail Exception :-" + ex.Message);
            }
        }
        public void AuditTrail(string finID, string userID, string userGroup, string menuID, string activityCode)
        {
            try
            {
                string InsertQuery = "INSERT INTO RECON_AUDIT_TRAIL  (USER_ID,USER_GROUP,USER_ACTIVITY_DATE,USER_ACTIVITY_TIME,SCREEN_NAME,USER_ACTIVITY,FIN_ID) VALUES  ('" + userID + "','" + userGroup + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "HH:MM:ss") + "','" + menuID + "','" + activityCode + "','" + finID + "')";
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ExecuteDML(InsertQuery, CommandType.Text);
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ExecuteDML(InsertQuery, CommandType.Text);
                }
            }
            catch (Exception ex)
            {
                Write("AuditTrail Exception :-" + ex.Message);
            }
        }

        public void AuditTrailapi(string finID, string userID, string userGroup, string menuID, string activityCode)
        {
            try
            {
                string InsertQuery = "INSERT INTO RECON_AUDIT_TRAIL  (USER_ID,USER_GROUP,USER_ACTIVITY_DATE,USER_ACTIVITY_TIME,SCREEN_NAME,USER_ACTIVITY,FIN_ID) VALUES  ('" + userID + "','" + userGroup + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "HH:MM:ss") + "','" + menuID + "','" + activityCode + "','" + finID + "')";
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDALAPI DAL = new OracleDALAPI();
                    DAL.ExecuteDML(InsertQuery, CommandType.Text, null);
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ExecuteDML(InsertQuery, CommandType.Text);
                }
            }
            catch (Exception ex)
            {
                Write("AuditTrail Exception :-" + ex.Message);
            }
        }
        public string GetScreenDesc(string urlString)
        {
            string screenID = "";
            string Query = "SELECT MENU_DESC FROM RECON_MENU_INFORMATION WHERE MENU_URL='" + urlString + "'";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL OraDAL = new OracleDAL(HttpContext.Current.Session);
                screenID = OraDAL.ReturnScalar(Query, CommandType.Text).ToString();
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL sqldal = new SqlDAL(HttpContext.Current.Session);
                screenID = sqldal.ReturnScalar(Query, CommandType.Text).ToString();
            }
            return screenID;
        }
        public string GetScreenID(string urlString)
        {
            string screenID = "";
            string Query = "select menu_id from recon_menu_information where menu_url='" + urlString + "'";

            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL OraDAL = new OracleDAL(HttpContext.Current.Session);
                screenID = OraDAL.ReturnScalar(Query, CommandType.Text).ToString();
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL sqldal = new SqlDAL(HttpContext.Current.Session);
                screenID = sqldal.ReturnScalar(Query, CommandType.Text).ToString();
            }
            return screenID;
        }
        public void BindFinancialWithPFinId(DropDownList ddl, string FinId, string PFinId, string PageName, bool SelectFinancial)
        {
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                string Query = "SELECT A.Fin_Id,A.Fin_Name,A.PFIN_ID FROM recon_financial A WHERE (A.FIN_ID ='" + FinId + "' OR A.PFIN_ID='" + FinId + "')";
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                string Query = "SELECT A.Fin_Id,A.Fin_Name,A.PFIN_ID FROM recon_financial A WHERE (A.FIN_ID ='" + FinId + "' OR A.PFIN_ID='" + FinId + "')";
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
          //  Write(PageName + ":- BindFinancial() in Dropdownlist Start...");
            if (PFinId == "")
            {
                ddl.Items.Clear();
                ddl.DataSource = dt;
                ddl.DataTextField = "Fin_Name";
                ddl.DataValueField = "Fin_Id";
                ddl.DataBind();
            }
            else
            {
                DataTable DTT = dt.Select("PFIN_ID='" + PFinId + "' AND FIN_ID='" + FinId + "'").CopyToDataTable();
                ddl.Items.Clear();
                ddl.DataSource = DTT;
                ddl.DataTextField = "Fin_Name";
                ddl.DataValueField = "Fin_Id";
                ddl.DataBind();
            }
            if (SelectFinancial)
                ddl.Items.FindByText(HttpContext.Current.Session["FinName"].ToString()).Selected = true;
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
            BindTooltip(ddl, PageName);
           // Write(PageName + ":- BindFinancial() completed...");
        }
        public void BindSameOtherFinancial(DropDownList ddl, string PageName)
        {
            try
            {

                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                ddl.Items.Insert(1, new ListItem("Same Financial", "1"));
                ddl.Items.Insert(2, new ListItem("Different Financial", "2"));
                ddl.SelectedValue = "0";
               // Write(PageName + ":- BindSameOtherFinancial() in Dropdownlist Ended...");
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        //BIND FINANCIAL IN DROPDOWNLIST
        public void BindFinancial(DropDownList ddl, string PageName, bool SelectFinancial)
        {
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                string Query = "SELECT Fin_Id,Fin_Name,PFIN_ID FROM recon_financial WHERE (FIN_ID ='" + HttpContext.Current.Session["FinID"].ToString() + "' OR PFIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "')";
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                string Query = "SELECT Fin_Id,Fin_Name,PFIN_ID FROM recon_financial WHERE (FIN_ID ='" + HttpContext.Current.Session["FinID"].ToString() + "' OR PFIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "')";
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
           // Write(PageName + ":- BindFinancial() in Dropdownlist Start...");
            if (HttpContext.Current.Session["PFinId"].ToString() == "")
            {
                ddl.Items.Clear();
                ddl.DataSource = dt;
                ddl.DataTextField = "Fin_Name";
                ddl.DataValueField = "Fin_Id";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                ddl.SelectedValue = "0";
            }
            else
            {
                DataTable DTT = dt.Select("PFIN_ID='" + HttpContext.Current.Session["PFinId"].ToString() + "' AND FIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "'").CopyToDataTable();
                ddl.Items.Clear();
                ddl.DataSource = DTT;
                ddl.DataTextField = "Fin_Name";
                ddl.DataValueField = "Fin_Id";
                ddl.DataBind();
                ddl.SelectedValue = "0";
            }
            //if (SelectFinancial)
            //    ddl.Items.FindByText(HttpContext.Current.Session["FinName"].ToString()).Selected = true;

            BindTooltip(ddl, PageName);
            Write(PageName + ":- BindFinancial() completed...");
        }

        public void BindReconType(DropDownList ddl, string PageName, bool SelectFinancial)
        {
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                string Query = "SELECT device_id,device_name FROM RECON_LOOKUP_DEVICE_TYPE WHERE FIN_ID ='" + HttpContext.Current.Session["FinID"].ToString() + "' and enable_disable='E' and device_id not in ('21')";
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                string Query = "SELECT device_id,device_name FROM RECON_LOOKUP_DEVICE_TYPE WHERE FIN_ID ='" + HttpContext.Current.Session["FinID"].ToString() + "' and enable_disable='E' and device_id not in ('21')";
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            // Write(PageName + ":- BindFinancial() in Dropdownlist Start...");
            if (HttpContext.Current.Session["PFinId"].ToString() == "")
            {
                ddl.Items.Clear();
                ddl.DataSource = dt;
                ddl.DataTextField = "device_name";
                ddl.DataValueField = "device_name";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                ddl.SelectedValue = "0";
            }
            else
            {
                DataTable DTT = dt.Select("PFIN_ID='" + HttpContext.Current.Session["PFinId"].ToString() + "' AND FIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "'").CopyToDataTable();
                ddl.Items.Clear();
                ddl.DataSource = DTT;
                ddl.DataTextField = "device_name";
                ddl.DataValueField = "device_name";
                ddl.DataBind();
                ddl.SelectedValue = "0";
            }
            //if (SelectFinancial)
            //    ddl.Items.FindByText(HttpContext.Current.Session["FinName"].ToString()).Selected = true;

            BindTooltip(ddl, PageName);
            Write(PageName + ":- BindReconType() completed...");
        }
        //BIND OTHER FINANCIAL DETAILS CHANGE MADE FOR PARENT-CHILD FINANCIAL RELATIONSHIP
        public void BindOtherFinancial(DropDownList ddl, string Finid, string PageName, bool SelectFinancial)
        {
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                string Query = "SELECT A.Fin_Id,A.Fin_Name,A.PFIN_ID FROM recon_financial A WHERE (A.FIN_ID <>'" + Finid + "' AND A.PFIN_ID='" + Finid + "')";
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                string Query = "SELECT A.Fin_Id,A.Fin_Name,A.PFIN_ID FROM recon_financial A WHERE (A.FIN_ID <>'" + Finid + "' AND A.PFIN_ID='" + Finid + "')";
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
           // Write(PageName + ":- BindFinancial() in Dropdownlist Start...");
            if (HttpContext.Current.Session["PFinId"].ToString() == "")
            {
                ddl.Items.Clear();
                ddl.DataSource = dt;
                ddl.DataTextField = "Fin_Name";
                ddl.DataValueField = "Fin_Id";
                ddl.DataBind();
            }
            else
            {
                DataTable DTT = dt.Select("PFIN_ID='" + HttpContext.Current.Session["PFinId"].ToString() + "' AND FIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "'").CopyToDataTable();
                ddl.Items.Clear();
                ddl.DataSource = DTT;
                ddl.DataTextField = "Fin_Name";
                ddl.DataValueField = "Fin_Id";
                ddl.DataBind();
            }
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
            Write(PageName + ":- BindOtherFinancial() completed...");
            //if (SelectFinancial)
            //    ddl.Items.FindByText(HttpContext.Current.Session["FinName"].ToString()).Selected = true;
            //
            //BindTooltip(ddl, PageName);
            //
        }
        #region



        //EDITED BY SUMITHRA ON 01-07-2014
        public void BindTerminalFinWithPFinId(DropDownList ddl, string FinId, string PFinId, string PageName, bool SelectFinancial)
        {
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                string Query = "SELECT A.Fin_Id,A.Fin_Name FROM recon_financial A WHERE (A.FIN_ID ='" + FinId + "' OR A.PFIN_ID='" + FinId + "')";
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                string Query = "SELECT A.Fin_Id,A.Fin_Name,A.PFIN_ID FROM recon_financial A WHERE (A.FIN_ID ='" + FinId + "' OR A.PFIN_ID='" + FinId + "')";
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
           // Write(PageName + ":- BindFinancial() in Dropdownlist Start...");
            if (PFinId == "")
            {
                ddl.Items.Clear();
                ddl.DataSource = dt;
                ddl.DataTextField = "Fin_Name";
                ddl.DataValueField = "Fin_Id";
                ddl.DataBind();
            }
            else
            {
                DataTable DTT = dt.Select("PFIN_ID='" + PFinId + "' AND FIN_ID='" + FinId + "'").CopyToDataTable();
                ddl.Items.Clear();
                ddl.DataSource = DTT;
                ddl.DataTextField = "Fin_Name";
                ddl.DataValueField = "Fin_Id";
                ddl.DataBind();
            }
            if (SelectFinancial)
                // ddl.Items.FindByText(HttpContext.Current.Session["FinName"].ToString()).Selected = true;
                ddl.SelectedValue = "0";
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
            BindTooltip(ddl, PageName);
            Write(PageName + ":- BindFinancial() completed...");
        }
        #endregion
        public void BindFinancial(ListBox lbl, string PageName, bool SelectFinancial)
        {
            Write(PageName + ":- BindFinancial() in ListBox Start...");
            DataTable dt = new DataTable();
            string Query = string.Empty;
            lbl.Items.Clear();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT A.FIN_ID,A.FIN_NAME FROM RECON_FINANCIAL A,RECON_USER_FIN B WHERE A.FIN_ID=B.FIN_ID AND B.USER_ID='" + HttpContext.Current.Session["UserId"] + "' AND A.FIN_ID IN ('" + HttpContext.Current.Session["INST_VALUE"].ToString().Trim().Replace(",", "','") + "')";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT A.FIN_ID,A.FIN_NAME FROM RECON_FINANCIAL A,RECON_USER_FIN B WHERE A.FIN_ID=B.FIN_ID AND B.USER_ID='" + HttpContext.Current.Session["UserId"] + "' AND A.FIN_ID IN ('" + HttpContext.Current.Session["INST_VALUE"].ToString().Trim().Replace(",", "','") + "')";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            Write(PageName + ":-Calling BindFinancial():Query[" + Query + "]");
            lbl.DataSource = dt;
            lbl.DataTextField = "Fin_Name";
            lbl.DataValueField = "Fin_Id";
            lbl.DataBind();
            BindTooltip(lbl, PageName);
            Write(PageName + ":- BindFinancial() ListBox completed...");
        }
        //BIND FINANCIAL IN RADIOBUTTONLIST
        public void BindFinancial(RadioButtonList rbl, string PageName, bool SelectFinancial)
        {
            Write(PageName + ":- BindFinancial() in Radiobuttonlist Start...");
            rbl.Items.Clear();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            string Query = "SELECT A.Fin_Id,A.Fin_Name FROM recon_financial A,recon_User_fin B WHERE A.Fin_Id=B.Fin_Id AND B.User_Id='" + HttpContext.Current.Session["UserId"] + "' AND A.FIN_ID IN ('" + HttpContext.Current.Session["INST_VALUE"].ToString().Trim().Replace(",", "','") + "')";
            Write(PageName + ":-Calling BindFinancial():Query[" + Query + "]");
            DAL.ReturnDataTable(Query, CommandType.Text, dt);
            rbl.DataSource = dt;
            rbl.DataTextField = "Fin_Name";
            rbl.DataValueField = "Fin_Id";
            rbl.DataBind();
            if (SelectFinancial)
                rbl.Items.FindByText(HttpContext.Current.Session["FinName"].ToString()).Selected = true;
            rbl.Items.Insert(0, new ListItem("--Select--", "--Select--"));
            BindTooltip(rbl, PageName);
            Write(PageName + ":- BindFinancial() in Radiobuttonlist Completed...");
        }
        //BIND FINANCIALLIST BY DATATABLE
        public DataTable BindFinancial(string PageName)
        {
            Write(PageName + ":- BindFinancial() in Datatable Start...");
            string Query = string.Empty;
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT A.Fin_Id,A.Fin_Name FROM recon_financial A,recon_User_fin B WHERE A.Fin_Id=B.Fin_Id AND B.User_Id='" + HttpContext.Current.Session["UserId"] + "' AND A.FIN_ID IN ('" + HttpContext.Current.Session["INST_VALUE"].ToString().Trim().Replace(",", "','") + "')";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT A.Fin_Id,A.Fin_Name FROM recon_financial A,recon_User_fin B WHERE A.Fin_Id=B.Fin_Id AND B.User_Id='" + HttpContext.Current.Session["UserId"] + "' AND A.FIN_ID IN ('" + HttpContext.Current.Session["INST_VALUE"].ToString().Trim().Replace(",", "','") + "')";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            Write(PageName + ":-Calling BindFinancial():Query[" + Query + "]");
            Write(PageName + ":- BindFinancial() in Datatable Completed...");
            return dt;
        }
        //BIND ENTITY IN DROPDOWNLIST
        public void BindEntity(DropDownList ddl, string FinID, string PageName)
        {
            string Query = "";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
              //  Write(PageName + ":- BindEntity() in Dropdownlist Start...");
                ddl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();

                //if (HttpContext.Current.Session["PFinId"].ToString() == "")
                //    Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_DESC FROM RECON_ENTITY  where FIN_ID IN ( SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinID + "' OR PFIN_ID='" + FinID + "')";
                //else
                //Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_DESC FROM RECON_ENTITY WHERE FIN_ID='F2' AND DELETE_FLAG='NO'";
                if (HttpContext.Current.Session["PFinId"].ToString() == "")
                    //Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_DESC FROM RECON_ENTITY A,RECON_FINANCIAL B WHERE A.FIN_ID='" + FinID + "' OR B.PFIN_ID='" + FinID + "'";
                    Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_DESC FROM RECON_ENTITY WHERE FIN_ID='F2' AND DELETE_FLAG='NO'";
                else
                    Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_DESC FROM RECON_ENTITY WHERE FIN_ID='F2' AND DELETE_FLAG='NO'";

               // Write(PageName + "Calling BindEntity():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "ENTITY_DESC";
                ddl.DataValueField = "ENTITY_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
              //  Write(PageName + ":- BindEntityy() in Dropdownlist Completed...");
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                Write(PageName + ":- BindEntity() in Dropdownlist Start...");
                ddl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["PFinId"].ToString() == "")

                    Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_DESC FROM RECON_ENTITY WHERE FIN_ID='F2' AND DELETE_FLAG='NO'";
                else
                    Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_DESC FROM RECON_ENTITY WHERE FIN_ID='F2' AND DELETE_FLAG='NO'";
                Write(PageName + "Calling BindEntity():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "ENTITY_DESC";
                ddl.DataValueField = "ENTITY_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindEntityy() in Dropdownlist Completed...");
            }
        }
        public void BindEntityVal(DropDownList ddl, string FinID, string PageName)
        {
            string Query = "";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindEntity() in Dropdownlist Start...");
                ddl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();

                //if (HttpContext.Current.Session["PFinId"].ToString() == "")
                //    Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_DESC FROM RECON_ENTITY  where FIN_ID IN ( SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinID + "' OR PFIN_ID='" + FinID + "')";
                //else
                Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "'";

                if (HttpContext.Current.Session["PFinId"].ToString() == "")
                    //Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_DESC FROM RECON_ENTITY A,RECON_FINANCIAL B WHERE A.FIN_ID='" + FinID + "' OR B.PFIN_ID='" + FinID + "'";
                    Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "'";
                else
                    Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "'";

                Write(PageName + "Calling BindEntity():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "ENTITY_NAME";
                ddl.DataValueField = "ENTITY_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindEntityy() in Dropdownlist Completed...");
            }
            else
            {
                Write(PageName + ":- BindEntity() in Dropdownlist Start...");
                ddl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["PFinId"].ToString() == "")
                    //Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_DESC FROM RECON_ENTITY  where FIN_ID IN ( SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinID + "' OR PFIN_ID='" + FinID + "')";
                    Query = "SELECT DISTINCT(ENTITY_ID) ENTITY_ID,ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "'";
                else
                    Query = "SELECT DISTINCT(ENTITY_ID) ENTITY_ID,ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "'";
                Write(PageName + "Calling BindEntity():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "ENTITY_NAME";
                ddl.DataValueField = "ENTITY_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindEntityy() in Dropdownlist Completed...");
            }
        }
        //BIND TRANID GRID
        public void BindTranIdGrid(GridView gv, string FinID, string EntityID, string PageName)
        {
            Write(PageName + ":- BindTranIdGrid() in Datatable Start...");
            string Query = string.Empty;
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                if (HttpContext.Current.Session["MODE"].ToString() == "M")
                    if (EntityID == "0")
                        Query = "SELECT SNo,FIN_ID,(SELECT FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + FinID + "') AS FIN_NAME,ENTITY_ID ,(SELECT ENTITY_DESC FROM RECON_ENTITY WHERE ENTITY_ID ='" + EntityID + "') AS ENTITY_DESC,TRAN_ID,(CASE STATUS WHEN 'P' THEN 'PENDING' WHEN 'A' THEN 'ATHORIZED' WHEN 'R' THEN 'REJECTED' WHEN 'D' THEN 'DIRECT' END) AS STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE, REASON_CODE,REMARKS,DELETE_STATUS FROM RECON_CONFIG_TRAN_ID_TEMP WHERE DELETE_STATUS IS  NULL AND STATUS IN ('R','A') AND FIN_ID='" + FinID + "'";
                    else
                        Query = "SELECT SNo,FIN_ID,(SELECT FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + FinID + "') AS FIN_NAME,ENTITY_ID ,(SELECT ENTITY_DESC FROM RECON_ENTITY WHERE ENTITY_ID ='" + EntityID + "') AS ENTITY_DESC,TRAN_ID,(CASE STATUS WHEN 'P' THEN 'PENDING' WHEN 'A' THEN 'ATHORIZED' WHEN 'R' THEN 'REJECTED' WHEN 'D' THEN 'DIRECT' END) AS STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE, REASON_CODE,REMARKS,DELETE_STATUS FROM RECON_CONFIG_TRAN_ID_TEMP WHERE DELETE_STATUS IS  NULL AND STATUS IN ('R','A') AND FIN_ID='" + FinID + "' AND ENTITY_ID='" + EntityID + "'";
                if (HttpContext.Current.Session["MODE"].ToString() == "C")
                    if (EntityID == "0")
                        Query = "SELECT SNo,FIN_ID,(SELECT FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + FinID + "') AS FIN_NAME,ENTITY_ID ,(SELECT ENTITY_DESC FROM RECON_ENTITY WHERE ENTITY_ID ='" + EntityID + "') AS ENTITY_DESC,TRAN_ID,(CASE STATUS WHEN 'P' THEN 'PENDING' WHEN 'A' THEN 'ATHORIZED' WHEN 'R' THEN 'REJECTED' WHEN 'D' THEN 'DIRECT' END) AS STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE, REASON_CODE,REMARKS,DELETE_STATUS FROM RECON_CONFIG_TRAN_ID_TEMP WHERE STATUS IN ('P') AND FIN_ID='" + FinID + "'";
                    else
                        Query = "SELECT SNo,FIN_ID,(SELECT FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + FinID + "') AS FIN_NAME,ENTITY_ID ,(SELECT ENTITY_DESC FROM RECON_ENTITY WHERE ENTITY_ID ='" + EntityID + "') AS ENTITY_DESC,TRAN_ID,(CASE STATUS WHEN 'P' THEN 'PENDING' WHEN 'A' THEN 'ATHORIZED' WHEN 'R' THEN 'REJECTED' WHEN 'D' THEN 'DIRECT' END) AS STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE, REASON_CODE,REMARKS,DELETE_STATUS FROM RECON_CONFIG_TRAN_ID_TEMP WHERE STATUS IN ('P') AND FIN_ID='" + FinID + "' AND ENTITY_ID='" + EntityID + "'";
                if (HttpContext.Current.Session["MODE"].ToString() == "D")
                    if (EntityID == "0")
                        Query = "SELECT SNo,FIN_ID,(SELECT FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + FinID + "') AS FIN_NAME,ENTITY_ID ,(SELECT ENTITY_DESC FROM RECON_ENTITY WHERE ENTITY_ID ='" + EntityID + "') AS ENTITY_DESC,TRAN_ID,(CASE STATUS WHEN 'P' THEN 'PENDING' WHEN 'A' THEN 'ATHORIZED' WHEN 'R' THEN 'REJECTED' WHEN 'D' THEN 'DIRECT' END) AS STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE, REASON_CODE,REMARKS,DELETE_STATUS FROM RECON_CONFIG_TRAN_ID_TEMP WHERE DELETE_STATUS IS  NULL AND STATUS IN ('R','A') AND FIN_ID='" + FinID + "'";
                    else
                        Query = "SELECT SNo,FIN_ID,(SELECT FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + FinID + "') AS FIN_NAME,ENTITY_ID ,(SELECT ENTITY_DESC FROM RECON_ENTITY WHERE ENTITY_ID ='" + EntityID + "') AS ENTITY_DESC,TRAN_ID,(CASE STATUS WHEN 'P' THEN 'PENDING' WHEN 'A' THEN 'ATHORIZED' WHEN 'R' THEN 'REJECTED' WHEN 'D' THEN 'DIRECT' END) AS STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE, REASON_CODE,REMARKS,DELETE_STATUS FROM RECON_CONFIG_TRAN_ID_TEMP WHERE DELETE_STATUS IS  NULL AND STATUS IN ('R','A') AND FIN_ID='" + FinID + "' AND ENTITY_ID='" + EntityID + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                if (HttpContext.Current.Session["MODE"].ToString() == "M")
                    if (EntityID == "0")
                        Query = "SELECT SNo,FIN_ID,(SELECT FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + FinID + "') AS FIN_NAME,ENTITY_ID ,(SELECT ENTITY_DESC FROM RECON_ENTITY WHERE ENTITY_ID ='" + EntityID + "') AS ENTITY_DESC,TRAN_ID,(CASE STATUS WHEN 'P' THEN 'PENDING' WHEN 'A' THEN 'ATHORIZED' WHEN 'R' THEN 'REJECTED' WHEN 'D' THEN 'DIRECT' END) AS STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE, REASON_CODE,REMARKS,DELETE_STATUS FROM RECON_CONFIG_TRAN_ID_TEMP WHERE DELETE_STATUS IS  NULL AND STATUS IN ('R','A') AND FIN_ID='" + FinID + "'";
                    else
                        Query = "SELECT SNo,FIN_ID,(SELECT FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + FinID + "') AS FIN_NAME,ENTITY_ID ,(SELECT ENTITY_DESC FROM RECON_ENTITY WHERE ENTITY_ID ='" + EntityID + "') AS ENTITY_DESC,TRAN_ID,(CASE STATUS WHEN 'P' THEN 'PENDING' WHEN 'A' THEN 'ATHORIZED' WHEN 'R' THEN 'REJECTED' WHEN 'D' THEN 'DIRECT' END) AS STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE, REASON_CODE,REMARKS,DELETE_STATUS FROM RECON_CONFIG_TRAN_ID_TEMP WHERE DELETE_STATUS IS  NULL AND STATUS IN ('R','A') AND FIN_ID='" + FinID + "' AND ENTITY_ID='" + EntityID + "'";
                if (HttpContext.Current.Session["MODE"].ToString() == "C")
                    if (EntityID == "0")
                        Query = "SELECT SNo,FIN_ID,(SELECT FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + FinID + "') AS FIN_NAME,ENTITY_ID ,(SELECT ENTITY_DESC FROM RECON_ENTITY WHERE ENTITY_ID ='" + EntityID + "') AS ENTITY_DESC,TRAN_ID,(CASE STATUS WHEN 'P' THEN 'PENDING' WHEN 'A' THEN 'ATHORIZED' WHEN 'R' THEN 'REJECTED' WHEN 'D' THEN 'DIRECT' END) AS STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE, REASON_CODE,REMARKS,DELETE_STATUS FROM RECON_CONFIG_TRAN_ID_TEMP WHERE STATUS IN ('P') AND FIN_ID='" + FinID + "'";
                    else
                        Query = "SELECT SNo,FIN_ID,(SELECT FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + FinID + "') AS FIN_NAME,ENTITY_ID ,(SELECT ENTITY_DESC FROM RECON_ENTITY WHERE ENTITY_ID ='" + EntityID + "') AS ENTITY_DESC,TRAN_ID,(CASE STATUS WHEN 'P' THEN 'PENDING' WHEN 'A' THEN 'ATHORIZED' WHEN 'R' THEN 'REJECTED' WHEN 'D' THEN 'DIRECT' END) AS STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE, REASON_CODE,REMARKS,DELETE_STATUS FROM RECON_CONFIG_TRAN_ID_TEMP WHERE STATUS IN ('P') AND FIN_ID='" + FinID + "' AND ENTITY_ID='" + EntityID + "'";
                if (HttpContext.Current.Session["MODE"].ToString() == "D")
                    if (EntityID == "0")
                        Query = "SELECT SNo,FIN_ID,(SELECT FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + FinID + "') AS FIN_NAME,ENTITY_ID ,(SELECT ENTITY_DESC FROM RECON_ENTITY WHERE ENTITY_ID ='" + EntityID + "') AS ENTITY_DESC,TRAN_ID,(CASE STATUS WHEN 'P' THEN 'PENDING' WHEN 'A' THEN 'ATHORIZED' WHEN 'R' THEN 'REJECTED' WHEN 'D' THEN 'DIRECT' END) AS STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE, REASON_CODE,REMARKS,DELETE_STATUS FROM RECON_CONFIG_TRAN_ID_TEMP WHERE DELETE_STATUS IS  NULL AND STATUS IN ('R','A') AND FIN_ID='" + FinID + "'";
                    else
                        Query = "SELECT SNo,FIN_ID,(SELECT FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + FinID + "') AS FIN_NAME,ENTITY_ID ,(SELECT ENTITY_DESC FROM RECON_ENTITY WHERE ENTITY_ID ='" + EntityID + "') AS ENTITY_DESC,TRAN_ID,(CASE STATUS WHEN 'P' THEN 'PENDING' WHEN 'A' THEN 'ATHORIZED' WHEN 'R' THEN 'REJECTED' WHEN 'D' THEN 'DIRECT' END) AS STATUS,MAKER_ID,CHECKER_ID,CREATED_DATE,AUTHORIZE_DATE, REASON_CODE,REMARKS,DELETE_STATUS FROM RECON_CONFIG_TRAN_ID_TEMP WHERE DELETE_STATUS IS  NULL AND STATUS IN ('R','A') AND FIN_ID='" + FinID + "' AND ENTITY_ID='" + EntityID + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            if (dt.Rows.Count != 0)
            {
                gv.DataSource = dt;
                gv.DataBind();
            }
            else
            {
                gv.DataSource = (DataTable)dt;
                gv.DataBind();
            }
        }

        public void BindEntityForBin(DropDownList ddl, string FinID, string PageName)
        {
            string Query = "";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindEntity() in Dropdownlist Start...");
                ddl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();

                //if (HttpContext.Current.Session["PFinId"].ToString() == "")
                //    Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_DESC FROM RECON_ENTITY  where FIN_ID IN ( SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinID + "' OR PFIN_ID='" + FinID + "')";
                //else
                Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "'";

                if (HttpContext.Current.Session["PFinId"].ToString() == "")
                    //Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_DESC FROM RECON_ENTITY A,RECON_FINANCIAL B WHERE A.FIN_ID='" + FinID + "' OR B.PFIN_ID='" + FinID + "'";
                    Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "'";
                else
                    Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "'";

                Write(PageName + "Calling BindEntity():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "ENTITY_NAME";
                ddl.DataValueField = "ENTITY_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindEntityy() in Dropdownlist Completed...");
            }
            else
            {
                Write(PageName + ":- BindEntity() in Dropdownlist Start...");
                ddl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["PFinId"].ToString() == "")
                    //Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_DESC FROM RECON_ENTITY  where FIN_ID IN ( SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinID + "' OR PFIN_ID='" + FinID + "')";
                    Query = "SELECT DISTINCT(ENTITY_ID) ENTITY_ID,ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "'";
                else
                    Query = "SELECT DISTINCT(ENTITY_ID) ENTITY_ID,ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "'";
                Write(PageName + "Calling BindEntity():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "ENTITY_NAME";
                ddl.DataValueField = "ENTITY_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindEntityy() in Dropdownlist Completed...");
            }
        }
        //BIND ENTITY IN DROPDOWNLIST
        public void BindOtherEntity(DropDownList ddl, string FinID, string PageName)
        {
            Write(PageName + ":- BindOtherEntity() in Dropdownlist Start...");
            ddl.Items.Clear();
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Query = "SELECT DISTINCT(ENTITY_ID),ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "' AND ENTITY_TYPE = 'N'";
                Write(PageName + "Calling BindEntity():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string Query = "SELECT DISTINCT(ENTITY_ID),ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "' AND ENTITY_TYPE = 'N'";
                Write(PageName + "Calling BindEntity():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "ENTITY_NAME";
            ddl.DataValueField = "ENTITY_ID";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
            BindTooltip(ddl, PageName);
            Write(PageName + ":- BindOtherEntity() in Dropdownlist Completed...");
        }
        public void BindOtherEntity(ListBox lbl, string FinID, string PageName)
        {
            Write(PageName + ":- BindOtherEntity() in Dropdownlist Start...");
            lbl.Items.Clear();
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Query = "SELECT DISTINCT(ENTITY_ID),ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "' AND ENTITY_TYPE = 'N'";
                Write(PageName + "Calling BindEntity():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string Query = "SELECT DISTINCT(ENTITY_ID),ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "' AND ENTITY_TYPE = 'N'";
                Write(PageName + "Calling BindEntity():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            lbl.DataSource = dt;
            lbl.DataTextField = "ENTITY_NAME";
            lbl.DataValueField = "ENTITY_ID";
            lbl.DataBind();
            lbl.Items.Insert(0, new ListItem("--Select--", "0"));
            BindTooltip(lbl, PageName);
            Write(PageName + ":- BindOtherEntity() in Dropdownlist Completed...");
        }
        //BIND ENTITY IN RADIOBUTTONLIST
        public void BindEntity(ListBox lib, string FinID, string PageName)
        {
            Write(PageName + ":- BindEntity() in Dropdownlist Start...");
            DataTable dt = new DataTable();
            string QUERY = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                QUERY = "SELECT DISTINCT(ENTITY_ID),ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "'";
                Write(PageName + "Calling BindEntity():Query[" + QUERY + "]");
                DAL.ReturnDataTable(QUERY, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                QUERY = "SELECT DISTINCT(ENTITY_ID),ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "'";
                Write(PageName + "Calling BindEntity():Query[" + QUERY + "]");
                DAL.ReturnDataTable(QUERY, CommandType.Text, dt);
            }
            lib.DataSource = dt;
            lib.DataTextField = "ENTITY_NAME";
            lib.DataValueField = "ENTITY_ID";
            lib.DataBind();
            lib.Items.Insert(0, new ListItem("--select--", "0"));
            BindTooltip(lib, PageName);
            Write(PageName + ":- BindEntity() in ListBox Completed...");
        }
        public void BindEntity(RadioButtonList rbl, string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindEntity() in Dropdownlist Start...");
                rbl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT DISTINCT(ENTITY_ID),ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "' AND DELETE_FLAG='NO'";
                Write(PageName + "Calling BindEntity():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                rbl.DataSource = dt;
                rbl.DataTextField = "ENTITY_NAME";
                rbl.DataValueField = "ENTITY_ID";
                rbl.DataBind();
                BindTooltip(rbl, PageName);
                Write(PageName + ":- BindEntityy() in RadioButtonList Completed...");
            }
            else
            {
                Write(PageName + ":- BindEntity() in Dropdownlist Start...");
                rbl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT DISTINCT(ENTITY_ID),ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "' AND DELETE_FLAG='NO'";
                Write(PageName + "Calling BindEntity():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                rbl.DataSource = dt;
                rbl.DataTextField = "ENTITY_NAME";
                rbl.DataValueField = "ENTITY_ID";
                rbl.DataBind();
                BindTooltip(rbl, PageName);
                Write(PageName + ":- BindEntityy() in RadioButtonList Completed...");
            }
        }
        //BIND ENTITY IN CHECKBOXLIST
        public void BindEntity(CheckBoxList cbl, string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindEntity() in Dropdownlist Start...");
                cbl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT DISTINCT(ENTITY_ID),ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "'";
                Write(PageName + "Calling BindEntity():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                cbl.DataSource = dt;
                cbl.DataTextField = "ENTITY_NAME";
                cbl.DataValueField = "ENTITY_ID";
                cbl.DataBind();
                BindTooltip(cbl, PageName);
                Write(PageName + ":- BindEntityy() in CheckBoxList Completed...");
            }
            else
            {
                Write(PageName + ":- BindEntity() in Dropdownlist Start...");
                cbl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT DISTINCT(ENTITY_ID),ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "'";
                Write(PageName + "Calling BindEntity():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                cbl.DataSource = dt;
                cbl.DataTextField = "ENTITY_NAME";
                cbl.DataValueField = "ENTITY_ID";
                cbl.DataBind();
                BindTooltip(cbl, PageName);
                Write(PageName + ":- BindEntityy() in CheckBoxList Completed...");
            }
        }
        //BIND ENTITY IN DATATABLE
        public DataTable BindEntity(string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindEntity() in Datatable Start...");
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT DISTINCT(ENTITY_ID),ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "'";
                Write(PageName + "Calling BindEntity():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                Write(PageName + ":- BindEntity() in Datatable Completed...");
                return dt;
            }
            else
            {
                Write(PageName + ":- BindEntity() in Datatable Start...");
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT DISTINCT(ENTITY_ID),ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "'";
                Write(PageName + "Calling BindEntity():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                Write(PageName + ":- BindEntity() in Datatable Completed...");
                return dt;
            }
        }

        public void BindCycle(DropDownList ddl, string FinID, string PageName)
        {
            string Query = "";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                //  Write(PageName + ":- BindCycle() in Dropdownlist Start...");
                ddl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();

                //if (HttpContext.Current.Session["PFinId"].ToString() == "")
                //    Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_DESC FROM RECON_ENTITY  where FIN_ID IN ( SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinID + "' OR PFIN_ID='" + FinID + "')";
                //else
                //Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_DESC FROM RECON_ENTITY WHERE FIN_ID='F2' AND DELETE_FLAG='NO'";
                if (HttpContext.Current.Session["PFinId"].ToString() == "")
                    //Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_DESC FROM RECON_ENTITY A,RECON_FINANCIAL B WHERE A.FIN_ID='" + FinID + "' OR B.PFIN_ID='" + FinID + "'";
                    Query = "SELECT DISTINCT(TYPE_ID) as TYPE_ID,TYPE_CYCLE_NAME FROM RECON_LOOKUP_CYCLE";
                else
                    Query = "SELECT DISTINCT(TYPE_ID) as TYPE_ID,TYPE_CYCLE_NAME FROM RECON_LOOKUP_CYCLE";

                // Write(PageName + "Calling BindEntity():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "TYPE_ID";
                ddl.DataValueField = "TYPE_CYCLE_NAME";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                //  Write(PageName + ":- BindEntityy() in Dropdownlist Completed...");
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                Write(PageName + ":- BindEntity() in Dropdownlist Start...");
                ddl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["PFinId"].ToString() == "")

                    Query = "SELECT DISTINCT(TYPE_ID) as TYPE_ID,TYPE_CYCLE_NAME FROM RECON_LOOKUP_CYCLE ";
                else
                    Query = "SELECT DISTINCT(TYPE_ID) as TYPE_ID,TYPE_CYCLE_NAME FROM RECON_LOOKUP_CYCLE ";
                Write(PageName + "Calling BindCycle():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "TYPE_CYCLE_NAME";
                ddl.DataValueField = "TYPE_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindCycle() in Dropdownlist Completed...");
            }
        }

        public void BindPartner(DropDownList ddl, string FinID, string PageName)
        {
            string Query = "";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                //  Write(PageName + ":- BindCycle() in Dropdownlist Start...");
                ddl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();

                //if (HttpContext.Current.Session["PFinId"].ToString() == "")
                //    Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_DESC FROM RECON_ENTITY  where FIN_ID IN ( SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinID + "' OR PFIN_ID='" + FinID + "')";
                //else
                //Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_DESC FROM RECON_ENTITY WHERE FIN_ID='F2' AND DELETE_FLAG='NO'";
                if (HttpContext.Current.Session["PFinId"].ToString() == "")
                    //Query = "SELECT DISTINCT(ENTITY_ID) as ENTITY_ID,ENTITY_DESC FROM RECON_ENTITY A,RECON_FINANCIAL B WHERE A.FIN_ID='" + FinID + "' OR B.PFIN_ID='" + FinID + "'";
                    Query = "SELECT PARTNER FROM RECON_LOOKUP_MICRO_ATM GROUP BY PARTNER";
                else
                    Query = "SELECT PARTNER FROM RECON_LOOKUP_MICRO_ATM GROUP BY PARTNER";

                // Write(PageName + "Calling BindPartner():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "PARTNER";
                ddl.DataValueField = "PARTNER";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                //  Write(PageName + ":- BindPartner() in Dropdownlist Completed...");
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                Write(PageName + ":- BindEntity() in Dropdownlist Start...");
                ddl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["PFinId"].ToString() == "")

                    Query = "SELECT DISTINCT(TYPE_ID) as TYPE_ID,TYPE_CYCLE_NAME FROM RECON_LOOKUP_CYCLE ";
                else
                    Query = "SELECT DISTINCT(TYPE_ID) as TYPE_ID,TYPE_CYCLE_NAME FROM RECON_LOOKUP_CYCLE ";
                Write(PageName + "Calling BindCycle():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "TYPE_CYCLE_NAME";
                ddl.DataValueField = "TYPE_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindCycle() in Dropdownlist Completed...");
            }
        }

        //BIND ENTITY WITH MERGED NETWORK
        public DataTable BindEntityMergedNetwork(string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
              //  Write(PageName + ":- BindEntityMergedNetwork() in Datatable Start...");
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                //string Query = "Select ENTITY_ID,ENTITY_NAME from RECON_ENTITY where ENTITY_TYPE='Y' AND FIN_ID='" + FinID + "'";
                //Query = Query + " UNION Select  ENTITY_ID,'MEMBER' AS ENTITY_NAME from RECON_ENTITY where ENTITY_TYPE='N' AND FIN_ID='" + FinID + "' and ROWNUM=1 ";
                string Query = " SELECT ENTITY_ID,ENTITY_NAME FROM RECON_ENTITY WHERE DELETE_FLAG='NO' AND ENTITY_TYPE = 'Y' AND FIN_ID IN (SELECT PFIN_ID FROM RECON_FINANCIAL WHERE FIN_ID = '" + FinID + "') ";
                Query = Query + " UNION SELECT ENTITY_ID, CASE WHEN ENTITY_NAME='ATM' THEN 'ATM/POS' ELSE ENTITY_NAME END AS ENTITY_NAME FROM RECON_ENTITY WHERE DELETE_FLAG='NO' AND ENTITY_TYPE = 'Y' AND FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID = '" + FinID + "') ";
                Query = Query + " UNION Select  ENTITY_ID,'MEMBER/NOSTRO' AS ENTITY_NAME from RECON_ENTITY where DELETE_FLAG='NO' AND ENTITY_TYPE='N' AND FIN_ID='" + FinID + "' and ROWNUM=1 ";
                //Write(PageName + "Calling BindEntityMergedNetwork():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
              //  Write(PageName + ":- BindEntityMergedNetwork() Query=" + Query);
              //  Write(PageName + ":- BindEntityMergedNetwork() in Datatable Completed...");
                return dt;
            }
            else
            {
              //  Write(PageName + ":- BindEntityMergedNetwork() in Datatable Start...");
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                //string Query = "Select ENTITY_ID,ENTITY_NAME from RECON_ENTITY where ENTITY_TYPE='Y' AND FIN_ID='" + FinID + "'";
                string Query = " SELECT ENTITY_ID,ENTITY_NAME FROM RECON_ENTITY WHERE DELETE_FLAG='NO' AND ENTITY_TYPE = 'Y' AND FIN_ID IN (SELECT PFIN_ID FROM RECON_FINANCIAL WHERE FIN_ID = '" + FinID + "') ";
                Query = Query + " UNION SELECT ENTITY_ID,ENTITY_NAME FROM RECON_ENTITY  WHERE DELETE_FLAG='NO' AND ENTITY_TYPE = 'Y' AND FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID = '" + FinID + "') ";
                Query = Query + " UNION Select top 1 ENTITY_ID,'MEMBER' AS ENTITY_NAME from RECON_ENTITY where DELETE_FLAG='NO' AND ENTITY_TYPE='N' AND FIN_ID='" + FinID + "'";
               // Write(PageName + "Calling BindEntityMergedNetwork():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
              //  Write(PageName + ":- BindEntityMergedNetwork() Query=" + Query);
              //  Write(PageName + ":- BindEntityMergedNetwork() in Datatable Completed...");
                return dt;
            }
        }
        public void BindEntityMergedNetwork(DropDownList ddl, string FinID, string PageName)
        {
            ddl.Items.Clear();
            Write(PageName + ":- BindEntityMergedNetwork() in Dropdown Start...");

            DataTable dt = new DataTable();
            string Query = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = " SELECT ENTITY_ID,ENTITY_NAME FROM RECON_ENTITY WHERE DELETE_FLAG='NO' AND ENTITY_TYPE = 'Y' AND FIN_ID IN (SELECT PFIN_ID FROM RECON_FINANCIAL WHERE FIN_ID = '" + FinID + "') ";
                Query = Query + " UNION SELECT ENTITY_ID,ENTITY_NAME FROM RECON_ENTITY WHERE DELETE_FLAG='NO' AND ENTITY_TYPE = 'Y' AND FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID = '" + FinID + "') ";
                Query = Query + " UNION Select  ENTITY_ID,'MEMBER' AS ENTITY_NAME from RECON_ENTITY where DELETE_FLAG='NO' AND ENTITY_TYPE='N' AND FIN_ID='" + FinID + "' and ROWNUM=1 ";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = " SELECT ENTITY_ID,ENTITY_NAME FROM RECON_ENTITY WHERE DELETE_FLAG='NO' AND ENTITY_TYPE = 'Y' AND FIN_ID IN (SELECT PFIN_ID FROM RECON_FINANCIAL WHERE FIN_ID = '" + FinID + "') ";
                Query = Query + " UNION SELECT ENTITY_ID,ENTITY_NAME FROM RECON_ENTITY WHERE DELETE_FLAG='NO' AND ENTITY_TYPE = 'Y' AND FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID = '" + FinID + "') ";
                Query = Query + " UNION Select top 1 ENTITY_ID,'MEMBER' AS ENTITY_NAME from RECON_ENTITY where DELETE_FLAG='NO' AND ENTITY_TYPE='N' AND FIN_ID='" + FinID + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            Write(PageName + "Calling BindEntityMergedNetwork():Query[" + Query + "]");
            ddl.DataSource = dt;
            ddl.DataTextField = "ENTITY_NAME";
            ddl.DataValueField = "ENTITY_ID";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
            BindTooltip(ddl, PageName);
            Write(PageName + ":- BindEntityMergedNetwork() Query=" + Query);
            Write(PageName + ":- BindEntityMergedNetwork() in Datatable Completed...");

        }
        public void BindBank(DropDownList ddl, string FinId, string FinName, string PageName)
        {
            Write(PageName + ";-BindBankName() in Dropdownlist Start...");
            ddl.Items.Clear();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            string Query = "SELECT FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "'";
            Write(PageName + " Calling BindBank():Query[" + Query + "]");
            DAL.ReturnDataTable(Query, CommandType.Text, dt);
            ddl.DataSource = dt;
            ddl.DataTextField = "FIN_NAME";
            ddl.DataValueField = "FIN_NAME";
            ddl.DataBind();
            BindTooltip(ddl, PageName);
            Write(PageName + ":- BindBankName() in Dropdownlist Completed...");
        }
        //BIND TERMINAL MAKE(TYPE) IN DROPDOWNLIST
        public void BindTerminalType(DropDownList ddl, string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindTerminalType() in Dropdownlist Start...");
                ddl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT TERMINAL_NAME,TERMINAL_DESC FROM RECON_CONFIG_TERMINALMAKE WHERE FIN_ID = '" + FinID + "' ORDER BY TERMINAL_NAME ASC";
                Write(PageName + "Calling BindTerminalType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "TERMINAL_NAME";
                ddl.DataValueField = "TERMINAL_DESC";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindTerminalType() in Dropdownlist Completed...");
            }
            else
            {
                Write(PageName + ":- BindTerminalType() in Dropdownlist Start...");
                ddl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT TERMINAL_NAME,TERMINAL_DESC FROM RECON_CONFIG_TERMINALMAKE WHERE FIN_ID = '" + FinID + "' ORDER BY TERMINAL_NAME ASC";
                Write(PageName + "Calling BindTerminalType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "TERMINAL_NAME";
                ddl.DataValueField = "TERMINAL_DESC";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindTerminalType() in Dropdownlist Completed...");
            }
        }
        //BIND TERMINAL MAKE(TYPE) IN RADIOBUTTONLIST
        public void BindTerminalType(RadioButtonList rbl, string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindTerminalType() in Dropdownlist Start...");
                rbl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT TERMINAL_NAME,TERMINAL_ID FROM RECON_CONFIG_TERMINALMAKE WHERE FIN_ID = '" + FinID + "' ORDER BY TERMINAL_NAME ASC";
                Write(PageName + "Calling BindTerminalType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                rbl.DataSource = dt;
                rbl.DataTextField = "TERMINAL_NAME";
                rbl.DataValueField = "TERMINAL_ID";
                rbl.DataBind();
                BindTooltip(rbl, PageName);
                Write(PageName + ":- BindTerminalType() in RadioButtonList Completed...");
            }
            else
            {
                Write(PageName + ":- BindTerminalType() in Dropdownlist Start...");
                rbl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT TERMINAL_NAME,TERMINAL_ID FROM RECON_CONFIG_TERMINALMAKE WHERE FIN_ID = '" + FinID + "' ORDER BY TERMINAL_NAME ASC";
                Write(PageName + "Calling BindTerminalType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                rbl.DataSource = dt;
                rbl.DataTextField = "TERMINAL_NAME";
                rbl.DataValueField = "TERMINAL_ID";
                rbl.DataBind();
                BindTooltip(rbl, PageName);
                Write(PageName + ":- BindTerminalType() in RadioButtonList Completed...");
            }
        }
        //BIND TERMINAL MAKE(TYPE) IN CHECKBOXLIST
        public void BindTerminalType(CheckBoxList cbl, string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindTerminalType() in Dropdownlist Start...");
                cbl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT TERMINAL_NAME,TERMINAL_ID FROM RECON_CONFIG_TERMINALMAKE WHERE FIN_ID = '" + FinID + "' ORDER BY TERMINAL_NAME ASC";
                Write(PageName + "Calling BindTerminalType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                cbl.DataSource = dt;
                cbl.DataTextField = "TERMINAL_NAME";
                cbl.DataValueField = "TERMINAL_ID";
                cbl.DataBind();
                BindTooltip(cbl, PageName);
                Write(PageName + ":- BindTerminalType() in CheckBoxList Completed...");
            }
            else
            {
                Write(PageName + ":- BindTerminalType() in Dropdownlist Start...");
                cbl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT TERMINAL_NAME,TERMINAL_ID FROM RECON_CONFIG_TERMINALMAKE WHERE FIN_ID = '" + FinID + "' ORDER BY TERMINAL_NAME ASC";
                Write(PageName + "Calling BindTerminalType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                cbl.DataSource = dt;
                cbl.DataTextField = "TERMINAL_NAME";
                cbl.DataValueField = "TERMINAL_ID";
                cbl.DataBind();
                BindTooltip(cbl, PageName);
                Write(PageName + ":- BindTerminalType() in CheckBoxList Completed...");
            }
        }

        public DataTable BindDistricts(CheckBoxList cbl, string Zone, string FinId, string PageName)
        {
            string query = string.Empty;
            // Write(PageName + ":- BindTerminalId() in CheckBoxList Start...");
            cbl.Items.Clear();
            DataTable dt = new DataTable();

            if ((HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == string.Empty) && Zone != "")
            {
                query = "SELECT AGENT_ID,AGENT_DESC FROM RECON_CONFIG_AGENT WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "') AND ZONE_ID in (" + Zone + ") ";
            
                //else
                // query = "SELECT AGENT_ID,AGENT_DESC FROM RECON_CONFIG_AGENT WHERE FIN_ID='" + FinId + "'";

                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(query, CommandType.Text, dt);
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(query, CommandType.Text, dt);
                }
                cbl.DataSource = dt;
                cbl.DataTextField = "AGENT_DESC";
                cbl.DataValueField = "AGENT_ID";
                cbl.DataBind();
                Write(PageName + ":- BindDistrict() in CheckBoxList Query=" + query);
                Write(PageName + ":- BindDistrict() in CheckBoxList Ended......");
            }
            return dt;
        }
        public DataTable BindBranches(CheckBoxList cbl, string District, string FinId, string PageName)
        {
            string query = string.Empty;
            // Write(PageName + ":- BindTerminalId() in CheckBoxList Start...");
            cbl.Items.Clear();
            DataTable dt = new DataTable();

            if ((HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == string.Empty) && District != string.Empty)
            {
                query = "SELECT BIC,BRANCH_NAME FROM RECON_CONFIG_BRANCH WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "') AND AGENT_ID in (" + District + ") AND DELETE_STATUS IS NULL";
                //else
                // query = "SELECT BIC,BRANCH_NAME FROM RECON_CONFIG_BRANCH WHERE FIN_ID='" + FinId + "' AND DELETE_STATUS IS NULL";

                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(query, CommandType.Text, dt);
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(query, CommandType.Text, dt);
                }
                cbl.DataSource = dt;
                cbl.DataTextField = "BRANCH_NAME";
                cbl.DataValueField = "BIC";
                cbl.DataBind();
                Write(PageName + ":- BindDistrict() in CheckBoxList Query=" + query);
                Write(PageName + ":- BindDistrict() in CheckBoxList Ended......");

            }
            return dt;
        }

        //BIND TERMINAL MAKE(TYPE) IN DATATABLE
        public DataTable BindTerminalType(string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindTerminalType() in Datatable Start...");
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT TERMINAL_NAME,TERMINAL_ID FROM RECON_CONFIG_TERMINALMAKE WHERE FIN_ID = '" + FinID + "' ORDER BY TERMINAL_NAME ASC";
                Write(PageName + "Calling BindTerminalType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                Write(PageName + ":- BindTerminalType() in Datatable Completed...");
                return dt;
            }
            else
            {
                Write(PageName + ":- BindTerminalType() in Datatable Start...");
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT TERMINAL_NAME,TERMINAL_ID FROM RECON_CONFIG_TERMINALMAKE WHERE FIN_ID = '" + FinID + "' ORDER BY TERMINAL_NAME ASC";
                Write(PageName + "Calling BindTerminalType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                Write(PageName + ":- BindTerminalType() in Datatable Completed...");
                return dt;
            }
        }


        //BIND REPORT GROUP NAME IN DROPDOWNLIST
        public void BindReportGroupName(DropDownList ddl, string FinID, string Report_id, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                //Write(PageName + ":- BindReportGroupName() in Dropdownlist Start...");
                ddl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT  GROUP_ID,GROUP_NAME FROM RECON_REPORTS_GROUP WHERE FIN_ID = '" + FinID + "' AND REPORT_ID='" + Report_id + "'";
               // Write(PageName + "Calling BindReportGroupName():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "GROUP_NAME";
                ddl.DataValueField = "GROUP_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
               // Write(PageName + ":- BindReportGroupName() in Dropdownlist Completed...");
            }
            else
            {
                Write(PageName + ":- BindReportGroupName() in Dropdownlist Start...");
                ddl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT  GROUP_ID,GROUP_NAME FROM RECON_REPORTS_GROUP WHERE FIN_ID = '" + FinID + "' AND REPORT_ID='" + Report_id + "'";
                Write(PageName + "Calling BindReportGroupName():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "GROUP_NAME";
                ddl.DataValueField = "GROUP_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindReportGroupName() in Dropdownlist Completed...");
            }
        }
        public void BindNostroName(DropDownList ddl, string FinID, string Report_id, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                //Write(PageName + ":- BindReportGroupName() in Dropdownlist Start...");
                ddl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT  DISTINCT SWIFT_ACC FROM RECON_LOOKUP_NOSTROACC Order by SWIFT_ACC";
                // Write(PageName + "Calling BindReportGroupName():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "SWIFT_ACC";
                ddl.DataValueField = "SWIFT_ACC";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                // Write(PageName + ":- BindReportGroupName() in Dropdownlist Completed...");
            }
            else
            {
                Write(PageName + ":- BindReportGroupName() in Dropdownlist Start...");
                ddl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT  GROUP_ID,GROUP_NAME FROM RECON_REPORTS_GROUP WHERE FIN_ID = '" + FinID + "' AND REPORT_ID='" + Report_id + "'";
                Write(PageName + "Calling BindReportGroupName():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "GROUP_NAME";
                ddl.DataValueField = "GROUP_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindReportGroupName() in Dropdownlist Completed...");
            }
        }

        public void BindNostroNamecurrency(DropDownList ddl, string FinID, string Report_id, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                //Write(PageName + ":- BindReportGroupName() in Dropdownlist Start...");
                ddl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT  DISTINCT SWIFT_ACC||'_' || CURRENCY_CODE AS SWIFT_ACC FROM RECON_LOOKUP_NOSTROACC Order by SWIFT_ACC";
                // Write(PageName + "Calling BindReportGroupName():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "SWIFT_ACC";
                ddl.DataValueField = "SWIFT_ACC";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                // Write(PageName + ":- BindReportGroupName() in Dropdownlist Completed...");
            }
            else
            {
                Write(PageName + ":- BindReportGroupName() in Dropdownlist Start...");
                ddl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT  GROUP_ID,GROUP_NAME FROM RECON_REPORTS_GROUP WHERE FIN_ID = '" + FinID + "' AND REPORT_ID='" + Report_id + "'";
                Write(PageName + "Calling BindReportGroupName():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "GROUP_NAME";
                ddl.DataValueField = "GROUP_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindReportGroupName() in Dropdownlist Completed...");
            }
        }
        public DataTable BindFieldType(DropDownList ddl, string PageName)
        {
            string Query = string.Empty;
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT FIELD_DESC,FIELD_VALUE FROM RECON_FIELD_TYPE";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT FIELD_DESC,FIELD_VALUE FROM RECON_FIELD_TYPE";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "FIELD_DESC";
            ddl.DataValueField = "FIELD_VALUE";
            ddl.DataBind();
            // ddl.Items.Insert(0, new ListItem("0", "--Select--"));
            BindTooltip(ddl, PageName);
            Write(PageName + ":- BindFieldType() in Dropdownlist Query=" + Query);
            return dt;
        }
        //BIND GROUP NAME IN DROPDOWNLIST
        public void BindGroupName(DropDownList ddl, string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindGroupType() in Dropdownlist Start...");
                ddl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT GROUP_NAME,GROUP_ID FROM RECON_CONFIG_GROUP WHERE FIN_ID = '" + FinID + "' ORDER BY GROUP_NAME ASC";
                Write(PageName + "Calling BindGroupType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "GROUP_NAME";
                ddl.DataValueField = "GROUP_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindGroupType() in Dropdownlist Completed...");
            }
            else
            {
                Write(PageName + ":- BindGroupType() in Dropdownlist Start...");
                ddl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT GROUP_NAME,GROUP_ID FROM RECON_CONFIG_GROUP WHERE FIN_ID = '" + FinID + "' ORDER BY GROUP_NAME ASC";
                Write(PageName + "Calling BindGroupType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "GROUP_NAME";
                ddl.DataValueField = "GROUP_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindGroupType() in Dropdownlist Completed...");
            }
        }
        //BIND GROUP NAME IN RADIOBUTTONLIST
        public void BindGroupName(RadioButtonList rbl, string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindGroupType() in Dropdownlist Start...");
                rbl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT GROUP_NAME,GROUP_ID FROM RECON_CONFIG_GROUP WHERE FIN_ID = '" + FinID + "' ORDER BY GROUP_NAME ASC";
                Write(PageName + "Calling BindGroupType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                rbl.DataSource = dt;
                rbl.DataTextField = "GROUP_NAME";
                rbl.DataValueField = "GROUP_ID";
                rbl.DataBind();
                BindTooltip(rbl, PageName);
                Write(PageName + ":- BindGroupType() in RadioButtonList Completed...");
            }
            else
            {
                Write(PageName + ":- BindGroupType() in Dropdownlist Start...");
                rbl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT GROUP_NAME,GROUP_ID FROM RECON_CONFIG_GROUP WHERE FIN_ID = '" + FinID + "' ORDER BY GROUP_NAME ASC";
                Write(PageName + "Calling BindGroupType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                rbl.DataSource = dt;
                rbl.DataTextField = "GROUP_NAME";
                rbl.DataValueField = "GROUP_ID";
                rbl.DataBind();
                BindTooltip(rbl, PageName);
                Write(PageName + ":- BindGroupType() in RadioButtonList Completed...");
            }
        }
        //BIND GROUP NAME IN CHECKBOXLIST
        public void BindGroupName(CheckBoxList cbl, string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindGroupType() in Dropdownlist Start...");
                cbl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT GROUP_NAME,GROUP_ID FROM RECON_CONFIG_GROUP WHERE FIN_ID = '" + FinID + "' ORDER BY GROUP_NAME ASC";
                Write(PageName + "Calling BindGroupType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                cbl.DataSource = dt;
                cbl.DataTextField = "GROUP_NAME";
                cbl.DataValueField = "GROUP_ID";
                cbl.DataBind();
                BindTooltip(cbl, PageName);
                Write(PageName + ":- BindGroupType() in CheckBoxList Completed...");
            }
            else
            {
                Write(PageName + ":- BindGroupType() in Dropdownlist Start...");
                cbl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT GROUP_NAME,GROUP_ID FROM RECON_CONFIG_GROUP WHERE FIN_ID = '" + FinID + "' ORDER BY GROUP_NAME ASC";
                Write(PageName + "Calling BindGroupType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                cbl.DataSource = dt;
                cbl.DataTextField = "GROUP_NAME";
                cbl.DataValueField = "GROUP_ID";
                cbl.DataBind();
                BindTooltip(cbl, PageName);
                Write(PageName + ":- BindGroupType() in CheckBoxList Completed...");
            }
        }
        //BIND GROUP NAME IN DATATABLE
        public DataTable BindGroupName(string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindGroupType() in Datatable Start...");
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT GROUP_NAME,GROUP_ID FROM RECON_CONFIG_GROUP WHERE FIN_ID = '" + FinID + "' ORDER BY GROUP_NAME ASC";
                Write(PageName + "Calling BindGroupType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                Write(PageName + ":- BindGroupType() in Datatable Completed...");
                return dt;
            }
            else
            {
                Write(PageName + ":- BindGroupType() in Datatable Start...");
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT GROUP_NAME,GROUP_ID FROM RECON_CONFIG_GROUP WHERE FIN_ID = '" + FinID + "' ORDER BY GROUP_NAME ASC";
                Write(PageName + "Calling BindGroupType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                Write(PageName + ":- BindGroupType() in Datatable Completed...");
                return dt;
            }
        }
        //BIND REGION_NAME IN DROPDOWNLIST
        public void BindRegionName(DropDownList ddl, string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindTerminalType() in Dropdownlist Start...");
                ddl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT REGION_NAME,REGION_ID FROM RECON_CONFIG_REGION WHERE FIN_ID = '" + FinID + "' ORDER BY REGION_NAME ASC";
                Write(PageName + "Calling BindTerminalType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "REGION_NAME";
                ddl.DataValueField = "REGION_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindTerminalType() in Dropdownlist Completed...");
            }
            else
            {
                Write(PageName + ":- BindTerminalType() in Dropdownlist Start...");
                ddl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT REGION_NAME,REGION_ID FROM RECON_CONFIG_REGION WHERE FIN_ID = '" + FinID + "' ORDER BY REGION_NAME ASC";
                Write(PageName + "Calling BindTerminalType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "REGION_NAME";
                ddl.DataValueField = "REGION_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindTerminalType() in Dropdownlist Completed...");
            }
        }
        //BIND REGION_NAME IN RADIOBUTTONLIST
        public void BindRegionName(RadioButtonList rbl, string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindTerminalType() in Dropdownlist Start...");
                rbl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT REGION_NAME,REGION_ID FROM RECON_CONFIG_REGION WHERE FIN_ID = '" + FinID + "' ORDER BY REGION_NAME ASC";
                Write(PageName + "Calling BindTerminalType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                rbl.DataSource = dt;
                rbl.DataTextField = "REGION_NAME";
                rbl.DataValueField = "REGION_ID";
                rbl.DataBind();
                BindTooltip(rbl, PageName);
                Write(PageName + ":- BindTerminalType() in RadioButtonList Completed...");
            }
            else
            {
                Write(PageName + ":- BindTerminalType() in Dropdownlist Start...");
                rbl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT REGION_NAME,REGION_ID FROM RECON_CONFIG_REGION WHERE FIN_ID = '" + FinID + "' ORDER BY REGION_NAME ASC";
                Write(PageName + "Calling BindTerminalType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                rbl.DataSource = dt;
                rbl.DataTextField = "REGION_NAME";
                rbl.DataValueField = "REGION_ID";
                rbl.DataBind();
                BindTooltip(rbl, PageName);
                Write(PageName + ":- BindTerminalType() in RadioButtonList Completed...");
            }
        }
        //BIND REGION_NAME IN CHECKBOXLIST
        public void BindRegionName(CheckBoxList cbl, string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindTerminalType() in Dropdownlist Start...");
                cbl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT REGION_NAME,REGION_ID FROM RECON_CONFIG_REGION WHERE FIN_ID = '" + FinID + "' ORDER BY REGION_NAME ASC";
                Write(PageName + "Calling BindTerminalType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                cbl.DataSource = dt;
                cbl.DataTextField = "REGION_NAME";
                cbl.DataValueField = "REGION_ID";
                cbl.DataBind();
                BindTooltip(cbl, PageName);
                Write(PageName + ":- BindTerminalType() in CheckBoxList Completed...");
            }
            else
            {
                Write(PageName + ":- BindTerminalType() in Dropdownlist Start...");
                cbl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT REGION_NAME,REGION_ID FROM RECON_CONFIG_REGION WHERE FIN_ID = '" + FinID + "' ORDER BY REGION_NAME ASC";
                Write(PageName + "Calling BindTerminalType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                cbl.DataSource = dt;
                cbl.DataTextField = "REGION_NAME";
                cbl.DataValueField = "REGION_ID";
                cbl.DataBind();
                BindTooltip(cbl, PageName);
                Write(PageName + ":- BindTerminalType() in CheckBoxList Completed...");
            }
        }
        //BIND REGION_NAME IN DATATABLE
        public DataTable BindRegionName(string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindTerminalType() in Datatable Start...");
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT REGION_NAME FROM RECON_CONFIG_REGION WHERE FIN_ID = '" + FinID + "' ORDER BY REGION_NAME ASC";
                Write(PageName + "Calling BindTerminalType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                Write(PageName + ":- BindTerminalType() in Datatable Completed...");
                return dt;
            }
            else
            {
                Write(PageName + ":- BindTerminalType() in Datatable Start...");
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT REGION_NAME FROM RECON_CONFIG_REGION WHERE FIN_ID = '" + FinID + "' ORDER BY REGION_NAME ASC";
                Write(PageName + "Calling BindTerminalType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                Write(PageName + ":- BindTerminalType() in Datatable Completed...");
                return dt;
            }
        }
        //BIND AGENT_NAME IN DROPDOWNLIST
        public void BindAgentName(DropDownList ddl, string FinID, string User, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                // Write(PageName + ":- BindAgentType() in Dropdownlist Start...");
                ddl.Items.Clear();
                string District_id = "";
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();

                string Qry = "SELECT DISTRICT FROM RECON_USER_BRANCH_DETAILS  A INNER JOIN RECON_USER_INFORMATION B  ON A.USER_ID=B.USER_ID WHERE B.USER_NAME='" + User + "'";
                District_id = DAL.ReturnScalar(Qry, CommandType.Text);

                if (District_id != "")
                {
                    string Query = "SELECT AGENT_NAME ,AGENT_NAME||'-'||AGENT_DESC AS AGENT_DESC FROM RECON_CONFIG_AGENT WHERE FIN_ID = '" + FinID + "' AND AGENT_ID IN (" + District_id + ") ORDER BY AGENT_NAME ASC";
                    //Write(PageName + "Calling BindAgentType():Query[" + Query + "]");
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    ddl.DataSource = dt;
                    ddl.DataTextField = "AGENT_DESC";
                    ddl.DataValueField = "AGENT_NAME";
                    ddl.DataBind();
                }
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);

                // Write(PageName + ":- BindAgentType() in Dropdownlist Completed...");
            }
            else
            {
                //Write(PageName + ":- BindAgentType() in Dropdownlist Start...");
                ddl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT AGENT_NAME,AGENT_ID FROM RECON_CONFIG_AGENT WHERE FIN_ID = '" + FinID + "' ORDER BY AGENT_NAME ASC";
                Write(PageName + "Calling BindAgentType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "AGENT_NAME";
                ddl.DataValueField = "AGENT_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                //  Write(PageName + ":- BindAgentType() in Dropdownlist Completed...");
            }
        }

        public void BindAgent(DropDownList ddl, string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                // Write(PageName + ":- BindAgentType() in Dropdownlist Start...");
                ddl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT AGENT_ID ,AGENT_DESC FROM RECON_CONFIG_AGENT WHERE FIN_ID = '" + FinID + "' ORDER BY AGENT_NAME ASC";
                //Write(PageName + "Calling BindAgentType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "AGENT_DESC";
                ddl.DataValueField = "AGENT_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                // Write(PageName + ":- BindAgentType() in Dropdownlist Completed...");
            }
            else
            {
                //Write(PageName + ":- BindAgentType() in Dropdownlist Start...");
                ddl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT AGENT_ID ,AGENT_DESC FROM RECON_CONFIG_AGENT WHERE FIN_ID = '" + FinID + "' ORDER BY AGENT_NAME ASC";
                Write(PageName + "Calling BindAgentType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "AGENT_NAME";
                ddl.DataValueField = "AGENT_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                //  Write(PageName + ":- BindAgentType() in Dropdownlist Completed...");
            }
        }

        public void BindTerminalType(string FinId, DropDownList dd3)
        {
            string Query = string.Empty;
            try
            {
                DataTable dt = new DataTable();
                if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    Query = "select FIN_ID,TERMINAL_TYPE_ID,TERMINAL_TYPE_NAME from RECON_LOOKUP_TERMINAL_TYPE where FIN_ID='" + FinId + "'";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    Query = "select FIN_ID,TERMINAL_TYPE_ID,TERMINAL_TYPE_NAME from RECON_LOOKUP_TERMINAL_TYPE where FIN_ID='" + FinId + "'";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                dd3.Items.Clear();
                dd3.DataSource = dt;
                dd3.DataTextField = "TERMINAL_TYPE_NAME";
                dd3.DataValueField = "TERMINAL_TYPE_ID";
                dd3.DataBind();
                dd3.Items.Insert(0, new ListItem("--Select--", "0"));
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }

        }
        //BIND AGENT_NAME IN RADIOBUTTONLIST
        public void BindAgentName(RadioButtonList rbl, string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindAgentType() in Dropdownlist Start...");
                rbl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT AGENT_NAME,AGENT_ID FROM RECON_CONFIG_AGENT WHERE FIN_ID = '" + FinID + "' ORDER BY AGENT_NAME ASC";
                Write(PageName + "Calling BindAgentType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                rbl.DataSource = dt;
                rbl.DataTextField = "AGENT_NAME";
                rbl.DataValueField = "AGENT_ID";
                rbl.DataBind();
                BindTooltip(rbl, PageName);
                Write(PageName + ":- BindAgentType() in RadioButtonList Completed...");
            }
            else
            {
                Write(PageName + ":- BindAgentType() in Dropdownlist Start...");
                rbl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT AGENT_NAME,AGENT_ID FROM RECON_CONFIG_AGENT WHERE FIN_ID = '" + FinID + "' ORDER BY AGENT_NAME ASC";
                Write(PageName + "Calling BindAgentType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                rbl.DataSource = dt;
                rbl.DataTextField = "AGENT_NAME";
                rbl.DataValueField = "AGENT_ID";
                rbl.DataBind();
                BindTooltip(rbl, PageName);
                Write(PageName + ":- BindAgentType() in RadioButtonList Completed...");
            }
        }
        //BIND AGENT_NAME IN CHECKBOXLIST
        public void BindAgentName(CheckBoxList cbl, string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindAgentType() in Dropdownlist Start...");
                cbl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT AGENT_NAME,AGENT_ID FROM RECON_CONFIG_AGENT WHERE FIN_ID = '" + FinID + "' ORDER BY AGENT_NAME ASC";
                Write(PageName + "Calling BindAgentType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                cbl.DataSource = dt;
                cbl.DataTextField = "AGENT_NAME";
                cbl.DataValueField = "AGENT_ID";
                cbl.DataBind();
                BindTooltip(cbl, PageName);
                Write(PageName + ":- BindAgentType() in CheckBoxList Completed...");
            }
            else
            {
                Write(PageName + ":- BindAgentType() in Dropdownlist Start...");
                cbl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT AGENT_NAME,AGENT_ID FROM RECON_CONFIG_AGENT WHERE FIN_ID = '" + FinID + "' ORDER BY AGENT_NAME ASC";
                Write(PageName + "Calling BindAgentType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                cbl.DataSource = dt;
                cbl.DataTextField = "AGENT_NAME";
                cbl.DataValueField = "AGENT_ID";
                cbl.DataBind();
                BindTooltip(cbl, PageName);
                Write(PageName + ":- BindAgentType() in CheckBoxList Completed...");
            }
        }
        //BIND AGENT_NAME IN DATATABLE
        public DataTable BindAgentName(string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindAgentType() in Datatable Start...");
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT AGENT_NAME,AGENT_ID FROM RECON_CONFIG_AGENT WHERE FIN_ID = '" + FinID + "' ORDER BY AGENT_NAME ASC";
                Write(PageName + "Calling BindAgentType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                Write(PageName + ":- BindAgentType() in Datatable Completed...");
                return dt;
            }
            else
            {
                Write(PageName + ":- BindAgentType() in Datatable Start...");
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT AGENT_NAME,AGENT_ID FROM RECON_CONFIG_AGENT WHERE FIN_ID = '" + FinID + "' ORDER BY AGENT_NAME ASC";
                Write(PageName + "Calling BindAgentType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                Write(PageName + ":- BindAgentType() in Datatable Completed...");
                return dt;
            }
        }
        //BIND DISPUTE TYPE IN DROPDOWNLIST
        public void BindDisputeType(DropDownList ddl, string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindDisputeType() in Dropdownlist Start...");
                ddl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT DISPUTE_NAME,DISPUTE_TYPE FROM RECON_LOOKUP_DISPUTE_TYPE";
                Write(PageName + ":-Calling BindDisputeType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "DISPUTE_NAME";
                ddl.DataValueField = "DISPUTE_TYPE";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindDisputeType() completed...");
            }
            else
            {
                Write(PageName + ":- BindDisputeType() in Dropdownlist Start...");
                ddl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT DISPUTE_NAME,DISPUTE_TYPE FROM RECON_LOOKUP_DISPUTE_TYPE";
                Write(PageName + ":-Calling BindDisputeType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "DISPUTE_NAME";
                ddl.DataValueField = "DISPUTE_TYPE";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindDisputeType() completed...");
            }
        }
        //BIND DISPUTE TYPE IN RADIOBUTTONLIST
        public void BindDisputeType(RadioButtonList rbl, string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindDisputeType() in Radiobuttonlist Start...");
                rbl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT DISPUTE_NAME,DISPUTE_TYPE FROM RECON_LOOKUP_DISPUTE_TYPE";
                Write(PageName + ":-Calling BindDisputeType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                rbl.DataSource = dt;
                rbl.DataTextField = "DISPUTE_NAME";
                rbl.DataValueField = "DISPUTE_TYPE";
                rbl.DataBind();
                rbl.Items.Insert(0, new ListItem("--Select--", "--Select--"));
                BindTooltip(rbl, PageName);
                Write(PageName + ":- BindDisputeType() in Radiobuttonlist Completed...");
            }
            else
            {
                Write(PageName + ":- BindDisputeType() in Radiobuttonlist Start...");
                rbl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT DISPUTE_NAME,DISPUTE_TYPE FROM RECON_LOOKUP_DISPUTE_TYPE";
                Write(PageName + ":-Calling BindDisputeType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                rbl.DataSource = dt;
                rbl.DataTextField = "DISPUTE_NAME";
                rbl.DataValueField = "DISPUTE_TYPE";
                rbl.DataBind();
                rbl.Items.Insert(0, new ListItem("--Select--", "--Select--"));
                BindTooltip(rbl, PageName);
                Write(PageName + ":- BindDisputeType() in Radiobuttonlist Completed...");
            }
        }
        //BIND DISPUTE TYPE BY DATATABLE
        public DataTable BindDisputeType(string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindDisputeType() in Datatable Start...");
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT DISPUTE_NAME,DISPUTE_TYPE FROM RECON_LOOKUP_DISPUTE_TYPE";
                Write(PageName + ":-Calling BindDisputeType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                Write(PageName + ":- BindDisputeType() in Datatable Completed...");
                return dt;
            }
            else
            {
                Write(PageName + ":- BindDisputeType() in Datatable Start...");
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT DISPUTE_NAME,DISPUTE_TYPE FROM RECON_LOOKUP_DISPUTE_TYPE";
                Write(PageName + ":-Calling BindDisputeType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                Write(PageName + ":- BindDisputeType() in Datatable Completed...");
                return dt;
            }
        }
        //BIND FILE ID IN DROPDOWNLIST
        public void BindFileID(DropDownList ddl, string EntityID, string PageName)
        {
            Write(PageName + ":- BindFileID() in Dropdownlist Start...");
            ddl.Items.Clear();
            DataTable dt = new DataTable();
            string Query = "SELECT SOURCE_DESC,SOURCE_ID FROM RECON_CONFIG_SOURCE_ID WHERE SOURCE_TYPE=1 AND STATUS='E' AND SOURCE_ID IN (SELECT SOURCE_ID FROM RECON_CONFIG_ENTITY_SOURCE WHERE ENTITY_ID='" + EntityID.Trim() + "')";
            Write(PageName + "Calling BindFileID():Query[" + Query + "]");
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "SOURCE_DESC";
            ddl.DataValueField = "SOURCE_ID";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
            BindTooltip(ddl, PageName);
            Write(PageName + ":- BindFileID() in Dropdownlist Completed...");
        }
        //BIND FILE ID IN DATATABLE
        public DataTable BindFileID(string EntityID, string PageName)
        {
            Write(PageName + ":- BindFileID() in Datatable Start...");
            DataTable dt = new DataTable();
            string Query = "SELECT SOURCE_DESC,SOURCE_ID FROM RECON_CONFIG_SOURCE_ID WHERE SOURCE_TYPE=1 AND STATUS='E' AND SOURCE_ID IN (SELECT SOURCE_ID FROM RECON_CONFIG_ENTITY_SOURCE WHERE ENTITY_ID='" + EntityID.Trim() + "')";
            Write(PageName + "Calling BindFileID():Query[" + Query + "]");
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            Write(PageName + ":- BindFileID() in Datatable Completed...");
            return dt;
        }
        //BIND FILEMODE
        public string BindFileMode(string FileID, string PageName)
        {
            Write(PageName + ":- BindFileMode() Start...");
            string FileMode = "0";
            string Query = "SELECT MODE_ID FROM RECON_CONFIG_TXN_MODE WHERE MODE_ID =(SELECT DISTINCT(TXN_MODE) FROM RECON_CONFIG_FILE_STRUCTURE WHERE FILE_ID='" + FileID.Trim() + "' AND RECORD_TYPE='D')";
            Write(PageName + "Calling BindFileMode():Query[" + Query + "]");
            Write(PageName + ":- BindFileMode() Completed...");
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                return FileMode = DAL.ReturnScalar(Query, CommandType.Text);
            }
            else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                return FileMode = DAL.ReturnScalar(Query, CommandType.Text);
            }
            return null;
        }
        //BIND RECORD DESCRIPTION IN DROPDOWNLIST
        public void BindRecordDesc(DropDownList ddl, string FileID, string PageName)
        {
            Write(PageName + ":- BindRecordDesc() in Dropdownlist Start...");
            ddl.Items.Clear();

            DataTable dt = new DataTable();
            string Query = "SELECT RECORD_DESC,RECORD_VAL FROM RECON_RECORD_DESC WHERE RECORD_VAL IN (SELECT RECORD_TYPE FROM RECON_CONFIG_FILE_STRUCTURE WHERE FILE_ID='" + FileID.Trim() + "')";
            Write(PageName + "Calling BindRecordDesc():Query[" + Query + "]");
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
            ddl.DataTextField = "RECORD_DESC";
            ddl.DataValueField = "RECORD_VAL";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "None"));
            BindTooltip(ddl, PageName);
            Write(PageName + ":- Bind BindRecordDesc() in Dropdownlist Completed...");
        }
        //BIND RECORD DESCRIPTION IN DATATABLE
        public DataTable BindRecordDesc(string FileID, string PageName)
        {
            Write(PageName + ":- BindRecordDesc() in Datatable Start...");
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            string Query = "SELECT RECORD_DESC,RECORD_VAL FROM RECON_RECORD_DESC WHERE MODE=1 AND RECORD_VAL IN (SELECT RECORD_TYPE FROM RECON_CONFIG_FILE_STRUCTURE WHERE FILE_ID='" + FileID.Trim() + "')";
            Write(PageName + "Calling BindRecordDesc():Query[" + Query + "]");
            DAL.ReturnDataTable(Query, CommandType.Text, dt);
            Write(PageName + ":- Bind BindRecordDesc() in Datatable Completed...");
            return dt;
        }
        //BIND TABLE FIELD IN DROPDOWNLIST
        public void BindTblFieldForSql(DropDownList ddl, string TableName, string PageName)
        {
            Write(PageName + ":- BindTblField() in Dropdownlist Start...");
            ddl.Items.Clear();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();

            if (TableName != "--Select--")
            {
                string Query = "SELECT NAME FROM sys.columns WHERE object_id = OBJECT_ID('" + TableName + "')";
                Write(PageName + "Calling BindTableList():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "NAME";
                ddl.DataValueField = "NAME";
                ddl.DataBind();
            }
            ddl.Items.Insert(0, new ListItem("--Select--", "None"));
            BindTooltip(ddl, PageName);
            Write(PageName + ":- BindTblField() in Dropdownlist Completed...");
        }
        //BIND TABLE FIELD IN DROPDOWNLIST
        public void BindTblField(DropDownList ddl, string TableName, string PageName)
        {
            Write(PageName + ":- BindTblField() in Dropdownlist Start...");
            ddl.Items.Clear();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();

                if (TableName != "--Select--")
                {
                    string Query = "SELECT COLUMN_NAME FROM USER_TAB_COLUMNS WHERE TABLE_NAME='" + TableName + "'";
                    Write(PageName + "Calling BindTableList():Query[" + Query + "]");
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    ddl.DataSource = dt;
                    ddl.DataTextField = "COLUMN_NAME";
                    ddl.DataValueField = "COLUMN_NAME";
                    ddl.DataBind();
                }
            }

            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();

                if (TableName != "--Select--")
                {
                    string Query = "SELECT NAME FROM sys.columns WHERE object_id = OBJECT_ID('" + TableName + "')";
                    Write(PageName + "Calling BindTableList():Query[" + Query + "]");
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    ddl.DataSource = dt;
                    ddl.DataTextField = "NAME";
                    ddl.DataValueField = "NAME";
                    ddl.DataBind();
                }
            }
            ddl.Items.Insert(0, new ListItem("--Select--", "None"));
            BindTooltip(ddl, PageName);
            Write(PageName + ":- BindTblField() in Dropdownlist Completed...");
        }
        public void BindTblFieldforDropdown(DropDownList ddl, string TableName, string PageName)
        {
            Write(PageName + ":- BindTblField() in Dropdownlist Start...");
            ddl.Items.Clear();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();

                if (TableName != "--Select--")
                {
                    string Query = "SELECT COLUMN_NAME FROM USER_TAB_COLUMNS WHERE TABLE_NAME='" + TableName + "'";
                    Write(PageName + "Calling BindTableList():Query[" + Query + "]");
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    ddl.DataSource = dt;
                    ddl.DataTextField = "COLUMN_NAME";
                    ddl.DataValueField = "COLUMN_NAME";
                    ddl.DataBind();
                }
            }

            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();

                if (TableName != "--Select--")
                {
                    string Query = "SELECT NAME FROM sys.columns WHERE object_id = OBJECT_ID('" + TableName + "')";
                    Write(PageName + "Calling BindTableList():Query[" + Query + "]");
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    ddl.DataSource = dt;
                    ddl.DataTextField = "NAME";
                    ddl.DataValueField = "NAME";
                    ddl.DataBind();
                }
            }
            ddl.Items.Insert(0, new ListItem("--Select--", "None"));
            BindTooltip(ddl, PageName);
            Write(PageName + ":- BindTblField() in Dropdownlist Completed...");
        }
        //BIND TABLE FIELD IN CHECKBOXLIST
        public void BindTblField(CheckBoxList cbl, string TableName, string PageName)
        {
            DataTable dt = new DataTable();
            string Query = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindTblField() in CheckBoxList Start...");
                cbl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                //Query = "SELECT COLUMN_NAME FROM ALL_TAB_COLUMNS WHERE TABLE_NAME='" + TableName + "'";
                Query = "SELECT COLUMN_NAME FROM USER_TAB_COLUMNS WHERE TABLE_NAME='" + TableName + "'";
                Write(PageName + "Calling BindTableList():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                cbl.DataSource = dt;
                cbl.DataTextField = "COLUMN_NAME";
                cbl.DataValueField = "COLUMN_NAME";
                cbl.DataBind();
                BindTooltip(cbl, PageName);
                Write(PageName + ":- BindTblField() in CheckBoxList Completed...");
            }
            else
            {
                Write(PageName + ":- BindTblField() in CheckBoxList Start...");
                cbl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT NAME FROM sys.columns WHERE object_id = OBJECT_ID('" + TableName + "')";
                Write(PageName + "Calling BindTableList():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                cbl.DataSource = dt;
                cbl.DataTextField = "NAME";
                cbl.DataValueField = "NAME";
                cbl.DataBind();
                BindTooltip(cbl, PageName);
                Write(PageName + ":- BindTblField() in CheckBoxList Completed...");
            }
        }
        public void BindTableName(RadioButtonList rbl, string ScreenName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(ScreenName + ":- BindTableName() in RadioButtonList Start...");
                rbl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT TNAME FROM TAB ORDER BY TABTYPE";
                Write(ScreenName + "Calling BindTableName():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                rbl.DataSource = dt;
                rbl.DataTextField = "TNAME";
                rbl.DataValueField = "TNAME";
                rbl.DataBind();
                BindTooltip(rbl, ScreenName);
                Write(ScreenName + ":- BindTableName() in RadioButtonList Completed...");
            }
            else
            {
                Write(ScreenName + ":- BindTableName() in RadioButtonList Start...");
                rbl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT NAME FROM SYSOBJECTS WHERE (TYPE LIKE 'U' AND NAME LIKE '%RECON%') OR (TYPE LIKE 'V')";
                Write(ScreenName + "Calling BindTableName():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                rbl.DataSource = dt;
                rbl.DataTextField = "NAME";
                rbl.DataValueField = "NAME";
                rbl.DataBind();
                BindTooltip(rbl, ScreenName);
                Write(ScreenName + ":- BindTableName() in RadioButtonList Completed...");
            }
        }
        //BIND TABLE FIELD LIST IN DATATABLE
        public DataTable BindTblField(string TableName, string PageName)
        {
            DataTable dt = new DataTable();
            string Query = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindTblField() in Datatable Start...");
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                if (TableName != "--Select--")
                {
                    Query = "SELECT COLUMN_NAME AS NAME FROM ALL_TAB_COLUMNS WHERE TABLE_NAME='" + TableName + "'";
                    Write(PageName + "Calling BindTableList():Query[" + Query + "]");
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
            }
            else
            {
                Write(PageName + ":- BindTblField() in Datatable Start...");
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);

                if (TableName != "--Select--")
                {
                    Query = "SELECT NAME FROM sys.columns WHERE object_id = OBJECT_ID('" + TableName + "')";
                    Write(PageName + "Calling BindTableList():Query[" + Query + "]");
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }

            }
            Write(PageName + ":- BindTblField() in Datatable Completed...");
            return dt;
        }
        //BIND SETTLEMENT DATE IN DROPDOWNLIST
        public void BindSettleDTFormat(DropDownList ddl, string PageName)
        {
            Write(PageName + ":- BindSettleDTFormat() in Dropdownlist Start...");
            ddl.Items.Clear();
            DataTable dt = new DataTable();
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Query = "SELECT ID,DATE_FORMAT FROM RECON_SETTLEMENTDATE_FORMAT WHERE \"MODE\"=1";
                Write(PageName + "Calling BindSettleDTFormat():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string Query = "SELECT ID,DATE_FORMAT FROM RECON_SETTLEMENTDATE_FORMAT WHERE MODE=1";
                Write(PageName + "Calling BindSettleDTFormat():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "DATE_FORMAT";
            ddl.DataValueField = "ID";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
            ddl.SelectedItem.Text = "--Select--";
            BindTooltip(ddl, PageName);
            Write(PageName + ":- BindSettleDTFormat() in Dropdownlist Completed...");
        }

        //BIND SETTLEMENT DATE IN DATATABLE
        public DataTable BindSettleDTFormat(string PageName)
        {
            Write(PageName + ":- BindSettleDTFormat() in Datatable Start...");
            DataTable dt = new DataTable();
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Query = "SELECT ID,DATE_FORMAT FROM RECON_SETTLEMENTDATE_FORMAT WHERE MODE=1";
                Write(PageName + "Calling BindSettleDTFormat():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string Query = "SELECT ID,DATE_FORMAT FROM RECON_SETTLEMENTDATE_FORMAT WHERE MODE=1";
                Write(PageName + "Calling BindSettleDTFormat():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            Write(PageName + ":- BindSettleDTFormat() in Datatable Completed...");
            return dt;

        }

        //BIND CARD TYPE IN DROPDOWNLIST
        public void BindCardType(DropDownList ddl, string PageName)
        {
           // Write(PageName + ":- BindCardType() in Dropdownlist Start...");
            ddl.Items.Clear();
            DataTable dt = new DataTable();
            string Query = "SELECT CARD_NAME,CARD_TYPE FROM RECON_LOOKUP_CARD_TYPE";
          //  Write(PageName + ":-Calling BindCardType():Query[" + Query + "]");
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "CARD_NAME";
            ddl.DataValueField = "CARD_TYPE";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
            BindTooltip(ddl, PageName);
        //    Write(PageName + ":- BindCardType() completed...");
        }

        //BIND CARD TYPE IN RADIOBUTTONLIST
        public void BindCardType(RadioButtonList rbl, string PageName)
        {
          //  Write(PageName + ":- BindCardType() in Radiobuttonlist Start...");
            rbl.Items.Clear();
            DataTable dt = new DataTable();
            string Query = "SELECT CARD_NAME,CARD_TYPE FROM RECON_LOOKUP_CARD_TYPE";
            Write(PageName + ":-Calling BindCardType():Query[" + Query + "]");
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            rbl.DataSource = dt;
            rbl.DataTextField = "CARD_NAME";
            rbl.DataValueField = "CARD_TYPE";
            rbl.DataBind();
            rbl.Items.Insert(0, new ListItem("--Select--", "--Select--"));
            BindTooltip(rbl, PageName);
          //  Write(PageName + ":- BindCardType() in Radiobuttonlist Completed...");
        }

        //BIND CARD TYPE BY DATATABLE
        public DataTable BindCardType(string PageName)
        {
            Write(PageName + ":- BindCardType() in Datatable Start...");
            DataTable dt = new DataTable();
            string Query = "SELECT CARD_NAME,CARD_TYPE FROM RECON_LOOKUP_CARD_TYPE";
            Write(PageName + ":-Calling BindCardType():Query[" + Query + "]");
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);

            }
            else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            Write(PageName + ":- BindCardType() in Datatable Completed...");
            return dt;
        }

        //BIND USER QUESTIONS IN DROPDOWNLIST
        public void BindUserQn(DropDownList ddl, string PageName, string LogfilePath)
        {
           // Write(PageName + ":- BindUserQn() in Dropdownlist Start...", LogfilePath);
            ddl.Items.Clear();
            DataTable dt = new DataTable();
            string Query = "SELECT SEC_QN,ID FROM TBL_USERSECQN";
           // Write(PageName + ":-Calling BindCardType():Query[" + Query + "]", LogfilePath);
            if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "SEC_QN";
            ddl.DataValueField = "ID";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
            BindTooltip(ddl, PageName);
          //  Write(PageName + ":- BindUserQn() completed...", LogfilePath);
        }

        //BIND TOOLTIP
        protected void BindTooltip(ListControl lc, string PageName)
        {
            for (int i = 0; i < lc.Items.Count; i++)
            {
                lc.Items[i].Attributes.Add("title", lc.Items[i].Text);
            }
        }

        public void EmptyGrid(GridView Gv, string PageName)
        {
            Write(PageName + ":- EmptyGrid() Start...");
            DataTable dt;
            dt = new DataTable();
            Write(PageName + "Calling EmptyGrid()");
            Gv.DataSource = dt;
            Gv.DataBind();
            Write(PageName + ":- EmptyGrid() Completed...");
        }

        public string GetXMLNodeValue(string XmlFileName, string KeyName)
        {
            string Values = "";
            try
            {
                string configFilePath = HttpContext.Current.Request.PhysicalApplicationPath + "XmlFiles/" + XmlFileName;
                XmlDocument XMLDom = new XmlDocument();
                if (configFilePath == "")
                    return "-1";
                XMLDom.Load(configFilePath);
                Values = XMLDom.SelectSingleNode("Configuration/" + KeyName).InnerText.Trim();
            }
            catch
            {
                return "-1";
            }
            return Values;
        }

        public SqlDataReader GetEntityTables(string FinID, string Entity, string PageName)
        {
            Write(PageName + ":- Bind Entity Tables Start...");
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string Query = "SELECT ENTITY_UPLOAD_TBLNAME,ENTITY_RECONCILE_TBLNAME,ENTITY_PENDING_TBLNAME,ENTITY_DUPLICATE_TBLNAME,ENTITY_RVSL_PENDING_TBLNAME,ENTITY_EXCEPTION_TBLNAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "' AND ENTITY_ID='" + Entity + "'";
            Write(PageName + "Calling GetEntityTables:Query[" + Query + "]");
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_GetEntityTables(string FinID, string Entity, string PageName)
        {
            Write(PageName + ":- Bind Entity Tables Start...");
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query = "SELECT ENTITY_UPLOAD_TBLNAME,ENTITY_RECONCILE_TBLNAME,ENTITY_PENDING_TBLNAME,ENTITY_DUPLICATE_TBLNAME,ENTITY_RVSL_PENDING_TBLNAME,ENTITY_EXCEPTION_TBLNAME FROM RECON_ENTITY WHERE FIN_ID='" + FinID + "' AND ENTITY_ID='" + Entity + "'";
            Write(PageName + "Calling GetEntityTables:Query[" + Query + "]");
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public void BindBin(DropDownList ddl, string FinId, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
               // Write(PageName + ":- Bind BinName in Dropdownlist....");
                ddl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string query = "select BIN from RECON_CONFIG_BIN WHERE FIN_ID='" + FinId + "'";
              //  Write(PageName + " Calling BindBin:query[" + query + "]");
                DAL.ReturnDataTable(query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "BIN";
                ddl.DataValueField = "BIN";
                ddl.DataBind();
                ddl.Items.Insert(0, "--Select--");
                BindTooltip(ddl, PageName);
              //  Write(PageName + ":- BindBin() completed...");
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
              //  Write(PageName + ":- Bind BinName in Dropdownlist....");
                ddl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string query = "select BIN from RECON_CONFIG_BIN WHERE FIN_ID='" + FinId + "'";
               // Write(PageName + " Calling BindBin:query[" + query + "]");
                DAL.ReturnDataTable(query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "BIN";
                ddl.DataValueField = "BIN";
                ddl.DataBind();
                ddl.Items.Insert(0, "--Select--");
                BindTooltip(ddl, PageName);
               // Write(PageName + ":- BindBin() completed...");
            }
        }
        public DataTable BindBin(string FinId, string PageName)
        {
            Write(PageName + ":- BindBin() in Datatable Start...");
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            string query = "select BIN from RECON_CONFIG_BIN WHERE FIN_ID='" + FinId + "'";
            Write(PageName + ":-Calling BindCardType():Query[" + query + "]");
            DAL.ReturnDataTable(query, CommandType.Text, dt);
            Write(PageName + ":- BindBin() in Datatable Completed...");
            return dt;

        }
        public void BindBranch(DropDownList ddl, string FinId, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":-  BindBranch in Dropdownlist....");
                ddl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string query = "select BIC,BRANCH_NAME from RECON_CONFIG_BRANCH WHERE FIN_ID='" + FinId + "' AND DELETE_STATUS IS NULL";
                Write(PageName + " Calling BindBin:query[" + query + "]");
                DAL.ReturnDataTable(query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "BRANCH_NAME";
                ddl.DataValueField = "BIC";
                ddl.DataBind();
                ddl.Items.Insert(0, "--Select--");
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindBranch() completed...");
            }
            else
            {
                Write(PageName + ":-  BindBranch in Dropdownlist....");
                ddl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string query = "select BIC,BRANCH_NAME from RECON_CONFIG_BRANCH WHERE FIN_ID='" + FinId + "'  AND DELETE_STATUS IS NULL";
                Write(PageName + " Calling BindBin:query[" + query + "]");
                DAL.ReturnDataTable(query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "BRANCH_NAME";
                ddl.DataValueField = "BIC";
                ddl.DataBind();
                ddl.Items.Insert(0, "Select Branch ");
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindBranch() completed...");
            }
        }
        public void BindBranch(ListBox lbl, string FinId, string PageName)
        {
            Write(PageName + ":-  BindBranch in Dropdownlist....");
            lbl.Items.Clear();
            DataTable dt = new DataTable();
            string QUERY = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                QUERY = "select BIC,BRANCH_NAME from RECON_CONFIG_BRANCH WHERE FIN_ID='" + FinId + "'";
                DAL.ReturnDataTable(QUERY, CommandType.Text, dt);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                QUERY = "select BIC,BRANCH_NAME from RECON_CONFIG_BRANCH WHERE FIN_ID='" + FinId + "'";
                DAL.ReturnDataTable(QUERY, CommandType.Text, dt);
            }
            lbl.DataSource = dt;
            lbl.DataTextField = "BRANCH_NAME";
            lbl.DataValueField = "BIC";
            lbl.DataBind();
            lbl.Items.Insert(0, new ListItem("--Select--", "0"));
            Write(PageName + " Calling BindBin:query[" + QUERY + "]");
            Write(PageName + ":- BindBranch() completed...");
        }
        public void BindManualReconType(DropDownList ddl, string deviceType, string FinId, string PageName, Boolean Pflag)
        {

            //   Write(PageName + ":- BindNetwork() in Dropdownlist Start...");
            ddl.Items.Clear();
            DataTable dt = new DataTable();
            string query = string.Empty;
            if (Pflag)
            {
                query = "SELECT SNO,ENTITIES FROM RECON_CONFIG_MANUAL_DEVICETYPE  WHERE DEVICE_TYPE='" + deviceType + "' AND FIN_ID='" + FinId + "'";
            }
            else
            {
                query = "SELECT SNO,ENTITIES FROM RECON_CONFIG_MANUAL_DEVICETYPE  WHERE DEVICE_TYPE='" + deviceType + "' AND FIN_ID='" + FinId + "'";
            }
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
            ddl.DataTextField = "ENTITIES";
            ddl.DataValueField = "SNO";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("Select Recon Type", "0"));
            // ddl.Items.Insert(0, new ListItem("Select Bank", "0"));
            //   if (Pflag) ddl.Items.Insert(0, new ListItem("--Select--", "0"));


        }
        public void BindChildBank(DropDownList ddl, string FinId, string PageName, Boolean Pflag)
        {

         //   Write(PageName + ":- BindNetwork() in Dropdownlist Start...");
            ddl.Items.Clear();
            DataTable dt = new DataTable();
            string query = string.Empty;
            if (Pflag)
            {
                query = "SELECT FIN_NAME ,FIN_ID FROM RECON_FINANCIAL WHERE PFIN_ID =  '" + FinId + "'";
            }
            else
            {
                query = "SELECT FIN_NAME ,FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID =  '" + FinId + "'";
            }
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
            ddl.DataTextField = "FIN_NAME";
            ddl.DataValueField = "FIN_ID";
            ddl.DataBind();
           // ddl.Items.Insert(0, new ListItem("Select Bank", "0"));
            if (Pflag) ddl.Items.Insert(0, new ListItem("Select Bank", "0"));


        }
        public void BindNetwork(DropDownList ddl, string FinId, string PageName)
        {

           // Write(PageName + ":- BindNetwork() in Dropdownlist Start...");
            ddl.Items.Clear();
            DataTable dt = new DataTable();
            string query = string.Empty;
            query = "SELECT A.ENTITY_NAME,A.ENTITY_ID FROM RECON_ENTITY A WHERE A.FIN_ID='" + FinId + "' AND A.ENTITY_TYPE='N' AND DELETE_FLAG='NO'";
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
            ddl.DataTextField = "ENTITY_NAME";
            ddl.DataValueField = "ENTITY_ID";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("Select Network", "0"));
            ddl.Items.Insert(1, new ListItem(HttpContext.Current.Session["FinName"].ToString(), "1"));
                      
        }
        public void BindBank(DropDownList ddl, string FinId, string PageName)
        {
            string query = string.Empty;
           // Write(PageName + ":- BindbankName() in Dropdownlist Start...");
            ddl.Items.Clear();
            //ddl.Items.Add("--Select--");
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == string.Empty)
                query = "SELECT FIN_NAME,FIN_ID FROM RECON_FINANCIAL WHERE PFIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "')";
            else
                query = "SELECT FIN_ID,FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "'";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "FIN_NAME";
            ddl.DataValueField = "FIN_ID";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));

        }
        public void BindBankDec(DropDownList ddl, string FinId, string PageName)
        {
            string query = string.Empty;
          //  Write(PageName + ":- BindbankName() in Dropdownlist Start...");
            ddl.Items.Clear();
            //ddl.Items.Add("--Select--");
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == string.Empty)
                query = "SELECT FIN_ID,FIN_DESC FROM RECON_FINANCIAL WHERE PFIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "')";
            else
                query = "SELECT FIN_ID,FIN_DESC FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "'";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "FIN_DESC";
            ddl.DataValueField = "FIN_ID";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));

        }


        //public void BindBranch(CheckBoxList chk, string FinId, string User, string PageName)
        //{
        //    string query = string.Empty;
        //    string BranchID = "";
        //    // Write(PageName + ":- BindTerminalId() in Dropdownlist Start...");
        //    chk.Items.Clear();
        //    chk.Items.Add("--Select--");
        //    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //    string Qry = "SELECT BIC FROM RECON_USER_BRANCH_DETAILS  A INNER JOIN RECON_USER_INFORMATION B  ON A.USER_ID=B.USER_ID WHERE B.USER_NAME='" + User + "'";
        //    BranchID = DAL.ReturnScalar(Qry, CommandType.Text);

        //    DataTable dt = new DataTable();
        //    if (BranchID != "")
        //    {
        //        if (HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == string.Empty)
        //            query = "SELECT BIC,BRANCH_NAME FROM RECON_CONFIG_BRANCH WHERE FIN_ID in (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "') AND BIC IN ('" + BranchID.Trim().Replace(",", "','") + "') AND DELETE_STATUS IS NULL";
        //        else
        //            query = "SELECT BIC,BRANCH_NAME FROM RECON_CONFIG_BRANCH WHERE FIN_ID ='" + FinId + "' AND BIC IN ('" + BranchID.Trim().Replace(",", "','") + "') AND DELETE_STATUS IS NULL ";
        //        if (HttpContext.Current.Session["General_DB"].ToString() == "1")
        //        {
        //            //OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //            DAL.ReturnDataTable(query, CommandType.Text, dt);
        //        }
        //        else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
        //        {
        //            SqlDAL DALS = new SqlDAL(HttpContext.Current.Session);
        //            DALS.ReturnDataTable(query, CommandType.Text, dt);
        //        }
        //        chk.DataSource = dt;
        //        chk.DataTextField = "BRANCH_NAME";
        //        chk.DataValueField = "BIC";
        //        chk.DataBind();
        //    }
        //    //  Write(PageName + ":- BindTerminalId() in Dropdownlist Query=" + query);
        //    //  Write(PageName + ":- BindTerminalId() in Dropdownlist Query Ended.......");
        //}


        public void BindTerminalId(CheckBoxList cbl, string FinId, string User, string PageName)
        {
            string query = string.Empty;
            string BranchID = "";
            string Qry = string.Empty;
            string district = string.Empty;
            //  Write(PageName + ":- BindTerminalId() in CheckBoxList Start...");
            cbl.Items.Clear();
            cbl.Items.Add("--Select--");
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            if (HttpContext.Current.Session["UserGroup"].ToString() == "537")
            {
                Qry = "SELECT BIC FROM RECON_USER_BRANCH_DETAILS  A INNER JOIN RECON_USER_INFORMATION B  ON A.USER_ID=B.USER_ID WHERE B.USER_NAME='" + User + "'";
                BranchID = DAL.ReturnScalar(Qry, CommandType.Text);
            }
            else if (HttpContext.Current.Session["UserGroup"].ToString() == "597")
            {
                Qry = "select ''''||replace(DISTRICT,',',''',''')||'''' from RECON_USER_BRANCH_DETAILS where user_id=" + HttpContext.Current.Session["UserId"].ToString();
                district = DAL.ReturnScalar(Qry, CommandType.Text);
                //district = "'" + district.Replace(",", "','") + "'";
                Qry = "SELECT LISTAGG(BIC, ',') WITHIN GROUP (ORDER BY BIC) FROM RECON_CONFIG_BRANCH  WHERE AGENT_ID IN(" + district + ") ";
                BranchID = DAL.ReturnScalar(Qry, CommandType.Text);
            }
            else
            {
                DataTable dt1 = new DataTable();
                Qry = "SELECT BIC FROM RECON_CONFIG_BRANCH WHERE DELETE_STATUS IS NULL";
                DAL.ReturnDataTable(Qry, CommandType.Text, dt1);
                var list = dt1.AsEnumerable().Select(r => r["BIC"].ToString());
                BranchID = string.Join(",", list);
            }

            DataTable dt = new DataTable();
            if (BranchID != "")
            {
                if (HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == string.Empty)
                    query = "SELECT  TERMINAL_ID ,  TERMINAL_NAME FROM RECON_CONFIG_TERMINAL WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "')  AND BRANCH_ID IN ('" + BranchID.Trim().Replace(",", "','") + "') AND DELETE_STATUS IS NULL";
                else
                    query = "SELECT  TERMINAL_ID ,  TERMINAL_NAME FROM RECON_CONFIG_TERMINAL WHERE FIN_ID='" + FinId + "' AND BRANCH_ID IN ('" + BranchID.Trim().Replace(",", "','") + "') AND DELETE_STATUS IS NULL";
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
                cbl.DataSource = dt;
                cbl.DataTextField = "TERMINAL_ID";
                cbl.DataValueField = "TERMINAL_ID";
                cbl.DataBind();
            }
            //   Write(PageName + ":- BindTerminalId() in CheckBoxList Query=" + query);
            // Write(PageName + ":- BindTerminalId() in CheckBoxList Ended......");
        }

        public void BindBranch(CheckBoxList chk, string FinId, string User, string PageName)
        {
            string query = string.Empty;
            string BranchID = "";
            string Qry = string.Empty;
            string district = string.Empty;
            // Write(PageName + ":- BindTerminalId() in Dropdownlist Start...");
            chk.Items.Clear();
            chk.Items.Add("--Select--");
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);

            if (HttpContext.Current.Session["UserGroup"].ToString() == "537")
            {
                Qry = "SELECT BIC FROM RECON_USER_BRANCH_DETAILS  A INNER JOIN RECON_USER_INFORMATION B  ON A.USER_ID=B.USER_ID WHERE B.USER_NAME='" + User + "'";
                BranchID = DAL.ReturnScalar(Qry, CommandType.Text);
            }
            else if (HttpContext.Current.Session["UserGroup"].ToString() == "597")
            {
                Qry = "select ''''||replace(DISTRICT,',',''',''')||'''' from RECON_USER_BRANCH_DETAILS where user_id=" + HttpContext.Current.Session["UserId"].ToString();
                district = DAL.ReturnScalar(Qry, CommandType.Text);
                //district = "'" + district.Replace(",", "','") + "'";
                Qry = "SELECT LISTAGG(BIC, ',') WITHIN GROUP (ORDER BY BIC) FROM RECON_CONFIG_BRANCH  WHERE AGENT_ID IN(" + district + ") ";
                BranchID = DAL.ReturnScalar(Qry, CommandType.Text);
            }
            else
            {
                DataTable dt1 = new DataTable();
                Qry = "SELECT BIC FROM RECON_CONFIG_BRANCH WHERE DELETE_STATUS IS NULL";
                DAL.ReturnDataTable(Qry, CommandType.Text, dt1);
                var list = dt1.AsEnumerable().Select(r => r["BIC"].ToString());
                BranchID = string.Join(",", list);
            }



            DataTable dt = new DataTable();
            if (BranchID != "")
            {
                if (HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == string.Empty)
                    query = "SELECT BIC,BRANCH_NAME FROM RECON_CONFIG_BRANCH WHERE FIN_ID in (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "') AND BIC IN ('" + BranchID.Trim().Replace(",", "','") + "') AND DELETE_STATUS IS NULL";
                else
                    query = "SELECT BIC,BRANCH_NAME FROM RECON_CONFIG_BRANCH WHERE FIN_ID ='" + FinId + "' AND BIC IN ('" + BranchID.Trim().Replace(",", "','") + "') AND DELETE_STATUS IS NULL ";
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    //OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(query, CommandType.Text, dt);
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DALS = new SqlDAL(HttpContext.Current.Session);
                    DALS.ReturnDataTable(query, CommandType.Text, dt);
                }
                chk.DataSource = dt;
                chk.DataTextField = "BRANCH_NAME";
                chk.DataValueField = "BIC";
                chk.DataBind();
            }
            //  Write(PageName + ":- BindTerminalId() in Dropdownlist Query=" + query);
            //  Write(PageName + ":- BindTerminalId() in Dropdownlist Query Ended.......");
        }


        public void BindTerminalId(DropDownList ddl, string FinId, string PageName)
        {
            string query = string.Empty;
           // Write(PageName + ":- BindTerminalId() in Dropdownlist Start...");
            ddl.Items.Clear();
            ddl.Items.Add("--Select--");
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == string.Empty)
                query = "SELECT TERMINAL_ID,TERMINAL_NAME FROM RECON_CONFIG_TERMINAL WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "')";
            else
                query = "SELECT TERMINAL_ID,TERMINAL_NAME FROM RECON_CONFIG_TERMINAL WHERE FIN_ID='" + FinId + "'";
            DAL.ReturnDataTable(query, CommandType.Text, dt);
            ddl.DataSource = dt;
            ddl.DataTextField = "TERMINAL_NAME";
            ddl.DataValueField = "TERMINAL_ID";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("Select", "0"));
        }
        //public void BindTerminalId(CheckBoxList cbl, string FinId, string User, string PageName)
        //{
        //    string query = string.Empty;
        //    string BranchID = "";
        //    //  Write(PageName + ":- BindTerminalId() in CheckBoxList Start...");
        //    cbl.Items.Clear();
        //    cbl.Items.Add("--Select--");
        //    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //    string Qry = "SELECT BIC FROM RECON_USER_BRANCH_DETAILS  A INNER JOIN RECON_USER_INFORMATION B  ON A.USER_ID=B.USER_ID WHERE B.USER_NAME='" + User + "'";
        //    BranchID = DAL.ReturnScalar(Qry, CommandType.Text);
        //    DataTable dt = new DataTable();
        //    if (BranchID != "")
        //    {
        //        if (HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == string.Empty)
        //            query = "SELECT  TERMINAL_ID ,  TERMINAL_NAME FROM RECON_CONFIG_TERMINAL WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "')  AND BRANCH_ID IN ('" + BranchID.Trim().Replace(",", "','") + "') AND DELETE_STATUS IS NULL";
        //        else
        //            query = "SELECT  TERMINAL_ID ,  TERMINAL_NAME FROM RECON_CONFIG_TERMINAL WHERE FIN_ID='" + FinId + "' AND BRANCH_ID IN ('" + BranchID.Trim().Replace(",", "','") + "') AND DELETE_STATUS IS NULL";
        //        if (HttpContext.Current.Session["General_DB"].ToString() == "1")
        //        {
        //            //OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //            DAL.ReturnDataTable(query, CommandType.Text, dt);
        //        }
        //        else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
        //        {
        //            SqlDAL DALs = new SqlDAL(HttpContext.Current.Session);
        //            DALs.ReturnDataTable(query, CommandType.Text, dt);
        //        }
        //        cbl.DataSource = dt;
        //        cbl.DataTextField = "TERMINAL_ID";
        //        cbl.DataValueField = "TERMINAL_ID";
        //        cbl.DataBind();
        //    }
        //    //   Write(PageName + ":- BindTerminalId() in CheckBoxList Query=" + query);
        //    // Write(PageName + ":- BindTerminalId() in CheckBoxList Ended......");
        //}
        public DataTable BindTerminal(CheckBoxList cbl, string Branch, string FinId, string PageName)
        {
            string query = string.Empty;
           // Write(PageName + ":- BindTerminalId() in CheckBoxList Start...");
            cbl.Items.Clear();
            DataTable dt = new DataTable();
            if (Branch != string.Empty)
            {
                if (HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == string.Empty)
                    query = "SELECT TERMINAL_ID,TERMINAL_NAME FROM RECON_CONFIG_TERMINAL WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "') AND BRANCH_ID in (" + Branch + ") AND DELETE_STATUS IS NULL";
                else
                    query = "SELECT TERMINAL_ID,TERMINAL_NAME FROM RECON_CONFIG_TERMINAL WHERE FIN_ID='" + FinId + "' AND BRANCH_ID in (" + Branch + ") AND DELETE_STATUS IS NULL";
            }
            else
            {
                if (HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == string.Empty)
                    query = "SELECT TERMINAL_ID,TERMINAL_NAME FROM RECON_CONFIG_TERMINAL WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "') AND DELETE_STATUS IS NULL";
                else
                    query = "SELECT TERMINAL_ID,TERMINAL_NAME FROM RECON_CONFIG_TERMINAL WHERE FIN_ID='" + FinId + "' AND DELETE_STATUS IS NULL";
            }
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }
            cbl.DataSource = dt;
            cbl.DataTextField = "TERMINAL_ID";
            cbl.DataValueField = "TERMINAL_ID";
            cbl.DataBind();
            Write(PageName + ":- BindTerminalId() in CheckBoxList Query=" + query);
            Write(PageName + ":- BindTerminalId() in CheckBoxList Ended......");
            return dt;
        }
        public void BindCassetteDenomination(DropDownList ddl, string FinId, string PageName)
        {
            string query = string.Empty;
           // Write(PageName + ":- BindTerminalId() in Dropdownlist Start...");
            ddl.Items.Clear();
            ddl.Items.Add("--Select--");

            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == string.Empty)
                query = "SELECT COUNTER_ID,DENO_AMOUNT FROM RECON_LOOKUP_COUNTERINFO WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "')";
            else
                query = "SELECT COUNTER_ID,DENO_AMOUNT FROM RECON_LOOKUP_COUNTERINFO WHERE FIN_ID='" + FinId + "'";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "DENO_AMOUNT";
            ddl.DataValueField = "COUNTER_ID";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("Select", "0"));
        }
        public DataTable BindPOS(CheckBoxList cbl, string Merchant, string FinId, string PageName)
        {
            string query = string.Empty;
            Write(PageName + ":- BindMerchant() in CheckBoxList Start...");
            cbl.Items.Clear();
            DataTable dt = new DataTable();
            if (Merchant != string.Empty)
            {
                if (HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == string.Empty)
                    query = "SELECT POS_MACHINE_ID,MER_ID FROM RECON_CONFIG_MERCHANT_POS WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "') AND MER_ID in (" + Merchant + ") AND DELETE_STATUS IS NULL";
                else
                    query = "SELECT POS_MACHINE_ID,MER_ID FROM RECON_CONFIG_MERCHANT_POS WHERE FIN_ID='" + FinId + "' AND MER_ID in (" + Merchant + ") AND DELETE_STATUS IS NULL";
            }
            else
            {
                if (HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == string.Empty)
                    query = "SELECT POS_MACHINE_ID,MER_ID FROM RECON_CONFIG_MERCHANT_POS WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "')  AND DELETE_STATUS IS NULL";
                else
                    query = "SELECT POS_MACHINE_ID,MER_ID FROM RECON_CONFIG_MERCHANT_POS WHERE FIN_ID='" + FinId + "'  AND DELETE_STATUS IS NULL";
            }
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }

            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }
            cbl.DataSource = dt;
            cbl.DataTextField = "POS_MACHINE_ID";
            cbl.DataValueField = "MER_ID";
            cbl.DataBind();
            Write(PageName + ":- BindMerchant() in CheckBoxList Query=" + query);
            Write(PageName + ":- BindMerchant() in CheckBoxList Ended......");
            return dt;
        }
        //Get foreignKey Table and Columns
        public DataTable GetForeignKeyTableNames(string Table)
        {
            string Qry = string.Empty;
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                Qry = Qry + "select t.name as TableName,c.name as ForeignKeyColumn from sys.foreign_key_columns as fk";
                Qry = Qry + " inner join sys.tables as t on fk.parent_object_id = t.object_id";
                Qry = Qry + " inner join sys.columns as c on fk.parent_object_id = c.object_id and fk.parent_column_id = c.column_id";
                Qry = Qry + " where fk.referenced_object_id = (select object_id from sys.tables where name = '" + Table + "')";
                Qry = Qry + " group by t.name,c.name order by TableName";
                SqlDAL dal = new SqlDAL(HttpContext.Current.Session);
                dal.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Qry = "select TABLE_NAME from user_constraints where table_name='" + Table + "' and Constraint_type='R'";
                //Qry = Qry + "select table_name as TableName,r_constraint_name as ForeignKeyColumn from all_constraints where constraint_type='R'";
                //Qry = Qry + " and r_constraint_name in (select constraint_name from all_constraints where constraint_type in ('R')";
                //Qry = Qry + " and table_name='" + Table + "')";
                OracleDAL dal = new OracleDAL(HttpContext.Current.Session);
                dal.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            return dt;
        }

        public DataTable GetMenus1()
        {
            string Query = string.Empty;
            try
            {
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["UserName"].ToString().ToUpper().Equals("HMAUSER"))
                { 
                    Query = "Select MENU_ID, MENU_NAME, MENU_URL, MENU_PID,MENU_DESC,MENU_ORDER from RECON_MENU_INFORMATION  where menu_status = 'E' ORDER BY MENU_ORDER"; 
                }
                else if(HttpContext.Current.Session["UserName"].ToString().ToUpper().Equals("SUPERADMIN"))
                {
                    Query = "Select MENU_ID, MENU_NAME, MENU_URL, MENU_PID,MENU_DESC,MENU_ORDER ,MENU_MODE from RECON_MENU_INFORMATION  where MENU_ID NOT IN (" + HttpContext.Current.Session["SUPERUSER_MENU"] + ") AND menu_status = 'E' ORDER BY MENU_ORDER ";
                }
                else
                {
                    Query = "Select MENU_ID, MENU_NAME, MENU_URL, MENU_PID,MENU_DESC,MENU_ORDER ,MENU_MODE from RECON_MENU_INFORMATION  where MENU_ID NOT IN (" + HttpContext.Current.Session["SUPERUSER_MENU"] + ") AND MENU_ID!='383' AND menu_status = 'E' ORDER BY MENU_ORDER ";
                    //Query = "Select MENU_ID, MENU_NAME, MENU_URL, MENU_PID,MENU_DESC,MENU_ORDER from RECON_MENU_INFORMATION  where MENU_ID NOT IN (" + HttpContext.Current.Session["SUPERUSER_MENU"] + ") AND menu_status = 'E' ORDER BY MENU_ORDER ";
                    //Query = "Select MENU_ID, MENU_NAME, MENU_URL, MENU_PID,MENU_DESC,MENU_ORDER from RECON_MENU_INFORMATION  where menu_status = 'E' ORDER BY MENU_ORDER "; 
                }

                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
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
                Write("BL_MasterPage->GetMenus()->" + Ex.Message);
                return null;
            }
        }

        //public DataTable GetMenus(string GroupId)
        //{
        //    string Query = string.Empty;
        //    try
        //    {
        //        DataTable dt = new DataTable();
        //        if (HttpContext.Current.Session["UserName"].ToString().ToUpper().Equals("HMAUSER"))
        //        {
        //            Query = "Select MENU_ID, MENU_NAME, MENU_URL, MENU_PID,MENU_DESC,MENU_ORDER from RECON_MENU_INFORMATION  where menu_status = 'E' ORDER BY MENU_ORDER";
        //        }
        //        else if (HttpContext.Current.Session["ISSUPERADMIN"].ToString().ToUpper().Equals("YES"))
        //        {
        //            //  Query = "Select MENU_ID, MENU_NAME, MENU_URL, MENU_PID,MENU_DESC,MENU_ORDER from RECON_MENU_INFORMATION  where MENU_ID IN (" + HttpContext.Current.Session["SUPERUSER_ALLOWEDMENU"] + ") AND menu_status = 'E' ORDER BY MENU_ORDER ";
        //            Query = "SELECT A.MENU_ID, A.MENU_NAME, A.MENU_URL, A.MENU_PID,A.MENU_DESC,A.MENU_ORDER,B.USER_MODE FROM RECON_MENU_INFORMATION A INNER JOIN RECON_GROUP_PRIVILEGE_INFO B ON A.MENU_ID=B.MENU_ID INNER JOIN RECON_GROUP_INFORMATION C ON B.GROUP_ID=C.GROUP_ID WHERE B.GROUP_ID='" + GroupId + "' AND A.MENU_ID IN (" + HttpContext.Current.Session["SUPERUSER_ALLOWEDMENU"] + ") AND A.MENU_STATUS = 'E' ORDER BY A.MENU_ORDER";
        //        }
        //        else
        //        {
        //            //Query = "SELECT MENU_ID, MENU_NAME, MENU_URL, MENU_PID,MENU_DESC,MENU_ORDER FROM RECON_MENU_INFORMATION WHERE MENU_ID IN (SELECT A.MENU_ID FROM RECON_GROUP_PRIVILEGE_INFO A INNER JOIN RECON_GROUP_INFORMATION B ON A.GROUP_ID=B.GROUP_ID WHERE A.GROUP_ID='" + GroupId + "') AND MENU_ID NOT IN (" + HttpContext.Current.Session["SUPERUSER_MENU"] + ") AND MENU_STATUS = 'E' ORDER BY MENU_ORDER";
        //            Query = "SELECT A.MENU_ID, A.MENU_NAME, A.MENU_URL, A.MENU_PID,A.MENU_DESC,A.MENU_ORDER,B.USER_MODE FROM RECON_MENU_INFORMATION A INNER JOIN RECON_GROUP_PRIVILEGE_INFO B ON A.MENU_ID=B.MENU_ID INNER JOIN RECON_GROUP_INFORMATION C ON B.GROUP_ID=C.GROUP_ID WHERE B.GROUP_ID='" + GroupId + "' AND A.MENU_ID NOT IN (" + HttpContext.Current.Session["SUPERUSER_MENU"] + ") AND A.MENU_STATUS = 'E' ORDER BY A.MENU_ORDER";
        //            // Query = "Select MENU_ID, MENU_NAME, MENU_URL, MENU_PID,MENU_DESC,MENU_ORDER from RECON_MENU_INFORMATION  where MENU_ID NOT IN (" + HttpContext.Current.Session["SUPERUSER_MENU"] + ") AND MENU_STATUS = 'E' AND GROUP_ID='" + GroupId + "' ORDER BY MENU_ORDER ";
        //            //Query = "Select MENU_ID, MENU_NAME, MENU_URL, MENU_PID,MENU_DESC,MENU_ORDER from RECON_MENU_INFORMATION  where  menu_status = 'E' ORDER BY MENU_ORDER ";
        //        }
        //        if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
        //        {
        //            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //            DAL.ReturnDataTable(Query, CommandType.Text, dt);
        //        }
        //        else
        //        {
        //            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //            DAL.ReturnDataTable(Query, CommandType.Text, dt);
        //        }
        //        return dt;
        //    }
        //    catch (Exception Ex)
        //    {
        //        Write("BL_MasterPage->GetMenus()->" + Ex.Message);
        //        return null;
        //    }
        //}

        public DataTable GetMenus(string GroupId)
        {
            string Query = string.Empty;
            try
            {
                DataTable dt = new DataTable();
                DataTable dt1 = new DataTable();
                string MenuID = string.Empty;
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    Query = "Select MENU_ID FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + GroupId + "'";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt1);
                    if (dt1.Rows.Count > 0)
                    {
                        MenuID = dt1.Rows[0]["MENU_ID"].ToString();
                    }
                    if (HttpContext.Current.Session["UserName"].ToString().ToUpper().Equals("HMAUSER"))
                    {
                        //Query = "Select MENU_ID, MENU_NAME, MENU_URL, MENU_PID,MENU_DESC,MENU_ORDER from RECON_MENU_INFORMATION  where menu_status = 'E' ORDER BY MENU_ORDER";
                        Query = "Select MENU_ID, MENU_NAME, MENU_URL, MENU_PID,MENU_DESC,MENU_ORDER from RECON_MENU_INFORMATION  where menu_status = 'E' ORDER BY MENU_ORDER";
                    }
                    else if (HttpContext.Current.Session["ISSUPERADMIN"].ToString().ToUpper().Equals("YES"))
                    {
                        if (GroupId == "7777")
                        {
                            Query = "SELECT A.MENU_ID, A.MENU_NAME, A.MENU_URL, A.MENU_PID,A.MENU_DESC,A.MENU_ORDER,B.USER_MODE FROM RECON_MENU_INFORMATION A INNER JOIN RECON_GROUP_PRIVILEGE_INFO B ON A.MENU_ID IN (" + MenuID + ")  INNER JOIN RECON_GROUP_INFORMATION C ON B.GROUP_ID=C.GROUP_ID WHERE B.GROUP_ID='" + GroupId + "' AND A.MENU_STATUS = 'E' ORDER BY A.MENU_ORDER";
                        }
                        else
                        {
                            //Query = "SELECT A.MENU_ID, A.MENU_NAME, A.MENU_URL, A.MENU_PID,A.MENU_DESC,A.MENU_ORDER,B.USER_MODE FROM RECON_MENU_INFORMATION A INNER JOIN RECON_GROUP_PRIVILEGE_INFO B ON A.MENU_ID=B.MENU_ID INNER JOIN RECON_GROUP_INFORMATION C ON B.GROUP_ID=C.GROUP_ID WHERE B.GROUP_ID='" + GroupId + "' AND A.MENU_ID IN (" + HttpContext.Current.Session["SUPERUSER_ALLOWEDMENU"] + ") AND A.MENU_STATUS = 'E' ORDER BY A.MENU_ORDER";
                            Query = "SELECT A.MENU_ID, A.MENU_NAME, A.MENU_URL, A.MENU_PID,A.MENU_DESC,A.MENU_ORDER,B.USER_MODE FROM RECON_MENU_INFORMATION A INNER JOIN RECON_GROUP_PRIVILEGE_INFO B ON A.MENU_ID IN (" + MenuID + ")  INNER JOIN RECON_GROUP_INFORMATION C ON B.GROUP_ID=C.GROUP_ID WHERE B.GROUP_ID='" + GroupId + "' AND A.MENU_ID IN (" + HttpContext.Current.Session["SUPERUSER_ALLOWEDMENU"] + ") AND A.MENU_STATUS = 'E' ORDER BY A.MENU_ORDER";
                        }
                    }
                    else
                    {

                        //Query = "SELECT A.MENU_ID, A.MENU_NAME, A.MENU_URL, A.MENU_PID,A.MENU_DESC,A.MENU_ORDER,B.USER_MODE FROM RECON_MENU_INFORMATION A INNER JOIN RECON_GROUP_PRIVILEGE_INFO B ON A.MENU_ID=B.MENU_ID INNER JOIN RECON_GROUP_INFORMATION C ON B.GROUP_ID=C.GROUP_ID WHERE B.GROUP_ID='" + GroupId + "' AND A.MENU_ID NOT IN (" + HttpContext.Current.Session["SUPERUSER_MENU"] + ") AND A.MENU_STATUS = 'E' ORDER BY A.MENU_ORDER";
                        Query = "SELECT A.MENU_ID, A.MENU_NAME, A.MENU_URL, A.MENU_PID,A.MENU_DESC,A.MENU_ORDER,B.USER_MODE FROM RECON_MENU_INFORMATION A INNER JOIN RECON_GROUP_PRIVILEGE_INFO B ON A.MENU_ID IN (" + MenuID + ") INNER JOIN RECON_GROUP_INFORMATION C ON B.GROUP_ID=C.GROUP_ID WHERE B.GROUP_ID='" + GroupId + "' AND A.MENU_ID NOT IN (" + HttpContext.Current.Session["SUPERUSER_MENU"] + ") AND A.MENU_STATUS = 'E' ORDER BY A.MENU_ORDER";

                    }
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    Query = "Select MENU_ID FROM RECON_GROUP_PRIVILEGE_INFO WHERE GROUP_ID='" + GroupId + "'";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt1);
                    if (dt1.Rows.Count > 0)
                    {
                        MenuID = dt1.Rows[0]["MENU_ID"].ToString();
                    }
                    if (HttpContext.Current.Session["UserName"].ToString().ToUpper().Equals("HMAUSER"))
                    {
                        //Query = "Select MENU_ID, MENU_NAME, MENU_URL, MENU_PID,MENU_DESC,MENU_ORDER from RECON_MENU_INFORMATION  where menu_status = 'E' ORDER BY MENU_ORDER";
                        Query = "Select MENU_ID, MENU_NAME, MENU_URL, MENU_PID,MENU_DESC,MENU_ORDER from RECON_MENU_INFORMATION  where menu_status = 'E' ORDER BY MENU_ORDER";
                    }
                    else if (HttpContext.Current.Session["ISSUPERADMIN"].ToString().ToUpper().Equals("YES"))
                    {

                        //Query = "SELECT A.MENU_ID, A.MENU_NAME, A.MENU_URL, A.MENU_PID,A.MENU_DESC,A.MENU_ORDER,B.USER_MODE FROM RECON_MENU_INFORMATION A INNER JOIN RECON_GROUP_PRIVILEGE_INFO B ON A.MENU_ID=B.MENU_ID INNER JOIN RECON_GROUP_INFORMATION C ON B.GROUP_ID=C.GROUP_ID WHERE B.GROUP_ID='" + GroupId + "' AND A.MENU_ID IN (" + HttpContext.Current.Session["SUPERUSER_ALLOWEDMENU"] + ") AND A.MENU_STATUS = 'E' ORDER BY A.MENU_ORDER";
                        Query = "SELECT A.MENU_ID, A.MENU_NAME, A.MENU_URL, A.MENU_PID,A.MENU_DESC,A.MENU_ORDER,B.USER_MODE FROM RECON_MENU_INFORMATION A INNER JOIN RECON_GROUP_PRIVILEGE_INFO B ON A.MENU_ID IN (" + MenuID + ")  INNER JOIN RECON_GROUP_INFORMATION C ON B.GROUP_ID=C.GROUP_ID WHERE B.GROUP_ID='" + GroupId + "' AND A.MENU_ID IN (" + HttpContext.Current.Session["SUPERUSER_ALLOWEDMENU"] + ") AND A.MENU_STATUS = 'E' ORDER BY A.MENU_ORDER";
                    }
                    else
                    {

                        //Query = "SELECT A.MENU_ID, A.MENU_NAME, A.MENU_URL, A.MENU_PID,A.MENU_DESC,A.MENU_ORDER,B.USER_MODE FROM RECON_MENU_INFORMATION A INNER JOIN RECON_GROUP_PRIVILEGE_INFO B ON A.MENU_ID=B.MENU_ID INNER JOIN RECON_GROUP_INFORMATION C ON B.GROUP_ID=C.GROUP_ID WHERE B.GROUP_ID='" + GroupId + "' AND A.MENU_ID NOT IN (" + HttpContext.Current.Session["SUPERUSER_MENU"] + ") AND A.MENU_STATUS = 'E' ORDER BY A.MENU_ORDER";
                        Query = "SELECT A.MENU_ID, A.MENU_NAME, A.MENU_URL, A.MENU_PID,A.MENU_DESC,A.MENU_ORDER,B.USER_MODE FROM RECON_MENU_INFORMATION A INNER JOIN RECON_GROUP_PRIVILEGE_INFO B ON A.MENU_ID IN (" + MenuID + ") INNER JOIN RECON_GROUP_INFORMATION C ON B.GROUP_ID=C.GROUP_ID WHERE B.GROUP_ID='" + GroupId + "' AND A.MENU_ID NOT IN (" + HttpContext.Current.Session["SUPERUSER_MENU"] + ") AND A.MENU_STATUS = 'E' ORDER BY A.MENU_ORDER";

                    }
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }


                return dt;
            }
            catch (Exception Ex)
            {
                Write("BL_MasterPage->GetMenus()->" + Ex.Message);
                return null;
            }
        }
        public DataTable GetMenusForSubMenus(string dtv)
        {
            string Query = string.Empty;
            try
            {
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["UserName"].ToString().ToUpper().Equals("HMAUSER"))
                { Query = "Select MENU_ID, MENU_NAME, MENU_URL, MENU_PID,MENU_DESC,MENU_ORDER from RECON_MENU_INFORMATION  where menu_status = 'E' AND MENU_ID NOT IN (" + dtv + ") ORDER BY MENU_ORDER"; }
                else if (dtv == "")
                { Query = "select MENU_ID, MENU_NAME, MENU_URL, MENU_PID,MENU_DESC,MENU_ORDER from recon_menu_information WHERE MENU_ID NOT IN (" + HttpContext.Current.Session["SUPERUSER_MENU"] + ") AND menu_status = 'E' ORDER BY MENU_ORDER"; }
                else
                { Query = "select MENU_ID, MENU_NAME, MENU_URL, MENU_PID,MENU_DESC,MENU_ORDER from recon_menu_information WHERE MENU_ID NOT IN (" + HttpContext.Current.Session["SUPERUSER_MENU"] + ") AND MENU_ID NOT IN (" + dtv + ") AND menu_status = 'E' ORDER BY MENU_ORDER"; }
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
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
                Write("BL_MasterPage->GetMenus()->" + Ex.Message);
                return null;
            }
        }
        public DataTable ShowAllMenusSuperAdmins(string Flag)
        {
            string Query = string.Empty;
            try
            {
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["UserName"].ToString().ToUpper().Equals("HMAUSER"))
                { Query = "Select MENU_ID, MENU_NAME, MENU_URL, MENU_PID,MENU_DESC,MENU_ORDER from RECON_MENU_INFORMATION  where menu_status = 'E' ORDER BY MENU_ORDER"; }
                else if (Flag == "M") { Query = "SELECT * FROM RECON_MENU_INFORMATION WHERE  Menu_status='E' and MENU_MODE IN ('MCD','M','A') AND menu_id not in (" + HttpContext.Current.Session["SUPERUSER_MENU"] + ") and menu_status='E' ORDER BY MENU_ORDER"; }
                else if (Flag == "C") { Query = "SELECT * FROM RECON_MENU_INFORMATION WHERE  Menu_status='E' and MENU_MODE IN ('MCD','C','A')AND menu_id not in (" + HttpContext.Current.Session["SUPERUSER_MENU"] + ") and menu_status='E' ORDER BY MENU_ORDER"; }
                else if (Flag == "D") { Query = "SELECT * FROM RECON_MENU_INFORMATION WHERE  Menu_status='E' and MENU_MODE IN ('MCD','D','A') AND menu_id not in (" + HttpContext.Current.Session["SUPERUSER_MENU"] + ") and menu_status='E' ORDER BY MENU_ORDER"; }
                else
                { Query = "select MENU_ID, MENU_NAME, MENU_URL, MENU_PID,MENU_DESC,MENU_ORDER from recon_menu_information where menu_id not in (" + HttpContext.Current.Session["SUPERUSER_MENU"] + ") and menu_status='E' ORDER BY MENU_ORDER"; }

                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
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
                Write("BL_MasterPage->GetMenus()->" + Ex.Message);
                return null;
            }
        }

        //added by sumi 16-11-14
        public DataTable GetReplacedMenus(DataTable dt1, DataTable dt2)
        {
            // var dtDiff = new DataTable();
            DataTable dtDiff = dt1.AsEnumerable().Except(dt2.AsEnumerable(),
                                                     DataRowComparer.Default).CopyToDataTable();
            return dtDiff;
        }
        public DataTable GetMenusForSuperAdmin()
        {
            string Query = string.Empty;
            try
            {
                DataTable dt = new DataTable();
                Query = "Select MENU_ID, MENU_NAME, MENU_URL, MENU_PID,MENU_DESC,MENU_ORDER from RECON_MENU_INFORMATION   WHERE MENU_ID IN (" + HttpContext.Current.Session["SUPERUSER_MENU"] + " AND  MENU_STATUS = 'E' ORDER BY MENU_ORDER";
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                return dt;
            }
            catch (Exception Ex)
            {
                Write("BL_MasterPage->GetMenus()->" + Ex.Message);
                return null;
            }
        }
        public DataTable GetNonMenus(string Group_id)
        {
            string Query = string.Empty;
            try
            {
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["UserName"].ToString().ToUpper().Equals("HMAUSER"))
                    Query = "Select MENU_ID, MENU_NAME, MENU_URL, MENU_PID,MENU_DESC,MENU_ORDER from RECON_MENU_INFORMATION  where menu_status = 'E' ORDER BY MENU_ORDER";
                else
                    Query = "select A.MENU_ID, A.MENU_NAME, A.MENU_URL, A.MENU_PID,A.MENU_DESC,A.MENU_ORDER FROM RECON_MENU_INFORMATION A,RECON_GROUP_PRIVILEGE_INFO_TMP B WHERE A.MENU_ID NOT IN (" + HttpContext.Current.Session["SUPERUSER_MENU"] + ") AND B.GROUP_ID='" + Group_id + "' and A.MENU_ID=B.MENU_ID GROUP BY A.MENU_ID, A.MENU_NAME, A.MENU_URL, A.MENU_PID,A.MENU_DESC,A.MENU_ORDER ORDER BY MENU_ORDER";
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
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
                Write("BL_MasterPage->GetMenus()->" + Ex.Message);
                return null;
            }
        }
        // Added By Sumi Dated:26-06-14
        public void BindFinID(ListBox FinId, string PageName, string LogPath)
        {
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Write(PageName + ":-Calling BindFinID():Query[SELECT FIN_ID,FIN_NAME FROM RECON_FINANCIAL]...");
                DAL.ReturnDataTable("SELECT FIN_ID,FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID <> 'F1'", CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable("SELECT FIN_ID,FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID <> 'F1'", CommandType.Text, dt);
            }
            FinId.Items.Clear();
            FinId.Items.Add(new ListItem("--Select--", "0"));
            FinId.DataSource = dt;
            FinId.DataTextField = "FIN_NAME";
            FinId.DataValueField = "FIN_ID";
            FinId.DataBind();
            Write(PageName + ":-Calling BindFinID():Query[SELECT FIN_ID,FIN_NAME FROM RECON_FINANCIAL] COMPLETE..");
        }


        //public void BindFinancialWithPFinId(DropDownList ddl, string FinId, string PFinId, string PageName, bool SelectFinancial)
        //{
        //    DataTable dt = new DataTable();
        //    if (HttpContext.Current.Session["General_DB"].ToString() == "2")
        //    {
        //        string Query = "SELECT A.Fin_Id,A.Fin_Name,A.PFIN_ID FROM recon_financial A WHERE (A.FIN_ID ='" + FinId + "' OR A.PFIN_ID='" + FinId + "')";
        //        SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //        DAL.ReturnDataTable(Query, CommandType.Text, dt);
        //    }
        //    else if (HttpContext.Current.Session["General_DB"].ToString() == "1")
        //    {
        //        string Query = "SELECT A.Fin_Id,A.Fin_Name,A.PFIN_ID FROM recon_financial A WHERE (A.FIN_ID ='" + FinId + "' OR A.PFIN_ID='" + FinId + "')";
        //        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //        DAL.ReturnDataTable(Query, CommandType.Text, dt);
        //    }
        //    Write(PageName + ":- BindFinancial() in Dropdownlist Start...");
        //    if (PFinId == "")
        //    {
        //        ddl.Items.Clear();
        //        ddl.DataSource = dt;
        //        ddl.DataTextField = "Fin_Name";
        //        ddl.DataValueField = "Fin_Id";
        //        ddl.DataBind();
        //    }
        //    else
        //    {
        //        DataTable DTT = dt.Select("PFIN_ID='" + PFinId + "' AND FIN_ID='" + FinId + "'").CopyToDataTable();
        //        ddl.Items.Clear();
        //        ddl.DataSource = DTT;
        //        ddl.DataTextField = "Fin_Name";
        //        ddl.DataValueField = "Fin_Id";
        //        ddl.DataBind();
        //    }
        //    if (SelectFinancial)
        //        ddl.Items.FindByText(HttpContext.Current.Session["FinName"].ToString()).Selected = true;
        //    ddl.Items.Insert(0, new ListItem("--Select--", "0"));
        //    BindTooltip(ddl, PageName);
        //    Write(PageName + ":- BindFinancial() completed...");
        //}



        //public void BinddllFinID(DropDownList FinId, string PageName, string LogPath)
        //{
        //    DataTable dt = new DataTable();
        //    string Query = string.Empty;
        //    if (HttpContext.Current.Session["General_DB"].ToString() == "1")
        //    {
        //        Query = "SELECT A.Fin_Id,A.Fin_Name,A.PFIN_ID FROM recon_financial A WHERE (A.FIN_ID ='" + FinId + "' OR A.PFIN_ID='" + FinId + "')";
        //        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //        DAL.ReturnDataTable(Query, CommandType.Text, dt);

        //    }
        //    else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
        //    {
        //        Query = "SELECT A.Fin_Id,A.Fin_Name,A.PFIN_ID FROM recon_financial A WHERE (A.FIN_ID ='" + FinId + "' OR A.PFIN_ID='" + FinId + "')";
        //        SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //        DAL.ReturnDataTable(Query, CommandType.Text, dt);
        //    }

        //    Write(PageName + ":- BindFinancial() in Dropdownlist Start...");
        //    if (PFinId == "")
        //    {
        //        ddl.Items.Clear();
        //        ddl.DataSource = dt;
        //        ddl.DataTextField = "Fin_Name";
        //        ddl.DataValueField = "Fin_Id";
        //        ddl.DataBind();
        //    }
        //    else
        //    {
        //        DataTable DTT = dt.Select("PFIN_ID='" + PFinId + "' AND FIN_ID='" + FinId + "'").CopyToDataTable();
        //        ddl.Items.Clear();
        //        ddl.DataSource = DTT;
        //        ddl.DataTextField = "Fin_Name";
        //        ddl.DataValueField = "Fin_Id";
        //        ddl.DataBind();
        //    }
        //    if (SelectFinancial)
        //    ddl.Items.FindByText(HttpContext.Current.Session["FinName"].ToString()).Selected = true;
        //    ddl.Items.Insert(0, new ListItem("--Select--", "0"));
        //    BindTooltip(ddl, PageName);
        //    Write(PageName + ":- BindFinancial() completed...");
        //}


        //public void BinddllFinID(DropDownList FinId, string PageName, string LogPath)
        //{
        //    DataTable dt = new DataTable();
        //    string Query = string.Empty;
        //    if (HttpContext.Current.Session["General_DB"].ToString() == "1")
        //    {
        //        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //        Write(PageName + ":-Calling BindFinID():Query[SELECT FIN_ID,FIN_NAME FROM RECON_FINANCIAL]...");
        //        if (PageName == "User Details")
        //        { Query = "SELECT FIN_ID AS INST_VALUE ,FIN_NAME AS INST_NAME FROM RECON_FINANCIAL WHERE FIN_ID <> 'F1' AND STATUS <> 'G' AND FIN_ID IN (SELECT FIN_ID FROM RECON_GROUP_INFORMATION WHERE GROUP_DELETEFLAG = 1)"; }
        //        else
        //        { Query = "SELECT FIN_ID AS INST_VALUE ,FIN_NAME AS INST_NAME FROM RECON_FINANCIAL WHERE FIN_ID <> 'F1' AND STATUS <> 'G'"; }

        //        DAL.ReturnDataTable(Query, CommandType.Text, dt);
        //    }
        //    else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
        //    {
        //        SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //        DAL.ReturnDataTable("SELECT FIN_ID,FIN_NAME FROM RECON_FINANCIAL WHERE FIN_ID <> 'F1' AND STATUS <> 'G' ", CommandType.Text, dt);
        //    }

        //    FinId.DataTextField = "INST_NAME";
        //    FinId.DataValueField = "INST_VALUE";
        //    FinId.DataSource = dt;
        //    FinId.DataBind();
        //    FinId.Items.Insert(0, new ListItem("--Select--", "--Select--"));
        //}


        //Changed by Rajesh. Super Users would view all existing finance, and others view their finance alone.
        public void BinddllFinID(DropDownList FinId, string PageName, string LogPath)
        {
            DataTable dt = new DataTable();
            string Query = string.Empty;
            string Qry = string.Empty;
            if (HttpContext.Current.Session["FinId"].ToString().ToUpper().Equals("F1"))
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    Write(PageName + ":-Calling BindFinID():Query[SELECT FIN_ID,FIN_NAME FROM RECON_FINANCIAL]...");
                    if (PageName == "User Details")
                    { Query = "SELECT FIN_ID AS INST_VALUE ,FIN_NAME AS INST_NAME FROM RECON_FINANCIAL WHERE FIN_ID <> 'F1' AND STATUS <> 'G' AND FIN_ID IN (SELECT FIN_ID FROM RECON_GROUP_INFORMATION WHERE GROUP_DELETEFLAG = 1)"; }
                    else
                    { Query = "SELECT FIN_ID AS INST_VALUE ,FIN_NAME AS INST_NAME FROM RECON_FINANCIAL WHERE FIN_ID <> 'F1' AND STATUS <> 'G'"; }

                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    Write(PageName + ":-Calling BindFinID():Query[SELECT FIN_ID,FIN_NAME FROM RECON_FINANCIAL]...");
                    if (PageName == "User Details")
                    { Query = "SELECT FIN_ID AS INST_VALUE ,FIN_NAME AS INST_NAME FROM RECON_FINANCIAL WHERE FIN_ID <> 'F1' AND STATUS <> 'G' AND FIN_ID IN (SELECT FIN_ID FROM RECON_GROUP_INFORMATION WHERE GROUP_DELETEFLAG = 1)"; }
                    else
                    { Query = "SELECT FIN_ID AS INST_VALUE ,FIN_NAME AS INST_NAME FROM RECON_FINANCIAL WHERE FIN_ID <> 'F1' AND STATUS <> 'G'"; }

                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
            }
            else
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    if (PageName == "User Details")
                    {
                        Query = "SELECT FIN_ID AS INST_VALUE ,FIN_NAME AS INST_NAME FROM RECON_FINANCIAL WHERE FIN_ID <> 'F1' AND STATUS <> 'G' AND FIN_ID IN (SELECT FIN_ID FROM RECON_GROUP_INFORMATION WHERE GROUP_DELETEFLAG = 1 and FIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "')";
                    }
                    else
                    { Query = "SELECT FIN_ID AS INST_VALUE ,FIN_NAME AS INST_NAME FROM RECON_FINANCIAL WHERE FIN_ID <> 'F1' AND STATUS <> 'G' and FIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "'"; }

                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }

                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    if (PageName == "User Details")
                    {
                        Query = "SELECT FIN_ID AS INST_VALUE ,FIN_NAME AS INST_NAME FROM RECON_FINANCIAL WHERE FIN_ID <> 'F1' AND STATUS <> 'G' AND FIN_ID IN (SELECT FIN_ID FROM RECON_GROUP_INFORMATION WHERE GROUP_DELETEFLAG = 1 and FIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "')";
                    }
                    else
                    { Query = "SELECT FIN_ID AS INST_VALUE ,FIN_NAME AS INST_NAME FROM RECON_FINANCIAL WHERE FIN_ID <> 'F1' AND STATUS <> 'G' and FIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "'"; }

                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
            }
            FinId.DataTextField = "INST_NAME";
            FinId.DataValueField = "INST_VALUE";
            FinId.DataSource = dt;
            FinId.DataBind();
            FinId.Items.Insert(0, new ListItem("--Select--", "--Select--"));
        }


        //Users
        public void BindProfileList(DropDownList ddl, string FinID, string USERNAME, string TYPE, string SuperUserFlag)
        {
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                string Query = string.Empty;
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                //DAL.ReturnDataTable("SELECT A.GROUP_ID,A.GROUP_NAME FROM recon_group_information A, recon_user_information B WHERE b.user_name='"+USERNAME+"' AND a.group_id= b.user_group",CommandType.Text,dt);
                if (SuperUserFlag == "Admin" || SuperUserFlag == "YES")
                {
                    if (TYPE == "4")
                    {
                        Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND GROUP_DELETEFLAG ='1' AND STATUS IN ('P')";
                        DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    }
                    else if (TYPE == "5")
                    {
                        Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND GROUP_DELETEFLAG ='0' AND STATUS IN ('P') AND DELETE_MAKER_ID <> '" + USERNAME + "' ";
                        DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    }
                    else if (TYPE == "3")
                    {
                        Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND GROUP_DELETEFLAG ='1' AND  STATUS IN ('A','R','P')";
                        DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    }
                    else if (TYPE == "2")
                    {
                        //Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND ((GROUP_DELETEFLAG ='1' AND STATUS = 'A') OR (GROUP_DELETEFLAG ='0' AND STATUS = 'R') OR (STATUS = 'P')) ";
                        Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND ((GROUP_DELETEFLAG ='1' AND STATUS = 'A') OR (GROUP_DELETEFLAG ='0' AND STATUS = 'R')) ";
                        DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    }
                    else if (TYPE == "6")
                    {
                        Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND ((GROUP_DELETEFLAG ='1' AND STATUS IN ('A','R')) OR (GROUP_DELETEFLAG ='0' AND STATUS = 'R') OR (STATUS = 'P')) ";
                        DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    }
                    else
                    {
                        Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND STATUS IN ('A','R','P')";
                        DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    }
                }
                else
                {
                    //Normal Authorize
                    if (TYPE == "4")
                    {
                        Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND GROUP_DELETEFLAG ='1' AND STATUS IN ('P') AND IS_SUPER_ADMIN='NO' AND MAKER_ID <> '" + USERNAME + "' ";
                        DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    }
                    //Delete Authorize
                    else if (TYPE == "5")
                    {
                        Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND GROUP_DELETEFLAG ='0' AND IS_SUPER_ADMIN='NO' AND DELETE_MAKER_ID <> '" + USERNAME + "' ";
                        DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    }
                    //Delete Maker
                    else if (TYPE == "3")
                    {
                        Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND GROUP_DELETEFLAG ='1' AND STATUS IN ('A','R','P') AND IS_SUPER_ADMIN='NO'";
                        DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    }
                    //Edit Maker
                    else if (TYPE == "2")
                    {
                        //Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND ((GROUP_DELETEFLAG ='1' AND STATUS IN ('A','R')) OR (GROUP_DELETEFLAG ='0'  AND STATUS IN ('A','R')) OR (STATUS = 'P')) AND IS_SUPER_ADMIN='NO'";
                        //Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND ((GROUP_DELETEFLAG ='1' AND STATUS IN ('A','R','P')) OR (GROUP_DELETEFLAG ='1'  AND STATUS IN ('A','R'))) AND IS_SUPER_ADMIN='NO'";
                        Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND ((GROUP_DELETEFLAG ='1') AND STATUS IN ('A','R','P')) AND IS_SUPER_ADMIN='NO'";
                        DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    }
                    else if (TYPE == "6")
                    {
                        Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND ((GROUP_DELETEFLAG ='1' AND STATUS IN ('A','R')) OR (GROUP_DELETEFLAG ='0' AND STATUS IN ('A','R')) OR (STATUS = 'P')) AND IS_SUPER_ADMIN='NO'";
                        DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    }
                    else
                    {
                        Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "'  AND GROUP_DELETEFLAG ='1' AND  STATUS IN ('A','R','P') AND IS_SUPER_ADMIN='NO'";
                        DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    }
                }
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                //DAL.ReturnDataTable("SELECT A.GROUP_ID,A.GROUP_NAME FROM recon_group_information A, recon_user_information B WHERE b.user_name='" + USERNAME + "' AND a.group_id= b.user_group", CommandType.Text, dt);
                // DAL.ReturnDataTable("SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION WHERE FIN_ID='" + FinID + "' AND GROUP_DELETEFLAG ='1'", CommandType.Text, dt);

                //SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                //DAL.ReturnDataTable("SELECT A.GROUP_ID,A.GROUP_NAME FROM recon_group_information A, recon_user_information B WHERE b.user_name='" + USERNAME + "' AND a.group_id= b.user_group", CommandType.Text, dt);
                {
                    string Query = string.Empty;

                    //DAL.ReturnDataTable("SELECT A.GROUP_ID,A.GROUP_NAME FROM recon_group_information A, recon_user_information B WHERE b.user_name='"+USERNAME+"' AND a.group_id= b.user_group",CommandType.Text,dt);
                    if (SuperUserFlag == "Admin")
                    {
                        if (TYPE == "4")
                        {
                            Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND GROUP_DELETEFLAG ='1' AND STATUS IN ('P')";
                            DAL.ReturnDataTable(Query, CommandType.Text, dt);
                        }
                        else if (TYPE == "5")
                        {
                            Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND GROUP_DELETEFLAG ='0' AND STATUS IN ('P') AND DELETE_MAKER_ID <> '" + USERNAME + "' ";
                            DAL.ReturnDataTable(Query, CommandType.Text, dt);
                        }
                        else if (TYPE == "3")
                        {
                            Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND GROUP_DELETEFLAG ='1' AND  STATUS IN ('A','R','P')";
                            DAL.ReturnDataTable(Query, CommandType.Text, dt);
                        }
                        else if (TYPE == "2")
                        {
                            //Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND ((GROUP_DELETEFLAG ='1' AND STATUS = 'A') OR (GROUP_DELETEFLAG ='0' AND STATUS = 'R') OR (STATUS = 'P')) ";
                            Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND ((GROUP_DELETEFLAG ='1' AND STATUS = 'A') OR (GROUP_DELETEFLAG ='0' AND STATUS = 'R')) ";
                            DAL.ReturnDataTable(Query, CommandType.Text, dt);
                        }
                        else if (TYPE == "6")
                        {
                            Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND ((GROUP_DELETEFLAG ='1' AND STATUS IN ('A','R')) OR (GROUP_DELETEFLAG ='0' AND STATUS = 'R') OR (STATUS = 'P')) ";
                            DAL.ReturnDataTable(Query, CommandType.Text, dt);
                        }
                        else
                        {
                            Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND STATUS IN ('A','R','P')";
                            DAL.ReturnDataTable(Query, CommandType.Text, dt);
                        }
                    }
                    else
                    {
                        //Normal Authorize
                        if (TYPE == "4")
                        {
                            Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND GROUP_DELETEFLAG ='1' AND STATUS IN ('P') AND IS_SUPER_ADMIN='NO' AND MAKER_ID <> '" + USERNAME + "' ";
                            DAL.ReturnDataTable(Query, CommandType.Text, dt);
                        }
                        //Delete Authorize
                        else if (TYPE == "5")
                        {
                            Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND GROUP_DELETEFLAG ='0' AND IS_SUPER_ADMIN='NO' AND DELETE_MAKER_ID <> '" + USERNAME + "' ";
                            DAL.ReturnDataTable(Query, CommandType.Text, dt);
                        }
                        //Delete Maker
                        else if (TYPE == "3")
                        {
                            Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND GROUP_DELETEFLAG ='1' AND STATUS IN ('A','R','P') AND IS_SUPER_ADMIN='NO'";
                            DAL.ReturnDataTable(Query, CommandType.Text, dt);
                        }
                        //Edit Maker
                        else if (TYPE == "2")
                        {
                            //Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND ((GROUP_DELETEFLAG ='1' AND STATUS IN ('A','R')) OR (GROUP_DELETEFLAG ='0'  AND STATUS IN ('A','R')) OR (STATUS = 'P')) AND IS_SUPER_ADMIN='NO'";
                            //Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND ((GROUP_DELETEFLAG ='1' AND STATUS IN ('A','R','P')) OR (GROUP_DELETEFLAG ='1'  AND STATUS IN ('A','R'))) AND IS_SUPER_ADMIN='NO'";
                            Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND ((GROUP_DELETEFLAG ='1') AND STATUS IN ('A','R','P')) AND IS_SUPER_ADMIN='NO'";
                            DAL.ReturnDataTable(Query, CommandType.Text, dt);
                        }
                        else if (TYPE == "6")
                        {
                            Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "' AND ((GROUP_DELETEFLAG ='1' AND STATUS IN ('A','R')) OR (GROUP_DELETEFLAG ='0' AND STATUS IN ('A','R')) OR (STATUS = 'P')) AND IS_SUPER_ADMIN='NO'";
                            DAL.ReturnDataTable(Query, CommandType.Text, dt);
                        }
                        else
                        {
                            Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + FinID + "'  AND GROUP_DELETEFLAG ='1' AND  STATUS IN ('A','R','P') AND IS_SUPER_ADMIN='NO'";
                            DAL.ReturnDataTable(Query, CommandType.Text, dt);
                        }
                    }
                }
            }
            //if (dt.Rows.Count > 0)
            /// {
            ddl.Items.Clear();
            ddl.DataTextField = "GROUP_NAME";
            ddl.DataValueField = "GROUP_ID";
            ddl.DataSource = dt;
            ddl.DataBind();
            // }
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
        }

        public void BindProfileForAuth(DropDownList ddl, string USERNAME)
        {
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                //DAL.ReturnDataTable("SELECT A.GROUP_ID,A.GROUP_NAME FROM recon_group_information A, recon_user_information B WHERE b.user_name='"+USERNAME+"' AND a.group_id= b.user_group",CommandType.Text,dt);
                DAL.ReturnDataTable("SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION_TEMP WHERE FIN_ID='" + USERNAME + "' AND GROUP_DELETEFLAG ='1' AND STATUS IN ('P')", CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                //DAL.ReturnDataTable("SELECT A.GROUP_ID,A.GROUP_NAME FROM recon_group_information A, recon_user_information B WHERE b.user_name='" + USERNAME + "' AND a.group_id= b.user_group", CommandType.Text, dt);
                DAL.ReturnDataTable("SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION WHERE FIN_ID='" + USERNAME + "' AND GROUP_DELETEFLAG ='1'", CommandType.Text, dt);
            }
            ddl.DataTextField = "GROUP_NAME";
            ddl.DataValueField = "GROUP_ID";
            ddl.DataSource = dt;
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "--Select--"));
        }

        public void BindProfileall(DropDownList ddl, string PageName)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            DAL.ReturnDataTable("SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION WHERE GROUP_DELETEFLAG ='1'", CommandType.Text, dt);
            ddl.DataTextField = "GROUP_NAME";
            ddl.DataValueField = "GROUP_ID";
            ddl.DataSource = dt;
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "--Select--"));
        }
        public DataTable BindProfile(string FinId, string PageName)
        {
            string Query = string.Empty;
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable dt = new DataTable();
            Query = "SELECT GROUP_ID,GROUP_NAME FROM RECON_GROUP_INFORMATION WHERE FIN_ID='" + FinId + "'";
            Write(PageName + ":-Calling BindProfile():Query[" + Query + "]");
            DAL.ReturnDataTable(Query, CommandType.Text, dt);
            Write(PageName + ":- BindProfile() in Datatable Completed...");
            return dt;
        }

        public void BindUserLoadPage(DropDownList ddl, string PageName, string GroupID)
        {
            DataTable dt = new DataTable();
            string Query = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                //Query = "SELECT A.USER_ID,A.USER_NAME FROM RECON_USER_INFORMATION A WHERE A.USER_DELETEFLAG=1 AND  A.USER_GROUP IN(SELECT GROUP_ID FROM RECON_GROUP_INFORMATION WHERE  FIN_ID IN(SELECT DISTINCT FIN_ID FROM RECON_USER_FIN WHERE USER_ID='" + HttpContext.Current.Session["UserId"].ToString() + "'))";
                Query = "SELECT A.USER_ID,A.USER_NAME FROM RECON_USER_INFORMATION A WHERE A.USER_DELETEFLAG=1 AND  A.USER_GROUP ='" + GroupID + "' ";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT A.USER_ID,A.USER_NAME FROM RECON_USER_INFORMATION A WHERE A.USER_DELETEFLAG=1 AND  A.USER_GROUP IN(SELECT GROUP_ID FROM RECON_GROUP_INFORMATION WHERE  FIN_ID IN(SELECT DISTINCT FIN_ID FROM RECON_USER_FIN WHERE USER_ID='" + HttpContext.Current.Session["UserId"].ToString() + "'))";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            ddl.DataTextField = "USER_NAME";
            ddl.DataValueField = "USER_ID";
            ddl.DataSource = dt;
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "--Select--"));
        }

        public void BindUser(DropDownList ddl, string PageName, string TblName, string WCndtQuery)
        {
            DataTable dt = new DataTable();
            string Query = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                //Query = "SELECT A.USER_ID,A.USER_NAME FROM " + TblName + " A " + WCndtQuery +" AND A.USER_DELETEFLAG='1'";
                Query = "SELECT A.USER_ID,A.USER_NAME FROM " + TblName + " A " + WCndtQuery + "";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                //Query = "SELECT A.USER_ID,A.USER_NAME FROM " + TblName + " A " + WCndtQuery + " AND A.USER_DELETEFLAG='1'";
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                //DAL.ReturnDataTable(Query, CommandType.Text, dt);
                //OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                //Query = "SELECT A.USER_ID,A.USER_NAME FROM " + TblName + " A " + WCndtQuery +" AND A.USER_DELETEFLAG='1'";
                Query = "SELECT A.USER_ID,A.USER_NAME FROM " + TblName + " A " + WCndtQuery + "";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            ddl.DataTextField = "USER_NAME";
            ddl.DataValueField = "USER_ID";
            ddl.DataSource = dt;
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "--Select--"));
        }

        public void BindDevicetype(DropDownList ddl, string FinId, string PageName)
        {
            string query = string.Empty;
            // Write(PageName + ":- BindDeviceType() in Dropdownlist Start...");
            ddl.Items.Clear();
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["PFinId"].ToString() == null || HttpContext.Current.Session["PFinId"].ToString() == "")
                query = "SELECT A.DEVICE_ID,A.DEVICE_NAME FROM RECON_LOOKUP_DEVICE_TYPE A WHERE A.ENABLE_DISABLE='E' AND A.FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "')";
            else
                query = "SELECT A.DEVICE_ID,A.DEVICE_NAME FROM RECON_LOOKUP_DEVICE_TYPE A WHERE A.ENABLE_DISABLE='E' AND A.FIN_ID='" + FinId + "'";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                   
                ddl.DataTextField = "DEVICE_NAME";
                ddl.DataValueField = "DEVICE_ID";
                ddl.DataBind();
                // ddl.EnableViewState = true;
            }

            BindTooltip(ddl, PageName);
            Write(PageName + ":- BindDeviceType() in Dropdownlist Ended...");
        }
        public DataTable BindUser(string FinId, string PageName)
        {
            DataTable dt = new DataTable();
            string Query = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT A.USER_ID,A.USER_NAME FROM RECON_USER_INFORMATION A WHERE A.USER_DELETEFLAG=1 AND  A.USER_GROUP IN(SELECT GROUP_ID FROM RECON_GROUP_INFORMATION WHERE  FIN_ID='" + FinId + "')";
                Write(PageName + ":-Calling BindProfile():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT A.USER_ID,A.USER_NAME FROM RECON_USER_INFORMATION A WHERE A.USER_DELETEFLAG=1 AND  A.USER_GROUP IN(SELECT GROUP_ID FROM RECON_GROUP_INFORMATION WHERE  FIN_ID='" + FinId + "')";
                Write(PageName + ":-Calling BindProfile():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            Write(PageName + ":- BindProfile() in Datatable Completed...");
            return dt;
        }
        public String GetTableCol(string TableName, string PageName)
        {
            Write(PageName + ":- GetTableCol() Process Start with " + TableName + "...");
            string Query = "SELECT [dbo].[ReconTableFields] ('" + TableName + "')";
            Write(PageName + ":- GetTableCol(Query)" + Query + "...");
            SqlDAL SqlDAL = new SqlDAL(HttpContext.Current.Session);
            Write(PageName + ":- GetTableCol() Process End with " + TableName + "...");
            return SqlDAL.ReturnScalar(Query, CommandType.Text);
        }
        /*****Reports*********/
        //Bind Process Code or Transaction Type
        public void BindTransactionType(DropDownList ddl, string FinId, string PageName)
        {
           // Write(PageName + ":- BindTransactionType() in Dropdownlist Start...");
            ddl.Items.Clear();
            string query = string.Empty;
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                if (HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == null)
                    query = "SELECT A.PROCESS_CODE,A.PROCESS_DESC FROM RECON_LOOKUP_PROCESS_CODE A WHERE A.FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "')";
                else
                    query = "SELECT A.PROCESS_CODE,A.PROCESS_DESC FROM RECON_LOOKUP_PROCESS_CODE A WHERE A.FIN_ID='" + FinId + "'";
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                if (HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == null)
                    query = "SELECT A.PROCESS_CODE,A.PROCESS_DESC FROM RECON_LOOKUP_PROCESS_CODE A WHERE A.FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "')";
                else
                    query = "SELECT A.PROCESS_CODE,A.PROCESS_DESC FROM RECON_LOOKUP_PROCESS_CODE A WHERE A.FIN_ID='" + FinId + "'";
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }

            ddl.DataSource = dt;
            ddl.DataTextField = "PROCESS_DESC";
            ddl.DataValueField = "PROCESS_CODE";
            ddl.DataBind();
            ddl.Items.Insert(0, "Select Transaction Type");
            BindTooltip(ddl, PageName);
          //  Write(PageName + "Calling BindReportList() Query=" + query);
        }
        public void BindTransactionNature(DropDownList ddl, string FinId, string PageName)
        {
           // Write(PageName + ":- BindTransactionNature() in Dropdownlist Start...");
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem("All", "0"));
            ddl.Items.Add(new ListItem("Reversal", "1"));
            ddl.Items.Add(new ListItem("Non Reversal", "2"));
            //ddl.Items.Add(new ListItem("Reversal-Matched", "3"));
            //ddl.Items.Add(new ListItem("Non-RVSL Both", "4"));
            ddl.SelectedIndex = 0;
         //   Write(PageName + ":- BindFileType() in Dropdownlist Ended...");
        }
        public void BindReconType(DropDownList ddl, string FinId, string PageName)
        {
          //  Write(PageName + ":- BindTransactionNature() in Dropdownlist Start...");
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem("All", "0"));
            ddl.Items.Add(new ListItem("Automatic", "M"));
            ddl.Items.Add(new ListItem("Forcible", "MR"));
            ddl.Items.Add(new ListItem("BackUp Data", "OLDTXN"));
            ddl.SelectedIndex = 0;
          //  Write(PageName + ":- BindFileType() in Dropdownlist Ended...");
        }
        public void BindDeviceType(DropDownList ddl, string FinId, string PageName)
        {
            string query = string.Empty;
           // Write(PageName + ":- BindDeviceType() in Dropdownlist Start...");
            ddl.Items.Clear();
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["PFinId"].ToString() == null || HttpContext.Current.Session["PFinId"].ToString() == "")
                query = "SELECT A.DEVICE_ID,A.DEVICE_NAME FROM RECON_LOOKUP_DEVICE_TYPE A WHERE A.FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "')";
            else
                query = "SELECT A.DEVICE_ID,A.DEVICE_NAME FROM RECON_LOOKUP_DEVICE_TYPE A WHERE A.FIN_ID='" + FinId + "'";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "DEVICE_NAME";
            ddl.DataValueField = "DEVICE_ID";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("Select Device Type", "0"));
            BindTooltip(ddl, PageName);
          //  Write(PageName + ":- BindDeviceType() in Dropdownlist Ended...");
        }
        public void BindFileType(DropDownList ddl, string FinId, string PageName)
        {
          //  Write(PageName + ":- BindFileType() in Dropdownlist Start...");
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem("All", "0"));
            ddl.Items.Add(new ListItem("Acquirer", "A"));
            ddl.Items.Add(new ListItem("Issuer", "I"));
            ddl.SelectedIndex = 0;
          //  Write(PageName + ":- BindFileType() in Dropdownlist Ended...");
        }
        public void BindBranchDet(DropDownList ddl, string FinId, string PageName)
        {

        }
        //BIND MERCHANT CATEGORY IN DROPDOWNLIST
        public void BindMerchantCategory(DropDownList ddl, string FinID, string PageName)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Write(PageName + ":- BindGroupType() in Dropdownlist Start...");
                ddl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT MER_CATEGORY_DESC,MER_CATEGORY_CODE FROM RECON_MERCHANT_CATEGORY WHERE DELETE_STATUS IS NULL ORDER BY MER_CATEGORY_DESC ASC";
                Write(PageName + "Calling BindGroupType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "MER_CATEGORY_DESC";
                ddl.DataValueField = "MER_CATEGORY_CODE";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("None", "0"));
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindGroupType() in Dropdownlist Completed...");
            }
            else
            {
                Write(PageName + ":- BindGroupType() in Dropdownlist Start...");
                ddl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                string Query = "SELECT MER_CATEGORY_DESC,MER_CATEGORY_CODE FROM RECON_MERCHANT_CATEGORY WHERE DELETE_STATUS IS NULL ORDER BY MER_CATEGORY_DESC ASC";
                Write(PageName + "Calling BindGroupType():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "MER_CATEGORY_DESC";
                ddl.DataValueField = "MER_CATEGORY_CODE";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("None", "0"));
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindGroupType() in Dropdownlist Completed...");
            }
        }
        public void BindMerchantName(DropDownList ddl, string FinId, string PageName)
        {
            Write(PageName + ":- BindMerchantName() in ListBox...");
            DataTable dt = new DataTable();
            string Query = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                if (HttpContext.Current.Session["PFinId"].ToString() == null || HttpContext.Current.Session["PFinId"].ToString() == "")
                    Query = "SELECT MER_ID,MER_NAME FROM RECON_CONFIG_MERCHANTINFO WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "')";
                else
                    Query = "SELECT MER_ID,MER_NAME FROM RECON_CONFIG_MERCHANTINFO WHERE FIN_ID='" + FinId + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                if (HttpContext.Current.Session["PFinId"].ToString() == null || HttpContext.Current.Session["PFinId"].ToString() == "")
                    Query = "SELECT MER_ID,MER_NAME FROM RECON_CONFIG_MERCHANTINFO WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "')";
                else
                    Query = "SELECT MER_ID,MER_NAME FROM RECON_CONFIG_MERCHANTINFO WHERE FIN_ID='" + FinId + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "MER_NAME";
            ddl.DataValueField = "MER_ID";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
            Write(PageName + ":-Calling BindMerchantName():Query[" + Query + "]");

        }
        public void BindMerchantName(CheckBoxList ddl, string FinId, string PageName)
        {
            try
            {
               // Write(PageName + ":- BindMerchantName() in CheckBoxList...");
                DataTable dt = new DataTable();
                string Query = string.Empty;
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    if (HttpContext.Current.Session["PFinId"].ToString() == null || HttpContext.Current.Session["PFinId"].ToString() == "")
                        Query = "SELECT MER_ID,MER_NAME FROM RECON_CONFIG_MERCHANTINFO WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "') AND DELETE_STATUS IS NULL ORDER BY MER_NAME";
                    else
                        Query = "SELECT MER_ID,MER_NAME FROM RECON_CONFIG_MERCHANTINFO WHERE FIN_ID='" + FinId + "' AND DELETE_STATUS IS NULL ORDER BY MER_NAME";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    if (HttpContext.Current.Session["PFinId"].ToString() == null || HttpContext.Current.Session["PFinId"].ToString() == "")
                        Query = "SELECT MER_ID,MER_NAME FROM RECON_CONFIG_MERCHANTINFO WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "') AND DELETE_STATUS IS NULL";
                    else
                        Query = "SELECT MER_ID,MER_NAME FROM RECON_CONFIG_MERCHANTINFO WHERE FIN_ID='" + FinId + "' AND DELETE_STATUS IS NULL";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                ddl.DataSource = dt;
                ddl.DataTextField = "MER_NAME";
                ddl.DataValueField = "MER_ID";
                ddl.DataBind();
               // Write(PageName + ":-Calling CheckBoxList BindMerchantName():Query[" + Query + "]");
            }
            catch (Exception ex)
            { Write(PageName + ":-Exception : " + ex.ToString()); }
        }


        public void BindMerchantNameReport(CheckBoxList ddl, string FinId, string PageName)
        {
            try
            {
                // Write(PageName + ":- BindMerchantName() in CheckBoxList...");
                DataTable dt = new DataTable();
                string Query = string.Empty;
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    if (HttpContext.Current.Session["PFinId"].ToString() == null || HttpContext.Current.Session["PFinId"].ToString() == "")
                        Query = "SELECT MER_ID,MER_ID||'--'||MER_NAME AS MER_NAME FROM RECON_CONFIG_MERCHANTINFO WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "') AND DELETE_STATUS IS NULL ORDER BY MER_NAME";
                    else
                        Query = "SELECT MER_ID,MER_ID||'--'||MER_NAME AS MER_NAME FROM RECON_CONFIG_MERCHANTINFO WHERE FIN_ID='" + FinId + "' AND DELETE_STATUS IS NULL ORDER BY MER_NAME";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    if (HttpContext.Current.Session["PFinId"].ToString() == null || HttpContext.Current.Session["PFinId"].ToString() == "")
                        Query = "SELECT MER_ID,MER_NAME FROM RECON_CONFIG_MERCHANTINFO WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "') AND DELETE_STATUS IS NULL";
                    else
                        Query = "SELECT MER_ID,MER_NAME FROM RECON_CONFIG_MERCHANTINFO WHERE FIN_ID='" + FinId + "' AND DELETE_STATUS IS NULL";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                ddl.DataSource = dt;
                ddl.DataTextField = "MER_NAME";
                ddl.DataValueField = "MER_ID";
                ddl.DataBind();
                // Write(PageName + ":-Calling CheckBoxList BindMerchantName():Query[" + Query + "]");
            }
            catch (Exception ex)
            { Write(PageName + ":-Exception : " + ex.ToString()); }
        }
        public void BindMerchantName(ListBox lbl, string FinId, string PageName)
        {
            Write(PageName + ":- BindMerchantName() in ListBox...");
            DataTable dt = new DataTable();
            string Query = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                if (HttpContext.Current.Session["PFinId"].ToString() == null || HttpContext.Current.Session["PFinId"].ToString() == "")
                    Query = "SELECT MER_ID,MER_NAME FROM RECON_CONFIG_MERCHANTINFO WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "')";
                else
                    Query = "SELECT MER_ID,MER_NAME FROM RECON_CONFIG_MERCHANTINFO WHERE FIN_ID='" + FinId + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                if (HttpContext.Current.Session["PFinId"].ToString() == null || HttpContext.Current.Session["PFinId"].ToString() == "")
                    Query = "SELECT MER_ID,MER_NAME FROM RECON_CONFIG_MERCHANTINFO WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "')";
                else
                    Query = "SELECT MER_ID,MER_NAME FROM RECON_CONFIG_MERCHANTINFO WHERE FIN_ID='" + FinId + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            lbl.DataSource = dt;
            lbl.DataTextField = "MER_NAME";
            lbl.DataValueField = "MER_ID";
            lbl.DataBind();
            lbl.Items.Insert(0, new ListItem("--Select--", "0"));
            Write(PageName + ":-Calling BindMerchantName():Query[" + Query + "]");

        }
        public void BindPosId(DropDownList ddl, string FinId, string PageName)
        {

        }
        public void BindPosId(CheckBoxList ddl, string FinId, string PageName)
        {
            try
            {
              //  Write(PageName + ":- BindPosId() in CheckBoxList...");
                DataTable dt = new DataTable();
                string Query = string.Empty;
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    if (HttpContext.Current.Session["PFinId"].ToString() == null || HttpContext.Current.Session["PFinId"].ToString() == "")
                        Query = "SELECT POS_MACHINE_ID,POS_MACHINE_TYPE FROM RECON_CONFIG_MERCHANT_POS WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "') AND DELETE_STATUS IS NULL";
                    else
                        Query = "SELECT POS_MACHINE_ID,POS_MACHINE_TYPE FROM RECON_CONFIG_MERCHANT_POS WHERE FIN_ID='" + FinId + "' AND DELETE_STATUS IS NULL";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    if (HttpContext.Current.Session["PFinId"].ToString() == null || HttpContext.Current.Session["PFinId"].ToString() == "")
                        Query = "SELECT POS_MACHINE_ID,POS_MACHINE_TYPE FROM RECON_CONFIG_MERCHANT_POS WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "') AND DELETE_STATUS IS NULL";
                    else
                        Query = "SELECT POS_MACHINE_ID,POS_MACHINE_TYPE FROM RECON_CONFIG_MERCHANT_POS WHERE FIN_ID='" + FinId + "' AND DELETE_STATUS IS NULL";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                ddl.DataSource = dt;
                ddl.DataTextField = "POS_MACHINE_ID";
                ddl.DataValueField = "POS_MACHINE_ID";
                ddl.DataBind();
              //  Write(PageName + ":-Calling BindPosId BindMerchantName():Query[" + Query + "]");
            }
            catch (Exception ex)
            { Write(PageName + ":-Exception : " + ex.ToString()); }
        }
        public DataTable BindCurrencyCode(DropDownList ddl, string FinId, string PageName)
        {
            string Query = string.Empty;
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["PFinId"].ToString() == "")
                //Query = "SELECT CUR_CODE,CUR_NAME FROM RECON_CURRENCY_CODE WHERE CUR_ID IN(SELECT CUR_ID FROM RECON_FIN_CURRENCY WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "'))";
             //  Query = "SELECT CUR_CODE,CUR_NAME FROM RECON_CONFIG_CURRENCY_CODE WHERE CUR_CODE IN(SELECT CUR_CODE FROM RECON_FIN_CURRENCY WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "')) AND DELETE_STATUS IS NULL ";
                Query = "SELECT CUR_CODE,CUR_NAME FROM RECON_CONFIG_CURRENCY_CODE  WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "') AND DELETE_STATUS IS NULL ";

            else
                //Query = "SELECT CUR_CODE,CUR_NAME FROM RECON_CURRENCY_CODE WHERE CUR_ID IN(SELECT CUR_ID FROM RECON_FIN_CURRENCY WHERE FIN_ID='" + FinId + "')";
                Query = "SELECT CUR_CODE,CUR_NAME FROM RECON_CONFIG_CURRENCY_CODE WHERE  FIN_ID='" + FinId + "'  AND DELETE_STATUS IS NULL";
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
            ddl.DataTextField = "CUR_NAME";
            ddl.DataValueField = "CUR_CODE";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("-Nil-", "0"));

            return dt;
        }
        public DataTable BindFeeTxnType(DropDownList ddl, string FinId, string PageName)
        {
            string Query = string.Empty;
            DataTable dt = new DataTable();
            Query = "SELECT TXN_STYPE,TXN_TYPE FROM RECON_LOOKUP_FEE_TXNTYPE WHERE FIN_ID='" + FinId + "'";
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
            ddl.DataTextField = "TXN_TYPE";
            ddl.DataValueField = "TXN_STYPE";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("-Select-", "0"));
            return dt;
        }
        //public void BindDisputeStatus(DropDownList ddl, string FinId, string PageName)
        //{
        //    //  Write(PageName + ":- BindDisputeStatus() in Dropdownlist Start...");
        //    ddl.Items.Clear();
        //    ddl.Items.Add(new ListItem("--SELECT--", "0"));
        //    ddl.Items.Add(new ListItem("Completed", "1"));
        //    ddl.Items.Add(new ListItem("Cancelled", "2"));
        //    ddl.Items.Add(new ListItem("Transfer", "3"));
        //    ddl.Items.Add(new ListItem("Non-Transfer", "4"));
        //    ddl.Items.Add(new ListItem("Authorize", "5"));
        //    ddl.SelectedIndex = 0;
        //    //  Write(PageName + ":- BindDisputeStatus() in Dropdownlist Ended...");
        //}
        public void BindDisputeStatus(DropDownList ddl, string FinId, string PageName)
        {
            Write(PageName + ":- BindDisputeStatus() in Dropdownlist Start...");
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem("--SELECT--", ""));
            ddl.Items.Add(new ListItem("Apporoved", "A"));
            ddl.Items.Add(new ListItem("Pending", "P"));
            ddl.Items.Add(new ListItem("Rejected", "R"));
            ddl.Items.Add(new ListItem("Wait For Authorize", "W"));
            ddl.SelectedIndex = 0;
            Write(PageName + ":- BindDisputeStatus() in Dropdownlist Ended...");
        }
        public void BindReasonCode(DropDownList ddl, string FinId, string PageName)
        {
            string query = string.Empty;
            ddl.Items.Clear();
            DataTable dt = new DataTable();
            Write(PageName + ":- BindReasonCode() in Dropdownlist Start...");
            if (HttpContext.Current.Session["PFinId"].ToString() == "" || HttpContext.Current.Session["PFinId"].ToString() == string.Empty)
                query = "SELECT REASON,REASON_CODE FROM RECON_CONFIG_REASONCODE WHERE FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + FinId + "' OR PFIN_ID='" + FinId + "' AND STATUS IN ('A','P','D')) AND DELETE_STATUS IS NULL";
            else
                query = "SELECT REASON,REASON_CODE FROM RECON_CONFIG_REASONCODE WHERE FIN_ID='" + FinId + "' AND STATUS IN('A','D','P') AND DELETE_STATUS IS NULL";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(query, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "REASON";
            ddl.DataValueField = "REASON_CODE";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
            BindTooltip(ddl, PageName);
            Write(PageName + ":- BindReasonCode() in Dropdownlist Query=" + query);
        }
        public void BindPCI_Algorithm(DropDownList ddl, string PageName)
        {
            Write(PageName + ":- BindPCI_Algorithm() in Dropdownlist Start...");
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem("--Select--", "0"));
            ddl.Items.Add(new ListItem("3DES-3Length", "1"));
            ddl.SelectedIndex = 1;
            Write(PageName + ":- BindPCI_Algorithm() in Dropdownlist Ended...");
        }
        public void LabelMessage(Label Label, string Msg, string Status)
        {
            Label.Text = Msg;
            if (Status == "S")
                Label.ForeColor = Color.Green;
            else
                Label.ForeColor = Color.Red;
        }
        public void BindCountry(DropDownList ddl, string ScreenName)
        {
            string Query = string.Empty;
            ddl.Items.Clear();
            DataTable dt = new DataTable();
            Query = "SELECT COUNTRY_CODE,COUNTRY_NAME FROM RECON_LOOKUP_COUNTRY";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "COUNTRY_NAME";
            ddl.DataValueField = "COUNTRY_CODE";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
            BindTooltip(ddl, ScreenName);
            Write(ScreenName + ":- BindCountry() in Dropdownlist Query=" + Query);
        }

        public void RollbackBindEntity(DropDownList ddl, string FinID, string PageName)
        {
            string Query = "";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {

                ddl.Items.Clear();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();


                if (HttpContext.Current.Session["PFinId"].ToString() == "")

                    Query = "SELECT DISTINCT(DEVICE_ID) as ENTITY_ID,DEVICE_NAME FROM RECON_LOOKUP_DEVICE_TYPE WHERE FIN_ID='F2' AND ENABLE_DISABLE='E' AND ROLLBACK_ENABLE='E'";
                else
                    Query = "SELECT DISTINCT(DEVICE_ID) as ENTITY_ID,DEVICE_NAME FROM RECON_LOOKUP_DEVICE_TYPE WHERE FIN_ID='F2' AND ENABLE_DISABLE='E' AND ROLLBACK_ENABLE='E'";


                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "DEVICE_NAME";
                ddl.DataValueField = "DEVICE_NAME";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);

            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                Write(PageName + ":- BindEntity() in Dropdownlist Start...");
                ddl.Items.Clear();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["PFinId"].ToString() == "")

                    Query = "SELECT DISTINCT(DEVICE_ID) as ENTITY_ID,DEVICE_NAME FROM RECON_LOOKUP_DEVICE_TYPE WHERE FIN_ID='F2' AND DEVICE_ID IN (6, 8)";
                else
                    Query = "SELECT DISTINCT(DEVICE_ID) as ENTITY_ID,DEVICE_NAME FROM RECON_LOOKUP_DEVICE_TYPE WHERE FIN_ID='F2' AND DEVICE_ID IN (6, 8)";
                Write(PageName + "Calling BindEntity():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                ddl.DataSource = dt;
                ddl.DataTextField = "DEVICE_NAME";
                ddl.DataValueField = "DEVICE_NAME";
                ddl.DataBind();
                ddl.Items.Insert(0, new ListItem("--Select--", "0"));
                BindTooltip(ddl, PageName);
                Write(PageName + ":- BindEntityy() in Dropdownlist Completed...");
            }
        }
    }

    public class clsMsgBoxConfigcs : ActivityLog
    {
        public clsMsgBoxConfigcs()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        //GET THE VALUES FROM THE CONFIG FILE
        public string GetXMLValues(string KeyName)
        {
            string Values = "";
            string appPath = HttpContext.Current.Request.PhysicalApplicationPath.ToString();
            try
            {
                string configFilePath = "";
                XmlDocument XMLDom = new XmlDocument();

                configFilePath = appPath + "XmlFiles/XMLMsgConfigFile.xml";
                /////**/activityLog.Write("Calling the function get GetXMLValues,the Config File Path Value - '" + configFilePath + "'", Session["LogFileName"].ToString());
                if (configFilePath == "")
                {
                    ///**/activityLog.Write("Error Catched: For Function GetXMLValues(),Xml Config File Does not Exist", Session["LogFileName"].ToString());
                    return "-1";
                }

                XMLDom.Load(configFilePath);

                XmlNodeList nodes = XMLDom.SelectNodes("configuration/appSettings/add");
                foreach (XmlNode newnode in nodes)
                {
                    if (newnode.Attributes[0].Value == KeyName.ToUpper())
                    {
                        Values = newnode.Attributes[1].Value;
                        break;
                    }
                }
                /////**/activityLog.Write("Calling the function get GetXMLValues,the Value for the key Name '" + KeyName + "'  - '" + Values + "'", Session["LogFileName"].ToString());
            }
            catch
            {
                ///**/activityLog.Write("Error Catched: For Function GetXMLValues(),'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                return "-1";
            }
            return Values;
        }

        //GET THE VALUES FROM THE CONFIG FILE
        public string XmlIdValue(string KeyName)
        {
            string Values = "";
            string appPath = HttpContext.Current.Request.PhysicalApplicationPath.ToString();
            try
            {
                string configFilePath = "";
                XmlDocument XMLDom = new XmlDocument();
                configFilePath = appPath + "XmlFiles/XMLIDConfig.xml";
                /////**/activityLog.Write("Calling the function get GetXMLValues,the Config File Path Value - '" + configFilePath + "'", Session["LogFileName"].ToString());
                if (configFilePath == "")
                {
                    ///**/activityLog.Write("Error Catched: For Function GetXMLValues(),Xml Config File Does not Exist", Session["LogFileName"].ToString());
                    return "-1";
                }

                XMLDom.Load(configFilePath);

                XmlNodeList nodes = XMLDom.SelectNodes("configuration/appSettings/add");
                foreach (XmlNode newnode in nodes)
                {
                    if (newnode.Attributes[0].Value == KeyName.ToUpper())
                    {
                        Values = newnode.Attributes[1].Value;
                    }
                }
                /////**/activityLog.Write("Calling the function get GetXMLValues,the Value for the key Name '" + KeyName + "'  - '" + Values + "'", Session["LogFileName"].ToString());
            }
            catch
            {
                ///**/activityLog.Write("Error Catched: For Function GetXMLValues(),'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                return "-1";
            }
            return Values;
        }
    }

    public class License
    {
        EncryptDecrypt.EncryptDecrypt ed = new EncryptDecrypt.EncryptDecrypt();
        public string getMACID()
        {
            NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
            PhysicalAddress MachineID = nics[0].GetPhysicalAddress();
            return MachineID.ToString();
        }

        public string EncryptServerKey(string ServerKey)
        {
            string EncryptKey = "";
            string TempKeyValue = "";
            Int32 LoopCount = 0;

            for (LoopCount = 0; LoopCount <= ServerKey.Length - 1; LoopCount++)
            {
                switch (ServerKey.Substring(LoopCount, 1))
                {
                    case "0":
                        TempKeyValue = "9";
                        break;

                    case "1":
                        TempKeyValue = "8";
                        break;

                    case "2":
                        TempKeyValue = "7";
                        break;

                    case "3":
                        TempKeyValue = "6";
                        break;

                    case "4":
                        TempKeyValue = "5";
                        break;

                    case "5":
                        TempKeyValue = "4";
                        break;

                    case "6":
                        TempKeyValue = "3";
                        break;

                    case "7":
                        TempKeyValue = "2";
                        break;

                    case "8":
                        TempKeyValue = "1";
                        break;

                    case "9":
                        TempKeyValue = "0";
                        break;

                    case "a":
                        TempKeyValue = "f";
                        break;

                    case "A":
                        TempKeyValue = "F";
                        break;

                    case "b":
                        TempKeyValue = "e";
                        break;

                    case "B":
                        TempKeyValue = "E";
                        break;

                    case "c":
                        TempKeyValue = "d";
                        break;

                    case "C":
                        TempKeyValue = "D";
                        break;

                    case "d":
                        TempKeyValue = "c";
                        break;

                    case "D":
                        TempKeyValue = "C";
                        break;

                    case "e":
                        TempKeyValue = "b";
                        break;

                    case "E":
                        TempKeyValue = "B";
                        break;

                    case "f":
                        TempKeyValue = "a";
                        break;

                    case "F":
                        TempKeyValue = "A";
                        break;

                    default:
                        break;
                }
                EncryptKey = EncryptKey + TempKeyValue;
            }
            return EncryptKey;
        }

        public string DecryptServerKey(string ServerKey)
        {
            string DecryptKey = "";
            string TempKeyValue = "";

            Int32 LoopCount = 0;

            for (LoopCount = 0; LoopCount <= ServerKey.Length - 1; LoopCount++)
            {
                switch (ServerKey.Substring(LoopCount, 1))
                {
                    case "9":
                        TempKeyValue = "0";
                        break;

                    case "8":
                        TempKeyValue = "1";
                        break;

                    case "7":
                        TempKeyValue = "2";
                        break;

                    case "6":
                        TempKeyValue = "3";
                        break;

                    case "5":
                        TempKeyValue = "4";
                        break;

                    case "4":
                        TempKeyValue = "5";
                        break;

                    case "3":
                        TempKeyValue = "6";
                        break;

                    case "2":
                        TempKeyValue = "7";
                        break;

                    case "1":
                        TempKeyValue = "8";
                        break;

                    case "0":
                        TempKeyValue = "9";
                        break;

                    case "f":
                        TempKeyValue = "a";
                        break;

                    case "F":
                        TempKeyValue = "A";
                        break;

                    case "e":
                        TempKeyValue = "b";
                        break;

                    case "E":
                        TempKeyValue = "B";
                        break;

                    case "d":
                        TempKeyValue = "c";
                        break;

                    case "D":
                        TempKeyValue = "C";
                        break;

                    case "c":
                        TempKeyValue = "d";
                        break;

                    case "C":
                        TempKeyValue = "D";
                        break;

                    case "b":
                        TempKeyValue = "e";
                        break;

                    case "B":
                        TempKeyValue = "E";
                        break;

                    case "a":
                        TempKeyValue = "f";
                        break;

                    case "A":
                        TempKeyValue = "F";
                        break;

                    default:
                        break;
                }
                DecryptKey = DecryptKey + TempKeyValue;
            }
            return DecryptKey;
        }

        public Boolean ValidateServerKey(string LicenseKey)
        {
            string getMachineID = getMACID();
            string EncryptMacID = EncryptServerKey(getMachineID.ToString());
            string DecryptServerID = DecryptServerKey(LicenseKey);
            return CompareServerKey(EncryptMacID.ToString(), LicenseKey);
            //return true;
        }

        public Boolean CompareServerKey(string ServerKey, string LicenseKey)
        {
            try
            {
                if (ServerKey.ToString() == LicenseKey.ToString())
                { return true; }
                else
                { return false; }
            }
            catch
            { return false; }
        }

        public string readLicenseFile(string LicenseFile)
        {
            string sLine = "";
            sLine = ed.DecryptText(File.ReadAllText(LicenseFile));
            return sLine;
        }

        public string getKeyValue(string keyDataValue, string SearchKey, string SearchSubKey)
        {
            try
            {
                string sLine = "";
                string keyValue = "";
                string[] dataSplit;
                string[] keySplit;
                int LoopCount;
                Boolean SearchFlag = false;

                if (sLine != null && sLine != "0")
                {
                    dataSplit = keyDataValue.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    for (LoopCount = 0; LoopCount <= dataSplit.Length; LoopCount++)
                    {
                        if (dataSplit[LoopCount].Contains(SearchKey) || SearchFlag == true)
                        {
                            SearchFlag = true;
                            if (dataSplit[LoopCount].Contains(SearchSubKey))
                            {
                                keySplit = dataSplit[LoopCount].Split(new char[] { '=' }, StringSplitOptions.RemoveEmptyEntries);
                                keyValue = keySplit[1].ToString();
                                SearchFlag = false;
                                break;
                            }
                        }
                    }
                    return keyValue;
                }
                else
                { return ""; }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public string getSubKeyValue(string keyDataValue, string SearchKey, string SearchSubKey)
        {
            try
            {
                string sLine = "";
                string keyValue = "";
                string[] dataSplit;
                string[] keySplit;
                int LoopCount;
                Boolean SearchFlag = false;

                if (sLine != null && sLine != "0")
                {
                    dataSplit = keyDataValue.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    for (LoopCount = 0; LoopCount <= dataSplit.Length; LoopCount++)
                    {
                        if (dataSplit[LoopCount].Contains(SearchKey) || SearchFlag == true)
                        {
                            SearchFlag = true;
                            if (dataSplit[LoopCount].Contains(SearchSubKey))
                            {
                                keySplit = dataSplit[LoopCount].Split(new char[] { '=' }, StringSplitOptions.RemoveEmptyEntries);
                                keyValue = keySplit[1].ToString();
                                SearchFlag = false;
                                break;
                            }
                        }
                    }
                    return keyValue;
                }
                else
                { return ""; }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public string decryptData(string DataInfo)
        {
            int loopcount = 0;
            string decryptDataVal = "";
            string tmpValue;
            char tmpChrValue;
            char tmpChrVal;
            int tmpIntValue;

            for (loopcount = 0; loopcount <= DataInfo.Length - 1; loopcount++)
            {

                tmpValue = "'" + DataInfo.Substring(loopcount, 1) + "'";
                tmpChrValue = Convert.ToChar(tmpValue);
                tmpChrVal = Convert.ToChar(tmpValue);

                if (tmpValue != "")
                {
                    //tmpIntValue = Convert.ToInt32(((int)tmpChrValue)) - 100;
                    tmpIntValue = Convert.ToInt32('œ');
                    tmpIntValue = Convert.ToInt32(tmpValue);
                    tmpChrVal = Convert.ToChar(((char)tmpIntValue));
                }

                if (decryptDataVal.Contains("LicenseKey="))
                {
                    decryptDataVal = decryptDataVal + tmpChrVal;
                }
                else
                {
                    decryptDataVal = decryptDataVal + tmpChrVal;
                }
            }
            return decryptDataVal;
        }

        public string DecodeAsciiByte(byte b)
        {
            return System.Text.Encoding.ASCII.GetString(new byte[] { b });
        }

    }

    public class ChkLicense : License
    {
        clsMsgBoxConfigcs msgConfig = new clsMsgBoxConfigcs();
        ActivityLog log = new ActivityLog();
        EncryptDecrypt.EncryptDecrypt ed = new EncryptDecrypt.EncryptDecrypt();
        public string BindFinancial(DropDownList ddl, string PageName, string LogPath)
        {
            if (File.Exists(HttpContext.Current.Request.PhysicalApplicationPath + "\\License.lic") == false)
            {
                log.Write(PageName + ":-License File Not Found...", LogPath);
                return msgConfig.GetXMLValues("LIC_MSG_1");
            }
            string keyDataValue = readLicenseFile(HttpContext.Current.Request.PhysicalApplicationPath + "\\License.lic");
            if (keyDataValue == "")
            {
                log.Write(PageName + ":- License File Key Datas Not Found...", LogPath);
                return msgConfig.GetXMLValues("LIC_MSG_2");
            }
            if (getKeyValue(keyDataValue, "[INSTITUTION]", "INST_VALUE") == "")
            {
                log.Write(PageName + ":- Institution Value is missing...", LogPath);
                return msgConfig.GetXMLValues("LIC_MSG_3");
            }
            if (getKeyValue(keyDataValue, "[INSTITUTION]", "INST_NAME") == "")
            {
                log.Write(PageName + ":- Institution Name is missing...", LogPath);
                return msgConfig.GetXMLValues("LIC_MSG_3");
            }
            //if (getKeyValue(keyDataValue, "[INSTITUTION]", "P_FIN_ID") == null)
            //{
            //    Session["PFinId"]
            //}
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem("--Select--", "0"));
            string[] FinIds = getKeyValue(keyDataValue, "[INSTITUTION]", "INST_VALUE").Split(',');
            string[] FinNames = getKeyValue(keyDataValue, "[INSTITUTION]", "INST_NAME").Split(',');

            if (FinIds.Length == FinNames.Length)
            {
                for (int i = 0; i < FinIds.Length; i++)
                    ddl.Items.Add(new ListItem(FinNames[i], FinIds[i]));
                ddl.DataTextField = "INST_NAME";
                ddl.DataValueField = "INST_VALUE";
            }
            else
                return "Mismatched FinId and FinName value in license";

            if (ddl.Items.Count > 0) { ddl.SelectedIndex = 0; }
            else { return "Financial Not Configured in License File...!"; }
            return "";
        }

        public void BindFinancialUser(DropDownList ddl, string UserId, string PageName)
        {

            DataTable dt = new DataTable();
            string Query = string.Empty;
            ddl.Items.Clear();
            Query = "SELECT B.FIN_ID,B.FIN_NAME FROM RECON_USER_FIN A INNER JOIN RECON_FINANCIAL B  ON A.FIN_ID=B.FIN_ID WHERE A.USER_ID='" + UserId + "'";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            ddl.DataSource = dt;
            ddl.DataTextField = "FIN_NAME";
            ddl.DataValueField = "FIN_ID";
            ddl.DataBind();
            ddl.Items.Insert(0, "--Select--");
        }
        //Added by Sasi : on 15.01.2015
        public DataTable BindUserMenuMode(string userGroup, string MenuId)
        {
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Query = string.Empty;
                Query = "SELECT A.USER_MODE,B.IS_SUPER_ADMIN FROM RECON_GROUP_PRIVILEGE_INFO A INNER JOIN RECON_GROUP_INFORMATION B ON A.GROUP_ID=B.GROUP_ID WHERE A.GROUP_ID='" + userGroup + "' AND A.MENU_ID='" + MenuId + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                log.Write("Find Menu Mode : " + Query);
            }
            return dt;
        }

        public DataTable FindGroupMode(string userGroup)
        {
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Query = string.Empty;
                Query = "SELECT DISTINCT B.IS_SUPER_ADMIN FROM RECON_GROUP_PRIVILEGE_INFO A INNER JOIN RECON_GROUP_INFORMATION B ON A.GROUP_ID=B.GROUP_ID WHERE A.GROUP_ID='" + userGroup + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                log.Write("Find Group Mode : " + Query);
            }
            return dt;
        }
        public void UpdateMenuTable(string userGroup, string Type)
        {
            try
            {
                string Qry = "";
                int RowCount = 0;
                log.Write("UPDATE RECON_MENU_INFORMATION SET MENU_STATUS='E' WHERE MENU_ID IN(63,64,65,207)");
                string Query = "UPDATE RECON_MENU_INFORMATION SET MENU_STATUS='E' WHERE MENU_ID IN(63,64,65,207)";
                if (Type == "M" || Type == "D")
                {
                    log.Write("UPDATE RECON_MENU_INFORMATION SET MENU_STATUS='D' WHERE MENU_ID=207");
                    Qry = "UPDATE RECON_MENU_INFORMATION SET MENU_STATUS='D' WHERE MENU_ID=207";
                }
                if (Type == "C")
                {
                    log.Write("UPDATE RECON_MENU_INFORMATION SET MENU_STATUS='D' WHERE MENU_ID IN(63,64,65)");
                    Qry = "UPDATE RECON_MENU_INFORMATION SET MENU_STATUS='D' WHERE MENU_ID IN(63,64,65)";
                }
                OracleDAL OraDAL = new OracleDAL(HttpContext.Current.Session);
                OraDAL.ExecuteDML(Query.ToString(), CommandType.Text);
                if (Qry != "")
                    RowCount = OraDAL.ExecuteDML(Qry.ToString(), CommandType.Text);
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
        }
        public string BindFinancial(ListBox lbl, string PageName, string LogPath)
        {
            if (File.Exists(HttpContext.Current.Request.PhysicalApplicationPath + "\\License.lic") == false)
            {
                log.Write(PageName + ":-License File Not Found...", LogPath);
                return msgConfig.GetXMLValues("LIC_MSG_1");
            }
            string keyDataValue = readLicenseFile(HttpContext.Current.Request.PhysicalApplicationPath + "\\License.lic");
            if (keyDataValue == "")
            {
                log.Write(PageName + ":- License File Key Datas Not Found...", LogPath);
                return msgConfig.GetXMLValues("LIC_MSG_2");
            }
            if (getKeyValue(keyDataValue, "[INSTITUTION]", "INST_VALUE") == "")
            {
                log.Write(PageName + ":- Institution Value is missing...", LogPath);
                return msgConfig.GetXMLValues("LIC_MSG_3");
            }
            if (getKeyValue(keyDataValue, "[INSTITUTION]", "INST_NAME") == "")
            {
                log.Write(PageName + ":- Institution Name is missing...", LogPath);
                return msgConfig.GetXMLValues("LIC_MSG_3");
            }
            lbl.Items.Clear();
            lbl.Items.Add(new ListItem("--Select--", "0"));
            string[] FinIds = getKeyValue(keyDataValue, "[INSTITUTION]", "INST_VALUE").Split(',');
            string[] FinNames = getKeyValue(keyDataValue, "[INSTITUTION]", "INST_NAME").Split(',');
            if (FinIds.Length == FinNames.Length)
            {
                for (int i = 0; i < FinIds.Length; i++)
                    lbl.Items.Add(new ListItem(FinNames[i], FinIds[i]));
                lbl.DataTextField = "INST_NAME";
                lbl.DataValueField = "INST_VALUE";
            }
            else
                return "Mismatched FinId and FinName value in license";
            return "";


        }
        public string FinancialChange(string FinId, string PageName, string LogPath)
        {
            string keyDataValue = readLicenseFile(HttpContext.Current.Request.PhysicalApplicationPath + "\\License.lic");
            if (getKeyValue(keyDataValue, "[INST_" + FinId + "]", "INST_DB") == "")
            {
                log.Write(PageName + "Login:- Database key is missing...", LogPath);
                return msgConfig.GetXMLValues("LIC_MSG_3");
            }
            HttpContext.Current.Session["General_DB"] = getKeyValue(keyDataValue, "[INST_" + FinId + "]", "INST_DB");
            HttpContext.Current.Session["General_DBKey"] = getKeyValue(keyDataValue, "[INST_" + FinId + "]", "INST_DB_KEY").Replace("^", " ").Replace("*", "=");
            if ((HttpContext.Current.Session["General_DB"].ToString() != "1") && (HttpContext.Current.Session["General_DB"].ToString() != "2"))
            {
                log.Write(PageName + ":- Database key should be 1 or 2...", LogPath);
                return msgConfig.GetXMLValues("LIC_MSG_3");
            }

            if (HttpContext.Current.Session["General_DB"].ToString() == "")
            {
                log.Write(PageName + ":- Connection string key is not found for this financial...", LogPath);
                return "Connection string key is not found for this financial";
            }

            return "";

        }
        public string ChkLicenseFile(string PageName, string LogPath)
        {

            HttpContext.Current.Session["INST_NAME"] = "";
            HttpContext.Current.Session["INST_VALUE"] = "";
            HttpContext.Current.Session["KEYDATA_VALUE"] = "";
            HttpContext.Current.Session["SETUPALERTDAYS"] = "";
            HttpContext.Current.Session["SETUPRUNNINGDAYS"] = "";
            HttpContext.Current.Session["SETUPCHKEXPIRY"] = "";
            HttpContext.Current.Session["SUPERUSER_MENU"] = "";
            HttpContext.Current.Session["SUPERUSER_ALLOWEDMENU"] = "";
            //CHECH WHETHER LICENSE FILE IS EXISTED OR NOT
            if (File.Exists(HttpContext.Current.Request.PhysicalApplicationPath + "\\License.lic") == false)
            {
                log.Write(PageName + ":-License File Not Found...", LogPath);
                return msgConfig.GetXMLValues("LIC_MSG_1");
            }
            string keyDataValue = readLicenseFile(HttpContext.Current.Request.PhysicalApplicationPath + "\\License.lic");
            if (keyDataValue == "")
            {
                log.Write(PageName + ":- License File Key Datas Not Found...", LogPath);
                return msgConfig.GetXMLValues("LIC_MSG_2");
            }
            string licenseKey = getKeyValue(keyDataValue, "[LICENSE_KEY]", "LicenseKey");
            if (getKeyValue(keyDataValue, "[LICENSE_KEY]", "LicenseKey") == "")
            {
                log.Write(PageName + ":- LicenseKey is missing...", LogPath);
                return msgConfig.GetXMLValues("LIC_MSG_3");
            }
            if (getKeyValue(keyDataValue, "[INSTITUTION]", "INST_VALUE") == "")
            {
                log.Write(PageName + ":- Institution Value is missing...", LogPath);
                return msgConfig.GetXMLValues("LIC_MSG_3");
            }
            if (getKeyValue(keyDataValue, "[INSTITUTION]", "INST_NAME") == "")
            {
                log.Write(PageName + ":- Institution Name is missing...", LogPath);
                return msgConfig.GetXMLValues("LIC_MSG_3");
            }
            if (ValidateServerKey(licenseKey) != true)
            {
                log.Write(PageName + ":- Server Key Not Matched with LicenseKey...", LogPath);
                return msgConfig.GetXMLValues("LIC_MSG_3");
            }
            if (getKeyValue(keyDataValue, "[SETUP_EXPIRY]", "SETUP_SENDING_DATE") == "")
            {
                log.Write(PageName + ":- Setup Sending Date is missing...", LogPath);
                return msgConfig.GetXMLValues("LIC_MSG_3");
            }
            if (getKeyValue(keyDataValue, "[SETUP_EXPIRY]", "SETUP_VERSION_ID") == "")
            {
                log.Write(PageName + ":- Setup Version ID is missing...", LogPath);
                return msgConfig.GetXMLValues("LIC_MSG_3");
            }
            if (getKeyValue(keyDataValue, "[SETUP_EXPIRY]", "SETUP_VERSION_FLAG") == "")
            {
                log.Write(PageName + ":- Setup Version Details is missing...", LogPath);
                return msgConfig.GetXMLValues("LIC_MSG_3");
            }
            if (getKeyValue(keyDataValue, "[SETUP_EXPIRY]", "SETUP_VERSION") == "")
            {
                log.Write(PageName + ":- Setup Version is missing...", LogPath);
                return msgConfig.GetXMLValues("LIC_MSG_3");
            }
            string SetupExpiryFlag = getKeyValue(keyDataValue, "[SETUP_EXPIRY]", "SETUP_CHK_EXPIRY_FLAG");
            if (SetupExpiryFlag == "")
            {
                log.Write(PageName + ":- Setup Expiry Flag is missing...", LogPath);
                return msgConfig.GetXMLValues("LIC_MSG_3");
            }

            if (SetupExpiryFlag == "Y")
            {
                if (getKeyValue(keyDataValue, "[SETUP_EXPIRY]", "SETUP_EXPIRY_DAYS") == "")
                {
                    log.Write(PageName + ":- Setup Expiry Days is missing...", LogPath);
                    return msgConfig.GetXMLValues("LIC_MSG_3");
                }
                if (getKeyValue(keyDataValue, "[SETUP_EXPIRY]", "SETUP_SENDING_DATE") == "")
                {
                    log.Write(PageName + ":- Setup SETUP_SENDING_DATE Flag is missing...", LogPath);
                    return msgConfig.GetXMLValues("LIC_MSG_3");
                }
                if (getKeyValue(keyDataValue, "[SETUP_EXPIRY]", "SETUP_EXPIRY_DATE") == "")
                {
                    log.Write(PageName + ":- Setup SETUP_EXPIRY_DATE Flag is missing...", LogPath);
                    return msgConfig.GetXMLValues("LIC_MSG_3");
                }

                //if (SysReconTableCreate(PageName, LogPath) != "SUCCESS")
                //    return msgConfig.GetXMLValues("ERR_MSG_1");

                //if (!InsertVersionDetails(PageName, LogPath, getKeyValue(keyDataValue, "[SETUP_EXPIRY]", "SETUP_SENDING_DATE"), getKeyValue(keyDataValue, "[SETUP_EXPIRY]", "SETUP_EXPIRY_DAYS"), getKeyValue(keyDataValue, "[SETUP_EXPIRY]", "SETUP_VERSION"), getKeyValue(keyDataValue, "[SETUP_EXPIRY]", "SETUP_VERSION_ID"), SetupExpiryFlag, getKeyValue(keyDataValue, "[SETUP_EXPIRY]", "SETUP_VERSION_FLAG"), getKeyValue(keyDataValue, "[SETUP_EXPIRY]", "SETUP_ALERT_DAYS")))
                //    return msgConfig.GetXMLValues("LIC_MSG_3");

                //if (ValidateSetupExpiry(PageName, LogPath, getKeyValue(keyDataValue, "[SETUP_EXPIRY]", "SETUP_SENDING_DATE"), getKeyValue(keyDataValue, "[SETUP_EXPIRY]", "SETUP_EXPIRY_DAYS"), getKeyValue(keyDataValue, "[SETUP_EXPIRY]", "SETUP_VERSION"), getKeyValue(keyDataValue, "[SETUP_EXPIRY]", "SETUP_VERSION_ID"), SetupExpiryFlag, getKeyValue(keyDataValue, "[SETUP_EXPIRY]", "SETUP_ALERT_DAYS")) != "SUCCESS")
                //    return msgConfig.GetXMLValues("LIC_MSG_4");
            }

            HttpContext.Current.Session["INST_VALUE"] = getKeyValue(keyDataValue, "[INSTITUTION]", "INST_VALUE");
            HttpContext.Current.Session["INST_NAME"] = getKeyValue(keyDataValue, "[INSTITUTION]", "INST_NAME");
            HttpContext.Current.Session["KEYDATA_VALUE"] = keyDataValue.ToString().Trim();
            HttpContext.Current.Session["SETUPCHKEXPIRY"] = SetupExpiryFlag.ToString().Trim();
            HttpContext.Current.Session["SETUPEXPIRYDATE"] = getKeyValue(keyDataValue, "[SETUP_EXPIRY]", "SETUP_EXPIRY_DATE");
            HttpContext.Current.Session["SETUPALERTDAYS"] = getKeyValue(keyDataValue, "[SETUP_EXPIRY]", "SETUP_ALERT_DAYS");
            HttpContext.Current.Session["SUPERUSER_MENU"] = getKeyValue(keyDataValue, "[SUPERUSER_MENU]", "MENU_ID");
            HttpContext.Current.Session["SUPERUSER_ALLOWEDMENU"] = getKeyValue(keyDataValue, "[SUPERUSER_MENU]", "SMENU_ID");
            HttpContext.Current.Session["SUPERUSER_NAME"] = getKeyValue(keyDataValue, "[SUPERUSER_MENU]", "SUSER");

            return "SUCCESS";
        }

        public string SysReconTableCreate(string PageName, string LogFileName)
        {
            int Count = 0;
            try
            {
                log.Write(PageName + ":- SysReconTableCreate() Process Start...", LogFileName);
                string Query = string.Empty;
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    Query = "SELECT COUNT(1) FROM TAB WHERE TNAME = 'SYSRECONTABLE'";
                    log.Write(PageName + ":- Sysrecon Query -->" + Query, LogFileName);
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    int TableCount = Convert.ToInt16(DAL.ReturnScalar(Query, CommandType.Text));
                    if (TableCount <= 0)
                    {
                        Query = "CREATE TABLE SYSRECONTABLE(F1 VARCHAR2(200),F2 VARCHAR2(200),F3 VARCHAR2(200),F4 VARCHAR2(200),F5 VARCHAR2(200),F6 VARCHAR2(200),F7 VARCHAR2(200),F8 VARCHAR2(200))";
                        log.Write(PageName + ":- Create Sysrecon Query -->" + Query, LogFileName.ToString());
                        Count = DAL.ExecuteDML(Query, CommandType.Text);
                        log.Write(PageName + "Create Sysrecon -->" + Count + " Rows Affected", LogFileName);
                    }
                }
                else if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "2")
                {
                    Query = "SELECT COUNT(1) FROM SYS.OBJECTS WHERE NAME = 'SYSRECONTABLE'";
                    log.Write(PageName + ":- Sysrecon Query -->" + Query, LogFileName);
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    int TableCount = Convert.ToInt16(DAL.ReturnScalar(Query, CommandType.Text));
                    if (TableCount <= 0)
                    {
                        Query = "CREATE TABLE SYSRECONTABLE(F1 VARCHAR(200),F2 VARCHAR(200),F3 VARCHAR(200),F4 VARCHAR(200),F5 VARCHAR(200),F6 VARCHAR(200),F7 VARCHAR(200),F8 VARCHAR(200))";
                        log.Write(PageName + ":- Create Sysrecon Query -->" + Query, LogFileName.ToString());
                        Count = DAL.ExecuteDML(Query, CommandType.Text);
                        log.Write(PageName + "Create Sysrecon -->" + Count + " Rows Affected", LogFileName);
                    }
                }
                log.Write(PageName + ":- SysReconTableCreate() Process Completed...", LogFileName);
                return "SUCCESS";
            }
            catch (Exception ex)
            {
                log.Write(PageName + ":- SysReconTableCreate() Process Exception --> " + ex.Message, LogFileName);
                return msgConfig.GetXMLValues("ERR_MSG_1").ToString();
            }
        }

        public bool InsertVersionDetails(string PageName, string LogFileName, string Patch_Sending_Date, string Patch_Expiry_Days, string Version, string Version_ID, string chk_expiry, string VersionFlag, string Alert_Days)
        {
            try
            {
                log.Write(PageName + ":- InsertVersionDetails() Process Start...", LogFileName);
                string Query = "SELECT COUNT(1) FROM SYSRECONTABLE WHERE F5='" + ed.EncryptText(Version.Trim()) + "'";
                log.Write(PageName + ":- Sysrecon Chk Version Already Exist or not -->" + Query, LogFileName);
                int count = 0, RowCount = 0;

                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    count = Convert.ToInt32(DAL.ReturnScalar(Query, CommandType.Text));
                    if (count <= 0)
                    {
                        Query = "INSERT INTO SYSRECONTABLE VALUES('" + ed.EncryptText(Patch_Sending_Date) + "','" + ed.EncryptText(Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy")) + "','" + ed.EncryptText(Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy")) + "','" + ed.EncryptText(Patch_Expiry_Days) + "','" + ed.EncryptText(Version.Trim()) + "','" + ed.EncryptText(Version_ID.Trim()) + "','" + ed.EncryptText(chk_expiry.Trim()) + "','" + ed.EncryptText(Alert_Days.Trim()) + "')";
                        log.Write(PageName + ":- Sysrecon Version Query -->" + Query, LogFileName.Trim());
                        try
                        {
                            DAL.BeginTransaction();
                            RowCount = DAL.ExecuteDML(Query, CommandType.Text);
                            log.Write(PageName + "Insert Sysrecon Version -->" + RowCount + " Rows Affected", LogFileName);
                            DAL.CommitTransaction();
                        }
                        catch (Exception ex)
                        {
                            DAL.RollbackTransaction();
                            log.Write(PageName + ":- InsertVersionDetails() Process Exception -->" + ex.Message, LogFileName);
                            return false;
                        }
                    }
                }
                else if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    count = Convert.ToInt32(DAL.ReturnScalar(Query, CommandType.Text));
                    if (count <= 0)
                    {
                        Query = "INSERT INTO SYSRECONTABLE VALUES('" + ed.EncryptText(Patch_Sending_Date) + "','" + ed.EncryptText(Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy")) + "','" + ed.EncryptText(Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy")) + "','" + ed.EncryptText(Patch_Expiry_Days) + "','" + ed.EncryptText(Version.Trim()) + "','" + ed.EncryptText(Version_ID.Trim()) + "','" + ed.EncryptText(chk_expiry.Trim()) + "','" + ed.EncryptText(Alert_Days.Trim()) + "')";
                        log.Write(PageName + ":- Sysrecon Version Query -->" + Query, LogFileName.Trim());
                        try
                        {
                            DAL.BeginTransaction();
                            RowCount = DAL.ExecuteDML(Query, CommandType.Text);
                            log.Write(PageName + "Insert Sysrecon Version -->" + RowCount + " Rows Affected", LogFileName);
                            DAL.CommitTransaction();
                        }
                        catch (Exception ex)
                        {
                            DAL.RollbackTransaction();
                            log.Write(PageName + ":- InsertVersionDetails() Process Exception -->" + ex.Message, LogFileName);
                            return false;
                        }
                    }
                }
                if (RowCount > 0)
                {
                    if (VersionFlag == "Y")
                    {
                        String strFile = readLicenseFile(HttpContext.Current.Request.PhysicalApplicationPath + "\\License.lic");
                        strFile = strFile.Replace("SETUP_VERSION_FLAG=Y", "SETUP_VERSION_FLAG=N");
                        File.WriteAllText(HttpContext.Current.Request.PhysicalApplicationPath + "\\" + "License.lic", ed.EncryptText(strFile));
                    }
                    else
                    {
                        log.Write(PageName + ":- Version Flag is aleady in No Flag...", LogFileName);
                        log.Write(PageName + ":- InsertVersionDetails() Process Completed...", LogFileName);
                        return false;
                    }
                }
                log.Write(PageName + ":- InsertVersionDetails() Process Completed...", LogFileName);
                return true;
            }
            catch (Exception ex)
            {
                log.Write(PageName + ":- InsertVersionDetails() Process Exception -->" + ex.Message, LogFileName);
                return false;
            }
        }

        private string ValidateSetupExpiry(string PageName, string LogFileName, string Patch_Sending_Date, string Patch_Expiry_Days, string Version, string Version_ID, string chk_expiry, string Alert_Days)//FOR VALIDATING THE EXPIRY DATE FOR THIS SETUP
        {
            try
            {
                log.Write(PageName + ":- ValidateSetupExpiry() Process Start...", LogFileName);

                string Installed_Date = string.Empty, Last_Date = string.Empty, Exp_Days = string.Empty;

                Int32 Expirydays = 0;
                string[] Query = new string[5];
                string ServerDate = string.Empty;
                OracleDAL ORADAL;
                SqlDAL SQLDAL;

                OracleDataReader Oradr;
                SqlDataReader SQLdr;

                Query[0] = "SELECT TO_CHAR(SYSDATE,'dd-MON-YYYY') FROM DUAL";
                Query[1] = "SELECT REPLACE(convert(NVARCHAR, getdate(), 106), ' ', '-')";
                Query[2] = "SELECT F2,F3,F4 FROM SYSRECONTABLE WHERE F5='" + ed.EncryptText(Version.Trim()) + "'";
                Query[3] = "SELECT * FROM SYSRECONTABLE WHERE F4 = '" + ed.EncryptText("0") + "' AND F5='" + ed.EncryptText(Version.Trim()) + "'";

                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    ORADAL = new OracleDAL(HttpContext.Current.Session);
                    log.Write(PageName + ":- ValidateSetupExpiry Query -->" + Query[0], LogFileName.Trim());
                    ServerDate = Convert.ToString(ORADAL.ReturnScalar(Query[0].ToString().Trim(), CommandType.Text));

                    log.Write(PageName + ":- ValidateSetupExpiry Query -->" + Query[2], LogFileName.Trim());
                    Oradr = ORADAL.ReturnReader(Query[2].ToString(), CommandType.Text);
                    if (Oradr.HasRows)
                    {
                        if (Oradr.Read())
                        {
                            Installed_Date = Oradr["F2"].ToString();
                            Last_Date = Oradr["F3"].ToString();
                            Exp_Days = Oradr["F4"].ToString();
                        }
                    }
                    else
                    {
                        Oradr.Close();
                        Oradr.Dispose();
                        log.Write(PageName + ":- Sysrecon Configuration Date not available in table...", LogFileName.Trim());
                        log.Write(PageName + ":- ValidateSetupExpiry() Process Completed -->", LogFileName);
                        return "FAILURE";
                    }
                    Oradr.Close();
                    Oradr.Dispose();
                }
                else if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "2")
                {
                    SQLDAL = new SqlDAL(HttpContext.Current.Session);
                    log.Write(PageName + ":- ValidateSetupExpiry Query -->" + Query[1], LogFileName.Trim());
                    ServerDate = Convert.ToString(SQLDAL.ReturnScalar(Query[1].ToString().Trim(), CommandType.Text));

                    log.Write(PageName + ":- ValidateSetupExpiry Query -->" + Query[2], LogFileName.Trim());
                    SQLdr = SQLDAL.ReturnReader(Query[2].ToString(), CommandType.Text);
                    if (SQLdr.HasRows)
                    {
                        if (SQLdr.Read())
                        {
                            Installed_Date = SQLdr["F2"].ToString();
                            Last_Date = SQLdr["F3"].ToString();
                            Exp_Days = SQLdr["F4"].ToString();
                        }
                    }
                    else
                    {
                        SQLdr.Close();
                        SQLdr.Dispose();
                        log.Write(PageName + ":- Sysrecon Configuration Date not available in table...", LogFileName.Trim());
                        log.Write(PageName + ":- ValidateSetupExpiry() Process Completed...", LogFileName);
                        return "FAILURE";
                    }
                    SQLdr.Close();
                    SQLdr.Dispose();
                }

                if (Installed_Date.Trim() == "" || Last_Date.Trim() == "" || Exp_Days == "")
                {
                    log.Write(PageName + ":- Sysrecon Expiry Date Value Not Available in table...", LogFileName.Trim());
                    log.Write(PageName + ":- ValidateSetupExpiry() Process Completed...", LogFileName);
                    return "FAILURE";
                }

                DateTime Todays_Date = Convert.ToDateTime(Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy"));
                Todays_Date = Convert.ToDateTime(ServerDate);
                Installed_Date = ed.DecryptText(Installed_Date);
                Last_Date = ed.DecryptText(Last_Date);
                Expirydays = Convert.ToInt32(ed.DecryptText(Exp_Days.Trim()));

                log.Write(PageName + ":- Date Convertion Started...", LogFileName.Trim());

                DateTime Install_Date = Convert.ToDateTime(Installed_Date);
                DateTime Patch_Used_Date = Convert.ToDateTime(Last_Date);
                log.Write(PageName + ":- Sysrecon Install Date: " + Install_Date.ToString("dd-MMM-yyyy"), LogFileName.Trim());
                log.Write(PageName + ":- Sysrecon Last Patch Used Date: " + Patch_Used_Date.ToString("dd-MMM-yyyy"), LogFileName.Trim());
                log.Write(PageName + ":- Sysrecon Todays Date: " + Todays_Date.ToString("dd-MMM-yyyy"), LogFileName.Trim());
                log.Write(PageName + ":- Sysrecon timespan calculation 1 ", LogFileName.Trim());

                //VALIDATING DATE IS ALREADY EXPIRED OR NOT
                if (Patch_Used_Date != Todays_Date)
                {
                    log.Write(PageName + ":- Sysrecon Query -->" + Query[3], LogFileName.Trim());
                    if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                    {
                        ORADAL = new OracleDAL(HttpContext.Current.Session);
                        Oradr = ORADAL.ReturnReader(Query[3].ToString(), CommandType.Text);
                        if (Oradr.HasRows)
                        {
                            Oradr.Dispose();
                            Oradr.Close();
                            log.Write(PageName + ":- StarRECON License version already expired...", LogFileName.Trim());
                            log.Write(PageName + ":- ValidateSetupExpiry() Process Completed...", LogFileName);
                            return "FAILURE";
                        }
                        Oradr.Dispose();
                        Oradr.Close();
                    }
                    else if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "2")
                    {
                        SQLDAL = new SqlDAL(HttpContext.Current.Session);
                        SQLdr = SQLDAL.ReturnReader(Query[3].ToString(), CommandType.Text);
                        if (SQLdr.HasRows)
                        {
                            SQLdr.Dispose();
                            SQLdr.Close();
                            log.Write(PageName + ":- StarRECON License version already expired...", LogFileName.Trim());
                            log.Write(PageName + ":- ValidateSetupExpiry() Process Completed...", LogFileName);
                            return "FAILURE";
                        }
                        SQLdr.Dispose();
                        SQLdr.Close();
                    }
                }

                TimeSpan ts = Todays_Date.Subtract(Patch_Used_Date);

                if (ts.Days < 0)
                {
                    log.Write(PageName + ":- System date is less than Last patch used date...", LogFileName.Trim());
                    log.Write(PageName + ":- ValidateSetupExpiry() Process Completed...", LogFileName);
                    return "FAILURE";
                }

                int cnt_exp_days = ts.Days;

                cnt_exp_days = Expirydays - cnt_exp_days;
                TimeSpan ts1 = Todays_Date.Subtract(Install_Date);
                int cnt = Convert.ToInt16(Patch_Expiry_Days.ToString().Trim()) - ts1.Days;
                HttpContext.Current.Session["SETUPRUNNINGDAYS"] = cnt.ToString().Trim();
                int RowCount = 0;
                if (cnt != cnt_exp_days)
                {
                    Query[4] = "UPDATE SYSRECONTABLE SET F3 = '" + ed.EncryptText(Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy")) + "',F4 = '" + ed.EncryptText(cnt_exp_days.ToString()) + "' WHERE F5='" + ed.EncryptText(Version.Trim()) + "'";
                    log.Write(PageName + ":- Sysrecon Query -->" + Query[4], LogFileName.Trim());
                    if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                    {
                        ORADAL = new OracleDAL(HttpContext.Current.Session);
                        try
                        {
                            ORADAL.BeginTransaction();
                            RowCount = ORADAL.ExecuteDML(Query[4].ToString(), CommandType.Text);
                            log.Write(PageName + "Update Sysrecon Query -->" + RowCount + " Rows Affected", LogFileName);
                            ORADAL.CommitTransaction();
                        }
                        catch (Exception ex)
                        {
                            ORADAL.RollbackTransaction();
                            log.Write(PageName + ":- InsertVersionDetails() Process Exception -->" + ex.Message, LogFileName);
                            return "FAILURE";
                        }
                    }
                    else if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "2")
                    {
                        SQLDAL = new SqlDAL(HttpContext.Current.Session);
                        try
                        {
                            SQLDAL.BeginTransaction();
                            RowCount = SQLDAL.ExecuteDML(Query[4].ToString(), CommandType.Text);
                            log.Write(PageName + "Update Sysrecon Query -->" + RowCount + " Rows Affected", LogFileName);
                            SQLDAL.CommitTransaction();
                        }
                        catch (Exception ex)
                        {
                            SQLDAL.RollbackTransaction();
                            log.Write(PageName + ":- InsertVersionDetails() Process Exception -->" + ex.Message, LogFileName);
                            return "FAILURE";
                        }
                    }
                    log.Write(PageName + ":- Count of the Expiry Days not Matched...", LogFileName.Trim());
                    log.Write(PageName + ":- ValidateSetupExpiry() Process Completed...", LogFileName);
                    return "FAILURE";
                }

                if (cnt_exp_days < 0)
                {
                    Query[4] = "UPDATE SYSRECONTABLE SET F3 = '" + ed.EncryptText(Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy")) + "',F4 = '" + ed.EncryptText(cnt_exp_days.ToString()) + "' WHERE F5='" + ed.EncryptText(Version.Trim()) + "'";
                    log.Write(PageName + ":- Sysrecon Query -->" + Query[4], LogFileName.Trim());
                    if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                    {
                        ORADAL = new OracleDAL(HttpContext.Current.Session);
                        try
                        {
                            ORADAL.BeginTransaction();
                            RowCount = ORADAL.ExecuteDML(Query[4].ToString(), CommandType.Text);
                            log.Write(PageName + "Update Sysrecon Query -->" + RowCount + " Rows Affected", LogFileName);
                            ORADAL.CommitTransaction();
                        }
                        catch (Exception ex)
                        {
                            ORADAL.RollbackTransaction();
                            log.Write(PageName + ":- InsertVersionDetails() Process Exception -->" + ex.Message, LogFileName);
                            return "FAILURE";
                        }
                    }
                    else if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "2")
                    {
                        SQLDAL = new SqlDAL(HttpContext.Current.Session);
                        try
                        {
                            SQLDAL.BeginTransaction();
                            RowCount = SQLDAL.ExecuteDML(Query[4].ToString(), CommandType.Text);
                            log.Write(PageName + "Update Sysrecon Query -->" + RowCount + " Rows Affected", LogFileName);
                            SQLDAL.CommitTransaction();
                        }
                        catch (Exception ex)
                        {
                            SQLDAL.RollbackTransaction();
                            log.Write(PageName + ":- InsertVersionDetails() Process Exception -->" + ex.Message, LogFileName);
                            return "FAILURE";
                        }
                    }
                    log.Write(PageName + ":- Count of the Expiry Days is less than zero...", LogFileName.Trim());
                    log.Write(PageName + ":- ValidateSetupExpiry() Process Completed...", LogFileName);
                    return "FAILURE";
                }

                if (Patch_Used_Date != Todays_Date)
                {
                    Query[4] = "UPDATE SYSRECONTABLE SET F3 = '" + ed.EncryptText(Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy")) + "',F4 = '" + ed.EncryptText(cnt_exp_days.ToString()) + "' WHERE F5='" + ed.EncryptText(Version.Trim()) + "'";
                    log.Write(PageName + ":- Sysrecon Query -->" + Query[4], LogFileName.Trim());
                    if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                    {
                        ORADAL = new OracleDAL(HttpContext.Current.Session);
                        try
                        {
                            ORADAL.BeginTransaction();
                            RowCount = ORADAL.ExecuteDML(Query[4].ToString(), CommandType.Text);
                            log.Write(PageName + "Update Sysrecon Query -->" + RowCount + " Rows Affected", LogFileName);
                            ORADAL.CommitTransaction();
                        }
                        catch (Exception ex)
                        {
                            ORADAL.RollbackTransaction();
                            log.Write(PageName + ":- InsertVersionDetails() Process Exception -->" + ex.Message, LogFileName);
                            return "FAILURE";
                        }
                    }
                    else if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "2")
                    {
                        SQLDAL = new SqlDAL(HttpContext.Current.Session);
                        try
                        {
                            SQLDAL.BeginTransaction();
                            RowCount = SQLDAL.ExecuteDML(Query[4].ToString(), CommandType.Text);
                            log.Write(PageName + "Update Sysrecon Query -->" + RowCount + " Rows Affected", LogFileName);
                            SQLDAL.CommitTransaction();
                        }
                        catch (Exception ex)
                        {
                            SQLDAL.RollbackTransaction();
                            log.Write(PageName + ":- InsertVersionDetails() Process Exception -->" + ex.Message, LogFileName);
                            return "FAILURE";
                        }
                    }
                    log.Write(PageName + ":- Webcardman License expired...", LogFileName.Trim());
                    log.Write(PageName + ":- ValidateSetupExpiry() Process Completed...", LogFileName);
                }

                log.Write(PageName + ":- Setup Expiry Validation success...", LogFileName);
                log.Write(PageName + ":- ValidateSetupExpiry() Process Completed...", LogFileName);
                return "SUCCESS";
            }
            catch (Exception ex)
            {
                log.Write(PageName + ":- ValidateSetupExpiry() Exception -->" + ex.Message, LogFileName.Trim());
                return "FAILURE";
            }
        }
    }
    public class ValidationHandling
    {
        public ValidationHandling()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        public bool AlphaNumeric(string textValue)
        {
            /******************************************************************************************************/
            /*                                  validating alpha numeric values                                   */
            /******************************************************************************************************/
            Regex ValidateValue = new Regex("^[0-9a-zA-Z]+$");
            if (ValidateValue.IsMatch(textValue) == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool Numeric(string textValue)
        {
            /******************************************************************************************************/
            /*                                    validating numeric values                                       */
            /******************************************************************************************************/
            Regex ValidateValue1 = new Regex("^[.0-9]+$");
            if (ValidateValue1.IsMatch(textValue) == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool ValidateNumber(string number)
        {
            try
            {
                double num = Convert.ToDouble(number.Trim());
            }
            catch
            {
                return false;
            }
            return true;
        }

        public bool alphabetic(string textValue)
        {
            /******************************************************************************************************/
            /*                                   validating alphabetic values                                     */
            /******************************************************************************************************/
            Regex ValidateValue2 = new Regex("^[a-zA-Z]+$");
            if (ValidateValue2.IsMatch(textValue) == true)
            {
                return true;

            }
            else
            {
                return false;
            }
        }

        public bool IsDate(string textValue)
        {
            bool result = true;

            try
            {
                DateTime.Parse(textValue);
            }
            catch (FormatException)
            {
                result = false;
            }

            return result;
        }


        public bool specialchar(string textValue)
        {
            /******************************************************************************************************/
            /*                                   validating alphabetic values                                     */
            /******************************************************************************************************/
            Regex ValidateValue2 = new Regex("^\\@+$");
            if (ValidateValue2.IsMatch(textValue) == true)
            {
                return true;

            }
            else
            {
                return false;
            }
        }

        public bool EmailId(string textValue)
        {
            /******************************************************************************************************/
            /*                                       validating email id                                          */
            /******************************************************************************************************/
            Regex ValidateValue3 = new Regex("^[0-9a-zA-Z]+\\@[0-9a-zA-Z]+\\.[a-zA-Z]+$");
            if (ValidateValue3.IsMatch(textValue) == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }



        public bool checkTerminalID(string textValue)
        {
            /******************************************************************************************************/
            /*                                       validating TerminalID                                        */
            /******************************************************************************************************/
            if ((textValue.ToString().IndexOf("-") > -1) || (textValue.ToString().IndexOf("_") > -1))
            {
                return true;
            }
            return false;
        }

        public bool specialCharacter(string textValue) //CHECK FOR SPECIAL CHARACTER LIKE ' AND "
        {

            if (textValue.ToString().IndexOf("'") > -1 || textValue.ToString().IndexOf('"') > -1)
            {
                return false;
            }

            return true;
        }

        public bool checkCurrency(string textValue) //CHECK FOR AMOUNT
        {
            if (textValue.ToString().IndexOf(".") > -1 || Numeric(textValue) == true)
            {
                return true;
            }
            return false;
        }

        public bool specialCharacters(string textValue) //CHECK FOR ONLY SPECIAL CHARACTER 
        {
            Regex ValidateValue = new Regex("^[0-9a-zA-Z]+$");
            if (ValidateValue.IsMatch(textValue) == true)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// ****************************************************************************************************
        ///                                 Done by Saranya B on 11Nov2008
        /// ****************************************************************************************************
        ///                             Validating the Texboxes using Regex
        /// ----------------------------------------------------------------------------------------------------

        public bool valAlphabetic(string textValue)
        {
            Regex ValidateValue2 = new Regex(@"^[a-zA-Z'.\s]{1,100}$");
            if (ValidateValue2.IsMatch(textValue) == true)
            {
                return true;

            }
            else
            {
                return false;
            }
        }


        public bool valAlphaNumeric(string textValue)
        {
            Regex ValidateValue2 = new Regex(@"^[0-9a-zA-Z'.\s]{1,500}$");
            //Regex ValidateValue2 = new Regex(@"^[0-9a-zA-Z'.\s]{1,100}$");
            if (ValidateValue2.IsMatch(textValue) == true)
            {
                return true;

            }
            else
            {
                return false;
            }
        }


        public bool valDoorNo(string textValue)
        {
            Regex ValidateValue2 = new Regex(@"^[-a-zA-Z0-9/.\s]{1,100}$");
            if (ValidateValue2.IsMatch(textValue) == true)
            {
                return true;

            }
            else
            {
                return false;
            }
        }


        public bool valStreet(string textValue)
        {
            Regex ValidateValue2 = new Regex(@"^[a-zA-Z',.\s]{1,100}$");
            if (ValidateValue2.IsMatch(textValue) == true)
            {
                return true;

            }
            else
            {
                return false;
            }
        }

        public bool valAddress(string textValue)
        {
            Regex ValidateValue2 = new Regex(@"^[-a-zA-Z',0-9/.\s]{1,100}$");
            if (ValidateValue2.IsMatch(textValue) == true)
            {
                return true;

            }
            else
            {
                return false;
            }
        }

        public bool valURL(string textValue)
        {
            Regex ValidateValue2 = new Regex(@"^[a-zA-Z]{1,100}$");
            if (ValidateValue2.IsMatch(textValue) == true)
            {
                return true;

            }
            else
            {
                return false;
            }
        }

        public bool checkQuotes(string textValue) //CHECK FOR SPECIAL CHARACTER LIKE ' AND "
        {

            if (textValue.ToString().IndexOf("'") > -1 || textValue.ToString().IndexOf('"') > -1)
            {
                return true;
            }

            return false;
        }

        public string ParseValues(string parseInput)
        {
            string parseOutput = "";
            parseOutput = parseInput.Trim().Replace("'", "''");        //'
            parseOutput = parseOutput.Trim().Replace("&", "&'||'");    //&
            parseOutput = parseOutput.Trim().Replace(".", ".'||'");    //.
            parseOutput = parseOutput.Trim().Replace("`", "`'||'");    //`
            parseOutput = parseOutput.Trim().Replace("-", "-'||'");    //-
            parseOutput = parseOutput.Trim().Replace("_", "_'||'");    //_
            parseOutput = parseOutput.Trim().Replace(",", ",'||'");    //,
            parseOutput = parseOutput.Trim().Replace("(", "('||'");    //(
            parseOutput = parseOutput.Trim().Replace(")", ")'||'");    //)
            parseOutput = parseOutput.Trim().Replace("/", "/'||'");    ///
            return parseOutput;
        }

        /// </summary>
        /// <param name="textValue"></param>
        /// <returns></returns>
        public bool valDecimal(string textValue)
        {
            Regex ValidateValue2 = new Regex(@"^\d+(\.\d{1,4})$");
            if (ValidateValue2.IsMatch(textValue) == true)
            {
                return true;

            }
            else
            {
                return false;
            }
        }
    }

    public class TripleDESalgorithm
    {
        public TripleDESalgorithm()
        {

        }
        public string EncryptText(string strText)
        {
            return Encrypt(strText, "&%#@?,:*");
        }
        public string DecryptText(string PasswordData)
        {
            return Decrypt(PasswordData, "&%#@?,:*");
        }
        private string Encrypt(string strText, string strEncrKey)
        {
            byte[] byKey = { };
            byte[] IV = { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x10, 0x11, 0x12, 0x13, 0x14, 0x15, 0x16 };

            try
            {
                byKey = System.Text.Encoding.UTF8.GetBytes(strEncrKey);
                DESCryptoServiceProvider des = new DESCryptoServiceProvider();
                byte[] inputByteArray = Encoding.UTF8.GetBytes(strText);
                MemoryStream ms = new MemoryStream();
                CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(byKey, IV), CryptoStreamMode.Write);
                cs.Write(inputByteArray, 0, inputByteArray.Length);
                cs.FlushFinalBlock();
                return Convert.ToBase64String(ms.ToArray());
            }
            catch
            {
                return "";
            }
        }
        private string Decrypt(string strText, string sDecrKey)
        {
            byte[] byKey = { };
            byte[] IV = { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x10, 0x11, 0x12, 0x13, 0x14, 0x15, 0x16 };
            byte[] inputByteArray;
            try
            {
                byKey = System.Text.Encoding.UTF8.GetBytes(sDecrKey);
                DESCryptoServiceProvider des = new DESCryptoServiceProvider();
                inputByteArray = Convert.FromBase64String(strText);
                MemoryStream ms = new MemoryStream();
                CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(byKey, IV), CryptoStreamMode.Write);
                cs.Write(inputByteArray, 0, inputByteArray.Length);
                cs.FlushFinalBlock();
                System.Text.Encoding encoding = System.Text.Encoding.UTF8;
                return encoding.GetString(ms.ToArray());
            }
            catch
            {
                return "";
            }
        }

    }
    public class BL_MasterPage : ActivityLog
    {
        string Query = string.Empty;
        public string GetMaxFileDate()
        {
            try
            {
                string FileDate = string.Empty;
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    FileDate = DAL.ReturnScalar("SELECT MAX(FDATE) FROM RECON_EXTRACTINFO WHERE FIN_ID = '" + HttpContext.Current.Session["FinID"].ToString() + "' AND EXTRACTDATE = (SELECT MAX(EXTRACTDATE) FROM RECON_EXTRACTINFO WHERE FIN_ID = '" + HttpContext.Current.Session["FinID"].ToString() + "')", CommandType.Text);
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    FileDate = DAL.ReturnScalar("SELECT MAX(FDATE) FROM RECON_EXTRACTINFO WHERE FIN_ID = '" + HttpContext.Current.Session["FinID"].ToString() + "' AND EXTRACTDATE = (SELECT MAX(EXTRACTDATE) FROM RECON_EXTRACTINFO WHERE FIN_ID = '" + HttpContext.Current.Session["FinID"].ToString() + "')", CommandType.Text);
                }
                return FileDate;
            }
            catch (Exception Ex)
            {
                Write("BL_MasterPage->GetMaxFileDate()->" + Ex.Message);
                return "";
            }
        }
        public void UpdateLogOut()
        {
            try
            {
                string[] Query = new string[2];
                Query[0] = "UPDATE RECON_USER_LOG_INFORMATION SET USER_LOGOUT_TIME=CURRENT_TIMESTAMP,USER_LOGINSTATUS=0 WHERE USER_ID='" + HttpContext.Current.Session["UserId"].ToString() + "' and USER_LOGINSTATUS=1";
                Query[1] = "update RECON_USER_INFORMATION set user_loginstatus=0 where USER_ID='" + HttpContext.Current.Session["UserId"].ToString() + "' and user_loginstatus=1";

                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ExecuteDML(Query[0], CommandType.Text);
                    DAL.ExecuteDML(Query[1], CommandType.Text);
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ExecuteDML(Query[0], CommandType.Text);
                    DAL.ExecuteDML(Query[1], CommandType.Text);
                }

            }
            catch (Exception Ex)
            {
                Write("BL_MasterPage->UpdateLogOut()->" + Ex.Message);
            }
        }
        //Added by Sasi : on 27.01.2015
        public void BindFinancialUser(DropDownList ddl, string UserId, string PageName)
        {

            DataTable dt = new DataTable();
            try
            {
                string Query = string.Empty;
                ddl.Items.Clear();
                Query = "SELECT B.FIN_ID,B.FIN_NAME FROM RECON_USER_FIN A INNER JOIN RECON_FINANCIAL B  ON A.FIN_ID=B.FIN_ID WHERE A.USER_ID='" + UserId + "'";
                Write("BindFinancialUser : " + Query);
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                ddl.DataSource = dt;
                ddl.DataTextField = "FIN_NAME";
                ddl.DataValueField = "FIN_ID";
                ddl.DataBind();
                ddl.Items.Insert(0, "--Select--");

            }
            catch (Exception ex)
            {
                Write("BindFinancialUser" + ex.Message.ToString());
                ex.Message.ToString();
            }
        }
        public DataTable BindUserMenuMode(string userGroup, string MenuId)
        {

            DataTable dt = new DataTable();
            try
            {

                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Query = string.Empty;
                    Query = "SELECT A.USER_MODE,B.IS_SUPER_ADMIN FROM RECON_GROUP_PRIVILEGE_INFO A INNER JOIN RECON_GROUP_INFORMATION B ON A.GROUP_ID=B.GROUP_ID WHERE A.GROUP_ID='" + userGroup + "' AND A.MENU_ID='" + MenuId + "'";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                //added by 
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Query = string.Empty;
                    Query = "SELECT A.USER_MODE,B.IS_SUPER_ADMIN FROM RECON_GROUP_PRIVILEGE_INFO A INNER JOIN RECON_GROUP_INFORMATION B ON A.GROUP_ID=B.GROUP_ID WHERE A.GROUP_ID='" + userGroup + "' AND A.MENU_ID='" + MenuId + "'";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }

            }
            catch (Exception ex)
            {
                Write("BindUserMenuMode" + ex.Message.ToString());
                ex.Message.ToString();
            }
            return dt;
        }
        public DataTable FindGroupMode(string userGroup)
        {
            DataTable dt = new DataTable();
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Query = string.Empty;
                    Query = "SELECT DISTINCT B.IS_SUPER_ADMIN FROM RECON_GROUP_PRIVILEGE_INFO A INNER JOIN RECON_GROUP_INFORMATION B ON A.GROUP_ID=B.GROUP_ID WHERE A.GROUP_ID='" + userGroup + "'";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    Write("Find Group Mode : " + Query);
                }
                if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Query = string.Empty;
                    Query = "SELECT DISTINCT B.IS_SUPER_ADMIN FROM RECON_GROUP_PRIVILEGE_INFO A INNER JOIN RECON_GROUP_INFORMATION B ON A.GROUP_ID=B.GROUP_ID WHERE A.GROUP_ID='" + userGroup + "'";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    Write("Find Group Mode : " + Query);
                }
            }
            catch (Exception ex)
            {
                Write("FindGroupMode" + ex.Message.ToString());
                ex.Message.ToString();
            }
            return dt;
        }
        public DataTable BindUserMode(string userGroup)
        {
            DataTable dt = new DataTable();
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    Write("SELECT A.USER_MODE,B.IS_SUPER_ADMIN FROM RECON_GROUP_PRIVILEGE_INFO A INNER JOIN RECON_GROUP_INFORMATION B ON A.GROUP_ID=B.GROUP_ID WHERE A.GROUP_ID='" + userGroup + "'");
                    DAL.ReturnDataTable("SELECT A.USER_MODE,B.IS_SUPER_ADMIN FROM RECON_GROUP_PRIVILEGE_INFO A INNER JOIN RECON_GROUP_INFORMATION B ON A.GROUP_ID=B.GROUP_ID WHERE A.GROUP_ID='" + userGroup + "'", CommandType.Text, dt);
                    Write("SELECT A.USER_MODE,B.IS_SUPER_ADMIN FROM RECON_GROUP_PRIVILEGE_INFO A INNER JOIN RECON_GROUP_INFORMATION B ON A.GROUP_ID=B.GROUP_ID WHERE A.GROUP_ID='" + userGroup + "'");
                }
            }
            catch (Exception ex)
            {
                Write("BindUserMode" + ex.Message.ToString());
                ex.Message.ToString();
            }
            return dt;
        }
        public void UpdateMenuTable(string Type)
        {
            try
            {
                string Qry = "";
                int RowCount = 0;
                if (Type == "M" || Type == "D")
                {
                    Qry = "UPDATE RECON_MENU_INFORMATION SET MENU_STATUS='D' WHERE MENU_ID=207";
                }
                if (Type == "C")
                {
                    Qry = "UPDATE RECON_MENU_INFORMATION SET MENU_STATUS='D' WHERE MENU_ID IN(63,64,65)";
                }
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL OraDAL = new OracleDAL(HttpContext.Current.Session);
                    OraDAL.ExecuteDML(Qry.ToString(), CommandType.Text);
                    if (Qry != "")
                        RowCount = OraDAL.ExecuteDML(Qry.ToString(), CommandType.Text);
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    SqlDAL SQLDAL = new SqlDAL(HttpContext.Current.Session);
                    SQLDAL.ExecuteDML(Qry.ToString(), CommandType.Text);
                    if (Qry != "")
                        RowCount = SQLDAL.ExecuteDML(Qry.ToString(), CommandType.Text);
                }
            }
            catch (Exception ex)
            {
                Write("UpdateMenuTable" + ex.Message.ToString());
                ex.Message.ToString();
            }
        }
        public static void Validate(Page page, HiddenField forgeryToken)
        {
            if (!page.IsPostBack)
            {
                Guid antiforgeryToken = Guid.NewGuid();
                page.Session["AntiforgeryToken"] = antiforgeryToken;
                forgeryToken.Value = antiforgeryToken.ToString();
            }
            else
            {
                Guid stored = (Guid)page.Session["AntiforgeryToken"];
                Guid sent = new Guid(forgeryToken.Value);
                if (sent != stored)
                {
                    // you can throw an exception, in my case I'm just logging the user out
                    page.Session.Abandon();
                    page.Response.Redirect("~/Default.aspx");
                }
            }
        }


        public string GetSessionID()
        {
            try
            {
                string Session_Val = string.Empty;
                string sql = string.Empty;
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    Session_Val = DAL.ReturnScalar("SELECT SESSION_ID  FROM recon_user_information WHERE UPPER(USER_NAME) = '" + HttpContext.Current.Session["UserName"].ToString().Trim().ToUpper() + "' and USER_LOGINSTATUS = 0", CommandType.Text);
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    Session_Val = DAL.ReturnScalar("SELECT SESSION_ID FROM recon_user_information WHERE UPPER(USER_NAME) = '" + HttpContext.Current.Session["UserName"].ToString().Trim().ToUpper() + "' and USER_LOGINSTATUS = 0", CommandType.Text);
                }
                return Session_Val;
            }
            catch (Exception Ex)
            {
                Write("BL_MasterPage->GetMaxFileDate()->" + Ex.Message);
                return "";
            }
        }

        public string GetCurrTabID()
        {
            try
            {
                string Session_Val = string.Empty;
                string sql = string.Empty;
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    Session_Val = DAL.ReturnScalar("SELECT CURR_TAB_ID  FROM recon_user_information WHERE UPPER(USER_NAME) = '" + HttpContext.Current.Session["UserName"].ToString().Trim().ToUpper() + "' and USER_LOGINSTATUS = 0", CommandType.Text);
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    Session_Val = DAL.ReturnScalar("SELECT CURR_TAB_ID FROM recon_user_information WHERE UPPER(USER_NAME) = '" + HttpContext.Current.Session["UserName"].ToString().Trim().ToUpper() + "' and USER_LOGINSTATUS = 0", CommandType.Text);
                }
                return Session_Val;
            }
            catch (Exception Ex)
            {
                Write("BL_MasterPage->GetCurrTabID()->" + Ex.Message);
                return "";
            }
        }
    }
}