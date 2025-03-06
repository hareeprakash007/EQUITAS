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
    public partial class ForecastingProcess : System.Web.UI.Page
    {
        BL_Task_ForeCasting ObjForecasting = new BL_Task_ForeCasting();
        private string Screen_Name = "Forecasting";
        string Msg = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            //TO CHECK SESSION 
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                if (IsPostBack != true)
                {
                    ObjForecasting.AuditTrail(Session["UserId"].ToString(), Session["UserGroup"].ToString(), ObjForecasting.GetScreenID("ForecastingProcess.aspx"), "MR1", "MR1");
                    populateAgent();
                    populateRegion();
                    rblReqATM.SelectedIndex = 0;

                    txtCashLoadDate.Text = DateTime.Today.ToString("dd-MMM-yy");
                    txtPlanUptoDate.Text = DateTime.Today.AddDays(2).ToString("dd-MMM-yy");
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjForecasting.Write("Rollback:- Exception--> " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "')", true);
                }
            }
        }
        protected void grvATM_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtATMID.Text = grvATM.Rows[grvATM.SelectedIndex].Cells[01].Text;
            txtBranch.Text = grvATM.Rows[grvATM.SelectedIndex].Cells[03].Text;
            txt100NoteCnt.Text = grvATM.Rows[grvATM.SelectedIndex].Cells[05].Text;
            txt500NoteCnt.Text = grvATM.Rows[grvATM.SelectedIndex].Cells[06].Text;
            txt100PP.Text = grvATM.Rows[grvATM.SelectedIndex].Cells[07].Text;
            txt500PP.Text = grvATM.Rows[grvATM.SelectedIndex].Cells[08].Text;
            txt100Avg.Text = grvATM.Rows[grvATM.SelectedIndex].Cells[10].Text;
            txt500Avg.Text = grvATM.Rows[grvATM.SelectedIndex].Cells[11].Text;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            //TO CHECK SESSION 
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                string cashReq;
                if (Convert.ToInt16(txt100NoteCnt.Text) < 1)
                {
                    txt100NoteCnt.Text = "0";
                    cashReq = "CASH NOT REQ";
                }
                else
                {
                    cashReq = "CASH REQ";
                }
                if (Convert.ToInt16(txt500NoteCnt.Text) < 1)
                {
                    txt500NoteCnt.Text = "0";
                    if (cashReq != "CASH REQ")
                    {
                        cashReq = "CASH NOT REQ";
                    }
                }
                else
                {
                    cashReq = "CASH REQ";
                }
                //db.SqlConnectionOpen();
                //int count;
                //db.SqlCmd.CommandText = "update RECON_CASH_INDENT_TEMP set CUR_100_COUNT = '" + txt100NoteCnt.Text + "', CUR_100_VALUE=" + txt100NoteCnt.Text + " * 100,CASH_INDENT_AMOUNT=(" + txt100NoteCnt.Text + "*100)+(" + txt500NoteCnt.Text + "*500),CUR_500_COUNT = '" + txt500NoteCnt.Text + "', CUR_500_VALUE=" + txt500NoteCnt.Text + "*500,status = '" + cashReq + "' where FIN_ID='" + Session["FinID"].ToString() + "' and ATM_ID='" + grvATM.Rows[grvATM.SelectedIndex].Cells[1].Text + "' and PLAN_DT_UPLOAD = CONVERT (date,'" + grvATM.Rows[grvATM.SelectedIndex].Cells[2].Text + "',103)";
                //count = 0;
                //count = db.SqlCmd.ExecuteNonQuery();
                //ObjForecasting.Write("Rows Affected : " + count + " : " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                //db.SqlCommmandDispose();
                Msg = ObjForecasting.ManipulateForecasting(HttpContext.Current.Session["FinID"].ToString(), txt100NoteCnt.Text, txt500NoteCnt.Text, cashReq, grvATM.Rows[grvATM.SelectedIndex].Cells[1].Text, "CONVERT (date,'" + grvATM.Rows[grvATM.SelectedIndex].Cells[2].Text + "',103)");
                ObjForecasting.Write("Rows Affected : " + Msg + " : " + Msg, HttpContext.Current.Session["LogFileName"].ToString());
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + Msg + "');", true);
                GridPopulation();
                ClearAll();
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjForecasting.Write("Rollback:- Exception--> " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "')", true);
                }
            }
        }
        private void populateRegion()
        {
            //string FIN_ID = Session["FinID"].ToString().Trim();
            ddlRegion.Items.Clear();
            ddlRegion.Items.Add("--Select--");
            if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
            {
                OracleDataReader drBranchName = ObjForecasting.Oracle_populateRegion(HttpContext.Current.Session["FinID"].ToString(), Screen_Name);
                while (drBranchName.Read() == true)
                {
                    ddlRegion.Items.Add(new ListItem(drBranchName["REGION_NAME"].ToString(), drBranchName["REGION_ID"].ToString()));
                }
                drBranchName.Close();
                drBranchName.Dispose();
            }
            else
            {
                SqlDataReader drBranchName = ObjForecasting.populateRegion(HttpContext.Current.Session["FinID"].ToString(), Screen_Name);
                while (drBranchName.Read() == true)
                {
                    ddlRegion.Items.Add(new ListItem(drBranchName["REGION_NAME"].ToString(), drBranchName["REGION_ID"].ToString()));
                }
                drBranchName.Close();
                drBranchName.Dispose();
            }
        }
        private void populateAgent()
        {
            //string FIN_ID = Session["FinID"].ToString().Trim();
            ddlAgent.Items.Clear();
            ddlAgent.Items.Add("--Select--");
            if (HttpContext.Current.Session["General_DB"].ToString().Trim() == "1")
            {
                OracleDataReader drBranchName = ObjForecasting.Oracle_populateAgent(HttpContext.Current.Session["FinID"].ToString(), Screen_Name);
                while (drBranchName.Read() == true)
                {
                    ddlAgent.Items.Add(new ListItem(drBranchName["AGENT_NAME"].ToString(), drBranchName["AGENT_ID"].ToString()));
                }
                drBranchName.Close();
                drBranchName.Dispose();
            }
            else
            {
                SqlDataReader drBranchName = ObjForecasting.populateAgent(HttpContext.Current.Session["FinID"].ToString(), Screen_Name);
                while (drBranchName.Read() == true)
                {
                    ddlAgent.Items.Add(new ListItem(drBranchName["AGENT_NAME"].ToString(), drBranchName["AGENT_ID"].ToString()));
                }
                drBranchName.Close();
                drBranchName.Dispose();
            }
        }
        protected void btnSumRpt_Click(object sender, EventArgs e)
        {
            //TO CHECK SESSION 
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjForecasting.Write("Rollback:- Exception--> " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "')", true);
                }
            }
        }
        protected void btnReport_Click(object sender, EventArgs e)
        {
            //TO CHECK SESSION 
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                string Selectionstring;
                Selectionstring = "{RECON_CASH_INDENT_TEMP.FIN_ID}='" + Session["FinID"].ToString() + "' ";
                //Selectionstring = Selectionstring + "{RECON_CASH_INDENT_TEMP.ATM_ID} in [" + Session["FinID"].ToString() + "] ";

                Session.Add("SelectionString", Selectionstring);
                Session.Add("TableField", "RECON_CASH_INDENT_TEMP");
                Session.Add("Filter", "");
                Session.Add("ReportPage", "Reports.aspx?id=150");
                ObjForecasting.Write("RF:- Redirecting to Report Viewer Page", Session["LogFileName"].ToString());
                Response.Redirect("ReportsViewer.aspx?id=150", false);
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjForecasting.Write("Rollback:- Exception--> " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "')", true);
                }
            }
        }
        protected void btnShow_Click(object sender, EventArgs e)
        {
            //TO CHECK SESSION 
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                int Date_Diff;
                DateTime CashLoadDate = Convert.ToDateTime(txtCashLoadDate.Text);
                DateTime PlanUptoDate = Convert.ToDateTime(txtPlanUptoDate.Text);
                TimeSpan span = PlanUptoDate.Subtract(CashLoadDate);
                Date_Diff = span.Days;//Convert.ToInt32(Convert.ToInt32(txtCashLoadDate.Text.ToString().Trim()) + Convert.ToInt32(txtPlanUptoDate.Text.ToString().Trim()));
                Date_Diff = Date_Diff + 2;
                if (Date_Diff < 0)
                {
                    ObjForecasting.Write("Select Cash Load date is less then Plan Upto date", Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Select Cash Load date is less then Plan Upto date')", true);
                    return;
                }

                //db.SqlConnectionOpen();
                //activityLog.Write("MR: Remarks Population", Session["LogFileName"].ToString());
                //db.SqlCmd.CommandText = "SELECT ATM_ID FROM RECON_CASH_INDENT_TEMP WHERE plan_dt_upload = convert(date,'" + txtCashLoadDate.Text + "',103) and ATM_ID IN ";
                //db.SqlCmd.CommandText = db.SqlCmd.CommandText + "(SELECT TERMINAL_ID FROM RECON_TERMINAL_CONFIG WHERE UPPER(REGION_ID) LIKE '" + ddlRegion.SelectedItem.ToString().ToUpper() + "' and UPPER(AGENCY_ID) LIKE '" + ddlAgent.SelectedItem.ToString().ToUpper() + "' AND fin_id = '" + Session["FinID"].ToString() + "')";
                //activityLog.Write("MR: On Select Query Generation-" + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                //SqlDataReader drFetchData = db.SqlCmd.ExecuteReader();

                //if (drFetchData.Read())
                //{
                //    activityLog.Write("Forecasting already done for this region and agent", Session["LogFileName"].ToString());
                //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Forecasting already done for this region and agent')", true);
                //    GridPopulation();
                //    return ;
                //}
                GridPopulation();
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjForecasting.Write("Rollback:- Exception--> " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "')", true);
                }
            }
        }
        protected void rblReqATM_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            ObjForecasting.Write("ExtractandUpload:- Changing Select to unselect or Vice versa", Session["LogFileName"].ToString());
            if (rblReqATM.SelectedIndex == 0)
            {
                ObjForecasting.rblReqATM(grvATM, txtCashLoadDate.Text, ddlRegion.SelectedItem.ToString(), ddlAgent.SelectedItem.ToString(), Screen_Name);
                //sql = "SELECT FIN_ID,SERIAL_NO,ORDER_NUMBER,ATM_ID,ATM_LOCATION,PLAN_DT_WDL,PLAN_DT_UPLOAD,DT_OF_LAST_CASH_LOAD,FEEDER_BRANCH,TYPE,PP_100,PP_500,PRESENT_CASH_POSTION,AVERAGE_100,AVERAGE_500,AVG_DAILY_DISP,CUR_100_COUNT,CUR_500_COUNT,CUR_1000_COUNT,CUR_100_VALUE,CUR_500_VALUE,CUR_1000_VALUE,CASH_INDENT_AMOUNT,STATUS from RECON_CASH_INDENT_TEMP";
                //sql = sql + " WHERE STATUS = 'CASH REQ' AND PLAN_DT_UPLOAD = CONVERT (date,'" + txtCashLoadDate.Text + "',103)";
                ////sql = sql + " and REGION_ID = (select REGION_NAME from RECON_REGION_CONFIG where REGION_NAME = '" + ddlAgent.SelectedValue + "')";
                ////sql = sql + " and AGENCY_ID = (select AGENT_NAME from RECON_AGENT_CONFIG where AGENT_NAME = '" + ddlRegion.SelectedValue + "')";
                //sql = sql + " AND ATM_ID in ";
                //sql = sql + " (SELECT TERMINAL_ID FROM RECON_TERMINAL_CONFIG ";
                //sql = sql + " WHERE REGION_ID = '" + ddlRegion.SelectedItem.ToString() + "'";
                //sql = sql + " AND AGENCY_ID = '" + ddlAgent.SelectedItem.ToString() + "')";
                //db.SqlFillDataSet(sql);
                //grvATM.DataSource = db.SqlDS.Tables[0].DefaultView;
                //grvATM.DataBind();
            }
            else if (rblReqATM.SelectedIndex == 1)
            {
                ObjForecasting.rblReqATM1(grvATM, txtCashLoadDate.Text, ddlRegion.SelectedItem.ToString(), ddlAgent.SelectedItem.ToString(), Screen_Name);
                //sql = "SELECT FIN_ID,SERIAL_NO,ORDER_NUMBER,ATM_ID,ATM_LOCATION,PLAN_DT_WDL,PLAN_DT_UPLOAD,DT_OF_LAST_CASH_LOAD,FEEDER_BRANCH,TYPE,PP_100,PP_500,PRESENT_CASH_POSTION,AVERAGE_100,AVERAGE_500,AVG_DAILY_DISP,CUR_100_COUNT,CUR_500_COUNT,CUR_1000_COUNT,CUR_100_VALUE,CUR_500_VALUE,CUR_1000_VALUE,CASH_INDENT_AMOUNT,STATUS from RECON_CASH_INDENT_TEMP";
                //sql = sql + " WHERE STATUS <> 'CASH REQ' and PLAN_DT_UPLOAD = CONVERT (date,'" + txtCashLoadDate.Text + "',103)";
                //sql = sql + " AND ATM_ID IN ";
                //sql = sql + " (SELECT TERMINAL_ID FROM RECON_TERMINAL_CONFIG ";
                //sql = sql + " WHERE REGION_ID = '" + ddlRegion.SelectedItem.ToString() + "'";
                //sql = sql + " AND AGENCY_ID = '" + ddlAgent.SelectedItem.ToString() + "')";
                //db.SqlFillDataSet(sql);
                //grvATM.DataSource = db.SqlDS.Tables[0].DefaultView;
                //grvATM.DataBind();
            }
            ObjForecasting.Write("ExtractandUpload:- Changing Select to unselect or Vice versa process completed", Session["LogFileName"].ToString());
        }
        protected void GridPopulation()
        {
            if (Session["UserName"] == null)
            {
                //activityLog.Write(Session.SessionID + " --> This Session ID has Expired Now Changing the Status", Request.PhysicalApplicationPath + "Log\\" + Microsoft.VisualBasic.Strings.Format(DateTime.Now, "dd-MMM-yyyy~") + "B4Logon.txt");
                //us.UpdateUserStatus(Session.SessionID);
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            if (rblReqATM.SelectedIndex == 0)
            {
                //ObjForecasting.GridPopulation(grvATM, Convert.ToDateTime(txtCashLoadDate.Text).ToString(), ddlRegion.SelectedItem.ToString(), ddlAgent.SelectedItem.ToString(), Screen_Name);
                ObjForecasting.GridPopulation(grvATM, txtCashLoadDate.Text, ddlRegion.SelectedItem.ToString(), ddlAgent.SelectedItem.ToString(), Screen_Name);
            }
            else if (rblReqATM.SelectedIndex == 1)
            {//CONVERT (date,'" + CashLoadDate + "',103)
                //ObjForecasting.GridPopulation1(grvATM, Convert.ToDateTime(txtCashLoadDate.Text).ToString(), ddlRegion.SelectedItem.ToString(), ddlAgent.SelectedItem.ToString(), Screen_Name);
                ObjForecasting.GridPopulation1(grvATM, txtCashLoadDate.Text, ddlRegion.SelectedItem.ToString(), ddlAgent.SelectedItem.ToString(), Screen_Name);
            }

            //if (muvForeCastingDetail.ActiveViewIndex == 0)
            //{
            //    //sql = "select FIN_ID,SERIAL_NO,ORDER_NUMBER,ATM_ID,ATM_LOCATION,PLAN_DT_WDL,PLAN_DT_UPLOAD,DT_OF_LAST_CASH_LOAD,FEEDER_BRANCH,TYPE,PP_100,PP_500,PRESENT_CASH_POSTION,AVERAGE_100,AVERAGE_500,AVG_DAILY_DISP,CUR_100_COUNT,CUR_500_COUNT,CUR_1000_COUNT,CUR_100_VALUE,CUR_500_VALUE,CUR_1000_VALUE,CASH_INDENT_AMOUNT,STATUS from RECON_CASH_INDENT_TEMP where plan_dt_upload = convert(date,'" + txtCashLoadDate.Text + "',103)";
            //    //db.SqlFillDataSet(sql);
            //    //grvATM.DataSource = db.SqlDS.Tables[0].DefaultView;
            //    //grvATM.DataBind();
            //    if (rblReqATM.SelectedIndex == 0)
            //    {
            //        sql = "SELECT FIN_ID,SERIAL_NO,ORDER_NUMBER,ATM_ID,ATM_LOCATION,PLAN_DT_WDL,PLAN_DT_UPLOAD,DT_OF_LAST_CASH_LOAD,FEEDER_BRANCH,TYPE,PP_100,PP_500,PRESENT_CASH_POSTION,AVERAGE_100,AVERAGE_500,AVG_DAILY_DISP,CUR_100_COUNT,CUR_500_COUNT,CUR_1000_COUNT,CUR_100_VALUE,CUR_500_VALUE,CUR_1000_VALUE,CASH_INDENT_AMOUNT,STATUS from RECON_CASH_INDENT_TEMP";
            //        sql = sql + " WHERE STATUS = 'CASH REQ' AND PLAN_DT_UPLOAD = CONVERT (date,'" + txtCashLoadDate.Text + "',103)";
            //        //sql = sql + " and REGION_ID = (select REGION_NAME from RECON_REGION_CONFIG where REGION_NAME = '" + ddlAgent.SelectedValue + "')";
            //        //sql = sql + " and AGENCY_ID = (select AGENT_NAME from RECON_AGENT_CONFIG where AGENT_NAME = '" + ddlRegion.SelectedValue + "')";
            //        sql = sql + " AND ATM_ID IN ";
            //        sql = sql + " (SELECT TERMINAL_ID FROM RECON_TERMINAL_CONFIG ";
            //        sql = sql + " WHERE REGION_ID = '" + ddlRegion.SelectedItem.ToString() + "'";
            //        sql = sql + " AND AGENCY_ID = '" + ddlAgent.SelectedItem.ToString() + "')";

            //        db.SqlFillDataSet(sql);
            //        grvATM.DataSource = db.SqlDS.Tables[0].DefaultView;
            //        grvATM.DataBind();
            //    }
            //    else if (rblReqATM.SelectedIndex == 1)
            //    {
            //        sql = "SELECT FIN_ID,SERIAL_NO,ORDER_NUMBER,ATM_ID,ATM_LOCATION,PLAN_DT_WDL,PLAN_DT_UPLOAD,DT_OF_LAST_CASH_LOAD,FEEDER_BRANCH,TYPE,PP_100,PP_500,PRESENT_CASH_POSTION,AVERAGE_100,AVERAGE_500,AVG_DAILY_DISP,CUR_100_COUNT,CUR_500_COUNT,CUR_1000_COUNT,CUR_100_VALUE,CUR_500_VALUE,CUR_1000_VALUE,CASH_INDENT_AMOUNT,STATUS from RECON_CASH_INDENT_TEMP";
            //        sql = sql + " WHERE STATUS <> 'CASH REQ' AND PLAN_DT_UPLOAD = CONVERT (date,'" + txtCashLoadDate.Text + "',103)";
            //        sql = sql + " AND ATM_ID IN ";
            //        sql = sql + " (SELECT TERMINAL_ID from RECON_TERMINAL_CONFIG ";
            //        sql = sql + " WHERE REGION_ID = '" + ddlRegion.SelectedItem.ToString() + "'";
            //        sql = sql + " AND AGENCY_ID = '" + ddlAgent.SelectedItem.ToString() + "')";
            //        db.SqlFillDataSet(sql);
            //        grvATM.DataSource = db.SqlDS.Tables[0].DefaultView;
            //        grvATM.DataBind();
            //    }
            //}
        }
        protected void btnProcess_Click(object sender, EventArgs e)
        {
            //TO CHECK SESSION 
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                //Need to incomment below mentioned validation() function
                //if (Validation() == false)
                //{
                //    return;
                //}
                string FeederBranch = "";
                string Sel_date;
                string ATMList = "";
                string[] aryATMList;

                //db.SqlConnectionOpen();
                //ObjForecasting.Write("MR: Remarks Population", Session["LogFileName"].ToString());
                //db.SqlCmd.CommandText = "SELECT FEEDER_BRANCH FROM RECON_REGION_CONFIG WHERE UPPER(REGION_NAME) LIKE '" + ddlRegion.SelectedItem.ToString().ToUpper() + "' AND fin_id = '" + Session["FinID"].ToString() + "'";
                //ObjForecasting.Write("MR: On Select Query Generation-" + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                //SqlDataReader drFetchData = db.SqlCmd.ExecuteReader();
                //if (drFetchData.Read())
                //{
                //    FeederBranch = drFetchData["FEEDER_BRANCH"].ToString();
                //}
                //drFetchData.Dispose();
                //drFetchData.Close();
                //db.SqlCommmandDispose();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDataReader drFetchData = ObjForecasting.ButtonProcess_FeederBranch1(HttpContext.Current.Session["FinID"].ToString(), ddlRegion.SelectedItem.ToString());
                    if (drFetchData.Read())
                    {
                        FeederBranch = drFetchData["FEEDER_BRANCH"].ToString();
                    }
                    drFetchData.Dispose();
                    drFetchData.Close();
                }
                else
                {
                    SqlDataReader drFetchData = ObjForecasting.ButtonProcess_FeederBranch(HttpContext.Current.Session["FinID"].ToString(), ddlRegion.SelectedItem.ToString());
                    if (drFetchData.Read())
                    {
                        FeederBranch = drFetchData["FEEDER_BRANCH"].ToString();
                    }
                    drFetchData.Dispose();
                    drFetchData.Close();
                }

                ObjForecasting.Write("MR: Remarks Population", Session["LogFileName"].ToString());
                //db.SqlCmd.CommandText = "SELECT ATM_ID ATM_ID,max(run_DATE) run_DATE FROM RECON_ATMPP_TEMP WHERE fin_id = '" + Session["FinID"].ToString() + "'";
                //db.SqlCmd.CommandText = db.SqlCmd.CommandText + " and ATM_ID in (SELECT TERMINAL_ID FROM RECON_TERMINAL_CONFIG WHERE UPPER(REGION_ID) LIKE '" + ddlRegion.SelectedItem.ToString().ToUpper() + "' and UPPER(AGENCY_ID) LIKE '" + ddlAgent.SelectedItem.ToString().ToUpper() + "' AND fin_id = '" + Session["FinID"].ToString() + "')  group by ATM_ID";
                //ObjForecasting.Write("MR: On Select Query Generation-" + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                //drFetchData = db.SqlCmd.ExecuteReader();
                //while (drFetchData.Read())
                //{
                //    ATMList = ATMList + "," + drFetchData["ATM_ID"].ToString();
                //    Sel_date = drFetchData["run_DATE"].ToString();
                //}
                //drFetchData.Dispose();
                //drFetchData.Close();
                //db.SqlCommmandDispose();
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDataReader drFetchData = ObjForecasting.ButtonProcess_ATMList1(HttpContext.Current.Session["FinID"].ToString(), ddlRegion.SelectedItem.ToString(), ddlAgent.SelectedItem.ToString());
                    if (drFetchData.Read())
                    {
                        //FeederBranch = drFetchData["FEEDER_BRANCH"].ToString();
                        ATMList = ATMList + "," + drFetchData["ATM_ID"].ToString();
                        Sel_date = drFetchData["run_DATE"].ToString();
                    }
                    drFetchData.Dispose();
                    drFetchData.Close();
                }
                else
                {
                    SqlDataReader drFetchData = ObjForecasting.ButtonProcess_ATMList(HttpContext.Current.Session["FinID"].ToString(), ddlRegion.SelectedItem.ToString(), ddlAgent.SelectedItem.ToString());
                    if (drFetchData.Read())
                    {
                        //FeederBranch = drFetchData["FEEDER_BRANCH"].ToString();
                        ATMList = ATMList + "," + drFetchData["ATM_ID"].ToString();
                        Sel_date = drFetchData["run_DATE"].ToString();
                    }
                    drFetchData.Dispose();
                    drFetchData.Close();
                }

                aryATMList = ATMList.Split(',');
                int Date_Diff;
                DateTime CashLoadDate = Convert.ToDateTime(txtCashLoadDate.Text);
                DateTime PlanUptoDate = Convert.ToDateTime(txtPlanUptoDate.Text);
                TimeSpan span = PlanUptoDate.Subtract(CashLoadDate);
                Date_Diff = span.Days;//Convert.ToInt32(Convert.ToInt32(txtCashLoadDate.Text.ToString().Trim()) + Convert.ToInt32(txtPlanUptoDate.Text.ToString().Trim()));
                Date_Diff = Date_Diff + 2;
                //+1;
                int NOTE_100 = 0;
                int NOTE_500 = 0;
                int REQ_100 = 0;
                int REQ_500 = 0;
                int PP_NOTE_100 = 0;
                int PP_NOTE_500 = 0;
                //int count = 0;
                int avgDateCnt = 0;
                string terminalLocation = "";
                string cashReq = "";
                for (int cnt = 1; cnt < aryATMList.Length; cnt++)
                {
                    ObjForecasting.Write("MR: Remarks Population", Session["LogFileName"].ToString());
                    //db.SqlCmd.CommandText = "select TERMINAL_LOC from recon_terminal_config WHERE fin_id = '" + Session["FinID"].ToString() + "' and TERMINAL_ID = '" + aryATMList[cnt] + "' ";
                    //ObjForecasting.Write("MR: On Select Query Generation-" + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                    //drFetchData = db.SqlCmd.ExecuteReader();
                    //while (drFetchData.Read())
                    //{
                    //    terminalLocation = drFetchData["TERMINAL_LOC"].ToString();
                    //}
                    //drFetchData.Dispose();
                    //drFetchData.Close();
                    //db.SqlCommmandDispose();
                    if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                    {
                        OracleDataReader drFetchData = ObjForecasting.ButtonProcess_terminalLocation1(HttpContext.Current.Session["FinID"].ToString(), aryATMList[cnt]);
                        if (drFetchData.Read())
                        {
                            //FeederBranch = drFetchData["FEEDER_BRANCH"].ToString();
                            terminalLocation = drFetchData["TERMINAL_LOC"].ToString();
                        }
                        drFetchData.Dispose();
                        drFetchData.Close();
                    }
                    else
                    {
                        SqlDataReader drFetchData = ObjForecasting.ButtonProcess_terminalLocation(HttpContext.Current.Session["FinID"].ToString(), aryATMList[cnt]);
                        if (drFetchData.Read())
                        {
                            //FeederBranch = drFetchData["FEEDER_BRANCH"].ToString();
                            terminalLocation = drFetchData["TERMINAL_LOC"].ToString();
                        }
                        drFetchData.Dispose();
                        drFetchData.Close();
                    }


                    ObjForecasting.Write("MR: Remarks Population", Session["LogFileName"].ToString());
                    //db.SqlCmd.CommandText = "select sum(AMOUNT_SOURCE) as AMOUNT_SOURCE,sum(CASE WHEN AMOUNT_SOURCE % 500 = 0 THEN 5 ELSE FLOOR(AMOUNT_SOURCE%500/100) END) AS NOTE_100,sum(CASE WHEN AMOUNT_SOURCE % 500 = 0 THEN FLOOR(((AMOUNT_SOURCE - 500)/500)) ELSE FLOOR(AMOUNT_SOURCE/500) END) AS NOTE_500,(sum(CASE WHEN AMOUNT_SOURCE % 500 = 0 THEN FLOOR(((AMOUNT_SOURCE - 500)/500)) ELSE FLOOR(AMOUNT_SOURCE/500) END)* 500) + (sum(CASE WHEN AMOUNT_SOURCE % 500 = 0 THEN 5 ELSE FLOOR(AMOUNT_SOURCE%500/100) END) *100) as TOTAL  from SWITCH_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and TERMINAL_ID = '" + aryATMList[cnt] + "' and TXN_SETTLED_DATE between convert(datetime,'" + txtCashLoadDate.Text + "',103)-7 and convert(datetime,'" + txtCashLoadDate.Text + "',103)";
                    //ObjForecasting.Write("MR: On Select Query Generation-" + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                    //drFetchData = db.SqlCmd.ExecuteReader();
                    //avgDateCnt = 0;
                    //NOTE_100 = 0;
                    //NOTE_500 = 0;
                    //while (drFetchData.Read())
                    //{
                    //    if (drFetchData["NOTE_100"].ToString() != "" && drFetchData["NOTE_500"].ToString() != "")
                    //    {
                    //        avgDateCnt = avgDateCnt + 1;
                    //        NOTE_100 = Convert.ToInt32(drFetchData["NOTE_100"].ToString());
                    //        NOTE_500 = Convert.ToInt32(drFetchData["NOTE_500"].ToString());
                    //    }
                    //}
                    //if (avgDateCnt != 0)
                    //{
                    //    NOTE_100 = NOTE_100 / avgDateCnt;
                    //    NOTE_500 = NOTE_500 / avgDateCnt;
                    //}
                    //drFetchData.Dispose();
                    //drFetchData.Close();
                    //db.SqlCommmandDispose();
                    if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                    {
                        OracleDataReader drFetchData = ObjForecasting.ButtonProcess_avgDateCnt1(HttpContext.Current.Session["FinID"].ToString(), aryATMList[cnt], txtCashLoadDate.Text);
                        avgDateCnt = 0;
                        NOTE_100 = 0;
                        NOTE_500 = 0;
                        while (drFetchData.Read())
                        {
                            if (drFetchData["NOTE_100"].ToString() != "" && drFetchData["NOTE_500"].ToString() != "")
                            {
                                avgDateCnt = avgDateCnt + 1;
                                NOTE_100 = Convert.ToInt32(drFetchData["NOTE_100"].ToString());
                                NOTE_500 = Convert.ToInt32(drFetchData["NOTE_500"].ToString());
                            }
                        }
                        if (avgDateCnt != 0)
                        {
                            NOTE_100 = NOTE_100 / avgDateCnt;
                            NOTE_500 = NOTE_500 / avgDateCnt;
                        }
                        drFetchData.Dispose();
                        drFetchData.Close();
                    }
                    else
                    {
                        SqlDataReader drFetchData = ObjForecasting.ButtonProcess_avgDateCnt(HttpContext.Current.Session["FinID"].ToString(), aryATMList[cnt], txtCashLoadDate.Text);
                        avgDateCnt = 0;
                        NOTE_100 = 0;
                        NOTE_500 = 0;
                        while (drFetchData.Read())
                        {
                            if (drFetchData["NOTE_100"].ToString() != "" && drFetchData["NOTE_500"].ToString() != "")
                            {
                                avgDateCnt = avgDateCnt + 1;
                                NOTE_100 = Convert.ToInt32(drFetchData["NOTE_100"].ToString());
                                NOTE_500 = Convert.ToInt32(drFetchData["NOTE_500"].ToString());
                            }
                        }
                        if (avgDateCnt != 0)
                        {
                            NOTE_100 = NOTE_100 / avgDateCnt;
                            NOTE_500 = NOTE_500 / avgDateCnt;
                        }
                        drFetchData.Dispose();
                        drFetchData.Close();
                    }


                    //activityLog.Write("MR: Remarks Population", Session["LogFileName"].ToString());
                    //db.SqlCmd.CommandText = "select ATMPP_TRAY1,ATMPP_TRAY2 from recon_atmpp_temp  WHERE fin_id = '" + Session["FinID"].ToString() + "' and ATM_ID = '" + aryATMList[cnt] + "' and RUN_DATE = (select MAX(RUN_DATE) from RECON_ATMPP_TEMP)";
                    //activityLog.Write("MR: On Select Query Generation-" + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
                    //drFetchData = db.SqlCmd.ExecuteReader();
                    //PP_NOTE_100 = 0;
                    //PP_NOTE_500 = 0;
                    //if (drFetchData.Read())
                    //{
                    //    PP_NOTE_100 = Convert.ToInt32(drFetchData["ATMPP_TRAY1"].ToString());
                    //    PP_NOTE_500 = Convert.ToInt32(drFetchData["ATMPP_TRAY2"].ToString());
                    //}
                    //drFetchData.Dispose();
                    //drFetchData.Close();
                    //db.SqlCommmandDispose();
                    if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                    {
                        OracleDataReader drFetchData = ObjForecasting.ButtonProcess_PP_NOTE_1001(HttpContext.Current.Session["FinID"].ToString(), aryATMList[cnt]);
                        PP_NOTE_100 = 0;
                        PP_NOTE_500 = 0;
                        if (drFetchData.Read())
                        {
                            PP_NOTE_100 = Convert.ToInt32(drFetchData["ATMPP_TRAY1"].ToString());
                            PP_NOTE_500 = Convert.ToInt32(drFetchData["ATMPP_TRAY2"].ToString());
                        }
                        drFetchData.Dispose();
                        drFetchData.Close();
                    }
                    else
                    {
                        SqlDataReader drFetchData = ObjForecasting.ButtonProcess_PP_NOTE_100(HttpContext.Current.Session["FinID"].ToString(), aryATMList[cnt]);
                        PP_NOTE_100 = 0;
                        PP_NOTE_500 = 0;
                        if (drFetchData.Read())
                        {
                            PP_NOTE_100 = Convert.ToInt32(drFetchData["ATMPP_TRAY1"].ToString());
                            PP_NOTE_500 = Convert.ToInt32(drFetchData["ATMPP_TRAY2"].ToString());
                        }
                        drFetchData.Dispose();
                        drFetchData.Close();
                    }
                    REQ_100 = 0;
                    REQ_500 = 0;
                    if (PP_NOTE_100 < (NOTE_100 * Date_Diff))
                    {
                        REQ_100 = Convert.ToInt32((NOTE_100 * Date_Diff) - PP_NOTE_100);
                    }
                    if (PP_NOTE_500 < (NOTE_500 * Date_Diff))
                    {
                        REQ_500 = Convert.ToInt32((NOTE_500 * Date_Diff) - PP_NOTE_500);
                    }
                    cashReq = "";
                    if (REQ_100 < 1)
                    {
                        REQ_100 = 0;
                        cashReq = "CASH NOT REQ";
                    }
                    else
                    {
                        cashReq = "CASH REQ";
                    }
                    if (REQ_500 < 1)
                    {
                        REQ_500 = 0;
                        if (cashReq != "CASH REQ")
                        {
                            cashReq = "CASH NOT REQ";
                        }
                    }
                    else
                    {
                        cashReq = "CASH REQ";
                    }

                    //db.SqlCmd.CommandText = "INSERT INTO RECON_CASH_INDENT_TEMP (FIN_ID,SERIAL_NO, ORDER_NUMBER, ATM_ID, ATM_LOCATION, PLAN_DT_WDL,                  PLAN_DT_UPLOAD, DT_OF_LAST_CASH_LOAD, FEEDER_BRANCH,                          TYPE   , PP_100              , PP_500,        PRESENT_CASH_POSTION, AVERAGE_100       , AVERAGE_500, AVG_DAILY_DISP,                                         CUR_100_COUNT    , CUR_500_COUNT, CUR_1000_COUNT, CUR_100_VALUE , CUR_500_VALUE, CUR_1000_VALUE, CASH_INDENT_AMOUNT, STATUS) ";
                    //db.SqlCmd.CommandText = db.SqlCmd.CommandText + "SELECT '" + Session["FinID"].ToString() + "',1,1,'" + aryATMList[cnt] + "','' ,convert(date,'" + txtCashLoadDate.Text + "',103),convert(date,'" + txtCashLoadDate.Text + "',103),''                   ,'" + FeederBranch + "'           ,'REPL','" + PP_NOTE_100 + "','" + PP_NOTE_500 + "',  (" + PP_NOTE_100 + " * 100) + (" + PP_NOTE_500 + " * 500)  ,'" + NOTE_100 + "','" + NOTE_500 + "',(" + NOTE_100 + "* 100) + (" + NOTE_500 + " * 500),'" + REQ_100 + "','" + REQ_500 + "',0,           " + REQ_100 * 100 + "," + REQ_500 * 500 + ",0,  (" + REQ_100 + " * 100) + (" + REQ_500 + " * 500)  ,'" + cashReq + "'";
                    //count = 0;
                    //count = db.SqlCmd.ExecuteNonQuery();
                    //activityLog.Write("Rows Affected : " + count + " : " + db.SqlCmd.CommandText, HttpContext.Current.Session["LogFileName"].ToString());
                    //db.SqlCommmandDispose();
                    ObjForecasting.ManipulateForecasting_Insert(HttpContext.Current.Session["FinID"].ToString(), aryATMList[cnt], txtCashLoadDate.Text, FeederBranch, PP_NOTE_100, PP_NOTE_500, NOTE_100, NOTE_500, REQ_100, REQ_500, REQ_100 * 100, REQ_500 * 500, cashReq);
                }
                GridPopulation();
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjForecasting.Write("Forecasting-Process:- Exception--> " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "')", true);
                }
            }
        }
        public void ClearAll()
        {
            txtATMID.Text = "";
            txtBranch.Text = "";
            txt100PP.Text = "";
            txt500PP.Text = "";
            txt100Avg.Text = "";
            txt500Avg.Text = "";
            txt100NoteCnt.Text = "";
            txt500NoteCnt.Text = "";

        }
        //Need to change in Boolean Validation
        //private Boolean Validation()
        //{
        //    //TO CHECK SESSION 
        //    if (Session["UserName"] == null)
        //    {
        //        Session.Abandon();
        //        Response.Redirect("Default.aspx");
        //        return false;
        //    }
        //    try
        //    {
        //        int Date_Diff;
        //        DateTime CashLoadDate = Convert.ToDateTime(txtCashLoadDate.Text);
        //        DateTime PlanUptoDate = Convert.ToDateTime(txtPlanUptoDate.Text);
        //        TimeSpan span = PlanUptoDate.Subtract(CashLoadDate);
        //        Date_Diff = span.Days;//Convert.ToInt32(Convert.ToInt32(txtCashLoadDate.Text.ToString().Trim()) + Convert.ToInt32(txtPlanUptoDate.Text.ToString().Trim()));
        //        Date_Diff = Date_Diff + 2;
        //        if (Date_Diff < 0)
        //        {
        //            ObjForecasting.Write("Select Cash Load date is less then Plan Upto date", Session["LogFileName"].ToString());
        //            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Select Cash Load date is less then Plan Upto date')", true);
        //            return false;
        //        }
                
        //        db.SqlConnectionOpen();
        //        ObjForecasting.Write("MR: Remarks Population", Session["LogFileName"].ToString());
        //        db.SqlCmd.CommandText = "SELECT ATM_ID FROM RECON_CASH_INDENT_TEMP WHERE plan_dt_upload = convert(date,'" + txtCashLoadDate.Text + "',103) and ATM_ID IN ";
        //        db.SqlCmd.CommandText = db.SqlCmd.CommandText + "(SELECT TERMINAL_ID FROM RECON_TERMINAL_CONFIG WHERE UPPER(REGION_ID) LIKE '" + ddlRegion.SelectedItem.ToString().ToUpper() + "' and UPPER(AGENCY_ID) LIKE '" + ddlAgent.SelectedItem.ToString().ToUpper() + "' AND fin_id = '" + Session["FinID"].ToString() + "')";
        //        ObjForecasting.Write("MR: On Select Query Generation-" + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
        //        SqlDataReader drFetchData = db.SqlCmd.ExecuteReader();
        //        if (drFetchData.Read())
        //        {
        //            ObjForecasting.Write("Forecasting already done for this region and agent", Session["LogFileName"].ToString());
        //            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Forecasting already done for this region and agent')", true);
        //            GridPopulation();
        //            return false;
        //        }
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        if (!ex.Message.Contains("Thread was being aborted"))
        //        {
        //            ObjForecasting.Write("Forecasting-Process:- Exception--> " + ex.Message, Session["LogFileName"].ToString());
        //            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "')", true);
        //        }
        //    }
        //}
        

    }
}