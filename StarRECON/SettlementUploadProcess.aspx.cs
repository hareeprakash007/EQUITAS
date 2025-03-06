using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Linq;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;
using ReconDAL;
using System.Xml;
using System.IO;
using System.Text;
using System.Net;
using Recon_Common;
using System.Web.UI.HtmlControls;
using System.Collections;
using Settlement;

namespace StarRecon
{
    public partial class SettlementUploadProcess : System.Web.UI.Page
    {
        //private string ScreenName = "Settlement Upload Process Page";
        BL_Config_SettlementUploadProcess ObjSettUpl = new BL_Config_SettlementUploadProcess();
        string Msg = string.Empty;
        public int exist_cnt = 0;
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
                ObjSettUpl.Write("SettlementUploadProcess:- Open Recon connection", Session["LogFileName"].ToString());
                ObjSettUpl.GridPopulation(grdRejectReason, HttpContext.Current.Session["FinID"].ToString());
                ObjSettUpl.Write("SettlementUploadProcess:- Grid Population in Settlement Upload Process", Session["LogFileName"].ToString());
                
                if (!IsPostBack)
                {
                    createDirectory(new string[] { "Files", "ProcessedFiles", "RejectedFiles" }, "Files\\SettlementFileUpload");
                    createDirectory(new string[] { Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") }, "Files\\SettlementFileUpload\\RejectedFiles");
                    createDirectory(new string[] { Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") }, "Files\\SettlementFileUpload\\ProcessedFiles");
                    populateFiles(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\SettlementFileUpload\\Files");
                    //populateFiles(HttpContext.Current.Request.PhysicalApplicationPath + "SettlementFileUpload\\Files");

                    //if(Request.QueryString["MenuID"].ToString() == "67")
                    ////if (Session["MenuID"].ToString() == "67")
                    //{
                    //    createDirectory(new string[] { "Files", "ProcessedFiles", "RejectedFiles" }, "SettlementFileUpload");
                    //    createDirectory(new string[] { Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") }, "SettlementFileUpload\\RejectedFiles");
                    //    createDirectory(new string[] { Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") }, "SettlementFileUpload\\ProcessedFiles");
                    //    populateFiles(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\SettlementFileUpload\\Files");
                    //}
                    ////else if (Session["MenuID"].ToString() == "80")
                    //else if (Request.QueryString["MenuID"].ToString() == "80")
                    //{
                    //    createDirectory(new string[] { "Files", "ProcessedFiles", "RejectedFiles" }, "CashUpload");
                    //    createDirectory(new string[] { Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") }, "CashUpload\\RejectedFiles");
                    //    createDirectory(new string[] { Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy") }, "CashUpload\\ProcessedFiles");
                    //    populateFiles(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\CashUpload\\Files");
                    //}
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjSettUpl.Write("SettlementUploadProcess -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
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
        protected void grdRejectReason_SelectedIndexChanged(object sender, EventArgs e)
        {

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
        private void populateFiles(string filePath)
        {
            string[] ArrFileName = new string[50];
            string[] ArrEntityName = new string[50];
            string[] ArrUploadID = new string[50];

            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDataReader odr = ObjSettUpl.Oracle_SettlementUploadProcesspopulateFiles(HttpContext.Current.Session["FinID"].ToString());
                    //db.SqlCmd.CommandText = "SELECT DISTINCT(ENTITY_ID),FILENAME_FLAG,UPLOAD_ID FROM RECON_UPLOAD_CONFIG WHERE FIN_ID='" + Session["FinID"].ToString() + "' ";
                    //activityLog.Write("SettleUpload:- on Executing(SQL): " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                    //SqlDataReader odr = db.SqlCmd.ExecuteReader();
                    int i = 0;
                    while (odr.Read())
                    {
                        ArrFileName[i] = odr["FILENAME_FLAG"].ToString();
                        ArrEntityName[i] = odr[0].ToString();
                        ArrUploadID[i] = odr["UPLOAD_ID"].ToString();
                        i++;
                    }
                    odr.Dispose();
                    odr.Close();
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
                else
                {
                    SqlDataReader odr = ObjSettUpl.SettlementUploadProcesspopulateFiles(HttpContext.Current.Session["FinID"].ToString());
                    //db.SqlCmd.CommandText = "SELECT DISTINCT(ENTITY_ID),FILENAME_FLAG,UPLOAD_ID FROM RECON_UPLOAD_CONFIG WHERE FIN_ID='" + Session["FinID"].ToString() + "' ";
                    //activityLog.Write("SettleUpload:- on Executing(SQL): " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                    //SqlDataReader odr = db.SqlCmd.ExecuteReader();
                    int i = 0;
                    while (odr.Read())
                    {
                        ArrFileName[i] = odr["FILENAME_FLAG"].ToString();
                        ArrEntityName[i] = odr[0].ToString();
                        ArrUploadID[i] = odr["UPLOAD_ID"].ToString();
                        i++;
                    }
                    odr.Dispose();
                    odr.Close();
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
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjSettUpl.Write("SettlementUploadProcess:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            string entityID = "";
            string financialID = "";
            string getFileRecord = "";
            string updFileName = "";
            string[] fileRecord;
            int uploadRecordCnt = 0;
            int uploadCnt = 0; int rejectUploadCnt = 0; int successUploadCnt = 0;
            string Ent_Name = "";
            string extracResult = "";
            string filePath = "";
            string rejectfilePath = "";
            string processedPath = "";

            try
            {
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
                    //db.SqlCmd.CommandText = "SELECT ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + financialID + "' AND ENTITY_ID='" + entityID + "'";
                    //activityLog.Write("SettleUpload:- on Executing(SQL): " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                    //Ent_Name = (string)db.SqlCmd.ExecuteScalar();

                    if ((HttpContext.Current.Session["General_DB"]).ToString() == "1")
                    {
                        OracleDataReader drUploadCheck = ObjSettUpl.Oracle_SettlementUploadProcessButtonUpload(HttpContext.Current.Session["FinID"].ToString(), entityID, rblUpload.Items[cntFiles].Text);
                        while (drUploadCheck.Read())
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Settlement Account File already processed...!');", true);
                            return;
                            
                        }
                        drUploadCheck.Dispose();
                        drUploadCheck.Dispose();
                    }
                    else
                    {
                        SqlDataReader drUploadCheck = ObjSettUpl.SettlementUploadProcessButtonUpload(HttpContext.Current.Session["FinID"].ToString(), entityID, rblUpload.Items[cntFiles].Text);
                        while (drUploadCheck.Read())
                        {
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Settlement Account File already processed...!');", true);
                            return;
                            
                        }
                        drUploadCheck.Dispose();
                        drUploadCheck.Dispose();
                    }

                    //======================================================================
                    //Kindly check below "67" and "80"
                    //======================================================================
                    filePath = HttpContext.Current.Request.PhysicalApplicationPath + "Files\\SettlementFileUpload\\Files\\";
                    rejectfilePath = HttpContext.Current.Request.PhysicalApplicationPath + "Files\\SettlementFileUpload\\RejectedFiles\\";
                    processedPath = HttpContext.Current.Request.PhysicalApplicationPath + "Files\\SettlementFileUpload\\ProcessedFiles\\";


                    //if (Session["MenuID"].ToString() == "80")
                    //{
                    //    filePath = HttpContext.Current.Request.PhysicalApplicationPath + "Files\\CashUpload\\Files\\";
                    //    rejectfilePath = HttpContext.Current.Request.PhysicalApplicationPath + "Files\\CashUpload\\RejectedFiles\\";
                    //    processedPath = HttpContext.Current.Request.PhysicalApplicationPath + "Files\\CashUpload\\ProcessedFiles\\";
                    //}
                    //else
                    //{
                    //    filePath = HttpContext.Current.Request.PhysicalApplicationPath + "Files\\SettlementFileUpload\\Files\\";
                    //    rejectfilePath = HttpContext.Current.Request.PhysicalApplicationPath + "Files\\SettlementFileUpload\\RejectedFiles\\";
                    //    processedPath = HttpContext.Current.Request.PhysicalApplicationPath + "Files\\SettlementFileUpload\\ProcessedFiles\\";
                    //}
                    getFileRecord = ObjSettUpl.readFile(filePath + rblUpload.Items[cntFiles].Text);
                    fileRecord = getFileRecord.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    uploadRecordCnt = fileRecord.Length;
                   
                    ObjSettUpl.SettlementUploadProcessUpdateCount_Insert(HttpContext.Current.Session["FinID"].ToString(), entityID, rblUpload.Items[cntFiles].Text, uploadRecordCnt);

                    if (Ent_Name == "CASH TREE")
                    {
                        //extracResult = Upload.CashTreeSettlementUpload(filePath, updFileName, financialID, entityID);
                    }
                    if (Ent_Name == "VISASTLN")
                    {
                        //string Ct = Upload.VisaSettlementUpload(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\SettlementFileUpload\\Files\\", updFileName, financialID, entityID);
                    }

                    //======================================================================
                    //Kindly check below "67" and "80"
                    //======================================================================
                    else
                    {
                        extracResult = settlementFileUpload(filePath, financialID, entityID, updFileName);
                    }
                    //else if (Session["MenuID"].ToString() == "80")
                    //{
                    //    extracResult = ATMCashUpload(filePath, updFileName, financialID, entityID, Session["UploadID"].ToString());
                    //}
                    //else
                    //{
                    //    extracResult = settlementFileUpload(filePath, financialID, entityID, updFileName);
                    //}

                    if (extracResult != "TRUE")
                    {
                        ObjSettUpl.SettlementUploadProcessUpdateCount_Delete(HttpContext.Current.Session["FinID"].ToString(), entityID, rblUpload.Items[cntFiles].Text);
                        ObjSettUpl.copyFiles(rblUpload.Items[cntFiles].Value, filePath + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy"), filePath);
                        if (File.Exists(filePath + rblUpload.Items[cntFiles].Text) == true)
                        {
                            File.Delete(filePath + rblUpload.Items[cntFiles].Text);
                        }
                    }
                    else
                    {
                        getFileRecord = ObjSettUpl.readFile(rejectfilePath + rblUpload.Items[cntFiles].Text);
                        fileRecord = getFileRecord.Split(new char[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                        rejectUploadCnt = fileRecord.Length;

                        if ((HttpContext.Current.Session["General_DB"]).ToString() == "1")
                        {
                            OracleDataReader drExtractCnt = ObjSettUpl.Oracle_SettlementUploadProcessButtonUpload_TotalRecordCount(HttpContext.Current.Session["FinID"].ToString(), entityID, rblUpload.Items[cntFiles].Text);
                            drExtractCnt.Read();
                            if (drExtractCnt["TOTAL_REC_COUNT"].ToString() != "")
                            {
                                uploadCnt = Convert.ToInt32(drExtractCnt["TOTAL_REC_COUNT"].ToString());
                            }
                            drExtractCnt.Dispose();
                        }
                        else
                        {
                            SqlDataReader drExtractCnt = ObjSettUpl.SettlementUploadProcessButtonUpload_TotalRecordCount(HttpContext.Current.Session["FinID"].ToString(), entityID, rblUpload.Items[cntFiles].Text);
                            drExtractCnt.Read();
                            if (drExtractCnt["TOTAL_REC_COUNT"].ToString() != "")
                            {
                                uploadCnt = Convert.ToInt32(drExtractCnt["TOTAL_REC_COUNT"].ToString());
                            }
                            drExtractCnt.Dispose();
                        }
                        successUploadCnt = uploadCnt - rejectUploadCnt;

                        ObjSettUpl.SettlementUploadProcessUpdateCount(uploadCnt, successUploadCnt, rejectUploadCnt, HttpContext.Current.Session["FinID"].ToString(), entityID, rblUpload.Items[cntFiles].Text);
                        ObjSettUpl.copyFiles(rblUpload.Items[cntFiles].Text, filePath, processedPath + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy"));

                        ObjSettUpl.GridPopulation1(grdRejectReason);
                        grdRejectReason.Visible = true;
                        rblUpload.Items.Clear();
                    }
                }
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Settlement Upload Process Completed...!');", true);
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjSettUpl.Write("SettlementUploadProcess:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        public string VisaSettlementUpload(string ApplicationPath, string FileName, string FinID, string EntID)
        {
            FileInfo File_Info = new FileInfo(ApplicationPath + FileName);
            StreamReader SRead = new StreamReader(File_Info.FullName);
            string[] SplitFilename = File_Info.Name.Trim().Split('.');
            string SReadFileName = SplitFilename[0].ToString().Trim();
            string readLine = "";
            string str = "";
            string Fin_Name = "";
            bool Settle_Start = false;
            bool Domestic_Start = false;
            bool International_Start = false;
            bool DomIn_Tot = false;
            bool Interchange_Value = false;
            bool Reimbursement_Fees = false;
            bool Visa_Charges = false;
            int Txn_Type = 0;
            string Txn_Desc = "", Get_FileDate = "", Settle_Date = string.Empty  , Sett_Date = "";
            string sql_Query = "", selectQuery = "";
            string txn_cnt = "", debit_amt = "", credit_amt = "";
            

            //TO GET THE SETTLEMENT DATE FROM THE FILE
            if (SReadFileName.Length >= 8)
            {
                Get_FileDate = SReadFileName.Substring(SReadFileName.Length - 8, 8);
                Sett_Date = EJDateConversion("ddmmyyyy", Get_FileDate, "dd-MMM-yy");
            }

            if ((HttpContext.Current.Session["General_DB"]).ToString() == "1")
            {
                OracleDataReader drFinName = ObjSettUpl.Oracle_ATMCashUploadReader(HttpContext.Current.Session["FinID"].ToString());
                if (drFinName.Read())
                {
                    Fin_Name = drFinName["FIN_DESC"].ToString().Trim();
                }
                drFinName.Dispose();
            }
            else
            {
                SqlDataReader drFinName = ObjSettUpl.ATMCashUploadReader(HttpContext.Current.Session["FinID"].ToString());
                if (drFinName.Read())
                {
                    Fin_Name = drFinName["FIN_DESC"].ToString().Trim();
                }
                drFinName.Dispose();
            }
            try
            {
                while (!SRead.EndOfStream)
                {
                    readLine = SRead.ReadLine();
                    if ((readLine.Trim() != "") && (readLine.Trim().Substring(1, 1) != ","))
                    {
                        if (readLine.Contains("FUNDS TRANSFER AMOUNT"))
                        {
                            Settle_Start = true;
                        }
                        if (readLine.Contains("INDIA AREA NET SERVICE"))
                        {
                            Domestic_Start = true;
                            International_Start = false;
                            Txn_Type = 1;
                            DomIn_Tot = false;
                        }
                        if (readLine.Contains("INTERNATIONAL SETTLEMENT SERVICE"))
                        {
                            Domestic_Start = false;
                            International_Start = true;
                            Txn_Type = 2;
                            DomIn_Tot = false;
                        }
                        //FOR DOMESTIC
                        if ((Settle_Start == true) && (Domestic_Start == true))
                        {
                            if (readLine.Contains("INTERCHANGE VALUE"))
                            {
                                Interchange_Value = true;
                                Reimbursement_Fees = false;
                                Visa_Charges = false;
                                DomIn_Tot = false;
                            }
                            if (readLine.Contains("REIMBURSEMENT FEES"))
                            {
                                Interchange_Value = false;
                                Reimbursement_Fees = true;
                                Visa_Charges = false;
                                DomIn_Tot = false;
                            }
                            if (readLine.Contains("VISA CHARGES"))
                            {
                                Interchange_Value = false;
                                Reimbursement_Fees = false;
                                Visa_Charges = true;
                                DomIn_Tot = false;
                            }
                            if (readLine.Contains("TOTAL,"))
                            {
                                Interchange_Value = false;
                                Reimbursement_Fees = false;
                                Visa_Charges = false;
                                DomIn_Tot = true;
                            }
                            if (readLine.Contains("NET SETTLEMENT AMOUNT"))
                            {
                                Interchange_Value = false;
                                Reimbursement_Fees = false;
                                Visa_Charges = false;
                                DomIn_Tot = false;
                                Settle_Start = false;
                                Domestic_Start = false;
                            }
                        }
                        //FOR INTERNATIONAL
                        if ((Settle_Start == true) && (International_Start == true))
                        {
                            if (readLine.Contains("INTERCHANGE VALUE"))
                            {
                                Interchange_Value = true;
                                Reimbursement_Fees = false;
                                Visa_Charges = false;
                                DomIn_Tot = false;
                            }
                            if (readLine.Contains("REIMBURSEMENT FEES"))
                            {
                                Interchange_Value = false;
                                Reimbursement_Fees = true;
                                Visa_Charges = false;
                                DomIn_Tot = false;
                            }
                            if (readLine.Contains("VISA CHARGES"))
                            {
                                Interchange_Value = false;
                                Reimbursement_Fees = false;
                                Visa_Charges = true;
                                DomIn_Tot = false;
                            }
                            if (readLine.Contains("TOTAL,"))
                            {
                                Interchange_Value = false;
                                Reimbursement_Fees = false;
                                Visa_Charges = false;
                                DomIn_Tot = true;
                            }
                            if (readLine.Contains("NET SETTLEMENT AMOUNT"))
                            {
                                Interchange_Value = false;
                                Reimbursement_Fees = false;
                                Visa_Charges = false;
                                DomIn_Tot = false;
                                Settle_Start = false;
                                International_Start = false;
                            }
                        }
                        Txn_Desc = "";
                        if (Interchange_Value == true)
                        {
                            if (readLine.Contains("TOTAL ACQUIRER"))
                            {
                                //INTERCHANGE VALUE-TOTAL ACQUIRER
                                Txn_Desc = "InterChange Value - Total Acquirer";
                            }
                            if (readLine.Contains("TOTAL ISSUER"))
                            {
                                Txn_Desc = "InterChange Value - Total Issuer";
                                str = readLine;
                                string[] inter_value = str.Split(new char[] { ',' });
                                //INSERTING TXN_COUNT,CREDIT AND DEBIT VALUES IN DATABASE
                                txn_cnt = "";
                                debit_amt = "";
                                credit_amt = "";

                                txn_cnt = inter_value[1].ToString().Trim();
                                if (txn_cnt == "")
                                { txn_cnt = "0"; }

                                credit_amt = inter_value[2].ToString().Trim();
                                if (credit_amt.Trim() == "")
                                { credit_amt = "0.00"; }

                                debit_amt = inter_value[3].ToString().Trim();
                                if (debit_amt.Trim() == "")
                                { debit_amt = "0.00"; }

                                //INTERCHANGE VALUE-TOTAL ISSUER
                                sql_Query = "";
                                selectQuery = "";
                                selectQuery = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE FIN_ID = '" + FinID + "' AND ENTITY_ID = '" + EntID + "' AND SETTLE_DATE = '" + Sett_Date + "' AND UPPER(DESCRIPTION) = UPPER('" + Txn_Desc.Trim() + "') AND TYPE = '" + Txn_Type + "'";
                                sql_Query = "insert into recon_manual_settlestmnt values('" + FinID + "','" + EntID + "', '" + Sett_Date + "','" + Txn_Desc.Trim() + "','" + txn_cnt.Trim() + "','" + debit_amt.Trim() + "','0','" + Txn_Type + "','N','0','','','','')";
                                //SettleFmtVals(sql_Query, selectQuery);
                                //ObjSettUpl.VisaSettlementUpload(Sett_Date, Txn_Desc.Trim(), FinID, EntID, txn_cnt.Trim(), debit_amt.Trim(), Txn_Type);

                                //CHARGEBACK ON-US
                                sql_Query = "";
                                selectQuery = "";
                                Txn_Desc = "Chargeback On-Us";
                                selectQuery = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE FIN_ID = '" + FinID + "' AND ENTITY_ID = '" + EntID + "' AND SETTLE_DATE = '" + Sett_Date + "' AND UPPER(DESCRIPTION) = UPPER('" + Txn_Desc.Trim() + "') AND TYPE = '" + Txn_Type + "'";
                                sql_Query = "insert into recon_manual_settlestmnt values('" + FinID + "','" + EntID + "', '" + Sett_Date + "','" + Txn_Desc.Trim() + "','" + txn_cnt.Trim() + "','0','" + credit_amt.Trim() + "','" + Txn_Type + "','N','0','','','','')";
                                //SettleFmtVals(sql_Query, selectQuery);
                            }
                            //INTERCHANGE VALUE-TOTAL OTHER
                            if (readLine.Contains("TOTAL OTHER"))
                            {
                                Txn_Desc = "Interchange Value - Total Other";
                            }
                            //INTERCHANGE VALUE-TOTAL
                            if (readLine.Contains("TOTAL INTERCHANGE VALUE"))
                            {
                                Txn_Desc = "Interchange Value - Total";
                            }
                        }
                        if (Reimbursement_Fees == true)
                        {
                            //REIMBURSEMENT FEES-TOTAL ACQUIRER
                            if (readLine.Contains("TOTAL ACQUIRER"))
                            {
                                Txn_Desc = "Reimbursement Fees - Total Acquirer";
                            }
                            //REIMBURSEMENT FEES-TOTAL ISSUER
                            if (readLine.Contains("TOTAL ISSUER"))
                            {
                                Txn_Desc = "Reimbursement Fees - Total Issuer";
                            }
                            //REIMBURSEMENT FEES-TOTAL OTHER
                            if (readLine.Contains("TOTAL OTHER"))
                            {
                                Txn_Desc = "Reimbursement Fees - Total Other";
                            }
                            //REIMBURSEMENT FEES-TOTAL
                            if (readLine.Contains("TOTAL REIMBURSEMENT FEES"))
                            {
                                Txn_Desc = "Reimbursement Fees - Total";
                            }
                        }
                        if (Visa_Charges == true)
                        {
                            //VISA CHARGES-TOTAL ACQUIRER
                            if (readLine.Contains("TOTAL ACQUIRER"))
                            {
                                Txn_Desc = "Visa_charges - Total Acquirer";
                            }
                            //VISA CHARGES-TOTAL ISSUER
                            if (readLine.Contains("TOTAL ISSUER"))
                            {
                                Txn_Desc = "Visa_charges - Total Issuer";
                            }
                            //VISA CHARGES-TOTAL OTHER
                            if (readLine.Contains("TOTAL OTHER"))
                            {
                                Txn_Desc = "Visa_charges - Total Other";
                            }
                            //VISA CHARGES-TOTAL
                            if (readLine.Contains("TOTAL VISA CHARGES"))
                            {
                                Txn_Desc = "Visa_charges - Total";
                            }
                        }
                        if (DomIn_Tot == true)
                        {
                            //ACQUIRER WDL TRANSACTION AMOUNT
                            if (readLine.Contains("TOTAL ACQUIRER"))
                            {
                                Txn_Desc = "Acquirer WDL Transaction Amount";
                            }
                            //ISSUER WDL TRANSACTION AMOUNT
                            if (readLine.Contains("TOTAL ISSUER"))
                            {
                                Txn_Desc = "Issuer WDL Transaction Amount";
                            }
                        }
                        if ((Txn_Desc != "Interchange Value - Total Issuer") && (Txn_Desc != "Chargeback On-Us") && (Txn_Desc != ""))
                        {
                            str = readLine;
                            string[] inter_value = str.Split(new char[] { ',' });
                            //INSERTING TXN_COUNT,CREDIT AND DEBIT VALUES IN DATABASE
                            txn_cnt = "";
                            debit_amt = "";
                            credit_amt = "";

                            txn_cnt = inter_value[1].ToString().Trim();
                            if (txn_cnt == "")
                            { txn_cnt = "0"; }

                            credit_amt = inter_value[2].ToString().Trim();
                            if (credit_amt.Trim() == "")
                            { credit_amt = "0.00"; }

                            debit_amt = inter_value[3].ToString().Trim();
                            if (debit_amt.Trim() == "")
                            { debit_amt = "0.00"; }

                            sql_Query = "";
                            selectQuery = "";
                            selectQuery = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE FIN_ID = '" + FinID + "' AND ENTITY_ID = '" + EntID + "' AND SETTLE_DATE = '" + Sett_Date + "' AND UPPER(DESCRIPTION) = UPPER('" + Txn_Desc.Trim() + "') AND TYPE = '" + Txn_Type + "'";
                            sql_Query = "insert into recon_manual_settlestmnt values('" + FinID + "','" + EntID + "', '" + Sett_Date + "','" + Txn_Desc.Trim() + "','" + txn_cnt.Trim() + "','" + debit_amt.Trim() + "','" + credit_amt.Trim() + "','" + Txn_Type + "','N','0','','','','')";
                            //SettleFmtVals(sql_Query, selectQuery);
                        }
                    }
                }
                if (exist_cnt > 0)
                {
                    return "File Not Uploaded";
                }
                else
                {
                    return "FileUploaded";
                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
                return "Exception in Upload";
            }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        public string ATMCashUpload(string AppPath, string FileName, string FinID, string EntityID, string UploadID)
        {
            FileInfo FileInfo = new FileInfo(AppPath + FileName);
            StreamReader SRead = new StreamReader(FileInfo.FullName);

            string msgField = "";
            string tblField = "";
            string fldTyp = "";
            string fileREQ = "";
            string delimeter = "";
            string tblName = "";
            string readLine = "";
            string insrtLine = "";
            string requiedfld = "";

            string[] msgFieldSplit;
            string[] tblFieldSplit;
            string[] fileREQSplit;
            string[] readLineSplit;
            string[] fldTypSplit;

            Int32 loopCount;

            try
            {
                if ((HttpContext.Current.Session["General_DB"]).ToString() == "1")
                {
                    OracleDataReader drTblFldMap = ObjSettUpl.Oracle_ATMCashUpload(FinID, EntityID, UploadID);
                    while (drTblFldMap.Read())
                    {
                        msgField = drTblFldMap["FILE_FIELDS"].ToString();
                        tblName = drTblFldMap["UPLD_TBL_NAME"].ToString();
                        tblField = drTblFldMap["UPLD_TBL_FLD"].ToString();
                        delimeter = drTblFldMap["DELIMITER"].ToString();
                        fileREQ = drTblFldMap["FLD_REQ_FLAG"].ToString();
                        fldTyp = drTblFldMap["FLD_TYPE"].ToString();
                    }
                    drTblFldMap.Close();
                }
                else
                {
                    SqlDataReader drTblFldMap = ObjSettUpl.ATMCashUpload(FinID, EntityID, UploadID);
                    while (drTblFldMap.Read())
                    {
                        msgField = drTblFldMap["FILE_FIELDS"].ToString();
                        tblName = drTblFldMap["UPLD_TBL_NAME"].ToString();
                        tblField = drTblFldMap["UPLD_TBL_FLD"].ToString();
                        delimeter = drTblFldMap["DELIMITER"].ToString();
                        fileREQ = drTblFldMap["FLD_REQ_FLAG"].ToString();
                        fldTyp = drTblFldMap["FLD_TYPE"].ToString();
                    }
                    drTblFldMap.Close();
                }

                msgFieldSplit = msgField.Split(',');
                tblFieldSplit = tblField.Split(',');
                fileREQSplit = fileREQ.Split(',');
                fldTypSplit = fldTyp.Split(',');

                while (!SRead.EndOfStream)
                {
                    readLine = SRead.ReadLine();
                    readLineSplit = readLine.Split(Convert.ToChar(delimeter));
                    for (loopCount = 0; loopCount <= msgFieldSplit.GetUpperBound(0); loopCount++)
                    {
                        if (fileREQSplit[loopCount].ToString() == "Y")
                        {
                            if (fldTypSplit[loopCount].ToString() == "D")
                            { //insrtLine = insrtLine + ",'" + extractUpload.EJDateConversion("dd/mm/yyyy",readLineSplit[loopCount].ToString(),"dd-MMM-yyyy").ToString().Trim() + "'"; }
                                insrtLine = insrtLine + ",to_date('" + EJDateConversion("dd/mm/yyyy", readLineSplit[loopCount].ToString(), "dd-MMM-yyyy").ToString().Trim() + "','dd/MM/yyyy')";
                            }
                            else if (fldTypSplit[loopCount].ToString() == "N")
                            { insrtLine = insrtLine + "," + readLineSplit[loopCount].ToString(); }
                            else
                            { insrtLine = insrtLine + ",'" + readLineSplit[loopCount].ToString() + "'"; }
                            requiedfld = requiedfld.ToString().Trim() + "," + tblFieldSplit[loopCount].ToString();
                        }
                    }

                    insrtLine = ObjSettUpl.ATMCashUploadFnInsert(tblName, FileName, HttpContext.Current.Session["FinID"].ToString(), EntityID);
                    insrtLine = "";
                    requiedfld = "";
                }
                SRead.Close();
                return "TRUE";
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
                return "FALSE";
            }
        }
        public string settlementFileUpload(string AppPath, string FinID, string EntityID, string FileName)
        {
            XmlDocument XMLDom = new XmlDocument();
            string errMsg = string.Empty;
            Boolean ChkFlg = false;

            FileInfo FileInfo = new FileInfo(AppPath + FileName);
            StreamReader SRead = new StreamReader(FileInfo.FullName);
            XMLDom.Load(HttpContext.Current.Request.PhysicalApplicationPath + "XmlFiles\\XMLRecon.xml");
            string fileNMFlag = XMLDom.SelectSingleNode("Configuration/NFSSETTLEMENT/NFSFLAG").InnerText.ToString();
            string msgField = XMLDom.SelectSingleNode("Configuration/NFSSETTLEMENT/MSGFIELDNAME").InnerText.ToString();
            string tblField = XMLDom.SelectSingleNode("Configuration/NFSSETTLEMENT/TBLFIELDNAME").InnerText.ToString();
            string fileTyp = XMLDom.SelectSingleNode("Configuration/NFSSETTLEMENT/FIELDTYPE").InnerText.ToString();
            string fileREQ = XMLDom.SelectSingleNode("Configuration/NFSSETTLEMENT/FIELDREQUIRED").InnerText.ToString();
            string delimeter = XMLDom.SelectSingleNode("Configuration/NFSSETTLEMENT/DELIMITER").InnerText.ToString();
            string tblName = XMLDom.SelectSingleNode("Configuration/NFSSETTLEMENT/TABLE").InnerText.ToString();
            string readLine = "";
            string curLine = "";
            string updLine = "";
            string[] msgFieldSplit = msgField.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            string[] tblFieldSplit = tblField.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            string[] fileTypSplit = fileTyp.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            string[] fileREQSplit = fileREQ.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            string insertQuery = string.Empty;
            string updQuery = string.Empty;
            string settleDT = string.Empty;
            //string filename = new string[5];
            try
            {
                while (!SRead.EndOfStream)
                {
                    readLine = SRead.ReadLine();
                    readLine = readLine.Trim();
                    string[] readLineSplit = readLine.Split(',');
                    if (readLine.Trim() != ",,,")
                    {
                        if (readLine.Contains("Daily Settlement Statement"))
                        {
                            string name = FileName.ToString().Substring(7, 2) + "-";
                            name = name + FileName.ToString().Substring(9, 2) + "-";
                            name = name + FileName.ToString().Substring(11, 2);
                            DateTime dt = Convert.ToDateTime(name.ToString());
                            settleDT = dt.ToString().Trim().Substring(0, 9);
                            //settleDT = extractUpload.EJDateConversion("dd/mm/yyyy", settleDT.ToString(), "dd-MMM-yyyy");
                            settleDT = EJDateConversion("dd/mm/yyyy", settleDT.ToString(), "dd-MMM-yyyy");
                        }

                        if ((readLine.Contains("Acquirer")) || (readLine.Contains("Issuer")) || (readLine.Contains("Settlement Charges")) || (readLine.Contains("Issuer / Acquirer")) || (readLine.Contains("Settlement Amount")) || (readLine.Contains("Net Adjusted Amount")) || (readLine.Contains("Net Adjusted Fee")) || (readLine.Contains("Net Debit Adjustment")) || (readLine.Contains("Final Settlement Amount")) || (readLine.Contains("Total Chargeback Amount")) || (readLine.Contains("Total Credit Amount")) || (readLine.Contains("Total Debit Amount")) || (readLine.Contains("Total Representment Amount")) || (readLine.Contains("Adjustment Sub Total")) || (readLine.Contains("Net Adjusted Amount")))
                        {
                            for (int loopCount = 0; loopCount <= msgFieldSplit.GetUpperBound(0); loopCount++)
                            {
                                if (fileREQSplit[loopCount].ToString() == "Y")
                                {
                                    if (fileTypSplit[loopCount].ToString() == "C")
                                    {
                                        if (curLine == "")
                                        {
                                            curLine = "'" + readLineSplit[loopCount].ToString() + "'";
                                            updLine = tblFieldSplit[loopCount].ToString() + "='" + readLineSplit[loopCount].ToString() + "'";
                                        }
                                        else if (readLineSplit[loopCount].ToString() == "")
                                        {
                                            curLine = curLine + "," + "''";
                                            updLine = updLine + "," + tblFieldSplit[loopCount].ToString() + "=''";
                                        }
                                        else
                                        {
                                            curLine = curLine + "," + "'" + readLineSplit[loopCount].ToString() + "'";
                                            updLine = updLine + "," + tblFieldSplit[loopCount].ToString() + "='" + readLineSplit[loopCount].ToString() + "'";
                                        }
                                    }
                                    else
                                    {
                                        if (curLine == "")
                                        {
                                            curLine = readLineSplit[loopCount].ToString();
                                            updLine = tblFieldSplit[loopCount].ToString() + "=" + readLineSplit[loopCount].ToString() + "";
                                        }
                                        else if (readLineSplit[loopCount].ToString() == "")
                                        {
                                            curLine = curLine + "," + "0";
                                            updLine = updLine + "," + tblFieldSplit[loopCount].ToString() + "=0";
                                        }
                                        else
                                        {
                                            curLine = curLine + "," + readLineSplit[loopCount].ToString();
                                            updLine = updLine + "," + tblFieldSplit[loopCount].ToString() + "=" + readLineSplit[loopCount].ToString() + "";
                                        }
                                    }
                                }
                            }

                            if (curLine != "")
                            {
                                //insertQuery = "INSERT INTO " + tblName + "(FIN_ID,ENTITY_ID,SETTLE_DATE," + msgField + ",TYPE,AMT_CARRYFWD,BATCH_NO)  VALUES ( '" + FinID + "','" + EntityID + "','" + settleDT + "'," + curLine + ",1,'N',0)";
                                //updQuery = "UPDATE " + tblName + " SET " + updLine + " WHERE FIN_ID = '" + FinID + "' AND ENTITY_ID = '" + EntityID + "' AND SETTLE_DATE = '" + settleDT + "' AND DESCRIPTION = '" + readLineSplit[0].ToString() + "'";

                                //settlementFileUploadFnInsert
                                //settlementFileUploadFnUpdate
                                //SqlDataReader drCheckRecord = ObjSettUpl.settlementFileUploadFnReader(tblName, FinID, EntityID, settleDT, readLineSplit[0].ToString());
                                //if (drCheckRecord.Read() == true)
                                //{
                                //    ChkFlg = true;
                                //}
                                //else
                                //{
                                //    ChkFlg = false;
                                //}
                                //drCheckRecord.Dispose();
                                //drCheckRecord.Close();
                                if (ChkFlg)
                                {
                                    ObjSettUpl.settlementFileUploadFnUpdate(tblName, updLine, readLineSplit[0].ToString(), HttpContext.Current.Session["FinID"].ToString(), EntityID, settleDT);
                                }
                                else
                                {
                                    ObjSettUpl.settlementFileUploadFnInsert(tblName, msgField, curLine, HttpContext.Current.Session["FinID"].ToString(), EntityID, settleDT);
                                }
                                curLine = "";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //db.SqlTxnRollback();
                errMsg = ex.Message;
                return errMsg;
            }
            errMsg = "";
            if (errMsg == "")
                errMsg = "TRUE";
            return errMsg;
        }
        public string CashTreeSettlementUpload(string ApplicationPath, string FileName, string FinID, string EntID)
        {//Added By Karthick.B 
            FileInfo FileInfo = new FileInfo(ApplicationPath + FileName);
            StreamReader SRead = new StreamReader(FileInfo.FullName);
            string readLine = "";
            string str = "";
            string Fin_Name = "";
            bool flag = false;
            bool acqflag = false;
            int count = 0;

            DateTime Settle_Date = DateTime.Now;
            string settdate = "";
            int Acq_Bi_cnt = 0;
            int Acq_wdl_txn_cnt = 0;
            double Acq_wdl_txn_credit_amt = 0.0;
            double Acq_wdl_app_fee_amt = 0.0;
            int Iss_Bi_cnt = 0;
            double Iss_wdl_app_fee_amt = 0.0;
            int Iss_wdl_tran_cnt = 0;
            double Iss_wdl_tran_amt = 0.0;

            bool amtSettle = false;
            double amount_settlement = 0.0;
            double final_settlement = 0.0;
            double net_settlement = 0.0;
            //db.SqlConnectionOpen();
            //db.SqlTransaction();
            //db.SqlCmd.CommandText = "SELECT FIN_DESC FROM RECON_FINANCIAL WHERE FIN_ID='" + FinID + "'";
            //Fin_Name = (string)db.SqlCmd.ExecuteScalar();
            Fin_Name = (string)ObjSettUpl.CTSU_Fin(Fin_Name, HttpContext.Current.Session["FinID"].ToString());
            try
            {
                while (!SRead.EndOfStream)
                {
                    readLine = SRead.ReadLine();
                    if (readLine.Contains("REPORT DATE"))
                    {
                        str = readLine;
                        //Settle_Date=Convert.ToDateTime( Microsoft.VisualBasic.Strings.Format(str.Substring(11,8).ToString(),"dd-MMM-yy"));
                        Settle_Date = Convert.ToDateTime(str.Substring(11, 8)).Date;
                        settdate = Settle_Date.ToString("D");
                    }
                    if (readLine.Contains("CT-D04"))
                    {
                        flag = true;
                        count = 1;
                    }
                    if (flag == true && readLine.Contains("WITHDRAWAL"))
                    {
                        str = readLine;
                        string[] withdrawl = str.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        count = 2;
                        Acq_wdl_txn_cnt = Convert.ToInt32(withdrawl[1].Replace(",", ""));
                        Acq_wdl_txn_credit_amt = Convert.ToDouble(withdrawl[2].Replace(",", ""));
                        Iss_wdl_tran_cnt = Convert.ToInt32(withdrawl[3].Replace(",", ""));
                        Iss_wdl_tran_amt = Convert.ToDouble(withdrawl[4].Replace(",", ""));

                    }
                    if (flag == true && count == 2)
                    {
                        str = SRead.ReadLine();
                        if (str.Trim() == string.Empty)
                        {
                            str = SRead.ReadLine();
                        }
                        string[] balenq = str.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        count = 3;
                        Acq_Bi_cnt = Convert.ToInt32(balenq[4].Replace(",", ""));
                        Iss_Bi_cnt = Convert.ToInt32(balenq[2].Replace(",", ""));
                    }
                    if (readLine.Contains("CT -D03"))
                    {
                        amtSettle = true;
                    }
                    if (amtSettle == true && readLine.ToUpper().Contains(Fin_Name.ToUpper()))
                    {
                        str = readLine.ToUpper().Replace(Fin_Name.ToUpper(), " ");
                        string[] amtsettlement = str.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        amount_settlement = Convert.ToDouble(amtsettlement[2].Replace(",", ""));
                        amtSettle = false;
                    }
                    if (readLine.Contains("CT - D05"))
                    {
                        acqflag = true;
                    }
                    if (acqflag == true && readLine.ToUpper().Contains(Fin_Name.ToUpper()))
                    {
                        str = readLine.ToUpper().Replace(Fin_Name.ToUpper(), " ");
                        string[] Acq = str.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        Acq_wdl_app_fee_amt = Convert.ToDouble(Acq[1].Replace(",", ""));
                        Iss_wdl_app_fee_amt = Convert.ToDouble(Acq[0].Replace(",", ""));
                        net_settlement = Convert.ToDouble(Acq[2].Replace(",", ""));
                        acqflag = false;
                    }
                }
                if (Acq_Bi_cnt != 0 && Acq_wdl_txn_cnt != 0 && Acq_wdl_txn_credit_amt != 0.0 && Acq_wdl_app_fee_amt != 0.0 && Iss_Bi_cnt != 0 && Iss_wdl_app_fee_amt != 0.0 && Iss_wdl_tran_cnt != 0 && Iss_wdl_tran_amt != 0.0)
                {
                    final_settlement = amount_settlement + net_settlement;
                    //db.SqlCmd.CommandText = "insert into RECON_MANUAL_SETTLESTMNT values('" + FinID + "','" + EntID + "', to_date('" + settdate + "','dd-mm-yy'),'Acquirer BI Declined','" + Acq_Bi_cnt + "','0','0','1','N','0','','','','')";
                    //db.SqlCmd.ExecuteNonQuery();
                    //db.SqlCommmandDispose();
                    //db.SqlCmd.CommandText = "insert into RECON_MANUAL_SETTLESTMNT values('" + FinID + "','" + EntID + "',to_date('" + settdate + "','dd-mm-yy'),'Acquirer WDL Approved Fee','0','0','" + Acq_wdl_app_fee_amt + "','1','N','0','','','','')";
                    //db.SqlCmd.ExecuteNonQuery();
                    //db.SqlCommmandDispose();
                    //db.SqlCmd.CommandText = "insert into RECON_MANUAL_SETTLESTMNT values('" + FinID + "','" + EntID + "',to_date('" + settdate + "','dd-mm-yy'),'Acquirer WDL Transaction Amount','" + Acq_wdl_txn_cnt + "','0','" + Acq_wdl_txn_credit_amt + "','1','N','0','','','','')";
                    //db.SqlCmd.ExecuteNonQuery();
                    //db.SqlCommmandDispose();
                    //db.SqlCmd.CommandText = "insert into RECON_MANUAL_SETTLESTMNT values('" + FinID + "','" + EntID + "',to_date('" + settdate + "','dd-mm-yy'),'Issuer BI Declined','" + Iss_Bi_cnt + "','0','0','1','N','0','','','','')";
                    //db.SqlCmd.ExecuteNonQuery();
                    //db.SqlCommmandDispose();
                    //db.SqlCmd.CommandText = "insert into RECON_MANUAL_SETTLESTMNT values('" + FinID + "','" + EntID + "',to_date('" + settdate + "','dd-mm-yy'),'Issuer WDL Approved Fee','0','" + Iss_wdl_app_fee_amt + "','0','1','N','0','','','','')";
                    //db.SqlCmd.ExecuteNonQuery();
                    //db.SqlCommmandDispose();
                    //db.SqlCmd.CommandText = "insert into RECON_MANUAL_SETTLESTMNT values('" + FinID + "','" + EntID + "',to_date('" + settdate + "','dd-mm-yy'),'Issuer WDL Transaction Amount','" + Iss_wdl_tran_cnt + "','" + Iss_wdl_tran_amt + "','0','1','N','0','','','','')";
                    //db.SqlCmd.ExecuteNonQuery();
                    //db.SqlCommmandDispose();
                    //db.SqlCmd.CommandText = "insert into RECON_SS_FINAL_AMOUNT values('" + FinID + "','" + EntID + "',to_date('" + settdate + "','dd-mm-yy'),'" + final_settlement + "','1')";
                    //db.SqlCmd.ExecuteNonQuery();
                    //db.SqlCommmandDispose();
                    //db.SqlTxnCommit();

                    ObjSettUpl.CashTreeSettlementUpload_ManualSettlement(HttpContext.Current.Session["FinID"].ToString(), EntID, settdate, Acq_Bi_cnt, Acq_wdl_app_fee_amt, Acq_wdl_txn_cnt, Acq_wdl_txn_credit_amt, Iss_Bi_cnt, Iss_wdl_app_fee_amt, Iss_wdl_tran_cnt, Iss_wdl_tran_amt, final_settlement);
                    SRead.Close();
                    return "File Uploaded";
                }
                else
                {
                    return "Problem in Upload";
                }
            }
            catch
            {
                //db.SqlTxnRollback();
                return "Exception in upload";
            }
        }
        public string EJDateConversion(string dateInputFormat, string dateInput, string dateOutputFormat)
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
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            //string entityID = "";
            //string financialID = "";
            //try
            //{
            //    for (int cntFiles = 0; cntFiles < rblUpload.Items.Count; cntFiles++)
            //    {
            //        int cntUploadInfo = 0;
            //        entityID = getValues.findEntityIDFromBIN(rblUpload.Items[cntFiles].Value.Substring(0, 6));
            //        financialID = getValues.findFinIDFromBIN(rblUpload.Items[cntFiles].Value.Substring(0, 6));

            //        db.SqlFillDataSet("SELECT FNAME FROM RECON_EXTRACTINFO WHERE FIN_ID='" + financialID + "' AND ENTITY_ID='" + entityID + "' AND EXTRACTDATE='" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'");
            //        db.SqlDS.Tables[0].TableName = "RECON_EXTRACTINFO";
            //        foreach (DataRow drr in db.SqlDS.Tables["RECON_EXTRACTINFO"].Rows)
            //        {
            //            db.SqlFillDataSet("SELECT COUNT(*) FROM RECON_UPLOADINFO WHERE FIN_ID='" + financialID + "' AND ENTITY_ID='" + entityID + "' AND FNAME ='" + drr["FNAME"].ToString() + "' AND UPLOADDATE='" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'");
            //            cntUploadInfo = Convert.ToInt32(db.SqlCmd.ExecuteScalar());
            //            if (cntUploadInfo == 0)
            //            {
            //                db.SqlCmd.CommandText = "DELETE FROM RECON_EXTRACTINFO WHERE FIN_ID='" + financialID + "' AND  ENTITY_ID= '" + entityID + "' AND FNAME='" + drr["FNAME"].ToString() + "' AND EXTRACTDATE='" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "'";
            //                activityLog.Write("SettleUpload:- on Deleting(SQL): " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
            //                db.SqlCmd.ExecuteNonQuery();
            //                extractUpload.copyFiles(drr["FNAME"].ToString(), Request.PhysicalApplicationPath + "Files\\SettlementFileUpload\\ProcessedFiles\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy"), Request.PhysicalApplicationPath + "Files\\SettlementFileUpload\\Files\\");
            //                if (File.Exists(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\SettlementFileUpload\\Files\\" + drr["FNAME"].ToString()))
            //                {
            //                    File.Delete(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\SettlementFileUpload\\Files\\" + drr["FNAME"].ToString());
            //                }
            //            }
            //            rblUpload.Items.RemoveAt(cntFiles);
            //        }
            //        db.SqlDSClose();
            //    }
            //    db.SqlTxnCommit();
            //}
            //catch (Exception ex)
            //{
            //    if (!ex.Message.Contains("Thread was being aborted"))
            //    {
            //        ObjSettUpl.Write("SettlementUploadProcess:- Cancel Button Exception: " + ex.Message, Session["LogFileName"].ToString());
            //    }
            //}
        }

        
    }
}