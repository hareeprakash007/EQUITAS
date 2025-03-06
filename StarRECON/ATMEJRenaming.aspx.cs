using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OracleClient;

using System.Data.SqlClient;
using Recon_Common;
using Recon_Configuration;
using Recon_TaskOperations;
using System.IO;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Collections;
using System.Configuration;
using System.Threading;
using System.Net;
using Tamir.SharpSsh;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Xml;
using Excel;
using MySql.Data.MySqlClient;
using Spire.Xls;
using Renci.SshNet;



namespace StarRECON
{
    public partial class ATMEJRenaming : System.Web.UI.Page
    {
        BL_Task_EJRenaming ObjEJ = new BL_Task_EJRenaming();
        BL_Task_Extract_Upload objTask = new BL_Task_Extract_Upload();
        PCIDSS.PCIDSS PCI = new PCIDSS.PCIDSS();
        public string ScreenName = "ATMEJRenaming";
        string SourcePath = string.Empty;
        string DestPath = string.Empty;
        string SrcIpaddress = string.Empty;
        string SrcUserName = string.Empty;
        string SrcPassword = string.Empty;
        string ENTITY_ID = string.Empty;
        DataSet result = new DataSet();
        string outfilename, dateformart, Filedate, date, Year, Month;
        string ExtractFilesPath = string.Empty;
        string ExcelUploadPath = string.Empty;
        [DllImport("advapi32.DLL", SetLastError = true)]
        public static extern int LogonUser(string lpszUsername, string lpszDomain, string lpszPassword, int dwLogonType, int dwLogonProvider, ref IntPtr phToken);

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
                if (!IsPostBack)
                {
                    objTask.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\ExcelUpload\");
                    objTask.createDirectory(new string[] { HttpContext.Current.Session["UserName"].ToString() }, @"Files\Extraction\Files\");
                    ExtractFilesPath = Server.MapPath(@"Files\Extraction\Files\")  + HttpContext.Current.Session["UserName"].ToString() + "\\";
                    ExcelUploadPath = Server.MapPath(@"Files\ExcelUpload\")  + HttpContext.Current.Session["UserName"].ToString() + "\\";
                }
            }
            catch (Exception ex)
            {
                ObjEJ.Write("Exception in PageLoad" + ex.ToString());
            }
        }

        protected void btnProcess_Click(object sender, EventArgs e)
        {
            ExtractFilesPath = Server.MapPath(@"Files\Extraction\Files\")  + HttpContext.Current.Session["UserName"].ToString() + "\\";
            ExcelUploadPath = Server.MapPath(@"Files\ExcelUpload\")  + HttpContext.Current.Session["UserName"].ToString() + "\\";

            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                if (ddltxntype.SelectedValue == "1")
                {
                    //SFTP(txtdate.Text);
                    //FileRenaming(txtdate.Text);
                    string date = Convert.ToDateTime(txtdate.Text).ToString("ddMMyyyy");
                    if (fileUpload1.HasFile)
                    {
                        HttpFileCollection hfcFiles = Request.Files;
                        if (hfcFiles.Count > 0)
                        {
                            for (int i = 0; i < hfcFiles.Count; i++)
                            {

                                HttpPostedFile hpfPostedFile = hfcFiles[i];
                                //int count = dt.AsEnumerable().Count(row => row.Field<string>("EXTENSION").Equals(Path.GetExtension(hpfPostedFile.FileName.Trim().ToUpper()).Replace(".", "")));
                                if (!File.Exists(ExcelUploadPath + hpfPostedFile.FileName.Trim()))
                                {
                                    //objTask.Write("Files Name & Path : " + ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                    hpfPostedFile.SaveAs(ExcelUploadPath + hpfPostedFile.FileName.Trim().ToUpper());
                                    getExcelData(ExcelUploadPath + hpfPostedFile.FileName.Trim().ToUpper(), ExtractFilesPath + "BOAETHSWITCH" + date + ".CSV", date, hpfPostedFile.FileName.Trim().ToUpper());
                                    //Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                    // Files[1, i] = "File Saved Successfully";
                                }
                                else
                                {
                                    //Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                    //Files[1, i] = "File already exists in the path";
                                }

                            }
                        }
                    }
                   
                    ObjEJ.LabelMessage(lblMsg, " ENS File uploaded successfully", "S");
                }
                else if (ddltxntype.SelectedValue == "12")
                {
                    //SFTP(txtdate.Text);
                    //FileRenaming(txtdate.Text);
                    string date1 = Convert.ToDateTime(txtdate.Text).ToString("dd-MM-yyyy");
                    if (fileUpload1.HasFile)
                    {
                        HttpFileCollection hfcFiles = Request.Files;
                        if (hfcFiles.Count > 0)
                        {
                            for (int i = 0; i < hfcFiles.Count; i++)
                            {
                                HttpPostedFile hpfPostedFile = hfcFiles[i];
                                //int count = dt.AsEnumerable().Count(row => row.Field<string>("EXTENSION").Equals(Path.GetExtension(hpfPostedFile.FileName.Trim().ToUpper()).Replace(".", "")));
                                if (!File.Exists(ExcelUploadPath + hpfPostedFile.FileName.Trim()))
                                {
                                    //objTask.Write("Files Name & Path : " + ExtractFilesPath + hpfPostedFile.FileName.Trim().ToUpper());
                                    hpfPostedFile.SaveAs(ExcelUploadPath + hpfPostedFile.FileName.Trim().ToUpper());
                                    getExcelData(ExcelUploadPath + hpfPostedFile.FileName.Trim().ToUpper(), ExtractFilesPath + "BOADISPUT" + date1 + ".CSV", date1, hpfPostedFile.FileName.Trim().ToUpper());
                                    //Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                    // Files[1, i] = "File Saved Successfully";
                                }
                                else
                                {
                                    //Files[0, i] = hpfPostedFile.FileName.Trim().ToUpper();
                                    //Files[1, i] = "File already exists in the path";
                                }

                            }
                        }
                    }
                    ObjEJ.LabelMessage(lblMsg, " ENS Dispute File uploaded successfully", "S");
                }
                else if (ddltxntype.SelectedValue == "2")
                {
                    //exeexcute();
                    // atmf();
                    // Nostrocopyserver(txtdate.Text);
                    //NostroFileRenaming(txtdate.Text);
                    //ObjEJ.LabelMessage(lblMsg, " Nostro file Renamed Successfully", "S");
                    CheckpointInwardRTGS(txtdate.Text, ExtractFilesPath);
                    CheckpointOutwardRTGS(txtdate.Text, ExtractFilesPath);
                    ObjEJ.LabelMessage(lblMsg, " RTGS file fetched Successfully", "S");

                }

                else if (ddltxntype.SelectedValue == "3")
                {
                    //HOSTFileRenaming(txtdate.Text);
                    //ObjEJ.LabelMessage(lblMsg, " HOST file Renamed Successfully", "S");
                    CheckpointInwardCheque(txtdate.Text, ExtractFilesPath);
                    CheckpointOutwardCheque(txtdate.Text, ExtractFilesPath);
                    ObjEJ.LabelMessage(lblMsg, " Cheque file fetched Successfully", "S");
                }
                else if (ddltxntype.SelectedValue == "4")
                {
                    //HOSTFileRenaming(txtdate.Text);
                    //ObjEJ.LabelMessage(lblMsg, " HOST file Renamed Successfully", "S");
                    CheckpointGizepayCBS(txtdate.Text, ExtractFilesPath);
                }

                else if (ddltxntype.SelectedValue == "5")
                {
                    //HOSTFileRenaming(txtdate.Text);
                    //ObjEJ.LabelMessage(lblMsg, " HOST file Renamed Successfully", "S");
                    CheckpointTopupStmt(txtdate.Text, ExtractFilesPath);
                    CheckpointTopup(txtdate.Text, ExtractFilesPath);
                    CheckpointGizeLog(txtdate.Text, ExtractFilesPath);
                    ObjEJ.LabelMessage(lblMsg, " Topup file fetched Successfully", "S");
                }
                else if (ddltxntype.SelectedValue == "6")
                {
                    //HOSTFileRenaming(txtdate.Text);
                    //ObjEJ.LabelMessage(lblMsg, " HOST file Renamed Successfully", "S");
                    CheckpointENSISS(txtdate.Text, ExtractFilesPath);
                    CheckpointENSACQ(txtdate.Text, ExtractFilesPath);
                    ObjEJ.LabelMessage(lblMsg, " ENS Account statement file fetched Successfully", "S");
                }
                else if (ddltxntype.SelectedValue == "7")
                {
                    //HOSTFileRenaming(txtdate.Text);
                    //ObjEJ.LabelMessage(lblMsg, " HOST file Renamed Successfully", "S");
                    CheckpointP2PISS(txtdate.Text, ExtractFilesPath);
                    CheckpointP2PACQ(txtdate.Text, ExtractFilesPath);
                    ObjEJ.LabelMessage(lblMsg, " P2P statement file fetched Successfully", "S");
                }

                else if (ddltxntype.SelectedValue == "8")
                {
                    //HOSTFileRenaming(txtdate.Text);
                    //ObjEJ.LabelMessage(lblMsg, " HOST file Renamed Successfully", "S");
                    CheckpointADVICE(txtdate.Text, ExtractFilesPath);
                    CheckpointPAYMENT(txtdate.Text, ExtractFilesPath);
                    ObjEJ.LabelMessage(lblMsg, "Advice and Payment file fetched Successfully", "S");
                }
                else if (ddltxntype.SelectedValue == "9")
                {
                    //HOSTFileRenaming(txtdate.Text);
                    //ObjEJ.LabelMessage(lblMsg, " HOST file Renamed Successfully", "S");
                    CheckpointPGCBS(txtdate.Text, ExtractFilesPath);
                    ObjEJ.LabelMessage(lblMsg, "Payment gateway file fetched Successfully", "S");
                }
                else if (ddltxntype.SelectedValue == "10")
                {
                    //HOSTFileRenaming(txtdate.Text);
                    //ObjEJ.LabelMessage(lblMsg, " HOST file Renamed Successfully", "S");
                    CheckpointNOSTRO(txtdate.Text, ExtractFilesPath);
                    ObjEJ.LabelMessage(lblMsg, "Nostro file fetched Successfully", "S");
                }
                else if (ddltxntype.SelectedValue == "11")
                {
                    //HOSTFileRenaming(txtdate.Text);XMLCHKPNTSTMTBILL.xml


                    //ObjEJ.LabelMessage(lblMsg, " HOST file Renamed Successfully", "S");
                    ////CheckpointBILLPAY(txtdate.Text);
                    ////CheckpointTELEBIRR(txtdate.Text);
                    ////CheckpointTELEBILL(txtdate.Text);
                    ////CheckpointGIZEDSTV(txtdate.Text);
                    ////ObjEJ.LabelMessage(lblMsg, "Bill payment files fetched Successfully", "S");

                    //HOSTFileRenaming(txtdate.Text);XMLCHKPNTSTMTBILL.xml


                    //ObjEJ.LabelMessage(lblMsg, " HOST file Renamed Successfully", "S");
                    //=====Switch Side Bill Pay===//
                    CheckpointBILLPAYTELLEBIRR(txtdate.Text, ExtractFilesPath);
                    CheckpointBILLPAYTELLEBILL(txtdate.Text, ExtractFilesPath);
                    CheckpointBILLPAYDSTV(txtdate.Text, ExtractFilesPath);
                    CheckpointBILLWEBSPRIX(txtdate.Text, ExtractFilesPath);

                    //=====Host Side Bill Pay===//
                    CheckpointTELEBIRR(txtdate.Text, ExtractFilesPath);
                    CheckpointTELEBILLDSTV(txtdate.Text, ExtractFilesPath);
                    CheckpointGIZEDSTV(txtdate.Text, ExtractFilesPath);
                    CheckpointGIZEWEBSPRIX(txtdate.Text, ExtractFilesPath);
                    ObjEJ.LabelMessage(lblMsg, "Bill payment files fetched Successfully", "S");
                }
                else if (ddltxntype.SelectedValue == "13")
                {
                    CBSNOSTRO(txtdate.Text, ExtractFilesPath);
                    ObjEJ.LabelMessage(lblMsg, "Nostro files fetched Successfully", "S");
                }
                else if (ddltxntype.SelectedValue == "14")
                {
                    CASHGO(txtdate.Text, ExtractFilesPath);
                    //CASHGOCBS(txtdate.Text);
                    ObjEJ.LabelMessage(lblMsg, "Cashgo files fetched Successfully", "S");
                }
                else if (ddltxntype.SelectedValue == "15")//Prepaid
                {
                    Prepaid(txtdate.Text, ExtractFilesPath);
                    //CASHGOCBS(txtdate.Text);
                    ObjEJ.LabelMessage(lblMsg, "Prepaid files fetched Successfully", "S");
                }
                else if (ddltxntype.SelectedValue == "16")//Prepaid load
                {
                    PrepaidSWITCH(txtdate.Text, ExtractFilesPath);
                    PrepaidHOST(txtdate.Text, ExtractFilesPath);
                    //CASHGOCBS(txtdate.Text);
                    ObjEJ.LabelMessage(lblMsg, "Prepaid files fetched Successfully", "S");
                }
                else if (ddltxntype.SelectedValue == "17")//SFTP SWIFT FILE
                {
                    SFTPSWIFT(txtdate.Text, ExtractFilesPath);                   
                    //CASHGOCBS(txtdate.Text);
                    ObjEJ.LabelMessage(lblMsg, "Sftp Swift files fetched Successfully", "S");
                }

            }
            catch (Exception ex)
            { ObjEJ.Write("Exception in btnProcess_Click" + ex.ToString()); }
        }

        //CHANGED ORACLE TO SQL CONNECTION


        private void CASHGO(string txndate, string Desfloderpath)
        {

            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCHKPNTCASHGO.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCHKPNTCASHGO.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCHKPNTCASHGO.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCHKPNTCASHGO.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCHKPNTCASHGO.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }
                // ObjEJ.LabelMessage(lblMsg, " Outward RTGS file fetched Successfully", "S");
            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
            // }


        }
        private void Prepaid(string txndate, string Desfloderpath)
        {

            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLPrepaidCBS.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLPrepaidCBS.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLPrepaidCBS.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLPrepaidCBS.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLPrepaidCBS.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }
                // ObjEJ.LabelMessage(lblMsg, " Outward RTGS file fetched Successfully", "S");
            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
            // }


        }


