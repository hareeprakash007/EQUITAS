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
    public partial class DisputeUpload : System.Web.UI.Page
    {
        Database db = new Database();
        clsExtractANDUpload extractUpload = new clsExtractANDUpload();
        clsGetValues getValues = new clsGetValues();
        clsMsgBoxConfigcs msgConfig = new clsMsgBoxConfigcs();
        ActivityLog activityLog = new ActivityLog();
        clsUpload Upload = new clsUpload();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                //activityLog.Write(Session.SessionID + " --> This Session ID has Expired Now Changing the Status", Request.PhysicalApplicationPath + "Log\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy~") + "B4Logon.txt");
                //us.UpdateUserStatus(Session.SessionID);
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }

            try
            {
                db.SqlConnectionOpen();
                activityLog.Write("GroupConfig:- Sql Connection Open", Session["LogFileName"].ToString());
                sqlDataSourceDisputeUpload.SelectCommand = sqlDataSourceDisputeUpload.SelectCommand + " WHERE FIN_ID = '" + Session["FinID"].ToString() + "'";
                grdDisputeBulkUpload.DataBind();
                if (!IsPostBack)
                {
                    extractUpload.createDirectory(new string[] { "Files", "ProcessedFiles", "RejectedFiles" }, "DisputeFileUpload");
                    extractUpload.createDirectory(new string[] { Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") }, "DisputeFileUpload\\RejectedFiles");
                    extractUpload.createDirectory(new string[] { Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") }, "DisputeFileUpload\\ProcessedFiles");
                    populateDisputeUploadFiles(HttpContext.Current.Request.PhysicalApplicationPath + "DisputeFileUpload\\Files");
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    activityLog.Write("GroupConfig:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
            finally
            {
                db.SqlConnectionClose();
                activityLog.Write("GroupConfig:- Sql Connection Closed", Session["LogFileName"].ToString());
            }
        }

        private void populateDisputeUploadFiles(string filePath)
        {
            string[] ArrFileName = new string[50];
            string[] ArrEntityName = new string[50];
            string[] ArrUploadID = new string[50];
            db.SqlCmd.CommandText = "SELECT DISTINCT(ENTITY_ID),FILENAME_FLAG,UPLOAD_ID FROM RECON_UPLOAD_CONFIG WHERE FIN_ID='" + Session["FinID"].ToString() + "' ";
            SqlDataReader odr = db.SqlCmd.ExecuteReader();
            int i = 0;
            while (odr.Read())
            {
                ArrFileName[i] = odr["FILENAME_FLAG"].ToString();
                ArrEntityName[i] = odr[0].ToString();
                ArrUploadID[i] = odr["UPLOAD_ID"].ToString();
                i++;
            }
            rblUpload.Items.Clear();
            DirectoryInfo dir = new DirectoryInfo(filePath);
            foreach (FileInfo fi in dir.GetFiles())
            {
                for (int count = 0; count < i; count++)
                {
                    if (fi.Name.Contains(ArrFileName[count]))
                    {
                        rblUpload.Items.Add(new ListItem(fi.Name, ArrEntityName[count].ToString()));
                        Session["UploadID"] = ArrUploadID[count].ToString();
                        count = i;
                        break;
                    }
                }
            }
        }

        protected void rblSelectUnselect_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (rblSelectUnselect.SelectedIndex == 0)
            {
                for (int cntFiles = 0; cntFiles < rblUpload.Items.Count; cntFiles++)
                {
                    rblUpload.Items[cntFiles].Selected = true;
                }
            }
            else if (rblSelectUnselect.SelectedIndex == 1)
            {
                for (int cntFiles = 0; cntFiles < rblUpload.Items.Count; cntFiles++)
                {
                    rblUpload.Items[cntFiles].Selected = false;
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            string entityID = "";
            string financialID = "";
            //RECON Connection Open
            db.SqlConnectionOpen();
            for (int cntFiles = 0; cntFiles < rblUpload.Items.Count; cntFiles++)
            {
                int cntUploadInfo = 0;
                entityID = getValues.findEntityIDFromBIN(rblUpload.Items[cntFiles].Value.Substring(0, 6));
                financialID = getValues.findFinIDFromBIN(rblUpload.Items[cntFiles].Value.Substring(0, 6));
                db.SqlCmd.CommandText = "SELECT FNAME FROM RECON_EXTRACTINFO WHERE FIN_ID='" + financialID + "' AND ENTITY_ID='" + entityID + "' AND EXTRACTDATE='" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'";
                //OracleCommand cmdExtractInfo = new OracleCommand("SELECT FNAME FROM RECON_EXTRACTINFO WHERE FIN_ID='" + financialID + "' AND ENTITY_ID='" + entityID + "' AND EXTRACTDATE='" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'", recon.conn);
                SqlDataReader drExtractInfo = db.SqlCmd.ExecuteReader();
                while (drExtractInfo.Read())
                {
                    //OracleCommand cmdUploadInfo = new OracleCommand("SELECT COUNT(*) FROM RECON_UPLOADINFO WHERE FIN_ID='" + financialID + "' AND ENTITY_ID='" + entityID + "' AND FNAME ='" + drExtractInfo["FNAME"].ToString() + "' AND UPLOADDATE='" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'", recon.conn);
                    db.SqlCmd.CommandText = "SELECT COUNT(*) FROM RECON_UPLOADINFO WHERE FIN_ID='" + financialID + "' AND ENTITY_ID='" + entityID + "' AND FNAME ='" + drExtractInfo["FNAME"].ToString() + "' AND UPLOADDATE='" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'";
                    cntUploadInfo = Convert.ToInt32(db.SqlCmd.ExecuteReader());
                    //cmdUploadInfo.Dispose();
                    if (cntUploadInfo == 0)
                    {
                        //OracleCommand cmdExtractDeleteInfo = new OracleCommand("DELETE FROM RECON_EXTRACTINFO WHERE FIN_ID='" + financialID + "' AND  ENTITY_ID= '" + entityID + "' AND FNAME='" + drExtractInfo["FNAME"].ToString() + "' AND EXTRACTDATE='" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'", recon.conn);
                        db.SqlCmd.CommandText = "DELETE FROM RECON_EXTRACTINFO WHERE FIN_ID='" + financialID + "' AND  ENTITY_ID= '" + entityID + "' AND FNAME='" + drExtractInfo["FNAME"].ToString() + "' AND EXTRACTDATE='" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'";
                        //cmdExtractDeleteInfo.ExecuteNonQuery();
                        db.SqlCmd.ExecuteNonQuery();
                        //cmdExtractDeleteInfo.Dispose();
                        extractUpload.copyFiles(drExtractInfo["FNAME"].ToString(), Request.PhysicalApplicationPath + "DisputeFileUpload\\ProcessedFiles\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy"), Request.PhysicalApplicationPath + "DisputeFileUpload\\Files\\");
                        if (File.Exists(HttpContext.Current.Request.PhysicalApplicationPath + "DisputeFileUpload\\Files\\" + drExtractInfo["FNAME"].ToString()))
                        {
                            File.Delete(HttpContext.Current.Request.PhysicalApplicationPath + "DisputeFileUpload\\Files\\" + drExtractInfo["FNAME"].ToString());
                        }
                    }
                    rblUpload.Items.RemoveAt(cntFiles);
                }
                drExtractInfo.Dispose();
                //cmdExtractInfo.Dispose();
            }
            //RECON Connection Close
            db.SqlConnectionClose();
            populateDisputeUploadFiles(HttpContext.Current.Request.PhysicalApplicationPath + "Extraction\\Files");
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            try
            {
                //RECON Connection OPEN
                db.SqlConnectionOpen();
                db.SqlTransaction();

                //if (rblUpload.SelectedIndex == 0) ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Selected File(s) is for Extraction');", true);
                string entityID = "";
                string financialID = "";
                string getFileRecord = "";
                string updFileName = "";
                string[] fileRecord;
                //string sqlQuery = "";
                int uploadRecordCnt = 0;
                int uploadCnt = 0; int rejectUploadCnt = 0; int successUploadCnt = 0;
                string Ent_Name = string.Empty ;
                string extracResult = "";
                string filePath = "";
                string rejectfilePath = "";
                string processedPath = "";
                string File_Extn = "";

                financialID = Session["FinID"].ToString();
                for (int cntFiles = 0; cntFiles < rblUpload.Items.Count; cntFiles++)
                {
                    if (rblUpload.Items[cntFiles].Selected == false)
                    {
                        continue;
                    }
                    updFileName = rblUpload.Items[cntFiles].Text;
                    entityID = rblUpload.Items[cntFiles].Value;

                    if (financialID == "")
                    { return; }
                    if (entityID == "")
                    { return; }

                    //DB.Query = "SELECT ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + financialID + "' AND ENTITY_ID='" + entityID + "'";
                    //Ent_Name = (string)DB.ExecuteScalarFn();

                    //==================================
                    //Get FileExtn Name
                    db.SqlCmd.CommandText = "SELECT FILENAME_FLAG FROM RECON_UPLOAD_CONFIG WHERE FIN_ID='" + financialID + "' AND ENTITY_ID='" + entityID + "'";
                    File_Extn = (string)db.SqlCmd.ExecuteScalar();

                    db.SqlCmd.CommandText = "SELECT TOTAL_REC_COUNT FROM RECON_UPLOADINFO WHERE FIN_ID='" + financialID + "' AND ENTITY_ID='" + entityID + "' AND FNAME='" + rblUpload.Items[cntFiles].Text + "'";
                    SqlDataReader drUploadCheck = db.SqlCmd.ExecuteReader();
                    while (drUploadCheck.Read())
                    { return; }
                    drUploadCheck.Dispose();
                    drUploadCheck.Dispose();

                    filePath = HttpContext.Current.Request.PhysicalApplicationPath + "DisputeFileUpload\\Files\\";
                    rejectfilePath = HttpContext.Current.Request.PhysicalApplicationPath + "DisputeFileUpload\\RejectedFiles\\";
                    processedPath = HttpContext.Current.Request.PhysicalApplicationPath + "DisputeFileUpload\\ProcessedFiles\\";

                    getFileRecord = extractUpload.readFile(filePath + rblUpload.Items[cntFiles].Text);
                    fileRecord = getFileRecord.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    uploadRecordCnt = fileRecord.Length;
                    db.SqlConnectionClose();
                    db.SqlCmd.CommandText = "INSERT INTO RECON_UPLOADINFO (FIN_ID,ENTITY_ID,FNAME,UPLOADDATE,STATUS,TOTAL_REC_COUNT,UPLOAD_REC_COUNT,REJECT_REC_COUNT) VALUES ('" + financialID + "','" + entityID + "', '" + rblUpload.Items[cntFiles].Text + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "', 'PARTIAL'," + uploadRecordCnt + ",'0','0')";
                    db.SqlCmd.ExecuteNonQuery();

                    //if (updFileName.ToUpper().Contains("CHBKSTATUS"))
                    //{
                    //    extracResult = Upload.DisputeStatusUpload(HttpContext.Current.Request.PhysicalApplicationPath + "DisputeFileUpload\\Files\\", updFileName, financialID, entityID, Session["UploadID"].ToString());
                    //}
                    if (updFileName.ToUpper().Contains("CRADJ"))
                    {
                        extracResult = Upload.DisputeCreditUpload(HttpContext.Current.Request.PhysicalApplicationPath + "DisputeFileUpload\\Files\\", updFileName, financialID, entityID, Session["UploadID"].ToString());
                    }
                    else if (updFileName.ToUpper().Contains("DRADJ"))
                    {
                        extracResult = Upload.DisputeDebitUpload(HttpContext.Current.Request.PhysicalApplicationPath + "DisputeFileUpload\\Files\\", updFileName, financialID, entityID, Session["UploadID"].ToString());
                    }
                    else if (updFileName.ToUpper().Contains("CHBKONUS"))
                    {
                        extracResult = Upload.DisputeChargebackONUSUpload(HttpContext.Current.Request.PhysicalApplicationPath + "DisputeFileUpload\\Files\\", updFileName, financialID, entityID, Session["UploadID"].ToString());
                    }
                    else if (updFileName.ToUpper().Contains("CHBKBYUS"))
                    {
                        extracResult = Upload.DisputeChargebackBYUSUpload(HttpContext.Current.Request.PhysicalApplicationPath + "DisputeFileUpload\\Files\\", updFileName, financialID, entityID, Session["UploadID"].ToString());
                    }

                    //extracResult = Upload.DisputeCreditUpload(filePath, updFileName, financialID, entityID, Session["UploadID"].ToString());
                    //extracResult = Upload.DisputeDebitUpload(filePath, updFileName, financialID, entityID, Session["UploadID"].ToString());
                    //extracResult = Upload.DisputeChargebackONUSUpload(filePath, updFileName, financialID, entityID, Session["UploadID"].ToString());
                    //extracResult = Upload.DisputeChargebackBYUSUpload(filePath, updFileName, financialID, entityID, Session["UploadID"].ToString());
                    //extracResult = Upload.DisputeStatusUpload(filePath, updFileName, financialID, entityID, Session["UploadID"].ToString());

                    if (extracResult != "TRUE")
                    {
                        db.SqlCmd.CommandText = "DELETE FROM RECON_UPLOADINFO WHERE FIN_ID='" + financialID + "' AND  ENTITY_ID= '" + entityID + "' AND FNAME='" + rblUpload.Items[cntFiles].Text + "' AND UPLOADDATE='" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'";
                        db.SqlConnectionClose();
                        extractUpload.copyFiles(rblUpload.Items[cntFiles].Value, filePath + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy"), filePath);
                        if (File.Exists(filePath + rblUpload.Items[cntFiles].Text) == true)
                        {
                            File.Delete(filePath + rblUpload.Items[cntFiles].Text);
                        }
                    }
                    //else if (ddl.SelectedItem.ToString() == "Approve")
                    //    {
                    //        Status = "1";
                    //    }
                    //    if (ddl.SelectedItem.ToString() == "Reject")
                    //    {
                    //        Status = "2";
                    //    }
                    //    if (ddl.SelectedItem.ToString() == "Pending")
                    //    {
                    //        Status = "0";
                    //    }
                    //    if (Status != "0")
                    //    {
                    //        UpdateQuery = "UPDATE " + Session["DisputeStatusTable"] + " SET DISPUTE_STATUS='" + Status + "',DATE_OF_UPDATE='" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "',SETTLEMENT_DATE='" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "' where DISPUTE_ID='" + txtSearchChargebackID.Text + "'";
                    //        objBusiness.Query = UpdateQuery;
                    //         success = objBusiness.ExecuteNonQueryFn();
                    //    }
                    else
                    {
                        getFileRecord = extractUpload.readFile(rejectfilePath + rblUpload.Items[cntFiles].Text);
                        fileRecord = getFileRecord.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                        rejectUploadCnt = fileRecord.Length;
                        db.SqlCmd.CommandText = "SELECT TOTAL_REC_COUNT FROM RECON_UPLOADINFO WHERE FIN_ID='" + financialID + "' AND ENTITY_ID='" + entityID + "' AND FNAME='" + rblUpload.Items[cntFiles].Text + "'";

                        SqlDataReader drExtractCnt = db.SqlCmd.ExecuteReader();
                        drExtractCnt.Read();

                        if (drExtractCnt["TOTAL_REC_COUNT"].ToString() != "")
                        { uploadCnt = Convert.ToInt32(drExtractCnt["TOTAL_REC_COUNT"].ToString()); }
                        drExtractCnt.Dispose();
                        successUploadCnt = uploadCnt - rejectUploadCnt;
                        db.SqlCmd.CommandText = "UPDATE RECON_UPLOADINFO SET STATUS='COMPLETE', TOTAL_REC_COUNT = '" + uploadCnt + "', UPLOAD_REC_COUNT='" + successUploadCnt + "', REJECT_REC_COUNT='" + rejectUploadCnt + "' WHERE FIN_ID='" + financialID + "' AND ENTITY_ID = '" + entityID + "' AND FNAME ='" + rblUpload.Items[cntFiles].Text + "' AND UPLOADDATE = '" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'";
                        db.SqlCmd.ExecuteNonQuery();
                        extractUpload.copyFiles(rblUpload.Items[cntFiles].Text, filePath, processedPath + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy"));
                        grdDisputeBulkUpload.DataBind();
                        grdDisputeBulkUpload.Visible = true;
                        rblUpload.Items.Clear();
                    }
                    return;
                }
                db.SqlTxnCommit();
            }
            catch (Exception ex)
            {
                db.SqlTxnRollback();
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

    }
}