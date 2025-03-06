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
using Recon_Common;using Recon_TaskOperations;

namespace StarRecon
{
    public partial class FinacleIDUpdate : System.Web.UI.Page
    {
        
        BL_FinacleIDUpdate objFinacle = new BL_FinacleIDUpdate();
        ActivityLog activityLog = new ActivityLog();
        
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
                    ddlTTUMFName.Items.Add("--Select--");
                    objFinacle.GridPopulation(grvUploadedID, Session["FinId"].ToString(), DateTime.Now.ToString(), Session["USERNAME"].ToString());
                    //objFinacle.BINDTTUMTYPE(Session["FinID"].ToString(), txtTTUMGenDate.Text, ddlTTUMFName);
                }
            }
            catch (Exception ex)
            {
                if (!ex.Message.Contains("Thread was being aborted"))
                {
                    
                }
            }
        }
        protected void btnUpdateID_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            try
            {
                ShowMsg(objFinacle.UPDATEFINACLE(Session["FinID"].ToString(), txtHostID.Text, DateTime.Now.ToString(), Session["USERNAME"].ToString(), ddlTTUMFName.SelectedItem.Text));
                objFinacle.BINDTTUMTYPE(Session["FinID"].ToString(), txtTTUMGenDate.Text, ddlTTUMFName);
                objFinacle.GridPopulation(grvUploadedID, Session["FinID"].ToString(), DateTime.Now.ToString(), Session["USERNAME"].ToString());  
            }
            catch (Exception Ex)
            {
                ShowMsg(Ex.Message);
            } 
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Session.Abandon();
                Response.Redirect("Default.aspx");
                return;
            }
            txtTTUMGenDate.Text = "";
            txtHostID.Text = "";
            ddlTTUMFName.Items.Clear();
            ddlTTUMFName.Items.Add("--Select--");
            ddlTTUMFName.SelectedIndex = 0;
        }
        protected void ddlTTUMFName_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtHostID.Text = "";
            //txtTTUMGenDate.Text = "";
        }
        protected void txtTTUMGenDate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                objFinacle.BINDTTUMTYPE(Session["FinID"].ToString(), txtTTUMGenDate.Text,ddlTTUMFName);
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

    }
}