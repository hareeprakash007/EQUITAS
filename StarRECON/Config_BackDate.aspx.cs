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
    public partial class Config_BackDate : System.Web.UI.Page
    {
        private string ScreenName = " Recon Back Date";
        BL_Config_BackDate objRecBkDt = new BL_Config_BackDate();
        string Msg = string.Empty;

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

                    objRecBkDt.AuditTrail(Session["FinID"].ToString(), Session["UserName"].ToString(), Session["UserGroup"].ToString(), "Recon Back Date screen", "Page Loading");
                    objRecBkDt.Write("Racon Back Date page Loading", Session["LogFileName"].ToString());
                    locktxtbox();
                    ViewState["Save_Flag"] = "";
                    objRecBkDt.BindFinancialWithPFinId(ddlFinName, Session["FinID"].ToString(), Session["PFinId"].ToString(), ScreenName, false);
                    objRecBkDt.gridPopulate(grvRecBkdt, Session["FinId"].ToString());
                    objRecBkDt.bindDevicename(ddlDevicename);
                   
                    //bindDevicename_Select
                }
            }
            catch (Exception ex)
            {
                objRecBkDt.Write("Error Catched: On Deleting the Institution,'" + ex.Message.ToString() + "'", Session["LogFileName"].ToString());
                objRecBkDt.AuditTrail(Session["FinID"].ToString(), Session["UserId"].ToString(), Session["UserGroup"].ToString(), "Racon Back Date screen", ex.Message.ToString());    
            }


        }
        private void locktxtbox()
        {
            ddlFinName.Enabled = false;
            ddlDevicename.Enabled = false;
            txtDeviceid.Enabled = false;
            txtRecbackdate.Enabled = false;
            btnNew.Visible = true;         
            btnSave.Visible = false;
            btnDelete.Visible = false;
            btnCancel.Visible = false;

        }
        protected void ddlOnSelect_FinName(object sender, EventArgs e)
        {
            
            ddlDevicename.Enabled = true;
            objRecBkDt.bindDevicename(ddlDevicename);
           


        }
        protected void ddlOnSelect_DeviceName(object sender, EventArgs e)
        {
            txtRecbackdate.Enabled = true;
            txtDeviceid.Text = objRecBkDt.bindDeviceId(ddlDevicename.SelectedItem.Text);

        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
           
            ViewState["Save_Flag"] = "Insert";
            ddlFinName.Enabled = true;
            btnSave.Visible = true;
            btnNew.Visible = false;
            btnDelete.Visible = false;
            btnCancel.Visible = true;
        }

     
        protected void btnSave_Click(object sender, EventArgs e)
        {


            if (ViewState["Save_Flag"].ToString() == "Insert")
            {
                if (!objRecBkDt.checkRecBkDt(ddlFinName.SelectedValue, ddlDevicename.SelectedItem.Text, txtDeviceid.Text))
                {
                    objRecBkDt.ManipulateRecBkDtConfiguration(ddlFinName.SelectedValue, ddlDevicename.SelectedItem.Text,txtDeviceid.Text,txtRecbackdate.Text, "Insert");
                    objRecBkDt.gridPopulate(grvRecBkdt, ddlFinName.SelectedValue);
                    lblMsg.Visible = true;
                    lblMsg.Text = "Recon BackDate Saved Successfully";
                    //btnSave.Visible = false;
                    //btnNew.Visible = true;
                    Clear();
                    locktxtbox();
                    //ddlFinName.Enabled = false;
                    //ddlDevicename.Enabled = false;
                    //txtDeviceid.Enabled = false;
                    //txtRecbackdate.Enabled = false;
                }
                else
                {
                    lblMsg.Visible = true;
                    lblMsg.Text = "Recon BackDate Already Exist";
                    lblMsg.ForeColor = Color.Red;
                    //btnNew.Visible = true;
                    //btnSave.Visible = false;
                    Clear();
                    locktxtbox();
                }
            }
            else
            {
                
                    objRecBkDt.ManipulateRecBkDtConfiguration(ddlFinName.SelectedValue, ddlDevicename.SelectedItem.Text, txtDeviceid.Text,txtRecbackdate.Text, "Update");
                    objRecBkDt.gridPopulate(grvRecBkdt, ddlFinName.SelectedValue);
                    lblMsg.Visible = true;
                    lblMsg.Text = "Recon BackDate Updated Successfully";
                    Clear();
                    locktxtbox();
                    //btnNew.Visible = true;
                    //btnSave.Visible = false;
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            objRecBkDt.ManipulateRecBkDtConfiguration(ddlFinName.SelectedValue, ddlDevicename.SelectedItem.Text, txtDeviceid.Text,txtRecbackdate.Text, "Delete");
            objRecBkDt.gridPopulate(grvRecBkdt, ddlFinName.SelectedValue);
            lblMsg.Visible = true;
            lblMsg.Text = "Recon BackDate Deleted Successfully";
            Clear();
            locktxtbox();
            //btnNew.Visible = true;
            //btnSave.Visible = false;
            //btnDelete.Visible = false;
            //ddlFinName.Enabled = false;
            //ddlDevicename.Enabled = false;
            //txtDeviceid.Enabled = false;
            //txtRecbackdate.Enabled = false;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Clear();
            btnNew.Visible = true;
            btnSave.Visible = false;
            btnDelete.Visible = false;
            ddlFinName.Enabled = false;
            ddlDevicename.Enabled = false;
            txtDeviceid.Enabled = false;
            txtRecbackdate.Enabled = false;

        }

        protected void grvRecBkdt_SelectedIndexChanged(object sender, EventArgs e)
        {
             try
             {
                objRecBkDt.bindDevicename_Select(ddlDevicename);
                 // btnSave.Text = "Update";
                txtRecbackdate.Enabled = true;
                btnSave.Visible = false;
                btnNew.Visible = false;
                btnSave.Visible = true;
                lblMsg.Text = string.Empty;
                ViewState["Save_Flag"] = "Update";
                ddlFinName.ClearSelection();
                ddlDevicename.ClearSelection();
                ddlFinName.Items.FindByText(grvRecBkdt.Rows[grvRecBkdt.SelectedIndex].Cells[0].Text.Replace("&nbsp;", "")).Selected = true;
                ddlDevicename.Items.FindByText(grvRecBkdt.Rows[grvRecBkdt.SelectedIndex].Cells[2].Text.Replace("&nbsp;", "")).Selected = true;
                txtDeviceid.Text = grvRecBkdt.Rows[grvRecBkdt.SelectedIndex].Cells[1].Text.Replace("&nbsp;", "");
                txtRecbackdate.Text = grvRecBkdt.Rows[grvRecBkdt.SelectedIndex].Cells[3].Text.Replace("&nbsp;", "");
                btnDelete.Visible = true;
                btnCancel.Visible = true;
            }
             catch (Exception ex)
             {
                 if (!ex.Message.Contains("Thread was being aborted"))
                 {
                     objRecBkDt.Write("GenConfig:-Exception: " + ex.Message, Session["LogFileName"].ToString());
                 }
             }
        }
        protected void Clear()
        {
            ddlFinName.SelectedIndex = 0;
            ddlDevicename.SelectedIndex = 0;
            txtDeviceid.Text = "";
            txtRecbackdate.Text = "";
           
        }
    }
}