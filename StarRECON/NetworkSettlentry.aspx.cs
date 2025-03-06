using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Data.OracleClient;
using Microsoft.Reporting.WebForms;
using Recon_TaskOperations;
using System.Data;
using System.Text;
using System.IO;
using Recon_Common;
using ReconDAL;
using iTextSharp;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Threading.Tasks;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using StarRecon;
using System.Web.UI.WebControls;
using Recon_Configuration;

namespace StarRECON
{
    public partial class NetworkSettlentry : System.Web.UI.Page
    {
        Config_Networksettlentry settleentry = new Config_Networksettlentry();
        string PageName = "Nostro Txn Enquiry";
        string gridtotal;
        decimal settlement,gainloss,fee,ctotal,expense,cancelled;
        private DataTable dataTable;
        string SWITCH_1, NETWORK_1, HOST_1, SWITCH_2, NETWORK_2, HOST_2, SWITCH_3, NETWORK_3, HOST_3, SWITCH_4, NETWORK_4, HOST_4, SWITCH_5, NETWORK_5, HOST_5, SWITCH_6, NETWORK_6, HOST_6, SWITCH_7, NETWORK_7, HOST_7, SWITCH_8, NETWORK_8, HOST_8, SWITCH_9, NETWORK_9, HOST_9, SWITCH_10, NETWORK_10, HOST_10;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
               
            }
        }
        protected void btnfilter_Click(object sender, EventArgs e)
        {
            lblTerminalVal.Text = "";
            string Msg = string.Empty;
            settleentry.Bindnetworkamount(grvMatchedtxn, Session["FinId"].ToString(), txtFromDate.Text, txtToDate.Text, ddlnetworkname.SelectedItem.Text);
            grvMatchedtxn.Visible = true; ;
        }

         protected void btngainloss_Click(object sender, EventArgs e)
         {
             Calc();
             if (ddlnetworkname.SelectedItem.Text == "VISA")
             {
                 //"0.00"
              
                 settlement = Convert.ToDecimal(NETWORK_1.Replace(",", "")) + Convert.ToDecimal(NETWORK_2.Replace(",", "")) + Convert.ToDecimal(NETWORK_3.Replace(",", "")) + Convert.ToDecimal(NETWORK_4.Replace(",", "")) + Convert.ToDecimal(NETWORK_5.Replace(",", "")) + Convert.ToDecimal(NETWORK_6.Replace(",", "")) - Convert.ToDecimal(NETWORK_7.Replace(",", "")) - Convert.ToDecimal(NETWORK_8.Replace(",", "")) + Convert.ToDecimal(NETWORK_9.Replace(",", ""));
                 txtsettlement.Text = settlement.ToString("0.00");
                 gainloss= Convert.ToDecimal(txtatmgainloss.Text.Replace(",", "")) + Convert.ToDecimal(txtmgainloss.Text.Replace(",", "")) + Convert.ToDecimal(txtpugainloss.Text.Replace(",", "")) + Convert.ToDecimal(txtpegainloss.Text.Replace(",", "")) + Convert.ToDecimal(txtprgainloss.Text.Replace(",", "")) + Convert.ToDecimal(txtchgainloss.Text.Replace(",", "")) + Convert.ToDecimal(txtspgainloss.Text.Replace(",", "")) + Convert.ToDecimal(txtCancelledGl.Text.Replace(",", ""));
                 txtgainlostotal.Text = gainloss.ToString("0.00");
             }
             else if (ddlnetworkname.SelectedItem.Text == "MASTER")
             {
                 txtsettlement.Text = Convert.ToString(Convert.ToDecimal(NETWORK_1.Replace(",", "")) + Convert.ToDecimal(NETWORK_2.Replace(",", "")) * Convert.ToDecimal(txtexchangerate.Text.Replace(",", "")) + Convert.ToDecimal(NETWORK_3.Replace(",", "")) + Convert.ToDecimal(NETWORK_4.Replace(",", "")) + Convert.ToDecimal(NETWORK_5.Replace(",", "")) * Convert.ToDecimal(txtexchangerate.Text.Replace(",", "")) + Convert.ToDecimal(NETWORK_6.Replace(",", "")) - Convert.ToDecimal(NETWORK_7.Replace(",", "")) - Convert.ToDecimal(NETWORK_8.Replace(",", "")) + Convert.ToDecimal(NETWORK_9.Replace(",", "")));
                 txtgainlostotal.Text = Convert.ToString(Convert.ToDecimal(txtatmgainloss.Text.Replace(",", "")) + Convert.ToDecimal(txtmgainloss.Text.Replace(",", "")) + Convert.ToDecimal(txtpugainloss.Text.Replace(",", "")) + Convert.ToDecimal(txtpegainloss.Text.Replace(",", "")) + Convert.ToDecimal(txtprgainloss.Text.Replace(",", "")) + Convert.ToDecimal(txtchgainloss.Text.Replace(",", "")) + Convert.ToDecimal(txtspgainloss.Text.Replace(",", "")) + Convert.ToDecimal(txtCancelledGl.Text.Replace(",", "")));
             }
             txtGainLoss.Text = txtgainlostotal.Text;

         }

         protected void btnfeecharge_Click(object sender, EventArgs e)
         {
             if (ddlnetworkname.SelectedItem.Text == "VISA")
             {
                 txtfeechargetotal.Text = Convert.ToString(Convert.ToDecimal(txtcomm.Text.Replace(",", "")) + Convert.ToDecimal(txtinchargefee.Text.Replace(",", "")) - Convert.ToDecimal(txtentryfee.Text.Replace(",", "")) - Convert.ToDecimal(txtatmservcharge.Text.Replace(",", "")));
             }
             else if (ddlnetworkname.SelectedItem.Text == "MASTER")
             {
                 txtfeechargetotal.Text = Convert.ToString(Convert.ToDecimal(txtcomm.Text.Replace(",", "")) + Convert.ToDecimal(txtinchargefee.Text.Replace(",", "")) - Convert.ToDecimal(txtentryfee.Text.Replace(",", "")) - Convert.ToDecimal(txtatmservcharge.Text.Replace(",", "")));
             }
             txtIncomeExpenses.Text = Convert.ToString(Convert.ToDecimal(txtfeechargetotal.Text.Replace(",", "")) * Convert.ToDecimal(txtexchangerate.Text.Replace(",", "")));

             txtIncomeExpenses.Text = String.Format("{0:N2}", double.Parse(txtIncomeExpenses.Text));
             txtfeechargetotal.Text = String.Format("{0:N2}", double.Parse(txtfeechargetotal.Text));
         }

        protected void btnCtotal_Click(object sender, EventArgs e)
        {
            TxtCtotal.Text = Convert.ToString(Convert.ToDecimal("-"+txtChargeback.Text.Replace(",", "")) + Convert.ToDecimal(txtSPresentment.Text.Replace(",", "")));
            txtChargePrstmts.Text = TxtCtotal.Text;
            txtChargePrstmts.Text = String.Format("{0:N2}", double.Parse(txtChargePrstmts.Text));
        }

        protected void btncanceltotal_Click(object sender, EventArgs e)
        {
            txttotalcalcelled.Text = Convert.ToString(Convert.ToDecimal(txtCancelled.Text.Replace(",", "")) + Convert.ToDecimal(txtrvslcan.Text.Replace(",", "")));
            txtnetCancelled.Text = txttotalcalcelled.Text;
            txtnetCancelled.Text = String.Format("{0:N2}", double.Parse(txtnetCancelled.Text));
        }
        protected void btnExpense_Click(object sender, EventArgs e)
        {
            txttotalExpense.Text = Convert.ToString(Convert.ToDecimal(TXTExpense.Text.Replace(",", "")));
            txtnetExpense.Text = txttotalExpense.Text;
            txtnetExpense.Text = String.Format("{0:N2}", double.Parse(txtnetExpense.Text));
            txttotalExpense.Text = String.Format("{0:N2}", double.Parse(txttotalExpense.Text));
        }

        protected void btnnet_Click(object sender, EventArgs e)
        {
            if (ddlnetworkname.SelectedItem.Text == "VISA")
            {
                txttotalexpncharge.Text = Convert.ToString(Convert.ToDecimal(txtGainLoss.Text) + Convert.ToDecimal(txtIncomeExpenses.Text));
                txtNet.Text = Convert.ToString(Convert.ToDecimal(txtsettlement.Text) + Convert.ToDecimal(txtGainLoss.Text) + Convert.ToDecimal(txtIncomeExpenses.Text) + Convert.ToDecimal(txtChargePrstmts.Text) - Convert.ToDecimal(txtnetCancelled.Text) - Convert.ToDecimal(txtnetExpense.Text));
            }
            else if (ddlnetworkname.SelectedItem.Text == "MASTER")
            {
                txttotalexpncharge.Text = Convert.ToString(Convert.ToDecimal(txtGainLoss.Text) + Convert.ToDecimal(txtIncomeExpenses.Text));
                txtNet.Text = Convert.ToString(Convert.ToDecimal(txtsettlement.Text) + Convert.ToDecimal(txtGainLoss.Text) + Convert.ToDecimal(txtIncomeExpenses.Text) + Convert.ToDecimal(txtChargePrstmts.Text) + Convert.ToDecimal(txtnetCancelled.Text) + Convert.ToDecimal(txtnetExpense.Text));
            }
            else if (ddlnetworkname.SelectedItem.Text == "CUP")
            {
                txttotalexpncharge.Text = Convert.ToString(Convert.ToDecimal(txtGainLoss.Text) + Convert.ToDecimal(txtIncomeExpenses.Text));
                txtNet.Text = Convert.ToString(Convert.ToDecimal(txtsettlement.Text) + Convert.ToDecimal(txtGainLoss.Text) + Convert.ToDecimal(txtIncomeExpenses.Text) + Convert.ToDecimal(txtChargePrstmts.Text) + Convert.ToDecimal(txtnetCancelled.Text) + Convert.ToDecimal(txtnetExpense.Text));
            }
        }
        protected void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                Calc();
                settleentry.ManipulateSettlementdetails(HttpContext.Current.Session["FinID"].ToString(), txtatmgainloss.Text, txtmgainloss.Text, txtpugainloss.Text, txtpegainloss.Text, txtprgainloss.Text, txtchgainloss.Text, txtspgainloss.Text, txtgainlostotal.Text, txtcomm.Text, txtinchargefee.Text, txtentryfee.Text, txtatmservcharge.Text, txtfeechargetotal.Text, txtChargeback.Text, txtSPresentment.Text, TxtCtotal.Text, txtsettlement.Text, txtGainLoss.Text, txtIncomeExpenses.Text, txtChargePrstmts.Text, txtNet.Text, txtFromDate.Text, txtToDate.Text, ddlnetworkname.SelectedItem.Text, txtCancelledGl.Text, txtCancelled.Text, txtrvslcan.Text, txttotalcalcelled.Text, TXTExpense.Text, txttotalExpense.Text, txtnetCancelled.Text, txtnetExpense.Text, txtexchangerate.Text, SWITCH_1, NETWORK_1, HOST_1, SWITCH_2, NETWORK_2, HOST_2, SWITCH_3, NETWORK_3, HOST_3, SWITCH_4, NETWORK_4, HOST_4, SWITCH_5, NETWORK_5, HOST_5, SWITCH_6, NETWORK_6, HOST_6, SWITCH_7, NETWORK_7, HOST_7, SWITCH_8, NETWORK_8, HOST_8, SWITCH_9, NETWORK_9, HOST_9, SWITCH_10, NETWORK_10, HOST_10, txttotalexpncharge.Text);
                lblTerminalVal.Text = "Network Settlement Details saved sucessfully";
                clear();
            }
            catch (Exception ex)
            {
                lblTerminalVal.Text = ex.ToString() ;
            }
        }

        public void clear()
        {
            txtgainlostotal.Text = "";
            txtatmgainloss.Text = "";
            txtmgainloss.Text = "";
            txtpugainloss.Text = "";
            txtpegainloss.Text = "";
            txtprgainloss.Text = "";
            txtchgainloss.Text = "";
            txtspgainloss.Text = "";
            txtfeechargetotal.Text = "";
            txtcomm.Text = "";
            txtinchargefee.Text = "";
            txtentryfee.Text = "";
            txtatmservcharge.Text = "";
            
            TxtCtotal.Text = "";
            txtChargeback.Text = "";
            txtSPresentment.Text = "";
            txtNet.Text = "";
            txtsettlement.Text = "";
            txtGainLoss.Text = "";
            txtIncomeExpenses.Text = "";
            txtChargePrstmts.Text = "";
            ddlnetworkname.SelectedValue = "0";
            grvMatchedtxn.Visible = false;
            txtFromDate.Text = "";
            txtToDate.Text = "";
        }


        public void Calc()
        {
            foreach (GridViewRow gvr in grvMatchedtxn.Rows)
            {
                Label SNO = (Label)gvr.Cells[0].FindControl("SNO");
                string SNOO = SNO.Text;
                if (SNOO == "1")
                {
                    TextBox SWITCH_11 = (TextBox)gvr.Cells[2].FindControl("SWITCH");
                    TextBox NETWORK_11 = (TextBox)gvr.Cells[3].FindControl("NETWORK");
                    TextBox HOST_11 = (TextBox)gvr.Cells[4].FindControl("HOST");
                    SWITCH_1 = SWITCH_11.Text;
                    NETWORK_1 = NETWORK_11.Text;
                    HOST_1 = HOST_11.Text;
                }
                if (SNOO == "2")
                {
                    TextBox SWITCH_22 = (TextBox)gvr.Cells[2].FindControl("SWITCH");
                    TextBox NETWORK_22 = (TextBox)gvr.Cells[3].FindControl("NETWORK");
                    TextBox HOST_22 = (TextBox)gvr.Cells[4].FindControl("HOST");
                    SWITCH_2 = SWITCH_22.Text;
                    NETWORK_2 = NETWORK_22.Text;
                    HOST_2 = HOST_22.Text;
                }
                if (SNOO == "3")
                {
                    TextBox SWITCH_33 = (TextBox)gvr.Cells[2].FindControl("SWITCH");
                    TextBox NETWORK_33 = (TextBox)gvr.Cells[3].FindControl("NETWORK");
                    TextBox HOST_33 = (TextBox)gvr.Cells[4].FindControl("HOST");
                    SWITCH_3 = SWITCH_33.Text;
                    NETWORK_3 = NETWORK_33.Text;
                    HOST_3 = HOST_33.Text;
                }
                if (SNOO == "4")
                {
                    TextBox SWITCH_44 = (TextBox)gvr.Cells[2].FindControl("SWITCH");
                    TextBox NETWORK_44 = (TextBox)gvr.Cells[3].FindControl("NETWORK");
                    TextBox HOST_44 = (TextBox)gvr.Cells[4].FindControl("HOST");
                    SWITCH_4 = SWITCH_44.Text;
                    NETWORK_4 = NETWORK_44.Text;
                    HOST_4 = HOST_44.Text;
                }
                if (SNOO == "5")
                {
                    TextBox SWITCH_55 = (TextBox)gvr.Cells[2].FindControl("SWITCH");
                    TextBox NETWORK_55 = (TextBox)gvr.Cells[3].FindControl("NETWORK");
                    TextBox HOST_55 = (TextBox)gvr.Cells[4].FindControl("HOST");
                    SWITCH_5 = SWITCH_55.Text;
                    NETWORK_5 = NETWORK_55.Text;
                    HOST_5 = HOST_55.Text;
                }
                if (SNOO == "6")
                {
                    TextBox SWITCH_66 = (TextBox)gvr.Cells[2].FindControl("SWITCH");
                    TextBox NETWORK_66 = (TextBox)gvr.Cells[3].FindControl("NETWORK");
                    TextBox HOST_66 = (TextBox)gvr.Cells[4].FindControl("HOST");
                    SWITCH_6 = SWITCH_66.Text;
                    NETWORK_6 = NETWORK_66.Text;
                    HOST_6 = HOST_66.Text;
                }
                if (SNOO == "7")
                {
                    TextBox SWITCH_77 = (TextBox)gvr.Cells[2].FindControl("SWITCH");
                    TextBox NETWORK_77 = (TextBox)gvr.Cells[3].FindControl("NETWORK");
                    TextBox HOST_77 = (TextBox)gvr.Cells[4].FindControl("HOST");
                    SWITCH_7 = SWITCH_77.Text;
                    NETWORK_7 = NETWORK_77.Text;
                    HOST_7 = HOST_77.Text;
                }
                if (SNOO == "8")
                {
                    TextBox SWITCH_88 = (TextBox)gvr.Cells[2].FindControl("SWITCH");
                    TextBox NETWORK_88 = (TextBox)gvr.Cells[3].FindControl("NETWORK");
                    TextBox HOST_88 = (TextBox)gvr.Cells[4].FindControl("HOST");
                    SWITCH_8 = SWITCH_88.Text;
                    NETWORK_8 = NETWORK_88.Text;
                    HOST_8 = HOST_88.Text;
                }
                if (SNOO == "9")
                {
                    TextBox SWITCH_99 = (TextBox)gvr.Cells[2].FindControl("SWITCH");
                    TextBox NETWORK_99 = (TextBox)gvr.Cells[3].FindControl("NETWORK");
                    TextBox HOST_99 = (TextBox)gvr.Cells[4].FindControl("HOST");
                    SWITCH_9 = SWITCH_99.Text;
                    NETWORK_9 = NETWORK_99.Text;
                    HOST_9 = HOST_99.Text;
                }
                if (SNOO == "10")
                {
                    TextBox SWITCH_100 = (TextBox)gvr.Cells[2].FindControl("SWITCH");
                    TextBox NETWORK_100 = (TextBox)gvr.Cells[3].FindControl("NETWORK");
                    TextBox HOST_100 = (TextBox)gvr.Cells[4].FindControl("HOST");
                    SWITCH_10 = SWITCH_100.Text;
                    NETWORK_10 = NETWORK_100.Text;
                    HOST_10 = HOST_100.Text;
                }               
            }            
        }
        //NETWORK_SELLEDETAILS

        
            
            
            
    }
}