using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OracleClient;
using System.Data.SqlClient;
using System.Xml;
using Recon_Common;using Recon_Configuration;using Recon_TaskOperations;
using System.IO;

namespace StarRecon
{
    public partial class C3RScreen : System.Web.UI.Page
    {
        Database db = new Database();
        clsMsgBoxConfigcs msgConfig = new clsMsgBoxConfigcs();
        ActivityLog activityLog = new ActivityLog();
        XmlDocument XMLDom = new XmlDocument();
        clsExtractANDUpload extractupload = new clsExtractANDUpload();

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
                db.SqlConnectionOpen();
                activityLog.Write("TTUMGen:- Sql Connection Open", Session["LogFileName"].ToString());

                if (!IsPostBack)
                {
                    if (Directory.Exists(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\TTUM") == false)
                    {
                        Directory.CreateDirectory(HttpContext.Current.Request.PhysicalApplicationPath + "Files\\TTUM");
                    }
                    //populateTerminalTYPE();
                    //populateTerminalTYPE_Date("FromDate","ToDate");
                    //GridBind();
                    btnC3RFilter.Enabled = false;
                    ddlFetchDate.Enabled = false;
                    ddlTerminalID.Items.Add("--Select--");
                    ddlFetchDate.Items.Add("--Select--");
                    ddlFetchDate.Enabled = false;
                    btnFetch.Enabled = false;
                    //GridPopulate();
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    activityLog.Write("C3R-Screen:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
            finally
            {
                db.SqlConnectionClose();
                activityLog.Write("C3R-Screen:- Sql Connection Closed", Session["LogFileName"].ToString());
            }
        }

        //private void populateTerminalTYPE()
        //{
        //    string FIN_ID = Session["FinID"].ToString().Trim();
        //    ddlTerminalID.Items.Clear();
        //    ddlTerminalID.Items.Add("--Select--");

        //    db.SqlCmd.CommandText = "SELECT DISTINCT(ATM_ID) FROM RECON_AGENT_C3R_LOAD ORDER BY ATM_ID ASC";
        //    activityLog.Write("C3RScreen:- on Executing(SqlDB): " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
        //    SqlDataReader drATMID = db.SqlCmd.ExecuteReader();
        //    while (drATMID.Read() == true)
        //    {
        //        ddlTerminalID.Items.Add(drATMID["ATM_ID"].ToString());
        //    }
        //    drATMID.Close();
        //    drATMID.Dispose();
        //    db.SqlCommmandDispose();

        //}

        protected void populateTerminalTYPE_Date(string FrmDate, string EndDate)
        {
            string FIN_ID = Session["FinID"].ToString().Trim();
            ddlTerminalID.Items.Clear();
            ddlTerminalID.Items.Add("--Select--");

            ddlFetchDate.Items.Add("--Select--");

            //CONNECTION OPEN
            db.SqlConnectionOpen();

            //db.SqlCmd.CommandText = "SELECT DISTINCT(ATM_ID) FROM RECON_AGENT_C3R_LOAD WHERE LOAD_DATE>=CONVERT(DATE,'" + FrmDate.Trim() + "',103) AND LOAD_DATE<=CONVERT(DATE,'" + EndDate.Trim() + "',103) AND OVERAGE IS NOT NULL AND OVERAGE <> 0 ORDER BY ATM_ID ASC";
            db.SqlCmd.CommandText = "SELECT DISTINCT(ATM_ID) FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + FIN_ID + "' AND LOAD_DATE>=CONVERT(DATE,'" + FrmDate.Trim() + "',103) AND LOAD_DATE<=CONVERT(DATE,'" + EndDate.Trim() + "',103) ORDER BY ATM_ID ASC";
            activityLog.Write("C3RScreen:- on Executing(SqlDB): " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
            SqlDataReader drATMID = db.SqlCmd.ExecuteReader();
            while (drATMID.Read() == true)
            {
                ddlTerminalID.Items.Add(drATMID["ATM_ID"].ToString());
            }
            drATMID.Close();
            drATMID.Dispose();
            db.SqlCommmandDispose();

            btnFetch.Enabled = false;
        }
        private void GridPopulate()
        {
            //db.SqlFillDataSet("SELECT A.FIN_NAME, B.TERMINAL_SNO, B.TERMINAL_NAME, B.TERMINAL_ID, B.TERMINAL_LOC, B.TERMINAL_ACCOUNT_NO,B.BRANCH_ID,B.TERMINAL_TYPE,B.FIN_ID,B.CASHLIVE_DATE FROM RECON_FINANCIAL A, RECON_TERMINAL_CONFIG B WHERE A.FIN_NAME='" + ddlFinName.SelectedValue + "' AND A.FIN_ID = B.FIN_ID ORDER BY TERMINAL_SNO ASC");
            //grvC3RDetails.DataSource = db.SqlDS.Tables[0].DefaultView;
            //grvC3RDetails.DataBind();
            db.SqlFillDataSet("SELECT LOAD_DATE,NODAL_BR,AGENT_NAME,ATM_ID,ATM_LOC,DENOMINATION,ATM_OP_BAL_PRE_REP,DISP_COUNT_AMT,REM_COUNT_AMT,AMT_REPLENISHED,MAC_CLBAL_ATM,PHY_CASH_CASSTTE,PHY_CLBAL,OP_BAL_BFLOADING,NEW_LOAD,OP_BAL_AFLOADING,DISP_SW_COUNTER,SW_CLBAL,OVERAGE,SHORTAGE,DIVERT_PURGE_REJECT_AMT,ATM_STATUS FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Session["FinID"].ToString() + "' ORDER BY ATM_ID ASC,DENOMINATION");
            grvC3RDetails.DataSource = db.SqlDS.Tables[0].DefaultView;
            grvC3RDetails.DataBind();
        }
        protected void grvC3RDetails_SelectedIndexChanged(object sender, EventArgs e)
        { 

        }

        //Filter the details for corresponding date
        protected void btnC3RFilter_Click(object sender, EventArgs e)
        {
            try
            {
                string SelectQuery = string.Empty;
                if (ddlFetchDate.SelectedItem.Text == "--Select--")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + msgConfig.GetXMLValues("TC_MSG_19") + "...!');", true);
                    ddlTerminalID.Focus();
                    return;
                }

                db.SqlConnectionOpen();
                //POPULATE RECORDS IN GRID BASED ON THE FILTER CONDITION;
                grvC3RDetails.DataSource = null;
                grvC3RDetails.DataBind();
                activityLog.Write("MR:- Record Fetching Started...", Session["LogFileName"].ToString());

                //db.SqlCmd.CommandText = "SELECT * FROM RECON_AGENT_C3R_LOAD WHERE CONVERT(DATE,DATE_OF_CLAIM,103)>=CONVERT(DATE,'" + txtFromDate.Text.Trim() + "',103) AND CONVERT(DATE,DATE_OF_CLAIM,103)<=CONVERT(DATE,'" + txtToDate.Text.Trim() + "',103) AND ATM_ID='" + ddlTerminalID.SelectedValue + "' ";


                if (Session["FinID"].ToString() == "F6")
                {
                    SelectQuery = "SELECT LOAD_DATE,ATM_ID AS TERMINAL,ATM_LOC AS LOCATION,RESERVE_1 AS GL_HEAD, AMT_REPLENISHED AS LOADING1 , AMT_REPLENISHED2  AS LOADING2,AMT_REPLENISHED3 AS LOADING3,ATM_OP_BAL_PRE_REP , DISP_COUNT_AMT , OVERAGE, SHORTAGE,MAC_CLBAL_ATM AS CLOSINGBAL,RESERVE_3 AS REMARKS FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Session["FinID"].ToString() + "' AND LOAD_DATE='" + ddlFetchDate.SelectedValue + "' AND ATM_ID='" + ddlTerminalID.SelectedValue + "' ORDER BY ATM_ID";
                }
                else
                {
                    SelectQuery = "SELECT LOAD_DATE,NODAL_BR ,AGENT_NAME ,ATM_ID AS TERMINAL,ATM_LOC AS LOCATION,DENOMINATION ,ATM_OP_BAL_PRE_REP , DISP_COUNT_AMT, REM_COUNT_AMT , AMT_REPLENISHED , MAC_CLBAL_ATM, PHY_CASH_CASSTTE, CASH_FRM_DIVERT_PURGE AS DIVERT_PURGE_REJECT, PHY_CLBAL, OP_BAL_BFLOADING, NEW_LOAD, OP_BAL_AFLOADING, DISP_SW_COUNTER, SW_CLBAL, OVERAGE, SHORTAGE,ATM_STATUS AS STATUS FROM RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Session["FinID"].ToString() + "' AND LOAD_DATE='" + ddlFetchDate.SelectedValue + "' AND ATM_ID='" + ddlTerminalID.SelectedValue + "' ORDER BY ATM_ID";
                }
                db.SqlFillDataSet(SelectQuery);
                grvC3RDetails.DataSource = db.SqlDS.Tables[0].DefaultView;
                grvC3RDetails.DataBind();
                db.SqlDS.Clear();

                //ddlFetchDate.Enabled = false;
                if (grvC3RDetails.Rows.Count == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('No Records Found')", true);
                    return;
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert(''" + ex.Message + "'');", true);
                return;
            }
            finally
            {
                db.SqlConnectionClose();
            }
        }

        //Fetching the Date for FromDate to ToDate
        protected void btnFetch_Click(object sender, EventArgs e)
        {
            try
            {
                string SelectQuery = string.Empty;

                if ((txtFromDate.Text != "") && (txtToDate.Text != "") && (txtFromDate.Text != string.Empty) && (txtToDate.Text != string.Empty))
                {
                    DateTime StartDate = Convert.ToDateTime(txtFromDate.Text.Replace("12:00:00", "").Replace("AM", "").Replace("PM", "").Trim());
                    DateTime EndDate = Convert.ToDateTime(txtToDate.Text.Replace("12:00:00", "").Replace("AM", "").Replace("PM", "").Trim());

                    //DateTime StartDate = Convert.ToDateTime(txtFromDate.Text.Trim());
                    //DateTime EndDate = Convert.ToDateTime(txtToDate.Text.Trim());
                    if (StartDate > EndDate)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('From date should be Lesser than To Date');", true);
                        return;
                    }
                }
                if (txtFromDate.Text == "" && txtToDate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please,Select From And To Dates ');", true);
                    return;
                }
                if (txtFromDate.Text == "" && txtToDate.Text != "")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please,Select From  Date ');", true);
                    return;
                }
                if (txtFromDate.Text != "" && txtToDate.Text == "")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please,Select To Date ');", true);
                    return;
                }
                if (ddlTerminalID.SelectedItem.Text == "--Select--")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + msgConfig.GetXMLValues("TC_MSG_19") + "...!');", true);
                    ddlTerminalID.Focus();
                    return;
                }
                //if (ddlFetchDate.SelectedItem.Text == "--Select--")
                //{
                //    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + msgConfig.GetXMLValues("TC_MSG_19") + "...!');", true);
                //    ddlTerminalID.Focus();
                //    return;
                //}

                db.SqlConnectionOpen();

                //db.SqlCmd.CommandText = "SELECT * FROM RECON_AGENT_C3R_LOAD WHERE CONVERT(DATE,LOAD_DATE,103)>=CONVERT(DATE,'" + txtFromDate.Text.Trim() + "',103) AND CONVERT(DATE,LOAD_DATE,103)<=CONVERT(DATE,'" + txtToDate.Text.Trim() + "',103) AND ATM_ID='" + ddlTerminalID.SelectedValue + "' SELECT CONVERT(DATETIME,LOAD_DATE,103) LOAD_DATE from RECON_AGENT_C3R_LOAD WHERE CONVERT(DATE,LOAD_DATE,103)>=CONVERT(DATE,'" + txtFromDate.Text.Trim() + "',103) AND CONVERT(DATE,LOAD_DATE,103)<=CONVERT(DATE,'" + txtToDate.Text.Trim() + "',103) AND ATM_ID='" + ddlTerminalID.SelectedValue + "' ";
                //db.SqlCmd.CommandText = "SELECT CONVERT(varchar(12),LOAD_DATE,103) LOAD_DATE from RECON_AGENT_C3R_LOAD WHERE CONVERT(DATE,LOAD_DATE,103)>=CONVERT(DATE,'" + txtFromDate.Text.Trim() + "',103) AND CONVERT(DATE,LOAD_DATE,103)<=CONVERT(DATE,'" + txtToDate.Text.Trim() + "',103) AND ATM_ID='" + ddlTerminalID.SelectedValue + "' ";
                //db.SqlCmd.CommandText = "SELECT CONVERT(DATE,LOAD_DATE,103) LOAD_DATE from RECON_AGENT_C3R_LOAD WHERE CONVERT(DATE,LOAD_DATE,103)>=CONVERT(DATE,'" + txtFromDate.Text.Trim() + "',103) AND CONVERT(DATE,LOAD_DATE,103)<=CONVERT(DATE,'" + txtToDate.Text.Trim() + "',103) AND ATM_ID='" + ddlTerminalID.SelectedValue + "' ";
                db.SqlCmd.CommandText = "SELECT distinct(REPLACE(CONVERT(VARCHAR(9), LOAD_DATE, 6), ' ', '-')) date from RECON_AGENT_C3R_LOAD WHERE FIN_ID='" + Session["FinID"].ToString() + "' AND CONVERT(DATE,LOAD_DATE,103)>=CONVERT(DATE,'" + txtFromDate.Text.Trim() + "',103) AND CONVERT(DATE,LOAD_DATE,103)<=CONVERT(DATE,'" + txtToDate.Text.Trim() + "',103) AND ATM_ID='" + ddlTerminalID.SelectedValue + "' ";

                SqlDataAdapter adaDateFilter = new SqlDataAdapter(db.SqlCmd);
                DataSet ds = new DataSet();
                adaDateFilter.Fill(ds);
                ddlFetchDate.DataSource = ds.Tables[0];
                //ddlFetchDate.DataValueField = "LOAD_DATE";
                //ddlFetchDate.DataTextField = "LOAD_DATE";
                ddlFetchDate.DataValueField = "date";
                ddlFetchDate.DataTextField = "date";
                ddlFetchDate.DataBind();
                ddlFetchDate.Items.Insert(0, new ListItem("--Select--", "0"));

                btnFetch.Enabled = false;
                btnC3RFilter.Enabled = true;
                ddlFetchDate.Enabled = true;
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert(''" + ex.Message + "'');", true);
                return;
            }
            finally
            {
                db.SqlConnectionClose();
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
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
                clearAll();
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    activityLog.Write("C3RScreen -Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }
        private void clearAll()
        {
            btnFetch.Enabled = true;
            btnC3RFilter.Enabled = false;

            txtFromDate.Text = "";
            txtToDate.Text = "";
            ddlTerminalID.SelectedIndex = -1;
            ddlFetchDate.SelectedIndex = -1;

            grvC3RDetails.DataSource = null;
            grvC3RDetails.DataBind();
            grvC3RDetails.Enabled = true;
            grvC3RDetails.SelectedIndex = -1;
        }
        protected void ddlTerminalID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            //ddlTerminalID.SelectedIndex = -1;
            if (ddlTerminalID.SelectedItem.Text.Trim() == "--Select--")
            {
                btnFetch.Enabled = false;
                btnFetch.Visible = false;
            }
            else
            {
                btnFetch.Enabled = true;
                btnFetch.Visible = true;
            }

            ddlFetchDate.Enabled = false;
            //populateTerminalTYPE_Date(txtFromDate.Text.Trim(), txtToDate.Text.Trim());
            //btnFetch.Enabled = true;
            //btnFetch.Visible = true;
        }
        protected void ddlFetchDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            //btnFetch.Enabled = false;
            //btnFetch.Visible = false;
        }

    }
}