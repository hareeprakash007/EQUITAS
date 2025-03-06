using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Drawing;

namespace StarRECON
{
    public partial class ATMTicketDetails : System.Web.UI.Page
    {
        BL_Config_ATMTicketdetails objATMTicketdetails = new BL_Config_ATMTicketdetails();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
               objATMTicketdetails.GridPopulation(SettlementGrid);
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {

            if (!objATMTicketdetails.checkSettlementdetails(HttpContext.Current.Session["FinID"].ToString(), txttxnFromSettleDate.Text, txttxnToSettleDate.Text, ddlSelectNetworkType.SelectedItem.Text,txtnetsettledate.Text))
            {
                //NWK_EXPENSE,NWK_INCOME,DR_DC_SUSP,CR_DC_SUSP,DR_ADREF_BRAN_REC,CR_ADREF_BRAN_REC,DR_ADREF_NWK_REC,CR_ADREF_NWK_REC,DR_COURT_REC,CR_COURT_REC,DR_ADREF_BRAN_PAY,CR_ADREF_BRAN_PAY,DR_ADREF_NWK_PAY,CR_ADREF_NWK_PAY,DR_NBE,CR_NBE,DR_ETH_ACC_ISS,CR_ETH_ACC_ISS,DR_ETH_PAY_ACQ,CR_ETH_PAY_ACQ,DR_ETH_PAY_ISS,CR_ETH_PAY_ISS	
                 // txtnetexpense.Text,txtnetincome.Text,txtdrdcsuspense.Text,txtcrdcsuspense.Text,txtdradjrecbranrec.Text,,txtcradjrecbranrec.Text, txtdradjrefnetrec.Text,txtcradjrefnetrec.Text,txtdrcourt.Text,txtcrcourt.Text,txtdradjrecbranpay.Text,txtcradjrecbranpay.Text,txtdradjrecnetpay.Text,txtcradjrecnetpay.Text,txtdrNBE.Text,txtcrNBE.Text,txtdrethacciss.Text,txtcrethacciss.text,txtdrethpayacq.Text,txtcrethpayacq.Text,txtdrethpayiss.Text,txtcrethpayiss.Text
                objATMTicketdetails.ManipulateSettlementdetails(HttpContext.Current.Session["FinID"].ToString(), txtnetsettledate.Text, txttxnFromSettleDate.Text, txttxnToSettleDate.Text, txtexchangerate.Text, ddlSelectNetworkType.SelectedItem.Text,  txtDR_Acct_Receiv.Text, txtCR_Acct_Receiv.Text, txtDR_Acct_Payable.Text, txtCR_Acct_Payable.Text, txtCharge_Amount.Text, txtMiscellaneous_Charge.Text, txtReimb_Fee.Text, txtMisce_Income.Text, txtsellingexchangerate.Text, txtrejetcedcount.Text,ddldevicetype.SelectedItem.Text,txtDCorres_Acct.Text,txtCCorres_Acct.Text,txtDPrepaid_Account.Text,txtCPrepaid_Account.Text,txtDRAcq_Settle_Acc.Text,txtCRAcq_Settle_Acc.Text,txtDIss_Settle_Acc.Text,txtCIss_Settle_Acc.Text,txtDmarket.Text,txtCmarket.Text,txtDadjust.Text,txtCadjust.Text,txtnetexpense.Text,txtnetincome.Text,txtdrdcsuspense.Text,txtcrdcsuspense.Text,txtdradjrecbranrec.Text,txtcradjrecbranrec.Text, txtdradjrefnetrec.Text,txtcradjrefnetrec.Text,txtdrcourt.Text,txtcrcourt.Text,txtdradjrecbranpay.Text,txtcradjrecbranpay.Text,txtdradjrecnetpay.Text,txtcradjrecnetpay.Text,txtdrNBE.Text,txtcrNBE.Text,txtdrethacciss.Text,txtcrethacciss.Text,txtdrethpayacq.Text,txtcrethpayacq.Text,txtdrethpayiss.Text,txtcrethpayiss.Text);
                lblSettlementVal.Text = "Settlement Details saved sucessfully";
                objATMTicketdetails.GridPopulation(SettlementGrid);
                clear();
            }
            else
            {
                lblSettlementVal.Text = "Settlement Details already exisits";
            }

        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clear();
        }
        public void clear()
        {
            txtnetsettledate.Text="0";
            txttxnFromSettleDate.Text="0";
            txttxnToSettleDate.Text="0";
            txtexchangerate.Text="0";
            ddlSelectNetworkType.SelectedItem.Text= "0";
            txtDR_Acct_Receiv.Text="0";
            txtCR_Acct_Receiv.Text="0";
            txtDR_Acct_Payable.Text="0";
            txtCR_Acct_Payable.Text="0";
            txtCharge_Amount.Text="0";
            txtMiscellaneous_Charge.Text="0";
            txtReimb_Fee.Text="0";
            txtMisce_Income.Text="0";
            txtsellingexchangerate.Text="0";
            txtrejetcedcount.Text="0";
            ddldevicetype.SelectedItem.Text= "0";
            txtDCorres_Acct.Text="0";
            txtCCorres_Acct.Text="0";
            txtDPrepaid_Account.Text="0";
            txtCPrepaid_Account.Text="0";
            txtDRAcq_Settle_Acc.Text="0";
            txtCRAcq_Settle_Acc.Text="0";
            txtDIss_Settle_Acc.Text="0";
            txtCIss_Settle_Acc.Text="0";
            txtDmarket.Text="0";
            txtCmarket.Text="0";
            txtDadjust.Text="0";
            txtCadjust.Text = "0";
            txtnetexpense.Text = "0";
            txtnetincome.Text = "0";
            txtdrdcsuspense.Text = "0";
            txtcrdcsuspense.Text = "0";
            txtdradjrecbranrec.Text = "0";
            txtcradjrecbranrec.Text = "0";
            txtdradjrefnetrec.Text = "0";
            txtcradjrefnetrec.Text = "0";
            txtdrcourt.Text = "0";
            txtcrcourt.Text = "0";
            txtdradjrecbranpay.Text = "0";
            txtcradjrecbranpay.Text = "0";
            txtdradjrecnetpay.Text = "0";
            txtcradjrecnetpay.Text = "0";
            txtdrNBE.Text = "0";
            txtcrNBE.Text = "0";
            txtdrethacciss.Text = "0";
            txtcrethacciss.Text = "0";
            txtdrethpayacq.Text = "0";
            txtcrethpayacq.Text = "0";
            txtdrethpayiss.Text = "0";
            txtcrethpayiss.Text = "0";
            ddlSelectNetworkType.SelectedValue = "0";
        }
        protected void SettlementGrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                int ID = Convert.ToInt32(e.CommandArgument);
                Delete(ID);
                objATMTicketdetails.GridPopulation(SettlementGrid);               
            }
        }
        public void Delete(int RowID)
        {
            objATMTicketdetails.deleteSettlementdetails(HttpContext.Current.Session["FinID"].ToString(), RowID);
            objATMTicketdetails.GridPopulation(SettlementGrid);
            lblSettlementVal.Text = "";
            lblSettlementVal.Text = "Settlement Details Deleted sucessfully";
        }
    }
}