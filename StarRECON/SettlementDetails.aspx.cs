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
    public partial class SettlementDetails : System.Web.UI.Page
    {
        BL_Config_Settlementdetails objSettlementdetails = new BL_Config_Settlementdetails();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                objSettlementdetails.GridPopulation(SettlementGrid);
            }
        }
        protected void Btnexchange_Click(object sender, EventArgs e)
        {
            decimal exchangerate;
            exchangerate = Convert.ToDecimal(txtsettleacetb.Text) / Convert.ToDecimal(txtsettleacusd.Text);
            txtexchangerate.Text = Convert.ToString(Math.Round(exchangerate, 8));
            txtnetsettlementetb.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtnetsettlemusd.Text) * Convert.ToDecimal(txtexchangerate.Text), 2));    
        }
        protected void btnconvertetb_Click(object sender, EventArgs e)
        {
            Txtcommposremetb.Text = Convert.ToString(Math.Round(Convert.ToDecimal(Txtcommposremusd.Text) * Convert.ToDecimal(txtexchangerate.Text),2));
            txtposremchargeetb.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtposremchargeusd.Text) * Convert.ToDecimal(txtexchangerate.Text), 2));
            txtchargesetb.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtchargesusd.Text) * Convert.ToDecimal(txtexchangerate.Text), 2));
            txtchargebackposcreditetb.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtchargebackposcreditusd.Text) * Convert.ToDecimal(txtexchangerate.Text), 2));
            txtchargebackposdebitetb.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtchargebackposdebitusd.Text) * Convert.ToDecimal(txtexchangerate.Text), 2));
            txtchargebackatmdebitetb.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtchargebackatmdebitusd.Text) * Convert.ToDecimal(txtexchangerate.Text), 2));
            txtchargebackatmcreditetb.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtchargebackatmcreditusd.Text) * Convert.ToDecimal(txtexchangerate.Text), 2));           
            txtincomeforginerdebitetb.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtincomeforginerdebitusd.Text) * Convert.ToDecimal(txtexchangerate.Text), 2));
            txtincomeforginercreditetb.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtincomeforginercreditusd.Text) * Convert.ToDecimal(txtexchangerate.Text), 2));           
            txtbaldebittxnetb.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtbaldebittxnusd.Text) * Convert.ToDecimal(txtexchangerate.Text), 2));
            txtbalcreditxnetb.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtbalcredittxnusd.Text) * Convert.ToDecimal(txtexchangerate.Text), 2));
            txtbalfeedebittxnetb.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtbalfeedebittxnusd.Text) * Convert.ToDecimal(txtexchangerate.Text), 2));
            txtbalfeecredittxnetd.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtbalfeecredittxnusd.Text) * Convert.ToDecimal(txtexchangerate.Text), 2));
            Txtrepresenmetdebitetb.Text = Convert.ToString(Math.Round(Convert.ToDecimal(Txtrepresenmetdebitusd.Text) * Convert.ToDecimal(txtexchangerate.Text), 2));
            Txtrepresenmetcreditetb.Text = Convert.ToString(Math.Round(Convert.ToDecimal(Txtrepresenmetcreditusd.Text) * Convert.ToDecimal(txtexchangerate.Text), 2));           
            txtatmchrgeetb.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtatmchrgeusd.Text) * Convert.ToDecimal(txtexchangerate.Text), 2));
            txtatmfeeetb.Text = Convert.ToString(Math.Round(Convert.ToDecimal(txtatmfeeusd.Text) * Convert.ToDecimal(txtexchangerate.Text), 2));
            
                   
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
           
            if (lblsno.Text!="")
            {
                int ID = Convert.ToInt32(lblsno.Text);
                Delete(ID);
            }
            if (!objSettlementdetails.checkSettlementdetails(HttpContext.Current.Session["FinID"].ToString(), txttxnFromSettleDate.Text, txttxnToSettleDate.Text, ddlSelectNetworkType.SelectedItem.Text))
            {
                objSettlementdetails.ManipulateSettlementdetails(HttpContext.Current.Session["FinID"].ToString(), txtnetworksetledate.Text, txttxnFromSettleDate.Text, txttxnToSettleDate.Text, txtnetsettlemusd.Text, txtnetsettlementetb.Text, txtexchangerate.Text, Txtcommposremetb.Text, txtposremchargeetb.Text, txtchargesetb.Text, txtchargebackposcreditetb.Text, txtchargebackposdebitetb.Text, txtchargebackatmcreditetb.Text, txtchargebackatmdebitetb.Text, txtmdscreditetb.Text, txtmdsdebitetb.Text, txtgaindebitetb.Text, txtgaincreditetb.Text, txtincomeforginerdebitetb.Text, txtincomeforginercreditetb.Text, txtlosscreditetb.Text, txtlossdebitetd.Text, txtDebitreceivableetb.Text, txtCreditreceivableted.Text, txtatmtxn.Text, txtatmchrgeetb.Text, txtatmfeeetb.Text, ddlSelectNetworkType.SelectedItem.Text, "INSERT", txtbaldebittxnetb.Text, txtbalcreditxnetb.Text, txtbalfeedebittxnetb.Text, txtbalfeecredittxnetd.Text, Txtrepresenmetdebitetb.Text, Txtrepresenmetcreditetb.Text, TxtDebitmcrejecttxnetd.Text, TxtmCreditMCrejecttxnetd.Text,txtATMtxnFromSettleDate.Text,txtATMtxnToSettleDate.Text,txtatmcount.Text,txtposcount.Text,txtcacount.Text,txtretentionExchange.Text,txtPurchaseAmt.Text,txtCashAdvAmt.Text,txtRefundAmt.Text);
                lblSettlementVal.Text = "Settlement Details saved sucessfully";
                objSettlementdetails.GridPopulation(SettlementGrid);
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
            txtnetworksetledate.Text = "";
            txttxnFromSettleDate.Text = "";
            txttxnToSettleDate.Text = "";
            txtnetsettlemusd.Text = "";
            txtsettleacetb.Text = "";
            txtexchangerate.Text = "";
            Txtcommposremetb.Text = "";
            txtposremchargeetb.Text = "";
            txtchargesetb.Text = "";
            txtchargebackposcreditetb.Text = "";
            txtchargebackposdebitetb.Text = "";
            txtchargebackatmcreditetb.Text = "";
            txtchargebackatmdebitetb.Text = "";
            txtmdscreditetb.Text = "";
            txtmdsdebitetb.Text = "";
            txtgaindebitetb.Text = "";
            txtgaincreditetb.Text = "";
            txtincomeforginerdebitetb.Text = "";
            txtincomeforginercreditetb.Text = "";
            txtlosscreditetb.Text = "";
            txtlossdebitetd.Text = "";
           
            //======================================
            Txtcommposremusd.Text = "";
            txtposremchargeusd.Text = "";
            txtchargesusd.Text = "";
            txtchargebackposcreditusd.Text = "";
            txtchargebackposdebitusd.Text = "";
            txtchargebackatmcreditusd.Text = "";
            txtchargebackatmdebitusd.Text = "";
            
            txtincomeforginerdebitusd.Text = "";
            txtincomeforginercreditusd.Text = "";
           
            //======================================
            txtatmtxn.Text = "";
            txtatmchrgeusd.Text = "";
            txtatmchrgeetb.Text = "";
            txtatmfeeusd.Text = "";
            txtatmfeeetb.Text = "";
            txtnetsettlemusd.Text = "";
            ddlSelectNetworkType.SelectedValue = "0";
        }
        protected void SettlementGrid_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                int ID = Convert.ToInt32(e.CommandArgument);
                Delete(ID);
                objSettlementdetails.GridPopulation(SettlementGrid);
                SettlementGrid.DataBind();
                lblSettlementVal.Text = "";
                lblSettlementVal.Text = "Settlement Details Deleted sucessfully";
                Response.Redirect("~/SettlementDetails.aspx");
            }
        }
        public void Delete(int RowID)
        {
            objSettlementdetails.deleteSettlementdetails(HttpContext.Current.Session["FinID"].ToString(),RowID);
        }

        protected void SettlementGrid_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            string getFinID = "";
            getFinID = Session["FinID"].ToString();            
            //ddlFinName.SelectedValue = Session["FinID"].ToString();
            ddlSelectNetworkType.SelectedItem.Text=SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[1].Text.Trim();
            txtnetworksetledate.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[2].Text.Trim();
            txttxnFromSettleDate.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[3].Text.Trim();
            txttxnToSettleDate.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[4].Text;
            txtATMtxnFromSettleDate.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[5].Text;
            txtATMtxnToSettleDate.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[6].Text.Trim();
            txtnetsettlemusd.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[7].Text.Trim();
            txtnetsettlementetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[8].Text.Trim();
            txtexchangerate.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[9].Text.Trim();
            Txtcommposremetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[10].Text.Trim();
            txtposremchargeetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[11].Text.Trim();
            txtchargesetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[12].Text.Trim();
            txtchargebackposdebitetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[13].Text;
            txtchargebackposcreditetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[14].Text;
            txtchargebackatmdebitetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[15].Text.Trim();
            txtchargebackatmcreditetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[16].Text.Trim();
            txtincomeforginerdebitetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[17].Text.Trim();
            txtincomeforginercreditetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[18].Text.Trim();
            txtbaldebittxnetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[19].Text.Trim();
            txtbalcreditxnetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[20].Text.Trim();
            Txtrepresenmetdebitetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[21].Text.Trim();
            Txtrepresenmetcreditetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[22].Text;
            txtbalfeedebittxnetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[23].Text;
            txtbalfeecredittxnetd.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[24].Text.Trim();
            txtlosscreditetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[25].Text.Trim();
            txtlossdebitetd.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[26].Text.Trim();
            TxtDebitmcrejecttxnetd.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[27].Text.Trim();
            TxtmCreditMCrejecttxnetd.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[28].Text.Trim();
            txtmdsdebitetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[29].Text.Trim();
            txtmdscreditetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[30].Text.Trim();
            txtgaindebitetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[31].Text.Trim();
            txtgaincreditetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[32].Text.Trim();
            txtDebitreceivableetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[33].Text.Trim();
            txtCreditreceivableted.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[34].Text.Trim();
            txtatmtxn.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[35].Text.Trim();
            txtatmchrgeetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[36].Text.Trim();
            txtatmfeeetb.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[37].Text.Trim();
            txtatmcount.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[38].Text.Replace("&nbsp;", "");
            txtposcount.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[39].Text.Replace("&nbsp;", "");
            txtcacount.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[40].Text.Replace("&nbsp;", "");
            txtretentionExchange.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[41].Text.Replace("&nbsp;", "");
            txtPurchaseAmt.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[42].Text.Replace("&nbsp;", "");
            txtCashAdvAmt.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[43].Text.Replace("&nbsp;", "");
            txtRefundAmt.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[44].Text.Replace("&nbsp;", "");
            lblsno.Text = SettlementGrid.Rows[SettlementGrid.SelectedIndex].Cells[45].Text.Trim();
        }


    }
}