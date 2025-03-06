using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
//using StarRECON.DirectPosting11;
using System.Configuration;
//using sampleCLib;
using Recon_Common;
using System.Text.RegularExpressions;
using System.Drawing;
using System.Data;
using ReconDAL;
using System.Data.OracleClient;
using System.ServiceModel;
using System.Net;

namespace StarRECON
{
    public partial class DirectPostingChecker : System.Web.UI.Page
    {
        ActivityLog objAct = new ActivityLog();
        Recon_Reports.Reports objRpt = new Recon_Reports.Reports();
        string DRAmount, CRAmount, balancing = "N", drcrflag;
        string errNotify = string.Empty;
        string warningNotify = string.Empty;
        string errordetails = string.Empty;
        string msgID = string.Empty;
        private static string OutFilesPath;
        string Query;
        string Value, refum;
        int id123;
        string Msgid, txntypee;
        //string DRAmount, CRAmount, balancing = "Y";
        decimal diff;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {

                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            if (!IsPostBack)
            {
                objAct.BindFinancial(ddlFinName, "directposting.aspx", false);
                GridPopulation(grvdirectposting, "F2");

            }
        }
        public string Checkpostingid(string postingid)
        {
            string result = string.Empty;
            DataTable dt = new DataTable();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query = "select * from RECON_DIRECT_POSTING where POSTING_ID =  '" + postingid + "'";
            DAL.ReturnDataTable(Query, CommandType.Text, dt);
            if (dt.Rows.Count > 0)
            {
                result = "1";
                return result;
            }
            else
            {
                result = "0";
            }
            return result;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string postno, filename;
                string Qry = string.Empty;
                foreach (GridViewRow row in grvdirectposting.Rows)
                {
                    //Find the Radio button control
                    RadioButton rb = (RadioButton)row.FindControl("rbView");
                    if (rb.Checked == true)
                    {
                        postno = row.Cells[3].Text.Replace("&nbsp;", "");
                        filename = row.Cells[8].Text.Replace("&nbsp;", "");
                        updateA(postno, filename);
                        //Delete(postno, filename);
                        break;
                    }
                }
                GridPopulation(grvdirectposting, "F2");
                Gridtxn.Visible = false;
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Posting Authorized Sucessfully');", true);
            }
            catch (Exception ex)
            {
                Write(ex.ToString());
                lblMsg.Text = ex.ToString();
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            string postno, filename;
            foreach (GridViewRow row in grvdirectposting.Rows)
            {
                RadioButton rb = (RadioButton)row.FindControl("rbView");
                if (rb.Checked == true)
                {
                    postno = row.Cells[3].Text.Replace("&nbsp;", "");
                    filename = row.Cells[8].Text.Replace("&nbsp;", "");
                    updateR(postno, filename);
                    // Delete(postno, filename);
                    break;
                }
            }
            GridPopulation(grvdirectposting, "F2");
            Gridtxn.Visible = false;
        }
        protected void rbView_OnCheckChanged(object sender, EventArgs e)
        {
            string postno, filename;
            foreach (GridViewRow row in grvdirectposting.Rows)
            {
                RadioButton rb = (RadioButton)row.FindControl("rbView");
                if (rb.Checked == true)
                {
                    postno = row.Cells[3].Text.Replace("&nbsp;", "");
                    filename = row.Cells[8].Text.Replace("&nbsp;", "");
                    Gridtxn.Visible = true;
                    GridPopulationDetails(Gridtxn, "F2", postno, filename);
                    break;
                }
            }

        }
        public void Delete(string postingno, string filename)
        {
            string Qry = string.Empty;
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Qry = "delete from  RECON_DIRECT_TXNDETAILS   WHERE POSTING_ID='" + postingno + "' and FILE_NAME ='" + filename + "'";
            DAL.ExecuteDML(Qry, CommandType.Text);
        }
        public void updateA(string postingno, string filename)
        {
            try
            {
                httprequest(filename);
                string result = readxml(filename, postingno);
                Write("124585");
                string Qry = string.Empty;
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Qry = "update  RECON_DIRECT_POSTING SET STATUS='A',ERROR_STATUS= '" + result + "' ,POST_AUTHORIZE_DATE=sysdate,AUTHORIZE_DATE=sysdate,CHECKER_ID='" + HttpContext.Current.Session["UserName"].ToString() + "' WHERE POSTING_ID='" + postingno + "'  and FILE_NAME ='" + filename + "'";
                Write(Qry);
                DAL.ExecuteDML(Qry, CommandType.Text);
            }
            catch (Exception ex)
            {
                ex.ToString();
                lblMsg.Visible = true;
                lblMsg.Text = ex.ToString();
            }
        }
        public void updateR(string postingno, string filename)
        {
            string Qry = string.Empty;
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Qry = "update  RECON_DIRECT_POSTING SET STATUS='R'  WHERE POSTING_ID='" + postingno + "' and FILE_NAME ='" + filename + "'";
            DAL.ExecuteDML(Qry, CommandType.Text);
        }
        protected void btnsearch_Click(object sender, EventArgs e)
        {
            GridPopulationselected(grvdirectposting, "F2", txtfromdate.Text, Txttodate.Text, Dropstatus.SelectedValue);

        }
        public DataTable GetTxnheader()
        {
            DataTable dt = new DataTable();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query = string.Empty;
            Query = "SELECT LPAD(NVL(MAX(SNO)+1,1),3,0) AS BATCH_NO FROM RECON_DIRECTPOSTING_MASTER WHERE upper(TO_CHAR(TO_DATE(SUBSTR(CREATED_DATE,0,6),'DDMMYY'),'DD-MON-YY'))= upper(TO_CHAR(TO_DATE(sysdate,'DD-MM-YY'),'DD-MON-YY'))";
            DAL.ReturnDataTable(Query, CommandType.Text, dt);
            return dt;
        }
        public void GridPopulation(GridView GV, string FINID)
        {
            DataTable dt = new DataTable();
            string Query = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT * FROM RECON_DIRECT_POSTING  WHERE STATUS='P'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }

