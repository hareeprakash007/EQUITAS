using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Drawing;
using System.Data.SqlClient;
namespace StarRECON
{
    public partial class CommissionFee : System.Web.UI.Page
    {
        private string ScreenName = "Merchant Commission Fee Configuration Page";
        BL_Config_Merchant objMerchant = new BL_Config_Merchant();
        BL_ComissionFee_Detail objCommission = new BL_ComissionFee_Detail();
        BL_Config_MerchantCategory objMerchantCategory = new BL_Config_MerchantCategory();
        string Msg = string.Empty;
        string PageName = "Merchant Commission Fee Configuration Page";
        string ApproveRejectStatus = string.Empty;
        string Checkmerchantid = string.Empty;
        string CheckmerchantPOSid = string.Empty;
        string CheckmerchantCategory = string.Empty;
        string CheckmerchantCategoryDescription = string.Empty;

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
                    //string LastSno = objMerchant.GetLastSno();
                    //txtRank.Text = objMerchant.GetRankValue(LastSno);
                    //objMerchant.Bind_Grid(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                    //objMerchant.BindDropDown(ddlCurrencyCode, HttpContext.Current.Session["FinID"].ToString());
                    objMerchant.BindTerminalFinWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), PageName, true);
                    objCommission.Bind_Grid(gvCommissionFee, HttpContext.Current.Session["FinID"].ToString());
                    //   objCommission.BindNetwork(ddlNetwork, HttpContext.Current.Session["FinID"].ToString());
                    lockTextBoxesC();
                }
            }
            catch (Exception ex)
            {
                objMerchant.Write("ExConfig -Exception: " + ex.Message, Session["LogFileName"].ToString());
            }
        }

        public void ClearAllC()
        {
            ddlFinName.SelectedIndex = 0;
          //  ddlNetwork.SelectedIndex = 1;
            ddlDomestic_Intrnl.SelectedIndex = 0;
            txtMerchantCatCode.Text = "";
            txtFromAmount.Text = "";
            txtToAmont.Text = "";
            txtFromrank.Text = "";
            txttorank.Text = "";
            txtDomesticComm.Text = "";
            txtInternationalComm.Text = "";
            ddlNetwork.SelectedItem.Text = "--Select--";
            
        }

        //public void ListNetwork()
        //{
        //    List<string> list = new List<string> { };
        //    list.Add("--Select--");
        //    list.Add("Visa,Master");
        //    list.Add("AMEX");
        //    list.Add("CUP");

        //    ddlFinName.

        //}

        private void ShowMsgC(string Msg)
        {
            lblCommissionVal.Visible = true;
            if (Msg.Contains("^")) { lblCommissionVal.ForeColor = System.Drawing.Color.Red; }
            else { lblCommissionVal.ForeColor = System.Drawing.Color.Green; }
            if (Session["Mode"].ToString() == "M")
            {
                lblCommissionVal.Text = Msg.ToString().Replace("^", "");
            }
            else if (Session["Mode"].ToString() == "C")
            {
                //if (ddlReason.SelectedValue == "0")
                //{ lblMerchantVal.Text = Msg.ToString().Replace("^", ""); }
                //else
                //{ lblMerchantVal.Text = Msg.ToString().Replace("^", ""); }
            }
            else
            { lblCommissionVal.Text = Msg.ToString().Replace("^", ""); }
        }

        void lockTextBoxesC()
        {
            btnSave.Visible = true;
            btnEdit.Visible = false;
            btnDelete.Visible = false;
            btnCancel.Visible = true;
        }

        protected void gvCommissionFee_SelectedIndexChanged(object sender, EventArgs e)
        {
          //  lblStatus_Comm.Text = "";
            string getFinID = "";
            getFinID = Session["FinID"].ToString();
            //ddlCurrencyCode.Enabled = false;
            //objMerchant.BindDropDown(ddlCurrencyCode, HttpContext.Current.Session["FinID"].ToString());
            //ddlCurrencyCode.Enabled = false;
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                btnSave.Visible = true;
                btnSave.Text = "Authorize";
                btnDelete.Visible = true;
                btnDelete.Text = "De-Authorize";
                btnCancel.Visible = false;
            }
            else
            {
                btnEdit.Visible = false;
                btnSave.Visible = true;
                btnCancel.Enabled = true;
                btnDelete.Visible = true;
            }
            ddlFinName.SelectedValue = Session["FinID"].ToString();
            lblSnoProc.Text = gvCommissionFee.Rows[gvCommissionFee.SelectedIndex].Cells[0].Text.Trim();
            ddlNetwork.SelectedItem.Text = gvCommissionFee.Rows[gvCommissionFee.SelectedIndex].Cells[6].Text.Trim();
            ddlDomestic_Intrnl.SelectedValue = gvCommissionFee.Rows[gvCommissionFee.SelectedIndex].Cells[22].Text.Trim();
            // ddlNetwork.Items.FindByText(gvCommissionFee.Rows[gvCommissionFee.SelectedIndex].Cells[6].Text.Trim()).Selected = true;
            // ddlDomestic_Intrnl.Items.FindByText(gvCommissionFee.Rows[gvCommissionFee.SelectedIndex].Cells[22].Text.Trim()).Selected = true;
            // txt.Text = gvCommissionFee.Rows[gvCommissionFee.SelectedIndex].Cells[0].Text.Trim();
            txtMerchantCatCode.Text = gvCommissionFee.Rows[gvCommissionFee.SelectedIndex].Cells[1].Text.Trim();

            txtFromAmount.Text = gvCommissionFee.Rows[gvCommissionFee.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "");
            txtToAmont.Text = gvCommissionFee.Rows[gvCommissionFee.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
            txtFromrank.Text = gvCommissionFee.Rows[gvCommissionFee.SelectedIndex].Cells[7].Text.Replace("&nbsp;", "");
            txttorank.Text = gvCommissionFee.Rows[gvCommissionFee.SelectedIndex].Cells[8].Text.Replace("&nbsp;", "");

            txtDomesticComm.Text = gvCommissionFee.Rows[gvCommissionFee.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
            txtInternationalComm.Text = gvCommissionFee.Rows[gvCommissionFee.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
            rbtnStatus.SelectedValue = gvCommissionFee.Rows[gvCommissionFee.SelectedIndex].Cells[9].Text.Trim();
            btnSave.Text = "Update";
            //btnDeleteC.Visible = true;
            //btnSaveC.Visible = true;
            //btnSaveC.Text = "Update";
            //btnEditC.Visible = false;
            //UnLockTextBoxesC();
            ////rbtnStatus.Enabled = false;
            //txtMer_Catg_ID.Enabled = false;
            //chkRank.Enabled = true;
        }

        protected void btnSaveC_Click(object sender, EventArgs e)
        {
            ShowMsgC(objCommission.SaveCommissionFee(Session["FinID"].ToString(), ddlNetwork.SelectedItem.Text, ddlDomestic_Intrnl.SelectedValue, txtMerchantCatCode.Text,
            txtFromAmount.Text, txtToAmont.Text, txtFromrank.Text, txttorank.Text, txtDomesticComm.Text, txtInternationalComm.Text, rbtnStatus.SelectedValue, btnSave.Text, lblSnoProc.Text));
            ClearAllC();
            objCommission.Bind_Grid(gvCommissionFee, HttpContext.Current.Session["FinID"].ToString());
            //Response.Redirect("CommissionFee.aspx");
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            ShowMsgC(objCommission.DeleteCommissionFee(Session["FinID"].ToString(), lblSnoProc.Text));
            objCommission.Bind_Grid(gvCommissionFee, HttpContext.Current.Session["FinID"].ToString());
            ClearAllC();
            //Response.Redirect("CommissionFee.aspx");
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ClearAllC();
            Response.Redirect("CommissionFee.aspx");
        }
    }
}