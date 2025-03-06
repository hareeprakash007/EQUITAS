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
using StarRECON.DirectPosting1;
using System.Configuration;
using sampleCLib;
using Recon_Common;
using System.Text.RegularExpressions;
using System.Drawing;
using System.Data;
using ReconDAL;
using System.Data.OracleClient;

namespace StarRECON
{
    public partial class CBSDirectPosting : System.Web.UI.Page
    {
        ActivityLog objAct = new ActivityLog();
        Recon_Reports.Reports objRpt = new Recon_Reports.Reports();
        string DRAmount, CRAmount, balancing = "N";
        string errNotify = string.Empty;
        string warningNotify = string.Empty;
        string errordetails = string.Empty;
        string msgID = string.Empty;
        string Query;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                objAct.BindFinancial(ddlFinName, "directposting.aspx", false);               
                GridPopulation(grvdirectposting, Session["FinId"].ToString());
            }
        }
        protected void Btnexport_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            DataTable Txnheader = new DataTable();
            DataTable Txndetail = new DataTable();
            Txnheader = GetTxnheader();
            if (Droppostingtype.SelectedItem.Text == "USD")
            {
                if (Dropdevicetype.SelectedItem.Text == "POS" && DropRetation.SelectedItem.Text == "YES")
                {
                    Txndetail = GetTxndetails(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text, dropacqiss.SelectedItem.Text, Dropdevicetype.SelectedItem.Text, DropRetation.SelectedItem.Text, Droptxntype.SelectedValue);
                }
            }
            if (Droppostingtype.SelectedItem.Text == "ETB")
            {
                if (Dropdevicetype.SelectedItem.Text == "POS" && DropRetation.SelectedItem.Text == "YES")
                {
                    Txndetail = GetPOSETBREtENTIONTxndetails(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text, dropacqiss.SelectedItem.Text, Dropdevicetype.SelectedItem.Text, DropRetation.SelectedItem.Text, Droptxntype.SelectedValue);
                }
                else if (Dropdevicetype.SelectedItem.Text == "POS" && DropRetation.SelectedItem.Text == "NO")
                {
                    Txndetail = GetTxndetails(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text, dropacqiss.SelectedItem.Text, Dropdevicetype.SelectedItem.Text, DropRetation.SelectedItem.Text, Droptxntype.SelectedValue);
                }
                else if (Dropdevicetype.SelectedItem.Text == "ATM")
                {
                    Txndetail = GetTxndetails(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text, dropacqiss.SelectedItem.Text, Dropdevicetype.SelectedItem.Text, DropRetation.SelectedItem.Text, Droptxntype.SelectedValue);
                }
            }
            //if (Dropnetwork.SelectedItem.Text == "NIB" || Dropnetwork.SelectedItem.Text == "CBO" || Dropnetwork.SelectedItem.Text == "BIB" || Dropnetwork.SelectedItem.Text == "ADIB" || Dropnetwork.SelectedItem.Text == "AIB")
            //{
            //    Txndetail = GetTxndetails(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text, dropacqiss.SelectedItem.Text, Dropdevicetype.SelectedItem.Text, DropRetation.SelectedItem.Text, Droptxntype.SelectedValue);
            //}
            //if (Dropnetwork.SelectedItem.Text == "PSS-OFFUS")
            //{
            //    Txndetail = GetTxndetails(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text, dropacqiss.SelectedItem.Text, Dropdevicetype.SelectedItem.Text, DropRetation.SelectedItem.Text, Droptxntype.SelectedValue);
            //}
            //if (Dropnetwork.SelectedItem.Text == "UB")
            //{
            //    Txndetail = GetTxndetails(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text, dropacqiss.SelectedItem.Text, Dropdevicetype.SelectedItem.Text, DropRetation.SelectedItem.Text, Droptxntype.SelectedValue);
            //}
            //if (Dropnetwork.SelectedItem.Text == "ENS")
            //{
            //    Txndetail = GetTxndetails(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text, dropacqiss.SelectedItem.Text, Dropdevicetype.SelectedItem.Text, DropRetation.SelectedItem.Text, Droptxntype.SelectedValue);
            //}
            exportexcel(Txndetail);
        }
        protected void Dropnetwork_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (Dropnetwork.SelectedItem.Text == "NIB" || Dropnetwork.SelectedItem.Text == "CBO" || Dropnetwork.SelectedItem.Text == "BIB" || Dropnetwork.SelectedItem.Text == "ADIB" || Dropnetwork.SelectedItem.Text == "AIB" || Dropnetwork.SelectedItem.Text == "PSS-OFFUS" || Dropnetwork.SelectedItem.Text == "UB" || Dropnetwork.SelectedItem.Text == "ENS")
            //{
            //    DropRetation.Enabled = false;
            //    Droptxntype.Enabled = false;
            //    Dropdevicetype.Enabled = false;
            //    Droppostingtype.Enabled = false;
            //}           
            //else
            //{
            //    DropRetation.Enabled = true;
            //    Droptxntype.Enabled = true;
            //    Dropdevicetype.Enabled = true;
            //    Droppostingtype.Enabled = true;
            //}
        }
        protected void Dropdevicetype_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Dropdevicetype.SelectedItem.Text == "ATM")
            {
                Droptxntype.Enabled = false;
            }
            else
            {
                Droptxntype.Enabled = true;
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            DataTable Txnheader = new DataTable();
            DataTable Txndetail = new DataTable();
            Txnheader=GetTxnheader();
            if(Droppostingtype.SelectedItem.Text=="USD")
            {
                if (Dropdevicetype.SelectedItem.Text == "POS" && DropRetation.SelectedItem.Text=="YES")
                {
                    Txndetail = GetTxndetails(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text, dropacqiss.SelectedItem.Text, Dropdevicetype.SelectedItem.Text, DropRetation.SelectedItem.Text, Droptxntype.SelectedValue);
                }
            }
            if (Droppostingtype.SelectedItem.Text == "ETB")
            {
                if (Dropdevicetype.SelectedItem.Text == "POS" && DropRetation.SelectedItem.Text=="YES")
                {
                    Txndetail = GetPOSETBREtENTIONTxndetails(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text, dropacqiss.SelectedItem.Text, Dropdevicetype.SelectedItem.Text, DropRetation.SelectedItem.Text, Droptxntype.SelectedValue);
                }
                else if (Dropdevicetype.SelectedItem.Text == "POS" && DropRetation.SelectedItem.Text == "NO")
                {
                    Txndetail = GetTxndetails(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text, dropacqiss.SelectedItem.Text, Dropdevicetype.SelectedItem.Text, DropRetation.SelectedItem.Text, Droptxntype.SelectedValue);
                }
                else if (Dropdevicetype.SelectedItem.Text == "ATM")
                {
                    Txndetail = GetTxndetails(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text, dropacqiss.SelectedItem.Text, Dropdevicetype.SelectedItem.Text, DropRetation.SelectedItem.Text, Droptxntype.SelectedValue);
                }
            }
            //if (Dropnetwork.SelectedItem.Text == "NIB" || Dropnetwork.SelectedItem.Text == "CBO" || Dropnetwork.SelectedItem.Text == "BIB" || Dropnetwork.SelectedItem.Text == "ADIB" || Dropnetwork.SelectedItem.Text == "AIB")
            //{
            //    Txndetail = GetTxndetails(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text, dropacqiss.SelectedItem.Text, Dropdevicetype.SelectedItem.Text, DropRetation.SelectedItem.Text, Droptxntype.SelectedValue);
            //}
            //if (Dropnetwork.SelectedItem.Text == "PSS-OFFUS")
            //{
            //    Txndetail = GetTxndetails(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text, dropacqiss.SelectedItem.Text, Dropdevicetype.SelectedItem.Text, DropRetation.SelectedItem.Text, Droptxntype.SelectedValue);
            //}
            //if (Dropnetwork.SelectedItem.Text == "UB")
            //{
            //    Txndetail = GetTxndetails(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text, dropacqiss.SelectedItem.Text, Dropdevicetype.SelectedItem.Text, DropRetation.SelectedItem.Text, Droptxntype.SelectedValue);
            //}
            //if (Dropnetwork.SelectedItem.Text == "ENS")
            //{
            //    Txndetail = GetTxndetails(txtfromdate.Text, Txttodate.Text, Dropnetwork.SelectedItem.Text, dropacqiss.SelectedItem.Text, Dropdevicetype.SelectedItem.Text, DropRetation.SelectedItem.Text, Droptxntype.SelectedValue);
            //}
            //if (Txndetail.Rows.Count > 0)
            //{
            //    if (CheckTranscation(txtfromdate.Text, Txttodate.Text, dropacqiss.SelectedItem.Text, Dropdevicetype.SelectedItem.Text, Dropnetwork.SelectedItem.Text, Droppostingtype.SelectedItem.Text, DropRetation.SelectedItem.Text, Droptxntype.SelectedValue) == 0)
            //    {
            //        errordetails = (XmlPosting(Txnheader, Txndetail));
            //        Insertmaster(Txnheader);
            //        GridPopulation(grvdirectposting, Session["FinId"].ToString());
            //        lblMsg.Text = "Direct Posting Saved Sucessfully";
            //        clear();
            //    }
            //    else
            //    {
            //        lblMsg.Text = "Already Transcation Saved!!!...";
            //        clear();
            //    }

            //}
        }
        public DataTable GetTxndetails(string fromdate, string todate, string networkname, string acqiss, string devicetype,string Retation,string TxnType)
        {
            DataTable dt = new DataTable();
            
            if (Dropdevicetype.SelectedItem.Text == "POS")
            {
                 Query = "PROC_DIRECTPOSTING";
            }
            if (Dropdevicetype.SelectedItem.Text == "ATM")
            {
                Query = "PROC_ATMDIRECTPOSTING";
            }
            //if (Dropnetwork.SelectedItem.Text == "NIB" || Dropnetwork.SelectedItem.Text == "CBO" || Dropnetwork.SelectedItem.Text == "BIB" || Dropnetwork.SelectedItem.Text == "ADIB" || Dropnetwork.SelectedItem.Text == "AIB")
            //{
            //    Query = "PROC_PSSDIRECTPOSTING";
            //}
            //if (Dropnetwork.SelectedItem.Text == "PSS-OFFUS")
            //{
            //    Query = "PROC_PSSOFFUSDIRECTPOSTING";
            //}
            //if (Dropnetwork.SelectedItem.Text == "UB")
            //{

            //    Query = "PROC_ONUSDIRECTPOSTING";
            //}
            //if (Dropnetwork.SelectedItem.Text == "ENS")
            //{
            //    if (dropacqiss.SelectedItem.Text == "I")
            //    {
            //        Query = "PROC_ENSREMOTEDIRECTPOSTING";
            //    }
            //    else if (dropacqiss.SelectedItem.Text == "A")
            //    {
            //        Query = "PROC_ENSACQDIRECTPOSTING";
            //    }

                
            //}
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[8];
            param[0] = new OracleParameter("P_TxnFromDate", fromdate);
            param[1] = new OracleParameter("P_TxnToDate", todate);
            param[2] = new OracleParameter("P_NetworkName", networkname);
            param[3] = new OracleParameter("P_ACQ_ISS_FLAG", acqiss);
            param[4] = new OracleParameter("P_DeviceType", devicetype);
            param[5] = new OracleParameter("P_RetantionType", Retation);
            param[6] = new OracleParameter("P_TXNType", TxnType);
            param[7] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[7].Size = 255;
            param[7].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
        }

        public DataTable GetPOSETBREtENTIONTxndetails(string fromdate, string todate, string networkname, string acqiss, string devicetype, string Retation, string TxnType)
        {
            DataTable dt = new DataTable();

            if (Dropdevicetype.SelectedItem.Text == "POS")
            {
                Query = "PROC_POSETBDIRECTPOSTING";
            }
            if (Dropdevicetype.SelectedItem.Text == "ATM")
            {
                Query = "PROC_ATMDIRECTPOSTING";
            }
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            OracleParameter[] param = new OracleParameter[8];
            param[0] = new OracleParameter("P_TxnFromDate", fromdate);
            param[1] = new OracleParameter("P_TxnToDate", todate);
            param[2] = new OracleParameter("P_NetworkName", networkname);
            param[3] = new OracleParameter("P_ACQ_ISS_FLAG", acqiss);
            param[4] = new OracleParameter("P_DeviceType", devicetype);
            param[5] = new OracleParameter("P_RetantionType", Retation);
            param[6] = new OracleParameter("P_TXNType", TxnType);
            param[7] = new OracleParameter("P_DETAILSOUT", OracleType.Cursor, 7000);
            param[7].Size = 255;
            param[7].Direction = ParameterDirection.Output;
            DAL.ReturnDataTable(Query, CommandType.StoredProcedure, dt, param);
            return dt;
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
        public string  XmlPosting(DataTable Txnheader, DataTable Txndetail)
        {
            Boolean errorFound = false;
            int noOfCrDr = Txndetail.Rows.Count;           
            Boolean isBatchUsed = false;
            Boolean uploaded = false;
            string brCode = string.Empty;
            Boolean updateBatchNo = false;
            string txnBatchNo = string.Empty;           
            XmlSerializer Serializer;
            sampleCLib.WS.FCUBSDEServiceSEIClient payDEService = new sampleCLib.WS.FCUBSDEServiceSEIClient();
            sampleCLib.WS.CREATEMJRNLBOOK_FSFS_REQ payReq = new sampleCLib.WS.CREATEMJRNLBOOK_FSFS_REQ();
            sampleCLib.WS.CREATEMJRNLBOOK_FSFS_RES payRes = new sampleCLib.WS.CREATEMJRNLBOOK_FSFS_RES();

            #region Header_Declaration

            sampleCLib.WS.FCUBS_HEADERType payHeader = new sampleCLib.WS.FCUBS_HEADERType();
            #endregion

            #region Body_Declaration

            sampleCLib.WS.CREATEMJRNLBOOK_FSFS_REQFCUBS_BODY payBody = new sampleCLib.WS.CREATEMJRNLBOOK_FSFS_REQFCUBS_BODY();
            sampleCLib.WS.MultiJrnlBookFullType payBody_Master_IO = new sampleCLib.WS.MultiJrnlBookFullType();

            sampleCLib.WS.MultiJrnlBookFullTypeDetbsJrnlTxnDetail[] payMaster_jrnl_Detail = new sampleCLib.WS.MultiJrnlBookFullTypeDetbsJrnlTxnDetail[noOfCrDr];
            sampleCLib.WS.MultiJrnlBookFullTypeDevwsBatchMaster payMaster_Batch_Master = new sampleCLib.WS.MultiJrnlBookFullTypeDevwsBatchMaster();
            sampleCLib.WS.TxnMISFullType pay_Master_MIS_Detail = new sampleCLib.WS.TxnMISFullType();
            sampleCLib.WS.CREATEMJRNLBOOK_FSFS_RESFCUBS_BODY pay_Res_Body = new sampleCLib.WS.CREATEMJRNLBOOK_FSFS_RESFCUBS_BODY();
            #endregion
            
            msgID = "R000R" + Txnheader.Rows[0]["BATCH_NO"].ToString() + DateTime.Now.ToString("ddMMhhss");           
            ////=======================================================HEADER====================================================
            payHeader.SOURCE = "PAYUSER";
            payHeader.UBSCOMP = sampleCLib.WS.UBSCOMPType.FCUBS;
            payHeader.MSGID = msgID;
            payHeader.CORRELID = msgID;
            payHeader.USERID = "UBPAYROL";
            payHeader.BRANCH = "000";
            payHeader.MODULEID = "DE";
            payHeader.SERVICE = "FCUBSDEService";
            payHeader.OPERATION = "CreateMjrnlbook";
            payHeader.MSGSTAT = sampleCLib.WS.MsgStatType.SUCCESS;
            payReq.FCUBS_HEADER = payHeader;

            // #endregion

            #region Body_Data_Input
            payBody_Master_IO.BATCH_NO = "R"+Txnheader.Rows[0]["BATCH_NO"].ToString();

            payBody_Master_IO.CCY = "USD";
            //payBody_Master_IO.CCY = this.ddlCcy.Text.ToString().Trim();
            payBody_Master_IO.VALUE_DATE = Convert.ToDateTime("2018-07-02");
            payBody_Master_IO.VALUE_DATESpecified = true;
            payBody_Master_IO.BRANCH_CODE = "000";  


            //Detail Txn Entries Here

            int var_Serial_No = 0;
            decimal Total_Credit = 0;
            decimal Total_Debit = 0;
            
            DRAmount = Txndetail.Compute("sum(AMOUNT)", "DR_CR='D'").ToString();
            CRAmount = Txndetail.Compute("sum(AMOUNT)", "DR_CR='C'").ToString();
            for (int i = 0; i < Txndetail.Rows.Count; i++)
            {                
                sampleCLib.WS.MultiJrnlBookFullTypeDetbsJrnlTxnDetail Jrnl_Detail = new sampleCLib.WS.MultiJrnlBookFullTypeDetbsJrnlTxnDetail();
                Jrnl_Detail.SERIAL_NO = Convert.ToInt64(Txndetail.Rows[i]["SNO"].ToString());
                Jrnl_Detail.USER_REF_NO = "000R" + Txnheader.Rows[0]["BATCH_NO"].ToString();
                Jrnl_Detail.DR_CR = Txndetail.Rows[i]["DR_CR"].ToString();
                Jrnl_Detail.BRANCH_CODE = Txndetail.Rows[i]["BR_CODE"].ToString();
                Jrnl_Detail.ACORGL = Txndetail.Rows[i]["ACORGL"].ToString();

                Jrnl_Detail.ACCOUNT = Txndetail.Rows[i]["MER_ACC"].ToString();
                Jrnl_Detail.AMOUNT = Convert.ToDecimal(Txndetail.Rows[i]["AMOUNT"].ToString());//Convert.ToDecimal(r[7]);
                Jrnl_Detail.AMOUNTSpecified = true;
                //Jrnl_Detail.CCY = "ETB";
                Jrnl_Detail.CCY = Txndetail.Rows[i]["CCY"].ToString();
               // Decimal exchangerate=Convert.ToDecimal(Txndetail.Rows[i]["EXCHANGE_RATE"].ToString());
               // Decimal LCYY = Jrnl_Detail.AMOUNT * exchangerate;
               // LCYY=Math.Round(LCYY, 2);
              //  Jrnl_Detail.LCY_AMOUNT = LCYY;
               // Jrnl_Detail.LCY_AMOUNTSpecified = true;               
                Jrnl_Detail.TXN_CODE = "SAL";
                Jrnl_Detail.INSTRUMENT_NO = Txndetail.Rows[i]["REFNUM"].ToString();
                Jrnl_Detail.EXCH_RATE = Convert.ToDecimal(Txndetail.Rows[i]["EXCHANGE_RATE"].ToString());
                Jrnl_Detail.EXCH_RATESpecified = true;
                Jrnl_Detail.ADDL_TEXT = Txndetail.Rows[i]["PAN"].ToString() + "--" + Txndetail.Rows[i]["REFNUM"].ToString() + "--" + Txndetail.Rows[i]["TXN_DATE"].ToString() + "----" + Txndetail.Rows[i]["EXCHANGE_RATE"].ToString();
                payMaster_jrnl_Detail[var_Serial_No] = Jrnl_Detail;
                var_Serial_No++;                
            }         
            Boolean batchBalanced = false;
            if (DRAmount == CRAmount)
            {
                batchBalanced = true;
                #region Batch_Master
                payMaster_Batch_Master.BATCH_NUMBER = "R000";
                payMaster_Batch_Master.DESCRIPTION = "R000" +Dropnetwork.SelectedItem.Text;
                payMaster_Batch_Master.DEBIT = Convert.ToDecimal(DRAmount);
                payMaster_Batch_Master.DEBITSpecified = true;
                payMaster_Batch_Master.CREDIT = Convert.ToDecimal(CRAmount);
                payMaster_Batch_Master.CREDITSpecified = true;
                payMaster_Batch_Master.BALANCING = "Y";

                #endregion
                #region Mis_Detail
                //pay_Master_MIS_Detail.REFINANCE_RATE = Convert.ToDecimal(Total_Credit);
                //pay_Master_MIS_Detail.REFINANCE_RATESpecified = true;
                #endregion
                payBody_Master_IO.DetbsJrnlTxnDetail = payMaster_jrnl_Detail;
                payBody_Master_IO.DevwsBatchMaster = payMaster_Batch_Master;
                payBody_Master_IO.Misdetails = pay_Master_MIS_Detail;

                payBody.DetbsJrnlTxnMasterFull = payBody_Master_IO;
                payReq.FCUBS_HEADER = payHeader;
                payReq.FCUBS_BODY = payBody;



                string XMLFilesPath = ConfigurationManager.AppSettings["XMLPATH"];


                DateTime Current_date = DateTime.Now;
                string dateT = Current_date.ToString("yyyy-MM-dd");


                string reQPath = "C:\\MailSent\\Logger";
                string reSPath = "C:\\MailSent\\Images";


                #region Serialize Request
                //if (Directory.Exists(reQPath) == false)
                //{
                //    Directory.CreateDirectory(reQPath);
                //}

                Serializer = new XmlSerializer(typeof(sampleCLib.WS.CREATEMJRNLBOOK_FSFS_REQ));
                //using (var sw = new StreamWriter(reQPath))
                using (var sw = new StreamWriter(reQPath + "\\" + "R000" + "_" + "CBSPO" + "_" + msgID + ".txt"))                
                {
                    Serializer.Serialize(sw, payReq);
                    sw.Flush();
                }
                #endregion


                payRes = payDEService.CreateMjrnlbookFS(payReq);

                Boolean flexResponse = false;
                string resp = string.Empty;

               

                if (payRes != null)
                {
                    flexResponse = false;
                    if (payRes.FCUBS_BODY != null)
                    {
                        //body response not null
                        sampleCLib.WS.ERRORDETAILSType[] err = payRes.FCUBS_BODY.FCUBS_ERROR_RESP;
                        sampleCLib.WS.WARNINGDETAILSType[] warning = payRes.FCUBS_BODY.FCUBS_WARNING_RESP;

                        if (err != null)
                        {

                            if (err.Length > 0)
                            {
                                String[,] errorDetail = new String[err.Length, 2];
                                errNotify = string.Empty;
                                for (int i = 0; i < err.Length; i++)
                                {
                                    errorDetail[i, 0] = err[i].ECODE;
                                    errorDetail[i, 1] = err[i].EDESC;
                                    errNotify = errNotify + errorDetail[i, 0] + ": " + errorDetail[i, 1] + "\n";
                                }
                                //errorFound = true;
                                // updateBatchNo = false;
                            }
                        }
                        else
                        {
                            //updateBatchNo = true;
                        }

                        if (warning != null)
                        {

                            if (warning.Length > 0)
                            {
                                String[,] warningDetail = new String[warning.Length, 2];
                                warningNotify = string.Empty;
                                for (int i = 0; i < warning.Length; i++)
                                {
                                    warningDetail[i, 0] = warning[i].WCODE;
                                    warningDetail[i, 1] = warning[i].WDESC;
                                    warningNotify = warningNotify + warningDetail[i, 0] + ": " + warningDetail[i, 1] + "\n";
                                }
                            }
                        }
                        //this.txtNotify.Visible = true;
                        //this.txtNotify.Text = errNotify + "\n" + warningNotify;

                        //if (errorFound == false)
                        //{
                        //    this.txtNotify.Text = this.txtNotify.Text + "\n" + "BATCH_No    = ";
                        //    this.txtNotify.Text = this.txtNotify.Text + payRes.FCUBS_BODY.DetbsJrnlTxnMasterFull.DevwsBatchMaster.BATCH_NUMBER.ToString();
                        //    this.txtNotify.Text = this.txtNotify.Text + "\n" + "BATCH_DESC  = ";
                        //    this.txtNotify.Text = this.txtNotify.Text + payRes.FCUBS_BODY.DetbsJrnlTxnMasterFull.DevwsBatchMaster.DESCRIPTION.ToString();
                        //    this.txtNotify.Text = this.txtNotify.Text + "\n" + "TRAN_REF_No = ";
                        //    this.txtNotify.Text = this.txtNotify.Text + payRes.FCUBS_BODY.DetbsJrnlTxnMasterFull.Misdetails.CONREFNO.ToString() + "\n";
                        //}
                    }
                    else
                    {
                        //body response is null
                        if (payRes.FCUBS_HEADER != null)
                        {
                            //body response null
                            //header response not null
                            resp = "Body response null but header response not null";
                        }
                        else
                        {
                            //both header and body responses are null
                            resp = "both header and body responses are null";
                            //errorFound = true;
                        }
                    }
                }
                else
                {
                    //flexResponse = true;
                    //updateBatchNo = false;
                    //errorFound = true;
                    resp = "NULL Response from Web Service";
                }
                #region serialize Response
                if (Directory.Exists(reSPath) == false)
                {
                    Directory.CreateDirectory(reSPath);
                }

                Serializer = new XmlSerializer(typeof(sampleCLib.WS.CREATEMJRNLBOOK_FSFS_RES));
                //using (var sw = new StreamWriter(reSPath + "\\" + "ROO1" + "_" + "TEST" + "_" + msgID + ".txt"))
                using (var sw = new StreamWriter(reSPath + "\\" + "R000" + "_" + "CBSPO" + "_" + msgID + ".txt"))
                {
                    Serializer.Serialize(sw, payRes);
                    sw.Flush();
                }
                #endregion
            }
            else
            {
                batchBalanced = false;
                //updateBatchNo = false;
                //this.txtNotify.Text = "Unbalanced Batch. Please Correct the Cr and Dr txns";
            }
            #endregion

            return errNotify+warningNotify;

        }

        public void Insertmaster(DataTable Txnheader)
        {
            string batchnum = "R"+Txnheader.Rows[0]["BATCH_NO"].ToString();
            string Qry = string.Empty;
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Qry = "INSERT INTO RECON_DIRECTPOSTING_MASTER (BRANCH_CODE,BATCH_NO,DR_AMOUNT,CR_AMOUNT,DEVICE_TYPE,FROM_TXN_DATE,TO_TXN_DATE,MSG_ID,CREATED_DATE,ERROR_DETAILS,ACQ_ISS,RETANTION,POSTING_TYPE,NETWORK_NAME,TXN_TYPE)";
            Qry = Qry + "VALUES('000','" + batchnum + "','" + DRAmount + "','" + CRAmount + "','" + Dropdevicetype.SelectedItem.Text + "','" + txtfromdate.Text + "','" + Txttodate.Text + "','" + msgID + "','" + DateTime.Now.ToString("ddMMyyhhmmss") + "','" + errordetails + "','" + dropacqiss.SelectedItem.Text + "','" + DropRetation.SelectedItem.Text + "','" + Droppostingtype.SelectedItem.Text + "','" + Dropnetwork.SelectedItem.Text + "','" + Droptxntype.SelectedValue + "')";
            DAL.ExecuteDML(Qry, CommandType.Text);
        }

        public void GridPopulation(GridView GV, string FINID)
        {
            DataTable dt = new DataTable();
            string Query = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
                Query = "SELECT * FROM RECON_DIRECTPOSTING_MASTER ";                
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
            char quates = '\'';
            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "DirectPosting_" + Dropnetwork.SelectedItem.Text + "_" + Droppostingtype.SelectedItem.Text + ".xls" + "\""));
            Response.ContentType = "application/ms-excel";            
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
        protected void grvdirectposting_OnRowDataBound(object sender, GridViewRowEventArgs e)
        {
            lblMsg.Text = "";
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                GridViewRow row = e.Row;

                LinkButton lbldelete = row.FindControl("lbldelete") as LinkButton;
                string str = null;
                str = e.Row.Cells[09].Text;
                if (str.Contains("Failed") == true)
                {
                    lbldelete.Visible = true;
                }
                else
                {
                    lbldelete.Visible = false;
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
            Delete(userid);
            GridPopulation(grvdirectposting, Session["FinId"].ToString());
            lblMsg.Text = "Direct Posting Deleted Sucessfully";
        }

        public void Delete(string Batchnumber)
        {
            string Qry = string.Empty;
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            Qry = "DELETE FROM RECON_DIRECTPOSTING_MASTER  WHERE SNO='" + Batchnumber + "'";            
            DAL.ExecuteDML(Qry, CommandType.Text);
            clear();
        }
        public void clear()
        {
            txtfromdate.Text = "";
            Txttodate.Text = "";
            dropacqiss.SelectedValue = "0";
            Dropdevicetype.SelectedValue = "0";
            Dropnetwork.SelectedValue = "0";
            Droppostingtype.SelectedValue = "0";
            DropRetation.SelectedValue = "0";
        }

        public int CheckTranscation(string fromdate, string todate, string acqiss, string devicetype, string network, string postingtype, string retantion, string TxnType)
        {
            DataTable dt = new DataTable();
            OracleDAL DAL = new OracleDAL(HttpContext.Current.Session);
            string Query = string.Empty;
            int result;
            //if (network == "ENS")
            //{
            //    Query = "SELECT COUNT(1) FROM RECON_DIRECTPOSTING_MASTER WHERE FROM_TXN_DATE='" + fromdate + "' AND TO_TXN_DATE='" + todate + "' AND ACQ_ISS='" + acqiss + "' AND NETWORK_NAME='" + network + "'";
            //}
            //else if (network == "NIB" || network == "CBO" || network == "BIB" || network == "ADIB" || network == "AIB")
            //{
            //    Query = "SELECT COUNT(1) FROM RECON_DIRECTPOSTING_MASTER WHERE FROM_TXN_DATE='" + fromdate + "' AND TO_TXN_DATE='" + todate + "' AND ACQ_ISS='" + acqiss + "' AND NETWORK_NAME='" + network + "'";
            //}
            //else if (network == "PSS-OFFUS")
            //{
            //    Query = "SELECT COUNT(1) FROM RECON_DIRECTPOSTING_MASTER WHERE FROM_TXN_DATE='" + fromdate + "' AND TO_TXN_DATE='" + todate + "' AND ACQ_ISS='" + acqiss + "' AND NETWORK_NAME='" + network + "'";
            //}
            //else if (network == "UB")
            //{
            //    Query = "SELECT COUNT(1) FROM RECON_DIRECTPOSTING_MASTER WHERE FROM_TXN_DATE='" + fromdate + "' AND TO_TXN_DATE='" + todate + "' AND ACQ_ISS='" + acqiss + "' AND NETWORK_NAME='" + network + "'";
            //}
            //else
            //{
            //    Query = "SELECT COUNT(1) FROM RECON_DIRECTPOSTING_MASTER WHERE FROM_TXN_DATE='" + fromdate + "' AND TO_TXN_DATE='" + todate + "' AND ACQ_ISS='" + acqiss + "' AND RETANTION='" + retantion + "' AND POSTING_TYPE='" + postingtype + "' AND NETWORK_NAME='" + network + "' AND DEVICE_TYPE='" + devicetype + "' AND TXN_TYPE='" + TxnType + "' ";
            //}
            result = Convert.ToInt32(DAL.ReturnScalar(Query, CommandType.Text));
            return result;
        }
    }
}