            if (dt.Rows.Count > 0)
            {
                GV.DataSource = dt;
                GV.DataBind();
            }
            else
            {
                GV.DataSource = dt;
                GV.DataBind();
            }
        }
        public void GridPopulationDetails(GridView GV, string FINID, string postno, string filename)
        {
            DataTable dt = new DataTable();
            string Query = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT * FROM RECON_DIRECT_TXNDETAILS  WHERE POSTING_ID='" + postno + "' and FILE_NAME='" + filename + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }

            if (dt.Rows.Count > 0)
            {
                GV.DataSource = dt;
                GV.DataBind();
            }
            else
            {
                GV.DataSource = dt;
                GV.DataBind();
            }
        }
        public void GridPopulationselected(GridView GV, string FINID, string fromdate, string todate, string status)
        {
            DataTable dt = new DataTable();
            string Query = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT * FROM RECON_DIRECT_POSTING WHERE POST_GENERATE_DATE BETWEEN '" + fromdate + "'  and '" + todate + "' and STATUS='" + status + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }

            if (dt.Rows.Count > 0)
            {
                GV.DataSource = dt;
                GV.DataBind();
            }
            else
            {
                GV.DataSource = dt;
                GV.DataBind();
            }
        }
        public void exportexcel(DataTable dt)
        {
        }
        protected void grvdirectposting_RowCommand(object sender, GridViewCommandEventArgs e)
        {

            string fileName = string.Empty;
            string fileExtension = string.Empty;
            string Folderdate = string.Empty;
            string FilePath = string.Empty;
            string Fromdate = string.Empty;
            string Todate = string.Empty;
            GridViewRow row;
            if (e.CommandName == "Select")
            {
                row = grvdirectposting.Rows[grvdirectposting.SelectedIndex + 1];
            }
            else
            {
                GridViewRow gvr = (GridViewRow)((Control)e.CommandSource).NamingContainer;
                int rowIndex = gvr.RowIndex;
                row = grvdirectposting.Rows[rowIndex];

            }
            fileName = row.Cells[8].Text;
            string postingno = row.Cells[3].Text;
            Folderdate = Convert.ToDateTime(DateTime.Now).ToString("dd-MMM-yyyy");
            //fileName = grdrow.Cells[0].Text;
            fileExtension = ".XML";
            FilePath = Server.MapPath("Files\\POSTING\\REQUEST\\") + fileName;
            switch (e.CommandName)
            {
                case "DownloadBaseIIFile":
                    {
                        Stream download = null;
                        try
                        {
                            if (File.Exists(FilePath))
                            {
                                Response.Clear();
                                Response.BufferOutput = true;

                                // Set Response.ContentType
                                Response.ContentType = GetContentType(fileExtension);

                                // Append header
                                Response.AppendHeader("Content-Disposition", "attachment; filename=" + fileName);

                                // Write the file to the Response
                                const int bufferLength = 10000;
                                byte[] buffer = new Byte[bufferLength];
                                int length = 0;

                                FileStream fileStream = new FileStream(FilePath, FileMode.Open, FileAccess.Read);

                                download = fileStream;

                                do
                                {
                                    if (Response.IsClientConnected)
                                    {
                                        length = download.Read(buffer, 0, bufferLength);
                                        Response.OutputStream.Write(buffer, 0, length);
                                        buffer = new Byte[bufferLength];
                                    }
                                    else
                                    {
                                        length = -1;
                                    }
                                }
                                while (length > 0);

                                Response.Flush();
                                Response.End();
                            }
                            else
                            {

                                download = null;

                            }
                        }
                        finally
                        {
                            if (download != null)
                            {

                                download.Close();

                            }
                            else
                            {
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Requested Files are not Found!!')", true);
                            }
                        }
                    }
                    break;
                case "Delete":
                    {

                        lblMsg.Text = " file deleted Sucessfully    " + fileName;
                        GridPopulation(grvdirectposting, "F2");
                    }
                    break;
                case "CbsStatus":
                    {
                        string Qry = string.Empty;
                        string result = readxml(fileName, postingno);
                        Write("6515616512");
                        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                        Qry = "update  RECON_DIRECT_POSTING SET ERROR_STATUS= '" + result + "' WHERE POSTING_ID='" + postingno + "'  and FILE_NAME ='" + fileName + "'";
                        Write(Qry);
                        DAL.ExecuteDML(Qry, CommandType.Text);
                    }
                    break;
                case "DownloadExcelIFile":
                    {
                        char quates = '\'';
                        Response.ClearContent();
                        Response.Buffer = true;
                        DataTable dt = new DataTable();
                        Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "ExportTranscation_" + fileName + ".xls" + "\""));
                        Response.ContentType = "application/ms-excel";
                        dt = GetTXNDETAILS(postingno, fileName);
                        string str = string.Empty;
                        string result = string.Empty;
                        foreach (DataColumn dtcol in dt.Columns)
                        {
                            Response.Write(str + dtcol.ColumnName);
                            str = "\t";
                        }
                        Response.Write("\n");
                        foreach (DataRow dr in dt.Rows)
                        {
                            str = "";
                            for (int j = 0; j < dt.Columns.Count; j++)
                            {

                                Response.Write(str + quates.ToString().Trim() + Convert.ToString(dr[j]));
                                str = "\t";

                            }
                            Response.Write("\n");
                        }
                        Response.End();
                    }
                    break;
            }
        }
        protected void grvdirectposting_OnRowDataBound(object sender, GridViewRowEventArgs e)
        {
            lblMsg.Text = "";
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                GridViewRow row = e.Row;

                RadioButton rbView = row.FindControl("rbView") as RadioButton;
                string str = null;
                string errorstatus;
                str = e.Row.Cells[13].Text;
                errorstatus = e.Row.Cells[14].Text;
                if ((str.Contains("A") == true && errorstatus != "") || str.Contains("R") == true)
                {
                    rbView.Visible = false;
                }
                else
                {
                    rbView.Visible = true;
                }

            }

        }
        protected void lbldelete_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            LinkButton lnkbtn = sender as LinkButton;
            //getting particular row linkbutton
            GridViewRow gvrow = lnkbtn.NamingContainer as GridViewRow;
            //getting userid of particular row
            string userid = grvdirectposting.DataKeys[gvrow.RowIndex].Value.ToString();
            // Delete(userid);
            GridPopulation(grvdirectposting, Session["FinId"].ToString());
            lblMsg.Text = "Direct Posting Deleted Sucessfully";
        }
        public int CheckTranscation(string fromdate, string todate, string acqiss, string devicetype, string network, string postingtype, string retantion, string TxnType)
        {
            DataTable dt = new DataTable();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query = string.Empty;
            int result;
            if (network == "ENS")
            {
                Query = "SELECT COUNT(1) FROM RECON_DIRECTPOSTING_MASTER WHERE FROM_TXN_DATE='" + fromdate + "' AND TO_TXN_DATE='" + todate + "' AND ACQ_ISS='" + acqiss + "' AND NETWORK_NAME='" + network + "'";
            }
            else if (network == "NIB" || network == "CBO" || network == "BIB" || network == "ADIB" || network == "AIB")
            {
                Query = "SELECT COUNT(1) FROM RECON_DIRECTPOSTING_MASTER WHERE FROM_TXN_DATE='" + fromdate + "' AND TO_TXN_DATE='" + todate + "' AND ACQ_ISS='" + acqiss + "' AND NETWORK_NAME='" + network + "'";
            }
            else if (network == "PSS-OFFUS")
            {
                Query = "SELECT COUNT(1) FROM RECON_DIRECTPOSTING_MASTER WHERE FROM_TXN_DATE='" + fromdate + "' AND TO_TXN_DATE='" + todate + "' AND ACQ_ISS='" + acqiss + "' AND NETWORK_NAME='" + network + "'";
            }
            else if (network == "UB")
            {
                Query = "SELECT COUNT(1) FROM RECON_DIRECTPOSTING_MASTER WHERE FROM_TXN_DATE='" + fromdate + "' AND TO_TXN_DATE='" + todate + "' AND ACQ_ISS='" + acqiss + "' AND NETWORK_NAME='" + network + "'";
            }
            else
            {
                Query = "SELECT COUNT(1) FROM RECON_DIRECTPOSTING_MASTER WHERE FROM_TXN_DATE='" + fromdate + "' AND TO_TXN_DATE='" + todate + "' AND ACQ_ISS='" + acqiss + "' AND RETANTION='" + retantion + "' AND POSTING_TYPE='" + postingtype + "' AND NETWORK_NAME='" + network + "' AND DEVICE_TYPE='" + devicetype + "' AND TXN_TYPE='" + TxnType + "' ";
            }
            result = Convert.ToInt32(DAL.ReturnScalar(Query, CommandType.Text));
            return result;
        }
        private int randomnumber(int min, int max)
        {
            Random rnum = new Random();
            return rnum.Next(min, max);
        }
        public void Insertmaster()
        {

        }
        public void Write(string messgeText)
        {
            string LogPath = @"C:\MailSent\Logger\LogFile.txt";
            using (StreamWriter w = File.AppendText(LogPath))
            {
                w.WriteLine("{0} {1} : {2} ", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), messgeText);
                w.Flush();
                w.Close();
            }
        }
        private string GetTextFromXMLFile(string file)
        {
            StreamReader reader = new StreamReader(file);
            string ret = reader.ReadToEnd();
            reader.Close();
            return ret;
        }
        private string GetContentType(string fileExtension)
        {
            if (string.IsNullOrEmpty(fileExtension))
                return string.Empty;

            string contentType = string.Empty;
            switch (fileExtension)
            {
                case ".htm":
                case ".html":
                    contentType = "text/HTML";
                    break;

                case ".txt":
                    contentType = "text/plain";
                    break;
                case ".XML":
                    contentType = "text/xml";
                    break;
                case ".doc":
                case ".rtf":
                case ".docx":
                    contentType = "Application/msword";
                    break;

                case ".xls":
                case ".xlsx":
                    contentType = "Application/x-msexcel";
                    break;

                case ".jpg":
                case ".jpeg":
                    contentType = "image/jpeg";
                    break;

                case ".gif":
                    contentType = "image/GIF";
                    break;

                case ".pdf":
                    contentType = "application/pdf";
                    break;
            }

            return contentType;
        }
        public void grvdirectposting_RowDeleting(Object sender, GridViewDeleteEventArgs e)
        {

        }
        public string readxml(string fileName1, string postno)
        {

            try
            {
                Write("readxml");
                string responsefile = Server.MapPath("Files\\POSTING\\RESPONSE\\") + fileName1;
                Write(responsefile);
                XmlDocument _LocalInfo_Xml = new XmlDocument();
                Write("1");
                _LocalInfo_Xml.Load(responsefile);
                Write("2");
                XmlElement _XmlElement;
                Write("3");
                // _XmlElement = _LocalInfo_Xml.GetElementsByTagName("FCUBS_WARNING_RESP")[0] as XmlElement;
                // Value = _XmlElement.InnerText;
                Write("4");
                //FCUBS_WARNING_RESP,FCUBS_ERROR_RESP
                XmlNodeList YOURTEMPVARIABLE1 = _LocalInfo_Xml.GetElementsByTagName("FCUBS_WARNING_RESP");
                if (YOURTEMPVARIABLE1.Count > 0)
                {
                    _XmlElement = _LocalInfo_Xml.GetElementsByTagName("FCUBS_WARNING_RESP")[0] as XmlElement;
                    Value = _XmlElement.InnerText;
                }
                XmlNodeList YOURTEMPVARIABLE2 = _LocalInfo_Xml.GetElementsByTagName("FCUBS_ERROR_RESP");
                if (YOURTEMPVARIABLE2.Count > 0)
                {
                    _XmlElement = _LocalInfo_Xml.GetElementsByTagName("FCUBS_ERROR_RESP")[0] as XmlElement;
                    Value = _XmlElement.InnerText;
                }
                XmlNodeList YOURTEMPVARIABLE3 = _LocalInfo_Xml.GetElementsByTagName("REFERENCE_NO");
                if (YOURTEMPVARIABLE3.Count > 0)
                {
                    refum = YOURTEMPVARIABLE3[0].InnerXml;
                }
                Write("5");
                string Qry = string.Empty;
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Qry = "update  RECON_DIRECT_POSTING SET CBS_REFERENCE= '" + refum + "' WHERE POSTING_ID='" + postno + "'  and FILE_NAME ='" + fileName1 + "'";
                Write(Qry);
                DAL.ExecuteDML(Qry, CommandType.Text);
                Write(Value);

            }
            catch (Exception ex)
            {
                Write(ex.ToString());
            }
            return Value;
        }
        public void httprequest(string fileName1)
        {
            WebRequest req = null;
            WebResponse rsp = null;
            try
            {
                // XmlDocument XMLDom = new XmlDocument();
                // XMLDom.Load(HttpContext.Current.Request.PhysicalApplicationPath + "XmlFiles/XMLRecon.xml");
                // string msgFld = XMLDom.SelectSingleNode("CONFIGURATION/DIRECTPOSTING/DB").InnerText.ToString();
                // string uri = "http://172.30.1.29:7005/ws_utc/?wsdlUrl=http://172.30.1.29:7005/FCUBSDEService/FCUBSDEService?wsdl";
                //string uri = "http://172.30.1.29:7005/FCUBSDEService/FCUBSDEService?xsd=1";  WORKING URL
                string uri = GetXMLNodeValue("XMLHOST.xml", "DIRECTPOSTING");
                string fileName = Server.MapPath("Files\\POSTING\\REQUEST\\") + fileName1;
                string responsefile = Server.MapPath("Files\\POSTING\\RESPONSE\\") + fileName1;

                req = WebRequest.Create(uri);
                req.Method = "POST";        // Post method
                req.ContentType = "text/xml";     // content type
                StreamWriter writer = new StreamWriter(req.GetRequestStream());
                writer.WriteLine(this.GetTextFromXMLFile(fileName));
                writer.Close();
                rsp = (HttpWebResponse)req.GetResponse();
                StreamReader sr = new StreamReader(rsp.GetResponseStream());
                string result = sr.ReadToEnd();
                sr.Close();
                Write(result);
                XmlDocument xdoc = new XmlDocument();
                xdoc.LoadXml(result);
                xdoc.Save(responsefile);
                Write("1234567895232");

            }
            catch (WebException webEx)
            {
                Write("webEx  " + webEx.ToString());
            }
            catch (Exception ex)
            {
                Write("ex  " + ex.ToString());
            }
            finally
            {
                if (req != null) req.GetRequestStream().Close();
                if (rsp != null) rsp.GetResponseStream().Close();
            }
        }
        public DataTable GetTXNDETAILS(string postno, string filename)
        {
            DataTable dt = new DataTable();
            string Query = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT * FROM RECON_DIRECT_TXNDETAILS  WHERE POSTING_ID='" + postno + "' and FILE_NAME='" + filename + "'";
                DAL.ReturnDataTable(Query, CommandType.Text, dt);
            }

            return dt;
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
    }
}