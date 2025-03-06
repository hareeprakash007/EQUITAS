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
using System.Net;
using Recon_Common;
using Recon_TaskOperations;
using Settlement;

namespace StarRecon
{
    public partial class MerchantWiseSettlementProcess : System.Web.UI.Page
    {
        //private string ScreenName = " Merchantwise Settlement Process Page";
        BL_Config_MerchantwiseSettlementProcess objMerWiseSettProc = new BL_Config_MerchantwiseSettlementProcess();
        string Msg = string.Empty;
        IPAddress[] addr;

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
                    lblSettlementProcessStatus.Visible = true;
                    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                    string funValue = string.Empty;
                    funValue = populateFinancial();
                    if (funValue != "OK")
                    {
                        ddlSelectNetworkType.Enabled = false;
                        txtFromSettleProcessDate.Enabled = false;
                        txtToSettleProcessDate.Enabled = false;
                        btnSettlementProcess.Enabled = false;
                        btnSettlementResetProcess.Enabled = false;
                        btnSettlementViewReport.Enabled = false;
                        btnSettlementCancel.Enabled = true;
                        return;
                    }
                    else
                    {
                        ddlSelectNetworkType.Enabled = true;
                        txtFromSettleProcessDate.Enabled = true;
                        txtToSettleProcessDate.Enabled = true;
                        btnSettlementProcess.Enabled = true;
                        btnSettlementResetProcess.Enabled = true;
                        btnSettlementViewReport.Enabled = true;
                        btnSettlementCancel.Enabled = true;
                    }
                    ddlSelectNetworkType.Items.Clear();
                    ddlSelectNetworkType.Items.Add(new ListItem("--Select--", "--Select--"));
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objMerWiseSettProc.Write("MerWiseSettProc:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        private string populateEntity()
        {
            string Fin_ID = string.Empty;
            string Fin_Desc = string.Empty;
            string ENTITY_ID = string.Empty;

            ddlSelectNetworkType.Items.Clear();
            ddlSettlementProcess.Items.Clear();

            //Query = "SELECT FIN_ID,FIN_NAME,FIN_DESC FROM RECON_FINANCIAL WHERE FIN_ID = '" + Session["FinID"].ToString().Trim() + "'";
            //db.SqlCmd.CommandText = Query.Trim();
            //activityLog.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
            //SqlDataReader drFetchFinID = db.SqlCmd.ExecuteReader();
            //if (drFetchFinID.Read())
            //{
            //    Fin_ID = drFetchFinID["FIN_ID"].ToString().Trim();
            //    Fin_Desc = drFetchFinID["FIN_DESC"].ToString().Trim();
            //    ddlSelectNetworkType.Items.Add(new ListItem(Fin_Desc, Fin_ID));
            //}
            //drFetchFinID.Dispose();
            //db.SqlCommmandDispose();
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDataReader drFetchFinID = objMerWiseSettProc.Oracle_populateEntity(HttpContext.Current.Session["FinID"].ToString());
                if (drFetchFinID.Read())
                {
                    Fin_ID = drFetchFinID["FIN_ID"].ToString().Trim();
                    Fin_Desc = drFetchFinID["FIN_DESC"].ToString().Trim();
                    ddlSelectNetworkType.Items.Add(new ListItem(Fin_Desc, Fin_ID));
                }
                drFetchFinID.Dispose();
            }
            else
            {
                SqlDataReader drFetchFinID = objMerWiseSettProc.populateEntity(HttpContext.Current.Session["FinID"].ToString());
                if (drFetchFinID.Read())
                {
                    Fin_ID = drFetchFinID["FIN_ID"].ToString().Trim();
                    Fin_Desc = drFetchFinID["FIN_DESC"].ToString().Trim();
                    ddlSelectNetworkType.Items.Add(new ListItem(Fin_Desc, Fin_ID));
                }
                drFetchFinID.Dispose();
            }

            if (Fin_ID != "")
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    ////TO POPULATE THE ENTITY NAME IN THE DROPDOWNLIST
                    //db.SqlCmd.CommandText = "SELECT ENTITY_NAME,ENTITY_ID FROM RECON_ENTITY WHERE FIN_ID='" + Fin_ID.ToString().Trim() + "' AND ENTITY_NAME NOT IN('HOST','NFS')";
                    //activityLog.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                    OracleDataReader drPopulateEntityName = objMerWiseSettProc.Oracle_populateEntity1(HttpContext.Current.Session["FinID"].ToString());
                    ////activityLog.Write("On populateEntity,SQL - SELECT ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + finId + "'", Session["LogFileName"].ToString());
                    if (!drPopulateEntityName.HasRows)
                    {
                        //activityLog.Write("On populateEntity,'" + msgConfig.GetXMLValues("KF_MSG_6") + "'", Session["LogFileName"].ToString());
                        //ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + msgConfig.GetXMLValues("KF_MSG_6") + "...!');", true);
                        ddlSelectNetworkType.Items.Add(new ListItem("--Select--", "--Select--"));
                        //db.SqlCommmandDispose();
                        drPopulateEntityName.Dispose();
                        drPopulateEntityName.Close();
                        ddlSelectNetworkType.Focus();
                        return "";
                    }
                    if (drPopulateEntityName.HasRows)
                    {
                        while (drPopulateEntityName.Read())
                        {
                            if (drPopulateEntityName["ENTITY_NAME"].ToString().Trim().ToUpper() == "SWITCH")
                            {
                                ddlSelectNetworkType.Items.Add(new ListItem(Fin_Desc.ToString().Trim(), drPopulateEntityName["ENTITY_ID"].ToString()));
                            }
                            else
                            {
                                ddlSelectNetworkType.Items.Add(new ListItem(drPopulateEntityName["ENTITY_NAME"].ToString(), drPopulateEntityName["ENTITY_ID"].ToString()));
                            }
                        }
                        //db.SqlCommmandDispose();
                        drPopulateEntityName.Dispose();
                        drPopulateEntityName.Close();

                        ddlSelectNetworkType.SelectedIndex = 0;
                    }
                }
                else
                {
                    ////TO POPULATE THE ENTITY NAME IN THE DROPDOWNLIST
                    //db.SqlCmd.CommandText = "SELECT ENTITY_NAME,ENTITY_ID FROM RECON_ENTITY WHERE FIN_ID='" + Fin_ID.ToString().Trim() + "' AND ENTITY_NAME NOT IN('HOST','NFS')";
                    //activityLog.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                    SqlDataReader drPopulateEntityName = objMerWiseSettProc.populateEntity1(HttpContext.Current.Session["FinID"].ToString());
                    ////activityLog.Write("On populateEntity,SQL - SELECT ENTITY_NAME FROM RECON_ENTITY WHERE FIN_ID='" + finId + "'", Session["LogFileName"].ToString());
                    if (!drPopulateEntityName.HasRows)
                    {
                        //activityLog.Write("On populateEntity,'" + msgConfig.GetXMLValues("KF_MSG_6") + "'", Session["LogFileName"].ToString());
                        //ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + msgConfig.GetXMLValues("KF_MSG_6") + "...!');", true);
                        ddlSelectNetworkType.Items.Add(new ListItem("--Select--", "--Select--"));
                        //db.SqlCommmandDispose();
                        drPopulateEntityName.Dispose();
                        drPopulateEntityName.Close();
                        ddlSelectNetworkType.Focus();
                        return "";
                    }
                    if (drPopulateEntityName.HasRows)
                    {
                        while (drPopulateEntityName.Read())
                        {
                            if (drPopulateEntityName["ENTITY_NAME"].ToString().Trim().ToUpper() == "SWITCH")
                            {
                                ddlSelectNetworkType.Items.Add(new ListItem(Fin_Desc.ToString().Trim(), drPopulateEntityName["ENTITY_ID"].ToString()));
                            }
                            else
                            {
                                ddlSelectNetworkType.Items.Add(new ListItem(drPopulateEntityName["ENTITY_NAME"].ToString(), drPopulateEntityName["ENTITY_ID"].ToString()));
                            }
                        }
                        //db.SqlCommmandDispose();
                        drPopulateEntityName.Dispose();
                        drPopulateEntityName.Close();

                        ddlSelectNetworkType.SelectedIndex = 0;
                    }
                }
            }
            else
            {
                ddlSelectNetworkType.Items.Clear();
                return "";
            }
            return "OK";
        }
        protected void ddlSettlementProcess_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    ddlSelectNetworkType.Items.Clear();
                    ddlSelectNetworkType.Enabled = true;
                    //db.SqlConnectionOpen();
                    //activityLog.Write("Open SQL connection,", Session["LogFileName"].ToString());
                    //Query = "SELECT A.ENTITY_NAME,A.ENTITY_ID FROM RECON_ENTITY A,RECON_ENTITY_FILE_CONFIG B WHERE A.FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND A.FIN_ID=B.FIN_ID AND A.ENTITY_ID=B.ENTITY_ID AND B.DEVICE_TYPE='" + ddlSettlementProcess.SelectedItem.Text.Trim() + "' AND A.ENTITY_NAME NOT IN('HOST','NFS')";
                    //db.SqlCmd.CommandText = Query;
                    //activityLog.Write("FeeConfig:- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                    OracleDataReader drpopulateFinancialName = objMerWiseSettProc.Oracle_ddlSettlementProcess(HttpContext.Current.Session["FinID"].ToString(), ddlSettlementProcess.SelectedItem.Text.Trim());
                    if (!drpopulateFinancialName.HasRows)
                    {
                        if (ddlSettlementProcess.SelectedItem.Text != "--Select--")
                        {
                            objMerWiseSettProc.Write("On populateNetwork :- Entity is not configure for this device type", Session["LogFileName"].ToString());
                            ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Entity is not configure for this device type...!');", true);
                        }
                        ddlSelectNetworkType.Items.Clear();
                        ddlSelectNetworkType.Items.Add(new ListItem("--Select--", "--Select--"));
                        //db.SqlCommmandDispose();
                        drpopulateFinancialName.Dispose();
                        drpopulateFinancialName.Close();
                        ddlSettlementProcess.Focus();
                        return;
                    }
                    if (drpopulateFinancialName.HasRows)
                    {
                        ddlSelectNetworkType.Items.Add(new ListItem("--Select--", "--Select--"));
                        while (drpopulateFinancialName.Read())
                        {
                            if (drpopulateFinancialName["ENTITY_NAME"].ToString().Trim().ToUpper() == "SWITCH")
                            {
                                ddlSelectNetworkType.Items.Add(new ListItem(ddlFinName.SelectedItem.Text.ToString().Trim(), drpopulateFinancialName["ENTITY_ID"].ToString()));
                            }
                            else
                            {
                                ddlSelectNetworkType.Items.Add(new ListItem(drpopulateFinancialName["ENTITY_NAME"].ToString(), drpopulateFinancialName["ENTITY_ID"].ToString()));
                            }
                        }
                        //db.SqlCommmandDispose();
                        drpopulateFinancialName.Dispose();
                        drpopulateFinancialName.Close();
                        ddlSelectNetworkType.SelectedIndex = 0;
                    }
                }
                else
                {
                    ddlSelectNetworkType.Items.Clear();
                    ddlSelectNetworkType.Enabled = true;
                    //db.SqlConnectionOpen();
                    //activityLog.Write("Open SQL connection,", Session["LogFileName"].ToString());
                    //Query = "SELECT A.ENTITY_NAME,A.ENTITY_ID FROM RECON_ENTITY A,RECON_ENTITY_FILE_CONFIG B WHERE A.FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND A.FIN_ID=B.FIN_ID AND A.ENTITY_ID=B.ENTITY_ID AND B.DEVICE_TYPE='" + ddlSettlementProcess.SelectedItem.Text.Trim() + "' AND A.ENTITY_NAME NOT IN('HOST','NFS')";
                    //db.SqlCmd.CommandText = Query;
                    //activityLog.Write("FeeConfig:- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                    SqlDataReader drpopulateFinancialName = objMerWiseSettProc.ddlSettlementProcess(HttpContext.Current.Session["FinID"].ToString(), ddlSettlementProcess.SelectedItem.Text.Trim());
                    if (!drpopulateFinancialName.HasRows)
                    {
                        if (ddlSettlementProcess.SelectedItem.Text != "--Select--")
                        {
                            objMerWiseSettProc.Write("On populateNetwork :- Entity is not configure for this device type", Session["LogFileName"].ToString());
                            ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Entity is not configure for this device type...!');", true);
                        }
                        ddlSelectNetworkType.Items.Clear();
                        ddlSelectNetworkType.Items.Add(new ListItem("--Select--", "--Select--"));
                        //db.SqlCommmandDispose();
                        drpopulateFinancialName.Dispose();
                        drpopulateFinancialName.Close();
                        ddlSettlementProcess.Focus();
                        return;
                    }
                    if (drpopulateFinancialName.HasRows)
                    {
                        ddlSelectNetworkType.Items.Add(new ListItem("--Select--", "--Select--"));
                        while (drpopulateFinancialName.Read())
                        {
                            if (drpopulateFinancialName["ENTITY_NAME"].ToString().Trim().ToUpper() == "SWITCH")
                            {
                                ddlSelectNetworkType.Items.Add(new ListItem(ddlFinName.SelectedItem.Text.ToString().Trim(), drpopulateFinancialName["ENTITY_ID"].ToString()));
                            }
                            else
                            {
                                ddlSelectNetworkType.Items.Add(new ListItem(drpopulateFinancialName["ENTITY_NAME"].ToString(), drpopulateFinancialName["ENTITY_ID"].ToString()));
                            }
                        }
                        //db.SqlCommmandDispose();
                        drpopulateFinancialName.Dispose();
                        drpopulateFinancialName.Close();
                        ddlSelectNetworkType.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objMerWiseSettProc.Write("NwDailySettleStmt:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnSettlementCancel_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
            txtFromSettleProcessDate.Text = "";
            txtToSettleProcessDate.Text = "";
            ddlSettlementProcess.SelectedIndex = 0;
            ddlSelectNetworkType.SelectedIndex = 0;
        }
        private string GetIP()
        {
            string strHostName = "";
            strHostName = System.Net.Dns.GetHostName();
            IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
            addr = ipEntry.AddressList;
            return addr[addr.Length - 1].ToString();
        }
        private double GetMerchantReturnAmount(string Merchant_ID, string Merchant_Total_ID, string Merchant_Total_Amount)
        {
            string[] MerchantID_Split;
            string[] MerchantAmt_Split;

            MerchantID_Split = Merchant_Total_ID.ToString().Trim().Split(new char[] { '^' }, StringSplitOptions.RemoveEmptyEntries);
            MerchantAmt_Split = Merchant_Total_Amount.ToString().Trim().Split(new char[] { '^' }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < MerchantID_Split.Length; i++)
            {
                if (MerchantID_Split[i].ToString().Trim() == Merchant_ID)
                {
                    return Convert.ToDouble(MerchantAmt_Split[i]);
                }
            }
            return 0;
        }
        protected void btnSettlementResetProcess_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                //OPEN CONNECTION 
                //db.SqlConnectionOpen();
                objMerWiseSettProc.Write("MSP(Merchantwise Settlement Process):- Sql Connection Open", Session["LogFileName"].ToString());
                //db.SqlTransaction();
                lblSettlementProcessStatus.Text = "Settlement is process...";
                string FromDate;
                string ToDate;
                string Network;
                string SettleProcess;
                Network = ddlSelectNetworkType.SelectedItem.Text.Trim();
                FromDate = txtFromSettleProcessDate.Text.Trim();
                ToDate = txtToSettleProcessDate.Text.Trim();
                SettleProcess = ddlSettlementProcess.SelectedItem.Text.Trim();

                //if (ddlSelectNetworkType.SelectedItem.Text == "--Select--")
                //{
                //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Network Type....!');", true);
                //    ddlSelectNetworkType.Focus();
                //    return;
                //}
                //if (ddlSettlementProcess.SelectedItem.Text == "--Select--")
                //{
                //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Settlement Process....!');", true);
                //    ddlSettlementProcess.Focus();
                //    return;
                //}
                //if (txtFromSettleProcessDate.Text == "" && txtToSettleProcessDate.Text == "")
                //{
                //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please,Select Settlemnt From And To Dates ');", true);
                //    return;
                //}
                //if (txtFromSettleProcessDate.Text == "" && txtToSettleProcessDate.Text != "")
                //{
                //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please,Select Settlemnt From  Date ');", true);
                //    return;
                //}
                //if (txtFromSettleProcessDate.Text != "" && txtToSettleProcessDate.Text == "")
                //{
                //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please,Select Settlemnt To Date ');", true);
                //    return;
                //}

                FromDate = txtFromSettleProcessDate.Text.ToString().Trim();
                //if (!validate.IsDate(FromDate))
                //{
                //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Select valid Settlement From Date...!');", true);
                //    txtFromSettleProcessDate.Text = "";
                //    txtFromSettleProcessDate.Focus();
                //    return;
                //}

                DateTime SelectDate = new DateTime();
                SelectDate = Convert.ToDateTime(FromDate.Trim());
                if (SelectDate > DateTime.Now)
                {
                    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Selected From date should not be greater than todays date...');", true);
                    txtFromSettleProcessDate.Text = "";
                    txtFromSettleProcessDate.Focus();
                    return;
                }

                //FromDate = extractUpload.DateConversion("dd/MM/yy", FromDate, "dd-MMM-yy");
                FromDate = DateConversion("dd/MM/yy", FromDate, "dd-MMM-yy");

                ToDate = txtToSettleProcessDate.Text.ToString().Trim();
                //if (!validate.IsDate(ToDate))
                //{
                //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Select valid Settlement To Date...!');", true);
                //    txtToSettleProcessDate.Text = "";
                //    txtToSettleProcessDate.Focus();
                //    return;
                //}

                SelectDate = new DateTime();
                SelectDate = Convert.ToDateTime(ToDate.Trim());
                if (SelectDate > DateTime.Now)
                {
                    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Selected To date should not be greater than todays date...');", true);
                    txtToSettleProcessDate.Text = "";
                    txtToSettleProcessDate.Focus();
                    return;
                }

                //ToDate = extractUpload.DateConversion("dd/MM/yy", ToDate, "dd-MMM-yy");
                ToDate = DateConversion("dd/MM/yy", ToDate, "dd-MMM-yy");

                if ((txtFromSettleProcessDate.Text != "") && (txtToSettleProcessDate.Text != "") && (txtFromSettleProcessDate.Text != string.Empty) && (txtToSettleProcessDate.Text != string.Empty))
                {
                    DateTime StartDate = Convert.ToDateTime(txtFromSettleProcessDate.Text.Trim());
                    DateTime EndDate = Convert.ToDateTime(txtToSettleProcessDate.Text.Trim());
                    if (StartDate > EndDate)
                    {
                        lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('From date should be Lesser than To Date')", true);
                        return;
                    }
                }

                objMerWiseSettProc.Write("MSP(Merchantwise Settlement Process):-  Process Start...", Session["LogFileName"].ToString());
                string Table_Name = string.Empty;
                string Summary_Table = string.Empty;
                if (ddlSettlementProcess.SelectedItem.Text == "POS")
                {
                    Summary_Table = "RECON_MERCHANT_SUMMARY";
                    Table_Name = "RECON_MERCHANT_SUMMARY_REPORT";
                }
                else
                {
                    Table_Name = "RECON_ATM_SUMMARY_REPORT";
                }

                objMerWiseSettProc.Write("MSP(Merchantwise Settlement Process):-  Checking for Data Existance...", Session["LogFileName"].ToString());
                //Query = "SELECT * FROM " + Table_Name + " WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME='" + Network.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                //db.SqlFillDataSet(Query.Trim());
                //db.SqlDS.Tables[0].TableName = "DS";
                DataSet ds = objMerWiseSettProc.SettlementResetProcess(HttpContext.Current.Session["FinID"].ToString(), Table_Name.Trim(), Network.Trim(), FromDate.Trim(), ToDate.Trim());
                if (ds.Tables["DS"].Rows.Count > 0)
                {
                    objMerWiseSettProc.Write("MSP(Merchantwise Settlement Process):-  Data Exists...", Session["LogFileName"].ToString());
                    objMerWiseSettProc.Write("MSP(Merchantwise Settlement Process):-  Processing Data Reset...", Session["LogFileName"].ToString());

                    //db.SqlCmd.CommandText = "DELETE FROM " + Summary_Table + " WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME='" + Network.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                    //db.SqlCmd.ExecuteNonQuery();
                    //db.SqlCommmandDispose();
                    Msg = objMerWiseSettProc.SettlementResetProcess_SummaryTable(HttpContext.Current.Session["FinID"].ToString(), Summary_Table, Network.Trim(), FromDate.Trim(), ToDate.Trim());
                    objMerWiseSettProc.AuditTrail("btnSettlementResetProcess_Click.aspx", "In Summart Table - Settlement Reset Process for Delete");

                    //db.SqlCmd.CommandText = "DELETE FROM " + Table_Name + " WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME='" + Network.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                    //db.SqlCmd.ExecuteNonQuery();
                    //db.SqlCommmandDispose();
                    Msg = objMerWiseSettProc.SettlementResetProcess_TableName(HttpContext.Current.Session["FinID"].ToString(), Table_Name, Network.Trim(), FromDate.Trim(), ToDate.Trim());
                    objMerWiseSettProc.AuditTrail("btnSettlementResetProcess_Click.aspx", "In Summart Table - Settlement Reset Process for Delete");

                    lblSettlementProcessStatus.Text = "Reset the Settlement Process for " + ddlSelectNetworkType.SelectedItem.Text + "  is completed...";
                    objMerWiseSettProc.Write("MSP(Merchantwise Settlement Process):-  Data Reset Done...", Session["LogFileName"].ToString());
                    //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Process Completed...');", true);
                }
                else
                {
                    lblSettlementProcessStatus.Text = ddlSettlementProcess.SelectedItem.Text + " Settlement Process for " + ddlSelectNetworkType.SelectedItem.Text + "  is not yet done...";
                    objMerWiseSettProc.Write("MSP(Merchantwise Settlement Process):-  Data Not exists...", Session["LogFileName"].ToString());
                    //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ddlSettlementProcess.SelectedItem.Text + " Settlement Process for " + ddlSelectNetworkType.SelectedItem.Text + "  is not yet done...!');", true);
                    return;
                }
                //db.SqlDSClose();
                //db.SqlCommmandDispose();
                //db.SqlTxnCommit();
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objMerWiseSettProc.Write("MerchantWiseSettleProc:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        public string DateConversion(string dateInputFormat, string dateInput, string dateOutputFormat)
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
                if (dateOutputFormat == "ddmmyy")
                { dateOutput = day + month + year; }
                else
                {
                    if (year.Length == 2)
                    {
                        year = (2000 + Convert.ToInt32(year)).ToString();
                    }
                    DateTime DT = new DateTime(Convert.ToInt32(year), Convert.ToInt32(month), Convert.ToInt32(day));
                    //DateTime dd = Convert.ToDateTime(Microsoft.VisualBasic.Strings.Format("" + Convert.ToInt32(day) + "/" + Convert.ToInt32(month) + "/" + Convert.ToInt32(year) + "", "dd/MM/yyyy"));
                    //DateTime DT = Convert.ToDateTime("" + Convert.ToInt32(day) + "/" + Convert.ToInt32(month) + "/" + Convert.ToInt32(year) + "");
                    //activityLog.Write("ClsEU DT : " + DT, "D:\\Logo\\Log.txt");
                    dateOutput = DT.ToString(dateOutputFormat);
                    // activityLog.Write("ClsEU DT : " + dateOutput, "D:\\Logo\\Log.txt");
                }
            }
            return dateOutput;
        }
        protected void btnSettlementViewReport_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            //db.SqlConnectionOpen();

            string FromDate;
            string ToDate;
            string Network;
            string SettleProcess;
            string Selectionstring = string.Empty;
            string Filter = string.Empty;
            Network = ddlSelectNetworkType.SelectedItem.Text.Trim();
            FromDate = txtFromSettleProcessDate.Text.Trim();
            ToDate = txtToSettleProcessDate.Text.Trim();
            SettleProcess = ddlSettlementProcess.SelectedItem.Text.Trim();
            Selectionstring = "WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME='" + Network.Trim() + "' AND DEVICE_TYPE='" + ddlSettlementProcess.SelectedItem.Text.Trim() + "'";

            //if (ddlSelectNetworkType.SelectedItem.Text == "--Select--")
            //{
            //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
            //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Network Type....!');", true);
            //    ddlSelectNetworkType.Focus();
            //    return;
            //}

            //if (ddlSettlementProcess.SelectedItem.Text == "--Select--")
            //{
            //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
            //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Settlement Process....!');", true);
            //    ddlSettlementProcess.Focus();
            //    return;
            //}

            //if (txtFromSettleProcessDate.Text == "" && txtToSettleProcessDate.Text != "")
            //{
            //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
            //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please,Select Settlemnt From  Date ');", true);
            //    return;
            //}

            //if (txtFromSettleProcessDate.Text != "" && txtToSettleProcessDate.Text == "")
            //{
            //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
            //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please,Select Settlemnt To Date ');", true);
            //    return;
            //}

            if (txtFromSettleProcessDate.Text != "" && txtToSettleProcessDate.Text != "")
            {
                FromDate = txtFromSettleProcessDate.Text.ToString().Trim();
                //if (!validate.IsDate(FromDate))
                //{
                //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Select valid Settlement From Date...!');", true);
                //    txtFromSettleProcessDate.Text = "";
                //    txtFromSettleProcessDate.Focus();
                //    return;
                //}

                DateTime SelectDate = new DateTime();
                SelectDate = Convert.ToDateTime(FromDate.Trim());
                if (SelectDate > DateTime.Now)
                {
                    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Selected From date should not be greater than todays date...');", true);
                    txtFromSettleProcessDate.Text = "";
                    txtFromSettleProcessDate.Focus();
                    return;
                }

                //FromDate = extractUpload.DateConversion("dd/MM/yy", FromDate, "dd-MMM-yy");
                FromDate = DateConversion("dd/MM/yy", FromDate, "dd-MMM-yy");


                ToDate = txtToSettleProcessDate.Text.ToString().Trim();
                //if (!validate.IsDate(ToDate))
                //{
                //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Select valid Settlement To Date...!');", true);
                //    txtToSettleProcessDate.Text = "";
                //    txtToSettleProcessDate.Focus();
                //    return;
                //}

                SelectDate = new DateTime();
                SelectDate = Convert.ToDateTime(ToDate.Trim());
                if (SelectDate > DateTime.Now)
                {
                    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Selected To date should not be greater than todays date...');", true);
                    txtToSettleProcessDate.Text = "";
                    txtToSettleProcessDate.Focus();
                    return;
                }

                //ToDate = extractUpload.DateConversion("dd/MM/yy", ToDate, "dd-MMM-yy");
                ToDate = DateConversion("dd/MM/yy", ToDate, "dd-MMM-yy");

                //if ((txtFromSettleProcessDate.Text != "") && (txtToSettleProcessDate.Text != "") && (txtFromSettleProcessDate.Text != string.Empty) && (txtToSettleProcessDate.Text != string.Empty))
                //{
                //    DateTime StartDate = Convert.ToDateTime(txtFromSettleProcessDate.Text.Trim());
                //    DateTime EndDate = Convert.ToDateTime(txtToSettleProcessDate.Text.Trim());
                //    if (StartDate != EndDate)
                //    {
                //        if (StartDate > EndDate)
                //        {
                //            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                //            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('From date should be Lesser than To Date...!')", true);
                //            return;
                //        }
                //    }
                //}

                Filter = "' From : " + txtFromSettleProcessDate.Text + "  To : " + txtToSettleProcessDate.Text + " '";
                Selectionstring = Selectionstring + " AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103)";
            }
            else
            {
                Filter = "' For all days '";
                Selectionstring = Selectionstring.ToString().Trim();
            }

            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                //Query = "SELECT * FROM RECON_MERCHANT_SUMMARY_REPORT " + Selectionstring.Trim();
                //db.SqlCmd.CommandText = Query.Trim();
                OracleDataReader drSettle = objMerWiseSettProc.Oracle_SettlementViewReport(Selectionstring);
                if (!drSettle.HasRows)
                {
                    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Merchant Sett. Process - Data Not Exist...')", true);
                    return;
                }
                else
                {
                    Session.Add("Filter", Filter.Trim());
                    Session.Add("SelectionString", Selectionstring.Trim());
                    Session["TableField"] = "";
                    Session["ReportPage"] = "MerchantWiseSettlementProcess.aspx";
                    Response.Redirect("ReportsViewer.aspx?id=115");
                }
            }
            else
            {
                //Query = "SELECT * FROM RECON_MERCHANT_SUMMARY_REPORT " + Selectionstring.Trim();
                //db.SqlCmd.CommandText = Query.Trim();
                SqlDataReader drSettle = objMerWiseSettProc.SettlementViewReport(Selectionstring);
                if (!drSettle.HasRows)
                {
                    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Merchant Sett. Process - Data Not Exist...')", true);
                    return;
                }
                else
                {
                    Session.Add("Filter", Filter.Trim());
                    Session.Add("SelectionString", Selectionstring.Trim());
                    Session["TableField"] = "";
                    Session["ReportPage"] = "MerchantWiseSettlementProcess.aspx";
                    Response.Redirect("ReportsViewer.aspx?id=115");
                }
            }

        }
        private string populateFinancial()
        {
            string Fin_ID = string.Empty;
            string Fin_Desc = string.Empty;

            ddlFinName.Items.Clear();
            ddlSelectNetworkType.Items.Clear();

            //Query = "SELECT FIN_ID,FIN_NAME,FIN_DESC FROM RECON_FINANCIAL WHERE FIN_ID = '" + Session["FinID"].ToString().Trim() + "'";
            //db.SqlCmd.CommandText = Query.Trim();
            //activityLog.Write("FeeConfig:- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDataReader drFetchFinID = objMerWiseSettProc.Oracle_populateFinancial(HttpContext.Current.Session["FinID"].ToString());
                if (drFetchFinID.Read())
                {
                    Fin_ID = drFetchFinID["FIN_ID"].ToString().Trim();
                    Fin_Desc = drFetchFinID["FIN_DESC"].ToString().Trim();
                    ddlFinName.Items.Add(new ListItem(Fin_Desc, Fin_ID));
                }
                drFetchFinID.Dispose();
                //db.SqlCommmandDispose();

                if (Fin_ID == "")
                {
                    ddlFinName.Items.Clear();
                    return "";
                }
                return "OK";
            }
            else
            {
                SqlDataReader drFetchFinID = objMerWiseSettProc.populateFinancial(HttpContext.Current.Session["FinID"].ToString());
                if (drFetchFinID.Read())
                {
                    Fin_ID = drFetchFinID["FIN_ID"].ToString().Trim();
                    Fin_Desc = drFetchFinID["FIN_DESC"].ToString().Trim();
                    ddlFinName.Items.Add(new ListItem(Fin_Desc, Fin_ID));
                }
                drFetchFinID.Dispose();
                //db.SqlCommmandDispose();

                if (Fin_ID == "")
                {
                    ddlFinName.Items.Clear();
                    return "";
                }
                return "OK";
            }
        }
        protected void btnSettlementProcess_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                lblSettlementProcessStatus.Visible = true;
                lblSettlementProcessStatus.Text = "Settlement is process...";
                string FromDate;
                string ToDate;
                string Network;
                string SettleProcess;
                Network = ddlSelectNetworkType.SelectedItem.Text.Trim();
                FromDate = txtFromSettleProcessDate.Text.Trim();
                ToDate = txtToSettleProcessDate.Text.Trim();
                SettleProcess = ddlSettlementProcess.SelectedItem.Text.Trim();
                bool FileProcess = false;

                //if (ddlSelectNetworkType.SelectedItem.Text == "--Select--")
                //{
                //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Network Type....!');", true);
                //    ddlSelectNetworkType.Focus();
                //    return;
                //}
                //if (ddlSettlementProcess.SelectedItem.Text == "--Select--")
                //{
                //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Select Settlement Process....!');", true);
                //    ddlSettlementProcess.Focus();
                //    return;
                //}
                //if (txtFromSettleProcessDate.Text == "" && txtToSettleProcessDate.Text == "")
                //{
                //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please,Select Settlemnt From And To Dates ');", true);
                //    return;
                //}
                //if (txtFromSettleProcessDate.Text == "" && txtToSettleProcessDate.Text != "")
                //{
                //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please,Select Settlemnt From  Date ');", true);
                //    return;
                //}
                //if (txtFromSettleProcessDate.Text != "" && txtToSettleProcessDate.Text == "")
                //{
                //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please,Select Settlemnt To Date ');", true);
                //    return;
                //}

                FromDate = txtFromSettleProcessDate.Text.ToString().Trim();
                //if (!validate.IsDate(FromDate))
                //{
                //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Select valid Settlement From Date...!');", true);
                //    txtFromSettleProcessDate.Text = "";
                //    txtFromSettleProcessDate.Focus();
                //    return;
                //}

                DateTime SelectDate = new DateTime();
                SelectDate = Convert.ToDateTime(FromDate.Trim());
                if (SelectDate > DateTime.Now)
                {
                    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Selected From date should not be greater than todays date...');", true);
                    txtFromSettleProcessDate.Text = "";
                    txtFromSettleProcessDate.Focus();
                    return;
                }

                //FromDate = extractUpload.DateConversion("dd/MM/yy", FromDate, "dd-MMM-yy");
                FromDate = DateConversion("dd/MM/yy", FromDate, "dd-MMM-yy");

                ToDate = txtToSettleProcessDate.Text.ToString().Trim();
                //if (!validate.IsDate(ToDate))
                //{
                //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                //    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Select valid Settlement To Date...!');", true);
                //    txtToSettleProcessDate.Text = "";
                //    txtToSettleProcessDate.Focus();
                //    return;
                //}

                SelectDate = new DateTime();
                SelectDate = Convert.ToDateTime(ToDate.Trim());
                if (SelectDate > DateTime.Now)
                {
                    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Selected To date should not be greater than todays date...');", true);
                    txtToSettleProcessDate.Text = "";
                    txtToSettleProcessDate.Focus();
                    return;
                }

                //ToDate = extractUpload.DateConversion("dd/MM/yy", ToDate, "dd-MMM-yy");
                ToDate = DateConversion("dd/MM/yy", ToDate, "dd-MMM-yy");

                if ((txtFromSettleProcessDate.Text != "") && (txtToSettleProcessDate.Text != "") && (txtFromSettleProcessDate.Text != string.Empty) && (txtToSettleProcessDate.Text != string.Empty))
                {
                    DateTime StartDate = Convert.ToDateTime(txtFromSettleProcessDate.Text.Trim());
                    DateTime EndDate = Convert.ToDateTime(txtToSettleProcessDate.Text.Trim());
                    if (StartDate > EndDate)
                    {
                        lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('From date should be Lesser than To Date')", true);
                        return;
                    }
                }

                if ((ddlSettlementProcess.SelectedItem.Text == "ATM") && (ddlSelectNetworkType.SelectedItem.Text == "DASHEN BANK"))
                {
                    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('No Settlement Process for ATM - Local Transactions...!')", true);
                    return;
                }

                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    //db.SqlCmd.CommandText = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND DEVICE_TYPE = '" + ddlSettlementProcess.SelectedItem.Text + "' AND NETWORK_NAME = '" + Network.Trim() + "' AND SETTLEMENT_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                    OracleDataReader drProcess = objMerWiseSettProc.Oracle_btnSettlementProcess(HttpContext.Current.Session["FinID"].ToString(), ddlSettlementProcess.SelectedItem.Text, Network.Trim(), ToDate.Trim());
                    if (!drProcess.Read())
                    {
                        lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Enter Settlement Details for " + txtToSettleProcessDate.Text + "...!')", true);
                        return;
                    }
                    drProcess.Dispose();
                    //db.SqlCommmandDispose();
                }
                else
                {
                    //db.SqlCmd.CommandText = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND DEVICE_TYPE = '" + ddlSettlementProcess.SelectedItem.Text + "' AND NETWORK_NAME = '" + Network.Trim() + "' AND SETTLEMENT_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                    SqlDataReader drProcess = objMerWiseSettProc.btnSettlementProcess(HttpContext.Current.Session["FinID"].ToString(), ddlSettlementProcess.SelectedItem.Text, Network.Trim(), ToDate);
                    if (!drProcess.Read())
                    {
                        lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                        ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Enter Settlement Details for " + txtToSettleProcessDate.Text + "...!')", true);
                        return;
                    }
                    drProcess.Dispose();
                    //db.SqlCommmandDispose();
                }

                if (ddlSettlementProcess.SelectedItem.Text == "POS")
                {
                    if (ddlSelectNetworkType.SelectedItem.Text.ToUpper() != "DASHEN BANK")
                    {
                        if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                        {
                            //db.SqlCmd.CommandText = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND DEVICE_TYPE = 'POS' AND SETTLEMENT_DESC LIKE '%Settlement A/C (USD) - IBD%' AND NETWORK_NAME = '" + Network + "' AND SETTLEMENT_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                            OracleDataReader drMER = objMerWiseSettProc.Oracle_btnSettlementProcess1(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), ToDate);
                            if (!drMER.HasRows)
                            {
                                drMER.Dispose();
                                drMER.Close();
                                //db.SqlCommmandDispose();
                                lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Enter Settlement Details for " + txtToSettleProcessDate.Text + "...!')", true);
                                return;
                            }
                            else if (drMER.Read())
                            {
                                if (drMER["DEBIT"].ToString().Trim() == "0")
                                {
                                    drMER.Dispose();
                                    drMER.Close();
                                    //db.SqlCommmandDispose();
                                    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Enter Settlement Details for " + txtToSettleProcessDate.Text + "...!')", true);
                                    return;
                                }
                            }
                            drMER.Dispose();
                            drMER.Close();
                            //db.SqlCommmandDispose();
                        }
                        else
                        {
                            //db.SqlCmd.CommandText = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND DEVICE_TYPE = 'POS' AND SETTLEMENT_DESC LIKE '%Settlement A/C (USD) - IBD%' AND NETWORK_NAME = '" + Network + "' AND SETTLEMENT_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                            SqlDataReader drMER = objMerWiseSettProc.btnSettlementProcess1(HttpContext.Current.Session["FinID"].ToString(),Network.Trim(),ToDate);
                            if (!drMER.HasRows)
                            {
                                drMER.Dispose();
                                drMER.Close();
                                //db.SqlCommmandDispose();
                                lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Enter Settlement Details for " + txtToSettleProcessDate.Text + "...!')", true);
                                return;
                            }
                            else if (drMER.Read())
                            {
                                if (drMER["DEBIT"].ToString().Trim() == "0")
                                {
                                    drMER.Dispose();
                                    drMER.Close();
                                    //db.SqlCommmandDispose();
                                    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Enter Settlement Details for " + txtToSettleProcessDate.Text + "...!')", true);
                                    return;
                                }
                            }
                            drMER.Dispose();
                            drMER.Close();
                            //db.SqlCommmandDispose();
                        }

                        if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                        {
                            //db.SqlCmd.CommandText = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND DEVICE_TYPE = 'POS' AND SETTLEMENT_DESC LIKE '%Settlement Control A/C%' AND NETWORK_NAME = '" + Network + "' AND SETTLEMENT_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                            OracleDataReader drMERNet = objMerWiseSettProc.Oracle_btnSettlementProcess2(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), ToDate);
                            if (!drMERNet.HasRows)
                            {
                                drMERNet.Dispose();
                                drMERNet.Close();
                                //db.SqlCommmandDispose();
                                lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Enter Settlement Details for " + txtToSettleProcessDate.Text + "...!')", true);
                                return;
                            }
                            else if (drMERNet.Read())
                            {
                                if (drMERNet["CREDIT"].ToString().Trim() == "0")
                                {
                                    drMERNet.Dispose();
                                    drMERNet.Close();
                                    //db.SqlCommmandDispose();
                                    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Enter Settlement Details for " + txtToSettleProcessDate.Text + "...!')", true);
                                    return;
                                }
                            }
                            drMERNet.Dispose();
                            drMERNet.Close();
                            //db.SqlCommmandDispose();
                        }
                        else
                        {
                            //db.SqlCmd.CommandText = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND DEVICE_TYPE = 'POS' AND SETTLEMENT_DESC LIKE '%Settlement Control A/C%' AND NETWORK_NAME = '" + Network + "' AND SETTLEMENT_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                            SqlDataReader drMERNet = objMerWiseSettProc.btnSettlementProcess2(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), ToDate);
                            if (!drMERNet.HasRows)
                            {
                                drMERNet.Dispose();
                                drMERNet.Close();
                                //db.SqlCommmandDispose();
                                lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Enter Settlement Details for " + txtToSettleProcessDate.Text + "...!')", true);
                                return;
                            }
                            else if (drMERNet.Read())
                            {
                                if (drMERNet["CREDIT"].ToString().Trim() == "0")
                                {
                                    drMERNet.Dispose();
                                    drMERNet.Close();
                                    //db.SqlCommmandDispose();
                                    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Enter Settlement Details for " + txtToSettleProcessDate.Text + "...!')", true);
                                    return;
                                }
                            }
                            drMERNet.Dispose();
                            drMERNet.Close();
                            //db.SqlCommmandDispose();
                        }
                    }
                    else if (ddlSelectNetworkType.SelectedItem.Text.ToUpper() == "DASHEN BANK")
                    {
                        if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                        {
                            //db.SqlCmd.CommandText = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND DEVICE_TYPE = 'POS' AND SETTLEMENT_DESC LIKE '%Settlement Control Account - Local POS%' AND NETWORK_NAME = '" + Network + "' AND SETTLEMENT_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                            OracleDataReader drMERNett = objMerWiseSettProc.Oracle_btnSettlementProcess3(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), ToDate);
                            if (drMERNett.Read())
                            {
                                drMERNett.Dispose();
                                drMERNett.Close();
                                //db.SqlCommmandDispose();
                                lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Enter Settlement Details for " + txtToSettleProcessDate.Text + "...!')", true);
                                return;
                            }
                            else if (drMERNett["CREDIT"].ToString().Trim() == "0")
                            {
                                drMERNett.Dispose();
                                drMERNett.Close();
                                //db.SqlCommmandDispose();
                                lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Enter Settlement Details for " + txtToSettleProcessDate.Text + "...!')", true);
                                return;
                            }
                            drMERNett.Dispose();
                            drMERNett.Close();
                            //db.SqlCommmandDispose();
                        }
                        else
                        {
                            //db.SqlCmd.CommandText = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND DEVICE_TYPE = 'POS' AND SETTLEMENT_DESC LIKE '%Settlement Control Account - Local POS%' AND NETWORK_NAME = '" + Network + "' AND SETTLEMENT_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                            SqlDataReader drMERNett = objMerWiseSettProc.btnSettlementProcess3(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), ToDate);
                            if (drMERNett.Read())
                            {
                                drMERNett.Dispose();
                                drMERNett.Close();
                                //db.SqlCommmandDispose();
                                lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Enter Settlement Details for " + txtToSettleProcessDate.Text + "...!')", true);
                                return;
                            }
                            else if (drMERNett["CREDIT"].ToString().Trim() == "0")
                            {
                                drMERNett.Dispose();
                                drMERNett.Close();
                                //db.SqlCommmandDispose();
                                lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Enter Settlement Details for " + txtToSettleProcessDate.Text + "...!')", true);
                                return;
                            }
                            drMERNett.Dispose();
                            drMERNett.Close();
                            //db.SqlCommmandDispose();
                        }
                    }
                }
                else if (ddlSettlementProcess.SelectedItem.Text == "ATM")
                {
                    if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                    {
                        //db.SqlCmd.CommandText = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND DEVICE_TYPE = 'ATM' AND SETTLEMENT_DESC LIKE '%S/C Misc. ATM%' AND NETWORK_NAME = '" + Network + "' AND SETTLEMENT_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                        //activityLog.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                        OracleDataReader drSett = objMerWiseSettProc.Oracle_btnSettlementProcess4(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), ToDate);
                        if (drSett.Read())
                        {
                            drSett.Dispose();
                            drSett.Close();
                            //db.SqlCommmandDispose();
                            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Enter Settlement Details for " + txtToSettleProcessDate.Text + "...!')", true);
                            return;
                        }
                        else if (drSett["DEBIT"].ToString().Trim() == "0")
                        {
                            drSett.Dispose();
                            drSett.Close();
                            //db.SqlCommmandDispose();
                            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Enter Settlement Details for " + txtToSettleProcessDate.Text + "...!')", true);
                            return;
                        }
                        drSett.Dispose();
                        drSett.Close();
                        //db.SqlCommmandDispose();
                    }
                    else
                    {
                        //db.SqlCmd.CommandText = "SELECT * FROM RECON_SETTLEMENT_ENTRY WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND DEVICE_TYPE = 'ATM' AND SETTLEMENT_DESC LIKE '%S/C Misc. ATM%' AND NETWORK_NAME = '" + Network + "' AND SETTLEMENT_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                        //activityLog.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                        SqlDataReader drSett = objMerWiseSettProc.btnSettlementProcess4(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), ToDate);
                        if (drSett.Read())
                        {
                            drSett.Dispose();
                            drSett.Close();
                            //db.SqlCommmandDispose();
                            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Enter Settlement Details for " + txtToSettleProcessDate.Text + "...!')", true);
                            return;
                        }
                        else if (drSett["DEBIT"].ToString().Trim() == "0")
                        {
                            drSett.Dispose();
                            drSett.Close();
                            //db.SqlCommmandDispose();
                            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Enter Settlement Details for " + txtToSettleProcessDate.Text + "...!')", true);
                            return;
                        }
                        drSett.Dispose();
                        drSett.Close();
                        //db.SqlCommmandDispose();
                    }
                }

                //if (ddlSettlementProcess.SelectedItem.Text == "POS")
                //{
                //    db.SqlCmd.CommandText = "SELECT * FROM RECON_SWITCH_PENDING_" + Session["FinID"].ToString().Trim() + " WHERE NETWORK_NAME = '" + Network + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND CONVERT(NUMERIC,SW_RESPONSE_CODE) IN (0,1) AND DEVICE_TYPE = 'POS'";
                //    activityLog.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                //}
                //else if (ddlSettlementProcess.SelectedItem.Text == "ATM")
                //{
                //    db.SqlCmd.CommandText = "SELECT * FROM RECON_SWITCH_PENDING_" + Session["FinID"].ToString().Trim() + " WHERE NETWORK_NAME = '" + Network + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND CONVERT(NUMERIC,SW_RESPONSE_CODE) IN (0,1) AND DEVICE_TYPE = 'ATM'";
                //    activityLog.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                //}
                //SqlDataReader drATMMER = db.SqlCmd.ExecuteReader();
                //if (!drATMMER.HasRows)
                //{
                //    drATMMER.Dispose();
                //    db.SqlCommmandDispose();
                //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ddlSelectNetworkType.SelectedItem.Text + " Transactions not found in Switch Pending  for [" + txtFromSettleProcessDate.Text.Trim() + " - " + txtToSettleProcessDate.Text.Trim() + "]...!')", true);
                //    return;
                //}
                //drATMMER.Dispose();
                //db.SqlCommmandDispose();
                //POS
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    if (ddlSettlementProcess.SelectedItem.Text == "POS")
                    {
                        //db.SqlCmd.CommandText = "SELECT * FROM RECON_SWITCH_PENDING_" + Session["FinID"].ToString().Trim() + " WHERE NETWORK_NAME = '" + Network + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND CONVERT(NUMERIC,SW_RESPONSE_CODE) IN (0,1) AND DEVICE_TYPE = 'POS'";
                        //activityLog.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                        OracleDataReader drATMMER = objMerWiseSettProc.Oracle_btnSettlementProcess5(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), FromDate,ToDate);
                        if (!drATMMER.HasRows)
                        {
                            drATMMER.Dispose();
                            //db.SqlCommmandDispose();
                            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ddlSelectNetworkType.SelectedItem.Text + " Transactions not found in Switch Pending  for [" + txtFromSettleProcessDate.Text.Trim() + " - " + txtToSettleProcessDate.Text.Trim() + "]...!')", true);
                            return;
                        }
                        drATMMER.Dispose();
                        //db.SqlCommmandDispose();
                    }
                }
                else
                {
                    if (ddlSettlementProcess.SelectedItem.Text == "POS")
                    {
                        //db.SqlCmd.CommandText = "SELECT * FROM RECON_SWITCH_PENDING_" + Session["FinID"].ToString().Trim() + " WHERE NETWORK_NAME = '" + Network + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND CONVERT(NUMERIC,SW_RESPONSE_CODE) IN (0,1) AND DEVICE_TYPE = 'POS'";
                        //activityLog.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                        SqlDataReader drATMMER = objMerWiseSettProc.btnSettlementProcess5(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), FromDate,ToDate);
                        if (!drATMMER.HasRows)
                        {
                            drATMMER.Dispose();
                            //db.SqlCommmandDispose();
                            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ddlSelectNetworkType.SelectedItem.Text + " Transactions not found in Switch Pending  for [" + txtFromSettleProcessDate.Text.Trim() + " - " + txtToSettleProcessDate.Text.Trim() + "]...!')", true);
                            return;
                        }
                        drATMMER.Dispose();
                        //db.SqlCommmandDispose();
                    }
                }

                //ATM
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    if (ddlSettlementProcess.SelectedItem.Text == "ATM")
                    {
                        //db.SqlCmd.CommandText = "SELECT * FROM RECON_SWITCH_PENDING_" + Session["FinID"].ToString().Trim() + " WHERE NETWORK_NAME = '" + Network + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND CONVERT(NUMERIC,SW_RESPONSE_CODE) IN (0,1) AND DEVICE_TYPE = 'ATM'";
                        //activityLog.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                        OracleDataReader drATMMER = objMerWiseSettProc.Oracle_btnSettlementProcess6(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), FromDate, ToDate);
                        if (!drATMMER.HasRows)
                        {
                            drATMMER.Dispose();
                            //db.SqlCommmandDispose();
                            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ddlSelectNetworkType.SelectedItem.Text + " Transactions not found in Switch Pending  for [" + txtFromSettleProcessDate.Text.Trim() + " - " + txtToSettleProcessDate.Text.Trim() + "]...!')", true);
                            return;
                        }
                        drATMMER.Dispose();
                        //db.SqlCommmandDispose();
                    }
                }
                else
                {
                    if (ddlSettlementProcess.SelectedItem.Text == "ATM")
                    {
                        //db.SqlCmd.CommandText = "SELECT * FROM RECON_SWITCH_PENDING_" + Session["FinID"].ToString().Trim() + " WHERE NETWORK_NAME = '" + Network + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND CONVERT(NUMERIC,SW_RESPONSE_CODE) IN (0,1) AND DEVICE_TYPE = 'ATM'";
                        //activityLog.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                        SqlDataReader drATMMER = objMerWiseSettProc.btnSettlementProcess6(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), FromDate, ToDate);
                        if (!drATMMER.HasRows)
                        {
                            drATMMER.Dispose();
                            //db.SqlCommmandDispose();
                            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ddlSelectNetworkType.SelectedItem.Text + " Transactions not found in Switch Pending  for [" + txtFromSettleProcessDate.Text.Trim() + " - " + txtToSettleProcessDate.Text.Trim() + "]...!')", true);
                            return;
                        }
                        drATMMER.Dispose();
                        //db.SqlCommmandDispose();
                    }
                }


                //if (ddlSettlementProcess.SelectedItem.Text == "POS")
                //{
                //    db.SqlCmd.CommandText = "SELECT * FROM RECON_MEMBER_PENDING_" + Session["FinID"].ToString().Trim() + "  WHERE NETWORK_NAME = '" + Network + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND CONVERT(NUMERIC,MEM_RESPONSE_CODE) IN (0,1) AND DEVICE_TYPE = 'POS'";
                //    activityLog.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                //}
                //else if (ddlSettlementProcess.SelectedItem.Text == "ATM")
                //{
                //    db.SqlCmd.CommandText = "SELECT * FROM RECON_MEMBER_PENDING_" + Session["FinID"].ToString().Trim() + "  WHERE NETWORK_NAME = '" + Network + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND CONVERT(NUMERIC,MEM_RESPONSE_CODE) IN (0,1) AND DEVICE_TYPE = 'ATM'";
                //    activityLog.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                //}
                //SqlDataReader drSUMMARY = db.SqlCmd.ExecuteReader();
                //if (!drSUMMARY.HasRows)
                //{
                //    drSUMMARY.Dispose();
                //    db.SqlCommmandDispose();
                //    lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Network + " Transactions not found in " + ddlSelectNetworkType.SelectedItem.Text + " Pending [" + txtFromSettleProcessDate.Text.Trim() + " - " + txtToSettleProcessDate.Text.Trim() + "]')", true);
                //    return;
                //}
                //drSUMMARY.Dispose();
                //db.SqlCommmandDispose();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    if (ddlSettlementProcess.SelectedItem.Text == "POS")
                    {
                        //db.SqlCmd.CommandText = "SELECT * FROM RECON_MEMBER_PENDING_" + Session["FinID"].ToString().Trim() + "  WHERE NETWORK_NAME = '" + Network + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND CONVERT(NUMERIC,MEM_RESPONSE_CODE) IN (0,1) AND DEVICE_TYPE = 'POS'";
                        //activityLog.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                        OracleDataReader drSUMMARY = objMerWiseSettProc.Oracle_btnSettlementProcess11(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), FromDate, ToDate);
                        if (!drSUMMARY.HasRows)
                        {
                            drSUMMARY.Dispose();
                            //db.SqlCommmandDispose();
                            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Network + " Transactions not found in " + ddlSelectNetworkType.SelectedItem.Text + " Pending [" + txtFromSettleProcessDate.Text.Trim() + " - " + txtToSettleProcessDate.Text.Trim() + "]')", true);
                            return;
                        }
                        drSUMMARY.Dispose();
                        //db.SqlCommmandDispose();
                    }
                }
                else
                {
                    if (ddlSettlementProcess.SelectedItem.Text == "POS")
                    {
                        //db.SqlCmd.CommandText = "SELECT * FROM RECON_MEMBER_PENDING_" + Session["FinID"].ToString().Trim() + "  WHERE NETWORK_NAME = '" + Network + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND CONVERT(NUMERIC,MEM_RESPONSE_CODE) IN (0,1) AND DEVICE_TYPE = 'POS'";
                        //activityLog.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                        SqlDataReader drSUMMARY = objMerWiseSettProc.btnSettlementProcess11(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), FromDate, ToDate);
                        if (!drSUMMARY.HasRows)
                        {
                            drSUMMARY.Dispose();
                            //db.SqlCommmandDispose();
                            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Network + " Transactions not found in " + ddlSelectNetworkType.SelectedItem.Text + " Pending [" + txtFromSettleProcessDate.Text.Trim() + " - " + txtToSettleProcessDate.Text.Trim() + "]')", true);
                            return;
                        }
                        drSUMMARY.Dispose();
                        //db.SqlCommmandDispose();
                    }
                }
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    if (ddlSettlementProcess.SelectedItem.Text == "ATM")
                    {
                        //db.SqlCmd.CommandText = "SELECT * FROM RECON_MEMBER_PENDING_" + Session["FinID"].ToString().Trim() + "  WHERE NETWORK_NAME = '" + Network + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND CONVERT(NUMERIC,MEM_RESPONSE_CODE) IN (0,1) AND DEVICE_TYPE = 'POS'";
                        //activityLog.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                        OracleDataReader drSUMMARY = objMerWiseSettProc.Oracle_btnSettlementProcess12(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), FromDate, ToDate);
                        if (!drSUMMARY.HasRows)
                        {
                            drSUMMARY.Dispose();
                            //db.SqlCommmandDispose();
                            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Network + " Transactions not found in " + ddlSelectNetworkType.SelectedItem.Text + " Pending [" + txtFromSettleProcessDate.Text.Trim() + " - " + txtToSettleProcessDate.Text.Trim() + "]')", true);
                            return;
                        }
                        drSUMMARY.Dispose();
                        //db.SqlCommmandDispose();
                    }
                }
                else
                {
                    if (ddlSettlementProcess.SelectedItem.Text == "ATM")
                    {
                        //db.SqlCmd.CommandText = "SELECT * FROM RECON_MEMBER_PENDING_" + Session["FinID"].ToString().Trim() + "  WHERE NETWORK_NAME = '" + Network + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND CONVERT(NUMERIC,MEM_RESPONSE_CODE) IN (0,1) AND DEVICE_TYPE = 'POS'";
                        //activityLog.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                        SqlDataReader drSUMMARY = objMerWiseSettProc.btnSettlementProcess12(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), FromDate, ToDate);
                        if (!drSUMMARY.HasRows)
                        {
                            drSUMMARY.Dispose();
                            //db.SqlCommmandDispose();
                            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Network + " Transactions not found in " + ddlSelectNetworkType.SelectedItem.Text + " Pending [" + txtFromSettleProcessDate.Text.Trim() + " - " + txtToSettleProcessDate.Text.Trim() + "]')", true);
                            return;
                        }
                        drSUMMARY.Dispose();
                        //db.SqlCommmandDispose();
                    }
                }


                if (ddlSettlementProcess.SelectedItem.Text == "POS")
                {
                    if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                    {
                        //db.SqlCmd.CommandText = "SELECT * FROM RECON_MERCHANT_SUMMARY_REPORT WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME = '" + Network + "' AND TRANSACTION_DATE = CONVERT(DATE,'" + FromDate.Trim() + "',103)";
                        //activityLog.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                        OracleDataReader drATMSummary = objMerWiseSettProc.Oracle_btnSettlementProcess7(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), FromDate.Trim());
                        if (drATMSummary.Read())
                        {
                            drATMSummary.Dispose();
                            drATMSummary.Close();
                            //db.SqlCommmandDispose();
                            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Merchant Settlement Process for " + FromDate + " already Completed as on " + ToDate + "...!')", true);
                            return;
                        }
                        drATMSummary.Dispose();
                        drATMSummary.Close();
                        //db.SqlCommmandDispose();
                    }
                    else
                    {
                        //db.SqlCmd.CommandText = "SELECT * FROM RECON_MERCHANT_SUMMARY_REPORT WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME = '" + Network + "' AND TRANSACTION_DATE = CONVERT(DATE,'" + FromDate.Trim() + "',103)";
                        //activityLog.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                        SqlDataReader drATMSummary = objMerWiseSettProc.btnSettlementProcess7(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), FromDate.Trim());
                        if (drATMSummary.Read())
                        {
                            drATMSummary.Dispose();
                            drATMSummary.Close();
                            //db.SqlCommmandDispose();
                            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Merchant Settlement Process for " + FromDate + " already Completed as on " + ToDate + "...!')", true);
                            return;
                        }
                        drATMSummary.Dispose();
                        drATMSummary.Close();
                        //db.SqlCommmandDispose();
                    }

                    if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                    {
                        //db.SqlCmd.CommandText = "SELECT * FROM RECON_MERCHANT_SUMMARY_REPORT WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME = '" + Network + "' AND TRANSACTION_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                        //activityLog.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                        OracleDataReader drATMSummary1 = objMerWiseSettProc.Oracle_btnSettlementProcess8(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), ToDate);
                        if (drATMSummary1.Read())
                        {
                            drATMSummary1.Dispose();
                            drATMSummary1.Close();
                            //db.SqlCommmandDispose();
                            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Merchant Settlement Process for " + ToDate + " already Completed as on " + ToDate + "...!')", true);
                            return;
                        }
                        drATMSummary1.Dispose();
                        drATMSummary1.Close();
                        //db.SqlCommmandDispose();
                    }
                    else
                    {
                        //db.SqlCmd.CommandText = "SELECT * FROM RECON_MERCHANT_SUMMARY_REPORT WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME = '" + Network + "' AND TRANSACTION_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                        //activityLog.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                        SqlDataReader drATMSummary1 = objMerWiseSettProc.btnSettlementProcess8(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), ToDate);
                        if (drATMSummary1.Read())
                        {
                            drATMSummary1.Dispose();
                            drATMSummary1.Close();
                            //db.SqlCommmandDispose();
                            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Merchant Settlement Process for " + ToDate + " already Completed as on " + ToDate + "...!')", true);
                            return;
                        }
                        drATMSummary1.Dispose();
                        drATMSummary1.Close();
                        //db.SqlCommmandDispose();
                    }
                }

                if (ddlSettlementProcess.SelectedItem.Text == "ATM")
                {
                    if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                    {
                        //db.SqlCmd.CommandText = "SELECT * FROM RECON_ATM_SUMMARY_REPORT WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME = '" + Network + "' AND TRANSACTION_DATE = CONVERT(DATE,'" + FromDate.Trim() + "',103)";
                        //objMerWiseSettProc.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                        OracleDataReader drATMSummary = objMerWiseSettProc.Oracle_btnSettlementProcess9(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), FromDate);
                        if (drATMSummary.Read())
                        {
                            drATMSummary.Dispose();
                            //db.SqlCommmandDispose();
                            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('ATM Settlement Process for " + FromDate + " already Completed as on " + ToDate + "...!')", true);
                            return;
                        }
                        drATMSummary.Dispose();
                        //db.SqlCommmandDispose();
                        //return;
                    }
                    else
                    {
                        //db.SqlCmd.CommandText = "SELECT * FROM RECON_ATM_SUMMARY_REPORT WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME = '" + Network + "' AND TRANSACTION_DATE = CONVERT(DATE,'" + FromDate.Trim() + "',103)";
                        //objMerWiseSettProc.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                        SqlDataReader drATMSummary = objMerWiseSettProc.btnSettlementProcess9(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), FromDate);
                        if (drATMSummary.Read())
                        {
                            drATMSummary.Dispose();
                            //db.SqlCommmandDispose();
                            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('ATM Settlement Process for " + FromDate + " already Completed as on " + ToDate + "...!')", true);
                            return;
                        }
                        drATMSummary.Dispose();
                        //db.SqlCommmandDispose();
                        //return;
                    }

                    if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                    {
                        //db.SqlCmd.CommandText = "SELECT * FROM RECON_ATM_SUMMARY_REPORT WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME = '" + Network + "' AND TRANSACTION_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                        //objMerWiseSettProc.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                        OracleDataReader drATMSummary1 = objMerWiseSettProc.Oracle_btnSettlementProcess10(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), ToDate);
                        if (drATMSummary1.Read())
                        {
                            drATMSummary1.Dispose();
                            //db.SqlCommmandDispose();
                            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('ATM Settlement Process for " + txtToSettleProcessDate.Text + " already Completed as on " + txtToSettleProcessDate.Text + "...!')", true);
                            return;
                        }
                        drATMSummary1.Dispose();
                        //db.SqlCommmandDispose();
                        //return;
                    }
                    else
                    {
                        //db.SqlCmd.CommandText = "SELECT * FROM RECON_ATM_SUMMARY_REPORT WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME = '" + Network + "' AND TRANSACTION_DATE = CONVERT(DATE,'" + ToDate.Trim() + "',103)";
                        //objMerWiseSettProc.Write("MSP(Merchantwise Settlement Process):- on Executing: " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                        SqlDataReader drATMSummary1 = objMerWiseSettProc.btnSettlementProcess10(HttpContext.Current.Session["FinID"].ToString(), Network.Trim(), ToDate);
                        if (drATMSummary1.Read())
                        {
                            drATMSummary1.Dispose();
                            //db.SqlCommmandDispose();
                            lblSettlementProcessStatus.Text = "Process/Reset the Settlement...";
                            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('ATM Settlement Process for " + txtToSettleProcessDate.Text + " already Completed as on " + txtToSettleProcessDate.Text + "...!')", true);
                            return;
                        }
                        drATMSummary1.Dispose();
                        //db.SqlCommmandDispose();
                        //return;
                    }
                }

                if (ddlSettlementProcess.SelectedItem.Text == "POS")
                {
                    btnSettlementProcess.Enabled = false;
                    btnSettlementResetProcess.Enabled = false;
                    btnSettlementViewReport.Enabled = false;
                    btnSettlementCancel.Enabled = false;
                    //Need to uncomment below commented POS_Process function
                    //FileProcess = POS_Process(SettleProcess, Network, FromDate, ToDate);
                    btnSettlementProcess.Enabled = true;
                    btnSettlementResetProcess.Enabled = true;
                    btnSettlementViewReport.Enabled = true;
                    btnSettlementCancel.Enabled = true;
                }

                if (ddlSettlementProcess.SelectedItem.Text == "ATM")
                {

                }

                btnSettlementProcess.Enabled = true;
                btnSettlementResetProcess.Enabled = true;
                btnSettlementViewReport.Enabled = true;
                btnSettlementCancel.Enabled = true;

                if (FileProcess)
                {
                    lblSettlementProcessStatus.Text = "";
                    lblSettlementProcessStatus.Visible = true;
                    lblSettlementProcessStatus.Text = "POS Settlement Process Completed Successfully...";
                    //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('POS Settlement Process Completed Successfully...!')", true);
                    return;
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objMerWiseSettProc.Write("MerWiseSettleProc:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }

        //public bool POS_Process(string SettleProcess, string Network, string FromDate, string ToDate)
        //{
        //    try
        //    {
        //        double Settlement_Account_USD_IBD = 0;
        //        double Settlement_Control_Account = 0;
        //        double Balance_Amount = 0;
        //        double Temp_Balance_Amount = 0;
        //        double USD_BIRR_Conversion_Rate = 0;
        //        double Dr_Amount = 0;
        //        double Cr_Amount = 0;
        //        double Credit_Debit_Amount = 0;
        //        double Comm_POS_Reim_Fee = 0;
        //        double POS_Reim_Charges = 0;
        //        double Network_Charges_POS = 0;
        //        double ATM_Misc_Charges = 0;
        //        double ATM_Misc_Comm_Reim = 0;
        //        double ATM_Misc = 0;

        //        double PURCHASE_Total_Amount = 0;
        //        double PURCHASE_Balance_Amount = 0;
        //        double PURCHASE_TEMP_AMOUNT = 0;

        //        double Encashment_Balance_Amount = 0;
        //        double Encashment_Network_Charges = 0;
        //        double Encashment_Network_Fee = 0;
        //        double Encashment_VISA_Charges = 0;
        //        double Encashment_Fee = 0;
        //        double Encashment_Total_TXN_Amount = 0;
        //        double Network_Charges = 0;
        //        double Fee_Charges = 0;
        //        double Commission_Amount = 0;

        //        double Temp_Txn_Amount = 0;
        //        double Merchant_Return_Total_Amount = 0;
        //        double MerRETURN_Amount = 0;
        //        double CR_MerAccount = 0;

        //        string Merchant_Return_ID = string.Empty;
        //        string Merchant_Return_Amount = string.Empty;
        //        string Temp_MER_ID = string.Empty;
        //        string Settle_Gains_Loss_Account = string.Empty;
        //        string Settle_Diff_Amount = string.Empty;
        //        string Settle_Account_Br_Code = string.Empty;

        //        //db.SqlConnectionOpen();
        //        //db.SqlTransaction();

        //        string Settle_Date = string.Empty;
        //        string Curr_Date = Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yy");

        //        if (FromDate == ToDate)
        //        {
        //            Settle_Date = FromDate;
        //        }
        //        else
        //        {
        //            Settle_Date = FromDate + "-" + ToDate;
        //        }

        //        Query = "SELECT * FROM SWITCH_HIST_VIEW WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND TRANSACTION_DATE=CONVERT(DATE,'" + ToDate.Trim() + "',103) AND NETWORK_NAME='" + Network.Trim() + "'";
        //        db.SqlCmd.CommandText = Query;
        //        SqlDataReader drChkRecon = db.SqlCmd.ExecuteReader();
        //        if (!drChkRecon.Read())
        //        {
        //            activityLog.Write("MSP(Merchantwise Settlement Process):-  Please Do the Reconciliation process...", Session["LogFileName"].ToString());
        //            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Do the Reconciliation process...!');", true);
        //            return false;
        //        }
        //        drChkRecon.Dispose();
        //        drChkRecon.Close();
        //        db.SqlCommmandDispose();

        //        Query = "SELECT * FROM RECON_UPLOADINFO WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND FDATE=CONVERT(DATE,'" + ToDate.Trim() + "',103)";
        //        db.SqlCmd.CommandText = Query;
        //        SqlDataReader drChkUpload = db.SqlCmd.ExecuteReader();
        //        if (!drChkUpload.Read())
        //        {
        //            activityLog.Write("MSP(Merchantwise Settlement Process):-  Please Do the Upload Process...", Session["LogFileName"].ToString());
        //            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Please Do the Upload Process...!');", true);
        //            return false;
        //        }
        //        drChkUpload.Dispose();
        //        drChkUpload.Close();
        //        db.SqlCommmandDispose();

        //        int Count = 0;
        //        Query = "TRUNCATE TABLE RECON_MERCHANT_SUMMARY";
        //        db.SqlCmd.CommandText = Query.Trim();
        //        Count = db.SqlCmd.ExecuteNonQuery();
        //        db.SqlCommmandDispose();

        //        //Calculating USD Settlement Amount
        //        Query = "SELECT POS_TXN_FLAG,MERCHANT_NAME,POS_TXN_FLAG_DESC,NETWORK_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,TXN_COUNT,SUM(CAST(DR_AMOUNT AS float)) AS DR_AMOUNT,SUM(CAST(CR_AMOUNT AS float)) AS CR_AMOUNT FROM RECON_MERCHANT_SUMMARY_VIEW WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME='" + Network.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND POS_TXN_FLAG = 0 AND MERCHANT_NAME LIKE '" + Network.Trim() + " Settlement A/C (USD) - IBD' GROUP BY POS_TXN_FLAG,MERCHANT_NAME,POS_TXN_FLAG_DESC,NETWORK_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,TXN_COUNT ORDER BY MERCHANT_NAME";
        //        db.SqlCmd.CommandText = Query.Trim();
        //        SqlDataReader drChkSeUSDIBD = db.SqlCmd.ExecuteReader();
        //        if (drChkSeUSDIBD.Read())
        //        {
        //            Settlement_Account_USD_IBD = Convert.ToDouble(drChkSeUSDIBD["DR_AMOUNT"].ToString().Trim());
        //        }
        //        drChkSeUSDIBD.Dispose();
        //        drChkSeUSDIBD.Close();
        //        db.SqlCommmandDispose();

        //        SqlDataReader drChkCtlAcc;
        //        Query = "SELECT POS_TXN_FLAG,MERCHANT_NAME,POS_TXN_FLAG_DESC,NETWORK_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,TXN_COUNT,SUM(CAST(DR_AMOUNT AS float)) AS DR_AMOUNT,SUM(CAST(CR_AMOUNT AS float)) AS CR_AMOUNT FROM RECON_MERCHANT_SUMMARY_VIEW WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME='" + Network.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND POS_TXN_FLAG = 0 AND MERCHANT_NAME LIKE 'Settlement Control A/C' GROUP BY POS_TXN_FLAG,MERCHANT_NAME,POS_TXN_FLAG_DESC,NETWORK_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,TXN_COUNT ORDER BY MERCHANT_NAME";
        //        db.SqlCmd.CommandText = Query.Trim();
        //        drChkCtlAcc = db.SqlCmd.ExecuteReader();
        //        if (drChkCtlAcc.Read())
        //        {
        //            Settlement_Control_Account = Convert.ToDouble(drChkCtlAcc["CR_AMOUNT"].ToString().Trim());
        //        }
        //        drChkCtlAcc.Dispose();
        //        drChkCtlAcc.Close();
        //        db.SqlCommmandDispose();

        //        Query = "SELECT POS_TXN_FLAG,MERCHANT_NAME,POS_TXN_FLAG_DESC,NETWORK_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,TXN_COUNT,SUM(CAST(DR_AMOUNT AS float)) AS DR_AMOUNT,SUM(CAST(CR_AMOUNT AS float)) AS CR_AMOUNT FROM RECON_MERCHANT_SUMMARY_VIEW WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME='" + Network.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND POS_TXN_FLAG = 0 AND MERCHANT_NAME LIKE 'Settlement Control Account - Local POS' GROUP BY POS_TXN_FLAG,MERCHANT_NAME,POS_TXN_FLAG_DESC,NETWORK_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,TXN_COUNT ORDER BY MERCHANT_NAME";
        //        db.SqlCmd.CommandText = Query.Trim();
        //        drChkCtlAcc = db.SqlCmd.ExecuteReader();
        //        if (drChkCtlAcc.Read())
        //        {
        //            Settlement_Control_Account = Convert.ToDouble(drChkCtlAcc["CR_AMOUNT"].ToString().Trim());
        //        }
        //        drChkCtlAcc.Dispose();
        //        drChkCtlAcc.Close();
        //        db.SqlCommmandDispose();

        //        Balance_Amount = Settlement_Control_Account;
        //        Temp_Balance_Amount = Balance_Amount;

        //        //Calculating USD Conversion Rate
        //        if ((Network.ToUpper() == "VISA") || (Network.ToUpper() == "MASTER"))
        //        {
        //            Query = "select DISTINCT(USD_CONVERSION_RATE) FROM RECON_MERCHANT_SUMMARY_VIEW WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME = '" + Network.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND POS_TXN_FLAG = '0' AND USD_CONVERSION_RATE <> ''";
        //            db.SqlFillDataSet(Query.Trim());
        //            db.SqlDS.Tables[0].TableName = "USDRATE";
        //            if (db.SqlDS.Tables["USDRATE"].Rows.Count > 0)
        //            {
        //                foreach (DataRow drChkUSD in db.SqlDS.Tables["USDRATE"].Rows)
        //                {
        //                    USD_BIRR_Conversion_Rate = Convert.ToDouble(drChkUSD["USD_CONVERSION_RATE"]);
        //                }
        //            }
        //            db.SqlDSClose();
        //            db.SqlCommmandDispose();
        //        }

        //        Dr_Amount = 0;
        //        Cr_Amount = 0;
        //        Credit_Debit_Amount = 0;

        //        GetIP();
        //        Query = "SELECT FIN_ID,ENTITY_ID,DEVICE_TYPE,POS_TXN_FLAG,MERCHANT_ID,MERCHANT_NAME,POS_TXN_FLAG_DESC,NETWORK_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,TXN_COUNT,SUM(CAST(DR_AMOUNT AS float)) AS DR_AMOUNT ,SUM(CAST(CR_AMOUNT AS float)) AS CR_AMOUNT,DR_CURRENCY,CR_CURRENCY FROM RECON_MERCHANT_SUMMARY_VIEW WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND POS_TXN_FLAG = '0' AND NETWORK_NAME = '" + Network.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND DEVICE_TYPE='" + SettleProcess.Trim() + "' GROUP BY FIN_ID,ENTITY_ID,POS_TXN_FLAG,MERCHANT_NAME,POS_TXN_FLAG_DESC,NETWORK_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,MERCHANT_ID,TXN_COUNT,DR_CURRENCY,CR_CURRENCY,TXN_ORDER,DEVICE_TYPE ORDER BY TXN_ORDER";
        //        db.SqlFillDataSet(Query.Trim());
        //        db.SqlDS.Tables[0].TableName = "RECON_MERCHANT_SUMMARY";
        //        if (db.SqlDS.Tables["RECON_MERCHANT_SUMMARY"].Rows.Count > 0)
        //        {
        //            foreach (DataRow drValIns in db.SqlDS.Tables["RECON_MERCHANT_SUMMARY"].Rows)
        //            {
        //                Dr_Amount = 0;
        //                Cr_Amount = 0;
        //                Credit_Debit_Amount = 0;

        //                if ((drValIns["MERCHANT_NAME"].ToString().ToUpper().Trim() == Network.Trim() + " SETTLEMENT A/C (USD) - IBD") || (drValIns["MERCHANT_NAME"].ToString().ToUpper().Trim() == "SETTLEMENT CONTROL A/C") || (drValIns["MERCHANT_NAME"].ToString().Trim().ToUpper() == "SETTLEMENT CONTROL ACCOUNT - LOCAL POS"))
        //                {
        //                    Query = "INSERT INTO RECON_MERCHANT_SUMMARY(FIN_ID,ENTITY_ID,NETWORK_NAME,TRANSACTION_DATE,SETTLEMNT_DATE,DEVICE_TYPE,POS_TXN_FLAG,POS_TXN_FLAG_DESC,MERCHANT_ID,MERCHANT_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,TXN_COUNT,EXCHANGE_RATE,NETWORK_CHARGE_AMOUNT,NETWORK_FEE_CHARGE,COMMISSION,CR_TO_MERCHANT,DR_AMOUNT,CR_AMOUNT,BALANCE,MERCHANT_RETURN_AMOUNT,PROCESS_DATE,USER_NAME,USER_IP) VALUES ('" + drValIns["FIN_ID"] + "','" + drValIns["ENTITY_ID"] + "','" + Network.Trim() + "',CONVERT(DATE,'" + ToDate.Trim() + "',103),'" + Settle_Date.Trim() + "','" + drValIns["DEVICE_TYPE"] + "','" + drValIns["POS_TXN_FLAG"] + "','" + drValIns["POS_TXN_FLAG_DESC"] + "','" + drValIns["MERCHANT_ID"] + "','" + drValIns["MERCHANT_NAME"] + "','" + drValIns["MERCHANT_BRANCH"] + "','" + drValIns["MERCHANT_ACCOUNT"] + "','','" + USD_BIRR_Conversion_Rate.ToString().Trim() + "','','','','','" + drValIns["DR_AMOUNT"] + "','" + drValIns["CR_AMOUNT"] + "','','','" + Curr_Date.Trim() + "','" + Session["UserName"].ToString().Trim() + "','" + addr[0].ToString().Trim() + "')";
        //                    db.SqlCmd.CommandText = Query.Trim();
        //                    Count = db.SqlCmd.ExecuteNonQuery();
        //                    db.SqlCommmandDispose();
        //                }
        //                else
        //                {
        //                    if (Convert.ToDouble(drValIns["DR_AMOUNT"]) > 0)
        //                    {
        //                        Dr_Amount = Convert.ToDouble(drValIns["DR_CURRENCY"] == "840" ? (Convert.ToDouble(drValIns["DR_AMOUNT"]) * USD_BIRR_Conversion_Rate) : (Convert.ToDouble(drValIns["DR_AMOUNT"])));
        //                        Temp_Balance_Amount = Convert.ToDouble(Temp_Balance_Amount - Dr_Amount);
        //                        Temp_Balance_Amount = Math.Round(Temp_Balance_Amount, 2);
        //                    }
        //                    if (Convert.ToDouble(drValIns["CR_AMOUNT"]) > 0)
        //                    {
        //                        Cr_Amount = Convert.ToDouble(drValIns["CR_CURRENCY"] == "840" ? (Convert.ToDouble(drValIns["CR_AMOUNT"]) * USD_BIRR_Conversion_Rate) : (Convert.ToDouble(drValIns["CR_AMOUNT"])));
        //                        Temp_Balance_Amount = Convert.ToDouble(Temp_Balance_Amount + Cr_Amount);
        //                        Temp_Balance_Amount = Math.Round(Temp_Balance_Amount, 2);
        //                    }

        //                    Query = "INSERT INTO RECON_MERCHANT_SUMMARY(FIN_ID,ENTITY_ID,NETWORK_NAME,TRANSACTION_DATE,SETTLEMNT_DATE,DEVICE_TYPE,POS_TXN_FLAG,POS_TXN_FLAG_DESC,MERCHANT_ID,MERCHANT_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,TXN_COUNT,EXCHANGE_RATE,NETWORK_CHARGE_AMOUNT,NETWORK_FEE_CHARGE,COMMISSION,CR_TO_MERCHANT,DR_AMOUNT,CR_AMOUNT,BALANCE,MERCHANT_RETURN_AMOUNT,PROCESS_DATE,USER_NAME,USER_IP) VALUES ('" + drValIns["FIN_ID"] + "','" + drValIns["ENTITY_ID"] + "','" + Network.Trim() + "',CONVERT(DATE,'" + ToDate.Trim() + "',103),'" + Settle_Date.Trim() + "','" + drValIns["DEVICE_TYPE"] + "','" + drValIns["POS_TXN_FLAG"] + "','" + drValIns["POS_TXN_FLAG_DESC"] + "','" + drValIns["MERCHANT_ID"] + "','" + drValIns["MERCHANT_NAME"] + "','" + drValIns["MERCHANT_BRANCH"] + "','" + drValIns["MERCHANT_ACCOUNT"] + "','','" + USD_BIRR_Conversion_Rate.ToString().Trim() + "','','','','','" + Dr_Amount.ToString().Trim() + "','" + Cr_Amount.ToString().Trim() + "','" + Temp_Balance_Amount.ToString().Trim() + "','','" + Curr_Date.Trim() + "','" + Session["UserName"].ToString().Trim() + "','" + addr[0].ToString().Trim() + "')";
        //                    db.SqlCmd.CommandText = Query.Trim();
        //                    Count = db.SqlCmd.ExecuteNonQuery();
        //                    db.SqlCommmandDispose();
        //                }
        //            }
        //        }
        //        db.SqlDSClose();
        //        db.SqlCommmandDispose();

        //        // ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Process completed for '" + Network.Trim() + "'..!');", true);

        //        Credit_Debit_Amount = 0;
        //        Comm_POS_Reim_Fee = 0;

        //        string WhereQuery = string.Empty;
        //        string Groupby = string.Empty;
        //        string Formquery = string.Empty;

        //        Query = "SELECT FIN_ID,ENTITY_ID,DEVICE_TYPE,POS_TXN_FLAG,MERCHANT_ID,MERCHANT_NAME,POS_TXN_FLAG_DESC,NETWORK_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,TXN_COUNT,SUM(CAST(DR_AMOUNT AS float)) AS DR_AMOUNT ,SUM(CAST(CR_AMOUNT AS float)) AS CR_AMOUNT,DR_CURRENCY,CR_CURRENCY FROM RECON_MERCHANT_SUMMARY_VIEW WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND POS_TXN_FLAG = '0' AND NETWORK_NAME = '" + Network.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND DEVICE_TYPE='" + SettleProcess.Trim() + "' GROUP BY FIN_ID,ENTITY_ID,POS_TXN_FLAG,MERCHANT_NAME,POS_TXN_FLAG_DESC,NETWORK_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,TXN_COUNT,DR_CURRENCY,CR_CURRENCY,MERCHANT_ID,DEVICE_TYPE ORDER BY MERCHANT_NAME";
        //        db.SqlFillDataSet(Query.Trim());
        //        db.SqlDS.Tables[0].TableName = "DS";
        //        if (db.SqlDS.Tables["DS"].Rows.Count > 0)
        //        {
        //            Query = "SELECT FIN_ID,ENTITY_ID,DEVICE_TYPE,POS_TXN_FLAG,MERCHANT_ID,MERCHANT_NAME,POS_TXN_FLAG_DESC,NETWORK_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,TXN_COUNT,SUM(CAST(DR_AMOUNT AS float)) AS DR_AMOUNT ,SUM(CAST(CR_AMOUNT AS float)) AS CR_AMOUNT,DR_CURRENCY,CR_CURRENCY FROM RECON_MERCHANT_SUMMARY_VIEW WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND POS_TXN_FLAG = '0' AND NETWORK_NAME = '" + Network.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND DEVICE_TYPE='" + SettleProcess.Trim() + "'";
        //            WhereQuery = " AND MERCHANT_NAME LIKE 'COMM - POS - REIMBURSEMENT FEE'";
        //            Groupby = " GROUP BY FIN_ID,ENTITY_ID,POS_TXN_FLAG,MERCHANT_NAME,POS_TXN_FLAG_DESC,NETWORK_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,TXN_COUNT,DR_CURRENCY,CR_CURRENCY,MERCHANT_ID,DEVICE_TYPE ORDER BY MERCHANT_NAME";

        //            Formquery = Query.Trim() + WhereQuery.Trim() + Groupby.Trim();
        //            db.SqlFillDataSet(Formquery.Trim());
        //            db.SqlDS.Tables[0].TableName = "ds1";
        //            if (db.SqlDS.Tables["ds1"].Rows.Count > 0)
        //            {
        //                foreach (DataRow drChkVal1 in db.SqlDS.Tables["ds1"].Rows)
        //                {
        //                    if (Convert.ToDouble(drChkVal1["DR_AMOUNT"]) > 0)
        //                    {
        //                        Comm_POS_Reim_Fee = Convert.ToDouble(drChkVal1["DR_CURRENCY"] == "840" ? (Convert.ToDouble(drChkVal1["DR_AMOUNT"]) * USD_BIRR_Conversion_Rate) : (Convert.ToDouble(drChkVal1["DR_AMOUNT"])));
        //                        Comm_POS_Reim_Fee = Math.Round(Comm_POS_Reim_Fee, 2);
        //                    }
        //                    if (Convert.ToDouble(drChkVal1["CR_AMOUNT"]) > 0)
        //                    {
        //                        Comm_POS_Reim_Fee = Convert.ToDouble(drChkVal1["CR_CURRENCY"] == "840" ? (Convert.ToDouble(drChkVal1["CR_AMOUNT"]) * USD_BIRR_Conversion_Rate) : (Convert.ToDouble(drChkVal1["CR_AMOUNT"])));
        //                    }
        //                    if (Credit_Debit_Amount > 0)
        //                    {
        //                        Comm_POS_Reim_Fee = Convert.ToDouble((Comm_POS_Reim_Fee > Credit_Debit_Amount) ? (Convert.ToDouble(Comm_POS_Reim_Fee - Credit_Debit_Amount)) : (Convert.ToDouble(Credit_Debit_Amount - Comm_POS_Reim_Fee)));
        //                    }
        //                }
        //            }
        //            db.SqlDSClose();

        //            Formquery = string.Empty;
        //            WhereQuery = " AND MERCHANT_NAME LIKE 'POS REIMBURSEMENT CHARGES'";
        //            Credit_Debit_Amount = 0;
        //            POS_Reim_Charges = 0;
        //            Formquery = Query.Trim() + WhereQuery.Trim() + Groupby.Trim();
        //            db.SqlFillDataSet(Formquery.Trim());
        //            db.SqlDS.Tables[0].TableName = "ds2";
        //            if (db.SqlDS.Tables["ds2"].Rows.Count > 0)
        //            {
        //                foreach (DataRow drChkVal2 in db.SqlDS.Tables["ds2"].Rows)
        //                {
        //                    if (Convert.ToDouble(drChkVal2["CR_AMOUNT"]) > 0)
        //                    {
        //                        POS_Reim_Charges = Convert.ToDouble(drChkVal2["CR_CURRENCY"] == "840" ? (Convert.ToDouble(drChkVal2["CR_AMOUNT"]) * USD_BIRR_Conversion_Rate) : (Convert.ToDouble(drChkVal2["CR_AMOUNT"])));
        //                        POS_Reim_Charges = Math.Round(POS_Reim_Charges, 2);
        //                    }
        //                    if (Convert.ToDouble(drChkVal2["DR_AMOUNT"]) > 0)
        //                    {
        //                        Credit_Debit_Amount = Convert.ToDouble(drChkVal2["DR_CURRENCY"] == "840" ? (Convert.ToDouble(drChkVal2["DR_AMOUNT"]) * USD_BIRR_Conversion_Rate) : (Convert.ToDouble(drChkVal2["DR_AMOUNT"])));
        //                    }
        //                    if (Credit_Debit_Amount > 0)
        //                    {
        //                        POS_Reim_Charges = Convert.ToDouble((POS_Reim_Charges > Credit_Debit_Amount) ? (Convert.ToDouble(POS_Reim_Charges - Credit_Debit_Amount)) : (Convert.ToDouble(Credit_Debit_Amount - POS_Reim_Charges)));
        //                    }
        //                }
        //            }
        //            db.SqlDSClose();

        //            Formquery = string.Empty;
        //            WhereQuery = " AND MERCHANT_NAME LIKE '" + Network.Trim().ToUpper().Trim() + " CHARGES POS'";
        //            Credit_Debit_Amount = 0;
        //            Network_Charges_POS = 0;
        //            Formquery = Query.Trim() + WhereQuery.Trim() + Groupby.Trim();
        //            db.SqlFillDataSet(Formquery.Trim());
        //            db.SqlDS.Tables[0].TableName = "ds3";
        //            if (db.SqlDS.Tables["ds3"].Rows.Count > 0)
        //            {
        //                foreach (DataRow drChkVal3 in db.SqlDS.Tables["ds3"].Rows)
        //                {
        //                    if (Convert.ToDouble(drChkVal3["CR_AMOUNT"]) > 0)
        //                    {
        //                        Network_Charges_POS = Convert.ToDouble(drChkVal3["CR_CURRENCY"] == "840" ? (Convert.ToDouble(drChkVal3["CR_AMOUNT"]) * USD_BIRR_Conversion_Rate) : (Convert.ToDouble(drChkVal3["CR_AMOUNT"])));
        //                        Network_Charges_POS = Math.Round(Network_Charges_POS, 2);
        //                    }
        //                    if (Convert.ToDouble(drChkVal3["DR_AMOUNT"]) > 0)
        //                    {
        //                        Credit_Debit_Amount = Convert.ToDouble(drChkVal3["DR_CURRENCY"] == "840" ? (Convert.ToDouble(drChkVal3["DR_AMOUNT"]) * USD_BIRR_Conversion_Rate) : (Convert.ToDouble(drChkVal3["DR_AMOUNT"])));
        //                    }
        //                    if (Credit_Debit_Amount > 0)
        //                    {
        //                        Network_Charges_POS = Convert.ToDouble((Network_Charges_POS > Credit_Debit_Amount) ? (Convert.ToDouble(Network_Charges_POS - Credit_Debit_Amount)) : (Convert.ToDouble(Credit_Debit_Amount - Network_Charges_POS)));
        //                    }
        //                }
        //            }
        //            db.SqlDSClose();

        //            Formquery = string.Empty;
        //            WhereQuery = " AND MERCHANT_NAME LIKE 'S/D MISC. " + Network.Trim().ToUpper().Trim() + " CHARGES ATM'";
        //            Credit_Debit_Amount = 0;
        //            ATM_Misc_Charges = 0;
        //            Formquery = Query.Trim() + WhereQuery.Trim() + Groupby.Trim();
        //            db.SqlFillDataSet(Formquery.Trim());
        //            db.SqlDS.Tables[0].TableName = "ds4";
        //            if (db.SqlDS.Tables["ds4"].Rows.Count > 0)
        //            {
        //                foreach (DataRow drChkVal4 in db.SqlDS.Tables["ds4"].Rows)
        //                {
        //                    if (Convert.ToDouble(drChkVal4["CR_AMOUNT"]) > 0)
        //                    {
        //                        ATM_Misc_Charges = Convert.ToDouble(drChkVal4["CR_CURRENCY"] == "840" ? (Convert.ToDouble(drChkVal4["CR_AMOUNT"]) * USD_BIRR_Conversion_Rate) : (Convert.ToDouble(drChkVal4["CR_AMOUNT"])));
        //                        ATM_Misc_Charges = Math.Round(ATM_Misc_Charges, 2);
        //                    }
        //                    if (Convert.ToDouble(drChkVal4["DR_AMOUNT"]) > 0)
        //                    {
        //                        Credit_Debit_Amount = Convert.ToDouble(drChkVal4["DR_CURRENCY"] == "840" ? (Convert.ToDouble(drChkVal4["DR_AMOUNT"]) * USD_BIRR_Conversion_Rate) : (Convert.ToDouble(drChkVal4["DR_AMOUNT"])));
        //                    }
        //                    if (Credit_Debit_Amount > 0)
        //                    {
        //                        ATM_Misc_Charges = Convert.ToDouble((ATM_Misc_Charges > Credit_Debit_Amount) ? (Convert.ToDouble(ATM_Misc_Charges - Credit_Debit_Amount)) : (Convert.ToDouble(Credit_Debit_Amount - ATM_Misc_Charges)));
        //                    }
        //                }
        //            }
        //            db.SqlDSClose();

        //            Formquery = string.Empty;
        //            WhereQuery = " AND MERCHANT_NAME LIKE 'S/C MISC. COMM - ATM - REIMBURSEMENT'";
        //            Credit_Debit_Amount = 0;
        //            ATM_Misc_Comm_Reim = 0;
        //            Formquery = Query.Trim() + WhereQuery.Trim() + Groupby.Trim();
        //            db.SqlFillDataSet(Formquery.Trim());
        //            db.SqlDS.Tables[0].TableName = "ds5";
        //            if (db.SqlDS.Tables["ds5"].Rows.Count > 0)
        //            {
        //                foreach (DataRow drChkVal5 in db.SqlDS.Tables["ds5"].Rows)
        //                {
        //                    if (Convert.ToDouble(drChkVal5["DR_AMOUNT"]) > 0)
        //                    {
        //                        ATM_Misc_Comm_Reim = Convert.ToDouble(drChkVal5["DR_CURRENCY"] == "840" ? (Convert.ToDouble(drChkVal5["DR_AMOUNT"]) * USD_BIRR_Conversion_Rate) : (Convert.ToDouble(drChkVal5["DR_AMOUNT"])));
        //                        ATM_Misc_Comm_Reim = Math.Round(ATM_Misc_Comm_Reim, 2);
        //                    }
        //                    if (Convert.ToDouble(drChkVal5["CR_AMOUNT"]) > 0)
        //                    {
        //                        Credit_Debit_Amount = Convert.ToDouble(drChkVal5["CR_CURRENCY"] == "840" ? (Convert.ToDouble(drChkVal5["CR_AMOUNT"]) * USD_BIRR_Conversion_Rate) : (Convert.ToDouble(drChkVal5["CR_AMOUNT"])));
        //                    }
        //                    if (Credit_Debit_Amount > 0)
        //                    {
        //                        ATM_Misc_Comm_Reim = Convert.ToDouble((ATM_Misc_Comm_Reim > Credit_Debit_Amount) ? (Convert.ToDouble(ATM_Misc_Comm_Reim - Credit_Debit_Amount)) : (Convert.ToDouble(Credit_Debit_Amount - ATM_Misc_Comm_Reim)));
        //                    }
        //                }
        //            }

        //            Formquery = string.Empty;
        //            WhereQuery = " AND MERCHANT_NAME LIKE 'S/C MISC. ATM'";
        //            Credit_Debit_Amount = 0;
        //            ATM_Misc = 0;
        //            Formquery = Query.Trim() + WhereQuery.Trim() + Groupby.Trim();
        //            db.SqlFillDataSet(Formquery.Trim());
        //            db.SqlDS.Tables[0].TableName = "ds6";
        //            if (db.SqlDS.Tables["ds6"].Rows.Count > 0)
        //            {
        //                foreach (DataRow drChkVal6 in db.SqlDS.Tables["ds6"].Rows)
        //                {
        //                    if (Convert.ToDouble(drChkVal6["DR_AMOUNT"]) > 0)
        //                    {
        //                        ATM_Misc = Convert.ToDouble(drChkVal6["DR_CURRENCY"] == "840" ? (Convert.ToDouble(drChkVal6["DR_AMOUNT"]) * USD_BIRR_Conversion_Rate) : (Convert.ToDouble(drChkVal6["DR_AMOUNT"])));
        //                        ATM_Misc = Math.Round(ATM_Misc, 2);
        //                    }
        //                    if (Convert.ToDouble(drChkVal6["CR_AMOUNT"]) > 0)
        //                    {
        //                        Credit_Debit_Amount = Convert.ToDouble(drChkVal6["CR_CURRENCY"] == "840" ? (Convert.ToDouble(drChkVal6["CR_AMOUNT"]) * USD_BIRR_Conversion_Rate) : (Convert.ToDouble(drChkVal6["CR_AMOUNT"])));
        //                    }
        //                    if (Credit_Debit_Amount > 0)
        //                    {
        //                        ATM_Misc = Convert.ToDouble((ATM_Misc > Credit_Debit_Amount) ? (Convert.ToDouble(ATM_Misc - Credit_Debit_Amount)) : (Convert.ToDouble(Credit_Debit_Amount - ATM_Misc)));
        //                    }
        //                }
        //            }
        //            db.SqlDSClose();
        //        }
        //        db.SqlDSClose();
        //        db.SqlCommmandDispose();

        //        Encashment_Balance_Amount = Temp_Balance_Amount;
        //        Encashment_Total_TXN_Amount = 0;

        //        //SETTLEMENT PROCESS--ENCASHMENT AND PURCHASE MERCHANTS
        //        if (Network.Trim().ToUpper() != "DASHEN BANK")
        //        {
        //            SqlDataReader drChk;

        //            Query = "SELECT SUM(CAST(DR_AMOUNT AS float)) AS DR_AMOUNT FROM RECON_MERCHANT_SUMMARY_VIEW WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME='" + Network.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND POS_TXN_FLAG='1' AND DR_CURRENCY = '840' AND DEVICE_TYPE='" + SettleProcess.Trim() + "'";
        //            db.SqlCmd.CommandText = Query;
        //            drChk = db.SqlCmd.ExecuteReader();
        //            if (drChk.Read())
        //            {
        //                if ((drChk["DR_AMOUNT"].ToString() != "") && (drChk["DR_AMOUNT"].ToString() != "NULL"))
        //                {
        //                    Encashment_Total_TXN_Amount = Convert.ToDouble(drChk["DR_AMOUNT"]) * USD_BIRR_Conversion_Rate;
        //                }
        //            }
        //            drChk.Dispose();
        //            drChk.Close();

        //            Query = "SELECT SUM(CAST(DR_AMOUNT AS float)) AS DR_AMOUNT FROM RECON_MERCHANT_SUMMARY_VIEW WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME='" + Network.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND POS_TXN_FLAG='1' AND DR_CURRENCY = '230' AND DEVICE_TYPE='" + SettleProcess.Trim() + "'";
        //            db.SqlCmd.CommandText = Query;
        //            drChk = db.SqlCmd.ExecuteReader();
        //            if (drChk.Read())
        //            {
        //                if ((drChk["DR_AMOUNT"].ToString() != "") && (drChk["DR_AMOUNT"].ToString() != "NULL"))
        //                {
        //                    Encashment_Total_TXN_Amount = Encashment_Total_TXN_Amount + Convert.ToDouble(drChk["DR_AMOUNT"]);
        //                }
        //            }
        //            drChk.Dispose();
        //            drChk.Close();

        //            Query = "SELECT SUM(CAST(DR_AMOUNT AS float)) AS DR_AMOUNT FROM RECON_MERCHANT_SUMMARY_VIEW WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME='" + Network.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND POS_TXN_FLAG='2' AND DR_CURRENCY = '840' AND DEVICE_TYPE='" + SettleProcess.Trim() + "'";
        //            db.SqlCmd.CommandText = Query;
        //            drChk = db.SqlCmd.ExecuteReader();
        //            if (drChk.Read())
        //            {
        //                if ((drChk["DR_AMOUNT"].ToString() != "") && (drChk["DR_AMOUNT"].ToString() != "NULL"))
        //                {
        //                    PURCHASE_Total_Amount = Convert.ToDouble(drChk["DR_AMOUNT"]) * USD_BIRR_Conversion_Rate;
        //                    PURCHASE_Total_Amount = Math.Round(PURCHASE_Total_Amount, 2);
        //                }
        //            }
        //            drChk.Dispose();
        //            drChk.Close();

        //            Query = "SELECT SUM(CAST(DR_AMOUNT AS float)) AS DR_AMOUNT FROM RECON_MERCHANT_SUMMARY_VIEW WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME='" + Network.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND POS_TXN_FLAG='2' AND DR_CURRENCY = '230' AND DEVICE_TYPE='" + SettleProcess.Trim() + "'";
        //            db.SqlCmd.CommandText = Query;
        //            drChk = db.SqlCmd.ExecuteReader();
        //            if (drChk.Read())
        //            {
        //                if ((drChk["DR_AMOUNT"].ToString() != "") && (drChk["DR_AMOUNT"].ToString() != "NULL"))
        //                {
        //                    PURCHASE_Total_Amount = PURCHASE_Total_Amount + Convert.ToDouble(drChk["DR_AMOUNT"]);
        //                    PURCHASE_Total_Amount = Math.Round(PURCHASE_Total_Amount, 2);
        //                }
        //            }
        //            drChk.Dispose();
        //            drChk.Close();

        //            Query = "SELECT FIN_ID,ENTITY_ID,POS_TXN_FLAG,DEVICE_TYPE,MERCHANT_ID,MERCHANT_NAME,POS_TXN_FLAG_DESC,NETWORK_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,SUM(CAST(TXN_COUNT AS INT)) AS TXN_COUNT,SUM(CAST(DR_AMOUNT AS float)) AS DR_AMOUNT ,SUM(CAST(CR_AMOUNT AS float)) AS CR_AMOUNT,DR_CURRENCY FROM RECON_MERCHANT_SUMMARY_VIEW WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND POS_TXN_FLAG = '1' AND NETWORK_NAME = '" + Network.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND DEVICE_TYPE='" + SettleProcess.Trim() + "' GROUP BY FIN_ID,ENTITY_ID,POS_TXN_FLAG,MERCHANT_NAME,POS_TXN_FLAG_DESC,NETWORK_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,DR_CURRENCY,MERCHANT_ID,DEVICE_TYPE ORDER BY MERCHANT_NAME";
        //            db.SqlFillDataSet(Query.Trim());
        //            db.SqlDS.Tables[0].TableName = "InsertFeeValues";
        //            if (db.SqlDS.Tables["InsertFeeValues"].Rows.Count > 0)
        //            {
        //                foreach (DataRow drChkInsFee in db.SqlDS.Tables["InsertFeeValues"].Rows)
        //                {
        //                    Temp_Txn_Amount = Convert.ToDouble(drChkInsFee["DR_CURRENCY"] == "840" ? (Convert.ToDouble(drChkInsFee["DR_AMOUNT"]) * USD_BIRR_Conversion_Rate) : (Convert.ToDouble(drChkInsFee["DR_AMOUNT"])));

        //                    if (Network_Charges_POS > 0)
        //                    {
        //                        Network_Charges = (Temp_Txn_Amount / (Encashment_Total_TXN_Amount + PURCHASE_TEMP_AMOUNT)) * Network_Charges_POS;
        //                        Network_Charges = Math.Round(Network_Charges, 2);
        //                    }

        //                    if (Comm_POS_Reim_Fee > 0)
        //                    {
        //                        Fee_Charges = (Temp_Txn_Amount / Encashment_Total_TXN_Amount) * Comm_POS_Reim_Fee;
        //                        Fee_Charges = Math.Round(Fee_Charges, 2);
        //                    }

        //                    Temp_Balance_Amount = Temp_Balance_Amount - Temp_Txn_Amount;
        //                    Temp_Balance_Amount = Math.Round(Temp_Balance_Amount, 2);
        //                    Query = "INSERT INTO RECON_MERCHANT_SUMMARY(FIN_ID,ENTITY_ID,NETWORK_NAME,TRANSACTION_DATE,SETTLEMNT_DATE,DEVICE_TYPE,POS_TXN_FLAG,POS_TXN_FLAG_DESC,MERCHANT_ID,MERCHANT_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,TXN_COUNT,EXCHANGE_RATE,NETWORK_CHARGE_AMOUNT,NETWORK_FEE_CHARGE,COMMISSION,CR_TO_MERCHANT,DR_AMOUNT,CR_AMOUNT,BALANCE,MERCHANT_RETURN_AMOUNT,PROCESS_DATE,USER_NAME,USER_IP) VALUES ('" + drChkInsFee["FIN_ID"] + "','" + drChkInsFee["ENTITY_ID"] + "','" + Network.Trim() + "',CONVERT(DATE,'" + ToDate.Trim() + "',103),'" + Settle_Date.Trim() + "','" + drChkInsFee["DEVICE_TYPE"] + "','" + drChkInsFee["POS_TXN_FLAG"] + "','" + drChkInsFee["POS_TXN_FLAG_DESC"] + "','" + drChkInsFee["MERCHANT_ID"] + "','" + drChkInsFee["MERCHANT_NAME"] + "','" + drChkInsFee["MERCHANT_BRANCH"] + "','" + drChkInsFee["MERCHANT_ACCOUNT"] + "','" + drChkInsFee["TXN_COUNT"] + "','" + USD_BIRR_Conversion_Rate.ToString().Trim() + "','" + Network_Charges.ToString().Trim() + "','" + Fee_Charges.ToString().Trim() + "','','" + Temp_Txn_Amount.ToString().Trim() + "','" + Temp_Txn_Amount.ToString().Trim() + "','0','" + Temp_Balance_Amount.ToString().Trim() + "','','" + Curr_Date.Trim() + "','" + Session["UserName"].ToString().Trim() + "','" + addr[0].ToString().Trim() + "')";
        //                    db.SqlCmd.CommandText = Query.Trim();
        //                    Count = db.SqlCmd.ExecuteNonQuery();
        //                    db.SqlCommmandDispose();
        //                }
        //            }
        //            db.SqlDSClose();
        //            db.SqlCommmandDispose();
        //        }
        //        //SETTLEMENT PROCESS COMPLETED--ENCASHMENT AND PURCHASE MERCHANTS

        //        PURCHASE_Balance_Amount = Temp_Balance_Amount;

        //        SqlDataReader drChkDR;
        //        Query = "SELECT SUM(CAST(DR_AMOUNT AS float)) AS DR_AMOUNT FROM RECON_MERCHANT_SUMMARY_VIEW WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME='" + Network.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND POS_TXN_FLAG='2' AND DR_CURRENCY = '840' AND DEVICE_TYPE='" + SettleProcess.Trim() + "'";
        //        db.SqlCmd.CommandText = Query;
        //        drChkDR = db.SqlCmd.ExecuteReader();
        //        if (drChkDR.Read())
        //        {
        //            if ((drChkDR["DR_AMOUNT"].ToString() != "") && (drChkDR["DR_AMOUNT"].ToString() != "NULL"))
        //            {
        //                PURCHASE_Total_Amount = Convert.ToDouble(drChkDR["DR_AMOUNT"]) * USD_BIRR_Conversion_Rate;
        //                PURCHASE_Total_Amount = Math.Round(PURCHASE_Total_Amount, 2);
        //            }
        //        }
        //        drChkDR.Dispose();
        //        drChkDR.Close();

        //        Query = "SELECT SUM(CAST(DR_AMOUNT AS float)) AS DR_AMOUNT FROM RECON_MERCHANT_SUMMARY_VIEW WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME='" + Network.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND POS_TXN_FLAG='2' AND DR_CURRENCY = '230' AND DEVICE_TYPE='" + SettleProcess.Trim() + "'";
        //        db.SqlCmd.CommandText = Query;
        //        drChkDR = db.SqlCmd.ExecuteReader();
        //        if (drChkDR.Read())
        //        {
        //            if ((drChkDR["DR_AMOUNT"].ToString() != "") && (drChkDR["DR_AMOUNT"].ToString() != "NULL"))
        //            {
        //                PURCHASE_Total_Amount = PURCHASE_Total_Amount + Convert.ToDouble(drChkDR["DR_AMOUNT"]);
        //                PURCHASE_Total_Amount = Math.Round(PURCHASE_Total_Amount, 2);
        //            }
        //        }
        //        drChkDR.Dispose();
        //        drChkDR.Close();

        //        Temp_MER_ID = string.Empty;
        //        Merchant_Return_ID = string.Empty;
        //        Merchant_Return_Amount = string.Empty;
        //        Merchant_Return_Total_Amount = 0;

        //        Query = "SELECT FIN_ID,ENTITY_ID,DEVICE_TYPE,POS_TXN_FLAG,MERCHANT_ID,MERCHANT_NAME,POS_TXN_FLAG_DESC,NETWORK_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,SUM(CAST(DR_AMOUNT AS float)) AS DR_AMOUNT ,SUM(CAST(CR_AMOUNT AS float)) AS CR_AMOUNT,DR_CURRENCY,CR_CURRENCY FROM RECON_MERCHANT_SUMMARY_VIEW WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND POS_TXN_FLAG = '3' AND NETWORK_NAME = '" + Network.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND DEVICE_TYPE='" + SettleProcess.Trim() + "' GROUP BY FIN_ID,ENTITY_ID,POS_TXN_FLAG,MERCHANT_NAME,POS_TXN_FLAG_DESC,NETWORK_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,DR_CURRENCY,CR_CURRENCY,MERCHANT_ID,DEVICE_TYPE ORDER BY MERCHANT_ID";
        //        db.SqlFillDataSet(Query.Trim());
        //        db.SqlDS.Tables[0].TableName = "InsertPurValues";
        //        if (db.SqlDS.Tables["InsertPurValues"].Rows.Count > 0)
        //        {
        //            foreach (DataRow drChkInsFee in db.SqlDS.Tables["InsertPurValues"].Rows)
        //            {
        //                Merchant_Return_ID = drChkInsFee["MERCHANT_ID"].ToString() + "^" + Merchant_Return_ID;
        //                Merchant_Return_Amount = (drChkInsFee["DR_CURRENCY"].ToString() == "840") ? (Convert.ToDouble(drChkInsFee["CR_AMOUNT"]) * USD_BIRR_Conversion_Rate).ToString().Trim() : (drChkInsFee["CR_AMOUNT"].ToString().Trim());
        //                Merchant_Return_Total_Amount = Merchant_Return_Total_Amount + Convert.ToDouble(((drChkInsFee["DR_CURRENCY"] == "840") ? (Convert.ToDouble(drChkInsFee["CR_AMOUNT"]) * USD_BIRR_Conversion_Rate) : (Convert.ToDouble(drChkInsFee["CR_AMOUNT"]))));
        //                Temp_MER_ID = drChkInsFee["MERCHANT_ID"].ToString().Trim();
        //            }
        //        }
        //        db.SqlDSClose();
        //        db.SqlCommmandDispose();

        //        PURCHASE_Total_Amount = Convert.ToDouble(PURCHASE_Total_Amount);
        //        PURCHASE_TEMP_AMOUNT = PURCHASE_Total_Amount;

        //        Query = "SELECT FIN_ID,ENTITY_ID,DEVICE_TYPE,POS_TXN_FLAG,MERCHANT_ID,MERCHANT_NAME,POS_TXN_FLAG_DESC,NETWORK_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,SUM(CAST(TXN_COUNT AS INT)) AS TXN_COUNT,SUM(CAST(DR_AMOUNT AS float)) AS DR_AMOUNT ,SUM(CAST(CR_AMOUNT AS float)) AS CR_AMOUNT,DR_CURRENCY,MERCHANT_COMMISSION FROM RECON_MERCHANT_SUMMARY_VIEW WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND POS_TXN_FLAG = '2' AND NETWORK_NAME = '" + Network.Trim() + "' AND TRANSACTION_DATE BETWEEN CONVERT(DATE,'" + FromDate.Trim() + "',103) AND CONVERT(DATE,'" + ToDate.Trim() + "',103) AND DEVICE_TYPE='" + SettleProcess.Trim() + "' GROUP BY FIN_ID,ENTITY_ID,POS_TXN_FLAG,MERCHANT_NAME,POS_TXN_FLAG_DESC,NETWORK_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,DR_CURRENCY,MERCHANT_COMMISSION,MERCHANT_ID,DEVICE_TYPE ORDER BY MERCHANT_NAME";
        //        db.SqlFillDataSet(Query.Trim());
        //        db.SqlDS.Tables[0].TableName = "InsertCommValues";
        //        if (db.SqlDS.Tables["InsertCommValues"].Rows.Count > 0)
        //        {
        //            foreach (DataRow drChkComm in db.SqlDS.Tables["InsertCommValues"].Rows)
        //            {
        //                MerRETURN_Amount = 0;
        //                Commission_Amount = 0;
        //                if (drChkComm["DR_CURRENCY"].ToString().Trim() == "840")
        //                {
        //                    if ((Merchant_Return_ID != "") && (Merchant_Return_ID.Contains(drChkComm["MERCHANT_ID"].ToString().Trim())))
        //                    {
        //                        MerRETURN_Amount = GetMerchantReturnAmount(drChkComm["MERCHANT_ID"].ToString().Trim(), Merchant_Return_ID.ToString().Trim(), Merchant_Return_Amount.ToString().Trim());
        //                        Temp_Txn_Amount = Convert.ToDouble(drChkComm["DR_AMOUNT"]);
        //                        Temp_Txn_Amount = Temp_Txn_Amount * USD_BIRR_Conversion_Rate;
        //                        Temp_Txn_Amount = Math.Round(Temp_Txn_Amount, 2);
        //                        if (Convert.ToDouble(drChkComm["MERCHANT_COMMISSION"]) > 0)
        //                        {
        //                            Commission_Amount = (Temp_Txn_Amount * Convert.ToDouble(drChkComm["MERCHANT_COMMISSION"])) / 100;
        //                            Commission_Amount = Math.Round(Commission_Amount, 2);
        //                        }
        //                    }
        //                    else
        //                    {
        //                        Temp_Txn_Amount = Convert.ToDouble(drChkComm["DR_AMOUNT"]) * USD_BIRR_Conversion_Rate;
        //                        Temp_Txn_Amount = Math.Round(Temp_Txn_Amount, 2);
        //                        if (Convert.ToDouble(drChkComm["MERCHANT_COMMISSION"]) > 0)
        //                        {
        //                            Commission_Amount = (Temp_Txn_Amount * Convert.ToDouble(drChkComm["MERCHANT_COMMISSION"])) / 100;
        //                            Commission_Amount = Math.Round(Commission_Amount, 2);
        //                        }
        //                    }
        //                }
        //                else
        //                {
        //                    if ((Merchant_Return_ID != "") && (Merchant_Return_ID.Contains(drChkComm["MERCHANT_ID"].ToString().Trim())))
        //                    {
        //                        MerRETURN_Amount = GetMerchantReturnAmount(drChkComm["MERCHANT_ID"].ToString().Trim(), Merchant_Return_ID.ToString().Trim(), Merchant_Return_Amount.ToString().Trim());
        //                        Temp_Txn_Amount = Convert.ToDouble(drChkComm["DR_AMOUNT"]);
        //                        if (Convert.ToDouble(drChkComm["MERCHANT_COMMISSION"]) > 0)
        //                        {
        //                            Commission_Amount = (Temp_Txn_Amount * Convert.ToDouble(drChkComm["MERCHANT_COMMISSION"])) / 100;
        //                            Commission_Amount = Math.Round(Commission_Amount, 2);
        //                        }
        //                    }
        //                    else
        //                    {
        //                        Temp_Txn_Amount = Convert.ToDouble(drChkComm["DR_AMOUNT"]);
        //                        if (Convert.ToDouble(drChkComm["MERCHANT_COMMISSION"]) > 0)
        //                        {
        //                            if (Temp_Txn_Amount > 1)
        //                            {
        //                                Commission_Amount = (Temp_Txn_Amount * Convert.ToDouble(drChkComm["MERCHANT_COMMISSION"])) / 100;
        //                                Commission_Amount = Math.Round(Commission_Amount, 2);
        //                            }
        //                            else
        //                            {
        //                                Commission_Amount = Convert.ToDouble(Convert.ToInt64((Temp_Txn_Amount * Convert.ToDouble(drChkComm["MERCHANT_COMMISSION"])) / 100));
        //                                Commission_Amount = Math.Round(Commission_Amount, 2);
        //                            }
        //                        }
        //                    }
        //                }

        //                if (Network_Charges_POS > 0)
        //                {
        //                    if ((Temp_Txn_Amount.ToString().Length > 1) && (Temp_Txn_Amount >= 10))
        //                    {
        //                        Network_Charges = (Temp_Txn_Amount * Network_Charges_POS) / (PURCHASE_TEMP_AMOUNT + Encashment_Total_TXN_Amount);
        //                        Network_Charges = Math.Round(Network_Charges, 2);
        //                    }
        //                    else
        //                    {
        //                        Network_Charges = Convert.ToDouble(Convert.ToInt64((Temp_Txn_Amount * Network_Charges_POS) / (PURCHASE_TEMP_AMOUNT + Encashment_Total_TXN_Amount)));
        //                    }
        //                }

        //                if (POS_Reim_Charges > 0)
        //                {
        //                    if ((Temp_Txn_Amount.ToString().Length > 1) && (Temp_Txn_Amount >= 10))
        //                    {
        //                        Fee_Charges = (Temp_Txn_Amount / PURCHASE_TEMP_AMOUNT) * (POS_Reim_Charges);
        //                        Fee_Charges = Math.Round(Fee_Charges, 2);
        //                    }
        //                    else
        //                    {
        //                        Fee_Charges = Convert.ToDouble(Convert.ToInt64((Temp_Txn_Amount / PURCHASE_TEMP_AMOUNT) * (POS_Reim_Charges)));
        //                    }
        //                }

        //                if ((Temp_Txn_Amount.ToString().Length > 1) && (Temp_Txn_Amount >= 10))
        //                {
        //                    CR_MerAccount = (Temp_Txn_Amount - Commission_Amount);
        //                    CR_MerAccount = Math.Round(CR_MerAccount, 2);
        //                }
        //                else
        //                {
        //                    CR_MerAccount = (Temp_Txn_Amount - Commission_Amount);
        //                    CR_MerAccount = Math.Round(CR_MerAccount, 2);
        //                }

        //                if (Temp_Balance_Amount == Temp_Txn_Amount)
        //                {
        //                    Temp_Balance_Amount = Temp_Balance_Amount - Temp_Txn_Amount;
        //                }
        //                else
        //                {
        //                    Temp_Balance_Amount = Temp_Balance_Amount - Temp_Txn_Amount;
        //                    Temp_Balance_Amount = Math.Round(Temp_Balance_Amount, 2);
        //                }

        //                Query = "INSERT INTO RECON_MERCHANT_SUMMARY(FIN_ID,ENTITY_ID,NETWORK_NAME,TRANSACTION_DATE,SETTLEMNT_DATE,DEVICE_TYPE,POS_TXN_FLAG,POS_TXN_FLAG_DESC,MERCHANT_ID,MERCHANT_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,TXN_COUNT,EXCHANGE_RATE,NETWORK_CHARGE_AMOUNT,NETWORK_FEE_CHARGE,COMMISSION,CR_TO_MERCHANT,DR_AMOUNT,CR_AMOUNT,BALANCE,MERCHANT_RETURN_AMOUNT,PROCESS_DATE,USER_NAME,USER_IP) VALUES ('" + drChkComm["FIN_ID"] + "','" + drChkComm["ENTITY_ID"] + "','" + Network.Trim() + "',CONVERT(DATE,'" + ToDate.Trim() + "',103),'" + Settle_Date.Trim() + "','" + drChkComm["DEVICE_TYPE"] + "','" + drChkComm["POS_TXN_FLAG"] + "','" + drChkComm["POS_TXN_FLAG_DESC"] + "','" + drChkComm["MERCHANT_ID"] + "','" + drChkComm["MERCHANT_NAME"] + "','" + drChkComm["MERCHANT_BRANCH"] + "','" + drChkComm["MERCHANT_ACCOUNT"] + "','" + drChkComm["TXN_COUNT"] + "','" + USD_BIRR_Conversion_Rate.ToString().Trim() + "','" + Network_Charges.ToString().Trim() + "','" + Fee_Charges.ToString().Trim() + "','" + Commission_Amount.ToString().Trim() + "','" + CR_MerAccount.ToString().Trim() + "','" + Temp_Txn_Amount.ToString().Trim() + "','0','" + Temp_Balance_Amount.ToString().Trim() + "','" + MerRETURN_Amount.ToString().Trim() + "','" + Curr_Date.Trim() + "','" + Session["UserName"].ToString().Trim() + "','" + addr[0].ToString().Trim() + "')";
        //                db.SqlCmd.CommandText = Query.Trim();
        //                Count = db.SqlCmd.ExecuteNonQuery();
        //                db.SqlCommmandDispose();
        //            }
        //        }
        //        db.SqlDSClose();
        //        db.SqlCommmandDispose();

        //        getdata.Load(Request.PhysicalApplicationPath + "XmlFiles/XMLRecon.xml");
        //        Settle_Gains_Loss_Account = getdata.SelectSingleNode("Configuration/SETTLEMNT_DETAILS/" + Session["FinName"].ToString().Trim() + "/Settle_Gains_Loss_Account").InnerText.Trim();
        //        Settle_Diff_Amount = getdata.SelectSingleNode("Configuration/SETTLEMNT_DETAILS/" + Session["FinName"].ToString().Trim() + "/Settle_Diff_Amount").InnerText.Trim();
        //        Settle_Account_Br_Code = getdata.SelectSingleNode("Configuration/SETTLEMNT_DETAILS/" + Session["FinName"].ToString().Trim() + "/Settle_Account_Br_Code").InnerText.Trim();

        //        Network_Charges = 0;
        //        Fee_Charges = 0;
        //        Commission_Amount = 0;
        //        CR_MerAccount = 0;
        //        Temp_Txn_Amount = 0;
        //        MerRETURN_Amount = 0;

        //        if ((Temp_Balance_Amount <= Convert.ToInt32(Settle_Diff_Amount)) && (Temp_Balance_Amount > 0))
        //        {
        //            CR_MerAccount = Temp_Balance_Amount;
        //            Temp_Txn_Amount = Temp_Balance_Amount;

        //            if (Temp_Balance_Amount > 0)
        //            {
        //                Temp_Balance_Amount = Temp_Balance_Amount - Temp_Txn_Amount;
        //            }
        //            else
        //            {
        //                Temp_Balance_Amount = Temp_Txn_Amount - Temp_Balance_Amount;
        //            }
        //        }

        //        Query = "INSERT INTO RECON_MERCHANT_SUMMARY(FIN_ID,ENTITY_ID,NETWORK_NAME,TRANSACTION_DATE,SETTLEMNT_DATE,DEVICE_TYPE,POS_TXN_FLAG,POS_TXN_FLAG_DESC,MERCHANT_ID,MERCHANT_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,TXN_COUNT,EXCHANGE_RATE,NETWORK_CHARGE_AMOUNT,NETWORK_FEE_CHARGE,COMMISSION,CR_TO_MERCHANT,DR_AMOUNT,CR_AMOUNT,BALANCE,MERCHANT_RETURN_AMOUNT,PROCESS_DATE,USER_NAME,USER_IP) VALUES ('" + Session["FinID"].ToString().Trim() + "','" + ddlSelectNetworkType.SelectedValue.Trim() + "','" + Network.Trim() + "',CONVERT(DATE,'" + ToDate.Trim() + "',103),'" + Settle_Date.Trim() + "','" + ddlSettlementProcess.SelectedItem.Text.Trim() + "','4','Settlement Gains & Loss Account','','Settlement Gains & Loss Account','" + Settle_Account_Br_Code.Trim() + "','" + Settle_Gains_Loss_Account.Trim() + "','1','" + USD_BIRR_Conversion_Rate.ToString().Trim() + "','" + Network_Charges.ToString().Trim() + "','" + Fee_Charges.ToString().Trim() + "','" + Commission_Amount.ToString().Trim() + "','" + CR_MerAccount.ToString().Trim() + "','" + Temp_Txn_Amount.ToString().Trim() + "','0','" + Temp_Balance_Amount.ToString().Trim() + "','" + MerRETURN_Amount.ToString().Trim() + "','" + Curr_Date.Trim() + "','" + Session["UserName"].ToString().Trim() + "','" + addr[0].ToString().Trim() + "')";
        //        db.SqlCmd.CommandText = Query.Trim();
        //        Count = db.SqlCmd.ExecuteNonQuery();
        //        db.SqlCommmandDispose();

        //        Query = "SELECT * FROM RECON_MERCHANT_SUMMARY_REPORT WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME='" + Network.Trim() + "' AND TRANSACTION_DATE=CONVERT(DATE,'" + ToDate.Trim() + "',103) AND DEVICE_TYPE='" + SettleProcess.Trim() + "'";
        //        db.SqlFillDataSet(Query.Trim());
        //        db.SqlDS.Tables[0].TableName = "RECON_MERCHANT_SUMMARY_REPORT";
        //        if (db.SqlDS.Tables["RECON_MERCHANT_SUMMARY_REPORT"].Rows.Count <= 0)
        //        {
        //            Query = "INSERT INTO RECON_MERCHANT_SUMMARY_REPORT (FIN_ID,ENTITY_ID,NETWORK_NAME,TRANSACTION_DATE,SETTLEMNT_DATE,DEVICE_TYPE,POS_TXN_FLAG,POS_TXN_FLAG_DESC,MERCHANT_ID ,MERCHANT_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,TXN_COUNT,EXCHANGE_RATE,NETWORK_CHARGE_AMOUNT,NETWORK_FEE_CHARGE,COMMISSION,CR_TO_MERCHANT,DR_AMOUNT,CR_AMOUNT,BALANCE,MERCHANT_RETURN_AMOUNT,PROCESS_DATE,USER_NAME,USER_IP ) SELECT FIN_ID,ENTITY_ID,NETWORK_NAME,TRANSACTION_DATE,SETTLEMNT_DATE,DEVICE_TYPE,POS_TXN_FLAG,POS_TXN_FLAG_DESC,MERCHANT_ID,MERCHANT_NAME,MERCHANT_BRANCH,MERCHANT_ACCOUNT,CAST(TXN_COUNT AS float),CAST(EXCHANGE_RATE AS float),CAST(NETWORK_CHARGE_AMOUNT AS float),CAST(NETWORK_FEE_CHARGE AS float),CAST(COMMISSION AS float),CAST(CR_TO_MERCHANT AS float),CAST(DR_AMOUNT AS float),CAST(CR_AMOUNT AS float),CAST(BALANCE AS float),CAST(MERCHANT_RETURN_AMOUNT AS float),PROCESS_DATE,USER_NAME,USER_IP FROM RECON_MERCHANT_SUMMARY";
        //            db.SqlCmd.CommandText = Query.Trim();
        //            Count = db.SqlCmd.ExecuteNonQuery();
        //            db.SqlCommmandDispose();
        //        }
        //        db.SqlDSClose();
        //        db.SqlCommmandDispose();
        //        db.SqlTxnCommit();
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        if (!ex.Message.Contains("Thread was being aborted"))
        //        {
        //            objNetworkDailySett.Write("NwDailySettleStmt:- Exception: " + ex.Message, Session["LogFileName"].ToString());
        //            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
        //        }
        //    }
        //}

    }
}