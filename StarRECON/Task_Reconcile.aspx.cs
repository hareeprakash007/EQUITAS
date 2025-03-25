using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_TaskOperations;
using Recon_Common;
using ReconDAL;
using System.IO;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;
using Recon_Configuration;
using System.Net;
using System.Threading.Tasks;
using System.Threading;
using System.Web.Services;
using System.Web.Script.Services;
using StarRECON.App_Class;
using System.Text;

namespace StarRecon
{
    public partial class Task_Reconcile : System.Web.UI.Page
    {
        public string ScreenName = "Reconciliation Process Page";
        string ApproveRejectStatus = string.Empty;
        string Msg = string.Empty;
        BL_Config_KeyField obj = new BL_Config_KeyField();
        BL_Task_Extract_Upload objTask = new BL_Task_Extract_Upload();
        BL_Task_Manual_Reconcile objManRec = new BL_Task_Manual_Reconcile();
        ActivityLog log = new ActivityLog();
        #region Web Methods
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                objTask.Write("Reconciliation Page Load Start");
                log.AuditTrail("Task_Reconcile.aspx", "Page Load Start");
                this.Session["ReconMsg"] = "";
                objTask.Write("Reconciliation Page Load End");
                btnReconcile.Visible = false;
                //BtnBRReconciliation.Visible = false;
                //btnNostro.Visible = false;
                DataTable dt = objTask.CHKRECPROCESS("ALL");
                //obj.BindKeyFieldTxnType(ddlTxnType, Session["FinId"].ToString(), ScreenName);
                objManRec.BindDevicetype(ddlTxnType, Session["FinId"].ToString(), ScreenName);
                //btnReconcile.Visible = true;
                //if (dt.Rows.Count == 0)
                //{
                //    btnReconcile.Visible = true;
                //    //BtnBRReconciliation.Visible = true;
                //}
                //else
                //{
                //    lblModeStatus.Text = "";
                //    lblModeStatus.Text = "Reconciliation Process Still Running";
                //    lblModeStatus.ForeColor = System.Drawing.Color.Red;
                //}
                ddlTxnType.SelectedIndexChanged += ddlTxnType_SelectedIndexChanged;
                if (Session["UserGroup"].ToString() == "558" || Session["UserGroup"].ToString() == "575")
                {
                    //Btnclearatmpos.Visible = true;
                    //Btnclearnostro.Visible = true;
                }
                else
                {
                    // Btnclearatmpos.Visible = false;
                    //Btnclearnostro.Visible = false;
                }

