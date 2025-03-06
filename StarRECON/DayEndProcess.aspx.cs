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
    public partial class DayEndProcess : System.Web.UI.Page
    {
        //private string ScreenName = "DayEnd Process";
        BL_Task_DayEndProcess objDayendProcess = new BL_Task_DayEndProcess();
        string Msg = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            string url = Page.Request.Url.ToString();
            string financialID = Session["FinID"].ToString();

            objDayendProcess.Write("Day End Process Screan", Session["LogFileName"].ToString());
            objDayendProcess.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "DAY END Process", "");
            try
            {
                if (IsPostBack != true)
                {

                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objDayendProcess.Write("ExConfig -Exception: " + ex.Message, Session["LogFileName"].ToString());

                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {

        }
        public bool TTUM_Process(string settleDT)
        {
            DateTime dt = Convert.ToDateTime(settleDT.ToString().Trim());
            string FileDate = dt.ToString("ddMMyy");

            //CHARGEBACK ACCEPTED TTUM GENERATION

            string FileName = "TATA_GL_CBKACPT_" + FileDate.Trim() + DateTime.Today.ToString("yyMMdd") + "_00" + ".txt";

            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                //validate if ttum created already or not
                //db.SqlCmd.CommandText = "SELECT FILE_NAME FROM RECON_TTUMFILE_INFO WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND FILE_NAME='" + FileName + "'";
                OracleDataReader drChkFile = objDayendProcess.Oracle_TTUM_Process(HttpContext.Current.Session["FinID"].ToString(), FileName.ToString());
                if (drChkFile.HasRows)
                {
                    drChkFile.Dispose();
                    drChkFile.Close();
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Already File Generated for this business Date..!')", true);
                    return false;
                }
                drChkFile.Dispose();
                drChkFile.Close();
            }
            else
            {
                //validate if ttum created already or not
                //db.SqlCmd.CommandText = "SELECT FILE_NAME FROM RECON_TTUMFILE_INFO WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND FILE_NAME='" + FileName + "'";
                SqlDataReader drChkFile = objDayendProcess.TTUM_Process(HttpContext.Current.Session["FinID"].ToString(), FileName.ToString());
                if (drChkFile.HasRows)
                {
                    drChkFile.Dispose();
                    drChkFile.Close();
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Already File Generated for this business Date..!')", true);
                    return false;
                }
                drChkFile.Dispose();
                drChkFile.Close();
            }

            int totCnt = 0;
            int cnt = 0;

            cnt = TTUMgenerate_gl(settleDT, "INTER-SOL PARKING GL", "CHARGEBACK GL", "ACCEPTCHBK", FileName);
            totCnt = totCnt + cnt;
            cnt = 0;
            cnt = TTUMgenerate_gl(settleDT, "CHARGEBACK GL", "INTER-SOL PARKING GL", "ACCEPTCHBK", FileName);
            totCnt = totCnt + cnt;
            cnt = 0;

            if (totCnt > 0)
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    objDayendProcess.TTUM_Process1(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy"),FileName.ToString().Trim(),totCnt.ToString());
                }
                else
                {
                    objDayendProcess.TTUM_Process1(HttpContext.Current.Session["FinID"].ToString(), settleDT,Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, totCnt.ToString());
                }
                //db.SqlCmd.CommandText = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + Session["FinID"].ToString().Trim() + "',CONVERT(DATE,'" + settleDT + "',103),CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                //activityLog.Write("DEP :- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                //db.SqlCmd.ExecuteNonQuery();
                //db.SqlCommmandDispose();

                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    objDayendProcess.TTUM_Process2(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, Session["UserName"].ToString());
                }
                else
                {
                    objDayendProcess.TTUM_Process2(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, Session["UserName"].ToString());
                }
                //db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "',CONVERT(DATE,'" + settleDT + "',103),'" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                //activityLog.Write("DEP :- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                //db.SqlCmd.ExecuteNonQuery();
                //db.SqlCommmandDispose();
            }

            //CHARGEBACK ACCEPTED TTUM GENERATION
            //FileName = "TATA_GL_CBKACPT_1_" + FileDate.Trim();
            FileName = "CGS_GL_CBKACPT_" + FileDate.Trim() + DateTime.Today.ToString("yyMMdd") + "_01" + ".txt";
            //FileName = "TATA_GL_CBKACPT_" + FileDate.Trim() + DateTime.Today.ToString("yyMMdd") + "_01" + ".txt";
            totCnt = 0; cnt = 0;
            cnt = TTUMgenerate_gl(settleDT, "RECEIVABLE_MASTER_POOL", "CHARGEBACK GL", "ACCEPTCHBK", FileName);
            totCnt = totCnt + cnt;
            cnt = 0;
            cnt = TTUMgenerate_gl(settleDT, "CHARGEBACK GL", "RECEIVABLE_MASTER_POOL", "ACCEPTCHBK", FileName);
            totCnt = totCnt + cnt;
            cnt = 0;
            if (totCnt > 0)
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    objDayendProcess.TTUM_Process3(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName.ToString(), totCnt.ToString());
                }
                else
                {
                    objDayendProcess.TTUM_Process3(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName.ToString(), totCnt.ToString());
                }
                //db.SqlCmd.CommandText = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + Session["FinID"].ToString().Trim() + "',CONVERT(DATE,'" + settleDT + "',103),CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                //activityLog.Write("DEP :- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                //db.SqlCmd.ExecuteNonQuery();
                //db.SqlCommmandDispose();
                
                
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    objDayendProcess.TTUM_Process4(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, Session["UserName"].ToString());
                }
                else
                {
                    objDayendProcess.TTUM_Process4(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, Session["UserName"].ToString());
                }
                //db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "',CONVERT(DATE,'" + settleDT + "',103),'" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                //activityLog.Write("DEP :- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                //db.SqlCmd.ExecuteNonQuery();
                //db.SqlCommmandDispose();
            }


            //CREDIT ADJUSTMENT ACCEPTED TTUM GENERATION
            //FileName = "TATA_GL_CRADJACPT_0_" + FileDate.Trim();
            FileName = "CGS_GL_CRADJACPT_" + FileDate.Trim() + DateTime.Today.ToString("yyMMdd") + "_00" + ".txt";
            //FileName = "TATA_GL_CRADJACPT_" + FileDate.Trim() + DateTime.Today.ToString("yyMMdd") + "_00" + ".txt";
            totCnt = 0; cnt = 0;
            cnt = TTUMgenerate_gl(settleDT, "INTER-SOL PARKING GL", "RBI_NFS_SETTLEMENT", "ACCEPTCRADJ", FileName);
            totCnt = totCnt + cnt;
            cnt = 0;
            cnt = TTUMgenerate_gl(settleDT, "RBI_NFS_SETTLEMENT", "INTER-SOL PARKING GL", "ACCEPTCRADJ", FileName);
            totCnt = totCnt + cnt;
            cnt = 0;

            if (totCnt > 0)
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    objDayendProcess.TTUM_Process5(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName.ToString(), totCnt.ToString());
                }
                else
                {
                    objDayendProcess.TTUM_Process5(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName.ToString(), totCnt.ToString());
                }
                //db.SqlCmd.CommandText = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + Session["FinID"].ToString().Trim() + "',CONVERT(DATE,'" + settleDT + "',103),CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                //activityLog.Write("DEP :- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                //db.SqlCmd.ExecuteNonQuery();
                //db.SqlCommmandDispose();

                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    objDayendProcess.TTUM_Process6(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, Session["UserName"].ToString());
                }
                else
                {
                    objDayendProcess.TTUM_Process6(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, Session["UserName"].ToString());
                }
                //db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "',CONVERT(DATE,'" + settleDT + "',103),'" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                //activityLog.Write("DEP :- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                //db.SqlCmd.ExecuteNonQuery();
                //db.SqlCommmandDispose();
            }
            //FileName = "TATA_GL_CRADJ_1_" + FileDate.Trim();
            FileName = "CGS_GL_CRADJACPT_" + FileDate.Trim() + DateTime.Today.ToString("yyMMdd") + "_01" + ".txt";
            //FileName = "TATA_GL_CRADJACPT_" + FileDate.Trim() + DateTime.Today.ToString("yyMMdd") + "_01" + ".txt";

            totCnt = 0; cnt = 0;

            cnt = TTUMgenerate_gl(settleDT, "RECEIVABLE_MASTER_POOL", "RBI_NFS_SETTLEMENT", "ACCEPTCRADJ", FileName);
            totCnt = totCnt + cnt;
            cnt = 0;
            cnt = TTUMgenerate_gl(settleDT, "RBI_NFS_SETTLEMENT", "RECEIVABLE_MASTER_POOL", "ACCEPTCRADJ", FileName);
            totCnt = totCnt + cnt;
            cnt = 0;
            if (totCnt > 0)
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    objDayendProcess.TTUM_Process7(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, totCnt.ToString());
                }
                else
                {
                    objDayendProcess.TTUM_Process7(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, totCnt.ToString());
                }
                //db.SqlCmd.CommandText = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + Session["FinID"].ToString().Trim() + "',CONVERT(DATE,'" + settleDT + "',103),CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                //activityLog.Write("DEP :- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                //db.SqlCmd.ExecuteNonQuery();
                //db.SqlCommmandDispose();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    objDayendProcess.TTUM_Process8(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, Session["UserName"].ToString());
                }
                else
                {
                    objDayendProcess.TTUM_Process8(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, Session["UserName"].ToString());
                }
                //db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "',CONVERT(DATE,'" + settleDT + "',103),'" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                //activityLog.Write("DEP :- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                //db.SqlCmd.ExecuteNonQuery();
                //db.SqlCommmandDispose();
            }

            //DEBIT ADJUSTMENT ACCEPTED TTUM GENERATION
            FileName = "CGS_GL_DRADJ_0_" + FileDate.Trim();
            //FileName = "TATA_GL_DRADJ_0_" + FileDate.Trim();
            FileName = "CGS_GL_DRADJACPT_" + FileDate.Trim() + DateTime.Today.ToString("yyMMdd") + "_00" + ".txt";
            //FileName = "TATA_GL_DRADJACPT_" + FileDate.Trim() + DateTime.Today.ToString("yyMMdd") + "_00" + ".txt";
            //validate if ttum created already or not
            totCnt = 0;
            cnt = 0;
            cnt = TTUMgenerate_gl(settleDT, "RBI_NFS_SETTLEMENT", "INTER-SOL PARKING GL", "ACCEPTDRADJ", FileName);
            totCnt = totCnt + cnt;
            cnt = 0;
            cnt = TTUMgenerate_gl(settleDT, "RECEIVABLE_MASTER_POOL", "RBI_NFS_SETTLEMENT", "ACCEPTDRADJ", FileName);
            totCnt = totCnt + cnt;
            if (totCnt > 0)
            {
                //db.SqlCmd.CommandText = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + Session["FinID"].ToString().Trim() + "',CONVERT(DATE,'" + settleDT + "',103),CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                //activityLog.Write("DEP :- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                //db.SqlCmd.ExecuteNonQuery();
                //db.SqlCommmandDispose();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    objDayendProcess.TTUM_Process9(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, totCnt.ToString());
                }
                else
                {
                    objDayendProcess.TTUM_Process9(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, totCnt.ToString());
                }

                //db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "',CONVERT(DATE,'" + settleDT + "',103),'" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                //activityLog.Write("DEP :- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                //db.SqlCmd.ExecuteNonQuery();
                //db.SqlCommmandDispose();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    objDayendProcess.TTUM_Process10(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, Session["UserName"].ToString());
                }
                else
                {
                    objDayendProcess.TTUM_Process10(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, Session["UserName"].ToString());
                }
            }
            //PRE-ARBITRATION
            totCnt = 0;
            cnt = 0;
            //FileName = "TATA_GL_PREARACPT_0_" + FileDate.Trim();
            FileName = "CGS_GL_PREARACPT_" + FileDate.Trim() + DateTime.Today.ToString("yyMMdd") + "_00" + ".txt";
            //FileName = "TATA_GL_PREARACPT_" + FileDate.Trim() + DateTime.Today.ToString("yyMMdd") + "_00" + ".txt";
            cnt = TTUMgenerate_gl(settleDT, "INTER-SOL PARKING GL", "CHARGEBACK GL", "ACCEPTPREAR", FileName);
            totCnt = totCnt + cnt;
            cnt = 0;
            cnt = TTUMgenerate_gl(settleDT, "CHARGEBACK GL", "INTER-SOL PARKING GL", "ACCEPTPREAR", FileName);
            totCnt = totCnt + cnt;
            cnt = 0;
            if (totCnt > 0)
            {
                //db.SqlCmd.CommandText = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + Session["FinID"].ToString().Trim() + "',CONVERT(DATE,'" + settleDT + "',103),CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                //activityLog.Write("DEP :- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                //db.SqlCmd.ExecuteNonQuery();
                //db.SqlCommmandDispose();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    objDayendProcess.TTUM_Process11(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, totCnt.ToString());
                }
                else
                {
                    objDayendProcess.TTUM_Process11(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, totCnt.ToString());
                }

                //db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "',CONVERT(DATE,'" + settleDT + "',103),'" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                //activityLog.Write("DEP :- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                //db.SqlCmd.ExecuteNonQuery();
                //db.SqlCommmandDispose();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    objDayendProcess.TTUM_Process12(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, Session["UserName"].ToString());
                }
                else
                {
                    objDayendProcess.TTUM_Process12(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, Session["UserName"].ToString());
                }
            }
            //CHARGEBACK ACCEPTED TTUM GENERATION
            //FileName = "TATA_GL_PREARACPT_1_" + FileDate.Trim();
            FileName = "CGS_GL_PREARACPT_" + FileDate.Trim() + DateTime.Today.ToString("yyMMdd") + "_01" + ".txt";
            //FileName = "TATA_GL_PREARACPT_" + FileDate.Trim() + DateTime.Today.ToString("yyMMdd") + "_01" + ".txt";
            //validate if ttum created already or not
            totCnt = 0; cnt = 0;

            cnt = TTUMgenerate_gl(settleDT, "RECEIVABLE_MASTER_POOL", "CHARGEBACK GL", "ACCEPTPREAR", FileName);
            totCnt = totCnt + cnt;
            cnt = 0;
            cnt = TTUMgenerate_gl(settleDT, "CHARGEBACK GL", "RECEIVABLE_MASTER_POOL", "ACCEPTPREAR", FileName);
            totCnt = totCnt + cnt;
            cnt = 0;

            if (totCnt > 0)
            {
                //db.SqlCmd.CommandText = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + Session["FinID"].ToString().Trim() + "',CONVERT(DATE,'" + settleDT + "',103),CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                //activityLog.Write("DEP :- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                //db.SqlCmd.ExecuteNonQuery();
                //db.SqlCommmandDispose();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    objDayendProcess.TTUM_Process13(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, totCnt.ToString());
                }
                else
                {
                    objDayendProcess.TTUM_Process13(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, totCnt.ToString());
                }

                //db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "',CONVERT(DATE,'" + settleDT + "',103),'" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                //activityLog.Write("DEP :- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                //db.SqlCmd.ExecuteNonQuery();
                //db.SqlCommmandDispose();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    objDayendProcess.TTUM_Process14(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, Session["UserName"].ToString());
                }
                else
                {
                    objDayendProcess.TTUM_Process14(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, Session["UserName"].ToString());
                }
            }

            //GOOD FAITH
            totCnt = 0;
            cnt = 0;
            //FileName = "TATA_GL_GFACPT_0_" + FileDate.Trim();
            FileName = "CGS_GL_GFACPT_" + FileDate.Trim() + DateTime.Today.ToString("yyMMdd") + "_00" + ".txt";
            //FileName = "TATA_GL_GFACPT_" + FileDate.Trim() + DateTime.Today.ToString("yyMMdd") + "_00" + ".txt";
            cnt = TTUMgenerate_gl(settleDT, "INTER-SOL PARKING GL", "CHARGEBACK GL", "ACCEPTGF", FileName);
            totCnt = totCnt + cnt;
            cnt = 0;
            cnt = TTUMgenerate_gl(settleDT, "CHARGEBACK GL", "INTER-SOL PARKING GL", "ACCEPTGF", FileName);
            totCnt = totCnt + cnt;
            cnt = 0;
            if (totCnt > 0)
            {
                //db.SqlCmd.CommandText = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + Session["FinID"].ToString().Trim() + "',CONVERT(DATE,'" + settleDT + "',103),CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                //activityLog.Write("DEP :- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                //db.SqlCmd.ExecuteNonQuery();
                //db.SqlCommmandDispose();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    objDayendProcess.TTUM_Process15(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, totCnt.ToString());
                }
                else
                {
                    objDayendProcess.TTUM_Process15(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, totCnt.ToString());
                }

                //db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "',CONVERT(DATE,'" + settleDT + "',103),'" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                //activityLog.Write("DEP :- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                //db.SqlCmd.ExecuteNonQuery();
                //db.SqlCommmandDispose();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    objDayendProcess.TTUM_Process16(HttpContext.Current.Session["FinID"].ToString(), settleDT,Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, Session["UserName"].ToString());
                }
                else
                {
                    objDayendProcess.TTUM_Process16(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, Session["UserName"].ToString());
                }
            }

            //FileName = "TATA_GL_GFACPT_1_" + FileDate.Trim();
            FileName = "CGS_GL_GFACPT_" + FileDate.Trim() + DateTime.Today.ToString("yyMMdd") + "_01" + ".txt";
            //FileName = "TATA_GL_GFACPT_" + FileDate.Trim() + DateTime.Today.ToString("yyMMdd") + "_01" + ".txt";
            //validate if ttum created already or not
            totCnt = 0; cnt = 0;

            cnt = TTUMgenerate_gl(settleDT, "RECEIVABLE_MASTER_POOL", "CHARGEBACK GL", "ACCEPTGF", FileName);
            totCnt = totCnt + cnt;
            cnt = 0;
            cnt = TTUMgenerate_gl(settleDT, "CHARGEBACK GL", "RECEIVABLE_MASTER_POOL", "ACCEPTGF", FileName);
            totCnt = totCnt + cnt;
            cnt = 0;

            if (totCnt > 0)
            {
                //db.SqlCmd.CommandText = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + Session["FinID"].ToString().Trim() + "',CONVERT(DATE,'" + settleDT + "',103),CONVERT(DATE,GETDATE(),103),'" + FileName + "','" + totCnt.ToString() + "','COMPLETED')";
                //activityLog.Write("DEP :- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                //db.SqlCmd.ExecuteNonQuery();
                //db.SqlCommmandDispose();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    objDayendProcess.TTUM_Process17(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, totCnt.ToString());
                }
                else
                {
                    objDayendProcess.TTUM_Process17(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, totCnt.ToString());
                }

                //db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "',CONVERT(DATE,'" + settleDT + "',103),'" + FileName + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                //activityLog.Write("DEP :- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                //db.SqlCmd.ExecuteNonQuery();
                //db.SqlCommmandDispose();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    objDayendProcess.TTUM_Process18(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") , FileName, Session["UserName"].ToString());
                }
                else
                {
                    objDayendProcess.TTUM_Process18(HttpContext.Current.Session["FinID"].ToString(), settleDT, Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy"), FileName, Session["UserName"].ToString());
                }
            }
            return true;
        }
        protected void btnProcess_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["UserName"] == null)
                {
                    Session.Abandon();
                    Response.Redirect("Default.aspx");
                    return;
                }
                //db.SqlConnectionOpen();
                //db.SqlTransaction();

                string settleDT = string.Empty;
                bool atmSettleProcess = false;
                bool merSettleProcess = false;
                bool glSettleProcess = false;
                bool FSSReportSettleProc = false;
                int reccount = 0;

                //settleDT = Convert.ToDateTime(txtStartDate.Text.Trim());
                settleDT = txtStartDate.Text;
                objDayendProcess.Write("Day End Process for " + settleDT, Session["LogFileName"].ToString());
                //test

                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    //=============================================================================
                    //===================Oracle Source Button Process condition start here============
                    //=============================================================================
                    ////TTUMgenerateProcess_New(settleDT);
                    ////CHECK WHETHER DAY_END_PROCESS COMPLETED
                    //db.SqlCmd.CommandText = "SELECT * FROM RECON_DAY_END WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND CONVERT(DATE,DAYEND_DATE,103) = CONVERT(DATE,'" + settleDT + "',103)";
                    //activityLog.Write("DEP:- " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                    OracleDataReader drTerminal = objDayendProcess.Oracle_btnProcess(HttpContext.Current.Session["FinID"].ToString(), "CONVERT(DATE,DAYEND_DATE,103) = CONVERT(DATE,'" + settleDT + "',103)");
                    if (drTerminal.HasRows)
                    {
                        objDayendProcess.Write("DAY END Process completed for selected Settlement Date [" + settleDT + "]", Session["LogFileName"].ToString());
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('DAY END Process completed for selected Settlement Date [" + settleDT + "]...!')", true);
                        return;
                    }
                    drTerminal.Dispose();
                    drTerminal.Close();
                    //db.SqlCommmandDispose();

                    string glName = string.Empty;
                    string glDate = string.Empty;
                    //string[] Split_glName;
                    //string[] Split_glDate;

                    objDayendProcess.Write("Day End Process for " + settleDT, Session["LogFileName"].ToString());
                    //CHECK WHETHER DAY_END_PROCESS COMPLETED
                    //db.SqlCmd.CommandText = "SELECT CONVERT(DATE,GETDATE(),103) AS GL_DATE, GL_TBL_NAME FROM RECON_GL_MASTER ";
                    //SqlDataReader drglPosting = db.SqlCmd.ExecuteReader();
                    //if (drglPosting.HasRows)
                    //{
                    //    while (drglPosting.Read())
                    //    {
                    //        glName = glName + "," + drglPosting["GL_TBL_NAME"].ToString();
                    //        glDate = glDate + "," + drglPosting["GL_DATE"].ToString();
                    //    }
                    //}
                    //drglPosting.Dispose();
                    //drglPosting.Close();
                    //db.SqlCommmandDispose();

                    //glName = glName.Substring(1);
                    //glDate = glDate.Substring(1);
                    //Split_glDate = glDate.ToString().Trim().Split(',');
                    //Split_glName = glName.ToString().Trim().Split(',');

                    //for (int LupCnt = 0; LupCnt < Split_glName.Length - 1; LupCnt++)
                    //{
                    //    TTUMgenerateProcess(Split_glDate[LupCnt], Split_glName[LupCnt], "TATA_GLTTUM_");
                    //}


                    //====ADDED FOR CHBK TTUM GENERATION FROM GL POSTING====
                    bool FLAG = false;
                    FLAG = TTUM_Process(settleDT);

                    if (!FLAG)
                    {
                        return;
                    }

                    //CHECK WHETHER EXTRACTION PROCESS COMPLETED
                    //db.SqlCmd.CommandText = "SELECT COUNT(FDATE) FROM RECON_EXTRACTINFO WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND FDATE = '" + settleDT + "'";
                    //reccount = Convert.ToInt32(objDayendProcess.btnProcessExtractionCheck(HttpContext.Current.Session["FinID"].ToString(), settleDT));
                    reccount = Convert.ToInt32(objDayendProcess.btnProcessExtractionCheck(HttpContext.Current.Session["FinID"].ToString(), Convert.ToDateTime(txtStartDate.Text.Trim())));
                    //reccount = Convert.ToInt32(objDayendProcess.btnProcessExtractionCheck(HttpContext.Current.Session["FinID"].ToString(), txtStartDate.Text));
                    if (reccount == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Extraction Process not completed for selected Settlement Date [" + settleDT + "]...!')", true);
                        return;
                    }
                    //db.SqlCommmandDispose();


                    //CHECK WHETHER UPLOAD PROCESS COMPLETED
                    reccount = 0;
                    //db.SqlCmd.CommandText = "SELECT COUNT(FDATE) FROM RECON_UPLOADINFO WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND FDATE = '" + settleDT + "'";
                    //reccount = Convert.ToInt32(objDayendProcess.btnProcessUploadCheck(HttpContext.Current.Session["FinID"].ToString(), settleDT));
                    reccount = Convert.ToInt32(objDayendProcess.btnProcessUploadCheck(HttpContext.Current.Session["FinID"].ToString(), Convert.ToDateTime(txtStartDate.Text.Trim())));
                    if (reccount == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Upload Process not completed for selected Settlement Date [" + settleDT + "]...!')", true);
                        return;
                    }
                    //db.SqlCommmandDispose();


                    //CHECK WHETHER RECON PROCESS COMPLETED
                    reccount = 0;
                    //db.SqlCmd.CommandText = "SELECT COUNT(PAN) FROM SWITCH_HIST_VIEW WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND TXN_SETTLED_DATE = '" + settleDT + "'";
                    //reccount = Convert.ToInt32(objDayendProcess.btnProcessSwitchCheck(HttpContext.Current.Session["FinID"].ToString(), settleDT));
                    reccount = Convert.ToInt32(objDayendProcess.btnProcessSwitchCheck(HttpContext.Current.Session["FinID"].ToString(), Convert.ToDateTime(txtStartDate.Text.Trim())));
                    if (reccount == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Reconciliation Process not completed for selected Settlement Date [" + settleDT + "]...!')", true);
                        return;
                    }
                    //db.SqlCommmandDispose();


                    //CHECK WHETHER RECON PROCESS COMPLETED
                    reccount = 0;
                    //db.SqlCmd.CommandText = "SELECT COUNT(PAN) FROM MEMBER_HIST_VIEW WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND TXN_SETTLED_DATE = '" + settleDT + "'";
                    //reccount = Convert.ToInt32(objDayendProcess.btnProcessMemberCheck(HttpContext.Current.Session["FinID"].ToString(), settleDT));
                    reccount = Convert.ToInt32(objDayendProcess.btnProcessMemberCheck(HttpContext.Current.Session["FinID"].ToString(), Convert.ToDateTime(txtStartDate.Text.Trim())));
                    if (reccount == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Reconciliation Process not completed for selected Settlement Date [" + settleDT + "]...!')", true);
                        return;
                    }
                    //db.SqlCommmandDispose();

                    //CHECK WHETHER RECON PROCESS COMPLETED
                    reccount = 0;
                    //db.SqlCmd.CommandText = "SELECT COUNT(PAN) FROM HOST_HIST_VIEW WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND TXN_SETTLED_DATE = '" + settleDT + "'";
                    //reccount = Convert.ToInt32(objDayendProcess.btnProcessHostCheck(HttpContext.Current.Session["FinID"].ToString(), settleDT));
                    reccount = Convert.ToInt32(objDayendProcess.btnProcessHostCheck(HttpContext.Current.Session["FinID"].ToString(), Convert.ToDateTime(txtStartDate.Text.Trim())));
                    if (reccount == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Reconciliation Process not completed for selected Settlement Date [" + settleDT + "]...!')", true);
                        return;
                    }
                    //db.SqlCommmandDispose();


                    //CHECK WHETHER RECON PROCESS COMPLETED
                    reccount = 0;
                    //db.SqlCmd.CommandText = "SELECT COUNT(PAN) FROM ATM_HIST_VIEW WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND TXN_SETTLED_DATE = '" + settleDT + "'";
                    //reccount = Convert.ToInt32(objDayendProcess.btnProcessATMCheck(HttpContext.Current.Session["FinID"].ToString(), settleDT));
                    reccount = Convert.ToInt32(objDayendProcess.btnProcessATMCheck(HttpContext.Current.Session["FinID"].ToString(), Convert.ToDateTime(txtStartDate.Text.Trim())));
                    if (reccount == 0)
                    {
                        //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Reconciliation Process not completed for selected Settlement Date [" + settleDT + "]...!')", true);
                        //return;
                    }
                    //db.SqlCommmandDispose();
                    reccount = 0;
                    //atmSettleProcess = ATMSettlementProcess(settleDT);
                    //merSettleProcess = MerSettlementProcess(settleDT);

                    objDayendProcess.Write("Day End Process - Preparing FSS File " + settleDT, Session["LogFileName"].ToString());
                    FSSReportSettleProc = FSSReportSettleProcess(settleDT);

                    objDayendProcess.Write("Day End Process - " + FSSReportSettleProc, Session["LogFileName"].ToString());

                    objDayendProcess.Write("Day End Process - Completed FSS File " + settleDT, Session["LogFileName"].ToString());

                    objDayendProcess.Write("Day End Process - GL Settlement Process Started " + settleDT, Session["LogFileName"].ToString());
                    glSettleProcess = GLSettlementProcess(settleDT);
                    objDayendProcess.Write("Day End Process - GL Settlement Process Completed " + settleDT, Session["LogFileName"].ToString());

                    if (atmSettleProcess || merSettleProcess || glSettleProcess || FSSReportSettleProc)
                    {
                        //db.SqlCmd.CommandText = "INSERT INTO RECON_DAY_END VALUES ('" + Session["FinID"].ToString().Trim() + "','" + settleDT + "')";
                        //activityLog.Write("INSERT INTO RECON_DAY_END VALUES ('" + Session["FinID"].ToString().Trim() + "','" + settleDT + "')", Session["LogFileName"].ToString());
                        //db.SqlCmd.ExecuteNonQuery();
                        ////db.SqlTxnCommit();
                        //db.SqlCommmandDispose();
                        Msg = objDayendProcess.btnProcess_Insert_Oracle(HttpContext.Current.Session["FinID"].ToString(), settleDT);
                        objDayendProcess.Write("Day End Process completed...! " + settleDT, Session["LogFileName"].ToString());
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Day End Process completed...!')", true);
                        //return;
                    }
                    objDayendProcess.Write("Day End Process completed...! " + settleDT, Session["LogFileName"].ToString());
                    //db.SqlTxnCommit();
                }
                else
                {
                    //=============================================================================
                    //===================SQL Source Button Process condition start here============
                    //=============================================================================
                    ////TTUMgenerateProcess_New(settleDT);
                    ////CHECK WHETHER DAY_END_PROCESS COMPLETED
                    //db.SqlCmd.CommandText = "SELECT * FROM RECON_DAY_END WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND CONVERT(DATE,DAYEND_DATE,103) = CONVERT(DATE,'" + settleDT + "',103)";
                    //activityLog.Write("DEP:- " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                    SqlDataReader drTerminal = objDayendProcess.btnProcess(HttpContext.Current.Session["FinID"].ToString(), "CONVERT(DATE,DAYEND_DATE,103) = CONVERT(DATE,'" + settleDT + "',103)");
                    if (drTerminal.HasRows)
                    {
                        objDayendProcess.Write("DAY END Process completed for selected Settlement Date [" + settleDT + "]", Session["LogFileName"].ToString());
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('DAY END Process completed for selected Settlement Date [" + settleDT + "]...!')", true);
                        return;
                    }
                    drTerminal.Dispose();
                    drTerminal.Close();
                    //db.SqlCommmandDispose();

                    string glName = string.Empty;
                    string glDate = string.Empty;
                    //string[] Split_glName;
                    //string[] Split_glDate;

                    objDayendProcess.Write("Day End Process for " + settleDT, Session["LogFileName"].ToString());
                    //CHECK WHETHER DAY_END_PROCESS COMPLETED
                    //db.SqlCmd.CommandText = "SELECT CONVERT(DATE,GETDATE(),103) AS GL_DATE, GL_TBL_NAME FROM RECON_GL_MASTER ";
                    //SqlDataReader drglPosting = db.SqlCmd.ExecuteReader();
                    //if (drglPosting.HasRows)
                    //{
                    //    while (drglPosting.Read())
                    //    {
                    //        glName = glName + "," + drglPosting["GL_TBL_NAME"].ToString();
                    //        glDate = glDate + "," + drglPosting["GL_DATE"].ToString();
                    //    }
                    //}
                    //drglPosting.Dispose();
                    //drglPosting.Close();
                    //db.SqlCommmandDispose();

                    //glName = glName.Substring(1);
                    //glDate = glDate.Substring(1);
                    //Split_glDate = glDate.ToString().Trim().Split(',');
                    //Split_glName = glName.ToString().Trim().Split(',');

                    //for (int LupCnt = 0; LupCnt < Split_glName.Length - 1; LupCnt++)
                    //{
                    //    TTUMgenerateProcess(Split_glDate[LupCnt], Split_glName[LupCnt], "TATA_GLTTUM_");
                    //}


                    //====ADDED FOR CHBK TTUM GENERATION FROM GL POSTING====
                    bool FLAG = false;
                    FLAG = TTUM_Process(settleDT);

                    if (!FLAG)
                    {
                        return;
                    }

                    //CHECK WHETHER EXTRACTION PROCESS COMPLETED
                    //db.SqlCmd.CommandText = "SELECT COUNT(FDATE) FROM RECON_EXTRACTINFO WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND FDATE = '" + settleDT + "'";
                    //CONVERT(DATE,'" + settleDT.Trim() + "',103)
                    //reccount = Convert.ToInt32(objDayendProcess.btnProcessExtractionCheck(HttpContext.Current.Session["FinID"].ToString(), settleDT));
                    reccount = Convert.ToInt16(objDayendProcess.btnProcessExtractionCheck(HttpContext.Current.Session["FinID"].ToString(), Convert.ToDateTime(txtStartDate.Text.Trim())));
                    //reccount = Convert.ToInt16(objDayendProcess.btnProcessExtractionCheck(HttpContext.Current.Session["FinID"].ToString(), Convert.ToDateTime(txtStartDate.Text,"yyyy-mm-dd")));

                    if (reccount == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Extraction Process not completed for selected Settlement Date [" + settleDT + "]...!')", true);
                        return;
                    }
                    //db.SqlCommmandDispose();


                    //CHECK WHETHER UPLOAD PROCESS COMPLETED
                    reccount = 0;
                    //db.SqlCmd.CommandText = "SELECT COUNT(FDATE) FROM RECON_UPLOADINFO WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND FDATE = '" + settleDT + "'";
                    //reccount = Convert.ToInt32(objDayendProcess.btnProcessUploadCheck(HttpContext.Current.Session["FinID"].ToString(),settleDT));
                    reccount = Convert.ToInt16(objDayendProcess.btnProcessUploadCheck(HttpContext.Current.Session["FinID"].ToString(), Convert.ToDateTime(txtStartDate.Text.Trim())));

                    if (reccount == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Upload Process not completed for selected Settlement Date [" + settleDT + "]...!')", true);
                        return;
                    }
                    //db.SqlCommmandDispose();


                    //CHECK WHETHER RECON PROCESS COMPLETED
                    reccount = 0;
                    //db.SqlCmd.CommandText = "SELECT COUNT(PAN) FROM SWITCH_HIST_VIEW WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND TXN_SETTLED_DATE = '" + settleDT + "'";
                    //reccount = Convert.ToInt32(objDayendProcess.btnProcessSwitchCheck(HttpContext.Current.Session["FinID"].ToString(),settleDT));
                    reccount = Convert.ToInt32(objDayendProcess.btnProcessSwitchCheck(HttpContext.Current.Session["FinID"].ToString(), Convert.ToDateTime(txtStartDate.Text.Trim())));
                    if (reccount == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Reconciliation Process not completed for selected Settlement Date [" + settleDT + "]...!')", true);
                        return;
                    }
                    //db.SqlCommmandDispose();


                    //CHECK WHETHER RECON PROCESS COMPLETED
                    reccount = 0;
                    //db.SqlCmd.CommandText = "SELECT COUNT(PAN) FROM MEMBER_HIST_VIEW WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND TXN_SETTLED_DATE = '" + settleDT + "'";
                    //reccount = Convert.ToInt32(objDayendProcess.btnProcessMemberCheck(HttpContext.Current.Session["FinID"].ToString(),settleDT));
                    reccount = Convert.ToInt32(objDayendProcess.btnProcessMemberCheck(HttpContext.Current.Session["FinID"].ToString(), Convert.ToDateTime(txtStartDate.Text.Trim())));
                    if (reccount == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Reconciliation Process not completed for selected Settlement Date [" + settleDT + "]...!')", true);
                        return;
                    }
                    //db.SqlCommmandDispose();

                    //CHECK WHETHER RECON PROCESS COMPLETED
                    reccount = 0;
                    //db.SqlCmd.CommandText = "SELECT COUNT(PAN) FROM HOST_HIST_VIEW WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND TXN_SETTLED_DATE = '" + settleDT + "'";
                    //reccount = Convert.ToInt32(objDayendProcess.btnProcessHostCheck(HttpContext.Current.Session["FinID"].ToString(),settleDT));
                    reccount = Convert.ToInt32(objDayendProcess.btnProcessHostCheck(HttpContext.Current.Session["FinID"].ToString(), Convert.ToDateTime(txtStartDate.Text.Trim())));
                    if (reccount == 0)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Reconciliation Process not completed for selected Settlement Date [" + settleDT + "]...!')", true);
                        return;
                    }
                    //db.SqlCommmandDispose();


                    //CHECK WHETHER RECON PROCESS COMPLETED
                    reccount = 0;
                    //db.SqlCmd.CommandText = "SELECT COUNT(PAN) FROM ATM_HIST_VIEW WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND TXN_SETTLED_DATE = '" + settleDT + "'";
                    //reccount = Convert.ToInt32(objDayendProcess.btnProcessATMCheck(HttpContext.Current.Session["FinID"].ToString(),settleDT));
                    reccount = Convert.ToInt32(objDayendProcess.btnProcessATMCheck(HttpContext.Current.Session["FinID"].ToString(), Convert.ToDateTime(txtStartDate.Text.Trim())));
                    if (reccount == 0)
                    {
                        //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Reconciliation Process not completed for selected Settlement Date [" + settleDT + "]...!')", true);
                        //return;
                    }
                    //db.SqlCommmandDispose();
                    reccount = 0;
                    //atmSettleProcess = ATMSettlementProcess(settleDT);
                    //merSettleProcess = MerSettlementProcess(settleDT);

                    objDayendProcess.Write("Day End Process - Preparing FSS File " + settleDT, Session["LogFileName"].ToString());
                    FSSReportSettleProc = FSSReportSettleProcess(settleDT);

                    objDayendProcess.Write("Day End Process - " + FSSReportSettleProc, Session["LogFileName"].ToString());

                    objDayendProcess.Write("Day End Process - Completed FSS File " + settleDT, Session["LogFileName"].ToString());

                    objDayendProcess.Write("Day End Process - GL Settlement Process Started " + settleDT, Session["LogFileName"].ToString());
                    glSettleProcess = GLSettlementProcess(settleDT);
                    objDayendProcess.Write("Day End Process - GL Settlement Process Completed " + settleDT, Session["LogFileName"].ToString());

                    if (atmSettleProcess || merSettleProcess || glSettleProcess || FSSReportSettleProc)
                    {
                        //db.SqlCmd.CommandText = "INSERT INTO RECON_DAY_END VALUES ('" + Session["FinID"].ToString().Trim() + "','" + settleDT + "')";
                        //activityLog.Write("INSERT INTO RECON_DAY_END VALUES ('" + Session["FinID"].ToString().Trim() + "','" + settleDT + "')", Session["LogFileName"].ToString());
                        //db.SqlCmd.ExecuteNonQuery();
                        ////db.SqlTxnCommit();
                        //db.SqlCommmandDispose();
                        Msg = objDayendProcess.btnProcess_Insert_SQL(HttpContext.Current.Session["FinID"].ToString(), settleDT);
                        objDayendProcess.Write("Day End Process completed...! " + settleDT, Session["LogFileName"].ToString());
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Day End Process completed...!')", true);
                        //return;
                    }
                    objDayendProcess.Write("Day End Process completed...! " + settleDT, Session["LogFileName"].ToString());
                    //db.SqlTxnCommit();
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objDayendProcess.Write("ExConfig -Exception: " + ex.Message, Session["LogFileName"].ToString());

                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        public Boolean ATMSettlementProcess(string settleDT)
        {
            double swDebit;
            double swCredit;
            double atmejDebit;
            double atmejCredit;
            double hostDebit;
            double hostCredit;
            double cashLoad;
            double opBALANCE;
            double clBALANCE;

            DateTime settlementDT;
            settlementDT = Convert.ToDateTime(EJDateConversion("dd/mm/yyyy", settleDT, "dd-MMM-yyyy"));

            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                //db.SqlCmd.CommandText = "SELECT A.TERMINAL_ID FROM SWITCH_HIST_VIEW A, RECON_CASH_UPLOAD B WHERE A.FIN_ID = '" + Session["FinID"].ToString() + "' AND B.FIN_ID = '" + Session["FinID"].ToString() + "' AND A.TXN_SETTLED_DATE = '" + settleDT + "' AND B.CASH_UPD_DATE = '" + settleDT + "' AND A.TERMINAL_ID = B.TERMINAL_ID GROUP BY A.TERMINAL_ID";
                OracleDataReader drTerminalID = objDayendProcess.Oracle_ATMSettlementProcess(HttpContext.Current.Session["FinID"].ToString(), settleDT);
                if (drTerminalID.HasRows)
                {
                    while (drTerminalID.Read())
                    {
                        swCredit = 0;
                        swDebit = 0;
                        atmejCredit = 0;
                        atmejDebit = 0;
                        hostCredit = 0;
                        hostDebit = 0;
                        cashLoad = 0;
                        opBALANCE = 0;

                        //db.SqlCmd.CommandText = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE FROM SWITCH_HIST_VIEW WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND TERMINAL_ID LIKE '" + drTerminalID["TERMINAL_ID"].ToString() + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
                        OracleDataReader drFetchSWDetails = objDayendProcess.Oracle_ATMSettlementProcess1(HttpContext.Current.Session["FinID"].ToString(), drTerminalID["TERMINAL_ID"].ToString(), settleDT);
                        drFetchSWDetails.Read();
                        if (drFetchSWDetails.HasRows)
                        {
                            if (drFetchSWDetails[0].ToString() != "") { swCredit = Convert.ToDouble(drFetchSWDetails[0].ToString()); }
                            if (drFetchSWDetails[1].ToString() != "") { swDebit = Convert.ToDouble(drFetchSWDetails[1].ToString()); }
                        }
                        drFetchSWDetails.Dispose();
                        drFetchSWDetails.Close();
                        //db.SqlCommmandDispose();

                        //db.SqlCmd.CommandText = "SELECT SUM(AMOUNT_SOURCE) FROM ATMEJ_HIST_VIEW WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND TERMINAL_ID LIKE '" + drTerminalID["TERMINAL_ID"].ToString() + "'  AND TRANSACTION_DATE = '" + settleDT + "'";
                        OracleDataReader drFetchATMEJDetails = objDayendProcess.Oracle_ATMSettlementProcess2(HttpContext.Current.Session["FinID"].ToString(), drTerminalID["TERMINAL_ID"].ToString(), settleDT);
                        drFetchATMEJDetails.Read();
                        if (drFetchATMEJDetails.HasRows)
                        {
                            if (drFetchATMEJDetails[0].ToString() != "") { atmejCredit = Convert.ToDouble(drFetchATMEJDetails[0].ToString()); }
                            if (drFetchATMEJDetails[0].ToString() != "") { atmejDebit = Convert.ToDouble(drFetchATMEJDetails[1].ToString()); }
                        }
                        drFetchATMEJDetails.Dispose();
                        drFetchATMEJDetails.Close();
                        //db.SqlCommmandDispose();

                        //db.SqlCmd.CommandText = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE FROM HOST_HIST_VIEW WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND TERMINAL_ID LIKE '" + drTerminalID["TERMINAL_ID"].ToString() + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
                        OracleDataReader drFetchHOSTDetails = objDayendProcess.Oracle_ATMSettlementProcess3(HttpContext.Current.Session["FinID"].ToString(), drTerminalID["TERMINAL_ID"].ToString(), settleDT);
                        drFetchHOSTDetails.Read();
                        if (drFetchHOSTDetails.HasRows)
                        {
                            if (drFetchHOSTDetails[0].ToString() != "") { hostCredit = Convert.ToDouble(drFetchHOSTDetails[0].ToString()); }
                            if (drFetchHOSTDetails[1].ToString() != "") { hostDebit = Convert.ToDouble(drFetchHOSTDetails[1].ToString()); }
                        }
                        drFetchHOSTDetails.Dispose();
                        drFetchHOSTDetails.Close();
                        //db.SqlCommmandDispose();

                        //db.SqlCmd.CommandText = "SELECT SUM(CASH_LOAD) FROM RECON_CASH_UPLOAD WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND TERMINAL_ID LIKE '" + drTerminalID["TERMINAL_ID"].ToString() + "' AND CASH_UPD_DATE = '" + settleDT + "'";
                        OracleDataReader drFetchCLDetails = objDayendProcess.Oracle_ATMSettlementProcess4(HttpContext.Current.Session["FinID"].ToString(), drTerminalID["TERMINAL_ID"].ToString(), settleDT);
                        drFetchCLDetails.Read();
                        if (drFetchCLDetails.HasRows)
                        {
                            if (drFetchCLDetails[0].ToString() != "") { cashLoad = Convert.ToDouble(drFetchCLDetails[0].ToString()); }
                        }
                        drFetchCLDetails.Dispose();
                        drFetchCLDetails.Close();
                        //db.SqlCommmandDispose();

                        //db.SqlCmd.CommandText = "SELECT CL_BALANCE FROM RECON_TXN_SUMMARY WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND DEVICE_ID LIKE '" + drTerminalID["TERMINAL_ID"].ToString() + "' AND TXN_DATE = to_date('" + settlementDT.ToString().Replace(" 12:00:00 AM", "") + "','dd/mm/yyyy')";
                        OracleDataReader drFetchDetails = objDayendProcess.Oracle_ATMSettlementProcess5(HttpContext.Current.Session["FinID"].ToString(), drTerminalID["TERMINAL_ID"].ToString(), settlementDT.ToString().Replace(" 12:00:00 AM", ""));
                        drFetchDetails.Read();
                        if (drFetchDetails.HasRows)
                        {
                            if (drFetchDetails[0].ToString() != "") { opBALANCE = Convert.ToDouble(drFetchDetails[0].ToString()); }
                        }
                        drFetchDetails.Dispose();
                        drFetchDetails.Close();
                        //db.SqlCommmandDispose();

                        clBALANCE = opBALANCE + cashLoad + swDebit - swCredit;

                        //db.SqlCmd.CommandText = "INSERT INTO RECON_TXN_SUMMARY VALUES ('" + Session["FinID"].ToString() + "','ATM','" + drTerminalID["TERMINAL_ID"].ToString() + "','" + settleDT + "','" + drTerminalID["TERMINAL_ID"].ToString() + "','" + opBALANCE + "','" + cashLoad + "','" + atmejDebit + "','" + atmejCredit + "','" + swDebit + "','" + swCredit + "','" + hostDebit + "','" + hostCredit + "','" + clBALANCE + "','','','','')";
                        //db.SqlCmd.ExecuteNonQuery();
                        //db.SqlCommmandDispose();
                        //db.SqlTxnCommit();
                        Msg = objDayendProcess.Oracle_ATMSettlementProcess6(HttpContext.Current.Session["FinID"].ToString(), drTerminalID["TERMINAL_ID"].ToString(), settleDT, opBALANCE, cashLoad, atmejDebit, atmejCredit, swDebit, swCredit, hostDebit, hostCredit, clBALANCE);
                    }
                }
            }
            else
            {
                //db.SqlCmd.CommandText = "SELECT A.TERMINAL_ID FROM SWITCH_HIST_VIEW A, RECON_CASH_UPLOAD B WHERE A.FIN_ID = '" + Session["FinID"].ToString() + "' AND B.FIN_ID = '" + Session["FinID"].ToString() + "' AND A.TXN_SETTLED_DATE = '" + settleDT + "' AND B.CASH_UPD_DATE = '" + settleDT + "' AND A.TERMINAL_ID = B.TERMINAL_ID GROUP BY A.TERMINAL_ID";
                SqlDataReader drTerminalID = objDayendProcess.ATMSettlementProcess(HttpContext.Current.Session["FinID"].ToString(), settleDT);
                if (drTerminalID.HasRows)
                {
                    while (drTerminalID.Read())
                    {
                        swCredit = 0;
                        swDebit = 0;
                        atmejCredit = 0;
                        atmejDebit = 0;
                        hostCredit = 0;
                        hostDebit = 0;
                        cashLoad = 0;
                        opBALANCE = 0;

                        //db.SqlCmd.CommandText = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE FROM SWITCH_HIST_VIEW WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND TERMINAL_ID LIKE '" + drTerminalID["TERMINAL_ID"].ToString() + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
                        SqlDataReader drFetchSWDetails = objDayendProcess.ATMSettlementProcess1(HttpContext.Current.Session["FinID"].ToString(), drTerminalID["TERMINAL_ID"].ToString(), settleDT);
                        drFetchSWDetails.Read();
                        if (drFetchSWDetails.HasRows)
                        {
                            if (drFetchSWDetails[0].ToString() != "") { swCredit = Convert.ToDouble(drFetchSWDetails[0].ToString()); }
                            if (drFetchSWDetails[1].ToString() != "") { swDebit = Convert.ToDouble(drFetchSWDetails[1].ToString()); }
                        }
                        drFetchSWDetails.Dispose();
                        drFetchSWDetails.Close();
                        //db.SqlCommmandDispose();

                        //db.SqlCmd.CommandText = "SELECT SUM(AMOUNT_SOURCE) FROM ATMEJ_HIST_VIEW WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND TERMINAL_ID LIKE '" + drTerminalID["TERMINAL_ID"].ToString() + "'  AND TRANSACTION_DATE = '" + settleDT + "'";
                        SqlDataReader drFetchATMEJDetails = objDayendProcess.ATMSettlementProcess2(HttpContext.Current.Session["FinID"].ToString(), drTerminalID["TERMINAL_ID"].ToString(), settleDT);
                        drFetchATMEJDetails.Read();
                        if (drFetchATMEJDetails.HasRows)
                        {
                            if (drFetchATMEJDetails[0].ToString() != "") { atmejCredit = Convert.ToDouble(drFetchATMEJDetails[0].ToString()); }
                            if (drFetchATMEJDetails[0].ToString() != "") { atmejDebit = Convert.ToDouble(drFetchATMEJDetails[1].ToString()); }
                        }
                        drFetchATMEJDetails.Dispose();
                        drFetchATMEJDetails.Close();
                        //db.SqlCommmandDispose();

                        //db.SqlCmd.CommandText = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE FROM HOST_HIST_VIEW WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND TERMINAL_ID LIKE '" + drTerminalID["TERMINAL_ID"].ToString() + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
                        SqlDataReader drFetchHOSTDetails = objDayendProcess.ATMSettlementProcess3(HttpContext.Current.Session["FinID"].ToString(), drTerminalID["TERMINAL_ID"].ToString(), settleDT);
                        drFetchHOSTDetails.Read();
                        if (drFetchHOSTDetails.HasRows)
                        {
                            if (drFetchHOSTDetails[0].ToString() != "") { hostCredit = Convert.ToDouble(drFetchHOSTDetails[0].ToString()); }
                            if (drFetchHOSTDetails[1].ToString() != "") { hostDebit = Convert.ToDouble(drFetchHOSTDetails[1].ToString()); }
                        }
                        drFetchHOSTDetails.Dispose();
                        drFetchHOSTDetails.Close();
                        //db.SqlCommmandDispose();

                        //db.SqlCmd.CommandText = "SELECT SUM(CASH_LOAD) FROM RECON_CASH_UPLOAD WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND TERMINAL_ID LIKE '" + drTerminalID["TERMINAL_ID"].ToString() + "' AND CASH_UPD_DATE = '" + settleDT + "'";
                        SqlDataReader drFetchCLDetails = objDayendProcess.ATMSettlementProcess4(HttpContext.Current.Session["FinID"].ToString(), drTerminalID["TERMINAL_ID"].ToString(), settleDT);
                        drFetchCLDetails.Read();
                        if (drFetchCLDetails.HasRows)
                        {
                            if (drFetchCLDetails[0].ToString() != "") { cashLoad = Convert.ToDouble(drFetchCLDetails[0].ToString()); }
                        }
                        drFetchCLDetails.Dispose();
                        drFetchCLDetails.Close();
                        //db.SqlCommmandDispose();

                        //db.SqlCmd.CommandText = "SELECT CL_BALANCE FROM RECON_TXN_SUMMARY WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND DEVICE_ID LIKE '" + drTerminalID["TERMINAL_ID"].ToString() + "' AND TXN_DATE = to_date('" + settlementDT.ToString().Replace(" 12:00:00 AM", "") + "','dd/mm/yyyy')";
                        SqlDataReader drFetchDetails = objDayendProcess.ATMSettlementProcess5(HttpContext.Current.Session["FinID"].ToString(), drTerminalID["TERMINAL_ID"].ToString(), settlementDT.ToString().Replace(" 12:00:00 AM", ""));
                        drFetchDetails.Read();
                        if (drFetchDetails.HasRows)
                        {
                            if (drFetchDetails[0].ToString() != "") { opBALANCE = Convert.ToDouble(drFetchDetails[0].ToString()); }
                        }
                        drFetchDetails.Dispose();
                        drFetchDetails.Close();
                        //db.SqlCommmandDispose();

                        clBALANCE = opBALANCE + cashLoad + swDebit - swCredit;

                        //db.SqlCmd.CommandText = "INSERT INTO RECON_TXN_SUMMARY VALUES ('" + Session["FinID"].ToString() + "','ATM','" + drTerminalID["TERMINAL_ID"].ToString() + "','" + settleDT + "','" + drTerminalID["TERMINAL_ID"].ToString() + "','" + opBALANCE + "','" + cashLoad + "','" + atmejDebit + "','" + atmejCredit + "','" + swDebit + "','" + swCredit + "','" + hostDebit + "','" + hostCredit + "','" + clBALANCE + "','','','','')";
                        //db.SqlCmd.ExecuteNonQuery();
                        //db.SqlCommmandDispose();
                        //db.SqlTxnCommit();
                        Msg = objDayendProcess.ATMSettlementProcess6(HttpContext.Current.Session["FinID"].ToString(), drTerminalID["TERMINAL_ID"].ToString(), settleDT, opBALANCE, cashLoad, atmejDebit, atmejCredit, swDebit, swCredit, hostDebit, hostCredit, clBALANCE);
                    }
                }
            }
            return true;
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
        public Boolean MerSettlementProcess(string settleDT)
        {
            double swDebit;
            double swCredit;
            double hostDebit;
            double hostCredit;
            double cashLoad;
            double opBALANCE;
            double clBALANCE;

            DateTime settlementDT;
            settlementDT = Convert.ToDateTime(EJDateConversion("dd/mm/yyyy", settleDT, "dd-MMM-yyyy"));
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                //db.SqlCmd.CommandText = "SELECT A.TERMINAL_ID FROM SWITCH_HIST_VIEW A, RECON_CASH_UPLOAD B WHERE A.FIN_ID = '" + Session["FinID"].ToString() + "' AND B.FIN_ID = '" + Session["FinID"].ToString() + "' AND A.TXN_SETTLED_DATE = '" + settleDT + "' AND B.CASH_UPD_DATE = '" + settleDT + "' AND A.TERMINAL_ID = B.TERMINAL_ID GROUP BY A.TERMINAL_ID";
                OracleDataReader drMerchantID = objDayendProcess.Oracle_MerSettlementProcess(HttpContext.Current.Session["FinID"].ToString(), settleDT);
                if (drMerchantID.HasRows)
                {
                    while (drMerchantID.Read())
                    {
                        swCredit = 0;
                        swDebit = 0;
                        hostCredit = 0;
                        hostDebit = 0;
                        cashLoad = 0;
                        opBALANCE = 0;

                        //db.SqlCmd.CommandText = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE FROM SWITCH_HIST_VIEW WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND TERMINAL_ID LIKE '" + drMerchantID["TERMINAL_ID"].ToString() + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
                        OracleDataReader drFetchSWDetails = objDayendProcess.Oracle_MerSettlementProcess1(HttpContext.Current.Session["FinID"].ToString(), drMerchantID["TERMINAL_ID"].ToString(), settleDT);
                        drFetchSWDetails.Read();
                        if (drFetchSWDetails.HasRows)
                        {
                            if (drFetchSWDetails[0].ToString() != "") { swCredit = Convert.ToDouble(drFetchSWDetails[0].ToString()); }
                            if (drFetchSWDetails[1].ToString() != "") { swDebit = Convert.ToDouble(drFetchSWDetails[1].ToString()); }
                        }
                        drFetchSWDetails.Dispose();
                        drFetchSWDetails.Close();
                        //db.SqlCommmandDispose();

                        //db.SqlCmd.CommandText = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE FROM HOST_HIST_VIEW WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND TERMINAL_ID LIKE '" + drMerchantID["TERMINAL_ID"].ToString() + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
                        OracleDataReader drFetchHOSTDetails = objDayendProcess.Oracle_MerSettlementProcess2(HttpContext.Current.Session["FinID"].ToString(), drMerchantID["TERMINAL_ID"].ToString(), settleDT);
                        drFetchHOSTDetails.Read();
                        if (drFetchHOSTDetails.HasRows)
                        {
                            if (drFetchHOSTDetails[0].ToString() != "") { hostCredit = Convert.ToDouble(drFetchHOSTDetails[0].ToString()); }
                            if (drFetchHOSTDetails[1].ToString() != "") { hostDebit = Convert.ToDouble(drFetchHOSTDetails[1].ToString()); }
                        }
                        drFetchHOSTDetails.Dispose();
                        drFetchHOSTDetails.Close();
                        //db.SqlCommmandDispose();

                        settlementDT = settlementDT.AddDays(-1);
                        // settlementDT =  extractUpload.EJDateConversion("dd/mm/yyyy", settlementDT, "dd-MMM-yyyy");
                        settlementDT = Convert.ToDateTime(EJDateConversion("dd/mm/yyyy", Convert.ToString(settlementDT), "dd-MMM-yyyy"));
                        string settleddate = settlementDT.ToString().Substring(0, 10).Trim();

                        //db.SqlCmd.CommandText = "SELECT CL_BALANCE FROM RECON_TXN_SUMMARY WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND DEVICE_ID LIKE '" + drMerchantID["TERMINAL_ID"].ToString() + "' AND TXN_DATE =to_date('" + settleddate + "','dd/mm/yyyy')";
                        OracleDataReader drFetchDetails = objDayendProcess.Oracle_MerSettlementProcess3(HttpContext.Current.Session["FinID"].ToString(), drMerchantID["TERMINAL_ID"].ToString(), settleddate);
                        drFetchDetails.Read();
                        if (drFetchDetails.HasRows)
                        {
                            if (drFetchDetails[0].ToString() != "") { opBALANCE = Convert.ToDouble(drFetchDetails[0].ToString()); }
                        }
                        drFetchDetails.Dispose();
                        drFetchDetails.Close();
                        //db.SqlCommmandDispose();

                        clBALANCE = opBALANCE + swDebit - swCredit;

                        //db.SqlCmd.CommandText = "INSERT INTO RECON_TXN_SUMMARY VALUES ('" + Session["FinID"].ToString() + "','ATM','" + drMerchantID["TERMINAL_ID"].ToString() + "',to_date('" + settleDT + "','dd/mm/yyyy'),'" + drMerchantID["TERMINAL_ID"].ToString() + "','" + opBALANCE + "','" + cashLoad + "','0','0','" + swDebit + "','" + swCredit + "','" + hostDebit + "','" + hostCredit + "','" + clBALANCE + "','','','','')";
                        //db.SqlCmd.ExecuteNonQuery();
                        //db.SqlCommmandDispose();
                        //db.SqlTxnCommit();
                        Msg = objDayendProcess.MerSettlementProcess4(HttpContext.Current.Session["FinID"].ToString(), drMerchantID["TERMINAL_ID"].ToString(), settleDT,opBALANCE, cashLoad, swDebit, swCredit, hostDebit, hostCredit, clBALANCE);
                    }
                }
            }
            else
            {
                //db.SqlCmd.CommandText = "SELECT A.TERMINAL_ID FROM SWITCH_HIST_VIEW A, RECON_CASH_UPLOAD B WHERE A.FIN_ID = '" + Session["FinID"].ToString() + "' AND B.FIN_ID = '" + Session["FinID"].ToString() + "' AND A.TXN_SETTLED_DATE = '" + settleDT + "' AND B.CASH_UPD_DATE = '" + settleDT + "' AND A.TERMINAL_ID = B.TERMINAL_ID GROUP BY A.TERMINAL_ID";
                SqlDataReader drMerchantID = objDayendProcess.MerSettlementProcess(HttpContext.Current.Session["FinID"].ToString(), settleDT);
                if (drMerchantID.HasRows)
                {
                    while (drMerchantID.Read())
                    {
                        swCredit = 0;
                        swDebit = 0;
                        hostCredit = 0;
                        hostDebit = 0;
                        cashLoad = 0;
                        opBALANCE = 0;

                        //db.SqlCmd.CommandText = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE FROM SWITCH_HIST_VIEW WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND TERMINAL_ID LIKE '" + drMerchantID["TERMINAL_ID"].ToString() + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
                        SqlDataReader drFetchSWDetails = objDayendProcess.MerSettlementProcess1(HttpContext.Current.Session["FinID"].ToString(), drMerchantID["TERMINAL_ID"].ToString(), settleDT);
                        drFetchSWDetails.Read();
                        if (drFetchSWDetails.HasRows)
                        {
                            if (drFetchSWDetails[0].ToString() != "") { swCredit = Convert.ToDouble(drFetchSWDetails[0].ToString()); }
                            if (drFetchSWDetails[1].ToString() != "") { swDebit = Convert.ToDouble(drFetchSWDetails[1].ToString()); }
                        }
                        drFetchSWDetails.Dispose();
                        drFetchSWDetails.Close();
                        //db.SqlCommmandDispose();

                        //db.SqlCmd.CommandText = "SELECT CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '2%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE,CASE WHEN MESSAGE_TYPE_INDICATOR LIKE '4%' THEN SUM(AMOUNT_SOURCE) ELSE 0 END CASE FROM HOST_HIST_VIEW WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND TERMINAL_ID LIKE '" + drMerchantID["TERMINAL_ID"].ToString() + "' AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY MESSAGE_TYPE_INDICATOR";
                        SqlDataReader drFetchHOSTDetails = objDayendProcess.MerSettlementProcess2(HttpContext.Current.Session["FinID"].ToString(), drMerchantID["TERMINAL_ID"].ToString(), settleDT);
                        drFetchHOSTDetails.Read();
                        if (drFetchHOSTDetails.HasRows)
                        {
                            if (drFetchHOSTDetails[0].ToString() != "") { hostCredit = Convert.ToDouble(drFetchHOSTDetails[0].ToString()); }
                            if (drFetchHOSTDetails[1].ToString() != "") { hostDebit = Convert.ToDouble(drFetchHOSTDetails[1].ToString()); }
                        }
                        drFetchHOSTDetails.Dispose();
                        drFetchHOSTDetails.Close();
                        //db.SqlCommmandDispose();

                        settlementDT = settlementDT.AddDays(-1);
                        // settlementDT =  extractUpload.EJDateConversion("dd/mm/yyyy", settlementDT, "dd-MMM-yyyy");
                        settlementDT = Convert.ToDateTime(EJDateConversion("dd/mm/yyyy", Convert.ToString(settlementDT), "dd-MMM-yyyy"));
                        string settleddate = settlementDT.ToString().Substring(0, 10).Trim();

                        //db.SqlCmd.CommandText = "SELECT CL_BALANCE FROM RECON_TXN_SUMMARY WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND DEVICE_ID LIKE '" + drMerchantID["TERMINAL_ID"].ToString() + "' AND TXN_DATE =to_date('" + settleddate + "','dd/mm/yyyy')";
                        SqlDataReader drFetchDetails = objDayendProcess.MerSettlementProcess3(HttpContext.Current.Session["FinID"].ToString(),drMerchantID["TERMINAL_ID"].ToString(), settleddate);
                        drFetchDetails.Read();
                        if (drFetchDetails.HasRows)
                        {
                            if (drFetchDetails[0].ToString() != "") { opBALANCE = Convert.ToDouble(drFetchDetails[0].ToString()); }
                        }
                        drFetchDetails.Dispose();
                        drFetchDetails.Close();
                        //db.SqlCommmandDispose();

                        clBALANCE = opBALANCE + swDebit - swCredit;

                        //db.SqlCmd.CommandText = "INSERT INTO RECON_TXN_SUMMARY VALUES ('" + Session["FinID"].ToString() + "','ATM','" + drMerchantID["TERMINAL_ID"].ToString() + "',to_date('" + settleDT + "','dd/mm/yyyy'),'" + drMerchantID["TERMINAL_ID"].ToString() + "','" + opBALANCE + "','" + cashLoad + "','0','0','" + swDebit + "','" + swCredit + "','" + hostDebit + "','" + hostCredit + "','" + clBALANCE + "','','','','')";
                        //db.SqlCmd.ExecuteNonQuery();
                        //db.SqlCommmandDispose();
                        //db.SqlTxnCommit();
                        Msg = objDayendProcess.MerSettlementProcess4(HttpContext.Current.Session["FinID"].ToString(), drMerchantID["TERMINAL_ID"].ToString(), settleDT, opBALANCE, cashLoad,  swDebit, swCredit, hostDebit, hostCredit, clBALANCE);
                    }
                }
            }
            return true;
        }
        public Boolean GLSettlementProcess(string settleDT)
        {
            try
            {
                double tot_DR_cnt = 0;
                double tot_CR_cnt = 0;
                double tot_DR_amt = 0;
                double tot_CR_amt = 0;
                double gl_OPBal = 0;
                double gl_CLBal = 0;

                StringBuilder gl_QUERY = new StringBuilder();
                int count = 0;

                string gl_NAME = string.Empty;
                string gl_CODE = string.Empty;
                string gl_TBLNAME = string.Empty;
                string gl_TerminalID = string.Empty;
                string nxt_SettleDT = string.Empty;
                //DateTime nxt_SettleDT;

                string[] gl_NAME_Split;
                string[] gl_CODE_Split;
                string[] gl_TBLNAME_Split;
                string[] gl_TerminalID_Split;

                //DateTime dt = Convert.ToDateTime(settleDT.ToString().Trim());
                DateTime next_SettleDT = Convert.ToDateTime(settleDT.ToString());
                nxt_SettleDT = next_SettleDT.AddDays(1).ToString("dd-MMM-yy");

                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    //db.SqlCmd.CommandText = "SELECT * FROM RECON_GL_MASTER WHERE FIN_ID='" + Session["FinID"].ToString() + "' AND GL_NAME NOT LIKE '%CASH_IN_ATM%' AND GL_NAME NOT LIKE '%OVERAGE%' ";
                    OracleDataReader drFetchGLDetails = objDayendProcess.Oracle_GLSettlementProcess(HttpContext.Current.Session["FinID"].ToString());
                    while (drFetchGLDetails.Read())
                    {
                        gl_CODE = gl_CODE + "," + drFetchGLDetails["GL_CODE"].ToString();
                        gl_NAME = gl_NAME + "," + drFetchGLDetails["GL_NAME"].ToString();
                        gl_TBLNAME = gl_TBLNAME + "," + drFetchGLDetails["GL_TBL_NAME"].ToString();
                    }
                    drFetchGLDetails.Dispose();
                    drFetchGLDetails.Close();
                    //db.SqlCommmandDispose();

                    gl_CODE = gl_CODE.Substring(1);
                    gl_NAME = gl_NAME.Substring(1);
                    gl_TBLNAME = gl_TBLNAME.Substring(1);

                    gl_CODE_Split = gl_CODE.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    gl_NAME_Split = gl_NAME.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    gl_TBLNAME_Split = gl_TBLNAME.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                    for (int lupCNT = 0; lupCNT <= gl_CODE_Split.Length - 1; lupCNT++)
                    {
                        gl_OPBal = 0;
                        gl_QUERY.Length = 0;
                        //gl_QUERY.Append("SELECT OPENING_BALANCE FROM RECON_GL_BALANCE WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND GL_CODE = " + gl_CODE_Split[lupCNT] + " AND TXN_SETTLED_DATE = '" + settleDT + "'");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        OracleDataReader drFetchGLBalance = objDayendProcess.Oracle_GLSettlementProcess1(HttpContext.Current.Session["FinID"].ToString(), gl_CODE_Split[lupCNT], settleDT);
                        drFetchGLBalance.Read();
                        if (drFetchGLBalance.HasRows)
                        { gl_OPBal = Convert.ToDouble(drFetchGLBalance["OPENING_BALANCE"].ToString()); }
                        drFetchGLBalance.Dispose();
                        drFetchGLBalance.Close();
                        //db.SqlCommmandDispose();

                        tot_DR_cnt = 0;
                        tot_CR_cnt = 0;
                        tot_DR_amt = 0;
                        tot_CR_amt = 0;

                        gl_QUERY.Length = 0;
                        //gl_QUERY.Append("SELECT COUNT(DEBIT), SUM(DEBIT), COUNT(CREDIT),SUM(CREDIT) FROM " + gl_TBLNAME_Split[lupCNT] + " WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND  TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY TXN_SETTLED_DATE");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        OracleDataReader drFetchGLBal = objDayendProcess.Oracle_GLSettlementProcess2(HttpContext.Current.Session["FinID"].ToString(), gl_TBLNAME_Split[lupCNT], settleDT);
                        drFetchGLBal.Read();
                        if (drFetchGLBal.HasRows)
                        {
                            tot_DR_cnt = Convert.ToDouble(drFetchGLBal[0].ToString());
                            tot_DR_amt = Convert.ToDouble(drFetchGLBal[1].ToString());
                            tot_CR_cnt = Convert.ToDouble(drFetchGLBal[2].ToString());
                            tot_CR_amt = Convert.ToDouble(drFetchGLBal[3].ToString());
                        }
                        drFetchGLBal.Dispose();
                        drFetchGLBal.Close();
                        //db.SqlCommmandDispose();

                        gl_CLBal = gl_OPBal + tot_CR_amt - tot_DR_amt;

                        //gl_QUERY.Length = 0;
                        //gl_QUERY.Append("UPDATE RECON_GL_BALANCE SET TOTAL_DEBIT_COUNT = " + tot_DR_cnt + ", TOTAL_DEBIT_AMOUNT = " + tot_DR_amt + ", TOTAL_CREDIT_COUNT = " + tot_CR_cnt + ", TOTAL_CREDIT_AMOUNT = " + tot_CR_amt + ", CLOSING_BALANCE = " + gl_CLBal + " WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND GL_CODE = " + gl_CODE_Split[lupCNT] + " AND TXN_SETTLED_DATE = '" + settleDT + "'");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        //objDayendProcess.Write("clsExtractandUpload: on Executing- " + gl_QUERY.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                        count = 0;
                        //count = db.SqlCmd.ExecuteNonQuery();
                        //count = objDayendProcess.GLSettlementProcess3(HttpContext.Current.Session["FinID"].ToString(), tot_DR_cnt, tot_DR_amt, tot_CR_cnt, tot_CR_amt, gl_CLBal, gl_CODE_Split[lupCNT].ToString(), settleDT.ToString());
                        count = Convert.ToInt32(objDayendProcess.GLSettlementProcess3(HttpContext.Current.Session["FinID"].ToString(), tot_DR_cnt, tot_DR_amt, tot_CR_cnt, tot_CR_amt, gl_CLBal, gl_CODE_Split[lupCNT].ToString(), settleDT.ToString()));
                        objDayendProcess.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.Dispose();
                        //db.SqlCommmandDispose();

                        //gl_QUERY.Length = 0;
                        //gl_QUERY.Append("INSERT INTO RECON_GL_BALANCE (FIN_ID,GL_CODE,GL_ACCOUNT_NAME,POSTING_DATE,TXN_SETTLED_DATE,OPENING_BALANCE) VALUES ('" + HttpContext.Current.Session["FinID"] + "','" + gl_CODE_Split[lupCNT] + "','" + gl_NAME_Split[lupCNT] + "',CONVERT(DATE,GETDATE(),103),'" + nxt_SettleDT + "'," + gl_CLBal + ")");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        //objDayendProcess.Write("clsExtractandUpload: on Executing- " + gl_QUERY.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                        count = 0;
                        //count = db.SqlCmd.ExecuteNonQuery();
                        count = Convert.ToInt32(objDayendProcess.GLSettlementProcess4(HttpContext.Current.Session["FinID"].ToString(), gl_CODE_Split[lupCNT].ToString().Trim(), gl_NAME_Split[lupCNT].ToString().Trim(), Microsoft.VisualBasic.Strings.Format("dd-MMM-yy"), nxt_SettleDT, gl_CLBal.ToString().Trim()));
                        objDayendProcess.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.Dispose();
                        //db.SqlCommmandDispose();
                    }

                    gl_CODE = "";
                    gl_NAME = "";
                    gl_TBLNAME = "";

                    //gl_QUERY.Length = 0;
                    //gl_QUERY.Append("SELECT * FROM RECON_GL_MASTER WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND GL_NAME LIKE '%CASH_IN_ATM%'");
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    OracleDataReader drFetchGLDetails1 = objDayendProcess.Oracle_GLSettlementProcess5(HttpContext.Current.Session["FinID"].ToString());
                    while (drFetchGLDetails1.Read())
                    {
                        gl_CODE = drFetchGLDetails1["GL_CODE"].ToString();
                        gl_NAME = drFetchGLDetails1["GL_NAME"].ToString();
                        gl_TBLNAME = drFetchGLDetails1["GL_TBL_NAME"].ToString();
                    }
                    drFetchGLDetails1.Dispose();
                    drFetchGLDetails1.Close();
                    //db.SqlCommmandDispose();

                    //gl_QUERY.Length = 0;
                    //gl_QUERY.Append("SELECT DISTINCT TXN_DETAILS_MEMBER FROM " + gl_TBLNAME + " WHERE TXN_SETTLED_DATE ='" + settleDT + "'");
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    OracleDataReader drFetchGLATMDet = objDayendProcess.Oracle_GLSettlementProcess6(gl_TBLNAME, settleDT);
                    while (drFetchGLATMDet.Read())
                    {
                        gl_TerminalID = gl_TerminalID + "," + drFetchGLATMDet[0].ToString();
                    }
                    drFetchGLATMDet.Dispose();
                    drFetchGLATMDet.Close();
                    //db.SqlCommmandDispose();

                    gl_TerminalID = gl_TerminalID.Substring(1);
                    gl_TerminalID_Split = gl_TerminalID.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                    for (int lupCNT = 0; lupCNT <= gl_TerminalID_Split.Length - 1; lupCNT++)
                    {
                        gl_OPBal = 0;
                        //gl_QUERY.Length = 0;
                        //gl_QUERY.Append("SELECT OPENING_BALANCE FROM RECON_GL_BALANCE WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND GL_CODE = " + gl_CODE + " AND TXN_SETTLED_DATE = '" + settleDT + "' AND RESERVE_1 = '" + gl_TerminalID_Split[lupCNT] + "'");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        OracleDataReader drFetchGLBalance = objDayendProcess.Oracle_GLSettlementProcess7(HttpContext.Current.Session["FinID"].ToString(), gl_CODE, settleDT, gl_TerminalID_Split[lupCNT]);
                        drFetchGLBalance.Read();
                        if (drFetchGLBalance.HasRows)
                        { gl_OPBal = Convert.ToDouble(drFetchGLBalance["OPENING_BALANCE"].ToString()); }
                        drFetchGLBalance.Dispose();
                        drFetchGLBalance.Close();
                        //db.SqlCommmandDispose();

                        tot_DR_cnt = 0;
                        tot_CR_cnt = 0;
                        tot_DR_amt = 0;
                        tot_CR_amt = 0;

                        //gl_QUERY.Length = 0;
                        //gl_QUERY.Append("SELECT COUNT(DEBIT), SUM(DEBIT), COUNT(CREDIT),SUM(CREDIT) FROM " + gl_TBLNAME + " WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND TXN_SETTLED_DATE = '" + settleDT + "' AND TXN_DETAILS_MEMBER = '" + gl_TerminalID_Split[lupCNT] + "' GROUP BY TXN_SETTLED_DATE,TXN_DETAILS_MEMBER");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        OracleDataReader drFetchGLBal = objDayendProcess.Oracle_GLSettlementProcess8(HttpContext.Current.Session["FinID"].ToString(), gl_TBLNAME, settleDT, gl_TerminalID_Split[lupCNT]);
                        drFetchGLBal.Read();
                        if (drFetchGLBal.HasRows)
                        {
                            tot_DR_cnt = Convert.ToDouble(drFetchGLBal[0].ToString());
                            tot_DR_amt = Convert.ToDouble(drFetchGLBal[1].ToString());
                            tot_CR_cnt = Convert.ToDouble(drFetchGLBal[2].ToString());
                            tot_CR_amt = Convert.ToDouble(drFetchGLBal[3].ToString());
                        }
                        drFetchGLBal.Dispose();
                        drFetchGLBal.Close();
                        //db.SqlCommmandDispose();

                        gl_CLBal = gl_OPBal + tot_CR_amt - tot_DR_amt;

                        //gl_QUERY.Length = 0;
                        //gl_QUERY.Append("UPDATE RECON_GL_BALANCE SET TOTAL_DEBIT_COUNT = " + tot_DR_cnt + ", TOTAL_DEBIT_AMOUNT = " + tot_DR_amt + ", TOTAL_CREDIT_COUNT = " + tot_CR_cnt + ", TOTAL_CREDIT_AMOUNT = " + tot_CR_amt + ", CLOSING_BALANCE = " + gl_CLBal + " WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND GL_CODE = " + gl_CODE + " AND TXN_SETTLED_DATE = '" + settleDT + "' AND RESERVE_1 = '" + gl_TerminalID_Split[lupCNT] + "'");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        //activityLog.Write("clsExtractandUpload: on Executing- " + gl_QUERY.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                        count = 0;
                        //count = db.SqlCmd.ExecuteNonQuery();
                        count = Convert.ToInt32(objDayendProcess.GLSettlementProcess9(HttpContext.Current.Session["FinID"].ToString(), tot_DR_cnt, tot_DR_amt, tot_CR_cnt, tot_CR_amt, gl_CLBal, gl_CODE, settleDT, gl_TerminalID_Split[lupCNT]));
                        objDayendProcess.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.Dispose();
                        //db.SqlCommmandDispose();

                        //gl_QUERY.Length = 0;
                        //gl_QUERY.Append("INSERT INTO RECON_GL_BALANCE (FIN_ID,GL_CODE,GL_ACCOUNT_NAME,POSTING_DATE,TXN_SETTLED_DATE,OPENING_BALANCE,RESERVE_1) VALUES ('" + HttpContext.Current.Session["FinID"] + "','" + gl_CODE + "','" + gl_NAME + "',CONVERT(DATE,GETDATE(),103),'" + nxt_SettleDT + "'," + gl_CLBal + ",'" + gl_TerminalID_Split[lupCNT] + "')");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        //activityLog.Write("clsExtractandUpload: on Executing- " + gl_QUERY.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                        count = 0;
                        //count = db.SqlCmd.ExecuteNonQuery();
                        count = Convert.ToInt32(objDayendProcess.GLSettlementProcess10(HttpContext.Current.Session["FinID"].ToString(), gl_CODE, gl_NAME, nxt_SettleDT, gl_CLBal, gl_TerminalID_Split[lupCNT]));
                        objDayendProcess.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.Dispose();
                        //db.SqlCommmandDispose();
                    }

                    //NEWLY ADDED ATMWISE OVERAGE DAYEND PROCESS
                    //gl_QUERY.Length = 0;
                    //gl_QUERY.Append("SELECT * FROM RECON_GL_MASTER WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND GL_NAME LIKE '%OVERAGE%'");
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    OracleDataReader drFetchGLDetails2 = objDayendProcess.Oracle_GLSettlementProcess11(HttpContext.Current.Session["FinID"].ToString());
                    while (drFetchGLDetails2.Read())
                    {
                        gl_CODE = drFetchGLDetails2["GL_CODE"].ToString();
                        gl_NAME = drFetchGLDetails2["GL_NAME"].ToString();
                        gl_TBLNAME = drFetchGLDetails2["GL_TBL_NAME"].ToString();
                    }
                    drFetchGLDetails2.Dispose();
                    drFetchGLDetails2.Close();
                    //db.SqlCommmandDispose();

                    //gl_QUERY.Length = 0;
                    //gl_QUERY.Append("SELECT DISTINCT RESERVE_1  FROM " + gl_TBLNAME + "  WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND TXN_SETTLED_DATE ='" + settleDT + "'");
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    OracleDataReader drFetchGLATMDet1 = objDayendProcess.Oracle_GLSettlementProcess12(HttpContext.Current.Session["FinID"].ToString(), gl_TBLNAME, settleDT);
                    while (drFetchGLATMDet1.Read())
                    {
                        gl_TerminalID = gl_TerminalID + "," + drFetchGLATMDet1[0].ToString();
                    }
                    drFetchGLATMDet1.Dispose();
                    drFetchGLATMDet1.Close();
                    //db.SqlCommmandDispose();

                    gl_TerminalID = gl_TerminalID.Substring(1);
                    gl_TerminalID_Split = gl_TerminalID.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                    for (int lupCNT = 0; lupCNT <= gl_TerminalID_Split.Length - 1; lupCNT++)
                    {
                        gl_OPBal = 0;
                        //gl_QUERY.Length = 0;
                        //gl_QUERY.Append("SELECT OPENING_BALANCE FROM RECON_GL_BALANCE WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND GL_CODE = " + gl_CODE + " AND TXN_SETTLED_DATE = '" + settleDT + "' AND RESERVE_1 = '" + gl_TerminalID_Split[lupCNT] + "'");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        OracleDataReader drFetchGLBalance = objDayendProcess.Oracle_GLSettlementProcess13(HttpContext.Current.Session["FinID"].ToString(), gl_CODE, settleDT, gl_TerminalID_Split[lupCNT]);
                        drFetchGLBalance.Read();
                        if (drFetchGLBalance.HasRows)
                        { gl_OPBal = Convert.ToDouble(drFetchGLBalance["OPENING_BALANCE"].ToString()); }
                        drFetchGLBalance.Dispose();
                        drFetchGLBalance.Close();
                        //db.SqlCommmandDispose();

                        tot_DR_cnt = 0;
                        tot_CR_cnt = 0;
                        tot_DR_amt = 0;
                        tot_CR_amt = 0;

                        //gl_QUERY.Length = 0;
                        //gl_QUERY.Append("SELECT COUNT(DEBIT), SUM(DEBIT), COUNT(CREDIT),SUM(CREDIT) FROM " + gl_TBLNAME + " WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND TXN_SETTLED_DATE = '" + settleDT + "' AND RESERVE_1 = '" + gl_TerminalID_Split[lupCNT] + "' GROUP BY TXN_SETTLED_DATE,RESERVE_1");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        OracleDataReader drFetchGLBal = objDayendProcess.Oracle_GLSettlementProcess14(HttpContext.Current.Session["FinID"].ToString(), gl_TBLNAME, settleDT, gl_TerminalID_Split[lupCNT]);
                        drFetchGLBal.Read();
                        if (drFetchGLBal.HasRows)
                        {
                            tot_DR_cnt = Convert.ToDouble(drFetchGLBal[0].ToString());
                            tot_DR_amt = Convert.ToDouble(drFetchGLBal[1].ToString());
                            tot_CR_cnt = Convert.ToDouble(drFetchGLBal[2].ToString());
                            tot_CR_amt = Convert.ToDouble(drFetchGLBal[3].ToString());
                        }
                        drFetchGLBal.Dispose();
                        drFetchGLBal.Close();
                        //db.SqlCommmandDispose();

                        gl_CLBal = gl_OPBal + tot_CR_amt - tot_DR_amt;

                        //gl_QUERY.Length = 0;
                        //gl_QUERY.Append("UPDATE RECON_GL_BALANCE SET TOTAL_DEBIT_COUNT = " + tot_DR_cnt + ", TOTAL_DEBIT_AMOUNT = " + tot_DR_amt + ", TOTAL_CREDIT_COUNT = " + tot_CR_cnt + ", TOTAL_CREDIT_AMOUNT = " + tot_CR_amt + ", CLOSING_BALANCE = " + gl_CLBal + " WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND GL_CODE = " + gl_CODE + " AND TXN_SETTLED_DATE = '" + settleDT + "' AND RESERVE_1 = '" + gl_TerminalID_Split[lupCNT] + "'");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        //activityLog.Write("clsExtractandUpload: on Executing- " + gl_QUERY.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                        count = 0;
                        //count = db.SqlCmd.ExecuteNonQuery();
                        count = Convert.ToInt32(objDayendProcess.GLSettlementProcess15(HttpContext.Current.Session["FinID"].ToString(), tot_DR_cnt, tot_DR_amt, tot_CR_cnt, tot_CR_amt, gl_CLBal, gl_CODE, settleDT, gl_TerminalID_Split[lupCNT]));
                        objDayendProcess.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.Dispose();

                        //gl_QUERY.Length = 0;
                        //gl_QUERY.Append("INSERT INTO RECON_GL_BALANCE (FIN_ID,GL_CODE,GL_ACCOUNT_NAME,POSTING_DATE,TXN_SETTLED_DATE,OPENING_BALANCE,RESERVE_1) VALUES ('" + HttpContext.Current.Session["FinID"] + "','" + gl_CODE + "','" + gl_NAME + "',CONVERT(DATE,GETDATE(),103),'" + nxt_SettleDT + "'," + gl_CLBal + ",'" + gl_TerminalID_Split[lupCNT] + "')");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        //activityLog.Write("clsExtractandUpload: on Executing- " + gl_QUERY.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                        count = 0;
                        //count = db.SqlCmd.ExecuteNonQuery();
                        count = Convert.ToInt32(objDayendProcess.GLSettlementProcess16(HttpContext.Current.Session["FinID"].ToString(), gl_CODE, gl_NAME, nxt_SettleDT, gl_CLBal, gl_TerminalID_Split[lupCNT]));
                        objDayendProcess.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.Dispose();
                    }
                    //----------------

                    return true;
                }
                else
                {
                    //db.SqlCmd.CommandText = "SELECT * FROM RECON_GL_MASTER WHERE FIN_ID='" + Session["FinID"].ToString() + "' AND GL_NAME NOT LIKE '%CASH_IN_ATM%' AND GL_NAME NOT LIKE '%OVERAGE%' ";
                    SqlDataReader drFetchGLDetails = objDayendProcess.GLSettlementProcess(HttpContext.Current.Session["FinID"].ToString());
                    while (drFetchGLDetails.Read())
                    {
                        gl_CODE = gl_CODE + "," + drFetchGLDetails["GL_CODE"].ToString();
                        gl_NAME = gl_NAME + "," + drFetchGLDetails["GL_NAME"].ToString();
                        gl_TBLNAME = gl_TBLNAME + "," + drFetchGLDetails["GL_TBL_NAME"].ToString();
                    }
                    drFetchGLDetails.Dispose();
                    drFetchGLDetails.Close();
                    //db.SqlCommmandDispose();

                    gl_CODE = gl_CODE.Substring(1);
                    gl_NAME = gl_NAME.Substring(1);
                    gl_TBLNAME = gl_TBLNAME.Substring(1);

                    gl_CODE_Split = gl_CODE.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    gl_NAME_Split = gl_NAME.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    gl_TBLNAME_Split = gl_TBLNAME.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                    for (int lupCNT = 0; lupCNT <= gl_CODE_Split.Length - 1; lupCNT++)
                    {
                        gl_OPBal = 0;
                        gl_QUERY.Length = 0;
                        //gl_QUERY.Append("SELECT OPENING_BALANCE FROM RECON_GL_BALANCE WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND GL_CODE = " + gl_CODE_Split[lupCNT] + " AND TXN_SETTLED_DATE = '" + settleDT + "'");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        SqlDataReader drFetchGLBalance = objDayendProcess.GLSettlementProcess1(HttpContext.Current.Session["FinID"].ToString(), gl_CODE_Split[lupCNT], settleDT);
                        drFetchGLBalance.Read();
                        if (drFetchGLBalance.HasRows)
                        { gl_OPBal = Convert.ToDouble(drFetchGLBalance["OPENING_BALANCE"].ToString()); }
                        drFetchGLBalance.Dispose();
                        drFetchGLBalance.Close();
                        //db.SqlCommmandDispose();

                        tot_DR_cnt = 0;
                        tot_CR_cnt = 0;
                        tot_DR_amt = 0;
                        tot_CR_amt = 0;

                        gl_QUERY.Length = 0;
                        //gl_QUERY.Append("SELECT COUNT(DEBIT), SUM(DEBIT), COUNT(CREDIT),SUM(CREDIT) FROM " + gl_TBLNAME_Split[lupCNT] + " WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND  TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY TXN_SETTLED_DATE");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        SqlDataReader drFetchGLBal = objDayendProcess.GLSettlementProcess2(HttpContext.Current.Session["FinID"].ToString(), gl_TBLNAME_Split[lupCNT], settleDT);
                        drFetchGLBal.Read();
                        if (drFetchGLBal.HasRows)
                        {
                            tot_DR_cnt = Convert.ToDouble(drFetchGLBal[0].ToString());
                            tot_DR_amt = Convert.ToDouble(drFetchGLBal[1].ToString());
                            tot_CR_cnt = Convert.ToDouble(drFetchGLBal[2].ToString());
                            tot_CR_amt = Convert.ToDouble(drFetchGLBal[3].ToString());
                        }
                        drFetchGLBal.Dispose();
                        drFetchGLBal.Close();
                        //db.SqlCommmandDispose();

                        gl_CLBal = gl_OPBal + tot_CR_amt - tot_DR_amt;

                        //gl_QUERY.Length = 0;
                        //gl_QUERY.Append("UPDATE RECON_GL_BALANCE SET TOTAL_DEBIT_COUNT = " + tot_DR_cnt + ", TOTAL_DEBIT_AMOUNT = " + tot_DR_amt + ", TOTAL_CREDIT_COUNT = " + tot_CR_cnt + ", TOTAL_CREDIT_AMOUNT = " + tot_CR_amt + ", CLOSING_BALANCE = " + gl_CLBal + " WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND GL_CODE = " + gl_CODE_Split[lupCNT] + " AND TXN_SETTLED_DATE = '" + settleDT + "'");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        //objDayendProcess.Write("clsExtractandUpload: on Executing- " + gl_QUERY.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                        count = 0;
                        //count = db.SqlCmd.ExecuteNonQuery();
                        //count = Convert.ToInt32(objDayendProcess.GLSettlementProcess5(HttpContext.Current.Session["FinID"].ToString(), tot_DR_cnt, tot_DR_amt, tot_CR_cnt, tot_DR_amt, gl_CLBal, gl_CODE_Split[lupCNT], settleDT));
                        objDayendProcess.GLSettlementProcess5(HttpContext.Current.Session["FinID"].ToString(), tot_DR_cnt, tot_DR_amt, tot_CR_cnt, tot_DR_amt, gl_CLBal, gl_CODE_Split[lupCNT], settleDT);
                        objDayendProcess.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.Dispose();
                        //db.SqlCommmandDispose();

                        //gl_QUERY.Length = 0;
                        //gl_QUERY.Append("INSERT INTO RECON_GL_BALANCE (FIN_ID,GL_CODE,GL_ACCOUNT_NAME,POSTING_DATE,TXN_SETTLED_DATE,OPENING_BALANCE) VALUES ('" + HttpContext.Current.Session["FinID"] + "','" + gl_CODE_Split[lupCNT] + "','" + gl_NAME_Split[lupCNT] + "',CONVERT(DATE,GETDATE(),103),'" + nxt_SettleDT + "'," + gl_CLBal + ")");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        //objDayendProcess.Write("clsExtractandUpload: on Executing- " + gl_QUERY.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                        count = 0;
                        //count = db.SqlCmd.ExecuteNonQuery();
                        //count = Convert.ToInt32(objDayendProcess.GLSettlementProcess6(HttpContext.Current.Session["FinID"].ToString(), gl_CODE_Split[lupCNT].ToString().Trim(), gl_NAME_Split[lupCNT].ToString().Trim(), Microsoft.VisualBasic.Strings.Format("dd-MMM-yy"), nxt_SettleDT, gl_CLBal.ToString().Trim()));
                        //objDayendProcess.GLSettlementProcess6(HttpContext.Current.Session["FinID"].ToString(), gl_CODE_Split[lupCNT].ToString().Trim(), gl_NAME_Split[lupCNT].ToString().Trim(), Microsoft.VisualBasic.Strings.Format("dd-MMM-yy"), nxt_SettleDT, gl_CLBal.ToString().Trim());
                        objDayendProcess.GLSettlementProcesss6(HttpContext.Current.Session["FinID"].ToString(), gl_CODE_Split[lupCNT].ToString(), gl_NAME_Split[lupCNT].ToString(), DateTime.Now.ToString("dd-MMM-yy"), nxt_SettleDT.ToString(), gl_CLBal.ToString());
                        objDayendProcess.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.Dispose();
                        //db.SqlCommmandDispose();
                    }

                    gl_CODE = "";
                    gl_NAME = "";
                    gl_TBLNAME = "";

                    //gl_QUERY.Length = 0;
                    //gl_QUERY.Append("SELECT * FROM RECON_GL_MASTER WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND GL_NAME LIKE '%CASH_IN_ATM%'");
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    SqlDataReader drFetchGLDetails1 = objDayendProcess.GLSettlementProcess5(HttpContext.Current.Session["FinID"].ToString());
                    while (drFetchGLDetails1.Read())
                    {
                        gl_CODE = drFetchGLDetails1["GL_CODE"].ToString();
                        gl_NAME = drFetchGLDetails1["GL_NAME"].ToString();
                        gl_TBLNAME = drFetchGLDetails1["GL_TBL_NAME"].ToString();
                    }
                    drFetchGLDetails1.Dispose();
                    drFetchGLDetails1.Close();
                    //db.SqlCommmandDispose();

                    //gl_QUERY.Length = 0;
                    //gl_QUERY.Append("SELECT DISTINCT TXN_DETAILS_MEMBER FROM " + gl_TBLNAME + " WHERE TXN_SETTLED_DATE ='" + settleDT + "'");
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    SqlDataReader drFetchGLATMDet = objDayendProcess.GLSettlementProcess6(gl_TBLNAME, settleDT);
                    while (drFetchGLATMDet.Read())
                    {
                        gl_TerminalID = gl_TerminalID + "," + drFetchGLATMDet[0].ToString();
                    }
                    drFetchGLATMDet.Dispose();
                    drFetchGLATMDet.Close();
                    //db.SqlCommmandDispose();


                    if (gl_TerminalID.ToString() == "")
                    {
                    }
                    else
                    {
                        gl_TerminalID = gl_TerminalID.Substring(1);
                    }
                    gl_TerminalID_Split = gl_TerminalID.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                    for (int lupCNT = 0; lupCNT <= gl_TerminalID_Split.Length - 1; lupCNT++)
                    {
                        gl_OPBal = 0;
                        //gl_QUERY.Length = 0;
                        //gl_QUERY.Append("SELECT OPENING_BALANCE FROM RECON_GL_BALANCE WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND GL_CODE = " + gl_CODE + " AND TXN_SETTLED_DATE = '" + settleDT + "' AND RESERVE_1 = '" + gl_TerminalID_Split[lupCNT] + "'");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        SqlDataReader drFetchGLBalance = objDayendProcess.GLSettlementProcess7(HttpContext.Current.Session["FinID"].ToString(), gl_CODE, settleDT, gl_TerminalID_Split[lupCNT]);
                        drFetchGLBalance.Read();
                        if (drFetchGLBalance.HasRows)
                        { gl_OPBal = Convert.ToDouble(drFetchGLBalance["OPENING_BALANCE"].ToString()); }
                        drFetchGLBalance.Dispose();
                        drFetchGLBalance.Close();
                        //db.SqlCommmandDispose();

                        tot_DR_cnt = 0;
                        tot_CR_cnt = 0;
                        tot_DR_amt = 0;
                        tot_CR_amt = 0;

                        //gl_QUERY.Length = 0;
                        //gl_QUERY.Append("SELECT COUNT(DEBIT), SUM(DEBIT), COUNT(CREDIT),SUM(CREDIT) FROM " + gl_TBLNAME + " WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND TXN_SETTLED_DATE = '" + settleDT + "' AND TXN_DETAILS_MEMBER = '" + gl_TerminalID_Split[lupCNT] + "' GROUP BY TXN_SETTLED_DATE,TXN_DETAILS_MEMBER");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        SqlDataReader drFetchGLBal = objDayendProcess.GLSettlementProcess8(HttpContext.Current.Session["FinID"].ToString(), gl_TBLNAME, settleDT, gl_TerminalID_Split[lupCNT]);
                        drFetchGLBal.Read();
                        if (drFetchGLBal.HasRows)
                        {
                            tot_DR_cnt = Convert.ToDouble(drFetchGLBal[0].ToString());
                            tot_DR_amt = Convert.ToDouble(drFetchGLBal[1].ToString());
                            tot_CR_cnt = Convert.ToDouble(drFetchGLBal[2].ToString());
                            tot_CR_amt = Convert.ToDouble(drFetchGLBal[3].ToString());
                        }
                        drFetchGLBal.Dispose();
                        drFetchGLBal.Close();
                        //db.SqlCommmandDispose();

                        gl_CLBal = gl_OPBal + tot_CR_amt - tot_DR_amt;

                        //gl_QUERY.Length = 0;
                        //gl_QUERY.Append("UPDATE RECON_GL_BALANCE SET TOTAL_DEBIT_COUNT = " + tot_DR_cnt + ", TOTAL_DEBIT_AMOUNT = " + tot_DR_amt + ", TOTAL_CREDIT_COUNT = " + tot_CR_cnt + ", TOTAL_CREDIT_AMOUNT = " + tot_CR_amt + ", CLOSING_BALANCE = " + gl_CLBal + " WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND GL_CODE = " + gl_CODE + " AND TXN_SETTLED_DATE = '" + settleDT + "' AND RESERVE_1 = '" + gl_TerminalID_Split[lupCNT] + "'");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        //activityLog.Write("clsExtractandUpload: on Executing- " + gl_QUERY.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                        count = 0;
                        //count = db.SqlCmd.ExecuteNonQuery();
                        count = Convert.ToInt32(objDayendProcess.GLSettlementProcess9(HttpContext.Current.Session["FinID"].ToString(), tot_DR_cnt, tot_DR_amt, tot_CR_cnt, tot_CR_amt, gl_CLBal, gl_CODE, settleDT, gl_TerminalID_Split[lupCNT]));
                        objDayendProcess.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.Dispose();
                        //db.SqlCommmandDispose();

                        //gl_QUERY.Length = 0;
                        //gl_QUERY.Append("INSERT INTO RECON_GL_BALANCE (FIN_ID,GL_CODE,GL_ACCOUNT_NAME,POSTING_DATE,TXN_SETTLED_DATE,OPENING_BALANCE,RESERVE_1) VALUES ('" + HttpContext.Current.Session["FinID"] + "','" + gl_CODE + "','" + gl_NAME + "',CONVERT(DATE,GETDATE(),103),'" + nxt_SettleDT + "'," + gl_CLBal + ",'" + gl_TerminalID_Split[lupCNT] + "')");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        //activityLog.Write("clsExtractandUpload: on Executing- " + gl_QUERY.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                        count = 0;
                        //count = db.SqlCmd.ExecuteNonQuery();
                        count = Convert.ToInt32(objDayendProcess.GLSettlementProcess10(HttpContext.Current.Session["FinID"].ToString(), gl_CODE, gl_NAME, nxt_SettleDT, gl_CLBal, gl_TerminalID_Split[lupCNT]));
                        objDayendProcess.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.Dispose();
                        //db.SqlCommmandDispose();
                    }

                    //NEWLY ADDED ATMWISE OVERAGE DAYEND PROCESS
                    //gl_QUERY.Length = 0;
                    //gl_QUERY.Append("SELECT * FROM RECON_GL_MASTER WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND GL_NAME LIKE '%OVERAGE%'");
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    SqlDataReader drFetchGLDetails2 = objDayendProcess.GLSettlementProcess11(HttpContext.Current.Session["FinID"].ToString());
                    while (drFetchGLDetails2.Read())
                    {
                        gl_CODE = drFetchGLDetails2["GL_CODE"].ToString();
                        gl_NAME = drFetchGLDetails2["GL_NAME"].ToString();
                        gl_TBLNAME = drFetchGLDetails2["GL_TBL_NAME"].ToString();
                    }
                    drFetchGLDetails2.Dispose();
                    drFetchGLDetails2.Close();
                    //db.SqlCommmandDispose();

                    //gl_QUERY.Length = 0;
                    //gl_QUERY.Append("SELECT DISTINCT RESERVE_1  FROM " + gl_TBLNAME + "  WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND TXN_SETTLED_DATE ='" + settleDT + "'");
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    SqlDataReader drFetchGLATMDet1 = objDayendProcess.GLSettlementProcess12(HttpContext.Current.Session["FinID"].ToString(), gl_TBLNAME, settleDT);
                    while (drFetchGLATMDet1.Read())
                    {
                        gl_TerminalID = gl_TerminalID + "," + drFetchGLATMDet1[0].ToString();
                    }
                    drFetchGLATMDet1.Dispose();
                    drFetchGLATMDet1.Close();
                    //db.SqlCommmandDispose();

                    if (gl_TerminalID.ToString() == "")
                    {
                    }
                    else
                    {
                        gl_TerminalID = gl_TerminalID.Substring(1);
                    }
                    gl_TerminalID_Split = gl_TerminalID.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                    for (int lupCNT = 0; lupCNT <= gl_TerminalID_Split.Length - 1; lupCNT++)
                    {
                        gl_OPBal = 0;
                        //gl_QUERY.Length = 0;
                        //gl_QUERY.Append("SELECT OPENING_BALANCE FROM RECON_GL_BALANCE WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND GL_CODE = " + gl_CODE + " AND TXN_SETTLED_DATE = '" + settleDT + "' AND RESERVE_1 = '" + gl_TerminalID_Split[lupCNT] + "'");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        SqlDataReader drFetchGLBalance = objDayendProcess.GLSettlementProcess13(HttpContext.Current.Session["FinID"].ToString(), gl_CODE, settleDT, gl_TerminalID_Split[lupCNT]);
                        drFetchGLBalance.Read();
                        if (drFetchGLBalance.HasRows)
                        { gl_OPBal = Convert.ToDouble(drFetchGLBalance["OPENING_BALANCE"].ToString()); }
                        drFetchGLBalance.Dispose();
                        drFetchGLBalance.Close();
                        //db.SqlCommmandDispose();

                        tot_DR_cnt = 0;
                        tot_CR_cnt = 0;
                        tot_DR_amt = 0;
                        tot_CR_amt = 0;

                        //gl_QUERY.Length = 0;
                        //gl_QUERY.Append("SELECT COUNT(DEBIT), SUM(DEBIT), COUNT(CREDIT),SUM(CREDIT) FROM " + gl_TBLNAME + " WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND TXN_SETTLED_DATE = '" + settleDT + "' AND RESERVE_1 = '" + gl_TerminalID_Split[lupCNT] + "' GROUP BY TXN_SETTLED_DATE,RESERVE_1");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        SqlDataReader drFetchGLBal = objDayendProcess.GLSettlementProcess14(HttpContext.Current.Session["FinID"].ToString(), gl_TBLNAME, settleDT, gl_TerminalID_Split[lupCNT]);
                        drFetchGLBal.Read();
                        if (drFetchGLBal.HasRows)
                        {
                            tot_DR_cnt = Convert.ToDouble(drFetchGLBal[0].ToString());
                            tot_DR_amt = Convert.ToDouble(drFetchGLBal[1].ToString());
                            tot_CR_cnt = Convert.ToDouble(drFetchGLBal[2].ToString());
                            tot_CR_amt = Convert.ToDouble(drFetchGLBal[3].ToString());
                        }
                        drFetchGLBal.Dispose();
                        drFetchGLBal.Close();
                        //db.SqlCommmandDispose();

                        gl_CLBal = gl_OPBal + tot_CR_amt - tot_DR_amt;

                        //gl_QUERY.Length = 0;
                        //gl_QUERY.Append("UPDATE RECON_GL_BALANCE SET TOTAL_DEBIT_COUNT = " + tot_DR_cnt + ", TOTAL_DEBIT_AMOUNT = " + tot_DR_amt + ", TOTAL_CREDIT_COUNT = " + tot_CR_cnt + ", TOTAL_CREDIT_AMOUNT = " + tot_CR_amt + ", CLOSING_BALANCE = " + gl_CLBal + " WHERE  FIN_ID='" + Session["FinID"].ToString() + "' AND GL_CODE = " + gl_CODE + " AND TXN_SETTLED_DATE = '" + settleDT + "' AND RESERVE_1 = '" + gl_TerminalID_Split[lupCNT] + "'");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        //activityLog.Write("clsExtractandUpload: on Executing- " + gl_QUERY.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                        count = 0;
                        //count = db.SqlCmd.ExecuteNonQuery();
                        count = Convert.ToInt32(objDayendProcess.GLSettlementProcess15(HttpContext.Current.Session["FinID"].ToString(), tot_DR_cnt, tot_DR_amt, tot_CR_cnt, tot_CR_amt, gl_CLBal, gl_CODE, settleDT, gl_TerminalID_Split[lupCNT]));
                        objDayendProcess.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.Dispose();

                        //gl_QUERY.Length = 0;
                        //gl_QUERY.Append("INSERT INTO RECON_GL_BALANCE (FIN_ID,GL_CODE,GL_ACCOUNT_NAME,POSTING_DATE,TXN_SETTLED_DATE,OPENING_BALANCE,RESERVE_1) VALUES ('" + HttpContext.Current.Session["FinID"] + "','" + gl_CODE + "','" + gl_NAME + "',CONVERT(DATE,GETDATE(),103),'" + nxt_SettleDT + "'," + gl_CLBal + ",'" + gl_TerminalID_Split[lupCNT] + "')");
                        //db.SqlCmd.CommandText = gl_QUERY.ToString();
                        //activityLog.Write("clsExtractandUpload: on Executing- " + gl_QUERY.ToString(), HttpContext.Current.Session["LogFileName"].ToString());
                        count = 0;
                        //count = db.SqlCmd.ExecuteNonQuery();
                        count = Convert.ToInt32(objDayendProcess.GLSettlementProcess16(HttpContext.Current.Session["FinID"].ToString(), gl_CODE, gl_NAME, nxt_SettleDT, gl_CLBal, gl_TerminalID_Split[lupCNT]));
                        objDayendProcess.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.Dispose();
                    }
                    //----------------

                    return true;
                }
            }
            catch (Exception ex)
            {
                objDayendProcess.Write("DEP : Exception: " + ex.Message, HttpContext.Current.Session["LogFileName"].ToString());
                return false;
            }
            finally
            { }
        }
        public Boolean FSSReportSettleProcess(string settleDT)
        {
            StringBuilder gl_QUERY = new StringBuilder();
            string FinID = Session["FinID"].ToString();
            string headerLine = string.Empty;
            string footerLine = string.Empty;
            string recordLine = string.Empty;
            string writeLine = string.Empty;
            string gl_AcctNo = string.Empty;
            string gl_DRCR_flag = string.Empty;
            string gl_Narration = string.Empty;
            string gl_procDT = string.Empty;
            string gl_FileDT = string.Empty;
            string disputeId = string.Empty;
            string TBLName = string.Empty;
            DateTime dt;
            bool gl_headerFlag = false;
            //int count = 0;
            Int32 LupCnt = 0;

            try
            {
                //db.SqlConnectionOpen();
                headerLine = "                                          A B C  B A N K";
                headerLine = headerLine + "\n" + "                                       Account Summary of Manual Transactions" + "\n\n";
                headerLine = headerLine + "--------------------------------------------------------------------------------------------------------------" + "\n";
                headerLine = headerLine + "|S.NO |Account No      |Debit/Credit  |Amount             |Settled Date  |Narration                          |" + "\n";
                headerLine = headerLine + "--------------------------------------------------------------------------------------------------------------" + "";

                objDayendProcess.Write("Day End Process - Forming Header " + settleDT, Session["LogFileName"].ToString());

                footerLine = footerLine + "--------------------------------------------------------------------------------------------------------------" + "\n";
                footerLine = footerLine + "\n\n";
                footerLine = footerLine + "                         *************     END OF REPORT    *************";
                objDayendProcess.Write("Day End Process - Forming Footer " + settleDT, Session["LogFileName"].ToString());

                objDayendProcess.Write("Day End Process - Fetching GL Account" + settleDT, Session["LogFileName"].ToString());



                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    //Oracle Connection source Start here
                    //FETCHING RBI NFS SETTLEMENT GL ACCOUNT NUMBER
                    gl_QUERY.Length = 0;
                    //gl_QUERY.Append("SELECT GL_CODE,GL_ACCOUNT_NO FROM RECON_GL_MASTER WHERE FIN_ID='" + FinID + "' AND GL_NAME = 'RBI_NFS_SETTLEMENT'");
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    OracleDataReader drGLAcctNo = objDayendProcess.Oracle_FSSReportSettleProcess(HttpContext.Current.Session["FinID"].ToString());
                    while (drGLAcctNo.Read())
                    {
                        gl_AcctNo = drGLAcctNo["GL_ACCOUNT_NO"].ToString();
                    }
                    drGLAcctNo.Close();
                    drGLAcctNo.Dispose();
                    //db.SqlCommmandDispose();

                    if (gl_AcctNo.Trim() == "")
                    {
                        gl_AcctNo = "17351040030007";
                    }
                    objDayendProcess.Write("Day End Process - NFSACQTTUM" + settleDT, Session["LogFileName"].ToString());
                    //TTUM - NFS_RBI_SETTLEMENT A/C
                    gl_QUERY.Length = 0;
                    ////gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_SETTLED_DATE, SUM(AMOUNT_SOURCE),COUNT(AMOUNT_SOURCE) FROM MEMBER_HIST_VIEW WHERE ACQ_ISS_FLAG = 'A' AND MESSAGE_TYPE_INDICATOR LIKE '04%' AND MEM_RESPONSE_CODE IN (0,26) AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY  TXN_SETTLED_DATE ");
                    //gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_SETTLED_DATE, SUM(AMOUNT_SETTLEMENT),COUNT(AMOUNT_SETTLEMENT) FROM MEMBER_TTUM_F4 WHERE FIN_ID='" + FinID + "' AND ACQ_ISS_FLAG = 'A' AND MEM_RESPONSE_CODE IN (0,26) AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY  TXN_SETTLED_DATE ");
                    ////activityLog.Write("SELECT CONVERT(DATE,GETDATE(),103), TXN_SETTLED_DATE, SUM(AMOUNT_SETTLEMENT),COUNT(AMOUNT_SETTLEMENT) FROM MEMBER_TTUM_F4 WHERE ACQ_ISS_FLAG = 'A' AND MEM_RESPONSE_CODE IN (0,26) AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY  TXN_SETTLED_DATE" + settleDT, Session["LogFileName"].ToString());
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    //objDayendProcess.Write(db.SqlCmd.CommandText, Session["LogFileName"].ToString());

                    OracleDataReader drMapColumns = objDayendProcess.Oracle_FSSReportSettleProcess1(HttpContext.Current.Session["FinID"].ToString(), settleDT);
                    while (drMapColumns.Read())
                    {
                        LupCnt = LupCnt + 1;
                        gl_DRCR_flag = "D";
                        dt = Convert.ToDateTime(drMapColumns[0].ToString());
                        objDayendProcess.Write("Day End Process - " + dt.ToString("dd-MMM-yy"), Session["LogFileName"].ToString());
                        gl_procDT = dt.ToString("dd-MMM-yy");
                        gl_FileDT = dt.ToString("ddMMyy") + EJDateConversion("dd-MMM-yy", settleDT, "yyMMdd");
                        objDayendProcess.Write("Day End Process - " + gl_FileDT, Session["LogFileName"].ToString());
                        gl_Narration = "ACQ ATM NFS SETTLEMENT DT." + EJDateConversion("dd/MMM/yyyy", settleDT, "yyMMdd");
                        objDayendProcess.Write("Day End Process - " + gl_Narration, Session["LogFileName"].ToString());
                        writeLine = "|" + LupCnt.ToString().PadRight(5, ' ') + "|" + gl_AcctNo.ToString().PadRight(16, ' ') + "|" + gl_DRCR_flag.PadRight(14, ' ') + "|" + drMapColumns[2].ToString().PadRight(19, ' ') + "|" + gl_procDT.PadRight(14, ' ') + "|" + gl_Narration.PadRight(35, ' ') + "|\n";
                        objDayendProcess.Write("Day End Process - " + writeLine, Session["LogFileName"].ToString());
                    }
                    drMapColumns.Close();
                    drMapColumns.Dispose();
                    //db.SqlCommmandDispose();

                    objDayendProcess.Write("Day End Process - Writing File Starts", Session["LogFileName"].ToString());
                    if (writeLine.Length != 0)
                    {
                        objDayendProcess.Write("Day End Process - Writing Header Starts" + gl_FileDT + "_" + settleDT, Session["LogFileName"].ToString());
                        writeRECORD(headerLine, "CGS_ACQTTUM_" + gl_FileDT + ".TXT");
                        //writeRECORD(headerLine, "TATA_ACQTTUM_" + gl_FileDT + ".TXT");
                        objDayendProcess.Write("Day End Process - Writing Header Completed" + gl_FileDT + "_" + settleDT, Session["LogFileName"].ToString());
                        objDayendProcess.Write("Day End Process - Writing Detail Starts" + gl_FileDT + "_" + settleDT, Session["LogFileName"].ToString());
                        writeRECORD(writeLine, "CGS_ACQTTUM_" + gl_FileDT + ".TXT");
                        //writeRECORD(writeLine, "TATA_ACQTTUM_" + gl_FileDT + ".TXT");
                        objDayendProcess.Write("Day End Process - Writing Detail Completed" + gl_FileDT + "_" + settleDT, Session["LogFileName"].ToString());
                        objDayendProcess.Write("Day End Process - Writing Footer Starts" + gl_FileDT + "_" + settleDT, Session["LogFileName"].ToString());
                        writeRECORD(footerLine, "CGS_ACQTTUM_" + gl_FileDT + ".TXT");
                        //writeRECORD(footerLine, "TATA_ACQTTUM_" + gl_FileDT + ".TXT");
                        objDayendProcess.Write("Day End Process - Writing Footer Completed" + gl_FileDT + "_" + settleDT, Session["LogFileName"].ToString());
                    }
                    writeLine = string.Empty;

                    objDayendProcess.Write("Day End Process - Writing File Completed", Session["LogFileName"].ToString());
                    objDayendProcess.Write("Day End Process " + writeLine, Session["LogFileName"].ToString());

                    //Added by Bala 22Mar12 - Based on Bank Required(Sushant Required)
                    //TTUM - CHBK APPROVED A/C
                    objDayendProcess.Write("Day End Process -  CHBK APPROVED TTUM" + settleDT, Session["LogFileName"].ToString());
                    gl_QUERY.Length = 0;
                    LupCnt = 0;
                    disputeId = string.Empty;
                    TBLName = string.Empty;

                    //gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE FIN_ID='" + FinID + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 1 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 1 AND DISPUTE_STATUS = 1 AND DC_NO = 'A' )");
                    gl_headerFlag = false;
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    OracleDataReader drMapChbkRep = objDayendProcess.Oracle_FSSReportSettleProcess2(HttpContext.Current.Session["FinID"].ToString(), settleDT);
                    while (drMapChbkRep.Read())
                    {
                        objDayendProcess.Write("Day End Process - RECORD FoUND", Session["LogFileName"].ToString());
                        LupCnt = LupCnt + 1;
                        gl_DRCR_flag = "D";
                        //dt = Convert.ToDateTime(drMapColumns[0].ToString());
                        dt = Convert.ToDateTime(drMapChbkRep[0].ToString());
                        gl_procDT = gl_procDT = dt.ToString("dd-MMM-yy");
                        gl_FileDT = dt.ToString("ddMMyy") + EJDateConversion("dd-MMM-yy", settleDT, "yyMMdd");
                        gl_Narration = "CBKACPT TXN NO." + drMapChbkRep["REFNUM"].ToString() + "DT." + EJDateConversion("dd/MM/yyyy", drMapChbkRep["TXN_DATE"].ToString().Replace("12:00:00", "").Replace("AM", "").Replace("PM", "").Trim(), "yyMMdd");
                        gl_Narration = gl_Narration + " BR " + drMapChbkRep[3].ToString();
                        if (gl_headerFlag == false)
                        {
                            writeRECORD(headerLine, "CGS_CBKACPT_" + gl_FileDT + ".TXT");
                            //writeRECORD(headerLine, "TATA_CBKACPT_" + gl_FileDT + ".TXT");
                            gl_headerFlag = true;
                        }
                        writeLine = "|" + LupCnt.ToString().PadRight(5, ' ') + "|" + gl_AcctNo.ToString().PadRight(16, ' ') + "|" + gl_DRCR_flag.PadRight(14, ' ') + "|" + drMapChbkRep[4].ToString().PadRight(19, ' ') + "|" + gl_procDT.PadRight(14, ' ') + "|" + gl_Narration.PadRight(35, ' ') + "|";
                        writeRECORD(writeLine, "CGS_CBKACPT_" + gl_FileDT + ".TXT");
                        //writeRECORD(writeLine, "TATA_CBKACPT_" + gl_FileDT + ".TXT");
                        disputeId = disputeId + "," + drMapChbkRep["DISPUTE_ID"].ToString();
                        TBLName = TBLName + "," + drMapChbkRep["STATUS_DISP_TBLNAME"].ToString();
                    }
                    drMapChbkRep.Close();
                    drMapChbkRep.Dispose();
                    //db.SqlCommmandDispose();

                    if (writeLine.Length != 0)
                    {
                        writeRECORD(footerLine, "CGS_CBKACPT_" + gl_FileDT + ".TXT");
                        //writeRECORD(footerLine, "TATA_CBKACPT_" + gl_FileDT + ".TXT");
                        disputeId = disputeId.Substring(1);
                        TBLName = TBLName.Substring(1);

                        string[] Split_DisputeID = disputeId.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        string[] Split_TblName = TBLName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                        for (int forLupCnt = 0; forLupCnt <= Split_DisputeID.Length - 1; forLupCnt++)
                        {
                            //gl_QUERY.Length = 0;
                            //gl_QUERY.Append("UPDATE " + Split_TblName[forLupCnt] + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + "TATA_CBKACPTTTUM_" + gl_FileDT + ".TXT' WHERE DISPUTE_ID = '" + Split_DisputeID[forLupCnt] + "'");
                            //db.SqlCmd.CommandText = gl_QUERY.ToString();
                            //activityLog.Write("clsExtractandUpload: on Executing- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                            //count = 0;
                            //count = db.SqlCmd.ExecuteNonQuery();
                            //activityLog.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                            //db.SqlCommmandDispose();
                            Msg = objDayendProcess.FSSReportSettleProcess_Update_Oracle(Split_TblName[forLupCnt], gl_FileDT, Split_DisputeID[forLupCnt]);
                        }

                        //db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "','" + settleDT.ToString().Trim() + "','" + "TATA_CBKACPT_" + gl_FileDT + ".TXT" + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                        //activityLog.Write("TTUM - " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.ExecuteNonQuery();
                        //db.SqlCommmandDispose();
                        Msg = objDayendProcess.FSSReportSettleProcess_Insert_Oracle(HttpContext.Current.Session["FinID"].ToString(), settleDT.ToString().Trim(), gl_FileDT,Microsoft.VisualBasic.Strings.Format("dd-MMM-yy") , Session["UserName"].ToString());
                    }
                    else
                    { objDayendProcess.Write("Day End Process - RECORD NOT FoUND", Session["LogFileName"].ToString()); }
                    writeLine = string.Empty;

                    //*********************************************************************************************

                    //TTUM - CREDITADJ A/C
                    objDayendProcess.Write("Day End Process -  CREDITADJ TTUM" + settleDT, Session["LogFileName"].ToString());
                    gl_QUERY.Length = 0;
                    LupCnt = 0;
                    disputeId = string.Empty;
                    //gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE FIN_ID='" + FinID + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 2 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 2 AND DISPUTE_STATUS = 1 AND DC_NO = 'A' )");
                    gl_headerFlag = false;
                    TBLName = "";
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    //activityLog.Write(db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                    OracleDataReader drMapCRADJ = objDayendProcess.Oracle_FSSReportSettleProcess3(HttpContext.Current.Session["FinID"].ToString(), settleDT);
                    while (drMapCRADJ.Read())
                    {
                        objDayendProcess.Write("Day End Process - RECORD FoUND", Session["LogFileName"].ToString());
                        LupCnt = LupCnt + 1;
                        gl_DRCR_flag = "C";
                        //dt = Convert.ToDateTime(drMapColumns[0].ToString());
                        dt = Convert.ToDateTime(drMapCRADJ[0].ToString());
                        gl_procDT = gl_procDT = dt.ToString("dd-MMM-yy");
                        gl_FileDT = dt.ToString("ddMMyy") + EJDateConversion("dd-MMM-yy", settleDT, "yyMMdd");
                        gl_Narration = "CRADJ TXN NO." + drMapCRADJ["REFNUM"].ToString() + "DT." + EJDateConversion("dd/MM/yyyy", drMapCRADJ["TXN_DATE"].ToString().Replace("12:00:00", "").Replace("AM", "").Replace("PM", "").Trim(), "yyMMdd");
                        gl_Narration = gl_Narration + " BR " + drMapCRADJ[3].ToString();
                        if (gl_headerFlag == false)
                        {
                            writeRECORD(headerLine, "CGS_CRADJ_" + gl_FileDT + ".TXT");
                            //writeRECORD(headerLine, "TATA_CRADJ_" + gl_FileDT + ".TXT");
                            gl_headerFlag = true;
                        }
                        writeLine = "|" + LupCnt.ToString().PadRight(5, ' ') + "|" + gl_AcctNo.ToString().PadRight(16, ' ') + "|" + gl_DRCR_flag.PadRight(14, ' ') + "|" + drMapCRADJ[4].ToString().PadRight(19, ' ') + "|" + gl_procDT.PadRight(14, ' ') + "|" + gl_Narration.PadRight(35, ' ') + "|";
                        writeRECORD(writeLine, "CGS_CRADJ_" + gl_FileDT + ".TXT");
                        //writeRECORD(writeLine, "TATA_CRADJ_" + gl_FileDT + ".TXT");
                        disputeId = disputeId + "," + drMapCRADJ["DISPUTE_ID"].ToString();
                        TBLName = TBLName + "," + drMapCRADJ["STATUS_DISP_TBLNAME"].ToString();
                    }
                    drMapCRADJ.Close();
                    drMapCRADJ.Dispose();
                    //db.SqlCommmandDispose();

                    if (writeLine.Length != 0)
                    {
                        writeRECORD(footerLine, "CGS_CRADJ_" + gl_FileDT + ".TXT");
                        //writeRECORD(footerLine, "TATA_CRADJ_" + gl_FileDT + ".TXT");
                        disputeId = disputeId.Substring(1);
                        TBLName = TBLName.Substring(1);

                        string[] Split_DisputeID = disputeId.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        string[] Split_TblName = TBLName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        //Split_DisputeID = disputeId.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        //Split_TblName = TBLName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                        for (int forLupCnt = 0; forLupCnt <= Split_DisputeID.Length - 1; forLupCnt++)
                        {
                            //gl_QUERY.Length = 0;
                            //gl_QUERY.Append("UPDATE " + Split_TblName[forLupCnt] + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + "TATA_CRADJ_" + gl_FileDT + ".TXT' WHERE FIN_ID='" + FinID + "' AND DISPUTE_ID = '" + Split_DisputeID[forLupCnt] + "'");
                            //db.SqlCmd.CommandText = gl_QUERY.ToString();
                            //activityLog.Write("clsExtractandUpload: on Executing- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                            //count = 0;
                            //count = db.SqlCmd.ExecuteNonQuery();
                            //activityLog.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                            //db.SqlCommmandDispose();
                            Msg = objDayendProcess.FSSReportSettleProcess_Update_Oracle1(HttpContext.Current.Session["FinID"].ToString(), Split_TblName[forLupCnt], gl_FileDT, Split_DisputeID[forLupCnt]);
                        }

                        //db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "','" + settleDT.ToString().Trim() + "','" + "TATA_CRADJ_" + gl_FileDT + ".TXT" + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                        //activityLog.Write("DEP - " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.ExecuteNonQuery();
                        //db.SqlCommmandDispose();
                    }
                    else
                    { objDayendProcess.Write("Day End Process - RECORD NOT FoUND", Session["LogFileName"].ToString()); }

                    writeLine = string.Empty;

                    //TTUM - CHBK DEBITADJ A/C
                    objDayendProcess.Write("Day End Process -  DEBITADJ TTUM" + settleDT, Session["LogFileName"].ToString());
                    gl_QUERY.Length = 0;
                    LupCnt = 0;
                    disputeId = string.Empty;
                    //TBLName = string.Empty;
                    gl_headerFlag = false;
                    TBLName = "";
                    //gl_QUERY.Append("SELECT  CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE DATE_OF_CLAIM = '" + settleDT + "' AND TYPE = 2 AND (TEXT_FILE_FLAG = 'N' OR TEXT_FILE_FLAG IS NULL) ");
                    //gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE FUND_TRN_DATE = '" + settleDT + "' AND TYPE = '3' AND TEXT_FILE_FLAG = 'Y'  AND FUND_FLAG = 'N' ");
                    //gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 3 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 3 AND DISPUTE_STATUS = 1 AND DC_NO = 'A' )");
                    //gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE ( DATE_OF_CLAIM=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 3 ) UNION ALL ");
                    //gl_QUERY.Append(" UNION ALL SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 3 )");

                    //gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE FIN_ID='" + FinID + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 3 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 3 AND DISPUTE_STATUS = 1 AND DC_NO = 'A' )");
                    //objDayendProcess.Write(gl_QUERY.ToString(), Session["LogFileName"].ToString());
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    OracleDataReader drMapDRADJ = objDayendProcess.Oracle_FSSReportSettleProcess4(HttpContext.Current.Session["FinID"].ToString(), settleDT);
                    while (drMapDRADJ.Read())
                    {
                        objDayendProcess.Write("Day End Process - RECORD FoUND", Session["LogFileName"].ToString());
                        LupCnt = LupCnt + 1;
                        gl_DRCR_flag = "D";
                        //dt = Convert.ToDateTime(drMapColumns[0].ToString());
                        dt = Convert.ToDateTime(drMapDRADJ[0].ToString());
                        gl_procDT = gl_procDT = dt.ToString("dd-MMM-yy");
                        gl_FileDT = dt.ToString("ddMMyy") + EJDateConversion("dd-MMM-yy", settleDT, "yyMMdd");
                        gl_Narration = "DRADJ TXN NO." + drMapDRADJ["REFNUM"].ToString() + "DT." + EJDateConversion("dd/MM/yyyy", drMapDRADJ["TXN_DATE"].ToString().Replace("12:00:00", "").Replace("AM", "").Replace("PM", "").Trim(), "yyMMdd");
                        gl_Narration = gl_Narration + " BR " + drMapDRADJ[3].ToString();

                        if (gl_headerFlag == true)
                        {
                            writeRECORD(headerLine, "CGS_DRADJ_" + gl_FileDT + ".TXT");
                            //writeRECORD(headerLine, "TATA_DRADJ_" + gl_FileDT + ".TXT");
                            gl_headerFlag = true;
                        }
                        writeLine = "|" + LupCnt.ToString().PadRight(5, ' ') + "|" + gl_AcctNo.ToString().PadRight(16, ' ') + "|" + gl_DRCR_flag.PadRight(14, ' ') + "|" + drMapDRADJ[4].ToString().PadRight(19, ' ') + "|" + gl_procDT.PadRight(14, ' ') + "|" + gl_Narration.PadRight(35, ' ') + "|";
                        writeRECORD(writeLine, "CGS_DRADJ_" + gl_FileDT + ".TXT");
                        //writeRECORD(writeLine, "TATA_DRADJ_" + gl_FileDT + ".TXT");
                        disputeId = disputeId + "," + drMapDRADJ["DISPUTE_ID"].ToString();
                        TBLName = TBLName + "," + drMapDRADJ["STATUS_DISP_TBLNAME"].ToString();
                    }
                    drMapDRADJ.Close();
                    drMapDRADJ.Dispose();
                    //db.SqlCommmandDispose();

                    if (writeLine.Length != 0)
                    {
                        writeRECORD(footerLine, "CGS_DRADJ_" + gl_procDT + ".TXT");
                        //writeRECORD(footerLine, "TATA_DRADJ_" + gl_procDT + ".TXT");

                        disputeId = disputeId.Substring(1);
                        TBLName = TBLName.Substring(1);

                        string[] Split_DisputeID = disputeId.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        string[] Split_TblName = TBLName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        //Split_DisputeID = disputeId.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        //Split_TblName = TBLName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                        for (int forLupCnt = 0; forLupCnt <= Split_DisputeID.Length - 1; forLupCnt++)
                        {
                            //gl_QUERY.Length = 0;
                            //gl_QUERY.Append("UPDATE " + Split_TblName[forLupCnt] + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + "TATA_DRADJ_" + gl_FileDT + ".TXT' WHERE FIN_ID='" + FinID + "' AND DISPUTE_ID = '" + Split_DisputeID[forLupCnt] + "'");
                            //db.SqlCmd.CommandText = gl_QUERY.ToString();
                            //activityLog.Write("clsExtractandUpload: on Executing- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                            //count = 0;
                            //count = db.SqlCmd.ExecuteNonQuery();
                            //activityLog.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                            //db.SqlCommmandDispose();
                            Msg = objDayendProcess.FSSReportSettleProcess_Update_Oracle2(HttpContext.Current.Session["FinID"].ToString(), Split_TblName[forLupCnt], gl_FileDT, Split_DisputeID[forLupCnt]);
                        }

                        //db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "','" + settleDT.ToString().Trim() + "','" + "TATA_DRADJ_" + gl_FileDT + ".TXT" + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                        //activityLog.Write("DEP - " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.ExecuteNonQuery();
                        //db.SqlCommmandDispose();
                    }
                    else
                    { objDayendProcess.Write("Day End Process - RECORD NOT FoUND", Session["LogFileName"].ToString()); }

                    writeLine = string.Empty;

                    //==========PRE-ARBITRATION=====03-04-2012======
                    //TTUM - PRE-ARBITRATION APPROVED A/C
                    objDayendProcess.Write("Day End Process - PRE-AR APPROVED TTUM" + settleDT, Session["LogFileName"].ToString());
                    gl_QUERY.Length = 0;
                    LupCnt = 0;
                    disputeId = string.Empty;
                    TBLName = string.Empty;
                    string FSS_File_Name = "";

                    //gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE FIN_ID='" + FinID + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 8 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 8 AND DISPUTE_STATUS = 1 AND DC_NO = 'A' )");
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    OracleDataReader drMapChbkRep1 = objDayendProcess.Oracle_FSSReportSettleProcess5(HttpContext.Current.Session["FinID"].ToString(), settleDT);
                    //string FSS_File_Name = "";
                    while (drMapChbkRep1.Read())
                    {
                        objDayendProcess.Write("Day End Process - RECORD FoUND", Session["LogFileName"].ToString());
                        LupCnt = LupCnt + 1;
                        gl_DRCR_flag = "D";
                        //dt = Convert.ToDateTime(drMapColumns[0].ToString());
                        dt = Convert.ToDateTime(drMapChbkRep1[0].ToString());
                        gl_procDT = gl_procDT = dt.ToString("dd-MMM-yy");
                        gl_FileDT = dt.ToString("ddMMyy") + EJDateConversion("dd-MMM-yy", settleDT, "yyMMdd");
                        gl_Narration = "PREARACPT TXN NO." + drMapChbkRep1["REFNUM"].ToString() + "DT." + EJDateConversion("dd/MM/yyyy", drMapChbkRep1["TXN_DATE"].ToString().Replace("12:00:00", "").Replace("AM", "").Replace("PM", "").Trim(), "yyMMdd");
                        gl_Narration = gl_Narration + " BR " + drMapChbkRep1[3].ToString();
                        FSS_File_Name = "CGS_PREARACPT_" + gl_FileDT + ".TXT";
                        //FSS_File_Name = "TATA_PREARACPT_" + gl_FileDT + ".TXT";
                        if (gl_headerFlag == false)
                        {
                            writeRECORD(headerLine, FSS_File_Name);
                            gl_headerFlag = true;
                        }
                        writeLine = "|" + LupCnt.ToString().PadRight(5, ' ') + "|" + gl_AcctNo.ToString().PadRight(16, ' ') + "|" + gl_DRCR_flag.PadRight(14, ' ') + "|" + drMapChbkRep1[4].ToString().PadRight(19, ' ') + "|" + gl_procDT.PadRight(14, ' ') + "|" + gl_Narration.PadRight(35, ' ') + "|";
                        writeRECORD(writeLine, FSS_File_Name);
                        disputeId = disputeId + "," + drMapChbkRep1["DISPUTE_ID"].ToString();
                        TBLName = TBLName + "," + drMapChbkRep1["STATUS_DISP_TBLNAME"].ToString();
                    }
                    drMapChbkRep1.Close();
                    drMapChbkRep1.Dispose();
                    //db.SqlCommmandDispose();

                    if (writeLine.Length != 0)
                    {
                        writeRECORD(footerLine, FSS_File_Name);
                        disputeId = disputeId.Substring(1);
                        TBLName = TBLName.Substring(1);

                        string[] Split_DisputeID = disputeId.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        string[] Split_TblName = TBLName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                        for (int forLupCnt = 0; forLupCnt <= Split_DisputeID.Length - 1; forLupCnt++)
                        {
                            //gl_QUERY.Length = 0;
                            //gl_QUERY.Append("UPDATE " + Split_TblName[forLupCnt] + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + FSS_File_Name + "' WHERE FIN_ID='" + FinID + "' AND DISPUTE_ID = '" + Split_DisputeID[forLupCnt] + "'");
                            //db.SqlCmd.CommandText = gl_QUERY.ToString();
                            //activityLog.Write("clsExtractandUpload: on Executing- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                            //count = 0;
                            //count = db.SqlCmd.ExecuteNonQuery();
                            //activityLog.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                            //db.SqlCommmandDispose();
                            Msg = objDayendProcess.FSSReportSettleProcess_Update_Oracle3(HttpContext.Current.Session["FinID"].ToString(), Split_TblName[forLupCnt], FSS_File_Name, Split_DisputeID[forLupCnt]);
                        }

                        //db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "','" + settleDT.ToString().Trim() + "','" + FSS_File_Name + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                        //activityLog.Write("TTUM - " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.ExecuteNonQuery();
                        //db.SqlCommmandDispose();
                    }
                    else
                    { objDayendProcess.Write("Day End Process - RECORD NOT FoUND", Session["LogFileName"].ToString()); }
                    writeLine = string.Empty;

                    //*********************************************************************************************

                    //==========GOOD FAITH=====03-04-2012======
                    //TTUM - GOOD FAITH APPROVED A/C
                    objDayendProcess.Write("Day End Process -  GOOD FAITH APPROVED TTUM" + settleDT, Session["LogFileName"].ToString());
                    gl_QUERY.Length = 0;
                    LupCnt = 0;
                    disputeId = string.Empty;
                    TBLName = string.Empty;

                    //gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE FIN_ID='" + FinID + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 9 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 9 AND DISPUTE_STATUS = 1 AND DC_NO = 'A' )");
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    OracleDataReader drMapChbkRep2 = objDayendProcess.Oracle_FSSReportSettleProcess6(HttpContext.Current.Session["FinID"].ToString(), settleDT);
                    FSS_File_Name = "";
                    while (drMapChbkRep2.Read())
                    {
                        objDayendProcess.Write("Day End Process - RECORD FoUND", Session["LogFileName"].ToString());
                        LupCnt = LupCnt + 1;
                        gl_DRCR_flag = "D";
                        //dt = Convert.ToDateTime(drMapColumns[0].ToString());
                        dt = Convert.ToDateTime(drMapChbkRep2[0].ToString());
                        gl_procDT = gl_procDT = dt.ToString("dd-MMM-yy");
                        gl_FileDT = dt.ToString("ddMMyy") + EJDateConversion("dd-MMM-yy", settleDT, "yyMMdd");
                        gl_Narration = "GFACPT TXN NO." + drMapChbkRep2["REFNUM"].ToString() + "DT." + EJDateConversion("dd/MM/yyyy", drMapChbkRep2["TXN_DATE"].ToString().Replace("12:00:00", "").Replace("AM", "").Replace("PM", "").Trim(), "yyMMdd");
                        gl_Narration = gl_Narration + " BR " + drMapChbkRep2[3].ToString();

                        FSS_File_Name = "CGS_GFACPT_" + gl_FileDT + ".TXT";
                        //FSS_File_Name = "TATA_GFACPT_" + gl_FileDT + ".TXT";
                        if (gl_headerFlag == false)
                        {
                            writeRECORD(headerLine, FSS_File_Name);
                            gl_headerFlag = true;
                        }
                        writeLine = "|" + LupCnt.ToString().PadRight(5, ' ') + "|" + gl_AcctNo.ToString().PadRight(16, ' ') + "|" + gl_DRCR_flag.PadRight(14, ' ') + "|" + drMapChbkRep2[4].ToString().PadRight(19, ' ') + "|" + gl_procDT.PadRight(14, ' ') + "|" + gl_Narration.PadRight(35, ' ') + "|";
                        writeRECORD(writeLine, FSS_File_Name);
                        disputeId = disputeId + "," + drMapChbkRep2["DISPUTE_ID"].ToString();
                        TBLName = TBLName + "," + drMapChbkRep2["STATUS_DISP_TBLNAME"].ToString();
                    }
                    drMapChbkRep2.Close();
                    drMapChbkRep2.Dispose();
                    //db.SqlCommmandDispose();

                    if (writeLine.Length != 0)
                    {
                        writeRECORD(footerLine, FSS_File_Name);
                        disputeId = disputeId.Substring(1);
                        TBLName = TBLName.Substring(1);

                        string[] Split_DisputeID = disputeId.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        string[] Split_TblName = TBLName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                        for (int forLupCnt = 0; forLupCnt <= Split_DisputeID.Length - 1; forLupCnt++)
                        {
                            //gl_QUERY.Length = 0;
                            //gl_QUERY.Append("UPDATE " + Split_TblName[forLupCnt] + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + FSS_File_Name + "' WHERE FIN_ID='" + FinID + "' AND DISPUTE_ID = '" + Split_DisputeID[forLupCnt] + "'");
                            //db.SqlCmd.CommandText = gl_QUERY.ToString();
                            //activityLog.Write("clsExtractandUpload: on Executing- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                            //count = 0;
                            //count = db.SqlCmd.ExecuteNonQuery();
                            //activityLog.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                            //db.SqlCommmandDispose();

                            Msg = objDayendProcess.FSSReportSettleProcess_Update_Oracle4(HttpContext.Current.Session["FinID"].ToString(), Split_TblName[forLupCnt], FSS_File_Name, Split_DisputeID[forLupCnt]);
                        }

                        //db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "','" + settleDT.ToString().Trim() + "','" + FSS_File_Name + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                        //activityLog.Write("TTUM - " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.ExecuteNonQuery();
                        //db.SqlCommmandDispose();
                    }
                    else
                    { objDayendProcess.Write("Day End Process - RECORD NOT FoUND", Session["LogFileName"].ToString()); }
                    writeLine = string.Empty;
                    return true;
                }
                else
                {
                    //SQL Connection source Start here
                    //FETCHING RBI NFS SETTLEMENT GL ACCOUNT NUMBER
                    gl_QUERY.Length = 0;
                    //gl_QUERY.Append("SELECT GL_CODE,GL_ACCOUNT_NO FROM RECON_GL_MASTER WHERE FIN_ID='" + FinID + "' AND GL_NAME = 'RBI_NFS_SETTLEMENT'");
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    SqlDataReader drGLAcctNo = objDayendProcess.FSSReportSettleProcess(HttpContext.Current.Session["FinID"].ToString());
                    while (drGLAcctNo.Read())
                    {
                        gl_AcctNo = drGLAcctNo["GL_ACCOUNT_NO"].ToString();
                    }
                    drGLAcctNo.Close();
                    drGLAcctNo.Dispose();
                    //db.SqlCommmandDispose();

                    if (gl_AcctNo.Trim() == "")
                    {
                        gl_AcctNo = "17351040030007";
                    }
                    objDayendProcess.Write("Day End Process - NFSACQTTUM" + settleDT, Session["LogFileName"].ToString());
                    //TTUM - NFS_RBI_SETTLEMENT A/C
                    gl_QUERY.Length = 0;
                    ////gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_SETTLED_DATE, SUM(AMOUNT_SOURCE),COUNT(AMOUNT_SOURCE) FROM MEMBER_HIST_VIEW WHERE ACQ_ISS_FLAG = 'A' AND MESSAGE_TYPE_INDICATOR LIKE '04%' AND MEM_RESPONSE_CODE IN (0,26) AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY  TXN_SETTLED_DATE ");
                    //gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_SETTLED_DATE, SUM(AMOUNT_SETTLEMENT),COUNT(AMOUNT_SETTLEMENT) FROM MEMBER_TTUM_F4 WHERE FIN_ID='" + FinID + "' AND ACQ_ISS_FLAG = 'A' AND MEM_RESPONSE_CODE IN (0,26) AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY  TXN_SETTLED_DATE ");
                    ////activityLog.Write("SELECT CONVERT(DATE,GETDATE(),103), TXN_SETTLED_DATE, SUM(AMOUNT_SETTLEMENT),COUNT(AMOUNT_SETTLEMENT) FROM MEMBER_TTUM_F4 WHERE ACQ_ISS_FLAG = 'A' AND MEM_RESPONSE_CODE IN (0,26) AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY  TXN_SETTLED_DATE" + settleDT, Session["LogFileName"].ToString());
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    //objDayendProcess.Write(db.SqlCmd.CommandText, Session["LogFileName"].ToString());

                    //Need to uncomment below commented MEMBER_4WAY_TTUM_F1
                    //==================================================================================
                    SqlDataReader drMapColumns = objDayendProcess.FSSReportSettleProcess1(HttpContext.Current.Session["FinID"].ToString(), settleDT);
                    //SqlDataReader drMapColumns = objDayendProcess.FSSReportSettleProcess1(HttpContext.Current.Session["FinID"].ToString(), CONVERT(DATE,'" + settleDT + "',103));
                    while (drMapColumns.Read())
                    {
                        LupCnt = LupCnt + 1;
                        gl_DRCR_flag = "D";
                        dt = Convert.ToDateTime(drMapColumns[0].ToString());
                        objDayendProcess.Write("Day End Process - " + dt.ToString("dd-MMM-yy"), Session["LogFileName"].ToString());
                        gl_procDT = dt.ToString("dd-MMM-yy");
                        gl_FileDT = dt.ToString("ddMMyy") + EJDateConversion("dd-MMM-yy", settleDT, "yyMMdd");
                        objDayendProcess.Write("Day End Process - " + gl_FileDT, Session["LogFileName"].ToString());
                        gl_Narration = "ACQ ATM NFS SETTLEMENT DT." + EJDateConversion("dd/MMM/yyyy", settleDT, "yyMMdd");
                        objDayendProcess.Write("Day End Process - " + gl_Narration, Session["LogFileName"].ToString());
                        writeLine = "|" + LupCnt.ToString().PadRight(5, ' ') + "|" + gl_AcctNo.ToString().PadRight(16, ' ') + "|" + gl_DRCR_flag.PadRight(14, ' ') + "|" + drMapColumns[2].ToString().PadRight(19, ' ') + "|" + gl_procDT.PadRight(14, ' ') + "|" + gl_Narration.PadRight(35, ' ') + "|\n";
                        //writeLine = "|" + LupCnt.ToString().PadRight(5, ' ') + "|" + gl_AcctNo.ToString().PadRight(14, ' ') + "|" + gl_DRCR_flag.PadRight(1, ' ') + "|" + gl_procDT.PadRight(9, ' ') + "|" + gl_Narration.PadRight(35, ' ') + "|\n";
                        objDayendProcess.Write("Day End Process - " + writeLine, Session["LogFileName"].ToString());
                    }
                    drMapColumns.Close();
                    drMapColumns.Dispose();
                    //db.SqlCommmandDispose();
                    //==================================================================================


                    objDayendProcess.Write("Day End Process - Writing File Starts", Session["LogFileName"].ToString());
                    if (writeLine.Length != 0)
                    {
                        objDayendProcess.Write("Day End Process - Writing Header Starts" + gl_FileDT + "_" + settleDT, Session["LogFileName"].ToString());
                        writeRECORD(headerLine, "CGS_ACQTTUM_" + gl_FileDT + ".TXT");
                        //writeRECORD(headerLine, "TATA_ACQTTUM_" + gl_FileDT + ".TXT");
                        objDayendProcess.Write("Day End Process - Writing Header Completed" + gl_FileDT + "_" + settleDT, Session["LogFileName"].ToString());
                        objDayendProcess.Write("Day End Process - Writing Detail Starts" + gl_FileDT + "_" + settleDT, Session["LogFileName"].ToString());
                        writeRECORD(writeLine, "CGS_ACQTTUM_" + gl_FileDT + ".TXT");
                        //writeRECORD(writeLine, "TATA_ACQTTUM_" + gl_FileDT + ".TXT");
                        objDayendProcess.Write("Day End Process - Writing Detail Completed" + gl_FileDT + "_" + settleDT, Session["LogFileName"].ToString());
                        objDayendProcess.Write("Day End Process - Writing Footer Starts" + gl_FileDT + "_" + settleDT, Session["LogFileName"].ToString());
                        writeRECORD(footerLine, "CGS_ACQTTUM_" + gl_FileDT + ".TXT");
                        //writeRECORD(footerLine, "TATA_ACQTTUM_" + gl_FileDT + ".TXT");
                        objDayendProcess.Write("Day End Process - Writing Footer Completed" + gl_FileDT + "_" + settleDT, Session["LogFileName"].ToString());
                    }
                    writeLine = string.Empty;

                    objDayendProcess.Write("Day End Process - Writing File Completed", Session["LogFileName"].ToString());
                    objDayendProcess.Write("Day End Process " + writeLine, Session["LogFileName"].ToString());

                    //Added by Bala 22Mar12 - Based on Bank Required(Sushant Required)
                    //TTUM - CHBK APPROVED A/C
                    objDayendProcess.Write("Day End Process -  CHBK APPROVED TTUM" + settleDT, Session["LogFileName"].ToString());
                    gl_QUERY.Length = 0;
                    LupCnt = 0;
                    disputeId = string.Empty;
                    TBLName = string.Empty;

                    //gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE FIN_ID='" + FinID + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 1 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 1 AND DISPUTE_STATUS = 1 AND DC_NO = 'A' )");
                    gl_headerFlag = false;
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    SqlDataReader drMapChbkRep = objDayendProcess.FSSReportSettleProcess2(HttpContext.Current.Session["FinID"].ToString(), settleDT);
                    while (drMapChbkRep.Read())
                    {
                        objDayendProcess.Write("Day End Process - RECORD FoUND", Session["LogFileName"].ToString());
                        LupCnt = LupCnt + 1;
                        gl_DRCR_flag = "D";
                        //dt = Convert.ToDateTime(drMapColumns[0].ToString());
                        dt = Convert.ToDateTime(drMapChbkRep[0].ToString());
                        gl_procDT = gl_procDT = dt.ToString("dd-MMM-yy");
                        gl_FileDT = dt.ToString("ddMMyy") + EJDateConversion("dd-MMM-yy", settleDT, "yyMMdd");
                        gl_Narration = "CBKACPT TXN NO." + drMapChbkRep["REFNUM"].ToString() + "DT." + EJDateConversion("dd/MM/yyyy", drMapChbkRep["TXN_DATE"].ToString().Replace("12:00:00", "").Replace("AM", "").Replace("PM", "").Trim(), "yyMMdd");
                        gl_Narration = gl_Narration + " BR " + drMapChbkRep[3].ToString();
                        if (gl_headerFlag == false)
                        {
                            writeRECORD(headerLine, "CGS_CBKACPT_" + gl_FileDT + ".TXT");
                            //writeRECORD(headerLine, "TATA_CBKACPT_" + gl_FileDT + ".TXT");
                            gl_headerFlag = true;
                        }
                        writeLine = "|" + LupCnt.ToString().PadRight(5, ' ') + "|" + gl_AcctNo.ToString().PadRight(16, ' ') + "|" + gl_DRCR_flag.PadRight(14, ' ') + "|" + drMapChbkRep[4].ToString().PadRight(19, ' ') + "|" + gl_procDT.PadRight(14, ' ') + "|" + gl_Narration.PadRight(35, ' ') + "|";
                        writeRECORD(writeLine, "CGS_CBKACPT_" + gl_FileDT + ".TXT");
                        //writeRECORD(writeLine, "TATA_CBKACPT_" + gl_FileDT + ".TXT");
                        disputeId = disputeId + "," + drMapChbkRep["DISPUTE_ID"].ToString();
                        TBLName = TBLName + "," + drMapChbkRep["STATUS_DISP_TBLNAME"].ToString();
                    }
                    drMapChbkRep.Close();
                    drMapChbkRep.Dispose();
                    //db.SqlCommmandDispose();

                    if (writeLine.Length != 0)
                    {
                        writeRECORD(footerLine, "CGS_CBKACPT_" + gl_FileDT + ".TXT");
                        //writeRECORD(footerLine, "TATA_CBKACPT_" + gl_FileDT + ".TXT");
                        disputeId = disputeId.Substring(1);
                        TBLName = TBLName.Substring(1);

                        string[] Split_DisputeID = disputeId.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        string[] Split_TblName = TBLName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                        for (int forLupCnt = 0; forLupCnt <= Split_DisputeID.Length - 1; forLupCnt++)
                        {
                            //gl_QUERY.Length = 0;
                            //gl_QUERY.Append("UPDATE " + Split_TblName[forLupCnt] + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + "TATA_CBKACPTTTUM_" + gl_FileDT + ".TXT' WHERE DISPUTE_ID = '" + Split_DisputeID[forLupCnt] + "'");
                            //db.SqlCmd.CommandText = gl_QUERY.ToString();
                            //activityLog.Write("clsExtractandUpload: on Executing- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                            //count = 0;
                            //count = db.SqlCmd.ExecuteNonQuery();
                            //activityLog.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                            //db.SqlCommmandDispose();
                            Msg = objDayendProcess.FSSReportSettleProcess_Update_Sql(Split_TblName[forLupCnt], gl_FileDT, Split_DisputeID[forLupCnt]);
                        }

                        //db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "','" + settleDT.ToString().Trim() + "','" + "TATA_CBKACPT_" + gl_FileDT + ".TXT" + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                        //activityLog.Write("TTUM - " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.ExecuteNonQuery();
                        //db.SqlCommmandDispose();
                        Msg = objDayendProcess.FSSReportSettleProcess_Insert_Sql(HttpContext.Current.Session["FinID"].ToString(), settleDT.ToString().Trim(), gl_FileDT, Microsoft.VisualBasic.Strings.Format("dd-MMM-yy"), Session["UserName"].ToString());
                    }
                    else
                    { objDayendProcess.Write("Day End Process - RECORD NOT FoUND", Session["LogFileName"].ToString()); }
                    writeLine = string.Empty;

                    //*********************************************************************************************

                    //TTUM - CREDITADJ A/C
                    objDayendProcess.Write("Day End Process -  CREDITADJ TTUM" + settleDT, Session["LogFileName"].ToString());
                    gl_QUERY.Length = 0;
                    LupCnt = 0;
                    disputeId = string.Empty;
                    //gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE FIN_ID='" + FinID + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 2 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 2 AND DISPUTE_STATUS = 1 AND DC_NO = 'A' )");
                    gl_headerFlag = false;
                    TBLName = "";
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    //activityLog.Write(db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                    SqlDataReader drMapCRADJ = objDayendProcess.FSSReportSettleProcess3(HttpContext.Current.Session["FinID"].ToString(), settleDT);
                    while (drMapCRADJ.Read())
                    {
                        objDayendProcess.Write("Day End Process - RECORD FoUND", Session["LogFileName"].ToString());
                        LupCnt = LupCnt + 1;
                        gl_DRCR_flag = "C";
                        //dt = Convert.ToDateTime(drMapColumns[0].ToString());
                        dt = Convert.ToDateTime(drMapCRADJ[0].ToString());
                        gl_procDT = gl_procDT = dt.ToString("dd-MMM-yy");
                        gl_FileDT = dt.ToString("ddMMyy") + EJDateConversion("dd-MMM-yy", settleDT, "yyMMdd");
                        gl_Narration = "CRADJ TXN NO." + drMapCRADJ["REFNUM"].ToString() + "DT." + EJDateConversion("dd/MM/yyyy", drMapCRADJ["TXN_DATE"].ToString().Replace("12:00:00", "").Replace("AM", "").Replace("PM", "").Trim(), "yyMMdd");
                        gl_Narration = gl_Narration + " BR " + drMapCRADJ[3].ToString();
                        if (gl_headerFlag == false)
                        {
                            writeRECORD(headerLine, "CGS_CRADJ_" + gl_FileDT + ".TXT");
                            //writeRECORD(headerLine, "TATA_CRADJ_" + gl_FileDT + ".TXT");
                            gl_headerFlag = true;
                        }
                        writeLine = "|" + LupCnt.ToString().PadRight(5, ' ') + "|" + gl_AcctNo.ToString().PadRight(16, ' ') + "|" + gl_DRCR_flag.PadRight(14, ' ') + "|" + drMapCRADJ[4].ToString().PadRight(19, ' ') + "|" + gl_procDT.PadRight(14, ' ') + "|" + gl_Narration.PadRight(35, ' ') + "|";
                        writeRECORD(writeLine, "CGS_CRADJ_" + gl_FileDT + ".TXT");
                        //writeRECORD(writeLine, "TATA_CRADJ_" + gl_FileDT + ".TXT");
                        disputeId = disputeId + "," + drMapCRADJ["DISPUTE_ID"].ToString();
                        TBLName = TBLName + "," + drMapCRADJ["STATUS_DISP_TBLNAME"].ToString();
                    }
                    drMapCRADJ.Close();
                    drMapCRADJ.Dispose();
                    //db.SqlCommmandDispose();

                    if (writeLine.Length != 0)
                    {
                        writeRECORD(footerLine, "CGS_CRADJ_" + gl_FileDT + ".TXT");
                        //writeRECORD(footerLine, "TATA_CRADJ_" + gl_FileDT + ".TXT");
                        disputeId = disputeId.Substring(1);
                        TBLName = TBLName.Substring(1);

                        string[] Split_DisputeID = disputeId.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        string[] Split_TblName = TBLName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        //Split_DisputeID = disputeId.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        //Split_TblName = TBLName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                        for (int forLupCnt = 0; forLupCnt <= Split_DisputeID.Length - 1; forLupCnt++)
                        {
                            //gl_QUERY.Length = 0;
                            //gl_QUERY.Append("UPDATE " + Split_TblName[forLupCnt] + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + "TATA_CRADJ_" + gl_FileDT + ".TXT' WHERE FIN_ID='" + FinID + "' AND DISPUTE_ID = '" + Split_DisputeID[forLupCnt] + "'");
                            //db.SqlCmd.CommandText = gl_QUERY.ToString();
                            //activityLog.Write("clsExtractandUpload: on Executing- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                            //count = 0;
                            //count = db.SqlCmd.ExecuteNonQuery();
                            //activityLog.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                            //db.SqlCommmandDispose();
                            Msg = objDayendProcess.FSSReportSettleProcess_Update_Sql1(HttpContext.Current.Session["FinID"].ToString(), Split_TblName[forLupCnt], gl_FileDT, Split_DisputeID[forLupCnt]);
                        }

                        //db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "','" + settleDT.ToString().Trim() + "','" + "TATA_CRADJ_" + gl_FileDT + ".TXT" + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                        //activityLog.Write("DEP - " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.ExecuteNonQuery();
                        //db.SqlCommmandDispose();
                    }
                    else
                    { objDayendProcess.Write("Day End Process - RECORD NOT FoUND", Session["LogFileName"].ToString()); }

                    writeLine = string.Empty;

                    //TTUM - CHBK DEBITADJ A/C
                    objDayendProcess.Write("Day End Process -  DEBITADJ TTUM" + settleDT, Session["LogFileName"].ToString());
                    gl_QUERY.Length = 0;
                    LupCnt = 0;
                    disputeId = string.Empty;
                    //TBLName = string.Empty;
                    gl_headerFlag = false;
                    TBLName = "";
                    //gl_QUERY.Append("SELECT  CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE DATE_OF_CLAIM = '" + settleDT + "' AND TYPE = 2 AND (TEXT_FILE_FLAG = 'N' OR TEXT_FILE_FLAG IS NULL) ");
                    //gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE FUND_TRN_DATE = '" + settleDT + "' AND TYPE = '3' AND TEXT_FILE_FLAG = 'Y'  AND FUND_FLAG = 'N' ");
                    //gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 3 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 3 AND DISPUTE_STATUS = 1 AND DC_NO = 'A' )");
                    //gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE ( DATE_OF_CLAIM=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 3 ) UNION ALL ");
                    //gl_QUERY.Append(" UNION ALL SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 3 )");

                    //gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE FIN_ID='" + FinID + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 3 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 3 AND DISPUTE_STATUS = 1 AND DC_NO = 'A' )");
                    //objDayendProcess.Write(gl_QUERY.ToString(), Session["LogFileName"].ToString());
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    SqlDataReader drMapDRADJ = objDayendProcess.FSSReportSettleProcess4(HttpContext.Current.Session["FinID"].ToString(), settleDT);
                    while (drMapDRADJ.Read())
                    {
                        objDayendProcess.Write("Day End Process - RECORD FoUND", Session["LogFileName"].ToString());
                        LupCnt = LupCnt + 1;
                        gl_DRCR_flag = "D";
                        //dt = Convert.ToDateTime(drMapColumns[0].ToString());
                        dt = Convert.ToDateTime(drMapDRADJ[0].ToString());
                        gl_procDT = gl_procDT = dt.ToString("dd-MMM-yy");
                        gl_FileDT = dt.ToString("ddMMyy") + EJDateConversion("dd-MMM-yy", settleDT, "yyMMdd");
                        gl_Narration = "DRADJ TXN NO." + drMapDRADJ["REFNUM"].ToString() + "DT." + EJDateConversion("dd/MM/yyyy", drMapDRADJ["TXN_DATE"].ToString().Replace("12:00:00", "").Replace("AM", "").Replace("PM", "").Trim(), "yyMMdd");
                        gl_Narration = gl_Narration + " BR " + drMapDRADJ[3].ToString();

                        if (gl_headerFlag == true)
                        {
                            writeRECORD(headerLine, "CGS_DRADJ_" + gl_FileDT + ".TXT");
                            //writeRECORD(headerLine, "TATA_DRADJ_" + gl_FileDT + ".TXT");
                            gl_headerFlag = true;
                        }
                        writeLine = "|" + LupCnt.ToString().PadRight(5, ' ') + "|" + gl_AcctNo.ToString().PadRight(16, ' ') + "|" + gl_DRCR_flag.PadRight(14, ' ') + "|" + drMapDRADJ[4].ToString().PadRight(19, ' ') + "|" + gl_procDT.PadRight(14, ' ') + "|" + gl_Narration.PadRight(35, ' ') + "|";
                        writeRECORD(writeLine, "CGS_DRADJ_" + gl_FileDT + ".TXT");
                        //writeRECORD(writeLine, "TATA_DRADJ_" + gl_FileDT + ".TXT");
                        disputeId = disputeId + "," + drMapDRADJ["DISPUTE_ID"].ToString();
                        TBLName = TBLName + "," + drMapDRADJ["STATUS_DISP_TBLNAME"].ToString();
                    }
                    drMapDRADJ.Close();
                    drMapDRADJ.Dispose();
                    //db.SqlCommmandDispose();

                    if (writeLine.Length != 0)
                    {
                        writeRECORD(footerLine, "CGS_DRADJ_" + gl_procDT + ".TXT");
                        //writeRECORD(footerLine, "TATA_DRADJ_" + gl_procDT + ".TXT");

                        disputeId = disputeId.Substring(1);
                        TBLName = TBLName.Substring(1);

                        string[] Split_DisputeID = disputeId.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        string[] Split_TblName = TBLName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        //Split_DisputeID = disputeId.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        //Split_TblName = TBLName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                        for (int forLupCnt = 0; forLupCnt <= Split_DisputeID.Length - 1; forLupCnt++)
                        {
                            //gl_QUERY.Length = 0;
                            //gl_QUERY.Append("UPDATE " + Split_TblName[forLupCnt] + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + "TATA_DRADJ_" + gl_FileDT + ".TXT' WHERE FIN_ID='" + FinID + "' AND DISPUTE_ID = '" + Split_DisputeID[forLupCnt] + "'");
                            //db.SqlCmd.CommandText = gl_QUERY.ToString();
                            //activityLog.Write("clsExtractandUpload: on Executing- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                            //count = 0;
                            //count = db.SqlCmd.ExecuteNonQuery();
                            //activityLog.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                            //db.SqlCommmandDispose();
                            Msg = objDayendProcess.FSSReportSettleProcess_Update_Sql2(HttpContext.Current.Session["FinID"].ToString(), Split_TblName[forLupCnt], gl_FileDT, Split_DisputeID[forLupCnt]);
                        }

                        //db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "','" + settleDT.ToString().Trim() + "','" + "TATA_DRADJ_" + gl_FileDT + ".TXT" + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                        //activityLog.Write("DEP - " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.ExecuteNonQuery();
                        //db.SqlCommmandDispose();
                    }
                    else
                    { objDayendProcess.Write("Day End Process - RECORD NOT FoUND", Session["LogFileName"].ToString()); }

                    writeLine = string.Empty;

                    //==========PRE-ARBITRATION=====03-04-2012======
                    //TTUM - PRE-ARBITRATION APPROVED A/C
                    objDayendProcess.Write("Day End Process - PRE-AR APPROVED TTUM" + settleDT, Session["LogFileName"].ToString());
                    gl_QUERY.Length = 0;
                    LupCnt = 0;
                    disputeId = string.Empty;
                    TBLName = string.Empty;
                    string FSS_File_Name = "";

                    //gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE FIN_ID='" + FinID + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 8 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 8 AND DISPUTE_STATUS = 1 AND DC_NO = 'A' )");
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    SqlDataReader drMapChbkRep1 = objDayendProcess.FSSReportSettleProcess5(HttpContext.Current.Session["FinID"].ToString(), settleDT);
                    //string FSS_File_Name = "";
                    while (drMapChbkRep1.Read())
                    {
                        objDayendProcess.Write("Day End Process - RECORD FoUND", Session["LogFileName"].ToString());
                        LupCnt = LupCnt + 1;
                        gl_DRCR_flag = "D";
                        //dt = Convert.ToDateTime(drMapColumns[0].ToString());
                        dt = Convert.ToDateTime(drMapChbkRep1[0].ToString());
                        gl_procDT = gl_procDT = dt.ToString("dd-MMM-yy");
                        gl_FileDT = dt.ToString("ddMMyy") + EJDateConversion("dd-MMM-yy", settleDT, "yyMMdd");
                        gl_Narration = "PREARACPT TXN NO." + drMapChbkRep1["REFNUM"].ToString() + "DT." + EJDateConversion("dd/MM/yyyy", drMapChbkRep1["TXN_DATE"].ToString().Replace("12:00:00", "").Replace("AM", "").Replace("PM", "").Trim(), "yyMMdd");
                        gl_Narration = gl_Narration + " BR " + drMapChbkRep1[3].ToString();
                        FSS_File_Name = "CGS_PREARACPT_" + gl_FileDT + ".TXT";
                        //FSS_File_Name = "TATA_PREARACPT_" + gl_FileDT + ".TXT";
                        if (gl_headerFlag == false)
                        {
                            writeRECORD(headerLine, FSS_File_Name);
                            gl_headerFlag = true;
                        }
                        writeLine = "|" + LupCnt.ToString().PadRight(5, ' ') + "|" + gl_AcctNo.ToString().PadRight(16, ' ') + "|" + gl_DRCR_flag.PadRight(14, ' ') + "|" + drMapChbkRep1[4].ToString().PadRight(19, ' ') + "|" + gl_procDT.PadRight(14, ' ') + "|" + gl_Narration.PadRight(35, ' ') + "|";
                        writeRECORD(writeLine, FSS_File_Name);
                        disputeId = disputeId + "," + drMapChbkRep1["DISPUTE_ID"].ToString();
                        TBLName = TBLName + "," + drMapChbkRep1["STATUS_DISP_TBLNAME"].ToString();
                    }
                    drMapChbkRep1.Close();
                    drMapChbkRep1.Dispose();
                    //db.SqlCommmandDispose();

                    if (writeLine.Length != 0)
                    {
                        writeRECORD(footerLine, FSS_File_Name);
                        disputeId = disputeId.Substring(1);
                        TBLName = TBLName.Substring(1);

                        string[] Split_DisputeID = disputeId.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        string[] Split_TblName = TBLName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                        for (int forLupCnt = 0; forLupCnt <= Split_DisputeID.Length - 1; forLupCnt++)
                        {
                            //gl_QUERY.Length = 0;
                            //gl_QUERY.Append("UPDATE " + Split_TblName[forLupCnt] + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + FSS_File_Name + "' WHERE FIN_ID='" + FinID + "' AND DISPUTE_ID = '" + Split_DisputeID[forLupCnt] + "'");
                            //db.SqlCmd.CommandText = gl_QUERY.ToString();
                            //activityLog.Write("clsExtractandUpload: on Executing- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                            //count = 0;
                            //count = db.SqlCmd.ExecuteNonQuery();
                            //activityLog.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                            //db.SqlCommmandDispose();
                            Msg = objDayendProcess.FSSReportSettleProcess_Update_Sql3(HttpContext.Current.Session["FinID"].ToString(), Split_TblName[forLupCnt], FSS_File_Name, Split_DisputeID[forLupCnt]);
                        }

                        //db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "','" + settleDT.ToString().Trim() + "','" + FSS_File_Name + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                        //activityLog.Write("TTUM - " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.ExecuteNonQuery();
                        //db.SqlCommmandDispose();
                    }
                    else
                    { objDayendProcess.Write("Day End Process - RECORD NOT FoUND", Session["LogFileName"].ToString()); }
                    writeLine = string.Empty;

                    //*********************************************************************************************

                    //==========GOOD FAITH=====03-04-2012======
                    //TTUM - GOOD FAITH APPROVED A/C
                    objDayendProcess.Write("Day End Process -  GOOD FAITH APPROVED TTUM" + settleDT, Session["LogFileName"].ToString());
                    gl_QUERY.Length = 0;
                    LupCnt = 0;
                    disputeId = string.Empty;
                    TBLName = string.Empty;

                    //gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE FIN_ID='" + FinID + "' AND ( FUND_TRN_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 9 AND DISPUTE_STATUS = 1 AND DC_NO = 'F' ) OR ( AUTH_USR_DATE=CONVERT(DATE,'" + settleDT + "',103) AND TYPE = 9 AND DISPUTE_STATUS = 1 AND DC_NO = 'A' )");
                    //db.SqlCmd.CommandText = gl_QUERY.ToString();
                    SqlDataReader drMapChbkRep2 = objDayendProcess.FSSReportSettleProcess6(HttpContext.Current.Session["FinID"].ToString(), settleDT);
                    FSS_File_Name = "";
                    while (drMapChbkRep2.Read())
                    {
                        objDayendProcess.Write("Day End Process - RECORD FoUND", Session["LogFileName"].ToString());
                        LupCnt = LupCnt + 1;
                        gl_DRCR_flag = "D";
                        //dt = Convert.ToDateTime(drMapColumns[0].ToString());
                        dt = Convert.ToDateTime(drMapChbkRep2[0].ToString());
                        gl_procDT = gl_procDT = dt.ToString("dd-MMM-yy");
                        gl_FileDT = dt.ToString("ddMMyy") + EJDateConversion("dd-MMM-yy", settleDT, "yyMMdd");
                        gl_Narration = "GFACPT TXN NO." + drMapChbkRep2["REFNUM"].ToString() + "DT." + EJDateConversion("dd/MM/yyyy", drMapChbkRep2["TXN_DATE"].ToString().Replace("12:00:00", "").Replace("AM", "").Replace("PM", "").Trim(), "yyMMdd");
                        gl_Narration = gl_Narration + " BR " + drMapChbkRep2[3].ToString();

                        FSS_File_Name = "CGS_GFACPT_" + gl_FileDT + ".TXT";
                        //FSS_File_Name = "TATA_GFACPT_" + gl_FileDT + ".TXT";
                        if (gl_headerFlag == false)
                        {
                            writeRECORD(headerLine, FSS_File_Name);
                            gl_headerFlag = true;
                        }
                        writeLine = "|" + LupCnt.ToString().PadRight(5, ' ') + "|" + gl_AcctNo.ToString().PadRight(16, ' ') + "|" + gl_DRCR_flag.PadRight(14, ' ') + "|" + drMapChbkRep2[4].ToString().PadRight(19, ' ') + "|" + gl_procDT.PadRight(14, ' ') + "|" + gl_Narration.PadRight(35, ' ') + "|";
                        writeRECORD(writeLine, FSS_File_Name);
                        disputeId = disputeId + "," + drMapChbkRep2["DISPUTE_ID"].ToString();
                        TBLName = TBLName + "," + drMapChbkRep2["STATUS_DISP_TBLNAME"].ToString();
                    }
                    drMapChbkRep2.Close();
                    drMapChbkRep2.Dispose();
                    //db.SqlCommmandDispose();

                    if (writeLine.Length != 0)
                    {
                        writeRECORD(footerLine, FSS_File_Name);
                        disputeId = disputeId.Substring(1);
                        TBLName = TBLName.Substring(1);

                        string[] Split_DisputeID = disputeId.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                        string[] Split_TblName = TBLName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

                        for (int forLupCnt = 0; forLupCnt <= Split_DisputeID.Length - 1; forLupCnt++)
                        {
                            //gl_QUERY.Length = 0;
                            //gl_QUERY.Append("UPDATE " + Split_TblName[forLupCnt] + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + FSS_File_Name + "' WHERE FIN_ID='" + FinID + "' AND DISPUTE_ID = '" + Split_DisputeID[forLupCnt] + "'");
                            //db.SqlCmd.CommandText = gl_QUERY.ToString();
                            //activityLog.Write("clsExtractandUpload: on Executing- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                            //count = 0;
                            //count = db.SqlCmd.ExecuteNonQuery();
                            //activityLog.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
                            //db.SqlCommmandDispose();

                            Msg = objDayendProcess.FSSReportSettleProcess_Update_Sql4(HttpContext.Current.Session["FinID"].ToString(), Split_TblName[forLupCnt], FSS_File_Name, Split_DisputeID[forLupCnt]);
                        }

                        //db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "','" + settleDT.ToString().Trim() + "','" + FSS_File_Name + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                        //activityLog.Write("TTUM - " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                        //db.SqlCmd.ExecuteNonQuery();
                        //db.SqlCommmandDispose();
                    }
                    else
                    { objDayendProcess.Write("Day End Process - RECORD NOT FoUND", Session["LogFileName"].ToString()); }
                    writeLine = string.Empty;
                    return true;
                }
            }
            catch (Exception ex)
            {
                objDayendProcess.Write("DayEnd Process:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                return false;
            }
            finally
            {
            }
        }

        //******************Backup 29Mar12*****************************************
        //---Received and Reject Appear here

        //public Boolean FSSReportSettleProcess(string settleDT)
        //{
        //    StringBuilder gl_QUERY = new StringBuilder();
        //    string headerLine = string.Empty;
        //    string footerLine = string.Empty;
        //    string recordLine = string.Empty;
        //    string writeLine = string.Empty;
        //    string gl_AcctNo = string.Empty;
        //    string gl_DRCR_flag = string.Empty;
        //    string gl_Narration = string.Empty;
        //    string gl_procDT = string.Empty;
        //    string gl_FileDT = string.Empty;
        //    string disputeId = string.Empty;
        //    string TBLName = string.Empty;
        //    DateTime dt;
        //    bool gl_headerFlag = false;
        //    int count = 0;
        //    Int32 LupCnt = 0;

        //    try
        //    {
        //        headerLine = "                                          U C O  B A N K";
        //        headerLine = headerLine + "\n" + "                                       Account Summary of Manual Transactions" + "\n\n";
        //        headerLine = headerLine + "--------------------------------------------------------------------------------------------------------------" + "\n";
        //        headerLine = headerLine + "|S.NO |Account No      |Debit/Credit  |Amount             |Settled Date  |Narration                          |" + "\n";
        //        headerLine = headerLine + "--------------------------------------------------------------------------------------------------------------" + "";

        //        activityLog.Write("Day End Process - Forming Header " + settleDT, Session["LogFileName"].ToString());

        //        footerLine = footerLine + "--------------------------------------------------------------------------------------------------------------" + "\n";
        //        footerLine = footerLine + "\n\n";
        //        footerLine = footerLine + "                         *************     END OF REPORT    *************";
        //        activityLog.Write("Day End Process - Forming Footer " + settleDT, Session["LogFileName"].ToString());

        //        activityLog.Write("Day End Process - Fetching GL Account" + settleDT, Session["LogFileName"].ToString());
        //        //FETCHING RBI NFS SETTLEMENT GL ACCOUNT NUMBER
        //        gl_QUERY.Length = 0;
        //        gl_QUERY.Append("SELECT GL_CODE,GL_ACCOUNT_NO FROM RECON_GL_MASTER WHERE GL_NAME = 'RBI_NFS_SETTLEMENT'");
        //        db.SqlCmd.CommandText = gl_QUERY.ToString();
        //        SqlDataReader drGLAcctNo = db.SqlCmd.ExecuteReader();
        //        while (drGLAcctNo.Read())
        //        {
        //            gl_AcctNo = drGLAcctNo["GL_ACCOUNT_NO"].ToString();
        //        }
        //        drGLAcctNo.Close();
        //        drGLAcctNo.Dispose();
        //        db.SqlCommmandDispose();

        //        if (gl_AcctNo.Trim() == "")
        //        {
        //            gl_AcctNo = "17351040030007";
        //        }
        //        activityLog.Write("Day End Process - NFSACQTTUM" + settleDT, Session["LogFileName"].ToString());
        //        //TTUM - NFS_RBI_SETTLEMENT A/C
        //        gl_QUERY.Length = 0;
        //        //gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_SETTLED_DATE, SUM(AMOUNT_SOURCE),COUNT(AMOUNT_SOURCE) FROM MEMBER_HIST_VIEW WHERE ACQ_ISS_FLAG = 'A' AND MESSAGE_TYPE_INDICATOR LIKE '04%' AND MEM_RESPONSE_CODE IN (0,26) AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY  TXN_SETTLED_DATE ");
        //        gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_SETTLED_DATE, SUM(AMOUNT_SETTLEMENT),COUNT(AMOUNT_SETTLEMENT) FROM MEMBER_TTUM_F4 WHERE ACQ_ISS_FLAG = 'A' AND MEM_RESPONSE_CODE IN (0,26) AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY  TXN_SETTLED_DATE ");
        //        activityLog.Write("SELECT CONVERT(DATE,GETDATE(),103), TXN_SETTLED_DATE, SUM(AMOUNT_SETTLEMENT),COUNT(AMOUNT_SETTLEMENT) FROM MEMBER_TTUM_F4 WHERE ACQ_ISS_FLAG = 'A' AND MEM_RESPONSE_CODE IN (0,26) AND TXN_SETTLED_DATE = '" + settleDT + "' GROUP BY  TXN_SETTLED_DATE" + settleDT, Session["LogFileName"].ToString());
        //        db.SqlCmd.CommandText = gl_QUERY.ToString();
        //        SqlDataReader drMapColumns = db.SqlCmd.ExecuteReader();
        //        while (drMapColumns.Read())
        //        {
        //            LupCnt = LupCnt + 1;
        //            gl_DRCR_flag = "D";
        //            dt = Convert.ToDateTime(drMapColumns[0].ToString());
        //            activityLog.Write("Day End Process - " + dt.ToString("dd-MMM-yy")  , Session["LogFileName"].ToString());
        //            gl_procDT = dt.ToString("dd-MMM-yy");
        //            gl_FileDT = dt.ToString("ddMMyy") + extractUpload.EJDateConversion("dd-MMM-yy", settleDT, "yyMMdd");
        //            activityLog.Write("Day End Process - " + gl_FileDT, Session["LogFileName"].ToString());
        //            gl_Narration = "ACQ ATM NFS SETTLEMENT DT." + extractUpload.EJDateConversion("dd/MMM/yyyy", settleDT, "yyMMdd");
        //            activityLog.Write("Day End Process - " + gl_Narration, Session["LogFileName"].ToString());
        //            writeLine = "|" + LupCnt.ToString().PadRight(5, ' ') + "|" + gl_AcctNo.ToString().PadRight(16, ' ') + "|" + gl_DRCR_flag.PadRight(14, ' ') + "|" + drMapColumns[2].ToString().PadRight(19, ' ') + "|" + gl_procDT.PadRight(14, ' ') + "|" + gl_Narration.PadRight(35, ' ') + "|\n";
        //            activityLog.Write("Day End Process - " + writeLine, Session["LogFileName"].ToString());
        //        }
        //        drMapColumns.Close();
        //        drMapColumns.Dispose();
        //        db.SqlCommmandDispose();
        //        activityLog.Write("Day End Process - Writing File Starts" , Session["LogFileName"].ToString());
        //        if (writeLine.Length != 0)
        //        {
        //            activityLog.Write("Day End Process - Writing Header Starts" + gl_FileDT + "_" + settleDT, Session["LogFileName"].ToString());
        //            writeRECORD(headerLine, "TATA_ACQTTUM_" + gl_FileDT +  ".TXT");
        //            activityLog.Write("Day End Process - Writing Header Completed" + gl_FileDT + "_" + settleDT, Session["LogFileName"].ToString());
        //            activityLog.Write("Day End Process - Writing Detail Starts" + gl_FileDT + "_" + settleDT, Session["LogFileName"].ToString());
        //            writeRECORD(writeLine, "TATA_ACQTTUM_" + gl_FileDT  + ".TXT");
        //            activityLog.Write("Day End Process - Writing Detail Completed" + gl_FileDT + "_" + settleDT, Session["LogFileName"].ToString());
        //            activityLog.Write("Day End Process - Writing Footer Starts" + gl_FileDT + "_" + settleDT, Session["LogFileName"].ToString());
        //            writeRECORD(footerLine, "TATA_ACQTTUM_" + gl_FileDT + ".TXT");
        //            activityLog.Write("Day End Process - Writing Footer Completed" + gl_FileDT + "_" + settleDT, Session["LogFileName"].ToString());
        //        }
        //        writeLine = string.Empty;

        //        activityLog.Write("Day End Process - Writing File Completed", Session["LogFileName"].ToString());
        //        activityLog.Write("Day End Process " + writeLine, Session["LogFileName"].ToString());


        //**********************************************************************************//
        ////TTUM - CHBK RECEIVED A/C
        //gl_QUERY.Length = 0;
        //LupCnt = 0;
        //activityLog.Write("Day End Process - CHBK TTUM", Session["LogFileName"].ToString());
        ////gl_QUERY.Append("SELECT  CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE DATE_OF_CLAIM = '" + settleDT + "' AND TYPE = 1 AND DISPUTE_STATUS IN (0,1) AND (TEXT_FILE_FLAG = 'N' OR TEXT_FILE_FLAG IS NULL) ");
        //gl_QUERY.Append("SELECT  CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE DATE_OF_CLAIM = '" + settleDT + "' AND TYPE = 1 AND DISPUTE_STATUS IN (0,1) AND TEXT_FILE_FLAG = 'Y'");

        //activityLog.Write("SELECT  CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE DATE_OF_CLAIM = '" + settleDT + "' AND TYPE = 1 AND DISPUTE_STATUS IN (0,1) AND (TEXT_FILE_FLAG = 'N' OR TEXT_FILE_FLAG IS NULL)", Session["LogFileName"].ToString());
        //db.SqlCmd.CommandText = gl_QUERY.ToString();
        //SqlDataReader drMapChbk = db.SqlCmd.ExecuteReader();
        //while (drMapChbk.Read())
        //{
        //    activityLog.Write("Day End Process - RECORD FoUND" , Session["LogFileName"].ToString());
        //    LupCnt = LupCnt + 1;
        //    gl_DRCR_flag = "C";
        //    //dt = Convert.ToDateTime(drMapColumns[0].ToString());
        //    dt = Convert.ToDateTime(drMapChbk[0].ToString());
        //    gl_procDT = gl_procDT = dt.ToString("dd-MMM-yy");
        //    gl_FileDT = dt.ToString("ddMMyy") + extractUpload.EJDateConversion("dd-MMM-yy", settleDT, "yyMMdd");
        //    activityLog.Write("Day End Process - CHBK TTUM" + gl_FileDT, Session["LogFileName"].ToString());
        //    gl_Narration = "CBKRCVD TXN NO." + drMapChbk["REFNUM"].ToString() + "DT." + extractUpload.EJDateConversion("dd/MM/yyyy", drMapChbk["TXN_DATE"].ToString().Replace("12:00:00", "").Replace("AM", "").Replace("PM", "").Trim(), "yyMMdd");
        //    gl_Narration = gl_Narration + " BR " + drMapChbk[3].ToString();
        //    activityLog.Write("Day End Process - CHBK TTUM" + gl_Narration, Session["LogFileName"].ToString());
        //    //if(writeLine.Length != 0)
        //    //{
        //    //    if (gl_headerFlag == false)
        //    //    {
        //    //        writeRECORD(headerLine, "TTUM2_TATA_CBKRCVD_" + extractUpload.EJDateConversion("dd/MMM/yyyy", gl_procDT, "yyMMdd") + ".TXT");
        //    //        gl_headerFlag = true;
        //    //    }
        //    //}

        //    //if (gl_headerFlag == false)
        //    //{
        //    //    if (writeLine.Length != 0)
        //    //    {
        //    //        writeRECORD(headerLine, "TTUM2_TATA_CBKRCVD_" + extractUpload.EJDateConversion("dd/MMM/yyyy", gl_procDT, "yyMMdd") + ".TXT");
        //    //        gl_headerFlag = true;
        //    //    }
        //    //}

        //    if (gl_headerFlag == false)
        //    {
        //        activityLog.Write("Day End Process - CHBK TTUM Header Record write starts", Session["LogFileName"].ToString());
        //        writeRECORD(headerLine, "TATA_CBKRCVDTTUM_" + gl_FileDT + ".TXT");
        //        gl_headerFlag = true;
        //        activityLog.Write("Day End Process - CHBK TTUM Header Record write completed", Session["LogFileName"].ToString());
        //    }
        //    activityLog.Write("Day End Process - CHBK TTUM Detail Record write starts", Session["LogFileName"].ToString());
        //    writeLine = "|" + LupCnt.ToString().PadRight(5, ' ') + "|" + gl_AcctNo.ToString().PadRight(16, ' ') + "|" + gl_DRCR_flag.PadRight(14, ' ') + "|" + drMapChbk[4].ToString().PadRight(19, ' ') + "|" + gl_procDT.PadRight(14, ' ') + "|" + gl_Narration.PadRight(35, ' ') + "|";
        //    writeRECORD(writeLine, "TATA_CBKRCVDTTUM_" + gl_FileDT + ".TXT");
        //    disputeId = disputeId + "," + drMapChbk["DISPUTE_ID"].ToString();
        //    TBLName = TBLName + "," + drMapChbk["STATUS_DISP_TBLNAME"].ToString();
        //    activityLog.Write("Day End Process - CHBK TTUM Detail Record write completed", Session["LogFileName"].ToString());
        //}
        //drMapChbk.Close();
        //drMapChbk.Dispose();
        //db.SqlCommmandDispose();

        //if (writeLine.Length != 0)
        //{
        //    activityLog.Write("Day End Process - CHBK TTUM Footer Record write starts", Session["LogFileName"].ToString());
        //    writeRECORD(footerLine, "TATA_CBKRCVDTTUM_" + gl_FileDT + ".TXT");
        //    activityLog.Write("Day End Process - CHBK TTUM Footer Record write completed", Session["LogFileName"].ToString());

        //    disputeId = disputeId.Substring(1);
        //    TBLName = TBLName.Substring(1);

        //    string[] Split_DisputeID = disputeId.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        //    string[] Split_TblName = TBLName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

        //    for (int forLupCnt = 0; forLupCnt <= Split_DisputeID.Length - 1; forLupCnt++)
        //    {

        //        gl_QUERY.Length = 0;
        //        gl_QUERY.Append("UPDATE " + Split_TblName[forLupCnt] + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + "TATA_CBKRCVDTTUM_" + gl_FileDT + ".TXT' WHERE DISPUTE_ID = '" + Split_DisputeID[forLupCnt] + "'");
        //        db.SqlCmd.CommandText = gl_QUERY.ToString();
        //        activityLog.Write("clsExtractandUpload: on Executing- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
        //        count = 0;
        //        count = db.SqlCmd.ExecuteNonQuery();
        //        activityLog.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
        //        db.SqlCommmandDispose();
        //    }
        //}
        //else
        //{ activityLog.Write("Day End Process - RECORD NOT FoUND", Session["LogFileName"].ToString()); }
        //writeLine = string.Empty;


        ////TTUM - CHBK REPREST A/C
        //activityLog.Write("Day End Process -  CHBK REPREST TTUM" + settleDT, Session["LogFileName"].ToString());
        //gl_QUERY.Length = 0;
        //LupCnt = 0;
        //disputeId = string.Empty;
        //TBLName = string.Empty;
        ////gl_QUERY.Append("SELECT  CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE DATE_OF_CLAIM = '" + settleDT + "' AND TYPE = 1 AND DISPUTE_STATUS =2 AND (TEXT_FILE_FLAG = 'N' OR TEXT_FILE_FLAG IS NULL) ");
        ////gl_QUERY.Append("SELECT  CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE SETTLEMENT_DATE='" + settleDT + "' AND TYPE = 1 AND DISPUTE_STATUS =2 AND (TEXT_FILE_FLAG = 'N' OR TEXT_FILE_FLAG IS NULL) ");
        //gl_QUERY.Append("SELECT  CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE SETTLEMENT_DATE='" + settleDT + "' AND TYPE = 1 AND DISPUTE_STATUS =2 AND TEXT_FILE_FLAG = 'Y' ");

        //db.SqlCmd.CommandText = gl_QUERY.ToString();
        //SqlDataReader drMapChbkRep = db.SqlCmd.ExecuteReader();
        //while (drMapChbkRep.Read())
        //{
        //    activityLog.Write("Day End Process - RECORD FoUND", Session["LogFileName"].ToString());
        //    LupCnt = LupCnt + 1;
        //    gl_DRCR_flag = "D";
        //    //dt = Convert.ToDateTime(drMapColumns[0].ToString());
        //    dt = Convert.ToDateTime(drMapChbkRep[0].ToString());
        //    gl_procDT = gl_procDT = dt.ToString("dd-MMM-yy");
        //    gl_FileDT = dt.ToString("ddMMyy") + extractUpload.EJDateConversion("dd-MMM-yy", settleDT, "yyMMdd");
        //    gl_Narration = "CBKREP TXN NO." + drMapChbkRep["REFNUM"].ToString() + "DT." + extractUpload.EJDateConversion("dd/MM/yyyy", drMapChbkRep["TXN_DATE"].ToString().Replace("12:00:00", "").Replace("AM", "").Replace("PM", "").Trim(), "yyMMdd");
        //    gl_Narration = gl_Narration + " BR " + drMapChbkRep[3].ToString();

        //    //if (writeLine.Length != 0)
        //    //{
        //    //    if (gl_headerFlag == false)
        //    //    {
        //    //        writeRECORD(headerLine, "TTUM3_TATA_CBKREP_" + extractUpload.EJDateConversion("dd/MMM/yyyy", gl_procDT, "yyMMdd") + ".TXT");
        //    //        gl_headerFlag = true;
        //    //    }
        //    //}

        //    //if (gl_headerFlag == false)
        //    //{
        //    //    if (writeLine.Length != 0)
        //    //    {
        //    //        writeRECORD(headerLine, "TTUM3_TATA_CBKREP_" + extractUpload.EJDateConversion("dd/MMM/yyyy", gl_procDT, "yyMMdd") + ".TXT");
        //    //        gl_headerFlag = true;
        //    //    }
        //    //}
        //    if (gl_headerFlag == false)
        //    {
        //        writeRECORD(headerLine, "TATA_CBKREPTTUM_" + gl_FileDT + ".TXT");
        //        gl_headerFlag = true;
        //    }
        //    writeLine = "|" + LupCnt.ToString().PadRight(5, ' ') + "|" + gl_AcctNo.ToString().PadRight(16, ' ') + "|" + gl_DRCR_flag.PadRight(14, ' ') + "|" + drMapChbkRep[4].ToString().PadRight(19, ' ') + "|" + gl_procDT.PadRight(14, ' ') + "|" + gl_Narration.PadRight(35, ' ') + "|";
        //    writeRECORD(writeLine, "TATA_CBKREPTTUM_" + gl_FileDT + ".TXT");
        //    disputeId = disputeId + "," + drMapChbkRep["DISPUTE_ID"].ToString();
        //    TBLName = TBLName + "," + drMapChbkRep["STATUS_DISP_TBLNAME"].ToString();
        //}

        //drMapChbkRep.Close();
        //drMapChbkRep.Dispose();
        //db.SqlCommmandDispose();


        //if (writeLine.Length != 0)
        //{
        //    writeRECORD(footerLine, "TATA_CBKREPTTUM_" + gl_FileDT + ".TXT");


        //    disputeId = disputeId.Substring(1);
        //    TBLName = TBLName.Substring(1);

        //    string[] Split_DisputeID = disputeId.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        //    string[] Split_TblName = TBLName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        //    //Split_DisputeID = disputeId.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        //    //Split_TblName = TBLName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

        //    for (int forLupCnt = 0; forLupCnt <= Split_DisputeID.Length - 1; forLupCnt++)
        //    {

        //        gl_QUERY.Length = 0;
        //        gl_QUERY.Append("UPDATE " + Split_TblName[forLupCnt] + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + "TATA_CBKREPTTUM_" + gl_FileDT + ".TXT' WHERE DISPUTE_ID = '" + Split_DisputeID[forLupCnt] + "'");
        //        db.SqlCmd.CommandText = gl_QUERY.ToString();
        //        activityLog.Write("clsExtractandUpload: on Executing- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
        //        count = 0;
        //        count = db.SqlCmd.ExecuteNonQuery();
        //        activityLog.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
        //        db.SqlCommmandDispose();
        //    }
        //}
        //else
        //{ activityLog.Write("Day End Process - RECORD NOT FoUND", Session["LogFileName"].ToString()); }
        //writeLine = string.Empty;
        //        //******************************************************************************************************

        //        //TTUM - CREDITADJ A/C
        //        activityLog.Write("Day End Process -  CREDITADJ TTUM" + settleDT, Session["LogFileName"].ToString());
        //        gl_QUERY.Length = 0;
        //        LupCnt = 0;
        //        //disputeId = string.Empty;
        //        //TBLName = string.Empty;
        //        //gl_QUERY.Append("SELECT  CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE DATE_OF_CLAIM = '" + settleDT + "' AND TYPE = 2 AND (TEXT_FILE_FLAG = 'N' OR TEXT_FILE_FLAG IS NULL) ");
        //        gl_QUERY.Append("SELECT  CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE DATE_OF_CLAIM = '" + settleDT + "' AND TYPE = 2 AND TEXT_FILE_FLAG = 'Y' ");

        //        activityLog.Write("SELECT  CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE DATE_OF_CLAIM = '" + settleDT + "' AND TYPE = 2 AND (TEXT_FILE_FLAG = 'N' OR TEXT_FILE_FLAG IS NULL) ", Session["LogFileName"].ToString());
        //        db.SqlCmd.CommandText = gl_QUERY.ToString();
        //        SqlDataReader drMapCRADJ = db.SqlCmd.ExecuteReader();
        //        while (drMapCRADJ.Read())
        //        {
        //            activityLog.Write("Day End Process - RECORD FoUND", Session["LogFileName"].ToString()); 
        //            LupCnt = LupCnt + 1;
        //            gl_DRCR_flag = "C";
        //            //dt = Convert.ToDateTime(drMapColumns[0].ToString());
        //            dt = Convert.ToDateTime(drMapCRADJ[0].ToString());
        //            gl_procDT = gl_procDT = dt.ToString("dd-MMM-yy");
        //            gl_FileDT = dt.ToString("ddMMyy") + extractUpload.EJDateConversion("dd-MMM-yy", settleDT, "yyMMdd");
        //            gl_Narration = "CRADJ TXN NO." + drMapCRADJ["REFNUM"].ToString() + "DT." + extractUpload.EJDateConversion("dd/MM/yyyy", drMapCRADJ["TXN_DATE"].ToString().Replace("12:00:00", "").Replace("AM", "").Replace("PM", "").Trim(), "yyMMdd");
        //            gl_Narration = gl_Narration + " BR " + drMapCRADJ[3].ToString();

        //            //if (writeLine.Length != 0)
        //            //{
        //            //    if (gl_headerFlag == false)
        //            //    {
        //            //        writeRECORD(headerLine, "TTUM5_TATA_CRADJ_" + extractUpload.EJDateConversion("dd/MMM/yyyy", gl_procDT, "yyMMdd") + ".TXT");
        //            //        gl_headerFlag = true;
        //            //    }
        //            //}

        //            //if (gl_headerFlag == false)
        //            //{
        //            //    if (writeLine.Length != 0)
        //            //    {
        //            //        writeRECORD(headerLine, "TTUM5_TATA_CRADJ_" + extractUpload.EJDateConversion("dd/MMM/yyyy", gl_procDT, "yyMMdd") + ".TXT");
        //            //        gl_headerFlag = true;
        //            //    }
        //            //}
        //            //    //********************************//
        //            //else if (gl_headerFlag == true)
        //            //{
        //            //    writeRECORD(headerLine, "TTUM5_TATA_CRADJ_" + extractUpload.EJDateConversion("dd/MMM/yyyy", gl_procDT, "yyMMdd") + ".TXT");
        //            //    gl_headerFlag = true;
        //            //}
        //            //********************************//

        //            if (gl_headerFlag == false)
        //            {
        //                writeRECORD(headerLine, "TATA_CRADJTTUM_" + gl_FileDT + ".TXT");
        //                gl_headerFlag = true;
        //            }
        //            writeLine = "|" + LupCnt.ToString().PadRight(5, ' ') + "|" + gl_AcctNo.ToString().PadRight(16, ' ') + "|" + gl_DRCR_flag.PadRight(14, ' ') + "|" + drMapCRADJ[4].ToString().PadRight(19, ' ') + "|" + gl_procDT.PadRight(14, ' ') + "|" + gl_Narration.PadRight(35, ' ') + "|";
        //            writeRECORD(writeLine, "TATA_CRADJTTUM_" + gl_FileDT + ".TXT");
        //            disputeId = disputeId + "," + drMapCRADJ["DISPUTE_ID"].ToString();
        //            TBLName = TBLName + "," + drMapCRADJ["STATUS_DISP_TBLNAME"].ToString();
        //        }

        //        drMapCRADJ.Close();
        //        drMapCRADJ.Dispose();
        //        db.SqlCommmandDispose();


        //        if (writeLine.Length != 0)
        //        {
        //            writeRECORD(footerLine, "TATA_CRADJTTUM_" + gl_FileDT + ".TXT");


        //            disputeId = disputeId.Substring(1);
        //            TBLName = TBLName.Substring(1);

        //            string[] Split_DisputeID = disputeId.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        //            string[] Split_TblName = TBLName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        //            //Split_DisputeID = disputeId.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        //            //Split_TblName = TBLName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

        //            for (int forLupCnt = 0; forLupCnt <= Split_DisputeID.Length - 1; forLupCnt++)
        //            {

        //                gl_QUERY.Length = 0;
        //                gl_QUERY.Append("UPDATE " + Split_TblName[forLupCnt] + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + "TATA_CRADJTTUM_" + gl_FileDT + ".TXT' WHERE DISPUTE_ID = '" + Split_DisputeID[forLupCnt] + "'");
        //                db.SqlCmd.CommandText = gl_QUERY.ToString();
        //                activityLog.Write("clsExtractandUpload: on Executing- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
        //                count = 0;
        //                count = db.SqlCmd.ExecuteNonQuery();
        //                activityLog.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
        //                db.SqlCommmandDispose();
        //            }
        //        }
        //        else
        //        { activityLog.Write("Day End Process - RECORD NOT FoUND", Session["LogFileName"].ToString()); }

        //        writeLine = string.Empty;

        //        //TTUM - CHBK DEBITADJ A/C
        //        activityLog.Write("Day End Process -  DEBITADJ TTUM" + settleDT, Session["LogFileName"].ToString());
        //        gl_QUERY.Length = 0;
        //        LupCnt = 0;
        //        disputeId = string.Empty;
        //        TBLName = string.Empty;
        //        //gl_QUERY.Append("SELECT  CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE DATE_OF_CLAIM = '" + settleDT + "' AND TYPE = 2 AND (TEXT_FILE_FLAG = 'N' OR TEXT_FILE_FLAG IS NULL) ");
        //        gl_QUERY.Append("SELECT CONVERT(DATE,GETDATE(),103), TXN_DATE,REFNUM,SUBSTRING(TERMINAL_ID,3,4), CLAIM_AMT,DISPUTE_ID,STATUS_DISP_TBLNAME FROM DISPUTE_ADJ_VIEW WHERE DATE_OF_CLAIM = '" + settleDT + "' AND TYPE = 2 AND TEXT_FILE_FLAG = 'Y' ");

        //        activityLog.Write(gl_QUERY.ToString()  , Session["LogFileName"].ToString());
        //        db.SqlCmd.CommandText = gl_QUERY.ToString();
        //        SqlDataReader drMapDRADJ = db.SqlCmd.ExecuteReader();
        //        while (drMapDRADJ.Read())
        //        {
        //            activityLog.Write("Day End Process - RECORD FoUND", Session["LogFileName"].ToString());
        //            LupCnt = LupCnt + 1;
        //            gl_DRCR_flag = "D";
        //            //dt = Convert.ToDateTime(drMapColumns[0].ToString());
        //            dt = Convert.ToDateTime(drMapDRADJ[0].ToString());
        //            gl_procDT = gl_procDT = dt.ToString("dd-MMM-yy");
        //            gl_FileDT = dt.ToString("ddMMyy") + extractUpload.EJDateConversion("dd-MMM-yy", settleDT, "yyMMdd");
        //            gl_Narration = "DRADJ TXN NO." + drMapDRADJ["REFNUM"].ToString() + "DT." + extractUpload.EJDateConversion("dd/MM/yyyy", drMapDRADJ["TXN_DATE"].ToString().Replace("12:00:00", "").Replace("AM", "").Replace("PM", "").Trim(), "yyMMdd");
        //            gl_Narration = gl_Narration + " BR " + drMapDRADJ[3].ToString();


        //            //if (writeLine.Length != 0)
        //            //{
        //            //    if (gl_headerFlag == false)
        //            //    {
        //            //        writeRECORD(headerLine, "TTUM6_TATA_DRADJ_" + extractUpload.EJDateConversion("dd/MMM/yyyy", gl_procDT, "yyMMdd") + ".TXT");
        //            //        gl_headerFlag = true;
        //            //    }
        //            //}

        //            //if (gl_headerFlag == false)
        //            //{
        //            //    if (writeLine.Length != 0)
        //            //    {
        //            //        writeRECORD(headerLine, "TTUM6_TATA_DRADJ_" + extractUpload.EJDateConversion("dd/MMM/yyyy", gl_procDT, "yyMMdd") + ".TXT");
        //            //        gl_headerFlag = true;
        //            //    }
        //            //}
        //            //    //*******************************
        //            //else if (gl_headerFlag == true)
        //            //{
        //            //    writeRECORD(headerLine, "TTUM6_TATA_DRADJ_" + extractUpload.EJDateConversion("dd/MMM/yyyy", gl_procDT, "yyMMdd") + ".TXT");
        //            //    gl_headerFlag = true;
        //            //}
        //            //*******************************

        //            if (gl_headerFlag == true)
        //            {
        //                writeRECORD(headerLine, "TATA_DRADJTTUM_" + gl_FileDT + ".TXT");
        //                gl_headerFlag = true;
        //            }
        //            writeLine = "|" + LupCnt.ToString().PadRight(5, ' ') + "|" + gl_AcctNo.ToString().PadRight(16, ' ') + "|" + gl_DRCR_flag.PadRight(14, ' ') + "|" + drMapDRADJ[4].ToString().PadRight(19, ' ') + "|" + gl_procDT.PadRight(14, ' ') + "|" + gl_Narration.PadRight(35, ' ') + "|";
        //            writeRECORD(writeLine, "TATA_DRADJTTUM_" + gl_FileDT + ".TXT");
        //            disputeId = disputeId + "," + drMapDRADJ["DISPUTE_ID"].ToString();
        //            TBLName = TBLName + "," + drMapDRADJ["STATUS_DISP_TBLNAME"].ToString();
        //        }

        //        drMapDRADJ.Close();
        //        drMapDRADJ.Dispose();
        //        db.SqlCommmandDispose();


        //        if (writeLine.Length != 0)
        //        {
        //            writeRECORD(footerLine, "TATA_DRADJTTUM_" + gl_procDT + ".TXT");


        //            disputeId = disputeId.Substring(1);
        //            TBLName = TBLName.Substring(1);

        //            string[] Split_DisputeID = disputeId.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        //            string[] Split_TblName = TBLName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        //            //Split_DisputeID = disputeId.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        //            //Split_TblName = TBLName.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

        //            for (int forLupCnt = 0; forLupCnt <= Split_DisputeID.Length - 1; forLupCnt++)
        //            {

        //                gl_QUERY.Length = 0;
        //                gl_QUERY.Append("UPDATE " + Split_TblName[forLupCnt] + " SET TEXT_FILE_FLAG = 'Y',TEXT_FILE_DATE = CONVERT(DATE,GETDATE(),103), TEXT_FILE_NAME = '" + "TATA_DRADJTTUM_" + gl_FileDT + ".TXT' WHERE DISPUTE_ID = '" + Split_DisputeID[forLupCnt] + "'");
        //                db.SqlCmd.CommandText = gl_QUERY.ToString();
        //                activityLog.Write("clsExtractandUpload: on Executing- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
        //                count = 0;
        //                count = db.SqlCmd.ExecuteNonQuery();
        //                activityLog.Write("Rows Affected : " + count, HttpContext.Current.Session["LogFileName"].ToString());
        //                db.SqlCommmandDispose();
        //            }
        //        }
        //        else
        //        { activityLog.Write("Day End Process - RECORD NOT FoUND", Session["LogFileName"].ToString()); }

        //        writeLine = string.Empty;

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        activityLog.Write("DayEnd Process:- Exception: " + ex.Message, Session["LogFileName"].ToString());        
        //        return false; 
        //    }
        //    finally
        //    {
        //    }
        //}

        public void writeRECORD(string recordLine, string writeFileNamePath)
        {
            //WRITING THE EXTRACTED LINES
            StreamWriter swExtractFile;
            if (File.Exists(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\TTUM\\" + writeFileNamePath))
            {
                swExtractFile = File.AppendText(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\TTUM\\" + writeFileNamePath);
            }
            else
            {
                swExtractFile = File.CreateText(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\TTUM\\" + writeFileNamePath);
            }
            swExtractFile.WriteLine(recordLine);
            swExtractFile.Close();
        }
        public void TTUMgenerateProcess(string settleDT, string gl_TBLNAME, string TTUMFileName)
        {
            StringBuilder gl_QUERY = new StringBuilder();
            try
            {
                string MsgFields = "";
                string TabFields = "";
                string Fld_Format = "";
                string FldReq = "";
                string DefaulVal = "";
                string Table_Fld_Name = "";
                string FileGenDate = "";
                string Validlength;
                string DetailLine = "";
                string ExtractedLine = "";
                char PadValue = ' ';
                string FileDate = "";
                string Bcode = "";
                string FileName = "";
                Int32 FldLength;
                string Migration_Date = "";
                Int32 i;
                Int32 FileID = 00;
                Int32 Count = 0;
                string Total_Amount = "0.00";
                Int32 TotalRecordCount = 0;
                int Amount_Source_fld_Length = 0;
                string[] MsgFldSplit;
                string[] FldLengthSplit;
                string[] FldReqFlagSplit;
                string[] FldFormatSplit;
                string[] TblFieldsSplit;
                string[] DefaultSplitVal;
                string[] split_glSeqNo;
                string fetchSqlQRY = string.Empty;
                string tblName = string.Empty;
                string glSeqNo = string.Empty;

                string OrgFileName = TTUMFileName;
                FileGenDate = settleDT;
                DateTime dt = Convert.ToDateTime(FileGenDate.ToString().Trim());
                FileDate = dt.ToString("ddMMyy");
                FileGenDate = dt.ToString("dd-MMM-yy");
                Migration_Date = dt.AddDays(1).ToString("dd-MM-yyyy");
                OrgFileName = OrgFileName + FileDate.ToString().Trim();

                //db.SqlConnectionOpen();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    //db.SqlCmd.CommandText = "SELECT FILE_NAME FROM RECON_TTUMFILE_INFO WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND FILE_NAME='" + OrgFileName.Trim() + "'";
                    //activityLog.Write("DEP:- " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                    OracleDataReader drChkFile = objDayendProcess.Oracle_TTUMgenerateProcess(HttpContext.Current.Session["FinID"].ToString(), OrgFileName.Trim());
                    if (drChkFile.HasRows)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Already File Generated for this business Date..!')", true);
                    }
                    drChkFile.Dispose();
                    drChkFile.Close();
                    //db.SqlCommmandDispose();
                }
                else
                {
                    //db.SqlCmd.CommandText = "SELECT FILE_NAME FROM RECON_TTUMFILE_INFO WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND FILE_NAME='" + OrgFileName.Trim() + "'";
                    //activityLog.Write("DEP:- " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                    SqlDataReader drChkFile = objDayendProcess.TTUMgenerateProcess(HttpContext.Current.Session["FinID"].ToString(), OrgFileName.Trim());
                    if (drChkFile.HasRows)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Already File Generated for this business Date..!')", true);
                    }
                    drChkFile.Dispose();
                    drChkFile.Close();
                    //db.SqlCommmandDispose();
                }

                Table_Fld_Name = "";
                XmlDocument XMLDom = new XmlDocument();
                XMLDom.Load(HttpContext.Current.Request.PhysicalApplicationPath + "XmlFiles/XMLTTUMFILE.xml");
                MsgFields = XMLDom.SelectSingleNode("Configuration/Detail_Message_Segment1/MsgFields").InnerText.ToString();
                TabFields = XMLDom.SelectSingleNode("Configuration/Detail_Message_Segment1/TabFields").InnerText.ToString();
                Validlength = XMLDom.SelectSingleNode("Configuration/Detail_Message_Segment1/Validlength").InnerText.ToString();
                Fld_Format = XMLDom.SelectSingleNode("Configuration/Detail_Message_Segment1/format").InnerText.ToString();
                FldReq = XMLDom.SelectSingleNode("Configuration/Detail_Message_Segment1/FlDREQ").InnerText.ToString();
                DefaulVal = XMLDom.SelectSingleNode("Configuration/Detail_Message_Segment1/DEFAULTVAL").InnerText.ToString();

                MsgFldSplit = MsgFields.ToString().Trim().Split(',');
                TblFieldsSplit = TabFields.ToString().Trim().Split(',');
                FldLengthSplit = Validlength.ToString().Trim().Split(',');
                FldFormatSplit = Fld_Format.ToString().Trim().Split(',');
                FldReqFlagSplit = FldReq.ToString().Trim().Split(',');
                DefaultSplitVal = DefaulVal.ToString().Trim().Split(',');

                for (int tabfld = 0; tabfld < TblFieldsSplit.Length; tabfld++)
                {
                    if (TblFieldsSplit[tabfld] != "")
                    {
                        Table_Fld_Name = Table_Fld_Name.Trim() + "," + TblFieldsSplit[tabfld].Trim();
                    }
                }

                Table_Fld_Name = Table_Fld_Name.Substring(1);
                //fetchSqlQRY = "SELECT COUNT(*) FROM " + gl_TBLNAME + " WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND RESERVE_2 IS NULL AND POSTING_DATE='" + FileGenDate.ToString().Trim() + "'";
                //activityLog.Write("DEP:- " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                //db.SqlCmd.CommandText = fetchSqlQRY;
                //TotalRecordCount = Convert.ToInt32(db.SqlCmd.ExecuteScalar());
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    TotalRecordCount = Convert.ToInt32(objDayendProcess.TTUMgenerateProcess1(HttpContext.Current.Session["FinID"].ToString(),gl_TBLNAME, FileGenDate.ToString().Trim()));
                    if (TotalRecordCount > 0)
                    {
                        try
                        {
                            OrgFileName = OrgFileName + "_0";
                            //db.SqlTransaction();
                            //db.SqlCmd.CommandText = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + Session["FinID"].ToString().Trim() + "','" + FileGenDate.ToString().Trim() + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "','" + OrgFileName.Trim() + "','" + TotalRecordCount.ToString().Trim() + "','NOT COMPLETED')";
                            //activityLog.Write("DEP:- " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                            //db.SqlCmd.ExecuteNonQuery();
                            //db.SqlCommmandDispose();
                            objDayendProcess.Oracle_TTUMgenerateProcess2(HttpContext.Current.Session["FinID"].ToString(), FileGenDate.ToString().Trim(), Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy"), OrgFileName.ToString().Trim(), TotalRecordCount.ToString().Trim());

                            //db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "','" + FileGenDate.ToString().Trim() + "','" + OrgFileName.Trim() + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                            //activityLog.Write("TTUM - " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                            //db.SqlCmd.ExecuteNonQuery();
                            //db.SqlCommmandDispose();
                            objDayendProcess.Oracle_TTUMgenerateProcess3(HttpContext.Current.Session["FinID"].ToString(), FileGenDate.ToString().Trim(), Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date,"dd-MMM-yy"), OrgFileName.ToString().Trim(), Session["UserName"].ToString());
                            //db.SqlTxnCommit();
                        }
                        catch (Exception ex)
                        {
                            objDayendProcess.Write("DEP:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                            //db.SqlTxnRollback();
                        }
                    }
                }
                else
                {
                    TotalRecordCount = Convert.ToInt32(objDayendProcess.TTUMgenerateProcess1(HttpContext.Current.Session["FinID"].ToString(),gl_TBLNAME, FileGenDate.ToString().Trim()));
                    if (TotalRecordCount > 0)
                    {
                        try
                        {
                            OrgFileName = OrgFileName + "_0";
                            //db.SqlTransaction();
                            //db.SqlCmd.CommandText = "INSERT INTO RECON_TTUMFILE_INFO VALUES('" + Session["FinID"].ToString().Trim() + "','" + FileGenDate.ToString().Trim() + "','" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "','" + OrgFileName.Trim() + "','" + TotalRecordCount.ToString().Trim() + "','NOT COMPLETED')";
                            //activityLog.Write("DEP:- " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                            //db.SqlCmd.ExecuteNonQuery();
                            //db.SqlCommmandDispose();
                            objDayendProcess.TTUMgenerateProcess2(HttpContext.Current.Session["FinID"].ToString(), FileGenDate.ToString().Trim(), Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy"), OrgFileName.ToString().Trim(), TotalRecordCount.ToString().Trim());

                            //db.SqlCmd.CommandText = "INSERT INTO RECON_TEXTFILE_TXN_INFO(FIN_ID,TXN_SETTLED_DATE,TEXT_FILE_NAME,TEXT_FILE_DATE,TEXT_FILE_USER) VALUES('" + Session["FinID"].ToString().Trim() + "','" + FileGenDate.ToString().Trim() + "','" + OrgFileName.Trim() + "',CONVERT(DATE,GETDATE(),103),'" + Session["UserName"].ToString() + "')";
                            //activityLog.Write("TTUM - " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                            //db.SqlCmd.ExecuteNonQuery();
                            //db.SqlCommmandDispose();
                            objDayendProcess.TTUMgenerateProcess3(HttpContext.Current.Session["FinID"].ToString(), FileGenDate.ToString().Trim(),OrgFileName.ToString().Trim(),Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy"), Session["UserName"].ToString());
                            //db.SqlTxnCommit();
                        }
                        catch (Exception ex)
                        {
                            objDayendProcess.Write("DEP:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                            //db.SqlTxnRollback();
                        }
                    }
                }
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    //<TabFields>AC_NUM1,CURRENCY_CODE,,,AMOUNT_SETTLEMENT,,,REFNUM,,,,,,,,,,</TabFields>
                    //fetchSqlQRY = "SELECT PARTICULARS,TXN_SEQ_NO,POSTING_ACCOUNT,UNIQUE_SEQ_NO,MODEENTRY FROM " + gl_TBLNAME + " WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND RESERVE_2 IS NULL AND POSTING_DATE='" + FileGenDate.ToString().Trim() + "' ORDER BY UNIQUE_SEQ_NO";
                    //db.SqlCmd.CommandText = fetchSqlQRY;
                    //activityLog.Write("DEP:- " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                    OracleDataReader drFetchGLDetails = objDayendProcess.Oracle_TTUMgenerateProcess4(HttpContext.Current.Session["FinID"].ToString(), gl_TBLNAME, FileGenDate.ToString().Trim());
                    while (drFetchGLDetails.Read())
                    {
                        if ((drFetchGLDetails["MODEENTRY"].ToString().Contains("CHBK")) || (drFetchGLDetails["MODEENTRY"].ToString().Contains("CRADJ")) || (drFetchGLDetails["MODEENTRY"].ToString().Contains("DRADJ")))
                        {
                            glSeqNo = glSeqNo + "," + drFetchGLDetails["UNIQUE_SEQ_NO"].ToString();
                        }
                    }
                    drFetchGLDetails.Dispose();
                    drFetchGLDetails.Close();
                    //db.SqlCommmandDispose();
                }
                else
                {
                    //<TabFields>AC_NUM1,CURRENCY_CODE,,,AMOUNT_SETTLEMENT,,,REFNUM,,,,,,,,,,</TabFields>
                    //fetchSqlQRY = "SELECT PARTICULARS,TXN_SEQ_NO,POSTING_ACCOUNT,UNIQUE_SEQ_NO,MODEENTRY FROM " + gl_TBLNAME + " WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND RESERVE_2 IS NULL AND POSTING_DATE='" + FileGenDate.ToString().Trim() + "' ORDER BY UNIQUE_SEQ_NO";
                    //db.SqlCmd.CommandText = fetchSqlQRY;
                    //activityLog.Write("DEP:- " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                    SqlDataReader drFetchGLDetails = objDayendProcess.TTUMgenerateProcess4(HttpContext.Current.Session["FinID"].ToString(), gl_TBLNAME, FileGenDate.ToString().Trim());
                    while (drFetchGLDetails.Read())
                    {
                        if ((drFetchGLDetails["MODEENTRY"].ToString().Contains("CHBK")) || (drFetchGLDetails["MODEENTRY"].ToString().Contains("CRADJ")) || (drFetchGLDetails["MODEENTRY"].ToString().Contains("DRADJ")))
                        {
                            glSeqNo = glSeqNo + "," + drFetchGLDetails["UNIQUE_SEQ_NO"].ToString();
                        }
                    }
                    drFetchGLDetails.Dispose();
                    drFetchGLDetails.Close();
                    //db.SqlCommmandDispose();
                }
                if (glSeqNo.Trim() != "")
                {
                    glSeqNo = glSeqNo.Substring(1);
                    split_glSeqNo = glSeqNo.ToString().Trim().Split(',');

                    Table_Fld_Name = Table_Fld_Name.Replace("AC_NUM1", "POSTING_ACCOUNT AS AC_NUM1");
                    Table_Fld_Name = Table_Fld_Name.Replace("AMOUNT_SETTLEMENT", "AMOUNT AS AMOUNT_SETTLEMENT");
                    Table_Fld_Name = Table_Fld_Name.Replace("CURRENCY_CODE", "'INR' AS CURRENCY_CODE");
                    Table_Fld_Name = Table_Fld_Name.Replace("REFNUM", "PARTICULARS AS REFNUM");
                    Table_Fld_Name = Table_Fld_Name.Replace("DEBIT", "CASE WHEN DEBIT <> 0 THEN 'D' ELSE (CASE WHEN CREDIT <> 0 THEN 'C' END)END AS DEBIT");
                    Table_Fld_Name = Table_Fld_Name.Replace("TERMINAL_ID", "RESERVE_1 AS TERMINAL_ID");
                    //Table_Fld_Name = Table_Fld_Name + ",CASE WHEN DEBIT <> 0 THEN 'D' ELSE (CASE WHEN CREDIT <> 0 THEN 'C' END)END AS DEBIT";  
                    for (int lupCount = 0; lupCount < split_glSeqNo.Length - 1; lupCount++)
                    {
                        //Table_Fld_Name = Table_Fld_Name.Replace("AC_NUM1", "SUBSTRING (TERMINAL_ID,3,4) + '1032220001'  AS AC_NUM1");
                        //Table_Fld_Name = Table_Fld_Name.Replace("AC_NUM1", "'17351060115299'  AS AC_NUM1");
                        //fetchSqlQRY = "SELECT " + Table_Fld_Name + " FROM " + gl_TBLNAME + " WHERE UNIQUE_SEQ_NO ='" + split_glSeqNo[lupCount] + "'";
                        //db.SqlFillDataSet(fetchSqlQRY);
                        //db.SqlDS.Tables[0].TableName = gl_TBLNAME;
                        DataSet ds = objDayendProcess.TTUMgenerateProcess5(Table_Fld_Name, gl_TBLNAME, split_glSeqNo[lupCount]);
                        ds.Tables[0].TableName = gl_TBLNAME;
                        if (ds.Tables[gl_TBLNAME].Rows.Count != 0)
                        {
                            foreach (DataRow drFileGen in ds.Tables[gl_TBLNAME].Rows)
                            {
                                //if (Count <= TotalRecordCount)
                                //{
                                FileName = OrgFileName.Trim() + "_0" + FileID.ToString().Trim();
                                ExtractedLine = "";
                                DetailLine = "";
                                Bcode = "";
                                for (i = 0; i < MsgFldSplit.Length; i++)
                                {
                                    FldLength = Convert.ToInt32(FldLengthSplit[i].ToString().Trim());
                                    if (FldFormatSplit[i].ToString().Trim() == "N")
                                    {
                                        PadValue = '0';
                                    }
                                    else
                                    {
                                        PadValue = ' ';
                                    }

                                    if (FldReqFlagSplit[i].ToString().Trim() == "Y")
                                    {
                                        if (TblFieldsSplit[i].ToString().Trim() == "CURRENCY_CODE")
                                        {
                                            //db.SqlCmd.CommandText = "SELECT CUR_NAME FROM RECON_CURRENCY_CODE WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND CUR_CODE='" + drFileGen[TblFieldsSplit[i]].ToString().Trim() + "'";
                                            //SqlDataReader drCurCode = db.SqlCmd.ExecuteReader();
                                            //if (drCurCode.Read())
                                            //{
                                            //    DetailLine = drCurCode["CUR_NAME"].ToString().Trim();
                                            //}
                                            DetailLine = "INR";
                                        }
                                        if (TblFieldsSplit[i].ToString().Trim() == "DEBIT")
                                        {
                                            //db.SqlCmd.CommandText = "SELECT CUR_NAME FROM RECON_CURRENCY_CODE WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND CUR_CODE='" + drFileGen[TblFieldsSplit[i]].ToString().Trim() + "'";
                                            //SqlDataReader drCurCode = db.SqlCmd.ExecuteReader();
                                            //if (drCurCode.Read())
                                            //{
                                            //    DetailLine = drCurCode["CUR_NAME"].ToString().Trim();
                                            //}
                                            DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim();
                                        }
                                        if (TblFieldsSplit[i].ToString().Trim() == "REFNUM")
                                        {
                                            //DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim();
                                            DetailLine = Bcode.Substring(0, 4);
                                            DetailLine = DetailLine + "1040010002";
                                        }

                                        if (FldFormatSplit[i].ToString().Trim() == "N")
                                        {
                                            if (TblFieldsSplit[i].ToString().Trim() == "AMOUNT_SETTLEMENT")
                                            {
                                                Amount_Source_fld_Length = FldLength;
                                                Decimal TempVal = Convert.ToDecimal(drFileGen[TblFieldsSplit[i]].ToString().Trim());
                                                DetailLine = (TempVal).ToString();
                                                Decimal Tot_Amount = 0;
                                                Tot_Amount = Convert.ToDecimal(Total_Amount.ToString()) + Convert.ToDecimal(DetailLine.Trim());
                                                Total_Amount = Tot_Amount.ToString().Trim();

                                            }
                                            if (TblFieldsSplit[i].ToString().Trim() == "AC_NUM1")
                                            {
                                                Bcode = drFileGen[TblFieldsSplit[i]].ToString().Trim();
                                            }
                                        }

                                        if (DetailLine == "")
                                        {
                                            if (drFileGen[TblFieldsSplit[i]].ToString().Trim().Length == Convert.ToInt32(FldLengthSplit[i].ToString().Trim()))
                                            {
                                                DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim();
                                            }
                                            else
                                            {
                                                if (TblFieldsSplit[i].ToString().Trim() == "AC_NUM1")
                                                {
                                                    DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim().PadLeft(14, PadValue);
                                                    DetailLine = DetailLine.PadRight(Convert.ToInt32(FldLength), ' ');
                                                }
                                                else
                                                {
                                                    DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim().PadLeft(Convert.ToInt32(FldLength), PadValue);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (DetailLine.Length != Convert.ToInt32(FldLengthSplit[i].ToString().Trim()))
                                            {
                                                DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim().PadLeft(Convert.ToInt32(FldLength), PadValue);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        DetailLine = "";
                                        if (MsgFldSplit[i].ToString().Trim() == "SERVICE OUTLET")
                                        {
                                            DetailLine = Bcode.ToString().Trim().Substring(0, 4);
                                            DetailLine = DetailLine.PadRight(Convert.ToInt32(FldLength), PadValue);
                                        }

                                        if (MsgFldSplit[i].ToString().Trim() == "PART TRAN TYPE")
                                        {
                                            DetailLine = "C";
                                        }

                                        if (MsgFldSplit[i].ToString().Trim() == "TXN PARTICULARS")
                                        {
                                            string refNum = drFileGen["REFNUM"].ToString().Trim();
                                            string[] Split_refNum;
                                            Split_refNum = refNum.ToString().Trim().Split('^');

                                            DetailLine = ("NFS TXN" + FileDate.ToString().Trim() + " - " + (Split_refNum[1].ToString().Trim().PadLeft(12, '0'))).ToString().Trim().PadRight(Convert.ToInt32(FldLength), PadValue);
                                        }

                                        if (MsgFldSplit[i].ToString().Trim() == "VALUE DATE")
                                        {
                                            DetailLine = Migration_Date;
                                        }

                                        if (DetailLine == "")
                                        {
                                            DetailLine = DetailLine.ToString().Trim().PadRight(Convert.ToInt32(FldLength), PadValue);

                                        }
                                    }

                                    ExtractedLine = ExtractedLine + DetailLine;

                                }

                                writeRECORD(ExtractedLine, FileName);
                                Count = Count + 1;

                                if ((Count % 7999) == 0 || (Count == TotalRecordCount))
                                {
                                    ExtractedLine = "17351040030007  INR1735    D" + Total_Amount.Trim().PadLeft(Amount_Source_fld_Length, '0') + "NFS TXN" + FileDate.Trim() + "                                                                                                                " + Migration_Date.Trim();
                                    writeRECORD(ExtractedLine, FileName);
                                    Total_Amount = "0.00";

                                    FileID = FileID + 1;
                                    continue;
                                }
                            }
                            //
                            try
                            {
                                //db.SqlTransaction();
                                //db.SqlCmd.CommandText = "UPDATE RECON_TTUMFILE_INFO SET STATUS='COMPLETED' WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND FILE_SETTLE_DATE='" + FileGenDate.ToString().Trim() + "' AND FILE_GENERATE_DATE='" + Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy") + "' AND FILE_NAME='" + OrgFileName.Trim() + "'";
                                //activityLog.Write("DEP:- " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                                //db.SqlCmd.ExecuteNonQuery();
                                //db.SqlCommmandDispose();
                                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                                {
                                    objDayendProcess.Oracle_TTUMgenerateProcess6(HttpContext.Current.Session["FinID"].ToString(), FileGenDate.Trim(), Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy"), OrgFileName.ToString().Trim());
                                }
                                else
                                {
                                    objDayendProcess.TTUMgenerateProcess6(HttpContext.Current.Session["FinID"].ToString(), FileGenDate.Trim(), Microsoft.VisualBasic.Strings.Format(DateTime.Now.Date, "dd-MMM-yy"), OrgFileName.ToString().Trim());
                                }
                                //db.SqlTxnCommit();
                                //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('TTUM FILE GENERATED SUCCESSFULLY..!')", true);
                            }
                            catch (Exception ex)
                            {
                                objDayendProcess.Write("DEP:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                                //db.SqlTxnRollback();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                objDayendProcess.Write("DEP:- Exception: " + ex.Message, Session["LogFileName"].ToString());
            }
            finally
            {

            }
        }
        public int TTUMgenerate_gl(string settleDT, string gl_name, string OP_gl_name, string ModEntry, string TTUM_FileName)
        {
            Int32 Count = 0;
            StringBuilder gl_QUERY = new StringBuilder();
            try
            {
                string FinID = Session["FinID"].ToString();
                string MsgFields = string.Empty ;
                string TabFields = string.Empty;
                string Fld_Format = string.Empty;
                string FldReq = string.Empty;
                string DefaulVal = string.Empty;
                string Table_Fld_Name = string.Empty;
                string FileGenDate = string.Empty;
                string Validlength = string.Empty;
                string DetailLine = string.Empty;
                string ExtractedLine = string.Empty;
                char PadValue = ' ';
                string FileDate = string.Empty;
                string Bcode = string.Empty;
                string FileName = string.Empty;
                Int32 FldLength;
                string Migration_Date = string.Empty;
                Int32 i;
                //Int32 FileID = 0;

                string Total_Amount = "0.00";
                //Int32 TotalRecordCount = 0;
                int Amount_Source_fld_Length = 0;
                string[] MsgFldSplit;
                string[] FldLengthSplit;
                string[] FldReqFlagSplit;
                string[] FldFormatSplit;
                string[] TblFieldsSplit;
                string[] DefaultSplitVal;
                string[] split_glSeqNo;
                string fetchSqlQRY = string.Empty;
                string tblName = string.Empty;
                string glSeqNo = string.Empty;

                string OrgFileName = "";
                FileGenDate = settleDT;
                DateTime dt = Convert.ToDateTime(FileGenDate.ToString().Trim());
                FileDate = dt.ToString("ddMMyy");
                FileGenDate = dt.ToString("dd-MMM-yy");
                Migration_Date = dt.AddDays(1).ToString("dd-MM-yyyy");
                //OrgFileName = TTUM_FileName + "_" + FileDate.ToString().Trim();
                OrgFileName = TTUM_FileName;

                //db.SqlConnectionOpen();
                //db.SqlCmd.CommandText = "SELECT FILE_NAME FROM RECON_TTUMFILE_INFO WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND FILE_NAME='" + OrgFileName.Trim() + "'";
                //activityLog.Write("DEP:- " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDataReader drChkFile = objDayendProcess.Oracle_TTUMgenerate_gl(HttpContext.Current.Session["FinID"].ToString(), OrgFileName.ToString().Trim());
                    if (drChkFile.HasRows)
                    {
                        drChkFile.Dispose();
                        drChkFile.Close();
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Already File Generated for this business Date..!')", true);
                        return 0;
                    }
                    drChkFile.Dispose();
                    drChkFile.Close();
                    //db.SqlCommmandDispose();
                }
                else
                {
                    SqlDataReader drChkFile = objDayendProcess.TTUMgenerate_gl(HttpContext.Current.Session["FinID"].ToString(), OrgFileName.ToString().Trim());
                    if (drChkFile.HasRows)
                    {
                        drChkFile.Dispose();
                        drChkFile.Close();
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Already File Generated for this business Date..!')", true);
                        return 0;
                    }
                    drChkFile.Dispose();
                    drChkFile.Close();
                    //db.SqlCommmandDispose();
                }

                Table_Fld_Name = "";
                XmlDocument XMLDom = new XmlDocument();
                XMLDom.Load(HttpContext.Current.Request.PhysicalApplicationPath + "XmlFiles/XMLTTUMFILE.xml");
                MsgFields = XMLDom.SelectSingleNode("Configuration/Detail_Message_Segment1/MsgFields").InnerText.ToString();
                TabFields = XMLDom.SelectSingleNode("Configuration/Detail_Message_Segment1/TabFields").InnerText.ToString();
                Validlength = XMLDom.SelectSingleNode("Configuration/Detail_Message_Segment1/Validlength").InnerText.ToString();
                Fld_Format = XMLDom.SelectSingleNode("Configuration/Detail_Message_Segment1/format").InnerText.ToString();
                FldReq = XMLDom.SelectSingleNode("Configuration/Detail_Message_Segment1/FlDREQ").InnerText.ToString();
                DefaulVal = XMLDom.SelectSingleNode("Configuration/Detail_Message_Segment1/DEFAULTVAL").InnerText.ToString();

                MsgFldSplit = MsgFields.ToString().Trim().Split(',');
                TblFieldsSplit = TabFields.ToString().Trim().Split(',');
                FldLengthSplit = Validlength.ToString().Trim().Split(',');
                FldFormatSplit = Fld_Format.ToString().Trim().Split(',');
                FldReqFlagSplit = FldReq.ToString().Trim().Split(',');
                DefaultSplitVal = DefaulVal.ToString().Trim().Split(',');

                for (int tabfld = 0; tabfld < TblFieldsSplit.Length; tabfld++)
                {
                    if (TblFieldsSplit[tabfld] != "")
                    {
                        Table_Fld_Name = Table_Fld_Name.Trim() + "," + TblFieldsSplit[tabfld].Trim();
                    }
                }

                Table_Fld_Name = Table_Fld_Name.Substring(1);

                string gl_AcctNo = "", gl_code = "", gl_table = "";
                string rbi_accNo = "", rbi_gl_code = "", rbi_gl_table = "";
                //string gl_AcctNo = "", gl_code = "", gl_table = "";

                //OrgFileName = "CHBK_TTUM_" + FileDate + ".txt";

                ////gl_QUERY.Append("SELECT GL_CODE,GL_ACCOUNT_NO,GL_TBL_NAME FROM RECON_GL_MASTER WHERE GL_NAME = 'CHARGEBACK GL'");
                //db.SqlCmd.CommandText = "SELECT GL_CODE,GL_ACCOUNT_NO,GL_TBL_NAME FROM RECON_GL_MASTER WHERE FIN_ID='" + FinID + "' AND GL_NAME = '" + gl_name.Trim() + "'";
                //activityLog.Write("DEP :- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDataReader drGLAcctNo = objDayendProcess.Oracle_TTUMgenerate_gl1(HttpContext.Current.Session["FinID"].ToString(), gl_name.ToString());
                    while (drGLAcctNo.Read())
                    {
                        gl_AcctNo = drGLAcctNo["GL_ACCOUNT_NO"].ToString();
                        gl_code = drGLAcctNo["GL_CODE"].ToString();
                        gl_table = drGLAcctNo["GL_TBL_NAME"].ToString();
                    }
                    drGLAcctNo.Close();
                    drGLAcctNo.Dispose();
                    //db.SqlCommmandDispose();
                }
                else
                {
                    SqlDataReader drGLAcctNo = objDayendProcess.TTUMgenerate_gl1(HttpContext.Current.Session["FinID"].ToString(), gl_name.ToString());
                    while (drGLAcctNo.Read())
                    {
                        gl_AcctNo = drGLAcctNo["GL_ACCOUNT_NO"].ToString();
                        gl_code = drGLAcctNo["GL_CODE"].ToString();
                        gl_table = drGLAcctNo["GL_TBL_NAME"].ToString();
                    }
                    drGLAcctNo.Close();
                    drGLAcctNo.Dispose();
                    //db.SqlCommmandDispose();
                }

                if (gl_AcctNo.Trim() == "")
                {
                    gl_AcctNo = "17351040030007";
                }

                //gl_QUERY.Length = 0;
                //gl_QUERY.Append("SELECT GL_CODE,GL_ACCOUNT_NO,GL_TBL_NAME FROM RECON_GL_MASTER WHERE FIN_ID='" + FinID + "' AND GL_NAME = 'RBI_NFS_SETTLEMENT'");
                //db.SqlCmd.CommandText = gl_QUERY.ToString();
                //activityLog.Write("DEP :- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDataReader drGLAcctNo1 = objDayendProcess.Oracle_TTUMgenerate_gl2(HttpContext.Current.Session["FinID"].ToString());
                    while (drGLAcctNo1.Read())
                    {
                        rbi_accNo = drGLAcctNo1["GL_ACCOUNT_NO"].ToString();
                        rbi_gl_code = drGLAcctNo1["GL_CODE"].ToString();
                        rbi_gl_table = drGLAcctNo1["GL_TBL_NAME"].ToString();
                    }
                    drGLAcctNo1.Close();
                    drGLAcctNo1.Dispose();
                    //db.SqlCommmandDispose();
                }
                else
                {
                    SqlDataReader drGLAcctNo1 = objDayendProcess.TTUMgenerate_gl2(HttpContext.Current.Session["FinID"].ToString());
                    while (drGLAcctNo1.Read())
                    {
                        rbi_accNo = drGLAcctNo1["GL_ACCOUNT_NO"].ToString();
                        rbi_gl_code = drGLAcctNo1["GL_CODE"].ToString();
                        rbi_gl_table = drGLAcctNo1["GL_TBL_NAME"].ToString();
                    }
                    drGLAcctNo1.Close();
                    drGLAcctNo1.Dispose();
                    //db.SqlCommmandDispose();
                }

                //ADDED BY SARAVANAN

                glSeqNo = "";

                //db.SqlCmd.CommandText = "SELECT UNIQUE_SEQ_NO FROM " + gl_table + " WHERE FIN_ID = '" + Session["FinID"].ToString() + "' AND POSTING_DATE = CONVERT(DATE,'" + FileGenDate.ToString() + "',103) AND RESERVE_2 IS NULL  AND MODEENTRY = '" + ModEntry.Trim() + "'  AND NARRATION LIKE '" + OP_gl_name.Trim() + "%' ORDER BY UNIQUE_SEQ_NO";
                ////db.SqlCmd.CommandText = gl_QUERY.ToString();
                //activityLog.Write("DEP :- " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDataReader drGLAcctNo2 = objDayendProcess.Oracle_TTUMgenerate_gl3(gl_table, HttpContext.Current.Session["FinID"].ToString(), FileGenDate.ToString(), ModEntry, OP_gl_name);
                    while (drGLAcctNo2.Read())
                    {
                        glSeqNo = glSeqNo + "," + drGLAcctNo2["UNIQUE_SEQ_NO"].ToString();
                    }
                    drGLAcctNo2.Close();
                    drGLAcctNo2.Dispose();
                }
                else
                {
                    SqlDataReader drGLAcctNo2 = objDayendProcess.TTUMgenerate_gl3(gl_table, HttpContext.Current.Session["FinID"].ToString(), FileGenDate.ToString(), ModEntry, OP_gl_name);
                    while (drGLAcctNo2.Read())
                    {
                        glSeqNo = glSeqNo + "," + drGLAcctNo2["UNIQUE_SEQ_NO"].ToString();
                    }
                    drGLAcctNo2.Close();
                    drGLAcctNo2.Dispose();
                }

                if (glSeqNo.Trim() != "")
                {
                    glSeqNo = glSeqNo.Substring(1);
                    split_glSeqNo = glSeqNo.ToString().Trim().Split(',');

                    Table_Fld_Name = Table_Fld_Name.Replace("AC_NUM1", "POSTING_ACCOUNT AS AC_NUM1");
                    Table_Fld_Name = Table_Fld_Name.Replace("AMOUNT_SETTLEMENT", "AMOUNT AS AMOUNT_SETTLEMENT");
                    Table_Fld_Name = Table_Fld_Name.Replace("CURRENCY_CODE", "'INR' AS CURRENCY_CODE");
                    Table_Fld_Name = Table_Fld_Name.Replace("REFNUM", "PARTICULARS AS REFNUM");
                    Table_Fld_Name = Table_Fld_Name.Replace("DEBIT", "CASE WHEN DEBIT <> 0 THEN 'D' ELSE (CASE WHEN CREDIT <> 0 THEN 'C' END)END AS DEBIT");
                    Table_Fld_Name = Table_Fld_Name.Replace("TERMINAL_ID", "RESERVE_1 AS TERMINAL_ID");

                    for (int lupCount = 0; lupCount < split_glSeqNo.Length; lupCount++)
                    {
                        //fetchSqlQRY = "SELECT " + Table_Fld_Name + " FROM " + gl_table + " WHERE FIN_ID='" + FinID + "' AND UNIQUE_SEQ_NO ='" + split_glSeqNo[lupCount] + "'";
                        //db.SqlFillDataSet(fetchSqlQRY);
                        //db.SqlDS.Tables[0].TableName = gl_table;
                        DataSet ds = objDayendProcess.TTUMgenerate_gl4(Table_Fld_Name, gl_table, HttpContext.Current.Session["FinID"].ToString(), split_glSeqNo[lupCount]);
                        ds.Tables[0].TableName = gl_table;
                        if (ds.Tables[gl_table].Rows.Count != 0)
                        {
                            foreach (DataRow drFileGen in ds.Tables[gl_table].Rows)
                            {
                                //if (Count <= TotalRecordCount)
                                //{
                                //FileName = OrgFileName.Trim() + "_0" + FileID.ToString().Trim() + ".txt";
                                FileName = OrgFileName.Trim();
                                ExtractedLine = "";
                                DetailLine = "";
                                Bcode = "";
                                for (i = 0; i < MsgFldSplit.Length; i++)
                                {
                                    FldLength = Convert.ToInt32(FldLengthSplit[i].ToString().Trim());
                                    if (FldFormatSplit[i].ToString().Trim() == "N")
                                    {
                                        PadValue = '0';
                                    }
                                    else
                                    {
                                        PadValue = ' ';
                                    }

                                    if (FldReqFlagSplit[i].ToString().Trim() == "Y")
                                    {
                                        if (TblFieldsSplit[i].ToString().Trim() == "CURRENCY_CODE")
                                        {

                                            DetailLine = "INR";
                                        }
                                        if (TblFieldsSplit[i].ToString().Trim() == "DEBIT")
                                        {
                                            DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim();
                                        }
                                        if (TblFieldsSplit[i].ToString().Trim() == "REFNUM")
                                        {
                                            //DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim();
                                            DetailLine = Bcode.Substring(0, 4);
                                            DetailLine = DetailLine + "1040010002";
                                        }

                                        if (FldFormatSplit[i].ToString().Trim() == "N")
                                        {
                                            if (TblFieldsSplit[i].ToString().Trim() == "AMOUNT_SETTLEMENT")
                                            {
                                                Amount_Source_fld_Length = FldLength;
                                                Decimal TempVal = Convert.ToDecimal(drFileGen[TblFieldsSplit[i]].ToString().Trim());
                                                DetailLine = (TempVal).ToString();
                                                Decimal Tot_Amount = 0;
                                                Tot_Amount = Convert.ToDecimal(Total_Amount.ToString()) + Convert.ToDecimal(DetailLine.Trim());
                                                Total_Amount = Tot_Amount.ToString().Trim();

                                            }
                                            if (TblFieldsSplit[i].ToString().Trim() == "AC_NUM1")
                                            {
                                                if (gl_name == "CHARGEBACK GL")
                                                {
                                                    Bcode = rbi_accNo.Trim();
                                                }
                                                else
                                                {
                                                    Bcode = drFileGen[TblFieldsSplit[i]].ToString().Trim();
                                                }
                                            }
                                        }

                                        if (DetailLine == "")
                                        {
                                            if (drFileGen[TblFieldsSplit[i]].ToString().Trim().Length == Convert.ToInt32(FldLengthSplit[i].ToString().Trim()))
                                            {
                                                DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim();
                                            }
                                            else
                                            {
                                                if (TblFieldsSplit[i].ToString().Trim() == "AC_NUM1")
                                                {
                                                    if (gl_name == "CHARGEBACK GL")
                                                    {
                                                        DetailLine = rbi_accNo;
                                                    }
                                                    else
                                                    {
                                                        DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim().PadLeft(14, PadValue);
                                                    }
                                                    DetailLine = DetailLine.PadRight(Convert.ToInt32(FldLength), ' ');
                                                }
                                                else
                                                {
                                                    DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim().PadLeft(Convert.ToInt32(FldLength), PadValue);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            if (DetailLine.Length != Convert.ToInt32(FldLengthSplit[i].ToString().Trim()))
                                            {
                                                DetailLine = drFileGen[TblFieldsSplit[i]].ToString().Trim().PadLeft(Convert.ToInt32(FldLength), PadValue);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        DetailLine = "";
                                        if (MsgFldSplit[i].ToString().Trim() == "SERVICE OUTLET")
                                        {
                                            DetailLine = Bcode.ToString().Trim().Substring(0, 4);
                                            DetailLine = DetailLine.PadRight(Convert.ToInt32(FldLength), PadValue);
                                        }

                                        if (MsgFldSplit[i].ToString().Trim() == "PART TRAN TYPE")
                                        {
                                            DetailLine = "C";
                                        }

                                        if (MsgFldSplit[i].ToString().Trim() == "TXN PARTICULARS")
                                        {
                                            string refNum = drFileGen["REFNUM"].ToString().Trim();
                                            string[] Split_refNum;
                                            Split_refNum = refNum.ToString().Trim().Split('^');

                                            DetailLine = ("NFS TXN" + FileDate.ToString().Trim() + " - " + (Split_refNum[1].ToString().Trim().PadLeft(12, '0'))).ToString().Trim().PadRight(Convert.ToInt32(FldLength), PadValue);
                                        }

                                        if (MsgFldSplit[i].ToString().Trim() == "VALUE DATE")
                                        {
                                            DetailLine = Migration_Date;
                                        }

                                        if (DetailLine == "")
                                        {
                                            DetailLine = DetailLine.ToString().Trim().PadRight(Convert.ToInt32(FldLength), PadValue);

                                        }
                                    }

                                    ExtractedLine = ExtractedLine + DetailLine;

                                }

                                writeRECORD(ExtractedLine, FileName);
                                Count = Count + 1;
                            }
                        }
                    }
                }
                return Count;
            }
            catch (Exception ex)
            {
                objDayendProcess.Write("DEP:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                return Count;
            }
            finally
            {
            }
        }
    }
}