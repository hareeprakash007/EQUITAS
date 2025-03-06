using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Data;
using System.Globalization;

namespace StarRECON
{
    public partial class CBSPostingMaker : System.Web.UI.Page
    {
        RECON_CBS_POSTING_API ObjCbsPosting = new RECON_CBS_POSTING_API();
        protected void Page_Load(object sender, EventArgs e)
        {

        }


        protected void ddlProductName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlProductName.SelectedItem.Text == "N_NEFT")
            {
                //ObjCbsPosting.BindDebitGL(ddlDebitGL1, Session["FinId"].ToString(), PageName, ddlProductName.SelectedItem.Text);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = ObjCbsPosting.gridPopulateFileGen(GridSearch, "F2", "", txtStartTxnDate.Text, txtRefNUm.Text, txtAccNO.Text, ddlProductName.SelectedItem.Text, "", TxtIfscCode.Text, "");
        }

        protected void btnCbsPosting_Click(object sender, EventArgs e)
        {
            string strMsg = "";
            string txnDate = "";
            foreach (GridViewRow row in GridSearch.Rows)
            {
                CheckBox chkSelect = (CheckBox)row.FindControl("chkRow1");

                if (chkSelect != null && chkSelect.Checked)
                {
                    string txnUniqueID = ((Label)row.FindControl("lblTxnUniqueID")).Text;
                    string valueDate1 = ((Label)row.FindControl("lblValueDate")).Text;
                    DateTime date = DateTime.ParseExact(valueDate1, "yyyyMMdd", CultureInfo.InvariantCulture);
                    string valueDate = date.ToString("dd-MMM-yy", CultureInfo.InvariantCulture).ToUpper();

                    string debitCredit = ((Label)row.FindControl("lblDebitCredit")).Text;
                    string txnDate1 = ((Label)row.FindControl("lblTxnDate")).Text;
                    if (!string.IsNullOrEmpty(txnDate1))
                    {
                        DateTime date1 = DateTime.ParseExact(txnDate1, "yyyyMMdd", CultureInfo.InvariantCulture);
                        txnDate = date.ToString("dd-MMM-yy", CultureInfo.InvariantCulture).ToUpper();
                    }

                    string product = ((Label)row.FindControl("lblProduct")).Text;
                    string refNum = ((Label)row.FindControl("lblRefNum")).Text;
                    string amountSource = ((Label)row.FindControl("lblAmountSource")).Text;
                    string acNum1 = ((Label)row.FindControl("lblAcNum1")).Text;
                    string acNum2 = ((Label)row.FindControl("lblAcNum2")).Text;
                    strMsg = ObjCbsPosting.GridCBSPostingAuthorizeAdd(txnUniqueID, valueDate, debitCredit, txnDate, product, refNum, amountSource, acNum1, acNum2, "TO Be Authorize", "Insert");
                }
            }
            ObjCbsPosting.gridPopulateFileGen(GridSearch, "F2", "", HttpContext.Current.Session["Txndate"].ToString(), HttpContext.Current.Session["Refnum"].ToString(), HttpContext.Current.Session["AccountNo"].ToString(), HttpContext.Current.Session["ProductType"].ToString(), "", HttpContext.Current.Session["IFSC_Code"].ToString(), "");
        }
    }
}