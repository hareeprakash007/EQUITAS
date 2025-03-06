using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using StarRECON.App_Class;
using System.Drawing;


namespace StarRECON
{

    public partial class BankReportAdd : System.Web.UI.Page
    {

        BankReportAdd_New bankReportConfig = new BankReportAdd_New();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            if (!IsPostBack)
            {
                bankReportConfig.BindTxnType(ddltxn_type);
                //bankReportConfig.BankReportMailGrid(gvBankReportConfig, HttpContext.Current.Session["FinID"].ToString(), ddltxn_type.SelectedItem.ToString());
                bankReportConfig.FinIdReportPopulation(ddlFinancialId);
                //bankReportConfig.Report_Name(ddlReportName);
               // bankReportConfig.Bank_Name(ddlBankName);
               
                lockTextBoxes();
            }
        }



        void lockTextBoxes()
        {
            
            ddltxn_type.Enabled = false;
            txtSubject.Enabled = false;
            txtbody.Enabled = false;
            ddlStatus.Enabled = false;
            //ddlBankName.Enabled = false;
            txtToMailAddress.Enabled = false;
            txtCCMailAddress.Enabled = false;
            btnUpdate.Visible = false;
            btnUpdate.Enabled = false;
            btnSave.Visible = false;
            btnSave.Enabled = false;
            btnCancel.Visible = false;
            btnCancel.Enabled = false;
            ddlReportName.Enabled = false;

        }
        void UnlockTextBoxes()
        {
            ddlFinancialId.Enabled = true;
            ddlReportName.Enabled = true;
            txtSubject.Enabled = true;
            txtbody.Enabled = true;
            ddltxn_type.Enabled = true;
            ddlStatus.Enabled = true;
            //ddlBankName.Enabled = true;
            txtToMailAddress.Enabled = true;
            txtCCMailAddress.Enabled = true;
            btnNew.Visible = false;
            btnNew.Enabled = false;
        }
        private void ClearAll()
        {

            this.ddlFinancialId.ClearSelection();
            ddlFinancialId.Enabled = true;
            ddlFinancialId.Focus();
            ddlReportName.ClearSelection();
            txtToMailAddress.Text = "";
            txtCCMailAddress.Text = "";
            txtSubject.Text = "";
            txtbody.Text = "";
            ddlStatus.ClearSelection();
            ddltxn_type.ClearSelection();
            //ddlBankName.ClearSelection();

        }
        private void Clear()
        {
            ddlReportName.ClearSelection();
            txtToMailAddress.Text = "";
            txtCCMailAddress.Text = "";
            txtSubject.Text = "";
            txtbody.Text = "";
            ddlStatus.ClearSelection();
           // ddlBankName.ClearSelection();

        }



