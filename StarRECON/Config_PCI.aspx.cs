using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Recon_Configuration;

namespace StarRecon
{
    public partial class Config_PCI : System.Web.UI.Page
    {
        //private string ScreenName = "PCI Compliance Configuration Page";
        string Msg = string.Empty;
        BL_Config_PCI objPCI = new BL_Config_PCI();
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
                    btnPCIEdit.Visible = false;
                    btnPCISave.Visible = true;
                    btnPCICancel.Visible = true;
                    btnPCIDelete.Visible = false;
                    objPCI.BindPCI(grvPCI);
                    if (grvPCI.Rows.Count > 0)
                        btnPCISave.Text = "Update";
                    else
                        btnPCISave.Text = "Save";
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "Information", "alert('" + ex.Message + "');", true);
                }
            }
        }
        protected void btnEdit_Click(object sender, EventArgs e)
        {
            txtPCIRptChar.Enabled = true;
            txtEncKey.Enabled = true;
            ddlPCIEncryptAlg.Enabled = true;
            rbtEncrypt.Enabled = true;
            btnPCISave.Visible = true;
            btnPCIEdit.Visible = false;
            btnPCIDelete.Visible = false;
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                ShowMsg(objPCI.DeletePCI(Session["FinID"].ToString()));
                objPCI.BindPCI(grvPCI);
                clearAll();
                txtEncKey.Enabled = true;
                txtPCIRptChar.Enabled = true;
                rbtEncrypt.Enabled = true;
                ddlPCIEncryptAlg.Enabled = true;
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        private void ShowMsg(string Msg)
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "My Alert", "alert('" + Msg + "');", true);
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            clearAll();
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (objPCI.IsExsit(Session["FinID"].ToString()))
                {
                    ShowMsg(objPCI.SavePCI(Session["FinID"].ToString(), rbtEncrypt.SelectedValue.ToString(), txtPCIRptChar.Text.Trim(), ddlPCIEncryptAlg.SelectedItem.Text, txtEncKey.Text.Trim()));
                    objPCI.BindPCI(grvPCI);
                    clearAll();
                }
                else
                {
                    ShowMsg(objPCI.UpdatePCI(Session["FinID"].ToString(), rbtEncrypt.SelectedValue.ToString(), txtPCIRptChar.Text.Trim(), ddlPCIEncryptAlg.SelectedItem.Text, txtEncKey.Text.Trim()));
                    objPCI.BindPCI(grvPCI);
                    clearAll();
                }
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            }
        }
        private void clearAll()
        {
            ddlPCIEncryptAlg.SelectedValue = "0";
            txtEncKey.Text = string.Empty;
            txtPCIRptChar.Text = string.Empty;
            grvPCI.SelectedIndex = -1;
            if (grvPCI.Rows.Count > 0)
                btnPCISave.Text = "Update";
            else
                btnPCISave.Text = "Save";
            btnPCISave.Visible = true;
            btnPCIEdit.Visible = false;
            btnPCIDelete.Visible = false;
        }
        protected void grvPCI_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnPCIEdit.Visible = true;
            btnPCIDelete.Visible = true;
            btnPCICancel.Visible = true;
            btnPCISave.Visible = false;
            ddlPCIEncryptAlg.ClearSelection();
            txtEncKey.Enabled = false;
            rbtEncrypt.Enabled = false;
            txtPCIRptChar.Enabled = false;
            ddlPCIEncryptAlg.Enabled = false;
            rbtEncrypt.SelectedValue = grvPCI.SelectedRow.Cells[1].Text;
            txtPCIRptChar.Text = grvPCI.SelectedRow.Cells[2].Text;
            ddlPCIEncryptAlg.Items.FindByText(grvPCI.SelectedRow.Cells[3].Text).Selected = true;
            txtEncKey.Text = grvPCI.SelectedRow.Cells[4].Text;
        }
    }
}