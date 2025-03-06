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
    public partial class NetworkwiseDailySettlementStatementProcess : System.Web.UI.Page
    {
        //private string ScreenName = "Settlement Upload Process Page";
        BL_Config_NetworkDailySettlementStatementProcess objNetworkDailySett = new BL_Config_NetworkDailySettlementStatementProcess();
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
                //db.SqlConnectionOpen();
                objNetworkDailySett.Write("NwDailySettleStmt:- Sql Connection Open", Session["LogFileName"].ToString());
                btnNetworkOption.Attributes.Add("onclick", "return confirm('Are You Sure,Do You Want To leave from this page?');");
                btnMap.Attributes.Add("onclick", "return confirm('Are You Sure,Do You Want To Map?');");
                //btnSettlementSave.Attributes.Add("onclick", "return confirm('Are You Sure,Do You Want To Save?');");

                if (!IsPostBack)
                {
                    txtUSDConversionRate.ReadOnly = true;
                    txtNettBIRRAmount.ReadOnly = true;
                    txtAccountNo.ReadOnly = true;
                    txtCode.ReadOnly = true;
                    ddlCreditCurrency.Enabled = false;
                    ddlDebitCurrency.Enabled = false;
                    txtTotalGrossUSDAmount.Text = "0.00";
                    txtTotalGrossBIRRAmount.Text = "0.00";
                    txtUSDConversionRate.Text = "0.00";
                    txtNettBIRRAmount.Text = "0.00";
                    txtAccountNo.Text = "";
                    txtCode.Text = "";
                    txtCount.Text = "0";
                    txtDebit.Text = "0.00";
                    txtCredit.Text = "0.00";
                    GetIP();
                    gridPopulate();
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objNetworkDailySett.Write("NwDailySettleStmt -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnNetworkOption_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                ClearAll();
                lockTextBoxes();
                Response.Redirect("SettlementStatementProcess.aspx");
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objNetworkDailySett.Write("NwDailySettleStmt:- Exception: " + ex.Message, Session["LogFileName"].ToString());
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
            try
            {
                //OPEN CONNECTION 
                //db.SqlConnectionOpen();
                objNetworkDailySett.Write("NwDailySettleStmt:- Sql Connection Open", Session["LogFileName"].ToString());
                ClearAll();
                gridPopulate();
                objNetworkDailySett.Write("Call the Function clearAll(),", Session["LogFileName"].ToString());
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objNetworkDailySett.Write("NwDailySettleStmt:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void chkSelect_Checked(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                //Clear the existing selected row 
                foreach (GridViewRow oldrow in grvNetworkWiseSettlement.Rows)
                {
                    ((RadioButton)oldrow.FindControl("chkSelect")).Checked = false;
                }

                //Set the new selected row
                RadioButton rb = (RadioButton)sender;
                GridViewRow row = (GridViewRow)rb.NamingContainer;
                ((RadioButton)row.FindControl("chkSelect")).Checked = true;

                DataSet netDS = new DataSet();

                GridViewRow grRow;
                for (int i = 0; i < grvNetworkWiseSettlement.Rows.Count; i++)
                {
                    grRow = grvNetworkWiseSettlement.Rows[i];
                    if (((CheckBox)grRow.FindControl("chkSelect")).Checked == true)
                    {
                        txtTotalGrossUSDAmount.Text = grRow.Cells[12].Text.Trim();
                        if ((txtTotalGrossUSDAmount.Text == "&nbsp;") || (txtTotalGrossUSDAmount.Text == "0"))
                        {
                            txtTotalGrossUSDAmount.Text = "0.00";
                        }

                        txtTotalGrossBIRRAmount.Text = grRow.Cells[13].Text.Trim();
                        if ((txtTotalGrossBIRRAmount.Text == "&nbsp;") || (txtTotalGrossBIRRAmount.Text == "0"))
                        {
                            txtTotalGrossBIRRAmount.Text = "0.00";
                        }

                        txtUSDConversionRate.Text = grRow.Cells[14].Text.Trim();
                        if ((txtUSDConversionRate.Text == "&nbsp;") || (txtUSDConversionRate.Text == "0"))
                        {
                            txtUSDConversionRate.Text = "0.00";
                        }

                        lblDescriptText.Text = grRow.Cells[4].Text.Trim();
                        txtCode.Text = grRow.Cells[5].Text.Trim();
                        txtAccountNo.Text = grRow.Cells[6].Text.Trim();
                        txtCount.Text = grRow.Cells[7].Text.Trim();
                        txtDebit.Text = grRow.Cells[8].Text.Trim();
                        ddlDebitCurrency.SelectedValue = grRow.Cells[9].Text.Trim();
                        txtCredit.Text = grRow.Cells[10].Text.Trim();
                        ddlCreditCurrency.SelectedValue = grRow.Cells[11].Text.Trim();
                    }
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objNetworkDailySett.Write("NwDailySettleStmt -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void grvNetworkWiseSettlement_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            lockTextBoxes();
            objNetworkDailySett.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            try
            {
                lblDescriptText.Text = grvNetworkWiseSettlement.Rows[grvNetworkWiseSettlement.SelectedIndex].Cells[3].Text.Trim();
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objNetworkDailySett.Write("NwDailySettleStmt -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void txtUSDConversionRate_TextChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
        }
        public void ClearAll()
        {
            lockTextBoxes();
            objNetworkDailySett.Write("Call the Function lockTextBoxes(),", Session["LogFileName"].ToString());
            txtTotalGrossUSDAmount.Text = "0.00";
            txtTotalGrossBIRRAmount.Text = "0.00";
            txtUSDConversionRate.Text = "0.00";
            txtNettBIRRAmount.Text = "0.00";
            txtAccountNo.Text = "";
            txtCode.Text = "";
            txtCount.Text = "0";
            txtDebit.Text = "0.00";
            txtCredit.Text = "0.00";
            lblDescriptText.Text = "XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX";
            GetIP();
            gridPopulate();
        }
        void lockTextBoxes()
        {
            txtTotalGrossUSDAmount.ReadOnly = true;
            txtTotalGrossBIRRAmount.ReadOnly = true;
            txtUSDConversionRate.ReadOnly = true;
            txtNettBIRRAmount.ReadOnly = true;
            txtAccountNo.ReadOnly = true;
            txtCode.ReadOnly = true;
            txtCount.ReadOnly = true;
            txtDebit.ReadOnly = true;
            txtCredit.ReadOnly = true;
        }
        void unlockTextBoxes()
        {
            txtTotalGrossUSDAmount.ReadOnly = false;
            txtTotalGrossBIRRAmount.ReadOnly = false;
            txtCount.ReadOnly = false;
            txtDebit.ReadOnly = false;
            txtCredit.ReadOnly = false;
        }
        private string GetIP()
        {
            string strHostName = "";
            strHostName = System.Net.Dns.GetHostName();
            IPHostEntry ipEntry = System.Net.Dns.GetHostEntry(strHostName);
            addr = ipEntry.AddressList;
            return addr[addr.Length - 1].ToString();
        }
        protected void btnCalculate_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                if (((txtTotalGrossUSDAmount.Text != "0") && (txtTotalGrossUSDAmount.Text != "0.00")) && ((txtTotalGrossBIRRAmount.Text == "0") || (txtTotalGrossBIRRAmount.Text == "0.00")))
                {
                    txtTotalGrossUSDAmount.Text = "0.00";
                    txtTotalGrossBIRRAmount.Text = "0.00";
                    txtUSDConversionRate.Text = "0.00";
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Cannot Divide by Zero.Please Enter valid Amount...!');", true);
                    txtTotalGrossUSDAmount.Focus();
                    return;
                }

                double USDRate = 0.00;
                if (((txtTotalGrossUSDAmount.Text == "0") || (txtTotalGrossUSDAmount.Text == "0.00")) && ((txtTotalGrossBIRRAmount.Text == "0") || (txtTotalGrossBIRRAmount.Text == "0.00")))
                {
                    USDRate = 0.00;
                }
                else
                {
                    USDRate = Convert.ToDouble((Convert.ToDouble(txtTotalGrossBIRRAmount.Text.Trim())) / (Convert.ToDouble(txtTotalGrossUSDAmount.Text.Trim())));
                    USDRate = Math.Round(USDRate, 10);

                }
                txtUSDConversionRate.Text = USDRate.ToString().Trim();

                if (txtUSDConversionRate.Text == "Infinity")
                {
                    txtTotalGrossUSDAmount.Text = "0.00";
                    txtTotalGrossBIRRAmount.Text = "0.00";
                    txtUSDConversionRate.Text = "0.00";
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Zero Divide by any number is infinity.Please enter valid USD and BIRR Amount...!');", true);
                    txtTotalGrossUSDAmount.Focus();
                    return;
                }
                else if (!txtUSDConversionRate.Text.Contains("."))
                {
                    txtUSDConversionRate.Text = txtUSDConversionRate.Text + ".00";
                }

            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objNetworkDailySett.Write("NwDailySettleStmt:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void txtTotalGrossUSDAmount_TextChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                if (!txtTotalGrossUSDAmount.Text.Contains("."))
                {
                    txtTotalGrossUSDAmount.Text = txtTotalGrossUSDAmount.Text + ".00";
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objNetworkDailySett.Write("NwDailySettleStmt -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void txtTotalGrossBIRRAmount_TextChanged(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                if (!txtTotalGrossBIRRAmount.Text.Contains("."))
                {
                    txtTotalGrossBIRRAmount.Text = txtTotalGrossBIRRAmount.Text + ".00";
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objNetworkDailySett.Write("NwDailySettleStmt -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        public void gridPopulate()
        {
            DataSet ds = objNetworkDailySett.NetworkSettStmt_gridPopulate(HttpContext.Current.Session["FinID"].ToString(), Session["NETWORK_NAME"].ToString().Trim(), Session["SETTLEMENT_DATE"].ToString().Trim(), Session["SETTLEMENT_TYPE"].ToString().Trim());
            ds.Tables[0].TableName = "RECON_SETTLEMENT_ENTRY";
            if (ds.Tables["RECON_SETTLEMENT_ENTRY"].Rows.Count <= 0)
            {
                DataSet ds1 = objNetworkDailySett.NetworkSettStmt_gridPopulate1(HttpContext.Current.Session["FinID"].ToString(), Session["NETWORK_NAME"].ToString().Trim(), Session["SETTLEMENT_DATE"].ToString().Trim(), Session["SETTLEMENT_TYPE"].ToString().Trim(), Session["SETTLEMENT_ENTRYDATE"].ToString().Trim(), addr[0].ToString().Trim());
                grvNetworkWiseSettlement.DataSource = ds1.Tables[0].DefaultView;
                grvNetworkWiseSettlement.DataBind();
                div2.Visible = true;
            }
            else
            {
                grvNetworkWiseSettlement.DataSource = ds.Tables[0].DefaultView;
                grvNetworkWiseSettlement.DataBind();
                div2.Visible = true;
            }
        }

        protected void btnMap_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                GetIP();
                string[] values = new string[50];

                values[0] = Session["FinID"].ToString().Trim();
                values[1] = Session["SETTLEMENT_ENTITYID"].ToString().Trim();
                values[2] = Session["SETTLEMENT_DATE"].ToString().Trim();
                values[3] = Session["SETTLEMENT_ENTRYDATE"].ToString().Trim();
                values[4] = Session["NETWORK_NAME"].ToString().Trim();
                values[5] = lblDescriptText.Text.Trim();
                values[6] = txtCode.Text.Trim();
                values[7] = txtAccountNo.Text.Trim();
                values[8] = txtCount.Text.Trim();
                if (values[8].ToString() == "")
                {
                    values[8] = "0";
                }
                values[9] = txtDebit.Text.Trim();
                if (values[9].ToString() == "")
                {
                    values[9] = "0.00";
                }
                else
                {
                    if (!values[9].ToString().Trim().Contains("."))
                    {
                        values[9] = txtDebit.Text.Trim() + ".00";
                    }
                    else
                    {
                        values[9] = txtDebit.Text.Trim();
                    }
                }
                values[10] = ddlDebitCurrency.SelectedValue.Trim();

                if (values[10].Trim() == "USD")
                {
                    values[10] = "840";
                }
                else
                {
                    values[10] = "230";
                }

                values[11] = txtCredit.Text.Trim();
                if (values[11].ToString() == "")
                {
                    values[11] = "0.00";
                }
                else
                {
                    if (!values[11].ToString().Trim().Contains("."))
                    {
                        values[11] = txtCredit.Text.Trim() + ".00";
                    }
                    else
                    {
                        values[11] = txtCredit.Text.Trim();
                    }
                }
                values[12] = ddlCreditCurrency.SelectedValue.Trim();

                if (values[12].Trim() == "USD")
                {
                    values[12] = "840";
                }
                else
                {
                    values[12] = "230";
                }
                values[13] = txtTotalGrossUSDAmount.Text.Trim();
                if (values[13].ToString() == "")
                {
                    values[13] = "0.00";
                }
                else
                {
                    if (!values[13].ToString().Trim().Contains("."))
                    {
                        values[13] = txtTotalGrossUSDAmount.Text.Trim() + ".00";
                    }
                    else
                    {
                        values[13] = txtTotalGrossUSDAmount.Text.Trim();
                    }
                }
                values[14] = txtTotalGrossBIRRAmount.Text.Trim();
                if (values[14].ToString() == "")
                {
                    values[14] = "0.00";
                }
                else
                {
                    if (!values[14].ToString().Trim().Contains("."))
                    {
                        values[14] = txtTotalGrossBIRRAmount.Text.Trim() + ".00";
                    }
                    else
                    {
                        values[14] = txtTotalGrossBIRRAmount.Text.Trim();
                    }
                }
                values[15] = txtUSDConversionRate.Text.Trim();
                values[16] = Session["UserName"].ToString().Trim();
                values[17] = addr[0].ToString().Trim();
                values[18] = Session["SETTLEMENT_TYPE"].ToString().Trim();

                DataSet NetworkDS = new DataSet();
                GridViewRow grRow;
                //int count = 0;
                for (int i = 0; i < grvNetworkWiseSettlement.Rows.Count; i++)
                {
                    grRow = grvNetworkWiseSettlement.Rows[i];

                    DataSet ds = objNetworkDailySett.NetworkSettStmt_ButtonMap(HttpContext.Current.Session["FinID"].ToString(), Session["NETWORK_NAME"].ToString().Trim(), Session["SETTLEMENT_DATE"].ToString().Trim(), Session["SETTLEMENT_TYPE"].ToString().Trim(), grRow.Cells[4].Text.Trim());
                    ds.Tables[0].TableName = "RECON_SETTLEMENT_ENTRY";
                    if (ds.Tables["RECON_SETTLEMENT_ENTRY"].Rows.Count <= 0)
                    {
                        if (((CheckBox)grRow.FindControl("chkSelect")).Checked == true)
                        {
                            //Query = "INSERT INTO RECON_SETTLEMENT_ENTRY (FIN_ID,ENTITY_ID,SETTLEMENT_DATE,SETTLEMENT_ENTRY_DATE,NETWORK_NAME,SETTLEMENT_DESC,SETTLEMENT_CODE,SETTLEMENT_ACCOUNT,COUNT,DEBIT,DEBIT_CURRENCY,CREDIT,CREDIT_CURRENCY,GROSS_USD_AMOUNT,GROSS_BIRR_AMOUNT,USD_COVERSION_RATE,ENTRY_USERNAME,ENTRY_USERIP,DEVICE_TYPE) VALUES ('" + values[0].Trim() + "','" + values[1].Trim() + "','" + values[2].Trim() + "','" + values[3].Trim() + "','" + values[4].Trim() + "','" + values[5].Trim() + "','" + values[6].Trim() + "','" + values[7].Trim() + "','" + values[8].Trim() + "','" + values[9].Trim() + "','" + values[10].Trim() + "','" + values[11].Trim() + "','" + values[12].Trim() + "','" + values[13].Trim() + "','" + values[14].Trim() + "','" + values[15].Trim() + "','" + values[16].Trim() + "','" + values[17].Trim() + "','" + values[18].Trim() + "')";
                            objNetworkDailySett.NetworkSettStmt_ButtonMapInsert(values[0].Trim(), values[1].Trim(), values[2].Trim(), values[3].Trim(), values[4].Trim(), values[5].Trim(), values[6].Trim(), values[7].Trim(), values[8].Trim(), values[9].Trim(), values[10].Trim(), values[11].Trim(), values[12].Trim(), values[13].Trim(), values[14].Trim(), values[15].Trim(), values[16].Trim(), values[17].Trim(), values[18].Trim());
                        }
                        else
                        {
                            string USDAmt = string.Empty;
                            string BIRRAmt = string.Empty;
                            string USDConv = string.Empty;

                            if (grRow.Cells[12].Text.Trim() == "&nbsp;")
                            {
                                USDAmt = "";
                            }

                            if (grRow.Cells[13].Text.Trim() == "&nbsp;")
                            {
                                BIRRAmt = "";
                            }

                            if (grRow.Cells[14].Text.Trim() == "&nbsp;")
                            {
                                USDConv = "";
                            }
                            //Query = "INSERT INTO RECON_SETTLEMENT_ENTRY (FIN_ID,ENTITY_ID,SETTLEMENT_DATE,SETTLEMENT_ENTRY_DATE,NETWORK_NAME,SETTLEMENT_DESC,SETTLEMENT_CODE,SETTLEMENT_ACCOUNT,COUNT,DEBIT,DEBIT_CURRENCY,CREDIT,CREDIT_CURRENCY,GROSS_USD_AMOUNT,GROSS_BIRR_AMOUNT,USD_COVERSION_RATE,ENTRY_USERNAME,ENTRY_USERIP,DEVICE_TYPE) VALUES ('" + values[0].Trim() + "','" + values[1].Trim() + "','" + values[2].Trim() + "','" + values[3].Trim() + "','" + values[4].Trim() + "','" + grRow.Cells[4].Text.Trim() + "','" + grRow.Cells[5].Text.Trim() + "','" + grRow.Cells[6].Text.Trim() + "','" + grRow.Cells[7].Text.Trim() + "','" + grRow.Cells[8].Text.Trim() + "',CASE WHEN '" + grRow.Cells[9].Text.Trim() + "' LIKE 'USD' THEN '840' ELSE '230' END ,'" + grRow.Cells[10].Text.Trim() + "',CASE WHEN '" + grRow.Cells[11].Text.Trim() + "' LIKE 'USD' THEN '840' ELSE '230' END,'" + USDAmt.Trim() + "','" + BIRRAmt.Trim() + "','" + USDConv.Trim() + "','" + values[16].Trim() + "','" + values[17].Trim() + "','" + values[18].Trim() + "')";
                            //need to check the below mentioned query
                            //objNetworkDailySett.NetworkSettStmt_ButtonMapInsert1(values[0].Trim(), values[1].Trim(), values[2].Trim(), values[3].Trim(), values[4].Trim(),grRow.Cells[4].Text.Trim(),grRow.Cells[5].Text.Trim(),grRow.Cells[6].Text.Trim(),grRow.Cells[7].Text.Trim(),grRow.Cells[8].Text.Trim(),CASE WHEN '" + grRow.Cells[9].Text.Trim() + "' LIKE 'USD' THEN '840' ELSE '230' END ,grRow.Cells[10].Text.Trim(),CASE WHEN '" + grRow.Cells[11].Text.Trim() + "' LIKE 'USD' THEN '840' ELSE '230' END,USDAmt.Trim(),BIRRAmt.Trim(),USDConv.Trim(),values[16].Trim(),values[17].Trim(),values[18].Trim());
                            //objNetworkDailySett.NetworkSettStmt_ButtonMapInsert1(values[0].Trim(), values[1].Trim(), values[2].Trim(), values[3].Trim(), values[4].Trim(),grRow.Cells[4].Text.Trim(),grRow.Cells[5].Text.Trim(),grRow.Cells[6].Text.Trim(),grRow.Cells[7].Text.Trim(),grRow.Cells[8].Text.Trim(),CASE WHEN '" + grRow.Cells[9].Text.Trim() + "' LIKE 'USD' THEN '840' ELSE '230' END ,grRow.Cells[10].Text.Trim(),CASE WHEN '" + grRow.Cells[11].Text.Trim() + "' LIKE 'USD' THEN '840' ELSE '230' END,USDAmt.Trim(),BIRRAmt.Trim(),USDConv.Trim(),values[16].Trim(),values[17].Trim(),values[18].Trim());
                        }
                    }
                    else
                    {
                        if (((CheckBox)grRow.FindControl("chkSelect")).Checked == true)
                        {
                            //Query = "UPDATE RECON_SETTLEMENT_ENTRY SET COUNT='" + values[8].Trim() + "',DEBIT='" + values[9].Trim() + "',CREDIT='" + values[11].Trim() + "',GROSS_USD_AMOUNT='" + values[13].Trim() + "',GROSS_BIRR_AMOUNT='" + values[14].Trim() + "',USD_COVERSION_RATE='" + values[15].Trim() + "',ENTRY_USERNAME='" + values[16].Trim() + "',ENTRY_USERIP='" + values[17].Trim() + "' WHERE FIN_ID='" + Session["FinID"].ToString().Trim() + "' AND NETWORK_NAME='" + Session["NETWORK_NAME"].ToString().Trim() + "' AND SETTLEMENT_DATE='" + Session["SETTLEMENT_DATE"].ToString().Trim() + "' AND DEVICE_TYPE='" + Session["SETTLEMENT_TYPE"].ToString().Trim() + "' AND SETTLEMENT_DESC='" + grRow.Cells[4].Text.Trim() + "'";
                            //db.SqlCmd.CommandText = Query.Trim();
                            //count = db.SqlCmd.ExecuteNonQuery();
                            //db.SqlCommmandDispose();
                            objNetworkDailySett.NetworkSettStmt_ButtonMapUpdate(HttpContext.Current.Session["FinID"].ToString(),Session["NETWORK_NAME"].ToString().Trim(), Session["SETTLEMENT_DATE"].ToString().Trim(), Session["SETTLEMENT_TYPE"].ToString().Trim(), grRow.Cells[4].Text.Trim(),values[8].Trim(),values[9].Trim(),values[11].Trim(),values[13].Trim(),values[14].Trim(),values[15].Trim(),values[16].Trim(),values[17].Trim());
                        }
                    }
                }
                gridPopulate();
                ClearAll();
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objNetworkDailySett.Write("NwDailySettleStmt:- Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
    }
}