using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;
using System.Drawing;
using System.Data.SqlClient;
using System.Data;

namespace StarRecon
{
    public partial class Config_Merchant_Det_Info : System.Web.UI.Page
    {
        private string ScreenName = "Merchant Configuration Page";

        BL_Config_Merchant_Detail_Info objMerchant = new BL_Config_Merchant_Detail_Info();
       // BL_Config_Terminal objTerminal = new BL_Config_Terminal();
        string Msg = string.Empty;
        string PageName = "Merchant Detail Configuration Page";
        string ApproveRejectStatus = string.Empty;
        string Checkmerchantid = string.Empty;
        string CheckmerchantPOSid = string.Empty;
        string CheckmerchantCategory = string.Empty;
        string CheckmerchantCategoryDescription = string.Empty;
        string Query = "";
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
                    string LastSno = objMerchant.GetLastSno();
                  //  txtRank.Text = objMerchant.GetRankValue(LastSno);
                    objMerchant.Bind_Grid(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                    objMerchant.BindDropDown(ddlCurrencyCode, HttpContext.Current.Session["FinID"].ToString());
                    objMerchant.BindBranch(ddlBranchName, HttpContext.Current.Session["FinID"].ToString(), PageName);
                    //objMerchant.BindDropDown(ddlCurrencyCode, HttpContext.Current.Session["FinID"].ToString());
                    objMerchant.BindTerminalFinWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), PageName, true);
                    objMerchant.BindTerminalFinWithPFinId_PosConfig(ddlFinancialName, Session["FinID"].ToString(), Session["PFinId"].ToString(), PageName, true);
                    objMerchant.BindMerchant_ID(ddlMercat_ID, HttpContext.Current.Session["FinID"].ToString(), PageName);
                    objMerchant.Bind_Grid_posid(grvMerIDPos, HttpContext.Current.Session["FinID"].ToString());
                    LockTextBoxesC();
                  //  chkRank.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                objMerchant.Write("ExConfig -Exception: " + ex.Message, Session["LogFileName"].ToString());
            }
        }
        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void grvMerID_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMerchantVal.Text = "";
            string getFinID = "";
            getFinID = Session["FinID"].ToString();
            ddlCurrencyCode.Enabled = false;
            objMerchant.BindDropDown(ddlCurrencyCode, HttpContext.Current.Session["FinID"].ToString());
            ddlCurrencyCode.Enabled = false;
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                btnNewC.Visible = false;
                btnEditC.Visible = false;
                btnSaveC.Visible = true;
                btnSaveC.Text = "Authorize";
                btnDeleteC.Visible = true;
                btnDeleteC.Text = "De-Authorize";
                btnCancelC.Visible = false;
                //lblReason.Visible = false;
                //txtRemarks.Enabled = false;
            }
            else
            {
                btnNewC.Visible = false;
                btnEditC.Visible = true;
                btnSaveC.Visible = false;
                btnCancelC.Enabled = true;
                btnDeleteC.Visible = true;
            }
            ddlFinName.SelectedValue = Session["FinID"].ToString();
            txtMer_Catg_ID.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[0].Text.Trim();
            txtMerchant_Name.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[1].Text.Trim();
            ddlCurrencyCode.Items.FindByText(grvMerID.Rows[grvMerID.SelectedIndex].Cells[3].Text.Trim()).Selected = true;
            txtMerchantAcctNo.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[4].Text.Trim();
            txtMerchantRent1.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
            txtMerchantRent2.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "");
            txtCategoryCode.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[7].Text.Replace("&nbsp;", "");
            rbtnStatus.SelectedValue = grvMerID.Rows[grvMerID.SelectedIndex].Cells[8].Text.Trim();
            txttradename.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[9].Text.Replace("&nbsp;", "");
            txtcommission.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[10].Text.Replace("&nbsp;", "");
            txtbusinesloc.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[11].Text.Replace("&nbsp;", "");
            ddlBranchName.ClearSelection();
            try
            {
                if (grvMerID.Rows[grvMerID.SelectedIndex].Cells[12].Text != "&nbsp;")
                    ddlBranchName.Items.FindByValue(grvMerID.Rows[grvMerID.SelectedIndex].Cells[12].Text.Replace("&nbsp;", "")).Selected = true;
            }
            catch (Exception ex)
            {
            }
          //  ddlBranchName.SelectedItem.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[12].Text;
            txtContactPersonName.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[13].Text.Replace("&nbsp;", "");
            txtContactNumber.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[14].Text.Replace("&nbsp;", "");
            txtNoOfPos.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[15].Text.Replace("&nbsp;", "");
           // txtRank.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[9].Text.Trim();
            btnDeleteC.Visible = true;
            btnSaveC.Visible = true;
            btnSaveC.Text = "Update";
            btnEditC.Visible = false;
            UnLockTextBoxesC();
            //rbtnStatus.Enabled = false;
            txtMer_Catg_ID.Enabled = false;
           // chkRank.Enabled = true;
        }
        //By Arul Added...
        protected void grvMerIDPos_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMerchantVal.Text = "";
            string getFinID = "";
            getFinID = Session["FinID"].ToString();
            ddlCurrencyCode.Enabled = false;
            objMerchant.BindDropDown(ddlCurrencyCode, HttpContext.Current.Session["FinID"].ToString());
            ddlCurrencyCode.Enabled = false;
            if (HttpContext.Current.Session["MODE"].ToString() == "C")
            {
                //btnNewC.Visible = false;
                btnEditPos.Visible = false;
                btnSave.Visible = true;
                btnSave.Text = "Authorize";
                btnDeletePos.Visible = true;
                btnDeletePos.Text = "De-Authorize";
                btnCancelpos.Visible = false;
                //lblReason.Visible = false;
                //txtRemarks.Enabled = false;
            }
            else
            {
                //btnNewC.Visible = false;
                btnEditPos.Visible = true;
                btnSave.Visible = false;
                btnCancelpos.Enabled = true;
                btnDeletePos.Visible = true;
            }
            ddlFinancialName.SelectedValue = Session["FinID"].ToString();
            ddlMercat_ID.SelectedItem.Text = grvMerIDPos.Rows[grvMerIDPos.SelectedIndex].Cells[1].Text.Trim();
            txtposidpos.Text = grvMerIDPos.Rows[grvMerIDPos.SelectedIndex].Cells[2].Text.Trim();
            lblPosId.Text = grvMerIDPos.Rows[grvMerIDPos.SelectedIndex].Cells[0].Text.Trim();
            txtPosModel.Text = grvMerIDPos.Rows[grvMerIDPos.SelectedIndex].Cells[3].Text.Trim();
            txtPOSBrand.Text = grvMerIDPos.Rows[grvMerIDPos.SelectedIndex].Cells[4].Text.Trim();
            //ddlCurrencyCode.Items.FindByText(grvMerID.Rows[grvMerID.SelectedIndex].Cells[3].Text.Trim()).Selected = true;
            //txtMerchantAcctNo.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[4].Text.Trim();
            //txtMerchantRent1.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
            //txtMerchantRent2.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "");
            //txtCategoryCode.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[7].Text.Trim();
            //rbtnStatus.SelectedValue = grvMerID.Rows[grvMerID.SelectedIndex].Cells[8].Text.Trim();
            //txtRank.Text = grvMerID.Rows[grvMerID.SelectedIndex].Cells[9].Text.Trim();
            btnDeletePos.Visible = true;
            btnSave.Visible = true;
            btnSave.Text = "Update";
            btnEditPos.Visible = false;
            UnLockTextBoxesC();
            //rbtnStatus.Enabled = false;
            ddlMercat_ID.Enabled = false;
            //chkRank.Enabled = true;
        }
        protected void grvMerID_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {

                if (Session["MODE"].ToString() == "M")
                {

                }
                else if (Session["MODE"].ToString() == "C")
                {

                }
                else if (Session["MODE"].ToString() == "D")
                {

                }
            }
        }
        protected void btnSaveMerInfoDet_Click(object sender, EventArgs e)
        {
            try
            {
                string RentationFlag = string.Empty;
                if (string.IsNullOrEmpty(txtMerchantRent1.Text))
                    RentationFlag = "YES";
                else
                    RentationFlag = "NO";
                ShowMsgC(objMerchant.SaveMerchantDetailInfo(
                    txtMer_Catg_ID.Text, 
                    txtMerchant_Name.Text, 
txtMerchantAcctNo.Text, 
ddlCurrencyCode.Text, 
txtMerchantRent1.Text, 
txtMerchantRent2.Text, 
txtCategoryCode.Text, 
rbtnStatus.SelectedValue, 
Session["FinID"].ToString(), 
btnSaveC.Text, 
RentationFlag,txttradename.Text,txtcommission.Text,txtbusinesloc.Text,ddlBranchName.SelectedValue,txtContactPersonName.Text,txtContactNumber.Text,txtNoOfPos.Text));
                objMerchant.Bind_Grid(grvMerID, HttpContext.Current.Session["FinID"].ToString());
                Refresh_MerDetInfo();
                //Response.Redirect("Config_Merchant_Det_Info.aspx");
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }

        protected void btnSaveMerInfoPOSIDDet_Click(object sender, EventArgs e)
        {
            try
            {
                ShowMsgC(objMerchant.SaveMerchantDetailInfoPosid(Session["FinID"].ToString(), ddlMercat_ID.Text, txtposidpos.Text, btnSave.Text, lblPosId.Text,txtPosModel.Text,txtPOSBrand.Text));
                objMerchant.Bind_Grid_posid(grvMerIDPos, HttpContext.Current.Session["FinID"].ToString());
                ddlMercat_ID.SelectedIndex = 0;
                txtposidpos.Text = "";
                txtMer_Catg_ID.Text = "";
                lblPosId.Text = "";
                ddlMercat_ID.ClearSelection();
                txtPosModel.Text = "";
                txtPOSBrand.Text = "";
                //Response.Redirect("Config_Merchant_Det_Info.aspx");
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }
        private void ShowMsgC(string Msg)
        {
            lblMerchantVal.Visible = true;
            if (Msg.Contains("^")) { lblMerchantVal.ForeColor = System.Drawing.Color.Red; }
            else { lblMerchantVal.ForeColor = System.Drawing.Color.Green; }
            if (Session["Mode"].ToString() == "M")
            {
                lblMerchantVal.Text = Msg.ToString().Replace("^", "");
            }
            else if (Session["Mode"].ToString() == "C")
            {
                //if (ddlReason.SelectedValue == "0")
                //{ lblMerchantVal.Text = Msg.ToString().Replace("^", ""); }
                //else
                //{ lblMerchantVal.Text = Msg.ToString().Replace("^", ""); }
            }
            else
            { lblMerchantVal.Text = Msg.ToString().Replace("^", ""); }
        }
        protected void btnNewMerInfoDet_Click(object sender, EventArgs e)
        {
            UnLockTextBoxesC();
           // chkRank.Enabled = true;
           // txtRank.Enabled = false;
        }
        void UnLockTextBoxesC()
        {
            txtMer_Catg_ID.Enabled = true;
            txtMerchant_Name.Enabled = true;
            txtCategoryCode.Enabled = true;
            txtMerchantAcctNo.Enabled = true;
            //txtPosId.Enabled = true;
           // txtRank.Enabled = true;
            ddlCurrencyCode.Enabled = true;
            txtMerchantRent1.Enabled = true;
            txtMerchantRent2.Enabled = true;
            btnSaveC.Visible = true;
            btnNewC.Visible = false;
        }
        void LockTextBoxesC()
        {
            txtMer_Catg_ID.Enabled = false;
            txtMerchant_Name.Enabled = false;
            txtCategoryCode.Enabled = false;
            txtMerchantAcctNo.Enabled = false;
            //txtPosId.Enabled = false;
          //  txtRank.Enabled = false;
            ddlCurrencyCode.Enabled = false;
            txtMerchantRent1.Enabled = false;
            txtMerchantRent2.Enabled = false;
            btnSaveC.Visible = false;
            btnEditC.Visible = false;
            btnDeleteC.Visible = false;
            btnEditPos.Visible = false;
            btnDeletePos.Visible = false;
        }
        protected void btnCancelC_Click(object sender, EventArgs e)
        {
            Response.Redirect("/Config_Merchant_Det_Info.aspx");
        }
        protected void btnDeleteMerInfoDet_Click(object sender, EventArgs e)
        {
            ShowMsgC(objMerchant.DeleteMerchantDetailInfo(txtMer_Catg_ID.Text, rbtnStatus.SelectedValue, Session["FinID"].ToString()));
            objMerchant.Bind_Grid(grvMerID, HttpContext.Current.Session["FinID"].ToString());
            Refresh_MerDetInfo();
            //Response.Redirect("Config_Merchant_Det_Info.aspx");
        }

        protected void btnDeleteMerInfoPOSIDDet_Click(object sender, EventArgs e)
        {
            ShowMsgC(objMerchant.DeleteMerchantDetailInfoPosid(txtposidpos.Text, lblPosId.Text, Session["FinID"].ToString()));
            objMerchant.Bind_Grid_posid(grvMerIDPos, HttpContext.Current.Session["FinID"].ToString());
            Refresh_MerDetinfo_Posid();
            // Response.Redirect("Config_Merchant_Det_Info.aspx");
        }
        //protected void chkRank_CheckedChanged(Object sender, EventArgs args)
        //{
        //    if (chkRank.Checked)
        //        txtRank.Enabled = true;
        //    else
        //        txtRank.Enabled = false;
        //}

        public void Refresh_MerDetInfo()
        {
            ddlFinName.SelectedIndex = 0;
            txtMer_Catg_ID.Text = "";
            txtMerchant_Name.Text = "";
            txtMerchantAcctNo.Text = "";
            ddlCurrencyCode.SelectedIndex = 0;
            txtMerchantRent1.Text = "";
            txtMerchantRent2.Text = "";
            txtCategoryCode.Text = "";
            txttradename.Text = "";
            txtcommission.Text = "";
            txtbusinesloc.Text = "";
            ddlBranchName.SelectedIndex = 0;
            txtContactPersonName.Text = "";
            txtContactNumber.Text = "";
            txtNoOfPos.Text = "";
        }

        public void Refresh_MerDetinfo_Posid()
        {
            ddlFinancialName.SelectedIndex = 0;
            ddlMercat_ID.SelectedIndex = 0;
            txtMerchantNamePOS.Text = "";
            txtMerchantAcctPOS.Text = "";
            ddlCurrencyCodePOS.Text = "";
            txtMerchantRentaintionPOS.Text = "";
            txtMerchantRentation2POS.Text = "";
            txtMerchantCatPOS.Text = "";
            txtposidpos.Text = "";
            txtRankPOS.Text = "";
            txtPosModel.Text = "";
            txtPOSBrand.Text = "";
        }
        protected void Btnexport_Click(object sender, EventArgs e)
        {
            char quates = '\'';
            Response.ClearContent();
            Response.Buffer = true;
            DataTable dt = new DataTable();
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "MerchantConfiguration" + ".xls" + "\""));
            Response.ContentType = "application/ms-excel";
            dt = objMerchant.GetMerchantDetails(grvMerID, HttpContext.Current.Session["FinID"].ToString());
            string str = string.Empty;
            foreach (DataColumn dtcol in dt.Columns)
            {
                Response.Write(str + dtcol.ColumnName);
                str = "\t";
            }
            Response.Write("\n");
            foreach (DataRow dr in dt.Rows)
            {
                str = "";
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    Response.Write(str + quates.ToString().Trim() + Convert.ToString(dr[j]));
                    str = "\t";
                }
                Response.Write("\n");
            }
            Response.End();
        }
        protected void BtnexportForPOS_Click(object sender, EventArgs e)
        {
            char quates = '\'';
            Response.ClearContent();
            Response.Buffer = true;
            DataTable dt = new DataTable();
            Response.AddHeader("content-disposition", string.Format("attachment; filename={0}", "\"" + "MerchantConfigurationForPOS" + ".xls" + "\""));
            Response.ContentType = "application/ms-excel";
            dt = objMerchant.GetMerchantDetailsForPOS(grvMerIDPos, HttpContext.Current.Session["FinID"].ToString());
            string str = string.Empty;
            foreach (DataColumn dtcol in dt.Columns)
            {
                Response.Write(str + dtcol.ColumnName);
                str = "\t";
            }
            Response.Write("\n");
            foreach (DataRow dr in dt.Rows)
            {
                str = "";
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    Response.Write(str + quates.ToString().Trim() + Convert.ToString(dr[j]));
                    str = "\t";
                }
                Response.Write("\n");
            }
            Response.End();
        }
    }
}

