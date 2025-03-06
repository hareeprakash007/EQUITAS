using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Common;
using System.Data;
using ReconDAL;
using System.IO;
using System.Configuration;
using System.Net;
using System.Xml;

namespace StarRECON
{
    public partial class Posting_Checker : System.Web.UI.Page
    {
        ActivityLog objAct = new ActivityLog();
        string PostingId;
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
                Btnexport.Visible = false;
                btnAuthorize.Visible = false;
                CheckBox1.Visible = false; 
                objAct.BindFinancial(ddlFinName, "directposting.aspx", false);
                lblMsg.Text = "";

                // GridPopulation(grvdirectposting, "F2");

            }
        }

        protected void btngettxn_Click(object sender, EventArgs e)
        {
            Write("btnGetPosting_Click");
            try
            {
                GetPostingData();
            }
            catch (Exception ex)
            {
                Write(ex.Message);
            }
        }

        private void GetPostingData()
        {
            DataTable dt = new DataTable();
            Write("Getting Posting data");
            //string Qry = "SELECT POSTING_ID,POSTING_FILENAME,DEBIT_ACC_NO,LISTAGG(CREDIT_AC_NO,',') WITHIN GROUP (ORDER BY CREDIT_AC_NO) AS CREDIT_ACC,SUM(TXN_AMOUNT) AS DEBIT_AMOUNT,STATUS,CBS_RESPONSE,TRANSACTION_ID AS CBS_TXN_ID FROM RECON_DIRECT_POSTING WHERE TXN_DATE BETWEEN UPPER('" + txtfromdate.Text + "') AND UPPER('" + Txttodate.Text + "') GROUP BY POSTING_ID,POSTING_FILENAME,DEBIT_ACC_NO,STATUS,CBS_RESPONSE,TRANSACTION_ID";
            string Qry = "SELECT POSTING_ID,POSTING_FILENAME,DEBIT_ACC_NO,LISTAGG(CREDIT_AC_NO,',') WITHIN GROUP (ORDER BY CREDIT_AC_NO) AS CREDIT_ACC,SUM(TXN_AMOUNT) AS DEBIT_AMOUNT,STATUS,CBS_RESPONSE,TRANSACTION_ID AS CBS_TXN_ID,ADJUST_TYPE FROM RECON_DIRECT_POSTING WHERE TXN_DATE BETWEEN UPPER('" + txtfromdate.Text + "') AND UPPER('" + Txttodate.Text + "') AND ADJUST_TYPE='BULK CREDIT' GROUP BY POSTING_ID,POSTING_FILENAME,DEBIT_ACC_NO,STATUS,CBS_RESPONSE,TRANSACTION_ID,ADJUST_TYPE" +
                         " UNION SELECT POSTING_ID,POSTING_FILENAME,LISTAGG(DEBIT_ACC_NO,',') WITHIN GROUP (ORDER BY DEBIT_ACC_NO)  AS DEBIT_ACC_NO,CREDIT_AC_NO AS CREDIT_ACC,SUM(TXN_AMOUNT) AS DEBIT_AMOUNT,STATUS,CBS_RESPONSE,TRANSACTION_ID AS CBS_TXN_ID,ADJUST_TYPE FROM RECON_DIRECT_POSTING WHERE TXN_DATE BETWEEN UPPER('" + txtfromdate.Text + "') AND UPPER('" + Txttodate.Text + "') AND ADJUST_TYPE='BULK DEBIT' GROUP BY POSTING_ID,POSTING_FILENAME,CREDIT_AC_NO,STATUS,CBS_RESPONSE,TRANSACTION_ID,ADJUST_TYPE" +
                         " UNION SELECT POSTING_ID,POSTING_FILENAME,DEBIT_ACC_NO,CREDIT_AC_NO AS CREDIT_ACC,TXN_AMOUNT AS DEBIT_AMOUNT,STATUS,CBS_RESPONSE,TRANSACTION_ID AS CBS_TXN_ID,ADJUST_TYPE FROM RECON_DIRECT_POSTING WHERE UPPER(TXN_DATE) BETWEEN UPPER('" + txtfromdate.Text + "') AND UPPER('" + Txttodate.Text + "') AND ADJUST_TYPE IN ('SINGLE','SINGLE-NETWORKENTRY','DISPUTE_POSTING_SINGLE','DISPUTE_POSTING_BULK')";
            
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DAL.ReturnDataTable(Qry, CommandType.Text, dt);
            grdPosting.DataSource = dt;
            grdPosting.DataBind();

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
        //protected void lnkdownload_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        LinkButton button = (LinkButton)sender;
        //        string posting_filename = (string)button.Attributes["data-myData"];
        //        string postingId = (string)button.Attributes["data-ID"];
        //        string filePath = Server.MapPath(@"Files\Adjustment\Request\" + posting_filename);
        //        if (File.Exists(Server.MapPath(@"Files\Adjustment\Request\" + posting_filename)))
        //        {
        //            Response.Clear();
        //            Response.ContentType = "text/xml";
        //            Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(filePath));
        //            Response.WriteFile(filePath);
        //            Response.End();
        //        }
        //        else
        //        {
        //            lblMsg.Visible = true;
        //            lblMsg.Text = "File Not Found";
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        Write(ex.Message);
        //    }
        //}
        protected void btnAuthorize_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow grRow in grdPosting.Rows)
            {

                if (((RadioButton)grRow.FindControl("rbView")).Checked == true)
                {
                    string PostingId = grRow.Cells[3].Text.Replace("&nbsp;", "");
                    try
                    {
                        if (grRow.Cells[12].Text.Contains("DISPUTE_POSTING"))
                        {
                            if (CheckBox1.Checked)
                            {
                                Posting(PostingId);
                                ReadResponseFile(PostingId);
                                GetPostingData();
                            }
                            else
                            {
                                lblMsg.Text = "Please check confrom posting!!!";
                            }
                        }
                        else
                        {
                            Posting(PostingId);
                            ReadResponseFile(PostingId);
                            GetPostingData();
                        }
                    }
                    catch (Exception ex)
                    {
                        Write(ex.Message);
                    }

                }
            }
        }

        protected void grdPosting_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                if (e.CommandName == "DeleteKey")
                {
                    string posting = grdPosting.Rows[rowIndex].Cells[3].Text.Replace("&nbsp;", "");
                    string status = grdPosting.Rows[rowIndex].Cells[8].Text.Replace("&nbsp;", "");
                    string cbsstatus = grdPosting.Rows[rowIndex].Cells[9].Text.Replace("&nbsp;", "");
                    if ((status.ToUpper() != "AUTHORIZED") || (cbsstatus != "" && cbsstatus != "SUCCESS"))
                    //if ((status.ToUpper() != "PENDING" && status.ToUpper() != "AUTHORIZED") || (cbsstatus != "" && cbsstatus != "SUCCESS"))
                    {
                        DeleteTransaction(posting);
                    }
                }
            }
            catch (Exception ex)
            {
                Write(ex.Message);
            }
        }



        private void DeleteTransaction(string posting)
        {
            if (!string.IsNullOrEmpty(posting))
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                try
                {
                    string Query = string.Empty;
                    
                    DAL.BeginTransaction();
                    Query = "INSERT INTO RECON_DELETED_ENTRY SELECT * FROM RECON_ADJUSTMENT_ENTRY WHERE TXN_UNIQUE_ID IN( SELECT TXN_UNIQUE_ID FROM RECON_DIRECT_POSTING WHERE POSTING_ID='" + posting + "')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "INSERT INTO RECON_HOST_PENDING_F2 SELECT * FROM RECON_ADJUSTMENT_ENTRY WHERE HOST_FLAG IS NULL AND TXN_UNIQUE_ID IN( SELECT TXN_UNIQUE_ID FROM RECON_DIRECT_POSTING WHERE POSTING_ID='" + posting + "')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "INSERT INTO RECON_HOST_MATCHED_F2 SELECT * FROM RECON_ADJUSTMENT_ENTRY WHERE HOST_FLAG='M' AND TXN_UNIQUE_ID IN( SELECT TXN_UNIQUE_ID FROM RECON_DIRECT_POSTING WHERE POSTING_ID='" + posting + "')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "DELETE FROM RECON_ADJUSTMENT_ENTRY WHERE TXN_UNIQUE_ID IN( SELECT TXN_UNIQUE_ID FROM RECON_DIRECT_POSTING WHERE POSTING_ID='" + posting + "')";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "INSERT INTO RECON_DELETED_POSTING SELECT * FROM RECON_DIRECT_POSTING WHERE POSTING_ID='" + posting + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    Query = "DELETE FROM RECON_DIRECT_POSTING WHERE POSTING_ID='" + posting + "'";
                    DAL.ExecuteDML(Query, CommandType.Text);
                    DAL.CommitTransaction();
                }
                catch (Exception ex) {
                    DAL.RollbackTransaction();
                    Write(ex.Message);
                }
                if (File.Exists(Server.MapPath(@"Files\Adjustment\Request\" + posting + ".XML")))
                {
                    // If file found, delete it    
                    File.Delete(Server.MapPath(@"Files\Adjustment\Request\" + posting + ".XML"));

                }
                if (File.Exists(Server.MapPath(@"Files\Adjustment\Response\" + posting + ".XML")))
                {
                    // If file found, delete it    
                    File.Delete(Server.MapPath(@"Files\Adjustment\Response\" + posting + ".XML"));

                }

                GetPostingData();
            }
        }

        private void Posting(string PostingId)
        {
            Write("Posting Started");
            WebRequest req = null;
            WebResponse rsp = null;
            try
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)(0xc0 | 0x300 | 0xc00) | SecurityProtocolType.Ssl3;
                ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                Write("Posting Url " + ConfigurationManager.AppSettings["PostingUrl"]);
                string uri = ConfigurationManager.AppSettings["PostingUrl"];
                string fileName = Server.MapPath(@"Files\Adjustment\Request\" + PostingId + ".XML");
                string responsefile = Server.MapPath(@"Files\Adjustment\Response\" + PostingId + ".XML");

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

                Write("Response File Saved Successfully");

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

        protected void btnReject_Click(object sender, EventArgs e)
        {
            foreach (GridViewRow grRow in grdPosting.Rows)
            {

                if (((RadioButton)grRow.FindControl("rbView")).Checked == true)
                {
                    string PostingId = grRow.Cells[3].Text.Replace("&nbsp;", "");
                    try
                    {
                        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                        string Qry = "UPDATE  RECON_DIRECT_POSTING SET STATUS='REJECTED' WHERE POSTING_ID='" + PostingId + "'";
                        Write(Qry);
                        DAL.ExecuteDML(Qry, CommandType.Text);
                        string Qry1 = "UPDATE RECON_CHARGEBACK SET   POSTING_ID='',POSTING_REFNUM='',POSTING_DATE='',POSTING_AUTH_DATE='' WHERE POSTING_ID='" + PostingId + "'";
                        Write(Qry1);
                        DAL.ExecuteDML(Qry1, CommandType.Text);
                        GetPostingData();
                    }
                    catch (Exception ex)
                    {
                        Write(ex.Message);
                    }
                }
            }
        }
        protected void rbView_OnCheckChanged(object sender, EventArgs e)
        {

            foreach (GridViewRow oldrow in grdPosting.Rows)
                ((RadioButton)oldrow.FindControl("rbView")).Checked = false;
            //Set the new selected row
            RadioButton rb = (RadioButton)sender;
            GridViewRow row = (GridViewRow)rb.NamingContainer;
            if(row.Cells[8].Text.Replace("&nbsp;","").ToUpper()=="PENDING")
            ((RadioButton)row.FindControl("rbView")).Checked = true;
            Btnexport.Visible = false;
            btnAuthorize.Visible = true;
            CheckBox1.Visible = false; 
            if (row.Cells[12].Text.Contains("DISPUTE_POSTING"))
            {
                Btnexport.Visible = true;
                CheckBox1.Visible = true; 
            }
        }
        private string GetTextFromXMLFile(string file)
        {
            StreamReader reader = new StreamReader(file);
            string ret = reader.ReadToEnd();
            reader.Close();
            return ret;
        }

        public void ReadResponseFile(string postno)
        {

            try
            {
                Write("readxml");
                string responsefile = Server.MapPath(@"Files\Adjustment\Response\" + postno + ".XML");
                if (File.Exists(responsefile))
                {
                    Write(responsefile);
                    XmlDocument _LocalInfo_Xml = new XmlDocument();
                    Write("1");
                    _LocalInfo_Xml.Load(responsefile);
                    Write("2");
                    XmlElement _XmlElement;
                    Write("3");
                    // XmlElement = LocalInfo_Xml.GetElementsByTagName("FCUBS_WARNING_RESP")[0] as XmlElement;
                    // Value = _XmlElement.InnerText;
                    Write("4");
                    //FCUBS_WARNING_RESP,FCUBS_ERROR_RESP
                    string transactionId = string.Empty;
                    string status = string.Empty;
                    string message = string.Empty;
                    XmlNodeList YOURTEMPVARIABLE1 = _LocalInfo_Xml.GetElementsByTagName("Status");
                    foreach (XmlNode xmlNode in YOURTEMPVARIABLE1)
                    {

                        if(xmlNode["transactionId"]!=null)
                        transactionId = xmlNode["transactionId"].InnerText;
                        if (xmlNode["successIndicator"] != null)
                        status = xmlNode["successIndicator"].InnerText;
                        if (xmlNode["messages"] != null)
                        message = xmlNode["messages"].InnerText;

                    }
                    //if (YOURTEMPVARIABLE1.Count > 0)
                    //{
                    //    _XmlElement = _LocalInfo_Xml.GetElementsByTagName("Status")[0] as XmlElement;
                    //    transactionId = _XmlElement.InnerText;
                    //    _XmlElement = _LocalInfo_Xml.GetElementsByTagName("Status")[2] as XmlElement;
                    //    status = _XmlElement.InnerText;
                    //}

                    Write("5");
                    string Qry = string.Empty;
                    OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                    Qry = "UPDATE  RECON_DIRECT_POSTING SET TRANSACTION_ID= '" + transactionId + "',STATUS='AUTHORIZED',CBS_RESPONSE='" + status + "',CBS_STATUS='" + message + "' WHERE POSTING_ID='" + postno + "'";
                    Write(Qry);
                    DAL.ExecuteDML(Qry, CommandType.Text);
                    Write(transactionId + " ^ " + status);
                }
                else {
                    lblMsg.Text = "Response file not found !!!";
                }

            }
            catch (Exception ex)
            {
                Write(ex.ToString());
            }

        }
        protected void lnkdownload_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton button = (LinkButton)sender;
                string posting_filename = (string)button.Attributes["data-myData"];
                string postingId = (string)button.Attributes["data-ID"];
                string filePath = Server.MapPath(@"Files\Adjustment\Request\" + posting_filename);
                DownloadFile(filePath);

            }
            catch (Exception ex)
            {
                Write(ex.Message);
            }
        }

        protected void lnkresdownload_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton button = (LinkButton)sender;
                string posting_filename = (string)button.Attributes["data-myData"];
                string postingId = (string)button.Attributes["data-ID"];
                string filePath = Server.MapPath(@"Files\Adjustment\Response\" + posting_filename);
                DownloadFile(filePath);

            }
            catch (Exception ex)
            {
                Write(ex.Message);
            }
        }
        private void DownloadFile(string path)
        {


            string filePath = path;// Server.MapPath(@"Files\Adjustment\Request\" + posting_filename);
            if (File.Exists(filePath))
            {
                Response.Clear();
                Response.ContentType = "text/xml";
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + Path.GetFileName(filePath));
                Response.WriteFile(filePath);
                Response.End();
            }
            else
            {
                lblMsg.Visible = true;
                lblMsg.Text = "File Not Found";
            }
        }

        protected void Btnexport_Click(object sender, EventArgs e)
        {
            
            try
            {
                foreach (GridViewRow grRow in grdPosting.Rows)
                {
                    if (((RadioButton)grRow.FindControl("rbView")).Checked == true)
                    {
                        PostingId = grRow.Cells[3].Text.Replace("&nbsp;", "");
                    }
                }
                char quates = '\'';
                Response.ClearContent();
                Response.Buffer = true;
                DataTable dt = new DataTable();
                Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "Posting Status_" + PostingId + ".xls" + "\""));
                Response.ContentType = "application/ms-excel";
                dt = exportfileter(PostingId);
                string str = string.Empty;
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
            catch (Exception ex)
            {
                Write(ex.Message);
               
            }
        }

        public DataTable exportfileter(string postingid)
        {
            DataTable dt = new DataTable();
            Write("Getting Posting data");
            //string Qry = "SELECT POSTING_ID,POSTING_FILENAME,DEBIT_ACC_NO,LISTAGG(CREDIT_AC_NO,',') WITHIN GROUP (ORDER BY CREDIT_AC_NO) AS CREDIT_ACC,SUM(TXN_AMOUNT) AS DEBIT_AMOUNT,STATUS,CBS_RESPONSE,TRANSACTION_ID AS CBS_TXN_ID FROM RECON_DIRECT_POSTING WHERE TXN_DATE BETWEEN UPPER('" + txtfromdate.Text + "') AND UPPER('" + Txttodate.Text + "') GROUP BY POSTING_ID,POSTING_FILENAME,DEBIT_ACC_NO,STATUS,CBS_RESPONSE,TRANSACTION_ID";
            string Qry = "select * from RECON_CHARGEBACK where POSTING_ID='" + postingid + "'";
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            DAL.ReturnDataTable(Qry, CommandType.Text, dt);            
            return dt;
        }
    }
}