using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;
using ReconDAL;
using Recon_Configuration;
using System.Xml;
using System.IO;
using System.Text;
using Recon_Common;
using Recon_TaskOperations;

namespace StarRecon
{
    public partial class FileGeneration : System.Web.UI.Page
    {
        Database db = new Database();
        clsExtractANDUpload extractUpload = new clsExtractANDUpload();
        clsGetValues getValues = new clsGetValues();
        clsMsgBoxConfigcs msgConfig = new clsMsgBoxConfigcs();
        ActivityLog activityLog = new ActivityLog();
        //BusinessLayer DB = new BusinessLayer();
        clsUpload Upload = new clsUpload();
        XmlDocument XMLDom = new XmlDocument();


        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Server.Transfer("Default.aspx");
            }
            try
            {
                db.SqlConnectionOpen();
                activityLog.Write("FileGeneration:- Sql Connection Open", Session["LogFileName"].ToString());
                if (!IsPostBack)
                {
                    extractUpload.createDirectory(new string[] { "Dispute" }, "OutputFile");
                    //extractUpload.createDirectory(new string[] { Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") }, "OutputFile\\Dispute");
                    populateFiles("");
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    activityLog.Write("FileGeneration:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
            finally
            {
                db.SqlConnectionClose();
                activityLog.Write("FileGeneration:- Sql Connection Closed", Session["LogFileName"].ToString());
            }
        }

        private void populateFiles(string filePath)
        {
            rblCHBK.Items.Clear();
            rblCHBK.Items.Add(new ListItem("Chargeback", "Chargeback"));
            rblCHBK.Items.Add(new ListItem("Credit Adjustment", "Credit Adjustment"));
            rblCHBK.Items.Add(new ListItem("Debit Adjustment", "Debit Adjustment"));
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {

        }

        protected void grdRejectReason_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                db.SqlConnectionOpen();
                activityLog.Write("FileGeneration:- SQL Connection Open", Session["LogFileName"].ToString());

                string entityID = string.Empty ;
                string financialID = "";
                string outFilePath = "";
                string writeLine = "";
                XMLDom.Load(HttpContext.Current.Request.PhysicalApplicationPath + "XmlFiles/XMLTextFile.xml");
                string fileNMFlag = XMLDom.SelectSingleNode("CONFIGURATION/DISPUTEFORMAT/FILENM").InnerText.ToString();
                string msgField = XMLDom.SelectSingleNode("CONFIGURATION/DISPUTEFORMAT/MSGFIELDNM").InnerText.ToString();
                string tblField = XMLDom.SelectSingleNode("CONFIGURATION/DISPUTEFORMAT/TBLFIELDNM").InnerText.ToString();
                string defaultVAL = XMLDom.SelectSingleNode("CONFIGURATION/DISPUTEFORMAT/DEFAULTVAL").InnerText.ToString();
                string delimeter = XMLDom.SelectSingleNode("CONFIGURATION/DISPUTEFORMAT/DELIMETER").InnerText.ToString();
                string tblName = XMLDom.SelectSingleNode("CONFIGURATION/DISPUTEFORMAT/TBLNAME").InnerText.ToString();
                string fileExtn = XMLDom.SelectSingleNode("CONFIGURATION/DISPUTEFORMAT/FILEEXTN").InnerText.ToString();
                string[] tblFieldSplit = tblField.Split(',');
                string[] defaultVALSplit = defaultVAL.Split(',');
                string disputeID = "";
                string updQuery = "";

                financialID = Session["FinID"].ToString();
                entityID = "E1";
                outFilePath = "\\Files\\OutputFile\\Dispute\\";

                //if (txtStartDate.Text == "")
                //{
                //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please enter date filter....')", true);
                //    return;
                //}

                //DateTime StartDate = Convert.ToDateTime(txtStartDate.Text.Trim());
                fileNMFlag = fileNMFlag + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "ddMMyy hhmmss") + "_" + Session["UserName"].ToString() + "." + fileExtn;

                //recon.ConnectionOpen();
                //db.SqlCmd.CommandText = "SELECT " + tblField + ",DISP_TBLNAME,STATUS_DISP_TBLNAME FROM " + tblName + " WHERE FIN_ID='" + financialID + "' AND DATE_OF_CLAIM='" + Microsoft.VisualBasic.Strings.Format(StartDate, "dd-MMM-yy") + "' AND (DISPUTE_STATUS IS NULL OR DISPUTE_STATUS = 1) AND (TEXT_FILE_FLAG IS NULL OR TEXT_FILE_FLAG = 'N')";
                activityLog.Write("FileGeneration:- on Executing(SQL): " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                SqlDataReader drRecordChk = db.SqlCmd.ExecuteReader();
                if (drRecordChk.Read())
                {
                    while (drRecordChk.Read())
                    {
                        disputeID = drRecordChk["DISPUTE_ID"].ToString();
                        //DISPUTE_ID,DISPUTE_TYPE,TXN_DATE,DISP_AMT,'',CHN
                        for (int loopCount = 0; loopCount <= tblFieldSplit.Length; loopCount++)
                        {
                            if (writeLine == "")
                            {
                                if (drRecordChk[loopCount].ToString() == "")
                                { writeLine = defaultVALSplit[loopCount].ToString(); }
                                else
                                { writeLine = drRecordChk[loopCount].ToString(); }
                            }
                            else
                            {
                                if (drRecordChk[loopCount].ToString() == "")
                                { writeLine = writeLine + "," + defaultVALSplit[loopCount].ToString(); }
                                else
                                { writeLine = writeLine + "," + drRecordChk[loopCount].ToString(); }
                            }
                        }
                        writeFile(writeLine, fileNMFlag, outFilePath);
                        updQuery = "UPDATE " + drRecordChk["STATUS_DISP_TBLNAME"].ToString() + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") + "',TEXT_FILE_NAME = '" + fileNMFlag + "' WHERE DISPUTE_ID = '" + disputeID + "'";
                        activityLog.Write("FileGeneration:- on Updating(SQL): " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                        //OracleCommand cmdUpdQuery = new OracleCommand(updQuery, recon.conn);
                        db.SqlCmd.CommandText = updQuery;
                        db.SqlCmd.ExecuteNonQuery();
                        db.SqlCommmandDispose();
                    }
                    drRecordChk.Dispose();
                    db.SqlCommmandDispose();
                    //cmdRecordChk.Dispose();
                    //recon.ConnectionClose();
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('File Generated Sucessfully....')", true);
                }
                else
                { ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('No Records Found....')", true); }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    activityLog.Write("FileGeneration:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
            finally
            {
                db.SqlConnectionClose();
                activityLog.Write("FileGeneration:- SQL Connection Closed", Session["LogFileName"].ToString());
                activityLog.Write("FileGeneration:- DISPUTE REGISTER PAGE LOADING FINISHED", Session["LogFileName"].ToString());
            }
        }

        protected void rblSelectUnselect_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rblSelectUnselect.SelectedIndex == 0)
            {
                for (int cntFiles = 0; cntFiles < rblCHBK.Items.Count; cntFiles++)
                {
                    rblCHBK.Items[cntFiles].Selected = true;
                }
            }
            else if (rblSelectUnselect.SelectedIndex == 1)
            {
                for (int cntFiles = 0; cntFiles < rblCHBK.Items.Count; cntFiles++)
                {
                    rblCHBK.Items[cntFiles].Selected = false;
                }
            }

        }
        protected void txtEndDate_TextChanged(object sender, EventArgs e)
        {

        }
        protected void imgbtnCalEndDate_Click(object sender, ImageClickEventArgs e)
        {

        }

        protected void calEndDate_SelectionChanged(object sender, EventArgs e)
        {

        }

        protected void calStartDate_SelectionChanged(object sender, EventArgs e)
        {
            activityLog.Write("Starting date Selection for Filter Condition,", Session["LogFileName"].ToString());
            //txtStartDate.Text = calStartDate.SelectedDate.ToShortDateString();
            //divcalStartDate.Visible = false;
        }

        protected void imgbtnCalStartDate_Click(object sender, ImageClickEventArgs e)
        {
            activityLog.Write("Select starting date for Filter Condition,", Session["LogFileName"].ToString());

            //divcalEndDate.Visible = false;
            //if (divcalStartDate.Visible == true)
            //{
            //    divcalStartDate.Visible = false;
            //}
            //else
            //{
            //    divcalStartDate.Visible = true;
            //}
        }

        public void writeFile(string extractLine, string outFileName, string outFilePath)
        {
            //WRITING THE EXTRACTED LINES
            StreamWriter swExtractFile;
            if (File.Exists(HttpContext.Current.Request.PhysicalApplicationPath + outFilePath + outFileName))
            {
                swExtractFile = File.AppendText(HttpContext.Current.Request.PhysicalApplicationPath + outFilePath + outFileName);
            }
            else
            {
                swExtractFile = File.CreateText(HttpContext.Current.Request.PhysicalApplicationPath + outFilePath + outFileName);
            }
            swExtractFile.WriteLine(extractLine);
            swExtractFile.Close();
        }
    }
}