        protected void ddlFinName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlFinancialId.SelectedValue != "0")
            {
                ddltxn_type.Enabled = true;
                txtToMailAddress.Enabled = true;
                txtCCMailAddress.Enabled = true;
                txtSubject.Enabled = true;
               // ddlBankName.Enabled = true;
                txtbody.Enabled = true;
                ddlReportName.Enabled = true;
            }
        }

        private void ShowMsg(string Msg)
        {
            string alertMsg = string.Empty;

            if (Session["Mode"].ToString() == "M")
            {
                alertMsg = Msg.ToString().Replace("^", "");
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + alertMsg + "');", true);
            }
            else if (Session["Mode"].ToString() == "C")
            {
                if (ddlStatus.SelectedValue == "0")
                {
                    alertMsg = Msg.ToString().Replace("^", "");
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + alertMsg + "');", true);
                }
                else
                {
                    alertMsg = Msg.ToString().Replace("^", "");
                    ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + alertMsg + "');", true);
                }
            }
            else
            {
                alertMsg = Msg.ToString().Replace("^", "");
                ScriptManager.RegisterStartupScript(this, GetType(), "MyScript", "alert('" + alertMsg + "');", true);
            }
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            btnSave.Visible = true;
            btnSave.Enabled = true;
            btnCancel.Visible = true;
            btnCancel.Enabled = true;
            UnlockTextBoxes();
            lblMsg.Visible = true;
            ddlReportName.Enabled = false;
        }
        protected void ddltxn_type_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddltxn_type.SelectedValue != "0")
            {
                ddlReportName.Enabled = true;
                gvBankReportConfig.Enabled = true;
                gvBankReportConfig.SelectedIndex = -1;
            }
            bankReportConfig.Report_Name(ddlReportName,ddltxn_type.SelectedItem.Text);
            gvBankReportConfig.Visible = true;
            bankReportConfig.BankReportMailGrid(gvBankReportConfig, HttpContext.Current.Session["FinID"].ToString(), ddltxn_type.SelectedItem.ToString());
            Clear();

        }
        //protected void btnSave_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        if (!bankReportConfig.CheckBankCodeReport(ddlFinancialId.SelectedValue,  ddlReportName.SelectedItem.ToString(), ddltxn_type.SelectedItem.ToString()))
        //        {
        //            string Fid = HttpContext.Current.Session["FinID"].ToString();

        //            ShowMsg(bankReportConfig.InsertReportMail(ddlFinancialId.SelectedValue,ddltxn_type.SelectedItem.ToString(), txtToMailAddress.Text, txtCCMailAddress.Text, ddlStatus.SelectedItem.ToString(), ddlReportName.SelectedItem.ToString(), txtSubject.Text, txtbody.Text));
        //            bankReportConfig.BankReportMailGrid(gvBankReportConfig, HttpContext.Current.Session["FinID"].ToString(), ddltxn_type.SelectedItem.ToString());
        //            ClearAll();
        //            lblMsg.Visible = true;
        //            lblMsg.Enabled = true;
        //        }
        //        else
        //        {
        //            ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('Bank Report Details Already Exist...!');", true);
        //        }
        //    }
        //    catch (Exception Ex)
        //    {
        //        ShowMsg(Ex.Message);
        //    }

        //}
        //protected void btnUpdate_Click(object sender, EventArgs e)
        //{
        //    ShowMsg(bankReportConfig.UpdateReportMail(ddlFinancialId.SelectedValue,  ddltxn_type.SelectedItem.ToString(), txtToMailAddress.Text, txtCCMailAddress.Text, ddlStatus.SelectedItem.ToString(), ddlReportName.SelectedItem.ToString(), txtSubject.Text, txtbody.Text));
        //    bankReportConfig.BankReportMailGrid(gvBankReportConfig, HttpContext.Current.Session["FinID"].ToString(), ddltxn_type.SelectedItem.ToString());
        //    ClearAll();
        //    lblMsg.Visible = true;
        //    lblMsg.Enabled = true;

        //}

        protected void btnCancel_Click(object sender, EventArgs e)
        {

            Response.Redirect(Request.Url.ToString());

        }

        protected void gvBankReportConfig_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {

                ViewState["Save_Flag"] = "Update";
                btnUpdate.Visible = true;
                btnUpdate.Enabled = true;
                btnSave.Visible = false;
                btnSave.Enabled = false;
                btnNew.Visible = false;
                btnCancel.Visible = true;
                btnCancel.Enabled = true;
                ddlFinancialId.ClearSelection();
                ddlFinancialId.Items.FindByValue(gvBankReportConfig.Rows[gvBankReportConfig.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                ddltxn_type.ClearSelection();
                ddltxn_type.Items.FindByText(gvBankReportConfig.Rows[gvBankReportConfig.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "")).Selected = true;
                //ddlBankName.ClearSelection();
                //ddlBankName.Items.FindByText(gvBankReportConfig.Rows[gvBankReportConfig.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "")).Selected = true;
                txtToMailAddress.Text = gvBankReportConfig.Rows[gvBankReportConfig.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                txtCCMailAddress.Text = gvBankReportConfig.Rows[gvBankReportConfig.SelectedIndex].Cells[4].Text.Replace("&nbsp;", "");
                txtSubject.Text = gvBankReportConfig.Rows[gvBankReportConfig.SelectedIndex].Cells[5].Text.Replace("&nbsp;", "");
                txtbody.Text = gvBankReportConfig.Rows[gvBankReportConfig.SelectedIndex].Cells[6].Text.Replace("&nbsp;", "");
                ddlReportName.ClearSelection();
                ddlReportName.Items.FindByText(gvBankReportConfig.Rows[gvBankReportConfig.SelectedIndex].Cells[7].Text.Replace("&nbsp;", "")).Selected = true;
                ddlStatus.ClearSelection();
                ddlStatus.Items.FindByText(gvBankReportConfig.Rows[gvBankReportConfig.SelectedIndex].Cells[8].Text.Replace("&nbsp;", "")).Selected = true;
                UnlockTextBoxes();
                lblMsg.Visible = true;
                lblMsg.Enabled = true;
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    bankReportConfig.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                }
            }
        }

        protected void gvBankReportConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {

        }
        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void ddlReportName_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        //protected void ddlBankName_SelectedIndexChanged(object sender, EventArgs e)
        //{

        //}
        
    }
}