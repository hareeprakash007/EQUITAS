using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.ClientServices;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using StarRECON.App_Class;
using System.Collections;
using System.Drawing;
using System.IO;
using Spire.Xls;
using Excel;
using ClosedXML.Excel;
using System.Data.OleDb;
using System.Data;
using System.Xml;
using System.Net.Mail;
using System.Net;
using ReconDAL;

namespace StarRECON
{
    public partial class SendMailBank : System.Web.UI.Page
    {
       
        BL_Send_Mail ObjSendBankMail = new BL_Send_Mail();
       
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
                ObjSendBankMail.Write("Page Load Process");
                if (!IsPostBack)
                {
                    ObjSendBankMail.BindTxnType(ddltxn_type);
                    ObjSendBankMail.FinIdReportPopulation(ddlFinancialId);
                    ddlFinancialId.SelectedValue = "1";
                    enabledfalse();
                   
                }
            }
            catch (Exception ex)
            {
                ObjSendBankMail.Write("Exception in PageLoad" + ex.ToString());
            }
        }
        public void clear()
        {
            ddlReportName.ClearSelection();
            //ddlbankname.ClearSelection();
            txtToMailAddress.Text = "";
            txtCCMailAddress.Text = "";
            txtSubject.Text = "";
            txtbody.Text = "";
            txtMailpath.Text ="";

        }
        public void enabledfalse()
        {

                txtToMailAddress.Enabled = false;
                txtCCMailAddress.Enabled = false;
                txtMailpath.Enabled = false;

        }


        protected void ImageButton_Click(object sender, EventArgs e)  
        {


        }

        protected void btnFetch_Click(object sender, EventArgs e)  //Fetching the files from Path
        {
            try
            {
                if (ddlReportName.SelectedItem.ToString() !="")
                {
                    string path = string.Empty;
                    path = ObjSendBankMail.BindPathDetails(ddltxn_type.SelectedItem.ToString(), ddlReportName.SelectedItem.ToString());

                   // DataTable dtBankCode = ObjSendBankMail.BindBankCodeDetails(ddltxn_type.SelectedItem.ToString(), ddlReportName.SelectedItem.ToString());

                   // List<string> bankIds = (from row in dtBankCode.AsEnumerable() select Convert.ToString(row["BANK_CODE"])).ToList();

                    DataTable dt = new DataTable();
                    string Qry = string.Empty;

                    string path2 = string.Empty;
                    if (ddltxn_type.SelectedItem.ToString() == "POS" && txtFsettlementvalue.Text != "")
                    {
                        string SetVal = txtFsettlementvalue.Text;
                        path2 = path + "\\" + SetVal;
                    }
                    else
                    {
                        string date = txtfiledate.Text;
                        path2 = path + "\\" + date;
                    }

                    if (Directory.Exists(path2))
                    {
                        Qry = "Select '' AS FILE_NAME From Dual where 1=0";
                        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                        DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                        DirectoryInfo dir = new DirectoryInfo(path2);
                        foreach (FileInfo fi in dir.GetFiles())
                        {
                            System.Data.DataRow drFile = dt.NewRow();

                           // if (bankIds.IndexOf(fi.Name.Substring(0, 4)) > -1)
                           // {
                                drFile["FILE_NAME"] = fi.Name;
                                dt.Rows.Add(drFile);
                           // }
                        }

                        if (dt.Rows.Count > 0)
                        {
                            gvBankMailConfig.DataSource = dt;
                            gvBankMailConfig.DataBind();
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('No Files for Selected Date...');", true);
                        }
                    }
                    else
                    {
                        ObjSendBankMail.Write("NO PATH");
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('No Path > (The Directory not exists)...');", true);
                    }
                }

                else
                {
                    DataTable dt = new DataTable();
                    string Qry = string.Empty;
                    string date = txtfiledate.Text;
                    string path = txtMailpath.Text;
                    string SetVal = txtFsettlementvalue.Text;
                    //string Bank_code = ObjSendBankMail.BindBankCodeDetails(ddlbankname.SelectedItem.ToString());
                    //string path2 = path + "\\" + date;
                    string path2 = string.Empty;


                    if (ddltxn_type.SelectedItem.ToString() == "ATM-POS" && txtFsettlementvalue.Text != "")
                    {

                        path2 = path + "\\" + SetVal;
                    }
                    else
                    {
                        date = txtfiledate.Text;
                        path2 = path + "\\" + date;
                    }

                    ObjSendBankMail.Write(path2);
                    if (Directory.Exists(path2))
                    {
                        ObjSendBankMail.Write("rrrrr");
                        Qry = "Select '' AS FILE_NAME From Dual where 1=0";
                        OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                        DAL.ReturnDataTable(Qry, CommandType.Text, dt);
                        DirectoryInfo dir = new DirectoryInfo(path2);
                        if (ddltxn_type.SelectedItem.ToString() == "ATM-POS" && txtFsettlementvalue.Text != "")
                        {
                            ObjSendBankMail.Write("eeeeee");
                           // ObjSendBankMail.Write(Bank_code);
                            foreach (FileInfo fi in dir.GetFiles("Report" + "_" + SetVal + ".XLS"))
                            {
                                System.Data.DataRow drFile = dt.NewRow();
                                drFile["FILE_NAME"] = fi.Name;
                                dt.Rows.Add(drFile);

                            }
                        }
                        else
                        {
                            ObjSendBankMail.Write("ggggggg");
                            foreach (FileInfo fi in dir.GetFiles("Report" + "_" + date + ".XLS"))
                            {
                                System.Data.DataRow drFile = dt.NewRow();
                                drFile["FILE_NAME"] = fi.Name;
                                dt.Rows.Add(drFile);

                            }
                        }
                        if (dt.Rows.Count > 0)
                        {
                            gvBankMailConfig.DataSource = dt;
                            gvBankMailConfig.DataBind();
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('No Files for Selected Date...');", true);
                        }
                    }
                    else
                    {
                        ObjSendBankMail.Write("NO PATH");
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('No Path > (The Directory not exists)...');", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ObjSendBankMail.Write(ex.ToString());
            }

        }

        protected void ddltxn_type_SelectedIndexChanged(object sender, EventArgs e)
        {
            clear();
            ObjSendBankMail.Report_Name(ddlReportName,ddltxn_type.SelectedItem.ToString());
            
        }
        protected void ddlReportName_SelectedIndexChanged(object sender, EventArgs e)
        {
            enabledfalse();
            DataTable dt = ObjSendBankMail.BindBankDetails(ddltxn_type.SelectedItem.Text, ddlReportName.SelectedItem.Text);
            if (ddlReportName.SelectedItem.ToString() != "")
            {
                //txtToMailAddress.Text = "";
                //txtCCMailAddress.Text = "";
                //txtSubject.Text = "";
                //txtbody.Text = "";
                //txtMailpath.Text = "";
                txtToMailAddress.Text = dt.Rows[0][0].ToString();
                txtCCMailAddress.Text = dt.Rows[0][1].ToString();
                txtSubject.Text = dt.Rows[0][2].ToString();
                txtbody.Text = dt.Rows[0][3].ToString();
                txtMailpath.Text = dt.Rows[0][4].ToString();
            }
            else
            {
                //txtToMailAddress.Text = dt.Rows[0][0].ToString();
                //txtCCMailAddress.Text = dt.Rows[0][1].ToString();
                //txtSubject.Text = dt.Rows[0][2].ToString();
                //txtbody.Text = dt.Rows[0][3].ToString();
                //txtMailpath.Text = dt.Rows[0][4].ToString();
            }
        }

        //protected void ddlbankname_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    enabledfalse();
        //    DataTable dt = ObjSendBankMail.BindBankDetails(ddltxn_type.SelectedItem.Text,ddlReportName.SelectedItem.Text);
        //    if (ddlbankname.SelectedItem.ToString() == "---All---")
        //    {
        //        txtToMailAddress.Text = "";
        //        txtCCMailAddress.Text = "";
        //        txtSubject.Text = "";
        //        txtbody.Text = "";
        //        txtMailpath.Text = "";
        //    }
        //    else 
        //    {
        //        txtToMailAddress.Text = dt.Rows[0][0].ToString();
        //        txtCCMailAddress.Text = dt.Rows[0][1].ToString();
        //        txtSubject.Text = dt.Rows[0][2].ToString();
        //        txtbody.Text = dt.Rows[0][3].ToString();
        //        txtMailpath.Text = dt.Rows[0][4].ToString();
        //    }
        //}


        private string createEmailBody( string reportname, string Fromdate, string Todate)
        {

            string body = string.Empty;
            //using streamreader for reading my htmltemplate   
            //if (ddlbankname.SelectedItem.ToString() != "---All---")
            //{
                using (StreamReader reader = new StreamReader((txtMailpath.Text)))
                {

                    body = reader.ReadToEnd();

                }
           // }

          //  body = body.Replace("{UserName}", Bankname); //replacing the required things  

            body = body.Replace("{message}", reportname);
            body = body.Replace("{fromdate}", Fromdate);

            body = body.Replace("{todate}", Todate);

            return body;

        }

        private string createEmailBody(string mbody,  string reportname, string Fromdate, string Todate)
        {

            string body = mbody;

            //using streamreader for reading my htmltemplate   
            
            //using streamreader for reading my htmltemplate   

            using (StreamReader reader = new StreamReader(Server.MapPath("Images\\HtmlBody.htm")))
                {

                    body = reader.ReadToEnd();

                }

         

       //  body = body.Replace("{UserName}", ""); //replacing the required things  

            body = body.Replace("{message}", mbody);
            body = body.Replace("{fromdate}", Fromdate);

            body = body.Replace("{todate}", Todate);

            return body;

        }

        protected void RowCommandHandler(Object sender, GridViewCommandEventArgs e)
        {

            int index = Convert.ToInt32(e.CommandArgument);
            GridViewRow row = gvBankMailConfig.Rows[index];
            int k = row.RowIndex;
            string text = row.Cells[1].Text;
        }
       
        public class SendMailLoop
        {
           
            public string FileName { get; set; }
            public string toMail{ get; set; }
            public string ccMail{ get; set; }
            public string subjMail{ get; set; }
            public string bodyMail { get; set; }
            public string RptName { get; set; }
            public string filePath { get; set; }
        }
        
        protected void btnSendMail_Click(object sender, EventArgs e)
        {
            
            List<SendMailLoop> sendMailLoop = new List<SendMailLoop>();
            foreach (GridViewRow gvrow in gvBankMailConfig.Rows)
            {
                CheckBox chk = (CheckBox)gvrow.FindControl("cb_ind");
                if (chk.Checked == true)
                {
                    string str = gvrow.Cells[1].Text;
                    //string bankId = str.Substring(0, 4);
                    string rptName = string.Empty;
                    rptName = ddlReportName.SelectedItem.Text;
                    sendMailLoop.Add(new SendMailLoop()
                    {
                        // BankId = bankId,
                        RptName = rptName,
                        FileName = str.Trim()
                    });
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select the Mail Sending Files...');", true);
                }
            }

            string[] RptName = sendMailLoop.Select(x => x.RptName).Distinct().ToArray();
            string[] filename = sendMailLoop.Select(x => x.FileName).Distinct().ToArray();
            DataTable dtMail=ObjSendBankMail.GetMailInfoDetails(ddlReportName.SelectedItem.Text,ddltxn_type.SelectedItem.Text);

            foreach (SendMailLoop sLoop in sendMailLoop)
            {
                //TO_MAIL_ADDRESS,CC_MAIL_ADDRESS,SUBJECT,MAILBODY,REPORT_NAME,BANK_CODE


                DataRow[] result = dtMail.Select("REPORT_NAME = '" + sLoop.RptName + "'");
                sLoop.toMail = result[0].ItemArray[0].ToString();
                sLoop.ccMail = result[0].ItemArray[1].ToString();
                sLoop.subjMail = result[0].ItemArray[2].ToString();
                sLoop.bodyMail = result[0].ItemArray[3].ToString();
                sLoop.RptName = result[0].ItemArray[4].ToString();
              //  sLoop.bankName = result[0].ItemArray[5].ToString();
                sLoop.filePath = result[0].ItemArray[5].ToString();
            }



            foreach (SendMailLoop sLoop in sendMailLoop)
            {
                string body = string.Empty;
                string attach = string.Empty;
                string date = txtfiledate.Text;
                string SetVal = txtFsettlementvalue.Text;
                if (ddltxn_type.SelectedItem.ToString() == "POS" && txtFsettlementvalue.Text != "")
                {
                    attach = sLoop.filePath + "\\" + SetVal + "\\" + sLoop.FileName;
                }
                else
                {
                     attach = sLoop.filePath + "\\" + date + "\\" + sLoop.FileName;
                }
                using (SmtpClient smtpClient = new SmtpClient())
                {
                    var basicCredential = new NetworkCredential("revathy.mani@cashlinkglobal.com", "Revasklak@1");
                    using (MailMessage message = new MailMessage())
                    {
                        body = createEmailBody(sLoop.bodyMail, sLoop.RptName, date, date);
                        MailAddress fromAddress = new MailAddress("revathy.mani@cashlinkglobal.com");
                        smtpClient.Host = "mail.cashlinkglobal.com";
                        //smtpClient.Host = "smtppro.zoho.com";
                        smtpClient.Port = 587;
                        smtpClient.UseDefaultCredentials = false;
                        smtpClient.Credentials = basicCredential;
                        smtpClient.EnableSsl = true;
                        message.From = fromAddress;
                        message.Subject = sLoop.subjMail;
                        // Set IsBodyHtml to true means you can send HTML email.                            
                        message.Body = body;
                        message.IsBodyHtml = true;
                        System.Net.Mail.Attachment attachment;
                        attachment = new System.Net.Mail.Attachment(attach);
                        message.Attachments.Add(attachment);
                        // message.Body = filede.Rows[0]["MAIL_BODY_CONTENT"].ToString();
                        string[] ToMuliId = sLoop.toMail.Split(',');
                        foreach (string ToEMailId in ToMuliId)
                        {
                            message.To.Add(new MailAddress(ToEMailId.Trim()));
                        }
                        string[] CCId = sLoop.ccMail.Split(',');
                        foreach (string CCEmail in CCId)
                        {
                            message.CC.Add(new MailAddress(CCEmail.Trim())); //Adding Multiple CC email Id  
                        }

                        smtpClient.Timeout = 100000;
                        try
                        {
                            //Write("MAILSEND START_2");
                            smtpClient.Send(message);
                            
                        }
                        catch (Exception ex)
                        {
                            //Write(ex.ToString());
                            //Error, could not send the message

                        }
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Mail Sended...');", true);
                    }
                }
            }
        }
        protected void gvBankMailConfig_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            List<SendMailLoop> sendMailLoop = new List<SendMailLoop>();
            int rowIndex = Convert.ToInt32(e.CommandArgument);
            string PathDetails = string.Empty;
            GridViewRow row = gvBankMailConfig.Rows[rowIndex];
            string FileName = gvBankMailConfig.Rows[rowIndex].Cells[1].Text;
            string bankId = FileName.Substring(0, 4);
            sendMailLoop.Add(new SendMailLoop()
            {
                //BankId = bankId,
                FileName = FileName.Trim()
            });
           // string[] bankIds = sendMailLoop.Select(x => x.BankId).Distinct().ToArray();
            DataTable dtMail = ObjSendBankMail.GetMailInfoDetails(ddlReportName.SelectedItem.Text, ddltxn_type.SelectedItem.Text);

            foreach (SendMailLoop sLoop in sendMailLoop)
            {
                //TO_MAIL_ADDRESS,CC_MAIL_ADDRESS,SUBJECT,MAILBODY,REPORT_NAME,BANK_CODE


                DataRow[] result = dtMail.Select("REPORT_NAME = '" + sLoop.RptName + "'");
                sLoop.toMail = result[0].ItemArray[0].ToString();
                sLoop.ccMail = result[0].ItemArray[1].ToString();
                sLoop.subjMail = result[0].ItemArray[2].ToString();
                sLoop.bodyMail = result[0].ItemArray[3].ToString();
                sLoop.RptName = result[0].ItemArray[4].ToString();
               //sLoop.bankName = result[0].ItemArray[5].ToString();
                sLoop.filePath = result[0].ItemArray[5].ToString();
                 PathDetails = sLoop.filePath;
            }
            string strPath = PathDetails + "\\" + txtfiledate.Text;
            var fullpath = Path.Combine(strPath, FileName);
            FileInfo file = new FileInfo(fullpath);
            if (file.Exists)
            {
                Response.Clear();
                Response.ClearHeaders();
                Response.ClearContent();
                Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
                Response.AddHeader("Content-Type", "application/Excel");
                Response.ContentType = "application/vnd.xls";
                Response.AddHeader("Content-Length", file.Length.ToString());
                Response.WriteFile(file.FullName);
                Response.End();
            }
            else
            {
                Response.Write("This file does not exist.");
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('This file does not exist...');", true);
            }
            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Downloading...');", true);
        }

        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void gvBankMailConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {


        }
        protected void gvBankMailConfig_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        public void filevalidate()
        {
           
        }
        
    }
}