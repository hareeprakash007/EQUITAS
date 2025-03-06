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
using Recon_Common;
using Recon_TaskOperations;

namespace StarRecon
{
    public partial class CurrencyRateEntry : System.Web.UI.Page
    {
        BL_CurrencyRateEntry objCurEntry = new BL_CurrencyRateEntry();
        ActivityLog objAct = new ActivityLog();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Server.Transfer("Default.aspx");
            }
            try
            {           
                if (!IsPostBack)
                {
                    //activityLog.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Currency Exchange Rate Details", "Currency Exchange Rate Details");
                    objAct.BindFinancial(ddlFinName, "CurrencyRateEntry.aspx", true);
                    ddlFinName.SelectedItem.Text = Session["FinName"].ToString().Trim();
                    objCurEntry.PopulateCurrency(ddlCurrency);
                    objCurEntry.GridPopulate(grvCURRATEConfig); 
                    ddlCurrency.Enabled = true;
                    btnUpdate.Visible = false;
                    ddlFinName.Enabled = false;
                    btnDelete.Visible = false;
                    btnEdit.Visible = false;
                    btnSave.Visible = true;
                    btnCancel.Visible = true;
                    ViewState["Cur_Code"] = ddlCurrency.SelectedValue.ToString();
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    
                }
            }
        } 
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if(!objCurEntry.CurrencyExchangeExist(ddlCurrency.SelectedValue,txtStartDate.Text,txtCurRate.Text))
            {
                ShowMsg(objCurEntry.InsertCurrencyRate(ddlCurrency.SelectedValue, txtStartDate.Text, txtCurRate.Text));
                objCurEntry.GridPopulate(grvCURRATEConfig);
                clearAll();
            }
            else
                ShowMsg("CURRENCYRATE ALREADY EXIST..");
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            grvCURRATEConfig.Enabled = false;
            btnEdit.Visible = false;
            btnSave.Visible = false;
            btnUpdate.Visible = true;
            btnDelete.Visible = true;
            txtCurRate.ReadOnly = false;
            txtStartDate.Enabled =true;
            btnDelete.Enabled = true;
            ddlCurrency.Enabled = true;
            //clearAll();
        }
        protected void grvCURRATEConfig_SelectedIndexChanged(object sender, EventArgs e)
        {
            ViewState["CUR_CODE"]=grvCURRATEConfig.SelectedRow.Cells[2].Text;
            //ViewState["Cur_Name"] = grvCURRATEConfig.SelectedRow.Cells[1].Text;
            txtStartDate.Text = grvCURRATEConfig.Rows[grvCURRATEConfig.SelectedIndex].Cells[0].Text.Trim();
            ddlCurrency.ClearSelection();
            ddlCurrency.Items.FindByText(grvCURRATEConfig.SelectedRow.Cells[1].Text.Replace("&nbsp;","")).Selected = true;
            //ddlCurrency.SelectedItem.Text= grvCURRATEConfig.Rows[grvCURRATEConfig.SelectedIndex].Cells[1].Text.Trim();
            txtCurRate.Text = grvCURRATEConfig.Rows[grvCURRATEConfig.SelectedIndex].Cells[3].Text.Trim();
            btnEdit.Visible = true;
            btnSave.Visible = false;
            txtCurRate.ReadOnly = true;
            ddlCurrency.Enabled = false;
            txtStartDate.Enabled = false;
        }
        private void clearAll()
        {
            ddlCurrency.Focus();
            txtCurRate.Text = "";
            txtStartDate.Text = string.Empty;
            grvCURRATEConfig.Enabled = true;
            ddlCurrency.SelectedIndex = -1;
            grvCURRATEConfig.SelectedIndex = -1;
            btnDelete.Visible = false;
            btnUpdate.Visible = false;
            btnSave.Visible = true;
        }
        void unlockTextBoxes()
        {
            txtCurRate.ReadOnly = false;
            ddlCurrency.Enabled = true;
        }                
        protected void ddlCurrency_SelectedIndexChanged1(object sender, EventArgs e)
        {
            string Cur_Rate = string.Empty;
            Cur_Rate= objCurEntry.CurrencyRateChange(ddlCurrency.SelectedValue, txtStartDate.Text, txtCurRate.Text);
            txtCurRate.Text = Cur_Rate;
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {               
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                ShowMsg(objCurEntry.DeleteCurrencyRate(grvCURRATEConfig.SelectedRow.Cells[2].Text,grvCURRATEConfig.SelectedRow.Cells[0].Text));
                objCurEntry.GridPopulate(grvCURRATEConfig);
                clearAll();
                objCurEntry.PopulateCurrency(ddlCurrency);
                txtStartDate.Text = "";
                txtCurRate.Text = "";
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "MyAlert", "alert('" + Msg + "');", true);
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            grvCURRATEConfig.SelectedIndex = -1;
            txtStartDate.Text = string.Empty;
            txtCurRate.Text = string.Empty;
            ddlCurrency.SelectedIndex = -1;
            btnDelete.Visible = false;
            grvCURRATEConfig.Enabled = true;
            btnEdit.Visible = false;
            btnSave.Visible = true;
            txtStartDate.Enabled = true;
            ddlCurrency.Enabled = true;
            txtCurRate.ReadOnly = false;
            btnUpdate.Visible = false;
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!objCurEntry.CurrencyExchangeExist(ddlCurrency.SelectedValue, txtStartDate.Text, txtCurRate.Text))
            {
                ShowMsg(objCurEntry.UpdateCurrency(ddlCurrency.SelectedValue, txtStartDate.Text, txtCurRate.Text,ViewState["CUR_CODE"].ToString()));
                objCurEntry.GridPopulate(grvCURRATEConfig);
                clearAll();
            }
            else
                ShowMsg("CURRENCY RATE DETAILS ALREADY EXIST..");
        }

        protected void grvCURRATEConfig_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header || e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[2].Style.Add("display", "none");
            }
        }

        
    }
}