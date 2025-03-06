using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data.SqlClient;
using System.Data.OracleClient;
using System.Data;
using Recon_Common;
using Recon_TaskOperations;

namespace StarRecon
{
    public partial class CashTallyingProcess : System.Web.UI.Page
    {
        string Msg = string.Empty;
        BL_Task_CashtallyingProcess ObjCTP = new BL_Task_CashtallyingProcess();
        private string Screen_Name = "Cashtallying Process";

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
                    Session["Suspected"] = "NO";
                    //muvCashTallyingDetail.ActiveViewIndex = Convert.ToInt32(2);
                    GridPopulation();
                    ObjCTP.Write("CASH TALLYING SCREEN", Session["LogFileName"].ToString());
                    ObjCTP.AuditTrail(Session["UserId"].ToString(), Session["UserGroup"].ToString(), ObjCTP.GetScreenID("ManualReconciliation.aspx"), "MR1", "MR1");
                   // TerminlPopulate();
                    ObjCTP.BindTerminalId(cblTerminalID, Session["FinId"].ToString(), Session["UserName"].ToString(), Screen_Name);
                    ObjCTP.BindTerminalId(cblTerminalID2, Session["FinId"].ToString(), Session["UserName"].ToString(), Screen_Name);
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjCTP.Write("CASH TALLYING SCREEN:- -Exception: " + ex.Message, Session["LogFileName"].ToString());

                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        public void EmptyGrid(GridView GV, DataTable DT)
        {
            DT.Rows.Add(DT.NewRow());
            GV.DataSource = DT;
            GV.DataBind();
            int columncount = GV.Rows[0].Cells.Count;
            GV.Rows[0].Cells.Clear();
            GV.Rows[0].Cells.Add(new TableCell());
            GV.Rows[0].Cells[0].ColumnSpan = columncount;
            GV.Rows[0].Cells[0].Text = "No Records Found";
        }
        protected void mnuCashTallying_MenuItemClick(object sender, MenuEventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            //muvCashTallyingDetail.ActiveViewIndex = Convert.ToInt32(e.Item.Value);
            GridPopulation();
        }
        protected void btnFilter_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            if (txtTransactioDate.Text.Trim() == "")
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Select the Transaction date ');", true);
                return;
            }
            GridPopulation();
        }
        protected void grvShortExcess_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        //CUB Flow
        //   protected void btnProcess_Click(object sender, EventArgs e)
        //   {
        //       try
        //       {
        //           string sql;
        //           int i;
        //           string ATMTotal = "";
        //           string[] ATM_Split;
        //           String ATM_ID;
        //           DateTime Acc_Date;
        //           double Succ_Accounted;
        //           String TERMINAL_LOC;
        //           db.SqlConnectionOpen();

        //           if (ddlTerminalID.SelectedItem.ToString() == "All")
        //           {
        //               for (i = 0; i < ddlTerminalID.Items.Count; i++)
        //               {
        //                   ATMTotal = ATMTotal + "," + ddlTerminalID.Items[i].Text.ToString();
        //               }
        //           }
        //           else
        //           {
        //               ATMTotal = ddlTerminalID.SelectedItem.ToString();
        //           }

        //           ATM_Split = ATMTotal.Split(',');

        //           Double GL_PREVIOUS_BALANCE;
        //           Double CASH_LOAD = 0;
        //           Double ATMC_BALANCE_AMOUNT;

        //           //db.SqlCmd.CommandText = "TRUNCATE TABLE RECON_SHORT_EXCESS_TEMP";
        //           //activityLog.Write("ExtractandUpload: on Executing- " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
        //           //db.SqlCmd.ExecuteNonQuery();
        //           //db.SqlCmd.Dispose();

        //           String ATMC_OPENING_DATE_TIME;
        //           String ATMC_CLOSING_DATE_TIME;
        //           String ATMC_CLOSING_BALANCE;
        //           String ATMC_OPENING_BALANCE;
        //           double Amount;
        //           String Qry;

        //           for (i = 2; i < ATM_Split.Length; i++)
        //           {
        //               ATM_ID = ATM_Split[i];
        //               ATMC_OPENING_DATE_TIME = "";
        //               ATMC_CLOSING_DATE_TIME = "";
        //               ATMC_CLOSING_BALANCE = "";
        //               ATMC_OPENING_BALANCE = "";
        //               Amount = 0;
        //               db.SqlCmd.CommandText = "SELECT convert(char,max(ATMC_DATE_TIME),121) ATMC_DATE_TIME FROM RECON_ATM_CASH_BALANCE_TEMP WHERE ATMC_TALIED='Y' AND ATM_ID='" + ATM_ID + "'";
        //               SqlDataReader objReader = db.SqlCmd.ExecuteReader();
        //               if (objReader.Read())
        //               {
        //                   ATMC_OPENING_DATE_TIME = objReader["ATMC_DATE_TIME"].ToString();
        //               }
        //               objReader.Close();

        //               if (ATMC_OPENING_DATE_TIME == "0")
        //               {
        //                   sql = "update RECON_ATM_CASH_BALANCE_TEMP set ATMC_TALIED='Y' where atm_id = '" + ATM_ID + "'";

        //                   db.SqlCmd.CommandText = sql;
        //                   activityLog.Write("ExtractandUpload: on Executing- " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
        //                   db.SqlCmd.ExecuteNonQuery();
        //                   db.SqlCmd.Dispose();
        //                   continue;
        //               }
        //               sql = "SELECT convert(char,max(ATMC_DATE_TIME),121) ATMC_DATE_TIME FROM RECON_ATM_CASH_BALANCE_TEMP WHERE ATM_ID='" + ATM_ID + "'";
        //               db.SqlCmd.CommandText = sql;
        //               objReader = db.SqlCmd.ExecuteReader();
        //               if (objReader.Read())
        //               {
        //                   ATMC_CLOSING_DATE_TIME = objReader["ATMC_DATE_TIME"].ToString();
        //               }
        //               objReader.Close();

        //               if (ATMC_OPENING_DATE_TIME == ATMC_CLOSING_DATE_TIME)
        //               {
        //                   continue;
        //               }
        //               sql = "SELECT ATMC_CLOSING_BALANCE FROM RECON_ATM_CASH_BALANCE_TEMP WHERE ATMC_DATE_TIME = '" + ATMC_OPENING_DATE_TIME + "' AND ATM_ID='" + ATM_ID + "'";
        //               db.SqlCmd.CommandText = sql;
        //               objReader = db.SqlCmd.ExecuteReader();
        //               if (objReader.Read())
        //               {
        //                   ATMC_OPENING_BALANCE = objReader["ATMC_CLOSING_BALANCE"].ToString();
        //               }
        //               objReader.Close();

        //               sql = "SELECT ATMC_CLOSING_BALANCE,ATMC_DATE_TIME FROM RECON_ATM_CASH_BALANCE_TEMP WHERE ATMC_DATE_TIME = '" + ATMC_CLOSING_DATE_TIME + "' AND ATM_ID='" + ATM_ID + "'";
        //               db.SqlCmd.CommandText = sql;
        //               objReader = db.SqlCmd.ExecuteReader();
        //               if (objReader.Read())
        //               {
        //                   ATMC_CLOSING_BALANCE = objReader["ATMC_CLOSING_BALANCE"].ToString();
        //               }
        //               objReader.Close();

        //               sql = "SELECT SUM(CASH_LOAD) CASH_LOAD FROM RECON_TERMINAL_ACCOUNT WHERE ADATE >  '" + ATMC_OPENING_DATE_TIME + "' AND ADATE <= '" + ATMC_CLOSING_DATE_TIME + "' AND terminAL_ID='" + ATM_ID + "'";
        //               db.SqlCmd.CommandText = sql;
        //               objReader = db.SqlCmd.ExecuteReader();
        //               if (objReader.Read())
        //               {
        //                   CASH_LOAD = objReader["CASH_LOAD"].ToString() == "" ? 0 : Convert.ToDouble(objReader["CASH_LOAD"].ToString());
        //                   //CASH_LOAD = Convert.ToDouble((string)(CashLoad["CASH_LOAD"].ToString() == "" ? CashLoad["CASH_LOAD"].ToString() : "0"));
        //               }
        //               objReader.Close();
        ////               update RECON_SWITCH_MATCHED_TEMP_tesing set datetimess = Cast(TRANSACTION_DATE as nvarchar(4000))
        ////+ ' ' + substring(TRANSACTION_TIME, 1, 2) + ':' + substring(TRANSACTION_TIME, 3, 2)
        //// + ':'+ substring(TRANSACTION_TIME, 5, 2)
        ////   + '.0'+ substring(TRANSACTION_TIME, 7, 2)
        //               sql = "SELECT SUM(AMOUNT_SOURCE) AMOUNT FROM SWITCH_HIST_VIEW WHERE TRANSACTION_DATE BETWEEN '" + ATMC_OPENING_DATE_TIME + "' AND '" + ATMC_CLOSING_DATE_TIME + "' AND TERMINAL_ID='" + ATM_ID + "' and SW_RESPONSE_CODE = 0";
        //               //sql = sql + " UNION ALL SELECT SUM(AMOUNT) AMOUNT  FROM recon_mis_txn_PENDING WHERE TXN_date_time BETWEEN TO_DATE('" + ATMC_OPENING_DATE_TIME + "','dd-MM-yy HH24miSS') AND TO_DATE('" + ATMC_CLOSING_DATE_TIME + "','dd-MM-yy HH24miSS') AND ATM_ID='" + ATM_ID + "' AND UPPER(TXN_STATUS) = 'SUCCESS'";

        //               Amount = 0;
        //               db.SqlCmd.CommandText = sql;
        //               objReader = db.SqlCmd.ExecuteReader();
        //               while (objReader.Read())
        //               {
        //                   Amount = objReader["AMOUNT"].ToString() == "" ? 0 : Convert.ToDouble(objReader["AMOUNT"].ToString());
        //                   //Amount =  Amount + Convert.ToDouble(objReader["AMOUNT"].ToString());
        //               }
        //               objReader.Close();
        //               objReader.Dispose();

        //               Double ShortExcessAmt;
        //               String ShortExcessFlag;
        //               ShortExcessAmt = Convert.ToDouble(ATMC_OPENING_BALANCE) + CASH_LOAD - Convert.ToDouble(ATMC_CLOSING_BALANCE) - Convert.ToDouble(Amount);

        //               if (ShortExcessAmt < 0)
        //               {
        //                   ShortExcessFlag = "EXCESS";
        //                   ShortExcessAmt = -ShortExcessAmt;
        //               }
        //               else
        //               {
        //                   ShortExcessFlag = "SHORT";
        //               }

        //               //        sql = "SELECT TERMINAL_LOC FROM RECON_TERMINAL_CONFIG WHERE TERMINAL_ID = '" & ATM_ID & "'"
        //               //        If rsFetch.State = 1 Then rsFetch.Close
        //               //        rsFetch.Open sql, Connect, adOpenDynamic, adLockOptimistic
        //               //        If Not rsFetch.EOF Then
        //               //            TERMINAL_LOC = IIf(rsFetch.Fields(0) <> "", rsFetch.Fields(0), "")
        //               //        Else
        //               //            TERMINAL_LOC = ""
        //               //        End If
        //               //        'ATM_ID,GL_DATE,BRANCH_NAME,FROM_DATE,SHORT_EXCESS_FLAG,AMOUNT
        //               //        'If ShortExcessAmt <> 0 Then

        //               if (ShortExcessAmt != 0)
        //               {
        //                   //sql = "INSERT INTO RECON_SHORT_EXCESS_TEMP values ('" + ATM_ID + "','" +  Acc_Date.ToString() + "','" + TERMINAL_LOC + "',getdate(),'" + ShortExcessFlag + "'," + ShortExcessAmt + ",'N',sysdate,'')";
        //                   sql = "INSERT INTO RECON_SHORT_EXCESS_TEMP values ('" + ATM_ID + "','','',getdate(),'" + ShortExcessFlag + "'," + ShortExcessAmt + ",'N',getdate(),'')";
        //                   db.SqlCmd.CommandText = sql;
        //                   activityLog.Write("ExtractandUpload: on Executing- " + db.SqlCmd.CommandText, Session["LogFileName"].ToString());
        //                   db.SqlCmd.ExecuteNonQuery();
        //                   //Connect.Execute sql
        //               }

        //               //        If ShortExcessAmt = 0 Then
        //               //            Dim SeqNo As String
        //               //            SeqNo = Format(Date, "DDMMYYYY") & getDisputeSeqNo("ATMCSEQ")
        //               //            sql = "UPDATE RECON_ATM_CASH_BALANCE_TEMP SET ATMC_SEQ_NO = '" & SeqNo & "' , ATMC_TALIED = 'Y' where TO_char(ATMC_DATE_TIME,'dd-MON-yy HH24miss') BETWEEN '" & ATMC_OPENING_DATE_TIME & "' AND '" & ATMC_CLOSING_DATE_TIME & "' AND ATM_ID='" & ATM_ID & "'"
        //               //            Call CreateLog(Now, sql)
        //               //            Connect.BeginTrans
        //               //            Connect.Execute sql
        //               //            Connect.CommitTrans
        //               //            sql = "UPDATE RECON_MIS_TXN_PENDING SET ATMC_SEQ_NO = '" & SeqNo & "' , ATMC_TALIED = 'Y' where TO_char(TXN_DATE_TIME,'dd-MON-yy HH24miss') BETWEEN '" & ATMC_OPENING_DATE_TIME & "' AND '" & ATMC_CLOSING_DATE_TIME & "' AND ATM_ID='" & ATM_ID & "'"
        //               //            Call CreateLog(Now, sql)
        //               //            Connect.BeginTrans
        //               //            Connect.Execute sql
        //               //            Connect.CommitTrans
        //               //            sql = "UPDATE RECON_MIS_TXN_MATCHED SET ATMC_SEQ_NO = '" & SeqNo & "' , ATMC_TALIED = 'Y' where TO_char(TXN_DATE_TIME,'dd-MON-yy HH24miss') BETWEEN '" & ATMC_OPENING_DATE_TIME & "' AND '" & ATMC_CLOSING_DATE_TIME & "' AND ATM_ID='" & ATM_ID & "'"
        //               //            Call CreateLog(Now, sql)
        //               //            Connect.BeginTrans
        //               //            Connect.Execute sql
        //               //            Connect.CommitTrans
        //               //        End If

        //           }

        //           //Call GRIDPOPULATE

        //       }
        //       catch (Exception ex)
        //       {
        //           if (!ex.Message.Contains("Thread was being aborted"))
        //           {
        //               activityLog.Write("MR:- Exception: " + ex.Message, Session["LogFileName"].ToString());
        //           }
        //       }
        //       finally
        //       {
        //           db.SqlConnectionClose();
        //           activityLog.Write("MR:- Sql Connection Closed", Session["LogFileName"].ToString());
        //       }
        //   }
        protected void btnProcess_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                if (txtProcessFromDate.Text.Trim() == "" && txtProcessToDate.Text.Trim() == "")
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Select the process date ');", true);
                    return;
                }
                //Need to uncommented below commented
                for (int cntFiles = 0; cntFiles < cblTerminalID.Items.Count; cntFiles++)
                {
                    if (cblTerminalID.Items[cntFiles].Selected == true)
                    {

                        lblMsg.Text = ObjCTP.CashTallying(txtProcessFromDate.Text, txtProcessToDate.Text, cblTerminalID.Items[cntFiles].ToString());

                    }
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjCTP.Write("CASH TALLYING SCREEN:- -Exception: " + ex.Message, Session["LogFileName"].ToString());

                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnShow_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                if (txtStartDate.Text.Trim() == "" || txtEndDate.Text.Trim() == "")
                {
                    grvShortExcess.DataSource = null;
                    grvShortExcess.DataBind();
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Select the Start and End date ');", true);
                    return;
                }
                string atmIDs = "";
                for (int cntFiles = 0; cntFiles < cblTerminalID2.Items.Count; cntFiles++)
                {
                    if (cblTerminalID2.Items[cntFiles].Selected == true)
                    {
                        atmIDs = atmIDs + ",'" + cblTerminalID2.Items[cntFiles].Text + "'";
                    }
                }
                if (atmIDs == "")
                {
                    grvShortExcess.DataSource = null;
                    grvShortExcess.DataBind();
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Select the ATM ID ');", true);
                    return;
                }


                List<string> CTStatus = (from item in cblShortExcess.Items.Cast<ListItem>()
                                           where item.Selected
                                           select item.Value).ToList();
                string Status =   string.Join(",", CTStatus);
                ObjCTP.GridCashtallyingStatus(grvShortExcess, atmIDs.Substring(1), Status, txtStartDate.Text, txtEndDate.Text);
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ObjCTP.Write("CASH TALLYING SCREEN:- -Exception: " + ex.Message, Session["LogFileName"].ToString());

                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void TerminlPopulate()
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDataReader drTerminal = ObjCTP.Oracle_TerminlPopulate(HttpContext.Current.Session["FinID"].ToString(), Screen_Name);
                ddlTxtStatusTerminalID.Items.Clear();
                ddlTxtStatusTerminalID.Items.Add(new ListItem("All", "All"));
                while (drTerminal.Read() == true)
                {
                    ddlTxtStatusTerminalID.Items.Add(new ListItem(drTerminal["TERMINAL_NAME"].ToString(), drTerminal["TERMINAL_ID"].ToString()));
                    cblTerminalID.Items.Add(new ListItem(drTerminal["TERMINAL_NAME"].ToString(), drTerminal["TERMINAL_ID"].ToString()));
                    cblTerminalID2.Items.Add(new ListItem(drTerminal["TERMINAL_NAME"].ToString(), drTerminal["TERMINAL_ID"].ToString()));
                }
                drTerminal.Dispose();
                drTerminal.Close();
                ObjCTP.Write("MR: Remarks Population Completed...", Session["LogFileName"].ToString());
            }
            else
            {
                SqlDataReader drTerminal = ObjCTP.TerminlPopulate(HttpContext.Current.Session["FinID"].ToString(), Screen_Name);
                ddlTxtStatusTerminalID.Items.Clear();
                ddlTxtStatusTerminalID.Items.Add(new ListItem("All", "All"));
                while (drTerminal.Read() == true)
                {
                    ddlTxtStatusTerminalID.Items.Add(new ListItem(drTerminal["TERMINAL_NAME"].ToString(), drTerminal["TERMINAL_ID"].ToString()));
                    cblTerminalID.Items.Add(new ListItem(drTerminal["TERMINAL_NAME"].ToString(), drTerminal["TERMINAL_ID"].ToString()));
                    cblTerminalID2.Items.Add(new ListItem(drTerminal["TERMINAL_NAME"].ToString(), drTerminal["TERMINAL_ID"].ToString()));
                }
                drTerminal.Dispose();
                drTerminal.Close();
                ObjCTP.Write("MR: Remarks Population Completed...", Session["LogFileName"].ToString());
            }
        }
        protected void GridPopulation()
        {
            if (ajaxTabContainer.ActiveTabIndex == 1)
            {
               
            }
            //if (Session["UserName"] == null)
            //{
            //    Session.Abandon();
            //    Response.Redirect("Default.aspx");
            //    return;
            //}
            //string sql = "";
            //if (muvCashTallyingDetail.ActiveViewIndex == 0)
            //{
            //    if (txtStartDate.Text.Trim() != "" && txtEndDate.Text.Trim() != "")
            //    {
            //        sql = "SELECT ATM_ID,BUSINESS_DATE,TRMINAL_Time,O_BALANCE,CASH_LOAD,C_BALANCE,REFERENCE_NO,SUCCESS_TXN_AMT,SUCCESS_TXN_CNT,SUSPECT_TXN_AMT,SUSPECT_TXN_CNT,FAILURE_TXN_AMT,FAILURE_TXN_CNT,GL_BALANCE,SHART_EXCESS,STATUS FROM RECON_TERMINAL_DETAIL";
            //        sql = sql + " where BUSINESS_DATE between convert(date,'" + txtStartDate.Text + "',103) and convert(date,'" + txtEndDate.Text + "',103) and fin_id = '" + Session["FinID"].ToString() + "'";

            //        string atmIDs = "";
            //        for (int cntFiles = 0; cntFiles < cblTerminalID2.Items.Count; cntFiles++)
            //        {
            //            if (cblTerminalID2.Items[cntFiles].Selected == true)
            //            {
            //                atmIDs = atmIDs + ",'" + cblTerminalID2.Items[cntFiles].Text + "'";
            //            }
            //        }
            //        if (atmIDs != "")
            //        {
            //            sql = sql + " and ATM_ID in (" + atmIDs.Substring(1) + ")";
            //        }
            //        else
            //        {
            //            //ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Select the ATM ID ');", true);
            //            return;
            //        }
            //        if (cblShortExcess.Items[0].Selected == true && cblShortExcess.Items[1].Selected == false)
            //        {
            //            sql = sql + " and STATUS = 'EXCESS'";
            //        }
            //        if (cblShortExcess.Items[0].Selected == false && cblShortExcess.Items[1].Selected == true)
            //        {
            //            sql = sql + " and STATUS = 'SHORT'";
            //        }
            //        sql = sql + " order by ATM_ID,BUSINESS_DATE";

            //        db.SqlFillDataSet(sql);
            //        if (db.SqlDS.Tables[0].Rows.Count > 0)
            //        {
            //            grvShortExcess.DataSource = db.SqlDS.Tables[0].DefaultView;
            //            grvShortExcess.DataBind();
            //        }
            //        else
            //        {
            //            EmptyGrid(grvShortExcess, db.SqlDS.Tables[0]);
            //        }
            //    }
            //}
            //else if (muvCashTallyingDetail.ActiveViewIndex == 2)
            //{
            //    sql = "SELECT ATM_ID,BUSINESS_DATE,TRMINAL_Time,O_BALANCE,CASH_LOAD,C_BALANCE,REFERENCE_NO,SUCCESS_TXN_AMT,SUCCESS_TXN_CNT,SUSPECT_TXN_AMT,SUSPECT_TXN_CNT,FAILURE_TXN_AMT,FAILURE_TXN_CNT,GL_BALANCE,SHART_EXCESS,STATUS FROM RECON_TERMINAL_DETAIL WHERE 1=2";
            //    db.SqlFillDataSet(sql);
            //    if (db.SqlDS.Tables[0].Rows.Count > 0)
            //    {
            //        grvShortExcess.DataSource = db.SqlDS.Tables[0].DefaultView;
            //        grvShortExcess.DataBind();
            //    }
            //    else
            //    {
            //        EmptyGrid(grvShortExcess, db.SqlDS.Tables[0]);
            //    }
            //}
            //else if (muvCashTallyingDetail.ActiveViewIndex == 1)
            //{
            //    string where;
            //    if (txtTransactioDate.Text.Trim() != "")
            //    {
            //        where = " and transaction_date =  convert(date,'" + txtTransactioDate.Text + "',103)";
            //    }
            //    else
            //    {
            //        return;
            //    }
            //    if (ddlTxtStatusTerminalID.SelectedValue != "All")
            //    {
            //        where = where + " and TERMINAL_ID = '" + ddlTxtStatusTerminalID.SelectedValue + "'";
            //    }
            //    if (txtPan.Text.Trim() != "")
            //    {
            //        where = where + " and pan = '" + txtPan.Text + "'";
            //    }
            //    if (txtRefNum.Text.Trim() != "")
            //    {
            //        where = where + " and refnum = '" + txtRefNum.Text + "'";
            //    }
            //    if (txnAmount.Text.Trim() != "")
            //    {
            //        where = where + " and AMOUNT_SOURCE = '" + txnAmount.Text + "'";
            //    }

            //    //Suspected transactions On as case 1
            //    sql = "select FIN_ID,ENTITY_ID,MESSAGE_TYPE_INDICATOR,NETWORK_NAME,TRANSACTION_DATE,TRANSACTION_TIME,PAN,TRACE_NUMBER,REFNUM,TERMINAL_ID,AMOUNT_SOURCE,SW_RESPONSE_CODE,TXN_SETTLED_DATE,TBL_NAME,TRANSACTION_ID  from SWITCH_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and  SW_REVERSAL_CODE is null and sw_response_code in (0,1)";
            //    sql = sql + " and NETWORK_NAME = '" + Session["FinName"].ToString() + "'";
            //    sql = sql + " and ACQ_ISS_FLAG = 'I'";
            //    sql = sql + " and ((STATUS2 = 'M' and STATUS4  is null) or (STATUS2 = 'M' and STATUS4  is null and ej_response_code in (0,1)))";
            //    sql = sql + where;
            //    //Suspected transactions on us case 2
            //    sql = sql + " union all ";
            //    sql = sql + "select FIN_ID,ENTITY_ID,MESSAGE_TYPE_INDICATOR,NETWORK_NAME,TRANSACTION_DATE,TRANSACTION_TIME,PAN,TRACE_NUMBER,REFNUM,TERMINAL_ID,AMOUNT_SOURCE,SW_RESPONSE_CODE,TXN_SETTLED_DATE,TBL_NAME,TRANSACTION_ID  from SWITCH_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and  SW_REVERSAL_CODE is null and sw_response_code not in (0,1)";
            //    sql = sql + " and NETWORK_NAME = '" + Session["FinName"].ToString() + "'";
            //    sql = sql + " and ACQ_ISS_FLAG = 'I'";
            //    sql = sql + " and STATUS2  is null and STATUS4 = 'M'";
            //    sql = sql + " and ej_response_code in (0,1)";
            //    sql = sql + where;
            //    //Suspected transactions on us case 3
            //    sql = sql + " union all ";
            //    sql = sql + "select FIN_ID,ENTITY_ID,MESSAGE_TYPE_INDICATOR,NETWORK_NAME,TRANSACTION_DATE,TRANSACTION_TIME,PAN,TRACE_NUMBER,REFNUM,TERMINAL_ID,AMOUNT_SOURCE,SW_RESPONSE_CODE,TXN_SETTLED_DATE,TBL_NAME,TRANSACTION_ID  from SWITCH_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and  SW_REVERSAL_CODE is null and sw_response_code in (0,1)";
            //    sql = sql + " and NETWORK_NAME = '" + Session["FinName"].ToString() + "'";
            //    sql = sql + " and ACQ_ISS_FLAG = 'I'";
            //    sql = sql + " and STATUS2 = 'M' and STATUS4 = 'M'";
            //    sql = sql + " and ej_response_code not in (0,1)";
            //    sql = sql + where;
            //    //Suspected transactions Off us case 1
            //    sql = sql + " union all ";
            //    sql = sql + "select FIN_ID,ENTITY_ID,MESSAGE_TYPE_INDICATOR,NETWORK_NAME,TRANSACTION_DATE,TRANSACTION_TIME,PAN,TRACE_NUMBER,REFNUM,TERMINAL_ID,AMOUNT_SOURCE,SW_RESPONSE_CODE,TXN_SETTLED_DATE,TBL_NAME,TRANSACTION_ID  from SWITCH_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and  SW_REVERSAL_CODE is null and sw_response_code in (0,1)";
            //    sql = sql + " and NETWORK_NAME <> '" + Session["FinName"].ToString() + "'";
            //    sql = sql + " and ACQ_ISS_FLAG = 'A'";
            //    sql = sql + " and ((STATUS2 = 'M' and STATUS4  is null) or (STATUS2 = 'M' and STATUS4  is null and ej_response_code in (0,1)))";
            //    sql = sql + where;
            //    //Suspected transactions Off us case 2
            //    sql = sql + " union all ";
            //    sql = sql + "select FIN_ID,ENTITY_ID,MESSAGE_TYPE_INDICATOR,NETWORK_NAME,TRANSACTION_DATE,TRANSACTION_TIME,PAN,TRACE_NUMBER,REFNUM,TERMINAL_ID,AMOUNT_SOURCE,SW_RESPONSE_CODE,TXN_SETTLED_DATE,TBL_NAME,TRANSACTION_ID  from SWITCH_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and  SW_REVERSAL_CODE is null and sw_response_code not in (0,1)";
            //    sql = sql + " and NETWORK_NAME <> '" + Session["FinName"].ToString() + "'";
            //    sql = sql + " and ACQ_ISS_FLAG = 'A'";
            //    sql = sql + " and STATUS1  is null and STATUS3  is null and STATUS4 = 'M'";
            //    sql = sql + " and ej_response_code in (0,1)";
            //    sql = sql + where;
            //    //Suspected transactions Off us case 3
            //    sql = sql + " union all ";
            //    sql = sql + "select FIN_ID,ENTITY_ID,MESSAGE_TYPE_INDICATOR,NETWORK_NAME,TRANSACTION_DATE,TRANSACTION_TIME,PAN,TRACE_NUMBER,REFNUM,TERMINAL_ID,AMOUNT_SOURCE,SW_RESPONSE_CODE,TXN_SETTLED_DATE,TBL_NAME,TRANSACTION_ID  from SWITCH_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and SW_REVERSAL_CODE is null and sw_response_code in (0,1)";
            //    sql = sql + " and NETWORK_NAME <> '" + Session["FinName"].ToString() + "'";
            //    sql = sql + " and ACQ_ISS_FLAG = 'A'";
            //    sql = sql + " and STATUS1 = 'M' and STATUS2 = 'M' and STATUS4 = 'M'";
            //    sql = sql + " and ej_response_code not in (0,1)";
            //    sql = sql + where;

            //    //Suspected transactions Acquire Mem Res code is null
            //    sql = sql + " union all ";
            //    sql = sql + "select FIN_ID,ENTITY_ID,MESSAGE_TYPE_INDICATOR,NETWORK_NAME,TRANSACTION_DATE,TRANSACTION_TIME,PAN,TRACE_NUMBER,REFNUM,TERMINAL_ID,AMOUNT_SOURCE,SW_RESPONSE_CODE,TXN_SETTLED_DATE,TBL_NAME,TRANSACTION_ID from SWITCH_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and SW_REVERSAL_CODE is null and sw_response_code in (0,1)";
            //    sql = sql + " and NETWORK_NAME <> '" + Session["FinName"].ToString() + "'";
            //    sql = sql + " and ACQ_ISS_FLAG = 'A'";
            //    sql = sql + " and STATUS1 = 'M' and STATUS2 = 'M' and STATUS3 = 'M' and STATUS4 = 'M'";
            //    sql = sql + " and ej_response_code in (0,1) and MEM_RESPONSE_CODE is null";
            //    sql = sql + where;

            //    //NOT ACCOUNTED 1
            //    sql = sql + " union all ";
            //    sql = sql + "select FIN_ID,ENTITY_ID,MESSAGE_TYPE_INDICATOR,NETWORK_NAME,TRANSACTION_DATE,TRANSACTION_TIME,PAN,TRACE_NUMBER,REFNUM,TERMINAL_ID,AMOUNT_SOURCE,SW_RESPONSE_CODE,TXN_SETTLED_DATE,TBL_NAME,TRANSACTION_ID  from SWITCH_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and SW_REVERSAL_CODE is null and sw_response_code in (0,1)";
            //    sql = sql + " and NETWORK_NAME <> '" + Session["FinName"].ToString() + "'";
            //    sql = sql + " and ACQ_ISS_FLAG = 'A'";
            //    sql = sql + " and STATUS1 IS NULL and STATUS2 = 'M' and STATUS4 = 'M'";
            //    sql = sql + " and ej_response_code in (0,1) and MEM_RESPONSE_CODE is null";
            //    sql = sql + where;

            //    //NOT ACCOUNTED 2
            //    sql = sql + " union all ";
            //    sql = sql + "select FIN_ID,ENTITY_ID,MESSAGE_TYPE_INDICATOR,NETWORK_NAME,TRANSACTION_DATE,TRANSACTION_TIME,PAN,TRACE_NUMBER,REFNUM,TERMINAL_ID,AMOUNT_SOURCE,SW_RESPONSE_CODE,TXN_SETTLED_DATE,TBL_NAME,TRANSACTION_ID  from SWITCH_HIST_VIEW WHERE fin_id = '" + Session["FinID"].ToString() + "' and sw_response_code in (0,1)";
            //    sql = sql + " and NETWORK_NAME <> '" + Session["FinName"].ToString() + "'";
            //    sql = sql + " and ACQ_ISS_FLAG = 'A'";
            //    sql = sql + " AND STATUS1 = 'M' and STATUS4 = 'M'";
            //    sql = sql + " and ej_response_code in (0,1) ";
            //    sql = sql + " and SW_REVERSAL_CODE IS NOT NULL AND HOST_REVERSAL_CODE IS NULL AND MESSAGE_TYPE_INDICATOR = '210'";
            //    sql = sql + where;

            //    db.SqlFillDataSet(sql);
            //    grvTxn.Columns[14].Visible = true;
            //    grvTxn.Columns[15].Visible = true;
            //    if (db.SqlDS.Tables[0].Rows.Count > 0)
            //    {
            //        grvTxn.DataSource = db.SqlDS.Tables[0].DefaultView;
            //        grvTxn.DataBind();
            //    }
            //    else
            //    {
            //        EmptyGrid(grvTxn, db.SqlDS.Tables[0]);
            //    }
            //    grvTxn.Columns[14].Visible = false;
            //    grvTxn.Columns[15].Visible = false;
            //}
        }
        protected void ajaxTabContainer_ActiveTabChanged(object sender, EventArgs e)
        {
            if (ajaxTabContainer.ActiveTabIndex == 0)
            {
                lockTextBoxes();
            }
            else if (ajaxTabContainer.ActiveTabIndex == 0)
            {
                lockTextBoxes();
            }
            else
            {
                lockTextBoxes();
            }
        }
        private void lockTextBoxes()
        {
            if (ajaxTabContainer.ActiveTabIndex == 0)
            {
                //txtBIC.ReadOnly = true;
                //txtBankName.ReadOnly = true;
                //txtAliasName.ReadOnly = true;
                //txtDesc.ReadOnly = true;
            }
            if (ajaxTabContainer.ActiveTabIndex == 1)
            {
                //ddlBName.Enabled = false;
                //txtBaIC.ReadOnly = true;
                //txtAlName.ReadOnly = true;
                //txtBinNum.ReadOnly = true;
            }

            if (ajaxTabContainer.ActiveTabIndex == 2)
            {
                //ddlMapBName.Enabled = false;
                //ddlMapNWName.Enabled = false;
            }
        }
    }
}