        private void PrepaidSWITCH(string txndate, string Desfloderpath)
        {

            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLPrepaidloadswitch.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLPrepaidCBS.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLPrepaidloadswitch.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLPrepaidloadswitch.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLPrepaidloadswitch.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }
                // ObjEJ.LabelMessage(lblMsg, " Outward RTGS file fetched Successfully", "S");
            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
            // }


        }
        private void PrepaidHOST(string txndate, string Desfloderpath)
        {

            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLPrepaidLOADHOST.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLPrepaidCBS.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLPrepaidLOADHOST.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLPrepaidLOADHOST.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLPrepaidLOADHOST.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }
                // ObjEJ.LabelMessage(lblMsg, " Outward RTGS file fetched Successfully", "S");
            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
            // }


        }
        private void CASHGOCBS(string txndate)
        {

            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCHKPNTCASHGOCBS.xml", "DBLINK");
            string Desfloderpath = GetXMLNodeValue("XMLCHKPNTCASHGOCBS.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCHKPNTCASHGOCBS.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCHKPNTCASHGOCBS.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCHKPNTCASHGOCBS.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }
                // ObjEJ.LabelMessage(lblMsg, " Outward RTGS file fetched Successfully", "S");
            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
            // }


        }
        private void CheckpointGIZEDSTV(string txndate, string Desfloderpath)
        {
            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCHKPNTGIZEDSTV.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCHKPNTGIZEDSTV.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCHKPNTGIZEDSTV.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCHKPNTGIZEDSTV.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCHKPNTGIZEDSTV.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                //OracleConnection con;
                //OracleCommand com = new OracleCommand();
                //OracleDataAdapter ada = new OracleDataAdapter();  
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }

            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }
        private void CheckpointGIZEWEBSPRIX(string txndate, string Desfloderpath)
        {
            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCBSTELEBILLWEBSPRIX.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCBSTELEBILLWEBSPRIX.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCBSTELEBILLWEBSPRIX.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCBSTELEBILLWEBSPRIX.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCBSTELEBILLWEBSPRIX.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                //OracleConnection con;
                //OracleCommand com = new OracleCommand();
                //OracleDataAdapter ada = new OracleDataAdapter();  
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }

            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }
        private void CheckpointTELEBILLDSTV(string txndate, string Desfloderpath)
        {
            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCBSTELEBILLDSTV.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCBSTELEBILLDSTV.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCBSTELEBILLDSTV.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCBSTELEBILLDSTV.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCBSTELEBILLDSTV.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();

                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }

            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }
        private void CheckpointTELEBIRR(string txndate, string Desfloderpath)
        {
            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCHKPNTCBSTELEBIRR.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCHKPNTCBSTELEBIRR.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCHKPNTCBSTELEBIRR.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCHKPNTCBSTELEBIRR.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCHKPNTCBSTELEBIRR.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();

                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }

            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }
        private void CheckpointBILLPAYTELLEBIRR(string txndate, string Desfloderpath)
        {
            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;//XMLCHKPNTSTMTBILL.xml
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLBILLTELLEBIRR.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue(destpath);
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLBILLTELLEBIRR.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLBILLTELLEBIRR.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLBILLTELLEBIRR.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                SqlConnection con;
                SqlCommand com = new SqlCommand();
                SqlDataAdapter ada = new SqlDataAdapter();
                DataTable dt = new DataTable();
                con = new SqlConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new SqlDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }

            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }
        private void CheckpointBILLPAYTELLEBILL(string txndate, string Desfloderpath)
        {
            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;//XMLCHKPNTSTMTBILL.xml
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLBILLTELLEBILL.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLBILLTELLEBILL.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLBILLTELLEBILL.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLBILLTELLEBILL.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLBILLTELLEBILL.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                SqlConnection con;
                SqlCommand com = new SqlCommand();
                SqlDataAdapter ada = new SqlDataAdapter();
                DataTable dt = new DataTable();
                con = new SqlConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new SqlDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }

            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }
        private void CheckpointBILLPAYDSTV(string txndate, string Desfloderpath)
        {
            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;//XMLCHKPNTSTMTBILL.xml
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLBILLDSTV.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLBILLDSTV.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLBILLDSTV.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLBILLDSTV.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLBILLDSTV.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                SqlConnection con;
                SqlCommand com = new SqlCommand();
                SqlDataAdapter ada = new SqlDataAdapter();
                DataTable dt = new DataTable();
                con = new SqlConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new SqlDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }

            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }
        private void CheckpointBILLWEBSPRIX(string txndate, string Desfloderpath)
        {
            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;//XMLCHKPNTSTMTBILL.xml
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLBILLWEBSPRIX.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLBILLWEBSPRIX.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLBILLWEBSPRIX.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLBILLWEBSPRIX.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLBILLWEBSPRIX.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                SqlConnection con;
                SqlCommand com = new SqlCommand();
                SqlDataAdapter ada = new SqlDataAdapter();
                DataTable dt = new DataTable();
                con = new SqlConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new SqlDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }

            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }

        //==============================================================

        private void CheckpointNOSTRO(string txndate, string Desfloderpath)
        {
            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCHKPNTLEDGER.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCHKPNTLEDGER.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCHKPNTLEDGER.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCHKPNTLEDGER.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCHKPNTLEDGER.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }

            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }
        private void CheckpointPGCBS(string txndate, string Desfloderpath)
        {
            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCHKPNTPGCBS.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCHKPNTPGCBS.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCHKPNTPGCBS.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCHKPNTPGCBS.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCHKPNTPGCBS.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }

            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }
        private void CheckpointPAYMENT(string txndate, string Desfloderpath)
        {
            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCHKPNTPAYMENT.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCHKPNTPAYMENT.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCHKPNTPAYMENT.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCHKPNTPAYMENT.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCHKPNTPAYMENT.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }

            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }
        private void CheckpointADVICE(string txndate, string Desfloderpath)
        {
            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCHKPNTADVICE.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCHKPNTADVICE.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCHKPNTADVICE.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCHKPNTADVICE.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCHKPNTADVICE.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }

            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }
        private void CheckpointGizeLog(string txndate, string Desfloderpath)
        {
            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCHKPNTGIZELOG.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCHKPNTGIZELOG.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCHKPNTGIZELOG.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCHKPNTGIZELOG.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCHKPNTGIZELOG.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }

            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }
        private void CheckpointP2PACQ(string txndate, string Desfloderpath)
        {
            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCHKPNTP2PACQUIRER.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCHKPNTP2PACQUIRER.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCHKPNTP2PACQUIRER.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCHKPNTP2PACQUIRER.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCHKPNTP2PACQUIRER.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }

            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }
        private void CheckpointP2PISS(string txndate, string Desfloderpath)
        {
            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCHKPNTP2PISSUER.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCHKPNTP2PISSUER.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCHKPNTP2PISSUER.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCHKPNTP2PISSUER.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCHKPNTP2PISSUER.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }

            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }
        private void CheckpointENSISS(string txndate, string Desfloderpath)
        {
            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCHKPNTENSISS.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCHKPNTENSISS.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCHKPNTENSISS.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCHKPNTENSISS.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCHKPNTENSISS.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }

            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }
        private void CheckpointENSACQ(string txndate, string Desfloderpath)
        {
            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCHKPNTENSACQ.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCHKPNTENSACQ.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCHKPNTENSACQ.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCHKPNTENSACQ.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCHKPNTENSACQ.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }

            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }
        private void CheckpointTopup(string txndate, string Desfloderpath)
        {
            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCHKPNTTOP.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCHKPNTTOP.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCHKPNTTOP.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCHKPNTTOP.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("yyyy-MM-dd");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCHKPNTTOP.xml", "ViewQuery");
            result = result.Replace("@@DATE", Valuedatee);
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");

                MySqlConnection con;
                MySqlCommand com = new MySqlCommand();
                MySqlDataAdapter ada = new MySqlDataAdapter();
                DataTable dt = new DataTable();
                con = new MySqlConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new MySqlDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }

            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }
        private void CheckpointTopupStmt(string txndate, string Desfloderpath)
        {
            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCHKPNTTOPSTMT.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCHKPNTTOPSTMT.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCHKPNTTOPSTMT.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCHKPNTTOPSTMT.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCHKPNTTOPSTMT.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }

            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }
        private void CheckpointGizepayCBS(string txndate, string Desfloderpath)
        {
            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCHKPNTGIZECBS.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCHKPNTGIZECBS.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCHKPNTGIZECBS.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCHKPNTGIZECBS.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCHKPNTGIZECBS.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }
                CheckpointGizepay(txndate, ExtractFilesPath);
            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }

        private void CheckpointInwardCheque(string txndate, string Desfloderpath)
        {

            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCHKPNTINWCHEQ.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCHKPNTINWCHEQ.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCHKPNTINWCHEQ.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCHKPNTINWCHEQ.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCHKPNTINWCHEQ.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }
                // ObjEJ.LabelMessage(lblMsg, "Inward CHEQUE file fetched Successfully", "S");
            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }

        private void CheckpointOutwardCheque(string txndate, string Desfloderpath)
        {

            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCHKPNTOWTCHEQ.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCHKPNTOWTCHEQ.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCHKPNTOWTCHEQ.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCHKPNTOWTCHEQ.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCHKPNTOWTCHEQ.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }
                //ObjEJ.LabelMessage(lblMsg, " Outward CHEQUE file fetched Successfully", "S");
            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }


        private void CheckpointInwardRTGS(string txndate, string Desfloderpath)
        {

            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCHKPNTINWRTGS.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCHKPNTINWRTGS.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCHKPNTINWRTGS.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCHKPNTINWRTGS.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCHKPNTINWRTGS.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }
                //ObjEJ.LabelMessage(lblMsg, " Inward RTGS file fetched Successfully", "S");
            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
            // }

        }
        private void CheckpointOutwardRTGS(string txndate, string Desfloderpath)
        {

            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCHKPNTOWTRTGS.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCHKPNTOWTRTGS.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCHKPNTOWTRTGS.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCHKPNTOWTRTGS.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCHKPNTOWTRTGS.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }
                // ObjEJ.LabelMessage(lblMsg, " Outward RTGS file fetched Successfully", "S");
            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
            // }


        }
        private void CheckpointGizepay(string txndate, string Desfloderpath)
        {
            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCHKPNTGIZE.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCHKPNTGIZE.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCHKPNTGIZE.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCHKPNTGIZE.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCHKPNTGIZE.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }
                ObjEJ.LabelMessage(lblMsg, " GizePay file fetched Successfully", "S");
            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }

        private void CBSNOSTRO(string txndate, string Desfloderpath)
        {

            DateTime date1 = new DateTime();
            DateTime date2 = new DateTime();

            string filedatee = "";
            string Valuedatee = "";
            string extractFiledate = "";
            string ViewQuery;
            EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
            string DBLINK = GetXMLNodeValue("XMLCBSNOSTRO.xml", "DBLINK");
            //string Desfloderpath = GetXMLNodeValue("XMLCBSNOSTRO.xml", "Desfloderpath");
            if (!Directory.Exists(Desfloderpath))
            {
                Directory.CreateDirectory(Desfloderpath);
            }
            //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
            //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
            string Filename = GetXMLNodeValue("XMLCBSNOSTRO.xml", "Filename");
            string filedateformart = GetXMLNodeValue("XMLCBSNOSTRO.xml", "filedateformart");
            //====================================
            date1 = Convert.ToDateTime(txndate.ToString());
            filedatee = date1.ToString("dd-MMM-yyyy");

            //============================

            date2 = Convert.ToDateTime(txndate.ToString());
            Valuedatee = date2.ToString("dd-MMM-yyyy");
            extractFiledate = date2.ToString(filedateformart);

            //=================================
            //string path = "C:\\Query\\CHECKPOINT\\CHEQUE";
            //var files = Directory.GetFiles(path, "*.txt");
            //string[] text;
            //foreach (var item in files)
            //{
            //Filename = Path.GetFileName(item);
            //Filename = Filename.Remove(Filename.LastIndexOf("."));
            //text = File.ReadAllLines(item);
            //text = text.Select(x => x.Replace("Txndate", "'" + filedatee + "'")).ToArray();
            //text = text.Select(x => x.Replace("Valuedate", "'" + Valuedatee + "'")).ToArray();
            string result = GetXMLNodeValue("XMLCBSNOSTRO.xml", "ViewQuery");
            result = result.Replace("@@DATE", txndate.ToUpper());
            DBLINK = Obj2010.DecryptText(DBLINK);
            Filename = Desfloderpath + "\\" + Filename + extractFiledate + ".CSV";
            string oradb = DBLINK;

            try
            {
                // string extractFiledate = DateTime.Now.ToString("dd-MM-yyyy");
                OracleConnection con;
                OracleCommand com = new OracleCommand();
                OracleDataAdapter ada = new OracleDataAdapter();
                DataTable dt = new DataTable();
                con = new OracleConnection(oradb);
                Write("Connection 1");
                con.Open();
                Write("Connection OPEN");
                com.Connection = con;
                com.CommandText = result;
                Write(com.CommandText);
                com.CommandType = CommandType.Text;
                ada = new OracleDataAdapter(com);
                ada.Fill(dt);
                con.Dispose();
                Write("after databale");
                if (dt.Rows.Count > 0)
                {
                    writecsv(Filename, dt);
                }
                // ObjEJ.LabelMessage(lblMsg, "Inward CHEQUE file fetched Successfully", "S");
            }
            catch (Exception ex)
            {

                Write(ex.Message);
            }
        }

        protected void ddltxntype_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddltxntype.SelectedValue == "1")
            {
                fileUpload1.Enabled = true;
            }
            else if (ddltxntype.SelectedValue == "12")
            {
                fileUpload1.Enabled = true;
            }
            else
            {
                fileUpload1.Enabled = false;
            }
        }
        public void SFTP(string extractfiledate)
        {
            try
            {
                Filedate = extractfiledate;
                DateTime dtdate = Convert.ToDateTime(Filedate);
                DataTable dt = new DataTable();
                dt = ObjEJ.BindFTP();
                foreach (DataRow dr in dt.Rows)
                {
                    SrcIpaddress = dr["SRC_IPADDRESS"].ToString();
                    SrcUserName = dr["SRC_USERNAME"].ToString();
                    SrcPassword = dr["SRC_PASSWORD"].ToString();
                    SourcePath = dr["SOURCE_PATH"].ToString();
                    DestPath = dr["DESTNATION_PATH"].ToString();
                    ENTITY_ID = dr["ENTITY_ID"].ToString();
                    Sftp dd = new Sftp(SrcIpaddress, SrcUserName, SrcPassword);
                    string ftpip = "ftp://" + SrcIpaddress + "/";
                    string ftpcupout = "ftp://" + SrcIpaddress + "/" + "PROD/Outgoing file";
                    FtpWebRequest ftpRequest = (FtpWebRequest)WebRequest.Create(ftpip);
                    ftpRequest.Credentials = new NetworkCredential(SrcUserName, SrcPassword);
                    ftpRequest.Method = WebRequestMethods.Ftp.ListDirectory;
                    FtpWebResponse response = (FtpWebResponse)ftpRequest.GetResponse();
                    StreamReader streamReader = new StreamReader(response.GetResponseStream());
                    List<string> directories = new List<string>();

                    dateformart = "dd.MM.yyyy";
                    if (ENTITY_ID == "E4-CTF")
                    {
                        dateformart = "MMM_dd_yy";
                    }
                    date = dtdate.ToString(dateformart);
                    string line = streamReader.ReadLine();
                    while (!string.IsNullOrEmpty(line))
                    {
                        if (ENTITY_ID == "E5-IN")
                        {
                            dateformart = "yyyyMMdd";
                            date = dtdate.ToString(dateformart);
                            if (line.Contains(date))
                            {
                                directories.Add(line);

                            }
                            line = streamReader.ReadLine();
                        }
                        else if (ENTITY_ID == "E5-OUT")
                        {
                            dateformart = "yyMMdd";
                            date = dtdate.ToString(dateformart);
                            if (line.Contains(date))
                            {
                                directories.Add(line);

                            }
                            line = streamReader.ReadLine();
                        }
                        else if (ENTITY_ID == "E4-EPIN1")
                        {
                            dateformart = "dd.MM.yyyy";
                            date = dtdate.ToString(dateformart);
                            if (line.Contains(date))
                            {
                                directories.Add(line);

                            }
                            line = streamReader.ReadLine();
                        }
                        else
                        {
                            if (line.Contains(date))
                            {
                                directories.Add(line);

                            }
                            line = streamReader.ReadLine();
                        }
                    }
                    streamReader.Close();
                    using (WebClient ftpClient = new WebClient())
                    {
                        ftpClient.Credentials = new System.Net.NetworkCredential(SrcUserName, SrcPassword);
                        for (int i = 0; i <= directories.Count - 1; i++)
                        {
                            try
                            {
                                if (directories[i].Contains("."))
                                {
                                    if (ENTITY_ID == "E4-EP-7471")
                                    {
                                        string path = ftpip + directories[i].ToString() + "\\" + "EP745.TXT";
                                        // string trnsfrpth = DestPath + "\\" + directories[i].ToString();
                                        dateformart = "ddMMyyyy"; ;
                                        date = dtdate.ToString(dateformart);
                                        string trnsfrpth = DestPath + "\\" + "CBEVISAATM" + date + ".TXT";
                                        ftpClient.DownloadFile(path, trnsfrpth);
                                    }
                                    else if (ENTITY_ID == "E4-EPIN1")
                                    {
                                        string path = ftpip + directories[i].ToString();
                                        //string path = ftpip + directories[i].ToString().Contains(".EPIN.TXT");
                                        // string trnsfrpth = DestPath + "\\" + directories[i].ToString();
                                        dateformart = "ddMMyyyy"; ;
                                        date = dtdate.ToString(dateformart);
                                        string trnsfrpth = DestPath + "\\" + "CBEVISACTFINC" + date + ".TXT";
                                        ftpClient.DownloadFile(path, trnsfrpth);
                                    }
                                    else if (ENTITY_ID == "E4-CTF")
                                    {
                                        dateformart = "ddMMyyyy"; ;
                                        date = dtdate.ToString(dateformart);
                                        string path = ftpip + directories[i].ToString();
                                        string trnsfrpth = DestPath + "\\" + "CBEVISAPOS" + date + ".TXT";
                                        ftpClient.DownloadFile(path, trnsfrpth);
                                    }

                                }
                                else
                                {
                                    if (ENTITY_ID == "E4-CTF")
                                    {
                                        dateformart = "ddMMyyyy"; ;
                                        date = dtdate.ToString(dateformart);
                                        string path = ftpip + directories[i].ToString();
                                        string trnsfrpth = DestPath + "\\" + "CBEVISAPOS" + date + ".TXT";
                                        ftpClient.DownloadFile(path, trnsfrpth);
                                    }
                                    else if (ENTITY_ID == "E5-OUT")
                                    {
                                        //IFD19071901ACOMN
                                        dateformart = "yyyy";
                                        Year = dtdate.ToString(dateformart);
                                        dateformart = "MMMM";
                                        Month = dtdate.ToString(dateformart);
                                        dateformart = "yyMMdd";
                                        date = dtdate.ToString(dateformart);
                                        string path = ftpip + directories[i].ToString();
                                        dateformart = "ddMMyyyy";
                                        date = dtdate.ToString(dateformart);
                                        string trnsfrpth = DestPath + "\\" + "IFC" + date + ".TXT";
                                        ftpClient.DownloadFile(path, trnsfrpth);
                                    }
                                    else if (ENTITY_ID == "E5-IN")
                                    {
                                        dateformart = "yyyy"; ;
                                        Year = dtdate.ToString(dateformart);
                                        dateformart = "MMMM";
                                        Month = dtdate.ToString(dateformart);
                                        dateformart = "yyMMdd";
                                        date = dtdate.ToString(dateformart);
                                        string path = ftpip + directories[i].ToString() + "\\" + "IFD" + date + "01ACOMN";
                                        dateformart = "ddMMyyyy";
                                        date = dtdate.ToString(dateformart);
                                        string trnsfrpth = DestPath + "\\" + "IFDA" + date + ".ACOM";
                                        ftpClient.DownloadFile(path, trnsfrpth);
                                    }

                                }
                            }
                            catch (Exception ex)
                            {
                                continue;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ObjEJ.Write("Exception in FTP" + ex.ToString());
            }
        }
        public void FileRenaming(string extractfiledate)
        {
            string sourcepath, DestPath, Filedate, dateformart, date, filedateformart, filedate;
            try
            {
                Filedate = extractfiledate;
                DateTime dtdate = Convert.ToDateTime(Filedate);
                DataTable dt = new DataTable();
                dt = ObjEJ.BindRenamingpath();
                foreach (DataRow dr in dt.Rows)
                {
                    try
                    {
                        if (dr["ENTITY_ID"].ToString() == "SWITCH")
                        {
                            dateformart = dr["DATEFORMART"].ToString();
                            date = dtdate.ToString(dateformart);
                            sourcepath = dr["SOURCE_PATH"].ToString() + "\\" + date;
                            DestPath = dr["DES_PATH"].ToString();
                            //===============================================================
                            filedateformart = dr["FILEDATEFORMART"].ToString();
                            filedate = dtdate.ToString(filedateformart);
                            ObjEJ.SwitchFileCopy(sourcepath, DestPath, filedate);
                            //==============================================================
                        }
                        if (dr["ENTITY_ID"].ToString() == "HOST")
                        {
                            dateformart = dr["DATEFORMART"].ToString();
                            date = dtdate.ToString(dateformart);
                            sourcepath = dr["SOURCE_PATH"].ToString() + "\\" + date;
                            DestPath = dr["DES_PATH"].ToString();
                            //===============================================================
                            filedateformart = dr["FILEDATEFORMART"].ToString();
                            filedate = dtdate.ToString(filedateformart);
                            ObjEJ.CBSFileCopy(sourcepath, DestPath, filedate);
                            //==================================================================
                        }
                        if (dr["ENTITY_ID"].ToString() == "MASTER")
                        {
                            dateformart = dr["DATEFORMART"].ToString();
                            date = dtdate.ToString(dateformart);
                            sourcepath = dr["SOURCE_PATH"].ToString() + "\\" + date;
                            DestPath = dr["DES_PATH"].ToString();
                            //===============================================================
                            filedateformart = dr["FILEDATEFORMART"].ToString();
                            filedate = dtdate.ToString(filedateformart);
                            ObjEJ.MASTERFileCopy(sourcepath, DestPath, filedate);
                            //==================================================================
                        }
                        if (dr["ENTITY_ID"].ToString() == "VISA")
                        {
                            dateformart = dr["DATEFORMART"].ToString();
                            date = dtdate.ToString(dateformart);
                            sourcepath = dr["SOURCE_PATH"].ToString() + "\\" + date;
                            DestPath = dr["DES_PATH"].ToString();
                            //===============================================================
                            filedateformart = dr["FILEDATEFORMART"].ToString();
                            filedate = dtdate.ToString(filedateformart);
                            ObjEJ.VISAFileCopy(sourcepath, DestPath, filedate);
                            //==================================================================
                        }
                        if (dr["ENTITY_ID"].ToString() == "CUP")
                        {
                            dateformart = dr["DATEFORMART"].ToString();
                            date = dtdate.ToString(dateformart);
                            sourcepath = dr["SOURCE_PATH"].ToString() + "\\" + date;
                            DestPath = dr["DES_PATH"].ToString();
                            //===============================================================
                            filedateformart = dr["FILEDATEFORMART"].ToString();
                            filedate = dtdate.ToString(filedateformart);
                            ObjEJ.VISAFileCopy(sourcepath, DestPath, filedate);
                            //==================================================================
                        }
                        if (dr["ENTITY_ID"].ToString() == "ATM")
                        {
                            dateformart = dr["DATEFORMART"].ToString();
                            date = dtdate.ToString(dateformart);
                            sourcepath = dr["SOURCE_PATH"].ToString() + "\\" + date;
                            DestPath = dr["DES_PATH"].ToString();
                            //=======================================================================
                            ObjEJ.ATMFileCopy(sourcepath, DestPath, Filedate);
                            //=======================================================================
                        }
                        if (dr["ENTITY_ID"].ToString() == "ETHSWITCH")
                        {
                            dateformart = dr["DATEFORMART"].ToString();
                            date = dtdate.ToString(dateformart);
                            sourcepath = dr["SOURCE_PATH"].ToString();
                            DestPath = dr["DES_PATH"].ToString();
                            //===============================================================
                            filedateformart = dr["FILEDATEFORMART"].ToString();
                            filedate = dtdate.ToString(filedateformart);
                            ObjEJ.ETHSWITCHFileCopy(sourcepath, DestPath, filedate, date);
                            //==================================================================
                        }
                        if (dr["ENTITY_ID"].ToString() == "MERCHANTFILE")
                        {
                            dateformart = dr["DATEFORMART"].ToString();
                            date = dtdate.ToString(dateformart);
                            sourcepath = dr["SOURCE_PATH"].ToString();
                            DestPath = dr["DES_PATH"].ToString();
                            //===============================================================
                            filedateformart = dr["FILEDATEFORMART"].ToString();
                            filedate = dtdate.ToString(filedateformart);
                            ObjEJ.MERCHANTFILECopy(sourcepath, DestPath, filedate);
                            //==================================================================
                        }
                        if (dr["ENTITY_ID"].ToString() == "CBEBIRRETFILECOPY")
                        {
                            dateformart = dr["DATEFORMART"].ToString();
                            date = dtdate.ToString(dateformart);
                            sourcepath = dr["SOURCE_PATH"].ToString();
                            DestPath = dr["DES_PATH"].ToString();
                            //===============================================================
                            filedateformart = dr["FILEDATEFORMART"].ToString();
                            filedate = dtdate.ToString(filedateformart);
                            ObjEJ.CBEBIRRETFILECopy(sourcepath, DestPath, filedate);
                            //==================================================================
                        }
                        if (dr["ENTITY_ID"].ToString() == "CBEBIRRFILECOPY")
                        {
                            dateformart = dr["DATEFORMART"].ToString();
                            date = dtdate.ToString(dateformart);
                            sourcepath = dr["SOURCE_PATH"].ToString();
                            DestPath = dr["DES_PATH"].ToString();
                            //===============================================================
                            filedateformart = dr["FILEDATEFORMART"].ToString();
                            filedate = dtdate.ToString(filedateformart);
                            ObjEJ.CBEBIRRFILECopy(sourcepath, DestPath, filedate);
                            //==================================================================
                        }
                    }
                    catch (Exception ex)
                    {
                        continue;
                    }
                    //  Renaming.SwitchFileCopy(sourcepath,DestPath);
                }
            }
            catch (Exception ex)
            {
                ObjEJ.Write("Exception in FileRenaming" + ex.ToString());
            }
        }

        //public void NostroSFTP(string extractfiledate)
        //{
        //    try
        //    {
        //        Filedate = extractfiledate;
        //        DateTime dtdate = Convert.ToDateTime(Filedate);
        //        DataTable dt = new DataTable();
        //        dt = ObjEJ.NostroBindFTP();
        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            SrcIpaddress = dr["SRC_IPADDRESS"].ToString();
        //            SrcUserName = dr["SRC_USERNAME"].ToString();
        //            SrcPassword = dr["SRC_PASSWORD"].ToString();
        //            SourcePath = dr["SOURCE_PATH"].ToString();
        //            DestPath = dr["DESTNATION_PATH"].ToString();
        //            ENTITY_ID = dr["ENTITY_ID"].ToString();
        //            Sftp dd = new Sftp(SrcIpaddress, SrcUserName, SrcPassword);
        //            string ftpip = "ftp://" + SrcIpaddress + "/";
        //            string ftpcupout = "ftp://" + SrcIpaddress + "/" + "PROD/Outgoing file";
        //            FtpWebRequest ftpRequest = (FtpWebRequest)WebRequest.Create(ftpip);
        //            ftpRequest.Credentials = new NetworkCredential(SrcUserName, SrcPassword);
        //            ftpRequest.Method = WebRequestMethods.Ftp.ListDirectory;
        //            FtpWebResponse response = (FtpWebResponse)ftpRequest.GetResponse();
        //            StreamReader streamReader = new StreamReader(response.GetResponseStream());
        //            List<string> directories = new List<string>();

        //            string line = streamReader.ReadLine();
        //            while (!string.IsNullOrEmpty(line))
        //            {
        //                directories.Add(line);
        //                line = streamReader.ReadLine();
        //            }
        //            streamReader.Close();

        //            using (WebClient ftpClient = new WebClient())
        //            {
        //                ftpClient.Credentials = new System.Net.NetworkCredential(SrcUserName, SrcPassword);
        //                for (int i = 0; i <= directories.Count - 1; i++)
        //                {
        //                    try
        //                    {
        //                        if (directories[i].Contains("."))
        //                        {
        //                            string k = "001";
        //                            if (k.Length == 1)
        //                            {
        //                                k = "00" + k;
        //                            }
        //                            if (k.Length == 2)
        //                            {
        //                                k = "0" + k;
        //                            }                                    
        //                            dateformart = "dd-MMM-yy"; ;
        //                            date = dtdate.ToString(dateformart);
        //                            outfilename = "CBENOSTRO" + k + "_" + date + ".txt";
        //                            string path = ftpip + directories[i].ToString();
        //                            string trnsfrpth = DestPath + "\\" + outfilename;
        //                            ftpClient.DownloadFile(path, trnsfrpth);
        //                            FtpWebRequest requestFileDelete = (FtpWebRequest)WebRequest.Create(path);
        //                            requestFileDelete.Method = WebRequestMethods.Ftp.DeleteFile;
        //                            FtpWebResponse responseFileDelete = (FtpWebResponse)requestFileDelete.GetResponse();

        //                            k = (int.Parse(k) + 1).ToString();
        //                        }                               
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        continue;
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ObjEJ.Write("Exception in FTP" + ex.ToString());
        //    }
        //}
        public void NostroFileRenaming(string extractfiledate)
        {
            string sourcepath, DestPath, Filedate, dateformart, date, filedateformart, filedate;
            try
            {

                DataTable dt = new DataTable();
                dt = ObjEJ.NostroBindRenamingpath();
                foreach (DataRow dr in dt.Rows)
                {
                    try
                    {
                        if (dr["ENTITY_ID"].ToString() == "SWIFT")
                        {
                            Filedate = extractfiledate;
                            string filedate1 = extractfiledate;
                            DateTime dtdate = Convert.ToDateTime(Filedate).AddDays(1);
                            dateformart = dr["DATEFORMART"].ToString();
                            date = dtdate.ToString(dateformart);
                            sourcepath = dr["SOURCE_PATH"].ToString() + "\\" + date;
                            DestPath = dr["DES_PATH"].ToString();
                            //===============================================================
                            filedateformart = dr["FILEDATEFORMART"].ToString();
                            filedate = dtdate.ToString(filedateformart);
                            ObjEJ.SwiftFileCopy(sourcepath, DestPath, filedate, filedate1);
                            //==============================================================
                        }
                        if (dr["ENTITY_ID"].ToString() == "LEDGER")
                        {
                            Filedate = extractfiledate;
                            DateTime dtdate = Convert.ToDateTime(Filedate);
                            dateformart = dr["DATEFORMART"].ToString();
                            date = dtdate.ToString(dateformart);
                            sourcepath = dr["SOURCE_PATH"].ToString() + "\\" + date;
                            DestPath = dr["DES_PATH"].ToString();
                            //===============================================================
                            filedateformart = dr["FILEDATEFORMART"].ToString();
                            filedate = dtdate.ToString(filedateformart);
                            ObjEJ.LedgerFileCopy(sourcepath, DestPath, filedate);
                            //==============================================================
                        }
                    }
                    catch (Exception ex)
                    {
                        continue;
                    }
                    //  Renaming.SwitchFileCopy(sourcepath,DestPath);
                }
            }
            catch (Exception ex)
            {
                ObjEJ.Write("Exception in FileRenaming" + ex.ToString());
            }
        }
        public void Nostrocopyserver(string extractfiledate)
        {
            string sourcepath, DestPath, Filedate, dateformart, date, filedateformart, filedate;
            try
            {
                Filedate = extractfiledate;
                DateTime dtdate = Convert.ToDateTime(Filedate).AddDays(1);
                DataTable dt = new DataTable();
                dt = ObjEJ.NostroBindRenamingpath();
                foreach (DataRow dr in dt.Rows)
                {
                    try
                    {
                        if (dr["ENTITY_ID"].ToString() == "COPYLEDGERSERVER")
                        {
                            ObjEJ.Write("Start COPYLEDGERSERVER");
                            sourcepath = dr["SOURCE_PATH"].ToString();
                            DestPath = dr["DES_PATH"].ToString();
                            //===============================================================
                            filedateformart = dr["FILEDATEFORMART"].ToString();
                            filedate = dtdate.ToString(filedateformart);
                            ObjEJ.Write("sourcepath    " + sourcepath);
                            ObjEJ.Write("DestPath    " + DestPath);
                            ObjEJ.Write("filedate    " + filedate);
                            ObjEJ.Copyfileserver(sourcepath, DestPath, filedate);
                            ObjEJ.Write("END COPYLEDGERSERVER");
                            //==============================================================
                        }

                    }
                    catch (Exception ex)
                    {
                        continue;
                    }
                    //  Renaming.SwitchFileCopy(sourcepath,DestPath);
                }
            }
            catch (Exception ex)
            {
                ObjEJ.Write("Exception in FileRenaming" + ex.ToString());
            }
        }

        public void HOSTFileRenaming(string extractfiledate)
        {
            string sourcepath, DestPath, Filedate, dateformart, date, filedateformart, filedate;
            try
            {
                Filedate = extractfiledate;
                DateTime dtdate = Convert.ToDateTime(Filedate);
                DataTable dt = new DataTable();
                dt = ObjEJ.HOSTBindRenamingpath();
                foreach (DataRow dr in dt.Rows)
                {
                    try
                    {

                        if (dr["ENTITY_ID"].ToString() == "HOST")
                        {
                            dateformart = dr["DATEFORMART"].ToString();
                            date = dtdate.ToString(dateformart);
                            sourcepath = dr["SOURCE_PATH"].ToString() + "\\" + date;
                            DestPath = dr["DES_PATH"].ToString();
                            //===============================================================
                            filedateformart = dr["FILEDATEFORMART"].ToString();
                            filedate = dtdate.ToString(filedateformart);
                            ObjEJ.CBSFileCopy(sourcepath, DestPath, filedate);
                            //==================================================================
                        }
                    }
                    catch (Exception ex)
                    {
                        continue;
                    }
                    //  Renaming.SwitchFileCopy(sourcepath,DestPath);
                }
            }
            catch (Exception ex)
            {
                ObjEJ.Write("Exception in FileRenaming" + ex.ToString());
            }
        }

        //public void exeexcute()
        //{
        //    try
        //    {
        //        //ObjEJ.Write("exeexcute Startt");
        //        //System.Diagnostics.Process process = new System.Diagnostics.Process();
        //        //process.StartInfo.WorkingDirectory = "D:\\Ledgerrenaming\\";
        //        // process.StartInfo.UseShellExecute = false;
        //        // process.StartInfo.FileName = "LEGDERRENAMING";
        //        // ObjEJ.Write("exeexcute MIDDD");
        //        // //process.StartInfo.Arguments = "/c dir";
        //        // process.StartInfo.CreateNoWindow = true;
        //        // process.StartInfo.RedirectStandardInput = true;
        //        // process.StartInfo.RedirectStandardOutput = true;
        //        // process.StartInfo.RedirectStandardError = true;
        //        // process.Start();
        //        // string output = process.StandardOutput.ReadToEnd();
        //        // process.Close();
        //        // ObjEJ.Write("exeexcute END");

        //        ObjEJ.Write("exeexcute Startt");
        //        Process myProcess = new Process();
        //        myProcess.StartInfo.UseShellExecute = false;
        //        ObjEJ.Write("exeexcute Startt1");
        //        myProcess.StartInfo.FileName = "D:\\Ledgerrenaming\\LEGDERRENAMING.exe";
        //        myProcess.StartInfo.CreateNoWindow = true;
        //        myProcess.Start();
        //        myProcess.Close();
        //        ObjEJ.Write("exeexcute END");
        //    }
        //    catch (Exception ex)
        //    {
        //        ObjEJ.Write("exeexcute "+ex.ToString());
        //    }
        //}


        public void aaaaa()
        {
            System.Diagnostics.Process p = new Process();
            p.StartInfo.RedirectStandardOutput = false;
            p.StartInfo.FileName = "D:\\Ledgerrenaming\\ LEGDERRENAMING.exe";
            p.StartInfo.UseShellExecute = false;
            p.StartInfo.WorkingDirectory = Environment.CurrentDirectory;
            p.StartInfo.RedirectStandardError = true;
            ObjEJ.Write("LEGDERRENAMING:Start()");
            p.Start();
            p.WaitForExit();
            ObjEJ.Write("LEGDERRENAMING:Ended");
            p.Dispose();
        }


        public void tetetet()
        {
            AppDomain.CurrentDomain.SetPrincipalPolicy(PrincipalPolicy.WindowsPrincipal);
            IntPtr token = default(IntPtr);
            if (LogonUser("atmshare", "", "ATMSHARE", 2, 0, ref token) != 0)
            {

                WindowsIdentity identity = new WindowsIdentity(token);
                WindowsImpersonationContext context = identity.Impersonate();
                try
                {
                    File.Copy(@"\\\\10.10.38.25\d$\\Sourav\\Draft Report ITC-LRBD_Online Booking Portal_12082016.pdf", @"d:\\Draft Report ITC-LRBD_Online Booking Portal_12082016.pdf", true);
                }
                finally
                {
                    context.Undo();
                }
            }


        }

        public void atmf()
        {
            string sourcePath = GetXMLNodeValue("XMLLEDGER.xml", "Sourcepath");
            string targetPath = GetXMLNodeValue("XMLLEDGER.xml", "DestinationPath");
            string onefileName = GetXMLNodeValue("XMLLEDGER.xml", "Filename");
            string fileName = string.Empty;
            string destFile = string.Empty;
            string destFile1 = string.Empty;
            string destFile2 = string.Empty;
            string destFile3 = string.Empty;
            string destFile4 = string.Empty;

            DateTime today11 = DateTime.Today.AddDays(-1); // As DateTime
            string s_today11 = today11.ToString("dd-MMM-yyyy");
            targetPath = targetPath + "\\" + s_today11;
            if (!Directory.Exists(targetPath))
            {
                // Try to create the directory.
                DirectoryInfo di = Directory.CreateDirectory(targetPath);
            }
            ObjEJ.Write("sourcePath===" + sourcePath);
            ObjEJ.Write("targetPath===" + targetPath);
            ObjEJ.Write("onefileName===" + onefileName);
            if (System.IO.Directory.Exists(sourcePath))
            {
                try
                {
                    if (onefileName == "")
                    {
                        DateTime today = DateTime.Today.AddDays(-1); // As DateTime
                        string s_today = today.ToString("dd-MMM-yyyy"); // As String
                        string[] files = System.IO.Directory.GetFiles(sourcePath);
                        foreach (string s in files)
                        {

                            string item = s as string;
                            string FileName = item.Substring(item.LastIndexOf('\\') + 1);
                            ObjEJ.Write("FileName===" + FileName);
                            if (File.Exists(targetPath + "\\" + FileName))
                            {
                                ObjEJ.Write("COPY   1");
                                File.Delete(targetPath + "\\" + FileName);
                                System.IO.File.Copy(s, targetPath + "\\" + FileName);
                                System.IO.File.Delete(s);
                                ObjEJ.Write("COPY   1  FINISH");
                            }
                            else
                            {
                                ObjEJ.Write("COPY   2");
                                System.IO.File.Copy(s, targetPath + "\\" + FileName);
                                System.IO.File.Delete(s);
                                ObjEJ.Write("COPY   2  FINISH");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    ObjEJ.Write("COPY LEGDER    Exception===" + ex.ToString());
                }

            }
            else
            {
                Console.WriteLine("Source path does not exist!");
            }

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
        public void getExcelData(string file, string outputpath, string filedate, string filename)
        {


            if (file.ToUpper().EndsWith(".XLSX") || file.ToUpper().EndsWith(".XLS"))
            {
                // Reading from a binary Excel file (format; *.xlsx)
                //DataTable dtdtd = new DataTable();
                //FileStream stream = File.Open(file, FileMode.Open, FileAccess.Read);
                //IExcelDataReader excelReader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                //result = excelReader.AsDataSet();
                //excelReader.Close();
                //////////////
                string SourcePath, localfilepath;
                try
                {
                    System.Data.DataTable dtt = new System.Data.DataTable();
                    //DateTime outdate = Convert.ToDateTime(txtfiledate.Text);
                    string FilePath = outputpath; //Server.MapPath(@"Files\Extraction\Files\");
                    string SaveFilePath = Server.MapPath(@"Files\ExcelUpload\") + HttpContext.Current.Session["UserName"].ToString() + "\\";
                    //string filedate = outdate.ToString("ddMMyyyy");
                    //string outputfile = "BOAETHSWITCH" + filedate + ".CSV";
                    //FilePath = FilePath; +outputfile;
                    // if (fileUpload1.PostedFile.FileName != "")
                    // {
                    //filename = Path.GetFileName(fileUpload1.FileName);
                    //if (File.Exists(SaveFilePath + filename))
                    //    File.Delete(SaveFilePath + filename);
                    //fileUpload1.SaveAs(SaveFilePath + filename);
                    string localfilename = filename.Remove(filename.LastIndexOf("."));
                    // localfilepath = SaveFilePath + localfilename + ".xlsx";
                    localfilepath = SaveFilePath + localfilename + ".csv";
                    Workbook workbook = new Workbook();
                    workbook.LoadFromFile(SaveFilePath + filename);
                    //workbook.SaveToFile(localfilepath, ExcelVersion.Version2007);
                    for (int i = 0; i < workbook.Worksheets.Count; i++)
                    {
                        Worksheet sheet = workbook.Worksheets[i];
                        // string val = ((Spire.Xls.RichTextObject)((sheet.Rows[3].Cells[7]).RichText)).Text.Replace(" ", "");
                        //if (!string.IsNullOrEmpty(val))
                        // sheet.InsertColumn(8);
                        sheet.SaveToFile(localfilepath, "^", Encoding.UTF8);
                        StreamReader file1 = new StreamReader(localfilepath);
                        string str = file1.ReadToEnd();
                        file1.Close();
                        str = str.Replace("\"", "");
                        StreamWriter sw = File.AppendText(FilePath);
                        sw.WriteLine(str);
                        sw.Close();
                        if (File.Exists(localfilepath))
                            File.Delete(localfilepath);
                    }
                    if (File.Exists(SaveFilePath + filename))
                        File.Delete(SaveFilePath + filename);
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Ethswitch file Renamed Sucessfully...');", true);
                    ddltxntype.SelectedIndex = 0;
                    //txtfiledate.Text = "";
                    // }
                    //else
                    //{
                    //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Kindly brows the Renaming File...');", true);
                    //}
                }
                catch (Exception ex)
                {
                    ObjEJ.LabelMessage(lblMsg, ex.ToString(), "S");
                }
            }

            if (file.ToUpper().EndsWith(".XLSSSS"))
            {
                // Reading from a binary Excel file ('97-2003 format; *.xls)
                FileStream stream = File.Open(file, FileMode.Open, FileAccess.Read);
                IExcelDataReader excelReader = ExcelReaderFactory.CreateBinaryReader(stream);
                result = excelReader.AsDataSet();
                excelReader.Close();
            }
            if (file.ToUpper().EndsWith(".XLSSSS"))
            {
                List<string> items = new List<string>();
                for (int i = 0; i < result.Tables.Count; i++)
                    items.Add(result.Tables[i].TableName.ToString());
                converToCSV(0, outputpath, file);
            }
            if (file.ToUpper().EndsWith(".XLSSSS"))
            { }
        }

        private void converToCSV(int ind, string outputpath, string file)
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
                    if (i == 7 && ddltxntype.SelectedValue == "1" && newresult.Tables[ind].Rows[row_no][i].ToString() != "")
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
        public void writecsv(string file, DataTable table)
        {
            StringBuilder sb = new StringBuilder();
            foreach (DataColumn col in table.Columns)
            {
                sb.Append(col.ColumnName + '^');
            }
            sb.Remove(sb.Length - 1, 1);
            sb.AppendLine();

            foreach (DataRow row in table.Rows)
            {
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    sb.Append(row[i].ToString() + "^");
                }

                sb.AppendLine();
            }
            string finalsb = sb.ToString().TrimEnd('^');
            File.WriteAllText(file, finalsb.ToString());
        }

        public void SFTPSWIFT(string txndate, string Desfloderpath)
        {
            try
            {
                DateTime date1 = new DateTime();
                date1 = Convert.ToDateTime(txndate.ToString());
                string aaaa = date1.ToString("yyyyMMdd");
                string localDirectory = Desfloderpath;
                EncryptDecrypt.EncryptDecrypt Obj2010 = new EncryptDecrypt.EncryptDecrypt();
                string host = GetXMLNodeValue("XMLSWIFTSFTP.xml", "host");
                string username = GetXMLNodeValue("XMLSWIFTSFTP.xml", "username");
                string password = GetXMLNodeValue("XMLSWIFTSFTP.xml", "password");
                string remoteDirectory = GetXMLNodeValue("XMLSWIFTSFTP.xml", "remoteDirectory");
                password = Obj2010.DecryptText(password);
                //string Desfloderpath = GetXMLNodeValue("XMLCBSNOSTRO.xml", "Desfloderpath");
                if (!Directory.Exists(Desfloderpath))
                {
                    Directory.CreateDirectory(Desfloderpath);
                }
                //string Givendate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "DATEFILE");
                //string ValueGdate = GetXMLNodeValue("XMLCHKPNTCHEQUE.xml", "VALUEDATEFILE");
                
                string filedate;
                //DateTime aDate = DateTime.Now;
                //string aaaa = aDate.ToString("yyyyMMdd");
                //string host = @"10.3.13.81";
                ////string aaa = "29483256_20220204044758206";
                ////string remoteFileName1 = aaa.Substring(9, 8);
                //string username = "mesfin";
                //string password = "Admin@123##";
                string i = "001";
                //string remoteDirectory = "/Swift-Files/RECEPTION/";
                
                //string remoteDirectory = "/Swift-Files/RECEPTION/";
                //string localDirectory = @"C:\LocalDriveFolder\Downloaded\";

                using (var sftp = new SftpClient(host, username, password))
                {
                    sftp.Connect();
                    try
                    {
                        Write("StarRECON connected with SFTP remote Server");
                        Write("StarRECON connected");
                    }
                    catch (Exception ex)
                    {
                        Write("Exception : File Transfer error :" + ex.ToString());

                    }
                    var files = sftp.ListDirectory(remoteDirectory);

                    foreach (var file in files)
                    {
                        string remoteFileName = file.Name;


                        Write(" File :" + remoteFileName.ToString());
                        if (remoteFileName.Length > 20)
                        {
                            string remoteFileName1 = remoteFileName.ToString().Substring(9, 8);
                            Write(" File :" + remoteFileName.ToString() + remoteFileName1.ToString());
                            Write(" File :" + aaaa.ToString());
                            if (((remoteFileName1.ToString() == aaaa.ToString())))
                            {
                                if (i.Length == 1)
                                {
                                    i = "00" + i;
                                }
                                if (i.Length == 2)
                                {
                                    i = "0" + i;
                                }
                                DateTime fdate = new DateTime();
                                fdate = Convert.ToDateTime(txndate.ToString());
                                filedate = fdate.ToString("dd-MMM-yy");
                                using (Stream file1 = File.OpenWrite(localDirectory + "BOANOSTRO" + i + "_" + filedate + ".txt"))
                                {
                                    sftp.DownloadFile(remoteDirectory + remoteFileName, file1);
                                    i = (int.Parse(i) + 1).ToString();
                                }
                            }
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                Write("Exception : StarRECON SFTP remote Server is not Connected" + ex.ToString());

            }
        }
        
    }
}