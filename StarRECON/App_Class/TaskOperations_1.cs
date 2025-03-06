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
using System.IO;
using ReconDAL;
using System.Collections.Generic;
using System.Xml;
using Recon_Common;
using System.Data.SqlClient;
using System.Text;
using System.Net.Sockets;
using System.Diagnostics;
using System.Web.Mail;
using System.Net.Mail;
using System.Net.Mime;
using System.Collections;
using Microsoft.VisualBasic;
using System.Globalization;
using System.Data.OracleClient;
using BIM_ISO8583;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.SessionState;
using Tamir;
using Tamir.SharpSsh;
using Tamir.SharpSsh.jsch;
using Tamir.Streams;
using MessagingStandards.Entities.SWIFT;
using MessagingStandards.SWIFT;

namespace Recon_TaskOperations
{
    public class BL_Task_EJRenaming : ActivityLog
    {
        string Query = string.Empty;
        DataTable dt = new DataTable();
        string PId = string.Empty;
        string ATMID = string.Empty;
        string ATMLoc = string.Empty;
        public bool RenamingProcess(string SourcePath, string ScrenName)
        {
            try
            {
                string FilePath = HttpContext.Current.Server.MapPath(@"Files\Extraction\Files\");
                string Query = string.Empty;
                DataTable dt = new DataTable();

                if (Directory.Exists(SourcePath))
                {
                    Query = "SELECT TERMINAL_NAME,TERMINAL_ID FROM RECON_CONFIG_TERMINAL";
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    if (dt.Rows.Count > 0)
                    {

                        foreach (DataRow dr in dt.Rows)
                        {
                            string PId = dr["TERMINAL_NAME"].ToString();
                            string ATMID = dr["TERMINAL_ID"].ToString();
                            if (Directory.Exists(SourcePath + "\\" + PId))
                            {
                                string[] files = System.IO.Directory.GetFiles(SourcePath + "\\" + PId, "*.jrn_OK", System.IO.SearchOption.TopDirectoryOnly);
                                if (files.Length > 0)
                                {
                                    //File.Copy(Path + "\\" + txtDate.Text + ".jrn_OK", txtOutfilePath.Text + "\\" + ATMIdListSplit[loopCnt] + TxtOutFileDate.Text + ".TXT");
                                    if (files[0].Contains("ej"))
                                    {
                                        if (File.Exists(FilePath + "\\" + Path.GetFileNameWithoutExtension(files[0]).Replace("ej", ATMID).ToString() + ".TXT"))
                                        {
                                            File.Delete(FilePath + "\\" + Path.GetFileNameWithoutExtension(files[0]).Replace("ej", ATMID).ToString() + ".TXT");
                                            File.Copy(files[0], FilePath + "\\" + Path.GetFileNameWithoutExtension(files[0]).Replace("ej", ATMID).ToString() + ".TXT");
                                        }
                                        else
                                        { File.Copy(files[0], FilePath + "\\" + Path.GetFileNameWithoutExtension(files[0]).Replace("ej", ATMID).ToString() + ".TXT"); }
                                    }
                                    else
                                    {
                                        if (File.Exists(FilePath + "\\" + ATMID + Path.GetFileNameWithoutExtension(files[0]) + ".TXT"))
                                        {
                                            File.Delete(FilePath + "\\" + ATMID + Path.GetFileNameWithoutExtension(files[0]) + ".TXT");
                                            File.Copy(files[0], FilePath + "\\" + ATMID + Path.GetFileNameWithoutExtension(files[0]) + ".TXT");
                                        }
                                        else
                                        { File.Copy(files[0], FilePath + "\\" + ATMID + Path.GetFileNameWithoutExtension(files[0]) + ".TXT"); }
                                    }
                                }
                                else
                                {
                                    Query = "DELETE FROM RECON_ATMEJ_MISSING_DETAIL WHERE DATE='" + FormatDate("ddMMyyyy", SourcePath.Split(Path.DirectorySeparatorChar).Last(), "dd-MM-yyyy") + "' AND TERMINAL_ID='" + ATMID + "'";
                                    DAL.ExecuteDML(Query, CommandType.Text);
                                    Query = "INSERT INTO RECON_ATMEJ_MISSING_DETAIL (DATE,TERMINAL_ID,PARENT_ID) VALUES('" + FormatDate("ddMMyyyy", SourcePath.Split(Path.DirectorySeparatorChar).Last(), "dd-MMM-yy") + "','" + ATMID + "','" + PId + "')";
                                    DAL.ExecuteDML(Query, CommandType.Text);
                                    Write("Not available PID & ATM ID :" + PId + "---" + ATMID);
                                }
                            }
                            else
                            {
                                Write("Path is not available PID & ATM ID :" + SourcePath + "\\" + PId + "---" + PId + "---" + ATMID);
                            }
                        }
                    }
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Write("Exception : EJ RenamingProcess" + ex.ToString());
                return false;
            }



        }
        public bool SFTPProcess(string Date, string ScrenName)
        {
            try
            {
                PCIDSS.PCIDSS PCI = new PCIDSS.PCIDSS();
                DataTable dtSFTP = new DataTable();
                DataTable dt = new DataTable();
                string SourcePath = string.Empty;
                string DestPath = string.Empty;
                string SrcIpaddress = string.Empty;
                string SrcUserName = string.Empty;
                string SrcPassword = string.Empty;
                string TerminalMake = string.Empty;
                string ListofATM = string.Empty;
                string DesKey = string.Empty;
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    Query = "SELECT PCI_ENCRYPT_KEY FROM RECON_CONFIG_PCI WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "'";
                    DesKey = DAL.ReturnScalar(Query, CommandType.Text);
                    Query = "SELECT SRC_IPADDRESS,SRC_USERNAME,SRC_PASSWORD,SOURCE_PATH,DESTNATION_PATH FROM RECON_LOOKUP_SFTP WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' AND STATUS_FLAG='Y'";
                    DAL.ReturnDataTable(Query, CommandType.Text, dtSFTP);
                    if (dtSFTP.Rows.Count > 0)
                    {
                        foreach (DataRow drSFTP in dtSFTP.Rows)
                        {
                            SrcIpaddress = drSFTP["SRC_IPADDRESS"].ToString();
                            SrcUserName = drSFTP["SRC_USERNAME"].ToString();
                            SrcPassword = drSFTP["SRC_PASSWORD"].ToString();
                            SourcePath = drSFTP["SOURCE_PATH"].ToString();
                            DestPath = drSFTP["DESTNATION_PATH"].ToString();
                        }
                    }
                    Query = "SELECT TERMINAL_NAME,TERMINAL_ID,TERMINAL_MAKE,TERMINAL_LOC FROM RECON_CONFIG_TERMINAL WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "'";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);

                    string Qry = "DECLARE @ATMlist VARCHAR(max)";
                    Qry = Qry + " SELECT @ATMlist = COALESCE(@ATMlist + ', ', '') + CONVERT(VARCHAR(10),TERMINAL_NAME)  FROM RECON_CONFIG_TERMINAL WHERE DELETE_STATUS IS NULL";
                    Qry = Qry + " SELECT @ATMlist";
                    ListofATM = DAL.ReturnScalar(Qry, CommandType.Text);
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    Query = "SELECT PCI_ENCRYPT_KEY FROM RECON_CONFIG_PCI WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "'";
                    DesKey = DAL.ReturnScalar(Query, CommandType.Text);
                    Query = "SELECT SRC_IPADDRESS,SRC_USERNAME,SRC_PASSWORD,SOURCE_PATH,DESTNATION_PATH FROM RECON_LOOKUP_SFTP WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' AND STATUS_FLAG='Y'";
                    DAL.ReturnDataTable(Query, CommandType.Text, dtSFTP);
                    if (dtSFTP.Rows.Count > 0)
                    {
                        foreach (DataRow drSFTP in dtSFTP.Rows)
                        {
                            SrcIpaddress = drSFTP["SRC_IPADDRESS"].ToString();
                            SrcUserName = drSFTP["SRC_USERNAME"].ToString();
                            SrcPassword = drSFTP["SRC_PASSWORD"].ToString();
                            SourcePath = drSFTP["SOURCE_PATH"].ToString();
                            DestPath = drSFTP["DESTNATION_PATH"].ToString();
                        }
                    }
                    Query = "SELECT TERMINAL_NAME,TERMINAL_ID,TERMINAL_MAKE,TERMINAL_LOC FROM RECON_CONFIG_TERMINAL WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "'";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);

                    string Qry = "DECLARE @ATMlist VARCHAR(max)";
                    Qry = Qry + " SELECT @ATMlist = COALESCE(@ATMlist + ', ', '') + CONVERT(VARCHAR(10),TERMINAL_NAME)  FROM RECON_CONFIG_TERMINAL WHERE DELETE_STATUS IS NULL";
                    Qry = Qry + " SELECT @ATMlist";
                    ListofATM = DAL.ReturnScalar(Qry, CommandType.Text);
                }
                Write("SFTP Details : SrcIpaddress : " + SrcIpaddress + ", SrcUserName : " + SrcUserName + ", SrcPassword : " + SrcPassword + ", SourcePath : " + SourcePath + ", DestPath : " + DestPath);
                Sftp dd = new Sftp(SrcIpaddress, SrcUserName, PCI.DecryptTripleDES(SrcPassword, DesKey));
                dd.Connect();
                try
                {
                    Write("StarRECON connected with SFTP remote Server");
                    try
                    {
                        Write("Checking Source Path PID is configured in StarRECON");
                        Write("Source Path : " + @SourcePath);
                        ArrayList fileArray = dd.GetFileList(@SourcePath);
                        Write("Array list count " + fileArray.Count);
                        for (int i = 0; i < fileArray.Count; i++)
                        {
                            string item = fileArray[i] as string;
                            if (ListofATM.Contains(item) == false)
                            {
                                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                Query = "DELETE FROM RECON_ATMEJ_MISSING_DETAIL WHERE DATE='" + Date + "' AND PARENT_ID='" + item + "'";
                                DAL.ExecuteDML(Query, CommandType.Text);
                                Query = "INSERT INTO RECON_ATMEJ_MISSING_DETAIL (DATE,TERMINAL_ID,PARENT_ID,TERMINAL_LOC) VALUES('" + Date + "','NO RECORD','" + item + "','NOT CONFIGURED IN STARRECON')";
                                DAL.ExecuteDML(Query, CommandType.Text);
                                Write("Available PID and ATM ID is not configured : PID IS :" + item + " Path Location :" + item);
                            }
                        }
                        Write("Source Path PID Configuration Checking is completed");
                    }
                    catch (Exception ex)
                    {
                        Write("Error in PID Configuration Checking in Source Location " + ex.ToString());
                    }

                    if (dt.Rows.Count > 0)
                    {
                        if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                        {
                            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                            foreach (DataRow dr in dt.Rows)
                            {
                                PId = dr["TERMINAL_NAME"].ToString();
                                ATMID = dr["TERMINAL_ID"].ToString();
                                ATMLoc = dr["TERMINAL_LOC"].ToString();
                                TerminalMake = dr["TERMINAL_MAKE"].ToString().Trim();
                                Query = "DELETE FROM RECON_ATMEJ_MISSING_DETAIL WHERE DATE='" + Date + "' AND TERMINAL_ID='" + ATMID + "'";
                                DAL.ExecuteDML(Query, CommandType.Text);
                                if (dd.Connected)
                                {
                                    try
                                    {
                                        if (TerminalMake == "HITACHI")
                                        {
                                            Write("Terminal Details(HITACHI ATM)   : PID : " + PId + " Terminal ID " + ATMID + "Terminal Make : " + TerminalMake);
                                            if (File.Exists(@DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT"))
                                            {

                                                Write("File Exists : " + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                File.Delete(@DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                Write("Source Path : " + @SourcePath + "/" + PId + "/" + "ej" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".log_OK" + "  Destination Path : " + @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                dd.Get(@SourcePath + "/" + PId + "/" + "ej" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".log_OK", @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                Write("File Copied Successfully : " + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                            }
                                            else
                                            {
                                                Write("Source Path : " + @SourcePath + "/" + PId + "/" + "ej" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".log_OK" + "  Destination Path : " + @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                dd.Get(@SourcePath + "/" + PId + "/" + "ej" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".log_OK", @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                Write("File Copied Successfully : " + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                            }
                                        }
                                        else if (TerminalMake != "NCR")
                                        {
                                            Write("Terminal Details(NOT NCR ATM)  : PID : " + PId + " Terminal ID " + ATMID + "Terminal Make : " + TerminalMake);
                                            if (File.Exists(@DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT"))
                                            {
                                                Write("File Exists : " + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                File.Delete(@DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                Write("Source Path : " + @SourcePath + "/" + PId + "/" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".jrn_OK" + "Destination Path : " + @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                dd.Get(@SourcePath + "/" + PId + "/" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".jrn_OK", @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                Write("File Copied Successfully : " + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                            }
                                            else
                                            {
                                                Write("Source Path : " + @SourcePath + "/" + PId + "/" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".jrn_OK" + " Destination Path : " + @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                dd.Get(@SourcePath + "/" + PId + "/" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".jrn_OK", @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                Write("File Copied Successfully : " + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                            }
                                        }
                                        else
                                        {
                                            Write("Terminal Details(NCR ATM)   : PID : " + PId + " Terminal ID " + ATMID + "Terminal Make : " + TerminalMake);
                                            if (File.Exists(@DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT"))
                                            {

                                                Write("File Exists : " + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                File.Delete(@DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                Write("Source Path : " + @SourcePath + "/" + PId + "/" + "ej" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".log_OK" + "  Destination Path : " + @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                dd.Get(@SourcePath + "/" + PId + "/" + "ej" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".log_OK", @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                Write("File Copied Successfully : " + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                            }
                                            else
                                            {
                                                Write("Source Path : " + @SourcePath + "/" + PId + "/" + "ej" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".log_OK" + "  Destination Path : " + @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                dd.Get(@SourcePath + "/" + PId + "/" + "ej" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".log_OK", @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                Write("File Copied Successfully : " + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                            }

                                        }
                                    }
                                    catch (Exception Ex)
                                    {
                                        Write("Exception SFTP : " + Ex.ToString());
                                        Write("Exception Source Path : " + @SourcePath + "/" + PId + "/" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".jrn_OK");
                                        Write("Exception Destination Path : " + @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                        //SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                        Query = "DELETE FROM RECON_ATMEJ_MISSING_DETAIL WHERE DATE='" + Date + "' AND TERMINAL_ID='" + ATMID + "'";
                                        DAL.ExecuteDML(Query, CommandType.Text);
                                        Query = "INSERT INTO RECON_ATMEJ_MISSING_DETAIL (DATE,TERMINAL_ID,PARENT_ID,TERMINAL_LOC) VALUES('" + Date + "','" + ATMID + "','" + PId + "','" + ATMLoc + "')";
                                        DAL.ExecuteDML(Query, CommandType.Text);
                                        Write("Not available PID & ATM ID :" + PId + "---" + ATMID + "---" + ATMLoc);
                                        continue;
                                    }
                                }
                                else
                                {
                                    Write("StarRECON SFTP remote Server is refused the connection");
                                    return false;
                                }
                            }
                        }
                        else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                        {
                            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                            foreach (DataRow dr in dt.Rows)
                            {
                                PId = dr["TERMINAL_NAME"].ToString();
                                ATMID = dr["TERMINAL_ID"].ToString();
                                ATMLoc = dr["TERMINAL_LOC"].ToString();
                                TerminalMake = dr["TERMINAL_MAKE"].ToString().Trim();
                                Query = "DELETE FROM RECON_ATMEJ_MISSING_DETAIL WHERE DATE='" + Date + "' AND TERMINAL_ID='" + ATMID + "'";
                                DAL.ExecuteDML(Query, CommandType.Text);
                                if (dd.Connected)
                                {
                                    try
                                    {
                                        if (TerminalMake == "HITACHI")
                                        {
                                            Write("Terminal Details(HITACHI ATM)   : PID : " + PId + " Terminal ID " + ATMID + "Terminal Make : " + TerminalMake);
                                            if (File.Exists(@DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT"))
                                            {

                                                Write("File Exists : " + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                File.Delete(@DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                Write("Source Path : " + @SourcePath + "/" + PId + "/" + "ej" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".log_OK" + "  Destination Path : " + @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                dd.Get(@SourcePath + "/" + PId + "/" + "ej" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".log_OK", @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                Write("File Copied Successfully : " + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                            }
                                            else
                                            {
                                                Write("Source Path : " + @SourcePath + "/" + PId + "/" + "ej" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".log_OK" + "  Destination Path : " + @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                dd.Get(@SourcePath + "/" + PId + "/" + "ej" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".log_OK", @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                Write("File Copied Successfully : " + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                            }
                                        }
                                        else if (TerminalMake != "NCR")
                                        {
                                            Write("Terminal Details(NOT NCR ATM)  : PID : " + PId + " Terminal ID " + ATMID + "Terminal Make : " + TerminalMake);
                                            if (File.Exists(@DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT"))
                                            {
                                                Write("File Exists : " + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                File.Delete(@DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                Write("Source Path : " + @SourcePath + "/" + PId + "/" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".jrn_OK" + "Destination Path : " + @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                dd.Get(@SourcePath + "/" + PId + "/" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".jrn_OK", @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                Write("File Copied Successfully : " + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                            }
                                            else
                                            {
                                                Write("Source Path : " + @SourcePath + "/" + PId + "/" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".jrn_OK" + " Destination Path : " + @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                dd.Get(@SourcePath + "/" + PId + "/" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".jrn_OK", @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                Write("File Copied Successfully : " + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                            }
                                        }
                                        else
                                        {
                                            Write("Terminal Details(NCR ATM)   : PID : " + PId + " Terminal ID " + ATMID + "Terminal Make : " + TerminalMake);
                                            if (File.Exists(@DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT"))
                                            {

                                                Write("File Exists : " + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                File.Delete(@DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                Write("Source Path : " + @SourcePath + "/" + PId + "/" + "ej" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".log_OK" + "  Destination Path : " + @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                dd.Get(@SourcePath + "/" + PId + "/" + "ej" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".log_OK", @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                Write("File Copied Successfully : " + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                            }
                                            else
                                            {
                                                Write("Source Path : " + @SourcePath + "/" + PId + "/" + "ej" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".log_OK" + "  Destination Path : " + @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                dd.Get(@SourcePath + "/" + PId + "/" + "ej" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".log_OK", @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                                Write("File Copied Successfully : " + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                            }

                                        }
                                    }
                                    catch (Exception Ex)
                                    {
                                        Write("Exception SFTP : " + Ex.ToString());
                                        Write("Exception Source Path : " + @SourcePath + "/" + PId + "/" + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".jrn_OK");
                                        Write("Exception Destination Path : " + @DestPath + "\\" + ATMID + FormatDate("dd-mmm-yy", Date, "yyyyMMdd") + ".TXT");
                                        //SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                        Query = "DELETE FROM RECON_ATMEJ_MISSING_DETAIL WHERE DATE='" + Date + "' AND TERMINAL_ID='" + ATMID + "'";
                                        DAL.ExecuteDML(Query, CommandType.Text);
                                        Query = "INSERT INTO RECON_ATMEJ_MISSING_DETAIL (DATE,TERMINAL_ID,PARENT_ID,TERMINAL_LOC) VALUES('" + Date + "','" + ATMID + "','" + PId + "','" + ATMLoc + "')";
                                        DAL.ExecuteDML(Query, CommandType.Text);
                                        Write("Not available PID & ATM ID :" + PId + "---" + ATMID + "---" + ATMLoc);
                                        continue;
                                    }
                                }
                                else
                                {
                                    Write("StarRECON SFTP remote Server is refused the connection");
                                    return false;
                                }
                            }
                        }
                    }
                    return true;
                }
                catch (Exception ex)
                {
                    Write("Exception : File Transfer error :" + ex.ToString());
                    return false;
                }

            }
            catch (Exception ex)
            {
                Write("Exception : StarRECON SFTP remote Server is not Connected" + ex.ToString());
                return false;
            }

        }
        public string ManipulateSFTPConfiguration(string IP, string UserName, string Password, string FilePath, string StarRECONPath, string Status, string Remarks, string Flag)
        {
            PCIDSS.PCIDSS Pci = new PCIDSS.PCIDSS();
            string Msg = string.Empty;
            string Query = string.Empty;
            string DesKey = string.Empty;

            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);

                    Query = "SELECT PCI_ENCRYPT_KEY FROM RECON_CONFIG_PCI WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "'";
                    DesKey = DAL.ReturnScalar(Query, CommandType.Text);
                    if (Flag == "Insert")
                    {
                        Query = "INSERT INTO RECON_LOOKUP_SFTP (FIN_ID,SRC_IPADDRESS,SRC_USERNAME,SRC_PASSWORD,SOURCE_PATH,DESTNATION_PATH,STATUS_FLAG,REMARKS)VALUES('" + HttpContext.Current.Session["FinId"].ToString() + "','" + IP + "','" + UserName + "','" + Pci.EncryptTripleDES(Password, DesKey) + "','" + FilePath + "','" + StarRECONPath + "','" + Status + "','" + Remarks + "')";
                        DAL.ExecuteDML(Query, CommandType.Text);
                        Msg = "SFTP Details Saved Successfully!!!";
                        Write("SFTP Details Saved Successfully!!!");
                    }
                    else if (Flag == "Update")
                    {
                        Query = "TRUNCATE TABLE RECON_LOOKUP_SFTP";
                        DAL.ExecuteDML(Query, CommandType.Text);
                        Query = "INSERT INTO RECON_LOOKUP_SFTP (FIN_ID,SRC_IPADDRESS,SRC_USERNAME,SRC_PASSWORD,SOURCE_PATH,DESTNATION_PATH,STATUS_FLAG,REMARKS)VALUES('" + HttpContext.Current.Session["FinId"].ToString() + "','" + IP + "','" + UserName + "','" + Pci.EncryptTripleDES(Password, DesKey) + "','" + FilePath + "','" + StarRECONPath + "','" + Status + "','" + Remarks + "')";
                        DAL.ExecuteDML(Query, CommandType.Text);
                        Msg = "SFTP Details Updated Successfully!!!";
                        Write("SFTP Details Updated Successfully!!!");
                    }
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);

                    Query = "SELECT PCI_ENCRYPT_KEY FROM RECON_CONFIG_PCI WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "'";
                    DesKey = DAL.ReturnScalar(Query, CommandType.Text);
                    if (Flag == "Insert")
                    {
                        Query = "INSERT INTO RECON_LOOKUP_SFTP (FIN_ID,SRC_IPADDRESS,SRC_USERNAME,SRC_PASSWORD,SOURCE_PATH,DESTNATION_PATH,STATUS_FLAG,REMARKS)VALUES('" + HttpContext.Current.Session["FinId"].ToString() + "','" + IP + "','" + UserName + "','" + Pci.EncryptTripleDES(Password, DesKey) + "','" + FilePath + "','" + StarRECONPath + "','" + Status + "','" + Remarks + "')";
                        DAL.ExecuteDML(Query, CommandType.Text);
                        Msg = "SFTP Details Saved Successfully!!!";
                        Write("SFTP Details Saved Successfully!!!");
                    }
                    else if (Flag == "Update")
                    {
                        Query = "TRUNCATE TABLE RECON_LOOKUP_SFTP";
                        DAL.ExecuteDML(Query, CommandType.Text);
                        Query = "INSERT INTO RECON_LOOKUP_SFTP (FIN_ID,SRC_IPADDRESS,SRC_USERNAME,SRC_PASSWORD,SOURCE_PATH,DESTNATION_PATH,STATUS_FLAG,REMARKS)VALUES('" + HttpContext.Current.Session["FinId"].ToString() + "','" + IP + "','" + UserName + "','" + Pci.EncryptTripleDES(Password, DesKey) + "','" + FilePath + "','" + StarRECONPath + "','" + Status + "','" + Remarks + "')";
                        DAL.ExecuteDML(Query, CommandType.Text);
                        Msg = "SFTP Details Updated Successfully!!!";
                        Write("SFTP Details Updated Successfully!!!");
                    }
                }
            }
            catch (Exception ex)
            {
                Write("Exception in SFTP Configuration");
                return "Exception in SFTP Configuration" + ex.ToString();
            }

            return Msg;
        }
        public DataTable GetSFTPDetails()
        {
            DataTable DT = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "select FIN_ID,SRC_IPADDRESS,SRC_USERNAME,SOURCE_PATH,DESTNATION_PATH,STATUS_FLAG,REMARKS from RECON_LOOKUP_SFTP WHERE STATUS_FLAG='Y' AND  FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, DT);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "select FIN_ID,SRC_IPADDRESS,SRC_USERNAME,SOURCE_PATH,DESTNATION_PATH,STATUS_FLAG,REMARKS from RECON_LOOKUP_SFTP WHERE STATUS_FLAG='Y' AND  FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, DT);
            }
            return DT;
        }
    }
    public class BL_Task_Extract_Upload : ActivityLog
    {

        private string Qry;
        private string ExtractFilePath;
        private string UploadFilePath;
        private string UploadProcessedFilePath;
        public BL_Task_Extract_Upload()
        {
            Qry = string.Empty;
            ExtractFilePath = HttpContext.Current.Server.MapPath(@"Files\Extraction\Files\");
            UploadFilePath = HttpContext.Current.Server.MapPath(@"Files\Upload\Files\");
            UploadProcessedFilePath = HttpContext.Current.Server.MapPath(@"Files\Upload\ProcessedFiles\");
        }
        public string Decryption(string FilePath, string FileName)
        {
            EBCDICTOASCII.EBCDICTOASCII EPCDASCII = new EBCDICTOASCII.EBCDICTOASCII();
            string Msg = string.Empty;
            string FileDecript = string.Empty;
            string ATMFILE = string.Empty;
            string POSFILE = string.Empty;

            FileDecript = "ClearFile.txt";
            ATMFILE = FileName.Replace(".P", "ATM").ToString();
            POSFILE = FileName.Replace(".P", "POS").ToString();
            Write("Calling EBCDICTOASCII dll for converting file EBCDICTOASCII process is started!!!!");
            EPCDASCII.TranslateFile(FilePath + FileName, FilePath + FileDecript);
            File.Delete(FilePath + FileName);
            //   FileInfo Rename = new FileInfo(FilePath + FileDecript);
            //  if (Rename.Exists)
            //  {
            //   Rename.MoveTo(FilePath + FileName);

            StreamReader file = new StreamReader(FilePath + FileDecript);

            string recordLine = string.Empty;
            string AtmTXN = string.Empty;
            string POSTXN = string.Empty;

            while (!file.EndOfStream)
            {
                if (((recordLine = file.ReadLine()).Trim() != string.Empty))
                {
                    if (recordLine.Substring(235, 4) == "6011")
                    {
                        StreamWriter swExtractFile;
                        if (File.Exists(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\Extraction\\Files\\" + ATMFILE))
                        {
                            swExtractFile = File.AppendText(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\Extraction\\Files\\" + ATMFILE);
                        }
                        else
                        {
                            swExtractFile = File.CreateText(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\Extraction\\Files\\" + ATMFILE);
                        }
                        swExtractFile.WriteLine(recordLine);
                        swExtractFile.Close();
                    }
                    else
                    {
                        StreamWriter swExtractFile;
                        if (File.Exists(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\Extraction\\Files\\" + POSFILE))
                        {
                            swExtractFile = File.AppendText(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\Extraction\\Files\\" + POSFILE);
                        }
                        else
                        {
                            swExtractFile = File.CreateText(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\Extraction\\Files\\" + POSFILE);
                        }
                        swExtractFile.WriteLine(recordLine);
                        swExtractFile.Close();
                    }
                }
            }

            file.Dispose();
            file.Close();

            File.Delete(FilePath + FileDecript);
            Write("Calling EBCDICTOASCII dll for converting file EBCDICTOASCII process is Completed!!!!");
            return "Decryption completed successfully";

            // }


        }
        //+++++++++++++++++++++++++++++++++++++++++++++IPM File Parcing Added by Sasi on 19-AUG-15+++++++++++++++++++++++//
        public string OpenFile(string SrcFilePathName, string DestFilePathName)
        {
            try
            {
                byte[] bytes = System.IO.File.ReadAllBytes(SrcFilePathName);
                string hex = BitConverter.ToString(bytes).Replace("-40-40", "").Replace("-", "").ToString();
                //  IPMFileParser(hex.ToString());
                IPMFileParser(hex.ToString(), DestFilePathName);
                return "SUCCESS";
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }
        public Boolean IPMFileParser(string StrPharse, string DestFilePathName)
        {
            try
            {
                string MsgType = string.Empty;
                string PrimarySecodaryBitmap = string.Empty;
                string TxnRecord = string.Empty;
                string RecordValue = string.Empty;
                int Recordlen = 0;
                BIM_ISO8583.NET.ISO8583 ISOMSG = new BIM_ISO8583.NET.ISO8583();
                string recordline = string.Empty;
                string strFrame = string.Empty;
                string recordval = string.Empty;
                RecordValue = StrPharse;


                for (int i = 0; i < RecordValue.Length; i++)
                {
                    int bytelength = 8;
                    if (RecordValue.Substring(0, 4) == "3836")
                    {
                        RecordValue = RecordValue.Substring(4);
                        TxnRecord = RecordValue.Substring(bytelength, Convert.ToInt32(hex2Decimal(RecordValue.Substring(0, bytelength)).ToString()) * 2);
                    }
                    else
                    {
                        if (RecordValue.Substring(0, bytelength).Substring(0, 4) == "0000")
                            TxnRecord = RecordValue.Substring(bytelength, Convert.ToInt32(hex2Decimal(RecordValue.Substring(0, bytelength)).ToString()) * 2);
                        else
                        {
                            RecordValue = "0000" + RecordValue;
                            TxnRecord = RecordValue.Substring(bytelength, (Convert.ToInt32(hex2Decimal(RecordValue.Substring(0, bytelength)).ToString()) * 2));
                        }
                    }
                    Recordlen = TxnRecord.Length + bytelength;

                    RecordValue = RecordValue.Remove(0, Recordlen);

                    // recordline = Hex2Ascii(TxnRecord).Substring(0, 4) + TxnRecord.Substring(8, 32) + @Hex2Ascii(@TxnRecord.Substring(40).ToString());
                    recordline = Hex2Ascii(TxnRecord).Substring(0, 4) + TxnRecord.Substring(8, 32) + @Hex2Ascii(@TxnRecord.Substring(40).ToString());
                    // recordline = @recordline.Replace(@"\\", @"\").ToString();
                    recordline = @recordline.ToString();
                    //Only 1240 Msg
                    if (recordline.Substring(0, 4) == "1240" || recordline.Substring(0, 4) == "1442")
                    {
                        strFrame = string.Empty;
                        string[] DE = new string[130];
                        //DE = ISOMSG.Parse(recordline.Replace("@", "").Replace("\\", ""));
                        try
                        {
                            // DE = ISOMSG.Parse(@recordline.Replace("@", "").ToString());
                            DE = ISOMSG.Parse(recordline);
                            //foreach (string EachElement in DE)
                            //{
                            //    if (recordval == "")
                            //        recordval = EachElement;
                            //    else
                            //        recordval = recordval + "|" + EachElement;
                            //}

                            recordval = DE[129] + "|" + DE[2] + "|" + DE[3] + "|" + DE[4] + "|" + DE[4] + "|" + DE[5] + "|" + DE[6] + "|" + DE[9] + "|" + DE[10] + "|" + DE[12] + "|" + DE[14] + "|" + DE[22] + "|" + DE[23] + "|" + DE[24] + "|" + DE[25] + "|" + DE[26] + "|" + DE[30] + "|" + DE[31] + "|" + DE[32] + "|" + DE[33] + "|" + DE[37] + "|" + DE[38] + "|" + DE[40] + "|" + DE[41] + "|" + DE[42] + "|" + DE[43] + "|" + DE[48] + "|" + DE[49] + "|" + DE[50] + "|" + DE[51] + "|" + DE[54] + "|" + DE[63] + "|" + DE[71] + "|" + DE[72] + "|" + DE[73] + "|" + DE[93] + "|" + DE[94] + "|" + DE[95] + "|" + DE[100] + "|" + DE[111];
                            WriteExtractedLine(recordval.Trim(), DestFilePathName);
                        }
                        catch (Exception Ex)
                        {
                            continue;
                        }
                        recordval = string.Empty;
                    }
                }

                //for (int i = 0; i < RecordValue.Length; i++)
                //{
                //    int bytelength = 8;
                //    //if (RecordValue.Substring(0, 25).Contains("31363434"))
                //    if (RecordValue.Contains("31363434"))
                //    {
                //        bytelength = RecordValue.IndexOf("31363434");
                //        TxnRecord = RecordValue.Substring(bytelength, Convert.ToInt32(hex2Decimal(RecordValue.Substring(0, bytelength)).ToString()) * 2);
                //    }
                //    else if (RecordValue.Substring(0, 25).Contains("31323430"))
                //    {
                //        bytelength = RecordValue.IndexOf("31323430");
                //        TxnRecord = RecordValue.Substring(bytelength, Convert.ToInt32(hex2Decimal(RecordValue.Substring(0, bytelength)).ToString()) * 2);
                //    }
                //    else
                //    {
                //        //bytelength = RecordValue.IndexOf("31323430");
                //        RecordValue = RecordValue.Substring(RecordValue.IndexOf("31323430") - 8);
                //        TxnRecord = RecordValue.Substring(bytelength, Convert.ToInt32(hex2Decimal(RecordValue.Substring(0, bytelength)).ToString()) * 2);
                //    }

                //    Recordlen = TxnRecord.Length + bytelength;

                //    RecordValue = RecordValue.Remove(0, Recordlen);

                //    recordline = Hex2Ascii(TxnRecord).Substring(0, 4) + TxnRecord.Substring(8, 32) + @Hex2Ascii(@TxnRecord.Substring(40).ToString());
                //    recordline = @recordline.ToString();
                //    //Only 1240 Msg
                //    if (recordline.Substring(0, 4) == "1240")
                //    {
                //        strFrame = string.Empty;
                //        string[] DE = new string[130];
                //        try
                //        {
                //            DE = ISOMSG.Parse(recordline);
                //            recordval = DE[129] + "|" + DE[2] + "|" + DE[3] + "|" + DE[4] + "|" + DE[4] + "|" + DE[5] + "|" + DE[6] + "|" + DE[9] + "|" + DE[10] + "|" + DE[12] + "|" + DE[14] + "|" + DE[22] + "|" + DE[23] + "|" + DE[24] + "|" + DE[25] + "|" + DE[26] + "|" + DE[30] + "|" + DE[31] + "|" + DE[32] + "|" + DE[33] + "|" + DE[37] + "|" + DE[38] + "|" + DE[40] + "|" + DE[41] + "|" + DE[42] + "|" + DE[43] + "|" + DE[48] + "|" + DE[49] + "|" + DE[50] + "|" + DE[51] + "|" + DE[54] + "|" + DE[63] + "|" + DE[71] + "|" + DE[72] + "|" + DE[73] + "|" + DE[93] + "|" + DE[94] + "|" + DE[95] + "|" + DE[100] + "|" + DE[111];
                //            WriteExtractedLine(recordval.Trim(), DestFilePathName);
                //        }
                //        catch (Exception Ex)
                //        {
                //            continue;
                //        }
                //        recordval = string.Empty;
                //    }
                //}
                return true;
            }
            catch (Exception ex)
            { return false; }
        }
        public void WriteExtractedLine(string LineText, string dFilename)
        {
            StreamWriter swExtractFile;
            if (File.Exists(@dFilename))
            {
                swExtractFile = File.AppendText(@dFilename);
            }
            else
            {
                swExtractFile = File.CreateText(@dFilename);
            }
            swExtractFile.WriteLine(LineText);
            swExtractFile.Close();

        }
        public string Hex2Ascii(string hexString)
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < hexString.Length; i += 2)
            {
                string hs = hexString.Substring(i, 2);
                sb.Append(Convert.ToString(Convert.ToChar(Int32.Parse(hexString.Substring(i, 2), System.Globalization.NumberStyles.HexNumber))));
            }

            return sb.ToString();
        }
        private string hex2binary(string hexvalue)
        {
            string Pbinaryval = string.Empty;
            string Sbinaryval = string.Empty;

            Pbinaryval = Convert.ToString(Convert.ToInt64(hexvalue.Substring(0, 16), 16), 2);
            if (Pbinaryval.Length != hexvalue.Substring(0, 16).Length * 4)
            {
                int bitsdifference = hexvalue.Substring(0, 16).Length * 4 - Pbinaryval.Length;
                for (int i = 0; i < bitsdifference; i++)
                {
                    Pbinaryval = "0" + Pbinaryval;
                }
            }

            Sbinaryval = Convert.ToString(Convert.ToInt64(hexvalue.Substring(16), 16), 2);
            if (Sbinaryval.Length != hexvalue.Substring(16).Length * 4)
            {
                int bitsdifference = hexvalue.Substring(16).Length * 4 - Sbinaryval.Length;
                for (int i = 0; i < bitsdifference; i++)
                {
                    Sbinaryval = "0" + Sbinaryval;
                }
            }

            return Pbinaryval + Sbinaryval;

        }
        public string hex2Decimal(string hexvalue)
        {
            return Convert.ToString(int.Parse(hexvalue, System.Globalization.NumberStyles.HexNumber));
        }
        private void ISOMSG_Decompose(string PBitmap, string SBitmap, string RecordLine, out string RecordValue)
        {
            RecordValue = null;
            string tempval = string.Empty;
            string recordval = string.Empty;
            RecordLine = RecordLine.Replace("@@", "");

            if (RecordLine.Contains("00000081"))
            {
                RecordLine = RecordLine.Replace("##", "");
            }
            string WriteRecordValue = RecordLine;
            Int16 LLLVar = 0;
            for (int i = 0; i < PBitmap.Length - 1; i++)
            {
                try
                {
                    switch (i)
                    {
                        case 0:
                            break;
                        case 1: //PAN
                            if (PBitmap[i].ToString() == "1")
                            {
                                LLLVar = Convert.ToInt16(RecordLine.Substring(0, 2));
                                RecordLine = RecordLine.Substring(2);
                                tempval = RecordLine.Substring(0, LLLVar);
                                RecordLine = RecordLine.Substring(LLLVar);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 2: //PCODE
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 6);
                                RecordLine = RecordLine.Substring(6);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 3: //Transaction Amount
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 12);
                                RecordLine = RecordLine.Substring(12);
                                recordval = recordval + "|" + tempval;
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 4: //Transaction Settlement
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 12);
                                RecordLine = RecordLine.Substring(12);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 5: //Billing Amount
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 12);
                                RecordLine = RecordLine.Substring(12);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 6: //
                            break;
                        case 7: //
                            break;
                        case 8: //Conversion Rate, Amount Settlement
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 8);
                                RecordLine = RecordLine.Substring(8);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 9: //Conversion Rate, Billing Amount
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 8);
                                RecordLine = RecordLine.Substring(8);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 10:
                            break;
                        case 11: //DateTime
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 12);
                                RecordLine = RecordLine.Substring(12);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 12:
                            break;
                        case 13: //Expiry Date
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 4);
                                RecordLine = RecordLine.Substring(4);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 14:
                            break;
                        case 15:
                            break;
                        case 16:
                            break;
                        case 17:
                            break;
                        case 18:
                            break;
                        case 19:
                            break;
                        case 20:
                            break;
                        case 21: //POS ENTRY MODE
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 12);
                                RecordLine = RecordLine.Substring(12);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 22: //CARD SEQUENCE NO
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 3);
                                RecordLine = RecordLine.Substring(3);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 23: //FUNCTION CODE
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 3);
                                RecordLine = RecordLine.Substring(3);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 24: //MESSAGE REASON CODE
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 4);
                                RecordLine = RecordLine.Substring(4);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 25: //CARD ACCEPTOR BUSINESS CODE
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 4);
                                RecordLine = RecordLine.Substring(4);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 26:
                            break;
                        case 27:
                            break;
                        case 28:
                            break;
                        case 29: //AMOUNT ORIGINAL
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 24);
                                RecordLine = RecordLine.Substring(24);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 30: //ACQUIRER REFERENCE DATA
                            if (PBitmap[i].ToString() == "1")
                            {
                                LLLVar = Convert.ToInt16(RecordLine.Substring(0, 2));
                                RecordLine = RecordLine.Substring(2);
                                tempval = RecordLine.Substring(0, LLLVar);
                                RecordLine = RecordLine.Substring(LLLVar);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 31: //ACQUIRER INSTITUTION CODE
                            if (PBitmap[i].ToString() == "1")
                            {
                                LLLVar = Convert.ToInt16(RecordLine.Substring(0, 2));
                                RecordLine = RecordLine.Substring(2);
                                tempval = RecordLine.Substring(0, LLLVar);
                                RecordLine = RecordLine.Substring(LLLVar);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 32: //FORWARDING INSTITUTION CODE
                            if (PBitmap[i].ToString() == "1")
                            {
                                LLLVar = Convert.ToInt16(RecordLine.Substring(0, 2));
                                RecordLine = RecordLine.Substring(2);
                                tempval = RecordLine.Substring(0, LLLVar);
                                RecordLine = RecordLine.Substring(LLLVar);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 33:
                            break;
                        case 34:
                            break;
                        case 35:
                            break;
                        case 36: //REFERENCE NUMBER
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 12);
                                RecordLine = RecordLine.Substring(12);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 37: //APPROVAL CODE
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 6);
                                RecordLine = RecordLine.Substring(6);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 38:
                            break;
                        case 39: //SERVICE CODE
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 3);
                                RecordLine = RecordLine.Substring(3);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 40: //CARD ACCEPTOR TERMINAL ID
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 8);
                                RecordLine = RecordLine.Substring(8);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 41: //CARD ACCEPTOR ID CODE
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 15);
                                RecordLine = RecordLine.Substring(15);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 42: //CARD ACCEPTOR NAME/LOCATION
                            if (PBitmap[i].ToString() == "1")
                            {
                                LLLVar = Convert.ToInt16(RecordLine.Substring(0, 2));
                                RecordLine = RecordLine.Substring(2);
                                tempval = RecordLine.Substring(0, LLLVar);
                                RecordLine = RecordLine.Substring(LLLVar);
                                //if (RecordLine.Contains(" IND"))
                                //{
                                //    tempval = RecordLine.Substring(0, RecordLine.IndexOf(" IND") + 4);
                                //    RecordLine = RecordLine.Substring(RecordLine.IndexOf(" IND") + 4);
                                //}
                                //else
                                //{
                                //    tempval = RecordLine.Substring(0, LLLVar);
                                //    RecordLine = RecordLine.Substring(LLLVar);
                                //}

                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 43:
                            break;
                        case 44:
                            break;
                        case 45:
                            break;
                        case 46:
                            break;
                        case 47: //ADDTIONAL DATA1
                            if (PBitmap[i].ToString() == "1")
                            {
                                LLLVar = Convert.ToInt16(RecordLine.Substring(0, 3));
                                RecordLine = RecordLine.Substring(3);
                                tempval = RecordLine.Substring(0, LLLVar);
                                RecordLine = RecordLine.Substring(LLLVar);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 48: //CURRENCY CODE TRANSACTION
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 3);
                                RecordLine = RecordLine.Substring(3);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 49: //CURRENCY CODE AMOUNT SETTLEMENT
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 3);
                                RecordLine = RecordLine.Substring(3);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 50: //CURRENCY CODE BILLING AMOUNT
                            if (PBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 3);
                                RecordLine = RecordLine.Substring(3);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 51:
                            break;
                        case 52:
                            break;
                        case 53: //ADDTIONAL AMOUNT
                            if (PBitmap[i].ToString() == "1")
                            {
                                LLLVar = Convert.ToInt16(RecordLine.Substring(0, 3));
                                RecordLine = RecordLine.Substring(3);
                                tempval = RecordLine.Substring(0, LLLVar);
                                RecordLine = RecordLine.Substring(LLLVar);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 54: //ICC-SYSTEM DATA
                            if (PBitmap[i].ToString() == "1")
                            {
                                LLLVar = Convert.ToInt16(RecordLine.Substring(0, 3));
                                RecordLine = RecordLine.Substring(3);
                                tempval = RecordLine.Substring(0, LLLVar);
                                RecordLine = RecordLine.Substring(LLLVar);
                            }
                            //recordval = recordval + "|" + tempval;
                            break;
                        case 55:
                            break;
                        case 56:
                            break;
                        case 57:
                            break;
                        case 58:
                            break;
                        case 59:
                            break;
                        case 60:
                            break;
                        case 61: //ADDTIONAL DATA 2
                            if (PBitmap[i].ToString() == "1")
                            {
                                LLLVar = Convert.ToInt16(RecordLine.Substring(0, 3));
                                RecordLine = RecordLine.Substring(3);
                                tempval = RecordLine.Substring(0, LLLVar);
                                RecordLine = RecordLine.Substring(LLLVar);
                            }
                            //recordval = recordval + "|" + tempval;
                            break;
                        case 62: //TRANSACTION LIFE CYCLE
                            if (PBitmap[i].ToString() == "1")
                            {
                                LLLVar = Convert.ToInt16(RecordLine.Substring(0, 3));
                                RecordLine = RecordLine.Substring(3);
                                if (RecordLine.Length > 18)
                                {
                                    //tempval = RecordLine.Substring(0, 18);
                                    //RecordLine = RecordLine.Substring(18);
                                    tempval = RecordLine.Substring(0, RecordLine.IndexOf("  ") + 2);
                                    RecordLine = RecordLine.Substring(RecordLine.IndexOf("  ") + 2);
                                }
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 63:
                            break;
                        case 64:
                            break;

                    }
                }
                catch (Exception ex)
                {
                    Write("Exception : ISO Composing Field Primary Bit Map >> Element " + i.ToString() + " Error >> " + ex.ToString());
                }
                //recordval = recordval + "|" + tempval;
                tempval = string.Empty;
                LLLVar = 0;

            }

            for (int i = 0; i < SBitmap.Length - 1; i++)
            {
                try
                {
                    switch (i)
                    {
                        case 0: //65
                            break;
                        case 1: //66
                            break;
                        case 2: //67
                            break;
                        case 3: //68
                            break;
                        case 4: //69
                            break;
                        case 5: //70
                            break;
                        case 6: //71 - MESSAGE NUMBER
                            if (SBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 8);
                                RecordLine = RecordLine.Substring(8);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 7: //72 - DATA RECORD
                            if (SBitmap[i].ToString() == "1")
                            {
                                LLLVar = Convert.ToInt16(RecordLine.Substring(0, 3));
                                RecordLine = RecordLine.Substring(3);
                                if (RecordLine.Length > LLLVar)
                                {
                                    tempval = RecordLine.Substring(0, LLLVar);
                                    RecordLine = RecordLine.Substring(LLLVar);
                                }
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 8: //73 - DATE ACTION
                            if (SBitmap[i].ToString() == "1")
                            {
                                tempval = RecordLine.Substring(0, 6);
                                RecordLine = RecordLine.Substring(6);
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 9: //74
                            break;
                        case 10: //75
                            break;
                        case 11: //76
                            break;
                        case 12: //77
                            break;
                        case 13: //78
                            break;
                        case 14: //79
                            break;
                        case 15: //80
                            break;
                        case 16: //81
                            break;
                        case 17: //82
                            break;
                        case 18: //83
                            break;
                        case 19: //84
                            break;
                        case 20: //85 
                            break;
                        case 21: //86
                            break;
                        case 22: //87
                            break;
                        case 23: //88
                            break;
                        case 24: //89
                            break;
                        case 25: //90
                            break;
                        case 26: //91 
                            break;
                        case 27: //92
                            break;
                        case 28: //93 - TRANSACTION DESTINATION INSTITUTION ID CODE
                            if (SBitmap[i].ToString() == "1")
                            {
                                LLLVar = Convert.ToInt16(RecordLine.Substring(0, 2));
                                RecordLine = RecordLine.Substring(2);
                                if (RecordLine.Length > LLLVar)
                                {
                                    tempval = RecordLine.Substring(0, LLLVar);
                                    RecordLine = RecordLine.Substring(LLLVar);
                                }
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 29: //94 - TRANSACTION ORGINATOR INSTITUTION ID CODE
                            if (SBitmap[i].ToString() == "1")
                            {
                                LLLVar = Convert.ToInt16(RecordLine.Substring(0, 2));
                                RecordLine = RecordLine.Substring(2);
                                if (RecordLine.Length > LLLVar)
                                {
                                    tempval = RecordLine.Substring(0, LLLVar);
                                    RecordLine = RecordLine.Substring(LLLVar);
                                }
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 30: //95 - CARD ISSUER REFERENCE DATA
                            if (SBitmap[i].ToString() == "1")
                            {
                                LLLVar = Convert.ToInt16(RecordLine.Substring(0, 2));
                                RecordLine = RecordLine.Substring(2);
                                if (RecordLine.Length > LLLVar)
                                {
                                    tempval = RecordLine.Substring(0, LLLVar);
                                    RecordLine = RecordLine.Substring(LLLVar);
                                }
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 31: //96
                            break;
                        case 32: //97
                            break;
                        case 33: //98
                            break;
                        case 34: //99
                            break;
                        case 35: //100  - RECEIVING INSTITUTION ID CODE
                            if (SBitmap[i].ToString() == "1")
                            {
                                LLLVar = Convert.ToInt16(RecordLine.Substring(0, 2));
                                RecordLine = RecordLine.Substring(2);
                                if (RecordLine.Length > LLLVar)
                                {
                                    tempval = RecordLine.Substring(0, LLLVar);
                                    RecordLine = RecordLine.Substring(LLLVar);
                                }
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 36: //101
                            break;
                        case 37: //102
                            break;
                        case 38: //103
                            break;
                        case 39: //104
                            break;
                        case 40: //105
                            break;
                        case 41: //106
                            break;
                        case 42: //107
                            break;
                        case 43: //108
                            break;
                        case 44: //109
                            break;
                        case 45: //110
                            break;
                        case 46: //111 - AMOUNT, CURRENCY CONVERSION ASSESSMENT
                            if (SBitmap[i].ToString() == "1")
                            {
                                LLLVar = Convert.ToInt16(RecordLine.Substring(0, 3));
                                RecordLine = RecordLine.Substring(3);
                                if (RecordLine.Length > LLLVar)
                                {
                                    tempval = RecordLine.Substring(0, LLLVar);
                                    RecordLine = RecordLine.Substring(LLLVar);
                                }
                            }
                            recordval = recordval + "|" + tempval;
                            break;
                        case 47: //112
                            break;
                        case 48: //113
                            break;
                        case 49: //114
                            break;
                        case 50: //115
                            break;
                        case 51: //116
                            break;
                        case 52: //117
                            break;
                        case 53: //118
                            break;
                        case 54: //119
                            break;
                        case 55: //120
                            break;
                        case 56: //121
                            break;
                        case 57: //122
                            break;
                        case 58: //123 - ADDTIONAL DATA3
                            if (SBitmap[i].ToString() == "1")
                            {
                                LLLVar = Convert.ToInt16(RecordLine.Substring(0, 3));
                                RecordLine = RecordLine.Substring(3);
                                if (RecordLine.Length > LLLVar)
                                {
                                    tempval = RecordLine.Substring(0, LLLVar);
                                    RecordLine = RecordLine.Substring(LLLVar);
                                }
                            }
                            //recordval = recordval + "|" + tempval;
                            break;
                        case 59: //124 - ADDTIONAL DATA4
                            if (SBitmap[i].ToString() == "1")
                            {
                                LLLVar = Convert.ToInt16(RecordLine.Substring(0, 3));
                                RecordLine = RecordLine.Substring(3);
                                if (RecordLine.Length > LLLVar)
                                {
                                    tempval = RecordLine.Substring(0, LLLVar);
                                    RecordLine = RecordLine.Substring(LLLVar);
                                }
                            }
                            //recordval = recordval + "|" + tempval;
                            break;
                        case 60: //125 - ADDTIONAL DATA5
                            if (SBitmap[i].ToString() == "1")
                            {
                                LLLVar = Convert.ToInt16(RecordLine.Substring(0, 3));
                                RecordLine = RecordLine.Substring(3);
                                if (RecordLine.Length > LLLVar)
                                {
                                    tempval = RecordLine.Substring(0, LLLVar);
                                    RecordLine = RecordLine.Substring(LLLVar);
                                }
                            }
                            //recordval = recordval + "|" + tempval;
                            break;
                        case 61: //126
                            break;
                        case 62: //127 - NETWORK DATA
                            if (SBitmap[i].ToString() == "1")
                            {
                                LLLVar = Convert.ToInt16(RecordLine.Substring(0, 3));
                                RecordLine = RecordLine.Substring(3);
                                if (RecordLine.Length > LLLVar)
                                {
                                    tempval = RecordLine.Substring(0, LLLVar);
                                    RecordLine = RecordLine.Substring(LLLVar);
                                }
                            }
                            //recordval = recordval + "|" + tempval;
                            break;
                        case 63: //128
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Write("Exception : ISO Composing Field Secondary Bit Map >> Element " + i.ToString() + " Error >> " + ex.ToString());
                }
                //recordval = recordval + "|" + tempval;
                tempval = string.Empty;
                LLLVar = 0;
            }

            RecordValue = recordval.Substring(1);

        }
        //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++//

        public string Extraction(GridView gv)
        {
            Write("Extraction->BL->Button Click Start");
            if (gv.Rows.Count > 0)
            {
                List<List_Files_Details> lstFiles = new List<List_Files_Details>();
                foreach (GridViewRow gvRow in gv.Rows)
                {
                    if (((CheckBox)gvRow.FindControl("chkFiles")).Checked)
                    {
                        List_Files_Details objFiles = new List_Files_Details();
                        LinkButton lbtn = ((LinkButton)gvRow.FindControl("lbtnFileName"));
                        objFiles.FileName = lbtn.Text;
                        lstFiles.Add(objFiles);
                    }
                }
                //List<string> imageFiles =lstFiles.Where(file => new string[] {".xls",".xlsx"}.Contains(Path.GetExtension(imageFiles))).ToList();

                if (lstFiles.Count > 0)
                    IsValidFile(ref lstFiles);
                else
                    return "No files are selected";
                //Save Extractfile
                foreach (var sublst in lstFiles)
                {
                    if (sublst.IsValid)
                    {
                        if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                        {
                            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                            Qry = "INSERT INTO RECON_EXTRACTINFO(FIN_ID,ENTITY_ID,FNAME,STATUS,FDATE,UPLOAD_FNAME,FILE_ID,USER_NAME)";
                            Qry = Qry + "VALUES('" + sublst.FinId + "','" + sublst.EntityId + "','" + sublst.FileName + "','PROGRESS','" + sublst.FileDate + "','" + sublst.OutFileName + "','" + sublst.FileId + "','" + HttpContext.Current.Session["UserName"].ToString() + "')";
                           // Write("Extraction: Insert Query->" + Qry);
                            DAL.ExecuteDML(Qry, CommandType.Text);
                        }
                        else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                        {
                            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                            Qry = "INSERT INTO RECON_EXTRACTINFO(FIN_ID,ENTITY_ID,FNAME,STATUS,FDATE,UPLOAD_FNAME,FILE_ID,USER_NAME)";
                            Qry = Qry + "VALUES('" + sublst.FinId + "','" + sublst.EntityId + "','" + sublst.FileName + "','PROGRESS','" + sublst.FileDate + "','" + sublst.OutFileName + "','" + sublst.FileId + "','" + HttpContext.Current.Session["UserName"].ToString() + "')";
                            //Write("Extraction: Insert Query->" + Qry);
                            DAL.ExecuteDML(Qry, CommandType.Text);
                        }

                    }
                }

                foreach (var sublst in lstFiles)
                {

                    if (sublst.IsValid)
                    {
                        Write("Extraction: Start for file:" + sublst.FileName + "->OutFileName:" + sublst.OutFileName + "->File Date:" + sublst.FileDate);
                        createDirectory(new string[] { sublst.FileDate }, @"Files\Extraction\ProcessedFiles\");
                        createDirectory(new string[] { sublst.FileDate }, @"Files\Extraction\RejectedFiles\");
                        BL_Task_Extraction objExtract = new BL_Task_Extraction();
                        objExtract.FinId = sublst.FinId;
                        objExtract.EntityId = sublst.EntityId;
                        objExtract.TxnViewer = sublst.TxnViewer;
                        objExtract.FileId = sublst.FileId;
                        objExtract.FilePath = HttpContext.Current.Server.MapPath(@"Files\Extraction\Files\");
                        objExtract.FileName = sublst.FileName;
                        objExtract.RejectedFilePath = HttpContext.Current.Server.MapPath(@"Files\Extraction\RejectedFiles\" + sublst.FileDate + @"\");
                        objExtract.RejectedFileName = sublst.FileName;
                        objExtract.UploadFilePath = HttpContext.Current.Server.MapPath(@"Files\Upload\Files\");
                        objExtract.UploadFileName = sublst.OutFileName;
                        objExtract.Start_Extraction(HttpContext.Current.Session["General_DB"].ToString(), HttpContext.Current.Session);
                        if (objExtract.ErrorMsg != string.Empty)
                        {
                            sublst.ErrorMsg = objExtract.ErrorMsg;
                            Write("Extraction: Exception:" + objExtract.ErrorMsg);
                            sublst.IsValid = false;
                        }
                        else
                        {
                            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                            {
                                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                                Qry = "UPDATE RECON_EXTRACTINFO SET TOTAL_REC_COUNT='" + objExtract.TotalRecordCount + "',EXTRACT_REC_COUNT='" + objExtract.ExtractedRecordCount + "',REJECT_REC_COUNT='" + objExtract.RejectedRecordCount + "',EXTRACTDATE=(select sysdate from dual),STATUS='Extracted' WHERE FIN_ID='" + sublst.FinId + "' AND ENTITY_ID='" + sublst.EntityId + "' AND FNAME='" + sublst.FileName + "'";
                               // Write("Extraction: Insert Query->" + Qry);
                                DAL.ExecuteDML(Qry, CommandType.Text);
                            }
                            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                            {
                                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                Qry = "UPDATE RECON_EXTRACTINFO SET TOTAL_REC_COUNT='" + objExtract.TotalRecordCount + "',EXTRACT_REC_COUNT='" + objExtract.ExtractedRecordCount + "',REJECT_REC_COUNT='" + objExtract.RejectedRecordCount + "',EXTRACTDATE=GETDATE(),STATUS='Extracted' WHERE FIN_ID='" + sublst.FinId + "' AND ENTITY_ID='" + sublst.EntityId + "' AND FNAME='" + sublst.FileName + "'";
                               // Write("Extraction: Insert Query->" + Qry);
                                DAL.ExecuteDML(Qry, CommandType.Text);
                            }
                            CutPasteFile(sublst.FileName, objExtract.FilePath, HttpContext.Current.Server.MapPath(@"Files\Extraction\ProcessedFiles\" + sublst.FileDate + @"\"));
                            Write("Extraction: Completed ->Summary->RecordCount:" + objExtract.TotalRecordCount + "->ExtractCount:" + objExtract.ExtractedRecordCount + "->RejectCount:" + objExtract.RejectedRecordCount + "->FileId:" + sublst.FileId);
                        }
                    }
                }
                GetExtractUploadDetails("Extract", gv);
                //Setting Error and Success Message
                foreach (var SubItem in lstFiles)
                {
                    foreach (GridViewRow gr in gv.Rows)
                    {
                        LinkButton lbtn = ((LinkButton)gr.FindControl("lbtnFileName"));
                        if (lbtn.Text.Trim() == SubItem.FileName)
                        {
                            HtmlTableCell tc = (HtmlTableCell)gr.FindControl("tdStatus");
                            if (tc.InnerText.Trim().Replace("\r\n", "") != "Extracted")
                            {
                                if (SubItem.IsValid)
                                    tc.InnerHtml = "<span style='color:green;font-weight: bold;'>" + SubItem.ErrorMsg + "</span>";
                                else
                                    tc.InnerHtml = "<span style='color:red;font-weight: bold;'>" + SubItem.ErrorMsg + "</span>";
                            }
                        }

                    }
                }


            }
            else
            {
                return "No Files Available";
            }
            Write("Extraction: Button Click End");
            return "";
        }
        public string Extraction_Checker(GridView gv, string ApproveReject, string Reason, string remarks)
        {
            Write("Extraction->BL->Button Click Start");
            if (gv.Rows.Count > 0)
            {
                List<List_Files_Details> lstFiles = new List<List_Files_Details>();
                foreach (GridViewRow gvRow in gv.Rows)
                {
                    if (((CheckBox)gvRow.FindControl("chkFiles")).Checked)
                    {
                        List_Files_Details objFiles = new List_Files_Details();
                        LinkButton lbtn = ((LinkButton)gvRow.FindControl("lbtnFileName"));
                        objFiles.FileName = lbtn.Text;
                        lstFiles.Add(objFiles);
                    }
                }
                if (lstFiles.Count > 0)
                    IsValidFile(ref lstFiles);
                else
                    return "No files are selected";

                GetExtractUploadDetails("Extract", gv);
                //Setting Error and Success Message
                foreach (var SubItem in lstFiles)
                {
                    foreach (GridViewRow gr in gv.Rows)
                    {
                        LinkButton lbtn = ((LinkButton)gr.FindControl("lbtnFileName"));
                        if (lbtn.Text.Trim() == SubItem.FileName)
                        {
                            HtmlTableCell tc = (HtmlTableCell)gr.FindControl("tdStatus");
                            if (tc.InnerText.Trim().Replace("\r\n", "") != "Extracted")
                            {
                                if (SubItem.IsValid)
                                    tc.InnerHtml = "<span style='color:green;font-weight: bold;'>" + SubItem.ErrorMsg + "</span>";
                                else
                                    tc.InnerHtml = "<span style='color:red;font-weight: bold;'>" + SubItem.ErrorMsg + "</span>";
                            }
                        }
                    }
                }
            }
            else
            {
                return "No Files Available";
            }
            Write("Extraction: Button Click End");
            return "";
        }

        //public string Upload(GridView gv, string ApproveReject, string Reason, string remarks)
        //{
        //    int dbFlag = 0;
        //    if (HttpContext.Current.Session["General_DB"].ToString() == "1")
        //        dbFlag = 1;
        //    else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
        //        dbFlag = 2;

        //    DataTable dt = new DataTable();
        //    string UploadSeperator = string.Empty;
        //    string UploadTblName = string.Empty;
        //    string TableFields = string.Empty;
        //    string DBServerIP = string.Empty;
        //    string DBServerUploadFilePath = string.Empty;
        //    string DBServerControlFilePath = string.Empty;
        //    string DBServerErrorFilePath = string.Empty;
        //    if (gv.Rows.Count > 0)
        //    {
        //        List<List_Files_Details> lstFiles = new List<List_Files_Details>();
        //        foreach (GridViewRow gvRow in gv.Rows)
        //        {
        //            if (((CheckBox)gvRow.FindControl("chkFiles")).Checked)
        //            {
        //                List_Files_Details objFiles = new List_Files_Details();
        //                LinkButton lbtn = ((LinkButton)gvRow.FindControl("lbtnFileName"));
        //                objFiles.FileName = lbtn.Text;
        //                lstFiles.Add(objFiles);
        //            }
        //        }
        //        //Check File is extracted or already uploaded
        //        if (lstFiles.Count > 0)
        //        {
        //            var FileList = String.Join("','", (from a in lstFiles orderby a.FileName ascending select a.FileName).ToArray());
        //            Qry = "Select DISTINCT FNAME from RECON_UPLOADINFO WHERE FNAME IN('" + FileList.ToString() + "')";
        //            if (dbFlag == 1)
        //            {
        //                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
        //            }
        //            else if (dbFlag == 2)
        //            {
        //                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
        //            }
        //            (from t in dt.AsEnumerable()
        //             join x in lstFiles on t.Field<string>("FNAME") equals x.FileName
        //             select x).ToList().ForEach(x => { x.ErrorMsg = "File is already uploaded"; });
        //            dt.Dispose();
        //            dt.Reset();
        //        }
        //        else
        //            return "No files are selected";
        //        if (dbFlag == 2)
        //        {
        //            DBServerIP = GetXMLNodeValue("XMLRecon.xml", "DB_SERVER_IP");
        //            DBServerUploadFilePath = GetXMLNodeValue("XMLRecon.xml", "DB_SERVER_UPLOADFILE_PATH");
        //            DBServerControlFilePath = GetXMLNodeValue("XMLRecon.xml", "DB_SERVER_CONTROLFILE_PATH");
        //            DBServerErrorFilePath = GetXMLNodeValue("XMLRecon.xml", "DB_SERVER_ERRORFILE_PATH");
        //            if (DBServerIP != "-1")
        //            {
        //                if (!Directory.Exists(DBServerIP + DBServerUploadFilePath))
        //                    return "DB Server Upload File Path Not Found or Not Configured";
        //                else
        //                    Array.ForEach(Directory.GetFiles(DBServerIP + DBServerUploadFilePath), File.Delete);
        //                if (!Directory.Exists(DBServerIP + DBServerControlFilePath))
        //                    return "DB Server Control File Path Not Found or Not Configured";
        //                else
        //                    Array.ForEach(Directory.GetFiles(DBServerIP + DBServerControlFilePath), File.Delete);

        //                if (!Directory.Exists(DBServerIP + DBServerErrorFilePath))
        //                    return "DB Server Error File Path Not Found or Not Configured";
        //                else
        //                    Array.ForEach(Directory.GetFiles(DBServerIP + DBServerErrorFilePath), File.Delete);

        //            }
        //        }

        //        if (lstFiles.Count > 0)
        //        {
        //            foreach (var sublst in lstFiles)
        //            {
        //                if (sublst.ErrorMsg.Equals(""))
        //                {
        //                    Qry = "SELECT ENTITY_ID,FDATE,FILE_ID,EXTRACT_REC_COUNT,(Select txn_viewer_flag from recon_entity where entity_id=a.entity_id) as txn_viewer_flag FROM RECON_EXTRACTINFO A WHERE UPLOAD_FNAME='" + sublst.FileName + "'";
        //                    if (dbFlag == 1)
        //                    {
        //                        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //                        DAL.ReturnDataTable(Qry, CommandType.Text, dt);
        //                    }
        //                    else if (dbFlag == 2)
        //                    {
        //                        SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //                        DAL.ReturnDataTable(Qry, CommandType.Text, dt);
        //                    }
        //                    Qry = "";
        //                    Qry = "SELECT ENTITY_NAME FROM RECON_ENTITY WHERE ENTITY_ID='"+dt.Rows[0][0].ToString()+"'";
        //                    if (dbFlag == 1)
        //                    {
        //                        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //                        DAL.ReturnDataTable(Qry, CommandType.Text, dt);
        //                    }
        //                    else if (dbFlag == 2)
        //                    {
        //                        SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //                        DAL.ReturnDataTable(Qry, CommandType.Text, dt);
        //                    }


        //                    if (dt.Rows.Count > 0)
        //                    {
        //                        //Fetching Upload Seperator
        //                        Qry = "Select DISTINCT UPLOAD_SEPERATOR_CHAR FROM RECON_CONFIG_FILE_STRUCTURE WHERE FILE_ID='" + dt.Rows[0]["FILE_ID"].ToString() + "' AND RECORD_TYPE='D'";
        //                        if (dbFlag == 1)
        //                        {
        //                            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //                            UploadSeperator = DAL.ReturnScalar(Qry, CommandType.Text);
        //                        }
        //                        else if (dbFlag == 2)
        //                        {
        //                            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //                            UploadSeperator = DAL.ReturnScalar(Qry, CommandType.Text);
        //                        }
        //                        if (UploadSeperator.Equals(""))
        //                        {
        //                            sublst.ErrorMsg = "Upload Seperator is empty";
        //                            sublst.IsValid = false;
        //                            continue;
        //                        }
        //                        //Fetching Upload TableName
        //                        /* Qry = "SELECT DISTINCT ENTITY_UPLOAD_TBLNAME FROM RECON_ENTITY WHERE ENTITY_ID='" + dt.Rows[0]["ENTITY_ID"].ToString() + "' ";
        //                         if (dbFlag ==1)
        //                         {
        //                             OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //                             UploadTblName = DAL.ReturnScalar(Qry, CommandType.Text);
        //                         }
        //                         else if (dbFlag ==2)
        //                         {
        //                             SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //                             UploadTblName = DAL.ReturnScalar(Qry, CommandType.Text);
        //                         }
        //                         if (UploadTblName.Equals(""))
        //                         {
        //                             sublst.ErrorMsg = "Upload Table Name is empty";
        //                             sublst.IsValid = false;
        //                             continue;
        //                         }*/
        //                        UploadTblName = "RECON_UPLOAD";
        //                        //Fetching Upload Table Fields
        //                        if (dbFlag == 1)
        //                        {
        //                            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //                            Qry = " SELECT listagg(TBL_FIELD,',') within group (order by B.FIELD_ORDER) as elements FROM RECON_CONFIG_FILE_FIELD_MAP A INNER JOIN RECON_CONFIG_FILE_FIELD B ON  A.FILE_ID=B.FILE_ID AND A.FIELD_ID=B.UNIQUE_ID WHERE A.FIN_ID='" + sublst.FinId + "' AND ENTITY_ID='" + dt.Rows[0]["ENTITY_ID"].ToString() + "' AND A.FILE_ID='" + dt.Rows[0]["FILE_ID"].ToString() + "' AND A.RECORD_TYPE='D'";
        //                            TableFields = DAL.ReturnScalar(Qry, CommandType.Text);
        //                        }
        //                        else if (dbFlag == 2)
        //                        {
        //                            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //                            Qry = "DECLARE @Rows varchar(max)";
        //                            Qry = Qry + " SELECT @Rows=COALESCE(@Rows + ',', '') + TBL_FIELD FROM RECON_CONFIG_FILE_FIELD_MAP A INNER JOIN RECON_CONFIG_FILE_FIELD B ON  A.FILE_ID=B.FILE_ID AND A.FIELD_ID=B.UNIQUE_ID INNER JOIN RECON_FINANCIAL C ON A.FIN_ID=C.FIN_ID WHERE (A.FIN_ID='" + sublst.FinId + "' OR C.PFIN_ID='" + sublst.FinId + "') AND ENTITY_ID='" + dt.Rows[0]["ENTITY_ID"].ToString() + "' AND A.FILE_ID='" + dt.Rows[0]["FILE_ID"].ToString() + "' AND A.RECORD_TYPE='D' ORDER BY B.FIELD_ORDER";
        //                            Qry = Qry + " SELECT @Rows";
        //                            TableFields = DAL.ReturnScalar(Qry, CommandType.Text);
        //                        }
        //                        if (TableFields.Equals(""))
        //                        {
        //                            sublst.ErrorMsg = "Table field map is not available";
        //                            sublst.IsValid = false;
        //                            continue;
        //                        }
        //                        try
        //                        {
        //                            if (dbFlag == 2)
        //                                CopyPasteFile(sublst.FileName, UploadFilePath, DBServerIP + DBServerUploadFilePath, sublst.FileName);
        //                        }
        //                        catch (Exception Ex)
        //                        {
        //                            sublst.ErrorMsg = Ex.Message;
        //                            sublst.IsValid = false;
        //                            continue;
        //                        }
        //                        Qry = "DELETE FROM " + UploadTblName + " WHERE FILENAME='" + sublst.FileName + "'";
        //                        if (dbFlag == 1)
        //                        {
        //                            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //                            DAL.ExecuteDML(Qry, CommandType.Text);
        //                        }
        //                        else if (dbFlag == 2)
        //                        {
        //                            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //                            DAL.ExecuteDML(Qry, CommandType.Text);
        //                        }

        //                        BL_Task_Upload objUpload = new BL_Task_Upload();
        //                        if (dbFlag == 1)
        //                        {
        //                            objUpload.ServerType = "ORACLE";
        //                            objUpload.UploadFilePath = UploadFilePath;
        //                            objUpload.BatchFilePath = HttpContext.Current.Server.MapPath(@"Files\Upload\ControlFiles\");
        //                            objUpload.ControlFilePath = HttpContext.Current.Server.MapPath(@"Files\Upload\ControlFiles\");
        //                            objUpload.ErrorLogFilePath = HttpContext.Current.Server.MapPath(@"Files\Upload\ErrorLogs\");

        //                        }
        //                        else if (dbFlag == 2)
        //                        {
        //                            objUpload.ServerType = "SQL";
        //                            objUpload.ControlFilePath = DBServerIP + DBServerControlFilePath;
        //                            objUpload.ErrorLogFilePath = DBServerIP + DBServerErrorFilePath;
        //                            objUpload.UploadFilePath = DBServerIP + DBServerUploadFilePath;

        //                        }
        //                        objUpload.ConnectionString = ConfigurationManager.ConnectionStrings["ReconConnection_" + HttpContext.Current.Session["FinId"].ToString()].ConnectionString;
        //                        objUpload.UploadFileName = sublst.FileName;
        //                        objUpload.ErrorLogFileName = sublst.FileName;
        //                        objUpload.ControlFileName = sublst.FileName;
        //                        objUpload.TableName = UploadTblName;
        //                       // objUpload.TableName = "RECON_" + sublst.EntityId + "_UPLOAD_" + sublst.FinId;
        //                        objUpload.UploadSeperator = char.Parse(UploadSeperator);
        //                        objUpload.FieldNames = TableFields + ",FILENAME" + (dt.Rows[0]["TXN_VIEWER_FLAG"].ToString() == "Y" ? ",RESERVE_15" : "");
        //                        objUpload.StartUploadEngine();
        //                        if (objUpload.ErrorMsg != string.Empty)
        //                        {
        //                            Qry = "DELETE FROM " + UploadTblName + " WHERE FILENAME='" + sublst.FileName + "'";

        //                            if (dbFlag == 1)
        //                            {
        //                                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //                                DAL.ExecuteDML(Qry, CommandType.Text);
        //                            }
        //                            else if (dbFlag == 2)
        //                            {
        //                                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //                                DAL.ExecuteDML(Qry, CommandType.Text);
        //                            }
        //                            sublst.ErrorMsg = objUpload.ErrorMsg;
        //                            sublst.IsValid = false;
        //                        }
        //                        else
        //                        {
        //                            try
        //                            {
        //                                if (dbFlag == 1)
        //                                {

        //                                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //                                //    //DAL.BeginTransaction();
        //                                //    OracleParameter[] param = new OracleParameter[6];
        //                                //    param[0] = new OracleParameter("v_FinId", sublst.FinId);
        //                                //    param[1] = new OracleParameter("v_EntityId", dt.Rows[0]["ENTITY_ID"].ToString());
        //                                //    param[2] = new OracleParameter("v_FileName", sublst.FileName);
        //                                //    param[3] = new OracleParameter("v_UploadTbl", UploadTblName);
        //                                //    param[4] = new OracleParameter("v_ErrorMsg", OracleType.VarChar, 5000);
        //                                //    param[5] = new OracleParameter("v_PFinId ", HttpContext.Current.Session["PFinId"].ToString());
        //                                //    param[4].Direction = ParameterDirection.Output;
        //                                //    DAL.ExecuteDML("Proc_Upload_Engine", CommandType.StoredProcedure, param);
        //                                //    if (param[4].Value.ToString().Trim().Equals(""))
        //                                //    {
        //                                        Qry = "INSERT INTO RECON_UPLOADINFO(FIN_ID,ENTITY_ID,FNAME,FDATE,TOTAL_REC_COUNT,UPLOAD_REC_COUNT,REJECT_REC_COUNT,UPLOADDATE,STATUS,IS_BATCH)";
        //                                        Qry = Qry + "VALUES('" + sublst.FinId + "','" + dt.Rows[0]["ENTITY_ID"].ToString() + "','" + sublst.FileName + "','" + Convert.ToDateTime(dt.Rows[0]["FDATE"]).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["EXTRACT_REC_COUNT"].ToString() + "','" + objUpload.UploadedRecordCount + "','" + (Convert.ToInt64(dt.Rows[0]["EXTRACT_REC_COUNT"].ToString()) - objUpload.UploadedRecordCount) + "',(Select sysdate from dual),'Uploaded','N')";
        //                                        DAL.ExecuteDML(Qry, CommandType.Text);
        //                                }
        //                                    //else
        //                                    //{
        //                                    //    Qry = "DELETE FROM " + UploadTblName + " WHERE FILENAME='" + sublst.FileName + "'";
        //                                    //    DAL.ExecuteDML(Qry, CommandType.Text);
        //                                    //    sublst.ErrorMsg = param[4].Value.ToString();
        //                                    //    sublst.IsValid = false;
        //                                    //}
        //                                //}
        //                                else if (dbFlag == 2)
        //                                {
        //                                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //                                //    //DAL.BeginTransaction();
        //                                //    SqlParameter[] param = new SqlParameter[5];
        //                                //    param[0] = new SqlParameter("@FinId", sublst.FinId);
        //                                //    param[1] = new SqlParameter("@EntityId", dt.Rows[0]["ENTITY_ID"].ToString());
        //                                //    param[2] = new SqlParameter("@FileName", sublst.FileName);
        //                                //    param[3] = new SqlParameter("@TableName", UploadTblName);
        //                                //    param[4] = new SqlParameter("@ErrorMsg", SqlDbType.VarChar, 5000);
        //                                //    //param[5] = new SqlParameter("@PFinId", HttpContext.Current.Session["PFinId"].ToString());
        //                                //    param[4].Direction = ParameterDirection.Output;
        //                                //    DAL.ExecuteDML("Proc_Upload_Engine", CommandType.StoredProcedure, param);
        //                                //    if (param[4].Value.ToString().Trim().Equals(""))
        //                                //    {
        //                                    Qry = "INSERT INTO RECON_UPLOADINFO(FIN_ID,ENTITY_ID,FNAME,FDATE,TOTAL_REC_COUNT,UPLOAD_REC_COUNT,REJECT_REC_COUNT,UPLOADDATE,STATUS,IS_BATCH)";
        //                                    Qry = Qry + "VALUES('" + sublst.FinId + "','" + dt.Rows[0]["ENTITY_ID"].ToString() + "','" + sublst.FileName + "','" + Convert.ToDateTime(dt.Rows[0]["FDATE"]).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["EXTRACT_REC_COUNT"].ToString() + "','" + objUpload.UploadedRecordCount + "','" + (Convert.ToInt64(dt.Rows[0]["EXTRACT_REC_COUNT"].ToString()) - objUpload.UploadedRecordCount) + "',GETDATE(),'Uploaded','N')";
        //                                    DAL.ExecuteDML(Qry, CommandType.Text);
        //                                }
        //                                //    else
        //                                //    {
        //                                //        Qry = "DELETE FROM " + UploadTblName + " WHERE FILENAME='" + sublst.FileName + "'";
        //                                //        DAL.ExecuteDML(Qry, CommandType.Text);
        //                                //        sublst.ErrorMsg = param[4].Value.ToString();
        //                                //        sublst.IsValid = false;
        //                                //    }
        //                                //}
        //                                createDirectory(new string[] { sublst.FileDate }, @"Files\Upload\ProcessedFiles\");
        //                                CutPasteFile(sublst.FileName, UploadFilePath, UploadProcessedFilePath + sublst.FileDate + @"\");
        //                            }
        //                            catch (Exception Ex)
        //                            {
        //                                Qry = "DELETE FROM " + UploadTblName + " WHERE FILENAME='" + sublst.FileName + "'";
        //                                if (dbFlag == 1)
        //                                {
        //                                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //                                    DAL.ExecuteDML(Qry, CommandType.Text);
        //                                }
        //                                else if (dbFlag == 2)
        //                                {
        //                                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //                                    DAL.ExecuteDML(Qry, CommandType.Text);
        //                                }
        //                                sublst.ErrorMsg = Ex.Message;
        //                                sublst.IsValid = false;
        //                            }
        //                        }
        //                        dt.Dispose();
        //                        dt.Reset();
        //                    }
        //                    else
        //                    {
        //                        sublst.ErrorMsg = "File is not Extracted";
        //                        sublst.IsValid = false;
        //                    }
        //                }
        //            }
        //            try
        //            {
        //                if (dbFlag == 1)
        //                {
        //                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //                    DAL.ExecuteDML("Proc_Upload_Batch", CommandType.StoredProcedure);
        //                }
        //                else if (dbFlag == 2)
        //                {
        //                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
        //                    DAL.ExecuteDML("Proc_Upload_Batch", CommandType.StoredProcedure);
        //                }
        //            }
        //            catch (Exception EX)
        //            {
        //                Write("Exception in Reconciliation Page:-" + EX.Message + "...!");
        //            }
        //            GetExtractUploadDetails("Upload", gv);
        //            //Setting Error and Success Message
        //            foreach (var SubItem in lstFiles)
        //            {
        //                foreach (GridViewRow gr in gv.Rows)
        //                {
        //                    LinkButton lbtn = ((LinkButton)gr.FindControl("lbtnFileName"));
        //                    if (lbtn.Text.Trim() == SubItem.FileName)
        //                    {
        //                        HtmlTableCell tc = (HtmlTableCell)gr.FindControl("tdStatus");
        //                        if (tc.InnerText.Trim().Replace("\r\n", "") != "Uploaded")
        //                        {
        //                            if (SubItem.IsValid)
        //                                tc.InnerHtml = "<span style='color:green;font-weight: bold;'>" + SubItem.ErrorMsg + "</span>";
        //                            else
        //                                tc.InnerHtml = "<span style='color:red;font-weight: bold;'>" + SubItem.ErrorMsg + "</span>";
        //                        }
        //                    }

        //                }
        //            }

        //        }
        //    }
        //    else
        //    {
        //        return "No Files Available";
        //    }
        //    return "";
        //}
        public string Upload(GridView gv)
        {
            int dbFlag = 0;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                dbFlag = 1;
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                dbFlag = 2;

            DataTable dt = new DataTable();
            string UploadSeperator = string.Empty;
            string UploadTblName = string.Empty;
            string TableFields = string.Empty;
            string DBServerIP = string.Empty;
            string DBServerUploadFilePath = string.Empty;
            string DBServerControlFilePath = string.Empty;
            string DBServerErrorFilePath = string.Empty;
            if (gv.Rows.Count > 0)
            {
                List<List_Files_Details> lstFiles = new List<List_Files_Details>();
                foreach (GridViewRow gvRow in gv.Rows)
                {
                    if (((CheckBox)gvRow.FindControl("chkFiles")).Checked)
                    {
                        List_Files_Details objFiles = new List_Files_Details();
                        LinkButton lbtn = ((LinkButton)gvRow.FindControl("lbtnFileName"));
                        objFiles.FileName = lbtn.Text;
                        lstFiles.Add(objFiles);
                    }
                }
               
                //Check File is extracted or already uploaded
                if (lstFiles.Count > 0)
                {
                    var FileList = String.Join("','", (from a in lstFiles orderby a.FileName ascending select a.FileName).ToArray());
                    Qry = "Select DISTINCT FNAME,ENTITY_ID,STATUS from RECON_UPLOADINFO WHERE FNAME IN('" + FileList.ToString() + "')";
                    if (dbFlag == 1)
                    {
                        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                        DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                    }
                    else if (dbFlag == 2)
                    {
                        SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                        DAL.ReturnDataTable(Qry, CommandType.Text, dt);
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
                    //if (dbFlag == 1)
                    //{
                    //    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    //    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                    //}
                    //else if (dbFlag == 2)
                    //{
                    //    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    //    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                    //}
                }
                else
                    return "No files are selected";


                //Check File is doing upload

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
                        if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                        {
                            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                            Qry = "INSERT INTO RECON_UPLOADINFO(FIN_ID,FNAME,UPLOADDATE,STATUS,USER_NAME)";
                            Qry = Qry + "VALUES('" + sublst.FinId + "','" + sublst.FileName + "',(Select sysdate from dual),'PROGRESS','" + HttpContext.Current.Session["UserName"].ToString() + "')";
                            DAL.ExecuteDML(Qry, CommandType.Text);
                        }
                        else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                        {
                            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                            Qry = "INSERT INTO RECON_UPLOADINFO(FIN_ID,FNAME,UPLOADDATE,STATUS,USER_NAME)";
                            Qry = Qry + "VALUES('" + sublst.FinId + "','" + sublst.FileName + "',GETDATE(),'PROGRESS','" + HttpContext.Current.Session["UserName"].ToString() + "')";
                            DAL.ExecuteDML(Qry, CommandType.Text);
                        }

                    }
                }
                if (lstFiles.Count > 0)
                {
                    dt = new DataTable();
                    foreach (var sublst in lstFiles)
                    {
                        if (sublst.ErrorMsg.Equals(""))
                        {
                            Qry = "SELECT ENTITY_ID,FDATE,FILE_ID,SUM(EXTRACT_REC_COUNT) AS EXTRACT_REC_COUNT,(SELECT TXN_VIEWER_FLAG FROM RECON_ENTITY WHERE ENTITY_ID=A.ENTITY_ID) AS TXN_VIEWER_FLAG FROM RECON_EXTRACTINFO A WHERE UPLOAD_FNAME='" + sublst.FileName + "' GROUP BY A.ENTITY_ID,A.FDATE,A.FILE_ID";
                            if (dbFlag == 1)
                            {
                                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                            }
                            else if (dbFlag == 2)
                            {
                                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                            }

                            if (dt.Rows.Count == 0)
                            {
                                sublst.ErrorMsg = "Selected file are not extracted";
                                sublst.IsValid = false;
                                continue;
                            }
                            Qry = "";
                            Qry = "SELECT ENTITY_NAME FROM RECON_ENTITY WHERE ENTITY_ID='" + dt.Rows[0][0].ToString() + "'";                           
                            if (dbFlag == 1)
                            {
                                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                            }
                            else if (dbFlag == 2)
                            {
                                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                            }
                            if (dt.Rows.Count > 0)
                            {
                                //Fetching Upload Seperator
                                Qry = "Select DISTINCT UPLOAD_SEPERATOR_CHAR FROM RECON_CONFIG_FILE_STRUCTURE WHERE FILE_ID='" + dt.Rows[0]["FILE_ID"].ToString() + "' AND RECORD_TYPE='D'";
                                if (dbFlag == 1)
                                {
                                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                                    UploadSeperator = DAL.ReturnScalar(Qry, CommandType.Text);
                                }
                                else if (dbFlag == 2)
                                {
                                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                    UploadSeperator = DAL.ReturnScalar(Qry, CommandType.Text);
                                }
                                if (UploadSeperator.Equals(""))
                                {
                                    sublst.ErrorMsg = "Upload Seperator is empty";
                                    sublst.IsValid = false;
                                    continue;
                                }

                                //==============================Adding newly
                                //Fetching Upload TableName
                                /* Qry = "SELECT DISTINCT ENTITY_UPLOAD_TBLNAME FROM RECON_ENTITY WHERE ENTITY_ID='" + dt.Rows[0]["ENTITY_ID"].ToString() + "' ";
                                 if (dbFlag ==1)
                                 {
                                     OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                                     UploadTblName = DAL.ReturnScalar(Qry, CommandType.Text);
                                 }
                                 else if (dbFlag ==2)
                                 {
                                     SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                     UploadTblName = DAL.ReturnScalar(Qry, CommandType.Text);
                                 }
                                 if (UploadTblName.Equals(""))
                                 {
                                     sublst.ErrorMsg = "Upload Table Name is empty";
                                     sublst.IsValid = false;
                                     continue;
                                 }*/
                                //==============================
                                UploadTblName = "RECON_UPLOAD";
                                //Fetching Upload Table Fields
                                if (dbFlag == 1)
                                {
                                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                                    //Below commented query due to order has been fetched based on B.field_order instead of A.Map_ID  as on 02-03-15 by Gopi
                                    Qry = " SELECT listagg(TBL_FIELD,',') within group (order by A.FIELD_ID,A.MAP_ID DESC ) as elements FROM RECON_CONFIG_FILE_FIELD_MAP A INNER JOIN RECON_CONFIG_FILE_FIELD B ON  A.FILE_ID=B.FILE_ID AND A.FIELD_ID=B.UNIQUE_ID WHERE A.FIN_ID='" + sublst.FinId + "' AND ENTITY_ID='" + dt.Rows[0]["ENTITY_ID"].ToString() + "' AND A.FILE_ID='" + dt.Rows[0]["FILE_ID"].ToString() + "' AND A.RECORD_TYPE='D'";
                                    //Qry = " SELECT listagg(TBL_FIELD,',') within group (order by A.MAP_ID) as elements FROM RECON_CONFIG_FILE_FIELD_MAP A INNER JOIN RECON_CONFIG_FILE_FIELD B ON  A.FILE_ID=B.FILE_ID AND A.FIELD_ID=B.UNIQUE_ID WHERE A.FIN_ID='" + sublst.FinId + "' AND ENTITY_ID='" + dt.Rows[0]["ENTITY_ID"].ToString() + "' AND A.FILE_ID='" + dt.Rows[0]["FILE_ID"].ToString() + "' AND A.RECORD_TYPE='D'";
                                    TableFields = DAL.ReturnScalar(Qry, CommandType.Text);
                                }
                                else if (dbFlag == 2)
                                {
                                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                    Qry = "DECLARE @Rows varchar(max)";
                                    Qry = Qry + " SELECT @Rows=COALESCE(@Rows + ',', '') + TBL_FIELD FROM RECON_CONFIG_FILE_FIELD_MAP A INNER JOIN RECON_CONFIG_FILE_FIELD B ON  A.FILE_ID=B.FILE_ID AND A.FIELD_ID=B.UNIQUE_ID INNER JOIN RECON_FINANCIAL C ON A.FIN_ID=C.FIN_ID WHERE (A.FIN_ID='" + sublst.FinId + "' OR C.PFIN_ID='" + sublst.FinId + "') AND ENTITY_ID='" + dt.Rows[0]["ENTITY_ID"].ToString() + "' AND A.FILE_ID='" + dt.Rows[0]["FILE_ID"].ToString() + "' AND A.RECORD_TYPE='D' ORDER BY A.FIELD_ID,A.MAP_ID DESC";
                                    Qry = Qry + " SELECT @Rows";
                                    TableFields = DAL.ReturnScalar(Qry, CommandType.Text);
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
                                Qry = "DELETE FROM " + UploadTblName + " WHERE FILENAME='" + sublst.FileName + "'";
                                if (dbFlag == 1)
                                {
                                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                                    DAL.ExecuteDML(Qry, CommandType.Text);
                                }
                                else if (dbFlag == 2)
                                {
                                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                    DAL.ExecuteDML(Qry, CommandType.Text);
                                }

                                BL_Task_Upload objUpload = new BL_Task_Upload();
                                if (dbFlag == 1)
                                {
                                    objUpload.ServerType = "ORACLE";
                                    objUpload.UploadFilePath = UploadFilePath;
                                    objUpload.BatchFilePath = HttpContext.Current.Server.MapPath(@"Files\Upload\ControlFiles\");
                                    objUpload.ControlFilePath = HttpContext.Current.Server.MapPath(@"Files\Upload\ControlFiles\");
                                    objUpload.ErrorLogFilePath = HttpContext.Current.Server.MapPath(@"Files\Upload\ErrorLogs\");
                                }
                                else if (dbFlag == 2)
                                {
                                    objUpload.ServerType = "SQL";
                                    objUpload.ControlFilePath = DBServerIP + DBServerControlFilePath;
                                    objUpload.ErrorLogFilePath = DBServerIP + DBServerErrorFilePath;
                                    objUpload.UploadFilePath = DBServerIP + DBServerUploadFilePath;
                                }
                                objUpload.ConnectionString = ConfigurationManager.ConnectionStrings["ReconConnection_" + HttpContext.Current.Session["FinId"].ToString()].ConnectionString;
                                objUpload.UploadFileName = sublst.FileName;
                                objUpload.ErrorLogFileName = sublst.FileName;
                                objUpload.ControlFileName = sublst.FileName;
                                objUpload.TableName = UploadTblName;
                                // objUpload.TableName = "RECON_" + sublst.EntityId + "_UPLOAD_" + sublst.FinId;
                                objUpload.UploadSeperator = char.Parse(UploadSeperator);
                                //objUpload.FieldNames = TableFields + ",FILENAME" + (dt.Rows[0]["TXN_VIEWER_FLAG"].ToString() == "Y" ? ",RESERVE_15" : "");
                                objUpload.FieldNames = TableFields + ",FILENAME";
                                objUpload.StartUploadEngine();
                                if (objUpload.ErrorMsg != string.Empty)
                                {
                                    Qry = "DELETE FROM " + UploadTblName + " WHERE FILENAME='" + sublst.FileName + "'";
                                    if (dbFlag == 1)
                                    {
                                        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                                        DAL.ExecuteDML(Qry, CommandType.Text);
                                    }
                                    else if (dbFlag == 2)
                                    {
                                        SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                        DAL.ExecuteDML(Qry, CommandType.Text);
                                    }
                                    sublst.ErrorMsg = objUpload.ErrorMsg;
                                    sublst.IsValid = false;
                                }
                                else
                                {
                                    try
                                    {
                                        if (dbFlag == 1)
                                        {
                                            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                                            Qry = "UPDATE RECON_UPLOADINFO SET TOTAL_REC_COUNT='" + dt.Rows[0]["EXTRACT_REC_COUNT"].ToString() + "',UPLOAD_REC_COUNT='" + objUpload.UploadedRecordCount + "',REJECT_REC_COUNT='" + (Convert.ToInt64(dt.Rows[0]["EXTRACT_REC_COUNT"].ToString()) - objUpload.UploadedRecordCount) + "',STATUS='Uploaded',IS_BATCH='N',FDATE='" + Convert.ToDateTime(dt.Rows[0]["FDATE"]).ToString("dd-MMM-yyyy") + "',ENTITY_ID='" + dt.Rows[0]["ENTITY_ID"].ToString() + "' WHERE FNAME='" + sublst.FileName + "' AND FIN_ID='" + sublst.FinId + "'";
                                            DAL.ExecuteDML(Qry, CommandType.Text);
                                        }
                                        else if (dbFlag == 2)
                                        {
                                            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                            Qry = "UPDATE RECON_UPLOADINFO SET TOTAL_REC_COUNT='" + dt.Rows[0]["EXTRACT_REC_COUNT"].ToString() + "',UPLOAD_REC_COUNT='" + objUpload.UploadedRecordCount + "',REJECT_REC_COUNT='" + (Convert.ToInt64(dt.Rows[0]["EXTRACT_REC_COUNT"].ToString()) - objUpload.UploadedRecordCount) + "',STATUS='Uploaded',IS_BATCH='N',,FDATE='" + Convert.ToDateTime(dt.Rows[0]["FDATE"]).ToString("dd-MMM-yyyy") + "',ENTITY_ID='"+dt.Rows[0]["ENTITY_ID"].ToString()+"' WHERE FNAME='" + sublst.FileName + "' AND FIN_ID='" + sublst.FinId + "'";
                                            DAL.ExecuteDML(Qry, CommandType.Text);
                                        }
                                        //Edited by sasi on 29122015 .... Becase date wise file is not storing in folder.
                                        //createDirectory(new string[] { sublst.FileDate }, @"Files\Upload\ProcessedFiles\");
                                        //CutPasteFile(sublst.FileName, UploadFilePath, UploadProcessedFilePath + sublst.FileDate + @"\");
                                        createDirectory(new string[] { Convert.ToDateTime(dt.Rows[0]["FDATE"]).ToString("dd-MMM-yyyy") }, @"Files\Upload\ProcessedFiles\");
                                        CutPasteFile(sublst.FileName, UploadFilePath, UploadProcessedFilePath + Convert.ToDateTime(dt.Rows[0]["FDATE"]).ToString("dd-MMM-yyyy") + @"\");
                                    }
                                    catch (Exception Ex)
                                    {
                                        Qry = "DELETE FROM " + UploadTblName + " WHERE FILENAME='" + sublst.FileName + "'";
                                        if (dbFlag == 1)
                                        {
                                            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                                            DAL.ExecuteDML(Qry, CommandType.Text);
                                        }
                                        else if (dbFlag == 2)
                                        {
                                            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                            DAL.ExecuteDML(Qry, CommandType.Text);
                                        }
                                        sublst.ErrorMsg = Ex.Message;
                                        sublst.IsValid = false;
                                    }
                                }
                                dt.Dispose();
                                dt.Reset();
                            }
                            else
                            {
                                sublst.ErrorMsg = "File is not Extracted";
                                sublst.IsValid = false;
                            }
                        }
                    }
                    try
                    {
                        if (dbFlag == 1)
                        {
                            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                            Write("Proc_Upload_Batch:-Starts to Execute...!");
                            DAL.ExecuteDML("Proc_Upload_Batch", CommandType.StoredProcedure);
                            Write("Proc_Upload_Batch:-Starts to Executed Successfully...!");
                        }
                        else if (dbFlag == 2)
                        {
                            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                            Write("Proc_Upload_Batch:-Starts to Execute...!");
                            DAL.ExecuteDML("Proc_Upload_Batch", CommandType.StoredProcedure);
                            Write("Proc_Upload_Batch:-Starts to Executed Successfully...!");
                        }
                    }
                    catch (Exception EX)
                    {
                        Write("Exception in Upload Page Proc_Upload_Batch Procedure:-" + EX.Message + "...!");
                        return "";
                    }
                    GetExtractUploadDetails("Upload", gv);
                    //Setting Error and Success Message
                    foreach (var SubItem in lstFiles)
                    {
                        foreach (GridViewRow gr in gv.Rows)
                        {
                            LinkButton lbtn = ((LinkButton)gr.FindControl("lbtnFileName"));
                            if (lbtn.Text.Trim() == SubItem.FileName)
                            {
                                HtmlTableCell tc = (HtmlTableCell)gr.FindControl("tdStatus");
                                if (tc.InnerText.Trim().Replace("\r\n", "") != "Uploaded")
                                {
                                    if (SubItem.IsValid)
                                        tc.InnerHtml = "<span style='color:green;font-weight: bold;'>" + SubItem.ErrorMsg + "</span>";
                                    else
                                        tc.InnerHtml = "<span style='color:red;font-weight: bold;'>" + SubItem.ErrorMsg + "</span>";
                                }
                            }

                        }
                    }

                }
            }
            else
            {
                return "No Files Available";
            }
            return "";
        }
        public string Upload_Checker(GridView gv, string ApproveReject, string Reason, string remarks)
        {
            int dbFlag = 0;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                dbFlag = 1;
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                dbFlag = 2;

            DataTable dt = new DataTable();
            string UploadSeperator = string.Empty;
            string UploadTblName = string.Empty;
            string TableFields = string.Empty;
            string DBServerIP = string.Empty;
            string DBServerUploadFilePath = string.Empty;
            string DBServerControlFilePath = string.Empty;
            string DBServerErrorFilePath = string.Empty;
            if (gv.Rows.Count > 0)
            {
                List<List_Files_Details> lstFiles = new List<List_Files_Details>();
                foreach (GridViewRow gvRow in gv.Rows)
                {
                    if (((CheckBox)gvRow.FindControl("chkFiles")).Checked)
                    {
                        List_Files_Details objFiles = new List_Files_Details();
                        LinkButton lbtn = ((LinkButton)gvRow.FindControl("lbtnFileName"));
                        objFiles.FileName = lbtn.Text;
                        lstFiles.Add(objFiles);
                    }
                }
                //Check File is extracted or already uploaded
                if (lstFiles.Count > 0)
                {
                    var FileList = String.Join("','", (from a in lstFiles orderby a.FileName ascending select a.FileName).ToArray());
                    //Qry = "Select DISTINCT FNAME from RECON_UPLOADINFO_VIEW WHERE FNAME IN('" + FileList.ToString() + "')";
                    Qry = "Select DISTINCT FNAME from RECON_UPLOADINFO_TEMP WHERE FNAME IN('" + FileList.ToString() + "')";
                    if (dbFlag == 1)
                    {
                        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                        DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                    }
                    else if (dbFlag == 2)
                    {
                        SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                        DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                    }
                    (from t in dt.AsEnumerable()
                     join x in lstFiles on t.Field<string>("FNAME") equals x.FileName
                     select x).ToList().ForEach(x => { x.ErrorMsg = "File is already uploaded"; });
                    dt.Dispose();
                    dt.Reset();
                }
                else
                    return "No files are selected";

                if (lstFiles.Count > 0)
                {
                    foreach (var sublst in lstFiles)
                    {
                        if (dbFlag == 1)
                        {
                            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                            //Qry = "INSERT INTO RECON_UPLOADINFO(FIN_ID,ENTITY_ID,FNAME,FDATE,TOTAL_REC_COUNT,UPLOAD_REC_COUNT,REJECT_REC_COUNT,UPLOADDATE,STATUS,IS_BATCH)";
                            //Qry = Qry + "VALUES('" + sublst.FinId + "','" + dt.Rows[0]["ENTITY_ID"].ToString() + "','" + sublst.FileName + "','" + Convert.ToDateTime(dt.Rows[0]["FDATE"]).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["EXTRACT_REC_COUNT"].ToString() + "','" + objUpload.UploadedRecordCount + "','" + (Convert.ToInt64(dt.Rows[0]["EXTRACT_REC_COUNT"].ToString()) - objUpload.UploadedRecordCount) + "',(Select sysdate from dual),'Uploaded','N')";
                            //DAL.ExecuteDML(Qry, CommandType.Text);
                            if (HttpContext.Current.Session["MODE"].ToString() == "C")
                            {
                                //Qry = "UPDATE RECON_UPLOADINFO_TEMP SET FLAG ='Y', MC_STATUS ='" + ApproveReject + "',CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + Reason + "',REMARKS='" + remarks + "' WHERE FLAG ='N' AND FNAME='" + FileName + "'";
                                Qry = "UPDATE RECON_UPLOADINFO_TEMP SET FLAG ='Y', MC_STATUS ='" + ApproveReject + "',CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + Reason + "',REMARKS='" + remarks + "' WHERE FLAG ='N'";
                                DAL.ExecuteDML(Qry, CommandType.Text);

                                //Qry = "DELETE RECON_UPLOADINFO WHERE FNAME='" + FileName + "'";
                                Qry = "DELETE RECON_UPLOADINFO";
                                DAL.ExecuteDML(Qry, CommandType.Text);

                                if (ApproveReject == "A")
                                {
                                    Qry = "INSERT INTO RECON_UPLOADINFO";
                                    //Qry = Qry + "(SELECT * FROM RECON_UPLOADINFO_TEMP WHERE FNAME ='" + FileName + "' AND FLAG='Y' AND MC_STATUS ='" + ApproveReject + "' AND CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "' AND REASON_CODE='" + Reason + "' AND (REMARKS IS NULL OR REMARKS='" + remarks + "'))";
                                    Qry = Qry + "(SELECT * FROM RECON_UPLOADINFO_TEMP WHERE FLAG='Y' AND MC_STATUS ='" + ApproveReject + "' AND CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' AND AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "' AND REASON_CODE='" + Reason + "' AND (REMARKS IS NULL OR REMARKS='" + remarks + "'))";
                                    DAL.ExecuteDML(Qry, CommandType.Text);
                                }
                                if (ApproveReject == "R")
                                {
                                    //Qry = "UPDATE RECON_UPLOADINFO SET FLAG='R', MC_STATUS ='" + ApproveReject + "',CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + Reason + "',REMARKS='" + remarks + "' WHERE FLAG ='N' AND FNAME='" + FileName + "' ";
                                    Qry = "UPDATE RECON_UPLOADINFO SET FLAG='R', MC_STATUS ='" + ApproveReject + "',CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + Reason + "',REMARKS='" + remarks + "' WHERE FLAG ='N'";
                                    DAL.ExecuteDML(Qry, CommandType.Text);
                                }
                            }
                        }
                        else if (dbFlag == 2)
                        {
                            //SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                            //Qry = "INSERT INTO RECON_UPLOADINFO(FIN_ID,ENTITY_ID,FNAME,FDATE,TOTAL_REC_COUNT,UPLOAD_REC_COUNT,REJECT_REC_COUNT,UPLOADDATE,STATUS,IS_BATCH)";
                            //Qry = Qry + "VALUES('" + sublst.FinId + "','" + dt.Rows[0]["ENTITY_ID"].ToString() + "','" + sublst.FileName + "','" + Convert.ToDateTime(dt.Rows[0]["FDATE"]).ToString("dd-MMM-yyyy") + "','" + dt.Rows[0]["EXTRACT_REC_COUNT"].ToString() + "','" + objUpload.UploadedRecordCount + "','" + (Convert.ToInt64(dt.Rows[0]["EXTRACT_REC_COUNT"].ToString()) - objUpload.UploadedRecordCount) + "',GETDATE(),'Uploaded','N')";
                            //DAL.ExecuteDML(Qry, CommandType.Text);
                        }
                    }
                    GetExtractUploadDetails("Upload", gv);
                    //Setting Error and Success Message
                    foreach (var SubItem in lstFiles)
                    {
                        foreach (GridViewRow gr in gv.Rows)
                        {
                            LinkButton lbtn = ((LinkButton)gr.FindControl("lbtnFileName"));
                            if (lbtn.Text.Trim() == SubItem.FileName)
                            {
                                HtmlTableCell tc = (HtmlTableCell)gr.FindControl("tdStatus");
                                if (tc.InnerText.Trim().Replace("\r\n", "") != "Uploaded")
                                {
                                    if (SubItem.IsValid)
                                        tc.InnerHtml = "<span style='color:green;font-weight: bold;'>" + SubItem.ErrorMsg + "</span>";
                                    else
                                        tc.InnerHtml = "<span style='color:red;font-weight: bold;'>" + SubItem.ErrorMsg + "</span>";
                                }
                            }

                        }
                    }
                }
            }
            else
            {
                return "No Files Available";
            }
            return "";
        }
        public void IsValidFile(ref List<List_Files_Details> RefFileList)
        {
            try
            {
                Write("Extraction->BL->FileValidation->Start");
                DataTable dtFileName = new DataTable();
                Qry = "Select A.FIN_ID, ENTITY_ID,SOURCE_ID,DT_FILENAME_IN,DT_INPUT_FORMAT,DT_OUTPUT_FORMAT,DT_STARTPOS,DT_FLDPLACE,DT_DELIMETER,DT_REC_DESC,DT_IDENTIFIER,DT_CONTAIN_LINE,DT_READLINES_LIMIT,IP_FILENAME_IN,IP_FILE_IDENTIFIER,IP_STARTPOS,IP_LEN,IP_FLDPLACE,IP_DELIMETER,IP_REC_DESC,IP_CONTAIN_LINE,IP_READLINES_LIMIT,UPPER(REPLACE(IP_EXTENSION,'.','')) AS IP_EXTENSION,IP_CHECK_DB,IP_DB_NAME,IP_DB_FLD,UPPER(OP_FILE_IDENTIFIER) AS OP_FILE_IDENTIFIER,OP_STARTPOS,UPPER(REPLACE(OP_EXTENSION,'.','')) AS OP_EXTENSION,(Select TXN_VIEWER_FLAG from recon_entity where entity_id=a.entity_id and FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' OR PFIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "')) as TXN_VIEWER_FLAG from RECON_ENTITY_FILE_CONFIG A WHERE A.FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' OR PFIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "')";
                Qry = Qry + "GROUP BY A.FIN_ID, ENTITY_ID,SOURCE_ID,DT_FILENAME_IN,DT_INPUT_FORMAT,DT_OUTPUT_FORMAT,DT_STARTPOS,DT_FLDPLACE,DT_DELIMETER,DT_REC_DESC,DT_IDENTIFIER,DT_CONTAIN_LINE,DT_READLINES_LIMIT,IP_FILENAME_IN,IP_FILE_IDENTIFIER,IP_STARTPOS,IP_LEN,IP_FLDPLACE,IP_DELIMETER,IP_REC_DESC,IP_CONTAIN_LINE,IP_READLINES_LIMIT, IP_EXTENSION,IP_CHECK_DB,IP_DB_NAME,IP_DB_FLD,OP_FILE_IDENTIFIER,OP_STARTPOS,OP_EXTENSION,entity_id";
                Write("Extraction->FileValidation->Query->" + Qry);

                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dtFileName);
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dtFileName);
                }
                DataRow[] drFileName = dtFileName.Select("IP_FILENAME_IN='FN'");
                DataRow[] drFileContent = dtFileName.Select("IP_FILENAME_IN='FC'");
                //Check Condition for FileName
                #region FileNameIdentifier
                if (drFileName.Length > 0)
                {
                    Write("Extraction->FileValidation->Identifier in FileName->Start");
                    foreach (DataRow dr in drFileName)
                    {
                        foreach (var SubLst in RefFileList)
                        {
                            //Checking File Length and Extension
                            //if (Path.GetFileNameWithoutExtension(SubLst.FileName).Length > Convert.ToInt16(dr["IP_LEN"].ToString()) && Path.GetExtension(SubLst.FileName).Replace(".", "").ToUpper() == dr["IP_EXTENSION"].ToString())
                            //{
                            //Not Check in DB
                            if (dr["IP_CHECK_DB"].ToString() == "0")
                            {
                                try
                                {
                                    if (SubLst.FileName.Substring(Convert.ToInt16(dr["IP_STARTPOS"].ToString()) - 1, Convert.ToInt16(dr["IP_LEN"].ToString())) == dr["IP_FILE_IDENTIFIER"].ToString().ToUpper())
                                    {
                                        SubLst.FinId = dr["FIN_ID"].ToString();
                                        SubLst.FileId = Convert.ToInt16(dr["SOURCE_ID"].ToString());
                                        SubLst.EntityId = dr["ENTITY_ID"].ToString();
                                        SubLst.TxnViewer = (dr["TXN_VIEWER_FLAG"].ToString() == "Y" ? true : false);
                                        SubLst.FileDate = GetFileDate(SubLst.FileName, dr["DT_FILENAME_IN"].ToString(), dr["DT_INPUT_FORMAT"].ToString(), dr["DT_OUTPUT_FORMAT"].ToString(), dr["DT_STARTPOS"].ToString(), dr["DT_FLDPLACE"].ToString(), dr["DT_DELIMETER"].ToString(), dr["DT_REC_DESC"].ToString(), dr["DT_IDENTIFIER"].ToString(), dr["DT_CONTAIN_LINE"].ToString(), dr["DT_READLINES_LIMIT"].ToString());

                                        if (SubLst.FileDate.Equals(""))
                                            SubLst.ErrorMsg = "Invalid Settlement Date Configuration";
                                        else if (Convert.ToDateTime(DateTime.Now.ToShortDateString()) <= Convert.ToDateTime(SubLst.FileDate))
                                            SubLst.ErrorMsg = "Future date will not be allowed for Extraction Process";
                                        else
                                        {
                                            SubLst.OutFileName = dr["OP_FILE_IDENTIFIER"].ToString() + SubLst.FileDate.Replace("/", "").Replace(".", "").ToUpper() + "." + dr["OP_EXTENSION"].ToString();
                                            // SubLst.OutFileName = SubLst.FileName.Replace(dr["IP_FILE_IDENTIFIER"].ToString().ToUpper(), dr["OP_FILE_IDENTIFIER"].ToString()) + SubLst.FileDate.Replace("/", "").Replace(".", "").Replace("-", "").ToUpper() + "." + dr["OP_EXTENSION"].ToString();
                                            //SubLst.OutFileName = dr["OP_FILE_IDENTIFIER"].ToString() + SubLst.FileName.Substring(Convert.ToInt32(dr["IP_LEN"].ToString()), Convert.ToInt32(dr["DT_STARTPOS"].ToString())) + SubLst.FileDate.Replace("/", "").Replace(".", "").Replace("-", "").ToUpper() + "." + dr["OP_EXTENSION"].ToString();
                                            // SubLst.OutFileName =  SubLst.FileName.Replace(dr["IP_FILE_IDENTIFIER"].ToString().ToUpper(), dr["OP_FILE_IDENTIFIER"].ToString()).Replace(dr["IP_EXTENSION"].ToString(),"") + SubLst.FileDate.Replace("/", "").Replace(".", "").Replace("-", "").ToUpper() + "." + dr["OP_EXTENSION"].ToString();
                                            //suceess 
                                            //SubLst.OutFileName = SubLst.FileName.Replace(dr["IP_FILE_IDENTIFIER"].ToString().ToUpper(), dr["OP_FILE_IDENTIFIER"].ToString()).Replace("." + dr["IP_EXTENSION"].ToString(), "") + "." + dr["OP_EXTENSION"].ToString();

                                            SubLst.IsValid = true;
                                        }
                                    }
                                }
                                catch (Exception Ex) { Ex.ToString(); }
                            }
                            else if (dr["IP_CHECK_DB"].ToString() == "1")
                            {
                                int Cnt = 0;
                                string FinId = string.Empty;
                                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                                {
                                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                                    Qry = "SELECT FIN_ID FROM " + dr["IP_DB_NAME"].ToString() + " WHERE UPPER(" + dr["IP_DB_FLD"].ToString() + ")='" + SubLst.FileName.Substring(Convert.ToInt16(dr["IP_STARTPOS"].ToString()) - 1, Convert.ToInt16(dr["IP_LEN"].ToString())).Trim().ToUpper() + "' and FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' OR PFIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "')";
                                    FinId = DAL.ReturnScalar(Qry, CommandType.Text);
                                    if (FinId != "")
                                    {
                                        Qry = "SELECT NVL(COUNT(1),0) FROM " + dr["IP_DB_NAME"].ToString() + " WHERE UPPER(" + dr["IP_DB_FLD"].ToString() + ")='" + SubLst.FileName.Substring(Convert.ToInt16(dr["IP_STARTPOS"].ToString()) - 1, Convert.ToInt16(dr["IP_LEN"].ToString())).Trim().ToUpper() + "' and '" + dr["FIN_ID"].ToString() + "'='" + FinId + "'";
                                        Cnt = Convert.ToInt16(DAL.ReturnScalar(Qry, CommandType.Text));
                                    }
                                }
                                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                                {
                                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                                    Qry = "SELECT ISNULL(COUNT(1),0) FROM " + dr["IP_DB_NAME"].ToString() + " WHERE UPPER(" + dr["IP_DB_FLD"].ToString() + ")='" + SubLst.FileName.Substring(Convert.ToInt16(dr["IP_STARTPOS"].ToString()) - 1, Convert.ToInt16(dr["IP_LEN"].ToString())).Trim().ToUpper() + "' and FIN_ID IN (SELECT FIN_ID FROM RECON_FINANCIAL WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' OR PFIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "')";
                                    Cnt = Convert.ToInt16(DAL.ReturnScalar(Qry, CommandType.Text));
                                }
                                if (Cnt > 0)
                                {

                                    SubLst.FileId = Convert.ToInt16(dr["SOURCE_ID"].ToString());
                                    SubLst.EntityId = dr["ENTITY_ID"].ToString();
                                    SubLst.TxnViewer = (dr["TXN_VIEWER_FLAG"].ToString() == "Y" ? true : false);
                                    //SubLst.OutFileName = dr["OP_FILE_IDENTIFIER"].ToString() + SubLst.FileDate + "." + dr["OP_EXTENSION"].ToString();
                                    SubLst.FileDate = GetFileDate(SubLst.FileName, dr["DT_FILENAME_IN"].ToString(), dr["DT_INPUT_FORMAT"].ToString(), dr["DT_OUTPUT_FORMAT"].ToString(), dr["DT_STARTPOS"].ToString(), dr["DT_FLDPLACE"].ToString(), dr["DT_DELIMETER"].ToString(), dr["DT_REC_DESC"].ToString(), dr["DT_IDENTIFIER"].ToString(), dr["DT_CONTAIN_LINE"].ToString(), dr["DT_READLINES_LIMIT"].ToString());
                                    if (SubLst.FileDate.Equals(""))
                                        SubLst.ErrorMsg = "Invalid Settlement Date Configuration";
                                    else
                                    {
                                        SubLst.OutFileName = dr["OP_FILE_IDENTIFIER"].ToString() + SubLst.FileDate.Replace("/", "").Replace(".", "").Replace("-", "").ToUpper() + "." + dr["OP_EXTENSION"].ToString();
                                        SubLst.IsValid = true;
                                    }

                                }
                            }
                            //}
                        }
                    }
                }
                #endregion
                //Check Condition for FileContent
                #region FileContentIdentifier
                #endregion
                //Updating Other Conditions
                (from a in RefFileList select a).Where(a => a.FileId == 0 && a.ErrorMsg == "").ToList().ForEach(a => { a.ErrorMsg = "Invalid File"; a.IsValid = false; });
                if (RefFileList.Count > 0)
                {
                    var FileList1 = String.Join("','", (from a in RefFileList orderby a.FileName ascending select a.FileName).ToArray());
                    DataTable dt1 = new DataTable();
                    Qry = "Select DISTINCT UPLOAD_FNAME,ENTITY_ID,STATUS,FNAME From RECON_EXTRACTINFO WHERE FNAME IN('" + FileList1.ToString() + "')";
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
                    if (dt1.Rows.Count > 0)
                    {
                        (from t in dt1.AsEnumerable()
                         join x in RefFileList on t.Field<string>("FNAME") equals x.FileName
                         select x).ToList().ForEach(x => { x.ErrorMsg = "File is already extracted"; x.IsValid = false; });
                    }
                    else
                    {
                        var FileList = String.Join("','", (from a in RefFileList orderby a.OutFileName ascending select a.OutFileName).ToArray());
                        DataTable dt = new DataTable();
                        dt.Columns.Add("UPLOAD_FNAME");
                        dt.Columns.Add("ENTITY_ID");
                        Qry = "Select DISTINCT UPLOAD_FNAME,ENTITY_ID,STATUS From RECON_EXTRACTINFO WHERE UPLOAD_FNAME IN('" + FileList.ToString() + "')";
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
                        if (dt.Rows.Count != 0)
                        {
                            if (!GetXMLNodeValue("XMLRecon.xml", "PREVIOUS_FILE_DEL_ENTITY_ID").Contains(dt.Rows[0]["ENTITY_ID"].ToString()))
                            {
                                (from t in dt.AsEnumerable()
                                 join x in RefFileList on t.Field<string>("UPLOAD_FNAME") equals x.OutFileName
                                 select x).ToList().ForEach(x => { x.ErrorMsg = "File is already extracted"; x.IsValid = false; });
                            }
                            DataRow[] drstatus = dt.Select("STATUS='PROGRESS'");
                            if (drstatus.Length > 0)
                            {
                                DataTable dtstatus = drstatus.CopyToDataTable();
                                dtstatus.AcceptChanges();
                                if (dtstatus.Rows.Count != 0)
                                {
                                    (from t in dtstatus.AsEnumerable()
                                     join x in RefFileList on t.Field<string>("UPLOAD_FNAME") equals x.OutFileName
                                     select x).ToList().ForEach(x => { x.ErrorMsg = "File is Under Extraction Process."; x.IsValid = false; });
                                }
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                Write("Exception Occured!" + ex.Message.ToString());
            }
        }
        private string GetFileDate(string FileName, string DateIn, string InFormat, string OutFormat, string StartPos, string FldPlace, string Delimeter, string RecDesc, string Identifier, string ContainLine, string LineLimit)
        {
            try
            {
                string Date = string.Empty;
                if (DateIn == "FN")

                    Date = FormatDate(InFormat, FileName.Substring(int.Parse(StartPos), InFormat.Length), OutFormat);
                else if (DateIn == "FC")
                {
                }
                return Date;
            }
            catch (Exception Ex)
            {
                Ex.ToString();
                return "";
            }
        }
        public void GetExtractUploadDetails(string OpType, GridView gv)
        {
            try
            {
                string Status = string.Empty;

                DataTable dt = new DataTable();

                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    if (OpType == "Extract")
                        Qry = "Select FNAME as FileName,TOTAL_REC_COUNT as TotalCount,EXTRACT_REC_COUNT as SuccessCount,REJECT_REC_COUNT as RejectedCount,STATUS as Status,to_char(FDATE,'dd-mm-yyyy') as FileDate,'' as \"Size\" From RECON_EXTRACTINFO where to_char(EXTRACTDATE,'dd-mm-yyyy')=to_char(sysdate,'dd-mm-yyyy') and fin_id='" + HttpContext.Current.Session["FinId"].ToString() + "' AND USER_NAME='" + HttpContext.Current.Session["UserName"].ToString() + "'";
                    else if (OpType == "Upload")
                        Qry = "Select FNAME as FileName,TOTAL_REC_COUNT as  TotalCount,UPLOAD_REC_COUNT as  SuccessCount,REJECT_REC_COUNT as  RejectedCount,STATUS,to_char(FDATE,'dd-mm-yyyy') as FileDate,'' as \"Size\" From RECON_UPLOADINFO where to_char(UPLOADDATE,'dd-mm-yyyy')=to_char(sysdate,'dd-mm-yyyy') and fin_id='" + HttpContext.Current.Session["FinId"].ToString() + "' AND USER_NAME='" + HttpContext.Current.Session["UserName"].ToString() + "' AND STATUS!='PROGRESS'";
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);


                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {

                    if (OpType == "Extract")
                        Qry = "SELECT FNAME FILENAME,TOTAL_REC_COUNT TOTALCOUNT,EXTRACT_REC_COUNT SUCCESSCOUNT,REJECT_REC_COUNT REJECTEDCOUNT,STATUS STATUS,CONVERT(VARCHAR,FDATE,103) FILEDATE,'' SIZE FROM RECON_EXTRACTINFO WHERE CONVERT(VARCHAR,EXTRACTDATE,112)=CONVERT(VARCHAR,GETDATE(),112) AND FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "'";
                    else
                        Qry = "SELECT FNAME FILENAME,TOTAL_REC_COUNT TOTALCOUNT,UPLOAD_REC_COUNT SUCCESSCOUNT,REJECT_REC_COUNT REJECTEDCOUNT,STATUS,CONVERT(VARCHAR,FDATE,103) FILEDATE,'' SIZE FROM RECON_UPLOADINFO WHERE CONVERT(VARCHAR,UPLOADDATE,112)=CONVERT(VARCHAR,GETDATE(),112) AND FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "'";
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                }
                if (Directory.Exists((OpType == "Extract" ? ExtractFilePath : UploadFilePath)))
                {
                    DirectoryInfo dir = new DirectoryInfo((OpType == "Extract" ? ExtractFilePath : UploadFilePath));
                    foreach (FileInfo fi in dir.GetFiles())
                    {
                        System.Data.DataRow drFile = dt.NewRow();
                        drFile["FileName"] = fi.Name;
                        drFile["Status"] = (OpType == "Extract" ? "Not Extracted" : "Not Uploaded");
                        drFile["Size"] = CalculateFileSize(fi.Length);
                        dt.Rows.Add(drFile);
                    }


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
            catch (Exception Ex)
            {
                Write(Ex.Message.ToString());
            }
        }
        public DataTable GetAllValidExtension()
        {
            try
            {
                Qry = "SELECT DISTINCT REPLACE(UPPER(IP_EXTENSION),'.','') AS EXTENSION FROM RECON_ENTITY_FILE_CONFIG A INNER JOIN RECON_FINANCIAL B ON A.FIN_ID=B.FIN_ID WHERE A.FIN_ID='" + HttpContext.Current.Session["FinId"] + "' OR B.PFIN_ID='" + HttpContext.Current.Session["FinId"] + "'";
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
                return dt;
            }
            catch (Exception Ex)
            {
                Write(Ex.Message.ToString());
                return null;

            }
        }
        private string CalculateFileSize(double FileInBytes)
        {
            string strSize = "00";
            if (FileInBytes < 1024)
                strSize = FileInBytes + " B";//Byte
            else if (FileInBytes > 1024 & FileInBytes < 1048576)
                strSize = Math.Round((FileInBytes / 1024), 2) + " KB";//Kilobyte
            else if (FileInBytes > 1048576 & FileInBytes < 107341824)
                strSize = Math.Round((FileInBytes / 1024) / 1024, 2) + " MB";//Megabyte
            else if (FileInBytes > 107341824 & FileInBytes < 1099511627776)
                strSize = Math.Round(((FileInBytes / 1024) / 1024) / 1024, 2) + " GB";//Gigabyte
            else
                strSize = Math.Round((((FileInBytes / 1024) / 1024) / 1024) / 1024, 2) + " TB";//Terabyte
            return strSize;
        }

        public DataTable Gefileinfo(string FileName)
        {
            string Query = string.Empty;
            DataTable dt = new DataTable();



            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Query = "SELECT UPLOAD_FNAME,FDATE FROM RECON_EXTRACTINFO WHERE FNAME='" + FileName + "'";
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT UPLOAD_FNAME,REPLACE(CONVERT(VARCHAR(50), FDATE, 6),' ','-') FROM RECON_EXTRACTINFO WHERE FNAME='" + FileName + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            return dt;
        }

        //Reconcilation Purpose
        public void ReconcileClick(string FinId)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                OracleParameter[] Param = new OracleParameter[1];
                Param[0] = new OracleParameter("P_FIN_ID", FinId);
                DAL.ExecuteDML("Proc_reconcile_engine", CommandType.StoredProcedure, Param);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                SqlParameter[] Param = new SqlParameter[1];
                Param[0] = new SqlParameter("@FIN_ID", FinId);
                DAL.ExecuteDML("Proc_reconcile_engine", CommandType.StoredProcedure, Param);
            }
        }
        public bool checkManipulateReconMake(string Finid)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    Qry = "SELECT * FROM RECON_UPLOAD WHERE FIN_ID='" + Finid + "'";
                    if (DAL.ReturnScalar(Qry, CommandType.Text) == "0")
                        return false;
                    else
                        return true;
                }
                catch (Exception ex)
                {
                    ex.Message.ToString();
                    return false;
                }
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                try
                {
                    Qry = "SELECT * FROM RECON_SWITCH_UPLOAD_F1 WHERE FIN_ID='" + Finid + "'";
                    if (DAL.ReturnScalar(Qry, CommandType.Text) == "0")
                        return false;
                    else
                        return true;
                }
                catch (Exception ex)
                {
                    ex.ToString();
                    return false;
                }
            }
        }

        public string ManipulateReconcileTempInsert(string ApproveReject, string Reason, string remarks)
        {
            string Query1 = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    string Msg = string.Empty;

                    if (HttpContext.Current.Session["MODE"].ToString() == "D")
                    {
                        Query1 = "TRUNCATE TABLE RECON_TBL_RECON_TEMP";
                        DAL.ExecuteDML(Query1, CommandType.Text);

                        Query1 = "INSERT INTO RECON_TBL_RECON_TEMP(STATUS,MAKER_BY,CHECKER_BY,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + ApproveReject + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','','" + Reason + "','" + remarks + "')";
                        DAL.ExecuteDML(Query1, CommandType.Text);
                    }
                    if (HttpContext.Current.Session["MODE"].ToString() == "M")
                    {
                        Query1 = "TRUNCATE TABLE RECON_TBL_RECON_TEMP";
                        DAL.ExecuteDML(Query1, CommandType.Text);

                        Query1 = "INSERT INTO RECON_TBL_RECON_TEMP(STATUS,MAKER_BY,CHECKER_BY,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + ApproveReject + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','','" + Reason + "','" + remarks + "')";
                        DAL.ExecuteDML(Query1, CommandType.Text);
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
                try
                {
                    string Msg = string.Empty;
                    if (HttpContext.Current.Session["MODE"].ToString() == "D")
                    {
                        Query1 = "TRUNCATE TABLE RECON_TBL_RECON_TEMP";
                        DAL.ExecuteDML(Query1, CommandType.Text);

                        Query1 = "INSERT INTO RECON_TBL_RECON_TEMP(STATUS,MAKER_BY,CHECKER_BY,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + ApproveReject + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','','" + Reason + "','" + remarks + "')";
                        DAL.ExecuteDML(Query1, CommandType.Text);
                    }
                    if (HttpContext.Current.Session["MODE"].ToString() == "M")
                    {
                        Query1 = "TRUNCATE TABLE RECON_TBL_RECON_TEMP";
                        DAL.ExecuteDML(Query1, CommandType.Text);

                        Query1 = "INSERT INTO RECON_TBL_RECON_TEMP(STATUS,MAKER_BY,CHECKER_BY,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + ApproveReject + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','','" + Reason + "','" + remarks + "')";
                        DAL.ExecuteDML(Query1, CommandType.Text);
                    }
                    return Msg;
                }
                catch (Exception ex)
                {
                    DAL.RollbackTransaction();
                    return ex.Message.ToString();
                }
            }
        }
        public string ManipulateReconcileTempUpdate(string ApproveReject, string Reason, string remarks)
        {
            string Query1 = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    string Msg = string.Empty;
                    if (HttpContext.Current.Session["MODE"].ToString() == "D")
                    {
                        Query1 = "UPDATE RECON_TBL_RECON_TEMP SET STATUS ='" + ApproveReject + "',CHECKER_BY='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + Reason + "',REMARKS='" + remarks + "'";
                        DAL.ExecuteDML(Query1, CommandType.Text);
                    }
                    if (HttpContext.Current.Session["MODE"].ToString() == "C")
                    {
                        Query1 = "UPDATE RECON_TBL_RECON_TEMP SET STATUS ='" + ApproveReject + "',CHECKER_BY='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + Reason + "',REMARKS='" + remarks + "'";
                        DAL.ExecuteDML(Query1, CommandType.Text);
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
                try
                {
                    string Msg = string.Empty;
                    if (HttpContext.Current.Session["MODE"].ToString() == "D")
                    {
                        Query1 = "UPDATE RECON_TBL_RECON_TEMP SET STATUS ='" + ApproveReject + "',CHECKER_BY='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + Reason + "',REMARKS='" + remarks + "'";
                        DAL.ExecuteDML(Query1, CommandType.Text);
                    }
                    if (HttpContext.Current.Session["MODE"].ToString() == "M")
                    {
                        Query1 = "UPDATE RECON_TBL_RECON_TEMP SET STATUS ='" + ApproveReject + "',CHECKER_BY='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + Reason + "',REMARKS='" + remarks + "'";
                        DAL.ExecuteDML(Query1, CommandType.Text);
                    }
                    return Msg;
                }
                catch (Exception ex)
                {
                    DAL.RollbackTransaction();
                    return ex.Message.ToString();
                }
            }
        }
        public string ManipulateReconcileTempDecline(string ApproveReject, string Reason, string remarks)
        {
            string Query1 = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    string Msg = string.Empty;
                    if (HttpContext.Current.Session["MODE"].ToString() == "D")
                    {
                        Query1 = "UPDATE RECON_TBL_RECON_TEMP SET STATUS ='" + ApproveReject + "',CHECKER_BY='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + Reason + "',REMARKS='" + remarks + "'";
                        DAL.ExecuteDML(Query1, CommandType.Text);
                    }
                    if (HttpContext.Current.Session["MODE"].ToString() == "C")
                    {
                        Query1 = "UPDATE RECON_TBL_RECON_TEMP SET STATUS ='" + ApproveReject + "',CHECKER_BY='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + Reason + "',REMARKS='" + remarks + "'";
                        DAL.ExecuteDML(Query1, CommandType.Text);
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
                try
                {
                    string Msg = string.Empty;
                    if (HttpContext.Current.Session["MODE"].ToString() == "D")
                    {
                        Query1 = "UPDATE RECON_TBL_RECON_TEMP SET STATUS ='" + ApproveReject + "',CHECKER_BY='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + Reason + "',REMARKS='" + remarks + "'";
                        DAL.ExecuteDML(Query1, CommandType.Text);
                    }
                    if (HttpContext.Current.Session["MODE"].ToString() == "M")
                    {
                        Query1 = "UPDATE RECON_TBL_RECON_TEMP SET STATUS ='" + ApproveReject + "',CHECKER_BY='" + HttpContext.Current.Session["UserName"].ToString() + "',AUTHORIZE_DATE='" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "',REASON_CODE='" + Reason + "',REMARKS='" + remarks + "'";
                        DAL.ExecuteDML(Query1, CommandType.Text);
                    }
                    return Msg;
                }
                catch (Exception ex)
                {
                    DAL.RollbackTransaction();
                    return ex.Message.ToString();
                }
            }
        }
        public string ManipulateReconcileTempSelect(string ApproveReject, string Reason, string remarks)
        {
            string Query1 = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    string Msg = string.Empty;

                    if (HttpContext.Current.Session["MODE"].ToString() == "D")
                    {
                        Query1 = "SELECT * FROM RECON_TBL_RECON_TEMP WHERE STATUS = 'P'";
                        DAL.ExecuteDML(Query1, CommandType.Text);
                    }
                    if (HttpContext.Current.Session["MODE"].ToString() == "M")
                    {
                        Query1 = "SELECT * FROM RECON_TBL_RECON_TEMP WHERE STATUS = 'P'";
                        DAL.ExecuteDML(Query1, CommandType.Text);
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
                try
                {
                    string Msg = string.Empty;
                    if (HttpContext.Current.Session["MODE"].ToString() == "D")
                    {
                        Query1 = "INSERT INTO RECON_TBL_RECON_TEMP(STATUS,MAKER_BY,CHECKER_BY,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + ApproveReject + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','','" + Reason + "','" + remarks + "')";
                        DAL.ExecuteDML(Query1, CommandType.Text);
                    }
                    if (HttpContext.Current.Session["MODE"].ToString() == "M")
                    {
                        Query1 = "INSERT INTO RECON_TBL_RECON_TEMP(STATUS,MAKER_BY,CHECKER_BY,CREATED_DATE,AUTHORIZE_DATE,REASON_CODE,REMARKS) VALUES('" + ApproveReject + "','" + HttpContext.Current.Session["UserName"].ToString() + "',NULL,'" + System.DateTime.Now.ToString("dd-MMM-yyyy") + "','','" + Reason + "','" + remarks + "')";
                        DAL.ExecuteDML(Query1, CommandType.Text);
                    }
                    return Msg;
                }
                catch (Exception ex)
                {
                    DAL.RollbackTransaction();
                    return ex.Message.ToString();
                }
            }
        }
    }
    public class BL_Task_Extraction : ActivityLog
    {
        int dbFlag = 0;
        //=======ATM PARAMETER========     
        string Query = string.Empty;
        string Txndate = string.Empty;
        string TxnTime = string.Empty;
        string Terminal = string.Empty;
        string TraceNo = string.Empty;
        string AuthCode = string.Empty;
        string Pcode = string.Empty;
        string PAN = string.Empty;
        string RRN = string.Empty;
        string TxnNo = string.Empty;
        string TxnType = string.Empty;
        string AccNo = string.Empty;
        string CounterInfo = string.Empty;
        string BalanceAmount = string.Empty;
        string feeVat = string.Empty;
        string Amount = string.Empty;
        string Currency = string.Empty;
        string Response = string.Empty;
        string MaskKey = string.Empty;
        string TripledesKey = string.Empty;
        string CASSETTE1 = string.Empty;
        string CASSETTE2 = string.Empty;
        string CASSETTE3 = string.Empty;
        string CASSETTE4 = string.Empty;
        string CASSETTE1info = string.Empty;
        string CASSETTE2info = string.Empty;
        string CASSETTE3info = string.Empty;
        string CASSETTE4info = string.Empty;
        string[] CASSETTE1infoSplt = new string[5];
        string[] CASSETTE2infoSplt = new string[5];
        string[] CASSETTE3infoSplt = new string[5];
        string[] CASSETTE4infoSplt = new string[5];
        string Nominal = string.Empty;
        string INITIAL = string.Empty;
        string WITHDRAWN = string.Empty;
        string REJECTED = string.Empty;
        string DIVERTED = string.Empty;
        string RETRACTED = string.Empty;
        string REMAINED = string.Empty;
        string Current_Line = string.Empty;
        string write_Line = string.Empty;
        int Txn_Line_Count = 0;
        string FindTxnFlag = "";
        bool LastClearDate_Flag = false;
        bool CurrentDate_Flag = false;
        long LineNo = 1;
        bool CurrentDate = false;
        bool Maintenance_Flag = false;
        string GLBalance = "0";
        string Loadoption = "BEFORE LOAD";
        string LastClearDate = string.Empty;
        string Start_Extract = "0";
        string Start_CT = "0";
        string Start_CTCounter = "0";
        string MaintenanceFlag = "0";
        PCIDSS.PCIDSS PCI = new PCIDSS.PCIDSS();
        string ATMMAKE = string.Empty;
        bool Start_Extract_Flag = false;
        bool TxnStart_Forex = false;
        bool Start_Flag = false;
        string Date = string.Empty;
        string Time = string.Empty;
        string Terminalid = string.Empty;
        string Terloc = string.Empty;
        string Pan = string.Empty;
        string ACC = string.Empty;
        string Respcode = string.Empty;
        string Txntype = string.Empty;
        string Nextline = string.Empty;
        string seqno = string.Empty;
        string cashtaken = string.Empty;
        string RespMsg = string.Empty;
        string RespDesc = string.Empty;
        string TSN = string.Empty;
        string Txn_Status = string.Empty;
        string Cashtaken = string.Empty;
        string Reversal_code = string.Empty;
        string AVAILBABLE_BAL = string.Empty;
        string Currency_Count = string.Empty;
        string Currency_Name = string.Empty;
        string Total_Amt = string.Empty;
        string Dispense_Amt = string.Empty;
        bool TxnWrite = false;
        Int32 fieldLen;
        Int32 loopCnt;
        bool check = false;
        //=============================
        #region Properties
        private bool _TxnViewer;
        public bool TxnViewer
        {
            get
            {
                return _TxnViewer;
            }
            set
            {
                _TxnViewer = value;
            }
        }
        private string _FilePath;
        public string FilePath
        {
            get
            {
                return _FilePath;
            }
            set
            {
                _FilePath = value;
            }
        }
        private string _RejectedFilePath;
        public string RejectedFilePath
        {
            get
            {
                return _RejectedFilePath;
            }
            set
            {
                _RejectedFilePath = value;
            }
        }
        private string _UploadFilePath;
        public string UploadFilePath
        {
            get
            {
                return _UploadFilePath;
            }
            set
            {
                _UploadFilePath = value;
            }
        }

        private string _FileName;
        public string FileName
        {
            get
            {
                return _FileName;
            }
            set
            {
                _FileName = value;
            }
        }
        private string _RejectedFileName;
        public string RejectedFileName
        {
            get
            {
                return _RejectedFileName;
            }
            set
            {
                _RejectedFileName = value;
            }
        }
        private string _UploadFileName;
        public string UploadFileName
        {
            get
            {
                return _UploadFileName;
            }
            set
            {
                _UploadFileName = value;
            }
        }

        private Int64 _TotalRecordCount;
        public Int64 TotalRecordCount
        {
            get
            {
                return _TotalRecordCount;
            }
            set
            {
                _TotalRecordCount = value;
            }
        }
        private Int64 _ExtractedRecordCount;
        public Int64 ExtractedRecordCount
        {
            get
            {
                return _ExtractedRecordCount;
            }
            set
            {
                _ExtractedRecordCount = value;
            }
        }
        private Int64 _RejectedRecordCount;
        public Int64 RejectedRecordCount
        {
            get
            {
                return _RejectedRecordCount;
            }
            set
            {
                _RejectedRecordCount = value;
            }
        }

        private char _UploadSeperator;
        private char UploadSeperator
        {
            get
            {
                return _UploadSeperator;
            }
            set
            {
                _UploadSeperator = value;
            }
        }
        private char _FieldSeperator;
        private char FieldSeperator
        {
            get
            {
                return _FieldSeperator;
            }
            set
            {
                _FieldSeperator = value;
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

        private int _FileId;
        public int FileId
        {
            get
            {
                return _FileId;
            }
            set
            {
                _FileId = value;
            }
        }
        private string _FinId;
        public string FinId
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
        private string _EntityId;
        public string EntityId
        {
            get
            {
                return _EntityId;
            }
            set
            {
                _EntityId = value;
            }
        }

        private List<List_Txn_Identifier> ltTxnIdentifier;
        private List<List_Txn_Fields> ltTxnFields;
        private List<List_Txn_Fields_Validation> ltTxnValidate;
        private List<List_PCIDSS> ltPCIDSS;
        private List<List_ModuleID> ltModule;

        #endregion Properties
        #region Constructor
        public BL_Task_Extraction()
        {
            ErrorMsg = string.Empty;
            FilePath = string.Empty;
            RejectedFilePath = string.Empty;
            UploadFilePath = string.Empty;
            FileName = string.Empty;
            RejectedFileName = string.Empty;
            UploadFileName = string.Empty;
            TotalRecordCount = 0;
            ExtractedRecordCount = 0;
            RejectedRecordCount = 0;
        }
        #endregion Constructor
        #region Methods
        public void Start_Extraction(string DBFlag, HttpSessionState CurSession)
        {
            string TxnMode = string.Empty;
            string TXN_IDENTIFIER = string.Empty;
            string RECORD_MODE = string.Empty;
            string FIELD_SEPERATOR_CHAR = string.Empty;
            string NO_OF_LINE = string.Empty;
            string RecordLength = string.Empty;
            string FileEncrypt = string.Empty;
            if (FileName.Contains("UBSWITCH"))
            {
                string withoutQuotes = Regex.Replace(File.ReadAllText(FilePath + FileName), "\"", "");
                File.WriteAllText(FilePath + FileName, withoutQuotes);
            }

            //Validation Start
            if (!File.Exists(FilePath + FileName))
            {
                Write("Specified file path not found :" + FilePath + FileName);
                ErrorMsg = "Specified file path not found";
                return;
            }
            if (!Directory.Exists(UploadFilePath))
            {
                Write("Upload file path not found :" + UploadFilePath);
                ErrorMsg = "Upload file path not found";
                return;
            }
            if (!Directory.Exists(RejectedFilePath))
            {
                Write("Rejected file path not found :" + RejectedFilePath);
                ErrorMsg = "Rejected file path not found";
                return;
            }
            if (FileName == "")
            {
                Write("Extract File Name is not specified :" + FileName);
                ErrorMsg = "Extract File Name is not specified";
                return;
            }
            if (UploadFileName == "")
            {
                Write("Upload File Name is not specified :" + UploadFileName);
                ErrorMsg = "Upload File Name is not specified";
                return;
            }
            if (RejectedFileName == "")
            {
                Write("Rejected File Name is not specified :" + RejectedFileName);
                ErrorMsg = "Rejected File Name is not specified";
                return;
            }
            if (DBFlag == "1")
                dbFlag = 1;
            else if (DBFlag == "2")
                dbFlag = 2;
            //Previous File Deletion
            // if (EntityId != GetXMLNodeValue("XMLRecon.xml", "PREVIOUS_FILE_DEL_ENTITY_ID"))
            if (!GetXMLNodeValue("XMLRecon.xml", "PREVIOUS_FILE_DEL_ENTITY_ID").Contains(EntityId))
            {
                if (File.Exists(UploadFilePath + UploadFileName))
                    File.Delete(UploadFilePath + UploadFileName);
            }
            if (File.Exists(RejectedFilePath + RejectedFileName))
                File.Delete(RejectedFilePath + RejectedFileName);

            DataTable dt = new DataTable();
            if (dbFlag == 2)
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable("SELECT TOP 1 A.ENCRYPT_MODE,A.RECORD_TYPE,A.RECORD_MODE,A.TXN_MODE,A.RECORD_LENGTH,A.FIELD_SEPERATOR_CHAR,A.UPLOAD_SEPERATOR_CHAR,A.NO_OF_LINE,A.TXN_SPLIT_BY,A.TXN_SEPERATOR,A.TXN_IDENTIFIER,A.TXN_START_IDENTIFIER,A.TXN_END_IDENTIFIER,A.TXN_BREAKERS FROM RECON_CONFIG_FILE_STRUCTURE A,RECON_CONFIG_FILE_FIELD B,RECON_CONFIG_FILE_FIELD_MAP C ,RECON_FINANCIAL D WHERE A.FILE_ID=B.FILE_ID AND B.FILE_ID=C.FILE_ID AND B.UNIQUE_ID=C.FIELD_ID AND A.RECORD_TYPE=B.RECORD_TYPE AND B.RECORD_TYPE=C.RECORD_TYPE AND B.RECORD_TYPE='D' AND  C.ENTITY_ID='" + EntityId + "' AND (C.FIN_ID='" + FinId + "' OR D.PFIN_ID='" + FinId + "') AND A.FILE_ID='" + FileId + "' GROUP BY A.ENCRYPT_MODE,A.RECORD_TYPE,A.RECORD_MODE,A.TXN_MODE,A.RECORD_LENGTH,A.FIELD_SEPERATOR_CHAR,A.UPLOAD_SEPERATOR_CHAR,A.NO_OF_LINE,A.TXN_SPLIT_BY,A.TXN_SEPERATOR,A.TXN_IDENTIFIER,A.TXN_START_IDENTIFIER,A.TXN_END_IDENTIFIER,A.TXN_BREAKERS", CommandType.Text, dt);
            }
            else if (dbFlag == 1)
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable("SELECT  A.ENCRYPT_MODE,A.RECORD_TYPE,A.RECORD_MODE,A.TXN_MODE,A.RECORD_LENGTH,A.FIELD_SEPERATOR_CHAR,A.UPLOAD_SEPERATOR_CHAR,A.NO_OF_LINE,A.TXN_SPLIT_BY,A.TXN_SEPERATOR,A.TXN_IDENTIFIER,A.TXN_START_IDENTIFIER,A.TXN_END_IDENTIFIER,A.TXN_BREAKERS FROM RECON_CONFIG_FILE_STRUCTURE A,RECON_CONFIG_FILE_FIELD B,RECON_CONFIG_FILE_FIELD_MAP C,RECON_FINANCIAL D WHERE A.FILE_ID=B.FILE_ID AND B.FILE_ID=C.FILE_ID AND B.UNIQUE_ID=C.FIELD_ID AND A.RECORD_TYPE=B.RECORD_TYPE AND B.RECORD_TYPE=C.RECORD_TYPE AND B.RECORD_TYPE='D' AND  C.ENTITY_ID='" + EntityId + "' AND (C.FIN_ID='" + FinId + "' OR D.PFIN_ID='" + FinId + "') AND A.FILE_ID='" + FileId + "' GROUP BY A.ENCRYPT_MODE,A.RECORD_TYPE,A.RECORD_MODE,A.TXN_MODE,A.RECORD_LENGTH,A.FIELD_SEPERATOR_CHAR,A.UPLOAD_SEPERATOR_CHAR,A.NO_OF_LINE,A.TXN_SPLIT_BY,A.TXN_SEPERATOR,A.TXN_IDENTIFIER,A.TXN_START_IDENTIFIER,A.TXN_END_IDENTIFIER,A.TXN_BREAKERS", CommandType.Text, dt);
            }
            if (dt.Rows.Count > 0)
            {


                RecordLength = dt.Rows[0]["RECORD_LENGTH"].ToString();
                //----------------------------- Added By Sasi ---------------------------------------//
                //----------------------------- Added for EBCDICTOASCII conversion file ---------------------------------------//
                FileEncrypt = dt.Rows[0]["ENCRYPT_MODE"].ToString();
                if (FileEncrypt == "1")
                {
                    BL_Task_Extract_Upload Decript = new BL_Task_Extract_Upload();
                    string Msg = string.Empty;
                    Msg = Decript.Decryption(FilePath, FileName);
                    ErrorMsg = Msg;
                    return;
                }
                else if (FileEncrypt == "2")
                {
                    BL_Task_Extract_Upload IPMFile = new BL_Task_Extract_Upload();
                    string Msg = string.Empty;
                    string IPM = FileName.Replace(FileName.Substring(0, 5), "MTT112").ToString();

                    Msg = IPMFile.OpenFile(FilePath + FileName, FilePath + IPM);
                    //FileInfo Rename = new FileInfo(FilePath + IPM);
                    //if (Rename.Exists)
                    //{
                    //    Rename.MoveTo(FilePath + FileName);
                    //}
                    File.Delete(FilePath + FileName);

                    ErrorMsg = Msg;
                    return;
                }

                //--------------------------------------------------------------------//
                UploadSeperator = char.Parse(dt.Rows[0]["UPLOAD_SEPERATOR_CHAR"].ToString());
                if (dt.Rows[0]["TXN_IDENTIFIER"].ToString() == "Y")
                {
                    ltTxnIdentifier = new List<List_Txn_Identifier>();
                    string[] ArrStartKey = dt.Rows[0]["TXN_START_IDENTIFIER"].ToString().Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
                    string[] ArrEndKey = dt.Rows[0]["TXN_END_IDENTIFIER"].ToString().Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
                    string[] ArrTxnBreakers = dt.Rows[0]["TXN_BREAKERS"].ToString().Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
                    foreach (string item in ArrStartKey)
                    {
                        List_Txn_Identifier objTxnStart = new List_Txn_Identifier();
                        objTxnStart.Keyword = item;
                        objTxnStart.Type = 'S';
                        objTxnStart.IsReached = false;
                        ltTxnIdentifier.Add(objTxnStart);
                    }
                    foreach (string item in ArrEndKey)
                    {
                        List_Txn_Identifier objTxnEnd = new List_Txn_Identifier();
                        objTxnEnd.Keyword = item;
                        objTxnEnd.Type = 'E';
                        objTxnEnd.IsReached = false;
                        ltTxnIdentifier.Add(objTxnEnd);
                    }
                    foreach (string item in ArrTxnBreakers)
                    {
                        List_Txn_Identifier objTxnBreak = new List_Txn_Identifier();
                        objTxnBreak.Keyword = item;
                        objTxnBreak.Type = 'B';
                        objTxnBreak.IsReached = false;
                        ltTxnIdentifier.Add(objTxnBreak);
                    }
                }
                DataTable dtFieldDetails = new DataTable();

                if (dbFlag == 2)
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);

                    DAL.ReturnDataTable("Select A.UNIQUE_ID,A.RECORD_TYPE,A.FIELD_ORDER,A.FIELD_NAME,A.FIELD_FROM,A.FIELD_TYPE,A.FIELD_LENGTH_BY,A.FIELD_LENGTH,A.LINE_NO,A.KEYWORD,A.KEYWORD_POSITION,A.FIELD_MANIPULATION,A.DATE_FORMAT,A.START_POSITION_BY,A.START_POSITION,A.PCI_FLAG,B.MAP_ID,B.FLD_FUNCTIONS,B.FLD_FUNC_SCRIPT,(SELECT DISTINCT FUNCTION_NAME FROM RECON_CONFIG_FILE_FLD_VALIDATE WHERE B.MAP_ID=MAP_ID) AS FUNCTION_NAME,A.FIELD_AVAILABILITY FROM RECON_CONFIG_FILE_FIELD A INNER JOIN RECON_CONFIG_FILE_FIELD_MAP B ON A.UNIQUE_ID=B.FIELD_ID INNER JOIN RECON_FINANCIAL C ON B.FIN_ID=C.FIN_ID WHERE A.FILE_ID='" + FileId + "' AND B.FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' AND B.ENTITY_ID='" + EntityId + "' ORDER BY A.LINE_NO,B.FIELD_ID,B.MAP_ID DESC", CommandType.Text, dtFieldDetails);

                    //DAL.ReturnDataTable("Select A.UNIQUE_ID,A.RECORD_TYPE,A.FIELD_ORDER,A.FIELD_NAME,A.FIELD_FROM,A.FIELD_TYPE,A.FIELD_LENGTH_BY,A.FIELD_LENGTH,A.LINE_NO,A.KEYWORD,A.KEYWORD_POSITION,A.FIELD_MANIPULATION,A.DATE_FORMAT,A.START_POSITION_BY,A.START_POSITION,A.PCI_FLAG,B.MAP_ID,B.FLD_FUNCTIONS,(SELECT DISTINCT FUNCTION_NAME FROM RECON_CONFIG_FILE_FLD_VALIDATE WHERE B.MAP_ID=MAP_ID) AS FUNCTION_NAME,A.FIELD_AVAILABILITY FROM RECON_CONFIG_FILE_FIELD A INNER JOIN RECON_CONFIG_FILE_FIELD_MAP B ON A.UNIQUE_ID=B.FIELD_ID INNER JOIN RECON_FINANCIAL C ON B.FIN_ID=C.FIN_ID WHERE A.FILE_ID='" + FileId + "' AND (B.FIN_ID='" + FinId + "' OR C.PFIN_ID='" + FinId + "') AND B.ENTITY_ID='" + EntityId + "' ORDER BY A.LINE_NO,A.FIELD_ORDER", CommandType.Text, dtFieldDetails);

                }
                else if (dbFlag == 1)
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    //DAL.ReturnDataTable("Select A.UNIQUE_ID,A.RECORD_TYPE,A.FIELD_ORDER,A.FIELD_NAME,A.FIELD_FROM,A.FIELD_TYPE,A.FIELD_LENGTH_BY,A.FIELD_LENGTH,A.LINE_NO,A.KEYWORD,A.KEYWORD_POSITION,A.FIELD_MANIPULATION,A.DATE_FORMAT,A.START_POSITION_BY,A.START_POSITION,A.PCI_FLAG,B.MAP_ID,B.FLD_FUNCTIONS,B.FLD_FUNC_SCRIPT,(SELECT DISTINCT FUNCTION_NAME FROM RECON_CONFIG_FILE_FLD_VALIDATE WHERE B.MAP_ID=MAP_ID) AS FUNCTION_NAME,A.FIELD_AVAILABILITY FROM RECON_CONFIG_FILE_FIELD A INNER JOIN RECON_CONFIG_FILE_FIELD_MAP B ON A.UNIQUE_ID=B.FIELD_ID INNER JOIN RECON_FINANCIAL C ON B.FIN_ID=C.FIN_ID  WHERE A.FILE_ID='" + FileId + "' AND B.FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' AND B.ENTITY_ID='" + EntityId + "' ORDER BY A.LINE_NO,A.FIELD_ORDER", CommandType.Text, dtFieldDetails);
                    DAL.ReturnDataTable("Select A.UNIQUE_ID,A.RECORD_TYPE,A.FIELD_ORDER,A.FIELD_NAME,A.FIELD_FROM,A.FIELD_TYPE,A.FIELD_LENGTH_BY,A.FIELD_LENGTH,A.LINE_NO,A.KEYWORD,A.KEYWORD_POSITION,A.FIELD_MANIPULATION,A.DATE_FORMAT,A.START_POSITION_BY,A.START_POSITION,A.PCI_FLAG,B.MAP_ID,B.FLD_FUNCTIONS,B.FLD_FUNC_SCRIPT,(SELECT DISTINCT FUNCTION_NAME FROM RECON_CONFIG_FILE_FLD_VALIDATE WHERE B.MAP_ID=MAP_ID) AS FUNCTION_NAME,A.FIELD_AVAILABILITY FROM RECON_CONFIG_FILE_FIELD A INNER JOIN RECON_CONFIG_FILE_FIELD_MAP B ON A.UNIQUE_ID=B.FIELD_ID INNER JOIN RECON_FINANCIAL C ON B.FIN_ID=C.FIN_ID  WHERE A.FILE_ID='" + FileId + "' AND B.FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' AND B.ENTITY_ID='" + EntityId + "' ORDER BY A.LINE_NO,B.FIELD_ID,B.MAP_ID DESC", CommandType.Text, dtFieldDetails);

                }


                if (dtFieldDetails.Rows.Count > 0)
                {
                    ltTxnFields = new List<List_Txn_Fields>();
                    foreach (DataRow dr in dtFieldDetails.Rows)
                    {
                        List_Txn_Fields objTxnFields = new List_Txn_Fields();
                        objTxnFields.FieldId = Convert.ToInt16(dr["UNIQUE_ID"].ToString());
                        objTxnFields.RecordType = dr["RECORD_TYPE"].ToString();
                        objTxnFields.FieldOrder = Convert.ToInt16(dr["FIELD_ORDER"].ToString());
                        objTxnFields.FieldName = dr["FIELD_NAME"].ToString();
                        objTxnFields.FieldFrom = dr["FIELD_FROM"].ToString();
                        objTxnFields.FieldType = dr["FIELD_TYPE"].ToString();
                        objTxnFields.FieldLengthBy = dr["FIELD_LENGTH_BY"].ToString();
                        objTxnFields.FieldLength = dr["FIELD_LENGTH"].ToString();
                        objTxnFields.LineNo = Convert.ToInt16(dr["LINE_NO"].ToString());
                        objTxnFields.Keyword = dr["KEYWORD"].ToString();
                        objTxnFields.KeywordPosition = dr["KEYWORD_POSITION"].ToString();
                        objTxnFields.FieldManip = dr["FIELD_MANIPULATION"].ToString();
                        objTxnFields.DateFormat = dr["DATE_FORMAT"].ToString();
                        objTxnFields.FieldStartPosBy = char.Parse(dr["START_POSITION_BY"].ToString());
                        objTxnFields.FieldStartPos = dr["START_POSITION"].ToString();
                        objTxnFields.IsFieldReached = false;
                        objTxnFields.IsKeyReached = false;
                        objTxnFields.Value = string.Empty;
                        objTxnFields.FieldFunctions = dr["FLD_FUNCTIONS"].ToString();
                        objTxnFields.FieldFunctionScript = dr["FLD_FUNC_SCRIPT"].ToString();
                        objTxnFields.MapId = Convert.ToInt32(dr["MAP_ID"].ToString());
                        objTxnFields.IsFieldFuncAvl = ((dr["FLD_FUNCTIONS"].ToString().Contains("(")) ? true : false);
                        objTxnFields.IsFieldValidateAvl = ((dr["FUNCTION_NAME"].ToString().Trim() != "") ? true : false);
                        objTxnFields.FieldAvailability = char.Parse(dr["FIELD_AVAILABILITY"].ToString());
                        //objTxnFields.PCIFlag = char.Parse(dr["PCI_FLAG"].ToString());
                        objTxnFields.PCIFlag = (dr["PCI_FLAG"].ToString());
                        ltTxnFields.Add(objTxnFields);
                    }
                }
                dtFieldDetails.Dispose();
                dtFieldDetails.Reset();
                //CHECK FOR PCIDSS
                if (dbFlag == 2)
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable("SELECT FIN_ID,PCI_FLAG,PCI_MASK_CHAR,PCI_HASHING,PCI_ENCRYPT_KEY FROM RECON_CONFIG_PCI WHERE FIN_ID='" + FinId + "'", CommandType.Text, dtFieldDetails);
                }
                else if (dbFlag == 1)
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable("SELECT FIN_ID,PCI_FLAG,PCI_MASK_CHAR,PCI_HASHING,PCI_ENCRYPT_KEY FROM RECON_CONFIG_PCI WHERE FIN_ID='" + FinId + "'", CommandType.Text, dtFieldDetails);
                }
                if (dtFieldDetails.Rows.Count > 0)
                {
                    ltPCIDSS = new List<List_PCIDSS>();
                    foreach (DataRow dr in dtFieldDetails.Rows)
                    {
                        List_PCIDSS objValidate = new List_PCIDSS();
                        objValidate.PCIFlag = dr["PCI_FLAG"].ToString();
                        objValidate.PCIHashing = dr["PCI_HASHING"].ToString();
                        objValidate.PCI_MASK_CHAR = char.Parse(dr["PCI_MASK_CHAR"].ToString());
                        objValidate.PCI_EKEY = dr["PCI_ENCRYPT_KEY"].ToString();
                        ltPCIDSS.Add(objValidate);
                    }
                }
                dtFieldDetails.Dispose();
                dtFieldDetails.Reset();

                //CHECK FOR MODULEMAPPED
                string ModName = string.Empty;
                if (dbFlag == 1)
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    // DAL.ReturnDataTable("SELECT MODULE_ID,MODULE_NAME FROM RECON_LOOKUP_MODULE WHERE STATUS ='E' AND MODULE_ID IN (SELECT MODULE_ID FROM RECON_ENTITY WHERE FIN_ID='" + FinId + "' AND ENTITY_ID='" + EntityId + "')", CommandType.Text, dtFieldDetails);
                    DAL.ReturnDataTable("SELECT A.MODULE_ID,A.MODULE_NAME FROM RECON_LOOKUP_MODULE A INNER JOIN RECON_CONFIG_FILE_STRUCTURE B ON A.MODULE_ID=B.MODULE_ID WHERE B.FILE_ID='" + FileId + "' AND A.FIN_ID='" + FinId + "' AND A.ENTITY_ID='" + EntityId + "'", CommandType.Text, dtFieldDetails);
                }
                else if (dbFlag == 2)
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    // DAL.ReturnDataTable("SELECT MODULE_ID,MODULE_NAME FROM RECON_LOOKUP_MODULE WHERE STATUS ='E' AND MODULE_ID IN (SELECT MODULE_ID FROM RECON_ENTITY WHERE FIN_ID='" + FinId + "' AND ENTITY_ID='" + EntityId + "')", CommandType.Text, dtFieldDetails);
                    DAL.ReturnDataTable("SELECT A.MODULE_ID,A.MODULE_NAME FROM RECON_LOOKUP_MODULE A INNER JOIN RECON_CONFIG_FILE_STRUCTURE B ON A.MODULE_ID=B.MODULE_ID WHERE B.FILE_ID='" + FileId + "' AND A.FIN_ID='" + FinId + "' AND A.ENTITY_ID='" + EntityId + "'", CommandType.Text, dtFieldDetails);
                }
                if (dtFieldDetails.Rows.Count > 0)
                {
                    ltModule = new List<List_ModuleID>();
                    foreach (DataRow dr in dtFieldDetails.Rows)
                    {
                        List_ModuleID objModule = new List_ModuleID();
                        objModule.ModuleID = dr["MODULE_ID"].ToString();
                        objModule.ModuleName = dr["MODULE_NAME"].ToString();
                        ltModule.Add(objModule);
                        ModName = dr["MODULE_NAME"].ToString();

                    }
                }
                dtFieldDetails.Dispose();
                dtFieldDetails.Reset();

                if (dbFlag == 2)
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable("SELECT A.MAP_ID,A.FUNCTION_NAME,A.FUNCTION_PARAM1,A.FUNCTION_PARAM2,A.FUNCTION_PARAM3,A.VALIDATE_BY,A.VALIDATE_VALUE,A.VALIDATE_OPERATOR,A.VALIDATE_MSG FROM RECON_CONFIG_FILE_FLD_VALIDATE A,RECON_CONFIG_FILE_FIELD B,RECON_CONFIG_FILE_FIELD_MAP C,RECON_FINANCIAL D WHERE A.FILE_ID=B.FILE_ID AND B.FILE_ID=C.FILE_ID AND A.MAP_ID=C.MAP_ID AND C.FIN_ID=D.FIN_ID AND B.UNIQUE_ID=C.FIELD_ID AND (C.FIN_ID='" + FinId + "' OR D.PFIN_ID='" + FinId + "') AND C.ENTITY_ID='" + EntityId + "' AND A.FILE_ID='" + FileId + "'", CommandType.Text, dtFieldDetails);
                }
                else if (dbFlag == 1)
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable("SELECT A.MAP_ID,A.FUNCTION_NAME,A.FUNCTION_PARAM1,A.FUNCTION_PARAM2,A.FUNCTION_PARAM3,A.VALIDATE_BY,A.VALIDATE_VALUE,A.VALIDATE_OPERATOR,A.VALIDATE_MSG FROM RECON_CONFIG_FILE_FLD_VALIDATE A,RECON_CONFIG_FILE_FIELD B,RECON_CONFIG_FILE_FIELD_MAP C,RECON_FINANCIAL D WHERE A.FILE_ID=B.FILE_ID AND B.FILE_ID=C.FILE_ID AND C.FIN_ID=D.FIN_ID AND A.MAP_ID=C.MAP_ID AND B.UNIQUE_ID=C.FIELD_ID AND (C.FIN_ID='" + FinId + "' OR D.PFIN_ID='" + FinId + "') AND C.ENTITY_ID='" + EntityId + "' AND A.FILE_ID='" + FileId + "'", CommandType.Text, dtFieldDetails);
                }
                if (dtFieldDetails.Rows.Count > 0)
                {
                    ltTxnValidate = new List<List_Txn_Fields_Validation>();
                    foreach (DataRow dr in dtFieldDetails.Rows)
                    {
                        List_Txn_Fields_Validation objValidate = new List_Txn_Fields_Validation();
                        objValidate.MapId = Convert.ToInt32(dr["MAP_ID"].ToString());
                        objValidate.FunctionName = dr["FUNCTION_NAME"].ToString();
                        objValidate.Param1 = dr["FUNCTION_PARAM1"].ToString();
                        objValidate.Param2 = dr["FUNCTION_PARAM2"].ToString();
                        objValidate.Param3 = dr["FUNCTION_PARAM3"].ToString();
                        objValidate.ValidateBy = dr["VALIDATE_BY"].ToString();
                        objValidate.ValidateValue = dr["VALIDATE_VALUE"].ToString();
                        objValidate.ValidateOperator = dr["VALIDATE_OPERATOR"].ToString();
                        objValidate.ValidateMsg = dr["VALIDATE_MSG"].ToString();
                        ltTxnValidate.Add(objValidate);
                    }
                }
                dtFieldDetails.Dispose();
                dtFieldDetails.Reset();

                if (ModName == "ATMEJ")
                {
                    EJWINCOREDIEBOLD(FilePath, FileName, UploadSeperator);
                }
                else
                {
                    Write("Mode of transaction >> TXNMODE : " + dt.Rows[0]["TXN_MODE"].ToString());
                    switch (dt.Rows[0]["TXN_MODE"].ToString())
                    {
                        case "1":
                            {
                                if (dt.Rows[0]["RECORD_MODE"].ToString() == "F" && dt.Rows[0]["TXN_IDENTIFIER"].ToString() == "N")
                                {
                                    Write("Method called Extract_SLST_FixedLine & Passing Parameters : FilePath : " + FilePath + " FileName : " + FileName + " RecordLength : " + Convert.ToInt32(RecordLength));
                                    // Extract_SLST_FixedLine();
                                    Extract_SLST_FixedLine(FilePath, FileName, ltTxnValidate, ltTxnFields, ltPCIDSS, Convert.ToInt32(RecordLength));
                                    Write("Method called Extract_SLST_FixedLine & Parsing is completed");
                                }
                                else if (dt.Rows[0]["RECORD_MODE"].ToString() == "V" && dt.Rows[0]["TXN_IDENTIFIER"].ToString() == "N")
                                {
                                    Write("Method called Extract_SLST_VariableLine & Passing Parameters : FilePath : " + FilePath + " FileName : " + FileName + " FieldSeperator : " + FieldSeperator);
                                    FieldSeperator = char.Parse(dt.Rows[0]["FIELD_SEPERATOR_CHAR"].ToString());
                                    //Extract_SLST_VariableLine();
                                    Extract_SLST_VariableLine(FieldSeperator, FilePath, FileName, ltTxnValidate, ltTxnFields, ltPCIDSS);
                                    Write("Method called Extract_SLST_VariableLine & Parsing is completed");
                                }
                                break;
                            }
                        case "2":
                            break;
                        case "3":
                            {
                                if (dt.Rows[0]["NO_OF_LINE"].ToString() != "0" && dt.Rows[0]["TXN_IDENTIFIER"].ToString() == "Y")
                                    //Extract_MLST_VariableLine();
                                    Extract_MLST_VariableLine(FilePath, FileName, ltTxnValidate, ltTxnFields, ltPCIDSS);
                                break;
                            }
                        case "4":
                            {
                                if (dt.Rows[0]["RECORD_MODE"].ToString() == "F" && dt.Rows[0]["TXN_IDENTIFIER"].ToString() == "N")
                                {
                                    Write("Method called Extract_SLST_FixedLineVariableLength & Passing Parameters : FilePath : " + FilePath + " FileName : " + FileName + " RecordLength : " + Convert.ToInt32(RecordLength));
                                    // Extract_SLST_FixedLineVariableLength();
                                    Extract_SLST_FixedLineVariableLength(FilePath, FileName, ltTxnValidate, ltTxnFields, ltPCIDSS, Convert.ToInt32(RecordLength));
                                    Write("Method called Extract_SLST_FixedLineVariableLength & Parsing is completed");
                                }
                                break;
                            }
                        case "5":
                            if (ltModule[0].ModuleName.ToString() == "EJWINCORENCR")
                                EJPARSER(FilePath, FileName, UploadSeperator.ToString(), ltPCIDSS);
                            //EJWINCORENCR(FilePath, FileName, UploadSeperator.ToString(), ltPCIDSS);
                            else if (ltModule[0].ModuleName.ToString() == "VISA") VISAISSExtract(FilePath, FileName, UploadSeperator.ToString(), ltPCIDSS);
                            else if (ltModule[0].ModuleName.ToString() == "VISAACQ") VISAACQExtract(FilePath, FileName, UploadSeperator.ToString(), ltPCIDSS);
                            else if (ltModule[0].ModuleName.ToString() == "IPMOUTGOING") IPMOUTGOING(FilePath, FileName, UploadSeperator.ToString(), ltPCIDSS);
                            else if (ltModule[0].ModuleName.ToString() == "CBSISO") CBSISO(FilePath, FileName, UploadSeperator.ToString(), ltPCIDSS);
                            else if (ltModule[0].ModuleName.ToString() == "SWIFTMSG") SWIFT(FilePath, FileName, UploadSeperator.ToString(), ltPCIDSS);
                            break;
                    }
                }
            }
            else
            {
                Write("File detail is not configured or not found");
                ErrorMsg = "File detail is not configured or not found";
                return;
            }
        }
        public static string Hex2Ascii(string hexString)
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < hexString.Length; i += 2)
            {
                string hs = hexString.Substring(i, 2);
                sb.Append(Convert.ToString(Convert.ToChar(Int32.Parse(hexString.Substring(i, 2), System.Globalization.NumberStyles.HexNumber))));
            }
            return sb.ToString();
        }
        public string ConvertHexToString(string HexValue)
        {
            string StrValue = "";
            while (HexValue.Length > 0)
            {
                StrValue += System.Convert.ToChar(System.Convert.ToUInt32(HexValue.Substring(0, 2), 16)).ToString();
                HexValue = HexValue.Substring(2, HexValue.Length - 2);
            }
            return StrValue;
        }
        public static string ConvertHex(string hexString)
        {
            try
            {
                string ascii = string.Empty;

                for (int i = 0; i < hexString.Length; i += 2)
                {
                    string hs = string.Empty;

                    hs = hexString.Substring(i, 2);
                    ulong decval = Convert.ToUInt64(hs, 16);
                    long deccc = Convert.ToInt64(hs, 16);
                    char character = Convert.ToChar(deccc);
                    ascii += character;

                }

                return ascii;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }

            return string.Empty;
        }
        private static string hex2binary(string hexvalue)
        {
            string Pbinaryval = string.Empty;
            string Sbinaryval = string.Empty;

            Pbinaryval = Convert.ToString(Convert.ToInt64(hexvalue.Substring(0, 16), 16), 2);
            if (Pbinaryval.Length != hexvalue.Substring(0, 16).Length * 4)
            {
                int bitsdifference = hexvalue.Substring(0, 16).Length * 4 - Pbinaryval.Length;
                for (int i = 0; i < bitsdifference; i++)
                {
                    Pbinaryval = "0" + Pbinaryval;
                }
            }

            Sbinaryval = Convert.ToString(Convert.ToInt64(hexvalue.Substring(16), 16), 2);
            if (Sbinaryval.Length != hexvalue.Substring(16).Length * 4)
            {
                int bitsdifference = hexvalue.Substring(16).Length * 4 - Sbinaryval.Length;
                for (int i = 0; i < bitsdifference; i++)
                {
                    Sbinaryval = "0" + Sbinaryval;
                }
            }

            return Pbinaryval + Sbinaryval;

        }
        public static string hex2Decimal(string hexvalue)
        {
            return Convert.ToString(int.Parse(hexvalue, System.Globalization.NumberStyles.HexNumber));
        }
        public string IPMOUTGOING(string FilePath, string FileName, string fileSplitter, List<List_PCIDSS> ltPCIDSS)
        {
            try
            {
                byte[] bytes = System.IO.File.ReadAllBytes(FilePath + "\\" + FileName);
                string hex = BitConverter.ToString(bytes).Replace("-40-", "-00-").Replace("-", "").ToString();
                IPMFileParser(hex.Substring(254).ToString());

                return "SUCCESS";
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }
        public string CBSISO(string FilePath, string FileName, string fileSplitter, List<List_PCIDSS> ltPCIDSS)
        {
            try
            {
                BIM_ISO8583.NET.ISO8583 iso = new BIM_ISO8583.NET.ISO8583();
                StreamReader FileReader = new StreamReader(FilePath + "\\" + FileName);
                string Current_Line = string.Empty;
                string write_Line = string.Empty;
                string recordval = string.Empty;
                MaskKey = ltPCIDSS[0].PCI_MASK_CHAR.ToString();
                TripledesKey = ltPCIDSS[0].PCI_EKEY.ToString();
                while (!FileReader.EndOfStream)
                {
                    string[] DE = new string[130];
                    Current_Line = FileReader.ReadLine();
                    try
                    {
                        if ((Current_Line.Substring(Current_Line.IndexOf("Response Ready :") + 16).Trim() != "") && Current_Line.Contains("Response Ready ") && Current_Line.Length > 200)
                        {
                            DE = iso.Parse1(Current_Line.Substring(Current_Line.IndexOf("Response Ready :") + 21));
                            //recordval = DE[129] + "|" + PCI.Masking(DE[2], MaskKey) + "|" + PCI.HashSHA512(DE[2]) + "|" + PCI.EncryptTripleDES(DE[2], TripledesKey) + "|" + DE[3] + "|" + DE[4] + "|" + DE[5] + "|" + DE[6] + "|" + DE[7] + "|" + DE[8] + "|" + DE[9] + "|" + DE[10] + "|" + DE[11] + "|" + DE[12] + "|" + DE[13] + "|" + DE[14] + "|" + DE[15] + "|" + DE[16] + "|" + DE[17] + "|" + DE[18] + "|" + DE[19] + "|" + DE[20] + "|" + DE[21] + "|" + DE[22] + "|" + DE[23] + "|" + DE[24] + "|" + DE[25] + "|" + DE[26] + "|" + DE[27] + "|" + DE[28] + "|" + DE[29] + "|" + DE[30] + "|" + DE[31] + "|" + DE[32] + "|" + DE[33] + "|" + DE[34] + "|" + DE[35] + "|" + DE[36] + "|" + DE[37] + "|" + DE[38] + "|" + DE[39] + "|" + DE[40] + "|" + DE[41] + "|" + DE[42] + "|" + DE[43] + "|" + DE[44] + "|" + DE[45] + "|" + DE[46] + "|" + DE[47] + "|" + DE[48] + "|" + DE[49] + "|" + DE[50] + "|" + DE[51] + "|" + DE[52] + "|" + DE[53] + "|" + DE[54] + "|" + DE[55] + "|" + DE[56] + "|" + DE[57] + "|" + DE[58] + "|" + DE[59] + "|" + DE[60] + "|" + DE[61] + "|" + DE[62] + "|" + DE[63] + "|" + DE[64] + "|" + DE[65] + "|" + DE[66] + "|" + DE[67] + "|" + DE[68] + "|" + DE[69] + "|" + DE[70] + "|" + DE[71] + "|" + DE[72] + "|" + DE[73] + "|" + DE[74] + "|" + DE[75] + "|" + DE[76] + "|" + DE[77] + "|" + DE[78] + "|" + DE[79] + "|" + DE[80] + "|" + DE[81] + "|" + DE[82] + "|" + DE[83] + "|" + DE[84] + "|" + DE[85] + "|" + DE[86] + "|" + DE[87] + "|" + DE[88] + "|" + DE[89] + "|" + DE[90] + "|" + DE[91] + "|" + DE[92] + "|" + DE[93] + "|" + DE[94] + "|" + DE[95] + "|" + DE[96] + "|" + DE[97] + "|" + DE[98] + "|" + DE[99] + "|" + DE[100] + "|" + DE[101] + "|" + DE[102] + "|" + DE[103] + "|" + DE[104] + "|" + DE[105] + "|" + DE[106] + "|" + DE[107] + "|" + DE[108] + "|" + DE[109] + "|" + DE[110] + "|" + DE[111] + "|" + DE[112] + "|" + DE[113] + "|" + DE[114] + "|" + DE[115] + "|" + DE[116] + "|" + DE[117] + "|" + DE[118] + "|" + DE[119] + "|" + DE[120] + "|" + DE[121] + "|" + DE[122] + "|" + DE[123];
                            if ((Convert.ToDecimal(DE[4]) / 100) != 0)
                            {
                                string network_name = (string.IsNullOrEmpty(DE[62]) ? "" : DE[62].Substring((DE[62].IndexOf("LGNT21024") + 9), 10).Replace("CBE1      ", "CBE").Replace("ETH       ", "ENS").Replace("MDS       ", "MASTER").Replace("BNET      ", "MASTER").Replace("CUP       ", "CUP").Replace("VISA_SMS  ", "VISA").Replace("VISA_BASEI", "VISA"));
                                if (network_name == "CBE")
                                    network_name = CheckTerminal(DE[41].Trim());
                                //else
                                //    network_name = network_name;
                                recordval = DE[129] + UploadSeperator + PCI.Masking(DE[2], MaskKey) + UploadSeperator + PCI.EncryptTripleDES(DE[2], TripledesKey) + UploadSeperator + PCI.HashSHA512(DE[2]) + UploadSeperator + DE[3] + UploadSeperator + (Convert.ToDecimal(DE[4]) / 100).ToString() + UploadSeperator + DE[7] + UploadSeperator + DE[11] + UploadSeperator + FormatDate("yymmdd", DE[12].Substring(0, 6), "dd-MMM-yy") + UploadSeperator + DE[18] + UploadSeperator + DE[19] + UploadSeperator + DE[22] + UploadSeperator + DE[32] + UploadSeperator + DE[33] + UploadSeperator + DE[37] + UploadSeperator + DE[38] + UploadSeperator + DE[39] + UploadSeperator + DE[41] + UploadSeperator + DE[42] + UploadSeperator + DE[43] + UploadSeperator + DE[49] + UploadSeperator + DE[102] + UploadSeperator + (DE[12].Substring(6, 2) + ":" + DE[12].Substring(8, 2) + ":" + DE[12].Substring(10, 2)) + UploadSeperator + FileName + UploadSeperator + network_name + UploadSeperator + (string.IsNullOrEmpty(DE[123]) ? "" : ((DE[123].Length >= 42) ? DE[123].Substring(27, 15) : "")) + UploadSeperator + (string.IsNullOrEmpty(DE[62]) ? "" : DE[62].Substring((DE[62].IndexOf("LGNT21024") + 9), 10)) + UploadSeperator + (DE[3].ToString() == "000000" ? "POS" : "ATM") + UploadSeperator + UploadFileName;

                                WriteExtractedLine(recordval.Trim());
                                ExtractedRecordCount++;
                                TotalRecordCount++;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        continue;

                    }

                }
                FileReader.Close();

                return "SUCCESS";
            }
            catch (Exception ex)
            {
                Write("Exception in WINCORE ATM EJ :" + ex.ToString());
                return "";
            }          
        }
          public string CheckTerminal(string terminal)
          {
              string checkterminal = "";
              DataTable dt=new DataTable();
              if (HttpContext.Current.Session["General_DB"].ToString() == "1")
              {
                 
                  OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                  DAL.ReturnDataTable("Select Terminal_id as id from Recon_config_terminal where terminal_id='" + terminal + "' UNION Select POS_MACHINE_ID as id from RECON_CONFIG_MERCHANT_POS where POS_MACHINE_ID='" + terminal + "'", CommandType.Text, dt);
              }
              if (dt.Rows.Count > 0)
                  return "CBE";
              else
                  return "ENS";
                                //OracleCommand com = new OracleCommand();
                  //OracleConnection con = new OracleConnection();
                  //com.Connection = con;
                  //con.Open();
                  //com.Connection = GetConnection();
                  //string checkterminals = "Select Terminal_id from Recon_config_terminal where terminal_id='" + terminal  + "'";
                  //object obj = com.ExecuteScalar().ToString();
                  //if (obj == null)
                  //    return "";
                  //else
                  //    return obj.ToString();
                  //con.Dispose();
                  //con.Close();
               return checkterminal;              
          }
        public string SWIFT(string FilePath, string FileName, string fileSplitter, List<List_PCIDSS> ltPCIDSS)
        {
            string RecordVal = string.Empty;
            //MTParser mTParser = new MTParser();
            //mTParser.SeperateSWIFTFile(File.ReadAllText(txtSourcePath.Text));
            string str = string.Empty;
            using (StreamReader sr = File.OpenText(FilePath + FileName))
            {
                str = sr.ReadToEnd();
            }
            string[] stringSeparators = new string[] { "{1:F01" };
            string[] strs = str.Split(stringSeparators, StringSplitOptions.None);

            foreach (string EachSwift in strs)
            {
                RecordVal = string.Empty;
                if ((EachSwift.Contains("{") && EachSwift.Contains("}")) && EachSwift.Contains("{2:"))
                //  if (EachSwift.Contains("{") && EachSwift.Contains("}"))
                {
                    SwiftMessage message = new SwiftMessage();
                    message.ParseSwiftMessage("{1:F01" + EachSwift.ToString().Trim());
                    for (int i = 0; i < message.Block4.Count; i++)
                    {
                        if (message.Block4[i].TagName == "61")
                        {
                            if (message.Block4[i + 1].TagName != "62F" && message.Block4[i + 1].TagName != "62M")
                            {
                                //+ "^" + message.Block2.BranchCode
                                RecordVal = message.Block1.ApplicationID + "^" + message.Block1.SenderBIC + "^" + message.Block1.SequenceNumber + "^" + message.Block1.ServiceID + "^" + message.Block1.SessionNumber + "^" + message.Block2.SwiftDirection + "^" + message.Block2.MessageType + "^" + message.Block2.ReceiverBIC + "^" + message.Block4[0].Value + "^" + message.Block4[1].Value + "^" + message.Block4[2].Value + "^" + message.Block4[3].Value.Replace(",", ".") + "^" + message.Block4[i].Value.Replace(",", "");
                                RecordVal = RecordVal + "^^^^^" + UploadFileName;
                                WriteExtractedLine(RecordVal.Trim());
                                ExtractedRecordCount++;
                                TotalRecordCount++;
                            }
                            else
                            {
                                //+ "^" + message.Block2.BranchCode
                                RecordVal = message.Block1.ApplicationID + "^" + message.Block1.SenderBIC + "^" + message.Block1.SequenceNumber + "^" + message.Block1.ServiceID + "^" + message.Block1.SessionNumber + "^" + message.Block2.SwiftDirection + "^" + message.Block2.MessageType + "^" + message.Block2.ReceiverBIC + "^" + message.Block4[0].Value + "^" + message.Block4[1].Value + "^" + message.Block4[2].Value + "^" + message.Block4[3].Value.Replace(",", ".") + "^" + message.Block4[i].Value.Replace(",", "");
                            }
                        }

                        if (message.Block4[i].TagName == "62M" || message.Block4[i].TagName == "62a" || message.Block4[i].TagName == "62F")
                        {
                            RecordVal = RecordVal + "^" + message.Block4[i].Value;
                            RecordVal = RecordVal + "^" + UploadFileName;
                            WriteExtractedLine(RecordVal.Trim());
                            ExtractedRecordCount++;
                            TotalRecordCount++;
                        }
                    }
                }
            }
            return "";
        }
        public Boolean IPMFileParser(string StrPharse)
        {
            try
            {
                string MsgType = string.Empty;
                string PrimarySecodaryBitmap = string.Empty;
                string TxnRecord = string.Empty;
                string RecordValue = string.Empty;
                int Recordlen = 0;
                BIM_ISO8583.NET.ISO8583 ISOMSG = new BIM_ISO8583.NET.ISO8583();
                string recordline = string.Empty;
                string strFrame = string.Empty;
                string recordval = string.Empty;
                MaskKey = ltPCIDSS[0].PCI_MASK_CHAR.ToString();
                TripledesKey = ltPCIDSS[0].PCI_EKEY.ToString();
                RecordValue = StrPharse;

                for (int i = 0; i < RecordValue.Length; i++)
                {
                    int bytelength = 8;
                    if (RecordValue.Substring(0, 25).Contains("31363434"))
                    {
                        bytelength = RecordValue.IndexOf("31363434");
                        TxnRecord = RecordValue.Substring(bytelength, Convert.ToInt32(hex2Decimal(RecordValue.Substring(0, bytelength)).ToString()) * 2);
                    }
                    else if (RecordValue.Substring(0, 25).Contains("31323430"))
                    {
                        bytelength = RecordValue.IndexOf("31323430");
                        TxnRecord = RecordValue.Substring(bytelength, Convert.ToInt32(hex2Decimal(RecordValue.Substring(0, bytelength)).ToString()) * 2);
                    }
                    else
                    {
                        //bytelength = RecordValue.IndexOf("31323430");
                        RecordValue = RecordValue.Substring(RecordValue.IndexOf("31323430") - 8);
                        TxnRecord = RecordValue.Substring(bytelength, Convert.ToInt32(hex2Decimal(RecordValue.Substring(0, bytelength)).ToString()) * 2);
                    }

                    Recordlen = TxnRecord.Length + bytelength;

                    RecordValue = RecordValue.Remove(0, Recordlen);

                    recordline = Hex2Ascii(TxnRecord).Substring(0, 4) + TxnRecord.Substring(8, 32) + @Hex2Ascii(@TxnRecord.Substring(40).ToString());
                    recordline = @recordline.ToString();
                    MaskKey = ltPCIDSS[0].PCI_MASK_CHAR.ToString();
                    TripledesKey = ltPCIDSS[0].PCI_EKEY.ToString();
                    //Only 1240 Msg
                    if (recordline.Substring(0, 4) == "1240")
                    {
                        strFrame = string.Empty;
                        string[] DE = new string[130];
                        try
                        {
                            DE = ISOMSG.Parse(recordline);
                            recordval = DE[129] + UploadSeperator + PCI.Masking(DE[2], MaskKey) + UploadSeperator + DE[3] + UploadSeperator + DecimalConversion(DE[4], 2) + UploadSeperator + DE[5] + UploadSeperator + DE[6] + UploadSeperator + DE[9] + UploadSeperator + DE[10] + UploadSeperator + FormatDate("yymmdd", DE[12].Substring(0, 6), "dd-MMM-yy") + UploadSeperator + (DE[12].Substring(6, 2) + ":" + DE[12].Substring(8, 2) + ":" + DE[12].Substring(10, 2)) + UploadSeperator + DE[14] + UploadSeperator + DE[22] + UploadSeperator + DE[23] + UploadSeperator + DE[24] + UploadSeperator + DE[25] + UploadSeperator + DE[26] + UploadSeperator + DE[30] + UploadSeperator + DE[31] + UploadSeperator + DE[32] + UploadSeperator + DE[33] + UploadSeperator + DE[37] + UploadSeperator + DE[38] + UploadSeperator + DE[40] + UploadSeperator + DE[41] + UploadSeperator + DE[42] + UploadSeperator + DE[43] + UploadSeperator + DE[48] + UploadSeperator + DE[49] + UploadSeperator + DE[50] + UploadSeperator + DE[51] + UploadSeperator + DE[54] + UploadSeperator + DE[63] + UploadSeperator + DE[71] + UploadSeperator + DE[72] + UploadSeperator + DE[73] + UploadSeperator + DE[93] + UploadSeperator + DE[94] + UploadSeperator + DE[95] + UploadSeperator + DE[100] + UploadSeperator + DE[111] + UploadSeperator + PCI.HashSHA512(DE[2]) + UploadSeperator + PCI.EncryptTripleDES(DE[2], TripledesKey) + UploadSeperator + UploadFileName;
                            WriteExtractedLine(recordval.Trim());
                            ExtractedRecordCount++;
                            TotalRecordCount++;
                        }
                        catch (Exception Ex)
                        {
                            continue;
                        }
                        recordval = string.Empty;
                    }
                }
                return true;
            }
            catch (Exception ex)
            { return false; }
        }
        public void EJWINCOREDIEBOLD(string Filepath, string FileName, char UploadSeperator)
        {
            DataTable dat = new DataTable();
            string Query = string.Empty;

            //DataTable dt = new DataTable();
            Query = "SELECT A.TERMINAL_TYPE FROM RECON_CONFIG_TERMINAL A INNER JOIN RECON_CONFIG_TERMINALMAKE B ON A.TERMINAL_TYPE=B.TERMINAL_NAME WHERE A.TERMINAL_ID='" + FileName.Substring(3, 8).ToString() + "'";
            if (dbFlag == 1)
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dat);
                if (dat.Rows.Count > 0)
                {
                    switch (dat.Rows[0]["TERMINAL_TYPE"].ToString())
                    {
                        case "WINCOR":
                            {
                                StreamReader FileReader = new StreamReader(Filepath + FileName);
                                FileInfo finfo = new FileInfo(Filepath);
                                PCIDSS.PCIDSS PCI = new PCIDSS.PCIDSS();
                                string Current_Line = string.Empty;
                                string Temp_Fld = string.Empty;
                                string RejectLine = string.Empty;
                                string Track2_Data = string.Empty;
                                string Txn_Type = string.Empty;
                                string Bank_Name = string.Empty;
                                string Terminal_Loc = string.Empty;

                                string Resp_Code = string.Empty;
                                string TRACENUMBER = string.Empty;
                                string Txn_Date = string.Empty;
                                string Txn_Time = string.Empty;
                                string Pan = string.Empty;
                                string EPan = string.Empty;
                                string Tripledeskey = string.Empty;
                                Tripledeskey = GetXMLNodeValue("XMLRecon.xml", "TRIPLEDESKEY");
                                string HPan = string.Empty;
                                string RRN = string.Empty;
                                string Ac_Num = string.Empty;
                                string Txn_Status = string.Empty;
                                string Write_Line = string.Empty;
                                //string[] CA;
                                //string[] CW;
                                string Terminal_ID = string.Empty;
                                string Amount = string.Empty;
                                int num;
                                bool isNum = false;
                                bool Start_Extract_Flag = false;


                                while (!FileReader.EndOfStream)
                                {

                                    try
                                    {
                                        Current_Line = "";
                                        Current_Line = FileReader.ReadLine();
                                        Pan = "";


                                        if (Current_Line.Contains("***TRANSACTIONDETAILS***"))
                                        {
                                            Start_Extract_Flag = true;
                                            Current_Line = FileReader.ReadLine();

                                        }
                                        if (Start_Extract_Flag)
                                        {
                                            TotalRecordCount++;
                                            for (int i = 0; 8 > i; i++)
                                            {
                                                switch (i)
                                                {
                                                    case 0:
                                                        Terminal_ID = string.Empty;
                                                        Terminal_ID = Current_Line.Trim();
                                                        break;
                                                    case 1:
                                                        Txn_Date = FormatDate("dd/mm/yy", Current_Line.Substring(0, 8).Trim(), "dd-MMM-yy");
                                                        Txn_Time = Current_Line.Substring(9, 8).Replace(":", "").Trim();
                                                        break;
                                                    case 2:
                                                        Txn_Type = Current_Line.Trim();
                                                        break;
                                                    case 3:
                                                        TRACENUMBER = Current_Line.Trim();
                                                        break;
                                                    case 4:
                                                        Pan = PCI.Masking(Current_Line.ToString().Trim(), "X");
                                                        HPan = PCI.HashSHA512(Current_Line.ToString());
                                                        EPan = PCI.EncryptTripleDES(Current_Line.ToString(), Tripledeskey);
                                                        break;
                                                    case 5:
                                                        RRN = Current_Line.Trim();
                                                        break;
                                                    case 6:
                                                        Amount = Current_Line.ToString().Trim().Replace(" ", "").Replace(".00", "");
                                                        break;
                                                    case 7:
                                                        Resp_Code = Current_Line.ToString().Trim().Replace("000", "0");
                                                        break;
                                                }
                                                Current_Line = FileReader.ReadLine();
                                            }
                                            isNum = Int32.TryParse(Pan.Substring(0, 6), out num);

                                        }



                                        if (Pan != "" && isNum)
                                        {
                                            Write_Line = Terminal_ID + UploadSeperator + Txn_Date + UploadSeperator + Txn_Time + UploadSeperator + TRACENUMBER + UploadSeperator + Pan + UploadSeperator + HPan + UploadSeperator + EPan + UploadSeperator + RRN + UploadSeperator + Amount + UploadSeperator + Resp_Code + UploadSeperator + UploadFileName;
                                            WriteExtractedLine(Write_Line);
                                            ExtractedRecordCount++;
                                            Start_Extract_Flag = false;
                                        }
                                        else if (Terminal_ID != "" && Txn_Date != "" && Txn_Time != "" && Pan != "" && Resp_Code != "" && Amount != "" && RRN != "")
                                        {
                                            Write_Line = Terminal_ID + UploadSeperator + Txn_Date + UploadSeperator + Txn_Time + UploadSeperator + TRACENUMBER + UploadSeperator + Pan + UploadSeperator + HPan + UploadSeperator + EPan + UploadSeperator + RRN + UploadSeperator + Amount + UploadSeperator + Resp_Code + UploadSeperator + UploadFileName;
                                            WriteRejectedLine(Write_Line);
                                            RejectedRecordCount++;
                                            Start_Extract_Flag = false;
                                        }

                                    }

                                    catch (Exception ex)
                                    {
                                        Write("Exception in WINCORE ATM EJ :" + ex.ToString());
                                        RejectedRecordCount++;
                                    }

                                }
                                FileReader.Close();
                                Write("File Extracted Details : File Name :" + FileName);
                                Write("Total Records : " + TotalRecordCount);
                                Write("Extracted Records : " + ExtractedRecordCount);
                                Write("Rejectd Records : " + RejectedRecordCount);
                                Write("WINCORE ATM EJ File is Extracted Successfully: ");

                            }
                            break;
                        case "NCR":
                            {
                                StreamReader FileReader = new StreamReader(Filepath + FileName);
                                FileInfo finfo = new FileInfo(Filepath);
                                PCIDSS.PCIDSS PCI = new PCIDSS.PCIDSS();
                                string Current_Line = string.Empty;
                                string Temp_Fld = string.Empty;
                                string RejectLine = string.Empty;
                                string Track2_Data = string.Empty;
                                string Txn_Type = string.Empty;
                                string Bank_Name = string.Empty;
                                string Terminal_Loc = string.Empty;

                                string Resp_Code = string.Empty;
                                string TRACENUMBER = string.Empty;
                                string Txn_Date = string.Empty;
                                string Txn_Time = string.Empty;
                                string Pan = string.Empty;
                                string EPan = string.Empty;
                                string Tripledeskey = string.Empty;
                                Tripledeskey = GetXMLNodeValue("XMLRecon.xml", "TRIPLEDESKEY");
                                string HPan = string.Empty;
                                string RRN = string.Empty;
                                string Ac_Num = string.Empty;
                                string Txn_Status = string.Empty;
                                string Write_Line = string.Empty;
                                //string[] CA;
                                //string[] CW;
                                string Terminal_ID = string.Empty;
                                string Amount = string.Empty;
                                int num;
                                bool isNum = false;
                                bool Start_Extract_Flag = false;


                                while (!FileReader.EndOfStream)
                                {

                                    try
                                    {
                                        Current_Line = "";
                                        Current_Line = FileReader.ReadLine();
                                        Pan = "";


                                        if (Current_Line.Contains("***TRANSACTIONDETAILS***"))
                                        {
                                            Start_Extract_Flag = true;
                                            Current_Line = FileReader.ReadLine();

                                        }
                                        if (Start_Extract_Flag)
                                        {
                                            TotalRecordCount++;
                                            for (int i = 0; 8 > i; i++)
                                            {
                                                switch (i)
                                                {
                                                    case 0:
                                                        Terminal_ID = string.Empty;
                                                        Terminal_ID = Current_Line.Trim();
                                                        break;
                                                    case 1:
                                                        Txn_Date = FormatDate("dd/mm/yy", Current_Line.Substring(0, 8).Trim(), "dd-MMM-yy");
                                                        Txn_Time = Current_Line.Substring(9, 8).Replace(":", "").Trim();
                                                        break;
                                                    case 2:
                                                        Txn_Type = Current_Line.Trim();
                                                        break;
                                                    case 3:
                                                        TRACENUMBER = Current_Line.Trim();
                                                        break;
                                                    case 4:
                                                        Pan = PCI.Masking(Current_Line.ToString().Trim(), "X");
                                                        HPan = PCI.HashSHA512(Current_Line.ToString());
                                                        EPan = PCI.EncryptTripleDES(Current_Line.ToString(), Tripledeskey);
                                                        break;
                                                    case 5:
                                                        RRN = Current_Line.Trim();
                                                        break;
                                                    case 6:
                                                        Amount = Current_Line.ToString().Trim().Replace(" ", "").Replace(".00", "");
                                                        break;
                                                    case 7:
                                                        Resp_Code = Current_Line.ToString().Trim().Replace("000", "0");
                                                        break;
                                                }
                                                Current_Line = FileReader.ReadLine();
                                            }
                                            isNum = Int32.TryParse(Pan.Substring(0, 6), out num);

                                        }



                                        if (Pan != "" && isNum)
                                        {
                                            Write_Line = Terminal_ID + UploadSeperator + Txn_Date + UploadSeperator + Txn_Time + UploadSeperator + TRACENUMBER + UploadSeperator + Pan + UploadSeperator + HPan + UploadSeperator + EPan + UploadSeperator + RRN + UploadSeperator + Amount + UploadSeperator + Resp_Code + UploadSeperator + UploadFileName;
                                            WriteExtractedLine(Write_Line);
                                            ExtractedRecordCount++;
                                            Start_Extract_Flag = false;
                                        }
                                        else if (Terminal_ID != "" && Txn_Date != "" && Txn_Time != "" && Pan != "" && Resp_Code != "" && Amount != "" && RRN != "")
                                        {
                                            Write_Line = Terminal_ID + UploadSeperator + Txn_Date + UploadSeperator + Txn_Time + UploadSeperator + TRACENUMBER + UploadSeperator + Pan + UploadSeperator + HPan + UploadSeperator + EPan + UploadSeperator + RRN + UploadSeperator + Amount + UploadSeperator + Resp_Code + UploadSeperator + UploadFileName;
                                            WriteRejectedLine(Write_Line);
                                            RejectedRecordCount++;
                                            Start_Extract_Flag = false;
                                        }

                                    }

                                    catch (Exception ex)
                                    {
                                        Write("Exception in WINCORE ATM EJ :" + ex.ToString());
                                        RejectedRecordCount++;
                                    }

                                }
                                FileReader.Close();
                                Write("File Extracted Details : File Name :" + FileName);
                                Write("Total Records : " + TotalRecordCount);
                                Write("Extracted Records : " + ExtractedRecordCount);
                                Write("Rejectd Records : " + RejectedRecordCount);
                                Write("WINCORE ATM EJ File is Extracted Successfully: ");

                            }
                            break;

                    }
                }
            }
        }

        /******Single Line Single Transaction Fixed Line******/
        private void Extract_SLST_FixedLine(string FilePath, string FileName, List<List_Txn_Fields_Validation> ltTxnValidate, List<List_Txn_Fields> ltTxnFields, List<List_PCIDSS> ltPCIDSS, Int32 RecordLength)
        {
            PCIDSS.PCIDSS pci = new PCIDSS.PCIDSS();
            StreamReader file = new StreamReader(FilePath + FileName);
            try
            {
                string recordLine = string.Empty;
                string Value = string.Empty;
                long LineNo = 1;
                while (!file.EndOfStream)
                {
                    TotalRecordCount++;
                    if (((recordLine = file.ReadLine()).Trim() != string.Empty) && recordLine.Length == RecordLength)
                    {
                        foreach (var sublstItem in ltTxnFields)
                        {
                            try
                            {
                                if (sublstItem.FieldFrom == "FC")
                                    Value = recordLine.Substring(Convert.ToInt32(sublstItem.FieldStartPos) - 1, Convert.ToInt32(sublstItem.FieldLength)).Trim();
                                //Value = recordLine.Substring(Convert.ToInt32(sublstItem.FieldStartPos), Convert.ToInt32(sublstItem.FieldLength)).Trim();
                                else if (sublstItem.FieldFrom == "FN")
                                    Value = FileName.Substring(Convert.ToInt32(sublstItem.FieldStartPos) - 1, Convert.ToInt32(sublstItem.FieldLength)).Trim();
                                //Value = recordLine.Substring(Convert.ToInt32(sublstItem.FieldStartPos), Convert.ToInt32(sublstItem.FieldLength)).Trim();
                            }
                            catch (Exception Ex)
                            {
                                ErrorMsg = "Field Name: " + sublstItem.FieldName + " Exception:" + Ex.Message.ToString();
                                goto ErrorRaise;
                            }

                            try
                            {
                                if (Value == "" && sublstItem.FieldAvailability == 'M')
                                {
                                    ErrorMsg = "Field Name: " + sublstItem.FieldName + " : Field Contains null values";
                                    goto ErrorRaise;
                                }
                            }
                            catch (Exception ex)
                            {
                                Write("Exception While Parsing Extract_SLST_FixedLine " + ex.ToString());
                            }

                            if (ErrorMsg == "")
                            {
                                if (Value != "" && sublstItem.IsFieldFuncAvl && sublstItem.FieldFunctionScript.Contains("BeforeVal"))
                                    Value = HandleFieldFunction(Value, sublstItem.FieldFunctions, sublstItem.DateFormat);
                                if (ErrorMsg == "")
                                    sublstItem.Value = Value;
                                else
                                    goto ErrorRaise;
                            }



                            if (Value != string.Empty)
                                RaiseFieldTypeValidation(Value, sublstItem.FieldType, sublstItem.DateFormat);
                            if (ErrorMsg != "")
                            {
                                ErrorMsg = "Field Name: " + sublstItem.FieldName + " ->" + ErrorMsg;
                                goto ErrorRaise;
                            }

                            if (sublstItem.IsFieldValidateAvl)
                                ErrorMsg = HandleFieldValidation(Value, sublstItem.MapId);

                            if (ErrorMsg == "")
                            {
                                if (Value != "" && sublstItem.IsFieldFuncAvl)
                                    Value = HandleFieldFunction(Value, sublstItem.FieldFunctions, sublstItem.DateFormat);
                                if (ErrorMsg == "")
                                    sublstItem.Value = Value;
                                else
                                    goto ErrorRaise;
                            }
                            else
                                goto ErrorRaise;
                        }
                    ErrorRaise:
                        if (ErrorMsg != "")
                        {
                            WriteRejectedLine("L:" + LineNo.ToString() + ":" + recordLine + " ->" + ErrorMsg);
                            (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.Value = string.Empty);
                            ErrorMsg = string.Empty;
                            RejectedRecordCount++;
                            LineNo++;
                            continue;
                        }
                        else
                        {
                            var result = String.Join(UploadSeperator.ToString(), (from ts in ltTxnFields orderby ts.FieldOrder ascending select ts.Value).ToArray());
                            WriteExtractedLine(result.ToString() + UploadSeperator.ToString() + UploadFileName + (TxnViewer ? UploadSeperator.ToString() + recordLine : ""));
                            (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.Value = string.Empty);
                            ExtractedRecordCount++;
                        }
                    }
                    else
                    {
                        WriteRejectedLine("L:" + LineNo.ToString() + ":" + recordLine + " ->" + "Record Length Mismatch");
                        RejectedRecordCount++;
                        LineNo++;
                        continue;
                    }
                }
                Write("Extract_SLST_FixedLine Parsing is completed : " + FilePath + FileName);
                Write("TotalRecordCount : " + TotalRecordCount);
                Write("ExtractedRecordCount : " + ExtractedRecordCount);
                Write("RejectedRecordCount : " + RejectedRecordCount);
            }
            catch (Exception Ex)
            {
                ErrorMsg = Ex.Message;
            }
            finally
            {
                file.Dispose();
                file.Close();
            }

        }

        /******Single Line Single Transaction Fixed Line Variable Length******/
        private void Extract_SLST_FixedLineVariableLength(string FilePath, string FileName, List<List_Txn_Fields_Validation> ltTxnValidate, List<List_Txn_Fields> ltTxnFields, List<List_PCIDSS> ltPCIDSS, Int32 RecordLength)
        {
            PCIDSS.PCIDSS pci = new PCIDSS.PCIDSS();
            StreamReader file = new StreamReader(FilePath + FileName);
            try
            {
                string recordLine = string.Empty;
                string Value = string.Empty;
                long LineNo = 1;
                while (!file.EndOfStream)
                {
                    TotalRecordCount++;
                    recordLine = (recordLine = file.ReadLine()).Trim();
                    recordLine = recordLine.PadRight(RecordLength, ' ');
                    if ((recordLine != string.Empty) && recordLine.Length >= RecordLength)
                    {
                        foreach (var sublstItem in ltTxnFields)
                        {
                            try
                            {
                                if (sublstItem.FieldFrom == "FC")
                                    Value = recordLine.Substring(Convert.ToInt32(sublstItem.FieldStartPos) - 1, Convert.ToInt32(sublstItem.FieldLength)).Trim();
                                //Value = recordLine.Substring(Convert.ToInt32(sublstItem.FieldStartPos), Convert.ToInt32(sublstItem.FieldLength)).Trim();
                                else if (sublstItem.FieldFrom == "FN")
                                    Value = FileName.Substring(Convert.ToInt32(sublstItem.FieldStartPos) - 1, Convert.ToInt32(sublstItem.FieldLength)).Trim();
                                //Value = recordLine.Substring(Convert.ToInt32(sublstItem.FieldStartPos), Convert.ToInt32(sublstItem.FieldLength)).Trim();
                            }
                            catch (Exception Ex)
                            {
                                ErrorMsg = "Field Name: " + sublstItem.FieldName + " Exception:" + Ex.Message.ToString();
                                goto ErrorRaise;
                            }

                            try
                            {
                                if (Value == "" && sublstItem.FieldAvailability == 'M')
                                {
                                    ErrorMsg = "Field Name: " + sublstItem.FieldName + " : Field Contains null values";
                                    goto ErrorRaise;
                                }
                            }
                            catch (Exception ex)
                            {
                                Write("Exception While Parsing Extract_SLST_FixedLine " + ex.ToString());
                            }

                            if (ErrorMsg == "")
                            {
                                if (Value != "" && sublstItem.IsFieldFuncAvl && sublstItem.FieldFunctionScript.Contains("BeforeVal"))
                                    Value = HandleFieldFunction(Value, sublstItem.FieldFunctions, sublstItem.DateFormat);
                                if (ErrorMsg == "")
                                    sublstItem.Value = Value;
                                else
                                    goto ErrorRaise;
                            }



                            if (Value != string.Empty)
                                RaiseFieldTypeValidation(Value, sublstItem.FieldType, sublstItem.DateFormat);
                            if (ErrorMsg != "")
                            {
                                ErrorMsg = "Field Name: " + sublstItem.FieldName + " ->" + ErrorMsg;
                                goto ErrorRaise;
                            }

                            if (sublstItem.IsFieldValidateAvl)
                                ErrorMsg = HandleFieldValidation(Value, sublstItem.MapId);

                            if (ErrorMsg == "")
                            {
                                if (Value != "" && sublstItem.IsFieldFuncAvl)
                                    Value = HandleFieldFunction(Value, sublstItem.FieldFunctions, sublstItem.DateFormat);
                                if (ErrorMsg == "")
                                    sublstItem.Value = Value;
                                else
                                    goto ErrorRaise;
                            }
                            else
                                goto ErrorRaise;
                        }
                    ErrorRaise:
                        if (ErrorMsg != "")
                        {
                            WriteRejectedLine("L:" + LineNo.ToString() + ":" + recordLine + " ->" + ErrorMsg);
                            (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.Value = string.Empty);
                            ErrorMsg = string.Empty;
                            RejectedRecordCount++;
                            LineNo++;
                            continue;
                        }
                        else
                        {
                            var result = String.Join(UploadSeperator.ToString(), (from ts in ltTxnFields orderby ts.FieldOrder ascending select ts.Value).ToArray());
                            WriteExtractedLine(result.ToString() + UploadSeperator.ToString() + UploadFileName + (TxnViewer ? UploadSeperator.ToString() + recordLine : ""));
                            (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.Value = string.Empty);
                            ExtractedRecordCount++;
                        }
                    }
                    else
                    {
                        WriteRejectedLine("L:" + LineNo.ToString() + ":" + recordLine + " ->" + "Record Length Mismatch");
                        RejectedRecordCount++;
                        LineNo++;
                        continue;
                    }
                }
                Write("Extract_SLST_FixedLine Parsing is completed : " + FilePath + FileName);
                Write("TotalRecordCount : " + TotalRecordCount);
                Write("ExtractedRecordCount : " + ExtractedRecordCount);
                Write("RejectedRecordCount : " + RejectedRecordCount);
            }
            catch (Exception Ex)
            {
                ErrorMsg = Ex.Message;
            }
            finally
            {
                file.Dispose();
                file.Close();
            }

        }

        /******Single Line Single Transaction Variable Line******/
        private void Extract_SLST_VariableLine(char FieldSeperator, string FilePath, string FileName, List<List_Txn_Fields_Validation> ltTxnValidate, List<List_Txn_Fields> ltTxnFields, List<List_PCIDSS> ltPCIDSS)
        {
            StreamReader file = new StreamReader(FilePath + FileName);

            try
            {
                string recordLine = string.Empty;
                string Value = string.Empty;
                string[] SplitValue = null;
                long LineNo = 1;
                while (!file.EndOfStream)
                {
                    TotalRecordCount++;
                    if ((recordLine = file.ReadLine()).Trim() != string.Empty)
                    {
                        SplitValue = recordLine.Split(FieldSeperator);
                        foreach (var sublstItem in ltTxnFields)
                        {
                            try
                            {
                                if (sublstItem.PCIFlag == "Y")
                                    if (sublstItem.FieldFrom == "FN") Value = FileName.Substring(Convert.ToInt32(sublstItem.FieldStartPos) - 1, (FileName.Length > Convert.ToInt32(sublstItem.FieldLength) ? Convert.ToInt32(sublstItem.FieldLength) : FileName.Length)).Trim();
                                    else Value = SplitValue[sublstItem.FieldOrder - 1].Substring(Convert.ToInt32(sublstItem.FieldStartPos), (SplitValue[sublstItem.FieldOrder - 1].Length > Convert.ToInt32(sublstItem.FieldLength) ? Convert.ToInt32(sublstItem.FieldLength) : SplitValue[sublstItem.FieldOrder - 1].Length)).Trim();
                                else if (sublstItem.FieldFrom == "FC")
                                    Value = SplitValue[sublstItem.FieldOrder - 1].Substring(Convert.ToInt32(sublstItem.FieldStartPos), (SplitValue[sublstItem.FieldOrder - 1].Length > Convert.ToInt32(sublstItem.FieldLength) ? Convert.ToInt32(sublstItem.FieldLength) : SplitValue[sublstItem.FieldOrder - 1].Length)).Trim();
                                else if (sublstItem.FieldFrom == "FN")
                                    Value = FileName.Substring(Convert.ToInt32(sublstItem.FieldStartPos) - 1, (FileName.Length > Convert.ToInt32(sublstItem.FieldLength) ? Convert.ToInt32(sublstItem.FieldLength) : FileName.Length)).Trim();
                            }
                            catch (Exception Ex)
                            {
                                ErrorMsg = "Field Name: " + sublstItem.FieldName + " Exception:" + Ex.Message.ToString().Replace("\n", "");
                                goto ErrorRaise;
                            }

                            try
                            {
                                if (Value == "" && sublstItem.FieldAvailability == 'M')
                                {
                                    ErrorMsg = "Field Name: " + sublstItem.FieldName + " : Field Contains null values";
                                    goto ErrorRaise;
                                }
                            }
                            catch (Exception ex)
                            {
                                Write("Exception in Extract_SLST_VariableLine while Checking Mandatory Fields" + ex.ToString());
                            }

                            if (ErrorMsg == "")
                            {
                                if (Value != "" && sublstItem.IsFieldFuncAvl && sublstItem.FieldFunctionScript.Contains("BeforeVal"))
                                    Value = HandleFieldFunction(Value, sublstItem.FieldFunctions, sublstItem.DateFormat);
                                if (ErrorMsg == "")
                                    sublstItem.Value = Value;
                                else
                                    goto ErrorRaise;
                            }

                            if (Value != "" && sublstItem.FieldType != "D")
                                RaiseFieldTypeValidation(Value, sublstItem.FieldType, sublstItem.DateFormat);
                            if (ErrorMsg != "")
                            {
                                ErrorMsg = "Field Name: " + sublstItem.FieldName + " ->" + ErrorMsg;
                                goto ErrorRaise;
                            }

                            if (sublstItem.IsFieldValidateAvl)
                                ErrorMsg = HandleFieldValidation(Value, sublstItem.MapId);

                            if (ErrorMsg == "")
                            {
                                if (Value != "" && sublstItem.IsFieldFuncAvl && sublstItem.FieldFunctionScript.Contains("AfterVal"))
                                { Value = HandleFieldFunction(Value, sublstItem.FieldFunctions, sublstItem.DateFormat).Trim(); }

                                if (ErrorMsg == "")
                                { sublstItem.Value = Value; }
                                else
                                { goto ErrorRaise; }

                                if (Value != "" && sublstItem.FieldType == "D")
                                {
                                    sublstItem.Value = Value;
                                    //RaiseFieldTypeValidation(Value, sublstItem.FieldType, sublstItem.DateFormat);
                                    //if (ErrorMsg == "")
                                    //{ sublstItem.Value = Value; }
                                    //else
                                    //{ goto ErrorRaise; }
                                }
                                else if (Value.Contains("Non-negative number required"))
                                {
                                    ErrorMsg = Value;
                                    goto ErrorRaise;

                                }
                            }
                            else
                            { goto ErrorRaise; }


                        }
                    ErrorRaise:
                        if (ErrorMsg != "")
                        {
                            WriteRejectedLine("L:" + LineNo.ToString() + ":" + recordLine + " ->" + ErrorMsg);
                            RejectedRecordCount++;
                            ErrorMsg = "";
                            (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.Value = string.Empty);
                            LineNo++;
                            continue;
                        }
                        else
                        {
                            var result = String.Join(UploadSeperator.ToString(), (from ts in ltTxnFields orderby ts.FieldOrder ascending select ts.Value).ToArray());
                            WriteExtractedLine(result.ToString() + UploadSeperator.ToString() + UploadFileName + (TxnViewer ? UploadSeperator.ToString() + (FieldSeperator == UploadSeperator ? recordLine.Replace(FieldSeperator, '-') : recordLine) : ""));
                            (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.Value = string.Empty);
                            ExtractedRecordCount++;
                        }
                    }
                    LineNo++;
                }
                Write("Extract_SLST_VariableLine Parsing is completed : " + FilePath + FileName);
                Write("TotalRecordCount : " + TotalRecordCount);
                Write("ExtractedRecordCount : " + ExtractedRecordCount);
                Write("RejectedRecordCount : " + RejectedRecordCount);
            }
            catch (Exception Ex)
            {
                ErrorMsg = Ex.Message;
            }
            finally
            {
                file.Dispose();
                file.Close();

            }
        }
        /******MultiLine Single Transaction Fixed Line*******/
        private void Extract_MLST_FixedLine(string FilePath, string FileName, List<List_Txn_Fields_Validation> ltTxnValidate, List<List_Txn_Fields> ltTxnFields, List<List_PCIDSS> ltPCIDSS)
        {
            PCIDSS.PCIDSS pci = new PCIDSS.PCIDSS();
            StreamReader file = new StreamReader(FilePath + FileName);
            /****Process Begin *******/
            string recordLine = string.Empty;
            string PreviousLine = string.Empty;
            long LineNo = 1;
            while (!file.EndOfStream)
            {

                if ((recordLine = file.ReadLine()).Trim() != string.Empty)
                {
                    //Update flag for Txn identifier matched item
                    (from ts in ltTxnIdentifier
                     where recordLine.Contains(ts.Keyword) && (ts.Type == 'S' || ts.Type == 'E')
                     select ts).ToList().ForEach(ts => ts.IsReached = true);

                    //Update flag for TxnBreakers
                    (from ts in ltTxnIdentifier
                     where PreviousLine.Contains(ts.Keyword) && (ts.Type == 'B')
                     select ts).ToList().ForEach(ts => ts.IsReached = true);

                    //Get count of start identifier matched item
                    var cntstartKey = ltTxnIdentifier.Where(item => item.IsReached == true && item.Type == 'S').Count();
                    //Get count of end identifier matched item
                    var cntEndKey = ltTxnIdentifier.Where(item => item.IsReached == true && item.Type == 'E').Count();
                    //Get count of end identifier matched item
                    var cntTxnBreaker = ltTxnIdentifier.Where(item => item.IsReached == true && item.Type == 'B').Count();


                    //Transaction reset
                    if (Convert.ToInt16(ltTxnIdentifier.Where(item => item.Type == 'E').Count()) == cntEndKey)
                        (from ts in ltTxnIdentifier select ts).ToList().ForEach(ts => ts.IsReached = false);

                    //Field operation will start
                    if (Convert.ToInt16(ltTxnIdentifier.Where(item => item.Type == 'S').Count()) == Convert.ToInt16(cntstartKey.ToString()) && Convert.ToInt16(ltTxnIdentifier.Where(item => item.Type == 'E').Count()) != Convert.ToInt16(cntEndKey.ToString()))
                    {

                        if (ErrorMsg != string.Empty)
                        {
                            var result = String.Join(UploadSeperator.ToString(), (from ts in ltTxnFields orderby ts.FieldOrder ascending select ts.Value).ToArray());
                            WriteRejectedLine("L:" + LineNo.ToString() + ": " + result.ToString() + " ->" + ErrorMsg);
                            ErrorMsg = string.Empty;
                            (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsFieldReached = false);
                            (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsKeyReached = false);
                            (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.Value = string.Empty);
                            continue;
                        }
                        else
                        {
                            //Write Field Content and Reset the field Values
                            var cntIsFieldReached = ltTxnFields.Where(item => item.IsFieldReached == true && item.FieldAvailability == 'M').Count();
                            var cntMandatory = ltTxnFields.Where(item => item.FieldAvailability == 'M').Count();
                            if (cntMandatory == cntIsFieldReached && cntTxnBreaker > 0)
                            {
                                (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsFieldReached = false);
                                (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsKeyReached = false);
                                var result = String.Join(UploadSeperator.ToString(), (from ts in ltTxnFields orderby ts.FieldOrder ascending select ts.Value).ToArray());
                                WriteExtractedLine(result.ToString());
                                (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.Value = string.Empty);
                            }
                        }

                    }
                    if (cntTxnBreaker > 0)
                    {
                        (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsFieldReached = false);
                        (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsKeyReached = false);
                        (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.Value = string.Empty);
                    }

                    PreviousLine = recordLine;
                }
                LineNo++;

            }
        }
        /******MultiLine Single Transaction Variable Line******/
        private void Extract_MLST_VariableLine_OLD(string FilePath, string FileName, List<List_Txn_Fields_Validation> ltTxnValidate, List<List_Txn_Fields> ltTxnFields, List<List_PCIDSS> ltPCIDSS)
        {
            PCIDSS.PCIDSS pci = new PCIDSS.PCIDSS();
            StreamReader file = new StreamReader(FilePath + FileName);
            StringBuilder sb = new StringBuilder();
            try
            {
                /****Process Begin *******/
                string recordLine = string.Empty;
                string PreviousLine = string.Empty;
                Boolean Txn_Identifier_SplitFlag = false;
                Boolean StartTxn_Flag = false;
                long LineNo = 1;
                while (!file.EndOfStream)
                {
                    Txn_Identifier_SplitFlag = false;
                    if ((recordLine = file.ReadLine()).Trim() != string.Empty)
                    {
                        if (StartTxn_Flag == false)
                            //Update flag for Txn identifier contains multiple OR conditions
                            (from ts in ltTxnIdentifier
                             where ts.Keyword.Contains('^') && ts.Type == 'S'
                             select ts).ToList().ForEach(ts => Txn_Identifier_SplitFlag = true);

                        //Update flag for Txn identifier matched item
                        if ((Txn_Identifier_SplitFlag) && (StartTxn_Flag == false))
                            (from ts in ltTxnIdentifier
                             where ts.Keyword.Contains(recordLine) && ts.Type == 'S'
                             select ts).ToList().ForEach(ts => ts.IsReached = StartTxn_Flag = true);
                        //else if ((StartTxn_Flag ) && (EndTxn_Flag == false))

                        else
                            (from ts in ltTxnIdentifier
                             where recordLine.Contains(ts.Keyword) && (ts.Type == 'S' || ts.Type == 'E')
                             select ts).ToList().ForEach(ts => ts.IsReached = true);

                        //Update flag for TxnBreakers
                        //(from ts in ltTxnIdentifier
                        // where PreviousLine.Contains(ts.Keyword) && (ts.Type == 'B')
                        // select ts).ToList().ForEach(ts => ts.IsReached = true);

                        //Get count of start identifier matched item
                        var cntstartKey = ltTxnIdentifier.Where(item => item.IsReached == true && item.Type == 'S').Count();
                        //Get count of end identifier matched item
                        var cntEndKey = ltTxnIdentifier.Where(item => item.IsReached == true && item.Type == 'E').Count();
                        //Get count of end identifier matched item
                        var cntTxnBreaker = ltTxnIdentifier.Where(item => item.IsReached == true && item.Type == 'B').Count();




                        //Field operation will start
                        //if (Convert.ToInt16(ltTxnIdentifier.Where(item => item.Type == 'S').Count()) == Convert.ToInt16(cntstartKey.ToString()) && Convert.ToInt16(ltTxnIdentifier.Where(item => item.Type == 'E').Count()) != Convert.ToInt16(cntEndKey.ToString()))
                        if (Convert.ToInt16(ltTxnIdentifier.Where(item => item.Type == 'S').Count()) == Convert.ToInt16(cntstartKey.ToString()))
                        {
                            //Update After Line Keyword Matching
                            (from tf in ltTxnFields
                             where recordLine.Contains(tf.Keyword) && (tf.KeywordPosition == "AL") && tf.IsFieldReached == false
                             select tf).ToList().ForEach(tf => tf.IsKeyReached = true);

                            //filter same line keyword matched fields
                            var lstMatchedFields = (from tf in ltTxnFields
                                                    where recordLine.Contains(tf.Keyword) && tf.KeywordPosition == "SL" && tf.IsFieldReached == false
                                                    select tf).ToList();


                            //filter before line keyword matched fields
                            var lstMatchedFieldsBL = (from tf in ltTxnFields
                                                      where (tf.KeywordPosition == "BL") && tf.IsKeyReached == true && tf.IsFieldReached == false
                                                      select tf).ToList();

                            //filter After line keyword matched fields
                            var lstMatchedFieldsAL = (from tf in ltTxnFields
                                                      where (tf.KeywordPosition == "AL") && tf.IsKeyReached == true && tf.IsFieldReached == false
                                                      select tf).ToList();



                            //Update Before Line Keyword Matching
                            (from tf in ltTxnFields
                             where recordLine.Contains(tf.Keyword) && (tf.KeywordPosition == "BL") && tf.IsFieldReached == false
                             select tf).ToList().ForEach(tf => tf.IsKeyReached = true);

                            //Same Line Field Extraction
                            if (lstMatchedFields.Count > 0)
                                ExtractField(lstMatchedFields, ref ltTxnFields, recordLine);

                            //Before Line Field Extraction
                            if (lstMatchedFieldsBL.Count > 0)
                                ExtractField(lstMatchedFieldsBL, ref ltTxnFields, recordLine);

                            //After Line Field Extraction
                            if (lstMatchedFieldsAL.Count > 0)
                                ExtractField(lstMatchedFieldsAL, ref ltTxnFields, PreviousLine);

                            if (ErrorMsg != string.Empty)
                            {
                                var result = String.Join(UploadSeperator.ToString(), (from ts in ltTxnFields orderby ts.FieldOrder ascending select ts.Value).ToArray());
                                WriteRejectedLine("L:" + LineNo.ToString() + ": " + result.ToString() + " ->" + ErrorMsg);
                                RejectedRecordCount++;
                                ErrorMsg = string.Empty;
                                (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsFieldReached = false);
                                (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsKeyReached = false);
                                (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.Value = string.Empty);
                                continue;
                            }
                            else
                            {
                                //Write Field Content and Reset the field Values
                                var cntIsFieldReached = ltTxnFields.Where(item => item.IsFieldReached == true && item.FieldAvailability == 'M').Count();
                                var cntMandatory = ltTxnFields.Where(item => item.FieldAvailability == 'M').Count();
                                //if (cntMandatory == cntIsFieldReached && (Convert.ToInt16(ltTxnIdentifier.Where(item => item.Type == 'B').Count()) == cntTxnBreaker))
                                if (cntMandatory == cntIsFieldReached && (Convert.ToInt16(ltTxnIdentifier.Where(item => item.Type == 'E').Count()) == cntEndKey))
                                {

                                    var ChkFileNameContent = ltTxnFields.Where(item => item.FieldFrom == "FN").Count();
                                    if (ChkFileNameContent > 0)
                                    {
                                        var lstFileNmFieldsBL = (from tf in ltTxnFields
                                                                 where (tf.FieldFrom == "FN")
                                                                 select tf).ToList();

                                        ExtractField(lstFileNmFieldsBL, ref ltTxnFields, FileName);



                                        (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsFieldReached = false);
                                        (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsKeyReached = false);
                                        var result = String.Join(UploadSeperator.ToString(), (from ts in ltTxnFields orderby ts.FieldOrder ascending select ts.Value).ToArray());
                                        WriteExtractedLine(result.ToString() + UploadSeperator.ToString() + UploadFileName + (TxnViewer ? UploadSeperator.ToString() + sb.ToString() : ""));
                                        ExtractedRecordCount++;
                                        sb.Length = 0;
                                        (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.Value = string.Empty);

                                        ////Transaction reset
                                        if (Convert.ToInt16(ltTxnIdentifier.Where(item => item.Type == 'E').Count()) == cntEndKey)
                                            (from ts in ltTxnIdentifier select ts).ToList().ForEach(ts => ts.IsReached = Txn_Identifier_SplitFlag = StartTxn_Flag = false);
                                    }
                                    else
                                    {
                                        (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsFieldReached = false);
                                        (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsKeyReached = false);
                                        var result = String.Join(UploadSeperator.ToString(), (from ts in ltTxnFields orderby ts.FieldOrder ascending select ts.Value).ToArray());
                                        WriteExtractedLine(result.ToString() + UploadSeperator.ToString() + UploadFileName + (TxnViewer ? UploadSeperator.ToString() + sb.ToString() : ""));
                                        ExtractedRecordCount++;
                                        sb.Length = 0;
                                        (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.Value = string.Empty);

                                        ////Transaction reset
                                        if (Convert.ToInt16(ltTxnIdentifier.Where(item => item.Type == 'E').Count()) == cntEndKey)
                                            (from ts in ltTxnIdentifier select ts).ToList().ForEach(ts => ts.IsReached = Txn_Identifier_SplitFlag = StartTxn_Flag = false);

                                    }
                                }
                            }

                        }
                        if (Convert.ToInt16(ltTxnIdentifier.Where(item => item.Type == 'B').Count()) == cntTxnBreaker)
                        {
                            (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsFieldReached = false);
                            (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsKeyReached = false);
                            (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.Value = string.Empty);
                        }

                        PreviousLine = recordLine;
                    }
                    LineNo++;
                    sb.Append("$" + recordLine);
                }
                file.Dispose();
                file.Close();
            }
            catch (Exception ex)
            {
                ex.ToString();
                file.Dispose();
                file.Close();
            }
        }

        private void Extract_MLST_VariableLine(string FilePath, string FileName, List<List_Txn_Fields_Validation> ltTxnValidate, List<List_Txn_Fields> ltTxnFields, List<List_PCIDSS> ltPCIDSS)
        {
            StreamReader file = new StreamReader(FilePath + FileName);
            StringBuilder sb = new StringBuilder();
            try
            {
                /****Process Begin *******/
                string recordLine = string.Empty;
                string PreviousLine = string.Empty;
                Boolean Txn_Identifier_SplitFlag = false;
                Boolean StartTxn_Flag = false;
                long LineNo = 1;
                while (!file.EndOfStream)
                {
                    Txn_Identifier_SplitFlag = false;
                    if ((recordLine = file.ReadLine()).Trim() != string.Empty)
                    {
                        if (StartTxn_Flag == false)
                            //Update flag for Txn identifier contains multiple OR conditions
                            (from ts in ltTxnIdentifier
                             where ts.Keyword.Contains('^') && ts.Type == 'S'
                             select ts).ToList().ForEach(ts => Txn_Identifier_SplitFlag = true);

                        //Update flag for Txn identifier matched item
                        if ((Txn_Identifier_SplitFlag) && (StartTxn_Flag == false))
                            (from ts in ltTxnIdentifier
                             where ts.Keyword.Contains(recordLine) && ts.Type == 'S'
                             select ts).ToList().ForEach(ts => ts.IsReached = StartTxn_Flag = true);
                        //else if ((StartTxn_Flag ) && (EndTxn_Flag == false))

                        else
                            (from ts in ltTxnIdentifier
                             where recordLine.Contains(ts.Keyword) && (ts.Type == 'S' || ts.Type == 'E')
                             select ts).ToList().ForEach(ts => ts.IsReached = true);

                        //Update flag for TxnBreakers
                        //(from ts in ltTxnIdentifier
                        // where PreviousLine.Contains(ts.Keyword) && (ts.Type == 'B')
                        // select ts).ToList().ForEach(ts => ts.IsReached = true);

                        //Get count of start identifier matched item
                        var cntstartKey = ltTxnIdentifier.Where(item => item.IsReached == true && item.Type == 'S').Count();
                        //Get count of end identifier matched item
                        var cntEndKey = ltTxnIdentifier.Where(item => item.IsReached == true && item.Type == 'E').Count();
                        //Get count of end identifier matched item
                        var cntTxnBreaker = ltTxnIdentifier.Where(item => item.IsReached == true && item.Type == 'B').Count();




                        //Field operation will start
                        //if (Convert.ToInt16(ltTxnIdentifier.Where(item => item.Type == 'S').Count()) == Convert.ToInt16(cntstartKey.ToString()) && Convert.ToInt16(ltTxnIdentifier.Where(item => item.Type == 'E').Count()) != Convert.ToInt16(cntEndKey.ToString()))
                        if (Convert.ToInt16(ltTxnIdentifier.Where(item => item.Type == 'S').Count()) == Convert.ToInt16(cntstartKey.ToString()))
                        {
                            //Update After Line Keyword Matching
                            (from tf in ltTxnFields
                             where recordLine.Contains(tf.Keyword) && (tf.KeywordPosition == "AL") && tf.IsFieldReached == false
                             select tf).ToList().ForEach(tf => tf.IsKeyReached = true);

                            //filter same line keyword matched fields
                            var lstMatchedFields = (from tf in ltTxnFields
                                                    where recordLine.Contains(tf.Keyword) && tf.KeywordPosition == "SL" && tf.IsFieldReached == false
                                                    select tf).ToList();


                            //filter before line keyword matched fields
                            var lstMatchedFieldsBL = (from tf in ltTxnFields
                                                      where (tf.KeywordPosition == "BL") && tf.IsKeyReached == true && tf.IsFieldReached == false
                                                      select tf).ToList();

                            //filter After line keyword matched fields
                            var lstMatchedFieldsAL = (from tf in ltTxnFields
                                                      where (tf.KeywordPosition == "AL") && tf.IsKeyReached == true && tf.IsFieldReached == false
                                                      select tf).ToList();



                            //Update Before Line Keyword Matching
                            (from tf in ltTxnFields
                             where recordLine.Contains(tf.Keyword) && (tf.KeywordPosition == "BL") && tf.IsFieldReached == false
                             select tf).ToList().ForEach(tf => tf.IsKeyReached = true);

                            //Same Line Field Extraction
                            if (lstMatchedFields.Count > 0)
                                ExtractField(lstMatchedFields, ref ltTxnFields, recordLine);

                            //Before Line Field Extraction
                            if (lstMatchedFieldsBL.Count > 0)
                                ExtractField(lstMatchedFieldsBL, ref ltTxnFields, recordLine);

                            //After Line Field Extraction
                            if (lstMatchedFieldsAL.Count > 0)
                                ExtractField(lstMatchedFieldsAL, ref ltTxnFields, PreviousLine);

                            if (ErrorMsg != string.Empty)
                            {
                                var result = String.Join(UploadSeperator.ToString(), (from ts in ltTxnFields orderby ts.FieldOrder ascending select ts.Value).ToArray());
                                WriteRejectedLine("L:" + LineNo.ToString() + ": " + result.ToString() + " ->" + ErrorMsg);
                                RejectedRecordCount++;
                                ErrorMsg = string.Empty;
                                (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsFieldReached = false);
                                (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsKeyReached = false);
                                (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.Value = string.Empty);
                                continue;
                            }
                            else
                            {
                                //Write Field Content and Reset the field Values
                                var cntIsFieldReached = ltTxnFields.Where(item => item.IsFieldReached == true && item.FieldAvailability == 'M').Count();
                                var cntMandatory = ltTxnFields.Where(item => item.FieldAvailability == 'M').Count();
                                //if (cntMandatory == cntIsFieldReached && (Convert.ToInt16(ltTxnIdentifier.Where(item => item.Type == 'B').Count()) == cntTxnBreaker))
                                //if (cntMandatory == cntIsFieldReached && (Convert.ToInt16(ltTxnIdentifier.Where(item => item.Type == 'E').Count()) == cntEndKey))
                                if (Convert.ToInt16(ltTxnIdentifier.Where(item => item.Type == 'E').Count()) == cntEndKey)
                                {

                                    var ChkFileNameContent = ltTxnFields.Where(item => item.FieldFrom == "FN").Count();
                                    if (ChkFileNameContent > 0)
                                    {
                                        var lstFileNmFieldsBL = (from tf in ltTxnFields
                                                                 where (tf.FieldFrom == "FN")
                                                                 select tf).ToList();

                                        ExtractField(lstFileNmFieldsBL, ref ltTxnFields, FileName);



                                        (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsFieldReached = false);
                                        (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsKeyReached = false);
                                        var result = String.Join(UploadSeperator.ToString(), (from ts in ltTxnFields orderby ts.FieldOrder ascending select ts.Value).ToArray());
                                        WriteExtractedLine(result.ToString() + UploadSeperator.ToString() + UploadFileName + (TxnViewer ? UploadSeperator.ToString() + sb.ToString() : ""));
                                        ExtractedRecordCount++;
                                        sb.Length = 0;
                                        (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.Value = string.Empty);

                                        ////Transaction reset
                                        if (Convert.ToInt16(ltTxnIdentifier.Where(item => item.Type == 'E').Count()) == cntEndKey)
                                            (from ts in ltTxnIdentifier select ts).ToList().ForEach(ts => ts.IsReached = Txn_Identifier_SplitFlag = StartTxn_Flag = false);
                                    }
                                    else
                                    {
                                        (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsFieldReached = false);
                                        (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsKeyReached = false);
                                        var result = String.Join(UploadSeperator.ToString(), (from ts in ltTxnFields orderby ts.FieldOrder ascending select ts.Value).ToArray());
                                        WriteExtractedLine(result.ToString() + UploadSeperator.ToString() + UploadFileName + (TxnViewer ? UploadSeperator.ToString() + sb.ToString() : ""));
                                        ExtractedRecordCount++;
                                        sb.Length = 0;
                                        (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.Value = string.Empty);

                                        ////Transaction reset
                                        if (Convert.ToInt16(ltTxnIdentifier.Where(item => item.Type == 'E').Count()) == cntEndKey)
                                            (from ts in ltTxnIdentifier select ts).ToList().ForEach(ts => ts.IsReached = Txn_Identifier_SplitFlag = StartTxn_Flag = false);

                                    }
                                }
                            }

                        }
                        if (Convert.ToInt16(ltTxnIdentifier.Where(item => item.Type == 'B').Count()) == cntTxnBreaker)
                        {
                            (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsFieldReached = false);
                            (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.IsKeyReached = false);
                            (from tf in ltTxnFields select tf).ToList().ForEach(tf => tf.Value = string.Empty);
                        }

                        PreviousLine = recordLine;
                    }
                    LineNo++;
                    sb.Append("$" + recordLine);
                }
                file.Dispose();
                file.Close();
            }
            catch (Exception ex)
            {
                ex.ToString();
                file.Dispose();
                file.Close();
            }
        }

        public string GetOurBin(string Fin_ID)
        {
            string Bin = string.Empty;
            string Query = string.Empty;




            try
            {
                DataTable dt = new DataTable();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    Query = "SELECT BIN FROM RECON_CONFIG_BIN  WHERE FIN_ID = '" + Fin_ID + "' AND ENTITY_ID IN (SELECT ENTITY_ID FROM RECON_ENTITY WHERE IS_PRIMARY = 'P' AND FIN_ID = '" + Fin_ID + "')";
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                    if (dt.Rows.Count > 0)
                    {
                        for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            Bin = Bin + dt.Rows[0]["BIN"].ToString().Trim() + ",";
                        }
                    }
                }
            }
            catch (Exception Ex)
            {
                Write("Exception in GetourBIN Details : " + Ex.ToString());
            }
            finally
            { Bin = Bin.Substring(1); }
            return Bin;
        }
        public Boolean DieboldEJExtraction(string SourceFullPath, string FileName, string Delimiter, string ATMID, string ATMType)
        {
            FileInfo finfo = new FileInfo(SourceFullPath);
            StreamReader FileReader = new StreamReader(SourceFullPath);
            string Current_Line = "";
            string TXNDATE = "";
            string TXNTIME = "";
            string PAN = "";
            string BANKNm = "";
            string TXNNo = "";
            string WDLBALINQ = "";
            string TxnAmount = "";
            string AcctNumber = "";
            string AVAILBAL = "";
            string RESPCODE = "";
            string TXNStatus = "";
            string TXNRemarks = "";
            string BINNumber = "";
            string AcqIssFlag = "";
            string MemBankName = "";
            string NetworkName = "";
            string ReserveField = "";
            string ReserveField1 = "";
            string ReserveField2 = "";
            string ReserveField3 = "";
            string ReserveField4 = "";
            Boolean WriteFlag = false;
            int id_Cnt = 0;

            BINNumber = GetOurBin(HttpContext.Current.Session["FinID"].ToString());

            while (!FileReader.EndOfStream)
            {
                Current_Line = FileReader.ReadLine();
                if (Current_Line.Length < 250)
                {
                    if (ReserveField.Length + Current_Line.Length < 500)
                    { ReserveField = ReserveField + "||" + Current_Line; }

                    if ((ReserveField.Length + Current_Line.Length < 500) && (ReserveField.Length >= 500))
                    { ReserveField1 = ReserveField1 + "||" + Current_Line; }

                    if ((ReserveField.Length + Current_Line.Length < 500) && (ReserveField1.Length >= 500))
                    { ReserveField2 = ReserveField2 + "||" + Current_Line; }

                    if ((ReserveField.Length + Current_Line.Length < 500) && (ReserveField2.Length >= 500))
                    { ReserveField3 = ReserveField3 + "||" + Current_Line; }

                    if ((ReserveField.Length + Current_Line.Length < 500) && (ReserveField3.Length >= 500))
                    { ReserveField4 = ReserveField4 + "||" + Current_Line; }
                }
                else
                {
                    try
                    {
                        WriteFlag = true;
                        if (Current_Line.Contains("ABC BANK"))
                        {
                            BANKNm = HttpContext.Current.Session["FinName"].ToString() + " BANK";
                        }
                        if (Current_Line.Contains("DATEe4TIME"))
                        {
                            TXNDATE = Current_Line.Substring(Current_Line.IndexOf("DATEe4TIME") + "DATEe4TIME".Length + 9, 8).Trim();
                            TXNDATE = FormatDate("dd/MM/yy", TXNDATE, "dd-MMM-yyyy");
                            TXNTIME = Current_Line.Substring(Current_Line.IndexOf("DATEe4TIME") + "DATEe4TIME".Length + 18, 6).Trim();
                        }
                        if (Current_Line.Contains("CARD"))
                        {
                            PAN = Current_Line.Substring(Current_Line.IndexOf("CARD") + "CARD".Length + 2, 19).Trim().Replace("ads", "");
                            PAN = PAN.Replace("add", "");
                            //MemBankName = GetMemBANKName(PAN.Substring(0, 6));
                            if (BINNumber.Contains(PAN.Substring(0, 6)))
                            {
                                NetworkName = HttpContext.Current.Session["FinName"].ToString();
                                AcqIssFlag = "I";
                            }
                            else
                            {
                                NetworkName = "NFS";
                                AcqIssFlag = "A";
                                if (BINNumber.Contains(PAN.Substring(0, 6))) { AcqIssFlag = "I"; }
                            }
                        }
                        if (Current_Line.Contains("TXN. NO"))
                        {
                            TXNNo = Current_Line.Substring(Current_Line.IndexOf("TXN. NO") + "TXN. NO".Length + 1, 6).Trim().Replace("e<", "");
                            TXNNo = TXNNo.Replace("e=", "");
                            TXNNo = TXNNo.Replace("e?", "");
                            TXNNo = TXNNo.Replace("e>", "");
                            TXNNo = TXNNo.Replace("WI", "");
                            TXNNo = TXNNo.Replace("aW", "");
                            TXNNo = TXNNo.Replace("ad", "");
                            TXNNo = TXNNo.Replace("W", "");
                            TXNNo = TXNNo.Replace("a", "");
                        }
                        if (Current_Line.Contains("WITHDRAWAL"))
                        {
                            WDLBALINQ = Current_Line.Substring(Current_Line.IndexOf("WITHDRAWAL"), 10).Trim();
                        }
                        if ((Current_Line.Contains("RS.")) && (WDLBALINQ != ""))
                        {
                            TxnAmount = Current_Line.Substring(Current_Line.IndexOf("RS.") + "RS.".Length, 8).Trim().Replace("a", "");
                            //TxnAmount = TxnAmount.Substring(TxnAmount.IndexOf("RS.") + "RS.".Length);
                            if (TxnAmount.Contains(".00"))
                            { TxnAmount = TxnAmount.Substring(0, TxnAmount.IndexOf(".00")) + ".00"; }
                        }
                        if (Current_Line.Contains("A/C"))
                        {
                            AcctNumber = Current_Line.Substring(Current_Line.IndexOf("A/C") + "A/C".Length, 19).Trim().Replace("a", "");
                            AcctNumber = AcctNumber.Replace("A", "");
                            AcctNumber = AcctNumber.Replace("V", "");
                            AcctNumber = AcctNumber.Replace("A", "");
                            AcctNumber = AcctNumber.Replace("I", "");
                            AcctNumber = AcctNumber.Replace("NO. ", "");
                        }
                        if (Current_Line.Contains("AVAIL BAL"))
                        {
                            AVAILBAL = Current_Line.Substring(Current_Line.IndexOf("AVAIL BAL") + "AVAIL BAL".Length, 19).Trim();
                            AVAILBAL = AVAILBAL.Substring(AVAILBAL.IndexOf("RS.") + "RS.".Length);
                            if (AVAILBAL.Contains(".00"))
                            { AVAILBAL = AVAILBAL.Substring(0, AVAILBAL.IndexOf(".00")) + ".00"; }
                            else
                            { AVAILBAL = AVAILBAL.Substring(0, AVAILBAL.IndexOf(".") + 3); }
                        }
                        if (Current_Line.Contains("RESPONSE CODE"))
                        {
                            RESPCODE = Current_Line.Substring(Current_Line.IndexOf("RESPONSE CODE") + "RESPONSE CODE".Length + 1, 4).Trim();
                            if (RESPCODE == "7000")
                            { TXNStatus = "SUCCESS"; }
                            if (RESPCODE != "")
                            {
                                //if (validationHandling.Numeric(RESPCODE) == false)
                                //    RESPCODE = "";
                            }
                        }
                        if (Current_Line.Contains("SORRY UNABLE TO PROCESS"))
                        {
                            TXNStatus = "SORRY UNABLE TO PROCESS";
                        }
                        if (WDLBALINQ == "")
                        { WDLBALINQ = "BALINQ"; }

                        if (WriteFlag)
                        {
                            if (ReserveField == "") { ReserveField = "^0"; }
                            else { ReserveField = "^" + ReserveField; }

                            if (ReserveField1 == "") { ReserveField1 = "^0"; }
                            else { ReserveField1 = "^" + ReserveField1; }

                            if (ReserveField2 == "") { ReserveField2 = "^0"; }
                            else { ReserveField2 = "^" + ReserveField2; }

                            if (ReserveField3 == "") { ReserveField3 = "^0"; }
                            else { ReserveField3 = "^" + ReserveField3; }

                            if (ReserveField4 == "") { ReserveField4 = "^0"; }
                            else { ReserveField4 = "^" + ReserveField4; }

                            if (PAN != "" && TXNDATE.Trim() != "")
                            {
                                writeExtractedFile("220^" + ATMType + "^" + ATMID + "^" + BANKNm + "^^" + TXNDATE + "^" + TXNTIME + "^" + PAN + "^" + AcctNumber + "^" + TXNNo + "^" + TxnAmount + "^" + WDLBALINQ + "^" + RESPCODE + "^" + AVAILBAL + "^^" + TXNStatus + "^" + TXNRemarks + "^" + AcqIssFlag + "^" + MemBankName + "^" + NetworkName + ReserveField + ReserveField1 + ReserveField2 + ReserveField3 + ReserveField4 + "^^^^^1", FileName);
                            }
                            else
                            {
                                writeExtractedFile("220^" + ATMType + "^" + ATMID + "^" + BANKNm + "^^" + TXNDATE + "^" + TXNTIME + "^" + PAN + "^" + AcctNumber + "^" + TXNNo + "^" + TxnAmount + "^" + WDLBALINQ + "^" + RESPCODE + "^" + AVAILBAL + "^^" + TXNStatus + "^" + TXNRemarks + "^" + AcqIssFlag + "^" + MemBankName + "^" + NetworkName + "^" + ReserveField + ReserveField1 + ReserveField2 + ReserveField3 + ReserveField4 + "^^^^^1", FileName);
                            }
                            WriteFlag = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        WriteRejectedLine(Current_Line + ex.Message.ToString());
                    }
                    finally
                    {
                        MemBankName = string.Empty;
                        NetworkName = string.Empty;
                        BANKNm = string.Empty;
                        TXNDATE = string.Empty;
                        TXNTIME = string.Empty;
                        PAN = string.Empty;
                        AcctNumber = string.Empty;
                        TXNNo = string.Empty;
                        TxnAmount = "0";
                        TXNStatus = string.Empty;
                        RESPCODE = string.Empty;
                        TXNRemarks = string.Empty;
                        WDLBALINQ = string.Empty;
                        AVAILBAL = string.Empty;
                        ReserveField = string.Empty;
                        ReserveField1 = string.Empty;
                        ReserveField2 = string.Empty;
                        ReserveField3 = string.Empty;
                        ReserveField4 = string.Empty;
                        id_Cnt = id_Cnt + 1;
                    }
                }

            }

            FileReader.Dispose();
            FileReader.Close();
            return true;

        }

        public void writeExtractedFile(string extractLine, string uploadFileName)
        {
            //WRITING THE EXTRACTED LINES
            StreamWriter swExtractFile;
            if (File.Exists(HttpContext.Current.Request.PhysicalApplicationPath + "Upload\\Files\\" + uploadFileName))
            {
                swExtractFile = File.AppendText(HttpContext.Current.Request.PhysicalApplicationPath + "Upload\\Files\\" + uploadFileName);
            }
            else
            {
                swExtractFile = File.CreateText(HttpContext.Current.Request.PhysicalApplicationPath + "Upload\\Files\\" + uploadFileName);
            }
            swExtractFile.WriteLine(extractLine);
            swExtractFile.Close();
        }

        public void VISAACQATMEPIN02(string FilePath, string FileName, string fileSplitter, List<List_PCIDSS> ltPCIDSS)
        {
            try
            {
                Write("VISA VISAACQATMEPIN02 Module is called");
                Write("VISA EPIN02 Acquirer ATM transaction Filepath : " + FilePath + FileName);
                string HeaderMsgCode = string.Empty;
                string HeaderYear = string.Empty;
                string TxnYear = string.Empty;
                string MessageCode = string.Empty;
                string SurChargeCode = string.Empty;
                //string SrcAmtCode = string.Empty;
                Int32 SurChargeAmt = 0;
                Int32 SourcAmt = 0;
                string readLine = "";
                string RecordType = string.Empty;
                string EndTxnRecord = string.Empty;
                string FieldName = string.Empty;
                string FieldLength = string.Empty;
                string FieldReqFlag = string.Empty;
                string FieldDataType = string.Empty;
                string DecimalFielddVal = string.Empty;
                string ExtractField = string.Empty;
                string ExtractLine = string.Empty;
                string[] FieldNameSplit;
                string[] FieldLengthSplit;
                string[] FieldReqFlagSplit;
                string[] FieldDataTypeSplit;
                string[] DecimalFielddValSplit;
                MaskKey = ltPCIDSS[0].PCI_MASK_CHAR.ToString();
                TripledesKey = ltPCIDSS[0].PCI_EKEY.ToString();
                Int32 EachfldLen;
                Int32 loopCnt;
                bool WriteFlag = false;
                XmlDocument XMLDom = new XmlDocument();
                // XMLDom.Load(AppDomain.CurrentDomain.BaseDirectory + "\\Xml\\VISASMS.xml");
                //XMLDom.Load(" E:\\Projects\\VISA\\VISASMSFileReader\\VISASMSFileReader\\VISASMS.xml");
                XMLDom.Load(HttpContext.Current.Request.PhysicalApplicationPath + "XmlFiles/VISASMS.xml");
                HeaderMsgCode = XMLDom.SelectSingleNode("CONFIGURATION/STRUCTURE/HEADER_MESSAGE_CODE").InnerText.ToString();
                MessageCode = XMLDom.SelectSingleNode("CONFIGURATION/STRUCTURE/MESSAGE_CODE").InnerText.ToString();
                SurChargeCode = XMLDom.SelectSingleNode("CONFIGURATION/STRUCTURE/SURCHARGE_CODE").InnerText.ToString();
                StreamReader file = new StreamReader(FilePath + FileName);

                while (file.EndOfStream != true)
                {
                    TotalRecordCount++;
                    readLine = file.ReadLine();
                    HeaderYear = readLine.Substring(0, 2).ToString();
                    if (HeaderYear == HeaderMsgCode)
                    {
                        TxnYear = readLine.Substring(19, 2).ToString();
                    }
                    RecordType = readLine.Substring(34, 6);
                    EndTxnRecord = readLine.Substring(34, 6);
                    readLine = readLine.Substring(34);
                    if (readLine.Contains("V22250"))
                    { SurChargeAmt = Convert.ToInt32((Convert.ToDecimal(ConvertSignedAmount(readLine.Substring(34, 8).ToString())) / 100)); }
                    else if (RecordType == "V22260") WriteFlag = true;
                    if (RecordType == "V22200")
                    {
                        WriteFlag = false;
                    }
                    else if (RecordType == "V22260") WriteFlag = true;
                    if (MessageCode.Contains(RecordType) == true)
                    {
                        FieldName = XMLDom.SelectSingleNode("CONFIGURATION/" + RecordType + "/FIELDNAME").InnerText.ToString();
                        FieldLength = XMLDom.SelectSingleNode("CONFIGURATION/" + RecordType + "/FIELDLENGTH").InnerText.ToString();
                        FieldReqFlag = XMLDom.SelectSingleNode("CONFIGURATION/" + RecordType + "/FLDREQ").InnerText.ToString();
                        FieldDataType = XMLDom.SelectSingleNode("CONFIGURATION/" + RecordType + "/DATATYPE").InnerText.ToString();
                        DecimalFielddVal = XMLDom.SelectSingleNode("CONFIGURATION/" + RecordType + "/DECIMAL").InnerText.ToString();

                        FieldNameSplit = FieldName.Split(',');
                        FieldLengthSplit = FieldLength.Split(',');
                        FieldReqFlagSplit = FieldReqFlag.Split(',');
                        FieldDataTypeSplit = FieldDataType.Split(',');
                        DecimalFielddValSplit = DecimalFielddVal.Split(',');
                        for (loopCnt = 0; loopCnt <= FieldNameSplit.GetUpperBound(0); loopCnt++)
                        {
                            if (FieldReqFlagSplit.GetValue(loopCnt).ToString() == "Y")
                            {
                                EachfldLen = Convert.ToInt32(FieldLengthSplit.GetValue(loopCnt).ToString());
                                try
                                {
                                    ExtractField = readLine.Substring(Convert.ToInt32(calcStarPOS(loopCnt, FieldLengthSplit)), Convert.ToInt32(EachfldLen)).ToString();
                                    if (FieldDataTypeSplit.GetValue(loopCnt).ToString() == "N1")
                                    {
                                        ExtractField = (Convert.ToDecimal(ConvertSignedAmount(ExtractField)) / 100).ToString();
                                    }
                                    else if (FieldDataTypeSplit.GetValue(loopCnt).ToString() == "D")
                                    {
                                        if (ExtractField.Length == 6)
                                            ExtractField = FormatDate("MMddyy", ExtractField, "dd-MMM-yy");
                                        else
                                            ExtractField = FormatDate("yyMMdd", TxnYear.ToString() + ExtractField, "dd-MMM-yy");
                                    }
                                    else if (FieldNameSplit.GetValue(loopCnt).ToString() == "CARD NUMBER")
                                    {
                                        ExtractField = ExtractField.Trim().ToString();
                                        ExtractField = PCI.Masking(ExtractField, MaskKey) + fileSplitter + PCI.HashSHA512(ExtractField) + fileSplitter + PCI.EncryptTripleDES(ExtractField, TripledesKey);
                                    }
                                    else if (FieldNameSplit.GetValue(loopCnt).ToString() == "LOCAL TRANSACTION TIME")
                                    {
                                        ExtractField = ExtractField.Trim().ToString();
                                        ExtractField = Convert.ToString(TimeSpan.Parse(ExtractField.Substring(0, 2) + ":" + ExtractField.Substring(2, 2) + ":" + ExtractField.Substring(4, 2))).ToString();
                                    }
                                    if (FieldNameSplit.GetValue(loopCnt).ToString() == "TRANSACTION_AMOUNT")
                                    {
                                        try
                                        {
                                            SourcAmt = Convert.ToInt32(ExtractField.Trim());
                                        }
                                        catch (Exception ex)
                                        {
                                            Write("Error while converting the TRANSACTION_AMOUNT field VISAACQATMEPIN : USD Txn amount is mapping correctly");
                                        }
                                    }

                                }
                                catch (Exception ex)
                                { Write("Error while Extracting the field VISAACQATMEPIN : " + ex.ToString()); }

                                if (ExtractLine == "")
                                {
                                    ExtractLine = ExtractField;
                                }
                                else
                                {
                                    ExtractLine = ExtractLine + "^" + ExtractField;
                                }
                            }
                        }
                        if (ExtractLine != "" && WriteFlag == true)
                        {
                            // WriteExtractedLine(ExtractLine);
                            WriteExtractedLine(ExtractLine + UploadSeperator.ToString() + SurChargeAmt + UploadSeperator.ToString() + "VISA" + UploadSeperator.ToString() + Convert.ToInt64(SourcAmt - SurChargeAmt).ToString() + UploadSeperator.ToString() + UploadFileName + (TxnViewer ? UploadSeperator.ToString() + (FieldSeperator == UploadSeperator ? ExtractLine.Replace(FieldSeperator, '-') : ExtractLine) : ""));
                            ExtractedRecordCount++;
                            ExtractLine = string.Empty;
                            SurChargeAmt = 0;
                            SourcAmt = 0;
                        }
                    }
                    else
                    {
                        WriteRejectedLine(readLine);
                        readLine = string.Empty;
                        RejectedRecordCount++;
                    }

                }

                file.Close();
                file.Dispose();
                Write("File Extracted Details : File Name :" + FileName);
                Write("Total Records : " + TotalRecordCount);
                Write("Extracted Records : " + ExtractedRecordCount);
                Write("Rejectd Records : " + RejectedRecordCount);
                Write("VISA EPIN02 ACQUIRER File is Extracted Successfully: ");
            }
            catch (Exception ex)
            {
                Write("" + ex.ToString());
            }

        }
        //private void VISAISSExtract(string FilePath, string FileName, string fileSplitter, List<List_PCIDSS> ltPCIDSS)
        //{
        //    try
        //    {

        //        Write("VISA VISAISSExtract Module is called");
        //        Write("VISA Issuer Filepath : " + FilePath + FileName);
        //        string headerMessageCode = "";
        //        string detailMessageCode = "";
        //        string footerMessageCode = "";
        //        string readLine = "";
        //        string msgCode = "";
        //        string segmentCode = "";
        //        string msgFld = "";
        //        string fldLength = "";
        //        string fldReqFlag = "";
        //        string defaultFldVal = "";
        //        string fldFormat = "";
        //        string curRecord = "";
        //        string curLine = "";
        //        string tblFields = "";
        //        string DecimalFldVal = "";
        //        string HeaderYear = "";
        //        string TxnYear = "";
        //        string MaskKey = "";
        //        string TripledesKey = "";



        //        Boolean writeLineChk = false;

        //        string[] msgFldSplit;
        //        string[] fldLengthSplit;
        //        string[] fldReqFlagSplit;
        //        string[] defaultFldValSplit;
        //        string[] fldFormatSplit;
        //        string[] tblFieldsSplit;
        //        string[] decimalfldSplit;

        //        PCIDSS.PCIDSS PCI = new PCIDSS.PCIDSS();
        //        XmlDocument XMLDom = new XmlDocument();
        //        XMLDom.Load(HttpContext.Current.Request.PhysicalApplicationPath + "XmlFiles/XMLVISAISSUER.xml");
        //        headerMessageCode = XMLDom.SelectSingleNode("CONFIGURATION/STRUCTURE/HEADER_MESSAGE_CODE").InnerText.ToString();
        //        detailMessageCode = XMLDom.SelectSingleNode("CONFIGURATION/STRUCTURE/COMMON_SERIES").InnerText.ToString();
        //        footerMessageCode = XMLDom.SelectSingleNode("CONFIGURATION/STRUCTURE/FOOTER_MESSAGE_CODE").InnerText.ToString();
        //        MaskKey = ltPCIDSS[0].PCI_MASK_CHAR.ToString();
        //        TripledesKey = ltPCIDSS[0].PCI_EKEY.ToString();

        //        StreamReader file = new StreamReader(FilePath + FileName);

        //        while (file.EndOfStream != true)
        //        {
        //            TotalRecordCount++;
        //            readLine = file.ReadLine();
        //            HeaderYear = readLine.Substring(0, 2).ToString();
        //            if (HeaderYear == "90")
        //            {
        //                TxnYear = readLine.Substring(19, 2).ToString();
        //            }
        //            else if (TxnYear.Trim() == "")
        //            {
        //                TxnYear = FileName.Substring(16, 2).ToString();
        //            }
        //            msgCode = readLine.Substring(0, 2).ToString();
        //            segmentCode = readLine.Substring(2, 2).ToString();
        //            if (detailMessageCode.Contains(msgCode) == true)
        //            {
        //                if (segmentCode == "00" && curLine == "")
        //                {
        //                    writeLineChk = false;
        //                }
        //                else if (segmentCode == "00" && curLine != "")
        //                {
        //                    if (curLine.Substring(0, 4) == "PATM")
        //                    {
        //                        curLine = string.Empty;
        //                    }
        //                    else
        //                    {
        //                        WriteExtractedLine(curLine + UploadSeperator.ToString() + "000000000000000" + UploadSeperator.ToString() + "VISA" + UploadSeperator.ToString() + UploadFileName + (TxnViewer ? UploadSeperator.ToString() + (FieldSeperator == UploadSeperator ? curLine.Replace(FieldSeperator, '-') : curLine) : ""));
        //                        ExtractedRecordCount++;
        //                        curLine = string.Empty;
        //                    }
        //                }
        //                else if (segmentCode == "05")
        //                {
        //                    writeLineChk = true;
        //                }



        //                if (segmentCode == "00" && curLine == "")
        //                {
        //                    msgFld = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT0/MSGFIELDS").InnerText.ToString();
        //                    fldLength = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT0/VALIDLENGTH").InnerText.ToString();
        //                    fldReqFlag = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT0/FLDREQ").InnerText.ToString();
        //                    defaultFldVal = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT0/DEFAULTVAL").InnerText.ToString();
        //                    fldFormat = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT0/FORMAT").InnerText.ToString();
        //                    tblFields = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT0/TABFIELDS").InnerText.ToString();
        //                    DecimalFldVal = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT0/DECIMAL").InnerText.ToString();
        //                }
        //                else if (segmentCode == "01" && curLine != "")
        //                {
        //                    msgFld = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT1/MSGFIELDS").InnerText.ToString();
        //                    fldLength = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT1/VALIDLENGTH").InnerText.ToString();
        //                    fldReqFlag = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT1/FLDREQ").InnerText.ToString();
        //                    defaultFldVal = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT1/DEFAULTVAL").InnerText.ToString();
        //                    fldFormat = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT1/FORMAT").InnerText.ToString();
        //                    tblFields = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT1/TABFIELDS").InnerText.ToString();
        //                    DecimalFldVal = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT1/DECIMAL").InnerText.ToString();
        //                }
        //                else if (segmentCode == "05" && curLine != "")
        //                {
        //                    msgFld = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT2/MSGFIELDS").InnerText.ToString();
        //                    fldLength = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT2/VALIDLENGTH").InnerText.ToString();
        //                    fldReqFlag = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT2/FLDREQ").InnerText.ToString();
        //                    defaultFldVal = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT2/DEFAULTVAL").InnerText.ToString();
        //                    fldFormat = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT2/FORMAT").InnerText.ToString();
        //                    tblFields = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT2/TABFIELDS").InnerText.ToString();
        //                    DecimalFldVal = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT2/DECIMAL").InnerText.ToString();
        //                }
        //                if ((segmentCode == "00" && curLine == "") || (segmentCode == "01" && curLine != "") || (segmentCode == "05" && curLine != ""))
        //                {
        //                    msgFldSplit = msgFld.Split(',');
        //                    fldLengthSplit = fldLength.Split(',');
        //                    fldReqFlagSplit = fldReqFlag.Split(',');
        //                    defaultFldValSplit = defaultFldVal.Split(',');
        //                    fldFormatSplit = fldFormat.Split(',');
        //                    tblFieldsSplit = tblFields.Split(',');
        //                    decimalfldSplit = DecimalFldVal.Split(',');
        //                    for (loopCnt = 0; loopCnt <= msgFldSplit.GetUpperBound(0); loopCnt++)
        //                    {
        //                        if (fldReqFlagSplit.GetValue(loopCnt).ToString() == "Y")
        //                        {
        //                            fieldLen = Convert.ToInt32(fldLengthSplit.GetValue(loopCnt).ToString());
        //                            curRecord = readLine.Substring(Convert.ToInt32(calcStarPOS(loopCnt, fldLengthSplit)), Convert.ToInt32(fieldLen)).ToString();
        //                            if (loopCnt == 16 && fieldLen == 4 && curRecord == "6011")
        //                            {
        //                                WriteRejectedLine(readLine);
        //                                curLine = string.Empty;
        //                                RejectedRecordCount++;
        //                                break;
        //                            }
        //                            if (fldFormatSplit.GetValue(loopCnt).ToString() == "D")
        //                            {
        //                                if (msgFldSplit.GetValue(loopCnt).ToString() == "PURCHASE DATE")
        //                                {
        //                                    string TmpCurRecord = curRecord;
        //                                    string TmpCurMnth = System.DateTime.Now.Month.ToString();
        //                                    curRecord = FormatDate("yyMMdd", TxnYear.ToString() + curRecord, "dd-MMM-yy");
        //                                }
        //                                else
        //                                {
        //                                    curRecord = FormatDate("ddMMyy", curRecord, "dd-MMM-yy");
        //                                }
        //                            }
        //                            else if (fldFormatSplit.GetValue(loopCnt).ToString() == "A")
        //                            {
        //                                if (decimalfldSplit.GetValue(loopCnt).ToString().Trim() != "")
        //                                {
        //                                    curRecord = DecimalConversion(curRecord, Convert.ToInt32(decimalfldSplit.GetValue(loopCnt).ToString().Trim()));
        //                                }

        //                            }
        //                            else if (msgFldSplit.GetValue(loopCnt).ToString() == "PAN")
        //                            {
        //                                string Query = string.Empty;
        //                                int result;
        //                                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //                                curRecord = curRecord.ToString();
        //                                Query = "select count(1) from RECON_CONFIG_BIN Where BIN='" + curRecord.Substring(0, 6) + "'";
        //                                if (Convert.ToInt32(DAL.ReturnScalar(Query, CommandType.Text)) == 0)
        //                                {
        //                                    result = 0;
        //                                }
        //                                else
        //                                {
        //                                    result = 1;
        //                                }
        //                                if (result == 1)
        //                                {
        //                                    WriteRejectedLine(readLine);
        //                                    curLine = string.Empty;
        //                                    RejectedRecordCount++;
        //                                    break;
        //                                }
        //                                curRecord = PCI.Masking(curRecord, MaskKey) + fileSplitter + PCI.HashSHA512(curRecord) + fileSplitter + PCI.EncryptTripleDES(curRecord, TripledesKey);
        //                            }
        //                            else if (tblFieldsSplit.GetValue(loopCnt).ToString() == "TRACE")
        //                            {
        //                                curRecord = curRecord.ToString();
        //                            }
        //                            else if (fldFormatSplit.GetValue(loopCnt).ToString() == "N")
        //                            {
        //                                if (decimalfldSplit.GetValue(loopCnt).ToString().Trim() != "")
        //                                {
        //                                    curRecord = DecimalConversion(curRecord, Convert.ToInt32(decimalfldSplit.GetValue(loopCnt).ToString().Trim()));
        //                                    var ary = curRecord.Select(item => Convert.ToDouble(item)).ToArray();
        //                                }
        //                            }
        //                            if (curLine == "")
        //                            {
        //                                curLine = curRecord;
        //                            }
        //                            else
        //                            {
        //                                curLine = curLine + fileSplitter + curRecord;
        //                            }
        //                        }
        //                    }
        //                }
        //                //if (segmentCode == "01")
        //                //{ msgsegCode = msgCode + segmentCode; }
        //                //curRecord = "";

        //                if (curLine != "" && writeLineChk == true)
        //                {
        //                    if (curLine.Substring(0, 4) == "PATM")
        //                    {
        //                        curLine = string.Empty;
        //                    }
        //                    else
        //                    {
        //                        //   WriteExtractedLine(" " + curLine + UploadSeperator.ToString() + Trace_NO + UploadSeperator.ToString() + "VISA" + UploadSeperator.ToString() + UploadFileName + (TxnViewer ? UploadSeperator.ToString() + (FieldSeperator == UploadSeperator ? curLine.Replace(FieldSeperator, '-') : curLine) : ""));
        //                        WriteExtractedLine(curLine + UploadSeperator.ToString() + "VISA" + UploadSeperator.ToString() + UploadFileName + (TxnViewer ? UploadSeperator.ToString() + (FieldSeperator == UploadSeperator ? curLine.Replace(FieldSeperator, '-') : curLine) : ""));
        //                        ExtractedRecordCount++;
        //                        curLine = string.Empty;
        //                    }
        //                }
        //            }
        //            else
        //            {
        //                WriteRejectedLine(readLine);
        //                curLine = string.Empty;
        //                RejectedRecordCount++;
        //            }
        //        }
        //        file.Close();
        //        Write("File Extracted Details : File Name :" + FileName);
        //        Write("Total Records : " + TotalRecordCount);
        //        Write("Extracted Records : " + ExtractedRecordCount);
        //        Write("Rejectd Records : " + RejectedRecordCount);
        //        Write("VISA Issuer File is Extracted Successfully: ");
        //    }
        //    catch (Exception ex)
        //    {
        //        Write("VISA-Ext: Exception :- " + ex.Message, HttpContext.Current.Session["LogFileName"].ToString());
        //    }
        //}

        private void VISAISSExtract(string FilePath, string FileName, string fileSplitter, List<List_PCIDSS> ltPCIDSS)
        {
            try
            {
                Write("VISA VISAISSExtract Module is called");
                Write("VISA Issuer Filepath : " + FilePath + FileName);
                string headerMessageCode = "";
                string detailMessageCode = "";
                string footerMessageCode = "";
                string readLine = "";
                string msgCode = "";
                string segmentCode = "";
                string msgFld = "";
                string fldLength = "";
                string fldReqFlag = "";
                string defaultFldVal = "";
                string fldFormat = "";
                string curRecord = "";
                string curLine = "";
                string tblFields = "";
                string DecimalFldVal = "";
                string HeaderYear = "";
                string TxnYear = "";
                string MaskKey = "";
                string TripledesKey = "";
                string CollFlag = string.Empty;
                string InterchangeFee = string.Empty;
                string PAN = string.Empty;
                string Merchant_id = string.Empty;


                Int32 fieldLen;
                Int32 loopCnt;

                Boolean writeLineChk = false;

                string[] msgFldSplit;
                string[] fldLengthSplit;
                string[] fldReqFlagSplit;
                string[] defaultFldValSplit;
                string[] fldFormatSplit;
                string[] tblFieldsSplit;
                string[] decimalfldSplit;

                PCIDSS.PCIDSS PCI = new PCIDSS.PCIDSS();
                XmlDocument XMLDom = new XmlDocument();
                XMLDom.Load(HttpContext.Current.Request.PhysicalApplicationPath + "XmlFiles/XMLVISAISSUER.xml");
                headerMessageCode = XMLDom.SelectSingleNode("CONFIGURATION/STRUCTURE/HEADER_MESSAGE_CODE").InnerText.ToString();
                detailMessageCode = XMLDom.SelectSingleNode("CONFIGURATION/STRUCTURE/COMMON_SERIES").InnerText.ToString();
                footerMessageCode = XMLDom.SelectSingleNode("CONFIGURATION/STRUCTURE/FOOTER_MESSAGE_CODE").InnerText.ToString();
                MaskKey = ltPCIDSS[0].PCI_MASK_CHAR.ToString();
                TripledesKey = ltPCIDSS[0].PCI_EKEY.ToString();

                StreamReader file = new StreamReader(FilePath + FileName);

                while (file.EndOfStream != true)
                {
                    TotalRecordCount++;
                    readLine = file.ReadLine();
                    if (readLine == "")
                        continue;
                    HeaderYear = readLine.Substring(0, 2).ToString();
                    if (HeaderYear == "90")
                    {
                        //this is Settlement Date for incoming ctf file 
                        // TxnYear = readLine.Substring(19, 2).ToString();
                        //this is Processing Date for incoming ctf and Outgoing ctf file
                        TxnYear = readLine.Substring(8, 2).ToString();
                    }
                    else if (TxnYear == "")
                    {
                        TxnYear = System.DateTime.Now.Year.ToString().Substring(2, 2).ToString();
                        //ErrorMsg = "Header Year is not found, Check the file";
                        //return;
                    }
                    msgCode = readLine.Substring(0, 2).ToString();
                    segmentCode = readLine.Substring(3, 1).ToString();
                    if (detailMessageCode.Contains(msgCode) == true)
                    {
                        if (segmentCode == "0")
                        {
                            writeLineChk = false;
                        }
                        //else if (segmentCode == "1" && HeaderYear=="06")
                        //{
                        //    writeLineChk = true;
                        //}
                        //else if (segmentCode == "01" || segmentCode == "05")
                        //{
                        //    writeLineChk = false;
                        //}
                        //else
                        //{
                        //    writeLineChk = true;
                        //}
                        else if (segmentCode == "5")
                        {
                            writeLineChk = true;
                        }



                        if (segmentCode == "0")
                        {
                            msgFld = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT0/MSGFIELDS").InnerText.ToString();
                            fldLength = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT0/VALIDLENGTH").InnerText.ToString();
                            fldReqFlag = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT0/FLDREQ").InnerText.ToString();
                            defaultFldVal = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT0/DEFAULTVAL").InnerText.ToString();
                            fldFormat = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT0/FORMAT").InnerText.ToString();
                            tblFields = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT0/TABFIELDS").InnerText.ToString();
                            DecimalFldVal = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT0/DECIMAL").InnerText.ToString();
                            //authCode = readLine.Substring(151, 6).ToString();
                            //Trace_NO = readLine.Substring(152, 5).ToString();
                            // authCode = readLine.Substring(151, 6).ToString();
                            //Trace_NO = readLine.Substring(151, 6).ToString();
                        }
                        else if (segmentCode == "1")
                        {
                            msgFld = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT1/MSGFIELDS").InnerText.ToString();
                            fldLength = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT1/VALIDLENGTH").InnerText.ToString();
                            fldReqFlag = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT1/FLDREQ").InnerText.ToString();
                            defaultFldVal = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT1/DEFAULTVAL").InnerText.ToString();
                            fldFormat = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT1/FORMAT").InnerText.ToString();
                            tblFields = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT1/TABFIELDS").InnerText.ToString();
                            DecimalFldVal = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT1/DECIMAL").InnerText.ToString();
                        }
                        else if (segmentCode == "5")
                        {
                            msgFld = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT2/MSGFIELDS").InnerText.ToString();
                            fldLength = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT2/VALIDLENGTH").InnerText.ToString();
                            fldReqFlag = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT2/FLDREQ").InnerText.ToString();
                            defaultFldVal = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT2/DEFAULTVAL").InnerText.ToString();
                            fldFormat = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT2/FORMAT").InnerText.ToString();
                            tblFields = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT2/TABFIELDS").InnerText.ToString();
                            DecimalFldVal = XMLDom.SelectSingleNode("CONFIGURATION/DETAIL_MESSAGE_SEGMENT2/DECIMAL").InnerText.ToString();
                        }
                        if (segmentCode == "0" || segmentCode == "1" || segmentCode == "5")
                        {
                            msgFldSplit = msgFld.Split(',');
                            fldLengthSplit = fldLength.Split(',');
                            fldReqFlagSplit = fldReqFlag.Split(',');
                            defaultFldValSplit = defaultFldVal.Split(',');
                            fldFormatSplit = fldFormat.Split(',');
                            tblFieldsSplit = tblFields.Split(',');
                            decimalfldSplit = DecimalFldVal.Split(',');
                            for (loopCnt = 0; loopCnt <= msgFldSplit.GetUpperBound(0); loopCnt++)
                            {
                                if (fldReqFlagSplit.GetValue(loopCnt).ToString() == "Y")
                                {
                                    fieldLen = Convert.ToInt32(fldLengthSplit.GetValue(loopCnt).ToString());
                                    curRecord = readLine.Substring(Convert.ToInt32(calcStarPOS(loopCnt, fldLengthSplit)), Convert.ToInt32(fieldLen)).ToString();
                                    if (fldFormatSplit.GetValue(loopCnt).ToString() == "D")
                                    {
                                        if (msgFldSplit.GetValue(loopCnt).ToString() == "PURCHASE DATE")
                                        {
                                            string TmpCurRecord = curRecord;
                                            string TmpCurMnth = System.DateTime.Now.Month.ToString();
                                            curRecord = FormatDate("yyMMdd", TxnYear.ToString() + curRecord, "dd-MMM-yy");
                                            if (System.DateTime.Today <= (Convert.ToDateTime(curRecord)))
                                            {
                                                curRecord = Convert.ToDateTime(curRecord).AddYears(-1).ToString("dd-MMM-yy");
                                            }
                                            //if (Convert.ToInt32(TmpCurMnth) <= Convert.ToInt32(TmpCurRecord.Substring(2, 2)))
                                            //{
                                            //    DateTime TxnSettleTempDate;
                                            //    TxnSettleTempDate = Convert.ToDateTime(curRecord);
                                            //    curRecord = TxnSettleTempDate.AddYears(-1).ToString("dd-MMM-yy");
                                            //}
                                            //TxnSettleTempDate = Convert.ToDateTime(curRecord);
                                            //if (TxnSettleTempDate > TxnSettleDate)
                                            //{
                                            //    curRecord = TxnSettleTempDate.AddYears(-1).ToString("dd-MMM-yy");
                                            //}
                                        }
                                        else
                                        {
                                            curRecord = FormatDate("ddMMyy", curRecord, "dd-MMM-yy");
                                        }
                                    }
                                    else if (fldFormatSplit.GetValue(loopCnt).ToString() == "A")
                                    {
                                        if (decimalfldSplit.GetValue(loopCnt).ToString().Trim() != "")
                                        {
                                            curRecord = DecimalConversion(curRecord, Convert.ToInt32(decimalfldSplit.GetValue(loopCnt).ToString().Trim()));
                                        }

                                    }
                                    else if (fldFormatSplit.GetValue(loopCnt).ToString() == "N")
                                    {
                                        if (decimalfldSplit.GetValue(loopCnt).ToString().Trim() != "")
                                        {
                                            curRecord = DecimalConversion(curRecord, Convert.ToInt32(decimalfldSplit.GetValue(loopCnt).ToString().Trim()));
                                            var ary = curRecord.Select(item => Convert.ToDouble(item)).ToArray();
                                        }
                                    }
                                    if (msgFldSplit.GetValue(loopCnt).ToString() == "PAN")
                                    {
                                        PAN = curRecord.ToString();
                                        continue;
                                    }

                                    else if (msgFldSplit.GetValue(loopCnt).ToString() == "ACCOUNT NUMBER EXTENSION")
                                    {
                                        if (curRecord == "000")
                                            curRecord = PCI.Masking(PAN, MaskKey) + fileSplitter + PCI.HashSHA512(PAN) + fileSplitter + PCI.EncryptTripleDES(PAN, TripledesKey);
                                        else
                                            curRecord = PCI.Masking(PAN + curRecord, MaskKey) + fileSplitter + PCI.HashSHA512(PAN + curRecord) + fileSplitter + PCI.EncryptTripleDES(PAN + curRecord, TripledesKey);
                                    }

                                    else if (msgFldSplit.GetValue(loopCnt).ToString() == "INTERCHANGE FEE AMOUNT")
                                    {
                                        InterchangeFee = curRecord.Trim();
                                        continue;
                                    }
                                    else if (msgFldSplit.GetValue(loopCnt).ToString() == "CARD ACCEPT ID")
                                    {
                                        Merchant_id = curRecord.Trim();
                                        continue;
                                    }
                                    if (tblFieldsSplit.GetValue(loopCnt).ToString() == "TRACE")
                                    {
                                        curRecord = curRecord.ToString();
                                    }

                                    if (curLine == "")
                                    {
                                        curLine = curRecord.Trim();
                                    }
                                    else
                                    {
                                        curLine = curLine + fileSplitter + curRecord.Trim();
                                    }
                                }
                            }
                        }
                        //if (segmentCode == "01")
                        //{ msgsegCode = msgCode + segmentCode; }
                        //curRecord = "";

                        if (curLine != "" && writeLineChk == true)
                        {
                            //   WriteExtractedLine(" " + curLine + UploadSeperator.ToString() + Trace_NO + UploadSeperator.ToString() + "VISA" + UploadSeperator.ToString() + UploadFileName + (TxnViewer ? UploadSeperator.ToString() + (FieldSeperator == UploadSeperator ? curLine.Replace(FieldSeperator, '-') : curLine) : ""));
                            WriteExtractedLine(curLine + UploadSeperator.ToString() + "VISA" + UploadSeperator.ToString() + InterchangeFee + UploadSeperator.ToString() + Merchant_id + UploadSeperator.ToString() + UploadFileName + (TxnViewer ? UploadSeperator.ToString() + (FieldSeperator == UploadSeperator ? curLine.Replace(FieldSeperator, '-') : curLine) : ""));
                            ExtractedRecordCount++;
                            curLine = string.Empty;
                            CollFlag = string.Empty;
                            InterchangeFee = string.Empty;
                            PAN = string.Empty;
                            Merchant_id = string.Empty;
                        }
                    }
                    else
                    {
                        WriteRejectedLine(readLine);
                        curLine = string.Empty;
                        CollFlag = string.Empty;
                        InterchangeFee = string.Empty;
                        Merchant_id = string.Empty;
                        RejectedRecordCount++;
                    }
                }
                file.Close();
                Write("File Extracted Details : File Name :" + FileName);
                Write("Total Records : " + TotalRecordCount);
                Write("Extracted Records : " + ExtractedRecordCount);
                Write("Rejected Records : " + RejectedRecordCount);
                Write("VISA Issuer File is Extracted Successfully: ");
            }
            catch (Exception ex)
            {
                Write("VISA-Ext: Exception :- " + ex.Message + " Line Number : " + TotalRecordCount, HttpContext.Current.Session["LogFileName"].ToString());
            }
        }
        public void VISAACQExtract(string FilePath, string FileName, string fileSplitter, List<List_PCIDSS> ltPCIDSS)
        {
            try
            {
                Write("VISAACQExtract Module is called");
                Write("VISAACQExtract File Path : " + FilePath + FileName);
                StreamReader FileReader = new StreamReader(FilePath + FileName);
                bool Header;
                string Current_Line = string.Empty;
                int Txn_Line_Count = 0;
                FileInfo finfo = new FileInfo(FilePath);
                string Txn_settled_date = string.Empty;
                string batnumber = string.Empty;
                string date = string.Empty;
                string time = string.Empty;
                string pan = string.Empty;
                string refnum = string.Empty;
                string Trace_no = string.Empty;
                string Issuer_id = string.Empty;
                string Txntype = string.Empty;
                string Pcode = string.Empty;
                string Ent_mode = string.Empty;
                string Reason_code = string.Empty;
                string STP = string.Empty;
                string Response_code = string.Empty;
                string Transaction_amount = string.Empty;
                string settlement_amount = string.Empty;
                string CA_ID = string.Empty;
                string Terminal_loc = string.Empty;
                string k_ug = string.Empty;
                string currency_code = string.Empty;
                string ATC = string.Empty;
                string Tran_id = string.Empty;
                string ACI = string.Empty;
                string Routing = string.Empty;
                string Error = string.Empty;
                string fee = string.Empty;
                string Chargebackdate = string.Empty;

                string MaskKey = string.Empty;
                string TripledesKey = string.Empty;

                PCIDSS.PCIDSS PCI = new PCIDSS.PCIDSS();
                MaskKey = ltPCIDSS[0].PCI_MASK_CHAR.ToString();
                TripledesKey = ltPCIDSS[0].PCI_EKEY.ToString();
                // WriteExtractedLine("BATNUMBER" + "^" + "DATE" + "^" + "TIME" + "^" + "PAN" + "^" + "REFNUM" + "^" + "TRACE_NO " + "^" + "ISSUER_ID" + "^" + "TXNTYPE" + "^" + "PCODE" + "^" + "ENT_MODE" + "^" + "REASON_CODE" + "^" + "STP" + "^" + "RESPONSE_CODE" + "^" + "TRANSACTION_AMOUNT" + "^" + "SETTLEMENT_AMOUNT" + "^" + "CA_ID" + "^" + "TERMINAL_LOC" + "^" + "CURRENCY_CODE" + "^" + "ATC" + "^" + "ACI" + "^" + "TRAN_ID" + "^" + "ROUTING");
                while (!FileReader.EndOfStream)
                {

                    try
                    {
                        string write_Line = string.Empty;

                        Header = false;
                        Current_Line = "";
                        Current_Line = FileReader.ReadLine();
                        if (Current_Line.Contains("AFFILIATE:"))
                        {
                            if (Current_Line.Contains("BY TRANSMISSION DATE & TIME") || Current_Line.Contains("BY ISSUER ID") || Current_Line.Contains("BY CARDHOLDER NUMBER"))
                            {
                                Error = "Yes";
                            }
                            if (Current_Line.Contains("BY RETRIEVAL REFERENCE NUMBER"))
                            {
                                Error = "NO";
                            }
                        }
                        else
                        {
                            //if (Current_Line.Contains("CARD REPORTED LOST") || Current_Line.Contains("BI-WEEKLY ACQUIRER MERCHANT ACTIVITY REPORT") || Current_Line.Contains("6011 4"))
                            if (Current_Line.Contains("CARD REPORTED LOST") || Current_Line.Contains("BI-WEEKLY ACQUIRER MERCHANT ACTIVITY REPORT") || (Current_Line.Substring(43, 6).ToString() == "6011 4"))
                                Error = "Yes";
                        }
                        if (Current_Line.Contains("REPORT ID:") || Current_Line.Contains("FUNDS XFR:") || Current_Line.Contains("PROCESSOR:") || Current_Line.Contains("AFFILIATE:") || Current_Line.Contains("SRE      :") || Current_Line.Contains("BAT XMIT(GMT)/LOCL ") || Current_Line.Contains("BAT TRANSMISSION  ") || Current_Line.Contains("NUM DATE  TIME") || Current_Line.Contains("---------------------------------") || Current_Line.Contains("DEBITS        :") || Current_Line.Contains("CREDITS       :") || Current_Line.Contains("SUBTOTAL      :") || Current_Line.Contains("NON FINANCIAL :") || Current_Line.Contains("TOTAL FEES    : "))
                        {
                            if (Current_Line.Contains("FUNDS XFR:"))
                            {
                                Txn_settled_date = Current_Line.ToString().Substring(125, 2).Trim() + "-" + Current_Line.ToString().Substring(127, 3).Trim() + "-" + Current_Line.ToString().Substring(130).Trim();
                            }
                            if ((Current_Line.Contains("---------------------------------")) && (Error == "NO"))
                            {
                                if (Current_Line.ToString().Replace("-", "").Trim().Length > 0)
                                {
                                    Txn_Line_Count = Txn_Line_Count + 1;
                                    Header = false;
                                    write_Line = Current_Line;
                                }
                                else
                                {
                                    WriteRejectedLine(Current_Line);
                                    RejectedRecordCount++;
                                    Txn_Line_Count = 0;
                                    Header = true;
                                    continue;
                                }


                            }

                            else
                            {
                                WriteRejectedLine(Current_Line);
                                RejectedRecordCount++;
                                Txn_Line_Count = 0;
                                Header = true;
                                continue;
                            }
                        }

                        if ((Current_Line.ToString().Trim().Length > 0) && (Error == "NO"))
                        {
                            if (Header == false)
                            {
                                Txn_Line_Count = Txn_Line_Count + 1;
                                switch (Txn_Line_Count.ToString())
                                {
                                    case "1":
                                        batnumber = Current_Line.ToString().Substring(1, 3).Trim();
                                        //date = Current_Line.ToString().Substring(5, 2).Trim() + "-" + Current_Line.ToString().Substring(7, 3).Trim() + "-" + System.DateTime.Now.Year.ToString().Substring(2);
                                        date = Current_Line.ToString().Substring(5, 2).Trim() + "-" + Current_Line.ToString().Substring(7, 3).Trim() + "-" + Txn_settled_date.Substring(7);
                                        time = Current_Line.ToString().Substring(11, 8).Trim();
                                        pan = PCI.Masking(Current_Line.ToString().Substring(20, 19).Trim(), MaskKey) + fileSplitter + PCI.HashSHA512(Current_Line.ToString().Substring(20, 19).Trim()) + fileSplitter + PCI.EncryptTripleDES(Current_Line.ToString().Substring(20, 19).Trim(), TripledesKey);
                                        refnum = Current_Line.ToString().Substring(40, 12).Trim();
                                        Trace_no = Current_Line.ToString().Substring(53, 6).Trim();
                                        Issuer_id = Current_Line.ToString().Substring(60, 6).Trim();
                                        Txntype = Current_Line.ToString().Substring(72, 4).Trim();
                                        Pcode = Convert.ToInt64(Current_Line.ToString().Substring(77, 6).Trim()).ToString();
                                        Ent_mode = Current_Line.ToString().Substring(84, 3).Trim();
                                        Reason_code = Current_Line.ToString().Substring(88, 4).Trim();
                                        STP = Current_Line.ToString().Substring(93, 2).Trim();
                                        // Added by Sasi on 3rd Aug 2016
                                        //Response_code = Current_Line.ToString().Substring(97, 2).Trim().Replace("N7", "05");
                                        Response_code = Regex.Replace(Current_Line.ToString().Substring(97, 2).Trim(), "[A-Za-z]", "");

                                        Transaction_amount = Current_Line.ToString().Substring(102, 11).Trim().Replace(",", "");
                                        //if (Transaction_amount.ToString().Contains("UGX") || Transaction_amount.ToString().Contains("USD"))
                                        //{
                                        //    Transaction_amount = Transaction_amount.Replace(Transaction_amount.Substring(Transaction_amount.IndexOf('U'), 3), "").Trim();
                                        //}

                                        settlement_amount = Current_Line.ToString().Substring(123, 10).Trim().Replace(",", "");
                                        //if (settlement_amount.ToString().Contains("DR") || settlement_amount.ToString().Contains("CR"))
                                        //{
                                        //    settlement_amount = settlement_amount.Replace(settlement_amount.Substring(settlement_amount.IndexOf('R') - 1, 2), "").Trim();
                                        //}

                                        break;
                                    case "2":
                                        Chargebackdate = Current_Line.ToString().Substring(5, 2).Trim() + "-" + Current_Line.ToString().Substring(7, 3).Trim() + "-" + Txn_settled_date.Substring(7);
                                        CA_ID = Current_Line.ToString().Substring(27, 8).Trim();
                                        Terminal_loc = Current_Line.ToString().Substring(60, 17).Trim();
                                        currency_code = Current_Line.ToString().Substring(120, 3).Trim();
                                        break;
                                    case "3":
                                        if (Current_Line.ToString().Contains("ATC"))
                                        {
                                            ATC = Current_Line.ToString().Substring(58, 5).TrimEnd();
                                        }
                                        else if (Current_Line.ToString().Contains("TR ID:"))
                                        {

                                            Tran_id = Current_Line.ToString().Substring(27, 15).TrimEnd();

                                        }
                                        else if (Current_Line.ToString().Contains("ROUTING:"))
                                        {

                                            goto case "4";

                                        }

                                        else
                                        {
                                            ATC = "";
                                            goto case "4";
                                        }

                                        break;
                                    case "4":
                                        if (Current_Line.ToString().Contains("ROUTING:"))
                                        {
                                            Routing = Current_Line.ToString().Substring(50, 5).TrimEnd();
                                            fee = Current_Line.ToString().Substring(122, 10).TrimEnd();
                                            goto case "6";
                                        }
                                        else if ((Current_Line.ToString().Contains("ACI")) || (Current_Line.ToString().Contains("CI:")))
                                        {
                                            ACI = Current_Line.ToString().Substring(51, 10).TrimEnd();
                                        }
                                        else
                                        {
                                            ACI = "";
                                            goto case "5";

                                        }
                                        if (Current_Line.ToString().Contains("TR ID:"))
                                        {

                                            Tran_id = Current_Line.ToString().Substring(27, 15).TrimEnd();

                                        }
                                        break;
                                    case "5":
                                        if (Current_Line.ToString().Contains("ROUTING:"))
                                        {
                                            Routing = Current_Line.ToString().Substring(50, 5).TrimEnd();
                                            fee = Current_Line.ToString().Substring(122, 10).TrimEnd();
                                            goto case "6";
                                        }

                                        break;
                                    case "6":
                                        Txn_Line_Count = 0;
                                        write_Line = batnumber + fileSplitter.Trim() + date + fileSplitter.Trim() + time + fileSplitter.Trim() + pan + fileSplitter.Trim() + refnum + fileSplitter.Trim() + Trace_no + fileSplitter.Trim() + Issuer_id + fileSplitter.Trim() + Txntype + fileSplitter.Trim() + Pcode + fileSplitter.Trim() + Ent_mode + fileSplitter.Trim() + Reason_code + fileSplitter.Trim() + STP + fileSplitter.Trim() + Response_code + fileSplitter.Trim() + Transaction_amount + fileSplitter.Trim() + settlement_amount + fileSplitter.Trim() + CA_ID + fileSplitter.Trim() + Terminal_loc + fileSplitter.Trim() + currency_code + fileSplitter.Trim() + ATC + fileSplitter.Trim() + ACI + fileSplitter.Trim() + Tran_id + fileSplitter.Trim() + Routing + fileSplitter + Txn_settled_date + fileSplitter + "ATM" + fileSplitter + fee + fileSplitter + Chargebackdate + fileSplitter + UploadFileName;
                                        write_Line = write_Line.Trim().Replace("\n", "");
                                        WriteExtractedLine(write_Line);
                                        ExtractedRecordCount++;
                                        //string[] rejectcode;
                                        //rejectcode = write_Line.ToString().Split('^');
                                        //if (rejectcode[14] == "00")
                                        //{
                                        //    WriteExtractedLine(write_Line);
                                        //    ExtractedRecordCount++;

                                        //}
                                        //else
                                        //{
                                        //    WriteRejectedLine(write_Line);
                                        //    RejectedRecordCount++;

                                        //}
                                        TotalRecordCount++;
                                        batnumber = "";
                                        date = "";
                                        time = "";
                                        pan = "";
                                        refnum = "";
                                        Trace_no = "";
                                        Issuer_id = "";
                                        Txntype = "";
                                        Pcode = "";
                                        Ent_mode = "";
                                        Reason_code = "";
                                        STP = "";
                                        Response_code = "";
                                        Transaction_amount = "";
                                        settlement_amount = "";
                                        CA_ID = "";
                                        Terminal_loc = "";
                                        k_ug = "";
                                        currency_code = "";
                                        ATC = "";
                                        Tran_id = "";
                                        ACI = "";
                                        Routing = "";
                                        fee = "";

                                        break;

                                }

                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Write("VISA Acq-Ext: Exception :- " + ex.Message);
                    }
                }
                FileReader.Dispose();
                FileReader.Close();
                Write("File Extracted Details : File Name :" + FileName);

                Write("Extracted Records : " + ExtractedRecordCount);
                Write("Rejectd Records : " + RejectedRecordCount);
                Write("VISA Issuer File is Extracted Successfully: ");

            }
            catch (Exception ex)
            {
                Write("VISA Acq-Ext: Exception :- " + ex.Message);
            }
        }
        public string ConvertSignedAmount(string SignedAmount)
        {
            Int64 Amount = 0;
            string SignedAmountLastDigit = string.Empty;
            SignedAmountLastDigit = SignedAmount.Substring(SignedAmount.Length - 1);
            switch (SignedAmountLastDigit)
            {
                case "{":
                    Amount = Convert.ToInt64("+" + SignedAmount.Replace(SignedAmount.Substring(SignedAmount.Length - 1), "0"));
                    break;
                case "A":
                    Amount = Convert.ToInt64("+" + SignedAmount.Replace(SignedAmount.Substring(SignedAmount.Length - 1), "1"));
                    break;
                case "B":
                    Amount = Convert.ToInt64("+" + SignedAmount.Replace(SignedAmount.Substring(SignedAmount.Length - 1), "2"));
                    break;
                case "C":
                    Amount = Convert.ToInt64("+" + SignedAmount.Replace(SignedAmount.Substring(SignedAmount.Length - 1), "3"));
                    break;
                case "D":
                    Amount = Convert.ToInt64("+" + SignedAmount.Replace(SignedAmount.Substring(SignedAmount.Length - 1), "4"));
                    break;
                case "E":
                    Amount = Convert.ToInt64("+" + SignedAmount.Replace(SignedAmount.Substring(SignedAmount.Length - 1), "5"));
                    break;
                case "F":
                    Amount = Convert.ToInt64("+" + SignedAmount.Replace(SignedAmount.Substring(SignedAmount.Length - 1), "6"));
                    break;
                case "G":
                    Amount = Convert.ToInt64("+" + SignedAmount.Replace(SignedAmount.Substring(SignedAmount.Length - 1), "7"));
                    break;
                case "H":
                    Amount = Convert.ToInt64("+" + SignedAmount.Replace(SignedAmount.Substring(SignedAmount.Length - 1), "8"));
                    break;
                case "I":
                    Amount = Convert.ToInt64("+" + SignedAmount.Replace(SignedAmount.Substring(SignedAmount.Length - 1), "9"));
                    break;
                case "}":
                    Amount = Convert.ToInt64("-" + SignedAmount.Replace(SignedAmount.Substring(SignedAmount.Length - 1), "0"));
                    break;
                case "J":
                    Amount = Convert.ToInt64("-" + SignedAmount.Replace(SignedAmount.Substring(SignedAmount.Length - 1), "1"));
                    break;
                case "K":
                    Amount = Convert.ToInt64("-" + SignedAmount.Replace(SignedAmount.Substring(SignedAmount.Length - 1), "2"));
                    break;
                case "L":
                    Amount = Convert.ToInt64("-" + SignedAmount.Replace(SignedAmount.Substring(SignedAmount.Length - 1), "3"));
                    break;
                case "M":
                    Amount = Convert.ToInt64("-" + SignedAmount.Replace(SignedAmount.Substring(SignedAmount.Length - 1), "4"));
                    break;
                case "N":
                    Amount = Convert.ToInt64("-" + SignedAmount.Replace(SignedAmount.Substring(SignedAmount.Length - 1), "5"));
                    break;
                case "O":
                    Amount = Convert.ToInt64("-" + SignedAmount.Replace(SignedAmount.Substring(SignedAmount.Length - 1), "6"));
                    break;
                case "P":
                    Amount = Convert.ToInt64("-" + SignedAmount.Replace(SignedAmount.Substring(SignedAmount.Length - 1), "7"));
                    break;
                case "Q":
                    Amount = Convert.ToInt64("-" + SignedAmount.Replace(SignedAmount.Substring(SignedAmount.Length - 1), "8"));
                    break;
                case "R":
                    Amount = Convert.ToInt64("-" + SignedAmount.Replace(SignedAmount.Substring(SignedAmount.Length - 1), "9"));
                    break;
            }
            return Convert.ToString(Amount);
        }
        public void TxnParcer(string FindTxnFlag, string Current_Line, string Terminal, string RRN, string TxnNo, string Txndate, string TxnTime, string TxnType, string PAN, string AccNo, string Amount, string CounterInfo, string BalanceAmount, string feeVat, string AuthCode, string TraceNo, string Pcode, string Currency, string Response, string MaskKey, string TripledesKey, out  bool Start_Extract_Flag)
        {
            PCIDSS.PCIDSS PCI = new PCIDSS.PCIDSS();
            //= ltPCIDSS[0].PCI_MASK_CHAR.ToString();
            //    string  = ltPCIDSS[0].PCI_EKEY.ToString();
            string write_Line = string.Empty;
            Start_Extract_Flag = true;
            switch (FindTxnFlag)
            {
                case "ATM ID":
                    Terminal = Current_Line.Replace("ATM ID        :", "").ToString().Trim();
                    break;
                case "RRN":
                    RRN = Current_Line.Substring(17).ToString().Replace("]", "").ToString().Trim();
                    break;
                case "RRNXXXXXXXXXX":
                    RRN = Current_Line.Substring(17).ToString().Replace("]", "").ToString().Trim();
                    break;
                case "TXN NO":
                    TxnNo = Current_Line.Replace("TXN NO        :", "").ToString().Trim();
                    break;
                case "DATE & TIME":
                    string[] data = Current_Line.Replace("DATE & TIME   :", "").Split(' ');
                    Txndate = FormatDate("dd/MM/yy", data[1].ToString(), "dd-MMM-yy");
                    TxnTime = data[2].ToString().Trim();
                    break;
                case "TXN TYPE":
                    TxnType = Current_Line.Replace("TXN TYPE      :", "").ToString().Trim();
                    break;

                case "CARD NO":
                    PAN = PCI.Masking(Current_Line.Replace("CARD NO       :", "").ToString().Trim(), MaskKey) + UploadSeperator + PCI.HashSHA512(Current_Line.Replace("CARD NO       :", "").ToString().Trim()) + UploadSeperator + PCI.EncryptTripleDES(Current_Line.Replace("CARD NO       :", "").ToString().Trim(), TripledesKey);
                    break;
                case "SOURCE ACCT":
                    AccNo = Current_Line.Replace("SOURCE ACCT   :", "").ToString().Trim();
                    break;
                case "DEST ACCT":
                    AccNo = Current_Line.Replace("DEST ACCT     :", "").ToString().Trim();
                    break;
                case "TRANS AMOUNT":
                    Amount = Current_Line.Replace("TRANS AMOUNT  :", "").ToString().Replace("LKR", "").Replace(",", "").Trim();
                    break;
                case "COUNTERS":
                    CounterInfo = Current_Line.Replace("COUNTERS:", "").ToString().Trim();
                    break;
                case "BALANCE":
                    BalanceAmount = Current_Line.Replace("BALANCE       :", "").ToString().Replace("LKR", "").Replace(",", "").Trim();
                    break;
                case "FEE + VAT":
                    feeVat = Current_Line.Replace("FEE + VAT     :", "").ToString().Replace("LKR", "").Replace(",", "").Trim();
                    break;
                case "AUTH CODE":
                    AuthCode = Current_Line.Replace("AUTH CODE", "").ToString().Replace(":", "").Trim();
                    break;
                case "TRACE NO/ID":
                    TraceNo = Current_Line.Replace("TRACE NO/ID    :", "").ToString().Trim();
                    if (Current_Line.Replace("TRACE NO/ID    :", "").ToString().Trim() != "" && (TxnType == "CASH WITHDRAWAL" || TxnType == "CASH DEPOSIT"))
                    {
                        write_Line = TxnTime + UploadSeperator + Txndate + UploadSeperator + TraceNo + UploadSeperator + Terminal + UploadSeperator + Pcode + UploadSeperator + PAN + UploadSeperator + Currency + UploadSeperator + Amount + UploadSeperator + Response + UploadSeperator + "ATM" + UploadSeperator + RRN + UploadSeperator + TxnNo + UploadSeperator + TxnType + UploadSeperator + AccNo + UploadSeperator + BalanceAmount + UploadSeperator + CounterInfo + UploadSeperator + feeVat + UploadSeperator + AuthCode + UploadSeperator + UploadFileName + UploadSeperator;
                        write_Line = write_Line.Trim().Replace("\n", "");
                        WriteExtractedLine(write_Line);
                        ExtractedRecordCount++;
                    }
                    Start_Extract_Flag = false;
                    break;
            }
        }
        public void EJPARSER(string Filepath, string FileName, string FileSplitter, List<List_PCIDSS> ltPCIDSS)
        {
            int dbFlag = 0;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                dbFlag = 1;
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                dbFlag = 2;
            string Query = string.Empty;
            MaskKey = ltPCIDSS[0].PCI_MASK_CHAR.ToString();
            TripledesKey = ltPCIDSS[0].PCI_EKEY.ToString();



            string write_Line = string.Empty;
            FileInfo finfo = new FileInfo(Filepath);
            PCIDSS.PCIDSS PCI = new PCIDSS.PCIDSS();
            DataTable dt = new DataTable();
            Query = "SELECT A.TERMINAL_MAKE FROM RECON_CONFIG_TERMINAL A INNER JOIN RECON_CONFIG_TERMINALMAKE B ON A.TERMINAL_MAKE=B.TERMINAL_NAME WHERE A.TERMINAL_ID='" + FileName.Substring(0, 8).ToString() + "'";
            if (dbFlag == 1)
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                if (dt.Rows.Count > 0)
                {
                    Write("Brand of ATM :" + dt.Rows[0]["TERMINAL_MAKE"].ToString());
                    ATMMAKE = dt.Rows[0]["TERMINAL_MAKE"].ToString();
                }
                if (ATMMAKE == "NCR")
                {
                    try
                    {
                        StreamReader FileReader = new StreamReader(Filepath + FileName);
                        while (!FileReader.EndOfStream)
                        {
                            Current_Line = FileReader.ReadLine();

                            if (Current_Line.Trim() == "")
                            { continue; }
                            if (Current_Line.Contains("ATM              DATE       TIME    TSN"))
                            {
                                Start_Extract_Flag = true;
                            }
                            else if (Current_Line.Contains("DATE   TIME  STATION ID"))
                            {
                                TxnStart_Forex = true;
                            }
                            if (Start_Extract_Flag == true || TxnStart_Forex == true)
                            {
                                try
                                {
                                    string[] keys = new string[] { "ATM              DATE       TIME    TSN", "CARD:", "ACCOUNT:", "WITHDRAWAL AMOUNT:", "AVAILABLE BALANCE:", "APPROVAL CODE:", "STATUS:", "DATE   TIME  STATION ID", "----------- -------- --------------", "RECORD NO.", "TOTAL CALC", "DISPENSED", "       BALANCE", "                    MINI STATEMENT", "PRESENTER ERROR", "NOTES TAKEN" };
                                    string sKeyResult = keys.FirstOrDefault<string>(s => Current_Line.Contains(s));
                                    if (sKeyResult != null)
                                    {
                                        switch (sKeyResult.ToString())
                                        {
                                            case "ATM              DATE       TIME    TSN":
                                                {
                                                    Current_Line = FileReader.ReadLine();

                                                    string[] ATMINFO = System.Text.RegularExpressions.Regex.Split(Current_Line, @"\s+");
                                                    Terminal = ATMINFO[0].Trim();
                                                    Txndate = FormatDate("yy/MM/dd", ATMINFO[1].Trim(), "dd-MMM-yy");
                                                    TxnTime = ATMINFO[2].Trim();
                                                    TSN = ATMINFO[3].Trim();

                                                    //Terminal = Current_Line.Trim().Substring(0, 8).ToString().Replace("", "").Trim();
                                                    //Txndate = Current_Line.Trim().Substring(9, 10).ToString().Replace("", "").Trim();
                                                    //TxnTime = Current_Line.Trim().Substring(19, 10).ToString().Replace("", "").Trim();
                                                    //TSN = Current_Line.Trim().Substring(26, 6).ToString().Replace("", "").Trim();
                                                    break;
                                                }
                                            case "CARD:":
                                                {
                                                    PAN = Current_Line.Trim().Replace("CARD:", "").ToString().Trim().Replace("*", "X");
                                                    continue;
                                                }
                                            case "ACCOUNT:":
                                                {
                                                    ACC = Current_Line.Substring(Current_Line.IndexOf("ACCOUNT:")).Replace("ACCOUNT:", "").Trim();
                                                    continue;
                                                }
                                            case "WITHDRAWAL AMOUNT:":
                                                {
                                                    Amount = Current_Line.Trim().Replace("WITHDRAWAL AMOUNT:", "").Replace(",", "").Replace(".00", "").ToString().Trim();
                                                    Txn_Status = "WITHDRAWAL";
                                                    continue;
                                                }
                                            case "AVAILABLE BALANCE:":
                                                {
                                                    AVAILBABLE_BAL = Current_Line.Substring(Current_Line.IndexOf("AVAILABLE BALANCE:")).Replace("AVAILABLE BALANCE:", "").Trim();
                                                    if (Txn_Status == "MINI STATEMENT")
                                                        Amount = AVAILBABLE_BAL.Replace(",", "");
                                                    continue;
                                                }
                                            case "APPROVAL CODE:":
                                                {
                                                    AuthCode = Current_Line.Substring(Current_Line.IndexOf("APPROVAL CODE:")).Replace("APPROVAL CODE:", "").Trim();
                                                    check = true;
                                                    continue;
                                                }
                                            case "STATUS:":
                                                {
                                                    Reversal_code = (Current_Line.Substring(Current_Line.IndexOf("STATUS:")).Replace("STATUS:", "").Trim()).Substring(0, 3).ToString().Trim();
                                                    //TxnWrite = true;
                                                    if (Reversal_code != "000" || Txn_Status != "WITHDRAWAL")
                                                    {
                                                        TxnWrite = true;
                                                        break;
                                                    }
                                                    else
                                                    {
                                                        continue;
                                                    }
                                                }
                                            case "DATE   TIME  STATION ID":
                                                {
                                                    Current_Line = FileReader.ReadLine();

                                                    string[] ATMINFO = System.Text.RegularExpressions.Regex.Split(Current_Line, @"\s+");

                                                    Txndate = FormatDate("yy/MM/dd", ATMINFO[0].Trim(), "dd-MMM-yy");
                                                    TxnTime = ATMINFO[1].Trim();
                                                    Terminal = ATMINFO[2].Trim();

                                                    //Txndate = Current_Line.Trim().Substring(0, 8).ToString().Replace("", "").Trim();
                                                    //TxnTime = Current_Line.Trim().Substring(9, 6).ToString().Replace("", "").Trim();
                                                    //Terminal = Current_Line.Trim().Substring(14, 9).ToString().Replace("", "").Trim();
                                                    //Txndate = FormatDate("yy/MM/dd", Current_Line.Trim().Substring(9, 10).ToString().Replace("", "").Trim(), "dd-MMM-yy");
                                                    // break;
                                                    continue;
                                                }
                                            case "RECORD NO.":
                                                {
                                                    TSN = string.Empty;
                                                    TSN = Current_Line.Substring(Current_Line.IndexOf("RECORD NO.")).Replace("RECORD NO.", "").Trim();
                                                    continue;
                                                }
                                            case "----------- -------- --------------":
                                                {
                                                    Current_Line = FileReader.ReadLine();
                                                    if (Current_Line.Contains("(USD)"))
                                                    {
                                                        string[] arr = Current_Line.Split('(', ')');
                                                        Currency_Count = arr[0].Replace(" ", "").ToString();
                                                        Currency_Name = arr[1].ToString();
                                                    }
                                                    continue;
                                                }

                                            case "TOTAL CALC":
                                                {
                                                    Total_Amt = Current_Line.Substring(Current_Line.IndexOf("TOTAL CALC")).Replace("TOTAL CALC", "").Replace("BIRR", "").Replace(",", "").Replace(".00", "").ToString().Trim();
                                                    continue;
                                                }
                                            case "DISPENSED":
                                                {
                                                    Dispense_Amt = Current_Line.Trim().Replace("DISPENSED", "").Replace("DISPENSED", "").Replace("BIRR", "").Replace(",", "").Replace(".00", "").ToString().Trim();
                                                    if (TxnStart_Forex)
                                                    TxnWrite = true;
                                                    break;
                                                }
                                            case "       BALANCE":
                                                Txn_Status = Current_Line.Trim();
                                               // TxnWrite = true;
                                                continue;
                                            case "                    MINI STATEMENT":
                                                Txn_Status = Current_Line.Trim();
                                                continue;
                                            case "PRESENTER ERROR":
                                                Cashtaken = "PRESENTER ERROR";
                                                TxnWrite = true;
                                                break;
                                            case "NOTES TAKEN":
                                                Cashtaken = "NOTES TAKEN";
                                                TxnWrite = true;
                                                break;
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Start_Extract_Flag = false;
                                    TxnWrite = false;
                                    TxnStart_Forex = false;
                                    check = false;
                                    continue;
                                }
                            }

                            if ((TxnWrite == true && TSN != "" && PAN != "" && Reversal_code != "" && check) || (TxnWrite == true && Txndate != "" && TSN != "" && Total_Amt != "" && Dispense_Amt != ""))
                            {
                                if (Start_Extract_Flag)
                                {
                                    Dispense_Amt = "";
                                    write_Line = Terminal + UploadSeperator + Txndate + UploadSeperator + TxnTime + UploadSeperator + TSN + UploadSeperator + PAN + UploadSeperator + ACC + UploadSeperator + Amount + UploadSeperator + Txn_Status + UploadSeperator + AuthCode + UploadSeperator + Reversal_code + UploadSeperator + Dispense_Amt + UploadSeperator + Currency_Count + UploadSeperator + Currency_Name + UploadSeperator + "ATM" + UploadSeperator + Cashtaken + UploadSeperator + UploadFileName;
                                }
                                else if (TxnStart_Forex)
                                {
                                    write_Line = Terminal + UploadSeperator + Txndate + UploadSeperator + TxnTime + UploadSeperator + TSN + UploadSeperator + PAN + UploadSeperator + ACC + UploadSeperator + Total_Amt + UploadSeperator + Txn_Status + UploadSeperator + AuthCode + UploadSeperator + Reversal_code + UploadSeperator + Dispense_Amt + UploadSeperator + Currency_Count + UploadSeperator + Currency_Name + UploadSeperator + "FOREX" + UploadSeperator+Cashtaken+UploadSeperator + UploadFileName;
                                }
                                write_Line = write_Line.Trim().Replace("\n", "");
                                WriteExtractedLine(write_Line);
                                ExtractedRecordCount++;
                                TotalRecordCount++;
                                write_Line = "";
                                write_Line = "";
                                write_Line = string.Empty;
                                Txn_Status = string.Empty;
                                Txndate = string.Empty;
                                TxnTime = string.Empty;
                                Terminal = string.Empty;
                                AuthCode = string.Empty;
                                Pcode = string.Empty;
                                PAN = string.Empty;
                                TSN = string.Empty;
                                AVAILBABLE_BAL = string.Empty;
                                TxnType = string.Empty;
                                Amount = string.Empty;
                                ACC = string.Empty;
                                Reversal_code = string.Empty;
                                Currency_Count = string.Empty;
                                Currency_Name = string.Empty;
                                Total_Amt = string.Empty;
                                Dispense_Amt = string.Empty;
                                Currency_Count = string.Empty;
                                Currency_Name = string.Empty;
                                Start_Extract_Flag = false;
                                TxnStart_Forex = false;
                                TxnWrite = false;
                                check = false;
                                Cashtaken = string.Empty;
                            }
                        }
                        FileReader.Close();
                    }
                    catch (Exception ex)
                    {

                    }
                    Write("File Extracted Details : File Name :" + FileName);
                    Write("Total Records : " + TotalRecordCount);
                    Write("Extracted Records : " + ExtractedRecordCount);
                    Write("Rejectd Records : " + RejectedRecordCount);
                    Write("NCR ATM EJ File is Extracted Successfully: ");

                }
                else if (ATMMAKE == "DIEBOLD")
                {
                    try
                    {
                        StreamReader FileReader = new StreamReader(Filepath + FileName);
                        while (!FileReader.EndOfStream)
                        {
                            Current_Line = FileReader.ReadLine();

                            if (Current_Line.Trim() == "")
                            { continue; }
                            if (Current_Line.Contains("ATM              DATE       TIME    TSN"))
                            {
                                Start_Extract_Flag = true;
                            }
                            if (Start_Extract_Flag == true)
                            {
                                try
                                {
                                    Txn_Line_Count++;

                                    string[] keys = new string[] { "ATM              DATE       TIME    TSN", "CARD:", "ACCOUNT:", "WITHDRAWAL AMOUNT:", "AVAILABLE BALANCE:", "APPROVAL CODE:", "STATUS:", "       BALANCE", "                     MINI STATEMENT" };
                                    string sKeyResult = keys.FirstOrDefault<string>(s => Current_Line.Contains(s));
                                    if (sKeyResult != null)
                                    {
                                        switch (sKeyResult.ToString())
                                        {
                                            case "ATM              DATE       TIME    TSN":
                                                {
                                                    Current_Line = FileReader.ReadLine();
                                                    String[] words = Current_Line.Split(' ');
                                                    Terminal = words[4].ToString();
                                                    Txndate = FormatDate("yy/MM/dd", words[6].ToString(), "dd-MMM-yy");
                                                    // Txndate = words[6].ToString();
                                                    TxnTime = words[9].ToString();
                                                    TSN = words[12].ToString();
                                                    break;

                                                }
                                            case "CARD:":
                                                {
                                                    PAN = Current_Line.Substring(Current_Line.IndexOf("CARD:")).Replace("CARD:", "").Trim().Replace("*", "X");
                                                    //PAN = Current_Line.Trim().Replace("CARD:", "").ToString().Trim();
                                                    continue;
                                                }
                                            case "ACCOUNT:":
                                                {
                                                    AccNo = Current_Line.Substring(Current_Line.IndexOf("ACCOUNT:")).Replace("ACCOUNT:", "").Trim();
                                                    continue;
                                                }
                                            case "WITHDRAWAL AMOUNT:":
                                                {
                                                    Amount = Current_Line.Substring(Current_Line.IndexOf("WITHDRAWAL AMOUNT:")).Replace("WITHDRAWAL AMOUNT:", "").Trim();
                                                    Amount = Amount.Replace(",", "");
                                                    Amount = Amount.Remove(Amount.LastIndexOf("."));
                                                    Txn_Status = "WITHDRAWAL";
                                                    continue;
                                                }
                                            case "                     MINI STATEMENT":
                                                Txn_Status = "MINI STATEMENT";
                                                continue;
                                            case "AVAILABLE BALANCE:":
                                                {
                                                    AVAILBABLE_BAL = Current_Line.Substring(Current_Line.IndexOf("AVAILABLE BALANCE:")).Replace("AVAILABLE BALANCE:", "").Trim();
                                                    if (Txn_Status == "MINI STATEMENT")
                                                        Amount = AVAILBABLE_BAL.Replace(",", "");
                                                    continue;
                                                }
                                            case "APPROVAL CODE:":
                                                {
                                                    AuthCode = Current_Line.Substring(Current_Line.IndexOf("APPROVAL CODE:")).Replace("APPROVAL CODE:", "").Trim();
                                                    TxnWrite = true;
                                                    check = true;
                                                    continue;
                                                }
                                            case "STATUS:":
                                                {
                                                    Reversal_code = (Current_Line.Substring(Current_Line.IndexOf("STATUS:")).Replace("STATUS:", "").Trim()).Substring(0, 3).ToString().Trim();
                                                    //Respcode = Respcode.Substring(0, 3).ToString().Trim();
                                                    TxnWrite = true;
                                                    break;
                                                }
                                            case "       BALANCE":
                                                Txn_Status = Current_Line.Substring(34, 14).Trim();
                                                continue;
                                        }
                                    }
                                }
                                catch (Exception ex)
                                {
                                    FileReader.Close();
                                    Write("Exception in DIEBOLD ATM EJ :" + ex.ToString());
                                    Start_Extract_Flag = false;
                                    TxnWrite = false;
                                    Txn_Line_Count = 0;
                                    check = false;
                                    continue;
                                }
                            }
                            if ((TxnWrite == true && TSN != "" && PAN != "" && Reversal_code != "" && check) || (TxnWrite == true && Txndate != "" && TSN != "" && Total_Amt != "" && Dispense_Amt != ""))
                            {
                                //write_Line = Terminal + UploadSeperator + Txndate + UploadSeperator + TxnTime + UploadSeperator + TSN + UploadSeperator + PAN + UploadSeperator + AccNo + UploadSeperator + Amount + UploadSeperator + Txn_Status + UploadSeperator + AuthCode + UploadSeperator + Reversal_code + UploadSeperator + "ATM" + UploadSeperator + UploadFileName;
                                write_Line = Terminal + UploadSeperator + Txndate + UploadSeperator + TxnTime + UploadSeperator + TSN + UploadSeperator + PAN + UploadSeperator + ACC + UploadSeperator + Amount + UploadSeperator + Txn_Status + UploadSeperator + AuthCode + UploadSeperator + Reversal_code + UploadSeperator + Dispense_Amt + UploadSeperator + Currency_Count + UploadSeperator + Currency_Name + UploadSeperator + "ATM" + UploadSeperator+Cashtaken+UploadSeperator + UploadFileName;
                                write_Line = write_Line.Trim().Replace("\n", "");
                                WriteExtractedLine(write_Line);
                                ExtractedRecordCount++;
                                TotalRecordCount++;
                                write_Line = "";
                                write_Line = string.Empty;
                                Txn_Status = string.Empty;
                                Txndate = string.Empty;
                                TxnTime = string.Empty;
                                Terminal = string.Empty;
                                TraceNo = string.Empty;
                                AuthCode = string.Empty;
                                Pcode = string.Empty;
                                PAN = string.Empty;
                                RRN = string.Empty;
                                AVAILBABLE_BAL = string.Empty;
                                TxnType = string.Empty;
                                Amount = string.Empty;
                                AccNo = string.Empty;
                                Reversal_code = string.Empty;
                                Txn_Line_Count = 0;
                                Start_Extract_Flag = false;
                                TxnWrite = false;
                                check = false;
                            }
                        }
                        FileReader.Close();
                    }
                    catch (Exception ex)
                    {
                        RejectedRecordCount++;
                    }
                    Write("File Extracted Details : File Name :" + FileName);
                    Write("Total Records : " + TotalRecordCount);
                    Write("Extracted Records : " + ExtractedRecordCount);
                    Write("Rejectd Records : " + RejectedRecordCount);
                    Write("DIEBOLD ATM EJ File is Extracted Successfully: ");
                }
            }
        }
        //public void EJPARSER(string Filepath, string FileName, string FileSplitter, List<List_PCIDSS> ltPCIDSS)
        //{
        //    int dbFlag = 0;
        //    if (HttpContext.Current.Session["General_DB"].ToString() == "1")
        //        dbFlag = 1;
        //    else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
        //        dbFlag = 2;
        //    string Query = string.Empty;
        //    MaskKey = ltPCIDSS[0].PCI_MASK_CHAR.ToString();
        //    TripledesKey = ltPCIDSS[0].PCI_EKEY.ToString();



        //    string write_Line = string.Empty;
        //    FileInfo finfo = new FileInfo(Filepath);
        //    PCIDSS.PCIDSS PCI = new PCIDSS.PCIDSS();
        //    DataTable dt = new DataTable();
        //    Query = "SELECT A.TERMINAL_MAKE FROM RECON_CONFIG_TERMINAL A INNER JOIN RECON_CONFIG_TERMINALMAKE B ON A.TERMINAL_MAKE=B.TERMINAL_NAME WHERE A.TERMINAL_ID='" + FileName.Substring(0, 8).ToString() + "'";
        //    if (dbFlag == 1)
        //    {
        //        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
        //        DAL.ReturnDataTable(Query, CommandType.Text, dt);
        //        if (dt.Rows.Count > 0)
        //        {
        //            Write("Brand of ATM :" + dt.Rows[0]["TERMINAL_MAKE"].ToString());
        //            ATMMAKE = dt.Rows[0]["TERMINAL_MAKE"].ToString();
        //        }
        //        if (ATMMAKE == "NCR")
        //        {
        //            try
        //            {
        //                StreamReader FileReader = new StreamReader(Filepath + FileName);
        //                while (!FileReader.EndOfStream)
        //                {
        //                    Current_Line = FileReader.ReadLine();

        //                    if (Current_Line.Trim() == "")
        //                    { continue; }
        //                    if (Current_Line.Contains("ATM              DATE       TIME    TSN"))
        //                    {
        //                        Start_Extract_Flag = true;
        //                    }
        //                    if (Start_Extract_Flag == true)
        //                    {
        //                        try
        //                        {
        //                            Txn_Line_Count++;
        //                            string[] keys = new string[] { "ATM              DATE       TIME    TSN", "CARD:", "ACCOUNT:", "WITHDRAWAL AMOUNT:", "AVAILABLE BALANCE:", "APPROVAL CODE:" };
        //                            string sKeyResult = keys.FirstOrDefault<string>(s => Current_Line.Contains(s));
        //                            if (sKeyResult != null)
        //                            {
        //                                switch (sKeyResult.ToString())
        //                                {
        //                                    case "ATM              DATE       TIME    TSN":
        //                                        {
        //                                            Current_Line = FileReader.ReadLine();
        //                                            Terminal = Current_Line.Trim().Substring(0, 8).ToString().Replace("", "").Trim();
        //                                            //Txndate = Current_Line.Trim().Substring(9, 10).ToString().Replace("", "").Trim();
        //                                            Txndate = FormatDate("yy/MM/dd", Current_Line.Trim().Substring(9, 10).ToString().Replace("", "").Trim(), "dd-MMM-yy");
        //                                            TxnTime = Current_Line.Trim().Substring(19, 10).ToString().Replace("", "").Trim();
        //                                            TSN = Current_Line.Trim().Substring(26, 7).ToString().Replace("", "").Trim();
        //                                            break;
        //                                        }
        //                                    case "CARD:":
        //                                        {
        //                                            PAN = Current_Line.Trim().Replace("CARD:", "").ToString().Trim().Replace("*", "X");
        //                                            //PAN = Current_Line.Trim().Replace("CARD:", "").ToString().Trim();
        //                                            continue;
        //                                        }
        //                                    case "ACCOUNT:":
        //                                        {
        //                                            AccNo = Current_Line.Substring(Current_Line.IndexOf("ACCOUNT:")).Replace("ACCOUNT:", "").Trim();
        //                                            continue;
        //                                        }
        //                                    case "WITHDRAWAL AMOUNT:":
        //                                        {
        //                                            Amount = Current_Line.Trim().Replace("WITHDRAWAL AMOUNT:", "").Replace(",", "").Replace(".00", "").ToString().Trim();
        //                                            Txn_Status = "WITHDRAWAL";
        //                                            continue;
        //                                        }
        //                                    case "AVAILABLE BALANCE:":
        //                                        {
        //                                            AVAILBABLE_BAL = Current_Line.Substring(Current_Line.IndexOf("AVAILABLE BALANCE:")).Replace("AVAILABLE BALANCE:", "").Trim();
        //                                            continue;
        //                                        }
        //                                    case "APPROVAL CODE:":
        //                                        {
        //                                            AuthCode = Current_Line.Substring(Current_Line.IndexOf("APPROVAL CODE:")).Replace("APPROVAL CODE:", "").Trim();
        //                                            TxnWrite = true;
        //                                            break;
        //                                        }
        //                                }
        //                            }
        //                        }
        //                        catch (Exception ex)
        //                        {
        //                            Start_Extract_Flag = false;
        //                            TxnWrite = false;
        //                            Txn_Line_Count = 0;
        //                            continue;
        //                        }
        //                    }
        //                    if (Start_Extract_Flag == true && TxnWrite == true && PAN != "" && Amount != "" && AuthCode != "")
        //                    {
        //                        write_Line = Terminal + UploadSeperator + Txndate + UploadSeperator + TxnTime + UploadSeperator + TSN + UploadSeperator + PAN + UploadSeperator + AccNo + UploadSeperator + Amount + UploadSeperator + Txn_Status + UploadSeperator + AuthCode + UploadSeperator + "ATM" + UploadSeperator + UploadFileName;
        //                        write_Line = write_Line.Trim().Replace("\n", "");
        //                        WriteExtractedLine(write_Line);
        //                        ExtractedRecordCount++;
        //                        TotalRecordCount++;
        //                        write_Line = "";
        //                        write_Line = string.Empty;
        //                        Txn_Status = string.Empty;
        //                        Txndate = string.Empty;
        //                        TxnTime = string.Empty;
        //                        Terminal = string.Empty;
        //                        TraceNo = string.Empty;
        //                        AuthCode = string.Empty;
        //                        Pcode = string.Empty;
        //                        PAN = string.Empty;
        //                        RRN = string.Empty;
        //                        AVAILBABLE_BAL = string.Empty;
        //                        TxnType = string.Empty;
        //                        Amount = string.Empty;
        //                        AccNo = string.Empty;
        //                        Txn_Line_Count = 0;
        //                        Start_Extract_Flag = false;
        //                        TxnWrite = false;
        //                    }
        //                }
        //                FileReader.Close();
        //            }
        //            catch (Exception ex)
        //            {
        //                RejectedRecordCount++;
        //            }
        //            Write("File Extracted Details : File Name :" + FileName);
        //            Write("Total Records : " + TotalRecordCount);
        //            Write("Extracted Records : " + ExtractedRecordCount);
        //            Write("Rejectd Records : " + RejectedRecordCount);
        //            Write("NCR ATM EJ File is Extracted Successfully: ");
        //        }
        //        else if (ATMMAKE == "DIEBOLD")
        //        {
        //            try
        //            {
        //                StreamReader FileReader = new StreamReader(Filepath + FileName);
        //                while (!FileReader.EndOfStream)
        //                {
        //                    Current_Line = FileReader.ReadLine();

        //                    if (Current_Line.Trim() == "")
        //                    { continue; }
        //                    if (Current_Line.Contains("ATM              DATE       TIME    TSN"))
        //                    {
        //                        Start_Extract_Flag = true;
        //                    }
        //                    if (Start_Extract_Flag == true)
        //                    {
        //                        try
        //                        {
        //                            Txn_Line_Count++;

        //                                   string[] keys = new string[] { "ATM              DATE       TIME    TSN","CARD:", "ACCOUNT:", "WITHDRAWAL AMOUNT:", "AVAILABLE BALANCE:", "APPROVAL CODE:" };
        //                        string sKeyResult = keys.FirstOrDefault<string>(s => Current_Line.Contains(s));
        //                        if (sKeyResult != null)
        //                        {
        //                            switch (sKeyResult.ToString())
        //                            {
        //                                case "ATM              DATE       TIME    TSN":
        //                                    {
        //                                        Current_Line = FileReader.ReadLine();
        //                                        String[] words = Current_Line.Split(' ');
        //                                        Terminal = words[4].ToString();
        //                                        Txndate = FormatDate("yy/MM/dd", words[6].ToString(), "dd-MMM-yy");
        //                                       // Txndate = words[6].ToString();
        //                                        TxnTime = words[9].ToString();
        //                                        TSN = words[12].ToString();
        //                                        break;                   

        //                                    }
        //                                    case "CARD:":
        //                                        {
        //                                            PAN = Current_Line.Substring(Current_Line.IndexOf("CARD:")).Replace("CARD:", "").Trim().Replace("*", "X");
        //                                            //PAN = Current_Line.Trim().Replace("CARD:", "").ToString().Trim();
        //                                            continue;
        //                                        }
        //                                    case "ACCOUNT:":
        //                                        {
        //                                            AccNo = Current_Line.Substring(Current_Line.IndexOf("ACCOUNT:")).Replace("ACCOUNT:", "").Trim();
        //                                            continue;
        //                                        }
        //                                    case "WITHDRAWAL AMOUNT:":
        //                                        {
        //                                            Amount = Current_Line.Substring(Current_Line.IndexOf("WITHDRAWAL AMOUNT:")).Replace("WITHDRAWAL AMOUNT:", "").Trim();
        //                                            Amount = Amount.Replace(",", "");
        //                                            Amount = Amount.Remove(Amount.LastIndexOf("."));
        //                                            continue;
        //                                        }
        //                                    case "AVAILABLE BALANCE:":
        //                                        {
        //                                            AVAILBABLE_BAL = Current_Line.Substring(Current_Line.IndexOf("AVAILABLE BALANCE:")).Replace("AVAILABLE BALANCE:", "").Trim();
        //                                            continue;
        //                                        }
        //                                    case "APPROVAL CODE:":
        //                                        {
        //                                            AuthCode = Current_Line.Substring(Current_Line.IndexOf("APPROVAL CODE:")).Replace("APPROVAL CODE:", "").Trim();
        //                                            TxnWrite = true;
        //                                            break;
        //                                        }
        //                                }
        //                            }
        //                        }
        //                        catch (Exception ex)
        //                        {
        //                            FileReader.Close();
        //                            Write("Exception in DIEBOLD ATM EJ :" + ex.ToString());
        //                            Start_Extract_Flag = false;
        //                            TxnWrite = false;
        //                            Txn_Line_Count = 0;
        //                            continue;
        //                        }
        //                    }
        //                    if (Start_Extract_Flag == true && TxnWrite == true && PAN != "" && Amount != "" && AuthCode != "")
        //                    {
        //                        //  write_Line = Terminal + UploadSeperator + Txndate + UploadSeperator + TxnTime + UploadSeperator + TSN + UploadSeperator + PAN + UploadSeperator + AccNo + UploadSeperator + Amount + UploadSeperator + AuthCode + UploadSeperator + "ATM" + UploadSeperator + UploadFileName;
        //                        write_Line = Terminal + UploadSeperator + Txndate + UploadSeperator + TxnTime + UploadSeperator + TSN + UploadSeperator + PAN + UploadSeperator + AccNo + UploadSeperator + Amount + UploadSeperator + Txn_Status + UploadSeperator + AuthCode + UploadSeperator + "ATM" + UploadSeperator + UploadFileName;
        //                        write_Line = write_Line.Trim().Replace("\n", "");
        //                        WriteExtractedLine(write_Line);
        //                        ExtractedRecordCount++;
        //                        TotalRecordCount++;
        //                        Start_Extract_Flag = false; Start_Flag = false;
        //                        write_Line = "";
        //                        write_Line = string.Empty;
        //                        Txn_Line_Count = 0;
        //                        Start_Extract_Flag = false;
        //                        TxnWrite = false;
        //                    }
        //                }
        //                FileReader.Close();
        //            }
        //            catch (Exception ex)
        //            {
        //                RejectedRecordCount++;
        //            }
        //            Write("File Extracted Details : File Name :" + FileName);
        //            Write("Total Records : " + TotalRecordCount);
        //            Write("Extracted Records : " + ExtractedRecordCount);
        //            Write("Rejectd Records : " + RejectedRecordCount);
        //            Write("DIEBOLD ATM EJ File is Extracted Successfully: ");
        //        }
        //    }
        //}
        public string DecimalConversion(string NumericValue, int NumOfDecimalPoint)
        {
            double val;
            val = Convert.ToDouble(NumericValue);
            for (int j = 1; j <= NumOfDecimalPoint; j++)
            {
                val = val / 10;
            }
            return val.ToString();
        }
        public Int32 calcStarPOS(Int32 curPOSTION, string[] fldLengthSplit)
        {
            Int32 forLoop;
            Int32 currentPOS;
            currentPOS = 0;
            for (forLoop = 0; forLoop < curPOSTION; forLoop++)
            {
                currentPOS = currentPOS + Convert.ToInt32(fldLengthSplit.GetValue(forLoop).ToString());
            }
            return currentPOS;
        }

        private void ExtractField(List<List_Txn_Fields> MatchedFields, ref List<List_Txn_Fields> RefList, string Line)
        {
            foreach (var sublstItem in MatchedFields)
            {
                string Value = string.Empty;
                try
                {
                    int startIndex = 0;
                    int Length = 0;
                    //Start Position
                    if (sublstItem.FieldStartPosBy == 'P')
                        startIndex = Convert.ToInt16(sublstItem.FieldStartPos);
                    else if (sublstItem.FieldStartPosBy == 'C')
                        startIndex = Line.IndexOf(sublstItem.FieldStartPos) + 1;
                    else if (sublstItem.FieldStartPosBy == 'W')
                        startIndex = (Line.IndexOf(sublstItem.FieldStartPos)) + sublstItem.FieldStartPos.Length;

                    //Length
                    if (sublstItem.FieldLengthBy == "P")
                        Length = ((Convert.ToInt16(sublstItem.FieldLength) > Line.Length ? Line.Length : Convert.ToInt16(sublstItem.FieldLength)));
                    else if (sublstItem.FieldLengthBy == "EOL")
                        Length = (Line.Length - startIndex);
                    else if (sublstItem.FieldLengthBy == "C")
                        Length = (Line.IndexOf(sublstItem.FieldLength)) - startIndex;
                    else if (sublstItem.FieldLengthBy == "W")
                        Length = ((Line.IndexOf(sublstItem.FieldLength)) + sublstItem.FieldLength.Length) - startIndex;

                    Value = Line.Substring(startIndex - 1, Length).Trim();
                }
                catch (Exception Ex)
                {
                    if (sublstItem.FieldAvailability == 'M')
                    {
                        ErrorMsg = "Field Name: " + sublstItem.FieldName + "->Exception: " + Ex.Message;
                        return;
                    }
                }

                RaiseFieldTypeValidation(Value, sublstItem.FieldType, sublstItem.DateFormat);
                if (ErrorMsg != "")
                {
                    ErrorMsg = "Field Name: " + sublstItem.FieldName + " ->" + ErrorMsg;
                    return;
                }

                if (sublstItem.IsFieldValidateAvl)
                    ErrorMsg = HandleFieldValidation(Value, sublstItem.MapId);
                if (ErrorMsg == "")
                {
                    if (sublstItem.IsFieldFuncAvl)
                        Value = HandleFieldFunction(Value, sublstItem.FieldFunctions, sublstItem.DateFormat).Trim();

                    //(from ts in RefList
                    // where (ts.FieldId == sublstItem.FieldId)
                    // select ts).ToList().ForEach(ts => ts.Value = Value);

                    //(from ts in RefList
                    // where (ts.FieldId == sublstItem.FieldId)
                    // select ts).ToList().ForEach(ts => ts.IsFieldReached = true);

                    (from ts in RefList
                     where (ts.MapId == sublstItem.MapId)
                     select ts).ToList().ForEach(ts => ts.Value = Value);

                    (from ts in RefList
                     where (ts.MapId == sublstItem.MapId)
                     select ts).ToList().ForEach(ts => ts.IsFieldReached = true);
                }
                else
                    return;
            }

        }
        //Common Methods
        private void RaiseFieldTypeValidation(string Value, string FieldType, string DateFormat)
        {
            switch (FieldType)
            {
                case "M":
                    break;
                case "A":
                    if (!Regex.IsMatch(Value, @"^[a-zA-Z0-9.]+$")) { ErrorMsg = "Fld Val:" + Value + "[Non AlphaNumeric Character is present]"; return; };
                    break;
                case "N":
                    if (!Regex.IsMatch(Value, @"^[.0-9]+$")) { ErrorMsg = "Fld Val:" + Value + "[Non Numeric Character is present]"; return; };
                    break;
                case "D":
                    DateTime datetime; if (!Value.Contains(","))
                    {
                        if (DateFormat.Contains("/") || DateFormat.Contains("-"))
                        {
                            if (!DateTime.TryParseExact(Value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out datetime)) { ErrorMsg = "Fld Val:" + Value + "[Not a valid date]"; return; };
                        }
                        else
                        {
                            //FormatDate(DateFormat, Value, "dd/MM/yy");
                            if (!DateTime.TryParseExact(Value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out datetime)) { ErrorMsg = "Fld Val:" + Value + "[Not a valid date]"; return; };
                        }
                    }
                    break;
                case "S":
                    if (Regex.IsMatch(Value, @"^[,_/\!$* \s\-\.]+$")) { ErrorMsg = "Fld Val:" + Value + "[Non Special Character is present]"; return; };
                    break;
            }
        }
        private string HandleFieldFunction(string InputValue, string Function, string DateFormat)
        {
            try
            {
                string ReturnVal = InputValue;
                string FunctionFirst = string.Empty;
                string FunctionSecond = string.Empty;

                PCIDSS.PCIDSS pci = new PCIDSS.PCIDSS();
                int i = 1;
                List<List_Txn_Fields_Functions> ArrLst = new List<List_Txn_Fields_Functions>();
                while (Function != string.Empty)
                {
                    List_Txn_Fields_Functions objFun = new List_Txn_Fields_Functions();
                    FunctionFirst = Function.Substring(0, Function.IndexOf(')') + 1);
                    FunctionSecond = FunctionFirst.Substring(FunctionFirst.Substring(0, Function.LastIndexOf('(')).LastIndexOf('(') + 1);
                    Function = Function.Replace(FunctionSecond, "");
                    if (i == 1)
                    {
                        string Field = FunctionSecond.Substring(0, FunctionSecond.IndexOf(','));
                        Field = Field.Substring(FunctionSecond.IndexOf('(') + 1);
                        FunctionSecond = FunctionSecond.Replace(Field, "").Replace("(", "").Replace(")", "");
                    }
                    else
                        FunctionSecond = FunctionSecond.Replace("(", "").Replace(")", "");

                    string[] splitArr = FunctionSecond.Split(',');
                    objFun.FunctionName = splitArr[0];
                    objFun.Param1 = ((splitArr.Length > 1) ? splitArr[1] : "");
                    objFun.Param2 = ((splitArr.Length > 2) ? splitArr[2] : "");
                    objFun.Param3 = ((splitArr.Length > 3) ? splitArr[3] : "");
                    ArrLst.Add(objFun);
                    i++;
                }
                if (ArrLst.Count > 0)
                {
                    foreach (var lstItem in ArrLst)
                    {
                        switch (lstItem.FunctionName)
                        {
                            case "TO_DATE":
                                {
                                    ReturnVal = FormatDate(DateFormat, ReturnVal, lstItem.Param1);
                                    break;
                                }
                            case "TO_DATE2":
                                {
                                    ReturnVal = FormatDate(lstItem.Param1, ReturnVal, lstItem.Param2);
                                    break;
                                }
                            case "REPLACE":
                                {
                                    if (lstItem.Param1 == "COMMA")
                                    {
                                        lstItem.Param1 = ",";

                                        ReturnVal = ReturnVal.Replace(lstItem.Param1, lstItem.Param2);
                                    }
                                    else if (lstItem.Param1 == "HYPHN")
                                    {
                                        lstItem.Param1 = "-";
                                        lstItem.Param2 = "";
                                        ReturnVal = ReturnVal.Replace(lstItem.Param1, lstItem.Param2).Trim();
                                    }
                                    else if (lstItem.Param1 == "TRIM")
                                    {
                                        ReturnVal = ReturnVal.Replace("�", "").Trim();
                                        ReturnVal = ReturnVal.Trim();
                                    }
                                    else if (lstItem.Param1 == "DOUBLEQUOTATION")
                                    {
                                        lstItem.Param1 = "\"";
                                        lstItem.Param2 = "";
                                        ReturnVal = ReturnVal.Replace(lstItem.Param1, lstItem.Param2).Trim();
                                    }
                                    else
                                        ReturnVal = ReturnVal.Replace(lstItem.Param1, lstItem.Param2).Trim();
                                    break;
                                }
                            case "SUBSTRING1":
                                {
                                    ReturnVal = ReturnVal.Substring(Convert.ToInt32(lstItem.Param1));
                                    break;
                                }
                            case "SUBSTRING2":
                                {
                                    if ((Convert.ToInt32(lstItem.Param1) + Convert.ToInt32(lstItem.Param2)) <= ReturnVal.Length)
                                        ReturnVal = ReturnVal.Substring(Convert.ToInt32(lstItem.Param1), Convert.ToInt32(lstItem.Param2));
                                    else
                                        ReturnVal = "";
                                    break;
                                }
                            case "TO_NUMBER":
                                {
                                    if (lstItem.Param1.ToUpper() == "INT")
                                        ReturnVal = Convert.ToInt64(ReturnVal).ToString();
                                    if (lstItem.Param1.ToUpper() == "DECIMAL")
                                        ReturnVal = (Convert.ToDecimal(ReturnVal) / 100).ToString();
                                    if ((lstItem.Param1.ToUpper() == "FLOAT") || (lstItem.Param1.ToUpper() == "DOUBLE"))
                                        ReturnVal = Convert.ToDouble(ReturnVal).ToString();
                                    break;
                                }
                            case "LEFT":
                                {
                                    ReturnVal = ReturnVal.Substring(0, Convert.ToInt32(lstItem.Param1));
                                    break;
                                }
                            case "RIGHT":
                                {
                                    ReturnVal = ReturnVal.Substring(Convert.ToInt32(lstItem.Param1), ReturnVal.Length - 1);
                                    break;
                                }
                            case "PADLEFT":
                                {
                                    ReturnVal = ReturnVal.PadLeft(Convert.ToInt32(lstItem.Param1), Convert.ToChar(lstItem.Param2));
                                    break;
                                }
                            case "PADRIGHT":
                                {
                                    ReturnVal = ReturnVal.PadRight(Convert.ToInt32(lstItem.Param1), Convert.ToChar(lstItem.Param2));
                                    break;
                                }
                            case "INSERT":
                                {
                                    ReturnVal = ReturnVal.Insert(Convert.ToInt32(lstItem.Param1), lstItem.Param2);
                                    break;
                                }
                            case "REMOVEBETWEEN":
                                {
                                    ReturnVal = ReturnVal.Remove(Convert.ToInt32(lstItem.Param1), Convert.ToInt32(lstItem.Param2));
                                    break;
                                }

                            case "REMOVELEFT":
                                {
                                    if (lstItem.Param1 == "")
                                    {
                                        lstItem.Param1 = "0";
                                    }
                                    if (ReturnVal.Length > (Convert.ToInt32(lstItem.Param1)))
                                        ReturnVal = ReturnVal.Remove(Convert.ToInt32(lstItem.Param1));
                                    break;
                                }
                            case "REMOVERIGHT":
                                {
                                    if (lstItem.Param1 == "")
                                    {
                                        lstItem.Param1 = "0";
                                    }
                                    if (ReturnVal.Length > Convert.ToInt32(lstItem.Param1))
                                        ReturnVal = ReturnVal.Remove(ReturnVal.Length - Convert.ToInt32(lstItem.Param1));
                                    break;
                                }


                            case "MASKING":
                                {
                                    ReturnVal = pci.Masking(ReturnVal, ltPCIDSS[0].PCI_MASK_CHAR.ToString());

                                    // ReturnVal = pci.Masking(ReturnVal, lstItem.Param1);
                                    break;
                                }

                            case "HASHING":
                                {

                                    if (ltPCIDSS[0].PCIHashing.ToString() == "SHA512") ReturnVal = pci.HashSHA512(ReturnVal);
                                    else if (ltPCIDSS[0].PCIHashing.ToString() == "SHA384") ReturnVal = pci.HashSHA384(ReturnVal);
                                    else if (ltPCIDSS[0].PCIHashing.ToString() == "SHA256") ReturnVal = pci.HashSHA256(ReturnVal);
                                    else if (ltPCIDSS[0].PCIHashing.ToString() == "SHA1") ReturnVal = pci.HashSHA1(ReturnVal);
                                    //if (lstItem.Param1 == "SHA512") ReturnVal = pci.HashSHA512(ReturnVal);
                                    //else if (lstItem.Param1 == "SHA384") ReturnVal = pci.HashSHA384(ReturnVal);
                                    //else if (lstItem.Param1 == "SHA256") ReturnVal = pci.HashSHA256(ReturnVal);
                                    //else if (lstItem.Param1 == "SHA1") ReturnVal = pci.HashSHA1(ReturnVal);
                                    break;
                                }

                            case "ENCRYPTION":
                                {
                                    ReturnVal = pci.EncryptTripleDES(ReturnVal, ltPCIDSS[0].PCI_EKEY.ToString());
                                    // ReturnVal = pci.EncryptTripleDES(ReturnVal, lstItem.Param3);
                                    break;
                                }

                            case "PADYEAR":
                                {
                                    if (lstItem.Param1 == "LEFT")
                                        ReturnVal = System.DateTime.Now.Year.ToString() + ReturnVal;
                                    else
                                        ReturnVal = ReturnVal + System.DateTime.Now.Year.ToString();
                                    break;
                                }
                            case "PADYEARFILENAME":
                                {

                                    ReturnVal = FileName.Substring(Convert.ToInt32(lstItem.Param1), Convert.ToInt32(lstItem.Param2)) + ReturnVal;
                                    break;
                                }
                            case "TO_TIME":
                                {
                                    if (lstItem.Param1 == "hhmmss" && lstItem.Param1.Length == 6)
                                        ReturnVal = Convert.ToString(TimeSpan.Parse(ReturnVal.Substring(0, 2) + ":" + ReturnVal.Substring(2, 2) + ":" + ReturnVal.Substring(4, 2))).ToString();
                                    break;
                                }

                            case "DEFAULT":
                                {
                                    ReturnVal = lstItem.Param1;
                                    break;
                                }
                        }
                    }
                }

                return ReturnVal;
            }
            catch (Exception Ex)
            {
                ErrorMsg = Ex.Message;
                return "";
            }
        }
        private string HandleFieldValidation(string InputValue, int MapId)
        {
            try
            {
                var lstFiltered = (from lsf in ltTxnValidate where lsf.MapId == MapId select lsf).ToList();
                foreach (var sublst in lstFiltered)
                {
                    switch (sublst.ValidateBy)
                    {
                        case "Value":
                            {
                                if (sublst.ValidateOperator == "=" && InputValue == sublst.ValidateValue)
                                    return sublst.ValidateMsg;
                                else if (sublst.ValidateOperator == "%%" && InputValue.Contains(sublst.ValidateValue))
                                    return sublst.ValidateMsg;
                                break;
                            }
                        case "Length":
                            {
                                if (sublst.ValidateOperator == "=" && InputValue.Length == Convert.ToInt32(sublst.ValidateValue))
                                    return sublst.ValidateMsg;
                                else if (sublst.ValidateOperator == ">=" && InputValue.Length >= Convert.ToInt32(sublst.ValidateValue))
                                    return sublst.ValidateMsg;
                                else if (sublst.ValidateOperator == "<=" && InputValue.Length <= Convert.ToInt32(sublst.ValidateValue))
                                    return sublst.ValidateMsg;
                                break;
                            }
                    }

                }
                return "";
            }
            catch (Exception ex)
            {

                return ex.Message.ToString();
            }

        }
        private void WriteExtractedLine(string LineText)
        {
            StreamWriter swExtractFile;
            if (File.Exists(UploadFilePath + UploadFileName))
            {
                swExtractFile = File.AppendText(UploadFilePath + UploadFileName);
            }
            else
            {
                swExtractFile = File.CreateText(UploadFilePath + UploadFileName);
            }
            swExtractFile.WriteLine(LineText);
            swExtractFile.Close();
        }
        private void WriteRejectedLine(string LineText)
        {
            StreamWriter swRejectFile;
            if (File.Exists(RejectedFilePath + RejectedFileName))
            {
                swRejectFile = File.AppendText(RejectedFilePath + RejectedFileName);
            }
            else
            {
                swRejectFile = File.CreateText(RejectedFilePath + RejectedFileName);
            }
            swRejectFile.WriteLine(LineText);
            swRejectFile.Close();
        }
        #endregion Methods

    }
    public class BL_Task_Upload : ActivityLog
    {
        #region Properties
        private string _ServerType;
        public string ServerType
        {
            get
            {
                return _ServerType;
            }
            set
            {
                _ServerType = value;
            }
        }
        private string _UploadFilePath;
        public string UploadFilePath
        {
            get
            {
                return _UploadFilePath;
            }
            set
            {
                _UploadFilePath = value;
            }
        }
        private string _UploadFileName;
        public string UploadFileName
        {
            get
            {
                return _UploadFileName;
            }
            set
            {
                _UploadFileName = value;
            }
        }
        private string _ControlFilePath;
        public string ControlFilePath
        {
            get
            {
                return _ControlFilePath;
            }
            set
            {
                _ControlFilePath = value;
            }
        }
        private string _ControlFileName;
        public string ControlFileName
        {
            get
            {
                return _ControlFileName;
            }
            set
            {
                _ControlFileName = value;
            }
        }
        private string _BatchFilePath;
        public string BatchFilePath
        {
            get
            {
                return _BatchFilePath;
            }
            set
            {
                _BatchFilePath = value;
            }
        }
        private string _BatchFileName;
        public string BatchFileName
        {
            get
            {
                return _BatchFileName;
            }
            set
            {
                _BatchFileName = value;
            }
        }
        private string _ErrorLogFilePath;
        public string ErrorLogFilePath
        {
            get
            {
                return _ErrorLogFilePath;
            }
            set
            {
                _ErrorLogFilePath = value;
            }
        }
        private string _ErrorLogFileName;
        public string ErrorLogFileName
        {
            get
            {
                return _ErrorLogFileName;
            }
            set
            {
                _ErrorLogFileName = value;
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

        private string _ConnectionString;
        public string ConnectionString
        {
            get
            {
                return _ConnectionString;
            }
            set
            {
                _ConnectionString = value;
            }
        }
        private string _HostString;
        public string HostString
        {
            get
            {
                return _HostString;
            }
            set
            {
                _HostString = value;
            }
        }
        private string _TableName;
        public string TableName
        {
            get
            {
                return _TableName;
            }
            set
            {
                _TableName = value;
            }
        }
        private string _FieldNames;
        public string FieldNames
        {
            get
            {
                return _FieldNames;
            }
            set
            {
                _FieldNames = value;
            }
        }
        private char _UploadSeperator;
        public char UploadSeperator
        {
            get
            {
                return _UploadSeperator;
            }
            set
            {
                _UploadSeperator = value;
            }
        }
        private string _BcpVersion;
        public string BcpVersion
        {
            get
            {
                return _BcpVersion;
            }
            set
            {
                _BcpVersion = value;
            }
        }
        private Int64 _UploadedRecordCount;
        public Int64 UploadedRecordCount
        {
            get
            {
                return _UploadedRecordCount;
            }
            set
            {
                _UploadedRecordCount = value;
            }
        }
        #endregion Properties

        #region Constructor
        public BL_Task_Upload()
        {
            BcpVersion = "10.0";
            ErrorMsg = string.Empty;
            //HostString = "orcl11";
            //   HostString = HttpContext.Current.Session["HostString"].ToString();
            BatchFileName = "Upload.bat";
        }
        #endregion Constructor

        #region Methods

        //Start Upload Engine
        public void StartUploadEngine()
        {
            Write("StartUploadEngine() Called");
            if (!File.Exists(UploadFilePath + UploadFileName))
            {
                Write("Upload file not found" + UploadFilePath + UploadFileName);
                ErrorMsg = "Upload file not found";
                return;
            }
            if (!Directory.Exists(ControlFilePath))
            {
                Write("Control File path not exists" + ControlFilePath);
                ErrorMsg = "Control File path not exists";
                return;
            }
            if (!Directory.Exists(ErrorLogFilePath))
            {
                Write("Upload Error Log File path not exists" + ErrorLogFilePath);
                ErrorMsg = "Upload Error Log File path not exists";
                return;
            }

            if (ServerType == "" || ServerType == null)
            {
                Write("Server Type Not Specified" + ServerType);
                ErrorMsg = "Server Type Not Specified";
                return;
            }
            if (ConnectionString == "" || ConnectionString == null)
            {
                Write("Connection String Not Specified : " + ConnectionString);
                ErrorMsg = "Connection String Not Specified";
                return;
            }
            if (TableName == "" || TableName == null)
            {
                Write("Table Name Not Specified : " + TableName);
                ErrorMsg = "Table Name Not Specified";
                return;
            }
            if (FieldNames == "" || FieldNames == null)
            {
                Write("Table Field Names Not Specified : " + FieldNames);
                ErrorMsg = "Table Field Names Not Specified";
                return;
            }
            if (UploadSeperator.ToString() == "" || UploadSeperator.ToString() == null)
            {
                Write("Upload Field Seperator Not Specified : " + UploadSeperator);
                ErrorMsg = "Upload Field Seperator Not Specified";
                return;
            }
            Write("ServerType : " + ServerType.ToUpper());
            if (ServerType.ToUpper() == "SQL")
            {
                Write("Upload Engine: Server Selection Begin");
                SqlConnection con = null;
                SqlDataAdapter da = null;
                SqlCommand cmd = null;
                try
                {
                    //SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    //string Qry = "DECLARE @Rows varchar(max)";
                    //Qry = Qry + " SELECT @Rows=COALESCE(@Rows + ',', '') + TBL_FIELD FROM RECON_CONFIG_FILE_FIELD_MAP A INNER JOIN RECON_CONFIG_FILE_FIELD B ON  A.FILE_ID=B.FILE_ID AND A.FIELD_ID=B.UNIQUE_ID INNER JOIN RECON_FINANCIAL C ON A.FIN_ID=C.FIN_ID WHERE (A.FIN_ID='" + sublst.FinId + "' OR C.PFIN_ID='" + sublst.FinId + "') AND ENTITY_ID='" + dt.Rows[0]["ENTITY_ID"].ToString() + "' AND A.FILE_ID='" + dt.Rows[0]["FILE_ID"].ToString() + "' AND A.RECORD_TYPE='D' ORDER BY B.FIELD_ORDER";
                    //Qry = Qry + " SELECT @Rows";
                    //string TableFields = DAL.ReturnScalar(Qry, CommandType.Text);

                    Write("Upload Engine: Execution Started");
                    con = new SqlConnection(ConnectionString);
                    da = new SqlDataAdapter("SELECT B.COLUMN_ID,B.NAME,C.NAME AS TYPE,B.MAX_LENGTH FROM SYS.OBJECTS A,SYS.COLUMNS B,SYS.TYPES C WHERE A.OBJECT_ID=B.OBJECT_ID AND B.SYSTEM_TYPE_ID=C.SYSTEM_TYPE_ID AND B.USER_TYPE_ID=C.USER_TYPE_ID AND A.TYPE='U' AND A.NAME='" + TableName + "' AND B.NAME IN(" + "'" + FieldNames.ToUpper().Replace(",", "','") + "'" + ")", con);
                    DataTable dt = new DataTable();
                    con.Open();
                    da.Fill(dt);
                    FormatFileCreation(dt);
                    if (ErrorMsg == "")
                    {
                        cmd = new SqlCommand();
                        cmd.Connection = con;
                        cmd.CommandText = "Proc_BCP_Utility";
                        Write("Procedure Name : Proc_BCP_Utility");
                        cmd.CommandTimeout = 0;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Delimit", UploadSeperator);
                        Write("Upload Seperator : " + UploadSeperator);
                        cmd.Parameters.AddWithValue("@TableName", TableName);
                        Write("Upload Table Name : " + TableName);
                        cmd.Parameters.AddWithValue("@FilePath", UploadFilePath + UploadFileName);
                        Write("Upload File Path : " + UploadFilePath + UploadFileName);
                        cmd.Parameters.AddWithValue("@FormatFilePath", ControlFilePath + ControlFileName);
                        Write("Upload Format or Control File Path : " + ControlFilePath + ControlFileName);
                        cmd.Parameters.AddWithValue("@ErrorFilePath", ErrorLogFilePath + ErrorLogFileName);
                        Write("Upload Error File Path : " + ErrorLogFilePath + ErrorLogFileName);
                        cmd.ExecuteNonQuery();
                        cmd.Parameters.Clear();
                        cmd.CommandText = "SELECT ISNULL(COUNT(1),0) FROM " + TableName + " WHERE FILENAME='" + UploadFileName + "'";
                        Write("Uploaded Record Query : " + cmd.CommandText);
                        cmd.CommandType = CommandType.Text;
                        UploadedRecordCount = Convert.ToInt64(cmd.ExecuteScalar());
                        Write("Total Upload Count : " + UploadedRecordCount);
                    }
                    Write("Upload Engine: Execution Completed");
                }
                catch (Exception Ex)
                {
                    Write("Upload Engine: Connection String :" + ConnectionString);
                    Write("Upload Engine: Table Name :" + TableName);
                    Write("Upload Engine: Field Name :" + FieldNames);
                    Write("Upload Engine: Upload Delimeter :" + UploadSeperator);
                    Write("Upload Engine: Upload File Path :" + UploadFilePath + UploadFileName);
                    Write("Upload Engine: Format File Path :" + ControlFilePath + ControlFileName);
                    Write("Upload Engine: Error Log File Path :" + ErrorLogFilePath + ErrorLogFileName);
                    Write("Upload Engine: Exception :" + Ex.Message.ToString());
                    ErrorMsg = "Upload Engine Exception Happended ";
                }
                finally
                {
                    da.Dispose();
                    con.Dispose();
                    con.Close();
                }
            }
            else if (ServerType.ToUpper() == "ORACLE")
            {
                //Write("Upload Engine: Connection String :" + ConnectionString);
                //Write("Upload Engine: Table Name :" + TableName);
                //Write("Upload Engine: Field Name :" + FieldNames);
                //Write("Upload Engine: Upload Delimeter :" + UploadSeperator);
                //Write("Upload Engine: Upload File Path :" + UploadFilePath + UploadFileName);
                //Write("Upload Engine: Control File Path :" + ControlFilePath + ControlFileName);
                //Write("Upload Engine: Batch File Path :" + BatchFilePath + BatchFileName);
                //Write("Upload Engine: Error Log File Path :" + ErrorLogFilePath + ErrorLogFileName);
                //Write("Checking file path");
                if (!Directory.Exists(BatchFilePath))
                {
                    Write("Batch File path not found" + BatchFilePath);
                    ErrorMsg = "Batch File path not found";
                    return;
                }
                //if (HostString == "" || HostString == null)
                //{
                //    ErrorMsg = "Host String not Specified";
                //    return;
                //}
                Write("Upload Engine: Execution Started");
                OracleConnection con = null;
                OracleDataAdapter da = null;
                OracleCommand cmd = null;

                try
                {
                    Write("Upload Engine: Execution Started");
                    con = new OracleConnection(ConnectionString);
                    da = new OracleDataAdapter("SELECT column_name, data_type, data_length FROM USER_TAB_COLUMNS WHERE table_name = '" + TableName + "' AND COLUMN_NAME IN(" + "'" + FieldNames.ToUpper().Replace(",", "','") + "'" + ")", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    //OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    ////Below commented query due to order has been fetched based on B.field_order instead of A.Map_ID  as on 02-03-15 by Gopi
                    //Qry = " SELECT listagg(TBL_FIELD,',') within group (order by B.FIELD_ORDER) as elements FROM RECON_CONFIG_FILE_FIELD_MAP A INNER JOIN RECON_CONFIG_FILE_FIELD B ON  A.FILE_ID=B.FILE_ID AND A.FIELD_ID=B.UNIQUE_ID WHERE A.FIN_ID='" + sublst.FinId + "' AND ENTITY_ID='" + dt.Rows[0]["ENTITY_ID"].ToString() + "' AND A.FILE_ID='" + dt.Rows[0]["FILE_ID"].ToString() + "' AND A.RECORD_TYPE='D'";
                    ////Qry = " SELECT listagg(TBL_FIELD,',') within group (order by A.MAP_ID) as elements FROM RECON_CONFIG_FILE_FIELD_MAP A INNER JOIN RECON_CONFIG_FILE_FIELD B ON  A.FILE_ID=B.FILE_ID AND A.FIELD_ID=B.UNIQUE_ID WHERE A.FIN_ID='" + sublst.FinId + "' AND ENTITY_ID='" + dt.Rows[0]["ENTITY_ID"].ToString() + "' AND A.FILE_ID='" + dt.Rows[0]["FILE_ID"].ToString() + "' AND A.RECORD_TYPE='D'";
                    //TableFields = DAL.ReturnScalar(Qry, CommandType.Text);

                    ControlFileCreation(dt);
                    if (ErrorMsg == "")
                    {
                        OracleConnectionStringBuilder oracsb = new OracleConnectionStringBuilder(ConnectionString);
                        //Changed by Mr.Sasi
                        //   string loaderCmd = "sqlldr " + oracsb.UserID + "/" + oracsb.Password + "@" + HostString + " control=" + ControlFilePath + ControlFileName + " data=" + UploadFilePath + UploadFileName + " log=" + ErrorLogFilePath + ErrorLogFileName;
                        string loaderCmd = "sqlldr " + oracsb.UserID + "/" + oracsb.Password + "@" + '"' + oracsb.DataSource.Replace("=", "\\=".Trim()).ToString().Replace(" ", "") + '"' + " control=" + ControlFilePath + ControlFileName + " data=" + UploadFilePath + UploadFileName + " log=" + ErrorLogFilePath + ErrorLogFileName;
                        StreamWriter sw = File.CreateText(BatchFilePath + BatchFileName);
                        sw.WriteLine(loaderCmd);
                        sw.Close();
                        System.Diagnostics.Process p = new Process();
                        p.StartInfo.RedirectStandardOutput = false;
                        p.StartInfo.FileName = BatchFilePath + BatchFileName;
                        p.StartInfo.UseShellExecute = false;
                        p.StartInfo.WorkingDirectory = Environment.CurrentDirectory;
                        p.StartInfo.RedirectStandardError = true;
                        Write("Upload Engine: Start() Execution Started");
                        p.Start();
                        p.WaitForExit();
                        Write("Upload Engine: WaitForExit() Execution Ended");
                        p.Dispose();
                        cmd = new OracleCommand();

                        if (con.State == 0) con.Open();
                        cmd.Connection = con;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "SELECT NVL(COUNT(1),0) FROM " + TableName + " WHERE FILENAME='" + UploadFileName + "'";
                        cmd.CommandType = CommandType.Text;
                        UploadedRecordCount = Convert.ToInt64(cmd.ExecuteScalar());
                        Write("Uploaded Record Count : " + UploadedRecordCount);
                    }
                    Write("Upload Engine: Execution Completed");
                }
                catch (Exception Ex)
                {
                    Write("Upload Engine: Connection String :" + ConnectionString);
                    Write("Upload Engine: Table Name :" + TableName);
                    Write("Upload Engine: Field Name :" + FieldNames);
                    Write("Upload Engine: Upload Delimeter :" + UploadSeperator);
                    Write("Upload Engine: Upload File Path :" + UploadFilePath + UploadFileName);
                    Write("Upload Engine: Control File Path :" + ControlFilePath + ControlFileName);
                    Write("Upload Engine: Batch File Path :" + BatchFilePath + BatchFileName);
                    Write("Upload Engine: Error Log File Path :" + ErrorLogFilePath + ErrorLogFileName);
                    Write("Upload Engine: Exception :" + Ex.Message.ToString());
                }
                finally
                {
                    cmd.Dispose();
                    da.Dispose();
                    con.Dispose();
                    con.Close();
                }
            }

        }
        //Create Format File for SQL Server
        private void FormatFileCreation(DataTable dt)
        {
            StreamWriter swCtlFile = File.CreateText(ControlFilePath + ControlFileName);
            try
            {
                Write("Format File Creation Start");
                int RowCnt = dt.Rows.Count;
                if (RowCnt > 0)
                {
                    swCtlFile.WriteLine(BcpVersion);
                    swCtlFile.WriteLine(dt.Rows.Count);
                    int RowNo = 1;
                    string[] RawFields = FieldNames.Split(',');
                    foreach (string Fields in RawFields)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            if (Fields == dr["name"].ToString())
                            {
                                if (RowNo == RowCnt)
                                    swCtlFile.WriteLine(RowNo.ToString() + "\t" + "SQLCHAR" + "\t" + "0".ToString() + "\t" + (dr["Type"].ToString().Contains("date") ? "20" : dr["max_length"].ToString()) + "\t" + "\"\\r\\n\"".ToString() + "\t" + dr["column_id"].ToString() + "\t" + dr["name"].ToString() + "\t" + "\"\"");
                                else
                                    swCtlFile.WriteLine(RowNo.ToString() + "\t" + "SQLCHAR" + "\t" + "0".ToString() + "\t" + (dr["Type"].ToString().Contains("date") ? "20" : dr["max_length"].ToString()) + "\t" + "\"" + UploadSeperator + "\"" + "\t" + dr["column_id"].ToString() + "\t" + dr["name"].ToString() + "\t" + "\"\"");
                                RowNo++;
                            }
                        }
                    }
                    swCtlFile.Flush();
                    Write("Writing Format File Completes...");
                    swCtlFile.Close();
                    ErrorMsg = "";
                }
            }
            catch (Exception ex)
            {
                swCtlFile.Close();
                ErrorMsg = "Exception from Format File :" + ex;
            }

        }
        //Create Control File for Oracle Server
        private void ControlFileCreation(DataTable dt)
        {
            StreamWriter swCtlFile = File.CreateText(ControlFilePath + ControlFileName);
            try
            {
                Write("Control File Creation Start");
                int RowCnt = dt.Rows.Count;
                if (dt.Rows.Count > 0)
                {
                    swCtlFile.WriteLine("OPTIONS (ERRORS=100000, ROWS=10000)");
                    swCtlFile.WriteLine("LOAD DATA ");
                    swCtlFile.WriteLine("BADFILE " + "'" + ErrorLogFilePath + ErrorLogFileName + "'");
                    swCtlFile.WriteLine("APPEND");
                    swCtlFile.WriteLine("INTO TABLE " + TableName);
                    swCtlFile.WriteLine("(");
                    int rowNo = 1;
                    string DBFields = string.Empty;

                    foreach (DataRow dr in dt.Rows)
                    {
                        DBFields = DBFields + "," + dr["column_name"].ToString();
                    }
                    DBFields = DBFields.ToString().Substring(1);

                    string[] RawFields = FieldNames.Split(',');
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
                    Write("Writing Control File Completes...");
                    swCtlFile.WriteLine(")");
                    swCtlFile.Close();
                    ErrorMsg = "";
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
                swCtlFile.Close();
                ErrorMsg = "Exception from Control File";
            }

        }
        #endregion Methods



    }



    public class Email
    {
        public Email()
        {

        }
        public string SendEmail(string from, string to, string subject, string msg)
        {
            try
            {
                System.Net.Mail.MailMessage mm = new System.Net.Mail.MailMessage(from, to);
                mm.Subject = subject;

                AlternateView av1 = AlternateView.CreateAlternateViewFromString(msg, null, MediaTypeNames.Text.Html);

                mm.AlternateViews.Add(av1);
                mm.IsBodyHtml = true;

                SmtpClient sc = new SmtpClient("140.0.0.158");
                sc.Send(mm);
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }
    }

    public class List_Txn_Identifier
    {
        public string Keyword;
        public char Type;
        public bool IsReached;
    }

    public class List_PCIDSS
    {
        public string PCIFlag;
        public string PCIHashing;
        public char PCI_MASK_CHAR;
        public string PCI_EKEY;
    }

    public class List_ModuleID
    {
        public string ModuleID;
        public string ModuleName;
    }

    public class List_Txn_Fields
    {
        public int FieldId;
        public string RecordType;
        public int FieldOrder;
        public string FieldName;
        public string FieldFrom;
        public string FieldType;
        public string FieldLengthBy;
        public string FieldLength;
        public char FieldStartPosBy;
        public string FieldStartPos;
        public int LineNo;
        public string Keyword;
        public string KeywordPosition;
        public string FieldManip;
        public string DateFormat;
        public bool IsFieldReached;
        public bool IsKeyReached;
        public int MapId;
        public string FieldFunctions;
        public string FieldFunctionScript;
        public bool IsFieldFuncAvl;
        public bool IsFieldValidateAvl;
        public char FieldAvailability;
        public string Value;
        public string PCIFlag;
    }

    public class List_Txn_Fields_Validation
    {
        public int MapId;
        public string FunctionName;
        public string Param1;
        public string Param2;
        public string Param3;
        public string ValidateBy;
        public string ValidateValue;
        public string ValidateOperator;
        public string ValidateMsg;
    }

    public class List_Txn_Fields_Functions
    {
        public string FunctionName;
        public string Param1;
        public string Param2;
        public string Param3;
    }

    public class List_Files_Details
    {
        public List_Files_Details()
        {
            FileName = string.Empty;
            FinId = HttpContext.Current.Session["FinId"].ToString();
            EntityId = string.Empty;
            FileDate = string.Empty;
            ErrorMsg = string.Empty;
            IsValid = false;
            FileId = 0;
            OutFileName = string.Empty;
            TxnViewer = false;
        }
        public string FileName;
        public string FinId;
        public string EntityId;
        public string FileDate;
        public string ErrorMsg;
        public bool IsValid;
        public int FileId;
        public string OutFileName;
        public bool TxnViewer;
    }

    public class BL_Task_Reconcile : ActivityLog
    {
        clsMsgBoxConfigcs MsgConfig = new clsMsgBoxConfigcs();
        XmlDocument XMLDom = new XmlDocument();
        HttpSessionState Session;
        string Map_ID = string.Empty, Key_ID = string.Empty, Frm_To_Fld_Col = string.Empty, To_Frm_Fld_Val = string.Empty, To_Frm_Fld_Col = string.Empty, Frm_To_Fld_Val = string.Empty, Status = string.Empty, Sub_Frm_Tbl_TO_Tbl = string.Empty, Sub_To_Tbl_Frm_Tbl = string.Empty, Frm_Ent_Id = string.Empty, Frm_Ent_Nm = string.Empty, Frm_Ent_Type = string.Empty, Frm_Upl_Tbl = string.Empty, Frm_Rec_Tbl = string.Empty;
        string Frm_Pend_Tbl = string.Empty, Frm_Rev_Upl_Tbl = string.Empty, Frm_Rev_Match_Tbl = string.Empty, Frm_Key_Val = string.Empty, Frm_Wr_Clause = string.Empty, To_Ent_Id = string.Empty, To_Ent_Nm = string.Empty, To_Ent_Type = string.Empty, To_Upl_Tbl = string.Empty, To_Rec_Tbl = string.Empty, To_Pend_Tbl = string.Empty, To_Rev_Upl_Tbl = string.Empty, To_Rev_Match_Tbl = string.Empty, To_Key_Val = string.Empty, To_Wr_Clause = string.Empty, Lk_Tbl_Fld = string.Empty, Lk_Tbl_Fld_Val = string.Empty;
        string Tbl_Upl_Col = string.Empty, Tbl_Match_Col = string.Empty, Tbl_Pen_Col = string.Empty, Tbl_Rvsl_Col = string.Empty;
        string Def_Frm_Upl_Col = string.Empty, Def_To_Upl_Col = string.Empty, Def_Frm_Rec_Col = string.Empty, Def_To_Rec_Col = string.Empty, Def_Frm_Pend_Col = string.Empty, Def_To_Pend_Col = string.Empty, Def_Frm_Rev_Upl_Col = string.Empty, Def_Frm_Rev_Match_Col = string.Empty, Def_To_Rev_Upl_Col = string.Empty, Def_To_Rev_Match_Col = string.Empty;
        string Sub_Def_Frm_Upl_Col = string.Empty, Sub_Def_To_Upl_Col = string.Empty, Sub_Def_Frm_Rec_Col = string.Empty, Sub_Def_To_Rec_Col = string.Empty, Sub_Def_Frm_Pend_Col = string.Empty, Sub_Def_To_Pend_Col = string.Empty, Sub_Def_Frm_Rev_Upl_Col = string.Empty, Sub_Def_Frm_Rev_Match_Col = string.Empty, Sub_Def_To_Rev_Upl_Col = string.Empty, Sub_Def_To_Rev_Match_Col = string.Empty;
        string Sub_Frm_Lk_Tbl_Fld_Val = string.Empty, Sub_To_Lk_Tbl_Fld_Val = string.Empty, WhereKeyfield = string.Empty, FrmTablePadCols = string.Empty, ToTablePadCols = string.Empty;
        string[] Query = new string[10];
        string PageName = string.Empty;
        public BL_Task_Reconcile(HttpSessionState CurrentSession)
        {
            Session = CurrentSession;
        }
        public string Reconcilation(string RecPageName)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DAL.ExecuteDML("Proc_reconcile_engine", CommandType.Text);
            return "Success";
            /*
            DataTable dtMapEnt = new DataTable();

            SqlDAL SqlDAL;
            OracleDAL OraDAL;

            PageName = RecPageName.Trim();
            Query[0] = "SELECT * FROM RECON_CONFIG_ENTITY_MAP WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' ORDER BY MAP_ID";

            SqlDAL = new SqlDAL(HttpContext.Current.Session);
            SqlDAL.ReturnDataTable(Query[0], CommandType.Text, dtMapEnt);
            if (dtMapEnt.Rows.Count > 0)
            {
                foreach (DataRow drMapEnt in dtMapEnt.Rows)
                {
                    Query[1] = "SELECT  B.KEYFIELD_ID,A.ENTITY_NAME 'FROM_ENTITY_NAME',A.ENTITY_TYPE 'FROM_ENTITY_TYPE',A.ENTITY_UPLOAD_TBLNAME 'FROM_UPLOAD_TBL',A.ENTITY_RECONCILE_TBLNAME 'FROM_RECONCILE_TBL',A.ENTITY_PENDING_TBLNAME 'FROM_PENDING_TBL',A.ENTITY_REVERSAL_TBLNAME 'FROM_REVERSAL_TBL',B.FRM_KEYFIELD_VALUE,B.FRM_WHERE_CLAUSE,";
                    Query[1] = Query[1] + "C.ENTITY_NAME 'TO_ENTITY_NAME',C.ENTITY_TYPE 'TO_ENTITY_TYPE',C.ENTITY_UPLOAD_TBLNAME 'TO_UPLOAD_TBL',C.ENTITY_RECONCILE_TBLNAME 'TO_RECONCILE_TBL',C.ENTITY_PENDING_TBLNAME 'TO_PENDING_TBL',C.ENTITY_REVERSAL_TBLNAME 'TO_REVERSAL_TBL',B.TO_KEYFIELD_VALUE,B.TO_WHERE_CLAUSE,D.TBL_FLD 'LK_TBL_FLD',D.TBL_FLD_VAL 'LK_TBL_FLD_VAL'";
                    Query[1] = Query[1] + " FROM RECON_ENTITY A INNER JOIN RECON_KEYFIELD B ON A.ENTITY_ID='" + drMapEnt["FROM_ENTITY"].ToString().Trim() + "' AND B.MAP_ID='" + drMapEnt["MAP_ID"].ToString().Trim() + "' AND A.FIN_ID=B.FIN_ID INNER JOIN RECON_ENTITY C ON A.FIN_ID=C.FIN_ID AND C.ENTITY_ID='" + drMapEnt["TO_ENTITY"].ToString().Trim() + "'";
                    Query[1] = Query[1] + " LEFT OUTER JOIN RECON_LOOKUP_PROCESS_FIELDS D ON A.FIN_ID=D.FIN_ID AND B.FIN_ID=D.FIN_ID WHERE A.FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND D.FLD_STATUS='E'";
                    DataTable dtKeyMap = new DataTable();

                    SqlDAL = new SqlDAL(HttpContext.Current.Session);
                    SqlDAL.ReturnDataTable(Query[1], CommandType.Text, dtKeyMap);
                    if (dtKeyMap.Rows.Count > 0)
                    {
                        string[] KeyVal = new string[21];
                        foreach (DataRow drKeyMap in dtKeyMap.Rows)
                        {
                            ClearValues();
                            Map_ID = drMapEnt["MAP_ID"].ToString().Trim();
                            Key_ID = drKeyMap["KEYFIELD_ID"].ToString().Trim();
                            Status = drMapEnt["STATUS_FIELD"].ToString().Trim();
                            Frm_To_Fld_Col = drMapEnt["FROM_TO_FLD_COL"].ToString().Trim();
                            To_Frm_Fld_Val = drMapEnt["TO_FROM_FLD_VAL"].ToString().Trim();
                            To_Frm_Fld_Col = drMapEnt["TO_FROM_FLD_COL"].ToString().Trim();
                            Frm_To_Fld_Val = drMapEnt["FROM_TO_FLD_VAL"].ToString().Trim();
                            Frm_Ent_Id = drMapEnt["FROM_ENTITY"].ToString().Trim();
                            Frm_Ent_Nm = drKeyMap["FROM_ENTITY_NAME"].ToString().Trim();
                            To_Ent_Id = drMapEnt["TO_ENTITY"].ToString().Trim();
                            To_Ent_Nm = drKeyMap["TO_ENTITY_NAME"].ToString().Trim();
                            Frm_Ent_Type = drKeyMap["FROM_ENTITY_TYPE"].ToString().Trim();
                            To_Ent_Type = drKeyMap["TO_ENTITY_TYPE"].ToString().Trim();
                            Frm_Upl_Tbl = drKeyMap["FROM_UPLOAD_TBL"].ToString().Trim();
                            To_Upl_Tbl = drKeyMap["TO_UPLOAD_TBL"].ToString().Trim();
                            Frm_Rec_Tbl = drKeyMap["FROM_RECONCILE_TBL"].ToString().Trim();
                            To_Rec_Tbl = drKeyMap["TO_RECONCILE_TBL"].ToString().Trim();
                            Frm_Pend_Tbl = drKeyMap["FROM_PENDING_TBL"].ToString().Trim();
                            To_Pend_Tbl = drKeyMap["TO_PENDING_TBL"].ToString().Trim();
                            Frm_Rev_Upl_Tbl = drKeyMap["FROM_REVERSAL_TBL"].ToString().Trim();
                            To_Rev_Upl_Tbl = drKeyMap["TO_REVERSAL_TBL"].ToString().Trim();
                            Frm_Key_Val = drKeyMap["FRM_KEYFIELD_VALUE"].ToString().Trim();
                            To_Key_Val = drKeyMap["TO_KEYFIELD_VALUE"].ToString().Trim();
                            Frm_Wr_Clause = drKeyMap["FRM_WHERE_CLAUSE"].ToString().Trim();
                            To_Wr_Clause = drKeyMap["TO_WHERE_CLAUSE"].ToString().Trim();
                            To_Key_Val = drKeyMap["TO_KEYFIELD_VALUE"].ToString().Trim();
                            Lk_Tbl_Fld = drKeyMap["LK_TBL_FLD"].ToString().Trim();
                            Lk_Tbl_Fld_Val = drKeyMap["LK_TBL_FLD_VAL"].ToString().Trim();
                            FromEntToEnt();
                        }
                    }
                    else
                    {
                        Session["ReconMsg"] = drMapEnt["FROM_ENTITY"].ToString().Trim() + "And" + drMapEnt["TO_ENTITY"].ToString().Trim() + "is not Configured...!";
                    }
                }
            }
            else
            {
                AddReconMsg("Entity Map for Reconcile is not Configured...!", "#CC0000", "H4");
                dtMapEnt.Dispose();
            }
            dtMapEnt.Dispose();
            return "Success";*/
        }
        private void FromEntToEnt()
        {
            Write("BL_Task_Reconcile:-" + "FromEntToEnt() Start with From Entity:- " + Frm_Ent_Nm.Trim() + " To Entity :-" + To_Ent_Nm.Trim() + "...!");

            AddReconMsg("Reconciliation for From Entity (" + Frm_Ent_Nm + ") & To Entity (" + To_Ent_Nm + ") Started :-Time - " + " " + DateTime.Now.ToString("dd-MMM-yy hh:mm:ss"), "#266A2E", "H3");
            string ColPresent = GetReconTblCol();

            if (ColPresent == "SUCCESS")
            //if ((Def_Frm_Upl_Col != "") && (Def_To_Upl_Col != "") && (Def_Frm_Rec_Col != "") && (Def_To_Rec_Col != "") && (Def_Frm_Pend_Col != "") && (Def_To_Pend_Col != ""))
            {
                Sub_Frm_Lk_Tbl_Fld_Val = Lk_Tbl_Fld_Val.Replace("$", "A").Replace("Frm_Ent_Id", "'" + Frm_Ent_Id + "'").Replace("To_Ent_Id", "'" + To_Ent_Id + "'").Replace("Map_ID", "'" + Map_ID + "'").Replace("Key_ID", "'" + Key_ID + "'");

                Sub_To_Lk_Tbl_Fld_Val = Lk_Tbl_Fld_Val.Replace("$", "B").Replace("Frm_Ent_Id", "'" + Frm_Ent_Id + "'").Replace("To_Ent_Id", "'" + To_Ent_Id + "'").Replace("Map_ID", "'" + Map_ID + "'").Replace("Key_ID", "'" + Key_ID + "'");

                Sub_Def_Frm_Upl_Col = "A." + Def_Frm_Upl_Col.Replace("," + Status, "").Replace(",", ",A.");
                Sub_Def_To_Upl_Col = "B." + Def_To_Upl_Col.Replace("," + Status, "").Replace(",", ",B.");

                Sub_Def_Frm_Rec_Col = "A." + Def_Frm_Rec_Col.Replace("," + Status, "").Replace(",", ",A.");
                Sub_Def_To_Rec_Col = "B." + Def_To_Rec_Col.Replace("," + Status, "").Replace(",", ",B.");

                Sub_Def_Frm_Pend_Col = "A." + Def_Frm_Pend_Col.Replace("," + Status, "").Replace(",", ",A.");
                Sub_Def_To_Pend_Col = "B." + Def_To_Pend_Col.Replace("," + Status, "").Replace(",", ",B.");

                //if ((Def_Frm_Rev_Upl_Col != "") && (Def_To_Rev_Upl_Col != "") && (Def_Frm_Rev_Match_Col != "") && (Def_To_Rev_Match_Col != ""))
                //{
                //    Sub_Def_Frm_Rev_Upl_Col = "A." + Def_Frm_Rev_Upl_Col.Replace("," + Status, "").Replace(",", ",A.");
                //    Sub_Def_To_Rev_Upl_Col = "B." + Def_To_Rev_Upl_Col.Replace("," + Status, "").Replace(",", ",B.");

                //    Sub_Def_Frm_Rev_Match_Col = "A." + Def_Frm_Rev_Match_Col.Replace("," + Status, "").Replace(",", ",A.");
                //    Sub_Def_To_Rev_Match_Col = "B." + Def_To_Rev_Match_Col.Replace("," + Status, "").Replace(",", ",B.");
                //}


                string[] Frm_Key_Val_Split = Frm_Key_Val.Replace("$", "A").Split(new string[] { "||" }, StringSplitOptions.None);
                string[] To_Key_Val_Split = To_Key_Val.Replace("$", "B").Split(new string[] { "||" }, StringSplitOptions.None);
                WhereKeyfield = " " + Frm_Key_Val_Split[0] + " = " + To_Key_Val_Split[0];
                for (int i = 1; i < Frm_Key_Val_Split.Length; i++)
                    WhereKeyfield = WhereKeyfield + " AND " + Frm_Key_Val_Split[i] + " = " + To_Key_Val_Split[i];

                if (Frm_Wr_Clause != "")
                {
                    string[] Frm_Wr_Clause_Split = Frm_Wr_Clause.Replace("$", "A").Split(new string[] { "||" }, StringSplitOptions.None);
                    for (int i = 0; i < Frm_Wr_Clause_Split.Length; i++)
                        WhereKeyfield = WhereKeyfield + " AND " + Frm_Wr_Clause_Split[i].ToString();
                }
                if (To_Wr_Clause != "")
                {
                    string[] To_Wr_Clause_Split = To_Wr_Clause.Replace("$", "B").Split(new string[] { "||" }, StringSplitOptions.None);
                    for (int i = 0; i < To_Wr_Clause_Split.Length; i++)
                        WhereKeyfield = WhereKeyfield + " AND " + To_Wr_Clause_Split[i].ToString();
                }

                string ExceptIdCol = string.Empty;
                string ReconQuery = string.Empty;
                string[] RecQuery = new string[16], RecMsg = new string[16];
                //----------UPLOAD VS UPLOAD-----------

                //------MOVE MATCH RECORD TO FROM_MATCHED TABLE------------
                ReconQuery = FormQuery(Frm_Rec_Tbl, Def_Frm_Rec_Col, Sub_Def_Frm_Rec_Col, true, false);
                RecMsg[0] = "Total Count of Matched Records Move From [ From Upload ] & [ To Upload ] Table To [ From Matched ] Table : - ";
                RecQuery[0] = "INSERT INTO " + Frm_Rec_Tbl + ReconQuery + " FROM " + Frm_Upl_Tbl + " A ," + To_Upl_Tbl + " B WHERE " + WhereKeyfield;

                //-------MOVE MATCH RECORD TO TO_MATCHED TABLE----------
                ReconQuery = string.Empty;
                ReconQuery = FormQuery(To_Rec_Tbl, Def_To_Rec_Col, Sub_Def_To_Rec_Col, false, true);
                RecMsg[1] = "Total Count of Matched Records Move From [ From Matched ] & [ To Upload ] Table To [ To Matched ] Table : - ";
                RecQuery[1] = "INSERT INTO " + To_Rec_Tbl + ReconQuery + " FROM " + Frm_Rec_Tbl + " A ," + To_Upl_Tbl + " B WHERE " + WhereKeyfield;

                //-------DELETE MATCHED RECORDS FROM FROM_UPLOAD TABLE----------
                RecMsg[2] = "Total Count of Matched Records Delete From [ From Upload ] Table : - ";
                RecQuery[2] = "DELETE FROM " + Frm_Upl_Tbl + " WHERE TRANSACTION_ID IN (SELECT A.TRANSACTION_ID FROM " + Frm_Upl_Tbl + " A," + To_Upl_Tbl + " B WHERE " + WhereKeyfield + ")";

                //-------DELETE MATCHED RECORDS FROM TO_UPLOAD TABLE----------
                RecMsg[3] = "Total Count of Matched Records Delete From [ To Upload ] Table : - ";
                RecQuery[3] = "DELETE FROM " + To_Upl_Tbl + " WHERE TRANSACTION_ID IN (SELECT B.TRANSACTION_ID FROM " + Frm_Rec_Tbl + " A," + To_Upl_Tbl + " B WHERE " + WhereKeyfield + ")";

                //----MOVE NOT MATCHED RECORDS TO FROM_PENDING TABLE
                RecMsg[4] = "Total Count of Unmatched Records Move From [ From Upload ] To  [ From Pending ] Table : - ";
                SqlDAL SqlIdCol = new SqlDAL(Session);
                ExceptIdCol = SqlIdCol.ReturnScalar("SELECT DBO.GETTABLEFIELDS('" + Frm_Pend_Tbl + "','" + Frm_Upl_Tbl + "')", CommandType.Text);
                RecQuery[4] = "INSERT INTO " + Frm_Pend_Tbl + "(" + ExceptIdCol + ") SELECT " + ExceptIdCol + " FROM " + Frm_Upl_Tbl;

                //----MOVE NOT MATCHED RECORDS TO TO_PENDING TABLE
                RecMsg[5] = "Total Count of Unmatched Records Move From [ To Upload ] To  [ To Pending ] Table : - ";
                ExceptIdCol = string.Empty;
                ExceptIdCol = SqlIdCol.ReturnScalar("SELECT DBO.GETTABLEFIELDS('" + To_Pend_Tbl + "','" + To_Upl_Tbl + "')", CommandType.Text);
                RecQuery[5] = "INSERT INTO " + To_Pend_Tbl + "(" + ExceptIdCol + ") SELECT " + ExceptIdCol + " FROM " + To_Upl_Tbl;

                //----DELETE NOT MATCHED RECORDS FROM FROM_UPLOAD TABLE----------
                RecMsg[6] = "Total Count of Deleted Records From [ From Upload ] Table : - ";
                RecQuery[6] = "DELETE FROM " + Frm_Upl_Tbl;

                //----DELETE NOT MATCHED RECORDS FROM TO_UPLOAD TABLE----------
                RecMsg[7] = "Total Count of Deleted Records From [ To Upload ] Table : - ";
                RecQuery[7] = "DELETE FROM " + To_Upl_Tbl;

                //************************************


                //-----------PENDING VS PENDING------

                //------MOVE MATCH RECORD TO FROM_MATCHED TABLE------------
                ReconQuery = FormQuery(Frm_Rec_Tbl, Def_Frm_Rec_Col, Sub_Def_Frm_Rec_Col, true, false);
                RecMsg[8] = "Total Count of Matched Records Move From [ From Pending ] & [ To Pending ] Table To [ From Matched ] Table : - ";
                RecQuery[8] = "INSERT INTO " + Frm_Rec_Tbl + ReconQuery + " FROM " + Frm_Pend_Tbl + " A ," + To_Pend_Tbl + " B WHERE " + WhereKeyfield;

                //-------MOVE MATCH RECORD TO TO_MATCHED TABLE----------
                ReconQuery = string.Empty;
                ReconQuery = FormQuery(To_Rec_Tbl, Def_To_Rec_Col, Sub_Def_To_Rec_Col, false, true);
                RecMsg[9] = "Total Count of Matched Records Move From [ From Matched ] & [ To Pending ] Table To [ To Matched ] Table : - ";
                RecQuery[9] = "INSERT INTO " + To_Rec_Tbl + ReconQuery + " FROM " + Frm_Rec_Tbl + " A ," + To_Pend_Tbl + " B WHERE " + WhereKeyfield;

                //-------DELETE MATCHED RECORDS FROM FROM_UPLOAD TABLE----------
                RecMsg[10] = "Total Count of Matched Records Delete From [ From Pending ] Table : - ";
                RecQuery[10] = "DELETE FROM " + Frm_Pend_Tbl + " WHERE TRANSACTION_ID IN (SELECT A.TRANSACTION_ID FROM " + Frm_Pend_Tbl + " A," + To_Pend_Tbl + " B WHERE " + WhereKeyfield + ")";

                //-------DELETE MATCHED RECORDS FROM TO_UPLOAD TABLE----------
                RecMsg[11] = "Total Count of Matched Records Delete From [ To Pending ] Table : - ";
                RecQuery[11] = "DELETE FROM " + To_Pend_Tbl + " WHERE TRANSACTION_ID IN (SELECT B.TRANSACTION_ID FROM " + Frm_Rec_Tbl + " A," + To_Pend_Tbl + " B WHERE " + WhereKeyfield + ")";

                //************************************

                //-----------PENDING VS MATCHED------

                //------MOVE MATCH RECORD TO FROM_MATCHED TABLE------------
                ReconQuery = FormQuery(Frm_Rec_Tbl, Def_Frm_Rec_Col, Sub_Def_Frm_Rec_Col, true, false);
                RecMsg[12] = "Total Count of Matched Records Move From [ From Pending ] & [ To Matched ] Table To [ From Matched ] Table : - ";
                RecQuery[12] = "INSERT INTO " + Frm_Rec_Tbl + ReconQuery + " FROM " + Frm_Pend_Tbl + " A ," + To_Rec_Tbl + " B WHERE " + WhereKeyfield;

                //-------DELETE MATCHED RECORDS FROM FROM_UPLOAD TABLE----------
                RecMsg[13] = "Total Count of Matched Records Delete From [ From Pending ] Table : - ";
                RecQuery[13] = "DELETE FROM " + Frm_Pend_Tbl + " WHERE TRANSACTION_ID IN (SELECT A.TRANSACTION_ID FROM " + Frm_Pend_Tbl + " A," + To_Rec_Tbl + " B WHERE " + WhereKeyfield + ")";


                //************************************
                //-------UPDATE STATUS FIELD OF FROM_MATCHED TABLE----------
                RecMsg[14] = "Total Count of Status Updated Records to [ From Matched ] Table : - ";
                RecQuery[14] = "UPDATE " + Frm_Rec_Tbl + " SET " + Status + " = 'M' WHERE SEQNO IN (SELECT SEQNO FROM " + To_Rec_Tbl + ")";

                //-------UPDATE STATUS FIELD OF TO_MATCHED TABLE----------
                RecMsg[15] = "Total Count of Status Updated Records to [ To Matched ] Table : - ";
                RecQuery[15] = "UPDATE " + To_Rec_Tbl + " SET " + Status + " = 'M' WHERE SEQNO IN (SELECT SEQNO FROM " + Frm_Rec_Tbl + ")";
                //************************************



                ////----------REVERSAL PENDING VS REVERSAL PENDING-----------

                ////------MOVE MATCH RECORD TO FROM_MATCHED TABLE------------
                //ReconQuery = FormQuery(Frm_Rev_Match_Tbl, Def_Frm_Rev_Match_Col, Sub_Def_Frm_Rev_Match_Col, true, false);
                //RecMsg[16] = "Total Count of Reversal Matched Records Move From [ From Reversal Pending ] & [ To Reversal Pending ] Table To [ From Reversal Matched ] Table : - ";
                //RecQuery[16] = "INSERT INTO " + Frm_Rev_Match_Tbl + ReconQuery + " FROM " + Frm_Rev_Upl_Tbl + " A ," + To_Rev_Upl_Tbl + " B WHERE " + WhereKeyfield;

                ////-------MOVE MATCH RECORD TO TO_MATCHED TABLE----------
                //ReconQuery = string.Empty;
                //ReconQuery = FormQuery(To_Rev_Match_Tbl, Def_To_Rev_Match_Col, Sub_Def_To_Rev_Match_Col, false, true);
                //RecMsg[17] = "Total Count of Matched Records Move From [ From Reversal Matched ] & [ To Reversal Pending ] Table To [ To Reversal Matched ] Table : - ";
                //RecQuery[17] = "INSERT INTO " + To_Rev_Match_Tbl + ReconQuery + " FROM " + Frm_Rev_Match_Tbl + " A ," + To_Rev_Upl_Tbl + " B WHERE " + WhereKeyfield;

                ////-------DELETE MATCHED RECORDS FROM FROM_REVERSAL_UPLOAD TABLE----------
                //RecMsg[18] = "Total Count of Matched Records Delete From [ From Reversal Pending ] Table : - ";
                //RecQuery[18] = "DELETE FROM " + Frm_Rev_Match_Tbl + " WHERE TRANSACTION_ID IN (SELECT A.TRANSACTION_ID FROM " + Frm_Upl_Tbl + " A," + To_Upl_Tbl + " B WHERE " + WhereKeyfield + ")";

                ////-------DELETE MATCHED RECORDS FROM TO_REVERSAL_UPLOAD TABLE----------
                //RecMsg[19] = "Total Count of Matched Records Delete From [ To Reversal Pending ] Table : - ";
                //RecQuery[19] = "DELETE FROM " + To_Rev_Match_Tbl + " WHERE TRANSACTION_ID IN (SELECT B.TRANSACTION_ID FROM " + Frm_Rec_Tbl + " A," + To_Upl_Tbl + " B WHERE " + WhereKeyfield + ")";


                ////************************************
                ////-------UPDATE STATUS FIELD OF FROM_REVERSAL_MATCHED TABLE----------
                //RecMsg[20] = "Total Count of Status Updated Records to [ From Reversal Matched ] Table : - ";
                //RecQuery[20] = "UPDATE " + Frm_Rev_Match_Tbl + " SET " + Status + " = 'M' WHERE SEQNO IN (SELECT SEQNO FROM " + To_Rec_Tbl + ")";

                ////-------UPDATE STATUS FIELD OF TO_REVERSAL_MATCHED TABLE----------
                //RecMsg[21] = "Total Count of Status Updated Records to [ To Reversal Matched ] Table : - ";
                //RecQuery[21] = "UPDATE " + To_Rev_Match_Tbl + " SET " + Status + " = 'M' WHERE SEQNO IN (SELECT SEQNO FROM " + Frm_Rec_Tbl + ")";
                ////************************************

                //************************************
                SqlDAL SqlQuery = new SqlDAL(Session);
                try
                {
                    SqlQuery.BeginTransaction();

                    for (int i = 0; i < RecQuery.Length; i++)
                    {
                        Write("PageName--> [ Query ]" + RecQuery[i]);
                        int RecCount = SqlQuery.ExecuteDML(RecQuery[i], CommandType.Text);
                        Write("PageName--> " + RecMsg[i] + RecCount);
                        AddReconMsg(RecMsg[i] + RecCount, "#C21B81", "H4");
                    }
                    SqlQuery.CommitTransaction();
                }
                catch (Exception ex)
                {
                    SqlQuery.RollbackTransaction();
                    Session["ReconMsg"] = "Failure";
                    Write("Exception in Reconciliation Page:-" + ex.Message + "...!");
                }
                finally
                {
                    if (Session["ConnectionObj"] != null)
                    {
                        SqlConnection con = (SqlConnection)Session["ConnectionObj"];
                        if (con.State == 0)
                            con.Open();
                        else
                            con.Close();
                    }
                }
            }
            else
            {
                Session["ReconMsg"] = "Failure";
            }

            AddReconMsg("Reconciliation for From Entity (" + Frm_Ent_Nm + ") & To Entity (" + To_Ent_Nm + ") Completed :-Time - " + " " + DateTime.Now.ToString("dd-MMM-yy hh:mm:ss"), "#266A2E", "H3");

            Write("BL_Task_Reconcile:-" + "FromEntToEnt() Completed for From Entity (" + Frm_Ent_Nm + ") & To Entity (" + To_Ent_Nm + ") Completed :-Time - " + " " + DateTime.Now.ToString("dd-MMM-yy hh:mm:ss"));
        }
        private string GetReconTblCol()
        {
            Write(PageName + ":- ReconTblCol() Start...");

            AddReconMsg("Getting Table Columns for Reconcile", "#CC0000", "H4");

            Def_Frm_Upl_Col = GetTableCol(Frm_Upl_Tbl, PageName); Def_To_Upl_Col = GetTableCol(To_Upl_Tbl, PageName); Def_Frm_Rec_Col = GetTableCol(Frm_Rec_Tbl, PageName); Def_To_Rec_Col = GetTableCol(To_Rec_Tbl, PageName);
            Def_Frm_Pend_Col = GetTableCol(Frm_Pend_Tbl, PageName); Def_To_Pend_Col = GetTableCol(To_Pend_Tbl, PageName);

            if (Def_Frm_Upl_Col == "")
            {
                Write(PageName + ":- ReconTblCol() returns No Columns Found in " + Frm_Upl_Tbl.Trim());
                AddReconMsg("No Columns Found in " + Frm_Upl_Tbl.Trim(), "#CC0000", "H4");
                return "No Columns";
            }
            if (Def_To_Upl_Col == "")
            {
                Write(PageName + ":- ReconTblCol() returns No Columns Found in " + To_Upl_Tbl.Trim());
                AddReconMsg("No Columns Found in " + To_Upl_Tbl.Trim(), "#CC0000", "H4");
                return "No Columns";
            }
            if (Def_Frm_Rec_Col == "")
            {
                Write(PageName + ":- ReconTblCol() returns No Columns Found in " + Frm_Rec_Tbl.Trim());
                AddReconMsg("No Columns Found in " + Frm_Rec_Tbl.Trim(), "#CC0000", "H4");
                return "No Columns";
            }
            if (Def_To_Rec_Col == "")
            {
                Write(PageName + ":- ReconTblCol() returns No Columns Found in " + To_Rec_Tbl.Trim());
                AddReconMsg("No Columns Found in " + To_Rec_Tbl.Trim(), "#CC0000", "H4");
                return "No Columns";
            }
            if (Def_Frm_Pend_Col == "")
            {
                Write(PageName + ":- ReconTblCol() returns No Columns Found in " + Frm_Pend_Tbl.Trim());
                AddReconMsg("No Columns Found in " + Frm_Pend_Tbl.Trim(), "#CC0000", "H4");
                return "No Columns";
            }
            if (Def_To_Pend_Col == "")
            {
                Write(PageName + ":- ReconTblCol() returns No Columns Found in " + To_Pend_Tbl.Trim());
                AddReconMsg("No Columns Found in " + To_Pend_Tbl.Trim(), "#CC0000", "H4");
                return "No Columns";
            }

            if ((Frm_Rev_Upl_Tbl != "") && (To_Rev_Upl_Tbl != ""))
            {
                Def_Frm_Rev_Upl_Col = GetTableCol(Frm_Rev_Upl_Tbl, PageName); Def_To_Rev_Upl_Col = GetTableCol(To_Rev_Upl_Tbl, PageName);
                Frm_Rev_Match_Tbl = Frm_Rev_Upl_Tbl.ToUpper().Replace("PENDING", "MATCHED"); To_Rev_Match_Tbl = To_Rev_Upl_Tbl.ToUpper().Replace("PENDING", "MATCHED");
                Def_Frm_Rev_Match_Col = GetTableCol(Frm_Rev_Match_Tbl, PageName); Def_To_Rev_Match_Col = GetTableCol(To_Rev_Match_Tbl, PageName);
                if (Def_Frm_Rev_Upl_Col == "")
                {
                    Write(PageName + ":- ReconTblCol() returns No Columns Found in " + Frm_Rev_Upl_Tbl.Trim());
                    AddReconMsg("No Columns Found in " + Frm_Rev_Upl_Tbl.Trim(), "#CC0000", "H4");
                    return "No Columns";
                }
                if (Def_To_Rev_Upl_Col == "")
                {
                    Write(PageName + ":- ReconTblCol() returns No Columns Found in " + To_Rev_Upl_Tbl.Trim());
                    AddReconMsg("No Columns Found in " + To_Rev_Upl_Tbl.Trim(), "#CC0000", "H4");
                    return "No Columns";
                }
                if (Def_Frm_Rev_Match_Col == "")
                {
                    Write(PageName + ":- ReconTblCol() returns No Columns Found in " + Frm_Rev_Match_Tbl.Trim());
                    AddReconMsg("No Columns Found in " + Frm_Rev_Match_Tbl.Trim(), "#CC0000", "H4");
                    return "No Columns";
                }
                if (Def_To_Rev_Match_Col == "")
                {
                    Write(PageName + ":- ReconTblCol() returns No Columns Found in " + To_Rev_Match_Tbl.Trim());
                    AddReconMsg("No Columns Found in " + To_Rev_Match_Tbl.Trim(), "#CC0000", "H4");
                    return "No Columns";
                }
            }

            if ((Frm_To_Fld_Col != "") && (To_Frm_Fld_Val != "") && (To_Frm_Fld_Col != "") && (Frm_To_Fld_Val != ""))
            {
                Def_Frm_Upl_Col = ExceptTableColums(Def_Frm_Upl_Col, Frm_To_Fld_Col);
                Def_To_Upl_Col = ExceptTableColums(Def_To_Upl_Col, To_Frm_Fld_Col);
                Def_Frm_Rec_Col = ExceptTableColums(Def_Frm_Rec_Col, Frm_To_Fld_Col);
                Def_To_Rec_Col = ExceptTableColums(Def_To_Rec_Col, To_Frm_Fld_Col);
                Def_Frm_Pend_Col = ExceptTableColums(Def_Frm_Pend_Col, Frm_To_Fld_Col);
                Def_To_Pend_Col = ExceptTableColums(Def_To_Pend_Col, To_Frm_Fld_Col);
                if ((Frm_Rev_Upl_Tbl != "") && (To_Rev_Upl_Tbl != ""))
                {
                    Def_Frm_Rev_Upl_Col = ExceptTableColums(Def_Frm_Rev_Upl_Col, Frm_To_Fld_Col);
                    Def_To_Rev_Upl_Col = ExceptTableColums(Def_To_Rev_Upl_Col, To_Frm_Fld_Col);
                    Def_Frm_Rev_Match_Col = ExceptTableColums(Def_Frm_Rev_Match_Col, Frm_To_Fld_Col);
                    Def_To_Rev_Match_Col = ExceptTableColums(Def_To_Rev_Match_Col, To_Frm_Fld_Col);
                }
            }
            else
            {
                Def_Frm_Upl_Col = ExceptTableColums(Def_Frm_Upl_Col);
                Def_To_Upl_Col = ExceptTableColums(Def_To_Upl_Col);
                Def_Frm_Rec_Col = ExceptTableColums(Def_Frm_Rec_Col);
                Def_To_Rec_Col = ExceptTableColums(Def_To_Rec_Col);
                Def_Frm_Pend_Col = ExceptTableColums(Def_Frm_Pend_Col);
                Def_To_Pend_Col = ExceptTableColums(Def_To_Pend_Col);
                if ((Frm_Rev_Upl_Tbl != "") && (To_Rev_Upl_Tbl != ""))
                {
                    Def_Frm_Rev_Upl_Col = ExceptTableColums(Def_Frm_Rev_Upl_Col);
                    Def_To_Rev_Upl_Col = ExceptTableColums(Def_To_Rev_Upl_Col);
                    Def_Frm_Rev_Match_Col = ExceptTableColums(Def_Frm_Rev_Match_Col);
                    Def_To_Rev_Match_Col = ExceptTableColums(Def_To_Rev_Match_Col);
                }
            }
            return "SUCCESS";
        }
        private string ExceptTableColums(string Main_Tbl_Col)
        {
            Write(PageName + ":- ExceptTableColums() Start...");
            string Lk_Tbl_Wth_Status = Lk_Tbl_Fld + "," + Status;
            string[] Lk_Tbl_Fld_Spilt = Lk_Tbl_Wth_Status.Split(new char[] { ',' });
            List<string> Def_Tbl_Col = Main_Tbl_Col.Split(new char[] { ',' }).ToList();
            var ColResult = (Def_Tbl_Col.Select(x => x.ToUpper())).Except(Lk_Tbl_Fld_Spilt.Select(y => y.ToUpper())).ToArray();
            string Def_Columns = string.Empty;
            foreach (string Srchval in ColResult)
                Def_Columns = Def_Columns + "," + Srchval;
            Write(PageName + ":- ExceptTableColums() End...");
            return Def_Columns = Def_Columns.Substring(1);
        }
        private string ExceptTableColums(string Main_Tbl_Col, string FldCol)
        {
            Write(PageName + ":- ExceptTableColums() Start...");
            string Lk_Tbl_Wth_Status = Lk_Tbl_Fld + "," + Status + "," + FldCol;
            string[] Lk_Tbl_Fld_Spilt = Lk_Tbl_Wth_Status.Split(new char[] { ',' });
            List<string> Def_Tbl_Col = Main_Tbl_Col.Split(new char[] { ',' }).ToList();
            var ColResult = (Def_Tbl_Col.Select(x => x.ToUpper())).Except(Lk_Tbl_Fld_Spilt.Select(y => y.ToUpper())).ToArray();
            string Def_Columns = string.Empty;
            foreach (string Srchval in ColResult)
                Def_Columns = Def_Columns + "," + Srchval;

            if (FldCol != "")
                Def_Columns = Def_Columns + "," + FldCol;
            Write(PageName + ":- ExceptTableColums() End...");
            return Def_Columns = Def_Columns.Substring(1);
        }
        private string FormQuery(string TableName, string Def_Col, string Sub_Def_Col, bool Bl_Frm_Tbl_TO_Tbl, bool Bl_To_Tbl_Frm_Tbl)
        {
            string[] Formquery = new string[3];
            Formquery[1] = " (" + Lk_Tbl_Fld + "," + Status + "," + Def_Col + ") ";
            if (Bl_Frm_Tbl_TO_Tbl)
            {
                if (Frm_To_Fld_Col != "" && To_Frm_Fld_Val != "")
                {
                    string[] Frm_Fld = Frm_To_Fld_Col.Split(new char[] { ',' });
                    List<string> FormquerySplitval = Sub_Def_Col.Replace("A.", "").Split(new char[] { ',' }).ToList();
                    var DefResColVal = (FormquerySplitval.Select(x => x.ToUpper())).Except(Frm_Fld.Select(y => y.ToUpper())).ToArray();

                    string OrgColumnsVal = string.Empty;
                    foreach (string Srchval in DefResColVal)
                        OrgColumnsVal = OrgColumnsVal + "," + "A." + Srchval;

                    Sub_To_Tbl_Frm_Tbl = "B." + To_Frm_Fld_Val.Replace(",", ",B.");
                    Formquery[2] = "SELECT " + Sub_Frm_Lk_Tbl_Fld_Val + ",'M'," + OrgColumnsVal.Substring(1) + "," + Sub_To_Tbl_Frm_Tbl;
                }
                else
                    Formquery[2] = "SELECT " + Sub_Frm_Lk_Tbl_Fld_Val + ",'M'," + Sub_Def_Col;
            }
            else if (Bl_To_Tbl_Frm_Tbl)
            {
                if (To_Frm_Fld_Col != "" && Frm_To_Fld_Val != "")
                {
                    string[] To_Fld = To_Frm_Fld_Col.Split(new char[] { ',' });
                    List<string> FormquerySplitval = Sub_Def_Col.Replace("B.", "").Split(new char[] { ',' }).ToList();
                    var DefResColVal = (FormquerySplitval.Select(x => x.ToUpper())).Except(To_Fld.Select(y => y.ToUpper())).ToArray();

                    string OrgColumnsVal = string.Empty;
                    foreach (string Srchval in DefResColVal)
                        OrgColumnsVal = OrgColumnsVal + "," + "B." + Srchval;

                    Sub_Frm_Tbl_TO_Tbl = "A." + Frm_To_Fld_Val.Replace(",", ",A.");

                    Formquery[2] = "SELECT " + Sub_To_Lk_Tbl_Fld_Val + ",'M'," + OrgColumnsVal.Substring(1) + "," + Sub_Frm_Tbl_TO_Tbl;
                }
                else
                    Formquery[2] = "SELECT " + Sub_To_Lk_Tbl_Fld_Val + ",'M'," + Sub_Def_Col;
            }

            return Formquery[1] + " " + Formquery[2];
        }
        private void AddReconMsg(string Message, string TxtColor, string HeadSize)
        {
            Session["ReconMsg"] = "<font style='color: " + TxtColor + "; font-weight: bold; font-size: 11px; font-family: Verdana'><" + HeadSize + ">" + Message + "</" + HeadSize + "></font>";
            Thread.Sleep(1000);
        }
        private void ClearValues()
        {
            Map_ID = string.Empty; Key_ID = string.Empty;
            Query = new string[10];
            Frm_To_Fld_Col = string.Empty; To_Frm_Fld_Val = string.Empty; To_Frm_Fld_Col = string.Empty; Frm_To_Fld_Val = string.Empty; Status = string.Empty;
            Sub_Frm_Tbl_TO_Tbl = string.Empty; Sub_To_Tbl_Frm_Tbl = string.Empty;
            Frm_Ent_Nm = string.Empty; Frm_Ent_Type = string.Empty; Frm_Upl_Tbl = string.Empty;
            Frm_Rec_Tbl = string.Empty; Frm_Pend_Tbl = string.Empty; Frm_Rev_Upl_Tbl = string.Empty; Frm_Rev_Match_Tbl = string.Empty;
            Frm_Key_Val = string.Empty; Frm_Wr_Clause = string.Empty; To_Ent_Nm = string.Empty; To_Ent_Type = string.Empty;
            To_Upl_Tbl = string.Empty; To_Rec_Tbl = string.Empty; To_Pend_Tbl = string.Empty;
            To_Rev_Upl_Tbl = string.Empty; To_Rev_Match_Tbl = string.Empty; To_Key_Val = string.Empty; Frm_Wr_Clause = string.Empty; Lk_Tbl_Fld = string.Empty;
            Lk_Tbl_Fld_Val = string.Empty; Tbl_Upl_Col = string.Empty; Tbl_Match_Col = string.Empty;
            Tbl_Pen_Col = string.Empty; Tbl_Rvsl_Col = string.Empty; Def_Frm_Upl_Col = string.Empty;
            Def_To_Upl_Col = string.Empty; Def_Frm_Rec_Col = string.Empty; Def_To_Rec_Col = string.Empty;
            Def_Frm_Pend_Col = string.Empty; Def_To_Pend_Col = string.Empty; Def_Frm_Rev_Upl_Col = string.Empty; Def_Frm_Rev_Match_Col = string.Empty;
            Def_To_Rev_Upl_Col = string.Empty; Def_To_Rev_Match_Col = string.Empty; WhereKeyfield = string.Empty;
            Sub_Def_Frm_Upl_Col = string.Empty; Sub_Def_To_Upl_Col = string.Empty; Sub_Def_Frm_Rec_Col = string.Empty;
            Sub_Def_To_Rec_Col = string.Empty; Sub_Def_Frm_Pend_Col = string.Empty; Sub_Def_To_Pend_Col = string.Empty;
            Sub_Def_Frm_Rev_Upl_Col = string.Empty; Sub_Def_Frm_Rev_Match_Col = string.Empty; Sub_Def_To_Rev_Upl_Col = string.Empty; Sub_Def_To_Rev_Match_Col = string.Empty;
        }
    }

    sealed public class BL_Task_Manual_Reconcile : ActivityLog
    {
        #region Properties
        private string _TxnSearchFrmName;
        public string TxnSearchFrmName
        {
            get
            {
                return _TxnSearchFrmName;
            }
            set
            {
                _TxnSearchFrmName = value;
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

        private string _TxnFromTime;
        public string TxnFromTime
        {
            get
            {
                return _TxnFromTime;
            }
            set
            {
                _TxnFromTime = value;
            }
        }
        private string _TxnToTime;
        public string TxnToTime
        {
            get
            {
                return _TxnToTime;
            }
            set
            {
                _TxnToTime = value;
            }
        }
        private string _TxnType;
        public string TxnType
        {
            get
            {
                return _TxnType;
            }
            set
            {
                _TxnType = value;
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

        private string _AcqIss;
        public string AcqIss
        {
            get
            {
                return _AcqIss;
            }
            set
            {
                _AcqIss = value;
            }
        }
        private string _NetworkName;
        public string NetworkName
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
        private string _TxnNature;
        public string TxnNature
        {
            get
            {
                return _TxnNature;
            }
            set
            {
                _TxnNature = value;
            }
        }
        private string _TerminalId;
        public string TerminalId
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
        private string _Nos;
        public string Nos
        {
            get
            {
                return _Nos;
            }
            set
            {
                _Nos = value;
            }
        }
        private string _TxnPresentAbsent;
        public string TxnPresentAbsent
        {
            get
            {
                return _TxnPresentAbsent;
            }
            set
            {
                _TxnPresentAbsent = value;
            }
        }
        private string _TxnResponseCode;
        public string TxnResponseCode
        {
            get
            {
                return _TxnResponseCode;
            }
            set
            {
                _TxnResponseCode = value;
            }
        }
        private string _TxnSearchFrom;
        public string TxnSearchFrom
        {
            get
            {
                return _TxnSearchFrom;
            }
            set
            {
                _TxnSearchFrom = value;
            }
        }
        #endregion
        #region Constructor
        public BL_Task_Manual_Reconcile()
        {
            TxnFromDate = string.Empty;
            TxnToDate = string.Empty;
            RegisterFromDate = string.Empty;
            RegisterToDate = string.Empty;
            TxnFromTime = string.Empty;
            TxnToTime = string.Empty;
            CHN = string.Empty;
            Nos = string.Empty;
            AcqIss = string.Empty;
            NetworkName = string.Empty;
            TxnNature = string.Empty;
            TerminalId = string.Empty;
            TxnPresentAbsent = string.Empty;
            TxnResponseCode = string.Empty;

        }
        #endregion
        public void BindManualTxnType(DropDownList ddl)
        {
            ddl.Items.Clear();
            DataTable dt = new DataTable();
            string Query = "SELECT TYPE_ID,TYPE_NAME FROM RECON_LOOKUP_MANREC_TXNTYPE";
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
            ddl.DataTextField = "TYPE_NAME";
            ddl.DataValueField = "TYPE_ID";
            ddl.DataBind();
            ddl.Items.Insert(0, new ListItem("--Select--", "0"));
        }
        public void SetTxnViewerKeyToSession(string FinID)
        {

            string Query = "SELECT CASE WHEN ENTITY_TYPE='N' THEN 'MEMBER' ELSE ENTITY_NAME END AS TXN_VIEWER_FLAG FROM RECON_ENTITY where TXN_VIEWER_FLAG='Y' and fin_id='" + FinID + "'";
            if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                HttpContext.Current.Session["EJ_VIEWER_KEY"] = DAL.ReturnScalar(Query, CommandType.Text);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                HttpContext.Current.Session["EJ_VIEWER_KEY"] = DAL.ReturnScalar(Query, CommandType.Text);
            }

        }
        public void BindFilterNos(GridView gv)
        {

            DataTable dt = new DataTable();
            string Query = "SELECT FIELD_ID,FIELD_NAME FROM RECON_LOOKUP_MANREC_FILTER";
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
            gv.DataSource = dt;
            gv.DataBind();

        }
        public void BindTxnRootGrid(GridView gv, string PFinID, string FinID, int PageIndex, int PageSize, out int RecordCnt, string ManrecFlag)
        {

            DataTable dt = new DataTable();
            gv.DataSource = null;
            gv.DataBind();
            RecordCnt = 0;
            string Query = "Proc_ManualRecon_Filter";
            Write("PROCEDURE Called : Proc_ManualRecon_Filter");
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    OracleParameter[] param = new OracleParameter[23];
                    param[0] = new OracleParameter("P_TXNFROMDATE", TxnFromDate);
                    Write("P_TXNFROMDATE : " + TxnFromDate);
                    param[1] = new OracleParameter("P_TXNTODATE", TxnToDate);
                    Write("P_TXNTODATE : " + TxnToDate);
                    param[2] = new OracleParameter("P_REGISTERFROMDATE", RegisterFromDate);
                    Write("P_REGISTERFROMDATE : " + RegisterFromDate);
                    param[3] = new OracleParameter("P_REGISTERTODATE", RegisterToDate);
                    Write("P_REGISTERTODATE : " + RegisterToDate);
                    param[4] = new OracleParameter("P_TXNSTARTTIME", TxnFromTime);
                    Write("P_TXNSTARTTIME : " + TxnFromTime);
                    param[5] = new OracleParameter("P_TXNENDTIME", TxnToTime);
                    Write("P_TXNENDTIME : " + TxnToTime);
                    param[6] = new OracleParameter("P_CHN", CHN);
                    Write("P_CHN : " + CHN);
                    param[7] = new OracleParameter("P_NOS", Nos);
                    Write("P_NOS : " + Nos);
                    param[8] = new OracleParameter("P_ACQISS", AcqIss);
                    Write("P_ACQISS : " + AcqIss);
                    param[9] = new OracleParameter("P_NETWORKNAME", NetworkName);
                    Write("P_NETWORKNAME : " + NetworkName);
                    param[10] = new OracleParameter("P_TXNNATURE", TxnNature);
                    Write("P_TXNNATURE : " + TxnNature);
                    param[11] = new OracleParameter("P_TERMINALID", TerminalId);
                    Write("P_TERMINALID : " + TerminalId);
                    param[12] = new OracleParameter("P_TXNPRESENT", TxnPresentAbsent);
                    Write("P_TXNPRESENT : " + TxnPresentAbsent);
                    param[13] = new OracleParameter("P_TXNRESPONSE", TxnResponseCode);
                    Write("P_TXNRESPONSE : " + TxnResponseCode);
                    param[14] = new OracleParameter("P_TXNTYPE", TxnType);
                    Write("P_TXNTYPE : " + TxnType);
                    param[15] = new OracleParameter("P_TXNSEARCHFROM", TxnSearchFrom);
                    Write("P_TXNSEARCHFROM : " + TxnSearchFrom);
                    param[16] = new OracleParameter("P_PAGEINDEX", PageIndex);
                    Write("P_PAGEINDEX : " + PageIndex);
                    param[17] = new OracleParameter("P_PAGESIZE", PageSize);
                    Write("P_PAGESIZE : " + PageSize);
                    param[18] = new OracleParameter("P_MANRECFLAG", ManrecFlag);
                    Write("P_MANRECFLAG : " + ManrecFlag);
                    param[19] = new OracleParameter("P_ROWCOUNT", OracleType.Number, 20);
                    param[19].Direction = ParameterDirection.Output;
                    param[20] = new OracleParameter("P_FINID", PFinID);
                    Write("P_FINID : " + PFinID);
                    if (TxnSearchFrmName == "SWITCH") param[21] = new OracleParameter("P_CFINID", PFinID);
                    else param[21] = new OracleParameter("P_CFINID", FinID);
                    Write("P_CFINID : " + FinID);
                    param[22] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
                    param[22].Size = 255;
                    param[22].Direction = ParameterDirection.Output;

                    DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
                    if (param[19].Value != null) RecordCnt = Convert.ToInt32(param[19].Value);
                    else RecordCnt = 0;
                    gv.DataSource = dt;
                    gv.DataBind();
                }
                else if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    SqlParameter[] param = new SqlParameter[22];
                    param[0] = new SqlParameter("@TxnFromDate", TxnFromDate);
                    param[1] = new SqlParameter("@TxnToDate", TxnToDate);
                    param[2] = new SqlParameter("@RegisterFromDate", RegisterFromDate);
                    param[3] = new SqlParameter("@RegisterToDate", RegisterToDate);
                    param[4] = new SqlParameter("@TxnStartTime", TxnFromTime);
                    param[5] = new SqlParameter("@TxnEndTime", TxnToTime);
                    param[6] = new SqlParameter("@CHN", CHN);
                    param[7] = new SqlParameter("@Nos", Nos);
                    param[8] = new SqlParameter("@AcqIss", AcqIss);
                    param[9] = new SqlParameter("@NetworkName", NetworkName);
                    param[10] = new SqlParameter("@TxnNature", TxnNature);
                    param[11] = new SqlParameter("@TerminalId", TerminalId);
                    param[12] = new SqlParameter("@TxnPresent", TxnPresentAbsent);
                    param[13] = new SqlParameter("@TxnResponse", TxnResponseCode);
                    param[14] = new SqlParameter("@TxnType", TxnType);
                    param[15] = new SqlParameter("@TxnSearchFrom", TxnSearchFrom);
                    param[16] = new SqlParameter("@PageIndex", PageIndex);
                    param[17] = new SqlParameter("@PageSize", PageSize);
                    param[18] = new SqlParameter("@ManrecFlag", ManrecFlag);
                    param[19] = new SqlParameter("@RowCount", SqlDbType.Int, 4);
                    param[19].Direction = ParameterDirection.Output;
                    param[20] = new SqlParameter("@FinId", PFinID);
                    if (TxnSearchFrmName == "SWITCH") param[21] = new SqlParameter("@CFinId", PFinID);
                    else param[21] = new SqlParameter("@CFinId", FinID);
                    DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
                    RecordCnt = Convert.ToInt32(param[19].Value);
                    gv.DataSource = dt;
                    gv.DataBind();

                }
                Write("PROCEDURE Executed Successfully  : Proc_ManualRecon_Filter");
            }
            catch (Exception ex)
            {
                Write("Excetion in Proc_ManualRecon_Filter : " + ex.Message.ToString());
            }


        }
        public DataSet GetTxnChildGrid_old(string PFinID, string CFinID, string SeqNo, string Pan, string TxnDate, string RefNum)
        {
            DataSet ds = new DataSet();
            string Query = "PROC_MANUALRECON_FILTERBYSEQ";
            Write("PROCEDURE CALLED : Proc_ManualRecon_FilterBySeq");
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);

                    OracleParameter[] param = new OracleParameter[9];

                    param[0] = new OracleParameter("P_PFINID", PFinID);
                    Write("P_PFINID : " + PFinID);
                    param[1] = new OracleParameter("P_FINID", CFinID);
                    Write("P_FINID : " + CFinID);
                    param[2] = new OracleParameter("P_SEQNO", SeqNo);
                    Write("P_SEQNO : " + SeqNo);
                    param[3] = new OracleParameter("P_PAN", Pan);
                    Write("P_PAN : " + Pan);
                    param[4] = new OracleParameter("P_TXNDATE", TxnDate);
                    Write("P_TXNDATE : " + TxnDate);
                    param[5] = new OracleParameter("P_REFNUM", RefNum);
                    Write("P_REFNUM : " + RefNum);
                    param[6] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
                    param[6].Size = 255;
                    param[6].Direction = ParameterDirection.Output;
                    param[7] = new OracleParameter("P_OUT", OracleType.Cursor, 6000);
                    param[7].Size = 255;
                    param[7].Direction = ParameterDirection.Output;
                    param[8] = new OracleParameter("P_OUT2", OracleType.Cursor, 5000);
                    param[8].Size = 255;
                    param[8].Direction = ParameterDirection.Output;
                    DAL.ReturnDataSet(Query, CommandType.StoredProcedure, ds, param);
                }
                else if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    SqlParameter[] param = new SqlParameter[6];
                    param[0] = new SqlParameter("@PFinId", PFinID);
                    param[1] = new SqlParameter("@FinId", CFinID);
                    param[2] = new SqlParameter("@SeqNo", SeqNo);
                    param[3] = new SqlParameter("@Pan", Pan);
                    param[4] = new SqlParameter("@TxnDate", TxnDate);
                    param[5] = new SqlParameter("@RefNum", RefNum);
                    DAL.ReturnDataSet(Query, CommandType.StoredProcedure, ds, param);
                }
                Write("PROCEDURE Executed Successfully : Proc_ManualRecon_FilterBySeq");
                return ds;

            }
            catch (Exception ex)
            {
                Write("Excetion in Proc_ManualRecon_FilterBySeq : " + ex.Message.ToString());
                return null;
            }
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


        public DataSet GetTxnChildGrid(string PFinID, string CFinID, string SeqNo, string Pan, string TxnDate, string RefNum)
        {
            DataSet ds = new DataSet();
            string Query = "PROC_MANUALRECON_FILTERBYSEQ";
            Write("PROCEDURE CALLED : PROC_MANUALRECON_FILTERBYSEQ");

            if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
            {

                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {


                    OracleParameter[] param = new OracleParameter[9];

                    param[0] = new OracleParameter("P_PFINID", PFinID);
                    Write("P_PFINID : " + PFinID);
                    param[1] = new OracleParameter("P_FINID", CFinID);
                    Write("P_FINID : " + CFinID);
                    param[2] = new OracleParameter("P_SEQNO", SeqNo);
                    Write("P_SEQNO : " + SeqNo);
                    param[3] = new OracleParameter("P_PAN", Pan);
                    Write("P_PAN : " + Pan);
                    param[4] = new OracleParameter("P_TXNDATE", TxnDate);
                    Write("P_TXNDATE : " + TxnDate);
                    param[5] = new OracleParameter("P_REFNUM", RefNum);
                    Write("P_REFNUM : " + RefNum);
                    param[6] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
                    param[6].Size = 255;
                    param[6].Direction = ParameterDirection.Output;
                    param[7] = new OracleParameter("P_DETAILSOUT1", OracleType.Cursor, 6000);
                    param[7].Size = 255;
                    param[7].Direction = ParameterDirection.Output;
                    param[8] = new OracleParameter("P_DETAILSOUT2", OracleType.Cursor, 5000);
                    param[8].Size = 255;
                    param[8].Direction = ParameterDirection.Output;
                    Write("PROCEDURE Staretd to Execute PROC_MANUALRECON_FILTERBYSEQ");
                    DAL.ReturnDataSet(Query, CommandType.StoredProcedure, ds, param);
                    Write("PROCEDURE Executed Successfuly : PROC_MANUALRECON_FILTERBYSEQ");
                }

                catch (Exception ex)
                {
                    DAL.RollbackTransaction();
                    Write("Excetion in PROC_MANUALRECONSTATUS : " + ex.Message.ToString());
                    return null;
                }
            }

            else if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                try
                {

                    SqlParameter[] param = new SqlParameter[6];
                    param[0] = new SqlParameter("@PFinId", PFinID);
                    param[1] = new SqlParameter("@FinId", CFinID);
                    param[2] = new SqlParameter("@SeqNo", SeqNo);
                    param[3] = new SqlParameter("@Pan", Pan);
                    param[4] = new SqlParameter("@TxnDate", TxnDate);
                    param[5] = new SqlParameter("@RefNum", RefNum);
                    DAL.ReturnDataSet(Query, CommandType.StoredProcedure, ds, param);
                }
                catch (Exception ex)
                {
                    DAL.RollbackTransaction();
                    Write("Excetion in Proc_ManualRecon_FilterBySeq : " + ex.Message.ToString());
                    return null;
                }

            }
            return ds;
            Write("PROCEDURE Executed Successfully : PROC_MANUALRECONSTATUS");

        }
        public string GetResponseCode(string FinId, string EntityId, string Type)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string Query = "declare @Code varchar(200)=''";
            Query = Query + " SELECT @Code=COALESCE(@Code + ',', '') + RESPONSE_CODE FROM RECON_CONFIG_RESPONSE_CODE where FIN_ID='" + FinId + "' AND ENTITY_ID='" + EntityId + "' AND RESPONSE_STATUS='" + Type + "'";
            Query = Query + " select case when @Code<>'' then RIGHT(@Code,LEN(@Code)-1) else @Code end";
            return DAL.ReturnScalar(Query, CommandType.Text);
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

            else if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "2")
            {

                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                try
                {
                    outMsg = string.Empty;
                    SqlParameter[] param = new SqlParameter[11];
                    param[0] = new SqlParameter("@ProcessType", ProcessType);
                    Write("ProcessType : " + ProcessType);
                    param[1] = new SqlParameter("@SeqNo", SeqNo);
                    Write("SeqNo : " + SeqNo);
                    param[2] = new SqlParameter("@CHN", CHN);
                    Write("CHN : " + CHN);
                    param[3] = new SqlParameter("@RefNum", RefNum);
                    Write("RefNum : " + RefNum);
                    param[4] = new SqlParameter("@TxnDate", TxnDate);
                    Write("TxnDate : " + TxnDate);
                    param[5] = new SqlParameter("@TraceNo", TraceNo);
                    Write("TraceNo : " + TraceNo);
                    param[5] = new SqlParameter("@TerminalID", TerminalID);
                    Write("TerminalID : " + TerminalID);
                    param[6] = new SqlParameter("@Remarks", Remarks);
                    Write("Remarks : " + Remarks);
                    param[7] = new SqlParameter("@UserName", HttpContext.Current.Session["UserName"].ToString());
                    Write("UserName : " + HttpContext.Current.Session["UserName"].ToString());
                    param[8] = new SqlParameter("@UserMode", HttpContext.Current.Session["MODE"].ToString());
                    Write("usermode : " + HttpContext.Current.Session["UserName"].ToString());
                    param[9] = new SqlParameter("@FinId", HttpContext.Current.Session["FinId"].ToString());
                    Write("FinId : " + HttpContext.Current.Session["FinId"].ToString());
                    param[10] = new SqlParameter("@OutMsg", SqlDbType.VarChar, 500);
                    param[10].Direction = ParameterDirection.Output;
                    Write("Proc_ManualRecon_Engine is execution started ");
                    DAL.ExecuteDML("Proc_ManualRecon_Engine", CommandType.StoredProcedure, param);
                    Write("Proc_ManualRecon_Engine is execution Completed ");
                    outMsg = param[10].Value.ToString();
                    //Write("outMsg : " + outMsg);

                }
                catch (Exception ex)
                {
                    Write("Excetion in Proc_ManualRecon_Engine : " + ex.Message.ToString());

                }
            }
            return outMsg;

        }


        public string GetEJDet_Matched(string UniqueId, string Terminal_id)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    string TblName = "RECON_" + HttpContext.Current.Session["EJ_VIEWER_KEY"].ToString() + "_MATCHED_" + HttpContext.Current.Session["FinId"].ToString();
                    string Qry = "Select TXN_DATE,TXN_TIME,PAN,TRACE_NO,REFNUM,TERMINAL_ID,PROCESS_CODE,AMOUNT_SOURCE,CURRENCY_CODE,ATMEJ_RESPONSE_CODE FROM " + TblName + " WHERE TXN_UNIQUE_ID BETWEEN " + (Convert.ToInt64(UniqueId) - 10) + " AND " + (Convert.ToInt64(UniqueId) + 10) + " AND TERMINAL_ID ='" + Terminal_id + "' ORDER BY TXN_TIME";
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DataTable dt = new DataTable();
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                    foreach (DataRow dr in dt.Rows)
                    {
                        sb.AppendLine("--------------------------------------------------------------------------");
                        sb.AppendLine(dt.Columns[0].ColumnName.ToString() + " : " + dr[0].ToString().Replace("$", Environment.NewLine).Replace("12:00:00 AM", ""));
                        sb.AppendLine(dt.Columns[1].ColumnName.ToString() + " : " + dr[1].ToString().Replace("$", Environment.NewLine));
                        sb.AppendLine(dt.Columns[2].ColumnName.ToString() + " : " + dr[2].ToString().Replace("$", Environment.NewLine));
                        sb.AppendLine(dt.Columns[3].ColumnName.ToString() + " : " + dr[3].ToString().Replace("$", Environment.NewLine));
                        sb.AppendLine(dt.Columns[4].ColumnName.ToString() + " : " + dr[4].ToString().Replace("$", Environment.NewLine));
                        sb.AppendLine(dt.Columns[5].ColumnName.ToString() + " : " + dr[5].ToString().Replace("$", Environment.NewLine));
                        sb.AppendLine(dt.Columns[6].ColumnName.ToString() + " : " + dr[6].ToString().Replace("$", Environment.NewLine));
                        sb.AppendLine(dt.Columns[7].ColumnName.ToString() + " : " + dr[7].ToString().Replace("$", Environment.NewLine));
                        sb.AppendLine(dt.Columns[8].ColumnName.ToString() + " : " + dr[8].ToString().Replace("$", Environment.NewLine));
                        sb.AppendLine(dt.Columns[9].ColumnName.ToString() + " : " + dr[9].ToString().Replace("$", Environment.NewLine));
                    }
                    sb.AppendLine("--------------------------------------------------------------------------");
                }
                return sb.ToString();
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }


        }
        public string GetEJDet_Pending(string UniqueId, string Terminal_id)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {

                    string TblName = "RECON_" + HttpContext.Current.Session["EJ_VIEWER_KEY"].ToString() + "_PENDING_" + HttpContext.Current.Session["FinId"].ToString();
                    string Qry = "Select TXN_DATE,TXN_TIME,PAN,TRACE_NO,REFNUM,TERMINAL_ID,PROCESS_CODE,AMOUNT_SOURCE,CURRENCY_CODE,ATMEJ_RESPONSE_CODE FROM " + TblName + " WHERE TXN_UNIQUE_ID BETWEEN " + (Convert.ToInt64(UniqueId) - 5) + " AND " + (Convert.ToInt64(UniqueId) + 5) + " AND TERMINAL_ID ='" + Terminal_id + "' ORDER BY TXN_TIME";
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DataTable dt = new DataTable();
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                    foreach (DataRow dr in dt.Rows)
                    {
                        sb.AppendLine("--------------------------------------------------------------------------");
                        sb.AppendLine(dt.Columns[0].ColumnName.ToString() + " : " + dr[0].ToString().Replace("$", Environment.NewLine).Replace("12:00:00 AM", ""));
                        sb.AppendLine(dt.Columns[1].ColumnName.ToString() + " : " + dr[1].ToString().Replace("$", Environment.NewLine));
                        sb.AppendLine(dt.Columns[2].ColumnName.ToString() + " : " + dr[2].ToString().Replace("$", Environment.NewLine));
                        sb.AppendLine(dt.Columns[3].ColumnName.ToString() + " : " + dr[3].ToString().Replace("$", Environment.NewLine));
                        sb.AppendLine(dt.Columns[4].ColumnName.ToString() + " : " + dr[4].ToString().Replace("$", Environment.NewLine));
                        sb.AppendLine(dt.Columns[5].ColumnName.ToString() + " : " + dr[5].ToString().Replace("$", Environment.NewLine));
                        sb.AppendLine(dt.Columns[6].ColumnName.ToString() + " : " + dr[6].ToString().Replace("$", Environment.NewLine));
                        sb.AppendLine(dt.Columns[7].ColumnName.ToString() + " : " + dr[7].ToString().Replace("$", Environment.NewLine));
                        sb.AppendLine(dt.Columns[8].ColumnName.ToString() + " : " + dr[8].ToString().Replace("$", Environment.NewLine));
                        sb.AppendLine(dt.Columns[9].ColumnName.ToString() + " : " + dr[9].ToString().Replace("$", Environment.NewLine));
                    }
                    sb.AppendLine("--------------------------------------------------------------------------");
                }
                return sb.ToString();
            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }
        public string GetEJDetails(string UniqueId)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {

                    string TblName = "RECON_" + HttpContext.Current.Session["EJ_VIEWER_KEY"].ToString() + "_DATA_" + HttpContext.Current.Session["FinId"].ToString();
                    string Qry = "Select RESERVE_15 FROM " + TblName + " WHERE RESERVE_15 IS NOT NULL AND TXN_UNIQUE_ID BETWEEN " + (Convert.ToInt64(UniqueId) - 5) + " AND " + (Convert.ToInt64(UniqueId) + 5);
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    DataTable dt = new DataTable();
                    DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                    foreach (DataRow dr in dt.Rows)
                        sb.AppendLine(dr[0].ToString().Replace("$", Environment.NewLine));
                }
                return sb.ToString().Trim();

            }
            catch (Exception ex)
            {
                return ex.Message.ToString();
            }
        }


    }

    public class BL_Task_RollBack : ActivityLog
    {
        string Query;
        public BL_Task_RollBack()
        {
            Query = string.Empty;
        }

        public string Rollback(string PFinID, string FinID, string EnityId, string Date, string RollbackType, string FileName)
        {
            DataSet ds = new DataSet();
            string outMsg = string.Empty;
            // string Query = "Proc_Rollback_Engine";
            Write("PROCEDURE CALLED : Proc_Rollback_Engine");

            if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    OracleParameter[] param;
                    if (FileName.ToUpper() == "ALL" && RollbackType != "E")
                    {
                        param = new OracleParameter[5];
                        param[0] = new OracleParameter("PFinId", PFinID);
                        Write("PFinId : " + PFinID);
                        param[1] = new OracleParameter("FinId", FinID);
                        Write("FinID : " + FinID);
                        param[2] = new OracleParameter("EntityId", EnityId);
                        Write("EntityId : " + EnityId);
                        param[3] = new OracleParameter("FileDate", Date);
                        Write("FileDate : " + Date);
                        param[4] = new OracleParameter("RollbackType", RollbackType);
                        Write("RollbackType : " + RollbackType);
                    }
                    else
                    {
                        param = new OracleParameter[6];
                        param[0] = new OracleParameter("PFinId", PFinID);
                        Write("PFinId : " + PFinID);
                        param[1] = new OracleParameter("FinId", FinID);
                        Write("FinID : " + FinID);
                        param[2] = new OracleParameter("EntityId", EnityId);
                        Write("EntityId : " + EnityId);
                        param[3] = new OracleParameter("FileDate", Date);
                        Write("FileDate : " + Date);
                        param[4] = new OracleParameter("RollbackType", RollbackType);
                        Write("RollbackType : " + RollbackType);
                        param[5] = new OracleParameter("FileName", FileName);
                    }
                    Write("Proc_Rollback_Engine is execution started ");
                    if (FileName.ToUpper() == "ALL" && RollbackType != "E")
                        DAL.ExecuteDML("PROC_ROLLBACK_ENGINEALL", CommandType.StoredProcedure, param);
                    else
                        DAL.ExecuteDML("PROC_ROLLBACK_ENGINE", CommandType.StoredProcedure, param);
                    Write("Proc_Rollback_Engine is execution Completed ");
                }

                catch (Exception ex)
                {
                    DAL.RollbackTransaction();
                    Write("Excetion in Proc_Rollback_Engine : " + ex.Message.ToString());
                    return null;
                }
            }

            else if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                try
                {
                    outMsg = string.Empty;
                    SqlParameter[] param = new SqlParameter[6];
                    param[0] = new SqlParameter("@PFinId", PFinID);
                    Write("PFinId : " + PFinID);
                    param[1] = new SqlParameter("@FinId", FinID);
                    Write("FinID : " + FinID);
                    param[2] = new SqlParameter("@EntityId", EnityId);
                    Write("EntityId : " + EnityId);
                    param[3] = new SqlParameter("@FileDate", Date);
                    Write("FileDate : " + Date);
                    param[4] = new SqlParameter("@RollbackType", RollbackType);
                    Write("RollbackType : " + RollbackType);
                    param[5] = new SqlParameter("@Msg", SqlDbType.VarChar, 500);
                    param[5].Direction = ParameterDirection.Output;
                    Write("Proc_Rollback_Engine is execution started ");
                    DAL.ExecuteDML(Query, CommandType.StoredProcedure, param);
                    Write("Proc_Rollback_Engine is execution Completed ");
                    outMsg = param[5].Value.ToString();
                    Write("outMsg : " + outMsg);
                }
                catch (Exception ex)
                {
                    DAL.RollbackTransaction();
                    Write("Excetion in Proc_Rollback_Engine : " + ex.Message.ToString());
                    return null;
                }

            }
            Write("PROCEDURE Executed Successfully : Proc_Rollback_Engine");
            return outMsg;

        }

        public void truncateExtractTable(string Date, string FinID, string Screen_Name)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Write(Screen_Name + "Calling truncateExtractTable()");
                Write(Screen_Name + "Truncate Extraction Process started Successfully!!!");
                if (Date == "1")
                {
                    Query = "DELETE FROM RECON_EXTRACTINFO WHERE FIN_ID='" + FinID + "'";
                    Write(Screen_Name + "Calling truncateExtractTable():Query[" + Query + "]");
                    DAL.ExecuteDML(Query, CommandType.Text);
                }
                else
                {
                    Query = "DELETE FROM RECON_EXTRACTINFO WHERE FIN_ID='" + FinID + "' AND FDATE='" + Date.Trim() + "'";
                    Write(Screen_Name + "Calling truncateExtractTable():Query[" + Query + "]");
                    DAL.ExecuteDML(Query, CommandType.Text);
                }
                Write(Screen_Name + "Truncate Extraction Process Ended Successfully!!!");
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Write(Screen_Name + "Calling truncateExtractTable()");
                Write(Screen_Name + "Truncate Extraction Process started Successfully!!!");
                if (Date == "1")
                {
                    Query = "DELETE FROM RECON_EXTRACTINFO WHERE FIN_ID='" + FinID + "'";
                    Write(Screen_Name + "Calling truncateExtractTable():Query[" + Query + "]");
                    DAL.ExecuteDML(Query, CommandType.Text);
                }
                else
                {
                    Query = "DELETE FROM RECON_EXTRACTINFO WHERE FIN_ID='" + FinID + "' AND FDATE='" + Date.Trim() + "'";
                    Write(Screen_Name + "Calling truncateExtractTable():Query[" + Query + "]");
                    DAL.ExecuteDML(Query, CommandType.Text);
                }
                Write(Screen_Name + "Truncate Extraction Process Ended Successfully!!!");
            }
        }
        public void truncateUploadTable(string Date, string FinID, string Screen_Name)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Write(Screen_Name + "Calling truncateUploadTable()");
                Write(Screen_Name + "Truncate Upload Process started Successfully!!!");

                if (Date == "1")
                {
                    Query = "DELETE FROM RECON_UPLOADINFO WHERE FIN_ID='" + FinID + "'";
                    Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    DAL.ExecuteDML(Query, CommandType.Text);

                    Query = "DELETE FROM RECON_SWITCH_UPLOAD_" + FinID.Trim() + " WHERE FIN_ID='" + FinID + "'";
                    //Query = "SELECT dbo.Udf_GetTableQuery('FIN_ID','" + FinID.Trim() + "','A','A')";
                    Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    DAL.ExecuteDML(Query, CommandType.Text);

                    //Query = "DELETE FROM RECON_MEMBER_UPLOAD_" + FinID.Trim() + " WHERE FIN_ID='" + FinID + "'";
                    ////Query = "SELECT dbo.Udf_GetTableQuery('FIN_ID','" + FinID.Trim() + "','A','A')";
                    //Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    //DAL.ExecuteDML(Query, CommandType.Text);

                    //Query = "DELETE FROM RECON_ATM_UPLOAD_" + FinID.Trim() + " WHERE FIN_ID='" + FinID + "'";
                    //Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    //DAL.ExecuteDML(Query, CommandType.Text);

                    Query = "DELETE FROM RECON_HOST_UPLOAD_" + FinID.Trim() + " WHERE FIN_ID='" + FinID + "'";
                    //Query = "SELECT dbo.Udf_GetTableQuery('FIN_ID','" + FinID.Trim() + "','A','A')";
                    Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    DAL.ExecuteDML(Query, CommandType.Text);

                    //Query = "DELETE FROM RECON_EXTRACT_REJECTREASON WHERE FIN_ID='" + FinID + "'";
                    //Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    //DAL.ExecuteDML(Query, CommandType.Text);
                }
                else
                {
                    Query = "DELETE FROM RECON_UPLOADINFO WHERE FIN_ID='" + FinID + "' AND FDATE='" + Date.Trim() + "'";
                    Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    DAL.ExecuteDML(Query, CommandType.Text);

                    Query = "DELETE FROM RECON_SWITCH_UPLOAD_" + FinID.Trim() + " WHERE FIN_ID='" + FinID + "' AND TXN_SETTLED_DATE='" + Date.Trim() + "'";
                    //Query = "SELECT dbo.Udf_GetTableQuery('FIN_ID,TXN_SETTLED_DATE','" + FinID.Trim() + "','A','A')";
                    Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    DAL.ExecuteDML(Query, CommandType.Text);

                    //Query = "DELETE FROM RECON_MEMBER_UPLOAD_" + FinID.Trim() + " WHERE FIN_ID='" + FinID + "' AND TXN_SETTLED_DATE='" + Date.Trim() + "'";
                    ////Query = "SELECT dbo.Udf_GetTableQuery('FIN_ID,TXN_SETTLED_DATE','" + FinID.Trim() + "','A','A')";
                    //Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    //DAL.ExecuteDML(Query, CommandType.Text);

                    //Query = "DELETE FROM RECON_ATM_UPLOAD_" + FinID.Trim() + " WHERE FIN_ID='" + FinID + "' AND TXN_SETTLED_DATE='" + Date.Trim() + "'";
                    //Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    //DAL.ExecuteDML(Query, CommandType.Text);

                    Query = "DELETE FROM RECON_HOST_UPLOAD_" + FinID.Trim() + " WHERE FIN_ID='" + FinID + "' AND TXN_SETTLED_DATE='" + Date.Trim() + "'";
                    //Query = "SELECT dbo.Udf_GetTableQuery('FIN_ID,TXN_SETTLED_DATE','" + FinID.Trim() + "','A','A')";
                    Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    DAL.ExecuteDML(Query, CommandType.Text);

                    //Query = "DELETE FROM RECON_EXTRACT_REJECTREASON WHERE FIN_ID='" + FinID + "' AND FDATE='" + Date.Trim() + "'";
                    //Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    //DAL.ExecuteDML(Query, CommandType.Text);
                }
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Write(Screen_Name + "Calling truncateUploadTable()");
                Write(Screen_Name + "Truncate Upload Process started Successfully!!!");

                if (Date == "1")
                {
                    Query = "DELETE FROM RECON_UPLOADINFO WHERE FIN_ID='" + FinID + "'";
                    Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    DAL.ExecuteDML(Query, CommandType.Text);

                    Query = "DELETE FROM RECON_SWITCH_UPLOAD_" + FinID.Trim() + " WHERE FIN_ID='" + FinID + "'";
                    //Query = "SELECT dbo.Udf_GetTableQuery('FIN_ID','" + FinID.Trim() + "','A','A')";
                    Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    DAL.ExecuteDML(Query, CommandType.Text);

                    //Query = "DELETE FROM RECON_MEMBER_UPLOAD_" + FinID.Trim() + " WHERE FIN_ID='" + FinID + "'";
                    ////Query = "SELECT dbo.Udf_GetTableQuery('FIN_ID','" + FinID.Trim() + "','A','A')";
                    //Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    //DAL.ExecuteDML(Query, CommandType.Text);

                    Query = "DELETE FROM RECON_ATM_UPLOAD_" + FinID.Trim() + " WHERE FIN_ID='" + FinID + "'";
                    //Query = "SELECT dbo.Udf_GetTableQuery('FIN_ID','" + FinID.Trim() + "','A','A')";
                    Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    DAL.ExecuteDML(Query, CommandType.Text);

                    Query = "DELETE FROM RECON_HOST_UPLOAD_" + FinID.Trim() + " WHERE FIN_ID='" + FinID + "'";
                    //Query = "SELECT dbo.Udf_GetTableQuery('FIN_ID','" + FinID.Trim() + "','A','A')";
                    Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    DAL.ExecuteDML(Query, CommandType.Text);

                    //Query = "DELETE FROM RECON_EXTRACT_REJECTREASON WHERE FIN_ID='" + FinID + "'";
                    //Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    //DAL.ExecuteDML(Query, CommandType.Text);
                }
                else
                {
                    Query = "DELETE FROM RECON_UPLOADINFO WHERE FIN_ID='" + FinID + "' AND FDATE='" + Date.Trim() + "'";
                    Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    DAL.ExecuteDML(Query, CommandType.Text);

                    Query = "DELETE FROM RECON_SWITCH_UPLOAD_" + FinID.Trim() + " WHERE FIN_ID='" + FinID + "' AND TXN_SETTLED_DATE='" + Date.Trim() + "'";
                    //Query = "SELECT dbo.Udf_GetTableQuery('FIN_ID,TXN_SETTLED_DATE','" + FinID.Trim() + "','A','A')";
                    Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    DAL.ExecuteDML(Query, CommandType.Text);

                    //Query = "DELETE FROM RECON_MEMBER_UPLOAD_" + FinID.Trim() + " WHERE FIN_ID='" + FinID + "' AND TXN_SETTLED_DATE='" + Date.Trim() + "'";
                    ////Query = "SELECT dbo.Udf_GetTableQuery('FIN_ID,TXN_SETTLED_DATE','" + FinID.Trim() + "','A','A')";
                    //Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    //DAL.ExecuteDML(Query, CommandType.Text);

                    Query = "DELETE FROM RECON_ATM_UPLOAD_" + FinID.Trim() + " WHERE FIN_ID='" + FinID + "' AND TXN_SETTLED_DATE='" + Date.Trim() + "'";
                    //Query = "SELECT dbo.Udf_GetTableQuery('FIN_ID,TXN_SETTLED_DATE','" + FinID.Trim() + "','A','A')";
                    Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    DAL.ExecuteDML(Query, CommandType.Text);

                    Query = "DELETE FROM RECON_HOST_UPLOAD_" + FinID.Trim() + " WHERE FIN_ID='" + FinID + "' AND TXN_SETTLED_DATE='" + Date.Trim() + "'";
                    //Query = "SELECT dbo.Udf_GetTableQuery('FIN_ID,TXN_SETTLED_DATE','" + FinID.Trim() + "','A','A')";
                    Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    DAL.ExecuteDML(Query, CommandType.Text);

                    //Query = "DELETE FROM RECON_EXTRACT_REJECTREASON WHERE FIN_ID='" + FinID + "' AND FDATE='" + Date.Trim() + "'";
                    //Write(Screen_Name + "Calling truncateUploadTable():Query[" + Query + "]");
                    //DAL.ExecuteDML(Query, CommandType.Text);
                }
            }
        }
        public void deleteFiles(string Date, string FinID, string Screen_Name)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string SettleDate = "";
                DataTable dt = new DataTable();
                DateTime DT;

                if (Date == "1")
                {
                    Query = "SELECT FNAME,EXTRACTDATE FROM RECON_EXTRACTINFO WHERE FIN_ID='" + FinID + "'";
                    Write(Screen_Name + "Calling deleteFiles():Query[" + Query + "]");
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                else
                {
                    Query = "SELECT FNAME,EXTRACTDATE FROM RECON_EXTRACTINFO WHERE FIN_ID='" + FinID + "' AND FDATE='" + Date + "'";
                    Write(Screen_Name + "Calling deleteFiles():Query[" + Query + "]");
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                if (dt.Rows.Count != 0)
                {
                    foreach (DataRow drExtractInfo in dt.Rows)
                    {
                        SettleDate = "";
                        if ((drExtractInfo["EXTRACTDATE"].ToString() != "") && (drExtractInfo["EXTRACTDATE"].ToString() != null))
                        {
                            DT = Convert.ToDateTime(drExtractInfo["EXTRACTDATE"].ToString().Trim());
                            SettleDate = DT.ToString("dd-MMM-yyyy");

                            foreach (string fi in System.IO.Directory.GetDirectories(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\Extraction\\ProcessedFiles\\", "*" + SettleDate + "*", SearchOption.AllDirectories))
                            {
                                if (System.IO.Directory.Exists(fi))
                                {
                                    if (File.Exists(fi + "\\" + drExtractInfo["FNAME"]))
                                    {
                                        File.Delete(fi + "\\" + drExtractInfo["FNAME"]);
                                    }
                                }
                            }
                            foreach (string fi in System.IO.Directory.GetDirectories(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\Extraction\\RejectedFiles\\", "*" + SettleDate + "*", SearchOption.AllDirectories))
                            {
                                if (System.IO.Directory.Exists(fi))
                                {

                                    if (File.Exists(fi + "\\" + drExtractInfo["FNAME"]))
                                    {
                                        File.Delete(fi + "\\" + drExtractInfo["FNAME"]);
                                    }
                                }
                            }
                            //foreach (string fi in System.IO.Directory.GetDirectories(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\Upload\\BadFile\\", "*" + SettleDate + "*", SearchOption.AllDirectories))
                            //{
                            //    if (System.IO.Directory.Exists(fi))
                            //    {
                            //        if (File.Exists(fi + "\\" + drExtractInfo["FNAME"]))
                            //        {
                            //            File.Delete(fi + "\\" + drExtractInfo["FNAME"]);
                            //        }
                            //    }
                            //}
                        }
                    }
                }
                if (Date == "1")
                {
                    Query = "SELECT FNAME,UPLOADDATE FROM RECON_UPLOADINFO WHERE FIN_ID='" + FinID + "'";
                    Write(Screen_Name + "Calling deleteFiles():Query[" + Query + "]");
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                else
                {
                    DT = Convert.ToDateTime(Date.Trim());
                    String UploadDate = "";
                    UploadDate = DT.ToString("dd-MMM-yy");
                    Query = "SELECT FNAME,UPLOADDATE FROM RECON_UPLOADINFO WHERE FIN_ID='" + FinID + "' AND FDATE='" + UploadDate + "'";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                if (dt.Rows.Count != 0)
                {
                    foreach (DataRow drExtractInfo in dt.Rows)
                    {
                        SettleDate = "";
                        if ((drExtractInfo["UPLOADDATE"].ToString() != "") && (drExtractInfo["UPLOADDATE"].ToString() != null))
                        {
                            DT = Convert.ToDateTime(drExtractInfo["UPLOADDATE"].ToString().Trim());
                            SettleDate = DT.ToString("dd-MMM-yyyy");

                            //foreach (string fi in System.IO.Directory.GetDirectories(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\Upload\\ProcessedFiles\\", "*" + SettleDate + "*", SearchOption.AllDirectories))
                            //{
                            //    if (System.IO.Directory.Exists(fi))
                            //    {

                            //        if (File.Exists(fi + "\\" + drExtractInfo["FNAME"]))
                            //        {
                            //            File.Delete(fi + "\\" + drExtractInfo["FNAME"]);
                            //        }
                            //    }
                            //}
                            //foreach (string fi in System.IO.Directory.GetDirectories(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\Upload\\RejectedFiles\\", "*" + SettleDate + "*", SearchOption.AllDirectories))
                            //{
                            //    if (System.IO.Directory.Exists(fi))
                            //    {
                            //        if (File.Exists(fi + "\\" + drExtractInfo["FNAME"]))
                            //        {
                            //            File.Delete(fi + "\\" + drExtractInfo["FNAME"]);
                            //            //if (File.Exists(fi + "\\" + drExtractInfo["FNMAE"] + ".Error.Txt"))
                            //            //{
                            //            //    File.Delete(fi + "\\" + drExtractInfo["FNMAE"] + ".Error.Txt");
                            //            //}
                            //        }
                            //    }
                            //}
                            //foreach (string fi in System.IO.Directory.GetDirectories(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\Upload\\BadFile\\", "*" + SettleDate + "*", SearchOption.AllDirectories))
                            //{
                            //    if (System.IO.Directory.Exists(fi))
                            //    {
                            //        System.IO.DirectoryInfo fileinfo = new DirectoryInfo(fi);
                            //        foreach (FileInfo file in fileinfo.GetFiles())
                            //        {
                            //            file.Delete();
                            //        }
                            //    }
                            //}
                            //if (File.Exists(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\Upload\\Log\\" + drExtractInfo["FNAME"]))
                            //{
                            //    File.Delete(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\Upload\\Log\\" + drExtractInfo["FNAME"]);
                            //}
                        }
                    }
                }
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string SettleDate = "";
                DataTable dt = new DataTable();
                DateTime DT;
                if (Date == "1")
                {
                    Query = "SELECT FNAME,EXTRACTDATE FROM RECON_EXTRACTINFO WHERE FIN_ID='" + FinID + "'";
                    Write(Screen_Name + "Calling deleteFiles():Query[" + Query + "]");
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                else
                {
                    Query = "SELECT FNAME,EXTRACTDATE FROM RECON_EXTRACTINFO WHERE FIN_ID='" + FinID + "' AND FDATE='" + Date + "'";
                    Write(Screen_Name + "Calling deleteFiles():Query[" + Query + "]");
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                if (dt.Rows.Count != 0)
                {
                    foreach (DataRow drExtractInfo in dt.Rows)
                    {
                        SettleDate = "";
                        if ((drExtractInfo["EXTRACTDATE"].ToString() != "") && (drExtractInfo["EXTRACTDATE"].ToString() != null))
                        {
                            DT = Convert.ToDateTime(drExtractInfo["EXTRACTDATE"].ToString().Trim());
                            SettleDate = DT.ToString("dd-MMM-yyyy");

                            foreach (string fi in System.IO.Directory.GetDirectories(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\Extraction\\ProcessedFiles\\", "*" + SettleDate + "*", SearchOption.AllDirectories))
                            {
                                if (System.IO.Directory.Exists(fi))
                                {
                                    if (File.Exists(fi + "\\" + drExtractInfo["FNAME"]))
                                    {
                                        File.Delete(fi + "\\" + drExtractInfo["FNAME"]);
                                    }
                                }
                            }
                            foreach (string fi in System.IO.Directory.GetDirectories(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\Extraction\\RejectedFiles\\", "*" + SettleDate + "*", SearchOption.AllDirectories))
                            {
                                if (System.IO.Directory.Exists(fi))
                                {

                                    if (File.Exists(fi + "\\" + drExtractInfo["FNAME"]))
                                    {
                                        File.Delete(fi + "\\" + drExtractInfo["FNAME"]);
                                    }
                                }
                            }
                            //foreach (string fi in System.IO.Directory.GetDirectories(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\Upload\\BadFile\\", "*" + SettleDate + "*", SearchOption.AllDirectories))
                            //{
                            //    if (System.IO.Directory.Exists(fi))
                            //    {
                            //        if (File.Exists(fi + "\\" + drExtractInfo["FNAME"]))
                            //        {
                            //            File.Delete(fi + "\\" + drExtractInfo["FNAME"]);
                            //        }
                            //    }
                            //}
                        }
                    }
                }
                if (Date == "1")
                {
                    Query = "SELECT FNAME,UPLOADDATE FROM RECON_UPLOADINFO WHERE FIN_ID='" + FinID + "'";
                    Write(Screen_Name + "Calling deleteFiles():Query[" + Query + "]");
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                else
                {
                    DT = Convert.ToDateTime(Date.Trim());
                    String UploadDate = "";
                    UploadDate = DT.ToString("dd-MMM-yy");
                    Query = "SELECT FNAME,UPLOADDATE FROM RECON_UPLOADINFO WHERE FIN_ID='" + FinID + "' AND FDATE='" + UploadDate + "'";
                    DAL.ReturnDataTable(Query, CommandType.Text, dt);
                }
                if (dt.Rows.Count != 0)
                {
                    foreach (DataRow drExtractInfo in dt.Rows)
                    {
                        SettleDate = "";
                        if ((drExtractInfo["UPLOADDATE"].ToString() != "") && (drExtractInfo["UPLOADDATE"].ToString() != null))
                        {
                            DT = Convert.ToDateTime(drExtractInfo["UPLOADDATE"].ToString().Trim());
                            SettleDate = DT.ToString("dd-MMM-yyyy");
                        }
                    }
                }
            }
        }
        public void BindFileName(DropDownList ddlFilename, string FinId, string EntityId, string Date)
        {
            string Qry = string.Empty;
            DataTable dt = new DataTable();
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Qry = "SELECT UPLOAD_FNAME as Value,UPLOAD_FNAME FROM RECON_EXTRACTINFO WHERE ENTITY_ID='" + EntityId + "' AND FDate='" + Date + "'";
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Qry = "SELECT UPLOAD_FNAME as Value,UPLOAD_FNAME FROM RECON_EXTRACTINFO WHERE ENTITY_ID='" + EntityId + "' AND FDate='" + Date + "'";
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            ddlFilename.Items.Clear();
            ddlFilename.DataSource = dt;
            ddlFilename.DataTextField = "UPLOAD_FNAME";
            ddlFilename.DataValueField = "Value";
            ddlFilename.DataBind();
            ddlFilename.Items.Insert(0, new ListItem("--Select--", "--Select--"));
            if (ddlFilename.Items.Count != 1)
                ddlFilename.Items.Insert(1, new ListItem("ALL", "ALL"));
        }
        public void Userlock()
        {
            string Qry = string.Empty;
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "UPDATE RECON_USER_INFORMATION SET USER_LOGINSTATUS='0',USER_LOGIN_RETRY='0'";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
        }
        public string Validation(string RollbackOption, string FinId, string FileName, string EntityId, string Date)
        {
            string Qry = string.Empty;
            string Msg = string.Empty;
            if (RollbackOption.ToUpper() == "E")
            {
                if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    if (FileName.ToUpper() == "ALL")
                        Qry = "SELECT * FROM RECON_UPLOADINFO WHERE IS_BATCH='Y' AND FDATE='" + Date + "' AND ENTITY_ID='" + EntityId + "'";
                    else
                        Qry = "SELECT * FROM RECON_UPLOADINFO WHERE IS_BATCH='Y' AND FNAME='" + FileName + "' AND ENTITY_ID='" + EntityId + "'";
                    object s = DAL.ReturnScalar(Qry, CommandType.Text);
                    if (s != "")
                        return "Files are Already Upload";
                    else
                        return string.Empty;
                }
                else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    Qry = "SELECT * FROM RECON_UPLOADINFO WHERE IS_BATCH=N AND FNAME='" + FileName + "'";
                    string s = DAL.ReturnScalar(Qry, CommandType.Text);
                }
            }
            else if (RollbackOption.ToUpper() == "U")
            {
                string Entity = string.Empty;
                DataTable dt = new DataTable();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);

                Entity = DAL.ReturnScalar("select CASE WHEN ENTITY_TYPE='Y' THEN ENTITY_NAME WHEN ENTITY_TYPE='N' THEN 'MEMBER' END AS ENTITY from recon_entity where ENTITY_ID='" + EntityId + "'", CommandType.Text);
                if (FileName.ToUpper() == "ALL")
                    Qry = "SELECT A.TXN_SEQ_NO FROM RECON_" + Entity + "_UPLOAD_F2 A INNER JOIN RECON_" + Entity + "_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID WHERE B.FILENAME LIKE '%" + Date + "%' AND A.ENTITY_ID='" + EntityId + "'";
                else
                    Qry = "SELECT A.TXN_SEQ_NO FROM RECON_" + Entity + "_UPLOAD_F2 A INNER JOIN RECON_" + Entity + "_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID WHERE B.FILENAME='" + FileName + "' AND A.ENTITY_ID='" + EntityId + "'";
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                if (dt.Rows.Count > 0)
                    return string.Empty;
                else
                    return "Files are Already Reconciled";
            }
            else
            {
                string Entity = string.Empty;
                DataTable dt = new DataTable();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Entity = DAL.ReturnScalar("select CASE WHEN ENTITY_TYPE='Y' THEN ENTITY_NAME WHEN ENTITY_TYPE='N' THEN 'MEMBER' END AS ENTITY from recon_entity where ENTITY_ID='" + EntityId + "'", CommandType.Text);
                if (FileName.ToUpper() == "ALL")
                    Qry = "SELECT A.TXN_SEQ_NO FROM RECON_" + Entity + "_UPLOAD_F2 A INNER JOIN RECON_" + Entity + "_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID WHERE B.FILENAME LIKE '%" + Date + "%' AND A.ENTITY_ID='" + EntityId + "'";
                else
                    Qry = "SELECT A.TXN_SEQ_NO FROM RECON_" + Entity + "_UPLOAD_F2 A INNER JOIN RECON_" + Entity + "_DATA_F2 B ON A.TXN_UNIQUE_ID=B.TXN_UNIQUE_ID WHERE B.FILENAME='" + FileName + "' AND A.ENTITY_ID='" + EntityId + "'";
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                if (dt.Rows.Count > 0)
                {
                    return string.Empty;
                }
                else
                {
                    if (FileName.ToUpper() == "ALL")
                        Qry = "SELECT * FROM RECON_UPLOADINFO WHERE IS_BATCH='Y' AND FDATE='" + Date + "' AND ENTITY_ID='" + EntityId + "'";
                    else
                        Qry = "SELECT * FROM RECON_UPLOADINFO WHERE IS_BATCH='Y' AND FNAME='" + FileName + "' AND ENTITY_ID='" + EntityId + "'";
                    object s = DAL.ReturnScalar(Qry, CommandType.Text);
                    if (s != "")
                        return "Files are Already Upload";
                    else
                        return string.Empty;

                    return "Files are Already Reconciled";
                }
            }
            return string.Empty;
        }
    }

    public class BL_Task_Purge : ActivityLog
    {
        public SqlDataReader FetchPurgeInfo(string FinID, string EntityId, string ScreenName)
        {
            string Query = string.Empty;
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            //Query = "SELECT * FROM RECON_PURGE_CONFIG WHERE FIN_ID ='" + FinID + "' AND ENTITY_ID ='" + EntityId + "' AND PURGE_TYPE ='MANUAL'";
            Query = "SELECT * FROM RECON_CONFIG_PURGE WHERE FIN_ID ='" + FinID + "' AND ENTITY_ID ='" + EntityId + "' AND PURGE_TYPE ='MANUAL'";
            Write(ScreenName + "Calling FetchPurgeInfo():Query[" + Query + "]");
            Write(ScreenName + ":- FetchPurgeInfo() in SqlDataReader Completed...");
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_FetchPurgeInfo(string FinID, string EntityId, string ScreenName)
        {
            string Query = string.Empty;
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            //Query = "SELECT * FROM RECON_PURGE_CONFIG WHERE FIN_ID ='" + FinID + "' AND ENTITY_ID ='" + EntityId + "' AND PURGE_TYPE ='MANUAL'";
            Query = "SELECT * FROM RECON_CONFIG_PURGE WHERE FIN_ID ='" + FinID + "' AND ENTITY_ID ='" + EntityId + "'";
            Write(ScreenName + "Calling FetchPurgeInfo():Query[" + Query + "]");
            Write(ScreenName + ":- FetchPurgeInfo() in SqlDataReader Completed...");
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public string PurgeData(string[] TablName, string EntityName, string source_path, DateTime ProcessDate, string dt_date, string UserName, string PurgeType, string ScreenName, string months, string Device_type)
        {
            DateTime dt = new DateTime();
            dt = ProcessDate.AddMonths(Convert.ToInt16(months));
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                DAL = new OracleDAL(HttpContext.Current.Session);
            }
            //else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
            //{
            //    DAL = new SqlDAL(HttpContext.Current.Session);
            //}
            string cntQuery, Query, filename, deleteQuery, hist_tbl_name;
            string Seperator = "^";
            string count = string.Empty;
            if (PurgeType == "TEXTFILES")
            {
                for (int tblCnt = 0; tblCnt < TablName.Length; tblCnt++)
                {
                    SqlConnectionStringBuilder SQLcsb = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["ReconConnection"].ToString());

                    if (TablName[tblCnt].ToString().Trim().ToUpper() == "RECON_AUDIT_TRAIL")
                    {
                        cntQuery = "SELECT COUNT(*) FROM " + SQLcsb.InitialCatalog + ".." + "RECON_AUDIT_TRAIL WHERE CONVERT(NVARCHAR, USER_ACTIVITY_DATE, 101) <  CONVERT(NVARCHAR, '" + ProcessDate + "', 101)";
                        Query = "SELECT * FROM " + SQLcsb.InitialCatalog + ".." + "RECON_AUDIT_TRAIL WHERE CONVERT(NVARCHAR, USER_ACTIVITY_DATE, 101) < CONVERT(VARCHAR(26), '" + ProcessDate + "', 23)";
                        filename = "RECON_AUDIT_TRAIL_";
                        filename = filename.Trim() + Microsoft.VisualBasic.Strings.Format(dt_date, "ddMMyy") + "_" + UserName;
                        deleteQuery = "DELETE FROM " + SQLcsb.InitialCatalog + ".." + "RECON_AUDIT_TRAIL WHERE CONVERT(NVARCHAR, USER_ACTIVITY_DATE, 101) < CONVERT(NVARCHAR, '" + ProcessDate + "', 101)";
                    }
                    else
                    {
                        cntQuery = "SELECT COUNT(*) FROM " + SQLcsb.InitialCatalog + ".." + "'" + TablName + "' WHERE PROCESS_DATE <'" + ProcessDate + "'";
                        Query = "SELECT * FROM " + SQLcsb.InitialCatalog + ".." + "" + TablName + " WHERE PROCESS_DATE < '" + ProcessDate + "'";
                        filename = TablName + "_" + Microsoft.VisualBasic.Strings.Format(dt_date, "ddMMyy") + "_" + UserName;
                        deleteQuery = "DELETE FROM " + SQLcsb.InitialCatalog + ".." + "" + TablName + " WHERE PROCESS_DATE < '" + ProcessDate + "'";
                    }
                    count = DAL.ReturnScalar(cntQuery, CommandType.Text);
                    if (count != "0")
                    {
                        SqlParameter[] param = new SqlParameter[4];
                        param[0] = new SqlParameter("@WritePath", source_path);
                        param[1] = new SqlParameter("@query", Query);
                        param[2] = new SqlParameter("@Expquery", CommandType.Text);
                        param[3] = new SqlParameter("@Field_sep", Seperator);
                        // DAL.ExecuteDML("PROC_DATABASETEXTFILE", CommandType.StoredProcedure, param);
                        //Deleting The Purged Records After Writing To A Text File
                        DAL.ExecuteDML(deleteQuery, CommandType.Text);
                    }
                }
            }
            else if (PurgeType == "DUMP")
            {
                SqlConnectionStringBuilder SQLcsb = new SqlConnectionStringBuilder(ConfigurationManager.ConnectionStrings["ReconConnection_" + HttpContext.Current.Session["FinID"].ToString()].ToString());
                SqlParameter[] param = new SqlParameter[2];
                param[0] = new SqlParameter("@databaseName", SQLcsb.InitialCatalog);
                param[1] = new SqlParameter("@FileName", source_path);
                //  DAL.ExecuteDML("PROC_BACKUPDATABASE", CommandType.StoredProcedure, param);
            }
            else
            {
                string user_id;
                for (int tblCnt = 0; tblCnt < TablName.Length; tblCnt++)
                {
                    if (TablName[tblCnt].ToString().Trim().ToUpper() == "RECON_AUDIT_TRAIL")
                    {
                        //Passing Parameters And Executing Stored Procedure For Storing Purged Records Into A Text File
                        //Purging RECON_AUDIT_TRAIL
                        Query = "SELECT USER_ID FROM RECON_USER_INFORMATION WHERE UPPER(USER_NAME) ='" + UserName + "'";
                        user_id = DAL.ReturnScalar(Query, CommandType.Text);

                        cntQuery = "SELECT COUNT(*) FROM RECON_AUDIT_TRAIL WHERE CONVERT(NVARCHAR, USER_ACTIVITY_DATE, 103) <  CONVERT(NVARCHAR, '" + ProcessDate + "', 103)";
                        Query = "SELECT * FROM RECON_AUDIT_TRAIL WHERE CONVERT(NVARCHAR, USER_ACTIVITY_DATE, 103) <  CONVERT(NVARCHAR, '" + ProcessDate + "', 103)";
                        deleteQuery = "DELETE FROM RECON_AUDIT_TRAIL WHERE CONVERT(NVARCHAR, USER_ACTIVITY_DATE, 103) <  CONVERT(NVARCHAR, '" + ProcessDate + "', 103)";
                        hist_tbl_name = "RECON_AUDIT_TRAIL_HIST";
                    }
                    else
                    {
                        cntQuery = "SELECT COUNT(*) FROM " + TablName[tblCnt].ToString().Trim() + " WHERE TXN_DATE BETWEEN TO_DATE('" + ProcessDate.ToString("dd-MM-yyyy") + "', 'DD-MM-YYYY' ) AND TO_DATE('" + dt.ToString("dd-MM-yyyy") + "', 'DD-MM-YYYY' )";
                        if (EntityName!="MEMBER")
                            Query = "SELECT * FROM " + TablName[tblCnt].ToString().Trim() + " WHERE TXN_DATE BETWEEN TO_DATE('" + ProcessDate.ToString("dd-MM-yyyy") + "', 'DD-MM-YYYY' ) AND TO_DATE('" + dt.ToString("dd-MM-yyyy") + "', 'DD-MM-YYYY' ) AND DEVICE_TYPE='"+Device_type+"'";
                            else
                            Query = "SELECT * FROM " + TablName[tblCnt].ToString().Trim() + " WHERE TXN_DATE BETWEEN TO_DATE('" + ProcessDate.ToString("dd-MM-yyyy") + "', 'DD-MM-YYYY' ) AND TO_DATE('" + dt.ToString("dd-MM-yyyy") + "', 'DD-MM-YYYY' ) AND NETWORK_NAME='" + EntityName + "' AND DEVICE_TYPE='" + Device_type + "'";
                        deleteQuery = "DELETE FROM " + TablName[tblCnt].ToString().Trim() + " WHERE TXN_DATE BETWEEN TO_DATE('" + ProcessDate.ToString("dd-MM-yyyy") + "', 'DD-MM-YYYY' ) AND TO_DATE('" + dt.ToString("dd-MM-yyyy") + "', 'DD-MM-YYYY' )";
                        //BETWEEN TO_DATE('13-03-2019', 'DD-MM-YYYY' ) and TO_DATE('13-03-2019', 'DD-MM-YYYY' );

                        if (EntityName == "SWITCH")
                        {
                            hist_tbl_name = "RECON_SWITCH_MATCHED_HIST_" + HttpContext.Current.Session["FinID"].ToString();
                        }
                        else if (EntityName == "HOST")
                        {
                            hist_tbl_name = "RECON_HOST_MATCHED_HIST_" + HttpContext.Current.Session["FinID"].ToString();
                        }
                        else if ((EntityName.Contains("ATM")) || (EntityName.Contains("EJ")))
                        {
                            hist_tbl_name = "RECON_ATM_MATCHED_HIST_" + HttpContext.Current.Session["FinID"].ToString();
                        }
                        else
                        {
                            hist_tbl_name = "RECON_MEMBER_MATCHED_HIST_" + HttpContext.Current.Session["FinID"].ToString();
                        }
                    }
                    DAL.ReturnReader(cntQuery, CommandType.Text);
                    count = DAL.ReturnScalar(cntQuery, CommandType.Text);
                    if (count != "0")
                    {
                        Query = "INSERT INTO " + hist_tbl_name + " " + Query;
                        DAL.ExecuteDML(Query, CommandType.Text);
                        //Deleting The Purged Records After Writing To A Text File
                        DAL.ExecuteDML(deleteQuery, CommandType.Text);

                    }
                }
            }
            return count;
        }
    }

    public class BL_Task_ForeCasting : ActivityLog
    {
        string Query;
        public BL_Task_ForeCasting()
        {
            Query = string.Empty;
        }
        public OracleDataReader Oracle_populateAgent(string FinId, string PageName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT AGENT_NAME,AGENT_ID FROM RECON_CONFIG_AGENT WHERE FIN_ID = '" + FinId.Trim() + "'";
            Write(PageName + "Calling BindBankInformation():Query[" + Query + "]");
            Write(PageName + ":- BindBankInformation() in Dropdownlist Completed...");
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader populateAgent(string FinId, string PageName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT AGENT_NAME,AGENT_ID FROM RECON_CONFIG_AGENT WHERE FIN_ID = '" + FinId.Trim() + "'";
            Write(PageName + "Calling BindBankInformation():Query[" + Query + "]");
            Write(PageName + ":- BindBankInformation() in Dropdownlist Completed...");
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_populateRegion(string FinId, string PageName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT REGION_NAME,REGION_ID FROM RECON_CONFIG_REGION WHERE FIN_ID = '" + FinId.Trim() + "'";
            Write(PageName + "Calling BindBankInformation():Query[" + Query + "]");
            Write(PageName + ":- BindBankInformation() in Dropdownlist Completed...");
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader populateRegion(string FinId, string PageName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT REGION_NAME,REGION_ID FROM RECON_CONFIG_REGION WHERE FIN_ID = '" + FinId.Trim() + "'";
            Write(PageName + "Calling BindBankInformation():Query[" + Query + "]");
            Write(PageName + ":- BindBankInformation() in Dropdownlist Completed...");
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public string ManipulateForecasting(string FinId, string txt100NoteCnt, string txt500NoteCnt, string cashReq, string gv1, string gv2)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    string Msg = string.Empty;
                    int count = 0;
                    //Query = "UPDATE RECON_CASH_INDENT_TEMP SET CUR_100_COUNT = '" + txt100NoteCnt.Trim() + "', CUR_100_VALUE=" + txt100NoteCnt.Trim() + " * 100,CASH_INDENT_AMOUNT=(" + txt100NoteCnt.Trim() + "*100)+(" + txt500NoteCnt.Trim() + "*500),CUR_500_COUNT = '" + txt500NoteCnt.Trim() + "', CUR_500_VALUE=" + txt500NoteCnt.Trim() + "*500,status = '" + cashReq + "' where FIN_ID='" + FinId + "' and ATM_ID='" + gv1 + "' and PLAN_DT_UPLOAD = CONVERT (date,'" + gv2 + "',103)";
                    Query = "UPDATE RECON_CASH_INDENT_TEMP SET CUR_100_COUNT = '" + txt100NoteCnt.Trim() + "', CUR_100_VALUE=" + txt100NoteCnt.Trim() + " * 100,CASH_INDENT_AMOUNT=(" + txt100NoteCnt.Trim() + "*100)+(" + txt500NoteCnt.Trim() + "*500),CUR_500_COUNT = '" + txt500NoteCnt.Trim() + "', CUR_500_VALUE=" + txt500NoteCnt.Trim() + "*500,status = '" + cashReq + "' where FIN_ID='" + FinId + "' and ATM_ID='" + gv1 + "'";
                    Msg = "Forecasting Details Updated Successfully";
                    count = DAL.ExecuteDML(Query, CommandType.Text);
                    //DAL.ExecuteDML(Query, CommandType.Text);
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
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    string Msg = string.Empty;
                    int count = 0;
                    //gv2 = DateConversion("dd/MM/yyyy", gv2, "dd-MMM-yyyy");
                    //Query = "UPDATE RECON_CASH_INDENT_TEMP SET CUR_100_COUNT = '" + txt100NoteCnt.Trim() + "', CUR_100_VALUE=" + txt100NoteCnt.Trim() + " * 100,CASH_INDENT_AMOUNT=(" + txt100NoteCnt.Trim() + "*100)+(" + txt500NoteCnt.Trim() + "*500),CUR_500_COUNT = '" + txt500NoteCnt.Trim() + "', CUR_500_VALUE=" + txt500NoteCnt.Trim() + "*500,status = '" + cashReq + "' where FIN_ID='" + FinId + "' and ATM_ID='" + gv1 + "' and PLAN_DT_UPLOAD = CONVERT (date,'" + gv2 + "',103)";
                    Query = "UPDATE RECON_CASH_INDENT_TEMP SET CUR_100_COUNT = '" + txt100NoteCnt.Trim() + "', CUR_100_VALUE=" + txt100NoteCnt.Trim() + " * 100,CASH_INDENT_AMOUNT=(" + txt100NoteCnt.Trim() + "*100)+(" + txt500NoteCnt.Trim() + "*500),CUR_500_COUNT = '" + txt500NoteCnt.Trim() + "', CUR_500_VALUE=" + txt500NoteCnt.Trim() + "*500,status = '" + cashReq + "' where FIN_ID='" + FinId + "' and ATM_ID='" + gv1 + "'";
                    Msg = "Forecasting Details Updated Successfully";
                    count = DAL.ExecuteDML(Query, CommandType.Text);
                    //DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception ex)
                {
                    DAL.RollbackTransaction();
                    return ex.Message.ToString();
                }
            }
        }
        public void rblReqATM(GridView Gv, string CashLoadDate, string ddlRegion, string ddlAgent, string PageName)
        {
            DataTable dt = new DataTable();
            string Query = "SELECT FIN_ID,SERIAL_NO,ORDER_NUMBER,ATM_ID,ATM_LOCATION,PLAN_DT_WDL,PLAN_DT_UPLOAD,DT_OF_LAST_CASH_LOAD,FEEDER_BRANCH,TYPE,PP_100,PP_500,PRESENT_CASH_POSTION,AVERAGE_100,AVERAGE_500,AVG_DAILY_DISP,CUR_100_COUNT,CUR_500_COUNT,CUR_1000_COUNT,CUR_100_VALUE,CUR_500_VALUE,CUR_1000_VALUE,CASH_INDENT_AMOUNT,STATUS from RECON_CASH_INDENT_TEMP";
            Query = Query + " WHERE STATUS = 'CASH REQ' AND PLAN_DT_UPLOAD = CONVERT (date,'" + CashLoadDate + "',103)";
            Query = Query + " AND ATM_ID IN ";
            Query = Query + " (SELECT TERMINAL_ID FROM RECON_CONFIG_TERMINAL ";
            Query = Query + " WHERE REGION_ID = '" + ddlRegion + "'";
            Query = Query + " AND AGENCY_ID = '" + ddlAgent + "')";
            Write(PageName + "Calling BindGridFileNameDetail():Query[" + Query + "]");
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
            Gv.DataSource = dt;
            Gv.DataBind();
        }
        public void rblReqATM1(GridView Gv, string CashLoadDate, string ddlRegion, string ddlAgent, string PageName)
        {
            DataTable dt = new DataTable();
            string Query = "SELECT FIN_ID,SERIAL_NO,ORDER_NUMBER,ATM_ID,ATM_LOCATION,PLAN_DT_WDL,PLAN_DT_UPLOAD,DT_OF_LAST_CASH_LOAD,FEEDER_BRANCH,TYPE,PP_100,PP_500,PRESENT_CASH_POSTION,AVERAGE_100,AVERAGE_500,AVG_DAILY_DISP,CUR_100_COUNT,CUR_500_COUNT,CUR_1000_COUNT,CUR_100_VALUE,CUR_500_VALUE,CUR_1000_VALUE,CASH_INDENT_AMOUNT,STATUS from RECON_CASH_INDENT_TEMP";
            Query = Query + " WHERE STATUS <> 'CASH REQ' and PLAN_DT_UPLOAD = CONVERT (date,'" + CashLoadDate + "',103)";
            Query = Query + " AND ATM_ID IN ";
            Query = Query + " (SELECT TERMINAL_ID FROM RECON_CONFIG_TERMINAL ";
            Query = Query + " WHERE REGION_ID = '" + ddlRegion + "'";
            Query = Query + " AND AGENCY_ID = '" + ddlAgent + "')";
            Write(PageName + "Calling BindGridFileNameDetail():Query[" + Query + "]");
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
            Gv.DataSource = dt;
            Gv.DataBind();
        }
        public void GridPopulation(GridView Gv, string CashLoadDate, string ddlRegion, string ddlAgent, string PageName)
        {
            DataTable dt = new DataTable();
            if ((HttpContext.Current.Session["General_DB"].ToString()) == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                string Query = "SELECT FIN_ID,SERIAL_NO,ORDER_NUMBER,ATM_ID,ATM_LOCATION,PLAN_DT_WDL,PLAN_DT_UPLOAD,DT_OF_LAST_CASH_LOAD,FEEDER_BRANCH,TYPE,PP_100,PP_500,PRESENT_CASH_POSTION,AVERAGE_100,AVERAGE_500,AVG_DAILY_DISP,CUR_100_COUNT,CUR_500_COUNT,CUR_1000_COUNT,CUR_100_VALUE,CUR_500_VALUE,CUR_1000_VALUE,CASH_INDENT_AMOUNT,STATUS from RECON_CASH_INDENT_TEMP WHERE STATUS = 'CASH REQ' AND PLAN_DT_UPLOAD = '" + CashLoadDate + "' AND ATM_ID IN (SELECT TERMINAL_ID FROM RECON_CONFIG_TERMINAL WHERE REGION_ID = '" + ddlRegion + "' AND AGENCY_ID = '" + ddlAgent + "')";
                Write(PageName + "Calling BindGridFileNameDetail():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
                //========================================================================
                //string Query = "SELECT FIN_ID,SERIAL_NO,ORDER_NUMBER,ATM_ID,ATM_LOCATION,PLAN_DT_WDL,PLAN_DT_UPLOAD,DT_OF_LAST_CASH_LOAD,FEEDER_BRANCH,TYPE,PP_100,PP_500,PRESENT_CASH_POSTION,AVERAGE_100,AVERAGE_500,AVG_DAILY_DISP,CUR_100_COUNT,CUR_500_COUNT,CUR_1000_COUNT,CUR_100_VALUE,CUR_500_VALUE,CUR_1000_VALUE,CASH_INDENT_AMOUNT,STATUS from RECON_CASH_INDENT_TEMP";
                //Query = Query + " WHERE STATUS = 'CASH REQ' AND PLAN_DT_UPLOAD = '" + CashLoadDate + "'";
                //Query = Query + " AND ATM_ID IN ";
                //Query = Query + " (SELECT TERMINAL_ID FROM RECON_CONFIG_TERMINAL ";
                //Query = Query + " WHERE REGION_ID = '" + ddlRegion + "'";
                //Query = Query + " AND AGENCY_ID = '" + ddlAgent + "')";
                //Write(PageName + "Calling BindGridFileNameDetail():Query[" + Query + "]");
                //DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            else if ((HttpContext.Current.Session["General_DB"].ToString()) == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                string Query = "SELECT FIN_ID,SERIAL_NO,ORDER_NUMBER,ATM_ID,ATM_LOCATION,PLAN_DT_WDL,PLAN_DT_UPLOAD,DT_OF_LAST_CASH_LOAD,FEEDER_BRANCH,TYPE,PP_100,PP_500,PRESENT_CASH_POSTION,AVERAGE_100,AVERAGE_500,AVG_DAILY_DISP,CUR_100_COUNT,CUR_500_COUNT,CUR_1000_COUNT,CUR_100_VALUE,CUR_500_VALUE,CUR_1000_VALUE,CASH_INDENT_AMOUNT,STATUS from RECON_CASH_INDENT_TEMP";
                Query = Query + " WHERE STATUS = 'CASH REQ' AND PLAN_DT_UPLOAD = '" + CashLoadDate + "'";
                Query = Query + " AND ATM_ID IN ";
                Query = Query + " (SELECT TERMINAL_ID FROM RECON_CONFIG_TERMINAL ";
                Query = Query + " WHERE REGION_ID = '" + ddlRegion + "'";
                Query = Query + " AND AGENCY_ID = '" + ddlAgent + "')";
                Write(PageName + "Calling BindGridFileNameDetail():Query[" + Query + "]");
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }
            Gv.DataSource = dt;
            Gv.DataBind();
        }
        public void GridPopulation1(GridView Gv, string CashLoadDate, string ddlRegion, string ddlAgent, string PageName)
        {
            DataTable dt = new DataTable();
            string Query = "SELECT FIN_ID,SERIAL_NO,ORDER_NUMBER,ATM_ID,ATM_LOCATION,PLAN_DT_WDL,PLAN_DT_UPLOAD,DT_OF_LAST_CASH_LOAD,FEEDER_BRANCH,TYPE,PP_100,PP_500,PRESENT_CASH_POSTION,AVERAGE_100,AVERAGE_500,AVG_DAILY_DISP,CUR_100_COUNT,CUR_500_COUNT,CUR_1000_COUNT,CUR_100_VALUE,CUR_500_VALUE,CUR_1000_VALUE,CASH_INDENT_AMOUNT,STATUS from RECON_CASH_INDENT_TEMP";
            Query = Query + " WHERE STATUS <> 'CASH REQ' AND PLAN_DT_UPLOAD = CONVERT (date,'" + CashLoadDate + "',103)";
            Query = Query + " AND ATM_ID IN ";
            Query = Query + " (SELECT TERMINAL_ID from RECON_CONFIG_TERMINAL ";
            Query = Query + " WHERE REGION_ID = '" + ddlRegion + "'";
            Query = Query + " AND AGENCY_ID = '" + ddlAgent + "')";
            Write(PageName + "Calling BindGridFileNameDetail():Query[" + Query + "]");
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
            Gv.DataSource = dt;
            Gv.DataBind();
        }
        public SqlDataReader ButtonProcess_FeederBranch(string FinId, string Region)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT FEEDER_BRANCH FROM RECON_CONFIG_REGION WHERE REGION_NAME LIKE '" + Region + "' AND fin_id = '" + FinId + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader ButtonProcess_FeederBranch1(string FinId, string Region)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            //Query = "SELECT FEEDER_BRANCH FROM RECON_CONFIG_REGION WHERE UPPER(REGION_NAME) LIKE '" + Region + "' AND fin_id = '" + FinId + "'";
            Query = "SELECT FEEDER_BRANCH FROM RECON_CONFIG_REGION WHERE REGION_NAME LIKE '" + Region + "' AND fin_id = '" + FinId + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader ButtonProcess_ATMList(string FinId, string Region, string Agent)
        {
            string Query1 = string.Empty;
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            //Query1 = "SELECT ATM_ID ATM_ID,max(run_DATE) run_DATE FROM RECON_ATMPP_TEMP WHERE fin_id = '" + FinId + "'";
            //Query = Query1 + " and ATM_ID in (SELECT TERMINAL_ID FROM RECON_CONFIG_TERMINAL WHERE UPPER(REGION_ID) LIKE '" + Region + "' and UPPER(AGENCY_ID) LIKE '" + Agent + "' AND fin_id = '" + FinId + "')  group by ATM_ID ";
            Query1 = "SELECT ATM_ID ATM_ID,max(run_DATE) run_DATE FROM RECON_ATMPP_TEMP WHERE fin_id = '" + FinId + "'";
            Query = Query1 + " and ATM_ID in (SELECT TERMINAL_ID FROM RECON_CONFIG_TERMINAL WHERE REGION_ID LIKE '" + Region + "' and AGENCY_ID LIKE '" + Agent + "' AND fin_id = '" + FinId + "')  group by ATM_ID ";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader ButtonProcess_ATMList1(string FinId, string Region, string Agent)
        {
            string Query1 = string.Empty;
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            //Query1 = "SELECT ATM_ID ATM_ID,max(run_DATE) run_DATE FROM RECON_ATMPP_TEMP WHERE fin_id = '" + FinId + "'";
            //Query = Query1 + " and ATM_ID in (SELECT TERMINAL_ID FROM RECON_CONFIG_TERMINAL WHERE UPPER(REGION_ID) LIKE '" + Region + "' and UPPER(AGENCY_ID) LIKE '" + Agent + "' AND fin_id = '" + FinId + "')  group by ATM_ID ";
            Query1 = "SELECT ATM_ID ATM_ID,max(run_DATE) run_DATE FROM RECON_ATMPP_TEMP WHERE fin_id = '" + FinId + "'";
            Query = Query1 + " and ATM_ID in (SELECT TERMINAL_ID FROM RECON_CONFIG_TERMINAL WHERE REGION_ID LIKE '" + Region + "' and AGENCY_ID LIKE '" + Agent + "' AND fin_id = '" + FinId + "')  group by ATM_ID ";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader ButtonProcess_terminalLocation(string FinId, string aryATMList)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT TERMINAL_LOC FROM RECON_CONFIG_TERMINAL WHERE fin_id = '" + FinId + "' AND TERMINAL_ID = '" + aryATMList + "' ";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader ButtonProcess_terminalLocation1(string FinId, string aryATMList)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT TERMINAL_LOC FROM RECON_CONFIG_TERMINAL WHERE fin_id = '" + FinId + "' AND TERMINAL_ID = '" + aryATMList + "' ";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader ButtonProcess_avgDateCnt(string FinId, string aryATMList, string CashLoadDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('AMOUNT_SOURCE,fin_id,TERMINAL_ID,TXN_SETTLED_DATE','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT SUM(AMOUNT_SOURCE) AS AMOUNT_SOURCE,SUM(CASE WHEN AMOUNT_SOURCE % 500 = 0 THEN 5 ELSE FLOOR(AMOUNT_SOURCE%500/100) END) AS NOTE_100,SUM(CASE WHEN AMOUNT_SOURCE % 500 = 0 THEN FLOOR(((AMOUNT_SOURCE - 500)/500)) ELSE FLOOR(AMOUNT_SOURCE/500) END) AS NOTE_500,(sum(CASE WHEN AMOUNT_SOURCE % 500 = 0 THEN FLOOR(((AMOUNT_SOURCE - 500)/500)) ELSE FLOOR(AMOUNT_SOURCE/500) END)* 500) + (SUM(CASE WHEN AMOUNT_SOURCE % 500 = 0 THEN 5 ELSE FLOOR(AMOUNT_SOURCE%500/100) END) *100) as TOTAL" + Query1 + " WHERE fin_id = '" + FinId + "' and TERMINAL_ID = '" + aryATMList + "' and TXN_SETTLED_DATE between convert(datetime,'" + CashLoadDate + "',103)-7 and convert(datetime,'" + CashLoadDate + "',103)";
            return DAL.ReturnReader(Query, CommandType.Text);

            //FinId = HttpContext.Current.Session["FinID"].ToString();
            //SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            //Query = "SELECT SUM(AMOUNT_SOURCE) AS AMOUNT_SOURCE,SUM(CASE WHEN AMOUNT_SOURCE % 500 = 0 THEN 5 ELSE FLOOR(AMOUNT_SOURCE%500/100) END) AS NOTE_100,SUM(CASE WHEN AMOUNT_SOURCE % 500 = 0 THEN FLOOR(((AMOUNT_SOURCE - 500)/500)) ELSE FLOOR(AMOUNT_SOURCE/500) END) AS NOTE_500,(sum(CASE WHEN AMOUNT_SOURCE % 500 = 0 THEN FLOOR(((AMOUNT_SOURCE - 500)/500)) ELSE FLOOR(AMOUNT_SOURCE/500) END)* 500) + (SUM(CASE WHEN AMOUNT_SOURCE % 500 = 0 THEN 5 ELSE FLOOR(AMOUNT_SOURCE%500/100) END) *100) as TOTAL  from SWITCH_HIST_VIEW WHERE fin_id = '" + FinId + "' and TERMINAL_ID = '" + aryATMList + "' and TXN_SETTLED_DATE between convert(datetime,'" + CashLoadDate + "',103)-7 and convert(datetime,'" + CashLoadDate + "',103)";
            //return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader ButtonProcess_avgDateCnt1(string FinId, string aryATMList, string CashLoadDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('AMOUNT_SOURCE,fin_id,TERMINAL_ID,TXN_SETTLED_DATE','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT SUM(AMOUNT_SOURCE) AS AMOUNT_SOURCE,SUM(CASE WHEN AMOUNT_SOURCE % 500 = 0 THEN 5 ELSE FLOOR(AMOUNT_SOURCE%500/100) END) AS NOTE_100,SUM(CASE WHEN AMOUNT_SOURCE % 500 = 0 THEN FLOOR(((AMOUNT_SOURCE - 500)/500)) ELSE FLOOR(AMOUNT_SOURCE/500) END) AS NOTE_500,(sum(CASE WHEN AMOUNT_SOURCE % 500 = 0 THEN FLOOR(((AMOUNT_SOURCE - 500)/500)) ELSE FLOOR(AMOUNT_SOURCE/500) END)* 500) + (SUM(CASE WHEN AMOUNT_SOURCE % 500 = 0 THEN 5 ELSE FLOOR(AMOUNT_SOURCE%500/100) END) *100) as TOTAL" + Query1 + " WHERE fin_id = '" + FinId + "' and TERMINAL_ID = '" + aryATMList + "' and TXN_SETTLED_DATE between convert(datetime,'" + CashLoadDate + "',103)-7 and convert(datetime,'" + CashLoadDate + "',103)";
            return DAL.ReturnReader(Query, CommandType.Text);

            //FinId = HttpContext.Current.Session["FinID"].ToString();
            //OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            //Query = "SELECT SUM(AMOUNT_SOURCE) AS AMOUNT_SOURCE,SUM(CASE WHEN AMOUNT_SOURCE % 500 = 0 THEN 5 ELSE FLOOR(AMOUNT_SOURCE%500/100) END) AS NOTE_100,SUM(CASE WHEN AMOUNT_SOURCE % 500 = 0 THEN FLOOR(((AMOUNT_SOURCE - 500)/500)) ELSE FLOOR(AMOUNT_SOURCE/500) END) AS NOTE_500,(sum(CASE WHEN AMOUNT_SOURCE % 500 = 0 THEN FLOOR(((AMOUNT_SOURCE - 500)/500)) ELSE FLOOR(AMOUNT_SOURCE/500) END)* 500) + (SUM(CASE WHEN AMOUNT_SOURCE % 500 = 0 THEN 5 ELSE FLOOR(AMOUNT_SOURCE%500/100) END) *100) as TOTAL  from SWITCH_HIST_VIEW WHERE fin_id = '" + FinId + "' and TERMINAL_ID = '" + aryATMList + "' and TXN_SETTLED_DATE between convert(datetime,'" + CashLoadDate + "',103)-7 and convert(datetime,'" + CashLoadDate + "',103)";
            //return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader ButtonProcess_PP_NOTE_100(string FinId, string aryATMList)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "select ATMPP_TRAY1,ATMPP_TRAY2 from recon_atmpp_temp  WHERE fin_id = '" + FinId + "' and ATM_ID = '" + aryATMList + "' and RUN_DATE = (select MAX(RUN_DATE) from RECON_ATMPP_TEMP)";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader ButtonProcess_PP_NOTE_1001(string FinId, string aryATMList)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "select ATMPP_TRAY1,ATMPP_TRAY2 from recon_atmpp_temp  WHERE fin_id = '" + FinId + "' and ATM_ID = '" + aryATMList + "' and RUN_DATE = (select MAX(RUN_DATE) from RECON_ATMPP_TEMP)";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public string ManipulateForecasting_Insert(string FinId, string aryATMList, string CashloadDate, string FeederBranch, int PP_NOTE_100, int PP_NOTE_500, int NOTE_100, int NOTE_500, int REQ_100, int REQ_500, int REQ_100_Mul, int REQ_500_Mul, string cashReq)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    string Query1 = string.Empty;
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    string Msg = string.Empty;
                    int count = 0;
                    Query1 = "INSERT INTO RECON_CASH_INDENT_TEMP (FIN_ID,SERIAL_NO, ORDER_NUMBER, ATM_ID, ATM_LOCATION, PLAN_DT_WDL,PLAN_DT_UPLOAD, DT_OF_LAST_CASH_LOAD, FEEDER_BRANCH,TYPE,PP_100,PP_500,PRESENT_CASH_POSTION,AVERAGE_100,AVERAGE_500,AVG_DAILY_DISP,CUR_100_COUNT,CUR_500_COUNT,CUR_1000_COUNT,CUR_100_VALUE,CUR_500_VALUE,CUR_1000_VALUE,CASH_INDENT_AMOUNT,STATUS) ";
                    Query = Query1 + "SELECT '" + FinId + "',1,1,'" + aryATMList + "','' ,convert(date,'" + CashloadDate + "',103),convert(date,'" + CashloadDate + "',103),'','" + FeederBranch + "','REPL','" + PP_NOTE_100 + "','" + PP_NOTE_500 + "',(" + PP_NOTE_100 + " * 100) + (" + PP_NOTE_500 + " * 500),'" + NOTE_100 + "','" + NOTE_500 + "',(" + NOTE_100 + "* 100) + (" + NOTE_500 + " * 500),'" + REQ_100 + "','" + REQ_500 + "',0," + REQ_100_Mul + "," + REQ_500_Mul + ",0,(" + REQ_100 + " * 100) + (" + REQ_500 + " * 500)  ,'" + cashReq + "'";
                    Msg = "Forecasting Details Insert Successfully";
                    count = DAL.ExecuteDML(Query, CommandType.Text);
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
                    string Query1 = string.Empty;
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    string Msg = string.Empty;
                    int count = 0;
                    Query1 = "INSERT INTO RECON_CASH_INDENT_TEMP (FIN_ID,SERIAL_NO, ORDER_NUMBER, ATM_ID, ATM_LOCATION, PLAN_DT_WDL,PLAN_DT_UPLOAD, DT_OF_LAST_CASH_LOAD, FEEDER_BRANCH,TYPE,PP_100,PP_500,PRESENT_CASH_POSTION,AVERAGE_100,AVERAGE_500,AVG_DAILY_DISP,CUR_100_COUNT,CUR_500_COUNT,CUR_1000_COUNT,CUR_100_VALUE,CUR_500_VALUE,CUR_1000_VALUE,CASH_INDENT_AMOUNT,STATUS) ";
                    Query = Query1 + "SELECT '" + FinId + "',1,1,'" + aryATMList + "','' ,convert(date,'" + CashloadDate + "',103),convert(date,'" + CashloadDate + "',103),'','" + FeederBranch + "','REPL','" + PP_NOTE_100 + "','" + PP_NOTE_500 + "',(" + PP_NOTE_100 + " * 100) + (" + PP_NOTE_500 + " * 500),'" + NOTE_100 + "','" + NOTE_500 + "',(" + NOTE_100 + "* 100) + (" + NOTE_500 + " * 500),'" + REQ_100 + "','" + REQ_500 + "',0," + REQ_100_Mul + "," + REQ_500_Mul + ",0,(" + REQ_100 + " * 100) + (" + REQ_500 + " * 500)  ,'" + cashReq + "'";
                    Msg = "Forecasting Details Insert Successfully";
                    count = DAL.ExecuteDML(Query, CommandType.Text);
                    return Msg;
                }
                catch (Exception ex)
                {
                    DAL.RollbackTransaction();
                    return ex.Message.ToString();
                }
            }
        }
        public SqlDataReader boolValidation(string FinId, string CashLoadDate, string Region, string Agent)
        {
            string Query1, Query2 = string.Empty;
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            //db.SqlCmd.CommandText = "SELECT ATM_ID FROM RECON_CASH_INDENT_TEMP WHERE plan_dt_upload = convert(date,'" + txtCashLoadDate.Text + "',103) and ATM_ID IN ";
            //db.SqlCmd.CommandText = db.SqlCmd.CommandText + "(SELECT TERMINAL_ID FROM RECON_TERMINAL_CONFIG WHERE UPPER(REGION_ID) LIKE '" + ddlRegion.SelectedItem.ToString().ToUpper() + "' and UPPER(AGENCY_ID) LIKE '" + ddlAgent.SelectedItem.ToString().ToUpper() + "' AND fin_id = '" + Session["FinID"].ToString() + "')";
            Query1 = "SELECT ATM_ID FROM RECON_CASH_INDENT_TEMP WHERE plan_dt_upload = convert(date,'" + CashLoadDate + "',103) and ATM_ID IN ";
            Query2 = Query1 + "(SELECT TERMINAL_ID FROM RECON_TERMINAL_CONFIG WHERE UPPER(REGION_ID) LIKE '" + Region + "' and UPPER(AGENCY_ID) LIKE '" + Agent + "' AND fin_id = '" + FinId + "')";
            Query = Query1 + Query2;
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_boolValidation(string FinId, string CashLoadDate, string Region, string Agent)
        {
            string Query1, Query2 = string.Empty;
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            //db.SqlCmd.CommandText = "SELECT ATM_ID FROM RECON_CASH_INDENT_TEMP WHERE plan_dt_upload = convert(date,'" + txtCashLoadDate.Text + "',103) and ATM_ID IN ";
            //db.SqlCmd.CommandText = db.SqlCmd.CommandText + "(SELECT TERMINAL_ID FROM RECON_TERMINAL_CONFIG WHERE UPPER(REGION_ID) LIKE '" + ddlRegion.SelectedItem.ToString().ToUpper() + "' and UPPER(AGENCY_ID) LIKE '" + ddlAgent.SelectedItem.ToString().ToUpper() + "' AND fin_id = '" + Session["FinID"].ToString() + "')";
            Query1 = "SELECT ATM_ID FROM RECON_CASH_INDENT_TEMP WHERE plan_dt_upload = convert(date,'" + CashLoadDate + "',103) and ATM_ID IN ";
            Query2 = Query1 + "(SELECT TERMINAL_ID FROM RECON_TERMINAL_CONFIG WHERE UPPER(REGION_ID) LIKE '" + Region + "' and UPPER(AGENCY_ID) LIKE '" + Agent + "' AND fin_id = '" + FinId + "')";
            Query = Query1 + Query2;
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public bool checkboolValidation(string FinId, string CashLoadDate, string Region, string Agent)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                string Query1, Query2 = string.Empty;
                FinId = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    Query1 = "SELECT ATM_ID FROM RECON_CASH_INDENT_TEMP WHERE plan_dt_upload = convert(date,'" + CashLoadDate + "',103) and ATM_ID IN ";
                    Query2 = Query1 + "(SELECT TERMINAL_ID FROM RECON_TERMINAL_CONFIG WHERE UPPER(REGION_ID) LIKE '" + Region + "' and UPPER(AGENCY_ID) LIKE '" + Agent + "' AND fin_id = '" + FinId + "')";
                    Query = Query1 + Query2;
                    if (DAL.ReturnScalar(Query, CommandType.Text) == "0")
                        return false;
                    else
                        return true;
                }
                catch (Exception ex)
                {

                    ex.ToString();
                    return false;
                }
            }
            else
            {
                string Query1, Query2 = string.Empty;
                FinId = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                try
                {
                    Query1 = "SELECT ATM_ID FROM RECON_CASH_INDENT_TEMP WHERE plan_dt_upload = convert(date,'" + CashLoadDate + "',103) and ATM_ID IN ";
                    Query2 = Query1 + "(SELECT TERMINAL_ID FROM RECON_TERMINAL_CONFIG WHERE UPPER(REGION_ID) LIKE '" + Region + "' and UPPER(AGENCY_ID) LIKE '" + Agent + "' AND fin_id = '" + FinId + "')";
                    Query = Query1 + Query2;
                    if (DAL.ReturnScalar(Query, CommandType.Text) == "0")
                        return false;
                    else
                        return true;
                }
                catch (Exception ex)
                {
                    ex.ToString();
                    return false;
                }
            }
        }
        public string DateConversion(string dateInputFormat, string dateInput, string dateOutputFormat)
        {
            string dateOutput = dateInput;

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
    }

    public class BL_Task_CashtallyingProcess : ActivityLog
    {
        string Query;
        public BL_Task_CashtallyingProcess()
        {
            Query = string.Empty;
        }
        public OracleDataReader Oracle_TerminlPopulate(string FinId, string PageName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT TERMINAL_NAME,TERMINAL_ID FROM RECON_CONFIG_TERMINAL WHERE FIN_ID = '" + FinId.Trim() + "' ORDER BY TERMINAL_ID";
            Write(PageName + "Calling BindBankInformation():Query[" + Query + "]");
            Write(PageName + ":- BindBankInformation() in Dropdownlist Completed...");
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader TerminlPopulate(string FinId, string PageName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT REPLACE(TERMINAL_ID,'HBHB','00') AS TERMINAL_ID ,REPLACE(TERMINAL_NAME,'HBHB','00') AS TERMINAL_NAME FROM RECON_CONFIG_TERMINAL WHERE FIN_ID = '" + FinId.Trim() + "' ORDER BY TERMINAL_ID";
            Write(PageName + "Calling BindBankInformation():Query[" + Query + "]");
            Write(PageName + ":- BindBankInformation() in Dropdownlist Completed...");
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public string TerminaDetails(string FinId, string ATMID, string settleDT)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                FinId = HttpContext.Current.Session["FinID"].ToString();
                string Msg = string.Empty;
                int count = 0;
                Query = "DELETE RECON_CT_TERMINAL WHERE BUSINESS_DATE = '" + settleDT + "' AND ATM_ID = '" + ATMID + "' and fin_id = '" + FinId.Trim() + "'";
                Msg = "Forecasting Details Updated Successfully";
                count = DAL.ExecuteDML(Query, CommandType.Text);
                return Msg;
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                FinId = HttpContext.Current.Session["FinID"].ToString();
                string Msg = string.Empty;
                int count = 0;
                Query = "DELETE RECON_CT_TERMINAL WHERE BUSINESS_DATE = '" + settleDT + "' AND ATM_ID = '" + ATMID + "' and fin_id = '" + FinId.Trim() + "'";
                Msg = "Forecasting Details Updated Successfully";
                count = DAL.ExecuteDML(Query, CommandType.Text);
                return Msg;
            }
        }
        public SqlDataReader TerminaDetails1(string FinId, string ATMID)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT TERMINAL_LOC FROM RECON_CONFIG_TERMINAL WHERE FIN_ID = '" + FinId.Trim() + "' AND TERMINAL_ID = '" + ATMID + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_TerminaDetails1(string FinId, string ATMID)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT TERMINAL_LOC FROM RECON_CONFIG_TERMINAL WHERE FIN_ID = '" + FinId.Trim() + "' AND TERMINAL_ID = '" + ATMID + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader TerminaDetails2(string FinId, string ATMID, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string Query1 = string.Empty;
            Query1 = "select RESERVE_13 as CLOSING_BALANCE from HOST_HIST_VIEW WHERE fin_id = '" + FinId.Trim() + "' and  TXN_SETTLED_DATE = '" + settleDT + "'  and TERMINAL_ID = '" + ATMID + "' ";
            Query = Query1 + " and refnum = (select max(refnum) from HOST_HIST_VIEW WHERE fin_id = '" + FinId.Trim() + "' and  TXN_SETTLED_DATE = '" + settleDT + "'  and TERMINAL_ID = '" + ATMID + "'  and HOST_REVERSAL_CODE is null )";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_TerminaDetails2(string FinId, string ATMID, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query1 = string.Empty;
            Query1 = "select RESERVE_13 as CLOSING_BALANCE from HOST_HIST_VIEW WHERE fin_id = '" + FinId.Trim() + "' and  TXN_SETTLED_DATE = '" + settleDT + "'  and TERMINAL_ID = '" + ATMID + "' ";
            Query = Query1 + " and refnum = (select max(refnum) from HOST_HIST_VIEW WHERE fin_id = '" + FinId.Trim() + "' and  TXN_SETTLED_DATE = '" + settleDT + "'  and TERMINAL_ID = '" + ATMID + "'  and HOST_REVERSAL_CODE is null )";
            return DAL.ReturnReader(Query, CommandType.Text);
        }


        public string CashTallying(string CTFromDate, string CTToDate, string TerminalId)
        {
            string Msg = string.Empty;
            string Query = string.Empty;
            Query = "PROC_CASH_TALLYING_PROCESS";



            if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
            {

                try
                {
                }
                catch (Exception Ex)
                {
                    Write("Exception in Procedure : " + Query + Ex.ToString());
                }
            }
            else if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "2")
            {
                try
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    SqlParameter[] param = new SqlParameter[6];
                    param[0] = new SqlParameter("@FinId", HttpContext.Current.Session["FinID"].ToString());
                    param[1] = new SqlParameter("@PFinId", HttpContext.Current.Session["FinID"].ToString());
                    param[2] = new SqlParameter("@CTFromDate", CTFromDate);
                    param[3] = new SqlParameter("@CTToDate", CTToDate);
                    param[4] = new SqlParameter("@TerminalId", TerminalId);
                    param[5] = new SqlParameter("@OutMsg", SqlDbType.VarChar, 500);
                    param[5].Direction = ParameterDirection.Output;
                    DAL.ExecuteDML(Query, CommandType.StoredProcedure, param);
                    Write(Query + " Procedure Execution is completed");
                    Msg = param[5].Value.ToString();
                    Write("Msg : " + Msg);
                }
                catch (Exception Ex)
                {
                    Write("Exception in Procedure : " + Query + Ex.ToString());
                }
            }

            return Msg;

        }

        public void GridCashtallyingStatus(GridView gv, string Terminal, string CTStatus, string FromDate, string Todate)
        {

            DataTable dt = new DataTable();
            HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
            }

            if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT TERMINAL_ID,PROCESS_DATE,FROM_DATE,TO_DATE,O_BALANCE,CASH_LOAD,C_BALANCE,REFERENCE_NO,SUCCESS_TXN_AMT,SUCCESS_TXN_CNT,SUSPECT_TXN_AMT,SUSPECT_TXN_CNT,FAILURE_TXN_AMT,FAILURE_TXN_CNT,GL_BALANCE,SHORT_EXCESS,STATUS FROM RECON_CT_TERMINAL WHERE FIN_ID='" + HttpContext.Current.Session["FinID"].ToString() + "' AND FROM_DATE='" + FromDate + "' AND TO_DATE='" + Todate + "'";
                if (Terminal != "")
                {
                    Query = Query + " AND TERMINAL_ID IN (" + Terminal + ")";
                }
                if (CTStatus != "")
                {
                    Query = Query + " AND STATUS = '" + CTStatus + "'";
                }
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


        //public Boolean TerminaDetails(string settleDT)
        //{

        //    try
        //    {
        //        string qry = "";
        //        string ATMID = "";
        //        double Amount = 0;
        //        double CashLoad = 0;
        //        double Success = 0;
        //        double Suspected = 0;
        //        double SuccessCnt = 0;
        //        double SuspectedCnt = 0;
        //        double GLBalance = 0;
        //        double ShortExcess = 0;
        //        int processCnt = 0;
        //        string ATMLoc = "";

        //        int count = 0;
        //        for (int cntFiles = 0; cntFiles < cblTerminalID.Items.Count; cntFiles++)
        //        {
        //            if (cblTerminalID.Items[cntFiles].Selected == true)
        //            {
        //                Amount = 0;
        //                CashLoad = 0;
        //                Success = 0;
        //                Suspected = 0;
        //                SuccessCnt = 0;
        //                SuspectedCnt = 0;
        //                GLBalance = 0;
        //                ShortExcess = 0;
        //                ATMID = cblTerminalID.Items[cntFiles].Text;

        //                //db.SqlCmd.CommandText = "DELETE RECON_TERMINAL_DETAIL WHERE BUSINESS_DATE = '" + settleDT + "' AND ATM_ID = '" + ATMID + "' and fin_id = '" + Session["FinID"].ToString() + "'";
        //                //count = 0;
        //                //count = db.SqlCmd.ExecuteNonQuery();
        //                //activityLog.Write("Rows Affected : " + count + " : " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
        //                ////db.SqlCmd.Dispose();
        //                //db.SqlCommmandDispose();
        //                Msg = ObjCTP.TerminaDetails(HttpContext.Current.Session["FinID"].ToString(), ATMID, settleDT);

        //                db.SqlCmd.CommandText = "INSERT INTO RECON_TERMINAL_DETAIL (ATM_ID, BUSINESS_DATE, TRMINAL_Time, O_BALANCE, CASH_LOAD, C_BALANCE, REFERENCE_NO,FIN_ID) SELECT DISTINCT(atm_ID),'" + settleDT + "','000000',C_BALANCE-SHART_EXCESS,'0','0','0',FIN_ID FROM RECON_TERMINAL_DETAIL WHERE BUSINESS_DATE = dateadd(day,-1,'" + settleDT + "' )  AND ATM_ID = '" + ATMID + "' and fin_id = '" + Session["FinID"].ToString() + "'";
        //                count = 0;
        //                count = db.SqlCmd.ExecuteNonQuery();
        //                activityLog.Write("Rows Affected : " + count + " : " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
        //                db.SqlCommmandDispose();
        //                if (count == 0)
        //                {
        //                    db.SqlCmd.CommandText = "INSERT INTO RECON_TERMINAL_DETAIL (ATM_ID, BUSINESS_DATE, TRMINAL_Time, O_BALANCE, CASH_LOAD, C_BALANCE, REFERENCE_NO,FIN_ID) SELECT '" + ATMID + "','" + settleDT + "','000000','0','0','0','0','" + Session["FinID"].ToString() + "'";
        //                    count = 0;
        //                    count = db.SqlCmd.ExecuteNonQuery();
        //                    activityLog.Write("Rows Affected : " + count + " : " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
        //                    db.SqlCommmandDispose();
        //                }
        //                processCnt = processCnt + 1;
        //                db.SqlCmd.CommandText = "select sum(AMT_REPLENISHED) as AMT_REPLENISHED  from RECON_AGENT_C3R_LOAD WHERE fin_id = '" + Session["FinID"].ToString() + "' and  LOAD_DATE =  '" + settleDT + "'  and ATM_ID = '" + ATMID + "'";
        //                SqlDataReader drFetchData = db.SqlCmd.ExecuteReader();
        //                while (drFetchData.Read())
        //                {
        //                    if (drFetchData["AMT_REPLENISHED"].ToString() != "")
        //                    {
        //                        Amount = Amount + Convert.ToDouble(drFetchData["AMT_REPLENISHED"].ToString());
        //                        CashLoad = CashLoad + Convert.ToDouble(drFetchData["AMT_REPLENISHED"].ToString());
        //                    }
        //                }
        //                drFetchData.Dispose();
        //                drFetchData.Close();
        //                db.SqlCommmandDispose();

        //                //db.SqlCmd.CommandText = "SELECT TERMINAL_LOC FROM RECON_TERMINAL_CONFIG WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND TERMINAL_ID = '" + ATMID + "'";
        //                //drFetchData = db.SqlCmd.ExecuteReader();
        //                //ATMLoc = "";
        //                //if (drFetchData.Read())
        //                //{
        //                //    if (drFetchData["TERMINAL_LOC"].ToString() != "")
        //                //    {
        //                //        ATMLoc = drFetchData["TERMINAL_LOC"].ToString();
        //                //    }
        //                //}
        //                //drFetchData.Dispose();
        //                //drFetchData.Close();
        //                //db.SqlCommmandDispose();
        //                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
        //                {
        //                    OracleDataReader drFetchData = ObjCTP.Oracle_TerminaDetails1(HttpContext.Current.Session["FinID"].ToString(), ATMID);
        //                    if (drFetchData.Read())
        //                    {
        //                        ATMLoc = drFetchData["TERMINAL_LOC"].ToString();
        //                    }
        //                    drFetchData.Dispose();
        //                    drFetchData.Close();
        //                }
        //                else
        //                {
        //                    SqlDataReader drFetchData = ObjCTP.TerminaDetails1(HttpContext.Current.Session["FinID"].ToString(), ATMID);
        //                    if (drFetchData.Read())
        //                    {
        //                        ATMLoc = drFetchData["TERMINAL_LOC"].ToString();
        //                    }
        //                    drFetchData.Dispose();
        //                    drFetchData.Close();
        //                }

        //                ////qry = "select RESERVE_13 as CLOSING_BALANCE from RECON_GL_BALANCE WHERE fin_id = '" + Session["FinID"].ToString() + "' and  TXN_SETTLED_DATE = '" + settleDT + "'  and RESERVE_1 = '" + ATMID + "' and GL_ACCOUNT_NAME = 'CASH_IN_ATM'";
        //                ////qry = qry + " and refnum = (select max(refnum) from RECON_GL_BALANCE WHERE fin_id = '" + Session["FinID"].ToString() + "' and  TXN_SETTLED_DATE = '" + settleDT + "'  and RESERVE_1 = '" + ATMID + "' and GL_ACCOUNT_NAME = 'CASH_IN_ATM')";
        //                //qry = "select RESERVE_13 as CLOSING_BALANCE from HOST_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and  TXN_SETTLED_DATE = '" + settleDT + "'  and TERMINAL_ID = '" + ATMID + "' ";
        //                //qry = qry + " and refnum = (select max(refnum) from HOST_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and  TXN_SETTLED_DATE = '" + settleDT + "'  and TERMINAL_ID = '" + ATMID + "'  and HOST_REVERSAL_CODE is null )";
        //                //db.SqlCmd.CommandText = qry;
        //                //drFetchData = db.SqlCmd.ExecuteReader();
        //                //while (drFetchData.Read())
        //                //{
        //                //    if (drFetchData["CLOSING_BALANCE"].ToString() != "")
        //                //    {
        //                //        GLBalance = GLBalance + Convert.ToDouble(drFetchData["CLOSING_BALANCE"].ToString());
        //                //    }
        //                //}
        //                //drFetchData.Dispose();
        //                //drFetchData.Close();
        //                //db.SqlCommmandDispose();
        //                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
        //                {
        //                    OracleDataReader drFetchData = ObjCTP.Oracle_TerminaDetails2(HttpContext.Current.Session["FinID"].ToString(), ATMID, settleDT);
        //                    while (drFetchData.Read())
        //                    {
        //                        if (drFetchData["CLOSING_BALANCE"].ToString() != "")
        //                        {
        //                            GLBalance = GLBalance + Convert.ToDouble(drFetchData["CLOSING_BALANCE"].ToString());
        //                        }
        //                    }
        //                    drFetchData.Dispose();
        //                    drFetchData.Close();
        //                }
        //                else
        //                {
        //                    SqlDataReader drFetchData = ObjCTP.TerminaDetails2(HttpContext.Current.Session["FinID"].ToString(), ATMID, settleDT);
        //                    while (drFetchData.Read())
        //                    {
        //                        if (drFetchData["CLOSING_BALANCE"].ToString() != "")
        //                        {
        //                            GLBalance = GLBalance + Convert.ToDouble(drFetchData["CLOSING_BALANCE"].ToString());
        //                        }
        //                    }
        //                    drFetchData.Dispose();
        //                    drFetchData.Close();
        //                }


        //                //Success Transactions  On us
        //                qry = "select 'SWITCH' as ENTITY,sum(AMOUNT_SOURCE) as AMOUNT_SOURCE,count(AMOUNT_SOURCE) COUNT  from SWITCH_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and TXN_SETTLED_DATE =  '" + settleDT + "'  and TERMINAL_ID = '" + ATMID + "' and SW_REVERSAL_CODE is null and sw_response_code in (0,1)";
        //                qry = qry + " and NETWORK_NAME = '" + Session["FinName"].ToString() + "'";
        //                qry = qry + " and ACQ_ISS_FLAG = 'I'";
        //                qry = qry + " and STATUS2 = 'M'";
        //                qry = qry + " and STATUS4 = 'M'";
        //                qry = qry + " and ej_response_code in (0,1)";
        //                //Success Transactions Off us
        //                qry = qry + " union all ";
        //                qry = qry + "select 'SWITCH' as ENTITY,sum(AMOUNT_SOURCE) as AMOUNT_SOURCE,count(AMOUNT_SOURCE) COUNT  from SWITCH_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and TXN_SETTLED_DATE =  '" + settleDT + "'  and TERMINAL_ID = '" + ATMID + "' and SW_REVERSAL_CODE is null and sw_response_code in (0,1)";
        //                qry = qry + " and NETWORK_NAME <> '" + Session["FinName"].ToString() + "'";
        //                qry = qry + " and ACQ_ISS_FLAG = 'A'";
        //                qry = qry + " and STATUS1 = 'M'";
        //                qry = qry + " and STATUS4 = 'M'";
        //                qry = qry + " and mem_response_code in (0)";
        //                qry = qry + " and ej_response_code in (0,1) and STATUS2 = 'M'";
        //                //HOST NOT REVERSAL
        //                //qry = qry + " union all ";
        //                //qry = qry + "select 'HOST' as ENTITY, sum(AMOUNT_SOURCE) as AMOUNT_SOURCE,count(AMOUNT_SOURCE) COUNT from HOST_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and TXN_SETTLED_DATE =  '" + settleDT + "'  and TERMINAL_ID = '" + ATMID + "' ";
        //                //qry = qry + " and NETWORK_NAME <> '" + Session["FinName"].ToString() + "'";
        //                //qry = qry + " and SW_REVERSAL_CODE IS NOT NULL AND HOST_REVERSAL_CODE IS NULL";
        //                //HOST NOT REVERSAL
        //                //qry = qry + " union all ";
        //                //qry = qry + "select 'HOST' as ENTITY, as AMOUNT_SOURCE,count(AMOUNT_SOURCE) COUNT  from HOST_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and TXN_SETTLED_DATE =  '" + settleDT + "'  and TERMINAL_ID = '" + ATMID + "' ";
        //                //qry = qry + " and NETWORK_NAME <> '" + Session["FinName"].ToString() + "'";
        //                //qry = qry + " and SW_REVERSAL_CODE IS NOT NULL AND HOST_REVERSAL_CODE IS NULL";
        //                db.SqlCmd.CommandText = qry;
        //                drFetchData = db.SqlCmd.ExecuteReader();
        //                while (drFetchData.Read())
        //                {
        //                    if (drFetchData["AMOUNT_SOURCE"].ToString() != "")
        //                    {
        //                        if (drFetchData["ENTITY"].ToString() == "SWITCH")
        //                        {
        //                            Amount = Amount - Convert.ToDouble(drFetchData["AMOUNT_SOURCE"].ToString());
        //                            Success = Success + Convert.ToDouble(drFetchData["AMOUNT_SOURCE"].ToString());
        //                            SuccessCnt = SuccessCnt + Convert.ToDouble(drFetchData["COUNT"].ToString());
        //                        }
        //                        else
        //                        {
        //                            Amount = Amount + Convert.ToDouble(drFetchData["AMOUNT_SOURCE"].ToString());
        //                            Success = Success - Convert.ToDouble(drFetchData["AMOUNT_SOURCE"].ToString());
        //                            SuccessCnt = SuccessCnt - Convert.ToDouble(drFetchData["COUNT"].ToString());
        //                        }
        //                    }
        //                }
        //                drFetchData.Dispose();
        //                drFetchData.Close();
        //                db.SqlCommmandDispose();

        //                // COMMENTED FOR DEMO
        //                //Suspected transactions On as case 1
        //                qry = "select sum(AMOUNT_SOURCE) as AMOUNT_SOURCE,count(AMOUNT_SOURCE) COUNT  from SWITCH_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and TXN_SETTLED_DATE =  '" + settleDT + "' and TERMINAL_ID = '" + ATMID + "' and SW_REVERSAL_CODE is null and sw_response_code in (0,1)";
        //                qry = qry + " and NETWORK_NAME = '" + Session["FinName"].ToString() + "'";
        //                qry = qry + " and ACQ_ISS_FLAG = 'I'";
        //                qry = qry + " and ((STATUS2 = 'M' and STATUS4  is null) or (STATUS2 = 'M' and STATUS4  is null and ej_response_code in (0,1)))";
        //                //Suspected transactions on us case 2
        //                qry = qry + " union all ";
        //                qry = qry + "select sum(AMOUNT_SOURCE) as AMOUNT_SOURCE,count(AMOUNT_SOURCE) COUNT  from SWITCH_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and TXN_SETTLED_DATE =  '" + settleDT + "' and TERMINAL_ID = '" + ATMID + "' and SW_REVERSAL_CODE is null and sw_response_code not in (0,1)";
        //                qry = qry + " and NETWORK_NAME = '" + Session["FinName"].ToString() + "'";
        //                qry = qry + " and ACQ_ISS_FLAG = 'I'";
        //                qry = qry + " and STATUS2  is null and STATUS4 = 'M'";
        //                qry = qry + " and ej_response_code in (0,1)";
        //                //Suspected transactions on us case 3
        //                qry = qry + " union all ";
        //                qry = qry + "select sum(AMOUNT_SOURCE) as AMOUNT_SOURCE,count(AMOUNT_SOURCE) COUNT  from SWITCH_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and TXN_SETTLED_DATE =  '" + settleDT + "' and TERMINAL_ID = '" + ATMID + "' and SW_REVERSAL_CODE is null and sw_response_code in (0,1)";
        //                qry = qry + " and NETWORK_NAME = '" + Session["FinName"].ToString() + "'";
        //                qry = qry + " and ACQ_ISS_FLAG = 'I'";
        //                qry = qry + " and STATUS2 = 'M' and STATUS4 = 'M'";
        //                qry = qry + " and ej_response_code not in (0,1)";
        //                //Suspected transactions Off us case 1
        //                qry = qry + " union all ";
        //                qry = qry + "select sum(AMOUNT_SOURCE) as AMOUNT_SOURCE,count(AMOUNT_SOURCE) COUNT  from SWITCH_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and TXN_SETTLED_DATE =  '" + settleDT + "' and TERMINAL_ID = '" + ATMID + "' and SW_REVERSAL_CODE is null and sw_response_code in (0,1)";
        //                qry = qry + " and NETWORK_NAME <> '" + Session["FinName"].ToString() + "'";
        //                qry = qry + " and ACQ_ISS_FLAG = 'A'";
        //                qry = qry + " and ((STATUS2 = 'M' and STATUS4  is null) or (STATUS2 = 'M' and STATUS4  is null and ej_response_code in (0,1)))";
        //                //Suspected transactions Off us case 2
        //                qry = qry + " union all ";
        //                qry = qry + "select sum(AMOUNT_SOURCE) as AMOUNT_SOURCE,count(AMOUNT_SOURCE) COUNT  from SWITCH_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and TXN_SETTLED_DATE =  '" + settleDT + "' and TERMINAL_ID = '" + ATMID + "' and SW_REVERSAL_CODE is null and sw_response_code not in (0,1)";
        //                qry = qry + " and NETWORK_NAME <> '" + Session["FinName"].ToString() + "'";
        //                qry = qry + " and ACQ_ISS_FLAG = 'A'";
        //                qry = qry + " and STATUS1  is null and STATUS3  is null and STATUS4 = 'M'";
        //                qry = qry + " and ej_response_code in (0,1)";
        //                //Suspected transactions Off us case 3
        //                qry = qry + " union all ";
        //                qry = qry + "select sum(AMOUNT_SOURCE) as AMOUNT_SOURCE,count(AMOUNT_SOURCE) COUNT  from SWITCH_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and TXN_SETTLED_DATE =  '" + settleDT + "' and TERMINAL_ID = '" + ATMID + "' and SW_REVERSAL_CODE is null and sw_response_code in (0,1)";
        //                qry = qry + " and NETWORK_NAME <> '" + Session["FinName"].ToString() + "'";
        //                qry = qry + " and ACQ_ISS_FLAG = 'A'";
        //                qry = qry + " and STATUS1 = 'M' and STATUS2 = 'M' and STATUS4 = 'M'";
        //                qry = qry + " and ej_response_code not in (0,1)";

        //                //Suspected transactions Acquire Mem Res code is null
        //                qry = qry + " union all ";
        //                qry = qry + "select sum(AMOUNT_SOURCE) as AMOUNT_SOURCE,count(AMOUNT_SOURCE) COUNT  from SWITCH_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and TXN_SETTLED_DATE =  '" + settleDT + "' and TERMINAL_ID = '" + ATMID + "' and SW_REVERSAL_CODE is null and sw_response_code in (0,1)";
        //                qry = qry + " and NETWORK_NAME <> '" + Session["FinName"].ToString() + "'";
        //                qry = qry + " and ACQ_ISS_FLAG = 'A'";
        //                qry = qry + " and STATUS1 = 'M' and STATUS2 = 'M' and STATUS3 = 'M' and STATUS4 = 'M'";
        //                qry = qry + " and ej_response_code in (0,1) and MEM_RESPONSE_CODE is null";

        //                //NOT ACCOUNTED 1
        //                qry = qry + " union all ";
        //                qry = qry + "select sum(AMOUNT_SOURCE) as AMOUNT_SOURCE,count(AMOUNT_SOURCE) COUNT  from SWITCH_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and TXN_SETTLED_DATE =  '" + settleDT + "' and TERMINAL_ID = '" + ATMID + "' and SW_REVERSAL_CODE is null and sw_response_code in (0,1)";
        //                qry = qry + " and NETWORK_NAME <> '" + Session["FinName"].ToString() + "'";
        //                qry = qry + " and ACQ_ISS_FLAG = 'A'";
        //                qry = qry + " and STATUS1 IS NULL and STATUS2 = 'M' and STATUS4 = 'M'";
        //                qry = qry + " and ej_response_code in (0,1) and MEM_RESPONSE_CODE is null";

        //                //NOT ACCOUNTED 2
        //                qry = qry + " union all ";
        //                qry = qry + "select sum(AMOUNT_SOURCE) as AMOUNT_SOURCE,count(AMOUNT_SOURCE) COUNT  from SWITCH_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and TXN_SETTLED_DATE =  '" + settleDT + "' and TERMINAL_ID = '" + ATMID + "' and sw_response_code in (0,1)";
        //                qry = qry + " and NETWORK_NAME <> '" + Session["FinName"].ToString() + "'";
        //                qry = qry + " and ACQ_ISS_FLAG = 'A'";
        //                qry = qry + " AND STATUS1 = 'M' and STATUS4 = 'M'";
        //                qry = qry + " and ej_response_code in (0,1) ";
        //                qry = qry + " and SW_REVERSAL_CODE IS NOT NULL AND HOST_REVERSAL_CODE IS NULL AND MESSAGE_TYPE_INDICATOR = '210'";

        //                //qry = "select sum(AMOUNT_SOURCE) as AMOUNT_SOURCE,count(AMOUNT_SOURCE) COUNT  from HOST_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and TXN_SETTLED_DATE =  '" + settleDT + "' and TERMINAL_ID = '" + ATMID + "' and SW_REVERSAL_CODE is null ";
        //                //qry = qry + " and NETWORK_NAME <> '" + Session["FinName"].ToString() + "'";
        //                //qry = qry + " and ACQ_ISS_FLAG = 'A'";
        //                //qry = qry + " and (STATUS1 IS NULL OR STATUS3 IS NULL)";

        //                db.SqlCmd.CommandText = qry;
        //                drFetchData = db.SqlCmd.ExecuteReader();
        //                while (drFetchData.Read())
        //                {
        //                    if (drFetchData["AMOUNT_SOURCE"].ToString() != "")
        //                    {
        //                        Suspected = Suspected + Convert.ToDouble(drFetchData["AMOUNT_SOURCE"].ToString());
        //                        SuspectedCnt = SuspectedCnt + Convert.ToDouble(drFetchData["COUNT"].ToString());
        //                    }
        //                }
        //                drFetchData.Dispose();
        //                drFetchData.Close();
        //                db.SqlCommmandDispose();

        //                qry = "Update RECON_TERMINAL_DETAIL set C_balance = O_balance +" + Amount;
        //                qry = qry + ", CASH_LOAD = " + CashLoad;
        //                qry = qry + ", SUCCESS_TXN_AMT = " + Success;
        //                qry = qry + ", SUCCESS_TXN_CNT = " + SuccessCnt;
        //                qry = qry + ", SUSPECT_TXN_AMT = " + Suspected;
        //                qry = qry + ", SUSPECT_TXN_CNT = " + SuspectedCnt;
        //                qry = qry + ", GL_BALANCE = " + GLBalance;
        //                qry = qry + ", SHART_EXCESS = O_balance + (" + (Amount - GLBalance) + ")";
        //               qry = qry + ", STATUS =(CASE WHEN ((O_BALANCE + (" + (Amount - GLBalance) + ")) = 0) THEN 'TALLIED' WHEN ((O_BALANCE + (" + (Amount - GLBalance) + ")) < 0) THEN 'SHORT' ELSE 'EXCESS' end ),ATM_LOCATION = '" + ATMLoc + "'";

        //                //qry=qry+ ",FAILURE_TXN_AMT ="+
        //                //qry=qry+ ",FAILURE_TXN_CNT ="+
        //                qry = qry + " WHERE BUSINESS_DATE = '" + settleDT + "' and ATM_ID = '" + ATMID + "'";
        //                db.SqlCmd.CommandText = qry;
        //                count = 0;
        //                count = db.SqlCmd.ExecuteNonQuery();
        //                activityLog.Write("Rows Affected : " + count + " : " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
        //                //db.SqlCmd.Dispose();
        //                db.SqlCommmandDispose();
        //            }
        //        }
        //        if (processCnt == 0)
        //        {
        //            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Select the ATM ID ');", true);
        //            return false;
        //        }
        //        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Cash Tallying Process completed ');", true);
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        ObjCTP.Write("DEP : Exception: " + ex.Message, HttpContext.Current.Session["LogFileName"].ToString());
        //        return false;
        //    }
        //    finally
        //    { }
        //}
    }

    public class BL_Task_DayEndProcess : ActivityLog
    {
        string Query;
        public BL_Task_DayEndProcess()
        {
            Query = string.Empty;
        }
        string Msg = string.Empty;
        //ATMSettlementProcess
        public SqlDataReader ATMSettlementProcess(string FinId, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('TERMINAL_ID,FIN_ID,TXN_SETTLED_DATE,CASH_UPD_DATE','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT A.TERMINAL_ID" + Query1 + " A INNER JOIN RECON_CASH_UPLOAD B WHERE A.FIN_ID = '" + FinId + "' AND B.FIN_ID = '" + FinId + "' AND A.TXN_SETTLED_DATE = '" + settleDT + "' AND B.CASH_UPD_DATE = '" + settleDT + "' AND A.TERMINAL_ID = B.TERMINAL_ID GROUP BY A.TERMINAL_ID";
            return DAL.ReturnReader(Query, CommandType.Text);

            //Query = "SELECT dbo.Udf_GetTableQuery('TERMINAL_ID,FIN_ID,TXN_SETTLED_DATE,CASH_UPD_DATE','" + FinId + "','A','A') A INNER JOIN RECON_CASH_UPLOAD B WHERE A.FIN_ID = '" + FinId + "' AND B.FIN_ID = '" + FinId + "' AND A.TXN_SETTLED_DATE = '" + settleDT + "' AND B.CASH_UPD_DATE = '" + settleDT + "' AND A.TERMINAL_ID = B.TERMINAL_ID GROUP BY A.TERMINAL_ID";
            //Query = "SELECT A.TERMINAL_ID FROM SWITCH_HIST_VIEW A, RECON_CASH_UPLOAD B WHERE A.FIN_ID = '" + FinId + "' AND B.FIN_ID = '" + FinId + "' AND A.TXN_SETTLED_DATE = '" + settleDT + "' AND B.CASH_UPD_DATE = '" + settleDT + "' AND A.TERMINAL_ID = B.TERMINAL_ID GROUP BY A.TERMINAL_ID";
            //return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_ATMSettlementProcess(string FinId, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('TERMINAL_ID,FIN_ID,TXN_SETTLED_DATE,CASH_UPD_DATE','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT A.TERMINAL_ID" + Query1 + " A INNER JOIN RECON_CASH_UPLOAD B WHERE A.FIN_ID = '" + FinId + "' AND B.FIN_ID = '" + FinId + "' AND A.TXN_SETTLED_DATE = '" + settleDT + "' AND B.CASH_UPD_DATE = '" + settleDT + "' AND A.TERMINAL_ID = B.TERMINAL_ID GROUP BY A.TERMINAL_ID";
            return DAL.ReturnReader(Query, CommandType.Text);
            //Query = "SELECT A.TERMINAL_ID FROM SWITCH_HIST_VIEW A, RECON_CASH_UPLOAD B WHERE A.FIN_ID = '" + FinId + "' AND B.FIN_ID = '" + FinId + "' AND A.TXN_SETTLED_DATE = '" + settleDT + "' AND B.CASH_UPD_DATE = '" + settleDT + "' AND A.TERMINAL_ID = B.TERMINAL_ID GROUP BY A.TERMINAL_ID";
            //return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader ATMSettlementProcess1(string FinId, string TerminalID, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('MESSAGE_TYPE_INDICATOR,AMOUNT_SOURCE,TERMINAL_ID,TXN_SETTLED_DATE','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE" + Query1 + " WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
            return DAL.ReturnReader(Query, CommandType.Text);
            //Query = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE FROM SWITCH_HIST_VIEW WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
            //return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_ATMSettlementProcess1(string FinId, string TerminalID, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('MESSAGE_TYPE_INDICATOR,AMOUNT_SOURCE,TERMINAL_ID,TXN_SETTLED_DATE','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE" + Query1 + " WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
            return DAL.ReturnReader(Query, CommandType.Text);
            //Query = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE FROM SWITCH_HIST_VIEW WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
            //return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader ATMSettlementProcess2(string FinId, string TerminalID, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('AMOUNT_SOURCE,FIN_ID,TERMINAL_ID,TRANSACTION_DATE','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT SUM(AMOUNT_SOURCE)" + Query1 + " WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "'  AND TRANSACTION_DATE = '" + settleDT + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
            //Query = "SELECT SUM(AMOUNT_SOURCE) FROM ATMEJ_HIST_VIEW WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "'  AND TRANSACTION_DATE = '" + settleDT + "'";
            //return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_ATMSettlementProcess2(string FinId, string TerminalID, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('AMOUNT_SOURCE,FIN_ID,TERMINAL_ID,TRANSACTION_DATE','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT SUM(AMOUNT_SOURCE)" + Query1 + " WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "'  AND TRANSACTION_DATE = '" + settleDT + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
            //Query = "SELECT SUM(AMOUNT_SOURCE) FROM ATMEJ_HIST_VIEW WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "'  AND TRANSACTION_DATE = '" + settleDT + "'";
            //return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader ATMSettlementProcess3(string FinId, string TerminalID, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('MESSAGE_TYPE_INDICATOR,AMOUNT_SOURCE,FIN_ID,TERMINAL_ID,TXN_SETTLED_DATE','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE" + Query1 + " WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
            return DAL.ReturnReader(Query, CommandType.Text);
            //Query = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE FROM HOST_HIST_VIEW WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
            //return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_ATMSettlementProcess3(string FinId, string TerminalID, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('MESSAGE_TYPE_INDICATOR,AMOUNT_SOURCE,FIN_ID,TERMINAL_ID,TXN_SETTLED_DATE','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE" + Query1 + " WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
            return DAL.ReturnReader(Query, CommandType.Text);
            //Query = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE FROM HOST_HIST_VIEW WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
            //return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader ATMSettlementProcess4(string FinId, string TerminalID, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT SUM(CASH_LOAD) FROM RECON_CASH_UPLOAD WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "' AND CASH_UPD_DATE = '" + settleDT + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_ATMSettlementProcess4(string FinId, string TerminalID, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT SUM(CASH_LOAD) FROM RECON_CASH_UPLOAD WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "' AND CASH_UPD_DATE = '" + settleDT + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader ATMSettlementProcess5(string FinId, string TerminalID, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT CL_BALANCE FROM RECON_TXN_SUMMARY WHERE FIN_ID = '" + FinId + "' AND DEVICE_ID LIKE '" + TerminalID + "' AND TXN_DATE = '" + settleDT + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_ATMSettlementProcess5(string FinId, string TerminalID, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT CL_BALANCE FROM RECON_TXN_SUMMARY WHERE FIN_ID = '" + FinId + "' AND DEVICE_ID LIKE '" + TerminalID + "' AND TXN_DATE = '" + settleDT + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public string ATMSettlementProcess6(string FinId, string TerminalID, string settleDT, double opBALANCE, double cashLoad, double atmejDebit, double atmejCredit, double swDebit, double swCredit, double hostDebit, double hostCredit, double clBALANCE)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            try
            {
                string Msg = string.Empty;
                Query = "INSERT INTO RECON_TXN_SUMMARY VALUES ('" + FinId + "','ATM','" + TerminalID + "','" + settleDT + "','" + TerminalID + "','" + opBALANCE + "','" + cashLoad + "','" + atmejDebit + "','" + atmejCredit + "','" + swDebit + "','" + swCredit + "','" + hostDebit + "','" + hostCredit + "','" + clBALANCE + "','','','','')";
                Msg = "Member Bank Details saved Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
                return Msg;
            }
            catch (Exception ex)
            {
                DAL.RollbackTransaction();
                return ex.Message.ToString();
            }
        }
        public string Oracle_ATMSettlementProcess6(string FinId, string TerminalID, string settleDT, double opBALANCE, double cashLoad, double atmejDebit, double atmejCredit, double swDebit, double swCredit, double hostDebit, double hostCredit, double clBALANCE)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            try
            {
                string Msg = string.Empty;
                Query = "INSERT INTO RECON_TXN_SUMMARY VALUES ('" + FinId + "','ATM','" + TerminalID + "','" + settleDT + "','" + TerminalID + "','" + opBALANCE + "','" + cashLoad + "','" + atmejDebit + "','" + atmejCredit + "','" + swDebit + "','" + swCredit + "','" + hostDebit + "','" + hostCredit + "','" + clBALANCE + "','','','','')";
                Msg = "Member Bank Details saved Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
                return Msg;
            }
            catch (Exception ex)
            {
                DAL.RollbackTransaction();
                return ex.Message.ToString();
            }
        }

        //MerSettlementProcess
        public SqlDataReader MerSettlementProcess(string FinId, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('TERMINAL_ID,FIN_ID,TXN_SETTLED_DATE,CASH_UPD_DATE','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT A.TERMINAL_ID" + Query + " A INNER JOIN RECON_CASH_UPLOAD B WHERE A.FIN_ID = '" + FinId + "' AND B.FIN_ID = '" + FinId + "' AND A.TXN_SETTLED_DATE = '" + settleDT + "' AND B.CASH_UPD_DATE = '" + settleDT + "' AND A.TERMINAL_ID = B.TERMINAL_ID GROUP BY A.TERMINAL_ID";
            return DAL.ReturnReader(Query, CommandType.Text);
            //Query = "SELECT A.TERMINAL_ID FROM SWITCH_HIST_VIEW A, RECON_CASH_UPLOAD B WHERE A.FIN_ID = '" + FinId + "' AND B.FIN_ID = '" + FinId + "' AND A.TXN_SETTLED_DATE = '" + settleDT + "' AND B.CASH_UPD_DATE = '" + settleDT + "' AND A.TERMINAL_ID = B.TERMINAL_ID GROUP BY A.TERMINAL_ID";
            //return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_MerSettlementProcess(string FinId, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('TERMINAL_ID,FIN_ID,TXN_SETTLED_DATE,CASH_UPD_DATE','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT A.TERMINAL_ID" + Query + " A INNER JOIN RECON_CASH_UPLOAD B WHERE A.FIN_ID = '" + FinId + "' AND B.FIN_ID = '" + FinId + "' AND A.TXN_SETTLED_DATE = '" + settleDT + "' AND B.CASH_UPD_DATE = '" + settleDT + "' AND A.TERMINAL_ID = B.TERMINAL_ID GROUP BY A.TERMINAL_ID";
            return DAL.ReturnReader(Query, CommandType.Text);
            //Query = "SELECT A.TERMINAL_ID FROM SWITCH_HIST_VIEW A, RECON_CASH_UPLOAD B WHERE A.FIN_ID = '" + FinId + "' AND B.FIN_ID = '" + FinId + "' AND A.TXN_SETTLED_DATE = '" + settleDT + "' AND B.CASH_UPD_DATE = '" + settleDT + "' AND A.TERMINAL_ID = B.TERMINAL_ID GROUP BY A.TERMINAL_ID";
            //return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader MerSettlementProcess1(string FinId, string TerminalID, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('MESSAGE_TYPE_INDICATOR,AMOUNT_SOURCE,FIN_ID,TERMINAL_ID,TXN_SETTLED_DATE','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE" + Query + " WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
            return DAL.ReturnReader(Query, CommandType.Text);
            //Query = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE FROM SWITCH_HIST_VIEW WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
            //return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_MerSettlementProcess1(string FinId, string TerminalID, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('MESSAGE_TYPE_INDICATOR,AMOUNT_SOURCE,FIN_ID,TERMINAL_ID,TXN_SETTLED_DATE','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE" + Query + " WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
            return DAL.ReturnReader(Query, CommandType.Text);
            //Query = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE FROM SWITCH_HIST_VIEW WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
            //return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader MerSettlementProcess2(string FinId, string TerminalID, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('MESSAGE_TYPE_INDICATOR,AMOUNT_SOURCE,FIN_ID,TERMINAL_ID,TXN_SETTLED_DATE','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE" + Query + " WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
            return DAL.ReturnReader(Query, CommandType.Text);
            //Query = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE FROM HOST_HIST_VIEW WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
            //return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_MerSettlementProcess2(string FinId, string TerminalID, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query1 = "SELECT dbo.Udf_GetTableQuery('MESSAGE_TYPE_INDICATOR,AMOUNT_SOURCE,FIN_ID,TERMINAL_ID,TXN_SETTLED_DATE','" + FinId + "','A','A')";
            Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

            Query = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE" + Query + " WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
            return DAL.ReturnReader(Query, CommandType.Text);
            //Query = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE FROM HOST_HIST_VIEW WHERE FIN_ID = '" + FinId + "' AND TERMINAL_ID LIKE '" + TerminalID + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
            //return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader MerSettlementProcess3(string FinId, string TerminalID, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT CL_BALANCE FROM RECON_TXN_SUMMARY WHERE FIN_ID = '" + FinId + "' AND DEVICE_ID LIKE '" + TerminalID + "' AND TXN_DATE ='" + settleDT + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_MerSettlementProcess3(string FinId, string TerminalID, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT CL_BALANCE FROM RECON_TXN_SUMMARY WHERE FIN_ID = '" + FinId + "' AND DEVICE_ID LIKE '" + TerminalID + "' AND TXN_DATE ='" + settleDT + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public string MerSettlementProcess4(string FinId, string TerminalID, string settleDT, double opBALANCE, double cashLoad, double swDebit, double swCredit, double hostDebit, double hostCredit, double clBALANCE)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            try
            {
                string Msg = string.Empty;
                Query = "INSERT INTO RECON_TXN_SUMMARY VALUES ('" + FinId + "','ATM','" + TerminalID + "','" + settleDT + "','" + TerminalID + "','" + opBALANCE + "','" + cashLoad + "','0','0','" + swDebit + "','" + swCredit + "','" + hostDebit + "','" + hostCredit + "','" + clBALANCE + "','','','','')";
                Msg = "Member Bank Details saved Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
                return Msg;
            }
            catch (Exception ex)
            {
                DAL.RollbackTransaction();
                return ex.Message.ToString();
            }
        }
        public string Oracle_MerSettlementProcess4(string FinId, string TerminalID, string settleDT, double opBALANCE, double cashLoad, double swDebit, double swCredit, double hostDebit, double hostCredit, double clBALANCE)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            try
            {
                string Msg = string.Empty;
                Query = "INSERT INTO RECON_TXN_SUMMARY VALUES ('" + FinId + "','ATM','" + TerminalID + "','" + settleDT + "','" + TerminalID + "','" + opBALANCE + "','" + cashLoad + "','0','0','" + swDebit + "','" + swCredit + "','" + hostDebit + "','" + hostCredit + "','" + clBALANCE + "','','','','')";
                Msg = "Member Bank Details saved Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
                return Msg;
            }
            catch (Exception ex)
            {
                DAL.RollbackTransaction();
                return ex.Message.ToString();
            }
        }

        //GLSettlementProcess
        public SqlDataReader GLSettlementProcess(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM RECON_GL_MASTER WHERE FIN_ID='" + FinId + "' AND GL_NAME NOT LIKE '%CASH_IN_ATM%' AND GL_NAME NOT LIKE '%OVERAGE%' ";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_GLSettlementProcess(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM RECON_GL_MASTER WHERE FIN_ID='" + FinId + "' AND GL_NAME NOT LIKE '%CASH_IN_ATM%' AND GL_NAME NOT LIKE '%OVERAGE%' ";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader GLSettlementProcess1(string FinId, string gl_CODE_Split, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT OPENING_BALANCE FROM RECON_GL_BALANCE WHERE  FIN_ID='" + FinId + "' AND GL_CODE = " + gl_CODE_Split + " AND TXN_SETTLED_DATE = '" + settleDT + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_GLSettlementProcess1(string FinId, string gl_CODE_Split, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT OPENING_BALANCE FROM RECON_GL_BALANCE WHERE  FIN_ID='" + FinId + "' AND GL_CODE = " + gl_CODE_Split + " AND TXN_SETTLED_DATE = '" + settleDT + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader GLSettlementProcess2(string FinId, string gl_TBLNAME_Split, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT COUNT(DEBIT), SUM(DEBIT), COUNT(CREDIT),SUM(CREDIT) FROM " + gl_TBLNAME_Split + " WHERE  FIN_ID='" + FinId + "' AND  TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY TXN_SETTLED_DATE";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_GLSettlementProcess2(string FinId, string gl_TBLNAME_Split, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT COUNT(DEBIT), SUM(DEBIT), COUNT(CREDIT),SUM(CREDIT) FROM " + gl_TBLNAME_Split + " WHERE  FIN_ID='" + FinId + "' AND  TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY TXN_SETTLED_DATE";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public string GLSettlementProcess3(string FinId, double tot_DR_cnt, double tot_DR_amt, double tot_CR_cnt, double tot_CR_amt, double gl_CLBal, string gl_CODE_Split, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable DT = new DataTable();
                int COUNT = 0;
                string QUERY = string.Empty;
                QUERY = "UPDATE RECON_GL_BALANCE SET TOTAL_DEBIT_COUNT = " + tot_DR_cnt + ", TOTAL_DEBIT_AMOUNT = " + tot_DR_amt + ", TOTAL_CREDIT_COUNT = " + tot_CR_cnt + ", TOTAL_CREDIT_AMOUNT = " + tot_CR_amt + ", CLOSING_BALANCE = " + gl_CLBal + " WHERE  FIN_ID='" + FinId + "' AND GL_CODE = " + gl_CODE_Split + " AND TXN_SETTLED_DATE = '" + settleDT + "'";
                COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
                string Msg = "Updation Process is Completed Successfully...";
                return Msg;
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable DT = new DataTable();
                int COUNT = 0;
                string QUERY = string.Empty;
                QUERY = "UPDATE RECON_GL_BALANCE SET TOTAL_DEBIT_COUNT = " + tot_DR_cnt + ", TOTAL_DEBIT_AMOUNT = " + tot_DR_amt + ", TOTAL_CREDIT_COUNT = " + tot_CR_cnt + ", TOTAL_CREDIT_AMOUNT = " + tot_CR_amt + ", CLOSING_BALANCE = " + gl_CLBal + " WHERE  FIN_ID='" + FinId + "' AND GL_CODE = " + gl_CODE_Split + " AND TXN_SETTLED_DATE = '" + settleDT + "'";
                COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
                string Msg = "Updation Process is Completed Successfully...";
                return Msg;
            }
        }
        public string GLSettlementProcess4(string FinId, string gl_CODE_Split, string gl_NAME_Split, string CurrDate, string nxt_SettleDT, string gl_CLBal)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable DT = new DataTable();
                int COUNT = 0;
                string QUERY = string.Empty;
                QUERY = "INSERT INTO RECON_GL_BALANCE (FIN_ID,GL_CODE,GL_ACCOUNT_NAME,POSTING_DATE,TXN_SETTLED_DATE,OPENING_BALANCE) VALUES ('" + FinId + "','" + gl_CODE_Split + "','" + gl_NAME_Split + "','" + CurrDate + "','" + nxt_SettleDT + "'," + gl_CLBal + ")";
                COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
                string Msg = "Updation Process is Completed Successfully...";
                return Msg;
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable DT = new DataTable();
                int COUNT = 0;
                string QUERY = string.Empty;
                QUERY = "INSERT INTO RECON_GL_BALANCE (FIN_ID,GL_CODE,GL_ACCOUNT_NAME,POSTING_DATE,TXN_SETTLED_DATE,OPENING_BALANCE) VALUES ('" + FinId + "','" + gl_CODE_Split + "','" + gl_NAME_Split + "','" + CurrDate + "','" + nxt_SettleDT + "'," + gl_CLBal + ")";
                COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
                string Msg = "Updation Process is Completed Successfully...";
                return Msg;
            }
        }
        public string GLSettlementProcess5(string FinId, double tot_DR_cnt, double tot_DR_amt, double tot_CR_cnt, double tot_CR_amt, double gl_CLBal, string gl_CODE_Split, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable DT = new DataTable();
                int COUNT = 0;
                string QUERY = string.Empty;
                QUERY = "UPDATE RECON_GL_BALANCE SET TOTAL_DEBIT_COUNT = " + tot_DR_cnt + ", TOTAL_DEBIT_AMOUNT = " + tot_DR_amt + ", TOTAL_CREDIT_COUNT = " + tot_CR_cnt + ", TOTAL_CREDIT_AMOUNT = " + tot_CR_amt + ", CLOSING_BALANCE = " + gl_CLBal + " WHERE  FIN_ID='" + FinId + "' AND GL_CODE = " + gl_CODE_Split + " AND TXN_SETTLED_DATE = '" + settleDT + "'";
                COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
                string Msg = "Updation Process is Completed Successfully...";
                return Msg;
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable DT = new DataTable();
                int COUNT = 0;
                string QUERY = string.Empty;
                QUERY = "UPDATE RECON_GL_BALANCE SET TOTAL_DEBIT_COUNT = " + tot_DR_cnt + ", TOTAL_DEBIT_AMOUNT = " + tot_DR_amt + ", TOTAL_CREDIT_COUNT = " + tot_CR_cnt + ", TOTAL_CREDIT_AMOUNT = " + tot_CR_amt + ", CLOSING_BALANCE = " + gl_CLBal + " WHERE  FIN_ID='" + FinId + "' AND GL_CODE = " + gl_CODE_Split + " AND TXN_SETTLED_DATE = '" + settleDT + "'";
                COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
                string Msg = "Updation Process is Completed Successfully...";
                return Msg;
            }
        }
        public string GLSettlementProcesss6(string FinId, string gl_CODE_Split, string gl_NAME_Split, string CurrDate, string nxt_SettleDT, string gl_CLBal)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable DT = new DataTable();
                int COUNT = 0;
                string QUERY = string.Empty;
                QUERY = "INSERT INTO RECON_GL_BALANCE (FIN_ID,GL_CODE,GL_ACCOUNT_NAME,POSTING_DATE,TXN_SETTLED_DATE,OPENING_BALANCE) VALUES ('" + FinId + "','" + gl_CODE_Split + "','" + gl_NAME_Split + "','" + CurrDate + "','" + nxt_SettleDT + "'," + gl_CLBal + ")";
                COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
                string Msg = "Updation Process is Completed Successfully...";
                return Msg;
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable DT = new DataTable();
                int COUNT = 0;
                string QUERY = string.Empty;
                QUERY = "INSERT INTO RECON_GL_BALANCE (FIN_ID,GL_CODE,GL_ACCOUNT_NAME,POSTING_DATE,TXN_SETTLED_DATE,OPENING_BALANCE) VALUES ('" + FinId + "','" + gl_CODE_Split + "','" + gl_NAME_Split + "','" + CurrDate + "','" + nxt_SettleDT + "'," + gl_CLBal + ")";
                COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
                string Msg = "Updation Process is Completed Successfully...";
                return Msg;
            }
        }

        public SqlDataReader GLSettlementProcess5(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM RECON_GL_MASTER WHERE  FIN_ID='" + FinId + "' AND GL_NAME LIKE '%CASH_IN_ATM%'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_GLSettlementProcess5(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM RECON_GL_MASTER WHERE  FIN_ID='" + FinId + "' AND GL_NAME LIKE '%CASH_IN_ATM%'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader GLSettlementProcess6(string gl_TBLNAME, string settleDT)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT DISTINCT TXN_DETAILS_MEMBER FROM " + gl_TBLNAME + " WHERE TXN_SETTLED_DATE ='" + settleDT + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_GLSettlementProcess6(string gl_TBLNAME, string settleDT)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT DISTINCT TXN_DETAILS_MEMBER FROM " + gl_TBLNAME + " WHERE TXN_SETTLED_DATE ='" + settleDT + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader GLSettlementProcess7(string FinId, string gl_CODE, string settleDT, string gl_TerminalID_Split)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT OPENING_BALANCE FROM RECON_GL_BALANCE WHERE  FIN_ID='" + FinId + "' AND GL_CODE = " + gl_CODE + " AND TXN_SETTLED_DATE = '" + settleDT + "' AND RESERVE_1 = '" + gl_TerminalID_Split + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_GLSettlementProcess7(string FinId, string gl_CODE, string settleDT, string gl_TerminalID_Split)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT OPENING_BALANCE FROM RECON_GL_BALANCE WHERE  FIN_ID='" + FinId + "' AND GL_CODE = " + gl_CODE + " AND TXN_SETTLED_DATE = '" + settleDT + "' AND RESERVE_1 = '" + gl_TerminalID_Split + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader GLSettlementProcess8(string FinId, string gl_TBLNAME, string settleDT, string gl_TerminalID_Split)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT COUNT(DEBIT), SUM(DEBIT), COUNT(CREDIT),SUM(CREDIT) FROM " + gl_TBLNAME + " WHERE  FIN_ID='" + FinId + "' AND TXN_SETTLED_DATE = '" + settleDT + "' AND TXN_DETAILS_MEMBER = '" + gl_TerminalID_Split + "' GROUP BY TXN_SETTLED_DATE,TXN_DETAILS_MEMBER";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_GLSettlementProcess8(string FinId, string gl_TBLNAME, string settleDT, string gl_TerminalID_Split)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT COUNT(DEBIT), SUM(DEBIT), COUNT(CREDIT),SUM(CREDIT) FROM " + gl_TBLNAME + " WHERE  FIN_ID='" + FinId + "' AND TXN_SETTLED_DATE = '" + settleDT + "' AND TXN_DETAILS_MEMBER = '" + gl_TerminalID_Split + "' GROUP BY TXN_SETTLED_DATE,TXN_DETAILS_MEMBER";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public string GLSettlementProcess9(string FinId, double tot_DR_cnt, double tot_DR_amt, double tot_CR_cnt, double tot_CR_amt, double gl_CLBal, string gl_CODE, string settleDT, string gl_TerminalID_Split)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable DT = new DataTable();
                int COUNT = 0;
                string QUERY = string.Empty;
                QUERY = "UPDATE RECON_GL_BALANCE SET TOTAL_DEBIT_COUNT = " + tot_DR_cnt + ", TOTAL_DEBIT_AMOUNT = " + tot_DR_amt + ", TOTAL_CREDIT_COUNT = " + tot_CR_cnt + ", TOTAL_CREDIT_AMOUNT = " + tot_CR_amt + ", CLOSING_BALANCE = " + gl_CLBal + " WHERE  FIN_ID='" + FinId + "' AND GL_CODE = " + gl_CODE + " AND TXN_SETTLED_DATE = '" + settleDT + "' AND RESERVE_1 = '" + gl_TerminalID_Split + "'";
                COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
                string Msg = "Updation Process is Completed Successfully...";
                return Msg;
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable DT = new DataTable();
                int COUNT = 0;
                string QUERY = string.Empty;
                QUERY = "UPDATE RECON_GL_BALANCE SET TOTAL_DEBIT_COUNT = " + tot_DR_cnt + ", TOTAL_DEBIT_AMOUNT = " + tot_DR_amt + ", TOTAL_CREDIT_COUNT = " + tot_CR_cnt + ", TOTAL_CREDIT_AMOUNT = " + tot_CR_amt + ", CLOSING_BALANCE = " + gl_CLBal + " WHERE  FIN_ID='" + FinId + "' AND GL_CODE = " + gl_CODE + " AND TXN_SETTLED_DATE = '" + settleDT + "' AND RESERVE_1 = '" + gl_TerminalID_Split + "'";
                COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
                string Msg = "Updation Process is Completed Successfully...";
                return Msg;
            }
        }
        public string GLSettlementProcess10(string FinId, string gl_CODE, string gl_NAME, string nxt_SettleDT, double gl_CLBal, string gl_TerminalID_Split)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable DT = new DataTable();
                int COUNT = 0;
                string QUERY = string.Empty;
                QUERY = "INSERT INTO RECON_GL_BALANCE (FIN_ID,GL_CODE,GL_ACCOUNT_NAME,POSTING_DATE,TXN_SETTLED_DATE,OPENING_BALANCE,RESERVE_1) VALUES ('" + FinId + "','" + gl_CODE + "','" + gl_NAME + "',CONVERT(DATE,GETDATE(),103),'" + nxt_SettleDT + "'," + gl_CLBal + ",'" + gl_TerminalID_Split + "')";
                COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
                string Msg = "Updation Process is Completed Successfully...";
                return Msg;
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable DT = new DataTable();
                int COUNT = 0;
                string QUERY = string.Empty;
                QUERY = "INSERT INTO RECON_GL_BALANCE (FIN_ID,GL_CODE,GL_ACCOUNT_NAME,POSTING_DATE,TXN_SETTLED_DATE,OPENING_BALANCE,RESERVE_1) VALUES ('" + FinId + "','" + gl_CODE + "','" + gl_NAME + "',CONVERT(DATE,GETDATE(),103),'" + nxt_SettleDT + "'," + gl_CLBal + ",'" + gl_TerminalID_Split + "')";
                COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
                string Msg = "Updation Process is Completed Successfully...";
                return Msg;
            }
        }
        public SqlDataReader GLSettlementProcess11(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM RECON_GL_MASTER WHERE  FIN_ID='" + FinId + "' AND GL_NAME LIKE '%OVERAGE%'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_GLSettlementProcess11(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM RECON_GL_MASTER WHERE  FIN_ID='" + FinId + "' AND GL_NAME LIKE '%OVERAGE%'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader GLSettlementProcess12(string FinId, string gl_TBLNAME, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT DISTINCT RESERVE_1  FROM " + gl_TBLNAME + "  WHERE  FIN_ID='" + FinId + "' AND TXN_SETTLED_DATE ='" + settleDT + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_GLSettlementProcess12(string FinId, string gl_TBLNAME, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT DISTINCT RESERVE_1  FROM " + gl_TBLNAME + "  WHERE  FIN_ID='" + FinId + "' AND TXN_SETTLED_DATE ='" + settleDT + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader GLSettlementProcess13(string FinId, string gl_CODE, string settleDT, string gl_TerminalID_Split)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT OPENING_BALANCE FROM RECON_GL_BALANCE WHERE  FIN_ID='" + FinId + "' AND GL_CODE = " + gl_CODE + " AND TXN_SETTLED_DATE = '" + settleDT + "' AND RESERVE_1 = '" + gl_TerminalID_Split + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_GLSettlementProcess13(string FinId, string gl_CODE, string settleDT, string gl_TerminalID_Split)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT OPENING_BALANCE FROM RECON_GL_BALANCE WHERE  FIN_ID='" + FinId + "' AND GL_CODE = " + gl_CODE + " AND TXN_SETTLED_DATE = '" + settleDT + "' AND RESERVE_1 = '" + gl_TerminalID_Split + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader GLSettlementProcess14(string FinId, string gl_TBLNAME, string settleDT, string gl_TerminalID_Split)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT COUNT(DEBIT), SUM(DEBIT), COUNT(CREDIT),SUM(CREDIT) FROM " + gl_TBLNAME + " WHERE  FIN_ID='" + FinId + "' AND TXN_SETTLED_DATE = '" + settleDT + "' AND RESERVE_1 = '" + gl_TerminalID_Split + "' GROUP BY TXN_SETTLED_DATE,RESERVE_1";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_GLSettlementProcess14(string FinId, string gl_TBLNAME, string settleDT, string gl_TerminalID_Split)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT COUNT(DEBIT), SUM(DEBIT), COUNT(CREDIT),SUM(CREDIT) FROM " + gl_TBLNAME + " WHERE  FIN_ID='" + FinId + "' AND TXN_SETTLED_DATE = '" + settleDT + "' AND RESERVE_1 = '" + gl_TerminalID_Split + "' GROUP BY TXN_SETTLED_DATE,RESERVE_1";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public string GLSettlementProcess15(string FinId, double tot_DR_cnt, double tot_DR_amt, double tot_CR_cnt, double tot_CR_amt, double gl_CLBal, string gl_CODE, string settleDT, string gl_TerminalID_Split)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable DT = new DataTable();
                int COUNT = 0;
                string QUERY = string.Empty;
                QUERY = "UPDATE RECON_GL_BALANCE SET TOTAL_DEBIT_COUNT = " + tot_DR_cnt + ", TOTAL_DEBIT_AMOUNT = " + tot_DR_amt + ", TOTAL_CREDIT_COUNT = " + tot_CR_cnt + ", TOTAL_CREDIT_AMOUNT = " + tot_CR_amt + ", CLOSING_BALANCE = " + gl_CLBal + " WHERE  FIN_ID='" + FinId + "' AND GL_CODE = " + gl_CODE + " AND TXN_SETTLED_DATE = '" + settleDT + "' AND RESERVE_1 = '" + gl_TerminalID_Split + "'";
                COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
                string Msg = "Updation Process is Completed Successfully...";
                return Msg;
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable DT = new DataTable();
                int COUNT = 0;
                string QUERY = string.Empty;
                QUERY = "UPDATE RECON_GL_BALANCE SET TOTAL_DEBIT_COUNT = " + tot_DR_cnt + ", TOTAL_DEBIT_AMOUNT = " + tot_DR_amt + ", TOTAL_CREDIT_COUNT = " + tot_CR_cnt + ", TOTAL_CREDIT_AMOUNT = " + tot_CR_amt + ", CLOSING_BALANCE = " + gl_CLBal + " WHERE  FIN_ID='" + FinId + "' AND GL_CODE = " + gl_CODE + " AND TXN_SETTLED_DATE = '" + settleDT + "' AND RESERVE_1 = '" + gl_TerminalID_Split + "'";
                COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
                string Msg = "Updation Process is Completed Successfully...";
                return Msg;
            }
        }
        public string GLSettlementProcess16(string FinId, string gl_CODE, string gl_NAME, string nxt_SettleDT, double gl_CLBal, string gl_TerminalID_Split)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DataTable DT = new DataTable();
                int COUNT = 0;
                string QUERY = string.Empty;
                QUERY = "INSERT INTO RECON_GL_BALANCE (FIN_ID,GL_CODE,GL_ACCOUNT_NAME,POSTING_DATE,TXN_SETTLED_DATE,OPENING_BALANCE,RESERVE_1) VALUES ('" + FinId + "','" + gl_CODE + "','" + gl_NAME + "',CONVERT(DATE,GETDATE(),103),'" + nxt_SettleDT + "'," + gl_CLBal + ",'" + gl_TerminalID_Split + "')";
                COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
                string Msg = "Updation Process is Completed Successfully...";
                return Msg;
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DataTable DT = new DataTable();
                int COUNT = 0;
                string QUERY = string.Empty;
                QUERY = "INSERT INTO RECON_GL_BALANCE (FIN_ID,GL_CODE,GL_ACCOUNT_NAME,POSTING_DATE,TXN_SETTLED_DATE,OPENING_BALANCE,RESERVE_1) VALUES ('" + FinId + "','" + gl_CODE + "','" + gl_NAME + "',CONVERT(DATE,GETDATE(),103),'" + nxt_SettleDT + "'," + gl_CLBal + ",'" + gl_TerminalID_Split + "')";
                COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
                string Msg = "Updation Process is Completed Successfully...";
                return Msg;
            }
        }

        //TTUMgenerateProcess
        public SqlDataReader TTUMgenerateProcess(string FinId, string OrgFileName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT FILE_NAME FROM RECON_TTUMFILE_INFO WHERE FIN_ID='" + FinId + "' AND FILE_NAME='" + OrgFileName.Trim() + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_TTUMgenerateProcess(string FinId, string OrgFileName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT FILE_NAME FROM RECON_TTUMFILE_INFO WHERE FIN_ID='" + FinId + "' AND FILE_NAME='" + OrgFileName.Trim() + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public string TTUMgenerateProcess1(string FinId, string gl_TBLNAME, string FileGenDate)
        {
            int Count = 0;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                FinId = HttpContext.Current.Session["FinID"].ToString();
                string QUERY = string.Empty;
                string Msg = string.Empty;
                try
                {
                    Count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM " + gl_TBLNAME + " WHERE FIN_ID='" + FinId + "' AND RESERVE_2 IS NULL AND POSTING_DATE='" + FileGenDate.Trim() + "'", CommandType.Text));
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
                FinId = HttpContext.Current.Session["FinID"].ToString();
                string QUERY = string.Empty;
                string Msg = string.Empty;
                try
                {
                    Count = Convert.ToInt32(DAL.ReturnScalar("SELECT COUNT(*) FROM " + gl_TBLNAME + " WHERE FIN_ID='" + FinId + "' AND RESERVE_2 IS NULL AND POSTING_DATE='" + FileGenDate.Trim() + "'", CommandType.Text));
                    return Msg;
                }
                catch (Exception Ex)
                {
                    DAL.RollbackTransaction();
                    return Ex.Message.ToString();
                }
            }
        }
        public string TTUMgenerateProcess2(string FinId, string FileGenDate, string currdate, string OrgFileName, string TotalRecordCount)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            FinId = HttpContext.Current.Session["FinID"].ToString();
            string Msg = string.Empty;
            Query = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + FinId + "','" + FileGenDate.Trim() + "','" + currdate + "','" + OrgFileName.Trim() + "','" + TotalRecordCount.ToString().Trim() + "','NOT COMPLETED')";
            Msg = "ttum file info Details inserted Successfully";
            DAL.ExecuteDML(Query, CommandType.Text);
            return Msg;
        }
        public string Oracle_TTUMgenerateProcess2(string FinId, string FileGenDate, string currdate, string OrgFileName, string TotalRecordCount)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            FinId = HttpContext.Current.Session["FinID"].ToString();
            string Msg = string.Empty;
            Query = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + FinId + "','" + FileGenDate.Trim() + "','" + currdate + "','" + OrgFileName.Trim() + "','" + TotalRecordCount.ToString().Trim() + "','NOT COMPLETED')";
            Msg = "ttum file info Details inserted Successfully";
            DAL.ExecuteDML(Query, CommandType.Text);
            return Msg;
        }
        public string TTUMgenerateProcess3(string FinId, string FileGenDate, string OrgFileName, string currdate, string UserName)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            FinId = HttpContext.Current.Session["FinID"].ToString();
            string Msg = string.Empty;
            Query = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "','" + FileGenDate.Trim() + "','" + OrgFileName.Trim() + "','" + currdate + "','" + UserName + "')";
            Msg = "text file info Details inserted Successfully";
            DAL.ExecuteDML(Query, CommandType.Text);
            return Msg;
        }
        public string Oracle_TTUMgenerateProcess3(string FinId, string FileGenDate, string currdate, string OrgFileName, string UserName)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            FinId = HttpContext.Current.Session["FinID"].ToString();
            string Msg = string.Empty;
            Query = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "','" + FileGenDate.Trim() + "','" + OrgFileName.Trim() + "','" + currdate + "','" + UserName + "')";
            Msg = "text file info Details inserted Successfully";
            DAL.ExecuteDML(Query, CommandType.Text);
            return Msg;
        }
        public SqlDataReader TTUMgenerateProcess4(string FinId, string gl_TBLNAME, string FileGenDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT PARTICULARS,TXN_SEQ_NO,POSTING_ACCOUNT,UNIQUE_SEQ_NO,MODEENTRY FROM " + gl_TBLNAME + " WHERE FIN_ID='" + FinId + "' AND RESERVE_2 IS NULL AND POSTING_DATE='" + FileGenDate.Trim() + "' ORDER BY UNIQUE_SEQ_NO";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_TTUMgenerateProcess4(string FinId, string gl_TBLNAME, string FileGenDate)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT PARTICULARS,TXN_SEQ_NO,POSTING_ACCOUNT,UNIQUE_SEQ_NO,MODEENTRY FROM " + gl_TBLNAME + " WHERE FIN_ID='" + FinId + "' AND RESERVE_2 IS NULL AND POSTING_DATE='" + FileGenDate.Trim() + "' ORDER BY UNIQUE_SEQ_NO";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public DataSet TTUMgenerateProcess5(string Table_Fld_Name, string gl_TBLNAME, string split_glSeqNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                string Query = string.Empty;
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT " + Table_Fld_Name + " FROM " + gl_TBLNAME + " WHERE UNIQUE_SEQ_NO ='" + split_glSeqNo + "'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
            else
            {
                string Query = string.Empty;
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT " + Table_Fld_Name + " FROM " + gl_TBLNAME + " WHERE UNIQUE_SEQ_NO ='" + split_glSeqNo + "'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
        }
        public string TTUMgenerateProcess6(string FinId, string FileGenDate, string currdate, string OrgFileName)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            FinId = HttpContext.Current.Session["FinID"].ToString();
            string Msg = string.Empty;
            Query = "UPDATE RECON_TTUMFILE_INFO SET STATUS='COMPLETED' WHERE FIN_ID='" + FinId + "' AND FILE_SETTLE_DATE='" + FileGenDate + "' AND FILE_GENERATE_DATE='" + currdate + "' AND FILE_NAME='" + OrgFileName.Trim() + "'";
            Msg = "ttum file info Details inserted Successfully";
            DAL.ExecuteDML(Query, CommandType.Text);
            return Msg;
        }
        public string Oracle_TTUMgenerateProcess6(string FinId, string FileGenDate, string currdate, string OrgFileName)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            FinId = HttpContext.Current.Session["FinID"].ToString();
            string Msg = string.Empty;
            Query = "UPDATE RECON_TTUMFILE_INFO SET STATUS='COMPLETED' WHERE FIN_ID='" + FinId + "' AND FILE_SETTLE_DATE='" + FileGenDate + "' AND FILE_GENERATE_DATE='" + currdate + "' AND FILE_NAME='" + OrgFileName.Trim() + "'";
            Msg = "ttum file info Details inserted Successfully";
            DAL.ExecuteDML(Query, CommandType.Text);
            return Msg;
        }

        //TTUMgenerate_gl
        public SqlDataReader TTUMgenerate_gl(string FinId, string OrgFileName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT FILE_NAME FROM RECON_TTUMFILE_INFO WHERE FIN_ID='" + FinId + "' AND FILE_NAME='" + OrgFileName.Trim() + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_TTUMgenerate_gl(string FinId, string OrgFileName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT FILE_NAME FROM RECON_TTUMFILE_INFO WHERE FIN_ID='" + FinId + "' AND FILE_NAME='" + OrgFileName.Trim() + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader TTUMgenerate_gl1(string FinId, string gl_name)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT GL_CODE,GL_ACCOUNT_NO,GL_TBL_NAME FROM RECON_GL_MASTER WHERE FIN_ID='" + FinId + "' AND GL_NAME = '" + gl_name.Trim() + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_TTUMgenerate_gl1(string FinId, string gl_name)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT GL_CODE,GL_ACCOUNT_NO,GL_TBL_NAME FROM RECON_GL_MASTER WHERE FIN_ID='" + FinId + "' AND GL_NAME = '" + gl_name.Trim() + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader TTUMgenerate_gl2(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT GL_CODE,GL_ACCOUNT_NO,GL_TBL_NAME FROM RECON_GL_MASTER WHERE FIN_ID='" + FinId + "' AND GL_NAME = 'RBI_NFS_SETTLEMENT'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_TTUMgenerate_gl2(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT GL_CODE,GL_ACCOUNT_NO,GL_TBL_NAME FROM RECON_GL_MASTER WHERE FIN_ID='" + FinId + "' AND GL_NAME = 'RBI_NFS_SETTLEMENT'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader TTUMgenerate_gl3(string gl_table, string FinId, string FileGenDate, string ModEntry, string OP_gl_name)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT UNIQUE_SEQ_NO FROM " + gl_table + " WHERE FIN_ID = '" + FinId + "' AND POSTING_DATE = '" + FileGenDate.ToString() + "' AND RESERVE_2 IS NULL  AND MODEENTRY = '" + ModEntry.Trim() + "'  AND NARRATION LIKE '" + OP_gl_name.Trim() + "%' ORDER BY UNIQUE_SEQ_NO";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_TTUMgenerate_gl3(string gl_table, string FinId, string FileGenDate, string ModEntry, string OP_gl_name)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT UNIQUE_SEQ_NO FROM " + gl_table + " WHERE FIN_ID = '" + FinId + "' AND POSTING_DATE = '" + FileGenDate.ToString() + "' AND RESERVE_2 IS NULL  AND MODEENTRY = '" + ModEntry.Trim() + "'  AND NARRATION LIKE '" + OP_gl_name.Trim() + "%' ORDER BY UNIQUE_SEQ_NO";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public DataSet TTUMgenerate_gl4(string Table_Fld_Name, string gl_table, string FinID, string split_glSeqNo)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                string Query = string.Empty;
                FinID = HttpContext.Current.Session["FinID"].ToString();
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT " + Table_Fld_Name + " FROM " + gl_table + " WHERE FIN_ID='" + FinID + "' AND UNIQUE_SEQ_NO ='" + split_glSeqNo + "'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
            else
            {
                string Query = string.Empty;
                FinID = HttpContext.Current.Session["FinID"].ToString();
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "SELECT " + Table_Fld_Name + " FROM " + gl_table + " WHERE FIN_ID='" + FinID + "' AND UNIQUE_SEQ_NO ='" + split_glSeqNo + "'";
                DataSet ds = new DataSet();
                DAL.ReturnDataSet(Query, CommandType.Text, ds);
                return ds;
            }
        }

        //TTUM_Process
        public SqlDataReader TTUM_Process(string FinId, string FileName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT FILE_NAME FROM RECON_TTUMFILE_INFO WHERE FIN_ID='" + FinId + "' AND FILE_NAME='" + FileName + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_TTUM_Process(string FinId, string FileName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT FILE_NAME FROM RECON_TTUMFILE_INFO WHERE FIN_ID='" + FinId + "' AND FILE_NAME='" + FileName + "'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public string TTUM_Process1(string FinId, string SettleDT, string sysdate, string FileName, string totCnt)
        {
            string Msg = string.Empty;
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + FinId + "','" + SettleDT + "','" + sysdate + "','" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                DAL.ExecuteDML(Query, CommandType.Text);
                Msg = "Inserted Successfully";
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + FinId + "','" + SettleDT + "','" + sysdate + "','" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                DAL.ExecuteDML(Query, CommandType.Text);
                Msg = "Inserted Successfully";
            }
            return Msg;
        }
        public string TTUM_Process2(string FinId, string SettleDT, string sysdate, string FileName, string UserName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "',CONVERT(DATE,'" + SettleDT + "',103),'" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + UserName + "')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "',CONVERT(DATE,'" + SettleDT + "',103),'" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + UserName + "')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            return Msg;
        }
        public string TTUM_Process3(string FinId, string SettleDT, string sysdate, string FileName, string totCnt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + FinId + "','" + SettleDT + "',CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + FinId + "','" + SettleDT + "',CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            return Msg;
        }
        public string TTUM_Process4(string FinId, string SettleDT, string sysdate, string FileName, string UserName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "','" + SettleDT + "','" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + UserName + "')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "','" + SettleDT + "','" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + UserName + "')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            return Msg;
        }
        public string TTUM_Process5(string FinId, string SettleDT, string sysdate, string FileName, string totCnt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + FinId + "''" + SettleDT + "',CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + FinId + "''" + SettleDT + "',CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            return Msg;
        }
        public string TTUM_Process6(string FinId, string SettleDT, string sysdate, string FileName, string UserName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "','" + SettleDT + "','" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + UserName + "')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "','" + SettleDT + "','" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + UserName + "')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            return Msg;
        }
        public string TTUM_Process7(string FinId, string SettleDT, string sysdate, string FileName, string totCnt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + FinId + "','" + SettleDT + "',CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + FinId + "','" + SettleDT + "',CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            return Msg;
        }
        public string TTUM_Process8(string FinId, string SettleDT, string sysdate, string FileName, string UserName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "','" + SettleDT + "','" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + UserName + "')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "','" + SettleDT + "','" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + UserName + "')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            return Msg;
        }
        public string TTUM_Process9(string FinId, string SettleDT, string sysdate, string FileName, string totCnt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + FinId + "','" + SettleDT + "',CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + FinId + "','" + SettleDT + "',CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            return Msg;
        }
        public string TTUM_Process10(string FinId, string SettleDT, string sysdate, string FileName, string UserName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "','" + SettleDT + "','" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + UserName + "')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "','" + SettleDT + "','" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + UserName + "')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            return Msg;
        }
        public string TTUM_Process11(string FinId, string SettleDT, string sysdate, string FileName, string totCnt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + FinId + "','" + SettleDT + "',CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + FinId + "','" + SettleDT + "',CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            return Msg;
        }
        public string TTUM_Process12(string FinId, string SettleDT, string sysdate, string FileName, string UserName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "','" + SettleDT + "','" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + UserName + "')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "','" + SettleDT + "','" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + UserName + "')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            return Msg;
        }
        public string TTUM_Process13(string FinId, string SettleDT, string sysdate, string FileName, string totCnt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + FinId + "','" + SettleDT + "',CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + FinId + "','" + SettleDT + "',CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            return Msg;
        }
        public string TTUM_Process14(string FinId, string SettleDT, string sysdate, string FileName, string UserName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "','" + SettleDT + "','" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + UserName + "')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "','" + SettleDT + "','" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + UserName + "')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            return Msg;
        }
        public string TTUM_Process15(string FinId, string SettleDT, string sysdate, string FileName, string totCnt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + FinId + "','" + SettleDT + "',CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + FinId + "','" + SettleDT + "',CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            return Msg;
        }
        public string TTUM_Process16(string FinId, string SettleDT, string sysdate, string FileName, string UserName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "','" + SettleDT + "','" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + UserName + "')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "','" + SettleDT + "','" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + UserName + "')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            return Msg;
        }
        public string TTUM_Process17(string FinId, string SettleDT, string sysdate, string FileName, string totCnt)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + FinId + "','" + SettleDT + "',CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + FinId + "','" + SettleDT + "',CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            return Msg;
        }
        public string TTUM_Process18(string FinId, string SettleDT, string sysdate, string FileName, string UserName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "','" + SettleDT + "','" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + UserName + "')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            else
            {
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                Query = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "','" + SettleDT + "','" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + UserName + "')";
                Msg = "Inserted Successfully";
                DAL.ExecuteDML(Query, CommandType.Text);
            }
            return Msg;
        }

        //FSSReportSettleProcess
        public SqlDataReader FSSReportSettleProcess(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT GL_CODE,GL_ACCOUNT_NO FROM RECON_GL_MASTER WHERE FIN_ID='" + FinId + "' AND GL_NAME = 'RBI_NFS_SETTLEMENT'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_FSSReportSettleProcess(string FinId)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT GL_CODE,GL_ACCOUNT_NO FROM RECON_GL_MASTER WHERE FIN_ID='" + FinId + "' AND GL_NAME = 'RBI_NFS_SETTLEMENT'";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader FSSReportSettleProcess1(string FinId, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            //Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_SETTLED_DATE, SUM(AMOUNT_SETTLEMENT),COUNT(AMOUNT_SETTLEMENT) FROM MEMBER_TTUM_F4 WHERE FIN_ID='" + FinId + "' AND ACQ_ISS_FLAG = 'A' AND MEM_RESPONSE_CODE IN (0,26) AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY  TXN_SETTLED_DATE";
            //Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_SETTLED_DATE, SUM(AMOUNT_SETTLEMENT),COUNT(AMOUNT_SETTLEMENT) FROM MEMBER_TTUM_F1 WHERE FIN_ID='" + FinId + "' AND ACQ_ISS_FLAG = 'A' AND MEM_RESPONSE_CODE IN (0,26) AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY  TXN_SETTLED_DATE";
            Query = "SELECT CONVERT(DATE,GETDATE(),103), SUM(AMOUNT_SOURCE), COUNT(AMOUNT_SOURCE) FROM MEMBER_TTUM_F1 WHERE FIN_ID='" + FinId + "' AND ACQ_ISS_FLAG = 'A' AND MEMBER_RESPONSE_CODE IN (0,26) AND TXN_SETTLED_DATE = CONVERT(DATE,'" + settleDT.Trim() + "',103)";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_FSSReportSettleProcess1(string FinId, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_SETTLED_DATE, SUM(AMOUNT_SETTLEMENT),COUNT(AMOUNT_SETTLEMENT) FROM MEMBER_TTUM_F4 WHERE FIN_ID='" + FinId + "' AND ACQ_ISS_FLAG = 'A' AND MEM_RESPONSE_CODE IN (0,26) AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY  TXN_SETTLED_DATE";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public SqlDataReader FSSReportSettleProcess2(string FinId, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            //Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM VW_DISPUTE_ADJ WHERE FIN_ID='" + FinId + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 1 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 1 AND DISPUTE_STATUS = 1 AND DC_NO = 'A')";
            Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERM_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM VW_DISPUTE_ADJ WHERE FIN_ID='" + FinId + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND SUBTYPE = 1 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND SUBTYPE = 1 AND DISPUTE_STATUS = 1 AND DC_NO = 'A')";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_FSSReportSettleProcess2(string FinId, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            //Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM VW_DISPUTE_ADJ WHERE FIN_ID='" + FinId + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 1 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 1 AND DISPUTE_STATUS = 1 AND DC_NO = 'A')";
            Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERM_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM VW_DISPUTE_ADJ WHERE FIN_ID='" + FinId + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND SUBTYPE = 1 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND SUBTYPE = 1 AND DISPUTE_STATUS = 1 AND DC_NO = 'A')";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        //TTUM - CREDITADJ A/C
        public SqlDataReader FSSReportSettleProcess3(string FinId, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            //Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM VW_DISPUTE_ADJ WHERE FIN_ID='" + FinId + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 2 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 2 AND DISPUTE_STATUS = 1 AND DC_NO = 'A')";
            Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERM_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM VW_DISPUTE_ADJ WHERE FIN_ID='" + FinId + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND SUBTYPE = 2 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND SUBTYPE = 2 AND DISPUTE_STATUS = 1 AND DC_NO = 'A')";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_FSSReportSettleProcess3(string FinId, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            //Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM VW_DISPUTE_ADJ WHERE FIN_ID='" + FinId + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 2 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 2 AND DISPUTE_STATUS = 1 AND DC_NO = 'A')";
            Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERM_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM VW_DISPUTE_ADJ WHERE FIN_ID='" + FinId + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND SUBTYPE = 2 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND SUBTYPE = 2 AND DISPUTE_STATUS = 1 AND DC_NO = 'A')";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        //TTUM - CHBK DEBITADJ A/C
        public SqlDataReader FSSReportSettleProcess4(string FinId, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            //Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM VW_DISPUTE_ADJ WHERE FIN_ID='" + FinId + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 3 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 3 AND DISPUTE_STATUS = 1 AND DC_NO = 'A')";
            Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERM_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM VW_DISPUTE_ADJ WHERE FIN_ID='" + FinId + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND SUBTYPE = 3 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND SUBTYPE = 3 AND DISPUTE_STATUS = 1 AND DC_NO = 'A')";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_FSSReportSettleProcess4(string FinId, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            //Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM VW_DISPUTE_ADJ WHERE FIN_ID='" + FinId + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 3 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 3 AND DISPUTE_STATUS = 1 AND DC_NO = 'A')";
            Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERM_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM VW_DISPUTE_ADJ WHERE FIN_ID='" + FinId + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND SUBTYPE = 3 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND SUBTYPE = 3 AND DISPUTE_STATUS = 1 AND DC_NO = 'A')";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        //TTUM - PRE-ARBITRATION APPROVED A/C
        public SqlDataReader FSSReportSettleProcess5(string FinId, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            //Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM VW_DISPUTE_ADJ WHERE FIN_ID='" + FinId + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 8 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 8 AND DISPUTE_STATUS = 1 AND DC_NO = 'A')";
            Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERM_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM VW_DISPUTE_ADJ WHERE FIN_ID='" + FinId + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND SUBTYPE = 8 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND SUBTYPE = 8 AND DISPUTE_STATUS = 1 AND DC_NO = 'A')";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_FSSReportSettleProcess5(string FinId, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            //Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM VW_DISPUTE_ADJ WHERE FIN_ID='" + FinId + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 8 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 8 AND DISPUTE_STATUS = 1 AND DC_NO = 'A')";
            Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERM_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM VW_DISPUTE_ADJ WHERE FIN_ID='" + FinId + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND SUBTYPE = 8 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND SUBTYPE = 8 AND DISPUTE_STATUS = 1 AND DC_NO = 'A')";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        //TTUM - GOOD FAITH APPROVED A/C
        public SqlDataReader FSSReportSettleProcess6(string FinId, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            //Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM VW_DISPUTE_ADJ WHERE FIN_ID='" + FinId + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 9 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 9 AND DISPUTE_STATUS = 1 AND DC_NO = 'A')";
            Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERM_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM VW_DISPUTE_ADJ WHERE FIN_ID='" + FinId + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND SUBTYPE = 9 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND SUBTYPE = 9 AND DISPUTE_STATUS = 1 AND DC_NO = 'A')";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_FSSReportSettleProcess6(string FinId, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            //Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM VW_DISPUTE_ADJ WHERE FIN_ID='" + FinId + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 9 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 9 AND DISPUTE_STATUS = 1 AND DC_NO = 'A')";
            Query = "SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERM_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM VW_DISPUTE_ADJ WHERE FIN_ID='" + FinId + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND SUBTYPE = 9 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND SUBTYPE = 9 AND DISPUTE_STATUS = 1 AND DC_NO = 'A')";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        //TTUM - CHBK APPROVED A/C
        public string FSSReportSettleProcess_Update_Sql(string Split_TblName, string gl_FileDT, string Split_DisputeID)
        {
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable DT = new DataTable();
            int COUNT = 0;
            string QUERY = string.Empty;
            QUERY = "UPDATE " + Split_TblName + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + "TATA_CBKACPTTTUM_" + gl_FileDT + ".TXT' WHERE DISPUTE_ID = '" + Split_DisputeID + "'";
            COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
            string Msg = "Finacle ID Updation Process is Completed Successfully...";
            return Msg;
        }
        public string FSSReportSettleProcess_Update_Oracle(string Split_TblName, string gl_FileDT, string Split_DisputeID)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable DT = new DataTable();
            int COUNT = 0;
            string QUERY = string.Empty;
            QUERY = "UPDATE " + Split_TblName + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + "TATA_CBKACPTTTUM_" + gl_FileDT + ".TXT' WHERE DISPUTE_ID = '" + Split_DisputeID + "'";
            COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
            string Msg = "Finacle ID Updation Process is Completed Successfully...";
            return Msg;
        }
        public string FSSReportSettleProcess_Insert_Sql(string FinId, string settleDT, string gl_FileDT, string Currdate, string UserName)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            QUERY = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "','" + settleDT.ToString().Trim() + "','" + "TATA_CBKACPT_" + gl_FileDT + ".TXT" + "','" + Currdate + "','" + UserName + "')";
            DAL.ExecuteDML(QUERY, CommandType.Text);
            string Msg = "Finacle ID Updation Process is Completed Successfully...";
            return Msg;
        }
        public string FSSReportSettleProcess_Insert_Oracle(string FinId, string settleDT, string gl_FileDT, string Currdate, string UserName)
        {
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            QUERY = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + FinId + "','" + settleDT.ToString().Trim() + "','" + "TATA_CBKACPT_" + gl_FileDT + ".TXT" + "','" + Currdate + "','" + UserName + "')";
            DAL.ExecuteDML(QUERY, CommandType.Text);
            string Msg = "Finacle ID Updation Process is Completed Successfully...";
            return Msg;
        }
        //TTUM - CREDITADJ A/C
        public string FSSReportSettleProcess_Update_Sql1(string FinId, string Split_TblName, string gl_FileDT, string Split_DisputeID)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable DT = new DataTable();
            int COUNT = 0;
            string QUERY = string.Empty;
            QUERY = "UPDATE " + Split_TblName + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + "TATA_CRADJ_" + gl_FileDT + ".TXT' WHERE FIN_ID='" + FinId + "' AND DISPUTE_ID = '" + Split_DisputeID + "'";
            COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
            string Msg = "Finacle ID Updation Process is Completed Successfully...";
            return Msg;
        }
        public string FSSReportSettleProcess_Update_Oracle1(string FinId, string Split_TblName, string gl_FileDT, string Split_DisputeID)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable DT = new DataTable();
            int COUNT = 0;
            string QUERY = string.Empty;
            QUERY = "UPDATE " + Split_TblName + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + "TATA_CRADJ_" + gl_FileDT + ".TXT' WHERE FIN_ID='" + FinId + "' AND DISPUTE_ID = '" + Split_DisputeID + "'";
            COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
            string Msg = "Finacle ID Updation Process is Completed Successfully...";
            return Msg;
        }
        public string FSSReportSettleProcess_Update_Sql2(string FinId, string Split_TblName, string gl_FileDT, string Split_DisputeID)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable DT = new DataTable();
            int COUNT = 0;
            string QUERY = string.Empty;
            QUERY = "UPDATE " + Split_TblName + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + "TATA_DRADJ_" + gl_FileDT + ".TXT' WHERE FIN_ID='" + FinId + "' AND DISPUTE_ID = '" + Split_DisputeID + "'";
            COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
            string Msg = "Finacle ID Updation Process is Completed Successfully...";
            return Msg;
        }
        public string FSSReportSettleProcess_Update_Oracle2(string FinId, string Split_TblName, string gl_FileDT, string Split_DisputeID)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable DT = new DataTable();
            int COUNT = 0;
            string QUERY = string.Empty;
            QUERY = "UPDATE " + Split_TblName + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + "TATA_DRADJ_" + gl_FileDT + ".TXT' WHERE FIN_ID='" + FinId + "' AND DISPUTE_ID = '" + Split_DisputeID + "'";
            COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
            string Msg = "Finacle ID Updation Process is Completed Successfully...";
            return Msg;
        }
        public string FSSReportSettleProcess_Update_Sql3(string FinId, string Split_TblName, string FSS_File_Name, string Split_DisputeID)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable DT = new DataTable();
            int COUNT = 0;
            string QUERY = string.Empty;
            QUERY = "UPDATE " + Split_TblName + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + FSS_File_Name + "' WHERE FIN_ID='" + FinId + "' AND DISPUTE_ID = '" + Split_DisputeID + "'";
            COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
            string Msg = "Finacle ID Updation Process is Completed Successfully...";
            return Msg;
        }
        public string FSSReportSettleProcess_Update_Oracle3(string FinId, string Split_TblName, string FSS_File_Name, string Split_DisputeID)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable DT = new DataTable();
            int COUNT = 0;
            string QUERY = string.Empty;
            QUERY = "UPDATE " + Split_TblName + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + FSS_File_Name + "' WHERE FIN_ID='" + FinId + "' AND DISPUTE_ID = '" + Split_DisputeID + "'";
            COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
            string Msg = "Finacle ID Updation Process is Completed Successfully...";
            return Msg;
        }
        public string FSSReportSettleProcess_Update_Sql4(string FinId, string Split_TblName, string FSS_File_Name, string Split_DisputeID)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            DataTable DT = new DataTable();
            int COUNT = 0;
            string QUERY = string.Empty;
            QUERY = "UPDATE " + Split_TblName + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + FSS_File_Name + "' WHERE FIN_ID='" + FinId + "' AND DISPUTE_ID = '" + Split_DisputeID + "'";
            COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
            string Msg = "Finacle ID Updation Process is Completed Successfully...";
            return Msg;
        }
        public string FSSReportSettleProcess_Update_Oracle4(string FinId, string Split_TblName, string FSS_File_Name, string Split_DisputeID)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DataTable DT = new DataTable();
            int COUNT = 0;
            string QUERY = string.Empty;
            QUERY = "UPDATE " + Split_TblName + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + FSS_File_Name + "' WHERE FIN_ID='" + FinId + "' AND DISPUTE_ID = '" + Split_DisputeID + "'";
            COUNT = DAL.ExecuteDML(QUERY, CommandType.Text);
            string Msg = "Finacle ID Updation Process is Completed Successfully...";
            return Msg;
        }

        //btnProcess_Click
        public SqlDataReader btnProcess(string FinId, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM RECON_DAY_END WHERE FIN_ID = '" + FinId + "' AND " + settleDT + "";
            return DAL.ReturnReader(Query, CommandType.Text);
        }
        public OracleDataReader Oracle_btnProcess(string FinId, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Query = "SELECT * FROM RECON_DAY_END WHERE FIN_ID = '" + FinId + "' AND " + settleDT + "";
            return DAL.ReturnReader(Query, CommandType.Text);
        }

        public bool btnProcessExtractionCheck(string FinId, DateTime settleDT)
        {
            try
            {
                int Cnt;
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    Query = "SELECT COUNT(FDATE) FROM RECON_EXTRACTINFO WHERE FIN_ID = '" + FinId + "' AND FDATE = '" + settleDT + "'";
                    Cnt = Convert.ToInt16(DAL.ReturnScalar(Query, CommandType.Text));
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    Query = "SELECT COUNT(FDATE) FROM RECON_EXTRACTINFO WHERE FIN_ID = '" + FinId + "' AND FDATE = '" + settleDT + "'";
                    DAL.ReturnScalar(Query, CommandType.Text);
                    Cnt = Convert.ToInt16(DAL.ReturnScalar(Query, CommandType.Text));
                }
                if (Cnt == 0)
                {
                    return true;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return false;

        }

        public bool btnProcessUploadCheck(string FinId, DateTime settleDT)
        {
            try
            {
                int Cnt;
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    Query = "SELECT COUNT(FDATE) FROM RECON_UPLOADINFO WHERE FIN_ID = '" + FinId + "' AND FDATE = '" + settleDT + "'";
                    Cnt = Convert.ToInt16(DAL.ReturnScalar(Query, CommandType.Text));
                }
                else
                {
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    Query = "SELECT COUNT(FDATE) FROM RECON_UPLOADINFO WHERE FIN_ID = '" + FinId + "' AND FDATE = '" + settleDT + "'";
                    DAL.ReturnScalar(Query, CommandType.Text);
                    Cnt = Convert.ToInt16(DAL.ReturnScalar(Query, CommandType.Text));
                }
                if (Cnt == 0)
                {
                    return true;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return false;
        }


        public bool btnProcessSwitchCheck(string FinId, DateTime settleDT)
        {
            try
            {
                int Cnt;
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Query1 = "SELECT dbo.Udf_GetTableQuery('PAN,FIN_ID,TXN_SETTLED_DATE','" + FinId + "','A','A')";
                    Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

                    Query = "SELECT COUNT(PAN) " + Query1 + " WHERE FIN_ID = '" + FinId + "' AND TXN_SETTLED_DATE = '" + settleDT + "'";
                    Cnt = Convert.ToInt16(DAL.ReturnScalar(Query, CommandType.Text));
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Query1 = "SELECT dbo.Udf_GetTableQuery('PAN,FIN_ID,TXN_SETTLED_DATE','" + FinId + "','A','A')";
                    Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

                    Query = "SELECT COUNT(PAN) " + Query1 + " WHERE FIN_ID = '" + FinId + "' AND TXN_SETTLED_DATE = '" + settleDT + "'";
                    Cnt = Convert.ToInt16(DAL.ReturnScalar(Query, CommandType.Text));
                }
                if (Cnt == 0)
                {
                    return true;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                ex.Message.ToString();
            }
            return false;

        }


        public bool btnProcessMemberCheck(string FinId, DateTime settleDT)
        {
            try
            {
                int Cnt;
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Query1 = "SELECT dbo.Udf_GetTableQuery('PAN,FIN_ID,TXN_SETTLED_DATE','" + FinId + "','A','A')";
                    Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

                    Query = "SELECT COUNT(PAN) " + Query1 + " WHERE FIN_ID = '" + FinId + "' AND TXN_SETTLED_DATE = '" + settleDT + "'";
                    Cnt = Convert.ToInt16(DAL.ReturnScalar(Query, CommandType.Text));
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Query1 = "SELECT dbo.Udf_GetTableQuery('PAN,FIN_ID,TXN_SETTLED_DATE','" + FinId + "','A','A')";
                    Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

                    Query = "SELECT COUNT(PAN) " + Query1 + " WHERE FIN_ID = '" + FinId + "' AND TXN_SETTLED_DATE = '" + settleDT + "'";
                    Cnt = Convert.ToInt16(DAL.ReturnScalar(Query, CommandType.Text));
                }
                if (Cnt == 0)
                {
                    return true;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return false;
        }


        public bool btnProcessHostCheck(string FinId, DateTime settleDT)
        {
            try
            {
                int Cnt;
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Query1 = "SELECT dbo.Udf_GetTableQuery('PAN,FIN_ID,TXN_SETTLED_DATE','" + FinId + "','A','A')";
                    Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

                    Query = "SELECT COUNT(PAN) " + Query1 + " WHERE FIN_ID = '" + FinId + "' AND TXN_SETTLED_DATE = '" + settleDT + "'";
                    Cnt = Convert.ToInt16(DAL.ReturnScalar(Query, CommandType.Text));
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Query1 = "SELECT dbo.Udf_GetTableQuery('PAN,FIN_ID,TXN_SETTLED_DATE','" + FinId + "','A','A')";
                    Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

                    Query = "SELECT COUNT(PAN) " + Query1 + " WHERE FIN_ID = '" + FinId + "' AND TXN_SETTLED_DATE = '" + settleDT + "'";
                    Cnt = Convert.ToInt16(DAL.ReturnScalar(Query, CommandType.Text));
                }
                if (Cnt == 0)
                {
                    return true;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return false;
        }


        public bool btnProcessATMCheck(string FinId, DateTime settleDT)
        {
            try
            {
                int Cnt;
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    string Query1 = "SELECT dbo.Udf_GetTableQuery('PAN,FIN_ID,TXN_SETTLED_DATE','" + FinId + "','A','A')";
                    Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

                    Query = "SELECT COUNT(PAN) " + Query1 + " WHERE FIN_ID = '" + FinId + "' AND TXN_SETTLED_DATE = '" + settleDT + "'";
                    Cnt = Convert.ToInt16(DAL.ReturnScalar(Query, CommandType.Text));
                }
                else
                {
                    FinId = HttpContext.Current.Session["FinID"].ToString();
                    SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                    string Query1 = "SELECT dbo.Udf_GetTableQuery('PAN,FIN_ID,TXN_SETTLED_DATE','" + FinId + "','A','A')";
                    Query1 = DAL.ReturnScalar(Query1, CommandType.Text);

                    Query = "SELECT COUNT(PAN) " + Query1 + " WHERE FIN_ID = '" + FinId + "' AND TXN_SETTLED_DATE = '" + settleDT + "'";
                    Cnt = Convert.ToInt16(DAL.ReturnScalar(Query, CommandType.Text));
                }
                if (Cnt == 0)
                {
                    return true;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
            return false;
        }
        public string btnProcess_Insert_Oracle(string FinId, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            QUERY = "INSERT INTO RECON_DAY_END VALUES ('" + FinId + "','" + settleDT + "')";
            DAL.ExecuteDML(QUERY, CommandType.Text);
            string Msg = "Day End Process completed...!";
            return Msg;
        }
        public string btnProcess_Insert_SQL(string FinId, string settleDT)
        {
            FinId = HttpContext.Current.Session["FinID"].ToString();
            SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
            string QUERY = string.Empty;
            QUERY = "INSERT INTO RECON_DAY_END VALUES ('" + FinId + "','" + settleDT + "')";
            DAL.ExecuteDML(QUERY, CommandType.Text);
            string Msg = "Day End Process completed...!";
            return Msg;
        }
    }

    public class BL_Task_Reject_Records : ActivityLog
    {
        string Query;
        string Qry;
        public BL_Task_Reject_Records()
        {
            Query = string.Empty;
        }
        public DataTable Gefileinfo(string FileName)
        {
            string Query = string.Empty;
            DataTable dt = new DataTable();
            Query = "SELECT FNAME,Replace(CONVERT(VarChar(50), FDATE, 6),' ','-') FROM RECON_EXTRACTINFO WHERE FNAME='" + FileName + "'";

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
            return dt;
        }

        //public string FormatDate(string orgDateFormat, string sourceDate, string ConvertFormat)
        //{
        //    string ReturnDate = string.Empty;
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
        //            ReturnDate = temp.ToString(ConvertFormat);
        //            return ReturnDate;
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
        //            return ReturnDate = temp.ToString(ConvertFormat);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ex.ToString();
        //        return ReturnDate = "";
        //    }
        //}

        public void GridPopulation(GridView gv, string StartSettlementDate, string EndSettlementDate)
        {
            string Status = string.Empty;

            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {

                Qry = "Select FNAME as FileName,TOTAL_REC_COUNT as TotalCount,EXTRACT_REC_COUNT as SuccessCount,REJECT_REC_COUNT as RejectedCount,STATUS as Status,to_char(FDATE,'dd-mm-yyyy') as FileDate,TO_CHAR(EXTRACTDATE,'dd-mm-yyyy') as ProcessDate From RECON_EXTRACTINFO where to_char(EXTRACTDATE,'dd-mm-yyyy')=to_char(sysdate,'dd-mm-yyyy') and fin_id='" + HttpContext.Current.Session["FinId"].ToString() + "'";

                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);


            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {

                Qry = "SELECT FNAME FILENAME,TOTAL_REC_COUNT TOTALCOUNT,EXTRACT_REC_COUNT SUCCESSCOUNT,REJECT_REC_COUNT REJECTEDCOUNT,STATUS STATUS,CONVERT(VARCHAR,FDATE,103) FILEDATE,CONVERT(VARCHAR,EXTRACTDATE,103) as ProcessDate  FROM RECON_EXTRACTINFO WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' AND EXTRACTDATE BETWEEN '" + StartSettlementDate + "' AND '" + EndSettlementDate + "' ";
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            gv.DataSource = dt;
            if (dt.Rows.Count > 0)
                gv.DataBind();
        }

        public void GridPopulationFD(GridView gv, string FileDateFrom, string FileDateTo)
        {
            string Status = string.Empty;
            string Msg = string.Empty;
            DataTable dt = new DataTable();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                Qry = "Select FNAME as FileName,TOTAL_REC_COUNT as TotalCount,EXTRACT_REC_COUNT as SuccessCount,REJECT_REC_COUNT as RejectedCount,STATUS as Status,to_char(FDATE,'dd-mm-yyyy') as FileDate,TO_CHAR(EXTRACTDATE,'dd-mm-yyyy') as ProcessDate From RECON_EXTRACTINFO where to_char(EXTRACTDATE,'dd-mm-yyyy')=to_char(sysdate,'dd-mm-yyyy') and fin_id='" + HttpContext.Current.Session["FinId"].ToString() + "'";
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            else if (HttpContext.Current.Session["General_DB"].ToString() == "2")
            {
                Qry = "SELECT FNAME FILENAME,TOTAL_REC_COUNT TOTALCOUNT,EXTRACT_REC_COUNT SUCCESSCOUNT,REJECT_REC_COUNT REJECTEDCOUNT,STATUS STATUS,CONVERT(VARCHAR,FDATE,103) FILEDATE,CONVERT(VARCHAR,EXTRACTDATE,103) as ProcessDate FROM RECON_EXTRACTINFO WHERE FIN_ID='" + HttpContext.Current.Session["FinId"].ToString() + "' AND FDATE BETWEEN '" + FileDateFrom + "' AND '" + FileDateTo + "' ";
                SqlDAL DAL = new SqlDAL(HttpContext.Current.Session);
                DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            }
            gv.DataSource = dt;
            if (dt.Rows.Count > 0)
                gv.DataBind();
        }

    }

}


