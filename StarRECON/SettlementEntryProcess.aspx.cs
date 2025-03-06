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
using System.Drawing;
using System.Text.RegularExpressions;


namespace StarRecon
{
    public partial class SettlementEntryProcess : System.Web.UI.Page
    {
        //private string ScreenName = "Settlement Manual Entry Process";
        BL_Config_SettlementManualEntryProcess objSettManEntryProc = new BL_Config_SettlementManualEntryProcess();
        string Msg = string.Empty;
        //string PageName = "";
        string enn_id = string.Empty;
        string finn_id = string.Empty;
        string sett_dt = string.Empty;
        string finnal_amt = string.Empty;
        string enn_name = string.Empty;

        
        //========================================FUNCTIONS===========================
        //========================Added by Saranya B on 17-DEC-2010 for Get the Fee and Service tax Values=====================
        //====================================================================================
        //=====Working Condition Source Start Here
        //====================================================================================
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Server.Transfer("Default.aspx");
            }
            try
            {
                //DB.SqlConnectionOpen();
                //btnSave.Attributes.Add("onclick", "return confirm(//" + msgConfig.GetXMLValues("SSOP_MSG_1") + "//);");
                //btnReconStatus.Attributes.Add("onclick", "return confirm(//" + msgConfig.GetXMLValues("SSOP_MSG_1") + "//);");

                //////"onclick", "openPopUp('PopUp.aspx')"
                //////lnkCHBKOFFUS.Attributes.Add("onclick", "javascript:return OpenPopup()");
                ////lnkCHBKOFFUS.Attributes.Add("onclick", "javascript:return OpenPopup()");
                ////lnkCHBKONUS.Attributes.Add("onclick", "javascript:return OpenPopup()");
                ////lnkDOFFUS.Attributes.Add("onclick", "javascript:return OpenPopup()");
                ////lnkDONUS.Attributes.Add("onclick", "javascript:return OpenPopup()");
                ////lnkCOFFUS.Attributes.Add("onclick", "javascript:return OpenPopup()");
                ////lnkCONUS.Attributes.Add("onclick", "javascript:return OpenPopup()");
                ////lnkROFFUS.Attributes.Add("onclick", "javascript:return OpenPopup()");
                ////lnkRONUS.Attributes.Add("onclick", "javascript:return OpenPopup()");
                enn_name = "";
                enn_id = "";
                finn_id = "";
                sett_dt = "";
                finnal_amt = "";
                enn_name = Session["SS_Entity_Name"].ToString().Trim();
                enn_id = Session["SS_Entity_ID"].ToString().Trim();
                finn_id = Session["FinID"].ToString().Trim();
                sett_dt = Session["SS_Settle_Date"].ToString().Trim();
                finnal_amt = Session["SS_Final_Amount"].ToString().Trim();
                if (!IsPostBack)
                {
                    //ent_name =" + ddlEntityName.SelectedItem.Text.Trim() + "&ent_id=" + ENTITY_ID.Trim() + "&settle_date=" + txtSettleDate.Text.Trim() +"&final_amount=" + final_amount.Trim());

                    //entity_name = Session["SS_Entity_Name"].ToString().Trim();
                    //entity_id = Session["SS_Entity_ID"].ToString().Trim();
                    //finn_id = Session["FinID"].ToString().Trim();
                    //settle_date = Session["SS_Settle_Date"].ToString().Trim();
                    //final_amount = Session["SS_Final_Amount"].ToString().Trim();
                    //enn_name = Request.QueryString["ent_name"].ToString().Trim();
                    //enn_id = Request.QueryString["ent_id"].ToString().Trim();
                    //finn_id = Request.QueryString["fin_id"].ToString().Trim();
                    //sett_dt = Request.QueryString["settle_date"].ToString().Trim();
                    //finnal_amt = Request.QueryString["final_amount"].ToString().Trim();

                    objSettManEntryProc.Write("Settlement Statement Entry Screen", Session["LogFileName"].ToString());
                    objSettManEntryProc.AuditTrail(finn_id, Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Settlement Statement Entry", "Settlement Statement Entry Screen");

                    fldVISA.Disabled = true;

                    lblTile.Text = "";
                    lblTile.Text = "Daily Settlement Statement For - " + enn_name.Trim();
                    //lblHead.Text = enn_name.Trim() + "  -  Daily Settlement Statement For " + Session["BankName"].ToString().Trim() + " as on " + sett_dt.Trim();
                    lblHead.Text = enn_name.Trim() + "  -  Daily Settlement Statement For UCO as on " + sett_dt.Trim();
                    disableFld();

                    txtTotalFinalAmount.Text = finnal_amt.Trim();
                    if (txtTotalFinalAmount.Text.Trim() == "")
                    {
                        txtTotalFinalAmount.Text = "0.00";
                    }
                    txtTotalFinalAmount.Text = Convert.ToDecimal(txtTotalFinalAmount.Text.Trim()).ToString();
                    if ((txtTotalFinalAmount.Text != "") && (txtTotalFinalAmount.Text != "0.00"))
                    {
                        enableFld();
                        //Need to uncomment below find() function
                        Find();
                    }
                    else
                    {
                        disableFld();
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please enter the final amount....!');", true);
                        txtTotalFinalAmount.Focus();
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objSettManEntryProc.Write("SettlementManualEntryProcess -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        private string Exec_Query_fetchAutoReconDispute(string sqlQry, string QrySub, string dispute_type)
        {
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                string returnVal = "";
                //DB.SqlConnectionOpen();
                //DB.SqlCmd.CommandText = sqlQry + QrySub + dispute_type;
                //SqlDataReader drExecQry = DB.SqlCmd.ExecuteReader();
                OracleDataReader drExecQry = objSettManEntryProc.Oracle_Exec_Query_fetchAutoReconDispute(sqlQry, QrySub, dispute_type);
                if (drExecQry.Read())
                {
                    returnVal = drExecQry["TOT_COUNT"].ToString().Trim() + "," + drExecQry["TOT_CLAIM_AMT"].ToString().Trim();
                }
                drExecQry.Dispose();
                drExecQry.Close();
                //DB.SqlCommmandDispose();
                return returnVal;
            }
            else
            {
                string returnVal = "";
                //DB.SqlConnectionOpen();
                //DB.SqlCmd.CommandText = sqlQry + QrySub + dispute_type;
                //SqlDataReader drExecQry = DB.SqlCmd.ExecuteReader();
                SqlDataReader drExecQry = objSettManEntryProc.Exec_Query_fetchAutoReconDispute(sqlQry, QrySub, dispute_type);
                if (drExecQry.Read())
                {
                    returnVal = drExecQry["TOT_COUNT"].ToString().Trim() + "," + drExecQry["TOT_CLAIM_AMT"].ToString().Trim();
                }
                drExecQry.Dispose();
                drExecQry.Close();
                //DB.SqlCommmandDispose();
                return returnVal;
            }
        }
        protected void btnReconStatus_Click(object sender, EventArgs e)
        {
            try
            {
                string sqlQury = "", sqlQuryAcq = "", sqlQuryIss = "", visa_process_type = "", resultVal = "";
                string[] splitResultVal;
                decimal wdlAmtDiff = 0, RwdlAmtDiff = 0, AmtDiff = 0;

                sqlQuryAcq = objSettManEntryProc.btnReconStatus_Click_Select_sqlQury(sqlQury, enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), enn_name.Trim());
                sqlQuryIss = objSettManEntryProc.btnReconStatus_Click_Select_sqlQuryIss(sqlQuryIss, HttpContext.Current.Session["FinID"].ToString(),sett_dt.Trim(),enn_name.Trim(),enn_id.Trim());
                sqlQuryAcq = objSettManEntryProc.btnReconStatus_Click_Select_sqlQuryAcq(sqlQuryAcq, HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), enn_name.Trim(), enn_id.Trim());

                if (enn_name.Trim() == "VISA")
                {
                    visa_process_type = "";
                    if (rblTransactionType.Items[0].Selected == true)
                    {
                        visa_process_type = " AND (INTL_DOM_FLAG = '8' OR INTL_DOM_FLAG IS NULL)";
                    }
                    else if (rblTransactionType.Items[1].Selected == true)
                    {
                        visa_process_type = " AND INTL_DOM_FLAG = '0'";
                    }
                }

                //ISSUER
                resultVal = Exec_Query_fetchAutoReconDispute(sqlQury, sqlQuryIss, visa_process_type);
                if (resultVal.Contains(",") == true)
                {
                    splitResultVal = resultVal.Split(',');

                    txtRIssCount.Text = splitResultVal[0].ToString().Trim();
                    txtRIssDAmt.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtRIssCAmt.Text = "0.00";
                }
                else
                {
                    txtRIssCount.Text = "0";
                    txtRIssDAmt.Text = "0.00";
                    txtRIssCAmt.Text = "0.00";
                }

                //ACQUIRER
                resultVal = Exec_Query_fetchAutoReconDispute(sqlQury, sqlQuryAcq, visa_process_type);
                if (resultVal.Contains(",") == true)
                {
                    splitResultVal = resultVal.Split(',');

                    txtRAcqCount.Text = splitResultVal[0].ToString().Trim();
                    txtRAcqCAmt.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtRAcqDAmt.Text = "0.00";
                }
                else
                {
                    txtRAcqCount.Text = "0";
                    txtRAcqCAmt.Text = "0.00";
                    txtRAcqDAmt.Text = "0.00";
                }

                lblFSettleDispAmount.Text = "Final Settlement Amount                :         0.00";
                wdlAmtDiff = 0;
                txtRFinalDAmt.Text = "0.00";
                txtRFinalCAmt.Text = "0.00";

                if (Convert.ToDecimal(txtRAcqCAmt.Text.Trim()) < Convert.ToDecimal(txtRIssDAmt.Text.Trim()))
                {
                    txtRFinalDAmt.Text = Convert.ToDecimal(Convert.ToDecimal(txtRIssDAmt.Text.Trim()) - Convert.ToDecimal(txtRAcqCAmt.Text.Trim())).ToString("#0.00");
                    wdlAmtDiff = Convert.ToDecimal(txtRFinalDAmt.Text.Trim());
                    lblFSettleDispAmount.Text = "Final Settlement Amount - (Payable)    :        " + txtRFinalDAmt.Text.Trim();
                }
                else if (Convert.ToDecimal(txtRAcqCAmt.Text.Trim()) > Convert.ToDecimal(txtRIssDAmt.Text.Trim()))
                {
                    txtRFinalCAmt.Text = Convert.ToDecimal(Convert.ToDecimal(txtRAcqCAmt.Text.Trim()) - Convert.ToDecimal(txtRIssDAmt.Text.Trim())).ToString("#0.00");
                    wdlAmtDiff = Convert.ToDecimal(txtRFinalCAmt.Text.Trim());
                    lblFSettleDispAmount.Text = "Final Settlement Amount - (Receivable) :        " + txtRFinalCAmt.Text.Trim();
                }
                else
                {
                    lblFSettleDispAmount.Text = "Final Settlement Amount                :         0.00";
                }

                //wdlAmtDiff = Format(wdlAmtDiff, "0.00")
                AmtDiff = 0;
                RwdlAmtDiff = 0;
                if (Convert.ToDecimal(txtDIssWDLAmt.Text.Trim()) > Convert.ToDecimal(txtCAcqWDLAmt.Text.Trim()))
                {
                    RwdlAmtDiff = Convert.ToDecimal(txtDIssWDLAmt.Text.Trim()) - Convert.ToDecimal(txtCAcqWDLAmt.Text.Trim());
                }
                else
                {
                    RwdlAmtDiff = Convert.ToDecimal(txtCAcqWDLAmt.Text.Trim()) - Convert.ToDecimal(txtDIssWDLAmt.Text.Trim());
                }

                if ((Convert.ToDecimal(txtRIssDAmt.Text.Trim()) != Convert.ToDecimal(txtDIssWDLAmt.Text.Trim())) || (Convert.ToDecimal(txtRAcqCAmt.Text.Trim()) != Convert.ToDecimal(txtCAcqWDLAmt.Text.Trim())))
                {
                    lblstatus.ForeColor = Color.Red;

                    if ((RwdlAmtDiff != 0) && (wdlAmtDiff != 0))
                    {
                        if (RwdlAmtDiff > wdlAmtDiff)
                        {
                            AmtDiff = RwdlAmtDiff - wdlAmtDiff;
                        }
                        else
                        {
                            AmtDiff = wdlAmtDiff - RwdlAmtDiff;
                        }
                    }
                    lblstatus.Text = "Mismatch Found : " + AmtDiff;
                }
                else
                {
                    lblstatus.Text = "Matched...!";
                }

                fetchAutoReconDispute();
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objSettManEntryProc.Write("SettlementManualEntryProcess -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnEntityOption_Click(object sender, EventArgs e)
        {
            //Response.Redirect("SettlementCheckOption.aspx");
            Response.Redirect("SettlementCheckOptionProcess.aspx");
        }
        protected void btnClearAll_Click(object sender, EventArgs e)
        {
            clearAll();
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearAll();
        }
        private void clearAll()
        {
            //Acquirer BI Approved Fee
            txtTAcqBIAF.Text = "0";
            txtDAcqBIAF.Text = "0.00";
            txtCAcqBIAF.Text = "0.00";

            //Acquirer BI Approved Fee - Service Tax
            txtTAcqBIAFS.Text = "0";
            txtDAcqBIAFS.Text = "0.00";
            txtCAcqBIAFS.Text = "0.00";

            //Acquirer BI Declined
            txtTAcqBIDeclined.Text = "0";
            txtDAcqBIDeclined.Text = "0.00";
            txtCAcqBIDeclined.Text = "0.00";

            //Acquirer WDL Approved Fee
            txtTAcqWDLAF.Text = "0";
            txtDAcqWDLAF.Text = "0.00";
            txtCAcqWDLAF.Text = "0.00";

            //Acquirer WDL Approved Fee - Service Tax
            txtTAcqWDLAFS.Text = "0";
            txtDAcqWDLAFS.Text = "0.00";
            txtCAcqWDLAFS.Text = "0.00";

            //Acquirer WDL Declined
            txtTAcqWDLDeclined.Text = "0";
            txtDAcqWDLDeclined.Text = "0.00";
            txtCAcqWDLDeclined.Text = "0.00";

            //Acquirer WDL Transaction Amount
            txtTAcqWDLAmt.Text = "0";
            txtDAcqWDLAmt.Text = "0.00";
            txtCAcqWDLAmt.Text = "0.00";

            //Issuer BI Approved Fee
            txtTIssBIAF.Text = "0";
            txtDIssBIAF.Text = "0.00";
            txtCIssBIAF.Text = "0.00";

            //Issuer BI Approved Fee - Service Tax
            txtTIssBIAFS.Text = "0";
            txtDIssBIAFS.Text = "0.00";
            txtCIssBIAFS.Text = "0.00";

            //Issuer BI Approved Switching Fee
            txtTIssBIASF.Text = "0";
            txtDIssBIASF.Text = "0.00";
            txtCIssBIASF.Text = "0.00";

            //Issuer BI Approved Switching Fee - Service Tax
            txtTIssBIASFS.Text = "0";
            txtDIssBIASFS.Text = "0.00";
            txtCIssBIASFS.Text = "0.00";

            //Issuer BI Declined
            txtTIssBIDeclined.Text = "0";
            txtDIssBIDeclined.Text = "0.00";
            txtCIssBIDeclined.Text = "0.00";

            //Issuer BI Declined Switching Fee
            txtTIssBIDeclinedSF.Text = "0";
            txtDIssBIDeclinedSF.Text = "0.00";
            txtCIssBIDeclinedSF.Text = "0.00";

            //Issuer WDL Approved Fee
            txtTIssWDLAF.Text = "0";
            txtDIssWDLAF.Text = "0.00";
            txtCIssWDLAF.Text = "0.00";

            //Issuer WDL Approved Fee - Service Tax
            txtTIssWDLAFS.Text = "0";
            txtDIssWDLAFS.Text = "0.00";
            txtCIssWDLAFS.Text = "0.00";

            //Issuer WDL Approved Switching Fee
            txtTIssWDLAFSF.Text = "0";
            txtDIssWDLAFSF.Text = "0.00";
            txtCIssWDLAFSF.Text = "0.00";

            //Issuer WDL Approved Switching Fee - Service Tax
            txtTIssWDLAFSFT.Text = "0";
            txtDIssWDLAFSFT.Text = "0.00";
            txtCIssWDLAFSFT.Text = "0.00";

            //Issuer WDL Declined
            txtTIssWDLDeclined.Text = "0";
            txtDIssWDLDeclined.Text = "0.00";
            txtCIssWDLDeclined.Text = "0.00";

            //Issuer WDL Declined Switching Fee
            txtTIssWDLDeclinedSF.Text = "0";
            txtDIssWDLDeclinedSF.Text = "0.00";
            txtCIssWDLDeclinedSF.Text = "0.00";

            //Issuer WDL Transaction Amount
            txtTIssWDLAmt.Text = "0";
            txtDIssWDLAmt.Text = "0.00";
            txtCIssWDLAmt.Text = "0.00";

            //Settlement Charges
            txtDSettlechrg.Text = "0.00";
            txtCSettlechrg.Text = "0.00";

            //Issuer/Acquirer Sub Totals
            txtDSubTotal.Text = "0.00";
            txtCSubTotal.Text = "0.00";

            //Settlement Amount
            txtDSettleAmount.Text = "0.00";
            txtCSettleAmount.Text = "0.00";

            //Net Adjusted Amount
            txtDAdjAmount.Text = "0.00";
            txtCAdjAmount.Text = "0.00";

            //Net Adjusted Fee with Tax
            txtDNAFWT.Text = "0.00";
            txtCNAFWT.Text = "0.00";

            //Net Debit Adjustment Switching Fee with Tax
            txtDNetAdjFeeTax.Text = "0.00";
            txtCNetAdjFeeTax.Text = "0.00";

            //Final Settlement Amount
            txtDfinalSettleAmount.Text = "0.00";
            txtCfinalSettleAmount.Text = "0.00";

            //Chargeback On-Us
            txtTChrgbckOnUsAmount.Text = "0";
            txtDChrgbckOnUsAmount.Text = "0.00";
            txtCChrgbckOnUsAmount.Text = "0.00";

            //Chargeback Off-Us
            txtTChrgbckOffUsAmount.Text = "0";
            txtDChrgbckOffUsAmount.Text = "0.00";
            txtCChrgbckOffUsAmount.Text = "0.00";

            //Debit Adjustment On-Us
            txtTDebitAdjOnUsAmount.Text = "0";
            txtDDebitAdjOnUsAmount.Text = "0.00";
            txtCDebitAdjOnUsAmount.Text = "0.00";

            //Debit Adjustment Off-Us
            txtTDebitAdjOffUsAmount.Text = "0";
            txtDDebitAdjOffUsAmount.Text = "0.00";
            txtCDebitAdjOffUsAmount.Text = "0.00";

            //Credit Adjustment On-Us
            txtTCreditAdjOnUsAmount.Text = "0";
            txtDCreditAdjOnUsAmount.Text = "0.00";
            txtCCreditAdjOnUsAmount.Text = "0.00";

            //Credit Adjustment Off-Us
            txtTCreditAdjOffUsAmount.Text = "0";
            txtDCreditAdjOffUsAmount.Text = "0.00";
            txtCCreditAdjOffUsAmount.Text = "0.00";

            //Representment Adjustment On-Us
            txtTReprstOnUsAmount.Text = "0";
            txtDReprstOnUsAmount.Text = "0.00";
            txtCReprstOnUsAmount.Text = "0.00";

            //Representment Adjustment Off-Us
            txtTReprstOffUsAmount.Text = "0";
            txtDReprstOffUsAmount.Text = "0.00";
            txtCReprstOffUsAmount.Text = "0.00";

            //DISPUTE
            txtdispCount.Text = "0";
            txtdispDebit.Text = "0.00";
            txtdispCredit.Text = "0.00";

            //Visa Reimbursement Acquirer Fees
            txtVisaDReimburAcquirer.Text = "0.00";
            txtVisaCReimburAcquirer.Text = "0.00";

            //Visa Reimbursement Issuer Fees
            txtVisaDReimburIssuer.Text = "0.00";
            txtVisaCReimburIssuer.Text = "0.00";

            //Visa Reimbursement Other Fees
            txtVisaDReimburOther.Text = "0.00";
            txtVisaCReimburOther.Text = "0.00";

            //Visa Acquirer Charges
            txtVisaDVChrgAcquirer.Text = "0.00";
            txtVisaCVChrgAcquirer.Text = "0.00";

            //Visa Issuer Charges
            txtVisaDVChrgIssuer.Text = "0.00";
            txtVisaCVChrgIssuer.Text = "0.00";

            //Visa Other Charges
            txtVisaDVChrgOther.Text = "0.00";
            txtVisaCVChrgOther.Text = "0.00";

            //Interchange Issuer
            txtVisaCntInterIssuer.Text = "0";
            txtVisaDInterIssuer.Text = "0.00";
            txtVisaCInterIssuer.Text = "0.00";

            //Interchange Acquirer
            txtVisaCntInterAcquirer.Text = "0";
            txtVisaDInterAcquirer.Text = "0.00";
            txtVisaCInterAcquirer.Text = "0.00";

            //Interchange Other
            txtVisaCntInterOther.Text = "0";
            txtVisaDInterOther.Text = "0.00";
            txtVisaCInterOther.Text = "0.00";

            //============To save the Auto settlement Details==========================
            lblFSettleDispAmount.Text = "Final Settlement Amount";
            //Reconciliation Settlement
            //Acquirer WDL Transaction Amount
            txtRAcqCount.Text = "0";
            txtRAcqDAmt.Text = "0.00";
            txtRAcqCAmt.Text = "0.00";

            //Issuer WDL Transaction Amount
            txtRIssCount.Text = "0";
            txtRIssDAmt.Text = "0.00";
            txtRIssCAmt.Text = "0.00";

            //Final Settlement
            txtRFinalDAmt.Text = "0.00";
            txtRFinalCAmt.Text = "0.00";

            //Status
            lblstatus.Text = "";

            //Dispute Adjusment
            //Chargeback On-Us
            txtChrgBckOnUs.Text = "0";
            txtRDChrgbckOnUsAmount.Text = "0.00";
            txtRCChrgbckOnUsAmount.Text = "0.00";

            //Chargeback Off-Us
            txtChrgBckOffUs.Text = "0";
            txtRDChrgbckOffUsAmount.Text = "0.00";
            txtRCChrgbckOffUsAmount.Text = "0.00";

            //Credit Adjusment On-us
            txtCreditAdjOnUs.Text = "0";
            txtRDCreditAdjOnUsAmount.Text = "0.00";
            txtRCCreditAdjOnUsAmount.Text = "0.00";

            //Credit Adjusment Off-us
            txtCreditAdjOffUs.Text = "0";
            txtRDCreditAdjOffUsAmount.Text = "0.00";
            txtRCCreditAdjOffUsAmount.Text = "0.00";

            //Debit Adjusment On-us
            txtDebitAdjOnUs.Text = "0";
            txtRDDebitAdjOnUsAmount.Text = "0.00";
            txtRCDebitAdjOnUsAmount.Text = "0.00";

            //Debit Adjusment Off-us
            txtDebitAdjOffUs.Text = "0";
            txtRDDebitAdjOffUsAmount.Text = "0.00";
            txtRCDebitAdjOffUsAmount.Text = "0.00";

            //Representment Adjusment On-us
            txtReprstAdjOnUs.Text = "0";
            txtRDReprstOnUsAmount.Text = "0.00";
            txtRCReprstOnUsAmount.Text = "0.00";

            //Representment Adjusment Off-us
            txtReprstAdjOffUs.Text = "0";
            txtRDReprstOffUsAmount.Text = "0.00";
            txtRCReprstOffUsAmount.Text = "0.00";
            //==========================================================================================================

            //For Mark up value
            txtVisaDMMarkup.Text = "0.00";
            txtVisaCMMarkup.Text = "0.00";

            /////////////txtCTCBBatchNo.Text = "0";    

            txtTotDReimbAmt.Text = "0.00";
            txtTotCReimbAmt.Text = "0.00";

            txtTotDVisaCharge.Text = "0.00";
            txtTotCVisaCharge.Text = "0.00";

            //Interchange total
            txtVisaCntInterTotal.Text = "0";
            txtTotDInterAmt.Text = "0.00";
            txtTotCInterAmt.Text = "0.00";
        }
        private void ReconStmntClearAll()
        {
            //Recon Statement - Acquirer Total Amount
            //    lblAcqTotalAmount = "0.00"
            //    //Recon Statement - Issuer Total Amount
            //    lblIssuerTotalAmount = "0.00"
            //    //Recon Statement - Final Total Amount
            //    lblFinalAmount = "0.00"

            //Recon Statement - Chargeback On Us
            txtRDChrgbckOnUsAmount.Text = "0.00";
            txtRCChrgbckOnUsAmount.Text = "0.00";

            //Recon Statement - Chargeback Off Us
            txtRDChrgbckOffUsAmount.Text = "0.00";
            txtRCChrgbckOffUsAmount.Text = "0.00";

            //Recon Statement - Debit Adj On Us
            txtRDDebitAdjOnUsAmount.Text = "0.00";
            txtRCDebitAdjOnUsAmount.Text = "0.00";

            //Recon Statement - Debit Adj Off Us
            txtRDDebitAdjOffUsAmount.Text = "0.00";
            txtRCDebitAdjOffUsAmount.Text = "0.00";

            //Recon Statement - Credit Adj On Us
            txtRDCreditAdjOnUsAmount.Text = "0.00";
            txtRCCreditAdjOnUsAmount.Text = "0.00";

            //Recon Statement - Debit Adj Off Us
            txtRDCreditAdjOffUsAmount.Text = "0.00";
            txtRCCreditAdjOffUsAmount.Text = "0.00";

            //Recon Statement - Representment Adj On Us
            txtRDReprstOnUsAmount.Text = "0.00";
            txtRCReprstOnUsAmount.Text = "0.00";

            //Recon Statement - Representment Adj Off Us
            txtRDReprstOffUsAmount.Text = "0.00";
            txtRCReprstOffUsAmount.Text = "0.00";
        }
        protected void lnkCHBKONUS_Click(object sender, EventArgs e)
        {
            //string sql = "";
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDataReader drFetchGridRec = objSettManEntryProc.Oracle_lnkCHBKONUS_Click(enn_name, sett_dt, enn_id, HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim());
                    if (drFetchGridRec.Read())
                    {
                        Session["SS_Query"] = "";
                        //Session["SS_Query"] = sql + "^CHBKONUS";
                        Session["SS_Query"] = objSettManEntryProc.Oracle_lnkCHBKONUS_Click(enn_name, sett_dt, enn_id, HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim()) + "^CHBKONUS";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('No Records Found...!!!');", true);
                        drFetchGridRec.Dispose();
                        drFetchGridRec.Close();
                        Session["SS_Query"] = "";
                        return;
                    }
                    drFetchGridRec.Dispose();
                    drFetchGridRec.Close();
                }
                else
                {
                    SqlDataReader drFetchGridRec = objSettManEntryProc.lnkCHBKONUS_Click(enn_name, sett_dt, enn_id, HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim());
                    if (drFetchGridRec.Read())
                    {
                        Session["SS_Query"] = "";
                        //Session["SS_Query"] = sql + "^CHBKONUS";
                        Session["SS_Query"] = objSettManEntryProc.lnkCHBKONUS_Click(enn_name, sett_dt, enn_id, HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim()) + "^CHBKONUS";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('No Records Found...!!!');", true);
                        drFetchGridRec.Dispose();
                        drFetchGridRec.Close();
                        Session["SS_Query"] = "";
                        return;
                    }
                    drFetchGridRec.Dispose();
                    drFetchGridRec.Close();
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objSettManEntryProc.Write("SettlementManualEntryProcess -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void lnkCHBKOFFUS_Click(object sender, EventArgs e)
        {
            //string sql = "";
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDataReader drFetchGridRec = objSettManEntryProc.Oracle_lnkCHBKOFFUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim());
                    if (drFetchGridRec.Read())
                    {
                        Session["SS_Query"] = "";
                        //Session["SS_Query"] = sql + "^CHBKOFFUS";
                        Session["SS_Query"] = objSettManEntryProc.Oracle_lnkCHBKOFFUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim()) + "^CHBKOFFUS";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('No Records Found...!!!');", true);
                        drFetchGridRec.Dispose();
                        drFetchGridRec.Close();
                        Session["SS_Query"] = "";
                        return;
                    }
                    drFetchGridRec.Dispose();
                    drFetchGridRec.Close();
                }
                else
                {
                    SqlDataReader drFetchGridRec = objSettManEntryProc.lnkCHBKOFFUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim());
                    if (drFetchGridRec.Read())
                    {
                        Session["SS_Query"] = "";
                        //Session["SS_Query"] = sql + "^CHBKOFFUS";
                        Session["SS_Query"] = objSettManEntryProc.lnkCHBKOFFUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim()) + "^CHBKOFFUS";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('No Records Found...!!!');", true);
                        drFetchGridRec.Dispose();
                        drFetchGridRec.Close();
                        Session["SS_Query"] = "";
                        return;
                    }
                    drFetchGridRec.Dispose();
                    drFetchGridRec.Close();
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objSettManEntryProc.Write("SettlementManualEntryProcess -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void lnkDONUS_Click(object sender, EventArgs e)
        {
            //string sql = "";
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDataReader drFetchGridRec = objSettManEntryProc.Oracle_lnkDONUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim());
                    if (drFetchGridRec.Read())
                    {
                        Session["SS_Query"] = "";
                        //Session["SS_Query"] = sql + "^DONUS";
                        Session["SS_Query"] = objSettManEntryProc.Oracle_lnkDONUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim()) + "^DONUS";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('No Records Found...!!!');", true);
                        drFetchGridRec.Dispose();
                        drFetchGridRec.Close();
                        Session["SS_Query"] = "";
                        return;
                    }
                    drFetchGridRec.Dispose();
                    drFetchGridRec.Close();
                }
                else
                {
                    SqlDataReader drFetchGridRec = objSettManEntryProc.lnkDONUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim());
                    if (drFetchGridRec.Read())
                    {
                        Session["SS_Query"] = "";
                        //Session["SS_Query"] = sql + "^DONUS";
                        Session["SS_Query"] = objSettManEntryProc.lnkDONUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim()) + "^DONUS";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('No Records Found...!!!');", true);
                        drFetchGridRec.Dispose();
                        drFetchGridRec.Close();
                        Session["SS_Query"] = "";
                        return;
                    }
                    drFetchGridRec.Dispose();
                    drFetchGridRec.Close();
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objSettManEntryProc.Write("SettlementManualEntryProcess -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void lnkDOFFUS_Click(object sender, EventArgs e)
        {
            //string sql = "";
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDataReader drFetchGridRec = objSettManEntryProc.Oracle_lnkDOFFUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim());
                    if (drFetchGridRec.Read())
                    {
                        Session["SS_Query"] = "";
                        //Session["SS_Query"] = sql + "^DOFFUS";
                        Session["SS_Query"] = objSettManEntryProc.Oracle_lnkDOFFUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim()) + "^DOFFUS";
                        Session["SS_Query"] = "";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('No Records Found...!!!');", true);
                        drFetchGridRec.Dispose();
                        drFetchGridRec.Close();
                        return;
                    }
                    drFetchGridRec.Dispose();
                    drFetchGridRec.Close();
                }
                else
                {
                    SqlDataReader drFetchGridRec = objSettManEntryProc.lnkDOFFUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim());
                    if (drFetchGridRec.Read())
                    {
                        Session["SS_Query"] = "";
                        //Session["SS_Query"] = sql + "^DOFFUS";
                        Session["SS_Query"] = objSettManEntryProc.lnkDOFFUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim()) + "^DOFFUS";
                        Session["SS_Query"] = "";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('No Records Found...!!!');", true);
                        drFetchGridRec.Dispose();
                        drFetchGridRec.Close();
                        return;
                    }
                    drFetchGridRec.Dispose();
                    drFetchGridRec.Close();
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objSettManEntryProc.Write("SettlementManualEntryProcess -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void lnkCONUS_Click(object sender, EventArgs e)
        {
            //string sql = "";
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDataReader drFetchGridRec = objSettManEntryProc.Oracle_lnkCONUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim());
                    if (drFetchGridRec.Read())
                    {
                        Session["SS_Query"] = "";
                        //Session["SS_Query"] = sql + "^CONUS";
                        Session["SS_Query"] = objSettManEntryProc.Oracle_lnkCONUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim()) + "^CONUS";
                        Session["SS_Query"] = "";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('No Records Found...!!!');", true);
                        drFetchGridRec.Dispose();
                        drFetchGridRec.Close();
                        return;
                    }
                    drFetchGridRec.Dispose();
                    drFetchGridRec.Close();
                }
                else
                {
                    SqlDataReader drFetchGridRec = objSettManEntryProc.lnkCONUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim());
                    if (drFetchGridRec.Read())
                    {
                        Session["SS_Query"] = "";
                        //Session["SS_Query"] = sql + "^CONUS";
                        Session["SS_Query"] = objSettManEntryProc.lnkCONUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim()) + "^CONUS";
                        Session["SS_Query"] = "";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('No Records Found...!!!');", true);
                        drFetchGridRec.Dispose();
                        drFetchGridRec.Close();
                        return;
                    }
                    drFetchGridRec.Dispose();
                    drFetchGridRec.Close();
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objSettManEntryProc.Write("SettlementManualEntryProcess -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void lnkCOFFUS_Click(object sender, EventArgs e)
        {
            //string sql = "";
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDataReader drFetchGridRec = objSettManEntryProc.Oracle_lnkCOFFUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim());
                    if (drFetchGridRec.Read())
                    {
                        Session["SS_Query"] = "";
                        //Session["SS_Query"] = sql + "^COFFUS";
                        Session["SS_Query"] = objSettManEntryProc.Oracle_lnkCOFFUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim()) + "^COFFUS";
                        Session["SS_Query"] = "";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('No Records Found...!!!');", true);
                        drFetchGridRec.Dispose();
                        drFetchGridRec.Close();
                        return;
                    }
                    drFetchGridRec.Dispose();
                    drFetchGridRec.Close();
                }
                else
                {
                    SqlDataReader drFetchGridRec = objSettManEntryProc.lnkCOFFUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim());
                    if (drFetchGridRec.Read())
                    {
                        Session["SS_Query"] = "";
                        //Session["SS_Query"] = sql + "^COFFUS";
                        Session["SS_Query"] = objSettManEntryProc.lnkCOFFUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim()) + "^COFFUS";
                        Session["SS_Query"] = "";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('No Records Found...!!!');", true);
                        drFetchGridRec.Dispose();
                        drFetchGridRec.Close();
                        return;
                    }
                    drFetchGridRec.Dispose();
                    drFetchGridRec.Close();
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objSettManEntryProc.Write("SettlementManualEntryProcess -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void lnkRONUS_Click(object sender, EventArgs e)
        {
            //string sql = "";
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDataReader drFetchGridRec = objSettManEntryProc.Oracle_lnkRONUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim());
                    if (drFetchGridRec.Read())
                    {
                        Session["SS_Query"] = "";
                        //Session["SS_Query"] = sql + "^RONUS";
                        Session["SS_Query"] = objSettManEntryProc.Oracle_lnkRONUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim()) + "^RONUS";
                        Session["SS_Query"] = "";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('No Records Found...!!!');", true);
                        drFetchGridRec.Dispose();
                        drFetchGridRec.Close();
                        return;
                    }
                    drFetchGridRec.Dispose();
                    drFetchGridRec.Close();
                }
                else
                {
                    SqlDataReader drFetchGridRec = objSettManEntryProc.lnkRONUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim());
                    if (drFetchGridRec.Read())
                    {
                        Session["SS_Query"] = "";
                        //Session["SS_Query"] = sql + "^RONUS";
                        Session["SS_Query"] = objSettManEntryProc.lnkRONUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim()) + "^RONUS";
                        Session["SS_Query"] = "";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('No Records Found...!!!');", true);
                        drFetchGridRec.Dispose();
                        drFetchGridRec.Close();
                        return;
                    }
                    drFetchGridRec.Dispose();
                    drFetchGridRec.Close();
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objSettManEntryProc.Write("SettlementManualEntryProcess -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void lnkROFFUS_Click(object sender, EventArgs e)
        {
            //string sql = "";
            try
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDataReader drFetchGridRec = objSettManEntryProc.Oracle_lnkROFFUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim());
                    if (drFetchGridRec.Read())
                    {
                        Session["SS_Query"] = "";
                        //Session["SS_Query"] = sql + "^ROFFUS";
                        Session["SS_Query"] = objSettManEntryProc.Oracle_lnkROFFUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim()) + "^ROFFUS";
                        Session["SS_Query"] = "";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('No Records Found...!!!');", true);
                        drFetchGridRec.Dispose();
                        drFetchGridRec.Close();
                        return;
                    }
                    drFetchGridRec.Dispose();
                    drFetchGridRec.Close();
                }
                else
                {
                    SqlDataReader drFetchGridRec = objSettManEntryProc.lnkROFFUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim());
                    if (drFetchGridRec.Read())
                    {
                        Session["SS_Query"] = "";
                        //Session["SS_Query"] = sql + "^ROFFUS";
                        Session["SS_Query"] = objSettManEntryProc.lnkROFFUS_Click(enn_name.Trim(), sett_dt.Trim(), enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), txtCTCBBatchNo.Text.Trim()) + "^ROFFUS";
                        Session["SS_Query"] = "";
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('No Records Found...!!!');", true);
                        drFetchGridRec.Dispose();
                        drFetchGridRec.Close();
                        return;
                    }
                    drFetchGridRec.Dispose();
                    drFetchGridRec.Close();
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objSettManEntryProc.Write("SettlementManualEntryProcess -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }

        private void getFeeServiceTax(string transaction_type)
        {
            string tab_Name = "";
            decimal Others_IssFees = 0, Others_AcqFees = 0, Others_ServiceTax = 0, Others_BalIssFees = 0, Others_BalAcqFees = 0;

            Others_IssFees = 0;
            Others_AcqFees = 0;
            Others_ServiceTax = 0;
            Others_BalIssFees = 0;
            Others_BalAcqFees = 0;

            tab_Name = "RECON_FEE_CONFIG";

            //fee_date = CheckStartdate("RECON_OTH_FEE");

            //TO CALCULATE FEE AMOUNT
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDataReader drFeeAndTaxCal = objSettManEntryProc.Oracle_getFeeServiceTax(tab_Name, enn_id, finn_id, transaction_type);
                if (drFeeAndTaxCal.Read())
                {
                    Others_IssFees = Convert.ToDecimal(drFeeAndTaxCal["ISS_AMT"].ToString());
                    Others_AcqFees = Convert.ToDecimal(drFeeAndTaxCal["ACQ_AMT"].ToString());
                    Others_ServiceTax = Convert.ToDecimal(drFeeAndTaxCal["SERVICE_TAX"].ToString());
                    Others_BalIssFees = Convert.ToDecimal(drFeeAndTaxCal["BE_ISS"].ToString());
                    Others_BalAcqFees = Convert.ToDecimal(drFeeAndTaxCal["BE_ACQ"].ToString());
                }
                drFeeAndTaxCal.Dispose();
                drFeeAndTaxCal.Close();
            }
            else
            {
                SqlDataReader drFeeAndTaxCal = objSettManEntryProc.getFeeServiceTax(tab_Name, enn_id, finn_id, transaction_type);
                if (drFeeAndTaxCal.Read())
                {
                    Others_IssFees = Convert.ToDecimal(drFeeAndTaxCal["ISS_AMT"].ToString());
                    Others_AcqFees = Convert.ToDecimal(drFeeAndTaxCal["ACQ_AMT"].ToString());
                    Others_ServiceTax = Convert.ToDecimal(drFeeAndTaxCal["SERVICE_TAX"].ToString());
                    Others_BalIssFees = Convert.ToDecimal(drFeeAndTaxCal["BE_ISS"].ToString());
                    Others_BalAcqFees = Convert.ToDecimal(drFeeAndTaxCal["BE_ACQ"].ToString());
                }
                drFeeAndTaxCal.Dispose();
                drFeeAndTaxCal.Close();
            }

            Session["Others_IssFees"] = "";
            Session["Others_AcqFees"] = "";
            Session["Others_ServiceTax"] = "";
            Session["Others_BalIssFees"] = "";
            Session["Others_BalAcqFees"] = "";

            Session["Others_IssFees"] = Others_IssFees;
            Session["Others_AcqFees"] = Others_AcqFees;
            Session["Others_ServiceTax"] = Others_ServiceTax;
            Session["Others_BalIssFees"] = Others_BalIssFees;
            Session["Others_BalAcqFees"] = Others_BalAcqFees;
        }
        private DateTime CheckStartdate(string Table_Name)
        {
            string txn_date = "";
            DateTime greDate = DateTime.Now;

            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                //CHECK FOR THE DATE PRESENT
                OracleDataReader drCheckDate = objSettManEntryProc.Oracle_CheckStartdate(Table_Name, enn_id, finn_id, sett_dt);
                if (drCheckDate.Read())
                {
                    greDate = Convert.ToDateTime(drCheckDate["FEE_DATE"].ToString());
                    drCheckDate.Dispose();
                    drCheckDate.Close();
                    return greDate;
                }
                drCheckDate.Close();
                drCheckDate.Dispose();

                //CHECK FOR THE LESSER DATE PRESENT
                OracleDataReader drLesserDate = objSettManEntryProc.Oracle_CheckStartdate_LesserDate(Table_Name, enn_id, finn_id, sett_dt);
                while (drLesserDate.Read())
                {
                    txn_date = txn_date + "," + Convert.ToDateTime(drCheckDate["FEE_DATE"].ToString());
                }
                drLesserDate.Close();
                drLesserDate.Dispose();

                txn_date = txn_date.Substring(1, txn_date.Length);
                if (txn_date.Contains(","))
                {
                    string[] txnSplit = txn_date.Split(',');

                    for (int txnDateCnt = 0; txnDateCnt < txnSplit.Length; txnDateCnt++)
                    {
                        if (txnDateCnt == 0)
                        {
                            greDate = Convert.ToDateTime(txnSplit[txnDateCnt].ToString());
                        }
                        else
                        {
                            if (greDate < Convert.ToDateTime(txnSplit[txnDateCnt].ToString()))
                            {
                                greDate = Convert.ToDateTime(txnSplit[txnDateCnt].ToString());
                            }
                        }
                    }
                    return greDate;
                }
                return greDate;
            }
            else
            {
                //CHECK FOR THE DATE PRESENT
                SqlDataReader drCheckDate = objSettManEntryProc.CheckStartdate(Table_Name, enn_id, finn_id, sett_dt);
                if (drCheckDate.Read())
                {
                    greDate = Convert.ToDateTime(drCheckDate["FEE_DATE"].ToString());
                    drCheckDate.Dispose();
                    drCheckDate.Close();
                    return greDate;
                }
                drCheckDate.Close();
                drCheckDate.Dispose();

                //CHECK FOR THE LESSER DATE PRESENT
                SqlDataReader drLesserDate = objSettManEntryProc.CheckStartdate_LesserDate(Table_Name, enn_id, finn_id, sett_dt);
                while (drLesserDate.Read())
                {
                    txn_date = txn_date + "," + Convert.ToDateTime(drCheckDate["FEE_DATE"].ToString());
                }
                drLesserDate.Close();
                drLesserDate.Dispose();

                txn_date = txn_date.Substring(1, txn_date.Length);
                if (txn_date.Contains(","))
                {
                    string[] txnSplit = txn_date.Split(',');

                    for (int txnDateCnt = 0; txnDateCnt < txnSplit.Length; txnDateCnt++)
                    {
                        if (txnDateCnt == 0)
                        {
                            greDate = Convert.ToDateTime(txnSplit[txnDateCnt].ToString());
                        }
                        else
                        {
                            if (greDate < Convert.ToDateTime(txnSplit[txnDateCnt].ToString()))
                            {
                                greDate = Convert.ToDateTime(txnSplit[txnDateCnt].ToString());
                            }
                        }
                    }
                    return greDate;
                }
                return greDate;
            }
        }

        private void dispDebitTxt()
        {
            decimal SumDAmt = 0;

            if (enn_name.Trim() == "CASH TREE")
            {
                txtSumDAmt.Text = "0.00";
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDataReader drGetTotDisputeAmt = objSettManEntryProc.Oracle_dispDebitTxt(enn_id, finn_id, txtCTCBBatchNo.Text.Trim(), sett_dt);
                    while (drGetTotDisputeAmt.Read())
                    {
                        SumDAmt = Convert.ToDecimal(txtSumDAmt.Text) + Convert.ToDecimal(drGetTotDisputeAmt["DEBIT"].ToString().Trim());
                    }
                    drGetTotDisputeAmt.Dispose();
                    drGetTotDisputeAmt.Close();
                }
                else
                {
                    SqlDataReader drGetTotDisputeAmt = objSettManEntryProc.dispDebitTxt(enn_id, finn_id, txtCTCBBatchNo.Text.Trim(), sett_dt);
                    while (drGetTotDisputeAmt.Read())
                    {
                        SumDAmt = Convert.ToDecimal(txtSumDAmt.Text) + Convert.ToDecimal(drGetTotDisputeAmt["DEBIT"].ToString().Trim());
                    }
                    drGetTotDisputeAmt.Dispose();
                    drGetTotDisputeAmt.Close();
                }

                SumDAmt = SumDAmt + Convert.ToDecimal(txtdispDebit.Text.Trim());
                txtSumDAmt.Text = SumDAmt.ToString().Trim();
                txtSumDAmt.Text = Convert.ToDecimal(txtSumDAmt.Text.Trim()).ToString();
            }
            else if (enn_name.Trim() == "VISA")
            {
                txtSumDAmt.Text = "0.00";
            }
            else
            {
                txtSumDAmt.Text = txtdispDebit.Text.Trim();
                txtSumDAmt.Text = Convert.ToDecimal(txtSumDAmt.Text.Trim()).ToString();
            }
        }
        protected void txtdispDebit_TextChanged(object sender, EventArgs e)
        {
            dispDebitTxt();
        }
        private void dispCreditTxt()
        {
            decimal SumCAmt = 0;

            if (enn_name.Trim() == "CASH TREE")
            {
                txtSumCAmt.Text = "0.00";
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDataReader drGetTotDisputeAmt = objSettManEntryProc.Oracle_dispCreditTxt(enn_id, finn_id, txtCTCBBatchNo.Text.Trim(), sett_dt);
                    while (drGetTotDisputeAmt.Read())
                    {
                        SumCAmt = Convert.ToDecimal(txtSumCAmt.Text) + Convert.ToDecimal(drGetTotDisputeAmt["CREDIT"].ToString().Trim());
                    }
                    drGetTotDisputeAmt.Dispose();
                    drGetTotDisputeAmt.Close();
                }
                else
                {
                    SqlDataReader drGetTotDisputeAmt = objSettManEntryProc.dispCreditTxt(enn_id, finn_id, txtCTCBBatchNo.Text.Trim(), sett_dt);
                    while (drGetTotDisputeAmt.Read())
                    {
                        SumCAmt = Convert.ToDecimal(txtSumCAmt.Text) + Convert.ToDecimal(drGetTotDisputeAmt["CREDIT"].ToString().Trim());
                    }
                    drGetTotDisputeAmt.Dispose();
                    drGetTotDisputeAmt.Close();
                }

                SumCAmt = SumCAmt + Convert.ToDecimal(txtdispCredit.Text.Trim());
                txtSumCAmt.Text = SumCAmt.ToString().Trim();
                txtSumCAmt.Text = Convert.ToDecimal(txtSumCAmt.Text.Trim()).ToString();
            }
            else if (enn_name.Trim() == "VISA")
            {
                txtSumCAmt.Text = "0.00";
            }
            else
            {
                txtSumCAmt.Text = txtdispCredit.Text.Trim();
                txtSumCAmt.Text = Convert.ToDecimal(txtSumCAmt.Text.Trim()).ToString();
            }
        }
        protected void txtdispCredit_TextChanged(object sender, EventArgs e)
        {
            dispCreditTxt();
        }
        protected void txtDSubTotal_TextChanged(object sender, EventArgs e)
        {
            DCSettleAmount();
        }
        protected void txtCSubTotal_TextChanged(object sender, EventArgs e)
        {
            DCSettleAmount();
        }
        protected void txtDSettleAmount_TextChanged(object sender, EventArgs e)
        {
            DCfinalSettleAmount();
        }
        protected void txtCSettleAmount_TextChanged(object sender, EventArgs e)
        {
            DCfinalSettleAmount();
        }
        protected void txtDAdjAmount_TextChanged(object sender, EventArgs e)
        {
            DCAdjAmount();
        }
        protected void txtCAdjAmount_TextChanged(object sender, EventArgs e)
        {
            DCAdjAmount();
        }
        private void DisputeCount()
        {
            int dispCount = 0;

            dispCount = Convert.ToInt32(txtTChrgbckOnUsAmount.Text.Trim()) + Convert.ToInt32(txtTChrgbckOffUsAmount.Text.Trim()) + Convert.ToInt32(txtTDebitAdjOnUsAmount.Text.Trim()) + Convert.ToInt32(txtTDebitAdjOffUsAmount.Text.Trim()) + Convert.ToInt32(txtTCreditAdjOnUsAmount.Text.Trim()) + Convert.ToInt32(txtTCreditAdjOffUsAmount.Text.Trim()) + Convert.ToInt32(txtTReprstOnUsAmount.Text.Trim()) + Convert.ToInt32(txtTReprstOffUsAmount.Text.Trim());
            txtdispCount.Text = dispCount.ToString();
            txtdispCount.Text = txtdispCount.Text.Trim();
        }
        private void CntInterTotal()
        {
            int InterTotal = 0;

            InterTotal = Convert.ToInt32(txtVisaCntInterAcquirer.Text.Trim()) + Convert.ToInt32(txtVisaCntInterIssuer.Text.Trim()) + Convert.ToInt32(txtVisaCntInterOther.Text.Trim());
            txtVisaCntInterTotal.Text = InterTotal.ToString();
            txtVisaCntInterTotal.Text = txtVisaCntInterTotal.Text.Trim();
        }
        protected void rblTransactionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //DB.SqlConnectionOpen();
                Session["option_Value"] = "";
                if (rblTransactionType.Items[0].Selected == true)
                {
                    ////getFeeServiceTax("D");
                    txtVisaDMMarkup.Enabled = false;
                    txtVisaCMMarkup.Enabled = false;
                    txtTotalFinalAmount.Text = "";
                    clearAll();
                    Session["option_Value"] = false;
                    Find();
                }
                else if (rblTransactionType.Items[1].Selected == true)
                {
                    ////getFeeServiceTax("I");
                    txtVisaDMMarkup.Enabled = true;
                    txtVisaCMMarkup.Enabled = true;
                    clearAll();
                    txtTotalFinalAmount.Text = "";
                    Session["option_Value"] = true;
                    Find();
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    objSettManEntryProc.Write("SettlementManualEntryProcess -Exception: " + ex.Message, Session["LogFileName"].ToString());
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        //==================================Start - Debit Credit text boxes===========================================//
        private void DSubTotal()
        {
            decimal DSubTotal = 0;
            DSubTotal = Convert.ToDecimal(txtVisaDInterOther.Text.Trim()) + Convert.ToDecimal(txtDAcqBIAF.Text.Trim()) + Convert.ToDecimal(txtDAcqBIAFS.Text.Trim()) + Convert.ToDecimal(txtDAcqBIDeclined.Text.Trim()) + Convert.ToDecimal(txtDAcqWDLAF.Text.Trim()) + Convert.ToDecimal(txtDAcqWDLAFS.Text.Trim()) + Convert.ToDecimal(txtDAcqWDLDeclined.Text.Trim()) + Convert.ToDecimal(txtDAcqWDLAmt.Text.Trim()) + Convert.ToDecimal(txtDIssBIAF.Text.Trim()) + Convert.ToDecimal(txtDIssBIAFS.Text.Trim()) + Convert.ToDecimal(txtDIssBIASF.Text.Trim()) + Convert.ToDecimal(txtDIssBIASFS.Text.Trim()) + Convert.ToDecimal(txtDIssBIDeclined.Text.Trim()) + Convert.ToDecimal(txtDIssBIDeclinedSF.Text.Trim()) + Convert.ToDecimal(txtDIssWDLAF.Text.Trim()) + Convert.ToDecimal(txtDIssWDLAFS.Text.Trim()) + Convert.ToDecimal(txtDIssWDLAFSF.Text.Trim()) + Convert.ToDecimal(txtDIssWDLAFSFT.Text.Trim()) + Convert.ToDecimal(txtDIssWDLDeclined.Text.Trim()) + Convert.ToDecimal(txtDIssWDLDeclinedSF.Text.Trim()) + Convert.ToDecimal(txtDIssWDLAmt.Text.Trim()) + Convert.ToDecimal(txtDSettlechrg.Text.Trim());
            txtDSubTotal.Text = DSubTotal.ToString();
            txtDSubTotal.Text = Convert.ToDecimal(txtDSubTotal.Text.Trim()).ToString("#0.00");
            DCSettleAmount();
            DCAdjAmount();
            DCfinalSettleAmount();
        }
        private void CSubTotal()
        {
            decimal CSubTotal = 0;
            CSubTotal = Convert.ToDecimal(txtVisaCInterOther.Text.Trim()) + Convert.ToDecimal(txtCAcqBIAF.Text.Trim()) + Convert.ToDecimal(txtCAcqBIAFS.Text.Trim()) + Convert.ToDecimal(txtCAcqBIDeclined.Text.Trim()) + Convert.ToDecimal(txtCAcqWDLAF.Text.Trim()) + Convert.ToDecimal(txtCAcqWDLAFS.Text.Trim()) + Convert.ToDecimal(txtCAcqWDLDeclined.Text.Trim()) + Convert.ToDecimal(txtCAcqWDLAmt.Text.Trim()) + Convert.ToDecimal(txtCIssBIAF.Text.Trim()) + Convert.ToDecimal(txtCIssBIAFS.Text.Trim()) + Convert.ToDecimal(txtCIssBIASF.Text.Trim()) + Convert.ToDecimal(txtCIssBIASFS.Text.Trim()) + Convert.ToDecimal(txtCIssBIDeclined.Text.Trim()) + Convert.ToDecimal(txtCIssBIDeclinedSF.Text.Trim()) + Convert.ToDecimal(txtCIssWDLAF.Text.Trim()) + Convert.ToDecimal(txtCIssWDLAFS.Text.Trim()) + Convert.ToDecimal(txtCIssWDLAFSF.Text.Trim()) + Convert.ToDecimal(txtCIssWDLAFSFT.Text.Trim()) + Convert.ToDecimal(txtCIssWDLDeclined.Text.Trim()) + Convert.ToDecimal(txtCIssWDLDeclinedSF.Text.Trim()) + Convert.ToDecimal(txtCIssWDLAmt.Text.Trim()) + Convert.ToDecimal(txtCSettlechrg.Text.Trim());
            txtCSubTotal.Text = CSubTotal.ToString();
            txtCSubTotal.Text = Convert.ToDecimal(txtCSubTotal.Text.Trim()).ToString("#0.00");
            DCSettleAmount();
            DCAdjAmount();
            DCfinalSettleAmount();
        }
        //====================================================================================
        //=====Working Condition Source End Here
        //====================================================================================
        public bool Numeric(string textValue)
        {
            /******************************************************************************************************/
            /*                                    validating numeric values                                       */
            /******************************************************************************************************/
            Regex ValidateValue1 = new Regex("^[0-9]+$");
            if (ValidateValue1.IsMatch(textValue) == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool valDecimal(string textValue)
        {
            Regex ValidateValue2 = new Regex(@"^\d+(\.\d{1,4})$");
            if (ValidateValue2.IsMatch(textValue) == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        protected void txtDAcqBIAF_TextChanged(object sender, EventArgs e)
        {
            if (txtDAcqBIAF.Text == "")
            {
                txtDAcqBIAF.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDAcqBIAF.Text = txtDAcqBIAF.Text.Replace(",", "");
            if (valDecimal(txtDAcqBIAF.Text.Trim()) == false)
            {
                if (Numeric(txtDAcqBIAF.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDAcqBIAF.Text = "0.00";
                    txtDAcqBIAF.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCAcqBIAF_TextChanged(object sender, EventArgs e)
        {
            if (txtCAcqBIAF.Text == "")
            {
                txtCAcqBIAF.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCAcqBIAF.Text = txtCAcqBIAF.Text.Replace(",", "");
            if (valDecimal(txtCAcqBIAF.Text.Trim()) == false)
            {
                if (Numeric(txtCAcqBIAF.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCAcqBIAF.Text = "0.00";
                    txtCAcqBIAF.Focus();
                    return;
                }
            }
            CSubTotal();
        }
        protected void txtDAcqBIAFS_TextChanged(object sender, EventArgs e)
        {
            if (txtDAcqBIAFS.Text == "")
            {
                txtDAcqBIAFS.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDAcqBIAFS.Text = txtDAcqBIAFS.Text.Replace(",", "");
            if (valDecimal(txtDAcqBIAFS.Text.Trim()) == false)
            {
                if (Numeric(txtDAcqBIAFS.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDAcqBIAFS.Text = "0.00";
                    txtDAcqBIAFS.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCAcqBIAFS_TextChanged(object sender, EventArgs e)
        {
            if (txtCAcqBIAFS.Text == "")
            {
                txtCAcqBIAFS.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCAcqBIAFS.Text = txtCAcqBIAFS.Text.Replace(",", "");
            if (valDecimal(txtCAcqBIAFS.Text.Trim()) == false)
            {
                if (Numeric(txtCAcqBIAFS.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCAcqBIAFS.Text = "0.00";
                    txtCAcqBIAFS.Focus();
                    return;
                }
            }
            CSubTotal();
        }
        protected void txtDAcqBIDeclined_TextChanged(object sender, EventArgs e)
        {
            if (txtDAcqBIDeclined.Text == "")
            {
                txtDAcqBIDeclined.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDAcqBIDeclined.Text = txtDAcqBIDeclined.Text.Replace(",", "");
            if (valDecimal(txtDAcqBIDeclined.Text.Trim()) == false)
            {
                if (Numeric(txtDAcqBIDeclined.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDAcqBIDeclined.Text = "0.00";
                    txtDAcqBIDeclined.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCAcqBIDeclined_TextChanged(object sender, EventArgs e)
        {
            if (txtCAcqBIDeclined.Text == "")
            {
                txtCAcqBIDeclined.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCAcqBIDeclined.Text = txtCAcqBIDeclined.Text.Replace(",", "");
            if (valDecimal(txtCAcqBIDeclined.Text.Trim()) == false)
            {
                if (Numeric(txtCAcqBIDeclined.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCAcqBIDeclined.Text = "0.00";
                    txtCAcqBIDeclined.Focus();
                    return;
                }
            }
            CSubTotal();
        }
        protected void txtDAcqWDLAF_TextChanged(object sender, EventArgs e)
        {
            if (txtDAcqWDLAF.Text == "")
            {
                txtDAcqWDLAF.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDAcqWDLAF.Text = txtDAcqWDLAF.Text.Replace(",", "");
            if (valDecimal(txtDAcqWDLAF.Text.Trim()) == false)
            {
                if (Numeric(txtDAcqWDLAF.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDAcqWDLAF.Text = "0.00";
                    txtDAcqWDLAF.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCAcqWDLAF_TextChanged(object sender, EventArgs e)
        {
            if (txtCAcqWDLAF.Text == "")
            {
                txtCAcqWDLAF.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCAcqWDLAF.Text = txtCAcqWDLAF.Text.Replace(",", "");
            if (valDecimal(txtDAcqWDLAF.Text.Trim()) == false)
            {
                if (Numeric(txtDAcqWDLAF.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDAcqWDLAF.Text = "0.00";
                    txtDAcqWDLAF.Focus();
                    return;
                }
            }
            CSubTotal();
        }
        protected void txtDAcqWDLAFS_TextChanged(object sender, EventArgs e)
        {
            if (txtDAcqWDLAFS.Text == "")
            {
                txtDAcqWDLAFS.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDAcqWDLAFS.Text = txtDAcqWDLAFS.Text.Replace(",", "");
            if (valDecimal(txtDAcqWDLAF.Text.Trim()) == false)
            {
                if (Numeric(txtDAcqWDLAF.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDAcqWDLAF.Text = "0.00";
                    txtDAcqWDLAF.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCAcqWDLAFS_TextChanged(object sender, EventArgs e)
        {
            if (txtCAcqWDLAFS.Text == "")
            {
                txtCAcqWDLAFS.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCAcqWDLAFS.Text = txtCAcqWDLAFS.Text.Replace(",", "");
            if (valDecimal(txtCAcqWDLAFS.Text.Trim()) == false)
            {
                if (Numeric(txtCAcqWDLAFS.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCAcqWDLAFS.Text = "0.00";
                    txtCAcqWDLAFS.Focus();
                    return;
                }
            }
            CSubTotal();
        }
        protected void txtDAcqWDLDeclined_TextChanged(object sender, EventArgs e)
        {
            if (txtDAcqWDLDeclined.Text == "")
            {
                txtDAcqWDLDeclined.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDAcqWDLDeclined.Text = txtDAcqWDLDeclined.Text.Replace(",", "");
            if (valDecimal(txtDAcqWDLDeclined.Text.Trim()) == false)
            {
                if (Numeric(txtDAcqWDLDeclined.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDAcqWDLDeclined.Text = "0.00";
                    txtDAcqWDLDeclined.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCAcqWDLDeclined_TextChanged(object sender, EventArgs e)
        {
            if (txtCAcqWDLDeclined.Text == "")
            {
                txtCAcqWDLDeclined.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCAcqWDLDeclined.Text = txtCAcqWDLDeclined.Text.Replace(",", "");
            if (valDecimal(txtCAcqWDLDeclined.Text.Trim()) == false)
            {
                if (Numeric(txtCAcqWDLDeclined.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCAcqWDLDeclined.Text = "0.00";
                    txtCAcqWDLDeclined.Focus();
                    return;
                }
            }
            CSubTotal();
        }
        protected void txtDAcqWDLAmt_TextChanged(object sender, EventArgs e)
        {
            if (txtDAcqWDLAmt.Text == "")
            {
                txtDAcqWDLAmt.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDAcqWDLAmt.Text = txtDAcqWDLAmt.Text.Replace(",", "");
            if (valDecimal(txtDAcqWDLAmt.Text.Trim()) == false)
            {
                if (Numeric(txtDAcqWDLAmt.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDAcqWDLAmt.Text = "0.00";
                    txtDAcqWDLAmt.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCAcqWDLAmt_TextChanged(object sender, EventArgs e)
        {
            if (txtCAcqWDLAmt.Text == "")
            {
                txtCAcqWDLAmt.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCAcqWDLAmt.Text = txtCAcqWDLAmt.Text.Replace(",", "");
            if (valDecimal(txtCAcqWDLAmt.Text.Trim()) == false)
            {
                if (Numeric(txtCAcqWDLAmt.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCAcqWDLAmt.Text = "0.00";
                    txtCAcqWDLAmt.Focus();
                    return;
                }
            }
            CSubTotal();
        }
        protected void txtDIssBIAF_TextChanged(object sender, EventArgs e)
        {
            if (txtDIssBIAF.Text == "")
            {
                txtDIssBIAF.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDIssBIAF.Text = txtDIssBIAF.Text.Replace(",", "");
            if (valDecimal(txtDIssBIAF.Text.Trim()) == false)
            {
                if (Numeric(txtDIssBIAF.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDIssBIAF.Text = "0.00";
                    txtDIssBIAF.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCIssBIAF_TextChanged(object sender, EventArgs e)
        {
            if (txtCIssBIAF.Text == "")
            {
                txtCIssBIAF.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCIssBIAF.Text = txtCIssBIAF.Text.Replace(",", "");
            if (valDecimal(txtCIssBIAF.Text.Trim()) == false)
            {
                if (Numeric(txtCIssBIAF.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCIssBIAF.Text = "0.00";
                    txtCIssBIAF.Focus();
                    return;
                }
            }
            CSubTotal();
        }
        protected void txtDIssBIASF_TextChanged(object sender, EventArgs e)
        {
            if (txtDIssBIASF.Text == "")
            {
                txtDIssBIASF.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDIssBIASF.Text = txtDIssBIASF.Text.Replace(",", "");
            if (valDecimal(txtDIssBIASF.Text.Trim()) == false)
            {
                if (Numeric(txtDIssBIASF.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDIssBIASF.Text = "0.00";
                    txtDIssBIASF.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCIssBIAFS_TextChanged(object sender, EventArgs e)
        {
            if (txtCIssBIAFS.Text == "")
            {
                txtCIssBIAFS.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCIssBIAFS.Text = txtCIssBIAFS.Text.Replace(",", "");
            if (valDecimal(txtCIssBIAFS.Text.Trim()) == false)
            {
                if (Numeric(txtCIssBIAFS.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCIssBIAFS.Text = "0.00";
                    txtCIssBIAFS.Focus();
                    return;
                }
            }
            CSubTotal();
        }
        protected void txtDIssBIASFS_TextChanged(object sender, EventArgs e)
        {
            if (txtDIssBIASFS.Text == "")
            {
                txtDIssBIASFS.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDIssBIASFS.Text = txtDIssBIASFS.Text.Replace(",", "");
            if (valDecimal(txtDIssBIASFS.Text.Trim()) == false)
            {
                if (Numeric(txtDIssBIASFS.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDIssBIASFS.Text = "0.00";
                    txtDIssBIASFS.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCIssBIASF_TextChanged(object sender, EventArgs e)
        {
            if (txtCIssBIASF.Text == "")
            {
                txtCIssBIASF.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCIssBIASF.Text = txtCIssBIASF.Text.Replace(",", "");
            if (valDecimal(txtCIssBIASF.Text.Trim()) == false)
            {
                if (Numeric(txtCIssBIASF.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCIssBIASF.Text = "0.00";
                    txtCIssBIASF.Focus();
                    return;
                }
            }
            CSubTotal();
        }
        protected void txtDIssBIDeclined_TextChanged(object sender, EventArgs e)
        {
            if (txtDIssBIDeclined.Text == "")
            {
                txtDIssBIDeclined.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDIssBIDeclined.Text = txtDIssBIDeclined.Text.Replace(",", "");
            if (valDecimal(txtDIssBIDeclined.Text.Trim()) == false)
            {
                if (Numeric(txtDIssBIDeclined.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDIssBIDeclined.Text = "0.00";
                    txtDIssBIDeclined.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCIssBIASFS_TextChanged(object sender, EventArgs e)
        {
            if (txtCIssBIASFS.Text == "")
            {
                txtCIssBIASFS.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCIssBIASFS.Text = txtCIssBIASFS.Text.Replace(",", "");
            if (valDecimal(txtCIssBIASFS.Text.Trim()) == false)
            {
                if (Numeric(txtCIssBIASFS.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCIssBIASFS.Text = "0.00";
                    txtCIssBIASFS.Focus();
                    return;
                }
            }
            CSubTotal();
        }
        protected void txtDIssBIDeclinedSF_TextChanged(object sender, EventArgs e)
        {
            if (txtDIssBIDeclinedSF.Text == "")
            {
                txtDIssBIDeclinedSF.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDIssBIDeclinedSF.Text = txtDIssBIDeclinedSF.Text.Replace(",", "");
            if (valDecimal(txtDIssBIDeclinedSF.Text.Trim()) == false)
            {
                if (Numeric(txtDIssBIDeclinedSF.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDIssBIDeclinedSF.Text = "0.00";
                    txtDIssBIDeclinedSF.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCIssBIDeclined_TextChanged(object sender, EventArgs e)
        {
            if (txtCIssBIDeclined.Text == "")
            {
                txtCIssBIDeclined.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCIssBIDeclined.Text = txtCIssBIDeclined.Text.Replace(",", "");
            if (valDecimal(txtCIssBIDeclined.Text.Trim()) == false)
            {
                if (Numeric(txtCIssBIDeclined.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCIssBIDeclined.Text = "0.00";
                    txtCIssBIDeclined.Focus();
                    return;
                }
            }
            CSubTotal();
        }
        protected void txtDIssWDLAF_TextChanged(object sender, EventArgs e)
        {
            if (txtDIssWDLAF.Text == "")
            {
                txtDIssWDLAF.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDIssWDLAF.Text = txtDIssWDLAF.Text.Replace(",", "");
            if (valDecimal(txtDIssWDLAF.Text.Trim()) == false)
            {
                if (Numeric(txtDIssWDLAF.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDIssWDLAF.Text = "0.00";
                    txtDIssWDLAF.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCIssBIDeclinedSF_TextChanged(object sender, EventArgs e)
        {
            if (txtCIssBIDeclinedSF.Text == "")
            {
                txtCIssBIDeclinedSF.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCIssBIDeclinedSF.Text = txtCIssBIDeclinedSF.Text.Replace(",", "");
            if (valDecimal(txtCIssBIDeclinedSF.Text.Trim()) == false)
            {
                if (Numeric(txtCIssBIDeclinedSF.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCIssBIDeclinedSF.Text = "0.00";
                    txtCIssBIDeclinedSF.Focus();
                    return;
                }
            }
            CSubTotal();
        }
        protected void txtDIssWDLAFS_TextChanged(object sender, EventArgs e)
        {
            if (txtDIssWDLAFS.Text == "")
            {
                txtDIssWDLAFS.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDIssWDLAFS.Text = txtDIssWDLAFS.Text.Replace(",", "");
            if (valDecimal(txtDIssWDLAFS.Text.Trim()) == false)
            {
                if (Numeric(txtDIssWDLAFS.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDIssWDLAFS.Text = "0.00";
                    txtDIssWDLAFS.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCIssWDLAF_TextChanged(object sender, EventArgs e)
        {
            if (txtCIssWDLAF.Text == "")
            {
                txtCIssWDLAF.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCIssWDLAF.Text = txtCIssWDLAF.Text.Replace(",", "");
            if (valDecimal(txtCIssWDLAF.Text.Trim()) == false)
            {
                if (Numeric(txtCIssWDLAF.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCIssWDLAF.Text = "0.00";
                    txtCIssWDLAF.Focus();
                    return;
                }
            }
            CSubTotal();
        }
        protected void txtDIssWDLAFSF_TextChanged(object sender, EventArgs e)
        {
            if (txtDIssWDLAFSF.Text == "")
            {
                txtDIssWDLAFSF.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDIssWDLAFSF.Text = txtDIssWDLAFSF.Text.Replace(",", "");
            if (valDecimal(txtDIssWDLAFSF.Text.Trim()) == false)
            {
                if (Numeric(txtDIssWDLAFSF.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDIssWDLAFSF.Text = "0.00";
                    txtDIssWDLAFSF.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCIssWDLAFS_TextChanged(object sender, EventArgs e)
        {
            if (txtCIssWDLAFS.Text == "")
            {
                txtCIssWDLAFS.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCIssWDLAFS.Text = txtCIssWDLAFS.Text.Replace(",", "");
            if (valDecimal(txtCIssWDLAFS.Text.Trim()) == false)
            {
                if (Numeric(txtCIssWDLAFS.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCIssWDLAFS.Text = "0.00";
                    txtCIssWDLAFS.Focus();
                    return;
                }
            }
            CSubTotal();
        }
        protected void txtDIssBIAFS_TextChanged(object sender, EventArgs e)
        {
            if (txtDIssBIAFS.Text == "")
            {
                txtDIssBIAFS.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDIssBIAFS.Text = txtDIssBIAFS.Text.Replace(",", "");
            if (valDecimal(txtDIssBIAFS.Text.Trim()) == false)
            {
                if (Numeric(txtDIssBIAFS.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDIssBIAFS.Text = "0.00";
                    txtDIssBIAFS.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCIssWDLAFSF_TextChanged(object sender, EventArgs e)
        {
            if (txtCIssWDLAFSF.Text == "")
            {
                txtCIssWDLAFSF.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCIssWDLAFSF.Text = txtCIssWDLAFSF.Text.Replace(",", "");
            if (valDecimal(txtCIssWDLAFSF.Text.Trim()) == false)
            {
                if (Numeric(txtCIssWDLAFSF.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCIssWDLAFSF.Text = "0.00";
                    txtCIssWDLAFSF.Focus();
                    return;
                }
            }
            CSubTotal();
        }

        protected void txtDIssWDLAFSFT_TextChanged(object sender, EventArgs e)
        {
            if (txtDIssWDLAFSFT.Text == "")
            {
                txtDIssWDLAFSFT.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDIssWDLAFSFT.Text = txtDIssWDLAFSFT.Text.Replace(",", "");
            if (valDecimal(txtDIssWDLAFSFT.Text.Trim()) == false)
            {
                if (Numeric(txtDIssWDLAFSFT.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDIssWDLAFSFT.Text = "0.00";
                    txtDIssWDLAFSFT.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCIssWDLAFSFT_TextChanged(object sender, EventArgs e)
        {
            if (txtCIssWDLAFSFT.Text == "")
            {
                txtCIssWDLAFSFT.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCIssWDLAFSFT.Text = txtCIssWDLAFSFT.Text.Replace(",", "");
            if (valDecimal(txtCIssWDLAFSFT.Text.Trim()) == false)
            {
                if (Numeric(txtCIssWDLAFSFT.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCIssWDLAFSFT.Text = "0.00";
                    txtCIssWDLAFSFT.Focus();
                    return;
                }
            }
            CSubTotal();
        }

        protected void txtDIssWDLDeclined_TextChanged(object sender, EventArgs e)
        {
            if (txtDIssWDLDeclined.Text == "")
            {
                txtDIssWDLDeclined.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDIssWDLDeclined.Text = txtDIssWDLDeclined.Text.Replace(",", "");
            if (valDecimal(txtDIssWDLDeclined.Text.Trim()) == false)
            {
                if (Numeric(txtDIssWDLDeclined.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDIssWDLDeclined.Text = "0.00";
                    txtDIssWDLDeclined.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCIssWDLDeclined_TextChanged(object sender, EventArgs e)
        {
            if (txtCIssWDLDeclined.Text == "")
            {
                txtCIssWDLDeclined.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCIssWDLDeclined.Text = txtCIssWDLDeclined.Text.Replace(",", "");
            if (valDecimal(txtCIssWDLDeclined.Text.Trim()) == false)
            {
                if (Numeric(txtCIssWDLDeclined.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCIssWDLDeclined.Text = "0.00";
                    txtCIssWDLDeclined.Focus();
                    return;
                }
            }
            CSubTotal();
        }

        protected void txtDIssWDLDeclinedSF_TextChanged(object sender, EventArgs e)
        {
            if (txtDIssWDLDeclinedSF.Text == "")
            {
                txtDIssWDLDeclinedSF.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDIssWDLDeclinedSF.Text = txtDIssWDLDeclinedSF.Text.Replace(",", "");
            if (valDecimal(txtDIssWDLDeclinedSF.Text.Trim()) == false)
            {
                if (Numeric(txtDIssWDLDeclinedSF.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDIssWDLDeclinedSF.Text = "0.00";
                    txtDIssWDLDeclinedSF.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCIssWDLDeclinedSF_TextChanged(object sender, EventArgs e)
        {
            if (txtCIssWDLDeclinedSF.Text == "")
            {
                txtCIssWDLDeclinedSF.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCIssWDLDeclinedSF.Text = txtCIssWDLDeclinedSF.Text.Replace(",", "");
            if (valDecimal(txtCIssWDLDeclinedSF.Text.Trim()) == false)
            {
                if (Numeric(txtCIssWDLDeclinedSF.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCIssWDLDeclinedSF.Text = "0.00";
                    txtCIssWDLDeclinedSF.Focus();
                    return;
                }
            }
            CSubTotal();
        }

        protected void txtDIssWDLAmt_TextChanged(object sender, EventArgs e)
        {
            if (txtDIssWDLAmt.Text == "")
            {
                txtDIssWDLAmt.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDIssWDLAmt.Text = txtDIssWDLAmt.Text.Replace(",", "");
            if (valDecimal(txtDIssWDLAmt.Text.Trim()) == false)
            {
                if (Numeric(txtDIssWDLAmt.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDIssWDLAmt.Text = "0.00";
                    txtDIssWDLAmt.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCIssWDLAmt_TextChanged(object sender, EventArgs e)
        {
            if (txtCIssWDLAmt.Text == "")
            {
                txtCIssWDLAmt.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCIssWDLAmt.Text = txtCIssWDLAmt.Text.Replace(",", "");
            if (valDecimal(txtCIssWDLAmt.Text.Trim()) == false)
            {
                if (Numeric(txtCIssWDLAmt.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCIssWDLAmt.Text = "0.00";
                    txtCIssWDLAmt.Focus();
                    return;
                }
            }
            CSubTotal();
        }

        protected void txtDSettlechrg_TextChanged(object sender, EventArgs e)
        {
            if (txtDSettlechrg.Text == "")
            {
                txtDSettlechrg.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDSettlechrg.Text = txtDSettlechrg.Text.Replace(",", "");
            if (valDecimal(txtDSettlechrg.Text.Trim()) == false)
            {
                if (Numeric(txtDSettlechrg.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDSettlechrg.Text = "0.00";
                    txtDSettlechrg.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCSettlechrg_TextChanged(object sender, EventArgs e)
        {
            if (txtCSettlechrg.Text == "")
            {
                txtCSettlechrg.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCSettlechrg.Text = txtCSettlechrg.Text.Replace(",", "");
            if (valDecimal(txtCSettlechrg.Text.Trim()) == false)
            {
                if (Numeric(txtCSettlechrg.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCSettlechrg.Text = "0.00";
                    txtCSettlechrg.Focus();
                    return;
                }
            }
            CSubTotal();
        }
        private void DCSettleAmount()
        {
            decimal DSettleAmount = 0, CSettleAmount = 0;
            if (Convert.ToDecimal(txtDSubTotal.Text.Trim()) > Convert.ToDecimal(txtCSubTotal.Text.Trim()))
            {
                DSettleAmount = Convert.ToDecimal(txtDSubTotal.Text.Trim()) - Convert.ToDecimal(txtCSubTotal.Text.Trim());
                txtDSettleAmount.Text = DSettleAmount.ToString();
                txtDSettleAmount.Text = Convert.ToDecimal(txtDSettleAmount.Text.Trim()).ToString("#0.00");
                txtCSettleAmount.Text = "0.00";
            }
            else
            {
                CSettleAmount = Convert.ToDecimal(txtCSubTotal.Text.Trim()) - Convert.ToDecimal(txtDSubTotal.Text.Trim());
                txtCSettleAmount.Text = CSettleAmount.ToString();
                txtCSettleAmount.Text = Convert.ToDecimal(txtCSettleAmount.Text.Trim()).ToString("#0.00");
                txtDSettleAmount.Text = "0.00";
            }
            txtDSettleAmount.Text = Convert.ToDecimal(txtDSettleAmount.Text.Trim()).ToString("#0.00");
            txtCSettleAmount.Text = Convert.ToDecimal(txtCSettleAmount.Text.Trim()).ToString("#0.00");

            if (enn_name.Trim() == "VISA")
            {
                txtCfinalSettleAmount.Text = txtCSettleAmount.Text;
                txtDfinalSettleAmount.Text = txtDSettleAmount.Text;
            }
            txtCfinalSettleAmount.Text = Convert.ToDecimal(txtCfinalSettleAmount.Text.Trim()).ToString("#0.00");
            txtDfinalSettleAmount.Text = Convert.ToDecimal(txtDfinalSettleAmount.Text.Trim()).ToString("#0.00");
        }
        private void DCfinalSettleAmount()
        {
            decimal DfinalSettleAmount = 0, CfinalSettleAmount = 0;
            decimal totDFinalSub = 0, totCFinalSub = 0;
            if (enn_name.Trim() != "VISA")
            {
                if (Convert.ToDecimal(txtDAdjAmount.Text.Trim()) + Convert.ToDecimal(txtDSettleAmount.Text.Trim()) > (Convert.ToDecimal(txtCAdjAmount.Text.Trim()) + Convert.ToDecimal(txtCSettleAmount.Text.Trim())))
                {
                    DfinalSettleAmount = (Convert.ToDecimal(txtDAdjAmount.Text.Trim()) + Convert.ToDecimal(txtDSettleAmount.Text.Trim())) - (Convert.ToDecimal(txtCAdjAmount.Text.Trim()) + Convert.ToDecimal(txtCSettleAmount.Text.Trim()));
                    txtDfinalSettleAmount.Text = DfinalSettleAmount.ToString();
                    txtDfinalSettleAmount.Text = Convert.ToDecimal(txtDfinalSettleAmount.Text.Trim()).ToString("#0.00");
                    txtCfinalSettleAmount.Text = "0.00";
                }
                else
                {
                    CfinalSettleAmount = (Convert.ToDecimal(txtCAdjAmount.Text.Trim()) + Convert.ToDecimal(txtCSettleAmount.Text.Trim())) - (Convert.ToDecimal(txtDAdjAmount.Text.Trim()) + Convert.ToDecimal(txtDSettleAmount.Text.Trim()));
                    txtCfinalSettleAmount.Text = CfinalSettleAmount.ToString();
                    txtCfinalSettleAmount.Text = Convert.ToDecimal(txtCfinalSettleAmount.Text.Trim()).ToString("#0.00");
                    txtDfinalSettleAmount.Text = "0.00";
                }
                totDFinalSub = Convert.ToDecimal(txtDNAFWT.Text.Trim()) + Convert.ToDecimal(txtDNetAdjFeeTax.Text.Trim());
                totCFinalSub = Convert.ToDecimal(txtCNAFWT.Text.Trim()) + Convert.ToDecimal(txtCNetAdjFeeTax.Text.Trim());

                if (Convert.ToDecimal(txtDfinalSettleAmount.Text.Trim()) > Convert.ToDecimal(txtCfinalSettleAmount.Text.Trim()))
                {
                    txtDfinalSettleAmount.Text = ((Convert.ToDecimal(txtDfinalSettleAmount.Text) + totDFinalSub) - totCFinalSub).ToString();
                    txtDfinalSettleAmount.Text = Convert.ToDecimal(txtDfinalSettleAmount.Text.Trim()).ToString(("#0.00"));
                    txtCfinalSettleAmount.Text = "0.00";
                }
                else if (Convert.ToDecimal(txtDfinalSettleAmount.Text.Trim()) < Convert.ToDecimal(txtCfinalSettleAmount.Text.Trim()))
                {
                    txtCfinalSettleAmount.Text = ((Convert.ToDecimal(txtCfinalSettleAmount.Text) + totCFinalSub) - totDFinalSub).ToString();
                    txtCfinalSettleAmount.Text = Convert.ToDecimal(txtCfinalSettleAmount.Text.Trim()).ToString(("#0.00"));
                    txtDfinalSettleAmount.Text = "0.00";
                }
            }
        }
        private void DCAdjAmount()
        {
            decimal DfinalSettleAmount = 0, CfinalSettleAmount = 0;
            if ((Convert.ToDecimal(txtDAdjAmount.Text.Trim()) + Convert.ToDecimal(txtDSettleAmount.Text.Trim())) > (Convert.ToDecimal(txtCAdjAmount.Text.Trim()) + Convert.ToDecimal(txtCSettleAmount.Text.Trim())))
            {
                DfinalSettleAmount = (Convert.ToDecimal(txtDAdjAmount.Text.Trim()) + Convert.ToDecimal(txtDSettleAmount.Text.Trim())) - (Convert.ToDecimal(txtCAdjAmount.Text.Trim()) + Convert.ToDecimal(txtCSettleAmount.Text.Trim()));
                txtDfinalSettleAmount.Text = DfinalSettleAmount.ToString();
                txtDfinalSettleAmount.Text = Convert.ToDecimal(txtDfinalSettleAmount.Text.Trim()).ToString("#0.00");
                txtCfinalSettleAmount.Text = "0.00";
            }
            else
            {
                CfinalSettleAmount = (Convert.ToDecimal(txtCAdjAmount.Text.Trim()) + Convert.ToDecimal(txtCSettleAmount.Text.Trim())) - (Convert.ToDecimal(txtDAdjAmount.Text.Trim()) + Convert.ToDecimal(txtDSettleAmount.Text.Trim()));
                txtCfinalSettleAmount.Text = CfinalSettleAmount.ToString();
                txtCfinalSettleAmount.Text = Convert.ToDecimal(txtCfinalSettleAmount.Text.Trim()).ToString("#0.00");
                txtDfinalSettleAmount.Text = "0.00";
            }
            txtDfinalSettleAmount.Text = Convert.ToDecimal(txtDfinalSettleAmount.Text.Trim()).ToString();
            txtCfinalSettleAmount.Text = Convert.ToDecimal(txtCfinalSettleAmount.Text.Trim()).ToString();

            if (enn_name.Trim() == "VISA")
            {
                if ((Convert.ToDecimal(txtTotDReimbAmt.Text.Trim()) + Convert.ToDecimal(txtDSubTotal.Text.Trim()) + Convert.ToDecimal(txtdispDebit.Text.Trim()) + Convert.ToDecimal(txtTotDVisaCharge.Text.Trim())) > (Convert.ToDecimal(txtdispCredit.Text.Trim()) + Convert.ToDecimal(txtTotCReimbAmt.Text.Trim()) + Convert.ToDecimal(txtCSubTotal.Text.Trim()) + Convert.ToDecimal(txtTotCVisaCharge.Text.Trim())))
                {
                    DfinalSettleAmount = (Convert.ToDecimal(txtTotDReimbAmt.Text.Trim()) + Convert.ToDecimal(txtDSubTotal.Text.Trim()) + Convert.ToDecimal(txtdispDebit.Text.Trim()) + Convert.ToDecimal(txtTotDVisaCharge.Text.Trim())) - (Convert.ToDecimal(txtdispCredit.Text.Trim()) + Convert.ToDecimal(txtTotCReimbAmt.Text.Trim()) + Convert.ToDecimal(txtCSubTotal.Text.Trim()) + Convert.ToDecimal(txtTotCVisaCharge.Text.Trim()));
                    txtDfinalSettleAmount.Text = DfinalSettleAmount.ToString();
                    txtDfinalSettleAmount.Text = Convert.ToDecimal(txtDfinalSettleAmount.Text.Trim()).ToString("#0.00");
                    txtCfinalSettleAmount.Text = "0.00";
                }
                else
                {
                    CfinalSettleAmount = (Convert.ToDecimal(txtTotCReimbAmt.Text.Trim()) + Convert.ToDecimal(txtCSubTotal.Text.Trim()) + Convert.ToDecimal(txtdispCredit.Text.Trim()) + Convert.ToDecimal(txtTotCVisaCharge.Text.Trim())) - (Convert.ToDecimal(txtdispDebit.Text.Trim()) + Convert.ToDecimal(txtTotDReimbAmt.Text.Trim()) + Convert.ToDecimal(txtDSubTotal.Text.Trim()) + Convert.ToDecimal(txtTotDVisaCharge.Text.Trim()));
                    txtCfinalSettleAmount.Text = CfinalSettleAmount.ToString();
                    txtCfinalSettleAmount.Text = Convert.ToDecimal(txtCfinalSettleAmount.Text.Trim()).ToString("#0.00");
                    txtDfinalSettleAmount.Text = "0.00";
                }
            }
        }
        protected void txtDNetAdjFeeTax_TextChanged(object sender, EventArgs e)
        {
            if (txtDNetAdjFeeTax.Text == "")
            {
                txtDNetAdjFeeTax.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDNetAdjFeeTax.Text = txtDNetAdjFeeTax.Text.Replace(",", "");
            if (valDecimal(txtDNetAdjFeeTax.Text.Trim()) == false)
            {
                if (Numeric(txtDNetAdjFeeTax.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDNetAdjFeeTax.Text = "0.00";
                    txtDNetAdjFeeTax.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCNetAdjFeeTax_TextChanged(object sender, EventArgs e)
        {
            if (txtCNetAdjFeeTax.Text == "")
            {
                txtCNetAdjFeeTax.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCNetAdjFeeTax.Text = txtCNetAdjFeeTax.Text.Replace(",", "");
            if (valDecimal(txtCNetAdjFeeTax.Text.Trim()) == false)
            {
                if (Numeric(txtCNetAdjFeeTax.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCNetAdjFeeTax.Text = "0.00";
                    txtCNetAdjFeeTax.Focus();
                    return;
                }
            }
            CSubTotal();
        }
        protected void txtDfinalSettleAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtDfinalSettleAmount.Text == "")
            {
                txtDfinalSettleAmount.Text = "0.00";
                return;
            }
            txtDfinalSettleAmount.Text = Convert.ToDecimal(txtDfinalSettleAmount.Text.Trim()).ToString();
        }
        protected void txtCfinalSettleAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtCfinalSettleAmount.Text == "")
            {
                txtCfinalSettleAmount.Text = "0.00";
                return;
            }
            txtCfinalSettleAmount.Text = Convert.ToDecimal(txtCfinalSettleAmount.Text.Trim()).ToString();
        }
        protected void txtDNAFWT_TextChanged(object sender, EventArgs e)
        {
            if (txtDNAFWT.Text == "")
            {
                txtDNAFWT.Text = "0.00";
                DSubTotal();
                return;
            }
            txtDNAFWT.Text = txtDNAFWT.Text.Replace(",", "");
            if (valDecimal(txtDNAFWT.Text.Trim()) == false)
            {
                if (Numeric(txtDNAFWT.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDNAFWT.Text = "0.00";
                    txtDNAFWT.Focus();
                    return;
                }
            }
            DSubTotal();
        }
        protected void txtCNAFWT_TextChanged(object sender, EventArgs e)
        {
            if (txtCNAFWT.Text == "")
            {
                txtCNAFWT.Text = "0.00";
                CSubTotal();
                return;
            }
            txtCNAFWT.Text = txtCNAFWT.Text.Replace(",", "");
            if (valDecimal(txtCNAFWT.Text.Trim()) == false)
            {
                if (Numeric(txtCNAFWT.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCNAFWT.Text = "0.00";
                    txtCNAFWT.Focus();
                    return;
                }
            }
            CSubTotal();
        }
        //==================================End - Debit Credit text boxes===========================================//

        private void DisputeDebit()
        {
            decimal dispDebit = 0;

            dispDebit = Convert.ToDecimal(txtDChrgbckOnUsAmount.Text.Trim()) + Convert.ToDecimal(txtDChrgbckOffUsAmount.Text.Trim()) + Convert.ToDecimal(txtDDebitAdjOnUsAmount.Text.Trim()) + Convert.ToDecimal(txtDDebitAdjOffUsAmount.Text.Trim()) + Convert.ToDecimal(txtDCreditAdjOnUsAmount.Text.Trim()) + Convert.ToDecimal(txtDCreditAdjOffUsAmount.Text.Trim()) + Convert.ToDecimal(txtDReprstOnUsAmount.Text.Trim()) + Convert.ToDecimal(txtDReprstOffUsAmount.Text.Trim());
            txtdispDebit.Text = dispDebit.ToString();
            txtdispDebit.Text = txtdispDebit.Text.Trim().ToString();

            decimal SumDAmt = 0;

            if (enn_name.Trim() == "CASH TREE")
            {
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    txtSumDAmt.Text = "0.00";
                    OracleDataReader drGetTotDispiteAmt = objSettManEntryProc.Oracle_DisputeDebit(enn_id, finn_id, txtCTCBBatchNo.Text, sett_dt);
                    while (drGetTotDispiteAmt.Read())
                    {
                        SumDAmt = Convert.ToDecimal(txtSumDAmt.Text) + Convert.ToDecimal(drGetTotDispiteAmt["DEBIT"].ToString().Trim());
                    }
                    drGetTotDispiteAmt.Dispose();
                    drGetTotDispiteAmt.Close();
                }
                else
                {
                    txtSumDAmt.Text = "0.00";
                    SqlDataReader drGetTotDispiteAmt = objSettManEntryProc.DisputeDebit(enn_id, finn_id, txtCTCBBatchNo.Text, sett_dt);
                    while (drGetTotDispiteAmt.Read())
                    {
                        SumDAmt = Convert.ToDecimal(txtSumDAmt.Text) + Convert.ToDecimal(drGetTotDispiteAmt["DEBIT"].ToString().Trim());
                    }
                    drGetTotDispiteAmt.Dispose();
                    drGetTotDispiteAmt.Close();
                }
                SumDAmt = SumDAmt + Convert.ToDecimal(txtdispDebit.Text.Trim());
                txtSumDAmt.Text = SumDAmt.ToString().Trim();
                txtSumDAmt.Text = Convert.ToDecimal(txtSumDAmt.Text.Trim()).ToString();
            }
            else if (enn_name.Trim() == "VISA")
            {
                txtSumDAmt.Text = "0.00";
            }
            else
            {
                txtSumDAmt.Text = txtdispDebit.Text.Trim();
                txtSumDAmt.Text = Convert.ToDecimal(txtSumDAmt.Text.Trim()).ToString();
            }
            if (Convert.ToDecimal(txtSumDAmt.Text.Trim()) > Convert.ToDecimal(txtSumCAmt.Text.Trim()))
            {
                txtDAdjAmount.Text = "0.00";
                txtDAdjAmount.Text = (Convert.ToDecimal(txtSumDAmt.Text.Trim()) - Convert.ToDecimal(txtSumCAmt.Text.Trim())).ToString();
            }
            else if (txtSumDAmt.Text.Trim() != "0.00")
            {
                txtCAdjAmount.Text = "0.00";
                txtCAdjAmount.Text = (Convert.ToDecimal(txtSumCAmt.Text.Trim()) - Convert.ToDecimal(txtSumDAmt.Text.Trim())).ToString();
            }
            else
            {
                txtDAdjAmount.Text = "0.00";
            }
            txtDAdjAmount.Text = Convert.ToDecimal(txtDAdjAmount.Text.Trim()).ToString();
            txtCAdjAmount.Text = Convert.ToDecimal(txtCAdjAmount.Text.Trim()).ToString();
        }
        private void DisputeCredit()
        {
            decimal dispCredit = 0;

            dispCredit = Convert.ToDecimal(txtCChrgbckOnUsAmount.Text.Trim()) + Convert.ToDecimal(txtCChrgbckOffUsAmount.Text.Trim()) + Convert.ToDecimal(txtCDebitAdjOnUsAmount.Text.Trim()) + Convert.ToDecimal(txtCDebitAdjOffUsAmount.Text.Trim()) + Convert.ToDecimal(txtCCreditAdjOnUsAmount.Text.Trim()) + Convert.ToDecimal(txtCCreditAdjOffUsAmount.Text.Trim()) + Convert.ToDecimal(txtCReprstOnUsAmount.Text.Trim()) + Convert.ToDecimal(txtCReprstOffUsAmount.Text.Trim());
            txtdispCredit.Text = dispCredit.ToString();
            txtdispCredit.Text = txtdispCredit.Text.Trim().ToString();
            decimal SumCAmt = 0;

            if (enn_name.Trim() == "CASH TREE")
            {
                txtSumCAmt.Text = "0.00";
                if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                {
                    OracleDataReader drGetTotDisputeAmt = objSettManEntryProc.Oracle_DisputeCredit(enn_id, finn_id, txtCTCBBatchNo.Text, sett_dt);
                    while (drGetTotDisputeAmt.Read())
                    {
                        SumCAmt = Convert.ToDecimal(txtSumCAmt.Text) + Convert.ToDecimal(drGetTotDisputeAmt["CREDIT"].ToString().Trim());
                    }
                    drGetTotDisputeAmt.Dispose();
                    drGetTotDisputeAmt.Close();
                }
                else
                {
                    SqlDataReader drGetTotDisputeAmt = objSettManEntryProc.DisputeCredit(enn_id, finn_id, txtCTCBBatchNo.Text, sett_dt);
                    while (drGetTotDisputeAmt.Read())
                    {
                        SumCAmt = Convert.ToDecimal(txtSumCAmt.Text) + Convert.ToDecimal(drGetTotDisputeAmt["CREDIT"].ToString().Trim());
                    }
                    drGetTotDisputeAmt.Dispose();
                    drGetTotDisputeAmt.Close();
                }

                SumCAmt = SumCAmt + Convert.ToDecimal(txtdispCredit.Text.Trim());
                txtSumCAmt.Text = SumCAmt.ToString().Trim();
                txtSumCAmt.Text = Convert.ToDecimal(txtSumCAmt.Text.Trim()).ToString();
            }
            else if (enn_name.Trim() == "VISA")
            {
                txtSumCAmt.Text = "0.00";
            }
            else
            {
                txtSumCAmt.Text = txtdispCredit.Text.Trim();
                txtSumCAmt.Text = Convert.ToDecimal(txtSumCAmt.Text.Trim()).ToString();
            }
            if (Convert.ToDecimal(txtSumDAmt.Text.Trim()) < Convert.ToDecimal(txtSumCAmt.Text.Trim()))
            {
                txtCAdjAmount.Text = "0.00";
                txtCAdjAmount.Text = (Convert.ToDecimal(txtSumCAmt.Text.Trim()) - Convert.ToDecimal(txtSumDAmt.Text.Trim())).ToString();
            }
            else if (txtSumCAmt.Text.Trim() != "0.00")
            {
                txtDAdjAmount.Text = "0.00";
                txtDAdjAmount.Text = (Convert.ToDecimal(txtSumDAmt.Text.Trim()) - Convert.ToDecimal(txtSumCAmt.Text.Trim())).ToString();
            }
            else
            {
                txtCAdjAmount.Text = "0.00";
            }
            txtDAdjAmount.Text = Convert.ToDecimal(txtDAdjAmount.Text.Trim()).ToString();
            txtCAdjAmount.Text = Convert.ToDecimal(txtCAdjAmount.Text.Trim()).ToString();
        }
        private void dispTotDebitCreditAmt()
        {
            decimal TotDInterAmt = 0, TotCInterAmt = 0;

            if (enn_name.Trim() == "VISA")
            {
                TotDInterAmt = Convert.ToDecimal(txtVisaDInterIssuer.Text.Trim()) + Convert.ToDecimal(txtVisaDInterAcquirer.Text.Trim()) + Convert.ToDecimal(txtVisaDInterOther.Text.Trim()) + Convert.ToDecimal(txtDChrgbckOnUsAmount.Text.Trim());
                TotCInterAmt = Convert.ToDecimal(txtVisaCInterIssuer.Text.Trim()) + Convert.ToDecimal(txtVisaCInterAcquirer.Text.Trim()) + Convert.ToDecimal(txtVisaCInterOther.Text.Trim()) + Convert.ToDecimal(txtCChrgbckOnUsAmount.Text.Trim());

                txtTotDInterAmt.Text = TotDInterAmt.ToString();
                txtTotCInterAmt.Text = TotCInterAmt.ToString();

                txtTotDInterAmt.Text = Convert.ToDecimal(txtTotDInterAmt.Text.Trim()).ToString();
                txtTotCInterAmt.Text = Convert.ToDecimal(txtTotCInterAmt.Text.Trim()).ToString();
            }
            DisputeDebit();
            DisputeCredit();
            DCfinalSettleAmount();
        }

        //==========CHARGEBACK ONUS==========//
        protected void txtTChrgbckOnUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtTChrgbckOnUsAmount.Text == "")
            {
                txtTChrgbckOnUsAmount.Text = "0";
                dispTotDebitCreditAmt();
                return;
            }
            txtTChrgbckOnUsAmount.Text = txtTChrgbckOnUsAmount.Text.Replace(",", "");
            if (Numeric(txtTChrgbckOnUsAmount.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTChrgbckOnUsAmount.Text = "0";
                dispTotDebitCreditAmt();
                txtTChrgbckOnUsAmount.Focus();
                return;
            }
            DisputeCount();
        }
        protected void txtDChrgbckOnUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtDChrgbckOnUsAmount.Text == "")
            {
                txtDChrgbckOnUsAmount.Text = "0.00";
                dispTotDebitCreditAmt();
                return;
            }
            txtDChrgbckOnUsAmount.Text = txtDChrgbckOnUsAmount.Text.Trim().Replace(",", "");
            if (valDecimal(txtDChrgbckOnUsAmount.Text.Trim()) == false)
            {
                if (Numeric(txtDChrgbckOnUsAmount.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDChrgbckOnUsAmount.Text = "0.00";
                    txtDChrgbckOnUsAmount.Focus();

                    return;
                }
            }
            txtDChrgbckOnUsAmount.Text = Convert.ToDecimal(txtDChrgbckOnUsAmount.Text.Trim()).ToString();

            dispTotDebitCreditAmt();

            if ((enn_name.Trim() == "CASH TREE") && (txtdispDebit.Text.Trim() != "0.00"))
            {
                if (Convert.ToInt32(txtCTCBBatchNo.Text.Trim()) == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Enter CTCB No...!');", true);
                    return;
                }
            }
        }
        protected void txtCChrgbckOnUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtCChrgbckOnUsAmount.Text == "")
            {
                txtCChrgbckOnUsAmount.Text = "0.00";
                dispTotDebitCreditAmt();
                return;
            }
            txtCChrgbckOnUsAmount.Text = txtCChrgbckOnUsAmount.Text.Trim().Replace(",", "");
            if (valDecimal(txtCChrgbckOnUsAmount.Text.Trim()) == false)
            {
                if (Numeric(txtCChrgbckOnUsAmount.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCChrgbckOnUsAmount.Text = "0.00";
                    txtCChrgbckOnUsAmount.Focus();
                    dispTotDebitCreditAmt();
                    return;
                }
            }
            txtCChrgbckOnUsAmount.Text = Convert.ToDecimal(txtCChrgbckOnUsAmount.Text.Trim()).ToString();

            dispTotDebitCreditAmt();

            if ((enn_name.Trim() == "CASH TREE") && (txtdispCredit.Text.Trim() != "0.00"))
            {
                if (Convert.ToInt32(txtCTCBBatchNo.Text.Trim()) == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Enter CTCB No...!');", true);
                    return;
                }
            }
        }

        //==========CHARGEBACK OFFUS==========//
        protected void txtTChrgbckOffUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtTChrgbckOffUsAmount.Text == "")
            {
                txtTChrgbckOffUsAmount.Text = "0";
                dispTotDebitCreditAmt();
                return;
            }
            txtTChrgbckOnUsAmount.Text = txtTChrgbckOnUsAmount.Text.Replace(",", "");
            if (Numeric(txtTChrgbckOnUsAmount.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTChrgbckOnUsAmount.Text = "0";
                txtTChrgbckOnUsAmount.Focus();
                dispTotDebitCreditAmt();
                return;
            }
            DisputeCount();
        }
        protected void txtDChrgbckOffUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtDChrgbckOffUsAmount.Text == "")
            {
                txtDChrgbckOffUsAmount.Text = "0.00";
                dispTotDebitCreditAmt();
                return;
            }
            txtDChrgbckOffUsAmount.Text = txtDChrgbckOffUsAmount.Text.Trim().Replace(",", "");
            if (valDecimal(txtDChrgbckOffUsAmount.Text.Trim()) == false)
            {
                if (Numeric(txtDChrgbckOffUsAmount.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDChrgbckOffUsAmount.Text = "0.00";
                    txtDChrgbckOffUsAmount.Focus();
                    dispTotDebitCreditAmt();
                    return;
                }
            }
            txtDChrgbckOffUsAmount.Text = Convert.ToDecimal(txtDChrgbckOffUsAmount.Text.Trim()).ToString();

            dispTotDebitCreditAmt();

            if ((enn_name.Trim() == "CASH TREE") && (txtdispDebit.Text.Trim() != "0.00"))
            {
                if (Convert.ToInt32(txtCTCBBatchNo.Text.Trim()) == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Enter CTCB No...!');", true);
                    return;
                }
            }
        }
        protected void txtCChrgbckOffUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtCChrgbckOffUsAmount.Text == "")
            {
                txtCChrgbckOffUsAmount.Text = "0.00";
                dispTotDebitCreditAmt();
                return;
            }
            txtCChrgbckOffUsAmount.Text = txtCChrgbckOffUsAmount.Text.Trim().Replace(",", "");
            if (valDecimal(txtCChrgbckOffUsAmount.Text.Trim()) == false)
            {
                if (Numeric(txtCChrgbckOffUsAmount.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCChrgbckOffUsAmount.Text = "0.00";
                    txtCChrgbckOffUsAmount.Focus();
                    dispTotDebitCreditAmt();
                    return;
                }
            }
            txtCChrgbckOffUsAmount.Text = Convert.ToDecimal(txtCChrgbckOffUsAmount.Text.Trim()).ToString();

            dispTotDebitCreditAmt();

            if ((enn_name.Trim() == "CASH TREE") && (txtdispCredit.Text.Trim() != "0.00"))
            {
                if (Convert.ToInt32(txtCTCBBatchNo.Text.Trim()) == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Enter CTCB No...!');", true);
                    return;
                }
            }
        }

        //==========DEBIT ADJUSTMENT ONUS==========//
        protected void txtTDebitAdjOnUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtTDebitAdjOnUsAmount.Text == "")
            {
                txtTDebitAdjOnUsAmount.Text = "0";
                dispTotDebitCreditAmt();
                return;
            }
            txtTChrgbckOnUsAmount.Text = txtTChrgbckOnUsAmount.Text.Replace(",", "");
            if (Numeric(txtTChrgbckOnUsAmount.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTChrgbckOnUsAmount.Text = "0";
                txtTChrgbckOnUsAmount.Focus();
                dispTotDebitCreditAmt();
                return;
            }
            DisputeCount();
        }
        protected void txtDDebitAdjOnUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtDDebitAdjOnUsAmount.Text == "")
            {
                txtDDebitAdjOnUsAmount.Text = "0.00";
                dispTotDebitCreditAmt();
                return;
            }
            txtDDebitAdjOnUsAmount.Text = txtDDebitAdjOnUsAmount.Text.Trim().Replace(",", "");
            if (valDecimal(txtDDebitAdjOnUsAmount.Text.Trim()) == false)
            {
                if (Numeric(txtDDebitAdjOnUsAmount.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDDebitAdjOnUsAmount.Text = "0.00";
                    txtDDebitAdjOnUsAmount.Focus();
                    dispTotDebitCreditAmt();
                    return;
                }
            }
            txtDDebitAdjOnUsAmount.Text = Convert.ToDecimal(txtDDebitAdjOnUsAmount.Text.Trim()).ToString();

            dispTotDebitCreditAmt();

            if ((enn_name.Trim() == "CASH TREE") && (txtdispDebit.Text.Trim() != "0.00"))
            {
                if (Convert.ToInt32(txtCTCBBatchNo.Text.Trim()) == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Enter CTCB No...!');", true);
                    return;
                }
            }
        }
        protected void txtCDebitAdjOnUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtCDebitAdjOnUsAmount.Text == "")
            {
                txtCDebitAdjOnUsAmount.Text = "0.00";
                dispTotDebitCreditAmt();
                return;
            }
            txtCDebitAdjOnUsAmount.Text = txtCDebitAdjOnUsAmount.Text.Trim().Replace(",", "");
            if (valDecimal(txtCDebitAdjOnUsAmount.Text.Trim()) == false)
            {
                if (Numeric(txtCDebitAdjOnUsAmount.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCDebitAdjOnUsAmount.Text = "0.00";
                    dispTotDebitCreditAmt();
                    txtCDebitAdjOnUsAmount.Focus();
                    return;
                }
            }
            txtCDebitAdjOnUsAmount.Text = Convert.ToDecimal(txtCDebitAdjOnUsAmount.Text.Trim()).ToString();

            dispTotDebitCreditAmt();

            if ((enn_name.Trim() == "CASH TREE") && (txtdispCredit.Text.Trim() != "0.00"))
            {
                if (Convert.ToInt32(txtCTCBBatchNo.Text.Trim()) == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Enter CTCB No...!');", true);
                    return;
                }
            }
        }

        //==========DEBIT ADJUSTMENT OFFUS==========//
        protected void txtTDebitAdjOffUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtTDebitAdjOffUsAmount.Text == "")
            {
                txtTDebitAdjOffUsAmount.Text = "0";
                dispTotDebitCreditAmt();
                return;
            }
            txtTChrgbckOnUsAmount.Text = txtTChrgbckOnUsAmount.Text.Replace(",", "");
            if (Numeric(txtTChrgbckOnUsAmount.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTChrgbckOnUsAmount.Text = "0";
                txtTChrgbckOnUsAmount.Focus();
                dispTotDebitCreditAmt();
                return;
            }
            DisputeCount();
        }
        protected void txtDDebitAdjOffUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtDDebitAdjOffUsAmount.Text == "")
            {
                txtDDebitAdjOffUsAmount.Text = "0.00";
                dispTotDebitCreditAmt();
                return;
            }
            txtDDebitAdjOffUsAmount.Text = txtDDebitAdjOffUsAmount.Text.Trim().Replace(",", "");
            if (valDecimal(txtDDebitAdjOffUsAmount.Text.Trim()) == false)
            {
                if (Numeric(txtDDebitAdjOffUsAmount.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDDebitAdjOffUsAmount.Text = "0.00";
                    dispTotDebitCreditAmt();
                    txtDDebitAdjOffUsAmount.Focus();
                    return;
                }
            }
            txtDDebitAdjOffUsAmount.Text = Convert.ToDecimal(txtDDebitAdjOffUsAmount.Text.Trim()).ToString();

            dispTotDebitCreditAmt();

            if ((enn_name.Trim() == "CASH TREE") && (txtdispDebit.Text.Trim() != "0.00"))
            {
                if (Convert.ToInt32(txtCTCBBatchNo.Text.Trim()) == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Enter CTCB No...!');", true);
                    return;
                }
            }
        }
        protected void txtCDebitAdjOffUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtCDebitAdjOffUsAmount.Text == "")
            {
                txtCDebitAdjOffUsAmount.Text = "0.00";
                dispTotDebitCreditAmt();
                return;
            }
            txtCDebitAdjOffUsAmount.Text = txtCDebitAdjOffUsAmount.Text.Trim().Replace(",", "");
            if (valDecimal(txtCDebitAdjOffUsAmount.Text.Trim()) == false)
            {
                if (Numeric(txtCDebitAdjOffUsAmount.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCDebitAdjOffUsAmount.Text = "0.00";
                    txtCDebitAdjOffUsAmount.Focus();
                    dispTotDebitCreditAmt();
                    return;
                }
            }
            txtCDebitAdjOffUsAmount.Text = Convert.ToDecimal(txtCDebitAdjOffUsAmount.Text.Trim()).ToString();

            dispTotDebitCreditAmt();

            if ((enn_name.Trim() == "CASH TREE") && (txtdispCredit.Text.Trim() != "0.00"))
            {
                if (Convert.ToInt32(txtCTCBBatchNo.Text.Trim()) == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Enter CTCB No...!');", true);
                    return;
                }
            }
        }

        //==========CREDIT ADJUSTMENT ONUS==========//
        protected void txtTCreditAdjOnUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtTCreditAdjOnUsAmount.Text == "")
            {
                txtTCreditAdjOnUsAmount.Text = "0";
                dispTotDebitCreditAmt();
                return;
            }
            txtTChrgbckOnUsAmount.Text = txtTChrgbckOnUsAmount.Text.Replace(",", "");
            if (Numeric(txtTChrgbckOnUsAmount.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTChrgbckOnUsAmount.Text = "0";
                dispTotDebitCreditAmt();
                txtTChrgbckOnUsAmount.Focus();
                return;
            }
            DisputeCount();
        }
        protected void txtDCreditAdjOnUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtDCreditAdjOnUsAmount.Text == "")
            {
                txtDCreditAdjOnUsAmount.Text = "0.00";
                dispTotDebitCreditAmt();
                return;
            }
            txtDCreditAdjOnUsAmount.Text = txtDCreditAdjOnUsAmount.Text.Trim().Replace(",", "");
            if (valDecimal(txtDCreditAdjOnUsAmount.Text.Trim()) == false)
            {
                if (Numeric(txtDCreditAdjOnUsAmount.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDCreditAdjOnUsAmount.Text = "0.00";
                    txtDCreditAdjOnUsAmount.Focus();
                    dispTotDebitCreditAmt();
                    return;
                }
            }
            txtDCreditAdjOnUsAmount.Text = Convert.ToDecimal(txtDCreditAdjOnUsAmount.Text.Trim()).ToString();

            dispTotDebitCreditAmt();

            if ((enn_name.Trim() == "CASH TREE") && (txtdispDebit.Text.Trim() != "0.00"))
            {
                if (Convert.ToInt32(txtCTCBBatchNo.Text.Trim()) == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Enter CTCB No...!');", true);
                    return;
                }
            }
        }
        protected void txtCCreditAdjOnUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtCCreditAdjOnUsAmount.Text == "")
            {
                txtCCreditAdjOnUsAmount.Text = "0.00";
                dispTotDebitCreditAmt();
                return;
            }
            txtCCreditAdjOnUsAmount.Text = txtCCreditAdjOnUsAmount.Text.Trim().Replace(",", "");
            if (valDecimal(txtCCreditAdjOnUsAmount.Text.Trim()) == false)
            {
                if (Numeric(txtCCreditAdjOnUsAmount.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCCreditAdjOnUsAmount.Text = "0.00";
                    dispTotDebitCreditAmt();
                    txtCCreditAdjOnUsAmount.Focus();
                    return;
                }
            }
            txtCCreditAdjOnUsAmount.Text = Convert.ToDecimal(txtCCreditAdjOnUsAmount.Text.Trim()).ToString();

            dispTotDebitCreditAmt();

            if ((enn_name.Trim() == "CASH TREE") && (txtdispCredit.Text.Trim() != "0.00"))
            {
                if (Convert.ToInt32(txtCTCBBatchNo.Text.Trim()) == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Enter CTCB No...!');", true);
                    return;
                }
            }
        }

        //==========CREDIT ADJUSTMENT OFFUS==========//
        protected void txtTCreditAdjOffUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtTCreditAdjOffUsAmount.Text == "")
            {
                txtTCreditAdjOffUsAmount.Text = "0";
                dispTotDebitCreditAmt();
                return;
            }
            txtTChrgbckOnUsAmount.Text = txtTChrgbckOnUsAmount.Text.Replace(",", "");
            if (Numeric(txtTChrgbckOnUsAmount.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTChrgbckOnUsAmount.Text = "0";
                txtTChrgbckOnUsAmount.Focus();
                dispTotDebitCreditAmt();
                return;
            }
            DisputeCount();
        }
        protected void txtDCreditAdjOffUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtDCreditAdjOffUsAmount.Text == "")
            {
                txtDCreditAdjOffUsAmount.Text = "0.00";
                dispTotDebitCreditAmt();
                return;
            }
            txtDCreditAdjOffUsAmount.Text = txtDCreditAdjOffUsAmount.Text.Trim().Replace(",", "");
            if (valDecimal(txtDCreditAdjOffUsAmount.Text.Trim()) == false)
            {
                if (Numeric(txtDCreditAdjOffUsAmount.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDCreditAdjOffUsAmount.Text = "0.00";
                    dispTotDebitCreditAmt();
                    txtDCreditAdjOffUsAmount.Focus();
                    return;
                }
            }
            txtDCreditAdjOffUsAmount.Text = Convert.ToDecimal(txtDCreditAdjOffUsAmount.Text.Trim()).ToString();

            dispTotDebitCreditAmt();

            if ((enn_name.Trim() == "CASH TREE") && (txtdispDebit.Text.Trim() != "0.00"))
            {
                if (Convert.ToInt32(txtCTCBBatchNo.Text.Trim()) == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Enter CTCB No...!');", true);
                    return;
                }
            }
        }
        protected void txtCCreditAdjOffUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtCCreditAdjOffUsAmount.Text == "")
            {
                txtCCreditAdjOffUsAmount.Text = "0.00";
                dispTotDebitCreditAmt();
                return;
            }
            txtCCreditAdjOffUsAmount.Text = txtCCreditAdjOffUsAmount.Text.Trim().Replace(",", "");
            if (valDecimal(txtCCreditAdjOffUsAmount.Text.Trim()) == false)
            {
                if (Numeric(txtCCreditAdjOffUsAmount.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCCreditAdjOffUsAmount.Text = "0.00";
                    txtCCreditAdjOffUsAmount.Focus();
                    dispTotDebitCreditAmt();
                    return;
                }
            }
            txtCCreditAdjOffUsAmount.Text = Convert.ToDecimal(txtCCreditAdjOffUsAmount.Text.Trim()).ToString();

            dispTotDebitCreditAmt();

            if ((enn_name.Trim() == "CASH TREE") && (txtdispCredit.Text.Trim() != "0.00"))
            {
                if (Convert.ToInt32(txtCTCBBatchNo.Text.Trim()) == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Enter CTCB No...!');", true);
                    return;
                }
            }
        }

        //==========REPRESENTMENT ONUS==========//
        protected void txtTReprstOnUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtTReprstOnUsAmount.Text == "")
            {
                txtTReprstOnUsAmount.Text = "0";
                dispTotDebitCreditAmt();
                return;
            }
            txtTChrgbckOnUsAmount.Text = txtTChrgbckOnUsAmount.Text.Replace(",", "");
            if (Numeric(txtTChrgbckOnUsAmount.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTChrgbckOnUsAmount.Text = "0";
                txtTChrgbckOnUsAmount.Focus();
                dispTotDebitCreditAmt();
                return;
            }
            DisputeCount();
        }
        protected void txtDReprstOnUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtDReprstOnUsAmount.Text == "")
            {
                txtDReprstOnUsAmount.Text = "0.00";
                dispTotDebitCreditAmt();
                return;
            }
            txtDReprstOnUsAmount.Text = txtDReprstOnUsAmount.Text.Trim().Replace(",", "");
            if (valDecimal(txtDReprstOnUsAmount.Text.Trim()) == false)
            {
                if (Numeric(txtDReprstOnUsAmount.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDReprstOnUsAmount.Text = "0.00";
                    dispTotDebitCreditAmt();
                    txtDReprstOnUsAmount.Focus();
                    return;
                }
            }
            txtDReprstOnUsAmount.Text = Convert.ToDecimal(txtDReprstOnUsAmount.Text.Trim()).ToString();

            dispTotDebitCreditAmt();

            if ((enn_name.Trim() == "CASH TREE") && (txtdispDebit.Text.Trim() != "0.00"))
            {
                if (Convert.ToInt32(txtCTCBBatchNo.Text.Trim()) == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Enter CTCB No...!');", true);
                    return;
                }
            }
        }
        protected void txtCReprstOnUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtCReprstOnUsAmount.Text == "")
            {
                txtCReprstOnUsAmount.Text = "0.00";
                dispTotDebitCreditAmt();
                return;
            }
            txtCReprstOnUsAmount.Text = txtCReprstOnUsAmount.Text.Trim().Replace(",", "");
            if (valDecimal(txtCReprstOnUsAmount.Text.Trim()) == false)
            {
                if (Numeric(txtCReprstOnUsAmount.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCReprstOnUsAmount.Text = "0.00";
                    dispTotDebitCreditAmt();
                    txtCReprstOnUsAmount.Focus();
                    return;
                }
            }
            txtCReprstOnUsAmount.Text = Convert.ToDecimal(txtCReprstOnUsAmount.Text.Trim()).ToString();

            dispTotDebitCreditAmt();

            if ((enn_name.Trim() == "CASH TREE") && (txtdispCredit.Text.Trim() != "0.00"))
            {
                if (Convert.ToInt32(txtCTCBBatchNo.Text.Trim()) == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Enter CTCB No...!');", true);
                    return;
                }
            }
        }

        //==========REPRESENTMENT ONUS==========//
        protected void txtTReprstOffUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtTReprstOffUsAmount.Text == "")
            {
                txtTReprstOffUsAmount.Text = "0";
                dispTotDebitCreditAmt();
                return;
            }
            txtTChrgbckOnUsAmount.Text = txtTChrgbckOnUsAmount.Text.Replace(",", "");
            if (Numeric(txtTChrgbckOnUsAmount.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTChrgbckOnUsAmount.Text = "0";
                dispTotDebitCreditAmt();
                txtTChrgbckOnUsAmount.Focus();
                return;
            }
            DisputeCount();
        }
        protected void txtDReprstOffUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtDReprstOffUsAmount.Text == "")
            {
                txtDReprstOffUsAmount.Text = "0.00";
                dispTotDebitCreditAmt();
                return;
            }
            txtDReprstOffUsAmount.Text = txtDReprstOffUsAmount.Text.Trim().Replace(",", "");
            if (valDecimal(txtDReprstOffUsAmount.Text.Trim()) == false)
            {
                if (Numeric(txtDReprstOffUsAmount.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDReprstOffUsAmount.Text = "0.00";
                    dispTotDebitCreditAmt();
                    txtDReprstOffUsAmount.Focus();
                    return;
                }
            }
            txtDReprstOffUsAmount.Text = Convert.ToDecimal(txtDReprstOffUsAmount.Text.Trim()).ToString();

            dispTotDebitCreditAmt();

            if ((enn_name.Trim() == "CASH TREE") && (txtdispDebit.Text.Trim() != "0.00"))
            {
                if (Convert.ToInt32(txtCTCBBatchNo.Text.Trim()) == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Enter CTCB No...!');", true);
                    return;
                }
            }
        }
        protected void txtCReprstOffUsAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtCReprstOffUsAmount.Text == "")
            {
                txtCReprstOffUsAmount.Text = "0.00";
                dispTotDebitCreditAmt();
                return;
            }
            txtCReprstOffUsAmount.Text = txtCReprstOffUsAmount.Text.Trim().Replace(",", "");
            if (valDecimal(txtCReprstOffUsAmount.Text.Trim()) == false)
            {
                if (Numeric(txtCReprstOffUsAmount.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtCReprstOffUsAmount.Text = "0.00";
                    dispTotDebitCreditAmt();
                    txtCReprstOffUsAmount.Focus();
                    return;
                }
            }
            txtCReprstOffUsAmount.Text = Convert.ToDecimal(txtCReprstOffUsAmount.Text.Trim()).ToString();

            dispTotDebitCreditAmt();

            if ((enn_name.Trim() == "CASH TREE") && (txtdispCredit.Text.Trim() != "0.00"))
            {
                if (Convert.ToInt32(txtCTCBBatchNo.Text.Trim()) == 0)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please Enter CTCB No...!');", true);
                    return;
                }
            }
        }

        protected void txtTAcqBIAF_TextChanged(object sender, EventArgs e)
        {
            if (txtTAcqBIAF.Text == "")
            {
                txtTAcqBIAF.Text = "0";
                return;
            }

            txtTAcqBIAF.Text = txtTAcqBIAF.Text.Trim().Replace(",", "");
            if (Numeric(txtTAcqBIAF.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTAcqBIAF.Text = "0";
                txtTAcqBIAF.Focus();
                return;
            }
        }
        protected void txtTAcqBIAFS_TextChanged(object sender, EventArgs e)
        {
            if (txtTAcqBIAFS.Text == "")
            {
                txtTAcqBIAFS.Text = "0";
                return;
            }
            txtTAcqBIAFS.Text = txtTAcqBIAFS.Text.Trim().Replace(",", "");
            if (Numeric(txtTAcqBIAFS.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTAcqBIAFS.Text = "0";
                txtTAcqBIAFS.Focus();
                return;
            }
        }
        protected void txtTAcqBIDeclined_TextChanged(object sender, EventArgs e)
        {
            if (txtTAcqBIDeclined.Text == "")
            {
                txtTAcqBIDeclined.Text = "0";
                return;
            }
            txtTAcqBIDeclined.Text = txtTAcqBIDeclined.Text.Trim().Replace(",", "");
            if (Numeric(txtTAcqBIDeclined.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTAcqBIDeclined.Text = "0";
                txtTAcqBIDeclined.Focus();
                return;
            }
        }
        protected void txtTAcqWDLAF_TextChanged(object sender, EventArgs e)
        {
            if (txtTAcqWDLAF.Text == "")
            {
                txtTAcqWDLAF.Text = "0";
                return;
            }

            txtTAcqWDLAF.Text = txtTAcqWDLAF.Text.Trim().Replace(",", "");
            if (Numeric(txtTAcqWDLAF.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTAcqWDLAF.Text = "0";
                txtTAcqWDLAF.Focus();
                return;
            }
        }
        protected void txtTAcqWDLAFS_TextChanged(object sender, EventArgs e)
        {
            if (txtTAcqWDLAFS.Text == "")
            {
                txtTAcqWDLAFS.Text = "0";
                return;
            }
            txtTAcqWDLAFS.Text = txtTAcqWDLAFS.Text.Trim().Replace(",", "");
            if (Numeric(txtTAcqWDLAFS.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTAcqWDLAFS.Text = "0";
                txtTAcqWDLAFS.Focus();
                return;
            }
        }
        protected void txtTAcqWDLDeclined_TextChanged(object sender, EventArgs e)
        {
            if (txtTAcqWDLDeclined.Text == "")
            {
                txtTAcqWDLDeclined.Text = "0";
                return;
            }
            txtTAcqWDLDeclined.Text = txtTAcqWDLDeclined.Text.Trim().Replace(",", "");
            if (Numeric(txtTAcqWDLDeclined.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTAcqWDLDeclined.Text = "0";
                txtTAcqWDLDeclined.Focus();
                return;
            }
        }
        protected void txtTAcqWDLAmt_TextChanged(object sender, EventArgs e)
        {
            if (txtTAcqWDLAmt.Text == "")
            {
                txtTAcqWDLAmt.Text = "0";
                return;
            }
            txtTAcqWDLAmt.Text = txtTAcqWDLAmt.Text.Trim().Replace(",", "");
            if (Numeric(txtTAcqWDLAmt.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTAcqWDLAmt.Text = "0";
                txtTAcqWDLAmt.Focus();
                return;
            }
        }
        protected void txtTIssBIAF_TextChanged(object sender, EventArgs e)
        {
            if (txtTIssBIAF.Text == "")
            {
                txtTIssBIAF.Text = "0";
                return;
            }

            txtTIssBIAF.Text = txtTIssBIAF.Text.Trim().Replace(",", "");
            if (Numeric(txtTIssBIAF.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTIssBIAF.Text = "0";
                txtTIssBIAF.Focus();
                return;
            }
        }
        protected void txtTIssBIAFS_TextChanged(object sender, EventArgs e)
        {
            if (txtTIssBIAFS.Text == "")
            {
                txtTIssBIAFS.Text = "0";
                return;
            }
            txtTIssBIAFS.Text = txtTIssBIAFS.Text.Trim().Replace(",", "");
            if (Numeric(txtTIssBIAFS.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTIssBIAFS.Text = "0";
                txtTIssBIAFS.Focus();
                return;
            }
        }
        protected void txtTIssBIASF_TextChanged(object sender, EventArgs e)
        {
            if (txtTIssBIASF.Text == "")
            {
                txtTIssBIASF.Text = "0";
                return;
            }
            txtTIssBIASF.Text = txtTIssBIASF.Text.Trim().Replace(",", "");
            if (Numeric(txtTIssBIASF.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTIssBIASF.Text = "0";
                txtTIssBIASF.Focus();
                return;
            }
        }
        protected void txtTIssBIASFS_TextChanged(object sender, EventArgs e)
        {
            if (txtTIssBIASFS.Text == "")
            {
                txtTIssBIASFS.Text = "0";
                return;
            }
            txtTIssBIASFS.Text = txtTIssBIASFS.Text.Trim().Replace(",", "");
            if (Numeric(txtTIssBIASFS.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTIssBIASFS.Text = "0";
                txtTIssBIASFS.Focus();
                return;
            }
        }
        protected void txtTIssBIDeclined_TextChanged(object sender, EventArgs e)
        {
            if (txtTIssBIDeclined.Text == "")
            {
                txtTIssBIDeclined.Text = "0";
                return;
            }
            txtTIssBIDeclined.Text = txtTIssBIDeclined.Text.Trim().Replace(",", "");
            if (Numeric(txtTIssBIDeclined.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTIssBIDeclined.Text = "0";
                txtTIssBIDeclined.Focus();
                return;
            }
        }
        protected void txtTIssBIDeclinedSF_TextChanged(object sender, EventArgs e)
        {
            if (txtTIssBIDeclinedSF.Text == "")
            {
                txtTIssBIDeclinedSF.Text = "0";
                return;
            }
            txtTIssBIDeclinedSF.Text = txtTIssBIDeclinedSF.Text.Trim().Replace(",", "");
            if (Numeric(txtTIssBIDeclinedSF.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTIssBIDeclinedSF.Text = "0";
                txtTIssBIDeclinedSF.Focus();
                return;
            }
        }
        protected void txtTIssWDLAF_TextChanged(object sender, EventArgs e)
        {
            if (txtTIssWDLAF.Text == "")
            {
                txtTIssWDLAF.Text = "0";
                return;
            }

            txtTIssWDLAF.Text = txtTIssWDLAF.Text.Trim().Replace(",", "");
            if (Numeric(txtTIssWDLAF.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTIssWDLAF.Text = "0";
                txtTIssWDLAF.Focus();
                return;
            }
        }
        protected void txtTIssWDLAFS_TextChanged(object sender, EventArgs e)
        {
            if (txtTIssWDLAFS.Text == "")
            {
                txtTIssWDLAFS.Text = "0";
                return;
            }
            txtTIssWDLAFS.Text = txtTIssWDLAFS.Text.Trim().Replace(",", "");
            if (Numeric(txtTIssWDLAFS.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTIssWDLAFS.Text = "0";
                txtTIssWDLAFS.Focus();
                return;
            }
        }
        protected void txtTIssWDLAFSF_TextChanged(object sender, EventArgs e)
        {
            if (txtTIssWDLAFSF.Text == "")
            {
                txtTIssWDLAFSF.Text = "0";
                return;
            }
            txtTIssWDLAFSF.Text = txtTIssWDLAFSF.Text.Trim().Replace(",", "");
            if (Numeric(txtTIssWDLAFSF.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTIssWDLAFSF.Text = "0";
                txtTIssWDLAFSF.Focus();
                return;
            }
        }
        protected void txtTIssWDLAFSFT_TextChanged(object sender, EventArgs e)
        {
            if (txtTIssWDLAFSFT.Text == "")
            {
                txtTIssWDLAFSFT.Text = "0";
                return;
            }
            txtTIssWDLAFSFT.Text = txtTIssWDLAFSFT.Text.Trim().Replace(",", "");
            if (Numeric(txtTIssWDLAFSFT.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTIssWDLAFSFT.Text = "0";
                txtTIssWDLAFSFT.Focus();
                return;
            }
        }
        protected void txtTIssWDLDeclined_TextChanged(object sender, EventArgs e)
        {
            if (txtTIssWDLDeclined.Text == "")
            {
                txtTIssWDLDeclined.Text = "0";
                return;
            }
            txtTIssWDLDeclined.Text = txtTIssWDLDeclined.Text.Trim().Replace(",", "");
            if (Numeric(txtTIssWDLDeclined.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTIssWDLDeclined.Text = "0";
                txtTIssWDLDeclined.Focus();
                return;
            }
        }
        protected void txtTIssWDLDeclinedSF_TextChanged(object sender, EventArgs e)
        {
            if (txtTIssWDLDeclinedSF.Text == "")
            {
                txtTIssWDLDeclinedSF.Text = "0";
                return;
            }
            txtTIssWDLDeclinedSF.Text = txtTIssWDLDeclinedSF.Text.Trim().Replace(",", "");
            if (Numeric(txtTIssWDLDeclinedSF.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTIssWDLDeclinedSF.Text = "0";
                txtTIssWDLDeclinedSF.Focus();
                return;
            }
        }
        protected void txtTIssWDLAmt_TextChanged(object sender, EventArgs e)
        {
            if (txtTIssWDLAmt.Text == "")
            {
                txtTIssWDLAmt.Text = "0";
                return;
            }
            txtTIssWDLAmt.Text = txtTIssWDLAmt.Text.Trim().Replace(",", "");
            if (Numeric(txtTIssWDLAmt.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtTIssWDLAmt.Text = "0";
                txtTIssWDLAmt.Focus();
                return;
            }
        }
        //================================================================================================

        //===============================VISA Settlement Process===========================//
        //=====================VISA - INTERCHANGE VALUE============================//
        private void interchange_amt()
        {
            decimal TotDInterAmt = 0, TotCInterAmt = 0;

            TotDInterAmt = Convert.ToDecimal(txtVisaDInterIssuer.Text.Trim()) + Convert.ToDecimal(txtVisaDInterAcquirer.Text.Trim()) + Convert.ToDecimal(txtVisaDInterOther.Text.Trim()) + Convert.ToDecimal(txtDChrgbckOnUsAmount.Text.Trim());
            txtTotDInterAmt.Text = TotDInterAmt.ToString();
            txtTotDInterAmt.Text = Convert.ToDecimal(txtTotDInterAmt.Text.Trim()).ToString();

            TotCInterAmt = Convert.ToDecimal(txtVisaCInterIssuer.Text.Trim()) + Convert.ToDecimal(txtVisaCInterAcquirer.Text.Trim()) + Convert.ToDecimal(txtVisaCInterOther.Text.Trim()) + Convert.ToDecimal(txtCChrgbckOnUsAmount.Text.Trim());
            txtTotCInterAmt.Text = TotCInterAmt.ToString();
            txtTotCInterAmt.Text = Convert.ToDecimal(txtTotCInterAmt.Text.Trim()).ToString();
        }

        //VISA - INTERCHANGE VALUE - ACQUIRER
        protected void txtVisaCntInterAcquirer_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaCntInterAcquirer.Text == "")
            {
                txtVisaCntInterAcquirer.Text = "0";
                CntInterTotal();
                return;
            }
            txtVisaCntInterAcquirer.Text = txtVisaCntInterAcquirer.Text.Trim().Replace(",", "");
            if (Numeric(txtVisaCntInterAcquirer.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtVisaCntInterAcquirer.Text = "0";
                txtVisaCntInterAcquirer.Focus();
                return;
            }
            CntInterTotal();
        }
        protected void txtVisaDInterAcquirer_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaDInterAcquirer.Text == "")
            {
                txtVisaDInterAcquirer.Text = "0.00";
                interchange_amt();
                return;
            }
            txtVisaDInterAcquirer.Text = txtVisaDInterAcquirer.Text.Trim().Replace(",", "");
            if (valDecimal(txtVisaDInterAcquirer.Text.Trim()) == false)
            {
                if (Numeric(txtVisaDInterAcquirer.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtVisaDInterAcquirer.Text = "0.00";
                    txtVisaDInterAcquirer.Focus();
                    return;
                }
            }
            interchange_amt();
        }
        protected void txtVisaCInterAcquirer_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaCInterAcquirer.Text == "")
            {
                txtVisaCInterAcquirer.Text = "0.00";
                interchange_amt();
                return;
            }
            txtVisaCInterAcquirer.Text = txtVisaCInterAcquirer.Text.Trim().Replace(",", "");
            if (valDecimal(txtVisaCInterAcquirer.Text.Trim()) == false)
            {
                if (Numeric(txtVisaCInterAcquirer.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtVisaCInterAcquirer.Text = "0.00";
                    txtVisaCInterAcquirer.Focus();
                    return;
                }
            }
            interchange_amt();
        }
        //VISA - INTERCHANGE VALUE - ISSUER
        protected void txtVisaCntInterIssuer_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaCntInterIssuer.Text == "")
            {
                txtVisaCntInterIssuer.Text = "0";
                CntInterTotal();
                return;
            }
            txtVisaCntInterIssuer.Text = txtVisaCntInterIssuer.Text.Trim().Replace(",", "");
            if (Numeric(txtVisaCntInterIssuer.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtVisaCntInterIssuer.Text = "0";
                txtVisaCntInterIssuer.Focus();
                return;
            }
            CntInterTotal();
        }
        protected void txtVisaDInterIssuer_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaDInterIssuer.Text == "")
            {
                txtVisaDInterIssuer.Text = "0.00";
                interchange_amt();
                return;
            }
            txtVisaDInterIssuer.Text = txtVisaDInterIssuer.Text.Trim().Replace(",", "");
            if (valDecimal(txtVisaDInterIssuer.Text.Trim()) == false)
            {
                if (Numeric(txtVisaDInterIssuer.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtVisaDInterIssuer.Text = "0.00";
                    txtVisaDInterIssuer.Focus();
                    return;
                }
            }
            interchange_amt();
        }
        protected void txtVisaCInterIssuer_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaCInterIssuer.Text == "")
            {
                txtVisaCInterIssuer.Text = "0.00";
                interchange_amt();
                return;
            }
            txtVisaCInterIssuer.Text = txtVisaCInterIssuer.Text.Trim().Replace(",", "");
            if (valDecimal(txtVisaCInterIssuer.Text.Trim()) == false)
            {
                if (Numeric(txtVisaCInterIssuer.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtVisaCInterIssuer.Text = "0.00";
                    txtVisaCInterIssuer.Focus();
                    return;
                }
            }
            interchange_amt();
        }
        //VISA - INTERCHANGE VALUE - OTHER
        protected void txtVisaCntInterOther_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaCntInterOther.Text == "")
            {
                txtVisaCntInterOther.Text = "0";
                CntInterTotal();
                return;
            }
            txtVisaCntInterOther.Text = txtVisaCntInterOther.Text.Trim().Replace(",", "");
            if (Numeric(txtVisaCntInterOther.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtVisaCntInterOther.Text = "0";
                txtVisaCntInterOther.Focus();
                return;
            }
            CntInterTotal();
        }
        protected void txtVisaDInterOther_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaDInterOther.Text == "")
            {
                txtVisaDInterOther.Text = "0.00";
                interchange_amt();
                return;
            }
            txtVisaDInterOther.Text = txtVisaDInterOther.Text.Trim().Replace(",", "");
            if (valDecimal(txtVisaDInterOther.Text.Trim()) == false)
            {
                if (Numeric(txtVisaDInterOther.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtVisaDInterOther.Text = "0.00";
                    txtVisaDInterOther.Focus();
                    return;
                }
            }
            interchange_amt();
        }
        protected void txtVisaCInterOther_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaCInterOther.Text == "")
            {
                txtVisaCInterOther.Text = "0.00";
                interchange_amt();
                return;
            }
            txtVisaCInterOther.Text = txtVisaCInterOther.Text.Trim().Replace(",", "");
            if (valDecimal(txtVisaCInterOther.Text.Trim()) == false)
            {
                if (Numeric(txtVisaCInterOther.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtVisaCInterOther.Text = "0.00";
                    txtVisaCInterOther.Focus();
                    return;
                }
            }
            interchange_amt();
        }
        //VISA - INTERCHANGE VALUE - TOTAL
        protected void txtVisaCntInterTotal_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaCntInterTotal.Text == "")
            {
                txtVisaCntInterTotal.Text = "0";
                return;
            }
            txtVisaCntInterTotal.Text = txtVisaCntInterTotal.Text.Trim().Replace(",", "");
            if (Numeric(txtVisaCntInterTotal.Text.Trim()) == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers...!');", true);
                txtVisaCntInterTotal.Text = "0";
                txtVisaCntInterTotal.Focus();
                return;
            }
        }
        protected void txtTotDInterAmt_TextChanged(object sender, EventArgs e)
        {
            if (txtTotDInterAmt.Text == "")
            {
                txtTotDInterAmt.Text = "0.00";
                return;
            }
            txtTotDInterAmt.Text = txtTotDInterAmt.Text.Trim().Replace(",", "");
            if (valDecimal(txtTotDInterAmt.Text.Trim()) == false)
            {
                if (Numeric(txtTotDInterAmt.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtTotDInterAmt.Text = "0.00";
                    txtTotDInterAmt.Focus();
                    return;
                }
            }
        }
        protected void txtTotCInterAmt_TextChanged(object sender, EventArgs e)
        {
            if (txtTotCInterAmt.Text == "")
            {
                txtTotCInterAmt.Text = "0.00";
                return;
            }
            txtTotCInterAmt.Text = txtTotCInterAmt.Text.Trim().Replace(",", "");
            if (valDecimal(txtTotCInterAmt.Text.Trim()) == false)
            {
                if (Numeric(txtTotCInterAmt.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtTotCInterAmt.Text = "0.00";
                    txtTotCInterAmt.Focus();
                    return;
                }
            }
        }

        //=====================VISA - REIMBURSMENT VALUE============================//
        private void REIMBURSMENT()
        {
            decimal TotDReimbAmt = 0, TotCReimbAmt = 0;

            TotDReimbAmt = Convert.ToDecimal(txtVisaDReimburAcquirer.Text.Trim()) + Convert.ToDecimal(txtVisaDReimburIssuer.Text.Trim()) + Convert.ToDecimal(txtVisaDReimburOther.Text.Trim());
            TotCReimbAmt = Convert.ToDecimal(txtVisaCReimburAcquirer.Text.Trim()) + Convert.ToDecimal(txtVisaCReimburIssuer.Text.Trim()) + Convert.ToDecimal(txtVisaCReimburOther.Text.Trim());

            txtTotDReimbAmt.Text = TotDReimbAmt.ToString();
            txtTotCReimbAmt.Text = TotCReimbAmt.ToString();

            txtTotDReimbAmt.Text = Convert.ToDecimal(txtTotDReimbAmt.Text.Trim()).ToString();
            txtTotCReimbAmt.Text = Convert.ToDecimal(txtTotCReimbAmt.Text.Trim()).ToString();
        }
        //VISA - REIMBURSMENT VALUE - ACQUIRER
        protected void txtVisaDReimburAcquirer_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaDReimburAcquirer.Text == "")
            {
                txtVisaDReimburAcquirer.Text = "0.00";
                REIMBURSMENT();
                return;
            }
            txtVisaDReimburAcquirer.Text = txtVisaDReimburAcquirer.Text.Trim().Replace(",", "");
            if (valDecimal(txtDReprstOffUsAmount.Text.Trim()) == false)
            {
                if (Numeric(txtDReprstOffUsAmount.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtDReprstOffUsAmount.Text = "0.00";
                    txtDReprstOffUsAmount.Focus();
                    return;
                }
            }
            REIMBURSMENT();
        }
        protected void txtVisaCReimburAcquirer_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaCReimburAcquirer.Text == "")
            {
                txtVisaCReimburAcquirer.Text = "0.00";
                REIMBURSMENT();
                return;
            }
            txtVisaCReimburAcquirer.Text = txtVisaCReimburAcquirer.Text.Trim().Replace(",", "");
            if (valDecimal(txtVisaCReimburAcquirer.Text.Trim()) == false)
            {
                if (Numeric(txtVisaCReimburAcquirer.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtVisaCReimburAcquirer.Text = "0.00";
                    txtVisaCReimburAcquirer.Focus();
                    return;
                }
            }
            REIMBURSMENT();
        }
        //VISA - REIMBURSMENT VALUE - ISSUER
        protected void txtVisaDReimburIssuer_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaDReimburIssuer.Text == "")
            {
                txtVisaDReimburIssuer.Text = "0.00";
                REIMBURSMENT();
                return;
            }
            txtVisaDReimburIssuer.Text = txtVisaDReimburIssuer.Text.Trim().Replace(",", "");
            if (valDecimal(txtVisaDReimburIssuer.Text.Trim()) == false)
            {
                if (Numeric(txtVisaDReimburIssuer.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtVisaDReimburIssuer.Text = "0.00";
                    txtVisaDReimburIssuer.Focus();
                    return;
                }
            }
            REIMBURSMENT();
        }
        protected void txtVisaCReimburIssuer_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaCReimburIssuer.Text == "")
            {
                txtVisaCReimburIssuer.Text = "0.00";
                REIMBURSMENT();
                return;
            }
            txtVisaCReimburIssuer.Text = txtVisaCReimburIssuer.Text.Trim().Replace(",", "");
            if (valDecimal(txtVisaCReimburIssuer.Text.Trim()) == false)
            {
                if (Numeric(txtVisaCReimburIssuer.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtVisaCReimburIssuer.Text = "0.00";
                    txtVisaCReimburIssuer.Focus();
                    return;
                }
            }
            REIMBURSMENT();
        }
        //VISA - REIMBURSMENT VALUE - OTHER
        protected void txtVisaDReimburOther_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaDReimburOther.Text == "")
            {
                txtVisaDReimburOther.Text = "0.00";
                REIMBURSMENT();
                return;
            }
            txtVisaDReimburOther.Text = txtVisaDReimburOther.Text.Trim().Replace(",", "");
            if (valDecimal(txtVisaDReimburOther.Text.Trim()) == false)
            {
                if (Numeric(txtVisaDReimburOther.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtVisaDReimburOther.Text = "0.00";
                    txtVisaDReimburOther.Focus();
                    return;
                }
            }
            REIMBURSMENT();
        }
        protected void txtVisaCReimburOther_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaCReimburOther.Text == "")
            {
                txtVisaCReimburOther.Text = "0.00";
                REIMBURSMENT();
                return;
            }
            txtVisaCReimburOther.Text = txtVisaCReimburOther.Text.Trim().Replace(",", "");
            if (valDecimal(txtVisaCReimburOther.Text.Trim()) == false)
            {
                if (Numeric(txtVisaCReimburOther.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtVisaCReimburOther.Text = "0.00";
                    txtVisaCReimburOther.Focus();
                    return;
                }
            }
            REIMBURSMENT();
        }
        //VISA - REIMBURSMENT VALUE - TOTAL
        protected void txtTotDReimbAmt_TextChanged(object sender, EventArgs e)
        {
            if (txtTotDReimbAmt.Text == "")
            {
                txtTotDReimbAmt.Text = "0.00";
                return;
            }
            txtTotDReimbAmt.Text = txtTotDReimbAmt.Text.Trim().Replace(",", "");
            if (valDecimal(txtTotDReimbAmt.Text.Trim()) == false)
            {
                if (Numeric(txtTotDReimbAmt.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtTotDReimbAmt.Text = "0.00";
                    txtTotDReimbAmt.Focus();
                    return;
                }
            }
        }
        protected void txtTotCReimbAmt_TextChanged(object sender, EventArgs e)
        {
            if (txtTotCReimbAmt.Text == "")
            {
                txtTotCReimbAmt.Text = "0.00";
                return;
            }
            txtTotCReimbAmt.Text = txtTotCReimbAmt.Text.Trim().Replace(",", "");
            if (valDecimal(txtTotCReimbAmt.Text.Trim()) == false)
            {
                if (Numeric(txtTotCReimbAmt.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtTotCReimbAmt.Text = "0.00";
                    txtTotCReimbAmt.Focus();
                    return;
                }
            }
        }

        //=====================================VISA - CHARGES================================//
        private void VISACHARGE()
        {
            decimal TotDVisaCharge = 0, TotCVisaCharge = 0;

            TotDVisaCharge = Convert.ToDecimal(txtVisaDVChrgAcquirer.Text.Trim()) + Convert.ToDecimal(txtVisaDVChrgIssuer.Text.Trim()) + Convert.ToDecimal(txtVisaDVChrgOther.Text.Trim());
            TotCVisaCharge = Convert.ToDecimal(txtVisaCVChrgAcquirer.Text.Trim()) + Convert.ToDecimal(txtVisaCVChrgIssuer.Text.Trim()) + Convert.ToDecimal(txtVisaCVChrgOther.Text.Trim());

            txtTotDVisaCharge.Text = TotDVisaCharge.ToString();
            txtTotCVisaCharge.Text = TotCVisaCharge.ToString();

            txtTotDVisaCharge.Text = Convert.ToDecimal(txtTotDVisaCharge.Text.Trim()).ToString();
            txtTotCVisaCharge.Text = Convert.ToDecimal(txtTotCVisaCharge.Text.Trim()).ToString();
        }
        //VISA - CHARGES - ACQUIRER
        protected void txtVisaDVChrgAcquirer_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaDVChrgAcquirer.Text == "")
            {
                txtVisaDVChrgAcquirer.Text = "0.00";
                VISACHARGE();
                return;
            }
            txtVisaDVChrgAcquirer.Text = txtVisaDVChrgAcquirer.Text.Trim().Replace(",", "");
            if (valDecimal(txtVisaDVChrgAcquirer.Text.Trim()) == false)
            {
                if (Numeric(txtVisaDVChrgAcquirer.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtVisaDVChrgAcquirer.Text = "0.00";
                    txtVisaDVChrgAcquirer.Focus();
                    return;
                }
            }
            VISACHARGE();
        }
        protected void txtVisaCVChrgAcquirer_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaCVChrgAcquirer.Text == "")
            {
                txtVisaCVChrgAcquirer.Text = "0.00";
                VISACHARGE();
                return;
            }
            txtVisaCVChrgAcquirer.Text = txtVisaCVChrgAcquirer.Text.Trim().Replace(",", "");
            if (valDecimal(txtVisaCVChrgAcquirer.Text.Trim()) == false)
            {
                if (Numeric(txtVisaCVChrgAcquirer.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtVisaCVChrgAcquirer.Text = "0.00";
                    txtVisaCVChrgAcquirer.Focus();
                    return;
                }
            }
            VISACHARGE();
        }
        //VISA - CHARGES - ISSUER
        protected void txtVisaDVChrgIssuer_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaDVChrgIssuer.Text == "")
            {
                txtVisaDVChrgIssuer.Text = "0.00";
                VISACHARGE();
                return;
            }
            txtVisaDVChrgIssuer.Text = txtVisaDVChrgIssuer.Text.Trim().Replace(",", "");
            if (valDecimal(txtVisaDVChrgIssuer.Text.Trim()) == false)
            {
                if (Numeric(txtVisaDVChrgIssuer.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtVisaDVChrgIssuer.Text = "0.00";
                    txtVisaDVChrgIssuer.Focus();
                    return;
                }
            }
            VISACHARGE();
        }
        protected void txtVisaCVChrgIssuer_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaCVChrgIssuer.Text == "")
            {
                txtVisaCVChrgIssuer.Text = "0.00";
                VISACHARGE();
                return;
            }
            txtVisaCVChrgIssuer.Text = txtVisaCVChrgIssuer.Text.Trim().Replace(",", "");
            if (valDecimal(txtVisaCVChrgIssuer.Text.Trim()) == false)
            {
                if (Numeric(txtVisaCVChrgIssuer.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtVisaCVChrgIssuer.Text = "0.00";
                    txtVisaCVChrgIssuer.Focus();
                    return;
                }
            }
            VISACHARGE();
        }
        //VISA - CHARGES - MARK UP
        protected void txtVisaDMMarkup_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaDMMarkup.Text == "")
            {
                txtVisaDMMarkup.Text = "0.00";
                return;
            }
            txtVisaDMMarkup.Text = txtVisaDMMarkup.Text.Trim().Replace(",", "");
            if (valDecimal(txtVisaDMMarkup.Text.Trim()) == false)
            {
                if (Numeric(txtVisaDMMarkup.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtVisaDMMarkup.Text = "0.00";
                    txtVisaDMMarkup.Focus();
                    return;
                }
            }
        }
        protected void txtVisaCMMarkup_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaCMMarkup.Text == "")
            {
                txtVisaCMMarkup.Text = "0.00";
                return;
            }
            txtVisaCMMarkup.Text = txtVisaCMMarkup.Text.Trim().Replace(",", "");
            if (valDecimal(txtVisaCMMarkup.Text.Trim()) == false)
            {
                if (Numeric(txtVisaCMMarkup.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtVisaCMMarkup.Text = "0.00";
                    txtVisaCMMarkup.Focus();
                    return;
                }
            }
        }
        //VISA - CHARGES - OTHER
        protected void txtVisaDVChrgOther_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaDVChrgOther.Text == "")
            {
                txtVisaDVChrgOther.Text = "0.00";
                VISACHARGE();
                return;
            }
            txtVisaDVChrgOther.Text = txtVisaDVChrgOther.Text.Trim().Replace(",", "");
            if (valDecimal(txtVisaDVChrgOther.Text.Trim()) == false)
            {
                if (Numeric(txtVisaDVChrgOther.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtVisaDVChrgOther.Text = "0.00";
                    txtVisaDVChrgOther.Focus();
                    return;
                }
            }
            VISACHARGE();
        }
        protected void txtVisaCVChrgOther_TextChanged(object sender, EventArgs e)
        {
            if (txtVisaCVChrgOther.Text == "")
            {
                txtVisaCVChrgOther.Text = "0.00";
                VISACHARGE();
                return;
            }
            txtVisaCVChrgOther.Text = txtVisaCVChrgOther.Text.Trim().Replace(",", "");
            if (valDecimal(txtVisaCVChrgOther.Text.Trim()) == false)
            {
                if (Numeric(txtVisaCVChrgOther.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtVisaCVChrgOther.Text = "0.00";
                    txtVisaCVChrgOther.Focus();
                    return;
                }
            }
            VISACHARGE();
        }
        //VISA - CHARGES - TOTAL
        protected void txtTotDVisaCharge_TextChanged(object sender, EventArgs e)
        {
            if (txtTotDVisaCharge.Text == "")
            {
                txtTotDVisaCharge.Text = "0.00";
                return;
            }
            txtTotDVisaCharge.Text = txtTotDVisaCharge.Text.Trim().Replace(",", "");
            if (valDecimal(txtTotDVisaCharge.Text.Trim()) == false)
            {
                if (Numeric(txtTotDVisaCharge.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtTotDVisaCharge.Text = "0.00";
                    txtTotDVisaCharge.Focus();
                    return;
                }
            }
        }
        protected void txtTotCVisaCharge_TextChanged(object sender, EventArgs e)
        {
            if (txtTotCVisaCharge.Text == "")
            {
                txtTotCVisaCharge.Text = "0.00";
                return;
            }
            txtTotCVisaCharge.Text = txtTotCVisaCharge.Text.Trim().Replace(",", "");
            if (valDecimal(txtTotCVisaCharge.Text.Trim()) == false)
            {
                if (Numeric(txtTotCVisaCharge.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtTotCVisaCharge.Text = "0.00";
                    txtTotCVisaCharge.Focus();
                    return;
                }
            }
        }
        //*************************************MAIN FUNCTIONS*************************************//
        //private bool ChkRecExists(string SQLQry)
        //{
        //    int cnt = 0;
        //    bool boolCnt;

        //    //DB.SqlConnectionOpen();
        //    //DB.SqlCmd.CommandText = SQLQry;
        //    //cnt = Convert.ToInt32(DB.SqlCmd.ExecuteScalar());
        //    if (cnt == 0)
        //    {
        //        boolCnt = false;
        //    }
        //    else
        //    {
        //        boolCnt = true;
        //    }
        //    return boolCnt;
        //}
        //private bool ExecuteQry(string SQLQry)
        //{
        //    bool qryExe;
        //    try
        //    {
        //        //DB.SqlConnectionOpen();
        //        //DB.SqlCmd.CommandText = SQLQry;
        //        //DB.SqlCmd.ExecuteNonQuery();
        //        qryExe = true;
        //        return qryExe;
        //    }
        //    catch
        //    {
        //        qryExe = false;
        //        return qryExe;
        //    }
        //}

        //==============================CTCB BATCH NUMBER==============//
        private void getBatchDetail()
        {
            string getBatchNos = "";
            Session["getBatchNos"] = "";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDataReader drBatchFile = objSettManEntryProc.Oracle_getBatchDetail(enn_id, finn_id, sett_dt);
                while (drBatchFile.Read())
                {
                    if (Convert.ToInt32(drBatchFile[0].ToString()) != 0)
                    {
                        if (getBatchNos.Trim() == "")
                        {
                            getBatchNos = drBatchFile[0].ToString().Trim();
                        }
                        else
                        {
                            getBatchNos = getBatchNos + "," + drBatchFile[0].ToString().Trim();
                        }
                    }

                    Session["getBatchNos"] = getBatchNos.Trim();
                }
                drBatchFile.Dispose();
                drBatchFile.Close();
            }
            else
            {
                SqlDataReader drBatchFile = objSettManEntryProc.getBatchDetail(enn_id, finn_id, sett_dt);
                while (drBatchFile.Read())
                {
                    if (Convert.ToInt32(drBatchFile[0].ToString()) != 0)
                    {
                        if (getBatchNos.Trim() == "")
                        {
                            getBatchNos = drBatchFile[0].ToString().Trim();
                        }
                        else
                        {
                            getBatchNos = getBatchNos + "," + drBatchFile[0].ToString().Trim();
                        }
                    }

                    Session["getBatchNos"] = getBatchNos.Trim();
                }
                drBatchFile.Dispose();
                drBatchFile.Close();
            }
        }
        private string giveBatchNo(string batch_No, int Prev)
        {
            int Count = 0, findPos = 0;
            string getbatch = "";
            string[] splitgetbatch;

            getbatch = Session["getBatchNos"].ToString();
            Session["FindBatchNo"] = "";

            if (getbatch.Contains(",") == true)
            {
                splitgetbatch = getbatch.Trim().Split(',');
                for (int i = 0; i < splitgetbatch.Length; i++)
                {
                    if (splitgetbatch[i].ToString().Trim() == batch_No.Trim())
                    {
                        findPos = i;
                    }
                    Count = Count + 1;
                }

                Session["FindBatchNo"] = "";
                if (Prev == 1)
                {
                    if (findPos == 0)
                    {
                        Session["FindBatchNo"] = batch_No.Trim();
                    }
                    else
                    {
                        Session["FindBatchNo"] = splitgetbatch[findPos - 1];
                    }
                }
                else if (Prev == 2)
                {
                    if (Count > (findPos + 1))
                    {
                        Session["FindBatchNo"] = splitgetbatch[findPos - 1];
                    }
                    else
                    {
                        Session["FindBatchNo"] = batch_No.Trim();
                    }
                }
                else if (Prev == 0)
                {
                    Session["FindBatchNo"] = batch_No.Trim();
                }
            }
            else
            {
                Session["FindBatchNo"] = getbatch.Trim();
            }
            return Session["FindBatchNo"].ToString();
        }
        private void SetbatchNo()
        {
            Session["getBatchNos"] = "";
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDataReader drBatchFile = objSettManEntryProc.Oracle_SetbatchNo(enn_id, finn_id, sett_dt);
                while (drBatchFile.Read())
                {
                    if (Convert.ToInt32(txtCTCBBatchNo.Text.Trim()) == 0)
                    {
                        txtCTCBBatchNo.Text = drBatchFile["BATCH_NO"].ToString().Trim();
                    }
                }
                drBatchFile.Dispose();
                drBatchFile.Close();
            }
            else
            {
                SqlDataReader drBatchFile = objSettManEntryProc.SetbatchNo(enn_id, finn_id, sett_dt);
                while (drBatchFile.Read())
                {
                    if (Convert.ToInt32(txtCTCBBatchNo.Text.Trim()) == 0)
                    {
                        txtCTCBBatchNo.Text = drBatchFile["BATCH_NO"].ToString().Trim();
                    }
                }
                drBatchFile.Dispose();
                drBatchFile.Close();
            }
        }
        protected void btnAddCTCBBatch_Click(object sender, EventArgs e)
        {
            clearDispute();
            txtCTCBBatchNo.Text = "0";
            Session["FindChangeEvent"] = "";
            Session["FindChangeEvent"] = 0;
            txtCTCBBatchNo.ReadOnly = false;
            GetSumDisputeAmt(true);
        }
        protected void btnPrevious_Click(object sender, EventArgs e)
        {
            Session["Change_event"] = false;
            Session["FindChangeEvent"] = "";
            Session["FindChangeEvent"] = 1;

            if (Convert.ToDecimal(txtCTCBBatchNo.Text.Trim()) == 0)
            {
                SetbatchNo();
            }
            if (Convert.ToDecimal(txtCTCBBatchNo.Text.Trim()) != 0)
            {
                giveBatchNo(txtCTCBBatchNo.Text, 1);
                txtCTCBBatchNo.Text = Session["FindBatchNo"].ToString();
            }
            txtCTCBBatchNo.ReadOnly = true;
            if (Convert.ToBoolean(Session["Change_event"].ToString()) == false)
            {
                GetSumDisputeAmt(false);
            }
            Session["Change_event"] = false;
        }
        protected void btnNext_Click(object sender, EventArgs e)
        {
            Session["Change_event"] = false;
            Session["FindChangeEvent"] = "";
            Session["FindChangeEvent"] = 1;

            if (Convert.ToDecimal(txtCTCBBatchNo.Text.Trim()) == 0)
            {
                SetbatchNo();
            }
            if (Convert.ToDecimal(txtCTCBBatchNo.Text.Trim()) != 0)
            {
                getBatchDetail();
                giveBatchNo(txtCTCBBatchNo.Text, 2);
                txtCTCBBatchNo.Text = Session["FindBatchNo"].ToString();
            }
            txtCTCBBatchNo.ReadOnly = true;
            if (Convert.ToBoolean(Session["Change_event"].ToString()) == false)
            {
                GetSumDisputeAmt(false);
            }
            Session["Change_event"] = false;
        }
        private string ExecSqlFindCTCBBatchNo(string sqlQuery)
        {
            string resultVal = "";
            //string resultVal = "";
            //DB.SqlConnectionOpen();
            //DB.SqlCmd.CommandText = sqlQuery;
            //SqlDataReader drFetchRec = DB.SqlCmd.ExecuteReader();
            //if (drFetchRec.Read())
            //{
            //    resultVal = drFetchRec["TXNCOUNT"].ToString().Trim() + "," + drFetchRec["DEBIT"].ToString().Trim() + "," + drFetchRec["CREDIT"].ToString().Trim() + "," + drFetchRec["BATCH_NO"].ToString().Trim();
            //}
            //DB.SqlCommmandDispose();
            //drFetchRec.Dispose();
            //drFetchRec.Close();
            //return resultVal;

            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDataReader drFetchRec = objSettManEntryProc.Oracle_ExecSqlFindCTCBBatchNo(sqlQuery);
                if (drFetchRec.Read())
                {
                    resultVal = drFetchRec["TXNCOUNT"].ToString().Trim() + "," + drFetchRec["DEBIT"].ToString().Trim() + "," + drFetchRec["CREDIT"].ToString().Trim() + "," + drFetchRec["BATCH_NO"].ToString().Trim();
                }
                drFetchRec.Dispose();
                drFetchRec.Close();
                return resultVal;
            }
            else
            {
                SqlDataReader drFetchRec = objSettManEntryProc.ExecSqlFindCTCBBatchNo(sqlQuery);
                if (drFetchRec.Read())
                {
                    resultVal = drFetchRec["TXNCOUNT"].ToString().Trim() + "," + drFetchRec["DEBIT"].ToString().Trim() + "," + drFetchRec["CREDIT"].ToString().Trim() + "," + drFetchRec["BATCH_NO"].ToString().Trim();
                }
                drFetchRec.Dispose();
                drFetchRec.Close();
                return resultVal;
            }
        }
        protected void txtCTCBBatchNo_TextChanged(object sender, EventArgs e)
        {
            string sqlQry = "", desc = "", resultVal = "";
            string[] splitResultVal;

            if (((Convert.ToInt32(Session["FindChangeEvent"].ToString()) == 1) || (Convert.ToInt32(Session["FindChangeEvent"].ToString()) == 2)) && (Convert.ToInt32(txtCTCBBatchNo.Text.Trim()) != 0))
            {
                clearDispute();

                sqlQry = objSettManEntryProc.txtCTCBBatchNo_TextChanged(txtCTCBBatchNo.Text.Trim(), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), enn_name.Trim(), enn_id.Trim());
                //ExecSqlFindCTCBBatchNo                                   
                //Chargeback On-Us
                desc = "";
                desc = " AND DESCRIPTION ='" + lblCHBKONUS.Text.Trim() + "'";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal.Contains(",") == true)
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTChrgbckOnUsAmount.Text = splitResultVal[0].ToString();
                    txtDChrgbckOnUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCChrgbckOnUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                    txtCTCBBatchNo.Text = splitResultVal[3].ToString();
                }
                else
                {
                    txtTChrgbckOnUsAmount.Text = "0";
                    txtDChrgbckOnUsAmount.Text = "0.00";
                    txtCChrgbckOnUsAmount.Text = "0.00";
                    txtCTCBBatchNo.Text = "0";
                }

                //Chargeback Off-Us
                desc = "";
                desc = " AND DESCRIPTION ='" + lblCHBKOFFUS.Text.Trim() + "'";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal.Contains(",") == true)
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTChrgbckOffUsAmount.Text = splitResultVal[0].ToString();
                    txtDChrgbckOffUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCChrgbckOffUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTChrgbckOffUsAmount.Text = "0";
                    txtDChrgbckOffUsAmount.Text = "0.00";
                    txtCChrgbckOffUsAmount.Text = "0.00";
                }

                //Debit Adjustment On-Us
                desc = "";
                desc = " AND DESCRIPTION ='" + lblDONUS.Text.Trim() + "'";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal.Contains(",") == true)
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTDebitAdjOnUsAmount.Text = splitResultVal[0].ToString();
                    txtDDebitAdjOnUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCDebitAdjOnUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTDebitAdjOnUsAmount.Text = "0";
                    txtDDebitAdjOnUsAmount.Text = "0.00";
                    txtCDebitAdjOnUsAmount.Text = "0.00";
                }

                //Debit Adjustment Off-Us
                desc = "";
                desc = " AND DESCRIPTION ='" + lblDOFFUS.Text.Trim() + "'";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal.Contains(",") == true)
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTDebitAdjOffUsAmount.Text = splitResultVal[0].ToString();
                    txtDDebitAdjOffUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCDebitAdjOffUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTDebitAdjOffUsAmount.Text = "0";
                    txtDDebitAdjOffUsAmount.Text = "0.00";
                    txtCDebitAdjOffUsAmount.Text = "0.00";
                }

                //Credit Adjustment On-Us
                desc = "";
                desc = " AND DESCRIPTION ='" + lblCONUS.Text.Trim() + "'";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal.Contains(",") == true)
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTCreditAdjOnUsAmount.Text = splitResultVal[0].ToString();
                    txtDCreditAdjOnUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCCreditAdjOnUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTCreditAdjOnUsAmount.Text = "0";
                    txtDCreditAdjOnUsAmount.Text = "0.00";
                    txtCCreditAdjOnUsAmount.Text = "0.00";
                }

                //Credit Adjustment Off-Us
                desc = "";
                desc = " AND DESCRIPTION ='" + lblCOFFUS.Text.Trim() + "'";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal.Contains(",") == true)
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTCreditAdjOffUsAmount.Text = splitResultVal[0].ToString();
                    txtDCreditAdjOffUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCCreditAdjOffUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTCreditAdjOffUsAmount.Text = "0";
                    txtDCreditAdjOffUsAmount.Text = "0.00";
                    txtCCreditAdjOffUsAmount.Text = "0.00";
                }

                //Representment Adjustment On-Us
                desc = "";
                desc = " AND DESCRIPTION ='" + lblRONUS.Text.Trim() + "'";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal.Contains(",") == true)
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTReprstOnUsAmount.Text = splitResultVal[0].ToString();
                    txtDReprstOnUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCReprstOnUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTReprstOnUsAmount.Text = "0";
                    txtDReprstOnUsAmount.Text = "0.00";
                    txtCReprstOnUsAmount.Text = "0.00";
                }

                //Representment Adjustment Off-Us
                desc = "";
                desc = " AND DESCRIPTION ='" + lblROFFUS.Text.Trim() + "'";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal.Contains(",") == true)
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTReprstOffUsAmount.Text = splitResultVal[0].ToString();
                    txtDReprstOffUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCReprstOffUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTReprstOffUsAmount.Text = "0";
                    txtDReprstOffUsAmount.Text = "0.00";
                    txtCReprstOffUsAmount.Text = "0.00";
                }
                Session["Change_event"] = true;
            }
        }
        private void VISA_Intl_MisMatchAdj(string add_type, string rec_type)
        {
            bool debit_MisMatch_Amt, Credit_MisMatch_Amt;
            decimal diff_Amt = 0, Max_amt_perc = 0;
            int DiffPer = 0;

            //DiffPer = Convert.ToInt32(msgConfig.XmlIdValue("Visa_SS_Percentage"));

            //Chargeback on us
            //=====Debit
            debit_MisMatch_Amt = false; ;
            if (Convert.ToDecimal(txtDChrgbckOnUsAmount.Text.Trim()) == Convert.ToDecimal(txtRDChrgbckOnUsAmount.Text.Trim()))
            {
                debit_MisMatch_Amt = true; ;
            }
            else if (Convert.ToDecimal(txtDChrgbckOnUsAmount.Text.Trim()) > Convert.ToDecimal(txtRDChrgbckOnUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtDChrgbckOnUsAmount.Text.Trim()) - Convert.ToDecimal(txtRDChrgbckOnUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtDChrgbckOnUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    debit_MisMatch_Amt = true; ;
                }
            }
            else if (Convert.ToDecimal(txtRDChrgbckOnUsAmount.Text.Trim()) > Convert.ToDecimal(txtDChrgbckOnUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtRDChrgbckOnUsAmount.Text.Trim()) - Convert.ToDecimal(txtDChrgbckOnUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtRDChrgbckOnUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    debit_MisMatch_Amt = true; ;
                }
            }
            //=====Credit
            Credit_MisMatch_Amt = false; ;
            if (Convert.ToDecimal(txtCChrgbckOnUsAmount.Text.Trim()) == Convert.ToDecimal(txtRCChrgbckOnUsAmount.Text.Trim()))
            {
                Credit_MisMatch_Amt = true; ;
            }
            else if (Convert.ToDecimal(txtCChrgbckOnUsAmount.Text.Trim()) > Convert.ToDecimal(txtRCChrgbckOnUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtCChrgbckOnUsAmount.Text.Trim()) - Convert.ToDecimal(txtRCChrgbckOnUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtCChrgbckOnUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    Credit_MisMatch_Amt = true; ;
                }
            }
            else if (Convert.ToDecimal(txtRCChrgbckOnUsAmount.Text.Trim()) > Convert.ToDecimal(txtCChrgbckOnUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtRCChrgbckOnUsAmount.Text.Trim()) - Convert.ToDecimal(txtCChrgbckOnUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtRCChrgbckOnUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    Credit_MisMatch_Amt = true; ;
                }
            }
            //~~~~~~~UPDATION~~~~~~
            if ((debit_MisMatch_Amt == false) || (Credit_MisMatch_Amt == false))
            {
                objSettManEntryProc.VISA_Intl_MisMatchAdj_debit_MisMatch_Amt_False(rec_type.Trim(), txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblCHBKONUS.Text.Trim(), add_type.Trim());
            }
            else if ((debit_MisMatch_Amt == true) && (Credit_MisMatch_Amt == true))
            {
                objSettManEntryProc.VISA_Intl_MisMatchAdj_debit_MisMatch_Amt_True(rec_type.Trim(), txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblCHBKONUS.Text.Trim(), add_type.Trim());
            }
            //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

            //Chargeback off us
            //=====Debit
            debit_MisMatch_Amt = false;
            if (Convert.ToDecimal(txtDChrgbckOffUsAmount.Text.Trim()) == Convert.ToDecimal(txtRDChrgbckOffUsAmount.Text.Trim()))
            {
                debit_MisMatch_Amt = true;
            }
            else if (Convert.ToDecimal(txtDChrgbckOffUsAmount.Text.Trim()) > Convert.ToDecimal(txtRDChrgbckOffUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtDChrgbckOffUsAmount.Text.Trim()) - Convert.ToDecimal(txtRDChrgbckOffUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtDChrgbckOffUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    debit_MisMatch_Amt = true;
                }
            }
            else if (Convert.ToDecimal(txtRDChrgbckOffUsAmount.Text.Trim()) > Convert.ToDecimal(txtDChrgbckOffUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtRDChrgbckOffUsAmount.Text.Trim()) - Convert.ToDecimal(txtDChrgbckOffUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtRDChrgbckOffUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    debit_MisMatch_Amt = true;
                }
            }

            //=====Credit
            Credit_MisMatch_Amt = false;
            if (Convert.ToDecimal(txtCChrgbckOffUsAmount.Text.Trim()) == Convert.ToDecimal(txtRCChrgbckOffUsAmount.Text.Trim()))
            {
                Credit_MisMatch_Amt = true;
            }
            else if (Convert.ToDecimal(txtCChrgbckOffUsAmount.Text.Trim()) > Convert.ToDecimal(txtRCChrgbckOffUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtCChrgbckOffUsAmount.Text.Trim()) - Convert.ToDecimal(txtRCChrgbckOffUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtCChrgbckOffUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    Credit_MisMatch_Amt = true;
                }
            }
            else if (Convert.ToDecimal(txtRCChrgbckOffUsAmount.Text.Trim()) > Convert.ToDecimal(txtCChrgbckOffUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtRCChrgbckOffUsAmount.Text.Trim()) - Convert.ToDecimal(txtCChrgbckOffUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtRCChrgbckOffUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    Credit_MisMatch_Amt = true;
                }
            }

            //~~~~~~~UPDATION~~~~~~
            if ((debit_MisMatch_Amt == false) || (Credit_MisMatch_Amt == false))
            {
                objSettManEntryProc.VISA_Intl_MisMatchAdj_Chargeback_OffUs(rec_type.Trim(), txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblCHBKOFFUS.Text.Trim(), add_type.Trim());
            }
            else if ((debit_MisMatch_Amt == true) && (Credit_MisMatch_Amt == true))
            {
                objSettManEntryProc.VISA_Intl_MisMatchAdj_Chargeback_OffUs1(rec_type.Trim(), txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblCHBKOFFUS.Text.Trim(), add_type.Trim());
            }
            //#################################################################################################################################################################################################################################################################################################################################################

            //Debit on us
            //=====Debit
            debit_MisMatch_Amt = false;
            if (Convert.ToDecimal(txtDDebitAdjOnUsAmount.Text.Trim()) == Convert.ToDecimal(txtRDDebitAdjOnUsAmount.Text.Trim()))
            {
                debit_MisMatch_Amt = true;
            }
            else if (Convert.ToDecimal(txtDDebitAdjOnUsAmount.Text.Trim()) > Convert.ToDecimal(txtRDDebitAdjOnUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtDDebitAdjOnUsAmount.Text.Trim()) - Convert.ToDecimal(txtRDDebitAdjOnUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtDDebitAdjOnUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    debit_MisMatch_Amt = true;
                }
            }
            else if (Convert.ToDecimal(txtRDDebitAdjOnUsAmount.Text.Trim()) > Convert.ToDecimal(txtDDebitAdjOnUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtRDDebitAdjOnUsAmount.Text.Trim()) - Convert.ToDecimal(txtDDebitAdjOnUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtRDDebitAdjOnUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    debit_MisMatch_Amt = true;
                }
            }

            //=====Credit
            Credit_MisMatch_Amt = false;
            if (Convert.ToDecimal(txtCDebitAdjOnUsAmount.Text.Trim()) == Convert.ToDecimal(txtRCDebitAdjOnUsAmount.Text.Trim()))
            {
                Credit_MisMatch_Amt = true;
            }
            else if (Convert.ToDecimal(txtCDebitAdjOnUsAmount.Text.Trim()) > Convert.ToDecimal(txtRCDebitAdjOnUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtCDebitAdjOnUsAmount.Text.Trim()) - Convert.ToDecimal(txtRCDebitAdjOnUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtCDebitAdjOnUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    Credit_MisMatch_Amt = true;
                }
            }
            else if (Convert.ToDecimal(txtRCDebitAdjOnUsAmount.Text.Trim()) > Convert.ToDecimal(txtCDebitAdjOnUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtRCDebitAdjOnUsAmount.Text.Trim()) - Convert.ToDecimal(txtCDebitAdjOnUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtRCDebitAdjOnUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    Credit_MisMatch_Amt = true;
                }
            }

            //~~~~~~~UPDATION~~~~~~
            if ((debit_MisMatch_Amt == false) || (Credit_MisMatch_Amt == false))
            {
                objSettManEntryProc.VISA_Intl_MisMatchAdj_Debit_OnUs(rec_type.Trim(), txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblDONUS.Text.Trim(), add_type.Trim());
            }
            else if ((debit_MisMatch_Amt == true) && (Credit_MisMatch_Amt == true))
            {
                objSettManEntryProc.VISA_Intl_MisMatchAdj_Debit_OnUs1(rec_type.Trim(), txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblDONUS.Text.Trim(), add_type.Trim());
            }
            //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

            //Debit off us
            //=====Debit
            debit_MisMatch_Amt = false;
            if (Convert.ToDecimal(txtDDebitAdjOffUsAmount.Text.Trim()) == Convert.ToDecimal(txtRDDebitAdjOffUsAmount.Text.Trim()))
            {
                debit_MisMatch_Amt = true;
            }
            else if (Convert.ToDecimal(txtDDebitAdjOffUsAmount.Text.Trim()) > Convert.ToDecimal(txtRDDebitAdjOffUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtDDebitAdjOffUsAmount.Text.Trim()) - Convert.ToDecimal(txtRDDebitAdjOffUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtDDebitAdjOffUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    debit_MisMatch_Amt = true;
                }
            }
            else if (Convert.ToDecimal(txtRDDebitAdjOffUsAmount.Text.Trim()) > Convert.ToDecimal(txtDDebitAdjOffUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtRDDebitAdjOffUsAmount.Text.Trim()) - Convert.ToDecimal(txtDDebitAdjOffUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtRDDebitAdjOffUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    debit_MisMatch_Amt = true;
                }
            }

            //=====Credit
            Credit_MisMatch_Amt = false;
            if (Convert.ToDecimal(txtCDebitAdjOffUsAmount.Text.Trim()) == Convert.ToDecimal(txtRCDebitAdjOffUsAmount.Text.Trim()))
            {
                Credit_MisMatch_Amt = true;
            }
            else if (Convert.ToDecimal(txtCDebitAdjOffUsAmount.Text.Trim()) > Convert.ToDecimal(txtRCDebitAdjOffUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtCDebitAdjOffUsAmount.Text.Trim()) - Convert.ToDecimal(txtRCDebitAdjOffUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtCDebitAdjOffUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    Credit_MisMatch_Amt = true;
                }
            }
            else if (Convert.ToDecimal(txtRCDebitAdjOffUsAmount.Text.Trim()) > Convert.ToDecimal(txtCDebitAdjOffUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtRCDebitAdjOffUsAmount.Text.Trim()) - Convert.ToDecimal(txtCDebitAdjOffUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtRCDebitAdjOffUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    Credit_MisMatch_Amt = true;
                }
            }

            //~~~~~~~UPDATION~~~~~~
            if ((debit_MisMatch_Amt == false) || (Credit_MisMatch_Amt == false))
            {
                objSettManEntryProc.VISA_Intl_MisMatchAdj_Debit_OffUs(rec_type.Trim(), txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblDOFFUS.Text.Trim(), add_type.Trim());
            }
            else if ((debit_MisMatch_Amt == true) && (Credit_MisMatch_Amt == true))
            {
                objSettManEntryProc.VISA_Intl_MisMatchAdj_Debit_OffUs1(rec_type.Trim(), txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblDOFFUS.Text.Trim(), add_type.Trim());
            }
            //#################################################################################################################################################################################################################################################################################################################################################

            //Credit on us
            //=====Debit
            debit_MisMatch_Amt = false;
            if (Convert.ToDecimal(txtDCreditAdjOnUsAmount.Text.Trim()) == Convert.ToDecimal(txtRDCreditAdjOnUsAmount.Text.Trim()))
            {
                debit_MisMatch_Amt = true;
            }
            else if (Convert.ToDecimal(txtDCreditAdjOnUsAmount.Text.Trim()) > Convert.ToDecimal(txtRDCreditAdjOnUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtDCreditAdjOnUsAmount.Text.Trim()) - Convert.ToDecimal(txtRDCreditAdjOnUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtDCreditAdjOnUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    debit_MisMatch_Amt = true;
                }
            }
            else if (Convert.ToDecimal(txtRDCreditAdjOnUsAmount.Text.Trim()) > Convert.ToDecimal(txtDCreditAdjOnUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtRDCreditAdjOnUsAmount.Text.Trim()) - Convert.ToDecimal(txtDCreditAdjOnUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtRDCreditAdjOnUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    debit_MisMatch_Amt = true;
                }
            }

            //=====Credit
            Credit_MisMatch_Amt = false;
            if (Convert.ToDecimal(txtCCreditAdjOnUsAmount.Text.Trim()) == Convert.ToDecimal(txtRCCreditAdjOnUsAmount.Text.Trim()))
            {
                Credit_MisMatch_Amt = true;
            }
            else if (Convert.ToDecimal(txtCCreditAdjOnUsAmount.Text.Trim()) > Convert.ToDecimal(txtRCCreditAdjOnUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtCCreditAdjOnUsAmount.Text.Trim()) - Convert.ToDecimal(txtRCCreditAdjOnUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtCCreditAdjOnUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    Credit_MisMatch_Amt = true;
                }
            }
            else if (Convert.ToDecimal(txtRCCreditAdjOnUsAmount.Text.Trim()) > Convert.ToDecimal(txtCCreditAdjOnUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtRCCreditAdjOnUsAmount.Text.Trim()) - Convert.ToDecimal(txtCCreditAdjOnUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtRCCreditAdjOnUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    Credit_MisMatch_Amt = true;
                }
            }

            //~~~~~~~UPDATION~~~~~~
            if ((debit_MisMatch_Amt == false) || (Credit_MisMatch_Amt == false))
            {
                objSettManEntryProc.VISA_Intl_MisMatchAdj_Credit_OnUs(rec_type.Trim(), txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblCONUS.Text.Trim(), add_type.Trim());
            }
            else if ((debit_MisMatch_Amt == true) && (Credit_MisMatch_Amt == true))
            {
                objSettManEntryProc.VISA_Intl_MisMatchAdj_Credit_OnUs1(rec_type.Trim(), txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblCONUS.Text.Trim(), add_type.Trim());
            }
            //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

            //Credit off us
            //=====Debit
            debit_MisMatch_Amt = false;
            if (Convert.ToDecimal(txtDCreditAdjOffUsAmount.Text.Trim()) == Convert.ToDecimal(txtRDCreditAdjOffUsAmount.Text.Trim()))
            {
                debit_MisMatch_Amt = true;
            }
            else if (Convert.ToDecimal(txtDCreditAdjOffUsAmount.Text.Trim()) > Convert.ToDecimal(txtRDCreditAdjOffUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtDCreditAdjOffUsAmount.Text.Trim()) - Convert.ToDecimal(txtRDCreditAdjOffUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtDCreditAdjOffUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    debit_MisMatch_Amt = true;
                }
            }
            else if (Convert.ToDecimal(txtRDCreditAdjOffUsAmount.Text.Trim()) > Convert.ToDecimal(txtDCreditAdjOffUsAmount.Text.Trim()))
            {

                diff_Amt = Convert.ToDecimal(txtRDCreditAdjOffUsAmount.Text.Trim()) - Convert.ToDecimal(txtDCreditAdjOffUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtRDCreditAdjOffUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    debit_MisMatch_Amt = true;
                }
            }

            //=====Credit
            Credit_MisMatch_Amt = false;
            if (Convert.ToDecimal(txtCCreditAdjOffUsAmount.Text.Trim()) == Convert.ToDecimal(txtRCCreditAdjOffUsAmount.Text.Trim()))
            {
                Credit_MisMatch_Amt = true;
            }
            else if (Convert.ToDecimal(txtCCreditAdjOffUsAmount.Text.Trim()) > Convert.ToDecimal(txtRCCreditAdjOffUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtCCreditAdjOffUsAmount.Text.Trim()) - Convert.ToDecimal(txtRCCreditAdjOffUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtCCreditAdjOffUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    Credit_MisMatch_Amt = true;
                }
            }
            else if (Convert.ToDecimal(txtRCCreditAdjOffUsAmount.Text.Trim()) > Convert.ToDecimal(txtCCreditAdjOffUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtRCCreditAdjOffUsAmount.Text.Trim()) - Convert.ToDecimal(txtCCreditAdjOffUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtRCCreditAdjOffUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    Credit_MisMatch_Amt = true;
                }
            }

            //~~~~~~~UPDATION~~~~~~
            if ((debit_MisMatch_Amt == false) || (Credit_MisMatch_Amt == false))
            {
                objSettManEntryProc.VISA_Intl_MisMatchAdj_Credit_OffUs(rec_type.Trim(), txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblCOFFUS.Text.Trim(), add_type.Trim());
            }
            else if ((debit_MisMatch_Amt == true) && (Credit_MisMatch_Amt == true))
            {
                objSettManEntryProc.VISA_Intl_MisMatchAdj_Credit_OffUs1(rec_type.Trim(), txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblCOFFUS.Text.Trim(), add_type.Trim());
            }
            //#################################################################################################################################################################################################################################################################################################################################################

            //Representment on us
            //=====Debit
            debit_MisMatch_Amt = false;
            if (Convert.ToDecimal(txtDReprstOnUsAmount.Text.Trim()) == Convert.ToDecimal(txtRDReprstOnUsAmount.Text.Trim()))
            {
                debit_MisMatch_Amt = true;
            }
            else if (Convert.ToDecimal(txtDReprstOnUsAmount.Text.Trim()) > Convert.ToDecimal(txtRDReprstOnUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtDReprstOnUsAmount.Text.Trim()) - Convert.ToDecimal(txtRDReprstOnUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtDReprstOnUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    debit_MisMatch_Amt = true;
                }
            }
            else if (Convert.ToDecimal(txtRDReprstOnUsAmount.Text.Trim()) > Convert.ToDecimal(txtDReprstOnUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtRDReprstOnUsAmount.Text.Trim()) - Convert.ToDecimal(txtDReprstOnUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtRDReprstOnUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    debit_MisMatch_Amt = true;
                }
            }

            //=====Credit
            Credit_MisMatch_Amt = false;
            if (Convert.ToDecimal(txtCReprstOnUsAmount.Text.Trim()) == Convert.ToDecimal(txtRCReprstOnUsAmount.Text.Trim()))
            {
                Credit_MisMatch_Amt = true;
            }
            else if (Convert.ToDecimal(txtCReprstOnUsAmount.Text.Trim()) > Convert.ToDecimal(txtRCReprstOnUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtCReprstOnUsAmount.Text.Trim()) - Convert.ToDecimal(txtRCReprstOnUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtCReprstOnUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    Credit_MisMatch_Amt = true;
                }
            }
            else if (Convert.ToDecimal(txtRCReprstOnUsAmount.Text.Trim()) > Convert.ToDecimal(txtCReprstOnUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtRCReprstOnUsAmount.Text.Trim()) - Convert.ToDecimal(txtCReprstOnUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtRCReprstOnUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    Credit_MisMatch_Amt = true;
                }
            }

            //~~~~~~~UPDATION~~~~~~
            if ((debit_MisMatch_Amt == false) || (Credit_MisMatch_Amt == false))
            {
                objSettManEntryProc.VISA_Intl_MisMatchAdj_Representment_OnUs(rec_type.Trim(), txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblRONUS.Text.Trim(), add_type.Trim());
            }
            else if ((debit_MisMatch_Amt == true) && (Credit_MisMatch_Amt == true))
            {
                objSettManEntryProc.VISA_Intl_MisMatchAdj_Representment_OnUs1(rec_type.Trim(), txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblRONUS.Text.Trim(), add_type.Trim());
            }
            //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
            //~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~

            //Representment off us
            //=====Debit
            debit_MisMatch_Amt = false;
            if (Convert.ToDecimal(txtDReprstOffUsAmount.Text.Trim()) == Convert.ToDecimal(txtRDReprstOffUsAmount.Text.Trim()))
            {
                debit_MisMatch_Amt = true;
            }
            else if (Convert.ToDecimal(txtDReprstOffUsAmount.Text.Trim()) > Convert.ToDecimal(txtRDReprstOffUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtDReprstOffUsAmount.Text.Trim()) - Convert.ToDecimal(txtRDReprstOffUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtDReprstOffUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    debit_MisMatch_Amt = true;
                }
            }
            else if (Convert.ToDecimal(txtRDReprstOffUsAmount.Text.Trim()) > Convert.ToDecimal(txtDReprstOffUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtRDReprstOffUsAmount.Text.Trim()) - Convert.ToDecimal(txtDReprstOffUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtRDReprstOffUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    debit_MisMatch_Amt = true;
                }
            }

            //=====Credit
            Credit_MisMatch_Amt = false;
            if (Convert.ToDecimal(txtCReprstOffUsAmount.Text.Trim()) == Convert.ToDecimal(txtRCReprstOffUsAmount.Text.Trim()))
            {
                Credit_MisMatch_Amt = true;
            }
            else if (Convert.ToDecimal(txtCReprstOffUsAmount.Text.Trim()) > Convert.ToDecimal(txtRCReprstOffUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtCReprstOffUsAmount.Text.Trim()) - Convert.ToDecimal(txtRCReprstOffUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtCReprstOffUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    Credit_MisMatch_Amt = true;
                }
            }
            else if (Convert.ToDecimal(txtRCReprstOffUsAmount.Text.Trim()) > Convert.ToDecimal(txtCReprstOffUsAmount.Text.Trim()))
            {
                diff_Amt = Convert.ToDecimal(txtRCReprstOffUsAmount.Text.Trim()) - Convert.ToDecimal(txtCReprstOffUsAmount.Text.Trim());
                Max_amt_perc = (Convert.ToDecimal(txtRCReprstOffUsAmount.Text.Trim()) * DiffPer) / 100;

                if (diff_Amt <= Max_amt_perc)
                {
                    Credit_MisMatch_Amt = true;
                }
            }

            //~~~~~~~UPDATION~~~~~~
            if ((debit_MisMatch_Amt == false) || (Credit_MisMatch_Amt == false))
            {
                objSettManEntryProc.VISA_Intl_MisMatchAdj_Representment_OffUs(rec_type.Trim(), txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblROFFUS.Text.Trim(), add_type.Trim());
            }
            else if ((debit_MisMatch_Amt == true) && (Credit_MisMatch_Amt == true))
            {
                objSettManEntryProc.VISA_Intl_MisMatchAdj_Representment_OffUs1(rec_type.Trim(), txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblROFFUS.Text.Trim(), add_type.Trim());
            }
            //#################################################################################################################################################################################################################################################################################################################################################        
        }
        private void MisMatchAdjUpdation(string add_type, string rec_type)
        {
            //Chargeback on us
            if ((Convert.ToDecimal(txtDChrgbckOnUsAmount.Text.Trim()) != Convert.ToDecimal(txtRDChrgbckOnUsAmount.Text.Trim())) || (Convert.ToDecimal(txtCChrgbckOnUsAmount.Text.Trim()) != Convert.ToDecimal(txtRCChrgbckOnUsAmount.Text.Trim())))
            {
                objSettManEntryProc.MisMatchAdjUpdation(txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblCHBKONUS.Text.Trim(), rec_type.Trim(), add_type);
            }
            else
            {
                objSettManEntryProc.MisMatchAdjUpdation1(txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblCHBKONUS.Text.Trim(), rec_type, add_type);
            }

            //Chargeback off us
            if ((Convert.ToDecimal(txtDChrgbckOffUsAmount.Text.Trim()) != Convert.ToDecimal(txtRDChrgbckOffUsAmount.Text.Trim())) || (Convert.ToDecimal(txtCChrgbckOffUsAmount.Text.Trim()) != Convert.ToDecimal(txtRCChrgbckOffUsAmount.Text.Trim())))
            {
                objSettManEntryProc.MisMatchAdjUpdation_Chargeback_offus(txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblCHBKOFFUS.Text.Trim(), rec_type, add_type);
            }
            else
            {
                objSettManEntryProc.MisMatchAdjUpdation_Chargeback_offus1(txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblCHBKOFFUS.Text.Trim(), rec_type, add_type);
            }

            //Debit on us
            if ((Convert.ToDecimal(txtDDebitAdjOnUsAmount.Text.Trim()) != Convert.ToDecimal(txtRDDebitAdjOnUsAmount.Text.Trim())) || (Convert.ToDecimal(txtCDebitAdjOnUsAmount.Text.Trim()) != Convert.ToDecimal(txtRCDebitAdjOnUsAmount.Text.Trim())))
            {
                objSettManEntryProc.MisMatchAdjUpdation_Debit_onus(txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblDONUS.Text.Trim(), rec_type, add_type);
            }
            else
            {
                objSettManEntryProc.MisMatchAdjUpdation_Debit_onus1(txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblDONUS.Text.Trim(), rec_type, add_type);
            }

            //Debit off us
            if ((Convert.ToDecimal(txtDDebitAdjOffUsAmount.Text.Trim()) != Convert.ToDecimal(txtRDDebitAdjOffUsAmount.Text.Trim())) || (Convert.ToDecimal(txtCDebitAdjOffUsAmount.Text.Trim()) != Convert.ToDecimal(txtRCDebitAdjOffUsAmount.Text.Trim())))
            {
                objSettManEntryProc.MisMatchAdjUpdation_Debit_offus(txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblDOFFUS.Text.Trim(), rec_type, add_type);
            }
            else
            {
                objSettManEntryProc.MisMatchAdjUpdation_Debit_offus1(txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblDOFFUS.Text.Trim(), rec_type, add_type);
            }

            //Credit on us
            if ((Convert.ToDecimal(txtDCreditAdjOnUsAmount.Text.Trim()) != Convert.ToDecimal(txtRDCreditAdjOnUsAmount.Text.Trim())) || (Convert.ToDecimal(txtCCreditAdjOnUsAmount.Text.Trim()) != Convert.ToDecimal(txtRCCreditAdjOnUsAmount.Text.Trim())))
            {
                objSettManEntryProc.MisMatchAdjUpdation_Credit_onus(txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblCONUS.Text.Trim(), rec_type, add_type);
            }
            else
            {
                objSettManEntryProc.MisMatchAdjUpdation_Credit_onus1(txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt, lblCONUS.Text.Trim(), rec_type, add_type);
            }

            //Credit off us
            if ((Convert.ToDecimal(txtDCreditAdjOffUsAmount.Text.Trim()) != Convert.ToDecimal(txtRDCreditAdjOffUsAmount.Text.Trim())) || (Convert.ToDecimal(txtCCreditAdjOffUsAmount.Text.Trim()) != Convert.ToDecimal(txtRCCreditAdjOffUsAmount.Text.Trim())))
            {
                objSettManEntryProc.MisMatchAdjUpdation_Credit_Offus(txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblCOFFUS.Text.Trim(), rec_type, add_type);
            }
            else
            {
                objSettManEntryProc.MisMatchAdjUpdation_Credit_Offus1(txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblCOFFUS.Text.Trim(), rec_type, add_type);
            }

            //Representment on us
            if ((Convert.ToDecimal(txtDReprstOnUsAmount.Text.Trim()) != Convert.ToDecimal(txtRDReprstOnUsAmount.Text.Trim())) || (Convert.ToDecimal(txtCReprstOnUsAmount.Text.Trim()) != Convert.ToDecimal(txtRCReprstOnUsAmount.Text.Trim())))
            {
                objSettManEntryProc.MisMatchAdjUpdation_Represent_onus(txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblRONUS.Text.Trim(), rec_type, add_type);
            }
            else
            {
                objSettManEntryProc.MisMatchAdjUpdation_Represent_onus1(txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblRONUS.Text.Trim(), rec_type, add_type);
            }

            //Representment off us
            if ((Convert.ToDecimal(txtDReprstOffUsAmount.Text.Trim()) != Convert.ToDecimal(txtRDReprstOffUsAmount.Text.Trim())) || (Convert.ToDecimal(txtCReprstOffUsAmount.Text.Trim()) != Convert.ToDecimal(txtRCReprstOffUsAmount.Text.Trim())))
            {
                objSettManEntryProc.MisMatchAdjUpdation_Represent_offus(txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblROFFUS.Text.Trim(), rec_type, add_type);
            }
            else
            {
                objSettManEntryProc.MisMatchAdjUpdation_Represent_offus1(txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblROFFUS.Text.Trim(), rec_type, add_type);
            }
        }
        private void GetSumDisputeAmt(bool Fresh_Entry)
        {
            //string sql = "";
            decimal SumDAmt = 0, SumCAmt = 0;

            txtSumDAmt.Text = "0.00";
            //sql = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "'";
            //txtSumDAmt.Text = "0.00";
            //DB.SqlCmd.CommandText = sql + " AND DESCRIPTION='TOTAL ADJUSTMENT DEBIT AMOUNT'";
            //SqlDataReader drDTotDisputeAmt = DB.SqlCmd.ExecuteReader();

            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDataReader drDTotDisputeAmt = objSettManEntryProc.Oracle_GetSumDisputeAmt_DEBIT(enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim());
                while (drDTotDisputeAmt.Read())
                {
                    SumDAmt = SumDAmt + Convert.ToDecimal(drDTotDisputeAmt["debit"].ToString().Trim());
                }

                if (Convert.ToBoolean(Session["Fresh_Entry_bool"].ToString()) == true)
                {
                    SumDAmt = SumDAmt + Convert.ToDecimal(txtdispDebit.Text.Trim());
                }
                txtSumDAmt.Text = SumDAmt.ToString();
                txtSumDAmt.Text = Convert.ToDecimal(txtSumDAmt.Text.Trim()).ToString();
                //DB.SqlCmd.Dispose();
                drDTotDisputeAmt.Dispose();
                drDTotDisputeAmt.Close();

                txtSumCAmt.Text = "0.00";
                //DB.SqlCmd.CommandText = sql + " AND DESCRIPTION='TOTAL ADJUSTMENT CREDIT AMOUNT'";
                //SqlDataReader drCTotDisputeAmt = DB.SqlCmd.ExecuteReader();
                OracleDataReader drCTotDisputeAmt = objSettManEntryProc.Oracle_GetSumDisputeAmt_CREBIT(enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim());
                while (drCTotDisputeAmt.Read())
                {
                    SumCAmt = SumCAmt + Convert.ToDecimal(drCTotDisputeAmt["credit"].ToString().Trim());
                }

                if (Convert.ToBoolean(Session["Fresh_Entry_bool"].ToString()) == true)
                {
                    SumCAmt = SumCAmt + Convert.ToDecimal(txtdispCredit.Text.Trim());
                }
                txtSumCAmt.Text = SumCAmt.ToString();
                txtSumCAmt.Text = Convert.ToDecimal(txtSumCAmt.Text.Trim()).ToString();
                //DB.SqlCmd.Dispose();
                drCTotDisputeAmt.Dispose();
                drCTotDisputeAmt.Close();
                //DB.SqlConnectionClose();
            }
            else
            {
                SqlDataReader drDTotDisputeAmt = objSettManEntryProc.GetSumDisputeAmt_DEBIT(enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim());
                while (drDTotDisputeAmt.Read())
                {
                    SumDAmt = SumDAmt + Convert.ToDecimal(drDTotDisputeAmt["debit"].ToString().Trim());
                }

                if (Convert.ToBoolean(Session["Fresh_Entry_bool"].ToString()) == true)
                {
                    SumDAmt = SumDAmt + Convert.ToDecimal(txtdispDebit.Text.Trim());
                }
                txtSumDAmt.Text = SumDAmt.ToString();
                txtSumDAmt.Text = Convert.ToDecimal(txtSumDAmt.Text.Trim()).ToString();
                //DB.SqlCmd.Dispose();
                drDTotDisputeAmt.Dispose();
                drDTotDisputeAmt.Close();

                txtSumCAmt.Text = "0.00";
                //DB.SqlCmd.CommandText = sql + " AND DESCRIPTION='TOTAL ADJUSTMENT CREDIT AMOUNT'";
                //SqlDataReader drCTotDisputeAmt = DB.SqlCmd.ExecuteReader();
                SqlDataReader drCTotDisputeAmt = objSettManEntryProc.GetSumDisputeAmt_CREBIT(enn_id.Trim(), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim());
                while (drCTotDisputeAmt.Read())
                {
                    SumCAmt = SumCAmt + Convert.ToDecimal(drCTotDisputeAmt["credit"].ToString().Trim());
                }

                if (Convert.ToBoolean(Session["Fresh_Entry_bool"].ToString()) == true)
                {
                    SumCAmt = SumCAmt + Convert.ToDecimal(txtdispCredit.Text.Trim());
                }
                txtSumCAmt.Text = SumCAmt.ToString();
                txtSumCAmt.Text = Convert.ToDecimal(txtSumCAmt.Text.Trim()).ToString();
                //DB.SqlCmd.Dispose();
                drCTotDisputeAmt.Dispose();
                drCTotDisputeAmt.Close();
                //DB.SqlConnectionClose();
            }
        }
        private void disputeUpdation(string add_type, string rec_type)
        {
            string STRSql = string.Empty, ChkRecExistance = string.Empty, Add_Batch = string.Empty, sql1 = string.Empty, sql2 = string.Empty, sql3 = string.Empty;

            if (enn_name.Trim() == "CASH TREE")
            {
                Add_Batch = "";
                Add_Batch = " AND BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "'";
            }
            else
            {
                Add_Batch = "";
                Add_Batch = " AND BATCH_NO = '0'";
            }

            //Chargeback On-Us
            objSettManEntryProc.disputeUpdation_Chargeback_ONUS(lblCHBKONUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTChrgbckOnUsAmount.Text.Trim(), txtDChrgbckOnUsAmount.Text.Trim(), txtCChrgbckOnUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), rec_type.Trim(), add_type.Trim(), Add_Batch.Trim());
            //sql1 = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT ";
            //sql2 = " WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "'";
            //sql2 = sql2 + " " + add_type.Trim() + " " + Add_Batch.Trim(); ;
            //STRSql = "";
            //sql3 = "";
            //sql3 = " AND DESCRIPTION = '" + lblCHBKONUS.Text.Trim() + "'";
            //ChkRecExistance = sql1 + sql2 + sql3;
            //ChkRecExistance = objSettManEntryProc.disputeUpdation(lblCHBKONUS.Text.Trim(), enn_id.Trim(), finn_id.Trim(), sett_dt.Trim(), add_type.Trim(), Add_Batch.Trim());
            //if (ChkRecExists(ChkRecExistance))
            //{
            //    //STRSql = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTChrgbckOnUsAmount.Text.Trim() + ", DEBIT = '" + txtDChrgbckOnUsAmount.Text.Trim() + "', CREDIT = '" + txtCChrgbckOnUsAmount.Text.Trim() + "'";
            //    //STRSql = STRSql + sql2 + sql3;
            //    //ExecuteQry(STRSql);
            //    objSettManEntryProc.disputeUpdation_Chargeback_Update(lblCHBKONUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTChrgbckOnUsAmount.Text.Trim(), txtDChrgbckOnUsAmount.Text.Trim(), txtCChrgbckOnUsAmount.Text.Trim(), enn_id.Trim(), finn_id.Trim(), rec_type.Trim(), sett_dt.Trim(), add_type.Trim(), Add_Batch.Trim());
            //}
            //else
            //{
            //    //STRSql = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + upload.findEntityID(enn_name.Trim(), finn_id.Trim()) + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblCHBKONUS.Text.Trim() + "','" + txtTChrgbckOnUsAmount.Text.Trim() + "','" + txtDChrgbckOnUsAmount.Text.Trim() + "','" + txtCChrgbckOnUsAmount.Text.Trim() + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Text.Trim() + "')";
            //    //ExecuteQry(STRSql);
            //    objSettManEntryProc.disputeUpdation_Chargeback_Insert(lblCHBKONUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTChrgbckOnUsAmount.Text.Trim(), txtDChrgbckOnUsAmount.Text.Trim(), txtCChrgbckOnUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), rec_type.Trim(), sett_dt.Trim(), add_type.Trim(), Add_Batch.Trim());
            //}

            //Chargeback Off-Us
            objSettManEntryProc.disputeUpdation_Chargeback_OFFUS(lblCHBKOFFUS.Text.Trim(), lblCHBKONUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTChrgbckOffUsAmount.Text.Trim(), txtDChrgbckOffUsAmount.Text.Trim(), txtCChrgbckOffUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), rec_type.Trim(), add_type.Trim(), Add_Batch.Trim());
            //STRSql = "";
            //sql3 = "";
            //sql3 = " AND DESCRIPTION = '" + lblCHBKOFFUS.Text.Trim() + "'";
            //ChkRecExistance = sql1 + sql2 + sql3;
            //if (ChkRecExists(ChkRecExistance))
            //{
            //    //STRSql = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTChrgbckOffUsAmount.Text.Trim() + ", DEBIT = '" + txtDChrgbckOffUsAmount.Text.Trim() + "', CREDIT = '" + txtCChrgbckOffUsAmount.Text.Trim() + "'";
            //    //STRSql = STRSql + sql2 + sql3;
            //    //ExecuteQry(STRSql);
            //    objSettManEntryProc.disputeUpdation_Chargeback_OffUs_Update(lblCHBKOFFUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTChrgbckOffUsAmount.Text.Trim(), txtDChrgbckOffUsAmount.Text.Trim(), txtCChrgbckOffUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), rec_type.Trim(), sett_dt.Trim(), add_type.Trim(), Add_Batch.Trim());
            //}
            //else
            //{
            //    //STRSql = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + upload.findEntityID(enn_name.Trim(), finn_id.Trim()) + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblCHBKOFFUS.Text.Trim() + "','" + txtTChrgbckOffUsAmount.Text.Trim() + "','" + txtDChrgbckOffUsAmount.Text.Trim() + "','" + txtCChrgbckOffUsAmount.Text.Trim() + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Text.Trim() + "')";
            //    //ExecuteQry(STRSql);
            //    objSettManEntryProc.disputeUpdation_Chargeback_OffUs_Insert(lblCHBKOFFUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTChrgbckOffUsAmount.Text.Trim(), txtDChrgbckOffUsAmount.Text.Trim(), txtCChrgbckOffUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), rec_type.Trim(), sett_dt.Trim(), add_type.Trim(), Add_Batch.Trim());
            //}

            //Debit Adjustment On-Us
            objSettManEntryProc.disputeUpdation_Debit_Adj_ONUS(lblDONUS.Text.Trim(), lblCHBKONUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTDebitAdjOnUsAmount.Text.Trim(), txtDDebitAdjOnUsAmount.Text.Trim(), txtCDebitAdjOnUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), rec_type.Trim(), add_type.Trim(), Add_Batch.Trim());
            //STRSql = "";
            //sql3 = "";
            //sql3 = " AND DESCRIPTION = '" + lblDONUS.Text.Trim() + "'";
            //ChkRecExistance = sql1 + sql2 + sql3;
            //if (ChkRecExists(ChkRecExistance))
            //{
            //    //STRSql = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTDebitAdjOnUsAmount.Text.Trim() + ", DEBIT = '" + txtDDebitAdjOnUsAmount.Text.Trim() + "', CREDIT = '" + txtCDebitAdjOnUsAmount.Text.Trim() + "'";
            //    //STRSql = STRSql + sql2 + sql3;
            //    //ExecuteQry(STRSql);
            //    objSettManEntryProc.disputeUpdation_Debit_OnUs_Update(lblDONUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTDebitAdjOnUsAmount.Text.Trim(), txtDDebitAdjOnUsAmount.Text.Trim(), txtCDebitAdjOnUsAmount.Text.Trim(), enn_id.Trim(), finn_id.Trim(), rec_type.Trim(), sett_dt.Trim());
            //}
            //else
            //{
            //    //STRSql = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + upload.findEntityID(enn_name.Trim(), finn_id.Trim()) + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblDONUS.Text.Trim() + "','" + txtTDebitAdjOnUsAmount.Text.Trim() + "','" + txtDDebitAdjOnUsAmount.Text.Trim() + "','" + txtCDebitAdjOnUsAmount.Text.Trim() + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Text.Trim() + "')";
            //    //ExecuteQry(STRSql);
            //    objSettManEntryProc.disputeUpdation_Debit_OnUs_Insert(lblDONUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTDebitAdjOnUsAmount.Text.Trim(), txtDDebitAdjOnUsAmount.Text.Trim(), txtCDebitAdjOnUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), rec_type.Trim(), sett_dt.Trim(), add_type.Trim(), Add_Batch.Trim());
            //}

            //Debit Adjustment Off-Us
            objSettManEntryProc.disputeUpdation_Debit_Adj_OFFUS(lblDOFFUS.Text.Trim(), lblCHBKONUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTDebitAdjOffUsAmount.Text.Trim(), txtDDebitAdjOffUsAmount.Text.Trim(), txtCDebitAdjOffUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), rec_type.Trim(), add_type.Trim(), Add_Batch.Trim());
            //STRSql = "";
            //sql3 = "";
            //sql3 = " AND DESCRIPTION = '" + lblDOFFUS.Text.Trim() + "'";
            //ChkRecExistance = sql1 + sql2 + sql3;
            //if (ChkRecExists(ChkRecExistance))
            //{
            //    //STRSql = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTDebitAdjOffUsAmount.Text.Trim() + ", DEBIT = '" + txtDDebitAdjOffUsAmount.Text.Trim() + "', CREDIT = '" + txtCDebitAdjOffUsAmount.Text.Trim() + "'";
            //    //STRSql = STRSql + sql2 + sql3;
            //    //ExecuteQry(STRSql);
            //    objSettManEntryProc.disputeUpdation_Debit_OffUs_Update(lblDOFFUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTDebitAdjOffUsAmount.Text.Trim(), txtDDebitAdjOffUsAmount.Text.Trim(), txtCDebitAdjOffUsAmount.Text.Trim(), enn_id.Trim(), finn_id.Trim(), rec_type.Trim(), sett_dt.Trim());
            //}
            //else
            //{
            //    //STRSql = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + upload.findEntityID(enn_name.Trim(), finn_id.Trim()) + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblDOFFUS.Text.Trim() + "','" + txtTDebitAdjOffUsAmount.Text.Trim() + "','" + txtDDebitAdjOffUsAmount.Text.Trim() + "','" + txtCDebitAdjOffUsAmount.Text.Trim() + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Text.Trim() + "')";
            //    //ExecuteQry(STRSql);
            //    objSettManEntryProc.disputeUpdation_Debit_OffUs_Insert(lblDOFFUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTDebitAdjOffUsAmount.Text.Trim(), txtDDebitAdjOffUsAmount.Text.Trim(), txtCDebitAdjOffUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), rec_type.Trim(), sett_dt.Trim(), add_type.Trim(), Add_Batch.Trim());
            //}

            //Credit Adjustment On-Us
            objSettManEntryProc.disputeUpdation_Credit_Adj_ONUS(lblCONUS.Text.Trim(), lblCHBKONUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTCreditAdjOnUsAmount.Text.Trim(), txtDCreditAdjOnUsAmount.Text.Trim(), txtCCreditAdjOnUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), rec_type.Trim(), add_type.Trim(), Add_Batch.Trim());
            //STRSql = "";
            //sql3 = "";
            //sql3 = " AND DESCRIPTION = '" + lblCONUS.Text.Trim() + "'";
            //ChkRecExistance = sql1 + sql2 + sql3;
            //if (ChkRecExists(ChkRecExistance))
            //{
            //    //STRSql = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTCreditAdjOnUsAmount.Text.Trim() + ", DEBIT = '" + txtDCreditAdjOnUsAmount.Text.Trim() + "', CREDIT = '" + txtCCreditAdjOnUsAmount.Text.Trim() + "'";
            //    //STRSql = STRSql + sql2 + sql3;
            //    //ExecuteQry(STRSql);
            //    objSettManEntryProc.disputeUpdation_Credit_OnUs_Update(lblCONUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTCreditAdjOnUsAmount.Text.Trim(), txtDCreditAdjOnUsAmount.Text.Trim(), txtCCreditAdjOnUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), rec_type.Trim(), sett_dt.Trim());
            //}
            //else
            //{
            //    //STRSql = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + upload.findEntityID(enn_name.Trim(), finn_id.Trim()) + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblCONUS.Text.Trim() + "','" + txtTCreditAdjOnUsAmount.Text.Trim() + "','" + txtDCreditAdjOnUsAmount.Text.Trim() + "','" + txtCCreditAdjOnUsAmount.Text.Trim() + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Text.Trim() + "')";
            //    //ExecuteQry(STRSql);
            //    objSettManEntryProc.disputeUpdation_Credit_OnUs_Insert(lblCONUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTCreditAdjOnUsAmount.Text.Trim(), txtDCreditAdjOnUsAmount.Text.Trim(), txtCCreditAdjOnUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), rec_type.Trim(), sett_dt.Trim());
            //}

            //Credit Adjustment Off-Us
            objSettManEntryProc.disputeUpdation_Credit_Adj_OFFUS(lblCOFFUS.Text.Trim(), lblCHBKONUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTCreditAdjOffUsAmount.Text.Trim(), txtDCreditAdjOffUsAmount.Text.Trim(), txtCCreditAdjOffUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), rec_type.Trim(), add_type.Trim(), Add_Batch.Trim());
            //STRSql = "";
            //sql3 = "";
            //sql3 = " AND DESCRIPTION = '" + lblCOFFUS.Text.Trim() + "'";
            //ChkRecExistance = sql1 + sql2 + sql3;
            //if (ChkRecExists(ChkRecExistance))
            //{
            //    //STRSql = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTCreditAdjOffUsAmount.Text.Trim() + ", DEBIT = '" + txtDCreditAdjOffUsAmount.Text.Trim() + "', CREDIT = '" + txtCCreditAdjOffUsAmount.Text.Trim() + "'";
            //    //STRSql = STRSql + sql2 + sql3;
            //    //ExecuteQry(STRSql);
            //    objSettManEntryProc.disputeUpdation_Credit_OffUs_Update(lblCOFFUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTCreditAdjOffUsAmount.Text.Trim(), txtDCreditAdjOffUsAmount.Text.Trim(), txtCCreditAdjOffUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), rec_type.Trim(), sett_dt.Trim());
            //}
            //else
            //{
            //    //STRSql = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + upload.findEntityID(enn_name.Trim(), finn_id.Trim()) + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblCOFFUS.Text.Trim() + "','" + txtTCreditAdjOffUsAmount.Text.Trim() + "','" + txtDCreditAdjOffUsAmount.Text.Trim() + "','" + txtCCreditAdjOffUsAmount.Text.Trim() + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Text.Trim() + "')";
            //    //ExecuteQry(STRSql);
            //    objSettManEntryProc.disputeUpdation_Credit_OffUs_Insert(lblCOFFUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTCreditAdjOffUsAmount.Text.Trim(), txtDCreditAdjOffUsAmount.Text.Trim(), txtCCreditAdjOffUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), rec_type.Trim(), sett_dt.Trim());
            //}

            //Representment Adjustment On-Us
            objSettManEntryProc.disputeUpdation_Representment_Adj_ONUS(lblRONUS.Text.Trim(), lblCHBKONUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTReprstOnUsAmount.Text.Trim(), txtDReprstOnUsAmount.Text.Trim(), txtCReprstOnUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), rec_type.Trim(), add_type.Trim(), Add_Batch.Trim());
            //STRSql = "";
            //sql3 = "";
            //sql3 = " AND DESCRIPTION = '" + lblRONUS.Text.Trim() + "'";
            //ChkRecExistance = sql1 + sql2 + sql3;
            //if (ChkRecExists(ChkRecExistance))
            //{
            //    //STRSql = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTReprstOnUsAmount.Text.Trim() + ", DEBIT = '" + txtDReprstOnUsAmount.Text.Trim() + "', CREDIT = '" + txtCReprstOnUsAmount.Text.Trim() + "'";
            //    //STRSql = STRSql + sql2 + sql3;
            //    //ExecuteQry(STRSql);
            //    objSettManEntryProc.disputeUpdation_Representment_OnUs_Update(lblRONUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTReprstOnUsAmount.Text.Trim(), txtDReprstOnUsAmount.Text.Trim(), txtCReprstOnUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), rec_type.Trim(), sett_dt.Trim());
            //}
            //else
            //{
            //    //STRSql = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + upload.findEntityID(enn_name.Trim(), finn_id.Trim()) + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblRONUS.Text.Trim() + "','" + txtTReprstOnUsAmount.Text.Trim() + "','" + txtDReprstOnUsAmount.Text.Trim() + "','" + txtCReprstOnUsAmount.Text.Trim() + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Text.Trim() + "')";
            //    //ExecuteQry(STRSql);
            //    objSettManEntryProc.disputeUpdation_Representment_OnUs_Insert(lblRONUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTReprstOnUsAmount.Text.Trim(), txtDReprstOnUsAmount.Text.Trim(), txtCReprstOnUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), rec_type.Trim(), sett_dt.Trim());
            //}

            //Representment Adjustment Off-Us
            objSettManEntryProc.disputeUpdation_Representment_Adj_OFFUS(lblROFFUS.Text.Trim(), lblCHBKONUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTReprstOffUsAmount.Text.Trim(), txtDReprstOffUsAmount.Text.Trim(), txtCReprstOffUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), rec_type.Trim(), add_type.Trim(), Add_Batch.Trim());
            //STRSql = "";
            //sql3 = "";
            //sql3 = " AND DESCRIPTION = '" + lblROFFUS.Text.Trim() + "'";
            //ChkRecExistance = sql1 + sql2 + sql3;
            //if (ChkRecExists(ChkRecExistance))
            //{
            //    //STRSql = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "', TYPE = '" + rec_type.Trim() + "',TXNCOUNT  = " + txtTReprstOffUsAmount.Text.Trim() + ", DEBIT = '" + txtDReprstOffUsAmount.Text.Trim() + "', CREDIT = '" + txtCReprstOffUsAmount.Text.Trim() + "'";
            //    //STRSql = STRSql + sql2 + sql3;
            //    //ExecuteQry(STRSql);
            //    objSettManEntryProc.disputeUpdation_Representment_OffUs_Update(lblROFFUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTReprstOffUsAmount.Text.Trim(), txtDReprstOffUsAmount.Text.Trim(), txtCReprstOffUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), rec_type.Trim(), sett_dt.Trim());
            //}
            //else
            //{
            //    //STRSql = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + upload.findEntityID(enn_name.Trim(), finn_id.Trim()) + "',convert(date,'" + sett_dt.Trim() + "',103),'" + lblROFFUS.Text.Trim() + "','" + txtTReprstOffUsAmount.Text.Trim() + "','" + txtDReprstOffUsAmount.Text.Trim() + "','" + txtCReprstOffUsAmount.Text.Trim() + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Text.Trim() + "')";
            //    //ExecuteQry(STRSql);
            //    objSettManEntryProc.disputeUpdation_Representment_OffUs_Insert(lblROFFUS.Text.Trim(), txtCTCBBatchNo.Text.Trim(), txtTReprstOffUsAmount.Text.Trim(), txtDReprstOffUsAmount.Text.Trim(), txtCReprstOffUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), rec_type.Trim(), sett_dt.Trim());
            //}
        }
        private void clearDispute()
        {
            txtTChrgbckOnUsAmount.Text = "0";
            txtDChrgbckOnUsAmount.Text = "0.00";
            txtCChrgbckOnUsAmount.Text = "0.00";

            txtTChrgbckOffUsAmount.Text = "0";
            txtDChrgbckOffUsAmount.Text = "0.00";
            txtCChrgbckOffUsAmount.Text = "0.00";

            txtTDebitAdjOnUsAmount.Text = "0";
            txtDDebitAdjOnUsAmount.Text = "0.00";
            txtCDebitAdjOnUsAmount.Text = "0.00";

            txtTDebitAdjOffUsAmount.Text = "0";
            txtDDebitAdjOffUsAmount.Text = "0.00";
            txtCDebitAdjOffUsAmount.Text = "0.00";

            txtTCreditAdjOnUsAmount.Text = "0";
            txtDCreditAdjOnUsAmount.Text = "0.00";
            txtCCreditAdjOnUsAmount.Text = "0.00";

            txtTCreditAdjOffUsAmount.Text = "0";
            txtDCreditAdjOffUsAmount.Text = "0.00";
            txtCCreditAdjOffUsAmount.Text = "0.00";

            txtTReprstOnUsAmount.Text = "0";
            txtDReprstOnUsAmount.Text = "0.00";
            txtCReprstOnUsAmount.Text = "0.00";

            txtTReprstOffUsAmount.Text = "0";
            txtDReprstOffUsAmount.Text = "0.00";
            txtCReprstOffUsAmount.Text = "0.00";
        }
        private void cashTreeSettleAmount(string add_type, string rec_type)
        {
            decimal Value = 0;
            string STRSql = string.Empty, ChkRecExistance = string.Empty;

            if (enn_name.Trim() == "CASH TREE")
            {
                //=========Total WDL Settlement Amount
                if (Convert.ToDecimal(txtCAcqWDLAmt.Text.Trim()) > Convert.ToDecimal(txtDIssWDLAmt.Text.Trim()))
                {
                    Value = 0;
                    //----credit(Acq) > debit(Iss) = debit
                    Value = Convert.ToDecimal(txtCAcqWDLAmt.Text.Trim()) - Convert.ToDecimal(txtDIssWDLAmt.Text.Trim());
                    objSettManEntryProc.cashTreeSettleAmount_TotWDL_Settle_Amt_Debit(Value.ToString().Trim(),findEntityID(enn_name),HttpContext.Current.Session["FinID"].ToString(),sett_dt.Trim(),rec_type.Trim(),add_type.Trim(),txtCTCBBatchNo.Text);
                }

                else if (Convert.ToDecimal(txtCAcqWDLAmt.Text.Trim()) < Convert.ToDecimal(txtDIssWDLAmt.Text.Trim()))
                {
                    Value = 0;
                    //----credit(Acq) < debit(Iss) = credit
                    Value = Convert.ToDecimal(txtDIssWDLAmt.Text.Trim()) - Convert.ToDecimal(txtCAcqWDLAmt.Text.Trim());
                    objSettManEntryProc.cashTreeSettleAmount_TotWDL_Settle_Amt_Credit(Value.ToString().Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), rec_type.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);
                }


                //=========Total WDL Fee Settlement Amount
                if (Convert.ToDecimal(txtCAcqWDLAF.Text.Trim()) > Convert.ToDecimal(txtDIssWDLAF.Text.Trim()))
                {
                    Value = 0;
                    //----credit(Acq) > debit(Iss) = debit
                    Value = Convert.ToDecimal(txtCAcqWDLAF.Text.Trim()) - Convert.ToDecimal(txtDIssWDLAF.Text.Trim());

                    objSettManEntryProc.cashTreeSettleAmount_TotWDL_FeeSettle_Amt_Debit(Value.ToString().Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), rec_type.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);
                }
                else if (Convert.ToDecimal(txtCAcqWDLAF.Text.Trim()) < Convert.ToDecimal(txtDIssWDLAF.Text.Trim()))
                {
                    Value = 0;
                    //----credit(Acq) < debit(Iss) = credit
                    Value = Convert.ToDecimal(txtDIssWDLAF.Text.Trim()) - Convert.ToDecimal(txtCAcqWDLAF.Text.Trim());
                    objSettManEntryProc.cashTreeSettleAmount_TotWDL_FeeSettle_Amt_Credit(Value.ToString().Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), rec_type.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);
                }
            }
        }
        private void CashTreeCTCBNetAdj(string add_type, string rec_type)
        {
            decimal netAdjDebit = 0, netAdjCredit = 0;
            string STRSql = string.Empty, ChkRecExistance = string.Empty;

            //Total Dispute Amount - Debit
            objSettManEntryProc.CashTreeCTCBNetAdj_Total_Dispute_Amt_Debit(txtdispDebit.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), txtCTCBBatchNo.Text.Trim(), rec_type.Trim(), add_type.Trim());

            //Total Dispute Amount - Credit
            objSettManEntryProc.CashTreeCTCBNetAdj_Total_Dispute_Amt_Credit(txtdispCredit.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), txtCTCBBatchNo.Text.Trim(), rec_type.Trim(), add_type.Trim());

            if (Convert.ToDecimal(txtdispDebit.Text.Trim()) > Convert.ToDecimal(txtdispCredit.Text.Trim()))
            {
                netAdjCredit = Convert.ToDecimal(txtdispDebit.Text.Trim()) - Convert.ToDecimal(txtdispCredit.Text.Trim());
                netAdjDebit = 0;
            }
            else if (Convert.ToDecimal(txtdispDebit.Text.Trim()) < Convert.ToDecimal(txtdispCredit.Text.Trim()))
            {
                netAdjDebit = Convert.ToDecimal(txtdispCredit.Text.Trim()) - Convert.ToDecimal(txtdispDebit.Text.Trim());
                netAdjCredit = 0;
            }

            //Net Adjustment for each Batch
            objSettManEntryProc.CashTreeCTCBNetAdj_Net_Adjustmnt_each_Batch(netAdjDebit.ToString().Trim(), netAdjCredit.ToString().Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), txtCTCBBatchNo.Text.Trim(), rec_type.Trim(), add_type.Trim());
        }
        private void autoSettle(string add_type, string rec_type)
        {
            //Acquirer WDL Transaction Amount
            objSettManEntryProc.autoSettle_Acquirer_WDL_Transaction_Amount(txtRAcqCount.Text.Trim(), txtRAcqDAmt.Text.Trim(), txtRAcqCAmt.Text.Trim(), findEntityID(enn_name),finn_id, sett_dt, lblAcqTotalAmount.Text.Trim(), rec_type, add_type,txtCTCBBatchNo.Text);

            //Issuer WDL Transaction Amount
            objSettManEntryProc.autoSettle_Issuer_WDL_Transaction_Amount(txtRIssCount.Text.Trim(), txtRIssDAmt.Text.Trim(), txtRIssCAmt.Text.Trim(), findEntityID(enn_name), finn_id, sett_dt, lblIssuerTotalAmount.Text.Trim(), rec_type, add_type, txtCTCBBatchNo.Text);

            //Final Settlement Amount
            if (Convert.ToDecimal(txtRAcqCAmt.Text.Trim()) < Convert.ToDecimal(txtRIssDAmt.Text.Trim()))
            {
                //payable
                objSettManEntryProc.autoSettle_Final_Settlement_Amount_Payable(txtRFinalDAmt.Text, findEntityID(enn_name), finn_id, sett_dt, lblRTFSA.Text.Trim(), rec_type, add_type, txtCTCBBatchNo.Text);
            }
            else if (Convert.ToDecimal(txtRAcqCAmt.Text.Trim()) > Convert.ToDecimal(txtRIssDAmt.Text.Trim()))
            {
                //Receivable
                objSettManEntryProc.autoSettle_Final_Settlement_Amount_Receivable(txtRFinalCAmt.Text.Trim(), findEntityID(enn_name), finn_id, sett_dt, lblRTFSA.Text.Trim(), rec_type, add_type, txtCTCBBatchNo.Text);
            }
            else if ((Convert.ToDecimal(txtRAcqCAmt.Text.Trim()) == 0) && (Convert.ToDecimal(txtRIssDAmt.Text.Trim()) == 0))
            {
                //Other
                objSettManEntryProc.autoSettle_Final_Settlement_Amount_Other(findEntityID(enn_name), finn_id, sett_dt, lblFSettleDispAmount.Text.Trim(), rec_type, add_type,txtCTCBBatchNo.Text);
            }

            //Chargeback On-Us
            objSettManEntryProc.autoSettle_Chargeback_ONUS(txtCTCBBatchNo.Text.Trim(), txtChrgBckOnUs.Text.Trim(), txtRDChrgbckOnUsAmount.Text.Trim(), txtRCChrgbckOnUsAmount.Text.Trim(), findEntityID(enn_name), finn_id, sett_dt, lnkCHBKONUS.Text.Trim(), rec_type, add_type);

            //Chargeback Off-Us
            objSettManEntryProc.autoSettle_Chargeback_OFFUS(txtCTCBBatchNo.Text.Trim(), txtChrgBckOffUs.Text.Trim(), txtRDChrgbckOffUsAmount.Text.Trim(), txtRCChrgbckOffUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lnkCHBKOFFUS.Text.Trim(), rec_type.Trim(), add_type.Trim());

            //Debit Adjusment On-Us
            objSettManEntryProc.autoSettle_DebitAdj_ONUS(txtCTCBBatchNo.Text.Trim(), txtDebitAdjOnUs.Text.Trim(), txtRDDebitAdjOnUsAmount.Text.Trim(), txtRCDebitAdjOnUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lnkDONUS.Text.Trim(), rec_type.Trim(), add_type.Trim());

            //Debit Adjusment Off-Us
            objSettManEntryProc.autoSettle_DebitAdj_OFFUS(txtCTCBBatchNo.Text.Trim(), txtDebitAdjOffUs.Text.Trim(), txtRDDebitAdjOnUsAmount.Text.Trim(), txtRCDebitAdjOffUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lnkDOFFUS.Text.Trim(), rec_type.Trim(), add_type.Trim());

            //Credit Adjusment On-Us
            objSettManEntryProc.autoSettle_CreditAdj_ONUS(txtCTCBBatchNo.Text.Trim(), txtCreditAdjOnUs.Text.Trim(), txtRDCreditAdjOnUsAmount.Text.Trim(), txtRCCreditAdjOnUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lnkCONUS.Text.Trim(), lblCONUS.Text.Trim(), rec_type.Trim(), add_type.Trim());

            //Credit Adjusment Off-Us
            objSettManEntryProc.autoSettle_CreditAdj_OFFUS(txtCTCBBatchNo.Text.Trim(), txtCreditAdjOffUs.Text.Trim(), txtRDCreditAdjOffUsAmount.Text.Trim(), txtRCCreditAdjOffUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lnkCONUS.Text.Trim(), lnkCOFFUS.Text.Trim(), rec_type.Trim(), add_type.Trim());

            //Representment Adjusment On-Us
            objSettManEntryProc.autoSettle_Represent_ONUS(txtCTCBBatchNo.Text.Trim(), txtReprstAdjOnUs.Text.Trim(), txtRDReprstOnUsAmount.Text.Trim(), txtRCReprstOnUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lnkRONUS.Text.Trim(), rec_type.Trim(), add_type.Trim());

            //Representment Adjusment Off-Us
            objSettManEntryProc.autoSettle_Represent_OFFUS(txtCTCBBatchNo.Text.Trim(), txtReprstAdjOffUs.Text.Trim(), txtRDReprstOffUsAmount.Text.Trim(), txtRCReprstOffUsAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lnkROFFUS.Text.Trim(), rec_type.Trim(), add_type.Trim());
        }

        //=======================To Find the Corresponding Network Settlement Details==========//
        protected void btnSave_Click(object sender, EventArgs e)
        {
            //-------Debit
            string STRSql = string.Empty, ChkRecExistance = string.Empty, add_type = string.Empty, rec_type = string.Empty, Add_Batch = string.Empty;
            decimal Value = 0;
            Session["Fresh_enrty"] = string.Empty;
            Session["Fresh_enrty"] = true;
            if (Convert.ToBoolean(Session["Fresh_enrty"].ToString()) == true)
            {
                if (txtDfinalSettleAmount.Text.Trim() != "0.00")
                {
                    if (Convert.ToDecimal(txtTotalFinalAmount.Text.Trim()) != Convert.ToDecimal(txtDfinalSettleAmount.Text.Trim()))
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Final Settlement Amount is not Matched,Cannot Save this Information...!');", true);
                        return;
                    }
                }
                else if (txtCfinalSettleAmount.Text.Trim() != "0.00")
                {
                    if (Convert.ToDecimal(txtTotalFinalAmount.Text.Trim()) != Convert.ToDecimal(txtCfinalSettleAmount.Text.Trim()))
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Final Settlement Amount is not Matched,Cannot Save this Information...!');", true);
                        return;
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Final Settlement Amount is Matched...!');", true);
                    }
                }
            }
            if (enn_name.Trim() == "VISA")
            {
                if (rblTransactionType.Items[0].Selected == true)
                {
                    add_type = "  AND TYPE = '1'";
                    rec_type = "1";
                    MisMatchAdjUpdation(add_type, rec_type);
                }
                else if (rblTransactionType.Items[1].Selected == true)
                {
                    add_type = "  AND TYPE = '2'";
                    rec_type = "2";
                    VISA_Intl_MisMatchAdj(add_type, rec_type);
                }
            }
            else
            {
                add_type = "  AND TYPE = '1'";
                rec_type = "1";
                MisMatchAdjUpdation(add_type, rec_type);
            }

            //Acquirer BI Approved Fee        
            objSettManEntryProc.ButtonSave_Acquirer_BI_Approved_Fee(ChkRecExistance, rec_type, txtTAcqBIAF.Text.Trim(), txtDAcqBIAF.Text.Trim(), txtCAcqBIAF.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblABAF.Text.Trim(), add_type.Trim(),txtCTCBBatchNo.Text);

            //Acquirer BI Approved Fee - Service Tax        
            objSettManEntryProc.ButtonSave_Acquirer_BI_Approved_Fee_Service_Tax(ChkRecExistance, rec_type, txtTAcqBIAFS.Text.Trim(), txtDAcqBIAFS.Text.Trim(), txtCAcqBIAFS.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblABAFST.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);

            //Acquirer BI Declined         
            objSettManEntryProc.ButtonSave_Acquirer_BI_Declined(ChkRecExistance, rec_type.Trim(), txtTAcqBIDeclined.Text.Trim(), txtDAcqBIDeclined.Text.Trim(), txtCAcqBIDeclined.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblABD.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);

            //Acquirer WDL Approved Fee        
            objSettManEntryProc.ButtonSave_Acquirer_WDL_Approved_Fee(ChkRecExistance, rec_type.Trim(), txtTAcqWDLAF.Text.Trim(), txtDAcqWDLAF.Text.Trim(), txtCAcqWDLAF.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblAWAF.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);

            //Acquirer WDL Approved Fee - Service Tax        
            objSettManEntryProc.ButtonSave_Acquirer_WDL_Approved_Fee_Service_Tax(ChkRecExistance, rec_type.Trim(), txtTAcqWDLAFS.Text.Trim(), txtDAcqWDLAFS.Text.Trim(), txtCAcqWDLAFS.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblAWAFST.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);

            //Acquirer WDL Declined        
            objSettManEntryProc.ButtonSave_Acquirer_WDL_Declined(ChkRecExistance.Trim(), rec_type.Trim(), txtTAcqWDLDeclined.Text.Trim(), txtDAcqWDLDeclined.Text.Trim(), txtCAcqWDLDeclined.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblAWD.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);

            //Acquirer WDL Transaction Amount        
            objSettManEntryProc.ButtonSave_Acquirer_WDL_Transaction_Amount(ChkRecExistance.Trim(), rec_type.Trim(), txtTAcqWDLAmt.Text.Trim(), txtDAcqWDLAmt.Text.Trim(), txtCAcqWDLAmt.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblAWTA.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);

            //Issuer BI Approved Fee        
            objSettManEntryProc.ButtonSave_Issuer_BI_Approved_Fee(ChkRecExistance.Trim(), rec_type.Trim(), txtTIssBIAF.Text.Trim(), txtDIssBIAF.Text.Trim(), txtCIssBIAF.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblIBAF.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);

            //Issuer BI Approved Fee - Service Tax        
            objSettManEntryProc.ButtonSave_Issuer_BI_Approved_Fee_Service_Tax(ChkRecExistance.Trim(), rec_type.Trim(), txtTIssBIAFS.Text.Trim(), txtDIssBIAFS.Text.Trim(), txtCIssBIAFS.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblIBAFST.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);

            //Issuer BI Approved Switching Fee        
            objSettManEntryProc.ButtonSave_Issuer_BI_Approved_Switching_Fee(ChkRecExistance.Trim(), rec_type.Trim(), txtTIssBIASF.Text.Trim(), txtDIssBIASF.Text.Trim(), txtCIssBIASF.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblIBASF.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);

            //Issuer BI Approved Switching Fee - Service Tax        
            objSettManEntryProc.ButtonSave_Issuer_BI_Approved_Switching_Fee_Service_Tax(ChkRecExistance.Trim(), rec_type.Trim(), txtTIssBIASFS.Text.Trim(), txtDIssBIASFS.Text.Trim(), txtCIssBIASFS.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblIBASFST.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);

            //Issuer BI Declined        
            objSettManEntryProc.ButtonSave_Issuer_BI_Declined(ChkRecExistance.Trim(), rec_type.Trim(), txtTIssBIDeclined.Text.Trim(), txtDIssBIDeclined.Text.Trim(), txtCIssBIDeclined.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblIBD.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);

            //Issuer BI Declined Switching Fee        
            objSettManEntryProc.ButtonSave_Issuer_BI_Declined_Switching_Fee_(ChkRecExistance.Trim(), rec_type.Trim(), txtTIssBIDeclinedSF.Text.Trim(), txtDIssBIDeclinedSF.Text.Trim(), txtCIssBIDeclinedSF.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblIBDSF.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);

            //Issuer WDL Approved Fee        
            objSettManEntryProc.ButtonSave_Issuer_WDL_Approved_Fee(ChkRecExistance.Trim(), rec_type.Trim(), txtTIssWDLAF.Text.Trim(), txtDIssWDLAF.Text.Trim(), txtCIssWDLAF.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblIWAF.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);

            //Issuer WDL Approved Fee - Service Tax        
            objSettManEntryProc.ButtonSave_Issuer_WDL_Approved_Fee_Service_Tax(ChkRecExistance.Trim(), rec_type.Trim(), txtTIssWDLAFS.Text.Trim(), txtDIssWDLAFS.Text.Trim(), txtCIssWDLAFS.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblIWAFST.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);

            //Issuer WDL Approved Switching Fee        
            objSettManEntryProc.ButtonSave_Issuer_WDL_Approved_Switching_Fee(ChkRecExistance.Trim(), rec_type.Trim(), txtTIssWDLAFSF.Text.Trim(), txtDIssWDLAFSF.Text.Trim(), txtCIssWDLAFSF.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblIWASF.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);

            //Issuer WDL Approved Switching Fee - Service Tax        
            objSettManEntryProc.ButtonSave_Issuer_WDL_Approved_Switching_Fee_Service_Tax(ChkRecExistance.Trim(), rec_type.Trim(), txtTIssWDLAFSFT.Text.Trim(), txtDIssWDLAFSFT.Text.Trim(), txtCIssWDLAFSFT.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblIWASFST.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);

            //Issuer WDL Declined        
            objSettManEntryProc.ButtonSave_Issuer_WDL_Declined(ChkRecExistance.Trim(), rec_type.Trim(), txtTIssWDLDeclined.Text.Trim(), txtCIssWDLDeclined.Text.Trim(), txtCIssWDLDeclined.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblIWD.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);

            //Issuer WDL Declined Switching Fee   
            objSettManEntryProc.ButtonSave_Update_Issuer_WDL_Declined_Switching_Fee(ChkRecExistance, rec_type, txtTIssWDLDeclinedSF.Text.Trim(), txtDIssWDLDeclinedSF.Text.Trim(), txtCIssWDLDeclinedSF.Text.Trim(), findEntityID(enn_name), finn_id, sett_dt, lblIWDSF.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);

            //Issuer WDL Transaction Amount        
            objSettManEntryProc.ButtonSave_Update_Issuer_WDL_Transaction_Amount(ChkRecExistance, rec_type, txtTIssWDLAmt.Text.Trim(), txtDIssWDLAmt.Text.Trim(), txtCIssWDLAmt.Text.Trim(), findEntityID(enn_name), finn_id, sett_dt, lblIWTA.Text.Trim(), add_type.Trim(),txtCTCBBatchNo.Text);

            //Settlement Charges        
            objSettManEntryProc.ButtonSave_Update_Issuer_Settlement_Charges(ChkRecExistance, rec_type, txtDSettlechrg.Text.Trim(), txtCSettlechrg.Text.Trim(), findEntityID(enn_name), finn_id, sett_dt, lblSC.Text.Trim(), add_type.Trim(),txtCTCBBatchNo.Text);

            //Issuer/Acquirer Sub Totals        
            objSettManEntryProc.ButtonSave_Update_ACQISS_Sub_Totals(ChkRecExistance, rec_type, txtDSubTotal.Text.Trim(), txtCSubTotal.Text.Trim(), findEntityID(enn_name), finn_id, sett_dt, lblIAST.Text.Trim(), add_type.Trim(),txtCTCBBatchNo.Text);

            //Settlement Amount        
            objSettManEntryProc.ButtonSave_Update_ACQISS_Settlement_Amount(ChkRecExistance, rec_type, txtDSettleAmount.Text.Trim(), txtCSettleAmount.Text.Trim(), findEntityID(enn_name), finn_id, sett_dt, lblSA.Text.Trim(), add_type.Trim(),txtCTCBBatchNo.Text);

            cashTreeSettleAmount(add_type, rec_type);

            //Net Adjusted Amount        
            objSettManEntryProc.ButtonSave_Net_Adjusted_Amount(ChkRecExistance, rec_type, txtDAdjAmount.Text.Trim(), txtCAdjAmount.Text.Trim(), findEntityID(enn_name), finn_id, sett_dt, lblNAA.Text.Trim(), add_type.Trim(),txtCTCBBatchNo.Text);

            //Net Adjusted Fee with Tax      
            objSettManEntryProc.ButtonSave_Net_Adjusted_Fee_with_Tax(ChkRecExistance.Trim(), rec_type.Trim(), txtDNAFWT.Text.Trim(), txtCNAFWT.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblNAFWT.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);

            //Net Debit Adjustment Switching Fee with Tax        
            objSettManEntryProc.ButtonSave_Net_Deb_Adjusted_Switching_Fee_with_Tax(ChkRecExistance.Trim(), rec_type.Trim(), txtDNetAdjFeeTax.Text.Trim(), txtCNetAdjFeeTax.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblNDASFWT.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);

            //Final Settlement Amount        
            if (enn_name.Trim() == "CASH TREE")
            {
                objSettManEntryProc.ButtonSave_Final_Settlement_Amount(ChkRecExistance.Trim(), rec_type.Trim(), txtDfinalSettleAmount.Text.Trim(), txtDAdjAmount.Text.Trim(), txtCfinalSettleAmount.Text.Trim(), txtCAdjAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblFSA.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);
            }
            else
            {
                objSettManEntryProc.ButtonSave_Final_Settlement_Amount1(ChkRecExistance.Trim(), rec_type.Trim(), txtDfinalSettleAmount.Text.Trim(), txtCfinalSettleAmount.Text.Trim(), txtCAdjAmount.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblFSA.Text.Trim(), add_type.Trim(), txtCTCBBatchNo.Text);
            }

            disputeUpdation(add_type, rec_type);
            if (enn_name.Trim() == "CASH TREE")
            {
                getBatchDetail();
                if (Convert.ToInt32(txtCTCBBatchNo.Text.Trim()) != 0)
                {
                    giveBatchNo(txtCTCBBatchNo.Text.Trim(), 0);
                }
            }

            if (enn_name.Trim() == "CASH TREE")
            {
                CashTreeCTCBNetAdj(add_type.Trim(), rec_type.Trim());
            }


            if (enn_name.Trim() == "VISA")
            {
                //Reimbursement Fees - Total Acquirer
                objSettManEntryProc.ButtonSave_Reimbursement_Fee_Total_Acq(rec_type, txtCTCBBatchNo.Text.Trim(), txtVisaDReimburAcquirer.Text.Trim(), txtVisaCReimburAcquirer.Text.Trim(), findEntityID(enn_name), finn_id, sett_dt, lblRAcq.Text.Trim(), Add_Batch, add_type);

                //Reimbursement Fees - Total Issuer
                objSettManEntryProc.ButtonSave_Reimbursement_Fee_Total_Iss(rec_type, txtCTCBBatchNo.Text.Trim(), txtVisaDReimburIssuer.Text.Trim(), txtVisaCReimburIssuer.Text.Trim(), findEntityID(enn_name), finn_id, sett_dt, lblRIss.Text.Trim(), Add_Batch, add_type);

                //Reimbursement Fees - Total Other
                objSettManEntryProc.ButtonSave_Reimbursement_Fee_Total_Other(rec_type, txtCTCBBatchNo.Text.Trim(), txtVisaDReimburOther.Text.Trim(), txtVisaCReimburOther.Text.Trim(), findEntityID(enn_name), finn_id, sett_dt, lblROther.Text.Trim(), Add_Batch, add_type);

                //Reimbursement Fees - Total Amount
                objSettManEntryProc.ButtonSave_Reimbursement_Fee_Total_Amount(rec_type.Trim(), txtCTCBBatchNo.Text.Trim(), txtTotDReimbAmt.Text.Trim(), txtTotCReimbAmt.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblRTotal.Text.Trim(), Add_Batch.Trim(), add_type.Trim());

                //Visa Charges - Total Acquirer
                objSettManEntryProc.ButtonSave_Visa_Charges_Total_Acq(rec_type, txtCTCBBatchNo.Text.Trim(), txtVisaDVChrgAcquirer.Text.Trim(), txtVisaCVChrgAcquirer.Text.Trim(), findEntityID(enn_name), finn_id, sett_dt, lblVAcq.Text.Trim(), Add_Batch, add_type);

                //Visa Charges - Total Issuer
                objSettManEntryProc.ButtonSave_Visa_Charges_Total_Iss(rec_type.Trim(), txtCTCBBatchNo.Text.Trim(), txtVisaDVChrgIssuer.Text.Trim(), txtVisaCVChrgIssuer.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblVIss.Text.Trim(), Add_Batch.Trim(), add_type.Trim());

                //Visa Charges - Total Other
                objSettManEntryProc.ButtonSave_Visa_Charges_Total_Other(rec_type, txtCTCBBatchNo.Text.Trim(), txtVisaDVChrgOther.Text.Trim(), txtVisaCVChrgOther.Text.Trim(), findEntityID(enn_name), finn_id, sett_dt, lblVOther.Text.Trim(), Add_Batch, add_type);

                //Visa Charges - Total Amount
                objSettManEntryProc.ButtonSave_Visa_Charges_Total_Amount(rec_type, txtCTCBBatchNo.Text.Trim(), txtTotDVisaCharge.Text.Trim(), txtTotCVisaCharge.Text.Trim(), findEntityID(enn_name), finn_id, sett_dt, lblVTotal.Text.Trim(), Add_Batch, add_type);

                //Interchange Value - Total Acquirer
                objSettManEntryProc.ButtonSave_Interchange_Value_Total_Acq(rec_type, txtCTCBBatchNo.Text.Trim(), txtVisaCntInterAcquirer.Text.Trim(), txtVisaDInterAcquirer.Text.Trim(), txtVisaCInterAcquirer.Text.Trim(), findEntityID(enn_name), finn_id, sett_dt, lblInterAcq.Text.Trim(), Add_Batch, add_type);

                //Interchange Value - Total Issuer
                objSettManEntryProc.ButtonSave_Interchange_Value_Total_Iss(rec_type, txtCTCBBatchNo.Text.Trim(), txtVisaCntInterIssuer.Text.Trim(), txtVisaDInterIssuer.Text.Trim(), txtVisaCInterIssuer.Text.Trim(), findEntityID(enn_name), finn_id, sett_dt, lblInterIss.Text.Trim(), Add_Batch, add_type);

                //Interchange Value - Total Other
                objSettManEntryProc.ButtonSave_Interchange_Value_Total_Other(rec_type, txtCTCBBatchNo.Text.Trim(), txtVisaCntInterOther.Text.Trim(), txtVisaDInterOther.Text.Trim(), txtVisaCInterOther.Text.Trim(), findEntityID(enn_name), finn_id, sett_dt, lblInterOther.Text.Trim(), Add_Batch, add_type);

                //Interchange Value - Total Amount
                objSettManEntryProc.ButtonSave_Interchange_Value_Total_Amount(rec_type, txtCTCBBatchNo.Text.Trim(), txtVisaCntInterTotal.Text.Trim(), txtTotDInterAmt.Text.Trim(), txtTotCInterAmt.Text.Trim(), findEntityID(enn_name), finn_id, sett_dt, lblInterTotal.Text.Trim(), Add_Batch, add_type);

                if (rblTransactionType.Items[0].Selected == true)
                {
                    STRSql = "";
                    Value = 0;

                    //(rem-iss-debit)+(total_issuer_WDL_amt)-(crdadjonus-credit)-(rem-iss-credit)
                    Value = Convert.ToDecimal(txtVisaDReimburIssuer.Text.Trim()) + Convert.ToDecimal(txtDIssWDLAmt.Text.Trim()) + Convert.ToDecimal(txtdispDebit.Text.Trim()) - Convert.ToDecimal(txtdispCredit.Text.Trim()) - Convert.ToDecimal(txtVisaCReimburIssuer.Text.Trim());

                    //value = Convert.ToDecimal(txtDIssWDLAmt)) + Convert.ToDecimal(txtVisaDReimburIssuer.Text.Trim() - Convert.ToDecimal(txtVisaCReimburIssuer)) - (Iif(Convert.ToDecimal(txtDCreditAdjOnUsAmount)) - Convert.ToDecimal(txtCCreditAdjOnUsAmount)) > 0, Convert.ToDecimal(txtDCreditAdjOnUsAmount)) - Convert.ToDecimal(txtCCreditAdjOnUsAmount)), Convert.ToDecimal(txtCCreditAdjOnUsAmount)) - Convert.ToDecimal(txtDCreditAdjOnUsAmount))))
                    //ChkRecExistance = "SELECT COUNT(*) FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Net Settlement'" + " " + add_type.Trim();
                    //if (Value > 0)
                    //{
                    //    if (ChkRecExists(ChkRecExistance))
                    //    {
                    //        STRSql = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "',TYPE = '" + rec_type.Trim() + "',DEBIT ='0', CREDIT = '" + Value + "' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Net Settlement'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    //        ExecuteQry(STRSql);
                    //    }
                    //    else
                    //    {
                    //        STRSql = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + upload.findEntityID(enn_name.Trim(), finn_id.Trim()) + "',convert(date,'" + sett_dt.Trim() + "',103),'Visa Net Settlement','0','0','" + Value + "','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Text.Trim() + "')";
                    //        ExecuteQry(STRSql);
                    //    }
                    //}
                    //else
                    //{
                    //    if (ChkRecExists(ChkRecExistance))
                    //    {
                    //        STRSql = "UPDATE RECON_MANUAL_SETTLESTMNT SET BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "',TYPE = '" + rec_type.Trim() + "',DEBIT = '" + Value + "', CREDIT = '0' WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND DESCRIPTION = 'Visa Net Settlement'" + " " + add_type.Trim() + " " + Add_Batch.Trim();
                    //        ExecuteQry(STRSql);
                    //    }
                    //    else
                    //    {
                    //        STRSql = "INSERT INTO RECON_MANUAL_SETTLESTMNT (FIN_ID,ENTITY_ID,SETTLE_DATE,DESCRIPTION,TXNCOUNT,DEBIT,CREDIT,TYPE,BATCH_NO) VALUES ('" + finn_id.Trim() + "','" + upload.findEntityID(enn_name.Trim(), finn_id.Trim()) + "',convert(date,'" + sett_dt.Trim() + "',103),'Visa Net Settlement','0','" + Value + "','0','" + rec_type.Trim() + "','" + txtCTCBBatchNo.Text.Trim() + "')";
                    //        ExecuteQry(STRSql);
                    //    }
                    //}
                    objSettManEntryProc.ButtonSave_rem_iss_debit(rec_type.Trim(), txtCTCBBatchNo.Text.Trim(), findEntityID(enn_name), HttpContext.Current.Session["FinID"].ToString(), sett_dt.Trim(), lblInterTotal.Text.Trim(), Add_Batch.Trim(), add_type.Trim());
                }

                if (rblTransactionType.Items[1].Selected == true)
                {
                    //Visa Charges - Total Markup Values
                    objSettManEntryProc.ButtonSave_Visa_Charges_Total_Markup_Values(rec_type, txtCTCBBatchNo.Text.Trim(), txtVisaDMMarkup.Text.Trim(), txtVisaCMMarkup.Text.Trim(), findEntityID(enn_name), finn_id, sett_dt, lblVMarkup.Text.Trim(), Add_Batch, add_type);
                    objSettManEntryProc.ButtonSave_Visa_Charges_Total_Markup_Values1(rec_type, txtCTCBBatchNo.Text.Trim(), txtDfinalSettleAmount.Text.Trim(), txtCfinalSettleAmount.Text.Trim(), findEntityID(enn_name), finn_id, sett_dt, lblVMarkup.Text.Trim(), Add_Batch, add_type);

                }
            }
            STRSql = "";

            autoSettle(add_type, rec_type);

            //txtTotalFinalAmount.Text = "0.00";
            Session["Fresh_enrty"] = false;
            txtCTCBBatchNo.ReadOnly = true;

            ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Information updated succesfully...!');", true);
            return;
        }
        private void enableFld()
        {
            tdTxnDetails.Disabled = false;
            tdVISA.Disabled = false;
            txtTotalFinalAmount.ReadOnly = true;
            btnOK.Enabled = false;

            if (enn_name.Trim() != "VISA")
            {
                fldVISA.Disabled = true;
            }
            else
            {
                fldVISA.Disabled = false;
            }
        }
        private void disableFld()
        {
            tdTxnDetails.Disabled = true;
            tdVISA.Disabled = true;
            txtTotalFinalAmount.ReadOnly = false;
            btnOK.Enabled = true;
            if (enn_name.Trim() != "VISA")
            {
                fldVISA.Disabled = true;
            }
            else
            {
                fldVISA.Disabled = false;
            }
        }
        protected void btnOK_Click(object sender, EventArgs e)
        {
            string type_txn = "";
            bool Final_check;

            if (txtTotalFinalAmount.Text.Trim() == "")
            {
                txtTotalFinalAmount.Text = "0.00";
                return;
            }
            if ((Convert.ToDouble(txtTotalFinalAmount.Text.ToString().Trim()) == 0.00) && (Convert.ToInt32(txtTotalFinalAmount.Text.Trim()) == 0))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Please enter Final settlement amount value...!');", true);
                return;
            }
            Final_check = valDecimal(txtTotalFinalAmount.Text.Trim());
            if (Final_check == false)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allow only Decimal values...!');", true);
                return;
            }
            if (enn_name.Trim() == "VISA")
            {
                if (rblTransactionType.Items[1].Selected == true)
                {
                    type_txn = "2";
                }
            }
            else
            {
                type_txn = "1";
            }
            
            //DB.SqlConnectionOpen();
            //DB.SqlCmd.CommandText = "SELECT COUNT(*) FROM RECON_SS_FINAL_AMOUNT WHERE FIN_ID = '" + finn_id.Trim() + "' AND ENTITY_ID = '" + upload.findEntityID(enn_name.Trim(), finn_id.Trim()) + "' AND convert(date,SETTLE_DATE,103) = convert(datetime,'" + sett_dt.Trim() + "',101) AND TYPE = '" + type_txn.Trim() + "'";
            //count = Convert.ToInt32(DB.SqlCmd.ExecuteScalar());
            //DB.SqlCommmandDispose();
            //if (count == 0)
            //{
            //    Session["SS_Final_Amount"] = "";
            //    finnal_amt = "";
            //    DB.SqlCmd.CommandText = "INSERT INTO RECON_SS_FINAL_AMOUNT VALUES('" + finn_id.Trim() + "','" + upload.findEntityID(enn_name.Trim(), finn_id.Trim()) + "',convert(datetime,'" + sett_dt.Trim() + "',101),'" + txtTotalFinalAmount.Text.Trim() + "','" + type_txn.Trim() + "')";
            //    DB.SqlCmd.ExecuteNonQuery();
            //    DB.SqlCommmandDispose();
            //    finnal_amt = txtTotalFinalAmount.Text.Trim();
            //    Session["SS_Final_Amount"] = txtTotalFinalAmount.Text.Trim();
            //}
            Session["SS_Final_Amount"] = "";
            finnal_amt = "";
            //objSettManEntryProc.ButtonOK_Click(txtTotalFinalAmount.Text.Trim(), type_txn.Trim(), findEntityID(enn_name.Trim(), finn_id.Trim()), finn_id.Trim(), sett_dt.Trim());
            //objSettManEntryProc.ButtonOK_Click(finn_id.Trim(), type_txn.Trim(), findEntityID(enn_name.Trim(), finn_id.Trim()), finn_id.Trim(), sett_dt.Trim());
            objSettManEntryProc.ButtonOK_Click(finn_id.Trim(), findEntityID(enn_name.Trim()), sett_dt.Trim(), txtTotalFinalAmount.Text.Trim(), type_txn.Trim());
            finnal_amt = txtTotalFinalAmount.Text.Trim();
            Session["SS_Final_Amount"] = txtTotalFinalAmount.Text.Trim();
            enableFld();
        }
        protected void txtTotalFinalAmount_TextChanged(object sender, EventArgs e)
        {
            if (txtTotalFinalAmount.Text == "")
            {
                txtTotalFinalAmount.Text = "0.00";
                return;
            }
            txtTotalFinalAmount.Text = txtTotalFinalAmount.Text.Trim().Replace(",", "");
            if (valDecimal(txtTotalFinalAmount.Text.Trim()) == false)
            {
                if (Numeric(txtTotalFinalAmount.Text.Trim()) == false)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('Allows Only Numbers or Decimal Values...!');", true);
                    txtTotalFinalAmount.Text = "0.00";
                    txtTotalFinalAmount.Focus();
                    return;
                }
            }
            txtTotalFinalAmount.Text = Convert.ToDecimal(txtTotalFinalAmount.Text.Trim()).ToString();
        }
        protected void txtSumDAmt_TextChanged(object sender, EventArgs e)
        {
            txtDAdjAmount.Text = "0.00";
            txtCAdjAmount.Text = "0.00";
            if (Convert.ToDecimal(txtSumDAmt.Text.Trim()) > Convert.ToDecimal(txtSumCAmt.Text.Trim()))
            {
                txtDAdjAmount.Text = (Convert.ToDecimal(txtSumDAmt.Text.Trim()) - Convert.ToDecimal(txtSumCAmt.Text.Trim())).ToString();
            }
            else if (Convert.ToInt32(txtSumDAmt.Text) != 0)
            {
                txtCAdjAmount.Text = (Convert.ToDecimal(txtSumCAmt.Text.Trim()) - Convert.ToDecimal(txtSumDAmt.Text.Trim())).ToString();
            }
            else
            {
                txtDAdjAmount.Text = "0.00";
            }
            txtDAdjAmount.Text = Convert.ToDecimal(txtDAdjAmount.Text.Trim()).ToString();
            txtCAdjAmount.Text = Convert.ToDecimal(txtCAdjAmount.Text.Trim()).ToString();
        }
        protected void txtSumCAmt_TextChanged(object sender, EventArgs e)
        {
            txtDAdjAmount.Text = "0.00";
            txtCAdjAmount.Text = "0.00";
            if (Convert.ToDecimal(txtSumDAmt.Text.Trim()) < Convert.ToDecimal(txtSumCAmt.Text.Trim()))
            {
                txtCAdjAmount.Text = (Convert.ToDecimal(txtSumCAmt.Text.Trim()) - Convert.ToDecimal(txtSumDAmt.Text.Trim())).ToString();
            }
            else if (Convert.ToInt32(txtSumCAmt.Text) != 0)
            {
                txtDAdjAmount.Text = (Convert.ToDecimal(txtSumDAmt.Text.Trim()) - Convert.ToDecimal(txtSumCAmt.Text.Trim())).ToString();
            }
            else
            {
                txtCAdjAmount.Text = "0.00";
            }
            txtDAdjAmount.Text = Convert.ToDecimal(txtDAdjAmount.Text.Trim()).ToString();
            txtCAdjAmount.Text = Convert.ToDecimal(txtCAdjAmount.Text.Trim()).ToString();
        }
        public string findEntityID_Backup(string entity_Name, string fi)
        {
            string entityID = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDataReader drEntityID = objSettManEntryProc.Oracle_findEntityID(entity_Name);
                if (drEntityID.Read())
                {
                    entityID = drEntityID["ENTITY_ID"].ToString();
                }
                else
                {
                    entityID = "";
                }
                drEntityID.Dispose();
                return entityID;
            }
            else
            {
                SqlDataReader drEntityID = objSettManEntryProc.findEntityID(entity_Name);
                if (drEntityID.Read())
                {
                    entityID = drEntityID["ENTITY_ID"].ToString();
                }
                else
                {
                    entityID = "";
                }
                drEntityID.Dispose();
                return entityID;
            }
        }
        public string findEntityID(string entity_Name)
        {
            string entityID = string.Empty;
            if (HttpContext.Current.Session["General_DB"].ToString() == "1")
            {
                OracleDataReader drEntityID = objSettManEntryProc.Oracle_findEntityID(entity_Name);
                if (drEntityID.Read())
                {
                    entityID = drEntityID["ENTITY_ID"].ToString();
                }
                else
                {
                    entityID = "";
                }
                drEntityID.Dispose();
                return entityID;
            }
            else
            {
                SqlDataReader drEntityID = objSettManEntryProc.findEntityID(entity_Name);
                if (drEntityID.Read())
                {
                    entityID = drEntityID["ENTITY_ID"].ToString();
                }
                else
                {
                    entityID = "";
                }
                drEntityID.Dispose();
                return entityID;
            }
        }

        public bool Find()
        {
            string sqlQry = "", desc = "", resultVal = "";
            string[] splitResultVal;

            if (enn_name.Trim() == "VISA")
            {
                fldVISA.Disabled = false;

                if (Convert.ToBoolean(Session["option_Value"].ToString()) == false)
                {
                    rblTransactionType.Items[0].Selected = true;
                    rblTransactionType.Items[1].Selected = false;
                }
                else if (Convert.ToBoolean(Session["option_Value"].ToString()) == true)
                {
                    rblTransactionType.Items[0].Selected = false;
                    rblTransactionType.Items[1].Selected = true;
                }
            }
            else
            {
                fldVISA.Disabled = false;
                rblTransactionType.Items[0].Selected = false;
                rblTransactionType.Items[1].Selected = false;

                clearAll();
                if (enn_name.Trim() == "CASH TREE")
                {
                    btnPrevious.Enabled = true;
                    btnNext.Enabled = true;
                    btnAddCTCBBatch.Enabled = true;
                    txtCTCBBatchNo.Enabled = true;
                }
                else
                {
                    btnPrevious.Enabled = false;
                    btnNext.Enabled = false;
                    btnAddCTCBBatch.Enabled = false;
                    txtCTCBBatchNo.Enabled = false;
                }
            }

            lblstatus.Text = "";
            //if (enn_name.Trim() != "VISA")
            //{
            //   txtTotalFinalAmount.Text = "";
            //}

            //getFeeServiceTax("D");

            if (enn_name.Trim() == "VISA")
            {
                if (rblTransactionType.Items[0].Selected == true)
                {
                    sqlQry = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND TYPE ='1'";
                    //sqlQry = objSettManEntryProc.Find_VISA(finn_id.Trim(), enn_id.Trim(), sett_dt.Trim());
                }
                else if (rblTransactionType.Items[1].Selected == true)
                {
                    sqlQry = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND TYPE ='2'";
                    //sqlQry = objSettManEntryProc.Find_VISA1(finn_id.Trim(), enn_id.Trim(), sett_dt.Trim());
                }
            }
            else
            {
                sqlQry = "SELECT * FROM RECON_MANUAL_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "'";
                //sqlQry = objSettManEntryProc.Find_VISA2(finn_id.Trim(), enn_id.Trim(), sett_dt.Trim());
            }
            //order by BATCH_NO desc
            resultVal = "";
            resultVal = ExecSqlFindCTCBBatchNo(sqlQry);
            if (resultVal != "")
            {
                //Acquirer BI Approved Fee
                desc = "";
                desc = " AND DESCRIPTION ='" + lblABAF.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');

                    txtTAcqBIAF.Text = splitResultVal[0].ToString().Trim();
                    txtDAcqBIAF.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCAcqBIAF.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTAcqBIAF.Text = "0";
                    txtDAcqBIAF.Text = "0.00";
                    txtCAcqBIAF.Text = "0.00";
                }

                //Acquirer BI Approved Fee - Service Tax
                desc = "";
                desc = " AND DESCRIPTION ='" + lblABAFST.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');

                    txtTAcqBIAFS.Text = splitResultVal[0].ToString().Trim();
                    txtDAcqBIAFS.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCAcqBIAFS.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTAcqBIAFS.Text = "0";
                    txtDAcqBIAFS.Text = "0.00";
                    txtCAcqBIAFS.Text = "0.00";
                }

                //Acquirer BI Declined
                desc = "";
                desc = " AND DESCRIPTION ='" + lblABD.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTAcqBIDeclined.Text = splitResultVal[0].ToString().Trim();
                    txtDAcqBIDeclined.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCAcqBIDeclined.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTAcqBIDeclined.Text = "0";
                    txtDAcqBIDeclined.Text = "0.00";
                    txtCAcqBIDeclined.Text = "0.00";
                }

                //Acquirer WDL Approved Fee
                desc = "";
                desc = " AND DESCRIPTION ='" + lblAWAF.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTAcqWDLAF.Text = splitResultVal[0].ToString().Trim();
                    txtDAcqWDLAF.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCAcqWDLAF.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTAcqWDLAF.Text = "0";
                    txtDAcqWDLAF.Text = "0.00";
                    txtCAcqWDLAF.Text = "0.00";
                }

                //Acquirer WDL Approved Fee - Service Tax
                desc = "";
                desc = " AND DESCRIPTION ='" + lblAWAFST.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTAcqWDLAFS.Text = splitResultVal[0].ToString().Trim();
                    txtDAcqWDLAFS.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCAcqWDLAFS.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTAcqWDLAFS.Text = "0";
                    txtDAcqWDLAFS.Text = "0.00";
                    txtCAcqWDLAFS.Text = "0.00";
                }

                //Acquirer WDL Declined
                desc = "";
                desc = " AND DESCRIPTION ='" + lblAWD.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTAcqWDLDeclined.Text = splitResultVal[0].ToString().Trim();
                    txtDAcqWDLDeclined.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCAcqWDLDeclined.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTAcqWDLDeclined.Text = "0";
                    txtDAcqWDLDeclined.Text = "0.00";
                    txtCAcqWDLDeclined.Text = "0.00";
                }

                //Acquirer WDL Transaction Amount
                desc = "";
                desc = " AND DESCRIPTION ='" + lblAWTA.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTAcqWDLAmt.Text = splitResultVal[0].ToString().Trim();
                    txtDAcqWDLAmt.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCAcqWDLAmt.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTAcqWDLAmt.Text = "0";
                    txtDAcqWDLAmt.Text = "0.00";
                    txtCAcqWDLAmt.Text = "0.00";
                }

                //Issuer BI Approved Fee
                desc = "";
                desc = " AND DESCRIPTION ='" + lblIBAF.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTIssBIAF.Text = splitResultVal[0].ToString().Trim();
                    txtDIssBIAF.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCIssBIAF.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTIssBIAF.Text = "0";
                    txtDIssBIAF.Text = "0.00";
                    txtCIssBIAF.Text = "0.00";
                }

                //Issuer BI Approved Fee - Service Tax
                desc = "";
                desc = " AND DESCRIPTION ='" + lblIBAFST.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTIssBIAFS.Text = splitResultVal[0].ToString().Trim();
                    txtDIssBIAFS.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCIssBIAFS.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTIssBIAFS.Text = "0";
                    txtDIssBIAFS.Text = "0.00";
                    txtCIssBIAFS.Text = "0.00";
                }

                //Issuer BI Approved Switching Fee
                desc = "";
                desc = " AND DESCRIPTION ='" + lblIBASF.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTIssBIASF.Text = splitResultVal[0].ToString().Trim();
                    txtDIssBIASF.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCIssBIASF.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTIssBIASF.Text = "0";
                    txtDIssBIASF.Text = "0.00";
                    txtCIssBIASF.Text = "0.00";
                }

                //Issuer BI Approved Switching Fee - Service Tax
                desc = "";
                desc = " AND DESCRIPTION ='" + lblIBASFST.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTIssBIASFS.Text = splitResultVal[0].ToString().Trim();
                    txtDIssBIASFS.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCIssBIASFS.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTIssBIASFS.Text = "0";
                    txtDIssBIASFS.Text = "0.00";
                    txtCIssBIASFS.Text = "0.00";
                }

                //Issuer BI Declined
                desc = "";
                desc = " AND DESCRIPTION ='" + lblIBD.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTIssBIDeclined.Text = splitResultVal[0].ToString().Trim();
                    txtDIssBIDeclined.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCIssBIDeclined.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTIssBIDeclined.Text = "0";
                    txtDIssBIDeclined.Text = "0.00";
                    txtCIssBIDeclined.Text = "0.00";
                }

                //Issuer BI Declined Switching Fee
                desc = "";
                desc = " AND DESCRIPTION ='" + lblIBDSF.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTIssBIDeclinedSF.Text = splitResultVal[0].ToString().Trim();
                    txtDIssBIDeclinedSF.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCIssBIDeclinedSF.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTIssBIDeclinedSF.Text = "0";
                    txtDIssBIDeclinedSF.Text = "0.00";
                    txtCIssBIDeclinedSF.Text = "0.00";
                }

                //Issuer WDL Approved Fee
                desc = "";
                desc = " AND DESCRIPTION ='" + lblIWAF.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTIssWDLAF.Text = splitResultVal[0].ToString().Trim();
                    txtDIssWDLAF.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCIssWDLAF.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTIssWDLAF.Text = "0";
                    txtDIssWDLAF.Text = "0.00";
                    txtCIssWDLAF.Text = "0.00";
                }


                //Issuer WDL Approved Fee - Service Tax
                desc = "";
                desc = " AND DESCRIPTION ='" + lblIWAFST.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTIssWDLAFS.Text = splitResultVal[0].ToString().Trim();
                    txtDIssWDLAFS.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCIssWDLAFS.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTIssWDLAFS.Text = "0";
                    txtDIssWDLAFS.Text = "0.00";
                    txtCIssWDLAFS.Text = "0.00";
                }

                //Issuer WDL Approved Switching Fee
                desc = "";
                desc = " AND DESCRIPTION ='" + lblIWASF.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTIssWDLAFSF.Text = splitResultVal[0].ToString().Trim();
                    txtDIssWDLAFSF.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCIssWDLAFSF.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTIssWDLAFSF.Text = "0";
                    txtDIssWDLAFSF.Text = "0.00";
                    txtCIssWDLAFSF.Text = "0.00";
                }

                //Issuer WDL Approved Switching Fee - Service Tax
                desc = "";
                desc = " AND DESCRIPTION ='" + lblIWASFST.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTIssWDLAFSFT.Text = splitResultVal[0].ToString().Trim();
                    txtDIssWDLAFSFT.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCIssWDLAFSFT.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTIssWDLAFSFT.Text = "0";
                    txtDIssWDLAFSFT.Text = "0.00";
                    txtCIssWDLAFSFT.Text = "0.00";
                }

                //Issuer WDL Declined
                desc = "";
                desc = " AND DESCRIPTION ='" + lblIWD.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTIssWDLDeclined.Text = splitResultVal[0].ToString().Trim();
                    txtDIssWDLDeclined.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCIssWDLDeclined.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTIssWDLDeclined.Text = "0";
                    txtDIssWDLDeclined.Text = "0.00";
                    txtCIssWDLDeclined.Text = "0.00";
                }

                //Issuer WDL Declined Switching Fee
                desc = "";
                desc = " AND DESCRIPTION ='" + lblIWDSF.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTIssWDLDeclinedSF.Text = splitResultVal[0].ToString().Trim();
                    txtDIssWDLDeclinedSF.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCIssWDLDeclinedSF.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTIssWDLDeclinedSF.Text = "0";
                    txtDIssWDLDeclinedSF.Text = "0.00";
                    txtCIssWDLDeclinedSF.Text = "0.00";
                }

                //Issuer WDL Transaction Amount
                desc = "";
                desc = " AND DESCRIPTION ='" + lblIWTA.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTIssWDLAmt.Text = splitResultVal[0].ToString().Trim();
                    txtDIssWDLAmt.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCIssWDLAmt.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTIssWDLAmt.Text = "0";
                    txtDIssWDLAmt.Text = "0.00";
                    txtCIssWDLAmt.Text = "0.00";
                }

                //Settlement Charges
                desc = "";
                desc = " AND DESCRIPTION ='" + lblSC.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtDSettlechrg.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCSettlechrg.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtDSettlechrg.Text = "0.00";
                    txtCSettlechrg.Text = "0.00";
                }

                //Net Adjusted Fee with Tax
                desc = "";
                desc = " AND DESCRIPTION ='" + lblNAFWT.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtDNAFWT.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCNAFWT.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtDNAFWT.Text = "0.00";
                    txtCNAFWT.Text = "0.00";
                }

                //Net Debit Adjustment Switching Fee with Tax
                desc = "";
                desc = " AND DESCRIPTION ='" + lblNDASFWT.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtDNetAdjFeeTax.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCNetAdjFeeTax.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtDNetAdjFeeTax.Text = "0.00";
                    txtCNetAdjFeeTax.Text = "0.00";
                }

                //Issuer/Acquirer Sub Totals
                desc = "";
                desc = " AND DESCRIPTION ='" + lblIAST.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtDSubTotal.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCSubTotal.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtDSubTotal.Text = "0.00";
                    txtCSubTotal.Text = "0.00";
                }

                //Chargeback On-Us
                desc = "";
                if (enn_name.Trim() == "CASH TREE")
                {
                    desc = " AND DESCRIPTION ='" + lblCHBKONUS.Text.Trim() + "' and BATCH_NO <> 0";
                }
                else
                {
                    desc = " AND DESCRIPTION ='" + lblCHBKONUS.Text.Trim() + "'";
                }
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    //added by saranya on 13-Nov-09 for CTCB Batch No Value            
                    txtTChrgbckOnUsAmount.Text = splitResultVal[0].ToString().Trim();
                    txtDChrgbckOnUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCChrgbckOnUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                    txtCTCBBatchNo.Text = splitResultVal[3].ToString().Trim();
                }
                else
                {
                    txtTChrgbckOnUsAmount.Text = "0";
                    txtDChrgbckOnUsAmount.Text = "0.00";
                    txtCChrgbckOnUsAmount.Text = "0.00";
                    txtCTCBBatchNo.Text = "0";
                }

                //Chargeback Off-Us
                desc = "";
                if (enn_name.Trim() == "CASH TREE")
                {
                    desc = " AND DESCRIPTION ='" + lblCHBKOFFUS.Text.Trim() + "' and BATCH_NO <> 0";
                }
                else
                {
                    desc = " AND DESCRIPTION ='" + lblCHBKOFFUS.Text.Trim() + "'";
                }
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTChrgbckOffUsAmount.Text = splitResultVal[0].ToString().Trim();
                    txtDChrgbckOffUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCChrgbckOffUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTChrgbckOffUsAmount.Text = "0";
                    txtDChrgbckOffUsAmount.Text = "0.00";
                    txtCChrgbckOffUsAmount.Text = "0.00";
                }

                //Debit Adjustment On-Us
                desc = "";
                if (enn_name.Trim() == "CASH TREE")
                {
                    desc = " AND DESCRIPTION ='" + lblDONUS.Text.Trim() + "' and BATCH_NO <> 0";
                }
                else
                {
                    desc = " AND DESCRIPTION ='" + lblDONUS.Text.Trim() + "'";
                }
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTDebitAdjOnUsAmount.Text = splitResultVal[0].ToString().Trim();
                    txtDDebitAdjOnUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCDebitAdjOnUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTDebitAdjOnUsAmount.Text = "0";
                    txtDDebitAdjOnUsAmount.Text = "0.00";
                    txtCDebitAdjOnUsAmount.Text = "0.00";
                }

                //Debit Adjustment Off-Us
                desc = "";
                if (enn_name.Trim() == "CASH TREE")
                {
                    desc = " AND DESCRIPTION ='" + lblDOFFUS.Text.Trim() + "' and BATCH_NO <> 0";
                }
                else
                {
                    desc = " AND DESCRIPTION ='" + lblDOFFUS.Text.Trim() + "'";
                }
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTDebitAdjOffUsAmount.Text = splitResultVal[0].ToString().Trim();
                    txtDDebitAdjOffUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCDebitAdjOffUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTDebitAdjOffUsAmount.Text = "0";
                    txtDDebitAdjOffUsAmount.Text = "0.00";
                    txtCDebitAdjOffUsAmount.Text = "0.00";
                }

                //Credit Adjustment On-Us
                desc = "";
                if (enn_name.Trim() == "CASH TREE")
                {
                    desc = " AND DESCRIPTION ='" + lblCONUS.Text.Trim() + "' and BATCH_NO <> 0";
                }
                else
                {
                    desc = " AND DESCRIPTION ='" + lblCONUS.Text.Trim() + "'";
                }
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTCreditAdjOnUsAmount.Text = splitResultVal[0].ToString().Trim();
                    txtDCreditAdjOnUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCCreditAdjOnUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTCreditAdjOnUsAmount.Text = "0";
                    txtDCreditAdjOnUsAmount.Text = "0.00";
                    txtCCreditAdjOnUsAmount.Text = "0.00";
                }

                //Credit Adjustment Off-Us
                desc = "";
                if (enn_name.Trim() == "CASH TREE")
                {
                    desc = " AND DESCRIPTION ='" + lblCOFFUS.Text.Trim() + "' and BATCH_NO <> 0";
                }
                else
                {
                    desc = " AND DESCRIPTION ='" + lblCOFFUS.Text.Trim() + "'";
                }
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTCreditAdjOffUsAmount.Text = splitResultVal[0].ToString().Trim();
                    txtDCreditAdjOffUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCCreditAdjOffUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTCreditAdjOffUsAmount.Text = "0";
                    txtDCreditAdjOffUsAmount.Text = "0.00";
                    txtCCreditAdjOffUsAmount.Text = "0.00";
                }

                //Representment Adjustment On-Us
                desc = "";
                if (enn_name.Trim() == "CASH TREE")
                {
                    desc = " AND DESCRIPTION ='" + lblRONUS.Text.Trim() + "' and BATCH_NO <> 0";
                }
                else
                {
                    desc = " AND DESCRIPTION ='" + lblRONUS.Text.Trim() + "'";
                }
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTReprstOnUsAmount.Text = splitResultVal[0].ToString().Trim();
                    txtDReprstOnUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCReprstOnUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTReprstOnUsAmount.Text = "0";
                    txtDReprstOnUsAmount.Text = "0.00";
                    txtCReprstOnUsAmount.Text = "0.00";
                }

                //Representment Adjustment Off-Us
                desc = "";
                if (enn_name.Trim() == "CASH TREE")
                {
                    desc = " AND DESCRIPTION ='" + lblROFFUS.Text.Trim() + "' and BATCH_NO <> 0";
                }
                else
                {
                    desc = " AND DESCRIPTION ='" + lblROFFUS.Text.Trim() + "'";
                }
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtTReprstOffUsAmount.Text = splitResultVal[0].ToString().Trim();
                    txtDReprstOffUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCReprstOffUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtTReprstOffUsAmount.Text = "0";
                    txtDReprstOffUsAmount.Text = "0.00";
                    txtCReprstOffUsAmount.Text = "0.00";
                }

                //Settlement Amount
                desc = "";
                desc = " AND DESCRIPTION ='" + lblSA.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtDSettleAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCSettleAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtDSettleAmount.Text = "0.00";
                    txtCSettleAmount.Text = "0.00";
                }

                //Net Adjusted Amount
                desc = "";
                desc = " AND DESCRIPTION ='" + lblNAA.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtSumDAmt.Text = txtdispDebit.Text.Trim();
                    txtSumCAmt.Text = txtdispCredit.Text.Trim();
                }
                else
                {
                    txtSumDAmt.Text = "0.00";
                    txtSumCAmt.Text = "0.00";
                }

                //Final Settlement Amount
                desc = "";
                desc = " AND DESCRIPTION ='" + lblFSA.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtDfinalSettleAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtCfinalSettleAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtDfinalSettleAmount.Text = "0.00";
                    txtCfinalSettleAmount.Text = "0.00";
                }

                if (enn_name.Trim() == "CASH TREE")
                {
                    getBatchDetail();
                    if (Convert.ToInt32(txtCTCBBatchNo.Text) != 0)
                    {
                        decimal SumDAmt = 0, SumCAmt = 0;
                        //DB.SqlConnectionOpen();
                        giveBatchNo(txtCTCBBatchNo.Text.Trim(), 0);
                        desc = "";
                        desc = " AND DESCRIPTION ='TOTAL ADJUSTMENT DEBIT AMOUNT'";
                        txtSumDAmt.Text = "0.00";

                        //DB.SqlCmd.CommandText = sqlQry + desc;
                        //SqlDataReader drTotalDebitAmt = DB.SqlCmd.ExecuteReader();
                        if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                        {
                            OracleDataReader drTotalDebitAmt = objSettManEntryProc.Oracle_Find_CASHTREE(sqlQry.Trim() + desc);
                            while (drTotalDebitAmt.Read())
                            {
                                SumDAmt = Convert.ToDecimal(txtSumDAmt.Text.Trim()) + Convert.ToDecimal(drTotalDebitAmt["Debit"].ToString().Trim());
                            }
                            txtSumDAmt.Text = SumDAmt.ToString();
                            txtSumDAmt.Text = Convert.ToDecimal(txtSumDAmt.Text.Trim()).ToString();
                            drTotalDebitAmt.Close();
                            drTotalDebitAmt.Dispose();
                            //DB.SqlCommmandDispose();
                        }
                        else
                        {
                            SqlDataReader drTotalDebitAmt = objSettManEntryProc.Find_CASHTREE(sqlQry.Trim() + desc);
                            while (drTotalDebitAmt.Read())
                            {
                                SumDAmt = Convert.ToDecimal(txtSumDAmt.Text.Trim()) + Convert.ToDecimal(drTotalDebitAmt["Debit"].ToString().Trim());
                            }
                            txtSumDAmt.Text = SumDAmt.ToString();
                            txtSumDAmt.Text = Convert.ToDecimal(txtSumDAmt.Text.Trim()).ToString();
                            drTotalDebitAmt.Close();
                            drTotalDebitAmt.Dispose();
                            //DB.SqlCommmandDispose();
                        }

                        desc = "";
                        desc = " AND DESCRIPTION ='TOTAL ADJUSTMENT CREDIT AMOUNT'";
                        txtSumCAmt.Text = "0.00";
                        //DB.SqlCmd.CommandText = sqlQry + desc;
                        //SqlDataReader drTotalCreditAmt = DB.SqlCmd.ExecuteReader();
                        if (HttpContext.Current.Session["General_DB"].ToString() == "1")
                        {
                            OracleDataReader drTotalCreditAmt = objSettManEntryProc.Oracle_Find_CASHTREE1(sqlQry.Trim() + desc);
                            while (drTotalCreditAmt.Read())
                            {
                                SumCAmt = Convert.ToDecimal(txtSumCAmt.Text.Trim()) + Convert.ToDecimal(drTotalCreditAmt["Credit"].ToString().Trim());
                            }
                            txtSumCAmt.Text = SumCAmt.ToString();
                            txtSumCAmt.Text = Convert.ToDecimal(txtSumCAmt.Text.Trim()).ToString();
                            drTotalCreditAmt.Close();
                            drTotalCreditAmt.Dispose();
                            //DB.SqlCommmandDispose();
                        }
                        else
                        {
                            SqlDataReader drTotalCreditAmt = objSettManEntryProc.Find_CASHTREE1(sqlQry.Trim() + desc);
                            while (drTotalCreditAmt.Read())
                            {
                                SumCAmt = Convert.ToDecimal(txtSumCAmt.Text.Trim()) + Convert.ToDecimal(drTotalCreditAmt["Credit"].ToString().Trim());
                            }
                            txtSumCAmt.Text = SumCAmt.ToString();
                            txtSumCAmt.Text = Convert.ToDecimal(txtSumCAmt.Text.Trim()).ToString();
                            drTotalCreditAmt.Close();
                            drTotalCreditAmt.Dispose();
                            //DB.SqlCommmandDispose();
                        }
                    }
                }
                if (enn_name.Trim() == "VISA")
                {
                    //Reimbursement Fees - Total Acquirer
                    desc = "";
                    desc = " AND DESCRIPTION = 'Reimbursement Fees - " + lblRAcq.Text.Trim() + "'";
                    resultVal = "";
                    resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                    if (resultVal != "")
                    {
                        splitResultVal = resultVal.Trim().Split(',');
                        txtVisaDReimburAcquirer.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                        txtVisaCReimburAcquirer.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                    }
                    else
                    {
                        txtVisaDReimburAcquirer.Text = "0.00";
                        txtVisaCReimburAcquirer.Text = "0.00";
                    }

                    //Reimbursement Fees - Total Issuer
                    desc = "";
                    desc = " AND DESCRIPTION = 'Reimbursement Fees - " + lblRIss.Text.Trim() + "'";
                    resultVal = "";
                    resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                    if (resultVal != "")
                    {
                        splitResultVal = resultVal.Trim().Split(',');
                        txtVisaDReimburIssuer.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                        txtVisaCReimburIssuer.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                    }
                    else
                    {
                        txtVisaDReimburIssuer.Text = "0.00";
                        txtVisaCReimburIssuer.Text = "0.00";
                    }

                    //Reimbursement Fees - Total Other
                    desc = "";
                    desc = " AND DESCRIPTION = 'Reimbursement Fees - " + lblROther.Text.Trim() + "'";
                    resultVal = "";
                    resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                    if (resultVal != "")
                    {
                        splitResultVal = resultVal.Trim().Split(',');
                        txtVisaDReimburOther.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                        txtVisaCReimburOther.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                    }
                    else
                    {
                        txtVisaDReimburOther.Text = "0.00";
                        txtVisaCReimburOther.Text = "0.00";
                    }

                    //Reimbursement Fees - Total Amount
                    desc = "";
                    desc = " AND DESCRIPTION = 'Reimbursement Fees - " + lblRTotal.Text.Trim() + "'";
                    resultVal = "";
                    resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                    if (resultVal != "")
                    {
                        splitResultVal = resultVal.Trim().Split(',');
                        txtTotDReimbAmt.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                        txtTotCReimbAmt.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                    }
                    else
                    {
                        txtTotDReimbAmt.Text = "0.00";
                        txtTotCReimbAmt.Text = "0.00";
                    }

                    //Visa Charges - Total Acquirer
                    desc = "";
                    desc = " AND DESCRIPTION = 'Visa Charges - " + lblVAcq.Text.Trim() + "'";
                    resultVal = "";
                    resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                    if (resultVal != "")
                    {
                        splitResultVal = resultVal.Trim().Split(',');
                        txtVisaDVChrgAcquirer.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                        txtVisaCVChrgAcquirer.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                    }
                    else
                    {
                        txtVisaDVChrgAcquirer.Text = "0.00";
                        txtVisaCVChrgAcquirer.Text = "0.00";
                    }

                    //Visa Charges - Total Issuer
                    desc = "";
                    desc = " AND DESCRIPTION = 'Visa Charges - " + lblVIss.Text.Trim() + "'";
                    resultVal = "";
                    resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                    if (resultVal != "")
                    {
                        splitResultVal = resultVal.Trim().Split(',');
                        txtVisaDVChrgIssuer.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                        txtVisaCVChrgIssuer.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                    }
                    else
                    {
                        txtVisaDVChrgIssuer.Text = "0.00";
                        txtVisaCVChrgIssuer.Text = "0.00";
                    }

                    //Visa Charges - Total Other
                    desc = "";
                    desc = " AND DESCRIPTION = 'Visa Charges - " + lblVOther.Text.Trim() + "'";
                    resultVal = "";
                    resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                    if (resultVal != "")
                    {
                        splitResultVal = resultVal.Trim().Split(',');
                        txtTotDVisaCharge.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                        txtTotCVisaCharge.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                    }
                    else
                    {
                        txtTotDVisaCharge.Text = "0.00";
                        txtTotCVisaCharge.Text = "0.00";
                    }

                    //Visa Charges - Total Amount
                    desc = "";
                    desc = " AND DESCRIPTION = 'Visa Charges - " + lblVTotal.Text.Trim() + "'";
                    resultVal = "";
                    resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                    if (resultVal != "")
                    {
                        splitResultVal = resultVal.Trim().Split(',');
                        txtVisaDVChrgOther.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                        txtVisaCVChrgOther.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                    }
                    else
                    {
                        txtVisaDVChrgOther.Text = "0.00";
                        txtVisaCVChrgOther.Text = "0.00";
                    }

                    //Interchange Value - Total Acquirer
                    desc = "";
                    desc = " AND DESCRIPTION = 'Interchange Value - " + lblInterAcq.Text.Trim() + "'";
                    resultVal = "";
                    resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                    if (resultVal != "")
                    {
                        splitResultVal = resultVal.Trim().Split(',');
                        txtVisaCntInterAcquirer.Text = splitResultVal[0].ToString().Trim();
                        txtVisaDInterAcquirer.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                        txtVisaCInterAcquirer.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                    }
                    else
                    {
                        txtVisaCntInterAcquirer.Text = "0";
                        txtVisaDInterAcquirer.Text = "0.00";
                        txtVisaCInterAcquirer.Text = "0.00";
                    }

                    //Interchange Value - Total Issuer
                    desc = "";
                    desc = " AND DESCRIPTION = 'Interchange Value - " + lblInterIss.Text.Trim() + "'";
                    resultVal = "";
                    resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                    if (resultVal != "")
                    {
                        splitResultVal = resultVal.Trim().Split(',');
                        txtVisaCntInterIssuer.Text = splitResultVal[0].ToString().Trim();
                        txtVisaDInterIssuer.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                        txtVisaCInterIssuer.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                    }
                    else
                    {
                        txtVisaCntInterIssuer.Text = "0";
                        txtVisaDInterIssuer.Text = "0.00";
                        txtVisaCInterIssuer.Text = "0.00";
                    }

                    //Interchange Value - Total Other
                    desc = "";
                    desc = " AND DESCRIPTION = 'Interchange Value - " + lblInterOther.Text.Trim() + "'";
                    resultVal = "";
                    resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                    if (resultVal != "")
                    {
                        splitResultVal = resultVal.Trim().Split(',');
                        txtVisaCntInterOther.Text = splitResultVal[0].ToString().Trim();
                        txtVisaDInterOther.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                        txtVisaCInterOther.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                    }
                    else
                    {
                        txtVisaCntInterOther.Text = "0";
                        txtVisaDInterOther.Text = "0.00";
                        txtVisaCInterOther.Text = "0.00";
                    }

                    //Interchange Value - Total Amount
                    desc = "";
                    desc = " AND DESCRIPTION = 'Interchange Value - " + lblInterTotal.Text.Trim() + "'";
                    resultVal = "";
                    resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                    if (resultVal != "")
                    {
                        splitResultVal = resultVal.Trim().Split(',');
                        txtVisaCntInterTotal.Text = splitResultVal[0].ToString().Trim();
                        txtTotDInterAmt.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                        txtTotCInterAmt.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                    }
                    else
                    {
                        txtVisaCntInterTotal.Text = "0";
                        txtTotDInterAmt.Text = "0.00";
                        txtTotCInterAmt.Text = "0.00";
                    }

                    if (rblTransactionType.Items[1].Selected == true)
                    {
                        //Mark up value
                        desc = "";
                        desc = " AND DESCRIPTION ='Visa Charges - " + lblVMarkup.Text.Trim() + "'";
                        resultVal = "";
                        resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                        if (resultVal != "")
                        {
                            splitResultVal = resultVal.Trim().Split(',');
                            txtVisaDMMarkup.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                            txtVisaCMMarkup.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                        }
                        else
                        {
                            txtVisaDMMarkup.Text = "0.00";
                            txtVisaCMMarkup.Text = "0.00";
                        }
                    }
                }

                DSubTotal();
                CSubTotal();
                dispTotDebitCreditAmt();
                DisputeCount();
                CntInterTotal();
                interchange_amt();
                REIMBURSMENT();
                VISACHARGE();
                dispDebitTxt();
                dispCreditTxt();
                DCSettleAmount();
                DCAdjAmount();
                DCfinalSettleAmount();

                Session["Fresh_enrty"] = false;
            }
            else
            {
                clearAll();
                if (txtTotalFinalAmount.Text.Trim() == "")
                {
                    disableFld();
                    Session["Fresh_enrty"] = true;
                }
                if (txtTotalFinalAmount.Text.Trim() != "")
                {
                    enableFld();
                    lblHead.Text = enn_name.Trim() + " - Daily Settlement Statement for " + Session["BankName"].ToString().Trim() + " as on " + sett_dt.Trim() + "   [ Final Settlement Amount - " + txtTotalFinalAmount.Text.Trim() + " ]";
                }
            }

            //AUTOMATIC RECONCILIATION INFORMATION
            if (enn_name.Trim() == "VISA")
            {
                if (rblTransactionType.Items[0].Selected == true)
                {
                    sqlQry = "SELECT * FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND TYPE ='1' AND BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "'";
                }
                else if (rblTransactionType.Items[1].Selected == true)
                {
                    sqlQry = "SELECT * FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND TYPE ='2' AND BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "'";
                }
            }
            else
            {
                sqlQry = "SELECT * FROM RECON_AUTO_SETTLESTMNT WHERE ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND convert(date,SETTLE_DATE,103) = convert(date,'" + sett_dt.Trim() + "',103) AND FIN_ID ='" + finn_id.Trim() + "' AND BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "'";
            }

            resultVal = "";
            resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
            if (resultVal != "")
            {
                //Total Acquirer Amount
                desc = "";
                desc = " AND DESCRIPTION ='" + lblAcqTotalAmount.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtRAcqCount.Text = splitResultVal[0].ToString().Trim();
                    txtRAcqDAmt.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtRAcqCAmt.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtRAcqCount.Text = "0";
                    txtRAcqDAmt.Text = "0.00";
                    txtRAcqCAmt.Text = "0.00";
                }

                //Total Issuer Amount
                desc = "";
                desc = " AND DESCRIPTION ='" + lblIssuerTotalAmount.Text.Trim() + "'";
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtRIssCount.Text = splitResultVal[0].ToString().Trim();
                    txtRIssDAmt.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtRIssCAmt.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtRIssCount.Text = "0";
                    txtRIssDAmt.Text = "0.00";
                    txtRIssCAmt.Text = "0.00";
                }

                //Chargeback Onus
                desc = "";
                if (enn_name.Trim() == "CASH TREE")
                {
                    desc = " AND DESCRIPTION ='" + lnkCHBKONUS.Text.Trim() + "' AND BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "'";
                }
                else
                {
                    desc = " AND DESCRIPTION ='" + lnkCHBKONUS.Text.Trim() + "'";
                }
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtChrgBckOnUs.Text = splitResultVal[0].ToString().Trim();
                    txtRDChrgbckOnUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtRCChrgbckOnUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtChrgBckOnUs.Text = "0";
                    txtRDChrgbckOnUsAmount.Text = "0.00";
                    txtRCChrgbckOnUsAmount.Text = "0.00";
                }

                //Chargeback Offus            
                desc = "";
                if (enn_name.Trim() == "CASH TREE")
                {
                    desc = " AND DESCRIPTION ='" + lnkCHBKOFFUS.Text.Trim() + "' AND BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "'";
                }
                else
                {
                    desc = " AND DESCRIPTION ='" + lnkCHBKOFFUS.Text.Trim() + "'";
                }
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtChrgBckOffUs.Text = splitResultVal[0].ToString().Trim();
                    txtRDChrgbckOffUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtRCChrgbckOffUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtChrgBckOffUs.Text = "0";
                    txtRDChrgbckOffUsAmount.Text = "0.00";
                    txtRCChrgbckOffUsAmount.Text = "0.00";
                }

                //Debit Adjustment Onus
                desc = "";
                if (enn_name.Trim() == "CASH TREE")
                {
                    desc = " AND DESCRIPTION ='" + lnkDONUS.Text.Trim() + "' AND BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "'";
                }
                else
                {
                    desc = " AND DESCRIPTION ='" + lnkDONUS.Text.Trim() + "'";
                }
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtDebitAdjOnUs.Text = splitResultVal[0].ToString().Trim();
                    txtRDDebitAdjOnUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtRCDebitAdjOnUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtDebitAdjOnUs.Text = "0";
                    txtRDDebitAdjOnUsAmount.Text = "0.00";
                    txtRCDebitAdjOnUsAmount.Text = "0.00";
                }

                //Debit Adjustment Offus
                desc = "";
                if (enn_name.Trim() == "CASH TREE")
                {
                    desc = " AND DESCRIPTION ='" + lnkDOFFUS.Text.Trim() + "' AND BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "'";
                }
                else
                {
                    desc = " AND DESCRIPTION ='" + lnkDOFFUS.Text.Trim() + "'";
                }
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtDebitAdjOffUs.Text = splitResultVal[0].ToString().Trim();
                    txtRDDebitAdjOffUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtRCDebitAdjOffUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtDebitAdjOffUs.Text = "0";
                    txtRDDebitAdjOffUsAmount.Text = "0.00";
                    txtRCDebitAdjOffUsAmount.Text = "0.00";
                }

                //Credit Adjustment Onus

                desc = "";
                if (enn_name.Trim() == "CASH TREE")
                {
                    desc = " AND DESCRIPTION ='" + lnkCONUS.Text.Trim() + "' AND BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "'";
                }
                else
                {
                    desc = " AND DESCRIPTION ='" + lnkCONUS.Text.Trim() + "'";
                }
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtCreditAdjOnUs.Text = splitResultVal[0].ToString().Trim();
                    txtRDCreditAdjOnUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtRCCreditAdjOnUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtCreditAdjOnUs.Text = "0";
                    txtRDCreditAdjOnUsAmount.Text = "0.00";
                    txtRCCreditAdjOnUsAmount.Text = "0.00";
                }

                //Credit Adjustment Offus
                desc = "";
                if (enn_name.Trim() == "CASH TREE")
                {
                    desc = " AND DESCRIPTION ='" + lnkCOFFUS.Text.Trim() + "' AND BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "'";
                }
                else
                {
                    desc = " AND DESCRIPTION ='" + lnkCOFFUS.Text.Trim() + "'";
                }
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtCreditAdjOffUs.Text = splitResultVal[0].ToString().Trim();
                    txtRDCreditAdjOffUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtRCCreditAdjOffUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtCreditAdjOffUs.Text = "0";
                    txtRDCreditAdjOffUsAmount.Text = "0.00";
                    txtRCCreditAdjOffUsAmount.Text = "0.00";
                }

                //Representment Onus
                desc = "";
                if (enn_name.Trim() == "CASH TREE")
                {
                    desc = " AND DESCRIPTION ='" + lnkRONUS.Text.Trim() + "' AND BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "'";
                }
                else
                {
                    desc = " AND DESCRIPTION ='" + lnkRONUS.Text.Trim() + "'";
                }
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtReprstAdjOnUs.Text = splitResultVal[0].ToString().Trim();
                    txtRDReprstOnUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtRCReprstOnUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }
                else
                {
                    txtReprstAdjOnUs.Text = "0";
                    txtRDReprstOnUsAmount.Text = "0.00";
                    txtRCReprstOnUsAmount.Text = "0.00";
                }

                //Representment Offus
                desc = "";
                if (enn_name.Trim() == "CASH TREE")
                {
                    desc = " AND DESCRIPTION ='" + lnkROFFUS.Text.Trim() + "' AND BATCH_NO = '" + txtCTCBBatchNo.Text.Trim() + "'";
                }
                else
                {
                    desc = " AND DESCRIPTION ='" + lnkROFFUS.Text.Trim() + "'";
                }
                resultVal = "";
                resultVal = ExecSqlFindCTCBBatchNo(sqlQry + desc);
                if (resultVal != "")
                {
                    splitResultVal = resultVal.Trim().Split(',');
                    txtReprstAdjOffUs.Text = splitResultVal[0].ToString().Trim();
                    txtRDReprstOffUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                    txtRCReprstOffUsAmount.Text = Convert.ToDecimal(splitResultVal[2]).ToString("#0.00").Trim();
                }

                decimal FSettleDispAmount = 0;
                if (Convert.ToDecimal(txtRAcqCAmt.Text.Trim()) < Convert.ToDecimal(txtRIssDAmt.Text.Trim()))
                {
                    FSettleDispAmount = Convert.ToDecimal(txtRIssDAmt.Text.Trim()) - Convert.ToDecimal(txtRAcqCAmt.Text.Trim());
                    lblFSettleDispAmount.Text = FSettleDispAmount.ToString().Trim();
                    lblFSettleDispAmount.Text = Convert.ToDecimal(lblFSettleDispAmount.Text.Trim()).ToString();
                    txtRFinalDAmt.Text = lblFSettleDispAmount.Text.Trim();
                    txtRFinalCAmt.Text = "0.00";
                    lblFSettleDispAmount.Text = "Final Settlement Amount - (Payable) :" + lblFSettleDispAmount.Text.Trim();
                }
                else
                {
                    FSettleDispAmount = Convert.ToDecimal(txtRAcqCAmt.Text.Trim()) - Convert.ToDecimal(txtRIssDAmt.Text.Trim());
                    lblFSettleDispAmount.Text = FSettleDispAmount.ToString().Trim();
                    lblFSettleDispAmount.Text = Convert.ToDecimal(lblFSettleDispAmount.Text.Trim()).ToString();
                    txtRFinalDAmt.Text = "0.00";
                    txtRFinalCAmt.Text = lblFSettleDispAmount.Text.Trim();
                    lblFSettleDispAmount.Text = "Final Settlement Amount - (Receivable) :" + lblFSettleDispAmount.Text.Trim();
                }

                //AmtDiff = 0;

                if ((Convert.ToDecimal(txtCAcqWDLAmt.Text.Trim()) != Convert.ToDecimal(txtRAcqCAmt.Text.Trim())) || (Convert.ToDecimal(txtTAcqWDLAmt.Text.Trim()) != Convert.ToDecimal(txtRAcqCount.Text.Trim())) || (Convert.ToDecimal(txtDIssWDLAmt.Text.Trim()) != Convert.ToDecimal(txtRIssDAmt.Text.Trim())) || (Convert.ToDecimal(txtTIssWDLAmt.Text.Trim()) != Convert.ToDecimal(txtRIssCount.Text.Trim())))
                {
                    lblstatus.ForeColor = Color.Red;
                    lblstatus.Text = "Mismatch Found...!";
                }
                else
                {
                    lblstatus.ForeColor = Color.Green;
                    lblstatus.Text = "Matched...!";
                }
            }
            else
            {
                ReconStmntClearAll();
            }
            Session["Fresh_enrty"] = false;
            return true;
        }
        private void fetchAutoReconDispute()
        {
            string sqlQry = "", QrySub = "", dispute_type = "", resultVal = "";
            string[] splitResultVal;

            sqlQry = "SELECT case when SUM(CLAIM_AMT) <> null then SUM(CLAIM_AMT) else 0 end as TOT_CLAIM_AMT,Count(Claim_Amt) as TOT_COUNT FROM RECON_DISPUTE WHERE NETWORK = '" + enn_name.Trim() + "' AND ENTITY_ID = '" + enn_id.Trim() + "' AND FIN_ID = '" + finn_id.Trim() + "' AND SETTLEMENT_DATE = convert(date,'" + sett_dt.Trim() + "',103)";
            if (enn_name.Trim() != "CASH TREE")
            {
                QrySub = "";
            }
            else if ((enn_name.Trim() == "VISA") && (rblTransactionType.Items[0].Selected == true))
            {
                QrySub = " AND (PROCESSOR_TYPE = '8' or PROCESSOR_TYPE is null )";
            }
            else if ((enn_name.Trim() == "VISA") && (rblTransactionType.Items[1].Selected == true))
            {
                QrySub = " AND PROCESSOR_TYPE = '0'";
            }
            else
            {
                QrySub = " AND DC_NO = '" + txtCTCBBatchNo.Text.Trim() + "'";
            }

            //Chargeback OnUs 
            dispute_type = "";
            dispute_type = " AND DISPUTE_TYPE = '1'";
            resultVal = Exec_Query_fetchAutoReconDispute(sqlQry, QrySub, dispute_type);
            if (resultVal.Contains(",") == true)
            {
                splitResultVal = resultVal.Split(',');

                txtChrgBckOnUs.Text = splitResultVal[0].ToString().Trim();
                txtRDChrgbckOnUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                txtRCChrgbckOnUsAmount.Text = "0.00";
            }
            else
            {
                txtChrgBckOnUs.Text = "0";
                txtRDChrgbckOnUsAmount.Text = "0.00";
                txtRCChrgbckOnUsAmount.Text = "0.00";
            }

            //Chargeback OffUs
            dispute_type = "";
            dispute_type = " AND DISPUTE_TYPE = '2'";
            resultVal = Exec_Query_fetchAutoReconDispute(sqlQry, QrySub, dispute_type);
            if (resultVal.Contains(",") == true)
            {
                splitResultVal = resultVal.Split(',');

                txtChrgBckOffUs.Text = splitResultVal[0].ToString().Trim();
                txtRCChrgbckOffUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                txtRDChrgbckOffUsAmount.Text = "0.00";
            }
            else
            {
                txtChrgBckOffUs.Text = "0";
                txtRCChrgbckOffUsAmount.Text = "0.00";
                txtRDChrgbckOffUsAmount.Text = "0.00";
            }

            //Credit Adjustment OnUs
            dispute_type = "";
            dispute_type = " AND DISPUTE_TYPE = '3'";
            dispute_type = dispute_type + " AND SUBSTR(CHN,1,6) IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + finn_id.Trim() + "' AND ENTITY_NAME = 'SWITCH')";
            resultVal = Exec_Query_fetchAutoReconDispute(sqlQry, QrySub, dispute_type);
            if (resultVal.Contains(",") == true)
            {
                splitResultVal = resultVal.Split(',');

                txtCreditAdjOnUs.Text = splitResultVal[0].ToString().Trim();
                txtRCCreditAdjOnUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                txtRDCreditAdjOnUsAmount.Text = "0.00";
            }
            else
            {
                txtCreditAdjOnUs.Text = "0";
                txtRCCreditAdjOnUsAmount.Text = "0.00";
                txtRDCreditAdjOnUsAmount.Text = "0.00";
            }

            //////////////////==============nEED TO TAKECARE===========////////////////
            //////if rsFetchGridRec.State = 1 Then rsFetchGridRec.Close
            //////if Trim(GblNetwork) = "VISA" And OptSettle1.Value = true Then
            //////    rsFetchGridRec.Open "SELECT SUM(AMOUNT_CLAIM) as TOT_CLAIM_AMT,Count(AMOUNT_CLAIM) as TOT_COUNT FROM recon_settle_statement_visa WHERE TXN_SETTLED_ON = convert(datetime,'" + Format(GblSettlement_Date, "dd-MMM-yy") + "',20) AND OTHER_PROCESSOR_ID IN (600,620,2500,2700) and (processor_type= '8' or processor_type is null ) AND SUBSTR(PAN,1,6) IN (SELECT BIN FROM RECON_BIN)";
            //////else if Trim(GblNetwork) = "VISA" And OptSettle2.Value = true Then
            //////    rsFetchGridRec.Open "SELECT SUM(AMOUNT_CLAIM) as TOT_CLAIM_AMT,Count(AMOUNT_CLAIM) as TOT_COUNT FROM recon_settle_statement_visa WHERE TXN_SETTLED_ON = convert(datetime,'" + Format(GblSettlement_Date, "dd-MMM-yy") + "',20) AND OTHER_PROCESSOR_ID IN (600,620,2500,2700) and processor_type = '0' AND SUBSTR(PAN,1,6) IN (SELECT BIN FROM RECON_BIN)";
            //////else if Trim(GblNetwork) <> "CASH TREE" Then
            //////    rsFetchGridRec.Open "SELECT SUM(CLAIM_AMT) as TOT_CLAIM_AMT,Count(Claim_Amt) as TOT_COUNT FROM RECON_DISPUTE WHERE DISPUTE_TYPE = '2' AND SETTLEMENT_DATE = convert(datetime,'" + Format(GblSettlement_Date, "dd-MMM-yy") + "',20) AND SUBSTR(CHN,1,6) IN (SELECT BIN FROM RECON_BIN) and NETWORK='" + Trim(GblNetwork) + "'";
            //////else
            //////    rsFetchGridRec.Open "SELECT SUM(CLAIM_AMT) as TOT_CLAIM_AMT,Count(Claim_Amt) as TOT_COUNT FROM RECON_DISPUTE WHERE DISPUTE_TYPE = '2' AND SETTLEMENT_DATE = convert(datetime,'" + Format(GblSettlement_Date, "dd-MMM-yy") + "',20) AND DC_NO = '" + txtCTCBBatchNo.Text.Trim() + "' AND SUBSTR(CHN,1,6) IN (SELECT BIN FROM RECON_BIN) and NETWORK='" + Trim(GblNetwork) + "'";
            //////
            //////if rsFetchGridRec.EOF = false Then
            //////    txtCreditAdjOnUs.Text = Iif(rsFetchGridRec.Fields("TOT_COUNT") <> "", rsFetchGridRec.Fields("TOT_COUNT"), "0")
            //////    txtRCCreditAdjOnUsAmount.Text = Iif(rsFetchGridRec.Fields("TOT_CLAIM_AMT") <> "", rsFetchGridRec.Fields("TOT_CLAIM_AMT"), "0.00")
            //////
            //////txtRCCreditAdjOnUsAmount.Text = Format(txtRCCreditAdjOnUsAmount.Text, "0.00")
            //////txtRDCreditAdjOnUsAmount.Text = "0.00"

            //Credit Adjustment OffUs
            dispute_type = "";
            dispute_type = " AND DISPUTE_TYPE = '3'";
            dispute_type = dispute_type + " AND SUBSTR(CHN,1,6) NOT IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + finn_id.Trim() + "' AND ENTITY_NAME = 'SWITCH')";
            resultVal = Exec_Query_fetchAutoReconDispute(sqlQry, QrySub, dispute_type);
            if (resultVal.Contains(",") == true)
            {
                splitResultVal = resultVal.Split(',');

                txtCreditAdjOffUs.Text = splitResultVal[0].ToString().Trim();
                txtRDCreditAdjOffUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                txtRCCreditAdjOffUsAmount.Text = "0.00";
            }
            else
            {
                txtCreditAdjOffUs.Text = "0";
                txtRDCreditAdjOffUsAmount.Text = "0.00";
                txtRCCreditAdjOffUsAmount.Text = "0.00";
            }

            //Debit Adjustment OnUs
            dispute_type = "";
            dispute_type = " AND DISPUTE_TYPE = '4'";
            dispute_type = dispute_type + " AND SUBSTR(CHN,1,6) IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + finn_id.Trim() + "' AND ENTITY_NAME = 'SWITCH')";
            resultVal = Exec_Query_fetchAutoReconDispute(sqlQry, QrySub, dispute_type);
            if (resultVal.Contains(",") == true)
            {
                splitResultVal = resultVal.Split(',');

                txtDebitAdjOnUs.Text = splitResultVal[0].ToString().Trim();
                txtRDDebitAdjOnUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                txtRCDebitAdjOnUsAmount.Text = "0.00";
            }
            else
            {
                txtDebitAdjOnUs.Text = "0";
                txtRDDebitAdjOnUsAmount.Text = "0.00";
                txtRCDebitAdjOnUsAmount.Text = "0.00";
            }

            //Debit Adjustment OffUs
            dispute_type = "";
            dispute_type = " AND DISPUTE_TYPE = '4'";
            dispute_type = dispute_type + " AND SUBSTR(CHN,1,6) NOT IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + finn_id.Trim() + "' AND ENTITY_NAME = 'SWITCH')";
            resultVal = Exec_Query_fetchAutoReconDispute(sqlQry, QrySub, dispute_type);
            if (resultVal.Contains(",") == true)
            {
                splitResultVal = resultVal.Split(',');

                txtDebitAdjOffUs.Text = splitResultVal[0].ToString().Trim();
                txtRCDebitAdjOffUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                txtRDDebitAdjOffUsAmount.Text = "0.00";
            }
            else
            {
                txtDebitAdjOffUs.Text = "0";
                txtRCDebitAdjOffUsAmount.Text = "0.00";
                txtRDDebitAdjOffUsAmount.Text = "0.00";
            }

            //Representment OnUs
            dispute_type = "";
            dispute_type = " AND DISPUTE_TYPE = '5'";
            dispute_type = dispute_type + " AND SUBSTR(CHN,1,6) IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + finn_id.Trim() + "' AND ENTITY_NAME = 'SWITCH')";
            resultVal = Exec_Query_fetchAutoReconDispute(sqlQry, QrySub, dispute_type);
            if (resultVal.Contains(",") == true)
            {
                splitResultVal = resultVal.Split(',');

                txtReprstAdjOnUs.Text = splitResultVal[0].ToString().Trim();
                txtRDReprstOnUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                txtRCReprstOnUsAmount.Text = "0.00";
            }
            else
            {
                txtReprstAdjOnUs.Text = "0";
                txtRDReprstOnUsAmount.Text = "0.00";
                txtRCReprstOnUsAmount.Text = "0.00";
            }

            //Representment Offus
            dispute_type = "";
            dispute_type = " AND DISPUTE_TYPE = '5'";
            dispute_type = dispute_type + " AND SUBSTR(CHN,1,6) NOT IN (SELECT FINTYPE_ID FROM RECON_FIN_ENTITY_DETAILS WHERE FIN_ID = '" + finn_id.Trim() + "' AND ENTITY_NAME = 'SWITCH')";
            resultVal = Exec_Query_fetchAutoReconDispute(sqlQry, QrySub, dispute_type);

            if (resultVal.Contains(",") == true)
            {
                splitResultVal = resultVal.Split(',');

                txtReprstAdjOffUs.Text = splitResultVal[0].ToString().Trim();
                txtRCReprstOffUsAmount.Text = Convert.ToDecimal(splitResultVal[1]).ToString("#0.00").Trim();
                txtRDReprstOffUsAmount.Text = "0.00";
            }
            else
            {
                txtReprstAdjOffUs.Text = "0";
                txtRCReprstOffUsAmount.Text = "0.00";
                txtRDReprstOffUsAmount.Text = "0.00";
            }
        }

    }
}