                DataTable dtnostro = objTask.CHKRECPROCESS("NOSTRO");
                if (dtnostro.Rows.Count == 0)
                {
                    //btnNostro.Visible = false;
                }
                else
                {
                    lblModeStatus.Text = "";
                    lblModeStatus.Text = "Nostro Reconciliation Process Still Running";
                    lblModeStatus.ForeColor = System.Drawing.Color.Red;
                }
            }
        }
        [System.Web.Services.WebMethod]
        [System.Web.Script.Services.ScriptMethod]
        public static object GetReconcileStatus()
        {
            if (HttpContext.Current.Session["ReconMsg"] != null)
                return HttpContext.Current.Session["ReconMsg"].ToString();
            else
                return "SESSION EXPIRED";
        }
        #endregion


        [WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
        public static List<string> ReconcileApi(string recon)
        {
            string RetMsg = string.Empty;
            //string recon = "BRS,ATM";
            //string recon = "BRS,DISBURSEMENT,MF-DISBURSEMENT,DLV,ATM,INSUR,RMU";
            List<string> messages = new List<string>();
            List<Task> tasks = new List<Task>();
            try
            {
                string[] tasksArray = recon.Split(',');
                foreach (var item in tasksArray)
                {
                    Task task = Task.Factory.StartNew((object obj) =>
                    {
                        string devicetype = (string)obj;
                        string message = ProcessMethod(devicetype);
                        messages.Add(message);
                    }, item);
                    Thread.Sleep(2000);
                    tasks.Add(task);
                }
                //foreach (var item in tasksArray)
                //{
                //    Task task = new Task(() =>
                //    {
                //        string message = ProcessMethod(item);
                //        messages.Add(message);
                //    });
                //    tasks.Add(task);
                //}
               
               // tasks.ForEach(x => x.Start());
                Task.WaitAll(tasks.ToArray());
              
            }
            catch (Exception ex)
            {
                messages.Add(ex.ToString());
            }
            return messages.ToList();
        }


        static string ProcessMethod(string reconType)
        {
            string RetMsg = string.Empty;
            StringBuilder sb = new StringBuilder();
            API_Upload objTasks = new API_Upload();
            ReconProcess objTask = new ReconProcess();
            try
            {
               
                if (reconType == "BRS")
                {
                    try{
                    DataTable dt = objTask.CHKRECPROCESS("BRS");
                    objTask.TxtWrite(reconType + "Reconciliation process Started");
                    if (dt.Rows.Count == 0)
                    {
                        RetMsg = objTask.BRReconciliation("1", "F2", reconType);
                        sb.AppendLine(RetMsg);
                        objTask.TxtWrite(RetMsg);
                        objTask.TxtWrite(reconType + "Reconciliation process Ended");
                    }
                    else
                    {
                        //objTasks.Write("Reconciliation Process Still Running");
                    }

                       }

                    catch (Exception ex)
                    {
                        objTask.TxtWrite(reconType + ex.Message);
                        objTask.TxtWrite(reconType + ex.StackTrace);
                    }
                  

                }
                else if (reconType == "DISBURSEMENT")
                {
                    try{
                    DataTable dt = objTask.CHKRECPROCESS("BRS");
                    objTask.TxtWrite(reconType + "Reconciliation process Started");
                    if (dt.Rows.Count == 0)
                    {
                        RetMsg = objTask.BRdisbReconciliation("1", "F2", reconType);
                        objTask.TxtWrite(RetMsg);
                        objTask.TxtWrite(reconType + "Reconciliation process Ended");

                    }
                    else
                    {
                        //objTask.Write("Reconciliation Process Still Running");
                    }
                       }

                    catch (Exception ex)
                    {
                        objTask.TxtWrite(reconType + ex.Message);
                        objTask.TxtWrite(reconType + ex.StackTrace);
                    }
                }
                else if (reconType == "MF-DISBURSEMENT")
                {
                    try{
                    DataTable dt = objTask.CHKRECPROCESS("MF-DISBURSEMENT");
                    objTask.TxtWrite(reconType + "Reconciliation process Started");
                    if (dt.Rows.Count == 0)
                    {
                        RetMsg = objTask.MFdisbReconciliation("1", "F2", reconType);
                        sb.AppendLine(RetMsg);
                        objTask.TxtWrite(RetMsg);
                        objTask.TxtWrite(reconType + "Reconciliation process Ended");

                    }
                    else
                    {
                        //objTask.Write("Reconciliation Process Still Running");
                    }
                       }

                    catch (Exception ex)
                    {
                        objTask.TxtWrite(reconType + ex.Message);
                        objTask.TxtWrite(reconType + ex.StackTrace);
                    }
                }
                else
                {
                    try
                    {
                        DataTable dt = objTask.CHKRECPROCESS(reconType);
                        objTask.TxtWrite(reconType + "Reconciliation process Started");
                        if (dt.Rows.Count == 0)
                        {
                            RetMsg = objTask.ReconcileClick("1", "F2", reconType);
                            sb.AppendLine(RetMsg);
                            objTask.TxtWrite(RetMsg);
                            objTask.TxtWrite(reconType + "Reconciliation process Ended");
                        }
                        else
                        {
                            objTask.TxtWrite("Reconciliation Process Still Running");
                        }
                    }

                    catch (Exception ex)
                    {
                        objTask.TxtWrite(reconType + ex.Message);
                        objTask.TxtWrite(reconType + ex.StackTrace);
                    }
                }
            }
            catch (Exception ex)
            {
                RetMsg = ex.ToString();
            }

            return sb.ToString();
        }
        

        protected void ddlTxnType_SelectedIndexChanged(object sender, EventArgs e)
        {


            if (ddlTxnType.SelectedValue == "21")
            {

                DataTable dt = objTask.CHKRECPROCESS("BRS");
                if (dt.Rows.Count == 0)
                {
                    btnReconcile.Visible = true;
                    // BtnBRReconciliation.Visible = true;
                }
                else
                {
                    btnReconcile.Visible = false;
                    lblModeStatus.Text = "";
                    lblModeStatus.Text = "Reconciliation Process Still Running";
                    lblModeStatus.ForeColor = System.Drawing.Color.Red;
                }
            }

            else if (ddlTxnType.SelectedValue == "3")
            {

                DataTable dt = objTask.CHKRECPROCESS("BRS");
                if (dt.Rows.Count == 0)
                {
                    btnReconcile.Visible = true;
                    // BtnBRReconciliation.Visible = true;
                }
                else
                {
                    btnReconcile.Visible = false;
                    lblModeStatus.Text = "";
                    lblModeStatus.Text = "Reconciliation Process Still Running";
                    lblModeStatus.ForeColor = System.Drawing.Color.Red;
                }
            }
            else if (ddlTxnType.SelectedValue == "22")
            {

                DataTable dt = objTask.CHKRECPROCESS("MF-DISBURSEMENT");
                if (dt.Rows.Count == 0)
                {
                    btnReconcile.Visible = true;
                    // BtnBRReconciliation.Visible = true;
                }
                else
                {
                    btnReconcile.Visible = false;
                    lblModeStatus.Text = "";
                    lblModeStatus.Text = "Reconciliation Process Still Running";
                    lblModeStatus.ForeColor = System.Drawing.Color.Red;
                }
            }

            else if (ddlTxnType.SelectedValue == "35")
            {

                DataTable dt = objTask.CHKRECPROCESS("GLINSUR");
                if (dt.Rows.Count == 0)
                {
                    btnReconcile.Visible = true;
                    // BtnBRReconciliation.Visible = true;
                }
                else
                {
                    btnReconcile.Visible = false;
                    lblModeStatus.Text = "";
                    lblModeStatus.Text = "Reconciliation Process Still Running";
                    lblModeStatus.ForeColor = System.Drawing.Color.Red;
                }
            }

         

            else
            {
                //Call Reconciliation Process

                DataTable dt = objTask.CHKRECPROCESS("ALL");
                if (dt.Rows.Count == 0)
                {
                    btnReconcile.Visible = true;
                    // BtnBRReconciliation.Visible = true;
                }
                else
                {
                    btnReconcile.Visible = false;
                    lblModeStatus.Text = "";
                    lblModeStatus.Text = "Reconciliation Process Still Running";
                    lblModeStatus.ForeColor = System.Drawing.Color.Red;
                }
            }
            Session["SelectedTxnType"] = ddlTxnType.SelectedValue;
        }
        protected void btnReconcile_Click(object sender, EventArgs e)
        {
            try
            {
               // ReconcileClickApi();


                if (ddlTxnType.SelectedValue == "3")
                {
                    objTask.Write("Reconciliation BtnBRReconciliation_Click Started");
                    DataTable dt = objTask.CHKRECPROCESS("BRS");
                    if (dt.Rows.Count == 0)
                    {
                        objTask.BRReconciliation(Session["FinId"].ToString(), ddlTxnType.SelectedItem.Text);

                        lblModeStatus.Text = "Branch Reconciliation Process Completed Successfully";
                        lblModeStatus.ForeColor = System.Drawing.Color.Green;
                        objTask.Write("Branch Reconciliation BtnBRReconciliation_Click End");
                    }
                    else
                    {
                        btnReconcile.Visible = false;
                        lblModeStatus.Text = "";
                        lblModeStatus.Text = "Reconciliation Process Still Running";
                        lblModeStatus.ForeColor = System.Drawing.Color.Red;
                    }
                }

                else if (ddlTxnType.SelectedValue == "21")
                {
                    objTask.Write("Reconciliation BtnBRReconciliation_Click Started");
                    DataTable dt = objTask.CHKRECPROCESS("BRS");
                    if (dt.Rows.Count == 0)
                    {
                        objTask.BRdisbReconciliation(Session["FinId"].ToString(), ddlTxnType.SelectedItem.Text);

                        lblModeStatus.Text = "Branch Reconciliation Process Completed Successfully";
                        lblModeStatus.ForeColor = System.Drawing.Color.Green;
                        objTask.Write("Branch Reconciliation BtnBRReconciliation_Click End");
                    }
                    else
                    {
                        btnReconcile.Visible = false;
                        lblModeStatus.Text = "";
                        lblModeStatus.Text = "Reconciliation Process Still Running";
                        lblModeStatus.ForeColor = System.Drawing.Color.Red;
                    }
                }

                else if (ddlTxnType.SelectedValue == "22")
                {
                    objTask.Write("Reconciliation BtnBRReconciliation_Click Started");
                    DataTable dt = objTask.CHKRECPROCESS("MF-DISBURSEMENT");
                    if (dt.Rows.Count == 0)
                    {
                        objTask.MFdisbReconciliation(Session["FinId"].ToString(), ddlTxnType.SelectedItem.Text);

                        lblModeStatus.Text = "Branch Reconciliation Process Completed Successfully";
                        lblModeStatus.ForeColor = System.Drawing.Color.Green;
                        objTask.Write("Branch Reconciliation BtnBRReconciliation_Click End");
                    }
                    else
                    {
                        btnReconcile.Visible = false;
                        lblModeStatus.Text = "";
                        lblModeStatus.Text = "Reconciliation Process Still Running";
                        lblModeStatus.ForeColor = System.Drawing.Color.Red;
                    }
                }

                else if (ddlTxnType.SelectedValue == "29")
                {
                    objTask.Write("Reconciliation BtnBRReconciliation_Click Started");
                    DataTable dt = objTask.CHKRECPROCESS("TRS");
                    if (dt.Rows.Count == 0)
                    {
                        objTask.TRSReconciliation(Session["FinId"].ToString(), ddlTxnType.SelectedItem.Text);

                        lblModeStatus.Text = "TRS Reconciliation Process Completed Successfully";
                        lblModeStatus.ForeColor = System.Drawing.Color.Green;
                        objTask.Write("TRS Reconciliation BtnBRReconciliation_Click End");
                    }
                    else
                    {
                        btnReconcile.Visible = false;
                        lblModeStatus.Text = "";
                        lblModeStatus.Text = "Reconciliation Process Still Running";
                        lblModeStatus.ForeColor = System.Drawing.Color.Red;
                    }
                }
                else if (ddlTxnType.SelectedValue == "36")
                {
                    objTask.Write("Reconciliation BtnGLRPTReconciliation_Click Started");
                    DataTable dt = objTask.CHKRECPROCESS("GLRPT");
                    if (dt.Rows.Count == 0)
                    {
                        objTask.GLRPTReconciliation(Session["FinId"].ToString(), ddlTxnType.SelectedItem.Text);

                        lblModeStatus.Text = "GLRPT Reconciliation Process Completed Successfully";
                        lblModeStatus.ForeColor = System.Drawing.Color.Green;
                        objTask.Write("GLRPT Reconciliation BtnBRReconciliation_Click End");
                    }
                    else
                    {
                        btnReconcile.Visible = false;
                        lblModeStatus.Text = "";
                        lblModeStatus.Text = "Reconciliation Process Still Running";
                        lblModeStatus.ForeColor = System.Drawing.Color.Red;
                    }
                }
                else if (ddlTxnType.SelectedValue == "34")
                {
                    objTask.Write("Reconciliation BtnBRReconciliation_Click Started");
                    DataTable dt = objTask.CHKRECPROCESS("MFCOLL");
                    if (dt.Rows.Count == 0)
                    {
                        objTask.MFCOLLrecollication(Session["FinId"].ToString(), ddlTxnType.SelectedItem.Text);

                        lblModeStatus.Text = "MFCOLL Reconciliation Process Completed Successfully";
                        lblModeStatus.ForeColor = System.Drawing.Color.Green;
                        objTask.Write("MFCOLL Reconciliation BtnBRReconciliation_Click End");
                    }
                    else
                    {
                        btnReconcile.Visible = false;
                        lblModeStatus.Text = "";
                        lblModeStatus.Text = "Reconciliation Process Still Running";
                        lblModeStatus.ForeColor = System.Drawing.Color.Red;
                    }
                }

                else if (ddlTxnType.SelectedValue == "35")
                {
                    objTask.Write("Reconciliation BtnBRReconciliation_Click Started");
                    DataTable dt = objTask.CHKRECPROCESS("GLINSUR");
                    if (dt.Rows.Count == 0)
                    {
                        objTask.MFGLINSURrecollication(Session["FinId"].ToString(), ddlTxnType.SelectedItem.Text);

                        lblModeStatus.Text = "GL Insurance Reconciliation Process Completed Successfully";
                        lblModeStatus.ForeColor = System.Drawing.Color.Green;
                        objTask.Write("GL Insurance  Reconciliation BtnBRReconciliation_Click End");
                    }
                    else
                    {
                        btnReconcile.Visible = false;
                        lblModeStatus.Text = "";
                        lblModeStatus.Text = "Reconciliation Process Still Running";
                        lblModeStatus.ForeColor = System.Drawing.Color.Red;
                    }
                }
                else
                {
                    //Call Reconciliation Process
                    objTask.Write("Reconciliation btnReconcile_Click Started");
                    DataTable dt = objTask.CHKRECPROCESS(ddlTxnType.SelectedItem.Text);
                    if (dt.Rows.Count == 0)
                    {
                        objTask.ReconcileClick(Session["FinId"].ToString(), ddlTxnType.SelectedItem.Text);

                        lblModeStatus.Text = "Reconciliation Process Completed Successfully";
                        lblModeStatus.ForeColor = System.Drawing.Color.Green;
                        objTask.Write("Reconciliation btnReconcile_Click End");
                    }
                    else
                    {
                        btnReconcile.Visible = false;
                        lblModeStatus.Text = "";
                        lblModeStatus.Text = "Reconciliation Process Still Running";
                        lblModeStatus.ForeColor = System.Drawing.Color.Red;
                    }
                }
            }
            catch (Exception ex)
            {
                Session["ReconMsg"] = "Failure";
                objTask.Write("Exception in Reconciliation Page:-" + ex.Message + "...!");

            }
        }
        public string ReconcileClickApi()
        {

            string responseFromServer = string.Empty;


            string apiUrlRequest = "http://localhost:49998/Task_Reconcile.aspx/ReconcileApi";
            try
            {
                WebRequest request = WebRequest.Create(apiUrlRequest);
                request.Method = "GET";
                request.ContentType = "application/json";

                using (WebResponse response = request.GetResponse())
                {

                    using (Stream dataStream = response.GetResponseStream())
                    {

                        StreamReader reader = new StreamReader(dataStream);
                        responseFromServer = reader.ReadToEnd();


                        Console.WriteLine(responseFromServer);

                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return responseFromServer;
        }


        //[WebMethod, ScriptMethod(ResponseFormat = ResponseFormat.Json, UseHttpGet = false)]
       

        //public static string ReconcileApi(string recon)
        //{
        //    API_Upload objTasks = new API_Upload();
        //    DataTable genConfig = objTasks.GetGeneralConfig();
        //    int u_threadCount = 16;
        //    int u_fWriteCount = 1000;
        //    string u_Method = "N";
        //    string MFAPi = string.Empty;
        //    string str = string.Empty;
        //    if (genConfig.Rows.Count > 0)
        //    {
        //        DataRow row = genConfig.Rows[0];
        //        u_threadCount = Convert.ToInt32(row["UPLOAD_T_COUNT"].ToString());
        //        u_fWriteCount = Convert.ToInt32(row["UPLOAD_TINSERT"].ToString());
        //        u_Method = row["UPLOAD_METHOD"].ToString();
        //    }
        //    BL_Task_Extract_Upload objTask = new BL_Task_Extract_Upload();
        //    BL_Config_KeyField obj = new BL_Config_KeyField();
        //    BL_Task_Manual_Reconcile objManRec = new BL_Task_Manual_Reconcile();
        //    List<string> lstrecon = new List<string> { "POS", "TRS", "NEFT", "ETC", "UPIMER", "BBPS", "DLV", "UPI", "IMPS", "RTGS", "CASH" };
        //    List<string> lstrec = new List<string> { "BRS", "RMU", "ATM", "HOST", "CTS", "OTRS", "MATM", "AEPS", "PPAID", "JRI", "INSUR" };

        //    Task<List<string>> combineListsTask = Task.Factory.StartNew(() =>
        //    {
        //        // Combine the lists
        //        List<string> combinedList = new List<string>();
        //        combinedList.AddRange(lstrecon);
        //        combinedList.AddRange(lstrec);

        //        return combinedList;
        //    });
        //    List<string> result = combineListsTask.Result;

        //    foreach (string reconType in result)
        //    //foreach (string reconType in combineListsTask)
        //    {
        //        DataTable dt = objTasks.CHKRECPROCESS_API(reconType, "1");
        //        MFAPi = objTasks.ReconcileClickAPI("F2", new List<string> { reconType }, "1", u_threadCount);
        //        objTask.Write("Reconcilation Completed");

        //        // Further processing with the DataTable...
        //    }
          
        //   return "Reconcilliation Completed succesfully: ";


        //}


        protected void btnNostro_Click(object sender, EventArgs e)
        {
            try
            {
                //Call Reconciliation Process
                objTask.Write("Reconciliation btnReconcile_Click Started");
                objTask.NostroReconcileClick(Session["FinId"].ToString());
                lblModeStatus.Text = "Nostro Reconciliation Process Completed Successfully";
                lblModeStatus.ForeColor = System.Drawing.Color.Green;
                objTask.Write("Reconciliation btnReconcile_Click End");

            }
            catch (Exception ex)
            {
                Session["ReconMsg"] = "Failure";
                objTask.Write("Exception in Reconciliation Page:-" + ex.Message + "...!");
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
        }
        protected void Btnclearatmpos_Click(object sender, EventArgs e)
        {
            objTask.clearatmposReconcileClick(Session["FinId"].ToString());
            lblModeStatus.Text = "Rollbacked Reconciliation Process Completed Successfully";
            lblModeStatus.ForeColor = System.Drawing.Color.Green;
        }
        public string UploadApiRes()
        {
            string UploadFilePath = string.Empty;
            string responseFromServer = string.Empty;
            var requestData = new
            {
                UploadFilePath = UploadFilePath
            };

            string apiUrlRequest = "http://localhost:59440/ExtractANDUpload.aspx/UploadListApi";
            try
            {
                WebRequest request = WebRequest.Create(apiUrlRequest);
                request.Method = "GET";
                request.ContentType = "application/json";

                using (WebResponse response = request.GetResponse())
                {

                    using (Stream dataStream = response.GetResponseStream())
                    {

                        StreamReader reader = new StreamReader(dataStream);
                        responseFromServer = reader.ReadToEnd();


                        Console.WriteLine(responseFromServer);
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return responseFromServer;
        }

        //protected void BtnBRReconciliation_Click(object sender, EventArgs e)
        //{
        //    //objTask.clearnostroReconcileClick(Session["FinId"].ToString());
        //    //lblModeStatus.Text = "Rollbacked Reconciliation Process Completed Successfully";
        //    //lblModeStatus.ForeColor = System.Drawing.Color.Green;
        //    try
        //    {

        //        //Call Branch Reconciliation Process
        //        objTask.Write("Reconciliation BtnBRReconciliation_Click Started");


        //        objTask.BRReconciliation(Session["FinId"].ToString());

        //        lblModeStatus.Text = "Branch Reconciliation Process Completed Successfully";
        //        lblModeStatus.ForeColor = System.Drawing.Color.Green;
        //        objTask.Write("Branch Reconciliation BtnBRReconciliation_Click End");

        //    }
        //    catch (Exception ex)
        //    {
        //        Session["ReconMsg"] = "Failure";
        //        objTask.Write("Exception in Reconciliation Page:-" + ex.Message + "...!");
        //    }
        //}
    }
}